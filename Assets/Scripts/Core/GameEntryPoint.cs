using System.Collections.Generic;
using UnityEngine;

public class GameEntryPoint : MonoBehaviour {
    [SerializeField]
    private PlayerController _playerController;

    [SerializeField]
    private CashRegister _cashRegister;

    [SerializeField]
    private List<UpgradeZone> _upgradeZones;

    [SerializeField]
    private List<GrassArea> _grassAreas;

    [SerializeField]
    private List<PaletteView> _palettes;

    [SerializeField]
    private GameplayUI _ui;

    private void Start() {
        _cashRegister.Init();
        _playerController.Init(_grassAreas, _upgradeZones, _cashRegister, _palettes);
        _ui.Init();
        foreach (var palette in _palettes) {
            palette.Init();
        }

        foreach (var upgradeZone in _upgradeZones) {
            upgradeZone.Init(_palettes);
        }

        foreach (var grassArea in _grassAreas) {
            grassArea.GenerateGrass();
        }
    }
}