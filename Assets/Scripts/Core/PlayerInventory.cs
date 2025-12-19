using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour {
    private List<GrassType> _items = new List<GrassType>();
    
    public int Capacity { get; set; } = 10;
    public int Count => _items.Count;
    public bool IsFull => _items.Count >= Capacity;
    
    public bool TryAddItem(GrassType grassType) {
        if (IsFull) return false;
        
        _items.Add(grassType);
        return true;
    }
    
    public bool TryRemoveItem(out GrassType grassType) {
        if (_items.Count == 0) {
            grassType = GrassType.Red;
            return false;
        }
        
        grassType = _items[0];
        _items.RemoveAt(0);
        return true;
    }
    
    public List<GrassType> GetAllItems() {
        return new List<GrassType>(_items);
    }
    
    public void Clear() {
        _items.Clear();
    }
}

