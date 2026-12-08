using RimWorld;
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Verse;

namespace RimTelligence.Source.AiEventCreation
{
    public static class WildcardRunner
    {
        /// <summary>Removes ```csharp fences if the LLM added them.</summary>
        public static string ExtractCode(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var m = Regex.Match(text, @"```(?:csharp|cs|c#)?\s*\r?\n(.*?)```",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);
            return m.Success ? m.Groups[1].Value.Trim() : text.Trim();
        }

        public static bool SaveAndRun(string code, Map map = null)
        {
            return TrySaveAndRun(code, map, out _);
        }

        /// <summary>
        /// Saves the code, compiles it, and fires the incident if it compiled.
        /// <paramref name="compileError"/> is non-null only when compilation failed;
        /// in that case the incident is NOT fired.
        /// </summary>
        public static bool TrySaveAndRun(string code, Map map, out string compileError)
        {
            compileError = null;

            if (string.IsNullOrWhiteSpace(code))
            {
                Log.Warning("[Wildcard] Empty code.");
                return false;
            }

            map = map ?? Find.CurrentMap ?? Find.AnyPlayerHomeMap;
            if (map == null)
            {
                Log.Error("[Wildcard] No map available to run the incident on.");
                return false;
            }

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(WildcardCompiler.CodePath));
                File.WriteAllText(WildcardCompiler.CodePath, code, new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                Log.Error("[Wildcard] Could not save code file: " + e);
                return false;
            }

            // Pre-compile so the caller gets the error text.
            if (WildcardCompiler.CompileAndCreate(out string error) == null)
            {
                compileError = error;
                Log.Warning("[Wildcard] Compile failed:\n" + error);
                return false;
            }

            IncidentDef def = DefDatabase<IncidentDef>.GetNamed("WildcardIncident");
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(def.category, map);
            return def.Worker.TryExecute(parms);
        }
    }

}
