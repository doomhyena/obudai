namespace _1_felev_03_het
{
    internal class Program
    {
        static void Feladat(int n)
        {
            Console.WriteLine($"{n}.feladat: ");
        }
        static void Main(string[] args)
        {
            /// ELMÉLET BEMUTATÁSA ///

            bool[] myBools; // tömb változó deklarációs
            myBools = new bool[2]; // tömb létrehozása 2 elemmel
            int[] myNums = new int[10]; // a deklaráció és létrehozás összevonható
            char[] someChars = { 'a', 'b', 'c' }; // tömb létrehozás az elemek felsorolásával
            myBools[1] = true; // tömbelem értékadása
            bool someBool = myBools[0]; // tömbelem értékének lekérése
            int count = myNums.Length; // count értéke 10 lesz
            string[,,] mysteriousArray = new string[51, 33, 23];
            mysteriousArray[9, 11, 13] = "The Truth is out there, Mulder. But so are lies.";

            int[,] matrix = new int[11, 13];
            int numRows = matrix.GetLength(0); // numRows értéke 11 lesz
            int numCols = matrix.GetLength(1); // numCols értéke 13 lesz
            for (int i = 0; i < numRows; i++)
            {
                for (int j = 0; j < numCols; j++)
                {
                    matrix[i, j] = i + j;
                }
            }

            List<int> listOfNumbers = new List<int>();
            List<string> listOfStrings = new List<string> { "Trust", "No", "One" };
            List<char> letters = new List<char>();
            letters.Add('a');
            letters.Add('b');
            letters[1] = 'c';
            for (int i = 0; i < letters.Count; i++)
            {
                Console.Write(letters[i]);
            }

            int[] numbers = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            List<int> squares = new List<int>();
            foreach (int n in numbers)
            {
                int squareNumber = n * n;
                Console.WriteLine($"{n}^2 = {squareNumber}");
                squares.Add(squareNumber);
            }

            /// FELADATOK ///

            Feladat(1);

            string[] szinek = { "Kör", "Káró", "Treff", "Pik" };
            string[] magasságok = { "2", "3", "4", "5",
                "6", "7", "8", "9", "10",
                "Jumbó", "Dáma", "Király", "Ász"};
            string[] kartyak = new string[szinek.Length * magasságok.Length];

            int lapszam = 0;

            for (int i = 0; i < szinek.Length; i++)
            {
                for (int j = 0; j < magasságok.Length; j++)
                {
                    kartyak[lapszam++] = $"{szinek[i]} {magasságok[j]}";
                }
            }

            foreach (string item in kartyak)
            {
                Console.Write(item + "\t");
            }

            Feladat(2);
            // Fisher-Yates keverés

            for (int i = 1 - 1; i <= kartyak.Length - 1; i++)
            {
                Random rndx = new Random();
                int j = rndx.Next(i, kartyak.Length);

                string temp = kartyak[j];
                kartyak[j] = kartyak[i];
                kartyak[i] = temp;

            }

            Console.Clear();
            foreach (string item in kartyak)
            {
                Console.Write(item + "\t");
            }

            Feladat(3);

            Console.Clear();
            Console.Write("Kérek egy számot: ");

            int N = int.Parse(Console.ReadLine());

            string[] szavak = new string[N];

            for (int i = 0; i < szavak.Length; i++)
            {
                Console.Write($"Kérem az {i + 1}. szót: ");
                szavak[i] = Console.ReadLine();
            }

            Console.Write("Kérek egy szót: ");
            string be = Console.ReadLine();
            int holVan = -1;
            int ind = 0;
            while (holVan == -1 && ind < szavak.Length)
            {
                if (szavak[ind] == be) holVan = ind;
                ind++;
            }

            if (ind > -1) Console.WriteLine($"Benne van a szótárban a szó!\nMéghozzá az {ind}. helyen!");
            else Console.WriteLine("Nincs benne a szó!");

            Feladat(4);


            List<string> szoLista = new List<string>();


            string beSzo = "";

            do
            {
                Console.Write("Kérek egy szót: ");
                beSzo = Console.ReadLine();

                if (beSzo != "STOP") szoLista.Add(beSzo);
            }
            while (beSzo != "STOP");

            Console.Write("A keresett szó: ");

            string bekertSzo = Console.ReadLine();
            int szoIndex = szoLista.IndexOf(bekertSzo);

            if (szoIndex > -1)
                Console.WriteLine($"A szó benne van a listában az {szoIndex} indexen.");
            else
                Console.WriteLine("A szó nincs benne a listában.");

            Feladat(5);

            List<string> nevek = new List<string>();
            List<int> eletkorok = new List<int>();
            List<bool> tapasztalat = new List<bool>();

            string beNev;

            do
            {
                Console.Write("Kérek egy nevet: ");
                beNev = Console.ReadLine();
                if (beNev != "")
                {
                    nevek.Add(beNev);
                    Console.Write("Kérek egy kort: ");
                    int beKor = int.Parse(Console.ReadLine());
                    eletkorok.Add(beKor);

                    Console.Write("Van tapasztalata (T/F): ");
                    string beTapasztalat = Console.ReadLine();

                    if (beTapasztalat == "T" || beTapasztalat == "t") tapasztalat.Add(true);
                    else tapasztalat.Add(false);
                }
            }
            while (beNev != "");


            int osszEletkor = 0;

            foreach (int item in eletkorok)
            {
                osszEletkor += item;
            }

            int atlagEletkor = 0;

            if (eletkorok.Count() > 0) atlagEletkor = osszEletkor / eletkorok.Count();

            Console.WriteLine($"Az átlagéletkor: {atlagEletkor}");

            int osszEletkorProgNelkul = 0;
            int dbProgNelkul = 0;


            for (int i = 0; i < nevek.Count; i++)
            {
                if (!tapasztalat[i])
                {
                    osszEletkorProgNelkul += eletkorok[i];
                    dbProgNelkul++;
                }
            }

            int atlagEletKorProgNelkul = 0;
            if (dbProgNelkul > 0) atlagEletKorProgNelkul = osszEletkorProgNelkul / dbProgNelkul;

            Console.WriteLine($"A Prog Tapasztalat nélküli átlagéletkor: {atlagEletKorProgNelkul}");

            if (eletkorok.Count() > 0)
            {

                int legidosebbIndex = -1;

                for (int i = 0; i < nevek.Count; i++)
                {
                    if (tapasztalat[i])
                    {
                        if (legidosebbIndex == -1) legidosebbIndex = i;
                        if (eletkorok[i] > eletkorok[legidosebbIndex]) legidosebbIndex = i;
                    }
                }

                Console.WriteLine($"A legidősebb {nevek[legidosebbIndex]}, kora: {eletkorok[legidosebbIndex]}.");
            }

            Feladat(6);

            int NN = 3;
            int M = 4;
            int[,] tömb = new int[NN, M];

            Random rnd = new Random();
            for (int i = 0; i < tömb.GetLength(0); i++)
            {
                for (int j = 0; j < tömb.GetLength(1); j++)
                {
                    tömb[i, j] = rnd.Next(0, 10);
                }
            }

            for (int i = 0; i < tömb.GetLength(0); i++)
            {
                for (int j = 0; j < tömb.GetLength(1); j++)
                {
                    Console.Write($"{tömb[i, j]} ");
                }
                Console.WriteLine();
            }


            int[,] mtx = new int[M, NN];
            for (int i = 0; i < tömb.GetLength(0); i++)
            {
                for (int j = 0; j < tömb.GetLength(1); j++)
                {
                    mtx[j, i] = tömb[i, j];
                }
            }

            for (int i = 0; i < mtx.GetLength(0); i++)
            {
                for (int j = 0; j < mtx.GetLength(1); j++)
                {
                    Console.Write($"{mtx[i, j]} ");
                }
                Console.WriteLine();
            }

            Feladat(8);

            Console.Write("N=? ");
            int szamN = int.Parse(Console.ReadLine());
            List<int> szamok = new List<int>();
            szamok.Add(szamN);

            int K = szamok.Last();

            do
            {
                if (K % 2 == 0) szamok.Add(K / 2);

                else szamok.Add(3 * K + 1);

                K = szamok.Last();

            } while (K != 1);

            Feladat(9);

            int[] x = { 1, 2, 3, 4, 5, 6, 7, 8 };

            for (int i = 0; i < x.Length / 2; i++)
            {
                int tmp = x[i];
                x[i] = x[x.Length - i - 1];
                x[x.Length - i - 1] = tmp;
            }
        }
    }
}
