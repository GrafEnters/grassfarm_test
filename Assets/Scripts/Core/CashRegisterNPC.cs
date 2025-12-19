using DG.Tweening;
using UnityEngine;

public class CashRegisterNPC : MonoBehaviour {
    private bool _isReady = true;
    private bool _isLeaving;

    public bool IsReady => _isReady && !_isLeaving;

    public void Init() {
        _isReady = true;
        _isLeaving = false;
    }

    public void MarkAsServed() {
        _isReady = false;
    }

    public void MoveClose(Vector3 pos, float duration) {
        transform.DOMove(pos, duration);
    }

    public void Leave() {
        _isLeaving = true;
        var seq = DOTween.Sequence();

        Vector3 currentRotation = transform.eulerAngles;
        Vector3 targetRotation = currentRotation + new Vector3(0, 90, 0);

        seq.Append(transform.DORotate(targetRotation, 0.2f));

        Vector3 moveDirection = transform.right;
        Vector3 targetPosition = transform.position + moveDirection * 3f;

        seq.Append(transform.DOMove(targetPosition, 0.3f));
        seq.AppendCallback(() => gameObject.SetActive(false));
    }
}