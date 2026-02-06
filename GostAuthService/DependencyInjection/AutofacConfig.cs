using System.Reflection;
using System.Web.Http;
using Autofac;
using Autofac.Integration.WebApi;
using GostAuthService.Services;

namespace GostAuthService.DependencyInjection
{
    public static class AutofacConfig
    {
        public static void Register()
        {
            var builder = new ContainerBuilder();

            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

            builder.RegisterType<AuthService>()
                   .AsSelf()       // Можно также .As<IAuthService>() если есть интерфейс
                   .SingleInstance(); // Singleton, токен кэшируется внутри сервиса

            var container = builder.Build();

            var config = GlobalConfiguration.Configuration;
            config.DependencyResolver = new AutofacWebApiDependencyResolver(container);
        }
    }
}
