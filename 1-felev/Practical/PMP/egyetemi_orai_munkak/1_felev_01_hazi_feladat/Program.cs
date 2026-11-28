namespace _1_felev_01_hazi_feladat
{
    internal class Program
    {
        static int[] szulo;
        static int[] rang;

        static int Gyoker(int x)
        {
            int gyoker = x;
            while (szulo[gyoker] != gyoker)
            {
                gyoker = szulo[gyoker];
            }
            while (szulo[x] != gyoker)
            {
                int kovetkezo = szulo[x];
                szulo[x] = gyoker;
                x = kovetkezo;
            }
            return gyoker;
        }

        static void Egyesit(int a, int b)
        {
            int gyokerA = Gyoker(a);
            int gyokerB = Gyoker(b);
            if (gyokerA == gyokerB) return;
            if (rang[gyokerA] < rang[gyokerB])
            {
                int csere = gyokerA;
                gyokerA = gyokerB;
                gyokerB = csere;
            }
            szulo[gyokerB] = gyokerA;
            if (rang[gyokerA] == rang[gyokerB]) rang[gyokerA]++;
        }
        static void Main(string[] args)
        {
            int gyokerA = Gyoker(a);
            int gyokerB = Gyoker(b);
            if (gyokerA == gyokerB) return;
            if (rang[gyokerA] < rang[gyokerB])
            {
                int csere = gyokerA;
                gyokerA = gyokerB;
                gyokerB = csere;
            }
            szulo[gyokerB] = gyokerA;
            if (rang[gyokerA] == rang[gyokerB]) rang[gyokerA]++;
        }

        static void Main()
        {
            int dominokSzama = int.Parse(Console.ReadLine());

            int[] fokszam = new int[7];
            szulo = new int[7];
            rang = new int[7];
            bool[] szerepel = new bool[7];

            for (int i = 0; i < 7; i++)
            {
                szulo[i] = i;
                rang[i] = 0;
            }

            for (int i = 0; i < dominokSzama; i++)
            {
                string sor = Console.ReadLine();
                string[] reszek = sor.Split('|');
                int balErtek = int.Parse(reszek[0]);
                int jobbErtek = int.Parse(reszek[1]);

                fokszam[balErtek]++;
                fokszam[jobbErtek]++;
                szerepel[balErtek] = true;
                szerepel[jobbErtek] = true;
                Egyesit(balErtek, jobbErtek);
            }

            bool osszefuggo = true;
            int referenciagyoker = -1;
            for (int i = 0; i < 7; i++)
            {
                if (szerepel[i])
                {
                    if (referenciagyoker == -1)
                    {
                        referenciagyoker = Gyoker(i);
                    }
                    else if (Gyoker(i) != referenciagyoker)
                    {
                        osszefuggo = false;
                    }
                }
            }

            int paratlanokSzama = 0;
            for (int i = 0; i < 7; i++)
            {
                if (szerepel[i] && fokszam[i] % 2 != 0)
                {
                    paratlanokSzama++;
                }
            }

            bool letezikEulerUt = osszefuggo && (paratlanokSzama == 0 || paratlanokSzama == 2);

            if (letezikEulerUt)
            {
                Console.WriteLine("Y");
            }
            else
            {
                Console.WriteLine("N");
            }

            Console.ReadLine();
        }
    }
}
