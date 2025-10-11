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
            var apiKey = _config["Sms:ApiKey"];
            var baseUrl = _config["Sms:BaseUrl"];
            var templateId = int.Parse(_config["Sms:TemplateId"]);

            _http.DefaultRequestHeaders.Remove("x-api-key");
            _http.DefaultRequestHeaders.Add("x-api-key", apiKey);

            // کد استخراج عدد از متن پیام (مثلاً "کد ورود شما: 1234")
            var match = System.Text.RegularExpressions.Regex.Match(message, @"\b\d{4,6}\b");
            var code = match.Success ? match.Value : "";


            var payload = new
            {
                Mobile = phone.StartsWith("98") ? phone : $"98{phone.TrimStart('0')}",
                TemplateId = templateId,
                Parameters = new[]
                {
                    new { Name = "CODE", Value = code }
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync($"{baseUrl}/send/verify", content);
            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"SMS.IR failed: {err}");
            }
        

        }
    }