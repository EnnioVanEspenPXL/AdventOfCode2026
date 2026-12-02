using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string puzzleInput = "rvbgrogovrbrgobrgbgrbvvgrovrogrggrrgbvrboborbgggbggrrgroggggobbrvorrborgrrvbgorrgbvggbbggrvvgroorgbbbvbgrrvbgvgrorgggvoggrrobgggbvggrggbvrbgorgrorgrgrrbbrborggrgbogbrgorvogrvobbgbggggbrbrrvbgggggrbovgvgobooovorvgovgrgrroovgrbgvgoovbgvgrrrorboogobgrvrvborrgrbgbvbovvbobvbggbggorbbrrbgbvbbrgooggrvgoobvgbvvgvvrvroobgbgrggvvorbrrogbrorogbgboggbgggrvgggovvbgbvoggvogrrorvbgggrrobrbvbvgrbgggvrrorrgggrrgobgrvrogvrrggrrgrgrbrbvrbbobooogbvbgggvbbggggrroovrbbvgbrgborgrggbrrvggvgbbrbgogbogvgovgrbbrvggogoggrrbgbggbgvvgoorbggbgvgogrbbrgbbbrgobvvbbbbbgrgbgoorobvogvbrrbbrbbrggbrovrvborrbrbroogrrgrgggvggvbgbvovgbbbrbgbrogggbvvrggvrvggbggvbggrbrggbroorbrbgrbrvbgvvggrobgvbrbvggrvgrbbbbgogbgrvoggobrrrgggvvrbbbrbbggrbrboobbbgogbbvrvvbbbrggvgbbbbggbggvvvgroggbvoggbgobrvbrvbgvgrrrgbgobrbgoggrrogvobggogggbrrbrogvoggbrgrvbgororgorrbbogggobggogobgbbggbvgrbgrrrgvbgborbggvrbvbrvrggbgrgobbrbborgbgggggrvbbrbrbggbbgrbobvgrrgrrbbgogvgrbbbobgbvrgvboobrorgvobgbboooggggrgrgr";

            Dictionary<char, int> colorToValue = new Dictionary<char, int>
            {
                { 'r', 0 },
                { 'o', 1 },
                { 'y', 2 },
                { 'g', 3 },
                { 'b', 4 },
                { 'v', 5 }
            };

            //count each color in input
            Dictionary<char, int> countColors = new Dictionary<char, int>();
            foreach (char color in puzzleInput)
            {
                if (countColors.ContainsKey(color))
                {
                    countColors[color]++;
                }
                else
                {
                    countColors[color] = 1;
                }
            }

            //build string to optimize distance
            StringBuilder optomizeDistance = new StringBuilder();
            char[] orderOfColors = { 'r', 'v', 'b', 'g', 'y', 'o'};
            foreach (char color in orderOfColors)
            {
                if (countColors.ContainsKey(color))
                {
                    for (int i = 0; i < countColors[color]; i++)
                    {
                        optomizeDistance.Append(color);
                    }
                }
            }
            string sortedString = optomizeDistance.ToString();

            //Calculate distance
            int distance = (sortedString[0] == 'r') ? 6 : colorToValue[sortedString[0]];
            for (int i = 0; i < puzzleInput.Length - 1; i++)
            {
                if (colorToValue[sortedString[i + 1]] > colorToValue[sortedString[i]])
                {
                    distance += colorToValue[sortedString[i + 1]] - colorToValue[sortedString[i]];
                }
                else
                {
                    distance += 6 - (colorToValue[sortedString[i]] - colorToValue[sortedString[i + 1]]);
                }

            }

            //output
            Console.WriteLine(sortedString);
            Console.WriteLine(distance);
        }
    }
}
