# RecipeBox_CEV_BA - Sprint 1, rezumat Dev 1

Task-uri: D1-01 - D1-05 (D1-02 este diagrama ER).

Pe scurt, in Sprint 1 am facut:

- modelul de date pentru retete, categorii si tag-uri;
- modelul de date pentru voturi, comentarii si colectii;
- seed-ul de categorii si tag-uri;
- serviciul care salveaza imaginile si video-urile pe disc.

Nu exista inca pagini sau controllere: tot ce e mai jos e infrastructura folosita de task-urile din Sprint 2-4.

---

## 1. Modelul de date (D1-01 + D1-03)

### 1.1 Entitati

Toate sunt in `Models/`, iar contextul in `Data/ApplicationDbContext.cs`.

| Entitate | Tabel | Campuri principale | Cheie primara |
|---|---|---|---|
| `Recipe` | Recipes | Title, Description, Ingredients, PrepTimeMinutes, Servings, ImagePath, VideoUrl, CreatedAt, CategoryId, UserId | Id |
| `Category` | Categories | Name | Id |
| `Tag` | Tags | Name | Id |
| `RecipeTag` | RecipeTags | RecipeId, TagId | (RecipeId, TagId) |
| `RecipeVote` | RecipeVotes | UserId, RecipeId, VotedAt | (UserId, RecipeId) |
| `Comment` | Comments | Content, CreatedAt, RecipeId, UserId | Id |
| `Collection` | Collections | Name, IsPublic, UserId | Id |
| `SavedRecipe` | SavedRecipes | CollectionId, RecipeId, AddedAt | (CollectionId, RecipeId) |

Despre `ApplicationUser`:

- am pus colectiile de navigatie `Recipes`, `Votes`, `Comments`, `Collections`;
- campurile de profil sunt ale tale, din D2-03.

### 1.2 Decizii conform diagramei

- **Ingredientele** sunt o singura coloana text, `Recipe.Ingredients`, cu un ingredient pe rand. Nu exista entitatea `Ingredient`.
  - Afisarea pe randuri: `recipe.Ingredients.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)`.
- **`VideoUrl`** tine doua lucruri:
  - fie calea unui fisier incarcat (`/uploads/videos/...`);
  - fie un URL de embed YouTube/Vimeo (D1-12).

  Tipul se deduce din valoare.
- **Votul** e doar like. Daca exista randul in `RecipeVotes`, utilizatorul a votat. "Unlike" inseamna stergerea randului.

### 1.3 Cheile compuse

Cheile compuse inlocuiesc doua cerinte din enunt fara cod in plus:

| Cheie | Ce impiedica | Cerinta |
|---|---|---|
| `RecipeVote (UserId, RecipeId)` | acelasi utilizator nu poate vota de doua ori aceeasi reteta | R2 |
| `SavedRecipe (CollectionId, RecipeId)` | aceeasi reteta nu poate fi pusa de doua ori in aceeasi colectie | R5 |
| `RecipeTag (RecipeId, TagId)` | acelasi tag nu apare de doua ori pe o reteta | - |

Se configureaza in `OnModelCreating`, pentru ca EF nu deduce singur chei compuse:

```csharp
modelBuilder.Entity<SavedRecipe>()
    .HasKey(sr => new { sr.CollectionId, sr.RecipeId });
```

Ce inseamna in Controller:

- Daca incerci sa adaugi un duplicat, `SaveChangesAsync` arunca `DbUpdateException`.
- Ca utilizatorul sa vada un mesaj normal, verifica inainte. Exemplu pentru D2-16:

```csharp
var exists = await db.SavedRecipes
    .AnyAsync(sr => sr.CollectionId == collectionId && sr.RecipeId == recipeId);

if (exists)
{
    TempData["message"] = "Reteta este deja in aceasta colectie";
    TempData["messageType"] = "alert-warning";
    return RedirectToAction("Details", "Recipes", new { id = recipeId });
}

db.SavedRecipes.Add(new SavedRecipe
{
    CollectionId = collectionId,
    RecipeId = recipeId,
    AddedAt = DateTime.Now
});
await db.SaveChangesAsync();
```

### 1.4 Indexuri unice

