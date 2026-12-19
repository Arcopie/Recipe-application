# Recipe Box

Platforma web in care utilizatorii publica retete, le voteaza si isi organizeaza colectii personale, folosite si pentru planificarea meselor.

Proiect realizat pentru laboratorul **Dezvoltarea Aplicatiilor Web** (Proiectul 2), Facultatea de Matematica si Informatica, Universitatea din Bucuresti.

| | |
|---|---|
| **Echipa** | Ciurea Eduard-Vlad - Dev 1 (branch `vlad`), Birghilescu Alexandru - Dev 2 (branch `alex`) |
| **Board Trello** | https://trello.com/b/fQyy0efX/recipe-box |
| **Stadiu** | Sprint 1 finalizat, Sprint 2 in lucru |

---

## Cuprins

1. [Prezentarea proiectului](#1-prezentarea-proiectului)
2. [Framework si mediu de lucru](#2-framework-si-mediu-de-lucru)
3. [Rulare locala](#3-rulare-locala)
4. [Structura proiectului](#4-structura-proiectului)
5. [Modelul de date](#5-modelul-de-date)
6. [Organizarea pe sprinturi](#6-organizarea-pe-sprinturi)
7. [Sprint 1](#7-sprint-1)
8. [Continuare](#8-continuare)

---

## 1. Prezentarea proiectului

Recipe Box permite:

- vizitatorilor sa vada retetele publicate, cele mai recente si cele mai populare;
- utilizatorilor inregistrati sa publice retete, sa le voteze, sa le comenteze si sa le salveze in colectii;
- administratorului sa modereze continutul si sa gestioneze categoriile.

### Cerintele proiectului

| Cod | Cerinta | Punctaj |
|---|---|---|
| R1 | Tipuri de utilizatori: vizitator, utilizator inregistrat, administrator | 0.5p |
| R2 | Afisarea si filtrarea retetelor (Recente / Populare), voturi like/unlike, paginare | 1.0p |
| R3 | Adaugarea si gestionarea retetelor: text, imagini, video incarcat si embed | 1.5p |
| R4 | Sistem de comentarii, cu editare si stergere doar pentru autor | 0.5p |
| R5 | Colectii personale de retete, private sau publice | 1.5p |
| R6 | Profilul utilizatorului: nume, descriere, imagine, retete publicate | 0.5p |
| R7 | Motor de cautare cu potrivire partiala, rezultate paginate si sortate | 1.0p |
| R8 | Componenta AI: sugerarea automata de tag-uri si categorii | 1.0p |
| R9 | Administrarea platformei: moderare si gestionarea categoriilor | 0.5p |

---

## 2. Framework si mediu de lucru

### Tehnologii

| Componenta | Tehnologie |
|---|---|
| Limbaj | C# |
| Framework | .NET 10, ASP.NET Core MVC |
| Autentificare | ASP.NET Core Identity (Razor Pages in `Areas/Identity`) |
| Acces la date | Entity Framework Core (Code First, migratii) |
| Baza de date | SQL Server |
| Interfata | Razor Views, Bootstrap 5, jQuery Validation (validare client-side) |

### Pachete NuGet

| Pachet | Versiune |
|---|---|
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.12 |
| Microsoft.AspNetCore.Identity.UI | 10.0.12 |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 10.0.12 |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.12 |
| Microsoft.EntityFrameworkCore.Design | 10.0.12 |
| Microsoft.EntityFrameworkCore.Tools | 10.0.12 |
| System.Security.Cryptography.Pkcs | 10.0.13 |

### Mediu de lucru

- **IDE:** Visual Studio Community 2026
- **Versionare:** Git si GitHub
- **Planificare:** Trello, cu coloanele TODO / BACKLOG, IN PROGRESS, TESTING, DONE si BUGS. Fiecare card are eticheta developerului (Dev 1 / Dev 2) si a sprintului (Sprint 1-4).

### Reguli de lucru in echipa

- **Branch-uri:**
  - `main` este singurul branch comun si contine codul integrat al echipei;
  - fiecare developer lucreaza pe branch-ul lui personal: `vlad` (Dev 1) si `alex` (Dev 2);
  - la nevoie se creeaza branch-uri temporare, pentru testare sau pentru rezolvarea unui bug.
- **Pull request:** modificarile ajung in `main` doar prin pull request, aprobat de celalalt developer.
- **Preluarea modificarilor celuilalt:** prin merge din `main` in branch-ul personal sau, daca modificarile nu au ajuns inca in `main`, prin merge direct din branch-ul celuilalt.
- **Migratii pe rand:** migratiile se fac de un singur developer o data. Inainte de `Add-Migration`, branch-ul personal se aduce la zi cu `main` (si, daca e cazul, cu branch-ul celuilalt). Folderul `Migrations` se pune mereu in commit, inclusiv snapshot-ul.
- **Fara diacritice** in cod si in datele din seed. Asa cautarea nu e afectata de diferenta dintre "a" si "ă".

---

## 3. Rulare locala

### Cerinte

- Visual Studio 2026, cu workload-ul **ASP.NET and web development**
- .NET 10 SDK
- SQL Server sau SQL Server LocalDB, care se instaleaza odata cu Visual Studio

### Pasi

1. Cloneaza repository-ul si deschide solutia in Visual Studio.
2. Verifica string-ul de conexiune `DefaultConnection` din `appsettings.json`.
3. In **Package Manager Console** ruleaza:
   ```
   Update-Database
   ```
4. Porneste aplicatia (F5).

La prima pornire, aplicatia adauga automat in baza de date categoriile si tag-urile initiale.

### Crearea unui cont local

Contul trebuie confirmat inainte de prima autentificare (`RequireConfirmedAccount = true`). Proiectul nu are configurat un serviciu real de trimitere a email-urilor. De aceea, dupa inregistrare, pagina de confirmare afiseaza direct un link de activare a contului. Se da click pe link, apoi te poti autentifica.

---

## 4. Structura proiectului

```text
RecipeBox_CEV_BA/
├── Program.cs                      configurare servicii, Identity si middleware
├── Models/                         entitatile din baza de date
├── ViewModels/                     clase pentru formulare
├── Data/
│   ├── ApplicationDbContext.cs     contextul EF Core si configurarile Fluent API
│   ├── SeedData.cs                 date initiale (categorii, tag-uri)
│   └── Migrations/
├── Services/                       servicii injectate prin dependency injection
├── Controllers/
├── Views/
│   └── Shared/                     _Layout, _LoginPartial
├── Areas/Identity/Pages/Account/   Register, Login, Logout personalizate
└── wwwroot/
    ├── css/, js/
    └── uploads/                    fisiere incarcate de utilizatori: images, videos, profiles (ignorat de Git)
```

---

## 5. Modelul de date

### Diagrama E-R

![Diagrama E-R](docs/recipe_box_diagrama_er.png)

### Diagrama conceptuala

![Diagrama conceptuala](docs/recipe_box_diagrama_conceptuala.png)

### Tabele

| Entitate | Tabel | Campuri principale | Cheie primara |
|---|---|---|---|
| `ApplicationUser` | AspNetUsers | UserName, Email, FirstName, LastName, About, ProfileImage | Id |
| (Identity) | AspNetRoles, AspNetUserRoles | rolurile si legatura user-rol | - |
| `Recipe` | Recipes | Title, Description, Ingredients, PrepTimeMinutes, Servings, ImagePath, VideoUrl, CreatedAt, CategoryId, UserId | Id |
| `Category` | Categories | Name | Id |
| `Tag` | Tags | Name | Id |
| `RecipeTag` | RecipeTags | RecipeId, TagId | (RecipeId, TagId) |
| `RecipeVote` | RecipeVotes | UserId, RecipeId, VotedAt | (UserId, RecipeId) |
| `Comment` | Comments | Content, CreatedAt, RecipeId, UserId | Id |
| `Collection` | Collections | Name, IsPublic, UserId | Id |
| `SavedRecipe` | SavedRecipes | CollectionId, RecipeId, AddedAt | (CollectionId, RecipeId) |

### Decizii de proiectare

- **Ingredientele** sunt salvate ca text, intr-o singura coloana, cu un ingredient pe rand, conform diagramei.
- **`VideoUrl`** contine fie calea unui video incarcat, fie un link de embed (YouTube / Vimeo).
- **Cheile primare compuse** impun direct in baza de date doua reguli din cerinte:
  - un utilizator voteaza o reteta o singura data (`RecipeVotes`);
  - o reteta nu poate aparea de doua ori in aceeasi colectie (`SavedRecipes`).
- **Indexuri unice:**
  - numele categoriilor;
  - numele tag-urilor;
  - perechea (utilizator, nume colectie).
- **Stergerea:**

  | Cand se sterge... | Efect |
  |---|---|
  | o reteta | se sterg automat voturile, comentariile, tag-urile ei si aparitiile in colectii |
  | o categorie | stergerea e blocata cat timp categoria are retete |
  | un utilizator | cheile catre el din voturi, comentarii si colectii nu se sterg in cascada (`NoAction`), ca sa nu existe mai multe drumuri de stergere catre acelasi tabel, pe care SQL Server nu le permite |

---

## 6. Organizarea pe sprinturi

Proiectul este impartit in 4 sprinturi. Cele doua componente ale echipei lucreaza in paralel, pe task-uri separate.

| Sprint | Continut | Cerinte |
|---|---|---|
| Sprint 1 | Etapa initiala: proiectul si repository-ul, board-ul Trello, diagrama E-R, modelul de date, autentificarea, seed-ul si serviciul de stocare a fisierelor | baza pentru R1-R9 |
| Sprint 2 | Retete (creare, detalii, editare, media, voturi), roluri, layout, pagina principala, comentarii, seed de retete | R1, R2, R3, R4 |
| Sprint 3 | Profil, panou de administrare, colectii | R5, R6, R9 |
| Sprint 4 | Componenta AI, motorul de cautare, optimizare, testare, raport final si prezentare | R7, R8 |

La finalul fiecarui sprint se documenteaza in raport:

- datele sprintului;
- obiectivele;
- impartirea task-urilor;
- capturi ale board-ului Trello la inceputul si la finalul sprintului.

---

## 7. Sprint 1

### Dev 1

**D1-01 - Entitati retete si prima migrare**

- Entitatile `Recipe`, `Category`, `Tag` si tabelul asociativ `RecipeTag`, configurate cu Fluent API in `ApplicationDbContext`.
- Migratia `RecipesCategoriesTags`.
- Campurile numerice obligatorii (timp de preparare, portii, categorie) sunt `int?` cu `[Required]` si `[Range]`. Asa formularul afiseaza mesajul de validare dorit, iar coloana ramane NOT NULL in baza de date.

**D1-02 - Diagrama E-R a bazei de date**

- Diagrama E-R si diagrama conceptuala (sectiunea 5), cu tabelele asociative pentru relatiile many-to-many.

**D1-03 - Entitati sociale si migrare**

- Entitatile `RecipeVote`, `Comment`, `Collection` si `SavedRecipe`, intr-o singura migratie (`SocialEntities`).
- Cheile compuse si regulile de stergere descrise in sectiunea 5.

**D1-04 - Seed categorii si tag-uri**

- Clasa statica `Data/SeedData.cs`, apelata din `Program.cs` la pornirea aplicatiei.
- Fiecare tabel este populat doar daca e gol, deci aplicatia poate fi repornita fara duplicate.
- **8 categorii:** Mic dejun, Supe si ciorbe, Feluri principale, Salate, Paste, Desert, Aperitive, Bauturi.
- **10 tag-uri:** vegetarian, vegan, fara gluten, rapid, de post, picant, sanatos, ieftin, pentru copii, la cuptor.
- Tag-urile sunt scrise cu litere mici, pentru ca tag-urile sugerate de AI (R8) sunt normalizate la fel.

**D1-05 - Serviciu de stocare media local**

- Interfata `IFileStorageService` si implementarea `LocalFileStorageService` (in `Services/`), inregistrate prin dependency injection.
- Metodele interfetei:

  | Metoda | Ce face |
  |---|---|
  | `Validate` | verifica extensia, tipul MIME, dimensiunea si continutul fisierului |
  | `SaveAsync` | salveaza fisierul cu un nume unic (`Guid`) si intoarce calea pentru baza de date |
  | `Delete` | sterge fisierul; ignora caile din afara folderului `uploads` si link-urile externe |

- Reguli pe tip de fisier:

  | Tip | Extensii | Maxim | Folder |
  |---|---|---|---|
  | Imagine (retete) | .jpg .jpeg .png .gif .webp | 10 MB | `wwwroot/uploads/images` |
  | Video | .mp4 .webm | 50 MB | `wwwroot/uploads/videos` |
  | Imagine de profil | .jpg .jpeg .png .webp | 2 MB | `wwwroot/uploads/profiles` |

- Verificarea continutului: primii octeti ai fisierului trebuie sa corespunda formatului indicat de extensie (de exemplu `FF D8 FF` pentru JPEG). Un fisier redenumit (un `.txt` salvat ca `.jpg`) este respins.
- Toate fisierele incarcate in aplicatie, inclusiv imaginea de profil de la inregistrare, trec prin acest serviciu.

- Controllerele depind doar de interfata. Stocarea poate fi mutata ulterior (de exemplu, in cloud) fara modificari in controllere.
- Folderul `uploads` este exclus din Git.

### Dev 2

**D2-01 - Initializare proiect si repository Git**

- Solutia ASP.NET Core MVC pe .NET 10, cu EF Core si SQL Server.
- `.gitignore` si structura de branch-uri: `main` ca branch comun si branch-urile personale `vlad` si `alex`.

**D2-02 - Board Trello, etichete si Definition of Done**

- Board-ul cu cele 5 coloane, etichetele pentru developeri si sprinturi, cardurile tuturor task-urilor.
- Definition of Done si regulile pentru pull request-uri.

**D2-03 - Identity: inregistrare, autentificare, deconectare**

- **`ApplicationUser`** extinde `IdentityUser` cu `FirstName`, `LastName`, `About` si `ProfileImage`. Migratia este `AddApplicationUserProfileFields`.
- **Inregistrare** (`Register`):
  - validari pentru nume, username, email si parola;
  - username-ul nu poate contine `@` sau spatii, ca sa se poata distinge de email la autentificare;
  - imagine de profil optionala, validata si salvata prin `IFileStorageService` (tipul `ProfileImage`: maxim 2 MB, .jpg .jpeg .png .webp). Daca crearea contului esueaza, imaginea este stearsa, deci nu raman fisiere orfane;
  - confirmarea contului prin email inainte de prima autentificare.
- **Autentificare** (`Login`):
  - cu email sau cu username;
  - blocarea contului 5 minute dupa 5 incercari esuate;
  - mesaj generic la date gresite, care nu dezvaluie daca exista contul;
  - redirectionare inapoi la pagina ceruta initial, doar daca adresa este locala.
- **Deconectare** (`Logout`): doar prin POST, cu token anti-CSRF.
- **Reguli pentru parola:** minim 7 caractere, cu cifra, litera mica, litera mare si caracter special.
- **Bara de navigare** (`_LoginPartial`): afiseaza avatarul si prenumele utilizatorului autentificat, respectiv link-urile Register / Login pentru vizitatori.

**D2-04 - Raport: document de baza si capturi**

- Structura raportului final, modul de lucru al echipei si capturile board-ului Trello.

### Securitate implementata in Sprint 1

- Protectie anti-CSRF pe formulare.
- Logout doar prin POST.
- Validarea adreselor de redirectionare (protectie la open redirect).
- Blocarea contului dupa incercari esuate de autentificare.
- Fisierele incarcate:
  - primesc nume generate de server;
  - sunt validate dupa extensie, tip MIME, dimensiune si continut;
  - nu pot fi scrise sau sterse in afara folderelor dedicate.

---

## 8. Continuare

### Sprint 2 (in lucru)

| Task | Descriere | Status |
|---|---|---|
| D1-06 | Creare reteta (formular) | in lucru |
| D1-07 | Ingrediente: validare si afisare pe randuri | de facut |
| D1-08 | Pagina de detalii reteta | de facut |
| D1-09 | Editare si stergere reteta | de facut |
| D1-10 | Upload imagini reteta | de facut |
| D1-11 | Upload videoclip | de facut |
| D1-12 | Video embed (YouTube / Vimeo) | de facut |
| D1-13 | Voturi like / unlike | de facut |
| D1-14 | Documentare Sprint 2 | de facut |
| D2-05 | Roluri si seed utilizatori | de facut |
| D2-06 | Layout Bootstrap si navigare pe roluri | de facut |
| D2-07 | Politici de acces si pagini de eroare | de facut |
| D2-08 | Card reteta si paginare | de facut |
| D2-09 | Pagina principala Recente / Populare | de facut |
| D2-10 | Comentarii: adaugare | de facut |
| D2-11 | Comentarii: editare si stergere proprii | de facut |
| D2-12 | Seed retete realiste | de facut |
| D2-13 | Documentare Sprint 2 | de facut |

### Sprinturile 3 si 4

Descrierea lor va fi adaugata la finalul fiecarui sprint. Lista completa a task-urilor se afla pe board-ul Trello.

### Progres pe cerinte

| Cerinta | Stadiu |
|---|---|
| R1 Tipuri de utilizatori | autentificare gata; roluri in Sprint 2 |
| R2 Afisare, filtrare, voturi | model de date gata; implementare in Sprint 2 |
| R3 Retete | model de date si stocare media gata; implementare in Sprint 2 |
| R4 Comentarii | model de date gata; implementare in Sprint 2 |
| R5 Colectii | model de date gata; implementare in Sprint 3 |
| R6 Profil | campuri de profil si imagine la inregistrare gata; pagina in Sprint 3 |
| R7 Cautare | Sprint 4 |
| R8 Componenta AI | tag-uri si categorii initiale gata; implementare in Sprint 4 |
| R9 Administrare | Sprint 3 |
