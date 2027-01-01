---
tags: [egyetem, PMP]
---

# Tömbök, listák és bejárás

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Tömb
Azonos típusú rögzített méretű gyűjtemény. C# indexelése 0…Length−1. Referenciatípus, értékadás a referenciát másolja. Többdimenziós int[,] grid=new int[3,4], grid.GetLength(0); lépcsőzetes int[][] külön sorhosszal.
~~~csharp
int[] a = {3, 6, 1, 8, 4};
for (int i=0; i<a.Length; i++) Console.WriteLine(a[i]);
foreach (int k in a) Console.WriteLine(k);
~~~
foreach egyszerű bejárás, index vagy módosítás szükségénél for.
## Lista
List&lt;T&gt; változó elemszám; Count valós elemek, Capacity kapacitás; Add, Remove, RemoveAt, Insert, Contains. Középre beszúrás mozgatást okozhat.
~~~csharp
var xs = new List<int>();
xs.Add(5); xs.Add(9); xs.Insert(1, 7);
xs.Remove(5); // [7,9]
~~~
Lista szerkezetét foreach közben ne módosítsd; tömb mérete fix.
## Gyakorlat
Mátrix sorösszegek két ciklussal; véletlen tömb min/max; lista elemek eltávolítása visszafelé. Ha int[] b=a; b[0]=99; akkor a[0] is 99. Mi a 4-elemű tömb utolsó indexe? 3.

## Kapcsolódó jegyzetek
- [[PMP/02 - Ciklusok, véletlen számok és matematikai függvények|Ciklusok, véletlen számok és matematikai függvények]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/08 - Tömbalgoritmusok I – programozási tételek|Tömbalgoritmusok I – programozási tételek]] — A tömb bejárása az algoritmusok alapja.
- [[PMP/09 - Tömbalgoritmusok II – kiválogatás és szétválogatás|Tömbalgoritmusok II – kiválogatás és szétválogatás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/07 - Érték- és referenciatípusok, paraméterátadás|Érték- és referenciatípusok, paraméterátadás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/04 - Karakterek, szövegek és Caesar-rejtjel|Karakterek, szövegek és Caesar-rejtjel]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_03_tombok.pptx](https://docs.google.com/presentation/d/1kAM0iTWNMsFZ6ShNLrDFxBP-rrw3VrrU/edit?usp=drivesdk&ouid=113384768000437401573&rtpof=true&sd=true)
- [2_PmP_gyakorlati_jegyzet_03.pdf](https://drive.google.com/file/d/1ZvnMPIHkA0QimEYr4xbF1a0AzOcJu-Mx/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
