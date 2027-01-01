---
tags: [egyetem, PMP]
---

# Utasítások, változók és elágazások

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Algoritmus és program
Algoritmus véges, egyértelmű műveletsor bemenettől kimenetig; program konkrét nyelven. C# statikusan típusos, deklaráció, inicializálás, későbbi értékadás külön lépések.
| Típus | Példa | Megjegyzés |
|---|---|---|
| int | 42 | 32 bites előjeles egész |
| byte | 255 | 8 bit, 0…255 |
| double | 3.14 | lebegőpontos |
| bool | true | logikai |
| char/string | 'a' / "alma" | karakter és szöveg |
Operátorok: + − * / %, összehasonlítás == != < > <= >=; &&, ||, !. Egész osztás levágja a tört részt (7/2=3). Típuskonverzió explicit (double), int.TryParse. Az = értékadás, == összehasonlítás.
## Elágazás és bemenet
~~~csharp
Console.Write("Szám: ");
if (int.TryParse(Console.ReadLine(), out int n))
{
    if (n % 2 == 0) Console.WriteLine("páros");
    else Console.WriteLine("páratlan");
}
else Console.WriteLine("Hibás adat");
~~~
Az if feltétele bool; több alternatíva else if, else vagy switch. Határeseteket tesztelj. Console.ReadLine stringet ad.
## Gyakorlat
Két egész átlaga (a+(double)b)/2; három érték maximuma; teszt egyenlő és negatív értékekkel. Írd le pszeudokódban bemenet, feltétel, kimenet.
> [!question] Miért 2 a double x=5/2 eredménye? Miért nem ugyanaz az = és ==?

## Kapcsolódó jegyzetek
- [[PMP/02 - Ciklusok, véletlen számok és matematikai függvények|Ciklusok, véletlen számok és matematikai függvények]] — Kapcsolódó előismeret vagy alkalmazás.
- [[IMA/01 - Számrendszerek és számábrázolás.excalidraw|Számrendszerek és számábrázolás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[IMA/08 - Kijelentéslogika.excalidraw|Kijelentéslogika]] — A logikai műveletek programfeltételek.
- [[IMA/09 - Logikai formulák és normálformák.excalidraw|Logikai formulák és normálformák]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/04 - Karakterek, szövegek és Caesar-rejtjel|Karakterek, szövegek és Caesar-rejtjel]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_00_kovetelmenyek.pdf](https://drive.google.com/file/d/1SiRet-RLh14AMdbAxmWyvttraXk9bLO5/view?usp=drivesdk)
- [2_PmP_gyakorlati_jegyzet_01.pdf](https://drive.google.com/file/d/1X3E5VMp4444mGVPcBH0jA2FRllmryMtv/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
