using System.Collections.Generic;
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
    private List<PaletteView> _palettes;
    public float InteractionRange => _interactionRange;

    public bool CanAfford => CurrencyManager.Instance.CanAfford(_redCoinCost, _yellowCoinCost);

    public void Init(List<PaletteView> palettes) {
        _palettes = palettes;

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

        CurrencyManager.Instance.Spend(_redCoinCost, _yellowCoinCost);
        if (_upgradeType == UpgradeType.Sickle) {
            UpgradeSickle();
        } else if (_upgradeType == UpgradeType.Inventory) {
            UpgradeInventory();
        }
    }

    private void UpgradeSickle() {
        SaveLoadManager.CurrentSave.SickleLevel++;
        SaveLoadManager.SaveGame();
    }

    private void UpgradeInventory() {
        SaveLoadManager.CurrentSave.InventoryLevel++;
        UpdatePalettesMax();
        SaveLoadManager.SaveGame();
    }

    private void UpdatePalettesMax() {
        foreach (var palette in _palettes) {
            palette.RecalculateMaxAmount(SaveLoadManager.CurrentSave.InventoryLevel);
        }
    }
}