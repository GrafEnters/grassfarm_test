using TMPro;
using UnityEngine;

public class CostCanvas : MonoBehaviour {
    [SerializeField]
    private TextMeshProUGUI _redCoinsText, _yellowCoinsText;

    public void SetCost(int yellow, int red) {
        _redCoinsText.text = $"{red}";
        _yellowCoinsText.text = $"{yellow}";
    }
}