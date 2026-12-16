# Documentație Tehnică — `ApplicationUser` & Sistem de Autentificare (`RecipeBox_CEV_BA`)

Acest document descrie complet implementarea modulului de utilizatori (`ApplicationUser`), autentificare (`Register`, `Login`, `Logout`), validări, upload de imagini de profil și configurarea bazei de date în proiectul **RecipeBox_CEV_BA** (**.NET 10**, **ASP.NET Core MVC + Identity**).

> **Scopul documentului:** Să ofere colegilor de echipă și asistenților AI o hartă exactă a ceea ce este **deja implementat**, unde se află fiecare fișier și funcție, **ce nu trebuie recreat** și **cum trebuie construite corect funcționalitățile viitoare** peste această bază.

---

## 1. Stack Tehnologic și Convenții de Proiect

* **Framework:** `.NET 10.0` (`<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`)
* **Arhitectură:** ASP.NET Core MVC + Razor Pages pentru zona `Identity` (`Areas/Identity/Pages/`)
* **ORM & Bază de date:** Entity Framework Core + SQL Server (`10.0.12`)
* **Autentificare:** ASP.NET Core Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore` & `Microsoft.AspNetCore.Identity.UI`, versiunea `10.0.12`)
* **Limba interfeței și a mesajelor de validare:** Engleză
* **Convenție de denumire:** PascalCase în C# și SQL Server (`FirstName`, `LastName`, `About`, `ProfileImage`)

### Pachete NuGet instalate (`RecipeBox_CEV_BA.csproj`)

* `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` (`10.0.12`)
* `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (`10.0.12`)
* `Microsoft.AspNetCore.Identity.UI` (`10.0.12`)
* `Microsoft.EntityFrameworkCore.SqlServer` (`10.0.12`)
* `Microsoft.EntityFrameworkCore.Design` (`10.0.12`, `PrivateAssets="all"`)
* `Microsoft.EntityFrameworkCore.Tools` (`10.0.12`)
* `System.Security.Cryptography.Pkcs` (`10.0.13`)

---

## 2. Harta Completă a Folderelor și Fișierelor

```text
RecipeBox_CEV_BA/
├── Program.cs                                          # Configurare DbContext, Identity, reguli parolă/lockout și middleware pipeline
├── RecipeBox_CEV_BA.csproj                             # Dependențe .NET 10 și pachete NuGet
├── Models/
│   └── ApplicationUser.cs                              # Extinderea IdentityUser cu FirstName, LastName, About, ProfileImage + relații
├── Data/
│   ├── ApplicationDbContext.cs                         # IdentityDbContext<ApplicationUser>, DbSet-uri și configurări Fluent API
│   └── Migrations/
│       ├── 00000000000000_CreateIdentitySchema.cs      # Schema inițială Identity (AspNetUsers, AspNetRoles etc.)
│       ├── 20261208193235_RecipesCategoriesTags.cs     # Entitățile Recipe, Category, Tag, RecipeTag
│       ├── 20261209195408_SocialEntities.cs            # Entitățile Collection, Comment, RecipeVote, SavedRecipe
│       └── *_AddApplicationUserProfileFields.cs        # Adaugă coloanele FirstName, LastName, About, ProfileImage în AspNetUsers
├── Areas/
│   └── Identity/
│       └── Pages/
│           ├── _ViewImports.cshtml                     # Directive globale pentru Razor Pages din Identity
│           ├── _ViewStart.cshtml                       # Setează layout-ul comun (/Views/Shared/_Layout.cshtml)
│           └── Account/
│               ├── _ViewImports.cshtml                 # Import namespace RecipeBox_CEV_BA.Areas.Identity.Pages.Account
│               ├── Register.cshtml                     # Formular înregistrare (enctype="multipart/form-data")
│               ├── Register.cshtml.cs                  # RegisterModel: validări, upload imagine, creare user, confirmare email
│               ├── Login.cshtml                        # Formular autentificare (Email sau Username + Password + RememberMe)
│               ├── Login.cshtml.cs                     # LoginModel: autentificare duală (Email/Username), lockout, verificare email confirmat
│               ├── Logout.cshtml                       # Pagină deconfirmare/deconectare
│               └── Logout.cshtml.cs                    # LogoutModel: deconectare sigură prin POST + protecție Open Redirect
├── Views/
│   └── Shared/
│       └── _LoginPartial.cshtml                        # Meniu navbar: avatar circular, "Hello, <FirstName>!", Logout (POST) / Register / Login
└── wwwroot/
    └── images/
        └── profiles/                                   # Folder creat automat la runtime pentru imaginile de profil încărcate de utilizatori
```

