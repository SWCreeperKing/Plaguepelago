using Archipelago.MultiClient.Net.Enums;
using CreepyUtil.Archipelago;
using CreepyUtil.Archipelago.ApClient;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace Plaguepelago.Archipelago;

public static class DiseaseClient
{
    public static Dictionary<int, string> DifficultyIdToName = new()
    {
        [0] = "Casual",
        [1] = "Normal",
        [2] = "Brutal",
        [3] = "Mega Brutal",
    };
    
    public static Dictionary<Disease.EDiseaseType, string> DiseaseIdToName;
    public static ApClient Client = new(new TimeSpan(0, 1, 0));
    public static ApData Data = new();
    public static List<string> Items = [];
    public static long VictoriesNeeded;
    public static HashSet<string> Victories;

    public static void Init()
    {
        if (File.Exists("ApConnection.json"))
        {
            Data = JsonConvert.DeserializeObject<ApData>(File.ReadAllText("ApConnection.json").Replace("\r", ""));
        }

        Client.OnConnectionLost += () =>
        {
            // if (Core.Scene is "Game") GameUI.Instance.IngameMenuReturnToTitle();
            Core.Log.Error("Lost Connection to Ap");
            Items.Clear();
        };

        Client.OnConnectionEvent += _ =>
        {
            try
            {
                Items.Clear();
                VictoriesNeeded = (long)Client.SlotData["victories_needed"];

                Victories = Client.GetFromStorage("victories", def: (HashSet<string>)[]);
                // var vics = Client.GetFromStorage("victories", def: (string[])[]);
            }
            catch (Exception e)
            {
                Core.Log.Error(e);
            }
        };
        Client.OnConnectionErrorReceived += (e, _) => Core.Log.Error(e);
        Client.OnErrorReceived += e => Core.Log.Error(e);
    }

    [CanBeNull]
    public static string[] TryConnect(string addressPort, string password, string slotName)
    {
        var addressSplit = addressPort.Split(':');

        if (addressSplit.Length != 2) return ["Address Field is incorrect"];
        if (!int.TryParse(addressSplit[1], out var port)) return ["Port is incorrect"];

        var login = new LoginInfo(port, slotName, addressSplit[0], password);

        return Client.TryConnect(login, "Plague Inc", ItemsHandlingFlags.AllItems);
    }

    public static void SaveFile() => File.WriteAllText("ApConnection.json", JsonConvert.SerializeObject(Data));

    public static void Update()
    {
        try
        {
            if (Client is null) return;
            Client.UpdateConnection();

            if (!Client.IsConnected) return;

            var items = Client.GetOutstandingItems();
            if (items is null || items.Length == 0) return;
            Items.AddRange(items.Select(item => item.ItemName).Where(item => item is not "A Sickly Sensation"));
            Core.Log.Msg($"Recieved: [{string.Join(", ", items.Select(item => item.ItemName).Where(item => item is not "A Sickly Sensation"))}]");
        }
        catch (Exception e) { Core.Log.Error(e); }
    }
}