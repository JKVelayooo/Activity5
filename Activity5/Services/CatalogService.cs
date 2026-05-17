using System;
using System.Collections.Generic;
using System.Linq;
using EatswayMini.Web.Models;

namespace EatswayMini.Web.Services
{
    public class CatalogService
    {
        // Mocking an in-memory data store list
        private static readonly List<CatalogItem> _items = new List<CatalogItem>
        {
            new CatalogItem { Id = 1, Name = "Laptop", Price = 899.99 },
            new CatalogItem { Id = 2, Name = "Mouse", Price = 25.50 }
        };

        // READ ALL
        public List<CatalogItem> GetAllItems() => _items;

        // READ SINGLE
        public CatalogItem? GetItemById(int id) => _items.FirstOrDefault(i => i.Id == id);

        // CREATE
        public bool AddItem(CatalogItem item)
        {
            // Validation rules we will unit test later!
            if (string.IsNullOrWhiteSpace(item.Name) || item.Price <= 0)
            {
                return false;
            }

            // Auto-increment ID mapping
            item.Id = _items.Any() ? _items.Max(i => i.Id) + 1 : 1;
            _items.Add(item);
            return true;
        }

        // UPDATE
        public bool UpdateItem(CatalogItem updatedItem)
        {
            var existingItem = GetItemById(updatedItem.Id);
            if (existingItem == null || string.IsNullOrWhiteSpace(updatedItem.Name) || updatedItem.Price <= 0)
            {
                return false;
            }

            existingItem.Name = updatedItem.Name;
            existingItem.Price = updatedItem.Price;
            return true;
        }

        // DELETE
        public bool DeleteItem(int id)
        {
            var item = GetItemById(id);
            if (item == null) return false;

            _items.Remove(item);
            return true;
        }
    }
}