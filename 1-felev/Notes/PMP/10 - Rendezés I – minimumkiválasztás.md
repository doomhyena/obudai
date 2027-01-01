---
tags: [egyetem, PMP]
---

# Rendezés I – minimumkiválasztás

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Rendezési cél
Az eredeti elemek permutációja növekvő sorrendben; helyben O(1) extra tár, stabil az azonos kulcsúak relatív sorrendjét megőrzi. Összehasonlítások, cserék, mozgatások, futási idő és tér.
### Minimumkiválasztás (3.3)
~~~text
ciklus i ← 1..n−1
    mini ← i
    ciklus j ← i+1..n
        ha x[j] < x[mini]: mini ← j
    csere x[i],x[mini]
~~~
Invariáns: i. futam után első i elem rendezett, azok a legkisebbek. Csere kihagyható mini=i esetén. [4,3,1,8,6] → [1,3,4,8,6] → [1,3,4,6,8]. Mindig n(n−1)/2 összehasonlítás, max n−1 valódi csere. Θ(n²), általában nem stabil, O(1) tár.
## Futásidő
O(f(n)) aszimptotikus felső korlát; Θ szoros nagyságrend. Bejárás O(n), két teljes egymásba ágyazott ciklus O(n²), felezés O(log n). Különítsd legjobb, átlagos és legrosszabb esetet.
> [!question] Miért nem javul rendezett tömbnél? Hogyan ellenőrzöd a helyességet? Miért nem stabil a távoli csere?

## Kapcsolódó jegyzetek
- [[PMP/08 - Tömbalgoritmusok I – programozási tételek|Tömbalgoritmusok I – programozási tételek]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/11 - Rendezés II – buborék és beillesztés|Rendezés II – buborék és beillesztés]] — Összehasonlításon alapuló rendezések.
- [[PMP/14 - Vizsgafelkészülés és algoritmuslista|Vizsgafelkészülés és algoritmuslista]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/09 - Tömbalgoritmusok II – kiválogatás és szétválogatás|Tömbalgoritmusok II – kiválogatás és szétválogatás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/15 - Tankönyvi kiegészítések – további algoritmusok|Tankönyvi kiegészítések – további algoritmusok]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_10_rendezo_algoritmusok_1.pdf](https://drive.google.com/file/d/1Kian4FKvVjFoWIMfBAvG8HPJxiPhj7nE/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
