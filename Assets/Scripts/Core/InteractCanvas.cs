using UnityEngine;
using UnityEngine.UI;

public class InteractCanvas : MonoBehaviour {
    [SerializeField]
    private Image _circleImage;

    public void SetPercent(float percent) {
        _circleImage.fillAmount = percent;
    }

    private void LateUpdate() {
        transform.forward = Camera.main.transform.forward;
    }
}