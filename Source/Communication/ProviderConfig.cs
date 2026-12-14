using Verse;

namespace RimTelligence.Llm
{
    public enum ThinkingMode
    {
        Default = 0,
        Off = 1,
        Low = 2
    }

    public class ProviderConfig : IExposable
    {
        public string providerId = "";
        public string apiKey = "";
        public string chatModel = "";
        public string embeddingModel = "";
        public string baseUrl = "";
        public ThinkingMode thinking = ThinkingMode.Default;

        public ProviderConfig() { }

        public void ExposeData()
        {
            Scribe_Values.Look(ref providerId, "providerId", "");
            Scribe_Values.Look(ref apiKey, "apiKey", "");
            Scribe_Values.Look(ref chatModel, "chatModel", "");
            Scribe_Values.Look(ref embeddingModel, "embeddingModel", "");
            Scribe_Values.Look(ref baseUrl, "baseUrl", "");
            Scribe_Values.Look(ref thinking, "thinking", ThinkingMode.Default);
        }
    }
}
