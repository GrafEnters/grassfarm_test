using System;

public class CurrencyManager : PreloadableSingleton<CurrencyManager> {
    public int RedCoins => SaveLoadManager.CurrentSave.RedCoins;
    public int YellowCoins => SaveLoadManager.CurrentSave.YellowCoins;

    public Action<int> OnRedCoinsChanged;
    public Action<int> OnYellowCoinsChanged;

    public override int InitPriority => -500;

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

    public bool CanAfford(int redCoins, int yellowCoins) {
        return RedCoins >= redCoins && YellowCoins >= yellowCoins;
    }

    public void TrySpend(int redCoins, int yellowCoins) {
        if (!CanAfford(redCoins, yellowCoins)) {
            return;
        }

        SaveLoadManager.CurrentSave.RedCoins -= redCoins;
        SaveLoadManager.CurrentSave.YellowCoins -= yellowCoins;
        OnRedCoinsChanged?.Invoke(RedCoins);
        OnYellowCoinsChanged?.Invoke(YellowCoins);
        SaveLoadManager.SaveGame();
    }
}