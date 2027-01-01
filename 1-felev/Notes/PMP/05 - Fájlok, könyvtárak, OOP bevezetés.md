---
tags: [egyetem, PMP]
---

# Fájlok, könyvtárak, OOP bevezetés

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## System.IO
Path.Combine, File.Exists, Directory.Exists/CreateDirectory/GetFiles/GetDirectories. Relatív elérési út futási könyvtárhoz képest. ReadAllLines, ReadAllText, WriteAllLines, AppendAllText; nagy fájlra StreamReader/Writer vagy File.ReadLines. Törlésnél ellenőrizd útvonalat.
~~~csharp
string path = Path.Combine("data", "items.txt");
if (File.Exists(path))
{
    foreach (string line in File.ReadLines(path))
        if (int.TryParse(line, out int x))
            Console.WriteLine(x * 2);
}
~~~
using gondoskodik erőforrás felszabadításáról; kódolás, üres sor, hiányzó fájl, jogosultság és hibás formátum.
## Paradigmák
Imperatív utasítássor és állapot; deklaratív mit, nem feltétlenül hogyan; procedurális eljárások; OOP állapot és viselkedés összetartozó egységben. Osztály = típus, objektum = példány, new létrehoz, konstruktor inicializál.
~~~csharp
class Player
{
    private string name;
    public Player(string name) { this.name = name; }
    public string Name => name;
}
~~~
A gyakorlat fájlművelet, az előadás OOP. Egy alkalmazás együtt használja: beolvas → objektummá alakít → feldolgoz → kiír.

## Kapcsolódó jegyzetek
- [[PMP/04 - Karakterek, szövegek és Caesar-rejtjel|Karakterek, szövegek és Caesar-rejtjel]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/06 - Objektumorientált programozás – osztályok|Objektumorientált programozás – osztályok]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/07 - Érték- és referenciatípusok, paraméterátadás|Érték- és referenciatípusok, paraméterátadás]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_05_oop_1.pdf](https://drive.google.com/file/d/1O5fMMwQT4GOQE43eWfVwm9BV8Ok2fmhd/view?usp=drivesdk)
- [2_PmP_gyakorlati_jegyzet_05.pdf](https://drive.google.com/file/d/1d3-UiJkdDQQpOGj7bAgK6mahRjujaBTf/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
