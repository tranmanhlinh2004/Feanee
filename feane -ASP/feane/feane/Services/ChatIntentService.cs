using feane.Enums;

namespace feane.Services
{
    public class ChatIntentService
    {
        private readonly OpenAIService _ai;

        public ChatIntentService(OpenAIService ai)
        {
            _ai = ai;
        }

        public async Task<ChatIntent> DetectIntent(string message)
        {
            var prompt = $"""
        Phân loại câu hỏi sau vào 1 intent:
        PRICE, MENU, BLOG, BOOKING, OPEN_TIME, UNKNOWN

        Chỉ trả về đúng tên intent.

        Câu hỏi:
        {message}
        """;

            var result = await _ai.AskAsync(prompt);

            return Enum.TryParse<ChatIntent>(result.Trim(), true, out var intent)
                ? intent
                : ChatIntent.UNKNOWN;
        }
    }

}
