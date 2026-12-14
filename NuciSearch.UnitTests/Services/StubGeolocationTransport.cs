using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using NuciLog.Core;
using NUnit.Framework;
using NuciSearch.Services;

namespace NuciSearch.UnitTests.Services
{
    internal sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public List<Uri?> RequestUris { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUris.Add(request.RequestUri);

            return Task.FromResult(responder(request));
        }
    }

    internal sealed class StubHttpClientFactory(
        Func<HttpRequestMessage, HttpResponseMessage> responder) : IHttpClientFactory
    {
        private readonly StubHttpMessageHandler handler = new(responder);

        public List<Uri?> RequestUris => handler.RequestUris;

        public HttpClient CreateClient(string name)
            => new(handler, disposeHandler: false);
    }

    internal static class StubResponses
    {
        public static HttpResponseMessage Json(
            string json, HttpStatusCode statusCode = HttpStatusCode.OK)
            => new(statusCode)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
    }
}
