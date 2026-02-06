using System;
using System.Collections.Generic;
using System.Linq;
using GostCryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Pkcs;
using System.Web;

namespace GostAuthService.Services
{
    public class GostSigner
    {
        private static string SignDetached(X509Certificate2 cert, byte[] data)
        {
            if (cert == null) throw new ArgumentNullException(nameof(cert));
            if (data == null) throw new ArgumentNullException(nameof(data));

            // Создаём CMS c откреплённой подписью
            var contentInfo = new ContentInfo(data);
            var signedCms = new GostSignedCms(contentInfo, detached: true);

            // Подписант (можно сразу из X509Certificate2)
            var signer = new CmsSigner(cert);

            // Считаем подпись
            signedCms.ComputeSignature(signer);

            // Кодируем в Base64
            return Convert.ToBase64String(signedCms.Encode());
        }

        public static string SignAttached(X509Certificate2 cert, byte[] data)
        {
            if (cert == null) throw new ArgumentNullException(nameof(cert));
            if (data == null) throw new ArgumentNullException(nameof(data));

            // Создаём CMS c откреплённой подписью
            var contentInfo = new ContentInfo(data);
            var signedCms = new GostSignedCms(contentInfo, detached: false);

            // Подписант (можно сразу из X509Certificate2)
            var signer = new CmsSigner(cert);

            // Считаем подпись
            signedCms.ComputeSignature(signer);

            // Кодируем в Base64
            return Convert.ToBase64String(signedCms.Encode());
        }
    }
}