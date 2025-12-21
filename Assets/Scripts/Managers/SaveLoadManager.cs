using UnityEngine;
using Random = UnityEngine.Random;

public class SaveLoadManager : PreloadableSingleton<SaveLoadManager> {
    public static GameSaveProfile CurrentSave;
    private static bool _needToSave;

    public override int InitPriority => -1000;

    public static void SaveGame() {
        _needToSave = true;
    }

    private static void RewriteGameSavedData() {
        string jsonData = JsonUtility.ToJson(CurrentSave, false);
        PlayerPrefs.SetString("saveProfile", jsonData);
    }

    private void LateUpdate() {
        if (!_needToSave) {
            return;
        }

        _needToSave = false;
        RewriteGameSavedData();
    }

    public static void LoadGame() {
        if (PlayerPrefs.HasKey("saveProfile")) {
            string jsonData = PlayerPrefs.GetString("saveProfile");

            CurrentSave = JsonUtility.FromJson<GameSaveProfile>(jsonData);
            TryUpdateSave();
        } else {
            GenerateGame();
            Debug.Log("Generating finished. Saving started");
            RewriteGameSavedData();
            Debug.Log("New profile is saved");
        }
    }

    private static void TryUpdateSave() {
        if (string.IsNullOrEmpty(CurrentSave.Nickname)) {
            CurrentSave.Nickname = "Farmer #" + Random.Range(999, 10000);
        }
    }

    private static void GenerateGame() {
        CurrentSave = new GameSaveProfile() {
            Nickname = "Farmer #" + Random.Range(999, 10000),
            RedCoins = 0,
            YellowCoins = 0,
            SickleLevel = 0,
            InventoryLevel = 0
        };
    }
}