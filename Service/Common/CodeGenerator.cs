using System.Security.Cryptography;
namespace Service.Common
{


    public static class CodeGenerator
    {
        public static string GenerateNumericCode(int length = 6)
        {
            if (length <= 0 || length > 18) // To avoid long overflows
                throw new ArgumentException("Length must be between 1 and 18.");

            var max = (long)Math.Pow(10, length) - 1;
            var min = (long)Math.Pow(10, length - 1);

            // Generate a random number in the desired range
            long number = GetRandomLong(min, max);
            return number.ToString();
        }

        private static long GetRandomLong(long min, long max)
        {
            var diff = max - min + 1;
            byte[] bytes = new byte[8];
            long value;

            using (var rng = RandomNumberGenerator.Create())
            {
                do
                {
                    rng.GetBytes(bytes);
                    value = BitConverter.ToInt64(bytes, 0) & long.MaxValue;
                }
                while (value >= (long.MaxValue - (long.MaxValue % diff)));
            }

            return min + (value % diff);
        }
        public static string GenerateAlphaKey(int length = 10)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            var result = new char[length];

            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] buffer = new byte[sizeof(uint)];

                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(buffer);
                    uint num = BitConverter.ToUInt32(buffer, 0);
                    result[i] = chars[(int)(num % chars.Length)];
                }
            }

            return new string(result);
        }
    }

}
