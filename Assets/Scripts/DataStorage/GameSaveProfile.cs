using System;

[Serializable]
public class GameSaveProfile {
    public string Nickname = "Player";
    public string SavedDate;
    
    public int RedCoins;
    public int YellowCoins;
    
    public int SickleLevel = 1;
    public int InventoryCapacity = 10;
}