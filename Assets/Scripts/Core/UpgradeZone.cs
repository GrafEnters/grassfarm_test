using UnityEngine;

public class UpgradeZone : MonoBehaviour {
    [SerializeField]
    private UpgradeType _upgradeType;

    [SerializeField]
    private float _interactionRange = 2f;

    [SerializeField]
    private CostCanvas _costCanvas;

    private int _redCoinCost;
    private int _yellowCoinCost;

    public float InteractionRange => _interactionRange;

    public bool CanAfford => CurrencyManager.Instance.CanAfford(_redCoinCost, _yellowCoinCost);

    private void Start() {
        UpdatePalettesMax();

        _yellowCoinCost = ConfigsManager.Instance.MainGameConfig.YellowCost[_upgradeType];
        _redCoinCost = ConfigsManager.Instance.MainGameConfig.RedCost[_upgradeType];

        _costCanvas.SetCost(_yellowCoinCost, _redCoinCost);
    }

    public void TryUpgrade() {
        if (CurrencyManager.Instance == null)
            return;

        if (!CanAfford) {
            return;
        }

        bool success = false;

        if (_upgradeType == UpgradeType.Sickle) {
            success = UpgradeSickle();
        } else if (_upgradeType == UpgradeType.Inventory) {
            success = UpgradeInventory();
        }

        if (success) {
            CurrencyManager.Instance.TrySpend(_redCoinCost, _yellowCoinCost);
            SaveLoadManager.SaveGame();
        }
    }

    private bool UpgradeSickle() {
        if (SaveLoadManager.CurrentSave == null) return false;

        SaveLoadManager.CurrentSave.SickleLevel++;

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) {
            player.SickleLevel = SaveLoadManager.CurrentSave.SickleLevel;
        }

        return true;
    }

    private bool UpgradeInventory() {
        if (SaveLoadManager.CurrentSave == null) return false;

        SaveLoadManager.CurrentSave.InventoryLevel++;

        UpdatePalettesMax();

        return true;
    }

    private static void UpdatePalettesMax() {
        var palettes = FindObjectsByType<PaletteView>(FindObjectsSortMode.None);
        foreach (var palette in palettes) {
            palette.RecalculateMaxAmount(SaveLoadManager.CurrentSave.InventoryLevel);
        }
    }
}