using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace GostAuthService.Services
{
    public class CertificateProvider
    {
        public static X509Certificate2 GetByThumbprint(string thumb)
        {
            X509Certificate2 Find(StoreLocation loc)
            {
                var store = new X509Store(StoreName.My, loc);
                store.Open(OpenFlags.ReadOnly);
                var col = store.Certificates.Find(
                    X509FindType.FindByThumbprint,
                    thumb,
                    false);
                return col.Count > 0 ? col[0] : null;
            }

            return Find(StoreLocation.CurrentUser)
                ?? Find(StoreLocation.LocalMachine)
                ?? throw new Exception("Сертификат не найден");
        }
    }
}