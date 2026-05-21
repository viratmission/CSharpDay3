using System.Reflection.Metadata;

namespace Day3_Activity2_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter a Number : ");
                int User = int.Parse(Console.ReadLine());
                for (int i = 1; i <= 12;)
                {
                    long mul = User * i;
                    Console.WriteLine($"{User} * {i} = {mul}");
                    i++;

                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}
