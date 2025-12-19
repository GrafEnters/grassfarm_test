using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour {
    [SerializeField]
    private TextMeshProUGUI _redCoinsText;
    
    [SerializeField]
    private TextMeshProUGUI _yellowCoinsText;
    
    [SerializeField]
    private TextMeshProUGUI _inventoryText;
    
    private void Start() {
        if (CurrencyManager.Instance != null) {
            CurrencyManager.Instance.OnRedCoinsChanged += UpdateRedCoins;
            CurrencyManager.Instance.OnYellowCoinsChanged += UpdateYellowCoins;
            UpdateRedCoins(CurrencyManager.Instance.RedCoins);
            UpdateYellowCoins(CurrencyManager.Instance.YellowCoins);
        }
        
        InvokeRepeating(nameof(UpdateInventory), 0f, 0.1f);
    }
    
    private void OnDestroy() {
        if (CurrencyManager.Instance != null) {
            CurrencyManager.Instance.OnRedCoinsChanged -= UpdateRedCoins;
            CurrencyManager.Instance.OnYellowCoinsChanged -= UpdateYellowCoins;
        }
    }
    
    private void UpdateRedCoins(int amount) {
        if (_redCoinsText != null) {
            _redCoinsText.text = $"Red: {amount}";
        }
    }
    
    private void UpdateYellowCoins(int amount) {
        if (_yellowCoinsText != null) {
            _yellowCoinsText.text = $"Yellow: {amount}";
        }
    }
    
    private void UpdateInventory() {
        if (_inventoryText != null) {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null && player.Inventory != null) {
                _inventoryText.text = $"Inventory: {player.Inventory.Count}/{player.Inventory.Capacity}";
            }
        }
    }
}

