namespace Ciklusok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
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
            //2
            int legtobbszor = 0, maxdb = 0;
            int szam;

            Console.WriteLine("Írj be számokat (0 = vége).");

            while (true)
            {
                szam = int.Parse(Console.ReadLine());
                if (szam == 0) break;

                int db = 0;
                int ujra = szam;

                Console.WriteLine("Írd be újra ugyanazt a számot, ha akarod (0 = kilépés)");
                string be = Console.ReadLine();
                while (be != "0")
                {
                    if (int.Parse(be) == szam) db++;
                    be = Console.ReadLine();
                }

                if (db > maxdb)
                {
                    maxdb = db;
                    legtobbszor = szam;
                }
            }

            Console.WriteLine("Legtöbbször előforduló szám: " + legtobbszor);
            //3
            int paros = 0, paratlan = 0;
            int i = 0;

            while (i < 10)
            {
                Console.Write("Adj meg egy számot: ");
                int szam1 = int.Parse(Console.ReadLine());

                if (szam1 % 2 == 0) paros++;
                else paratlan++;

                i++;
            }

            Console.WriteLine("Páros számok: " + paros);
            Console.WriteLine("Páratlan számok: " + paratlan);
            //4
            int hosszabb = 0;
            string s = "";

            while (s != "vége")
            {
                Console.Write("Adj meg egy szót: ");
                s = Console.ReadLine();
                if (s != "vége" && s.Length > 5) hosszabb++;
            }

            Console.WriteLine("5 karakternél hosszabb szavak száma: " + hosszabb);
            //5
            int[] jegyek = new int[6];
            int szam2, osszeg = 0, db2 = 0;

            while (true)
            {
                Console.Write("Adj meg egy jegyet (1-5, -1 = vége): ");
                szam2 = int.Parse(Console.ReadLine());
                if (szam2 == -1) break;

                if (szam2 >= 1 && szam2 <= 5)
                {
                    jegyek[szam2]++;
                    osszeg += szam2;
                    db2++;
                }
            }

            if (db2 > 0)
            {
                Console.WriteLine("Átlag: " + (double)osszeg / db2);
                for (int i1 = 1; i1 <= 5; i1++)
                    Console.WriteLine(i1 + " jegy: " + jegyek[i1]);

                //6
                Console.Write("Adj meg egy számot (1-10): ");
                int n = int.Parse(Console.ReadLine());

                int i2 = 1;
                while (i <= 10)
                {
                    int eredmeny = n * i2;
                    if (eredmeny % 3 == 0)
                        Console.WriteLine(n + " * " + i2 + " = " + eredmeny);
                    i2++;
                }
                //7
                int i3 = 0;
                while (i3 < 10)
                {
                    Console.Write("Adj meg egy számot: ");
                    int szam3 = int.Parse(Console.ReadLine());

                    Console.Write(szam3 + " -> ");
                    if (szam3 >= 0) Console.Write("pozitív, ");
                    else Console.Write("negatív, ");

                    if (szam3 % 2 == 0) Console.Write("páros, ");
                    else Console.Write("páratlan, ");

                    if (szam3 % 3 == 0) Console.WriteLine("osztható 3-mal");
                    else Console.WriteLine("nem osztható 3-mal");

                    i++;
                    //8
                    string j1 = "", j2 = "";

                    while (j1 != j2)
                    {
                        Console.Write("Jelszó: ");
                        j1 = Console.ReadLine();
                        Console.Write("Ismét: ");
                        j2 = Console.ReadLine();
                    }

                    Console.Write("Adj meg egy szöveget: ");
                    string szo = Console.ReadLine();
                    for (int i4 = szo.Length - 1; i4 >= 0; i4--)
                        Console.Write(szo[i]);
                }
            }
        }
    }
}
