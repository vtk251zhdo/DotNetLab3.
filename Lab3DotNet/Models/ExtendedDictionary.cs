using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3DotNet.Models
{
    public class ExtendedDictionary<T, U, V> : IEnumerable<ExtendedDictionaryElement<T, U, V>>
    {
        private readonly List<ExtendedDictionaryElement<T, U, V>> _elements =
            new List<ExtendedDictionaryElement<T, U, V>>();

        public int Count => _elements.Count;

        public void Add(T key, U value1, V value2)
        {
            if (Key(key))
                throw new ArgumentException("Елемент з таким ключем вже існує!");

            _elements.Add(new ExtendedDictionaryElement<T, U, V>(key, value1, value2));
        }

        public bool Remove(T key)
        {
            return _elements.RemoveAll(x => Equals(x.Key, key)) > 0;
        }

        public bool Key(T key)
        {
            foreach (var elem in _elements)
            {
                if (Equals(elem.Key, key))
                    return true;
            }
            return false;
        }

        public bool Value1(U value)
        {
            foreach (var elem in _elements)
            {
                if (Equals(elem.Value1, value))
                    return true;
            }
            return false;
        }

        public bool Value2(V value)
        {
            foreach (var elem in _elements)
            {
                if (Equals(elem.Value2, value))
                    return true;
            }
            return false;
        }

        public ExtendedDictionaryElement<T, U, V> this[T key]
        {
            get
            {
                foreach (var elem in _elements)
                {
                    if (Equals(elem.Key, key))
                        return elem;
                }

                throw new KeyNotFoundException("Елемент з таким ключем не знайдено!");
            }
        }

        public IEnumerator<ExtendedDictionaryElement<T, U, V>> GetEnumerator()
        {
            return _elements.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