> **Notă importantă despre paginile Identity nescaffoldate:** Pagini precum `RegisterConfirmation`, `ConfirmEmail`, `Lockout`, `AccessDenied` și zona `Account/Manage/*` **nu** există fizic în `Areas/Identity/Pages/`, dar **funcționează automat** deoarece sunt servite direct din pachetul NuGet `Microsoft.AspNetCore.Identity.UI`.

---

## 3. Detalierea Implementării pe Fiecare Fișier

### 3.1. `Models/ApplicationUser.cs`

* **Namespace:** `RecipeBox_CEV_BA.Models`

* **Moștenire:** `public class ApplicationUser : IdentityUser`

* **Proprietăți custom adăugate peste `AspNetUsers`:**

  | Proprietate | Tip C# | SQL Server | Obligatoriu | Validări Data Annotations |
  | :--- | :--- | :--- | :--- | :--- |
  | `FirstName` | `string` (`= string.Empty`) | `nvarchar(50)` | Da | `[Required]`, `[StringLength(50, MinimumLength = 2)]`, `[Display(Name = "First Name")]` |
  | `LastName` | `string` (`= string.Empty`) | `nvarchar(50)` | Da | `[Required]`, `[StringLength(50, MinimumLength = 2)]`, `[Display(Name = "Last Name")]` |
  | `About` | `string?` | `nvarchar(500)` | Nu | `[StringLength(500)]`, `[Display(Name = "About")]` |
  | `ProfileImage` | `string?` | `nvarchar(260)` | Nu | `[StringLength(260)]`, `[Display(Name = "Profile Image")]` — stochează calea relativă web (ex: `/images/profiles/<guid>.jpg`) |

* **Proprietăți de navigare existente (colecții 1-to-Many):**

  * `public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();`
  * `public virtual ICollection<RecipeVote> Votes { get; set; } = new List<RecipeVote>();`
  * `public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();`
  * `public virtual ICollection<Collection> Collections { get; set; } = new List<Collection>();`

---

### 3.2. `Data/ApplicationDbContext.cs` și Migrațiile

* **Namespace:** `RecipeBox_CEV_BA.Data`
* **Moștenire:** `public class ApplicationDbContext : IdentityDbContext<ApplicationUser>`
* **DbSet-uri înregistrate:** `Recipes`, `Categories`, `Tags`, `RecipeTags`, `RecipeVotes`, `Comments`, `Collections`, `SavedRecipes`.
* **Reguli critice din `OnModelCreating(ModelBuilder modelBuilder)`:**
  * Apelează **`base.OnModelCreating(modelBuilder);`** pe prima linie (obligatoriu pentru configurarea tabelelor Identity).
  * **Chei primare compuse:** `RecipeTag (RecipeId, TagId)`, `RecipeVote (UserId, RecipeId)`, `SavedRecipe (CollectionId, RecipeId)`.
  * **Indecși unici:** `Category.Name`, `Tag.Name`, `Collection (UserId, Name)`.
  * **Strategii `OnDelete` (atenție la ștergeri multiple în cascadă în SQL Server):**
    * `Recipe -> User`: `DeleteBehavior.Cascade`
    * `Recipe -> Category`: `DeleteBehavior.Restrict`
    * `RecipeVote -> User`, `Comment -> User`, `Collection -> User`: `DeleteBehavior.NoAction` (evită ciclurile de cascade delete în SQL Server)
    * `RecipeVote -> Recipe`, `Comment -> Recipe`, `RecipeTag -> Recipe/Tag`, `SavedRecipe -> Collection/Recipe`: `DeleteBehavior.Cascade`
