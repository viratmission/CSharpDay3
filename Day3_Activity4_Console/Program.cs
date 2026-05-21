namespace Day3_Activity4_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Number : ");
            int N = int.Parse(Console.ReadLine());
            int i = 1;
            int sum = 0;
            while (N >= i)
            {
                sum += i;
                i++;
            }
            Console.WriteLine($"Total sum : {sum}");
            Console.ReadKey();
        }
    }
}
