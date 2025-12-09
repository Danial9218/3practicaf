using System;
using System.Collections.Generic;
using System.Linq;

namespace _2practica.Items
{
    public class Inventory
    {
        private readonly List<Item> _items = [];
        private readonly int _size;

        public Inventory(int size)
        {
            _size = size;
        }

        public Item this[int position] => _items[position];
        public int Count => _items.Count;
        public int MaxSize => _size;

        public bool AddNewItem(Item newItem)
        {
            if (_items.Contains(newItem) || _items.Count >= _size)
                return false;

            _items.Add(newItem);
            return true;
        }

        public bool RemoveItem(Item item)
        {
            return _items.Remove(item);
        }

        public bool RemoveItemFromPos(int position)
        {
            if (_items.Count <= position || position < 0)
                return false;

            _items.RemoveAt(position);
            return true;
        }

        public double TotalWeight()
        {
            return _items.Select(x => x.Weight).Sum();
        }

        public void ListItems()
        {
            Console.WriteLine($"Инвентарь ({_items.Count}/{_size}):");
            for (int i = 0; i < _items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_items[i].Name} (Вес: {_items[i].Weight:F1})");
            }
        }
    }
}