using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class CashRegisterNPC : MonoBehaviour {
    [field: SerializeField]
    public Transform HandsHoldAnchor { get; set; }

    private bool _isReady = true;
    private bool _isLeaving;
    private GameObject _grassBunch;
    public bool IsReady => _isReady && !_isLeaving;

    public void Init() {
        _isReady = true;
        _isLeaving = false;
    }

    public void MarkAsServed() {
        _isReady = false;
    }

    public async UniTask MoveClose(Vector3 pos, float duration) {
        await transform.DOMove(pos, duration).AsyncWaitForCompletion();
    }

    public void AddGrass(GameObject grassBunch) {
        _grassBunch = grassBunch;
        _grassBunch.transform.SetParent(transform);
    }

    public async UniTask Leave() {
        _isLeaving = true;
        var seq = DOTween.Sequence();

        Vector3 currentRotation = transform.eulerAngles;
        Vector3 targetRotation = currentRotation + new Vector3(0, -90, 0);

        seq.Append(transform.DORotate(targetRotation, 0.2f));

        Vector3 moveDirection = -transform.right;
        Vector3 targetPosition = transform.position + moveDirection * 3f;

        seq.Append(transform.DOMove(targetPosition, 0.3f));
        seq.AppendCallback(DissappearAfterLeft);
        await UniTask.WaitForSeconds(0.2f);
    }

    private void DissappearAfterLeft() {
        gameObject.SetActive(false);
        if (_grassBunch != null) {
            Destroy(_grassBunch.gameObject);
        }
    }
}