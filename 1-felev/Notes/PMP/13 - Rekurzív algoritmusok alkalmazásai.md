---
tags: [egyetem, PMP]
---

# Rekurzív algoritmusok alkalmazásai

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

### Hatvány (4.7, 4.8)
A vizsgaforrás pozitív n-re n=1 bázist használ; általánosítható n=0→1-re.
~~~text
Power(a,n):
    ha n=1: vissza a
    vissza a*Power(a,n−1)
PowerHalf(a,n):
    ha n=1: vissza a
    ha n páros
        t←PowerHalf(a,n/2)
        vissza t*t
    különben
        t←PowerHalf(a,(n−1)/2)
        vissza a*t*t
~~~
Lineáris Θ(n) vs. felezés Θ(log n) idő és veremtár. Segéd egyszer kiszámolva; két azonos rekurzív hívás elveszíti az előnyt.
### Rekurzív tételek
~~~text
Count(x,i,n,P):
    ha i>n: vissza 0
    vissza (1 ha P(x[i]), egyébként 0) + Count(x,i+1,n,P)
Find(x,i,n,P):
    ha i>n: vissza (hamis, nincs index)
    ha P(x[i]): vissza (igaz,i)
    vissza Find(x,i+1,n,P)
~~~
O(n) legrosszabb idő és verem; keresés megállhat korán.
## Flood fill és mélységi bejárás
Kilépés: rácson kívül, nem megfelelő érték, már bejárt. Megjelölés szomszédok előtt.
~~~csharp
static void Fill(int[,] g, int r, int c, int oldV, int newV)
{
    if (oldV == newV || r<0 || c<0 ||
        r>=g.GetLength(0) || c>=g.GetLength(1) ||
        g[r,c]!=oldV) return;
    g[r,c]=newV;
    Fill(g,r+1,c,oldV,newV); Fill(g,r-1,c,oldV,newV);
    Fill(g,r,c+1,oldV,newV); Fill(g,r,c-1,oldV,newV);
}
~~~
4-szomszédos régió, O(HW) idő; nagy rácsra iteratív verem vagy sor. Labirintus: DFS kijárat keresése, legrövidebb út egységköltségnél BFS.

## Kapcsolódó jegyzetek
- [[PMP/12 - Rekurzív algoritmusok alapjai|Rekurzív algoritmusok alapjai]] — Bázisesetből összetett rekurzív algoritmusok.
- [[PMP/08 - Tömbalgoritmusok I – programozási tételek|Tömbalgoritmusok I – programozási tételek]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/14 - Vizsgafelkészülés és algoritmuslista|Vizsgafelkészülés és algoritmuslista]] — Kapcsolódó előismeret vagy alkalmazás.
- [[IMA/02 - Számelmélet és RSA.excalidraw|Számelmélet és RSA]] — Kapcsolódó előismeret vagy alkalmazás.
- [[IMA/15 - Kiegészítés – vektorterek és gráfok.excalidraw|Kiegészítés – vektorterek és gráfok]] — A DFS rácson és gráfon azonos alapelv.
- [[IMA/03 - Sorozatok és rekurzió.excalidraw|Sorozatok és rekurzió]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/15 - Tankönyvi kiegészítések – további algoritmusok|Tankönyvi kiegészítések – további algoritmusok]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_PmP_EA13_RekurzioAlkalmazasai.pdf](https://drive.google.com/file/d/1UMueltzWg84k97xYak6HBEML4vQf4oeT/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
