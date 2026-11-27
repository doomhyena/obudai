# Conventional Pull Requests – Konvenció

Ez a dokumentum leírja, hogyan kell pull request-eket elnevezni és leírni ebben a projektben. A cél: **átlátható PR history**, amelyből azonnal látszik, mit és miért változtattunk.

> A PR cím ugyanazt a formátumot követi, mint a [Conventional Commits](https://www.conventionalcommits.org/).

---

## PR Cím Formátuma

```
<típus>(<opcionális scope>): <leírás>
```

### Szabályok

- Ugyanazok, mint a commit üzeneteknél
- Felszólító mód, jelen idő: `add`, nem `added`
- Ne kezdd naggyal
- Ne tegyél pontot a végére
- Legyen tömör, de érthető

---

## Típusok

| Típus | Mikor használd |
| --- | --- |
| `feat` | Új funkciót vezetsz be vagy módosítasz/eltávolítasz egy meglévőt |
| `fix` | Hibát javítasz |
| `refactor` | Átírod a kódot, de a viselkedés nem változik |
| `perf` | Teljesítményjavítás |
| `style` | Csak formázás, whitespace, stb. |
| `test` | Teszteket írsz vagy javítasz |
| `docs` | Csak dokumentáció változik |
| `build` | Build rendszer, függőségek, verzió |
| `ops` | CI/CD, infrastruktúra, deployment |
| `chore` | Egyéb: `.gitignore`, init, stb. |

---

## Scope (hatókör)

A scope opcionális, de hasznos ha a projekt több részből áll.

Példák:

- `feat(auth): add OAuth2 login`
- `fix(ui): correct spacing on mobile navbar`
- `docs(api): update authentication section`

---

## Breaking Changes

Ha a PR visszafelé nem kompatibilis változtatást tartalmaz, tegyél `!`-t a típus után:

```
feat(api)!: replace REST endpoints with GraphQL
```

---

## PR Leírás Sablon

A PR leírásban magyarázd el a kontextust, amit a cím nem tud visszaadni.

```markdown
## Mit változtat ez a PR?

<!-- Rövid összefoglaló: mit csinál ez a PR, és miért kellett -->

## Hogyan tesztelted?

<!-- Pl. manuálisan, unit tesztekkel, stb. -->

## Megjegyzések reviewernek (opcionális)

<!-- Amire külön figyelmet kérsz, kérdések, alternatívák -->

## Kapcsolódó issue (opcionális)

Closes #
```

---

## Branch elnevezés (ajánlás)

A branch neve kövesse a PR típusát:

```
<típus>/<rövid-leírás>
```

Példák:

```
feat/dark-mode
fix/null-pointer-user-service
refactor/extract-validation-logic
docs/update-readme
```

---

## Példák

```
feat: add user profile page
feat(auth): add JWT refresh token support
fix(cart): prevent checkout with empty cart
refactor: extract email sending into separate service
perf: replace linear search with HashMap
style: apply consistent indentation across codebase
test: add unit tests for UserService
docs: add contributing guide
build: upgrade Spring Boot to 3.3.0
ops: add GitHub Actions CI pipeline
chore: update .gitignore
feat(api)!: rename userId to id in all responses
```

---

## Amit kerülj

```
WIP                        ❌
fix stuff                  ❌
changes                    ❌
my branch                  ❌
update                     ❌

fix(auth): resolve token expiry edge case   ✅
feat: add export to CSV button              ✅
```

---

## Kapcsolat a Conventional Commits-szel

A PR cím és a commit üzenetek ugyanazt a konvenciót követik — ez szándékos. Ha squash merge-et használsz, a PR cím lesz a végső commit üzenet a `main` branchen, ezért fontos, hogy helyes formátumú legyen.

| Merge stratégia | PR cím szerepe                                                   |
| ---------------- | --------------------------------------------------------------- |
| **Squash merge** | A PR cím lesz a commit üzenet → **kritikus** hogy helyes legyen |
| **Merge commit** | A PR cím a merge commit üzenete lesz                            |
| **Rebase**       | Az egyedi commit üzenetek maradnak meg                          |

---

## Referenciák

- [conventionalcommits.org](https://www.conventionalcommits.org/)
- [Conventional Commits – Projekt Konvenció](https://claude.ai/artifact/SxNt2f6mdH2SYRUv8C76cb)