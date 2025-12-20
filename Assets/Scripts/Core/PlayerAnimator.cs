using UnityEngine;

public class PlayerAnimator : MonoBehaviour {
    private static readonly int MovingSpeed = Animator.StringToHash("MovingSpeed");

    [SerializeField]
    private Animator _animator;

    public void ChangeSpeedPercent(float percent) {
        _animator.SetFloat(MovingSpeed, percent);
    }
}