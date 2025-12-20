using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    [SerializeField]
    private CharacterController _characterController;

    [SerializeField]
    private float _moveSpeed = 5f;

    [SerializeField]
    private float _baseSickleRadius = 1f;

    [SerializeField]
    private float _interactionRange = 2f;

    [SerializeField]
    private PlayerAnimator _playerAnimator;

    private Vector2 _moveInput;
    private PlayerInventory _inventory;
    private List<GrassArea> _grassAreas = new List<GrassArea>();
    private CashRegister _nearbyCashRegister;
    private UpgradeZone _nearbyUpgradeZone;

    [SerializeField]
    private float _sellCooldownMax = 0.2f;

    private float _sellCooldown;
    public int SickleLevel { get; set; } = 1;
    public PlayerInventory Inventory => _inventory;

    private float SickleRadius => _baseSickleRadius * SickleLevel;

    private void Awake() {
        _inventory = GetComponent<PlayerInventory>();
        if (_inventory == null) {
            _inventory = gameObject.AddComponent<PlayerInventory>();
        }
    }

    private void Start() {
        _grassAreas.AddRange(FindObjectsByType<GrassArea>(FindObjectsSortMode.None));
        LoadPlayerData();
    }

    private void LoadPlayerData() {
        if (SaveLoadManager.CurrentSave != null) {
            SickleLevel = SaveLoadManager.CurrentSave.SickleLevel;
            _inventory.Capacity = SaveLoadManager.CurrentSave.InventoryCapacity;
        }
    }

    private void Update() {
        ReadInput();

        Vector3 moveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y);
        bool isMoving = moveDirection.magnitude > 0.1f;
        _characterController.Move(moveDirection * _moveSpeed * Time.deltaTime);

        if (moveDirection.magnitude > 0.1f) {
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }

        if (Input.GetKey(KeyCode.E) && _nearbyUpgradeZone != null) {
            _nearbyUpgradeZone.TryUpgrade();
        }

        RechargeSellCooldown();
        if (_nearbyCashRegister != null) {
            TrySellWithCooldown();
        }

        CutNearbyGrass();
        CheckNearbyCashRegister();
        CheckNearbyUpgradeZone();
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

    private void CheckNearbyCashRegister() {
        CashRegister[] cashRegisters = FindObjectsByType<CashRegister>(FindObjectsSortMode.None);
        _nearbyCashRegister = null;

        foreach (CashRegister cashRegister in cashRegisters) {
            float distance = Vector3.Distance(transform.position, cashRegister.transform.position);
            if (distance <= _interactionRange) {
                _nearbyCashRegister = cashRegister;
                break;
            }
        }
    }

    private void CheckNearbyUpgradeZone() {
        UpgradeZone[] upgradeZones = FindObjectsByType<UpgradeZone>(FindObjectsSortMode.None);
        _nearbyUpgradeZone = null;

        foreach (UpgradeZone upgradeZone in upgradeZones) {
            float distance = Vector3.Distance(transform.position, upgradeZone.transform.position);
            if (distance <= upgradeZone.InteractionRange) {
                _nearbyUpgradeZone = upgradeZone;
                break;
            }
        }
    }

    private void RechargeSellCooldown() {
        if (_sellCooldown < _sellCooldownMax) {
            _sellCooldown += Time.deltaTime;
        }
    }

    private void TrySellWithCooldown() {
        if (_sellCooldown < _sellCooldownMax) {
            return;
        }

        _sellCooldown = 0;
        if (_inventory.Count > 0) {
            if (_nearbyCashRegister.TrySellGrass(_inventory, out int redCoins, out int yellowCoins)) {
                CurrencyManager.Instance.AddRedCoins(redCoins);
                CurrencyManager.Instance.AddYellowCoins(yellowCoins);
            }
        }
    }

    private void CutNearbyGrass() {
        foreach (GrassArea area in _grassAreas) {
            List<GrassTile> nearbyTiles = area.GetNearbyGrassTiles(transform.position, SickleRadius);

            foreach (GrassTile tile in nearbyTiles) {
                if (!_inventory.IsFull && !tile.IsCut) {
                    tile.Cut();
                    _inventory.TryAddItem(tile.GrassType);
                }
            }
        }
    }
}