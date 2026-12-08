using LlmTornado.Chat;
using LlmTornado.Code;
using RimTelligence.Llm;
using RimTelligence.Source.CustomEvents.Prompting.BatchGeneration;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Verse;
using RimTelligence.Source.AiEventCreation;
namespace RimTelligence.Source.AIStoryteller
{
    internal class StorytellerState : GameComponent
    {
        private Conversation llmStoryGenerator;
        private Queue<String> incidentQueue = new Queue<String>();
        private Queue<EventResponse> incidentData = new Queue<EventResponse>();
        private int ticksAfterLastIncident = 0;
        private int delayBeforeNextIncident = 0;
        private bool isGenerating = false;
        public StorytellerState(Game game)
        {
        }
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref incidentQueue, "incidentQueue", new Queue<string>());
            Scribe_Values.Look(ref incidentData, "incidentData", new Queue<EventResponse>());
            Scribe_Values.Look(ref ticksAfterLastIncident, "ticksAfterLastIncident", 0);
            Scribe_Values.Look(ref delayBeforeNextIncident, "delayBeforeNextIncident", 0);

            // Save/load state data here
        }
        public bool shouldFireIncident(IIncidentTarget target)
        {
            ticksAfterLastIncident += 1000;
            if (incidentQueue.Count == 0)
            {
                if (!isGenerating)
                {
                    isGenerating = true;
                    try
                    {
                        generateNewEvents(target, null);

                    }
                    catch (Exception ex)
                    {
                        isGenerating = false;
                        ModLogger.Error($"Error during LLM call: {ex.Message}");
                    }
                }
                else
                {
                    ModLogger.Message($"LLM is still generating events, waiting for next check");
                }
                return false;
            }
            if (ticksAfterLastIncident < delayBeforeNextIncident)
            {
                ModLogger.Message($"Waiting for delay: {ticksAfterLastIncident} ticks elapsed");
                return false;
            }
            //if (trigger != null)
            //{
            //    if (trigger.RunAfter(target as Map))
            //    {
            //        ModLogger.Message($"Trigger condition met, firing incident");
            //        trigger = null;
            //        return true;
            //    }
            //    else
            //    {
            //        ModLogger.Message($"Trigger condition not met, waiting for next check");
            //        return false;
            //    }
            //}
            return true;
        }


        public async void RunNextIncident(IIncidentTarget target, StorytellerComp comp)
        {
            if (incidentQueue.Count == 0)
            {
                generateNewEvents(target, comp);

            }
            ModLogger.Message($"incidents left: {incidentQueue.Count}");

            delayBeforeNextIncident = 600;
            const int MaxFixAttempts = 6;

            string currentlyRunIncidentData = incidentQueue.Dequeue();
            llmStoryGenerator.AddMessage(new ChatMessage(ChatMessageRoles.User, $"Create rimworld incident based on following story: {currentlyRunIncidentData}" +
                $"Simplify events if you have to, it does not have to be direct recreation.\r\nMake sure to use rimworld 1.7.\r\n\r\n" +
                $"Your code should be inside following function:\r\n\r\nusing System;\r\nusing System.Linq;\r\nusing RimWorld;\r\nusing Verse;\r\nusing RimTelligence;\r\nusing RimTelligence.Source.AiEventCreation;\r\n\r\npublic class MyWildcard : IWildcardIncident\r\n{{\r\n    public bool Execute(IncidentParms parms)\r\n    {{\r\n        \r\n    }}\r\n}}" +
                $"Return only code, nothing else"));

                ChatRichResponse response = await GetResponseWithRetryAsync(llmStoryGenerator);
                ModLogger.Message(response.Text);

                if (target is Map map)
                {
                    string code = WildcardRunner.ExtractCode(response.Text);

                    for (int attempt = 0; ; attempt++)
                    {
                        if (WildcardRunner.TrySaveAndRun(code, map, out string compileError))
                            break; // compiled and fired

                        if (compileError == null)
                            break; // failed for a non-compile reason (no map, IO error, runtime error)

                        if (attempt >= MaxFixAttempts)
                        {
                            ModLogger.Message($"Giving up after {MaxFixAttempts} fix attempts. Last error:\n{compileError}");
                            break;
                        }

                        ModLogger.Message($"Compile error, asking AI to fix (attempt {attempt + 1}/{MaxFixAttempts}):\n{compileError}");

                        llmStoryGenerator.AddMessage(new ChatMessage(ChatMessageRoles.User,
                            "The code failed to compile with the following errors:\r\n\r\n" +
                            compileError +
                            "\r\nFix the errors and return the complete corrected code, " +
                            "using the same class and function structure as before. Make sure to use rimworld 1.7. Return only the corrected code, nothing else"));

                        response = await GetResponseWithRetryAsync(llmStoryGenerator);
                        ModLogger.Message(response.Text);
                        code = WildcardRunner.ExtractCode(response.Text);
                    }
                }            //else if (currentlyRunIncidentData.runAfter == "customTrigger")
            //{
            //    delayBeforeNextIncident = 0; // No delay, wait for trigger
            //}
            //else
            //{
            //    ModLogger.Message($"Unknown runAfter value: {currentlyRunIncidentData.runAfter}, defaulting to shortDelay");
            //    delayBeforeNextIncident = 10000; // Default to short delay
            //})

            //if (currentlyRunIncidentData.runAfter.Contains("join"))
            //{
            //    ModLogger.Message($"Trigger placed");
            //    trigger = new DetectIfJoined();
            //    trigger.RunBefore(target as Map);
            //}
            ticksAfterLastIncident = 0;

        }
        private void generateNewEvents(IIncidentTarget target, StorytellerComp comp)
        {
            ModLogger.Message($"generating new events");
            if (target is Map map)
            {
                try
                {
                    LlmCall(map);

                }
                catch (Exception ex)
                {
                    ModLogger.Error($"Error during LLM call: {ex.Message}");
                }

            }
        }
        public async Task<ChatRichResponse> GetResponseWithRetryAsync(Conversation lmcom,
            int maxAttempts = 3,
        int initialDelayMs = 10000,
        CancellationToken ct = default)
            {
                int delayMs = initialDelayMs;

                for (int attempt = 1; ; attempt++)
                {
                    try
                    {
                        ChatRichResponse response = await lmcom.GetResponseRich();

                        // Optional: validate the result, since a call can succeed without throwing
                        if (response is null /* && response.IsValid */)

                    {
                        Console.WriteLine($"LLM error, retrying...");

                    }
                    else
                    {
                        return response;
                    }

                    Console.WriteLine($"Attempt {attempt}: response was null or invalid.");
                    }
                    catch (Exception ex) when (attempt < maxAttempts)
                    {
                        Console.WriteLine($"Attempt {attempt} failed: {ex.Message}");
                    }

                    if (attempt >= maxAttempts)
                    {
                        throw new InvalidOperationException(
                            $"GetResponseRich failed after {maxAttempts} attempts.");
                    }

                    await Task.Delay(delayMs, ct);
                    //delayMs *= 2; // exponential backoff
                }
            }

        private async void LlmCall(Map target)
        {


            //create a list of human readable labels of events
            List<string> defNames = DefDatabase<IncidentDef>.AllDefsListForReading
            .Where(def => def.targetTags != null && def.targetTags.Contains(IncidentTargetTagDefOf.Map_PlayerHome))
            .Where(def => EventData.descriptions.ContainsKey(def.label)) //allow only events that can be used on player home map
            .Select(def => "name: " + def.label+ "  " + (EventData.descriptions.TryGetValue(def.label, out EventInfo desc) ? desc.getConditions() : ""))
            .ToList();

            List<string> defLabels = DefDatabase<IncidentDef>.AllDefsListForReading
            .Where(def => def.targetTags != null && def.targetTags.Contains(IncidentTargetTagDefOf.Map_PlayerHome))
            .Where(def => EventData.descriptions.ContainsKey(def.label)) //allow only events that can be used on player home map

            .Select(def => "name: " + def.label + ", description: " + (EventData.descriptions.TryGetValue(def.label, out EventInfo desc) ? desc.Description + ", severity: " + desc.Severity : "No description available") )
            .ToList();

            //create a dictionary of event labels and their corresponding defNames
            Dictionary<string, string> defDict = DefDatabase<IncidentDef>.AllDefsListForReading
            .Where(def => !string.IsNullOrEmpty(def.label)) //delete missing labels
            .Where(def => def.targetTags != null && def.targetTags.Contains(IncidentTargetTagDefOf.Map_PlayerHome)) //allow only events that can be used on player home map
            .Where(def => EventData.descriptions.ContainsKey(def.label)) //allow only events that can be used on player home map

            .GroupBy(def => def.label) //save to dict
            .ToDictionary(
                group => group.Key,
                group => group.First().defName
            );
            //ColonySnapshot snapshot = ColonySnapshotCapturer.Capture(target);

            string conversionPrompt = "Convert following rimworld events to JSON format: {events:[ {eventName: <name of event>, message:<message displayed when executing event>, runAfter: <how soon should next event occur: longDelay, shortDelay> } ] }\r\n" +
            "Available events: " + string.Join(", ", defNames) + "\r\n";


            string generationPrompt = "Write a rimworld story. Story should be consisted of 3-8 incdents, and not be focused on individual colonists, but on a bigger picutre. Story should be for a player to expirience - descripe what happens to colony, but leave reaction to player. Separate each event with ;";
            LLMCommunicationHandler com = new LLMCommunicationHandler();
            llmStoryGenerator = await com.StartNewConversation();
            llmStoryGenerator.AppendSystemMessage(generationPrompt);
            ChatRichResponse response = await GetResponseWithRetryAsync(llmStoryGenerator);
            List<String> events = response.Text.Split(';').Select(e => e.Trim()).Where(e => !string.IsNullOrEmpty(e)).ToList();

            for (int i = 0; i < events.Count; i++)
            {
                ModLogger.Message($"event: {events[i]}");
                incidentQueue.Enqueue(events[i]);
            }
        }
    }
}