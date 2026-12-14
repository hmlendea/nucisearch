using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NuciLog.Configuration;
using NuciLog.Core;
using NuciSearch.Components;
using NuciSearch.Services;

namespace NuciSearch.IntegrationTests
{
    public class NuciSearchTestFactory : WebApplicationFactory<App>
    {
        private readonly bool useRealGeolocation;

        public NuciSearchTestFactory()
            : this("GB", useRealGeolocation: false)
        {
        }

        public NuciSearchTestFactory(string countryCode)
            : this(countryCode, useRealGeolocation: false)
        {
        }

        public NuciSearchTestFactory(string countryCode, bool useRealGeolocation)
        {
            this.useRealGeolocation = useRealGeolocation;
            GeolocationStub = new StubGeolocationService(countryCode);
            RecordingLogger = new RecordingLogger();
            Handler = new StubHttpMessageHandler(_ => StubHttp.Json("{}"));
        }

        public StubGeolocationService GeolocationStub { get; }

        public RecordingLogger RecordingLogger { get; }

        public StubHttpMessageHandler Handler { get; }

        public HttpClient CreateClient(string forwardedFor)
        {
            HttpClient client = CreateClient();
            client.DefaultRequestHeaders.Add("X-Forwarded-For", forwardedFor);

            return client;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Production");

            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(
                [
                    new KeyValuePair<string, string?>(
                        "NuciLoggerSettings:IsFileOutputEnabled", "false")
                ]));

            builder.ConfigureServices(services =>
            {
                services.Configure<NuciLoggerSettings>(options =>
                    options.IsFileOutputEnabled = false);

                if (!useRealGeolocation)
                {
                    ReplaceService<IGeolocationService>(services, GeolocationStub);
                }

                ReplaceService<ILogger>(services, RecordingLogger);

                services.AddHttpClient("Geolocation")
                    .ConfigurePrimaryHttpMessageHandler(() => Handler);
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Handler.Dispose();
            }

            base.Dispose(disposing);
        }

        internal static void ReplaceService<TService>(
            IServiceCollection services, TService implementation)
            where TService : class
        {
            for (int index = services.Count - 1; index >= 0; index--)
            {
                if (services[index].ServiceType == typeof(TService))
                {
                    services.RemoveAt(index);
                }
            }

            services.AddSingleton<TService>(implementation!);
        }
    }

    public sealed class StubGeolocationService(string countryCode) : IGeolocationService
    {
        public int CallCount { get; private set; }

        public string? LastIpAddress { get; private set; }

        public Task<string> GetCountryCodeAsync(string ipAddress)
        {
            CallCount++;
            LastIpAddress = ipAddress;

            return Task.FromResult(countryCode);
        }
    }
}
