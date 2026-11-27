# Projekt Koncenció

Ez a dokumentum leírja, hogyan kell commit üzenetet írni ebben a projektben. A cél: **olvasható git history**, amelyből azonnal látszik, mi változott és miért.

## Formátum

```bash
<típus>(<opcionális scope>): <leírás>

<opcionális body>

<opcionális footer>
```

### Szabályok a leíráshoz

- Felszólító mód, jelen idő `add`, nem `added` vagy `adds`
- Ne kezd nagy betűvel
- Ne tegyél pontot a végére
- Legyen tömör, de érthető

## Típusok

| Típus    | Mikor használd                                |
| -------- | --------------------------------------------- |
| feat     | Új funkciót adsz hozzá/módosítasz/eltávlítasz |
| fix      | Hiba javítás egy `feat`-hez kapcsolódoan      |
| refactor | Átírod a kódot, funkciója nem változik        |
| pref     | Teljesítményjavítás                           |
| style    | Formázás                                      |
| test     | Tesztírás vagy javítás                        |
| docs     | Doksi változik                                |
| build    | Build rendszer, függöség, verzió              |
| ops      | CI/CD, infrastruktúra, deployment             |
| chore    | Egyéb: `.gitignore`, init commit stb.         |


## Scope (hatókör)

A scope opcionális, de hasznos, ha a projekt több részből áll. Azt jelzi, **melyik modul vagy rész** érintett.

Példák:

- `feat(auth): add JWT refresh token support`
- `fix(ui): correct button alignment on mobile`
- `docs(api): update endpoint descriptions`

Ne használj scope-ként issue számot (pl. `fix(#42)`).

---

## Breaking Changes

Ha a változtatás **visszafelé nem kompatibilis**, tegyél `!`-t a típus és scope után:

```
feat(api)!: remove /status endpoint

BREAKING CHANGE: the /status endpoint has been removed. Use /health instead.
```

A `BREAKING CHANGE:` kulcsszónak a footer-ben kell szerepelnie.

---

## Body és Footer

A **body**-ban magyarázhatod meg, *miért* volt szükség a változtatásra, és mi volt az előző viselkedés.

A **footer**-be kerülnek:

- Issue hivatkozások: `Closes #123`, `Fixes #456`
- Breaking change leírása

Példa:

```
fix: add missing null check before user lookup

The error occurred when the session expired mid-request,
causing a NullPointerException in UserService.

Closes #88
```

---

## Példák

```bash
# Új funkció
feat: add dark mode toggle

# Hibajavítás scope-pal
fix(auth): prevent login with expired token

# Refactor
refactor: extract validation logic into separate class

# Teljesítmény
perf: replace linear search with HashMap lookup

# Dokumentáció
docs: add setup instructions to README

# Függőség frissítés
build: update Spring Boot to 3.3.0

# Kezdeti commit
chore: init

# Breaking change
feat(api)!: rename userId field to id in response body

BREAKING CHANGE: all API responses now use 'id' instead of 'userId'.
```

---

## Verziózás (ha releváns)

Ha a projektnek van szemantikus verziója (SemVer):

- Breaking change → **major** verzió (`1.x.x` → `2.0.0`)
- `feat` commit → **minor** verzió (`1.0.x` → `1.1.0`)
- Minden más → **patch** verzió (`1.0.0` → `1.0.1`)

---

## Amit kerülj

```bash
git commit -m"fix stuff"
git commit -m"changes"
git commit -m"WIP"
git commit -m"asdfgh"
```

## Amit csinálj

```bash
git commit -m"fix: resolve null pointer in user lookup"
```
