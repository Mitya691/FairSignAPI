using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using GostAuthService.Dto;
using GostAuthService.Exeptions;

namespace GostAuthService.Services
{
    public class AuthService
    {
        private readonly string _baseAddress;
        private readonly string _certThumbprint;

        private string _cachedToken;
        private DateTime _tokenExpires;

        /// <summary>
        /// Конструктор, принимает параметры из конфигурации
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public AuthService() 
        {
            _baseAddress = ConfigurationManager.AppSettings["ApiBaseAddress"];
            _certThumbprint = ConfigurationManager.AppSettings["CertificateThumbprint"];

            if (string.IsNullOrWhiteSpace(_baseAddress))
                throw new AuthException("В конфигурации не указан базовый адрес для обращения к api честный знак");
            if (string.IsNullOrWhiteSpace(_certThumbprint))
                throw new AuthException("В конфигурации не указан используемый отпечаток сертификата");
        }
        /// <summary>
        /// Метод   
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> AuthAsync()
        {
            // Проверяем кэш
            if (!string.IsNullOrEmpty(_cachedToken) && DateTime.UtcNow < _tokenExpires)
            {
                Console.WriteLine($"[AuthService] Используем кэшированный токен, expires: {_tokenExpires:O}");
                return _cachedToken;
            }

            Console.WriteLine("[AuthService] Кэш токена истёк или отсутствует, выполняем авторизацию...");

            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                using var http = new HttpClient { BaseAddress = new Uri(_baseAddress) };
                Console.WriteLine("Begin GetAsync");

                HttpResponseMessage response = null;

                Console.WriteLine($"Answer ->, status = {response.StatusCode} ");

                try
                {
                    response = await http.GetAsync("auth/cert/key");
                }
                catch (Exception ex)
                {
                    throw new AuthException(
                        "Не удалось установить соединение с Честным Знаком",
                        ex
                    );
                }

                if (!response.IsSuccessStatusCode)
                {
                    throw new AuthException(
                        $"ЧЗ вернул HTTP {(int)response.StatusCode} при получении challenge"
                    );
                }

                var keyResp = await response.Content.ReadFromJsonAsync<AuthDto>();

                if (keyResp == null ||
                    string.IsNullOrWhiteSpace(keyResp.data) ||
                    string.IsNullOrWhiteSpace(keyResp.uuid))
                {
                    throw new AuthException("Не получен challenge от ЧЗ");
                }

                var cert = CertificateProvider.GetByThumbprint(_certThumbprint);
                
                var signed = GostSigner.SignAttached(cert, Encoding.UTF8.GetBytes(keyResp.data));

                var body = new { uuid = keyResp.uuid, data = signed };

                var resp = await http.PostAsJsonAsync("auth/simpleSignIn", body);
                resp.EnsureSuccessStatusCode();

                var tokenObj = await resp.Content.ReadFromJsonAsync<TokenDto>();
                if (tokenObj == null || string.IsNullOrEmpty(tokenObj.token))
                    throw new Exception("Не удалось получить токен от ЧЗ.");

                //кэш токена на время жизни из документации(10 часов)
                _cachedToken = tokenObj.token;
                _tokenExpires = DateTime.UtcNow.AddHours(10);

                Console.WriteLine($"[AuthService] Новый токен получен. Действителен до {_tokenExpires:O}");

                return _cachedToken;
            }
            catch (AuthException authEx)
            {
                throw;
            }
                catch (Exception ex)
            {
                // Логируем и пробрасываем дальше
                Console.WriteLine("[AuthService] Ошибка авторизации: " + ex.Message);
                throw new AuthException("Ошибка авторизации с Честным Знаком: " + ex.Message, ex);
            }
        }
    }
}