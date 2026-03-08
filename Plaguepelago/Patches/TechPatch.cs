using HarmonyLib;
using Plaguepelago.Archipelago;

namespace Plaguepelago.Patches;

[PatchAll]
public static class TechPatch
{
    public static HashSet<string> NotFound = [];
    public static string[] Has;
    
    [HarmonyPatch(typeof(IGame), "EvolveTech"), HarmonyPrefix]
    public static void Evolve(Technology technology, IGame __instance)
    {
        Core.Log.Msg(
            $"{DiseaseClient.DiseaseIdToName[__instance.GetMyDisease().diseaseType]} Evolve: {technology.name}"
        );
        DiseaseClient.Client.SendLocation(
            $"{DiseaseClient.DiseaseIdToName[__instance.GetMyDisease().diseaseType]} Evolve: {technology.name}"
        );
    }

    [HarmonyPatch(typeof(Disease), "CanEvolve"), HarmonyPostfix]
    public static void CanEvolve(ref bool __result, Technology tech)
    {
        if (!Has.Contains(tech.name) && !NotFound.Contains(tech.name))
        {
            Core.Log.Warning($"TECH NOT FOUND: [{tech.name}]");
            NotFound.Add(tech.name);
        }
        __result = __result && DiseaseClient.Items.Contains(tech.name);
    }
}