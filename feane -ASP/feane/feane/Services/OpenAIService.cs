using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class OpenAIService
{
    private readonly IConfiguration _config;
    private readonly HttpClient _http;

    public OpenAIService(IConfiguration config)
    {
        _config = config;
        _http = new HttpClient();
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                _config["OpenAI:ApiKey"]
            );
    }

    public async Task<string> AskAsync(string prompt)
    {
        var body = new
        {
            model = _config["OpenAI:Model"],
            messages = new[]
            {
                new { role = "system", content = "Bạn là chatbot hỗ trợ website Feane. Chỉ trả lời dựa trên dữ liệu được cung cấp." },
                new { role = "user", content = prompt }
            },
            temperature = 0.2
        };

        var json = JsonSerializer.Serialize(body);
        var res = await _http.PostAsync(
            "https://api.openai.com/v1/chat/completions",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        var result = await res.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(result);

        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();
    }
}
