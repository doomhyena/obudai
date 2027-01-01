---
tags: [egyetem, PMP]
---

# Tankönyvi kiegészítések – további algoritmusok

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Hatókör
A Sergyán-féle tankönyv jóval tovább terjed a PMP vizsgalistán. Ez kiegészítés, nem a 19 kötelező tétel helyettesítője.
## Halmaz és összefuttatás
Metszet: A minden elemén ellenőrizd B-beli tagságot; unió: egyesíts, duplikációt kerüld. Rendezett tömböknél két pointer: kisebbet léptetünk, egyenlőnél mindkettőt. Összefuttatás két rendezett tömbből rendezett kimenet, O(n+m); maradék átmásolása. Tételek összeépítése pl. egy bejárással számolni és keresni.
## Bináris keresés
Rendezett tömb kell. lo=0, hi=n−1; mid=lo+(hi−lo)/2. Ha x[mid]<cél, lo=mid+1; ha nagyobb, hi=mid−1; egyenlő, találat. Amíg lo≤hi. O(log n).
## Oszd meg és uralkodj
Mergesort: felez, rekurzívan rendez, összefuttat, Θ(n log n), O(n) segédtár. Quicksort: pivot szerinti partíció, részek rekurziója; átlagos O(n log n), rossz pivot O(n²). Shell: csökkenő lépésközönként beillesztés; idő lépésköztől függ. k-adik elem: partíció után csak megfelelő oldal.
## Optimalizálás
Dinamikus programozás: ismétlődő részprobléma, optimális részstruktúra; táblázat vagy memoizáció. 0–1 hátizsák: DP[i,w]=max(DP[i−1,w], érték_i+DP[i−1,w−súly_i]) ha belefér. Mohó választás lokálisan optimális, csak bizonyított esetben globálisan is; hátizsáknál nem általános. Visszalépés: részmegoldások, metszés, visszalépés.

## Kapcsolódó jegyzetek
- [[PMP/08 - Tömbalgoritmusok I – programozási tételek|Tömbalgoritmusok I – programozási tételek]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/09 - Tömbalgoritmusok II – kiválogatás és szétválogatás|Tömbalgoritmusok II – kiválogatás és szétválogatás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/10 - Rendezés I – minimumkiválasztás|Rendezés I – minimumkiválasztás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/13 - Rekurzív algoritmusok alkalmazásai|Rekurzív algoritmusok alkalmazásai]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [1_ProblemamegoldasProgramozassal_NSXPP1HBNF.pdf](https://drive.google.com/file/d/1RVq25dZtFUnBtU9-4AwctRi1bVDuT--o/view?usp=drivesdk)
- [2_ProblemamegoldasProgramozassal_NSXPP1PBNF.pdf](https://drive.google.com/file/d/1QgE6za2LfhctDZpgb3W4e6SMz-lqWEaD/view?usp=drivesdk)
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
