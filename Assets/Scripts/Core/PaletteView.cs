using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class PaletteView : MonoBehaviour {
    [field: SerializeField]
    public GrassType GrassType { get; set; }

    [SerializeField]
    private List<Transform> _possiblePoses;

    [SerializeField]
    private BunchView _bunchPrefab;

    [SerializeField]
    private float _height = 0.65f;

    [SerializeField]
    private TextMeshPro _amountText;

    public int Amount { get; private set; }
    private int _maxAmount;
    private Stack<BunchView> _bunchPool = new();

    private Vector3 NextPos => _possiblePoses[Amount % _possiblePoses.Count].position +
                               Vector3.up * _height * Mathf.Floor((Amount+0f) / _possiblePoses.Count);

    public bool IsFull => _bunchPool.Count >= _maxAmount;

    public void Init() {
        RecalculateMaxAmount(SaveLoadManager.CurrentSave.InventoryLevel);
    }

    public void RecalculateMaxAmount(int inventoryLevel) {
        _maxAmount = ConfigsManager.Instance.MainGameConfig.PalleteBaseSize +
                     inventoryLevel * ConfigsManager.Instance.MainGameConfig.PalleteSizePerUpgrade;
        UpdateAmountText();
    }

    public async UniTask Add(Vector3 fromPos) {
        Amount++;
        var added = Instantiate(_bunchPrefab, fromPos, Quaternion.identity, transform);
        added.SetType(GrassType);
        _bunchPool.Push(added);

        added.transform.DORotate(Vector3.up * Random.Range(-20, 20), ConfigsManager.Instance.MainGameConfig.BunchAddDuration);
        await FlyToPos(added.gameObject, NextPos, ConfigsManager.Instance.MainGameConfig.BunchAddDuration);

        UpdateAmountText();
    }

    private void UpdateAmountText() {
        _amountText.text = $"{Amount}/{_maxAmount}";
    }

    public async UniTask MoveToBuyer(CashRegisterNpc buyer) {
        if (_bunchPool.Count == 0) {
            return;
        }

        Amount--;
        UpdateAmountText();
        var nextBunch = _bunchPool.Pop();
        buyer.AddGrass(nextBunch.gameObject);
        await FlyToPos(nextBunch.gameObject, buyer.HandsHoldAnchor.position, ConfigsManager.Instance.MainGameConfig.BunchSellDuration);
    }

    private async UniTask FlyToPos(GameObject added, Vector3 pos, float duration) {
        Vector3 startPos = added.transform.position;

        float middleY = Mathf.Max(startPos.y, pos.y) + 5f;
        Sequence seq = DOTween.Sequence().Join(added.transform.DOMoveX(pos.x, duration).SetEase(Ease.Linear))
            .Join(added.transform.DOMoveZ(pos.z, duration).SetEase(Ease.Linear))
            .Join(added.transform.DOMoveY(middleY, duration * 0.5f).SetEase(Ease.OutQuad)).Insert(duration * 0.5f,
                added.transform.DOMoveY(pos.y, duration * 0.5f).SetEase(Ease.InQuad));

        await seq.AsyncWaitForCompletion();
    }
}