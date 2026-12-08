using System.Text;

namespace Day_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string seed = "vfdshmpk";
            int passwordStart = 1666;
            int passwordLength = 16;
            //string seed = "abcde";
            //int passwordStart = 60;
            //int passwordLength = 8;
            string password = GetPassword(seed, passwordStart, passwordLength);
            Console.WriteLine(password);
        }
        static string GetPassword(string seed, int passwordStart, int passwordLength, int n = 0)
        {
            if (seed.Length < passwordStart + passwordLength)
            {
                char[] seedExpansion = new char[n + 1];
                for (int i = 0; i <= n; i++)
                {
                    seedExpansion[i] = seed[n + i];
                }
                Array.Reverse(seedExpansion);
                StringBuilder getString = new StringBuilder();
                foreach (char letter in seedExpansion)
                {
                    getString.Append(letter);
                }
                seed = seed + getString.ToString();
                string password = GetPassword(seed, passwordStart, passwordLength, ++n);
                return password;
            }
            return seed.Substring(passwordStart - 1, passwordLength);
        }
    }
}
