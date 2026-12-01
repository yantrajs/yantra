namespace YantraJS.Core
{
    /// <summary>
    /// ECMAScript "array index": a property key that is the canonical decimal form of an integer in 0 .. 2^32 - 2
    /// (no sign, no leading zeros except "0" itself, no exponent, no decimals, no spaces). Every other
    /// numeric-looking string ("02", "1e3", "3.0", " 7", "4294967295") is an ordinary property name.
    /// </summary>
    internal static class ArrayIndexKey
    {
        public static bool TryParse(in StringOrChar s, out uint index)
        {
            index = 0;
            var n = s.Length;
            if (n == 0 || n > 10) return false;
            if (n > 1 && s[0] == '0') return false;
            ulong v = 0;
            for (var i = 0; i < n; i++)
            {
                var c = s[i];
                if (c < '0' || c > '9') return false;
                v = v * 10 + (ulong)(c - '0');
            }
            if (v > 4294967294UL) return false;
            index = (uint)v;
            return true;
        }

        public static bool TryParse(string s, out uint index)
        {
            index = 0;
            if (s == null) return false;
            var n = s.Length;
            if (n == 0 || n > 10) return false;
            if (n > 1 && s[0] == '0') return false;
            ulong v = 0;
            for (var i = 0; i < n; i++)
            {
                var c = s[i];
                if (c < '0' || c > '9') return false;
                v = v * 10 + (ulong)(c - '0');
            }
            if (v > 4294967294UL) return false;
            index = (uint)v;
            return true;
        }
    }
}