* **Migrația pentru profil:** `AddApplicationUserProfileFields` adaugă strict cele 4 coloane (`About`, `FirstName`, `LastName`, `ProfileImage`) în `dbo.AspNetUsers` (cu `defaultValue: ""` pentru `FirstName` și `LastName`).

---

### 3.3. `Program.cs`

* **Configurarea serviciilor (`builder.Services`):**
  * `AddDbContext<ApplicationDbContext>` cu `UseSqlServer(connectionString)` (folosește `ConnectionStrings:DefaultConnection`).
  * `AddDefaultIdentity<ApplicationUser>(options => { ... }).AddEntityFrameworkStores<ApplicationDbContext>()`:
    * `options.SignIn.RequireConfirmedAccount = true;` — contul trebuie confirmat înainte de autentificare (prin pagina standard `RegisterConfirmation` → `ConfirmEmail`).
    * `options.User.RequireUniqueEmail = true;` — garantează unicitatea emailului în baza de date (esențial deoarece `UserName` este distinct de `Email`).
    * **Reguli parolă:**
      * `RequireDigit = true`
      * `RequireLowercase = true`
      * `RequireUppercase = true`
      * `RequireNonAlphanumeric = true`
      * `RequiredLength = 7`
    * **Reguli Lockout:**
      * `MaxFailedAccessAttempts = 5`
      * `DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5)`
* **Ordinea middleware-urilor (`app`):**
  1. `app.UseHttpsRedirection();`
  2. `app.UseStaticFiles();` — **CRITIC în .NET 10:** servește fișierele încărcate la runtime în `wwwroot/images/profiles/` (și viitoarele imagini de rețete), pe care `MapStaticAssets()` nu le poate servi deoarece le indexează doar la build-time.
  3. `app.UseRouting();`
  4. `app.UseAuthentication();` — identifică utilizatorul din cookie.
  5. `app.UseAuthorization();` — aplică politicile și atributele `[Authorize]`.
  6. `app.MapStaticAssets();` — servește optimizat fișierele statice existente la compilare (CSS/JS).
  7. `app.MapControllerRoute(...)` și `app.MapRazorPages().WithStaticAssets();`.

---

### 3.4. `Areas/Identity/Pages/_ViewImports.cshtml` & `_ViewStart.cshtml`

* **`Areas/Identity/Pages/_ViewImports.cshtml`:**
  * Conține doar `@using Microsoft.AspNetCore.Identity`, `@using RecipeBox_CEV_BA.Models` și `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`.
  * **Nu** conține `@using RecipeBox_CEV_BA.Data` (pentru a preveni orice ambiguitate de namespace).
* **`Areas/Identity/Pages/_ViewStart.cshtml`:**
  * Setează `Layout = "/Views/Shared/_Layout.cshtml";`.
* **`Areas/Identity/Pages/Account/_ViewImports.cshtml`:**
  * Conține `@using RecipeBox_CEV_BA.Areas.Identity.Pages.Account` pentru rezolvarea `@model RegisterModel`, `@model LoginModel`, `@model LogoutModel`.

---

### 3.5. Înregistrare — `Areas/Identity/Pages/Account/Register.cshtml` & `Register.cshtml.cs`

