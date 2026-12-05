using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Part_1
{
    internal class Program
    {
        private static string[] _opperations = { "[1 -> 9]", "[*6]", "[6]", "[*9]", "[oct]", "[3]", "[bksp]", "[0 -> 9]", "[/2]" };
        //private static string[] _opperations = { "[9]","[*9]","[/ 2]","[1->9]","[oct]","[bksp]" };
        static void Main(string[] args)
        {
            List<string[]> permutations = GetAllPermutationsOfOpperators(int.MaxValue); //chance "int.MaxValue" to "3" for part 1
            List<int> reachableNumbers = new List<int>();
            int sum = 0;
            
            foreach (string[] permutation in permutations)
            {
                int reachedNumber = ExcecutePermutation(permutation);
                if (!reachableNumbers.Contains(reachedNumber))
                {
                    reachableNumbers.Add(reachedNumber);
                    sum += reachedNumber;
                    Console.WriteLine(reachedNumber);
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(sum);
            Console.ResetColor();
        }
        private static int ExcecutePermutation(string[] permutation)
        {
            int result = 0;
            foreach (string opperation in permutation)
            {
                switch (GetOpperatorType(opperation))
                {
                    case "append":
                        result = Append(result, opperation);
                        break;
                    case "multiply":
                        result = Multiply(result, opperation);
                        break;
                    case "divide":
                        result = Divide(result, opperation);
                        break;
                    case "replace":
                        result = Replace(result, opperation);
                        break;
                    case "octal":
                        result = Octal(result);
                        break;
                    case "backspace":
                        result = Backspace(result);
                        break;
                    default:
                        break;
                }
            }
            return result;
        }
        private static List<string[]> GetAllPermutationsOfOpperators(int maxOpperations, List<string[]> permutations = null, int currentSize = 1, List<int> reachedNumbers = null)
        {
            bool addedNewPermutation = false;
            if (reachedNumbers == null)
            {
                reachedNumbers = new List<int>();
            }
            if (permutations == null)
            {
                permutations = new List<string[]>();
            }
            if (currentSize == 1)
            {
                foreach (string opperation in _opperations)
                {
                    string type = GetOpperatorType(opperation);
                    switch (type)
                    {
                        case "append":
                            permutations.Add([opperation]);
                            break;
                        case "replace":
                            if (GetIntFromTwoDimentionalOpperation(opperation)[0] == 0)
                            {
                                permutations.Add([opperation]);
                            }
                            break;
                        default:
                            break;
                    }
                }
                permutations = GetAllPermutationsOfOpperators(maxOpperations, permutations, currentSize + 1);
                return permutations;
            }
            else if (currentSize <= maxOpperations)
            {
                int startingPermutationCount = permutations.Count;
                int sum = 0;
                addedNewPermutation = false;
                for (int i = 0; i < startingPermutationCount; i++)
                {
                    foreach (string opperation in _opperations)
                    {
                        string[] currentPermutation = new string[currentSize];
                        for (int j = 0; j < permutations[i].Length; j++)
                        {
                            currentPermutation[j] = permutations[i][j];
                        }
                        currentPermutation[currentSize - 1] = opperation;
                        int currentNumber = ExcecutePermutation(currentPermutation);
                        if (currentNumber.ToString().Length <= 4 && !reachedNumbers.Contains(currentNumber))
                        {
                            permutations.Add(currentPermutation);
                            reachedNumbers.Add(currentNumber);
                            sum += currentNumber;
                            Console.Clear();
                            Console.WriteLine(sum);
                            addedNewPermutation = true;
                        }
                    }
                }
                if (addedNewPermutation)
                {
                    permutations = GetAllPermutationsOfOpperators(maxOpperations, permutations, currentSize + 1, reachedNumbers); 
                }
                return permutations;
            }
            else
            {
                return permutations;
            }
        }
        private static string GetOpperatorType(string opperator)
        {
            if (String.IsNullOrEmpty(opperator))
            {
                return "nothing";
            }
            else if (opperator.IndexOf('*') != -1)
            {
                return "multiply";
            }
            else if (opperator.IndexOf('/') != -1)
            {
                return "divide";
            }
            else if (opperator.IndexOf('>') != -1)
            {
                return "replace";
            }
            else if (opperator == "[oct]")
            {
                return "octal";
            }
            else if (opperator == "[bksp]")
            {
                return "backspace";
            }
            else
            {
                return "append";
            }
        }
        private static int GetIntFromOneDimentionalOpperation(string opperation)
        {
            List<int> digits = new List<int>();
            for (int i = opperation.Length - 1; i >= 0; i--)
            {
                if (int.TryParse(opperation[i].ToString(), out int digit))
                {
                    digits.Add(digit);
                }
            }
            int m = 0;
            for (int i = 0; i < digits.Count; i++)
            {
                m += digits[i] * (int)Math.Pow(10, i);
            }
            if (opperation.IndexOf('-') != -1)
            {
                m = -m;
            }

            return m;
        }
        private static int[] GetIntFromTwoDimentionalOpperation(string opperation)
        {
            int splitPoint = opperation.IndexOf('>');
            string firstSplit = opperation.Substring(0, splitPoint - 1);
            string secondSplit = opperation.Substring(splitPoint);
            int[] ints = { GetIntFromOneDimentionalOpperation(firstSplit), GetIntFromOneDimentionalOpperation(secondSplit) };

            return ints;
        }
        private static int Append(int n, string opperation)
        {
            int m = GetIntFromOneDimentionalOpperation(opperation);
            n = n * (int)Math.Pow(10, m.ToString().Length);
            return n + m;
        }
        private static int Multiply(int n, string opperation)
        {
            int m = GetIntFromOneDimentionalOpperation(opperation);
            return n * m;
        }
        private static int Divide(int n, string opperation)
        {
            int m = GetIntFromOneDimentionalOpperation(opperation);
            return n / m;
        }
        private static int Replace(int n, string opperation)
        {
            string nString = n.ToString();
            string replaceTarget = GetIntFromTwoDimentionalOpperation(opperation)[0].ToString();
            string replaceWith = GetIntFromTwoDimentionalOpperation(opperation)[1].ToString();
            nString = nString.Replace(replaceTarget, replaceWith);

            return int.Parse(nString);
        }
        private static int Octal(int n)
        {
            List<int> digits = OctalRebaser(n);
            int m = 0;
            for (int i = 0; i < digits.Count; i++)
            {
                m += digits[i] * (int)Math.Pow(10, i);
            }
            return m;
        }
        private static List<int> OctalRebaser(int n, List<int> digits = null)
        {
            if (digits == null)
            {
                digits = new List<int>();
            }
            if (n < 8)
            {
                digits.Add(n);
                return digits;
            }
            int quotient = n / 8;
            int remainder = n % 8;
            if (quotient == 0)
            {
                digits.Add(remainder);
                return digits;
            }
            else
            {
                digits.Add(remainder);
                digits = OctalRebaser(quotient, digits);
                return digits;
            }
        }
        private static int Backspace(int n)
        {
            return n / 10;
        }
    }
}
