using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3DotNet.Extensions
{
    public static class ArrayExtensions
    {

        public static int CountValue<T>(this T[] array, T value) where T : IEquatable<T>
        {
            if (array == null) 
                return 0;

            int count = 0;
            foreach (T item in array)
            {
                if (item != null && item.Equals(value) || (item == null && value == null))
                    count++;
            }

            return count;
        }

        public static T[] Unique<T>(this T[] array) where T : IEquatable<T>
        {
            if (array == null) return Array.Empty<T>();

            List<T> result = new List<T>();

            foreach (T item in array)
            {
                if (!result.Contains(item))
                    result.Add(item);
            }

            return result.ToArray();
        }
    }
}
