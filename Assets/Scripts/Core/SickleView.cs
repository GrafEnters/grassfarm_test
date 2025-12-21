using System;
using System.Collections.Generic;
using UnityEngine;

public class SickleView : MonoBehaviour {
    [field: SerializeField]
    public Transform CuttingPoint { get; set; }

    private readonly Dictionary<GrassType, int> _grassProgress = new Dictionary<GrassType, int>();
    private int _yellowGrassProgress, _redGrassProgress;

    private List<GrassArea> _grassAreas;
    private Action<GrassType> _onCollected;
    private float _sickleRadius;

    public void Init(List<GrassArea> grassAreas, Action<GrassType> onCollected) {
        _grassAreas = grassAreas;
        _onCollected = onCollected;
    }

    public void SetSize(float multiplier, float sickleRadius) {
        transform.localScale = Vector3.one * multiplier;
        _sickleRadius = sickleRadius;
    }

    public void TryCutNearbyGrass() {
        foreach (GrassArea area in _grassAreas) {
            List<GrassTile> nearbyTiles = area.GetNearbyGrassTiles(CuttingPoint.position, _sickleRadius);

            foreach (GrassTile tile in nearbyTiles) {
                if (tile.IsCut) {
                    continue;
                }

                tile.Cut();
                if (!_grassProgress.TryAdd(tile.GrassType, 1)) {
                    _grassProgress[tile.GrassType]++;
                }

                if (_grassProgress[tile.GrassType] >= ConfigsManager.Instance.MainGameConfig.GrassPerBunch) {
                    _grassProgress[tile.GrassType] -= ConfigsManager.Instance.MainGameConfig.GrassPerBunch;
                    _onCollected?.Invoke(tile.GrassType);
                }
            }
        }
    }
}