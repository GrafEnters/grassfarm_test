using System;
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
    
    private int _maxAmount;

    [SerializeField]
    private float _height = 0.65f;

    [SerializeField]
    private float _flyDuration = 1f;

    [SerializeField]
    private TextMeshPro _amountText;

    private int _amount;

    private Vector3 NextPos => _possiblePoses[_amount % _possiblePoses.Count].position +
                               Vector3.up * _height * Mathf.Floor(_amount / _possiblePoses.Count);

    private Stack<BunchView> _bunchPool = new Stack<BunchView>();

    public bool IsFull => _bunchPool.Count >= _maxAmount;

    public void SetMaxAmount(int amount) {
        _maxAmount = amount;
        UpdateAmountText();
        
    }
    
    private void Start() {
        UpdateAmountText();
    }

    public async UniTask Add(Vector3 fromPos) {
        _amount++;
        var added = Instantiate(_bunchPrefab, fromPos, Quaternion.identity, transform);
        added.SetType(GrassType);
        _bunchPool.Push(added);

        added.transform.DORotate(Vector3.up * Random.Range(-20, 20), _flyDuration);
        await FlyToPos(added.gameObject, NextPos);
       
        UpdateAmountText();
    }

    private void UpdateAmountText() {
        _amountText.text = $"{_amount}/{_maxAmount}";
    }

    public async UniTask MoveToBuyer(CashRegisterNPC buyer) {
        if (_bunchPool.Count == 0) {
            return;
        }

        _amount--;
        UpdateAmountText();
        var nextBunch = _bunchPool.Pop();
        buyer.AddGrass(nextBunch.gameObject);
        await FlyToPos(nextBunch.gameObject, buyer.HandsHoldAnchor.position);
    }

    private async UniTask FlyToPos(GameObject added, Vector3 pos) {
        Vector3 startPos = added.transform.position;

        float middleY = Mathf.Max(startPos.y, pos.y) + 5f;

        Sequence seq = DOTween.Sequence().Join(added.transform.DOMoveX(pos.x, _flyDuration).SetEase(Ease.Linear))
            .Join(added.transform.DOMoveZ(pos.z, _flyDuration).SetEase(Ease.Linear))
            .Join(added.transform.DOMoveY(middleY, _flyDuration * 0.5f).SetEase(Ease.OutQuad)).Insert(_flyDuration * 0.5f,
                added.transform.DOMoveY(pos.y, _flyDuration * 0.5f).SetEase(Ease.InQuad));

        await seq.AsyncWaitForCompletion();
    }
}