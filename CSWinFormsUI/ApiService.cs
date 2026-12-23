using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CSWinFormsUI
{
    public static class ApiService
    {
        private static readonly HttpClient Client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:8080/"),
            Timeout = TimeSpan.FromSeconds(15)
        };
        private static async Task EnsureSuccessWithBodyAsync(HttpResponseMessage resp)
        {
            if (resp.IsSuccessStatusCode) return;

            string body = "";
            try
            {
                if (resp.Content != null)
                    body = await resp.Content.ReadAsStringAsync();
            }
            catch
            {
                // Ignore secondary read failure
            }

            string detail = string.IsNullOrWhiteSpace(body) ? resp.ReasonPhrase : body.Trim();
            throw new HttpRequestException($"HTTP {(int)resp.StatusCode} ({resp.ReasonPhrase}): {detail}");
        }
        public static async Task<List<T>> GetListAsync<T>(string relativeUrl)
        {
            HttpResponseMessage resp = await Client.GetAsync(relativeUrl);
            await EnsureSuccessWithBodyAsync(resp);
            string json = await resp.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
        }

        public static async Task PostAsync<T>(string relativeUrl, T payload)
        {
            string json = JsonConvert.SerializeObject(payload);
            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                HttpResponseMessage resp = await Client.PostAsync(relativeUrl, content);
                await EnsureSuccessWithBodyAsync(resp);
            }
        }

        public static async Task PutAsync<T>(string relativeUrl, T payload)
        {
            string json = JsonConvert.SerializeObject(payload);
            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                HttpResponseMessage resp = await Client.PutAsync(relativeUrl, content);
                await EnsureSuccessWithBodyAsync(resp);
            }
        }

        public static async Task DeleteAsync(string relativeUrl)
        {
            HttpResponseMessage resp = await Client.DeleteAsync(relativeUrl);
            await EnsureSuccessWithBodyAsync(resp);
        }
    }
}
