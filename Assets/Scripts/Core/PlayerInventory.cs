using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerInventory : MonoBehaviour {
    private List<GrassType> _items = new List<GrassType>();

    public int Capacity { get; set; } = 10;
    public int Count => _items.Count;
    public bool IsFull => _items.Count >= Capacity;

    private List<PaletteView> _palettes = new();

    public void Init(List<PaletteView> palettes) {
        _palettes = palettes;
    }

    public void TryAddItem(GrassType grassType) {
        if (IsFull) {
            return;
        }

        _items.Add(grassType);
        var palette = _palettes.First(p => p.GrassType == grassType);
        palette.Add(transform.position);
    }

    public GrassType? NextItem() => _items.Count == 0 ? null : _items[0];

    public async UniTask RemoveItem(CashRegisterNPC buyer) {
        var grass = _items[0];
        _items.RemoveAt(0);
        var palette = _palettes.First(p => p.GrassType == grass);
        await palette.MoveToBuyer(buyer);
    }

    public List<GrassType> GetAllItems() {
        return new List<GrassType>(_items);
    }

    public void Clear() {
        _items.Clear();
    }
}