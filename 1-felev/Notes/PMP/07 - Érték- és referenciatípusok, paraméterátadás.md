---
tags: [egyetem, PMP]
---

# Érték- és referenciatípusok, paraméterátadás

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Értéktípus vs. referencia
Értéktípus (int,double,bool,struct,enum): érték másolódik. Referencia (class,array,string): hivatkozás másolódik, két változó ugyanarra az objektumra mutathat. A lényeg másolási szemantika, nem merev stack/heap felosztás. GC az elérhetetlenné vált objektumokat felszabadíthatja.
~~~csharp
int a=4; int b=a; b=8; // a=4
int[] x={1,2}; int[] y=x; y[0]=99; // x[0]=99
~~~
## Paraméterátadás
Alapértelmezés érték szerinti: érték másolása vagy referencia másolása (objektum módosítható, új referencia lokálisan marad). ref változóhoz közvetlen hozzáférés; out visszaadás, értékadás kötelező; in csak olvasható referencia.
~~~csharp
static void Change(int x) { x=7; }
static void ChangeRef(ref int x) { x=7; }
static void Touch(int[] x) { x[0]=7; }
static void Replace(int[] x) { x=new int[1]; }
~~~
Touch módosítja a tömböt; Replace nem cseréli le a hívó változóját, ref int[] esetén igen.
## Gyakorlat
Property őrizze invariánsát (Health nem negatív); függőség paraméterként, asszociáció mezőben, aggregáció/kompozíció gyűjteményben. Mi változik egy paraméteren keresztül, és mikor kell ref?

## Kapcsolódó jegyzetek
- [[PMP/03 - Tömbök, listák és bejárás|Tömbök, listák és bejárás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/06 - Objektumorientált programozás – osztályok|Objektumorientált programozás – osztályok]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/09 - Tömbalgoritmusok II – kiválogatás és szétválogatás|Tömbalgoritmusok II – kiválogatás és szétválogatás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/05 - Fájlok, könyvtárak, OOP bevezetés|Fájlok, könyvtárak, OOP bevezetés]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/08 - Tömbalgoritmusok I – programozási tételek|Tömbalgoritmusok I – programozási tételek]] — Kapcsolódó előismeret vagy alkalmazás.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [1_pmp_ea_07_parameteratadas.pptx](https://docs.google.com/presentation/d/1N_5ivIHpERgGse5oZ3MdMaa8mzMfvZby/edit?usp=drivesdk&ouid=113384768000437401573&rtpof=true&sd=true)
- [2_PmP_gyakorlati_jegyzet_07.pdf](https://drive.google.com/file/d/1gMMzDIFnVsA4I66nuD8MYWxfP9WR6I-t/view?usp=drivesdk)

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
