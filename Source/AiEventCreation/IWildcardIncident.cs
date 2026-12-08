using RimWorld;

namespace RimTelligence.Source.AiEventCreation
{
    /// <summary>
    /// Implement this in WildcardIncident.cs. Exactly one non-abstract
    /// implementation (with a parameterless constructor) is used per run.
    /// </summary>
    public interface IWildcardIncident
    {
        /// <returns>true if the incident actually did something.</returns>
        bool Execute(IncidentParms parms);
    }
}
