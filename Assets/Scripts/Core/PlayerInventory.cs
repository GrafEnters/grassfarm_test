using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerInventory {
    public int Count => _palettes.Sum(p => p.Amount);

    private List<PaletteView> _palettes = new();
    private Transform _player;

    public void Init(Transform player, List<PaletteView> palettes) {
        _player = player;
        _palettes = palettes;
    }

    public void TryAddItem(GrassType grassType) {
        var palette = _palettes.First(p => p.GrassType == grassType);
        if (palette.IsFull) {
            return;
        }

        palette.Add(_player.transform.position).Forget();
    }

    public GrassType? NextItem() => _palettes.OrderBy(p => p.Amount).FirstOrDefault(p => p.Amount > 0)?.GrassType;

    public async UniTask RemoveItem(GrassType grassType, CashRegisterNpc buyer) {
        var palette = _palettes.First(p => p.GrassType == grassType);
        await palette.MoveToBuyer(buyer);
    }
}