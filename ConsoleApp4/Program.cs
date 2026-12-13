namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many small rooms");
            int smallroom = int.Parse(Console.ReadLine());

            Console.WriteLine("How many large rooms");
            int largeroom = int.Parse(Console.ReadLine());

            Console.WriteLine("prise small room : 25 $");
            Console.WriteLine("prise large room : 35 $");

            int sum = (smallroom * 25) + (largeroom * 35);

            const double taxrate = 0.06;
            double tax = sum * taxrate;

            Console.WriteLine($"sum is : {sum}$");

            Console.WriteLine($"tax is :{tax}$");
            Console.WriteLine("==========================");


            double Total = sum + tax;
            Console.WriteLine("total estimate :" + Total);
            Console.WriteLine("This estimate is valid for 30 days");


        }
    }
}
