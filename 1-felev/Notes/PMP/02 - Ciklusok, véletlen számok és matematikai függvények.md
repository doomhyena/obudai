---
tags: [egyetem, PMP]
---

# Ciklusok, véletlen számok és matematikai függvények

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Ciklusok
while előfeltételes: akár nulla iteráció; do…while utófeltételes: legalább egy; for inicializálás, feltétel, léptetés. Ciklusinvariáns minden iteráció után igaz állítás. A leálláshoz a feltételnek végül hamissá kell válnia.
~~~csharp
int sum = 0;
for (int i=1; i<=10; i++) sum += i;
Console.WriteLine(sum); // 55
int input;
do {
    Console.Write("Pozitív egész: ");
} while (!int.TryParse(Console.ReadLine(), out input) || input <= 0);
~~~
break kilép, continue a következő iterációra ugrik. Egymásba ágyazott 3×4 ciklus 12 iteráció. Figyelj < és <= eltérésére.
## Véletlen számok, matematika
~~~csharp
Random rng = new Random();
int dice = rng.Next(1, 7); // 1…6
double u = rng.NextDouble(); // [0,1)
~~~
Felső határ kizárt; pszeudovéletlen generátor maggal ismételhető. Math.Abs, Sqrt, Pow, Round, Min, Max, PI, szögfüggvények radiánban. Lebegőpontos hibákra figyelj.
## Gyakorlat
100 dobás, hatosok száma; adott intervallumban véletlen szám; n osztói 1…n bejárással; ciklustábla. Melyik ciklus kell, ha nem tudjuk előre az ismétlésszámot?

## Kapcsolódó jegyzetek
- [[PMP/01 - Utasítások, változók és elágazások|Utasítások, változók és elágazások]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/03 - Tömbök, listák és bejárás|Tömbök, listák és bejárás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/08 - Tömbalgoritmusok I – programozási tételek|Tömbalgoritmusok I – programozási tételek]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/12 - Rekurzív algoritmusok alapjai|Rekurzív algoritmusok alapjai]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_02_valtozok.pptx](https://docs.google.com/presentation/d/1D6qx8UwhpNOpHL4tN9oETZUqeWGO0iiz/edit?usp=drivesdk&ouid=113384768000437401573&rtpof=true&sd=true)
- [2_PmP_gyakorlati_jegyzet_02.pdf](https://drive.google.com/file/d/1y2wgsFVsUthqO6KZnnzQyz1jYNrAAb4H/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