| Index | Efect |
|---|---|
| `Categories.Name` | nu pot exista doua categorii cu acelasi nume (D1-18) |
| `Tags.Name` | un tag existent nu se creeaza a doua oara (R8, D1-24) |
| `Collections (UserId, Name)` | un utilizator nu poate avea doua colectii cu acelasi nume. Doi utilizatori diferiti pot avea fiecare cate o colectie "Desert". |

Pentru D2-14: la creare si editare de colectie verifica numele inainte de `SaveChanges`. Altfel utilizatorul primeste eroare de baza de date in loc de mesaj de validare.

```csharp
if (await db.Collections.AnyAsync(c => c.UserId == userId && c.Name == collection.Name && c.Id != collection.Id))
{
    ModelState.AddModelError(nameof(Collection.Name), "Ai deja o colectie cu acest nume");
}
```

### 1.5 Ce se intampla la stergere

Asta e partea cea mai importanta de stiut.

SQL Server refuza sa creeze tabele la care se poate ajunge prin stergere in cascada pe doua drumuri. De exemplu, un comentariu se poate sterge direct prin utilizator sau prin reteta (utilizator -> reteta -> comentariu). Eroarea ar fi "multiple cascade paths". Regula aleasa:

- **cheile catre `Recipe` si `Collection` sunt `Cascade`;**
- **cheile din tabelele noi catre utilizator sunt `NoAction`.**

| Cand stergi... | Se sterg automat | Nu se poate / atentie |
|---|---|---|
| o reteta | RecipeTags, RecipeVotes, Comments, SavedRecipes ale ei | fisierele de pe disc NU (vezi 3.5) |
| o colectie | SavedRecipes din ea (retetele raman) | - |
| un tag | legaturile RecipeTags | - |
| o categorie | - | blocata (`Restrict`) daca are retete; altfel s-ar sterge toate retetele din ea |
| un utilizator | retetele lui | blocata daca are voturi, comentarii sau colectii |

Consecinte practice:

- **Moderarea admin (D1-19) si stergerea de catre autor (D1-09)** sunt simple: un singur `db.Recipes.Remove(recipe)` curata tot din baza de date.
- **Stergerea contului** nu e ceruta in cerinte. Pagina Identity "Delete personal data" va da eroare pentru utilizatorii cu activitate. Daca o vrem functionala, trebuie sterse manual intai voturile, comentariile si colectiile utilizatorului.

### 1.6 De ce unele proprietati au `?`

Pe scurt:

- **`?` spune doar daca proprietatea poate fi `null` in C#.**
- **`[Required]` decide validarea formularului si face coloana NOT NULL.**

| Proprietate | De ce e asa |
|---|---|
| `int? PrepTimeMinutes`, `int? Servings`, `int? CategoryId` cu `[Required]` | Daca campul din formular e gol, MVC pune `null`, iar `[Required]` afiseaza mesajul nostru. Cu `int` simplu apare "The value '' is invalid" (Curs 8). In baza de date coloana e NOT NULL. |
| `string? UserId` (Recipe, Comment, Collection) | Nu vine din formular, se seteaza in Controller din contul logat (Curs 9). Daca ar fi `string`, `ModelState.IsValid` ar fi mereu false. |
| `string UserId` la `RecipeVote` | Face parte din cheia primara, deci nu poate fi null. Votul nu se face prin formular cu model binding, deci nu e problema. |
| `Category?`, `User?`, `Recipe?` (navigatie) | Sunt `null` pana se incarca cu `Include`. Fara `?`, MVC le-ar considera obligatorii la validare. |

Regula pentru Controllere: `UserId` se seteaza mereu in cod, niciodata din formular.

```csharp
comment.UserId = _userManager.GetUserId(User);
comment.CreatedAt = DateTime.Now;
```

### 1.7 Navigatia si Include

- Legatura reala din baza de date e coloana FK (`CategoryId`).
- Proprietatea de navigatie (`Category`) e doar locul in care EF pune obiectul legat, si doar daca il ceri cu `Include`. Lazy loading nu e activat (Curs 6).

```csharp
var recipe = await db.Recipes
    .Include(r => r.Category)
    .Include(r => r.User)
    .Include(r => r.RecipeTags).ThenInclude(rt => rt.Tag)
    .FirstOrDefaultAsync(r => r.Id == id);
```

