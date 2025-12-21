using UnityEngine;

public class GrassTile : MonoBehaviour {
    [SerializeField]
    private GrassType _grassType;

    private float _regrowTime;

    [SerializeField]
    private AnimationCurve _growCurve;

    private bool _isCut = false;
    private float _regrowTimer;

    public GrassType GrassType => _grassType;
    public bool IsCut => _isCut;

    public void Init(GrassType grassType) {
        _grassType = grassType;
        _regrowTime = ConfigsManager.Instance.MainGameConfig.RegrowTime[_grassType];
    }

    public void Cut() {
        if (_isCut) return;

        _isCut = true;
        _regrowTimer = _regrowTime;

        ChangeHeight(0);
    }

    private void ChangeHeight(float heightPercent) {
        var vec = transform.localScale;
        vec.y = heightPercent;
        transform.localScale = vec;
    }

    private void Update() {
        if (_isCut) {
            _regrowTimer -= Time.deltaTime;
            ChangeHeight(_growCurve.Evaluate(1 - _regrowTimer / _regrowTime));
            if (_regrowTimer <= 0f) {
                _isCut = false;
            }
        }
    }
}