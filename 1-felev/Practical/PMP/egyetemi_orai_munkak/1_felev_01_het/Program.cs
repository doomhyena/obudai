namespace _1_felev_01_het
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

            Console.WriteLine("Hello világ!");

            // user input -> Console.ReadLine()

            // Console.WriteLine("Ez nem lesz kiírva a parancssorban.");
            // Ezt sem vesszük figyelembe végrehajtáskor

            int x; // deklaráció
            x = 1; // inicializálás avagy értékadás
            int y = 2; // deklaráció + inicializálás
            Console.WriteLine(x);

            int egeszSzam = 123; // 32 bites előjeles egész szám
            double tizedesSzam = 123.456; // 64 bites lebegőpontos szám
            bool logikaiErtek = true; // logikai érték
            char karakter = 'A'; // egyetlen karakter
            string szoveg = "Ez egy szöveg."; // karakterlánc avagy szöveg

            int egesz = 13;
            double valos = egesz; // a változó automatikusan lebegőponotssá konvertálhatü

            double egyikValos = 13.0;
            double masikValos = 13.5;
            int egyikEgesz = (int)egyikValos; // a konvertált érték 13, nincs adatvesztés
            int masikEgesz = (int)masikValos; // a konvertált érték 13, adatvesztés történt

            double szam = 123.456;
            string masikSzoveg = szam.ToString(); // az eredmény "123.456" szöveges formában
            char egyBetu = 'A';
            string harmadikSzoveg = egyBetu.ToString(); // az eredmény "A" szövegként

            string egeszSzovegkent = "13";
            int a = int.Parse(egeszSzovegkent); // x értéke 13 lesz
            string logikaiSzovegkent = "false";
            bool b = bool.Parse(logikaiSzovegkent); // y értéke false lesz
            string hibasFormatum = "13 és egy kicsi";
            double c = double.Parse(hibasFormatum); // futásidejű hibát okoz

            int ertek = 13;
            int maxErtek = 100;
            if (ertek > maxErtek)
            {
                ertek = maxErtek;
            }

            string jatekosNev = Console.ReadLine();
            if (jatekosNev == "The Doom Slayer")
            {
                Console.WriteLine("Rip and Tear, until it is done.");
            }
            else
            {
                Console.WriteLine("You were nothing but a usurper -- a false idol.");
            }

            int feltetel = -13;
            if (feltetel < 0)
            {
                Console.WriteLine("Negatív érték.");
            }
            else if (feltetel == 0)
            {
                Console.WriteLine("Nulla.");
            }
            else
            {
                Console.WriteLine("Pozitív érték.");
            }

            /// FELADATOK ///

            Feladat(1);

            Console.WriteLine("Hello World!");

            Console.ReadLine();

            Feladat(2);

            Console.Clear();
            Console.WindowHeight = 5;
            Console.WindowWidth = 30;
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.SetCursorPosition(2, 3);
            Console.CursorVisible = false;
            Console.ResetColor();
            Console.SetCursorPosition(0, 0);
            Console.CursorVisible = true;
            Console.SetWindowSize(80, 25);

            Feladat(3);

            Console.Write("Kérem a neved: ");

            string inputName = Console.ReadLine();

            Console.WriteLine($"Szia kedves {inputName}!");

            Feladat(4);

            Console.Write("Születési éved: ");

            int inputYear = int.Parse(Console.ReadLine());
            int year = 2025 - inputYear;

            Console.WriteLine("Korod: {0}", year);
            Console.WriteLine($"Jövőre {year + 1} éves leszel.");

            Feladat(5);

            Console.Write("Testmagasság [m]: ");

            double h = double.Parse(Console.ReadLine());

            Console.Write("Testtömeg [kg]: ");
            double m = double.Parse(Console.ReadLine());

            double bmi = m / Math.Pow(h, 2);

            Console.WriteLine($"A BMI értéke: {bmi}");

            Feladat(6);

            Console.Write("Az időtartam másodpercben: ");

            int sec = int.Parse(Console.ReadLine());
            int outMin = sec / 60;
            int outSec = sec % 60;

            Console.WriteLine($"Az időtartam formázva: {outMin}:{outSec:00}");

            Feladat(7);

            Console.Write("Jelszó1: ");
            string pwA = Console.ReadLine();
            Console.Write("Jelszó2: ");
            string pwB = Console.ReadLine();

            if (pwA == pwB)
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.Clear();
                Console.WriteLine("Beléphet.");
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Clear();
                Console.WriteLine("Belépés M E G T A G A D V A ! ! !");
            }

            Console.ReadLine();
            Console.ResetColor();
            Console.Clear();

            Feladat(8);

            Console.Write("Add meg az első számot: ");
            int numberA = int.Parse(Console.ReadLine());

            Console.Write("Add meg a második számot: ");
            int numberB = int.Parse(Console.ReadLine());

            Console.Write("Add meg a műveletet: ");
            string op = Console.ReadLine();

            int result = 0;

            if (op == "+") result = numberA + numberB;
            if (op == "-") result = numberA - numberB;
            if (op == "/") result = numberA / numberB;
            if (op == "*") result = numberA * numberB;

            Console.WriteLine($"{numberA} {op} {numberB} = {result}");
        }
    }
}