- Daca in View `@Model.Category?.Name` nu afiseaza nimic, lipseste `Include`.
- Navigatia se poate folosi si in interogari fara `Include`, iar EF o traduce in JOIN sau subinterogare. Util la D2-08 / D2-09:

```csharp
var popular = db.Recipes
    .OrderByDescending(r => r.Votes.Count)
    .ThenBy(r => r.Id);
```

`ThenBy(r => r.Id)` e necesar la paginare. Fara el, retetele cu acelasi numar de voturi pot aparea pe doua pagini sau pot lipsi (Curs 10).

---

## 2. Seed categorii si tag-uri (D1-04)

Fisier: `Data/SeedData.cs`. E apelat din `Program.cs` la pornire:

```csharp
using (var scope = app.Services.CreateScope())
{
    SeedData.Initialize(scope.ServiceProvider);
}
```

Cum functioneaza:

- `Initialize` ia `ApplicationDbContext` prin dependency injection si apeleaza cate o metoda pentru fiecare tip de date.
- Fiecare metoda adauga date doar daca tabelul ei e gol (`if (context.Categories.Any()) return;`). Deci aplicatia poate fi pornita de oricate ori fara duplicate.
- Nu foloseste migratii.

Date:

- **8 categorii:** Mic dejun, Supe si ciorbe, Feluri principale, Salate, Paste, Desert, Aperitive, Bauturi.
- **10 tag-uri:** vegetarian, vegan, fara gluten, rapid, de post, picant, sanatos, ieftin, pentru copii, la cuptor.

Conventii stabilite (de respectat si in seed-urile tale):

- **tag-urile se scriu cu litere mici**, pentru ca D1-24 normalizeaza tag-urile sugerate de AI la litere mici;
- **datele se scriu fara diacritice**, ca sa nu avem probleme la cautare ("ciorba" nu gaseste "ciorbă").

**Pentru D2-05:** nu crea un al doilea fisier de seed. Adauga in `SeedData.cs` o metoda noua si apeleaz-o din `Initialize`, inainte de categorii:

```csharp
public static void Initialize(IServiceProvider serviceProvider)
{
    var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

    SeedRolesAndUsers(context);
    SeedCategories(context);
    SeedTags(context);

    context.SaveChanges();
}
```

---

## 3. Serviciul de stocare media (D1-05)

Fisiere in `Services/`:

- `MediaType.cs`
- `IFileStorageService.cs`
- `LocalFileStorageService.cs`

### 3.1 Ideea

Curs 9 face upload-ul direct in actiunea Controller-ului. La noi aceeasi logica ar fi trebuit repetata la imagine reteta, video, poza profil, pe create si pe edit. Asa ca e intr-un singur serviciu, injectat prin dependency injection.

Controllerele depind doar de interfata. Daca vrem vreodata stocare in cloud, scriem alta clasa care implementeaza `IFileStorageService` si schimbam o linie in `Program.cs`.

### 3.2 Interfata

```csharp
public interface IFileStorageService
{
    string? Validate(IFormFile file, MediaType type);
    Task<string> SaveAsync(IFormFile file, MediaType type);
    void Delete(string? path);
}
```

| Metoda | Ce face |
|---|---|
| `Validate` | verifica extensia si dimensiunea; intoarce mesajul de eroare sau `null` daca fisierul e ok |
| `SaveAsync` | salveaza fisierul si intoarce calea pentru baza de date, ex. `/uploads/images/<guid>.jpg`. Verifica si ea fisierul, deci un fisier invalid nu ajunge niciodata pe disc. |
| `Delete` | sterge fisierul de pe disc; ignora orice nu incepe cu `/uploads/` |

### 3.3 Reguli

| MediaType | Extensii | Maxim | Folder |
|---|---|---|---|
| `Image` | .jpg .jpeg .png .gif .webp | 10 MB | wwwroot/uploads/images |
| `Video` | .mp4 .webm | 50 MB | wwwroot/uploads/videos |

Cum se salveaza fisierul:

- **Numele e generat:** `Guid + extensie`. Numele trimis de browser nu se foloseste niciodata, ca sa nu se suprascrie fisiere si sa nu fie posibile cai cu `../` (Curs 9).
- **Folderul** se creeaza automat daca nu exista.

