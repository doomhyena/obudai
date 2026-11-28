using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace _1_felev_08_het
{
    enum Position
    {
        Goalkeeper, Forward, Winger, Defender
    }
    class Player
    {
        string name;
        Position pos;

        public Player(string name, Position pos)
        {
            this.name = name;
            this.pos = pos;
        }

        public Position Pos { get => pos; }

        public override string? ToString()
        {
            return $"{this.name} - {this.pos}";
        }
    }
    class Team
    {
        Player[] players;

        public int NumberOfPlayers { get; set; }

        public bool IsFull { get => this.NumberOfPlayers == 5; }

        public Team()
        {

            this.players = new Player[5];

            this.NumberOfPlayers = 0;
        }

        public bool IsIncluded(Player pl)
        {
            int i = 1 - 1; // 0
            int n = this.players.Length - 1;

            while ((i <= n) && !(this.players[i] == pl))
                i++;

            bool van = i <= n;

            return van;
        }

        public bool IsAvailable(Player pl)
        {

            int[] nums = new int[] { 1, 1, 2, 1 };

            for (int i = 0; i < this.NumberOfPlayers; i++)
            {
                int pos = (int)this.players[i].Pos;

                nums[pos]--;
            }

            if (nums[(int)pl.Pos] > 0) return true;
            else return false;
        }

        public void Include(Player pl)
        {

            if (!this.IsFull && !IsIncluded(pl) && IsAvailable(pl))

                this.players[this.NumberOfPlayers++] = pl;
        }
    }

    class Buffalo
    {
        int x;
        int y;
        bool aktiv;


        public int X { get => x; }
        public int Y { get => y; }
        public bool Aktiv { get => aktiv; }

        public Buffalo()
        {
            this.x = 0;
            this.y = 0;
            this.aktiv = true;
        }

        public void Move(Field f)
        {
            if (this.aktiv)
            {
                bool[] hova = new bool[3];

                hova[0] = f.AllowedPosition(X + 1, Y);
                hova[1] = f.AllowedPosition(X, Y + 1);
                hova[2] = f.AllowedPosition(X + 1, Y + 1);

                Random rnd = new Random();
                int szam;
                do
                {
                    szam = rnd.Next(0, 3);
                }
                while (!hova[szam]);

                if (szam == 0) x++;
                if (szam == 1) y++;
                if (szam == 2) { x++; y++; }
            }

        }

        public void Deactivate()
        {
            this.aktiv = false;
        }

        public void Show()
        {
            Console.SetCursorPosition(x, y);

            if (this.aktiv)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }

            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }

            Console.WriteLine("B");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }

    class Game
    {
        Field f;

        Buffalo[] bfs;

        public Game(int jatekterMerete, int bolenyekSzama)
        {
            this.f = new Field(jatekterMerete);
            this.bfs = new Buffalo[bolenyekSzama];

            for (int i = 0; i < bfs.Length; i++)
            {
                this.bfs[i] = new Buffalo();
            }
        }

        public bool IsOver
        {
            get
            {
                foreach (Buffalo item in bfs)
                {
                    if (item.X == this.f.TargetX && item.Y == this.f.TargetY) return true;
                }

                bool vanElo = false;

                foreach (Buffalo item in bfs)
                {
                    if (item.Aktiv) vanElo = true;
                }

                return !vanElo;
            }
        }
        public void VisualizeElements()
        {
            Console.Clear();

            this.f.Show();

            foreach (Buffalo item in bfs)
            {
                item.Show();

                item.Move(f);
            }
        }

        private void Shoot()
        {
            Console.SetCursorPosition(0, 20);
            Console.WriteLine("---------------------------");
            Console.Write("X=? ");
            int x = int.Parse(Console.ReadLine());

            Console.Write("Y=? ");
            int y = int.Parse(Console.ReadLine());


            foreach (Buffalo item in bfs)
            {
                if (item.X == x && item.Y == y)
                {
                    item.Deactivate();
                }
            }

        }
        public void Run()
        {
            while (!this.IsOver)
            {
                VisualizeElements();

                Shoot();
            }

            bool vanElo = false;
            foreach (Buffalo item in bfs)
            {
                if (item.Aktiv) vanElo = true;
            }

            if (vanElo) Console.WriteLine("A bölények nyertek!");
            else Console.WriteLine("A játékos nyert!");
        }
    }

    class Field
    {
        int m;
        public Field(int m)
        {
            this.m = m;
        }

        public int TargetX
        {
            get { return this.m - 1; }
        }

        public int TargetY
        {
            get { return this.m - 1; }
        }

        public bool AllowedPosition(int x, int y)
        {
            return x <= this.TargetX && y <= this.TargetY;
        }

        public void Show()
        {
            Console.SetCursorPosition(0, 0);

            for (int i = 0; i < this.m; i++)
            {
                Console.Write("-");
            }

            Console.WriteLine();

            for (int i = 1; i < this.m - 1; i++)
            {
                Console.Write("|");

                for (int j = 1; j < this.m - 1; j++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine("|");
            }

            for (int i = 0; i < this.m; i++)
            {
                Console.Write("-");
            }
        }
    }

    internal class Program
    {
        static Player[] RandomPlayers(int a)
        {
            Player[] players = new Player[a];

            Random rnd = new Random();

            for (int i = 0; i < players.Length; i++)
            {
                string nev = "P-" + (char)rnd.Next((int)'A', (int)'Z' + 1) + (char)rnd.Next((int)'A', (int)'Z' + 1); ;

                Position pos = (Position)rnd.Next(0, 4);

                players[i] = new Player(nev, pos);
            }

            return players;
        }

        static void ElsoFeladat()
        {
            Team csapat = new Team();
            Player[] valaszthatok = RandomPlayers(15);

            while (!csapat.IsFull)
            {
                Console.WriteLine("Választható játékosok:\n");
                for (int i = 0; i < valaszthatok.Length; i++)
                {
                    Console.WriteLine($"{i} -> {valaszthatok[i]}");
                }
                Console.Write("\nMelyiket adjuk a csapathoz?");
                int index = int.Parse(Console.ReadLine());

                csapat.Include(valaszthatok[index]);
            }
        }
        static void MasodikFeladat()
        {
            Console.Write("N=? ");
            int N = int.Parse(Console.ReadLine());

            Console.Write("M=? ");
            int M = int.Parse(Console.ReadLine());

            Game g = new Game(M, N);
            g.Run();

        }
        static void Main(string[] args)
        {

            Player p1 = new Player("Kiraly Gabor", Position.Goalkeeper);
            Player p2 = new Player("Szoboszlai Dominik", Position.Forward);

            Team ftc = new Team();

            bool a = ftc.IsIncluded(p1);
            ftc.Include(p1);
            bool b = ftc.IsIncluded(p1);
            ;
            ftc.Include(p2);
            ;

            ElsoFeladat();
            MasodikFeladat();
        }
    }
}
