using System.Collections.Generic;
using UnityEngine;

public class GrassArea : MonoBehaviour {
    [SerializeField]
    private GrassType _grassType;

    [SerializeField]
    private float _tileSize = 1f;

    [SerializeField]
    private int _tilesPerSide = 10;

    [SerializeField]
    private GrassTile _yellowGrassPrefab, _redGrassPrefab;

    private List<GrassTile> _grassTiles = new List<GrassTile>();

    public float Radius => _tileSize * _tilesPerSide / 2f;

    private void Start() {
        GenerateGrass();
    }

    private void GenerateGrass() {
        float halfSize = (_tilesPerSide * _tileSize) / 2f;
        Vector3 startPos = transform.position - new Vector3(halfSize, 0f, halfSize);

        for (int x = 0; x < _tilesPerSide; x++) {
            for (int z = 0; z < _tilesPerSide; z++) {
                Vector3 tilePos = startPos + new Vector3(x * _tileSize, 0f, z * _tileSize);
                var randomRot = Random.insideUnitSphere;
                randomRot.y = 0;
                var grass = Instantiate(_grassType == GrassType.Yellow ? _yellowGrassPrefab : _redGrassPrefab, tilePos, GetGrassRotation(),
                    transform);
                grass.Init(_grassType);
                _grassTiles.Add(grass);
            }
        }
    }

    private Quaternion GetGrassRotation() {
        var randomRot = Random.insideUnitSphere;
        randomRot.y = 0;
        return Quaternion.LookRotation(randomRot, Vector3.up);
    }

    public List<GrassTile> GetNearbyGrassTiles(Vector3 position, float radius) {
        position.y = _grassTiles[0].transform.position.y;
        List<GrassTile> nearbyTiles = new List<GrassTile>();

        foreach (GrassTile tile in _grassTiles) {
            if (tile.IsCut) continue;

            float distance = Vector3.Distance(position, tile.transform.position);
            if (distance <= radius) {
                nearbyTiles.Add(tile);
            }
        }

        return nearbyTiles;
    }
}