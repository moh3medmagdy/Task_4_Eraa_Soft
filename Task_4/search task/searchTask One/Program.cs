
namespace searchTask_One
{
    class IntegersNumbers
    {
      public static bool CheckDuplicates(int[] numbers, int count, out int duplicateValue)
        {
            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        duplicateValue = numbers[i];
                        return true;
                    }
                }
            }

            duplicateValue = 0;
            return false;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many numbers do you want to enter? ");
            int count = int.Parse(Console.ReadLine());

            int[] numbers = new int[count];

            for (int i = 0; i < count; i++)
            {
                Console.Write("Enter number " + (i + 1) + ": ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            if (IntegersNumbers.CheckDuplicates(numbers, count, out int duplicate))
            {
                Console.WriteLine("Duplicate number found: " + duplicate);
            }
            else
            {
                Console.WriteLine("No duplicates found.");
            }
        }
    }
}