using UnityEngine;
using UnityEngine.UI;

public class InteractCanvas : MonoBehaviour {
    [SerializeField]
    private Image _circleImage;

    private Camera _camera;

    public void SetPercent(float percent) {
        _circleImage.fillAmount = percent;
    }

    private void LateUpdate() {
        if (_camera == null) {
            _camera = Camera.main;
        }

        transform.forward = _camera.transform.forward;
    }
}