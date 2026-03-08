using HarmonyLib;
using Plaguepelago.Archipelago;
using static Disease.EDiseaseType;

namespace Plaguepelago.Patches;

[PatchAll]
public static class SelectionScreenPatch
{
    [HarmonyPatch(typeof(CGSDiseaseSubScreen), "Update"), HarmonyPostfix]
    public static void Startup(CGSDiseaseSubScreen __instance, List<CGSDiseaseSelectButton> ___buttons)
    {
        foreach (var button in ___buttons)
        {
            button.gameObject.SetActive(DiseaseClient.Items.Contains(button.diseaseName.text));
        }
    }

    [HarmonyPatch(typeof(CGSDifficultySubScreen), "Update"), HarmonyPostfix]
    public static void Difficulties(CGSDifficultySubScreen __instance, CGSScreen ___cgsScreen)
    {
        try
        {
            if (___cgsScreen is null) return;
            foreach (var button in __instance.buttons)
            {
                button.gameObject.SetActive(
                    DiseaseClient.Items.Contains(DiseaseClient.DifficultyIdToName[button.difficulty])
                );
            }
        }
        catch (ArgumentException)
        {
            // ignore
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    [HarmonyPatch(typeof(CGSScreen), "SetCheats"), HarmonyPrefix]
    public static bool PreventCheats() => false;
}