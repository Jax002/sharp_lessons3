using System;
using System.Collections.Generic;
using System.Text;

namespace sharp_lessons3
{
    public class StorageUnit<T> where T : class, new()
    {
        private List<T> _items = new List<T>();


        public void AddItem(T item)
        {
            _items.Add(item);
            Console.WriteLine("item добавлен");
        }

        public T GetItem(int index)
        {
            if (index >= 0 && index < _items.Count)
            {
                return _items[index];
            }
            throw new IndexOutOfRangeException("Несуществующий item");
        }
    }
}
