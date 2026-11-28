using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.NetworkInformation;

namespace _1_felev_07_het
{
    /// ELMÉLET BEMUTATÁSA ///

    class Item
    {
        public void DoSomething() { }
    }
    class Player
    {
        string name;
        int score;
        public Player(string name) { }
        public void UseItem(Item item)
        {
            item.DoSomething();
        }
    }

    class Game
    {
        List<Player> players;
        public Game()
        {
            players = new List<Player>();
        }
    }

    class Point
    {
        int positionX;
        int positionY;
        public void Show()
        {
            Console.SetCursorPosition(positionX, positionY);
            Console.Write('*');
        }
        public void Show(char symbol)
        {
            Console.SetCursorPosition(positionX, positionY);
            Console.Write(symbol);
        }
        public void Show(char symbol, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Show(symbol);
        }
    }

    class Person
    {
        string name;
        double height;
        double weight;
        double BMI;
        public Person(string name)
        {
            this.name = name;
        }
        public Person(string name, double height, double weight, double BMI) : this(name)
        {
            this.height = height;
            this.weight = weight;
            this.BMI = BMI;
        }
        public Person(string name, double height, double weight) : this(name, height,
        weight, weight / (height * height))
        {
        }
    }

    class Circle
    {
        double radius;
        public double Radius
        {
            get { return radius; }
            set
            {
                if (0 < value)
                {
                    radius = value;
                }
            }
        }
        public double Area
        {
            get { return Math.Pow(radius, 2) * Math.PI; }
        }
    }

    class ComplexNumber
    {
        public double RealPart { get; set; }
        public double ImaginaryPart { get; set; }
    }

    /// FELADATOK ///

    class Mole
    {
        // vakond pozija
        int pos;

        public Mole()
        {
            this.pos = 0;
        }

        public Mole(int pos)
        {
            this.pos = pos;
        }

        public int Pos { get => pos; }

        public void TurnUp()
        {
            Console.SetCursorPosition(this.pos, 0);
            Console.WriteLine("M");
        }

        public void Hide(int a, int b)
        {
            Console.SetCursorPosition(this.pos, 0);
            Console.WriteLine(" ");
            Random rnd = new Random();
            this.pos = rnd.Next(a, b);
        }
    }

    class GroundControl
    {
        DateTime aktualisIdopont;
        List<Flight> flights = new List<Flight>();

        public GroundControl()
        {
            this.aktualisIdopont = DateTime.Now;
        }

        public void AddFlight(Flight flight)
        {
            flights.Add(flight);
        }

