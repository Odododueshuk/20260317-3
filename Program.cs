namespace _20260317_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test std1 = new Test();

            std1.Mid = 50;

            Console.WriteLine(std1.MyMid);

            std1.CurremtPrice = 99;
            Console.WriteLine(std1.CurremtPrice);
        }
    }
}
