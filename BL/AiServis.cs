using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace BL
{
    public class AiServis
    {
        static readonly HttpClient istemci = new HttpClient();
        readonly JavaScriptSerializer json = new JavaScriptSerializer();

        public async Task<string> Sor(string istek)
        {
            string anahtar = ConfigurationManager.AppSettings["GeminiApiKey"];
            if (string.IsNullOrWhiteSpace(anahtar))
                throw new InvalidOperationException("GeminiApiKey App.config içinde yok.");

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var govde = new Dictionary<string, object>
            {
                ["contents"] = new[]
                {
                    new Dictionary<string, object>
                    {
                        ["parts"] = new[]
                        {
                            new Dictionary<string, string> { ["text"] = istek }
                        }
                    }
                }
            };

            string adres = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent";
            var mesaj = new HttpRequestMessage(HttpMethod.Post, adres);
            mesaj.Headers.Add("x-goog-api-key", anahtar);
            mesaj.Content = new StringContent(json.Serialize(govde), Encoding.UTF8, "application/json");

            var yanit = await istemci.SendAsync(mesaj).ConfigureAwait(false);
            string metin = await yanit.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!yanit.IsSuccessStatusCode)
                throw new InvalidOperationException("Gemini yanıt vermedi: " + yanit.StatusCode);

            return MetniAl(metin);
        }

        string MetniAl(string yanit)
        {
            var kok = json.Deserialize<Dictionary<string, object>>(yanit);
            if (kok == null || !kok.ContainsKey("candidates"))
                throw new InvalidOperationException("Gemini cevabı okunamadı.");

            var adaylar = kok["candidates"] as ArrayList;
            if (adaylar == null || adaylar.Count == 0)
                throw new InvalidOperationException("Gemini boş cevap verdi.");

            var aday = adaylar[0] as Dictionary<string, object>;
            var icerik = aday["content"] as Dictionary<string, object>;
            var parcalar = icerik["parts"] as ArrayList;
            var parca = parcalar[0] as Dictionary<string, object>;
            return parca["text"].ToString().Trim();
        }
    }
}
