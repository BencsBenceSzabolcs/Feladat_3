namespace Ciklusok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adj meg egy számot: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Adj meg egy másik számot: ");
            int b = int.Parse(Console.ReadLine());

            if (a > b) Console.WriteLine("A nagyobb szám: " + a);
            else if (b > a) Console.WriteLine("A nagyobb szám: " + b);
            else Console.WriteLine("A két szám egyenlő.");

            int kulonbseg = Math.Abs(a - b) - 1;
            if (kulonbseg < 0) kulonbseg = 0;

            Console.WriteLine("Közöttük ennyi szám van: " + kulonbseg);
        }
    }
}
