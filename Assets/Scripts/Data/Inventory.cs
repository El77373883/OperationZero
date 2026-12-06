using System.Collections.Generic;
using UnityEngine;

namespace OperationZero
{
    [System.Serializable]
    public class InventoryItem
    {
        public string itemId;
        public string displayName;
        public int quantity = 1;
    }

    public class Inventory : MonoBehaviour
    {
        [SerializeField] private int maxSlots = 20;
        private readonly List<InventoryItem> items = new List<InventoryItem>();
        public IReadOnlyList<InventoryItem> Items => items;

        public bool AddItem(string id, string label, int amount = 1)
        {
            if (string.IsNullOrWhiteSpace(id) || amount <= 0 || items.Count >= maxSlots) return false;
            InventoryItem existing = items.Find(x => x.itemId == id);
            if (existing != null) existing.quantity += amount;
            else items.Add(new InventoryItem { itemId = id, displayName = label, quantity = amount });
            return true;
        }

        public bool RemoveItem(string id, int amount = 1)
        {
            InventoryItem existing = items.Find(x => x.itemId == id);
            if (existing == null || amount <= 0 || existing.quantity < amount) return false;
            existing.quantity -= amount;
            if (existing.quantity == 0) items.Remove(existing);
            return true;
        }
    }
}
