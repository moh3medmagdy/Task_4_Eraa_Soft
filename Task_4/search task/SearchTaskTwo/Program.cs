namespace SearchTaskTwo
{
    static class VowelChecker
    {
        public static bool CheckVowels(string input)
        {
            string vowels = "aeiouAEIOU";
            bool hasVowel = false;

            foreach (char c in input)
            {
                if (vowels.IndexOf(c) >= 0)
                {
                    hasVowel = true;
                    break;
                }
            }

            return hasVowel;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string[] testInputs = { "Hello", "xyz", "Rhythm", "Sky" };

            foreach (var input in testInputs)
            {
                if (VowelChecker.CheckVowels(input))
                {
                    Console.WriteLine($"\"{input}\" contains at least one vowel.");
                }
                else
                {
                    Console.WriteLine($"\"{input}\" does not contain any vowels.");
                }
            }
        }
    }
}