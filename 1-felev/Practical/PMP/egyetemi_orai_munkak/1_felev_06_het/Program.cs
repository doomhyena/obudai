using System.Text;

namespace _1_felev_06_het
{
    /// ELMÉLET BEMUTATÁSA ///

    /*
     
    class BankClient
    {
        public string name;
        string userID;
        private DateTime dateOfBirth;
        public double balance;
    }

    class BankClient
    {
        private string name;
        public void SetName(string clientName)
        {
            name = clientName;
        }
        public string[] GetFirstnameAndLastname()
        {
            string[] firstAndLast = name.Split(' ');
            return firstAndLast;
        }
     
     */

    class BankClient
        {
            string userID;
            double balance;
            public BankClient(string userID)
            {
                this.userID = userID;
                this.balance = 1.0;
            }
            private bool HasPositiveBalance()
            {
                bool positiveBalance = this.balance > 0;
                return positiveBalance;
            }
            public string GetClientStatus(DateTime currentDate)
            {
                if (this.HasPositiveBalance())
                {
                    return $"UserID {userID} has positive balance at {currentDate}";
                }
                else
                {
                    return $"UserID {userID} does not have a positive balance at { currentDate }";
                }
            }
        }

    /// FELADATOK ///

    class Runner
    {
        string nev;
        int sorSzam;
        int sebesseg; // m/s
        int tav; // m

        public Runner(string név, int sorSzám, int sebesség)
        {
            this.nev = név;
            this.sorSzam = sorSzám;
            this.sebesseg = sebesség;
            this.tav = 0;
        }

        public void RefreshDistance(int mp)
        {
            this.tav += mp * this.sebesseg;
        }

        public void Show()
        {
            Console.SetCursorPosition(this.tav, this.sorSzam);
            Console.Write(this.nev[0]);

        }

        public int GetDistance()
        {
            return this.tav;
        }
    }

    class Caesar
    {

        int kulcs;

        public Caesar(int kulcs)
        {
            this.kulcs = kulcs;
        }

        private string TransformMessage(string uzenet, int kulcs)
        {
            int s = kulcs;
            int idx0 = 'a';
            string result = String.Empty;
            foreach (char a in uzenet)
            {
                char c = (char)(idx0 + ((int)a - idx0 + s));
                result += c;
            }
            return result;

        }
        public string Encode(string uzenet)
        {
            return TransformMessage(uzenet, this.kulcs);

        }

        public string Decode(string uzenet)
        {
            return TransformMessage(uzenet, -this.kulcs);
        }
    }

    class Book
    {
        string szerző;
        string cím;
        int kiadásÉve;
        private int oldalSzám;

        public Book(string cím, string szerző, int kiadásÉve, int oldalSzám)
        {
            this.szerző = szerző;
            this.cím = cím;
            this.kiadásÉve = kiadásÉve;
            this.oldalSzám = oldalSzám;
        }

        public string AllData()
        {
            return $"{this.szerző}: {this.cím}, {this.kiadásÉve} ({this.oldalSzám} pages)";
        }
    }

    internal class Program
    {
        public static void Feladat(int n)
        {
            Console.WriteLine($"{n}.feladat: ");
        }

            static void Main(string[] args)
        {
            /// ELMÉLET BEMUTATÁSA ///

            BankClient tio = new BankClient(" TIO1939 ");
            string status = tio.GetClientStatus(DateTime.Now);

            /// FELADATOK ///

            Feladat(1);

            Book b = new Book("The Hobbit - or There and Back Again", "J.R.R. Tolkien", 1937, 312);

            Console.WriteLine(b.AllData());
            
            Feladat(3);
            Runner r1 = new Runner("Alma", 2, 4);
            Runner r2 = new Runner("Körte", 5, 3);

            int cel = 30;

            r1.Show();
            r2.Show();

            System.Threading.Thread.Sleep(3000);

            while (r2.GetDistance() < cel && r1.GetDistance() < cel)
            {
                Console.Clear();
                r1.RefreshDistance(1);
                r2.RefreshDistance(1);
                r1.Show();
                r2.Show();
                System.Threading.Thread.Sleep(1000);
            }

            Feladat(4);

            Caesar kodolo = new Caesar(3);
            string eredeti = "Hello World! Hello ÓE!";
            string kodolt = kodolo.Encode(eredeti);
            string deKodolt = kodolo.Decode(kodolt);

            Console.WriteLine($"Eredeti szöveg: {eredeti}");
            Console.WriteLine($"Rejtjelezett szöveg: {kodolt}");
            Console.WriteLine($"Visszafejtett szöveg: {deKodolt}");

        }
    }
}
