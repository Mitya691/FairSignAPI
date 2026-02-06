using GostAuthService.Services;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using GostAuthService.Exeptions;

namespace GostAuthService.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Route("token")]
        public async Task<IHttpActionResult> GetToken()
        {
            try
            {
                var token = await _authService.AuthAsync();
                return Ok(new { token });
            }
            catch (AuthException authEx)
            {
                return Content(HttpStatusCode.InternalServerError, new { error = authEx.Message });
            }
            catch (Exception ex)
            {
                // можно централизовать через фильтр
                return Content(HttpStatusCode.InternalServerError, new { error = ex.Message });
            }
        }
    }
}
