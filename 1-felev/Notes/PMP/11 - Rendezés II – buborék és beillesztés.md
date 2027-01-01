---
tags: [egyetem, PMP]
---

# Rendezés II – buborék és beillesztés

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

### Buborékrendezés (3.4)
~~~text
ciklus i ← n..2 csökkenően
    ciklus j ← 1..i−1
        ha x[j] > x[j+1]: csere x[j],x[j+1]
~~~
Futam végén maximum az intervallum végén. n(n−1)/2 összehasonlítás, legjobb 0 csere, legrosszabb ugyanennyi. Stabil, O(1) tár.
### Javított buborék (3.5) – utolsó csere indexe
~~~text
i ← n
amíg i ≥ 2
    idx ← 0
    ciklus j ← 1..i−1
        ha x[j] > x[j+1]
            csere x[j],x[j+1]
            idx ← j
    i ← idx
~~~
Utolsó csere után suffix rendezett, következő határ idx. Nincs csere → idx=0, megáll. Legjobb n−1, legrosszabb n(n−1)/2.
### Beillesztés (3.6)
~~~text
ciklus i ← 2..n
    j ← i
    amíg j > 1 ÉS x[j−1] > x[j]
        csere x[j−1],x[j]
        j ← j−1
~~~
### Javított beillesztés (3.7)
~~~text
ciklus i ← 2..n
    j ← i−1; segéd ← x[i]
    amíg j > 0 ÉS x[j] > segéd
        x[j+1] ← x[j]
        j ← j−1
    x[j+1] ← segéd
~~~
Legjobb n−1 összehasonlítás, legrosszabb n(n−1)/2; javított mozgatást csökkent. Stabil szigorú relációnál, O(1) tár; [4,3,1] → [3,4,1] → [1,3,4].
| Rendezés | Legjobb | Legrosszabb | Stabil |
|---|---|---|---|
| Minimumkiválasztás | Θ(n²) | Θ(n²) | általában nem |
| Buborék | Θ(n²) | Θ(n²) | igen |
| Javított buborék | Θ(n) | Θ(n²) | igen |
| Beillesztés és javított | Θ(n) | Θ(n²) | igen |
Vizsgán pontosan a forrás javított algoritmusait tudd magyarázni: utolsó csere indexe és segédváltozós eltolás.

## Kapcsolódó jegyzetek
- [[PMP/10 - Rendezés I – minimumkiválasztás|Rendezés I – minimumkiválasztás]] — Összehasonlításon alapuló rendezések.
- [[PMP/14 - Vizsgafelkészülés és algoritmuslista|Vizsgafelkészülés és algoritmuslista]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_11_rendezo_algoritmusok_2.pdf](https://drive.google.com/file/d/11wioXwGREyK6Y4bw0i27fDoLnEw-RT12/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
