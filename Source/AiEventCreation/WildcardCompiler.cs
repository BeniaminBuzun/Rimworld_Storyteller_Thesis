using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Verse;

namespace RimTelligence.Source.AiEventCreation
{
    public static class WildcardCompiler
    {
        private static int counter;

        public static string CodePath =>
            Path.Combine(GenFilePaths.ConfigFolderPath, "WildcardIncident.cs");

        public const string Template =
@"using System;
using System.Linq;
using RimWorld;
using Verse;
using RimTelligence.Source.AiEventCreation;

// Edit this file while the game is running. It is recompiled
// every time the Wildcard incident fires.
public class MyWildcard : IWildcardIncident
{
    public bool Execute(IncidentParms parms)
    {
        Map map = (Map)parms.target;

        Find.LetterStack.ReceiveLetter(
            ""Wildcard"",
            ""Hello from freshly compiled code! Colonists on map: "" + map.mapPawns.FreeColonistsSpawnedCount,
            LetterDefOf.NeutralEvent);

        return true;
    }
}
";

        public static void EnsureFileExists()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(CodePath));
                if (!File.Exists(CodePath))
                    File.WriteAllText(CodePath, Template, new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                Log.Error("[Wildcard] Could not create code file: " + e);
            }
        }

        /// <summary>Reads the file, compiles it and returns an instance, or null + error text.</summary>
        public static IWildcardIncident CompileAndCreate(out string error)
        {
            error = null;
            EnsureFileExists();

            string code;
            try { code = File.ReadAllText(CodePath); }
            catch (Exception e) { error = "Cannot read code file: " + e.Message; return null; }

            try
            {
                var tree = CSharpSyntaxTree.ParseText(
                    code, new CSharpParseOptions(LanguageVersion.CSharp9));

                var compilation = CSharpCompilation.Create(
                    "WildcardDyn_" + (++counter),
                    new[] { tree },
                    GetReferences(),
                    new CSharpCompilationOptions(
                        OutputKind.DynamicallyLinkedLibrary,
                        optimizationLevel: OptimizationLevel.Release));

                using (var ms = new MemoryStream())
                {
                    var result = compilation.Emit(ms);
                    if (!result.Success)
                    {
                        var sb = new StringBuilder();
                        foreach (var d in result.Diagnostics.Where(x => x.Severity == DiagnosticSeverity.Error))
                            sb.AppendLine(d.ToString());
                        error = sb.ToString();
                        return null;
                    }

                    Assembly asm = Assembly.Load(ms.ToArray());
                    Type type = asm.GetTypes().FirstOrDefault(t =>
                        typeof(IWildcardIncident).IsAssignableFrom(t) &&
                        !t.IsAbstract && !t.IsInterface);

                    if (type == null)
                    {
                        error = "No class implementing RimTelligence.AiEventCreation.IWildcardIncident found.";
                        return null;
                    }
                    return (IWildcardIncident)Activator.CreateInstance(type);
                }
            }
            catch (Exception e)
            {
                error = "Compiler failure: " + e;
                return null;
            }
        }

        private static List<MetadataReference> GetReferences()
        {
            var refs = new List<MetadataReference>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    if (asm.IsDynamic) continue;
                    string loc = asm.Location;
                    if (string.IsNullOrEmpty(loc) || !File.Exists(loc)) continue;
                    if (!seen.Add(loc)) continue;
                    refs.Add(MetadataReference.CreateFromFile(loc));
                }
                catch { /* ignore assemblies without a usable location */ }
            }
            return refs;
        }
    }
}
