namespace Day3_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                do
                {
                    Console.Write("Select a option : ");
                    int Options = int.Parse(Console.ReadLine());
                    Console.WriteLine("----- Menu -----");

                    switch (Options)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("1. Say Hello");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case 2:
                            Console.Clear();
                            Console.WriteLine("2. Say Goodbye");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case 3:
                            Console.Clear();
                            Console.WriteLine("3. Exit");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        default:
                            Console.Clear();
                            Console.WriteLine("Invalid input");
                            Console.Clear();
                            break;
                    }
                }

                while (false);
            }
            
        }
    }
}
