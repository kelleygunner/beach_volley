namespace Extensions
{
    public static class StringExtensions
    {
        public static int GetDeterministicHashCode(this string str)
        {
            if (str == null) return 0;
        
            unchecked
            {
                uint hash = 2166136261;
                foreach (var c in str)
                {
                    hash ^= c;
                    hash *= 16777619;
                }
                return (int)hash;
            }
        }
    }
}