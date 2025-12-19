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
    
    public UpgradeType UpgradeType => _upgradeType;
    public int RedCoinCost => _redCoinCost;
    public int YellowCoinCost => _yellowCoinCost;
    public float InteractionRange => _interactionRange;
    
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
        
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) {
            player.Inventory.Capacity = SaveLoadManager.CurrentSave.InventoryCapacity;
        }
        
        return true;
    }
}

