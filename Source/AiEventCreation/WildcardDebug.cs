using System.Diagnostics;
using LudeonTK;
using RimWorld;
using Verse;

namespace RimTelligence.Source.AiEventCreation
{
    public static class WildcardDebug
    {
        [DebugAction("Wildcard", "Open code file", allowedGameStates = AllowedGameStates.Playing)]
        private static void OpenFile()
        {
            WildcardCompiler.EnsureFileExists();
            try { Process.Start(new ProcessStartInfo(WildcardCompiler.CodePath) { UseShellExecute = true }); }
            catch { Messages.Message("Open manually: " + WildcardCompiler.CodePath, MessageTypeDefOf.NeutralEvent, false); }
        }

        [DebugAction("Wildcard", "Fire wildcard incident now", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void Fire()
        {
            var def = DefDatabase<IncidentDef>.GetNamed("WildcardIncident");
            var parms = StorytellerUtility.DefaultParmsNow(def.category, Find.CurrentMap);
            def.Worker.TryExecute(parms);
        }
    }
}
