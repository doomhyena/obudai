---
tags: [egyetem, PMP]
---

# Objektumorientált programozás – osztályok

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Egységbezárás
Állapot (mező) és viselkedés (metódus) egy objektumban. Osztály példányok szerkezete. private belső, public publikus hozzáférés. Konstruktor neve osztály neve, nincs visszatérési típusa; this aktuális példány.
~~~csharp
class Snail
{
    private readonly string name;
    public int Position { get; private set; }
    public static int Count { get; private set; }
    public Snail(string name)
    {
        this.name = name;
        Count++;
    }
    public void Move(int step)
    {
        if (step >= 0) Position += step;
    }
    public override string ToString() => name + ": " + Position;
}
~~~
Csigafutam: név, sáv, pozíció, mozgás; külön csigapéldányok, a verseny őket tároló objektum lehet.
## Speciális tagok
Property getter/setter, automatikus vagy ellenőrző logika. readonly mező konstruktorban beállítható. static osztályszintű, nincs this. ToString emberi reprezentáció. Túlterhelés azonos név különböző paraméterlista; != felüldefiniálás.
## Kapcsolatok
Függőség: metódus átmenetileg használ egy objektumot. Asszociáció: hivatkozást tárol. Aggregáció/kompozíció egész–rész viszony. Világos felelősség, kevés felesleges függőség.
> [!question] Hová kerül a példányonkénti pozíció? Hány példány létezik két new Snail(...) után?

## Kapcsolódó jegyzetek
- [[PMP/05 - Fájlok, könyvtárak, OOP bevezetés|Fájlok, könyvtárak, OOP bevezetés]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/07 - Érték- és referenciatípusok, paraméterátadás|Érték- és referenciatípusok, paraméterátadás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/08 - Tömbalgoritmusok I – programozási tételek|Tömbalgoritmusok I – programozási tételek]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_06_oop_2.pdf](https://drive.google.com/file/d/1Q-rjRbtQqVzHGmDiZp0KcK1MvTxCMQSW/view?usp=drivesdk)
- [2_PmP_gyakorlati_jegyzet_06.pdf](https://drive.google.com/file/d/1wpJZFTAzaEPjEXEP4kGmrsharzpNW39k/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
