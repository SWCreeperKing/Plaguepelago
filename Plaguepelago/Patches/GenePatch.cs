using HarmonyLib;

namespace Plaguepelago.Patches;

// [PatchAll]
public static class GenePatch
{
    public static List<string> Allowed = ["ATP Boost", "Metabolic Jump"];
    
    [HarmonyPatch(typeof(GeneSelectButton), "SetActive"), HarmonyPrefix]
    public static void HideGene(GeneSelectButton __instance, ref bool b)
    {
        if (!b) return;
        b = Allowed.Contains(__instance.gene.geneName);
    }

    [HarmonyPatch(typeof(GeneTypeButton), "ChooseGene"), HarmonyPrefix]
    public static void ChoseGene(ref Gene gene)
    {
        if (gene is null) return;
        if (Allowed.Contains(gene.geneName)) return;
        gene = null;
    }
}