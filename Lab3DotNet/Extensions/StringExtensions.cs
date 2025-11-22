using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3DotNet.Extensions
{
    public static class StringExtensions
    {
        public static string ReverseString(this string str)
        {
            if (str == null) 
                return null;

            char[] chars = str.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        public static int CountChar(this string str, char symbol)
        {
            if (str == null) 
                return 0;

            int count = 0;
            foreach (char c in str)
            {
                if (c == symbol)
                    count++;
            }

            return count;
        }
    }
}
