using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NuciLog.Core;

namespace NuciSearch.IntegrationTests
{
    public sealed class RecordingLogger : Logger
    {
        private readonly object syncRoot = new();

        public List<string> Entries { get; } = [];

        public void Clear()
        {
            lock (syncRoot)
            {
                Entries.Clear();
            }
        }

        protected override void WriteLog(LogLevel level, Func<string> logMessage)
        {
            string message = logMessage();

            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            lock (syncRoot)
            {
                Entries.Add(message);
            }
        }
    }

    public sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private Func<HttpRequestMessage, HttpResponseMessage> responder;

        public StubHttpMessageHandler(
            Func<HttpRequestMessage, HttpResponseMessage> responder)
            => this.responder = responder;

        public List<Uri?> RequestUris { get; } = [];

        public void RespondWith(Func<HttpRequestMessage, HttpResponseMessage> newResponder)
            => responder = newResponder;

        public void RespondWith(HttpResponseMessage response)
            => responder = _ => response;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUris.Add(request.RequestUri);

            return Task.FromResult(responder(request));
        }
    }

    public static class StubHttp
    {
        public static HttpResponseMessage Json(
            string json, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            HttpResponseMessage response = new(statusCode)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            response.Content.Headers.ContentType =
                new MediaTypeHeaderValue("application/json");

            return response;
        }
    }
}
