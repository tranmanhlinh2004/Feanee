using feane.DTOs;
using feane.Enums;
using feane.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/chatbot")]
public class ChatbotController : ControllerBase
{
    private readonly ChatIntentService _intent;
    private readonly ChatbotDataService _data;
    private readonly OpenAIService _ai;

    public ChatbotController(
        ChatIntentService intent,
        ChatbotDataService data,
        OpenAIService ai)
    {
        _intent = intent;
        _data = data;
        _ai = ai;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] ChatRequest req)
    {
        var intent = await _intent.DetectIntent(req.Message);

        string rawAnswer = intent switch
        {
            ChatIntent.PRICE => _data.GetPrice(req.Message),
            ChatIntent.MENU => _data.GetMenu(),
            ChatIntent.BLOG => _data.GetBlogs(),
            ChatIntent.OPEN_TIME => "⏰ Nhà hàng mở cửa 8h – 22h mỗi ngày.",
            ChatIntent.BOOKING => "📞 Bạn có thể đặt bàn trực tiếp trên website.",
            _ => null
        };

        // Nếu DB có dữ liệu → trả thẳng
        if (!string.IsNullOrEmpty(rawAnswer))
            return Ok(new { reply = rawAnswer });

        // Không có → AI trả lời tự do
        var aiReply = await _ai.AskAsync(req.Message);
        return Ok(new { reply = aiReply });
    }
}
