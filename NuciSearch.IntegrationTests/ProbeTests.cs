using System.Net.Http;
using System.Threading.Tasks;
using NUnit.Framework;
namespace NuciSearch.IntegrationTests
{
    [TestFixture]
    public class ProbeTests
    {
        private static async Task<string> Dump(HttpClient c, string path)
        {
            HttpResponseMessage r = await c.GetAsync(path);
            string body = await r.Content.ReadAsStringAsync();
            return $"--- {path} => {(int)r.StatusCode} ct={r.Content.Headers.ContentType} len={body.Length}\n{body.Substring(0, System.Math.Min(body.Length, 1600))}";
        }

        [Test]
        public async Task Probe()
        {
            using NuciSearchTestFactory ro = new NuciSearchTestFactory("RO");
            var cro = ro.CreateClient("198.51.100.1");
            TestContext.Out.WriteLine("===RO HOME===\n" + await Dump(cro, "/"));
            TestContext.Out.WriteLine("===RO XML===\n" + await Dump(cro, "/opensearch.xml"));
            TestContext.Out.WriteLine("===RO NF===\n" + await Dump(cro, "/no-such-page-xyz"));
            TestContext.Out.WriteLine("===ERR===\n" + await Dump(cro, "/Error"));
            TestContext.Out.WriteLine("===MAINCSS===\n" + await Dump(cro, "/styles/main.css"));
            TestContext.Out.WriteLine("===FAVICON===\n" + await Dump(cro, "/assets/favicon/16x.png"));

            using NuciSearchTestFactory gb = new NuciSearchTestFactory("GB");
            var cgb = gb.CreateClient("198.51.100.2");
            TestContext.Out.WriteLine("===GB XML===\n" + await Dump(cgb, "/opensearch.xml"));

            ro.RecordingLogger.Clear();
            var svc = (NuciSearch.Services.ISearchService)ro.Services.GetService(typeof(NuciSearch.Services.ISearchService))!;
            svc.GetSearchUrl("emag laptop", "auto");
            TestContext.Out.WriteLine("===LOGS===\n" + string.Join("\n", ro.RecordingLogger.Entries));
        }
    }
}
