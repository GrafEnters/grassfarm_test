using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    [SerializeField]
    private CharacterController _characterController;

    [SerializeField]
    private PlayerAnimator _playerAnimator;

    [SerializeField]
    private SickleView _sickleView;

    [SerializeField]
    private InteractCanvas _interactCanvas;

    [SerializeField]
    private PlayerInventory _inventory;

    public Action<UpgradeZone> OnEnterZone;
    public int SickleLevel { get; set; } = 0;

    private float _upgradeProgress;
    private Vector2 _moveInput;

    private List<GrassArea> _grassAreas = new List<GrassArea>();
    private CashRegister _nearbyCashRegister;
    private UpgradeZone _nearbyUpgradeZone;

    private float _sellCooldown;

    private MainGameConfig Config => ConfigsManager.Instance.MainGameConfig;
    private float SickleRadius => Config.BaseSickleRadius * SickleLevelMultiplier;

    private float SickleLevelMultiplier => 1 + SickleLevel * Config.SickleSizePerLevel;

    private void Start() {
        _grassAreas.AddRange(FindObjectsByType<GrassArea>(FindObjectsSortMode.None));
        LoadPlayerData();

        _sickleView.Init(_grassAreas, _inventory.TryAddItem);
        var palettes = FindObjectsByType<PaletteView>(FindObjectsSortMode.None).ToList();

        _inventory.Init(palettes);
    }

    private void LoadPlayerData() {
        if (SaveLoadManager.CurrentSave != null) {
            SickleLevel = SaveLoadManager.CurrentSave.SickleLevel;
        }
    }

    private void Update() {
        ReadInput();

        Vector3 moveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y);
        bool isMoving = moveDirection.magnitude > 0.1f;
        _characterController.Move(moveDirection * Config.MoveSpeed * Time.deltaTime);

        if (moveDirection.magnitude > 0.1f) {
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }

        if (_nearbyUpgradeZone != null) {
            if (_nearbyUpgradeZone.CanAfford) {
                _upgradeProgress += Time.deltaTime;

                if (_upgradeProgress >= Config.TimeToUpgrade) {
                    _nearbyUpgradeZone.TryUpgrade();
                    _upgradeProgress = 0;
                }

                _interactCanvas.SetPercent(_upgradeProgress / Config.TimeToUpgrade);
            }
        } else {
            _upgradeProgress = 0;
            _interactCanvas.SetPercent(_upgradeProgress / Config.TimeToUpgrade);
        }

        if (_nearbyCashRegister != null) {
            TrySell();
        }

        CheckNearbyCashRegister();
        CheckNearbyUpgradeZone();
        _playerAnimator.ChangeSpeedPercent(isMoving ? 1 : 0);

        bool isSickleActive = _grassAreas.Any(ga => Vector3.Distance(transform.position, ga.transform.position) <= ga.Radius * 1.5f);
        _sickleView.gameObject.SetActive(isSickleActive);
        if (isSickleActive) {
            _sickleView.SetSize(SickleLevelMultiplier, SickleRadius);
            _sickleView.TryCutNearbyGrass();
        }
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
            if (distance <= Config.InteractRange) {
                _nearbyCashRegister = cashRegister;
                break;
            }
        }
    }

    private void CheckNearbyUpgradeZone() {
        UpgradeZone[] upgradeZones = FindObjectsByType<UpgradeZone>(FindObjectsSortMode.None);
        bool isInside = false;

        foreach (UpgradeZone upgradeZone in upgradeZones) {
            float distance = Vector3.Distance(transform.position, upgradeZone.transform.position);
            if (distance <= upgradeZone.InteractionRange) {
                if (upgradeZone != _nearbyUpgradeZone) {
                    _nearbyUpgradeZone = upgradeZone;
                    OnEnterZone?.Invoke(_nearbyUpgradeZone);
                }

                isInside = true;
                break;
            }
        }

        if (!isInside) {
            _nearbyUpgradeZone = null;
        }
    }

    private void TrySell() {
        if (_inventory.Count <= 0) {
            return;
        }

        if (_nearbyCashRegister.TrySellGrass(_inventory)) {
            _sellCooldown = 0;
        }
    }

    public void OnDrawGizmosSelected() {
        if (_sickleView?.CuttingPoint) {
            Gizmos.DrawWireSphere(_sickleView.CuttingPoint.position, SickleRadius);
        }
    }
}