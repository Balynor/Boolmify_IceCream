    using System.Net;
    using System.Text;
    using System.Text.Json;
    using Boolmify.Interfaces;

    namespace Boolmify.Repository;

    public class GenericSmsSender: ISmsSender
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public GenericSmsSender(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }
        public async Task SendAsync(string phone, string message)
        {
            var baseUrl = _config["Sms:BaseUrl"]!;
            var apiKey = _config["Sms:ApiKey"]!;
            var apiKeyHeader = _config["Sms:ApiKeyHeader"] ?? "x-api-key";
            var sender = _config["Sms:Sender"];

            _http.DefaultRequestHeaders.Remove(apiKeyHeader);
            _http.DefaultRequestHeaders.Add(apiKeyHeader, apiKey);

            var payload = new
            {
                sender = sender,      // اگر لازم نبود، حذفش کن
                to = phone,
                message = message
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // مسیر ارسال طبق مستندات پنل‌ات
            var res = await _http.PostAsync($"{baseUrl}/v1/sms/send", content);

            if (!res.IsSuccessStatusCode)
            {
                var err = await res.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"SMS failed: {err}");
            }

        }
    }