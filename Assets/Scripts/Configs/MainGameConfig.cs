using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(fileName = "MainGameConfig", menuName = "Scriptable Objects/MainGameConfig")]
public class MainGameConfig : ScriptableObject {
    [Header("Player")]
    public float MoveSpeed;

    public float InteractRange;

    [Header("Upgrades")]
    public float TimeToUpgrade;

    public float BaseSickleRadius;
    public float SickleSizePerLevel;

    public SerializedDictionary<UpgradeType, int> YellowCost;
    public SerializedDictionary<UpgradeType, int> RedCost;

    public int PalleteBaseSize = 10;
    public int PalleteSizePerUpgrade = 5;

    [Header("Grass")]
    public SerializedDictionary<GrassType, float> RegrowTime;

    public int GrassPerBunch = 10;

    [Header("Animations")]
    public float BunchAddDuration;

    public float BunchSellDuration;
}