using UnityEngine;
using ZhukovskyGamesPlugin;

public class CurrencyManager : PreloadableSingleton<CurrencyManager> {
    public int RedCoins => SaveLoadManager.CurrentSave.RedCoins;
    public int YellowCoins => SaveLoadManager.CurrentSave.YellowCoins;

    public System.Action<int> OnRedCoinsChanged;
    public System.Action<int> OnYellowCoinsChanged;

    public override int InitPriority => -500;

    protected override void OnFirstInit() { }

    public void AddRedCoins(int amount) {
        SaveLoadManager.CurrentSave.RedCoins += amount;
        OnRedCoinsChanged?.Invoke(RedCoins);
        SaveLoadManager.SaveGame();
    }

    public void AddYellowCoins(int amount) {
        SaveLoadManager.CurrentSave.YellowCoins += amount;
        OnYellowCoinsChanged?.Invoke(YellowCoins);
        SaveLoadManager.SaveGame();
    }

    public bool TrySpendRedCoins(int amount) {
        if (RedCoins < amount) {
            return false;
        }

        SaveLoadManager.CurrentSave.RedCoins -= amount;
        OnRedCoinsChanged?.Invoke(RedCoins);
        SaveLoadManager.SaveGame();
        return true;

    }

    public bool TrySpendYellowCoins(int amount) {
        if (YellowCoins < amount) {
            return false;
        }

        SaveLoadManager.CurrentSave.YellowCoins -= amount;
        OnYellowCoinsChanged?.Invoke(YellowCoins);
        SaveLoadManager.SaveGame();
        return true;

    }

    public bool CanAfford(int redCoins, int yellowCoins) {
        return RedCoins >= redCoins && YellowCoins >= yellowCoins;
    }

    public bool TrySpend(int redCoins, int yellowCoins) {
        if (!CanAfford(redCoins, yellowCoins)) {
            return false;
        }

        SaveLoadManager.CurrentSave.RedCoins -= redCoins;
        SaveLoadManager.CurrentSave.YellowCoins -= yellowCoins;
        OnRedCoinsChanged?.Invoke(RedCoins);
        OnYellowCoinsChanged?.Invoke(YellowCoins);
        SaveLoadManager.SaveGame();
        return true;

    }
}