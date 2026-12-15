using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace egyetemi_orai_munkak
{
    enum ShipClassType
    {
        Cargo,
        Military,
        Research,
        Mining,
        Colonial,
        Rescue
    }

    enum CrewStatusType
    {
        Active = 1,
        InCryosleep = 2,
        MissingInAction = 3,
        Deceased = 4
    }

    class Spaceship
    {
        private string nev;
        private ShipClassType osztaly;
        private int legenyzetLetszam;
        private CrewStatusType legenyzetAllapot;
        private int rakomanySuly;
        private DateTime utolsoUzenet;

        public string Nev { get { return nev; } }
        public ShipClassType Osztaly { get { return osztaly; } }
        public int LegenyzetLetszam { get { return legenyzetLetszam; } }
        public CrewStatusType LegenyzetAllapot { get { return legenyzetAllapot; } }
        public int RakomanySuly { get { return rakomanySuly; } }
        public DateTime UtolsoUzenet { get { return utolsoUzenet; } }

        public Spaceship(string adatsor)
        {
            string[] reszek = adatsor.Split(';');
            nev = reszek[0];
            osztaly = (ShipClassType)Enum.Parse(typeof(ShipClassType), reszek[1]);
            legenyzetLetszam = int.Parse(reszek[2]);
            legenyzetAllapot = (CrewStatusType)Enum.Parse(typeof(CrewStatusType), reszek[3]);
            rakomanySuly = int.Parse(reszek[4]);
            utolsoUzenet = DateTime.Parse(reszek[5]);
        }

        private int DaysSinceLastMessage(DateTime datum)
        {
            return (int)(datum - utolsoUzenet).TotalDays;
        }

        public bool NeedsRescue(DateTime datum)
        {
            if (legenyzetAllapot == CrewStatusType.MissingInAction ||
                legenyzetAllapot == CrewStatusType.Deceased)
                return true;

            if (legenyzetAllapot == CrewStatusType.Active &&
                DaysSinceLastMessage(datum) > 30)
                return true;

            if (legenyzetAllapot == CrewStatusType.InCryosleep &&
                DaysSinceLastMessage(datum) > 3650)
                return true;

            return false;
        }

        public override string ToString()
        {
            return $"{nev} ({osztaly})";
        }

        public string GetStatusReport(DateTime datum)
        {
            string mentesKell = NeedsRescue(datum) ? "Igen" : "Nem";
            string eredmeny = $"{ToString()}\n";
            eredmeny += $"Legénység: {legenyzetLetszam} ({legenyzetAllapot})\n";
            eredmeny += $"Utolsó üzenet: {DaysSinceLastMessage(datum)} days\n";
            eredmeny += $"Mentés szükséges: {mentesKell}";
            return eredmeny;
        }
    }

    class FleetHandler
    {
        private List<Spaceship> urhajok;
        private DateTime aktDatum;

        public FleetHandler(string fajlNev)
        {
            string[] sorok = File.ReadAllLines(fajlNev);
            aktDatum = DateTime.Parse(sorok[0]);
            urhajok = new List<Spaceship>();
            for (int i = 1; i < sorok.Length; i++)
            {
                urhajok.Add(new Spaceship(sorok[i]));
            }
        }

        public int TotalShipCount { get { return urhajok.Count; } }

        public bool HasAnyDeceasedCrew
        {
            get
            {
                for (int i = 0; i < urhajok.Count; i++)
                {
                    if (urhajok[i].LegenyzetAllapot == CrewStatusType.Deceased)
                        return true;
                }
                return false;
            }
        }

        public double AverageCargo(ShipClassType hajoosztaly)
        {
            double osszeg = 0;
            int darab = 0;
            for (int i = 0; i < urhajok.Count; i++)
            {
                if (urhajok[i].Osztaly == hajoosztaly)
                {
                    osszeg += urhajok[i].RakomanySuly;
                    darab++;
                }
            }
            if (darab == 0)
                return 0;
            return osszeg / darab;
        }

        public Spaceship[] GetShipsGroupByRisk()
        {
            Spaceship[] eredmeny = new Spaceship[urhajok.Count];
            int eleje = 0;
            int vege = urhajok.Count - 1;

            for (int i = 0; i < urhajok.Count; i++)
            {
                bool magas = (urhajok[i].Osztaly == ShipClassType.Cargo ||
                              urhajok[i].Osztaly == ShipClassType.Research) &&
                              urhajok[i].NeedsRescue(aktDatum);

                if (magas)
                    eredmeny[eleje++] = urhajok[i];
                else
                    eredmeny[vege--] = urhajok[i];
            }
            return eredmeny;
        }

        public string GetLargestCrewData(CrewStatusType allapot)
        {
            Spaceship legnagyobb = null;
            for (int i = 0; i < urhajok.Count; i++)
            {
                if (urhajok[i].LegenyzetAllapot == allapot)
                {
                    if (legnagyobb == null ||
                        urhajok[i].LegenyzetLetszam > legnagyobb.LegenyzetLetszam)
                        legnagyobb = urhajok[i];
                }
            }
            if (legnagyobb == null)
                return "";
            return legnagyobb.GetStatusReport(aktDatum);
        }

        public void GenerateReport()
        {
            Console.WriteLine($"A mai dátum: {aktDatum}.");
            Console.WriteLine($"A hajók összlétszáma: {TotalShipCount}.");
            Console.WriteLine("Átlagos rakomány mennyiség hajótípusok szerint:");

            ShipClassType[] osztalyok = (ShipClassType[])Enum.GetValues(typeof(ShipClassType));
            for (int i = 0; i < osztalyok.Length; i++)
            {
                Console.WriteLine($"  {osztalyok[i]}:  {AverageCargo(osztalyok[i])}");
            }

            Console.WriteLine("Részletes információk kockázat szerint csoportosítva:");
            Spaceship[] csoportositott = GetShipsGroupByRisk();
            for (int i = 0; i < csoportositott.Length; i++)
            {
                Console.WriteLine(csoportositott[i].GetStatusReport(aktDatum));
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            FleetHandler flotta = new FleetHandler("weyland-yutani.csv");
            flotta.GenerateReport();
        }
    }
}