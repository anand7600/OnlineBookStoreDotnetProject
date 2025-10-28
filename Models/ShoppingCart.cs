using System;
using System.Collections.Generic;
using System.Linq;

namespace BookStoreApp.Models
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public void AddItem(int bookId, int quantity = 1)
        {
            var existingItem = Items.FirstOrDefault(item => item.BookId == bookId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                Items.Add(new CartItem { BookId = bookId, Quantity = quantity });
            }
        }

        public void RemoveItem(int bookId)
        {
            var item = Items.FirstOrDefault(item => item.BookId == bookId);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public void UpdateQuantity(int bookId, int quantity)
        {
            var item = Items.FirstOrDefault(item => item.BookId == bookId);
            if (item != null)
            {
                if (quantity > 0)
                    item.Quantity = quantity;
                else
                    RemoveItem(bookId);
            }
        }

        public void Clear()
        {
            Items.Clear();
        }

        public bool IsEmpty => !Items.Any();
        public int TotalItems => Items.Sum(item => item.Quantity);
    }
}