### 3.4 Configurare in Program.cs

```csharp
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
```

- **`AddScoped`** spune: cand un Controller cere `IFileStorageService`, primeste un `LocalFileStorageService`.
- **`UseStaticFiles`** e necesar pentru ca `MapStaticAssets` serveste doar fisierele existente la build. Fara el, pozele incarcate dau 404 in Production (Curs 9).

### 3.5 Cum se foloseste intr-un Controller

```csharp
public class RecipesController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly IFileStorageService _storage;

    public RecipesController(ApplicationDbContext context, IFileStorageService storage)
    {
        db = context;
        _storage = storage;
    }

    [HttpPost]
    public async Task<IActionResult> New(Recipe recipe, IFormFile? image)
    {
        if (image != null)
        {
            var error = _storage.Validate(image, MediaType.Image);
            if (error != null)
            {
                ModelState.AddModelError("image", error);
            }
        }

        if (!ModelState.IsValid)
        {
            return View(recipe);
        }

        if (image != null)
        {
            recipe.ImagePath = await _storage.SaveAsync(image, MediaType.Image);
        }

        ...
    }
}
```

Reguli de tinut minte:

- **La stergere**, stergerea in cascada din baza de date nu sterge fisierele. Inainte de `Remove` se apeleaza:

```csharp
_storage.Delete(recipe.ImagePath);
_storage.Delete(recipe.VideoUrl);
```

  Pentru `VideoUrl` cu link YouTube, `Delete` nu face nimic, deci e sigur de apelat mereu.
- **La editare, cand se inlocuieste un fisier:** intai se salveaza cel nou, apoi se sterge cel vechi.
- **Video-urile peste ~28 MB** sunt respinse de Kestrel inainte sa ajunga in Controller. Limita se mareste la D1-11.

### 3.6 Git

In `.gitignore` e linia:

```
**/wwwroot/uploads/
```

- E cu `**/` pentru ca `.gitignore` e in radacina repo-ului, iar `wwwroot` e in subfolderul proiectului. Varianta `wwwroot/uploads/` nu functiona.
- **Pentru D2-12 (seed retete cu imagini):** pune imaginile in `wwwroot/seed/`, nu in `uploads`. Folderul `seed` intra in Git, iar `Delete` nu atinge fisierele din afara `uploads`.

---

## 4. Migratii

Migratiile existente:

| Migratie | Contine |
|---|---|
| `RecipesCategoriesTags` | Recipes, Categories, Tags, RecipeTags |
| `SocialEntities` | RecipeVotes, Comments, Collections, SavedRecipes |

Plus migratia ta de la D2-03.

Reguli intre noi doi:

- **Nu facem migratii in paralel.** Inainte de `Add-Migration`, `git pull` si anunta-l pe celalalt.
- **Dupa un merge cu migratii de la amandoi**, verificam ca snapshot-ul e corect:
  1. `Add-Migration Verificare`;
  2. daca `Up()` e goala, `Remove-Migration`;
  3. daca nu e goala, snapshot-ul s-a stricat la merge si ne uitam impreuna.
- **Folderul `Migrations` se pune mereu in commit**, inclusiv `ApplicationDbContextModelSnapshot.cs`.

---

## 5. Checklist pentru task-urile tale care depind de ce am facut

| Task | Ce trebuie stiut |
|---|---|
| D2-05 | metoda noua in `SeedData.cs`; `.AddRoles<IdentityRole>()` in Program.cs |
| D2-08 / D2-09 | `Include(r => r.Category)` pentru card; voturi = `r.Votes.Count`; `ThenBy(r => r.Id)` la sortare |
| D2-10 / D2-11 | `Comment.UserId` si `CreatedAt` setate in Controller; ownership verificat cu `comment.UserId == _userManager.GetUserId(User)` |
| D2-12 | imagini in `wwwroot/seed/`, tag-uri cu litere mici, fara diacritice |
| D2-14 | verificare nume unic per utilizator inainte de `SaveChanges` |
| D2-16 | verificare `AnyAsync` inainte de a adauga in `SavedRecipes` |
| D2-17 | stergi randul din `SavedRecipes`, nu reteta |
