namespace _1_felev_04_het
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

            char aChar = 'a';
            char newlineChar = '\n';
            string nullString = null;
            string emptyString = "";
            string question = " Vincent ! We happy?";
            double pi = 3.14159265359;
            string text = pi.ToString(); // "3.14159265359"
            bool isLetter = char.IsLetter('a'); // true
            bool isDigit = char.IsDigit('1'); // true
            bool isUpper = char.IsUpper('a'); // false
            char toLower = char.ToLower('A'); // 'a'
            int codeOfA = (int)'A'; // 65
            char letterZ = (char)90; // 'Z'
            string quote = "We should have shotguns for this kind of deal.";
            char firstChar = quote[0]; // 'W'
            char lastChar = quote[quote.Length - 1]; // '.'
            string anotherQuote = "They speak English in What?";
            char[] quoteAsArray = anotherQuote.ToCharArray();
            quoteAsArray[3] = 'Y';
            string modQuote = new string(quoteAsArray); // "TheY speak English in What ?"
            string[] words = { "Jack", "Rabbit ", "Slim 's" };
            string concatenated = String.Join('-', words); // "Jack -Rabbit -Slim 's"
            int result = String.Compare(" Marsellus ", "Jules"); // 1
            string nothing = "";
            string something = " ";
            bool isEmpty = String.IsNullOrEmpty(nothing); // true
            bool isEmptyToo = String.IsNullOrWhiteSpace(something); // true
            string Bquote = "Oh man , I shot Marvin in the face.";
            bool contains = Bquote.Contains('M'); // true
            int firstIdx = Bquote.IndexOf('I'); // 8
            int lastIdx = Bquote.LastIndexOf("in"); // 22
            int noIdx = Bquote.IndexOf(" Pumpkin "); // -1
            string Cquote = "Big Kahuna Burger ";
            string lower = Cquote.ToLower(); // big kahuna burger
            string inserted = Cquote.Insert(11, "Cheese "); // Big Kahuna Cheese Burger
            string removed = Cquote.Remove(Cquote.IndexOf("Kahuna "), 7); // Big Burger
            string replaced = Cquote.Replace('B', 'K'); // Kig Kahuna Kurger
            string substring = Cquote.Substring(4, 6); // Kahuna
            string[] splitted = Cquote.Split(' '); // { "Big", "Kahuna ", "Burger " }
            double normalTime = 13.0;
            int mrWolfeTime = 10;
            string expression = $"That 's {normalTime:F3} minutes away. I'll be there in {mrWolfeTime}."; // "That 's 13.000 minutes away. I'll be there in 10."

            /// FELADATOK ///

            Feladat(1);
            Console.Write("Kérem a szöveget: ");

            string beSzoveg = Console.ReadLine();

            int numBetuk = 0;
            int numSzamok = 0;
            int numMgh = 0;

            string mghk = "aeuioáéíöőúűóü";

            foreach (char karakter in beSzoveg)
            {
                if (char.IsLetter(karakter)) numBetuk++;

                if (char.IsDigit(karakter)) numSzamok++;

                if (mghk.Contains(karakter)) numMgh++;
            }

            Console.WriteLine($"Betűk száma: {numBetuk}, számok száma: {numSzamok}, mghk száma: {numMgh}");


            Feladat(2);
            string szoveg = "Géza kék az ég.";

            string kisbetus = szoveg.ToLower();
            string szokozNelkul = kisbetus.Replace(" ", "");

            szokozNelkul = szokozNelkul.Replace(".", "");
            szokozNelkul = szokozNelkul.Replace(",", "");

            string visszaFele = "";

            for (int i = szokozNelkul.Length - 1; i >= 0; i--)
            {
                visszaFele += szokozNelkul[i];
            }

            if (visszaFele == szokozNelkul) Console.WriteLine("Palindrom");
            else Console.WriteLine("Nem palindrom");
            Feladat(3);

            Console.Write("Adja meg a rendszámot: ");
            string be = Console.ReadLine();

            be = be.Replace(" ", "").Replace("-", "").ToUpper();
            string ki = be[0].ToString() + be[1].ToString() + " " + be[2].ToString() + be[3].ToString() + "-" + be[4].ToString() + be[5].ToString() + be[6].ToString();


            Console.WriteLine($"A rendszám sztenderd formátuma: {ki}");


            Feladat(6);
            Random rnd = new Random();
            string neptunKod = "";
            string NK = "AA12BB";
            int db = 0;

            while (NK != neptunKod && db < 10) // 
            {

                int rNum = rnd.Next((int)'A', (int)'Z');
                char betu = (char)rNum;

                neptunKod = betu.ToString();

                for (int i = 1; i < 6; i++)
                {
                    int betuE = rnd.Next(0, 2);

                    if (betuE == 0)
                    {
                        rNum = rnd.Next(48, 58); // 0-9
                    }
                    else
                    {
                        rNum = rnd.Next((char)'A', (char)'Z' + 1);
                    }

                    char betu2 = (char)rNum;

                    neptunKod += betu2;

                }

                Console.WriteLine(neptunKod);

                db++;
            }

            Feladat(8);

            string s = "Vincent;Vega;Vince\nMarsellus;Wallace;Big Man\nWinston;Wolf;The Wolf";
            string[] sorok = s.Split('\n');
            int sorSz = sorok.Length;
            int oszlopSz = sorok[0].Split(";").Length;

            string[,] feladatResult = new string[sorSz, oszlopSz];

            int j = 0;

            foreach (string sor in sorok)
            {
                string[] cells = sor.Split(";");

                for (int i = 0; i < cells.Length; i++)
                {
                    feladatResult[j, i] = cells[i];
                }
                j++;
            }
        }
    }
}
