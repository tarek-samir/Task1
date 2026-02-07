namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int psmall = 25;
            int plarge = 35;
            double tax = 0.06;
            Console.WriteLine("islam is carpet cleaning service");
            Console.WriteLine("charges");
            Console.WriteLine("small carpet 25 $");
            Console.WriteLine("large carpet 35 $");
            Console.WriteLine("tax 6% ");
            Console.WriteLine("estimates are valid for 30 days ");
            Console.WriteLine("enter numbers of small carpets ");
            int nsmall =Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter numbers of large carpets ");
            int nlarge = Convert.ToInt32(Console.ReadLine());
            double cost1 = psmall * nsmall;
            double cost2 = plarge * nlarge;
            double cost3 = (cost1 + cost2)*tax;
            double cost4 = cost1 + cost2 + cost3;
            Console.WriteLine($"price of small carpets = {cost1}");
            Console.WriteLine($"price of large carpets = {cost2}");
            Console.WriteLine($"price of tax = {cost3}");
            Console.WriteLine($"total = {cost4}");
        }
    }
}
