using System;
using UnityEngine;

public enum UpgradeType {
    Sickle,
    Inventory
}

public class UpgradeZone : MonoBehaviour {
    [SerializeField]
    private UpgradeType _upgradeType;

    [SerializeField]
    private int _redCoinCost = 10;

    [SerializeField]
    private int _yellowCoinCost = 10;

    [SerializeField]
    private float _interactionRange = 2f;

    [SerializeField]
    private CostCanvas _costCanvas;

    public UpgradeType UpgradeType => _upgradeType;
    public int RedCoinCost => _redCoinCost;
    public int YellowCoinCost => _yellowCoinCost;
    public float InteractionRange => _interactionRange;

    public bool CanAfford => CurrencyManager.Instance.CanAfford(_redCoinCost, _yellowCoinCost);

    private void Start() {
        UpdatePalettesMax();
        _costCanvas.SetCost(_yellowCoinCost, _redCoinCost);
    }

    public bool TryUpgrade() {
        if (CurrencyManager.Instance == null) return false;

        if (!CurrencyManager.Instance.CanAfford(_redCoinCost, _yellowCoinCost)) {
            return false;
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
            return true;
        }

        return false;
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

        SaveLoadManager.CurrentSave.InventoryCapacity += 5;

        UpdatePalettesMax();

        return true;
    }

    private static void UpdatePalettesMax() {
        var palettes = FindObjectsByType<PaletteView>(FindObjectsSortMode.None);
        foreach (var palette in palettes) {
            palette.SetMaxAmount(SaveLoadManager.CurrentSave.InventoryCapacity);
        }
    }
}