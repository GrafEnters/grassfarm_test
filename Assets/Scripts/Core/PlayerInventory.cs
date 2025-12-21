using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerInventory : MonoBehaviour {
    public int Count => _palettes.Sum(p => p.Amount);

    private List<PaletteView> _palettes = new();

    public void Init(List<PaletteView> palettes) {
        _palettes = palettes;
    }

    public void TryAddItem(GrassType grassType) {
        var palette = _palettes.First(p => p.GrassType == grassType);
        if (palette.IsFull) {
            return;
        }

        palette.Add(transform.position);
    }

    public GrassType? NextItem() => _palettes.FirstOrDefault(p => p.Amount > 0)?.GrassType;

    public async UniTask RemoveItem(CashRegisterNPC buyer) {
        var palette = _palettes.First(p => p.Amount > 0);
        await palette.MoveToBuyer(buyer);
    }
}