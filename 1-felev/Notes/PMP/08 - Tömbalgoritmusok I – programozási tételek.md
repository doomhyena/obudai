---
tags: [egyetem, PMP]
---

# Tömbalgoritmusok I – programozási tételek

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Notáció
A vizsga és tankönyv pszeudokódjai 1-től n-ig indexelnek; C# 0-tól n−1-ig. P(x) logikai tulajdonság. Bejárások O(n) legrosszabb idő, O(1) extra tár.
### Sorozatszámítás (2.1)
~~~text
s ← 0
ciklus i ← 1..n: s ← s+x[i]
vissza s
~~~
Invariáns: s az első i elem összege. Általános művelethez semleges elem: szorzásnál 1.
### Eldöntés (2.2, 2.3, 2.5)
~~~text
i ← 1
amíg i ≤ n ÉS ¬P(x[i]): i ← i+1
vissza (i ≤ n)
~~~
Teljes bejárás változat: van←hamis; minden elemnél van←van VAGY P(x[i]). Minden elem P? Kezdd igaz értékkel, ÉS-sel vagy első ellenpélda keresésével. Üres tömb: van hamis, minden igaz.
### Lineáris keresés (2.7, 2.8)
~~~text
i ← 1
amíg i ≤ n ÉS ¬P(x[i]): i ← i+1
van ← (i ≤ n)
vissza (van, i ha van)
~~~
Teljes bejárásos változat minden indexet vizsgál, megfelelőnél megtartja a kívánt találatot. Ha garantált a találat, kiválasztásnál korlát elhagyható csak e feltétellel.
### Megszámlálás (2.9)
~~~text
db ← 0
ciklus i ← 1..n
    ha P(x[i]): db ← db+1
vissza db
~~~
### Maximumkiválasztás (2.10)
~~~text
maxi ← 1
ciklus i ← 2..n
    ha x[i] > x[maxi]: maxi ← i
vissza maxi
~~~
n≥1, n−1 összehasonlítás, első maximum azonos értéknél.
## Gyakorlat
[3,6,1,8,4] összeg 22, párosok száma 3, max index 4, első 5-nél nagyobb index 2 (1-alapú). Futsal csapat: Player és Position enum; számold pozíciókat, ellenőrizd szükséges létszámot. Miért nem indulunk max=0-val?

## Kapcsolódó jegyzetek
- [[PMP/03 - Tömbök, listák és bejárás|Tömbök, listák és bejárás]] — A tömb bejárása az algoritmusok alapja.
- [[PMP/07 - Érték- és referenciatípusok, paraméterátadás|Érték- és referenciatípusok, paraméterátadás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/09 - Tömbalgoritmusok II – kiválogatás és szétválogatás|Tömbalgoritmusok II – kiválogatás és szétválogatás]] — Egyszerűből összetett programozási tételek.
- [[PMP/10 - Rendezés I – minimumkiválasztás|Rendezés I – minimumkiválasztás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/14 - Vizsgafelkészülés és algoritmuslista|Vizsgafelkészülés és algoritmuslista]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/02 - Ciklusok, véletlen számok és matematikai függvények|Ciklusok, véletlen számok és matematikai függvények]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/06 - Objektumorientált programozás – osztályok|Objektumorientált programozás – osztályok]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/13 - Rekurzív algoritmusok alkalmazásai|Rekurzív algoritmusok alkalmazásai]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/15 - Tankönyvi kiegészítések – további algoritmusok|Tankönyvi kiegészítések – további algoritmusok]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_08_tomb_algoritmusok_1.pdf](https://drive.google.com/file/d/1IXr9pCweyzdjkn28eymH9-EkMC9tZphT/view?usp=drivesdk)
- [2_PmP_gyakorlati_jegyzet_08.pdf](https://drive.google.com/file/d/1HS0bPFCGa-uyKqRROCtn9lY7LLzxPJC2/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
