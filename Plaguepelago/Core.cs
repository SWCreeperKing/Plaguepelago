using JetBrains.Annotations;
using MelonLoader;
using Plaguepelago;
using Plaguepelago.Archipelago;
using Plaguepelago.Patches;
using UnityEngine;
using Object = UnityEngine.Object;

[assembly: MelonInfo(typeof(Core), "Plaguepelago", Core.VersionNumber, "SW_CreeperKing", null)]
[assembly: MelonGame("Ndemic Creations", "Plague Inc Evolved")]

namespace Plaguepelago;

public class Core : MelonMod
{
    [CanBeNull] public static GameObject StartButton;
    public const string VersionNumber = "0.1.0";
    public const string DataFolder = "Mods/SW_CreeperKing.Plaguepelago/Data";
    public static MelonLogger.Instance Log;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;

        Log.Msg("Loading Data");

        DiseaseClient.DiseaseIdToName = File.ReadAllLines($"{DataFolder}/diseases.txt").Select(line => line.Split(':'))
                                            .ToDictionary(
                                                 arr => (Disease.EDiseaseType)int.Parse(arr[1]), arr => arr[0]
                                             );

        TechPatch.Has = File.ReadAllLines($"{DataFolder}/techs.txt");
        

        var classesToPatch = MelonAssembly.Assembly.GetTypes()
                                          .Where(t => t.GetCustomAttributes(typeof(PatchAllAttribute), false).Any())
                                          .ToArray();

        Log.Msg($"Loading [{classesToPatch.Length}] Class patches");

        foreach (var patch in classesToPatch)
        {
            HarmonyInstance.PatchAll(patch);

            Log.Msg($"Loaded: [{patch.Name}]");
        }

        LoggerInstance.Msg("Setting up Client");

        DiseaseClient.Init();

        Log.Msg("Initialized.");
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        Log.Msg($"Scene was loaded: [{sceneName}]");

        switch (sceneName)
        {
            case "Game":
                var mainMenuContainer
                    = GameObject.Find("UIRoot/NGUICamera/MainMenuScreen/MenuPanel/Anchor-Left/Main_Sub_Main");
                var newGameContainer = GameObject.Find(
                    "UIRoot/NGUICamera/MainMenuScreen/MenuPanel/Anchor-Center/Main_Sub_NewGame"
                );
                var diseaseSelectionContainer = GameObject.Find(
                    "UIRoot/NGUICamera/GameSetupScreen/PlagueSummaryPanel/Anchor-Right/DiseaseSelection/Scroll_Container/ScrollPanel/UITable"
                );
                var pauseContainer = GameObject.Find(
                    "UIRoot/NGUICamera/PauseScreen/PausePanel/Anchor-Center/Pause_Sub_Main/UITable"
                );

                var socialPanel = mainMenuContainer.GetChild(3);
                var socialPanelBottomRight = socialPanel.GetChild(1);
                var upper4 = mainMenuContainer.GetChild(7);
                var lower4 = mainMenuContainer.GetChild(6);
                var selectNewGamePanel = newGameContainer.GetChild(2).GetChild(0);

                StartButton = upper4.GetChild(0); // singleplayer button
                upper4.GetChild(1).SetActive(false); // multiplayer button
                upper4.GetChild(2).SetActive(false); // load game button
                upper4.GetChild(3).SetActive(false); // scenario creator button 
                lower4.GetChild(0).SetActive(false); // leaderboard button

                selectNewGamePanel.GetChild(1).SetActive(false); // outbreak button
                selectNewGamePanel.GetChild(2).SetActive(false); // cure button
                selectNewGamePanel.GetChild(4).SetActive(false); // speedrun button
                selectNewGamePanel.GetChild(5).SetActive(false); // official scenarios button
                selectNewGamePanel.GetChild(6).SetActive(false); // custom scenarios button

                socialPanelBottomRight.GetChild(0).GetChild(1).SetActive(false); // outbreak button #2

                pauseContainer.GetChild(1).SetActive(false); // save
                pauseContainer.GetChild(2).SetActive(false); // load

                mainMenuContainer.AddComponent<APGui>();
                break;
        }
    }

    public override void OnUpdate()
    {
        DiseaseClient.Update();
    }
}

[AttributeUsage(AttributeTargets.Class)]
public class PatchAllAttribute : Attribute;