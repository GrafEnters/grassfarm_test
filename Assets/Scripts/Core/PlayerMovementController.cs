using UnityEngine;

public class PlayerMovementController : MonoBehaviour {
    [SerializeField]
    private CharacterController _characterController;

    [SerializeField]
    private PlayerAnimator _playerAnimator;

    private float _upgradeProgress;
    private Vector2 _moveInput;

    private MainGameConfig Config => ConfigsManager.Instance.MainGameConfig;

    private void Update() {
        ReadInput();
        bool isMoving = HandleMovement();
        _playerAnimator.ChangeSpeedPercent(isMoving ? 1 : 0);
    }

    private void ReadInput() {
        _moveInput = Vector2.zero;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) {
            _moveInput.y += 1f;
        }

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) {
            _moveInput.y -= 1f;
        }

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) {
            _moveInput.x -= 1f;
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) {
            _moveInput.x += 1f;
        }

        _moveInput = Vector2.ClampMagnitude(_moveInput, 1f);
    }

    private bool HandleMovement() {
        Vector3 moveDirection = new(_moveInput.x, 0f, _moveInput.y);
        bool isMoving = moveDirection.magnitude > 0.1f;
        _characterController.Move(moveDirection * Config.MoveSpeed * Time.deltaTime);

        if (moveDirection.magnitude > 0.1f) {
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }

        return isMoving;
    }
}