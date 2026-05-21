namespace Day3_Activity6_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.Write("Enter a Number : ");
                int user = int.Parse(Console.ReadLine());
                for (int i = 1; i <= 1000; i++)
                {
                    if (i % user == 0)
                    {
                        int mul = user * i;
                        Console.WriteLine(i);
                        break;
                    }

                    
                }

                Console.WriteLine();
                Console.WriteLine("press any Key to move...");
                Console.ReadKey();
            }
        }
    }
}
 