* **Clasă:** `RegisterModel : PageModel` marcată cu `[AllowAnonymous]`.
* **Dependențe injectate:** `UserManager<ApplicationUser>`, `IUserStore<ApplicationUser>`, `SignInManager<ApplicationUser>`, `ILogger<RegisterModel>`, `IEmailSender`, `IWebHostEnvironment`.
* **Model de input (`RegisterModel.InputModel`):**
  * `FirstName`: obligatoriu, 2–50 caractere.
  * `LastName`: obligatoriu, 2–50 caractere.
  * `UserName`: obligatoriu, 3–30 caractere, regex `^[a-zA-Z0-9._-]+$` (**interzice `@` și spațiile**, garantând separarea clară între Username și Email la Login).
  * `Email`: obligatoriu, `[EmailAddress]`.
  * `Password`: obligatoriu, 7–100 caractere (`MinimumLength = 7`, aliniat cu `Program.cs`), `[DataType(DataType.Password)]`.
  * `ConfirmPassword`: obligatoriu, `[Compare("Password")]`.
  * `About`: opțional, max 500 caractere.
  * `ProfileImageFile`: opțional (`IFormFile?`).
* **Metode implementate:**
  * `OnGetAsync(string? returnUrl = null)`: inițializează `ReturnUrl` și `ExternalLogins`.
  * `OnPostAsync(string? returnUrl = null)`:
    1. Protejează `returnUrl` prin `Url.IsLocalUrl(returnUrl)`.
    2. Validează `Input.ProfileImageFile` (dacă a fost trimis):
       * Respinge fișierele goale (`Length == 0`).
       * Limită maximă: **2 MB** (`2 * 1024 * 1024` bytes).
       * Extensii permise: `.jpg`, `.jpeg`, `.png`, `.webp`.
       * MIME types permise: `image/jpeg`, `image/jpg`, `image/png`, `image/webp`.
       * Generează un nume unic `Guid`: `$"{Guid.NewGuid()}{extension}"`.
    3. Dacă `ModelState.IsValid`:
       * Populează `ApplicationUser` (`Trim()` pe string-uri; `About` devine `null` dacă e gol/whitespace; `ProfileImage` primește `"/images/profiles/{generatedFileName}"` sau `null`).
       * Setează `UserName` și `Email` prin `_userStore` / `_emailStore`.
       * Apelează `_userManager.CreateAsync(user, Input.Password)`.
       * **Scriere sigură pe disc:** fișierul imagine se salvează în `wwwroot/images/profiles/` **doar după** ce `CreateAsync` reușește (previne fișierele orfane dacă parola sau emailul eșuează validarea Identity).
       * Generează tokenul de confirmare email (`GenerateEmailConfirmationTokenAsync`) și redirecționează către `RegisterConfirmation` (deoarece `RequireConfirmedAccount = true`).
       * Dacă `CreateAsync` eșuează, adaugă toate erorile Identity în `ModelState`.
  * `CreateUser()` & `GetEmailStore()`: metode helper interne standard Identity.
* **View (`Register.cshtml`):**
  * Formularul are **`enctype="multipart/form-data"`** (obligatoriu pentru upload `IFormFile`).
  * Include `<partial name="_ValidationScriptsPartial" />` pentru validare client-side și afișează erorile prin `asp-validation-summary="ModelOnly"` și `asp-validation-for`.

---

### 3.6. Autentificare — `Areas/Identity/Pages/Account/Login.cshtml` & `Login.cshtml.cs`

* **Clasă:** `LoginModel : PageModel` marcată cu `[AllowAnonymous]`.
* **Dependențe injectate:** `SignInManager<ApplicationUser>`, `UserManager<ApplicationUser>`, `ILogger<LoginModel>`.
* **Model de input (`LoginModel.InputModel`):**
  * `EmailOrUserName`: obligatoriu (`string`).
  * `Password`: obligatoriu, `[DataType(DataType.Password)]`.
  * `RememberMe`: `bool`.
