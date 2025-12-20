using TMPro;
using UnityEngine;

public class GameplayUI : MonoBehaviour {
    [SerializeField]
    private TextMeshProUGUI _redCoinsText;

    [SerializeField]
    private TextMeshProUGUI _yellowCoinsText;

    private void Start() {
        if (CurrencyManager.Instance != null) {
            CurrencyManager.Instance.OnRedCoinsChanged += UpdateRedCoins;
            CurrencyManager.Instance.OnYellowCoinsChanged += UpdateYellowCoins;
            UpdateRedCoins(CurrencyManager.Instance.RedCoins);
            UpdateYellowCoins(CurrencyManager.Instance.YellowCoins);
        }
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
}