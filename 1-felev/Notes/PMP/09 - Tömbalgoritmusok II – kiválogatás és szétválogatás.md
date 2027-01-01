---
tags: [egyetem, PMP]
---

# Tömbalgoritmusok II – kiválogatás és szétválogatás

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Notáció és különbségek
1-alapú index, P tulajdonság, f leképezés. Mindegyik Θ(n) idő; új tömb n kapacitás, valós elemszám db. Helyben O(1) extra tár.
### Másolás (2.11)
~~~text
y ← új n elemű tömb
ciklus i ← 1..n: y[i] ← f(x[i])
vissza y
~~~
### Kiválogatás (2.12)
~~~text
y ← új n elemű tömb; db ← 0
ciklus i ← 1..n
    ha P(x[i])
        db ← db+1; y[db] ← x[i]
vissza (y,db)
~~~
Stabil a kiválasztottakon.
### Kiválogatás eredeti tömbben (2.13)
~~~text
db ← 0
ciklus i ← 1..n
    ha P(x[i])
        db ← db+1; x[db] ← x[i]
vissza db
~~~
Prefix érvényes; többi eredeti elem felülíródhat.
### Eredeti tömbben, eredeti elemek megtartásával (2.14)
~~~text
db ← 0
ciklus i ← 1..n
    ha P(x[i])
        db ← db+1; csere x[db],x[i]
vissza db
~~~
Minden elem megmarad, igazak elöl, hamisak hátul, hamisak sorrendje változhat.
### Szétválogatás két tömbbe (2.15)
~~~text
y,z ← új n elemű tömbök; db1,db2 ← 0
ciklus i ← 1..n
    ha P(x[i]): db1←db1+1; y[db1]←x[i]
    különben: db2←db2+1; z[db2]←x[i]
vissza (y,db1,z,db2)
~~~
### Szétválogatás egy új kimeneti tömbbe (2.16)
~~~text
y ← új n elemű tömb; db ← 0; jobb ← n+1
ciklus i ← 1..n
    ha P(x[i]): db←db+1; y[db]←x[i]
    különben: jobb←jobb−1; y[jobb]←x[i]
vissza (y,db)
~~~
Igazak elöl eredeti, hamisak hátul fordított sorrendben.
## Gyakorlat
[5,2,7,4,6], P=páros. Kiválogatás [2,4,6], db=3; egy új tömbös szétválogatás [2,4,6,7,5]. Karakteres játékprojekt: térkép, objektumok, állapot, bejárás és szűrés egyesítése.

## Kapcsolódó jegyzetek
- [[PMP/08 - Tömbalgoritmusok I – programozási tételek|Tömbalgoritmusok I – programozási tételek]] — Egyszerűből összetett programozási tételek.
- [[PMP/10 - Rendezés I – minimumkiválasztás|Rendezés I – minimumkiválasztás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/14 - Vizsgafelkészülés és algoritmuslista|Vizsgafelkészülés és algoritmuslista]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/03 - Tömbök, listák és bejárás|Tömbök, listák és bejárás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/07 - Érték- és referenciatípusok, paraméterátadás|Érték- és referenciatípusok, paraméterátadás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/15 - Tankönyvi kiegészítések – további algoritmusok|Tankönyvi kiegészítések – további algoritmusok]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_09_tomb_algoritmusok_2.pdf](https://drive.google.com/file/d/1HamtYTvaamEqy6ZRKa6gmug6gjKC0u2l/view?usp=drivesdk)
- [2_PmP_gyakorlati_jegyzet_09-10.pdf](https://drive.google.com/file/d/1_-ik4pCaSi47qTUst2_vs1fZWRY74S8Z/view?usp=drivesdk)
- [3_TheConsoleSlayer_Assets.imscc](https://drive.google.com/file/d/17OGvxnwAPaETKqZftO2c4NpMR-Rotr9I/view?usp=drivesdk) — nem olvasható

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