* **Metode implementate:**
  * `OnGetAsync(string? returnUrl = null)`: curăță cookie-ul extern (`IdentityConstants.ExternalScheme`), validează `returnUrl` local și populează eventualul `ErrorMessage` din `TempData`.
  * `OnPostAsync(string? returnUrl = null)`:
    1. Validează `returnUrl` prin `Url.IsLocalUrl(returnUrl)`.
    2. **Autentificare duală (Email sau Username):** dacă `identifier.Contains('@')`, caută cu `_userManager.FindByEmailAsync(identifier)`, altfel caută cu `_userManager.FindByNameAsync(identifier)`.
    3. Dacă userul nu există, returnează mesaj generic `"Invalid login attempt."` (nu dezvăluie dacă contul există).
    4. Apelează `_signInManager.PasswordSignInAsync(user, Input.Password, Input.RememberMe, lockoutOnFailure: true)`.
    5. Tratează toate rezultatele:
       * `result.Succeeded` → `LocalRedirect(returnUrl)`
       * `result.RequiresTwoFactor` → redirecționare la `./LoginWith2fa`
       * `result.IsLockedOut` → redirecționare la `./Lockout`
       * `result.IsNotAllowed` → mesaj `"You must confirm your email address before logging in."`
       * Alt eșec → mesaj `"Invalid login attempt."`
* **View (`Login.cshtml`):**
  * Formular `method="post"` cu `asp-route-returnUrl="@Model.ReturnUrl"`, validare client-side (`_ValidationScriptsPartial`) și link către `./Register`.

---

### 3.7. Deconectare — `Areas/Identity/Pages/Account/Logout.cshtml` & `Logout.cshtml.cs`

* **Clasă:** `LogoutModel : PageModel` marcată cu `[AllowAnonymous]`.
* **Metodă implementată:**
  * `OnPost(string? returnUrl = null)`: apelează `await _signInManager.SignOutAsync();` și redirecționează în siguranță doar dacă `!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)`.
* **Securitate:** Deconectarea se face strict prin `POST` (cu token anti-CSRF generat automat de formularul Razor), prevenind atacurile CSRF de tip Logout.

---

### 3.8. Bara de Navigare — `Views/Shared/_LoginPartial.cshtml`

* Injectează `SignInManager<ApplicationUser>` și `UserManager<ApplicationUser>`.
* Dacă utilizatorul este autentificat (`SignInManager.IsSignedIn(User)`):
  * Încarcă obiectul complet `var currentUser = await UserManager.GetUserAsync(User);`.
  * Calculează `displayName` din `currentUser.FirstName` (cu fallback la `User.Identity?.Name`).
  * Afișează avatarul circular (`30x30px`, `object-fit: cover`) dacă `currentUser?.ProfileImage` nu este gol, alături de `Hello, @displayName!` (link către `/Account/Manage/Index`).
  * Afișează butonul **Logout** într-un `<form method="post">` către `/Account/Logout`.
* Dacă utilizatorul nu este autentificat: afișează linkurile **Register** și **Login**.

---

## 4. DO NOT RECREATE (Reguli pentru Echipă și AI)

Pentru a evita duplicatele, conflictele de compilare și bug-urile, **NU recreați și NU dublați** următoarele elemente:

1. **NU creați un `AccountController` MVC** pentru Register / Login / Logout — aceste fluxuri sunt deja implementate complet în `Areas/Identity/Pages/Account/`.
2. **NU creați o a doua clasă `ApplicationUser`** (în `Data/` sau `Areas/Identity/Data/`). Există o singură clasă `ApplicationUser` în **`Models/ApplicationUser.cs`** (`namespace RecipeBox_CEV_BA.Models`).
3. **NU rulați `Add New Scaffolded Item -> Identity` cu „Override all files”** — va suprascrie paginile personalizate `Register`, `Login`, `Logout` și poate introduce dubluri în `Program.cs` sau `_ViewImports.cshtml`.
4. **NU ștergeți `app.UseStaticFiles();`** din `Program.cs` — fără el, imaginile din `wwwroot/images/profiles/` (și viitoarele poze de rețete) vor returna `404 Not Found`.
5. **NU modificați moștenirea `ApplicationDbContext`** — trebuie să rămână `IdentityDbContext<ApplicationUser>`, iar `base.OnModelCreating(modelBuilder);` trebuie să rămână prima linie din `OnModelCreating`.
6. **NU injectați `UserManager<IdentityUser>` sau `SignInManager<IdentityUser>`** — folosiți întotdeauna **`ApplicationUser`** (`UserManager<ApplicationUser>`, `SignInManager<ApplicationUser>`), altfel aplicația va arunca excepție de Dependency Injection la runtime.

