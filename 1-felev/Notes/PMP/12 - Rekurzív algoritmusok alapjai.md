---
tags: [egyetem, PMP]
---

# Rekurzív algoritmusok alapjai

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Rekurzió
Önhívás kisebb problémára. Báziseset + előrehaladás + részeredmény összekapcsolása. Hívási verem tárolja aktív kereteket; túl mély hívás stack overflow.
### Faktoriális (4.1, 4.2)
~~~text
FactIter(n): s←1; ciklus i←2..n: s←s*i; vissza s
Fact(n):
    ha n=0: vissza 1
    vissza n*Fact(n−1)
~~~
n nemnegatív. O(n) idő, iteratív O(1), rekurzív O(n) veremtár. Fact(4)=24.
### Fibonacci (4.3, 4.4)
~~~text
Fib(n):
    ha n≤1: vissza n
    vissza Fib(n−1)+Fib(n−2)
FibIter(n):
    a←0; b←1
    ciklus i←1..n: (a,b)←(b,a+b) egyszerre
    vissza a
~~~
Naiv rekurzív exponenciális O(2ⁿ), O(n) mélység; iteratív Θ(n), O(1) tár. F₀=0,F₁=1; F₆=8. Memoizáció elkerüli újraszámolást.
### Hanoi (4.9)
~~~text
Hanoi(n,forrás,cél,segéd):
    ha n=0: vissza
    Hanoi(n−1,forrás,segéd,cél)
    mozgasd felső korongot forrás → cél
    Hanoi(n−1,segéd,cél,forrás)
~~~
Nagyobb nem kerül kisebbre; M(n)=2M(n−1)+1 ⇒ 2ⁿ−1, O(n) veremmélység.
## PMPHF016 – súlyozott szavak
a=1,…,z=26; szó súlya betűsúlyok összege. Forrás: fájlból olvasott szöveg legalább W súlyú szavai közül N leggyakoribb, végül betűrend szerint csökkenően, vesszővel elválasztva. Beolvasás → szavakra bontás/normalizálás → súly → gyakoriság → rangsorolás a PDF szerinti holtversennyel → kimeneti sorrend. Két rendezés nem azonos. fox=45, rabbit=52. A leadott kód és visszajelzésből határeset és formátumteszt fontos; személyes adatok nélkül.

## Kapcsolódó jegyzetek
- [[PMP/02 - Ciklusok, véletlen számok és matematikai függvények|Ciklusok, véletlen számok és matematikai függvények]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/13 - Rekurzív algoritmusok alkalmazásai|Rekurzív algoritmusok alkalmazásai]] — Bázisesetből összetett rekurzív algoritmusok.
- [[PMP/14 - Vizsgafelkészülés és algoritmuslista|Vizsgafelkészülés és algoritmuslista]] — Kapcsolódó előismeret vagy alkalmazás.
- [[IMA/03 - Sorozatok és rekurzió.excalidraw|Sorozatok és rekurzió]] — Sorozat és rekurzív függvényhívás.
- [[IMA/04 - Bizonyítási módszerek.excalidraw|Bizonyítási módszerek]] — Kapcsolódó előismeret vagy alkalmazás.
- [[IMA/12 - Kombinatorika.excalidraw|Kombinatorika]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [PMPHF016_A3Z920.cs](https://drive.google.com/file/d/1k5owjD0t7947O8BJCYaxo_RCP1L8g2iW/view?usp=drivesdk)
- [a3z920.html](https://drive.google.com/file/d/1S5ZJUwwZtJh3v_vj0S8B2s3Mobgxq0fl/view?usp=drivesdk)
- [combined.pdf](https://drive.google.com/file/d/11_cR4XrWxWdaRL6h5yyDFDP7O8XmHeg5/view?usp=drivesdk) — nem olvasható
- [image_page0.png](https://drive.google.com/file/d/1R5ke7djbjkDESADtMdvKrF2ofs2bwU3U/view?usp=drivesdk) — nem olvasható
- [PMPHF016.pdf](https://drive.google.com/file/d/1s_2n3iSJ566IzDLbSfRgJY2_xeQLI6AP/view?usp=drivesdk)
- [intro.html](https://drive.google.com/file/d/17S7cMvwLb1tOt-9qM5cCm6htVzKYM0dk/view?usp=drivesdk)
- [2_pmp_ea_12_rekurzio_alapok.pdf](https://drive.google.com/file/d/15XvFUEMHqRlxPb4Rp7gDbq3OrIyYA4XS/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
