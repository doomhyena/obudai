namespace _1_felev_02_het
{
    internal class Program
    {
        public static void Feladat(int n)
        {
            Console.WriteLine($"{n}.feladat: ");
        }
        static void Main(string[] args)
        {
            /// ELMÉLET BEMUTATÁSA ///

            int a = 0;
            while (a < 10)
            {
                Console.WriteLine(i);
                a = a + 1;
            }

            string input;
            do
            {
                input = Console.ReadLine();
            }
            while (input != "stop");


            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }

            Random generator = new Random(); // a változó neve tetszöleges lehet

            int x = generator.Next(); // egész szám
            int y = generator.Next(13); // egész szám 0 és 12 között
            int z = generator.Next(69, 420); // egész szám 69 és 419 között
            double randomNumber = generator.NextDouble();

            double x1 = Math.Abs(-1.23); // a paraméter és az eredmény típusa lebegöpontos érték
            int x2 = Math.Abs(-1); // a paraméter és az eredmény típusa egész érték
            double y1 = Math.Pow(1.2, 3.4); // kiszámítja 1.2-nek a 3.4-ik hatványát
            double y2 = Math.Sqrt(123.4); // kiszámítja 123.4 négyzetgyökét
            double y3 = Math.Log10(42); // kiszámítja 42 10-es alapú logaritmusát
            double z1 = Math.Cos(0); // kiszámítja 0 rad koszinuszát
            double z2 = Math.Sin(Math.PI / 2); // kiszámítja 90° szinuszát
            double z3 = Math.Tan(1.23); // kiszámítja 1.23 rad tangensét

            /// FELADATOK ///

            Feladat(1);

            Console.Write("Kérem N értékét: ");
            int N = int.Parse(Console.ReadLine());

            int i = 0;
            while (i <= N)
            {
                Console.WriteLine(i++);
            }

            int j = 0;
            do
            {
                Console.WriteLine(j++);
            } while (j <= N);

            for (int k = 0; k <= N; k++)
            {
                Console.WriteLine(k);
            }


            Feladat(2);

            string taroltJelszo = "Guest";
            string beJelszo = "";
            int probak = 0; 

            while (beJelszo != taroltJelszo && probak < 3)
            {
                Console.Write("Kérem a jelszót: ");
                beJelszo = Console.ReadLine();
                probak++;
            }

            if (beJelszo == taroltJelszo)
            {
                Console.WriteLine("Köszi. Beléphetsz!");
            }
            else
            {
                Console.WriteLine("3x hibás jelszót adtál meg, belépés megtagadva!");
            }

            Feladat(4);

            Console.Write("Kérem a játékosok számát (N-t): ");

            int jSz = int.Parse(Console.ReadLine());
            int akt = 0;

            Random rnd = new Random();

            int dobas = 0;

            while (dobas != 6)
            {
                Console.ReadLine();
                akt++;

                if (akt > jSz) akt = 1;

                dobas = rnd.Next(1, 7);
                Console.WriteLine($"{akt} játékos dobása: {dobas}");
            }
            Console.WriteLine($"\nA {akt}. számú játékos dobott hatost Ő kezd!");


            Feladat(6);

            Console.Write("Kérem az N számot: ");
            int szam = int.Parse(Console.ReadLine());

            if (szam % 2 == 0) Console.WriteLine("A szám páros");
            else Console.WriteLine("A szám páratlan.");

            int osztokSzama = 0;
            for (int m = 2; m < Math.Sqrt(szam); m++)
            {
                if (szam % m == 0) osztokSzama++;
            }
            if (osztokSzama == 0) Console.WriteLine("A szám prím szám.");
            else Console.WriteLine("A szám összetett szám.");

            Feladat(7);

            Console.Write("Kérek egy számot! N = ");
            int nSzam = int.Parse(Console.ReadLine());
            int faktor = 1;

            Console.Write($"{nSzam}! = ");
            for (int cv = nSzam; cv > 0; cv--)
            {
                Console.Write($"{cv}");
                faktor *= cv;
                if (cv != 1) Console.Write("x");
                else Console.WriteLine($" = {faktor}");
            }

            Feladat(9);
            Console.Write("Kérem a másodperceket! ");
            int beMp = int.Parse(Console.ReadLine());

            while (beMp > -1)
            {
                int perc = beMp / 60;
                int mperc = beMp % 60;
                Console.WriteLine($"{perc}:{mperc.ToString("00")}");
                beMp--;
                System.Threading.Thread.Sleep(1000);
            }
            Console.BackgroundColor = ConsoleColor.Red;
            Console.Clear();
            Console.Beep();

            Feladat(11);

            Console.ResetColor();
            Console.Clear();
            int kredit = 100;

            int tet = 1;
            ConsoleKey gomb;
            do
            {
                Console.SetCursorPosition(0, 0);
                Console.WriteLine($"Kredit: {kredit}          ");
                Console.WriteLine($"Tét: {tet}");

                gomb = Console.ReadKey().Key;

                if (gomb == ConsoleKey.UpArrow)
                {
                    tet++;
                }
                if (gomb == ConsoleKey.DownArrow)
                {
                    tet--;
                }

                if (gomb == ConsoleKey.Spacebar && kredit >= tet)
                {
                    kredit -= tet;
                    Random rndx = new Random();
                    int A = rndx.Next(0, 10);
                    int B = rndx.Next(0, 10);
                    int C = rndx.Next(0, 10);

                    Console.WriteLine();
                    Console.WriteLine($"{A}\t{B}\t{C}");
                    if (A == B && B == C) kredit += 50 * tet;
                    else if (A == B || B == C || C == A) kredit += 10 * tet;
                }

            }
            while (kredit > 0 && gomb != ConsoleKey.Escape);
        }
    }
}
