namespace Day3_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                string hideName = "CSharp";
                Console.Write("Guess the Word : ");
                string userType = Console.ReadLine();
                if (userType == hideName)
                {
                    Console.WriteLine("Congratulations You Won !!");
                }
                else 
                {
                    Console.WriteLine("Guess The Word !!");
                }
                    Console.WriteLine();
            }
        }
    }
}
