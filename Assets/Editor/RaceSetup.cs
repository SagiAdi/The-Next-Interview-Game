using Fusion;
using UnityEditor;
using UnityEngine;

// Menu: Tools > Next Interview > Create Race
// Creates the two network prefabs of the race and its settings asset. It is safe to run it again.
public static class RaceSetup
{
    private const string PlayerPrefabPath = "Assets/Prefabs/RacePlayer.prefab";
    private const string StatePrefabPath = "Assets/Prefabs/RaceState.prefab";
    private const string SettingsPath = "Assets/Resources/RaceSettings.asset";
    private const string LevelPath = "Assets/Resources/Levels/Level_1_Easy.asset";
    private const string PlayerSheetPath = "Assets/Art/Characters/player.png";

    private static readonly Color RivalColor = new Color(1f, 0.55f, 0.45f);

    [MenuItem("Tools/Next Interview/Create Race")]
    public static void Create()
    {
        // The player: his character on the screen of the rival. It disappears when he leaves the room.
        var player = new GameObject("RacePlayer");
        var spriteRenderer = player.AddComponent<SpriteRenderer>();
        spriteRenderer.color = RivalColor;
        spriteRenderer.sortingOrder = 2;
        SetupWizard.AddAnimator(player, PlayerSheetPath, false);
        AddNetworkObject(player, NetworkObjectFlags.DestroyWhenStateAuthorityLeaves);
        player.AddComponent<NetworkTransform>();
        player.AddComponent<RacePlayer>();
        SetupWizard.SavePrefab(player, PlayerPrefabPath);

        // The shared state: it always belongs to the master client, and moves to the other player when he leaves.
        var state = new GameObject("RaceState");
        AddNetworkObject(state, NetworkObjectFlags.MasterClientObject);
        state.AddComponent<RaceState>();
        SetupWizard.SavePrefab(state, StatePrefabPath);

        var settings = SetupWizard.LoadOrCreate<RaceSettings>(SettingsPath);
        settings.level = AssetDatabase.LoadAssetAtPath<LevelData>(LevelPath);
        settings.playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath).GetComponent<NetworkObject>();
        settings.statePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(StatePrefabPath).GetComponent<NetworkObject>();
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        Debug.Log("The race is ready: " + SettingsPath);
    }

    private static void AddNetworkObject(GameObject go, NetworkObjectFlags flags)
    {
        var networkObject = go.AddComponent<NetworkObject>();
        networkObject.Flags = flags.SetCurrentVersion();
    }
}
