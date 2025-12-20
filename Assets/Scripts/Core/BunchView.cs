using AYellowpaper.SerializedCollections;
using UnityEngine;

public class BunchView : MonoBehaviour {
    [SerializeField]
    private MeshRenderer _meshRenderer;

    [SerializeField]
    private SerializedDictionary<GrassType, Material> _materialsD;

    public void SetType(GrassType grassType) {
        _meshRenderer.material = _materialsD[grassType];
    }
}