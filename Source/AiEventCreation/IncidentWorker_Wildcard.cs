using RimWorld;
using Verse;

namespace RimTelligence.Source.AiEventCreation
{
    public class IncidentWorker_Wildcard : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            return parms.target is Map;
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            // Recompile on every run so the latest file contents are used.
            IWildcardIncident incident = WildcardCompiler.CompileAndCreate(out string error);

            if (incident == null)
            {
                Log.Error("[Wildcard] Compilation failed:\n" + error);
                Find.LetterStack.ReceiveLetter(
                    "Wildcard incident: compile error",
                    "The wildcard code failed to compile:\n\n" + error +
                    "\nFile: " + WildcardCompiler.CodePath,
                    LetterDefOf.NegativeEvent);
                return false;
            }

            try
            {
                return incident.Execute(parms);
            }
            catch (System.Exception e)
            {
                Log.Error("[Wildcard] Runtime error in wildcard code:\n" + e);
                Find.LetterStack.ReceiveLetter(
                    "Wildcard incident: runtime error",
                    e.GetType().Name + ": " + e.Message + "\n\nSee the log for details.",
                    LetterDefOf.NegativeEvent);
                return false;
            }
        }
    }
}
