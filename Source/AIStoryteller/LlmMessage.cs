using LlmTornado.Chat;

namespace RimTelligence.AIStoryteller
{
    internal class LlmMessage : ChatMessage
    {
        public string Role { get; set; }
        public string Content { get; set; }
    }
}