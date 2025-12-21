using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(PlayerMovementController))]
public class PlayerController : MonoBehaviour {
    [SerializeField]
    private SickleView _sickleView;

    [SerializeField]
    private InteractCanvas _interactCanvas;

    private PlayerInventory _inventory = new();

    public Action<UpgradeZone> OnEnterZone;
    public int SickleLevel => SaveLoadManager.CurrentSave.SickleLevel;

    private float _upgradeProgress;

    private List<GrassArea> _grassAreas;
    private CashRegister _cashRegister;
    private List<UpgradeZone> _upgradeZones;

    private CashRegister _nearbyCashRegister;
    private UpgradeZone _nearbyUpgradeZone;

    private MainGameConfig Config => ConfigsManager.Instance.MainGameConfig;
    private float SickleRadius => Config.BaseSickleRadius * SickleLevelMultiplier;

    private float SickleLevelMultiplier => 1 + SickleLevel * Config.SickleSizePerLevel;

    public void Init(List<GrassArea> grassAreas, List<UpgradeZone> upgradeZones, CashRegister cashRegister, List<PaletteView> palettes) {
        _grassAreas = grassAreas;
        _upgradeZones = upgradeZones;
        _cashRegister = cashRegister;

        _sickleView.Init(_grassAreas, _inventory.TryAddItem);
        _inventory.Init(transform, palettes);
    }

    private void Update() {
        CheckNearbyCashRegister();
        CheckNearbyUpgradeZone();

        HandleUpgrading();
        HandleSelling();
        HandleSickle();
    }

    private void CheckNearbyCashRegister() {
        _nearbyCashRegister = null;

        float distance = Vector3.Distance(transform.position, _cashRegister.transform.position);
        if (distance <= Config.InteractRange) {
            _nearbyCashRegister = _cashRegister;
        }
    }

    private void CheckNearbyUpgradeZone() {
        bool isInside = false;

        foreach (UpgradeZone upgradeZone in _upgradeZones) {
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

    private void HandleUpgrading() {
        if (_nearbyUpgradeZone != null) {
            if (!_nearbyUpgradeZone.CanAfford) {
                return;
            }

            _upgradeProgress += Time.deltaTime;

            if (_upgradeProgress >= Config.TimeToUpgrade) {
                _nearbyUpgradeZone.TryUpgrade();
                _upgradeProgress = 0;
            }
        } else {
            _upgradeProgress = 0;
        }

        _interactCanvas.SetPercent(_upgradeProgress / Config.TimeToUpgrade);
    }

    private void HandleSelling() {
        if (_nearbyCashRegister == null || _inventory.Count <= 0) {
            return;
        }

        _nearbyCashRegister.TrySellGrass(_inventory);
    }

    private void HandleSickle() {
        bool isSickleActive = _grassAreas.Any(ga => Vector3.Distance(transform.position, ga.transform.position) <= ga.Radius * 1.5f);
        _sickleView.gameObject.SetActive(isSickleActive);
        if (isSickleActive) {
            _sickleView.SetSize(SickleLevelMultiplier, SickleRadius);
            _sickleView.TryCutNearbyGrass();
        }
    }

    public void OnDrawGizmosSelected() {
        if (ConfigsManager.Instance != null && _sickleView?.CuttingPoint) {
            Gizmos.DrawWireSphere(_sickleView.CuttingPoint.position, SickleRadius);
        }
    }
}