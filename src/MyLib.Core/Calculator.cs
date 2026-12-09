namespace MyLib.Core
{
    public static class Calculator
    {
        public static int Sum(int a, int b)
        {
#if NET48
            return MyLib.Legacy.LegacyMath.Add(a, b);
#else
            return a + b;
#endif
        }

        public static bool IsPositive(int value)
        {
#if NET48
            return MyLib.Legacy.LegacyMath.IsPositive(value);
#else
            return value > 0;
#endif
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }

        public static int Max(int a, int b)
        {
            return a > b ? a : b;
        }

        public static bool IsEven(int value)
        {
            return value % 2 == 0;
        }
    }
}
