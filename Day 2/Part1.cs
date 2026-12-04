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

            int distance = (puzzleInput[0] == 'r') ? 6 : colorToValue[puzzleInput[0]];
            for (int i = 0; i < puzzleInput.Length - 1; i++)
            {
                if (colorToValue[puzzleInput[i + 1]] > colorToValue[puzzleInput[i]])
                {
                    distance += colorToValue[puzzleInput[i + 1]] - colorToValue[puzzleInput[i]];
                }
                else
                {
                    distance += 6 - (colorToValue[puzzleInput[i]] - colorToValue[puzzleInput[i + 1]]);
                }

            }
                Console.WriteLine(distance);
        }
    }
}