        private int AverageDelay()
        {
            int db = 0;
            int sumKeses = 0;

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].Allapot != Status.Canceled)
                {
                    db++;
                    sumKeses += flights[i].Keses;
                }
            }
            if (db == 0) return 0;
            return sumKeses / db;
        }

        public void DisplayFlightData()
        {
            for (int i = 0; i < flights.Count; i++)
            {
                Console.WriteLine(flights[i].AllData);
            }
            Console.WriteLine($"Average delay is {AverageDelay()} minutes.");
        }
    }

    enum Status
    {
        Scheduled, Delayed, Canceled
    }

    class Flight
    {
        string jaratszam;
        string celallomas;
        DateTime indulas;
        int keses;
        Status allapot;

        public string Jaratszam { get => jaratszam; }
        public string Celallomas { get => celallomas; }
        public DateTime Indulas { get => indulas; }
        public int Keses { get => keses; }
        internal Status Allapot { get => allapot; }

        public Flight(string jaratszam, string celallomas, DateTime indulas, int keses)
        {
            this.jaratszam = jaratszam;
            this.celallomas = celallomas;
            this.indulas = indulas;
            this.keses = keses;
            UpdateStatus();
        }

        public Flight(string jaratszam, string celallomas, DateTime indulas) :
            this(jaratszam, celallomas, indulas, 0)
        {
        }
        public void Delay(int mennyivel)
        {
            this.keses += mennyivel;
        }

        public void Cancel()
        {
            this.allapot = Status.Canceled;
        }

        private void UpdateStatus(Status all)
        {
            this.allapot = all;
        }
        public void UpdateStatus()
        {
            if (this.keses == 0) this.UpdateStatus(Status.Scheduled);
            else this.UpdateStatus(Status.Delayed);
        }

        public string AllData
        {
            get
            {
                string temp = $"Flight {this.jaratszam} is ";

                if (this.Allapot == Status.Scheduled) temp += $"on time. (STD {EstimatedDeparture()})";
                if (this.Allapot == Status.Canceled) temp += "cancelled.";
                if (this.Allapot == Status.Delayed) temp += $"delayed by {this.keses} minutes. (ETD {EstimatedDeparture()})";

                return temp;
            }
        }

        private DateTime EstimatedDeparture()
        {
            return this.indulas.AddMinutes(this.keses);
        }
    }

    enum Jegy
    {
        Elégtelen, // =0
        Elégséges, // =1
        Közepes, // =2
        Jó, // =3
        Jeles // =4
    }

    class ExamResult
    {
        string neptunKod;
        int pontszam;

        public string NeptunKod
        {
            get => neptunKod;
            set { if (value.Length == 6) this.neptunKod = value; }
        }
        public int Pontszam
        {
            get => pontszam;
            set { if (value >= 0 && value <= 100) this.pontszam = value; }
        }

        public ExamResult(string neptunKod, int pontszam)
        {
            this.NeptunKod = neptunKod;
            this.Pontszam = pontszam;
        }

        public ExamResult()
        {
            this.NeptunKod = NeptunGeneralas();
            Random rnd = new Random();
            this.pontszam = rnd.Next(101);
        }


        private string NeptunGeneralas()
        {
            string temp = String.Empty;
            Random rnd = new Random();
            temp += ((char)rnd.Next('A', 'Z' + 1)).ToString();

            for (int i = 0; i < 5; i++)
            {
                if (rnd.Next(2) == 0)
                    temp += ((char)rnd.Next('A', 'Z' + 1)).ToString();
                else temp += (rnd.Next(0, 10)).ToString();
            }

            return temp;
        }

        public bool Passed
        {
            get
            {
                if (this.Pontszam >= 50) return true; return false;
            }
        }

        public Jegy Grade(int[] ph)
        {
            int szint = 0;

            for (int i = 0; i < ph.Length; i++)
            {
                if (Pontszam >= ph[i]) szint = i;
            }

            return (Jegy)szint;
        }
    }

    internal class Program
    {
        public static void Feladat(int n)
        {
            Console.WriteLine($"{n}.feladat: ");
        }

        static void ElsoFeladat()
        {
            Mole m = new Mole();
            m.Hide(0, 10);

            Console.SetCursorPosition(0, 15);
            Console.Write("X= ");
            int tippX = int.Parse(Console.ReadLine());


            while (tippX != m.Pos)
            {
                m.TurnUp();

                Console.SetCursorPosition(0, 15);
                Console.Write("X= ");

                tippX = int.Parse(Console.ReadLine());
                m.Hide(0, 10);
                Thread.Sleep(1000);
            }

            m.TurnUp();
            Console.WriteLine("Eltaláltad. G A M E   O V E R");
        }

        static void MasodikFeladat()
        {
            GroundControl g = new GroundControl();

            Flight f1 = new Flight("LH1337", "London", DateTime.Now);
            Flight f2 = new Flight("W62221", "New York", DateTime.Now, 10);
            Flight f3 = new Flight("FR3586", "Berlin", DateTime.Now, 30);

            g.AddFlight(f1);
            g.AddFlight(f2);
            g.AddFlight(f3);
            g.DisplayFlightData();
        }
        static void HarmadikFeladat()
        {
            Console.Write("N=? ");
            int N = int.Parse(Console.ReadLine());

            ExamResult[] eredmények = new ExamResult[N];

            for (int i = 0; i < eredmények.Length; i++)
            {
                eredmények[i] = new ExamResult();
            }

            int[] ph = { 0, 50, 62, 74, 86 };

            int sum = 0;

            int maxPsz = 0;
            string maxNK = "";
            foreach (ExamResult item in eredmények)
            {
                if (item.Passed) Console.WriteLine($"{item.NeptunKod} - {item.Pontszam}");
                sum += item.Pontszam;
                if (item.Pontszam > maxPsz)
                {
                    maxPsz = item.Pontszam;
                    maxNK = item.NeptunKod;
                }
            }
            Console.WriteLine($"\nÁtlagos pontszám: {(double)sum / eredmények.Length}");
            Console.WriteLine($"Max pontszámos neptunkód: {maxNK}");
        }
        static void Main(string[] args)
        {
            Circle circle = new Circle();
            circle.Radius = 2.5;
            Console.WriteLine($"Area of the circle is {circle.Area}.");
            ElsoFeladat();
            MasodikFeladat();
            HarmadikFeladat();
        }
    }
}
