using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Verse;

namespace RimTelligence.Source
{

    public class StoredEvent
    {
        public string EventName { get; set; }   // label returned by the LLM
        public string DefName { get; set; }     // resolved IncidentDef.defName (null if unknown)
        public string Message { get; set; }
        public string RunAfter { get; set; }
        public bool Recognized { get; set; }    // false = LLM invented an event that doesn't exist
    }

    public class StoryRecord
    {
        public DateTime Timestamp { get; set; }
        public string Story { get; set; }
        public List<StoredEvent> Events { get; set; } = new List<StoredEvent>();
    }

    public class EventStatistics
    {
        public int TotalStories { get; set; }
        public int TotalEvents { get; set; }
        public Dictionary<string, int> EventCounts { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> UnknownEventCounts { get; set; } = new Dictionary<string, int>();
    }

    public static class StoryArchive
    {
        private static readonly object _lock = new object();

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // keeps non-ASCII text readable
        };

        private static EventStatistics _stats;

        private static string RootFolder =>
            Path.Combine(GenFilePaths.SaveDataFolderPath, "LlmStoryteller");

        private static string StoriesFolder => Path.Combine(RootFolder, "Stories");
        private static string StatsJsonPath => Path.Combine(RootFolder, "stats.json");
        private static string StatsTextPath => Path.Combine(RootFolder, "stats.txt");

        /// <summary>Saves the story + events to disk and updates the statistics.</summary>
        public static void Save(string story, IList<StoredEvent> events)
        {
            try
            {
                lock (_lock)
                {
                    Directory.CreateDirectory(StoriesFolder);

                    var record = new StoryRecord
                    {
                        Timestamp = DateTime.Now,
                        Story = story ?? "",
                        Events = events?.ToList() ?? new List<StoredEvent>()
                    };

                    // 1) one JSON file per story
                    string fileName = $"story_{record.Timestamp:yyyyMMdd_HHmmss_fff}.json";
                    File.WriteAllText(Path.Combine(StoriesFolder, fileName),
                        JsonSerializer.Serialize(record, _jsonOptions), Encoding.UTF8);

                    // 2) update statistics
                    EventStatistics stats = LoadStats();
                    stats.TotalStories++;

                    foreach (StoredEvent e in record.Events)
                    {
                        if (string.IsNullOrEmpty(e.EventName)) continue;

                        var target = e.Recognized ? stats.EventCounts : stats.UnknownEventCounts;
                        target.TryGetValue(e.EventName, out int current);
                        target[e.EventName] = current + 1;

                        if (e.Recognized) stats.TotalEvents++;
                    }

                    SaveStats(stats);
                }
            }
            catch (Exception ex)
            {
                ModLogger.Error($"Failed to save story archive: {ex}");
            }
        }

        /// <summary>Returns a copy of the current statistics.</summary>
        public static EventStatistics GetStatistics()
        {
            lock (_lock)
            {
                EventStatistics s = LoadStats();
                return new EventStatistics
                {
                    TotalStories = s.TotalStories,
                    TotalEvents = s.TotalEvents,
                    EventCounts = new Dictionary<string, int>(s.EventCounts),
                    UnknownEventCounts = new Dictionary<string, int>(s.UnknownEventCounts)
                };
            }
        }

        // ---- internals ----

        private static EventStatistics LoadStats()
        {
            if (_stats != null) return _stats;

            try
            {
                if (File.Exists(StatsJsonPath))
                {
                    _stats = JsonSerializer.Deserialize<EventStatistics>(
                        File.ReadAllText(StatsJsonPath, Encoding.UTF8));
                }
            }
            catch (Exception ex)
            {
                ModLogger.Error($"Failed to load stats, starting fresh: {ex.Message}");
            }


            if (_stats == null)
                _stats = new EventStatistics();

            return _stats;
        }

        private static void SaveStats(EventStatistics stats)
        {
            Directory.CreateDirectory(RootFolder);

            File.WriteAllText(StatsJsonPath,
                JsonSerializer.Serialize(stats, _jsonOptions), Encoding.UTF8);

            // human-readable version, sorted by frequency
            var sb = new StringBuilder();
            sb.AppendLine($"Stories generated: {stats.TotalStories}");
            sb.AppendLine($"Events generated:  {stats.TotalEvents}");
            sb.AppendLine();
            sb.AppendLine("=== Event counts ===");
            foreach (var kv in stats.EventCounts.OrderByDescending(k => k.Value).ThenBy(k => k.Key))
            {
                double pct = stats.TotalEvents > 0 ? 100.0 * kv.Value / stats.TotalEvents : 0;
                sb.AppendLine($"{kv.Value,5}  ({pct,5:F1}%)  {kv.Key}");
            }

            if (stats.UnknownEventCounts.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("=== Unknown events (LLM hallucinations) ===");
                foreach (var kv in stats.UnknownEventCounts.OrderByDescending(k => k.Value).ThenBy(k => k.Key))
                    sb.AppendLine($"{kv.Value,5}  {kv.Key}");
            }

            File.WriteAllText(StatsTextPath, sb.ToString(), Encoding.UTF8);
        }
    }
}
