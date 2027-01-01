---
tags: [egyetem, PMP]
---

# Karakterek, szövegek és Caesar-rejtjel

[[PMP/00 - PMP áttekintés|PMP áttekintés]]

## Karakter és karakterlánc
char UTF-16 kódegység, string változtathatatlan karakterlánc; "" nem null. ASCII 7 bites alap karakterkészlet, Unicode szélesebb; egy teljes Unicode karakter több kódegység is lehet. Length, indexelő, Substring, Split, Trim, Replace, ToLowerInvariant, Contains, IndexOf; char.IsLetter, IsDigit.
~~~csharp
string[] t = "12|7".Split('|');
int a = int.Parse(t[0]);
int b = int.Parse(t[1]);
~~~
## Caesar-rejtjel
E(x)=(x+k) mod 26, D(x)=(x−k) mod 26. Az ábécén kívüli jeleket kezeljük külön; C# maradéka negatív lehet.
~~~csharp
static char Shift(char c, int k)
{
    if (c < 'a' || c > 'z') return c;
    int x = c - 'a';
    int y = ((x + k) % 26 + 26) % 26;
    return (char)('a' + y);
}
~~~
Gyakoriságelemzés: betűk számlálása, nyelvi eloszláshoz hasonlítás, eltolások próbája. Oktatási rejtjel, nem korszerű védelem. Nyelvfelismerésnél relatív betűgyakoriság.
## PMPHF015 – dominósor
A PDF N dominóból álló sor kirakhatóságát kéri Y/N formában, A|B sorokkal. Modell: számok csúcsok, dominók irányítatlan élek, Euler-út. Nem izolált csúcsok összefüggők, páratlan fokúak száma 0 vagy 2. Hurok fokszámhoz 2-t ad. Ellenőrizd a PDF szerinti pontos határeseteket. A beadott kód/visszajelzés tanulsága: bemeneti formátum és szélső esetek tesztelése, személyes adatok nélkül.
Példa (1,2),(2,3) igen; (1,2),(3,4) nem.

## Kapcsolódó jegyzetek
- [[PMP/01 - Utasítások, változók és elágazások|Utasítások, változók és elágazások]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/03 - Tömbök, listák és bejárás|Tömbök, listák és bejárás]] — Kapcsolódó előismeret vagy alkalmazás.
- [[PMP/05 - Fájlok, könyvtárak, OOP bevezetés|Fájlok, könyvtárak, OOP bevezetés]] — Kapcsolódó előismeret vagy alkalmazás.
- [[IMA/02 - Számelmélet és RSA.excalidraw|Számelmélet és RSA]] — Moduláris aritmetika a rejtjelezésben.

## Források
- [3_Sergyan-AlgoritmusokAdatszerkezetek1.pdf](https://drive.google.com/file/d/1PEwKLbpL0sMafIiQX1v1UWcKNkZNWztt/view?usp=drivesdk)
- [PMPHF015_A3Z920.cs](https://drive.google.com/file/d/1LwUV2R6aVtRTljFJl2lHugEpgRM6qDq8/view?usp=drivesdk)
- [a3z920.html](https://drive.google.com/file/d/1rpyhOlmOvDz8EiTNf6De8zd2-k9WMALL/view?usp=drivesdk)
- [combined.pdf](https://drive.google.com/file/d/1n_TN5V7A_fN27sV5i8fmzTmYTW-QoaQY/view?usp=drivesdk) — nem olvasható
- [image_page0.png](https://drive.google.com/file/d/1Vyfe7Jqlkt3HkTjeaB5MW8EAvrv-xsxW/view?usp=drivesdk) — nem olvasható
- [PMPHF015.pdf](https://drive.google.com/file/d/1WVmuTSADI90nBuinApweThZRkOESUlho/view?usp=drivesdk)
- [intro.html](https://drive.google.com/file/d/1ZOatYYk0F_FuEyzOpj0jmBgKeLayCOul/view?usp=drivesdk)
- [2_pmp_ea_04_karakterlancok.pdf](https://drive.google.com/file/d/1ByaMrQOdQnhhpH75OTNJ7EJgjAjxHhic/view?usp=drivesdk)
- [3_PmP_gyakorlati_jegyzet_04.pdf](https://drive.google.com/file/d/1q5x3U2zSQ6SGKM2unWJck2-D4MWrl5f4/view?usp=drivesdk)
- [4_PmP_EA04_Coding.imscc](https://drive.google.com/file/d/1M-5PiaQ8SYiP8huZfSfVd3ugXHjhHRCr/view?usp=drivesdk) — nem olvasható

[[PMP/00 - PMP forrásjegyzék|Teljes fájlleltár]]
