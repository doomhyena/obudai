using System;
using System.Collections.Generic;
using System.IO;

namespace _1_felev_02_hazi_feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] bemeneti = File.ReadAllLines("input.txt");

            string[] elsoSor = bemeneti[0].Split(' ');
            int minimalisSuly = int.Parse(elsoSor[0]);
            int gyakorisag = int.Parse(elsoSor[1]);

            string teljesSzoveg = "";
            for (int i = 1; i < bemeneti.Length; i++)
            {
                if (i > 1)
                    teljesSzoveg += " ";
                teljesSzoveg += bemeneti[i];
            }

            List<string> szavak = new List<string>();
            string aktualisSzo = "";
            for (int i = 0; i < teljesSzoveg.Length; i++)
            {
                char karakter = teljesSzoveg[i];
                if (char.IsLetter(karakter))
                {
                    aktualisSzo += char.ToLower(karakter);
                }
                else
                {
                    if (aktualisSzo.Length > 0)
                    {
                        szavak.Add(aktualisSzo);
                        aktualisSzo = "";
                    }
                }
            }
            if (aktualisSzo.Length > 0)
                szavak.Add(aktualisSzo);

            List<string> egyediSzavak = new List<string>();
            List<int> elofordulasok = new List<int>();

            for (int i = 0; i < szavak.Count; i++)
            {
                string szo = szavak[i];
                int suly = SzamitSuly(szo);
                if (suly < minimalisSuly)
                    continue;

                int index = SzoIndexe(egyediSzavak, szo);
                if (index == -1)
                {
                    egyediSzavak.Add(szo);
                    elofordulasok.Add(1);
                }
                else
                {
                    elofordulasok[index]++;
                }
            }

            if (egyediSzavak.Count == 0)
            {
                File.WriteAllText("output.txt", "Not Found!");
                return;
            }

            int[] rendezettElofordulasok = new int[elofordulasok.Count];
            for (int i = 0; i < elofordulasok.Count; i++)
                rendezettElofordulasok[i] = elofordulasok[i];
            CsokkCsorend(rendezettElofordulasok);

            int kuszobertek;
            if (gyakorisag >= rendezettElofordulasok.Length)
                kuszobertek = rendezettElofordulasok[rendezettElofordulasok.Length - 1];
            else
                kuszobertek = rendezettElofordulasok[gyakorisag - 1];

            List<string> eredmeny = new List<string>();
            for (int i = 0; i < egyediSzavak.Count; i++)
            {
                if (elofordulasok[i] >= kuszobertek)
                    eredmeny.Add(egyediSzavak[i]);
            }

            CsokkAbece(eredmeny);

            string kimenet = "";
            for (int i = 0; i < eredmeny.Count; i++)
            {
                if (i > 0)
                    kimenet += ",";
                kimenet += eredmeny[i];
            }

            File.WriteAllText("output.txt", kimenet);

            Console.ReadLine();
        }

        static int SzamitSuly(string szo)
        {
            int osszeg = 0;
            for (int i = 0; i < szo.Length; i++)
            {
                osszeg += szo[i] - 'a' + 1;
            }
            return osszeg;
        }

        static int SzoIndexe(List<string> lista, string ertek)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] == ertek)
                    return i;
            }
            return -1;
        }

        static void CsokkCsorend(int[] tomb)
        {
            for (int i = 0; i < tomb.Length - 1; i++)
            {
                for (int j = 0; j < tomb.Length - 1 - i; j++)
                {
                    if (tomb[j] < tomb[j + 1])
                    {
                        int csere = tomb[j];
                        tomb[j] = tomb[j + 1];
                        tomb[j + 1] = csere;
                    }
                }
            }
        }
        static void CsokkAbece(List<string> lista)
        {
            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = 0; j < lista.Count - 1 - i; j++)
                {
                    if (String.Compare(lista[j], lista[j + 1]) < 0)
                    {
                        string csere = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = csere;
                    }
                }
            }
        }
    }
}
