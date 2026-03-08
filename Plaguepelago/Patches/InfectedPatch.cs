using HarmonyLib;
using Plaguepelago.Archipelago;

namespace Plaguepelago.Patches;

[PatchAll]
public static class InfectedPatch
{
    // [HarmonyPatch(typeof(World), "AddBonusIcon"), HarmonyPrefix]
    public static void SpawnBubble(BonusIcon bonusIcon)
    {
        if (bonusIcon.type is not BonusIcon.EBonusIconType.INFECT) return;
        Core.Log.Msg($"First Infect: [{bonusIcon.country.name}]");
    }

    [HarmonyPatch(typeof(CEndGameScreen), "SetActive"), HarmonyPostfix]
    public static void EndScreen(CEndGameScreen __instance, bool active, Disease ___disease)
    {
        if (!active) return;
        if (!World.instance.gameWon) return;
        
        var disease = DiseaseClient.DiseaseIdToName[___disease.diseaseType];
        var difficulty = __instance.difficulty.text;
        // Core.Log.Msg($"Score: [{disease.GetScore(World.instance.gameWon, CGameManager.game.CurrentLoadedScenario != null)}], [{__instance.difficulty.text}]");
        
        Core.Log.Msg($"Beat: [{disease}],[{difficulty}] with a score of [{__instance.scoreLabel.text}]");
        DiseaseClient.Client.SendLocation($"Beat {disease} on {difficulty}");
        DiseaseClient.Victories.Add($"{disease},{difficulty}");
        DiseaseClient.Client.SendToStorage("victories", DiseaseClient.Victories);
        if (DiseaseClient.Victories.Count < DiseaseClient.VictoriesNeeded) return;
        DiseaseClient.Client.Goal();
    }
}