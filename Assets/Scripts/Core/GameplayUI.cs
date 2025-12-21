using TMPro;
using UnityEngine;

public class GameplayUI : MonoBehaviour {
    [SerializeField]
    private TextMeshProUGUI _redCoinsText;

    [SerializeField]
    private TextMeshProUGUI _yellowCoinsText;

    [SerializeField]
    private Animation _animation;

    [SerializeField]
    private AnimationClip _changeClip, _notEnoughClip;

    private void Start() {
        Subscribe();
        UpdateRedCoins(CurrencyManager.Instance.RedCoins);
        UpdateYellowCoins(CurrencyManager.Instance.YellowCoins);
    }

    private void Subscribe() {
        if (CurrencyManager.Instance != null) {
            CurrencyManager.Instance.OnRedCoinsChanged += UpdateRedCoins;
            CurrencyManager.Instance.OnYellowCoinsChanged += UpdateYellowCoins;
        }

        PlayerController player = FindFirstObjectByType<PlayerController>();
        player.OnEnterZone += CheckUpgradeAffordable;
    }

    private void ShowChange() {
        if (!_animation.isPlaying) {
            _animation.Play(_changeClip.name);
        }
    }

    private void CheckUpgradeAffordable(UpgradeZone upgradeZone) {
        if (!upgradeZone.CanAfford) {
            ShowNotEnough();
        }
    }

    private void ShowNotEnough() {
        _animation.Play(_notEnoughClip.name);
    }

    private void OnDestroy() {
        Unsubscribe();
    }

    private void Unsubscribe() {
        if (CurrencyManager.Instance != null) {
            CurrencyManager.Instance.OnRedCoinsChanged -= UpdateRedCoins;
            CurrencyManager.Instance.OnYellowCoinsChanged -= UpdateYellowCoins;
        }

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) {
            player.OnEnterZone -= CheckUpgradeAffordable;
        }
    }

    private void UpdateRedCoins(int amount) {
        _redCoinsText.text = $"{amount}";
        ShowChange();
    }

    private void UpdateYellowCoins(int amount) {
        _yellowCoinsText.text = $"{amount}";
        ShowChange();
    }
}