---

## 5. Puncte de Extensie și Ghid pentru Funcționalitățile Viitoare

### 5.1. Accesarea utilizatorului curent în Controllere și View-uri

* **Pentru a obține doar `UserId` (fără interogare în baza de date — recomandat pentru chei externe `Recipe.UserId`, `Comment.UserId`, `Collection.UserId`, `RecipeVote.UserId`):**

  ```csharp
  var userId = _userManager.GetUserId(User);
  // sau
  var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
  ```
* **Pentru a obține obiectul complet `ApplicationUser` (când aveți nevoie de `FirstName`, `LastName`, `About`, `ProfileImage`):**

  ```csharp
  var currentUser = await _userManager.GetUserAsync(User);
  ```

### 5.2. Adăugarea Rolurilor (ex: `Admin`, `User`)

* Momentan, în `Program.cs` este înregistrat doar `AddDefaultIdentity<ApplicationUser>(...)` (fără serviciul de roluri).
* Când se implementează sistemul de roluri:
  1. Adăugați `.AddRoles<IdentityRole>()` în `Program.cs` chiar înainte de `.AddEntityFrameworkStores<ApplicationDbContext>()`.
  2. Creați un `SeedData` (apelat la pornirea aplicației) pentru rolurile implicite și contul de Admin.
  3. În `Register.cshtml.cs` (după `CreateAsync` reușit), atribuiți rolul implicit (ex: `await _userManager.AddToRoleAsync(user, "User");`).

### 5.3. Editarea Profilului (`Account/Manage/Index`)

* Pagina `Account/Manage/Index` este momentan cea implicită din `Identity.UI` (editează doar `PhoneNumber`).
* Pentru a permite editarea `FirstName`, `LastName`, `About` și schimbarea `ProfileImage`:
  * Creați manual (fără „Override all files”) `Areas/Identity/Pages/Account/Manage/Index.cshtml` + `.cshtml.cs` (sau un `ProfileController` MVC dedicat).
  * Refolosiți aceleași reguli de validare pentru imagini (`.jpg`, `.jpeg`, `.png`, `.webp`, max 2 MB, salvare în `wwwroot/images/profiles/`).
  * **Important:** la înlocuirea imaginii de profil, ștergeți vechea imagine de pe disc (dacă există) pentru a nu acumula fișiere nefolosite.

### 5.4. Upload-ul de imagini pentru Rețete (`Recipe.ImagePath`)

* Modelul `Recipe` are deja `ImagePath` (`nvarchar(260)`).
* Folosiți același pattern sigur ca la `ProfileImage`: salvați imaginile într-un subfolder dedicat (ex: `wwwroot/images/recipes/`), cu nume `Guid`, validare de extensie + MIME type + dimensiune maximă, și scrieți pe disc doar după validarea modelului. `app.UseStaticFiles()` este deja configurat și le va servi automat.

### 5.5. Protejarea Rutelor și Verificarea Proprietății (Ownership)

* Folosiți atributul `[Authorize]` pe controllerele/acțiunile care necesită cont autentificat (ex: creare/editare/ștergere rețetă, votare, comentarii, colecții).
* Pentru operațiile de `Edit` și `Delete`, verificați întotdeauna că `entity.UserId == _userManager.GetUserId(User)` (sau că utilizatorul are rol de `Admin`).

### 5.6. Regula de lungime a parolei

* Lungimea minimă a parolei este **`7`** atât în `Program.cs` (`options.Password.RequiredLength = 7`), cât și în `Register.cshtml.cs` (`MinimumLength = 7`). Dacă schimbați această valoare, actualizați-o în ambele locuri (și în eventuala pagină `ChangePassword`).