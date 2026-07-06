# Gestion de Stock — Documentation Complète

## Aperçu du Projet

Application web ASP.NET MVC 5 (.NET Framework 4.7.2) pour la gestion des stocks, des achats et des ventes.  
Backend : MySQL via Entity Framework 6 (connector 6.9.12).  
Authentification : Forms Authentication.

---

## 1. Structure du Projet

```
Project-ASP-Gestion_Stock/
├── App_Start/
│   ├── BundleConfig.cs          # Configuration des bundles CSS/JS
│   ├── FilterConfig.cs          # Filtres globaux (Authorize, HandleError)
│   └── RouteConfig.cs           # Routes MVC par défaut
├── Controllers/
│   ├── AccountController.cs     # Connexion / Déconnexion
│   ├── AchatController.cs       # CRUD Achats (+ lignes)
│   ├── CategorieController.cs   # CRUD Catégories
│   ├── ClientController.cs      # CRUD Clients
│   ├── FournisseurController.cs # CRUD Fournisseurs
│   ├── HomeController.cs        # Tableau de bord (dashboard)
│   ├── LigneAchatController.cs  # CRUD Lignes d'achat
│   ├── LigneVenteController.cs  # CRUD Lignes de vente
│   ├── ProduitController.cs     # CRUD Produits
│   ├── UtilisateurController.cs # CRUD Utilisateurs
│   └── VenteController.cs       # CRUD Ventes (+ lignes)
├── Models/
│   ├── Achat.cs                 # Entité Achat
│   ├── AchatViewModel.cs        # ViewModel Achat + LigneAchatItem
│   ├── Categorie.cs             # Entité Catégorie
│   ├── Client.cs                # Entité Client
│   ├── Fournisseur.cs           # Entité Fournisseur
│   ├── LigneAchat.cs            # Entité LigneAchat
│   ├── LigneVente.cs            # Entité LigneVente
│   ├── LoginViewModel.cs        # ViewModel Connexion
│   ├── Produit.cs               # Entité Produit
│   ├── StockDbContext.cs        # DbContext EF6 + Fluent API
│   ├── Utilisateur.cs           # Entité Utilisateur
│   ├── Vente.cs                 # Entité Vente
│   └── VenteViewModel.cs        # ViewModel Vente + LigneVenteItem
├── Views/
│   ├── Account/
│   │   └── Login.cshtml         # Page de connexion (Layout = null)
│   ├── Achat/
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   ├── Create.cshtml        # Formulaire avec lignes dynamiques
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   ├── Categorie/
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   ├── Client/
│   │   └── ... (5 vues CRUD)
│   ├── Fournisseur/
│   │   └── ... (5 vues CRUD)
│   ├── Home/
│   │   ├── Index.cshtml         # Dashboard avec statistiques
│   │   ├── About.cshtml
│   │   └── Contact.cshtml
│   ├── LigneAchat/
│   │   └── ... (5 vues CRUD)
│   ├── LigneVente/
│   │   └── ... (5 vues CRUD)
│   ├── Produit/
│   │   └── ... (5 vues CRUD)
│   ├── Utilisateur/
│   │   └── ... (5 vues CRUD)
│   ├── Vente/
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   ├── Create.cshtml        # Formulaire avec lignes dynamiques
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml       # Layout avec sidebar + navbar
│   │   └── Error.cshtml         # Page d'erreur (Layout = null)
│   ├── _ViewStart.cshtml
│   └── Web.config               # Namespaces Razor
├── Global.asax.cs                # Application_Start + Database.SetInitializer
├── Web.config                     # Connexion MySQL, Forms Auth, EF providers
├── packages.config               # 33 packages NuGet
└── DOCUMENTATION.md              # Ce fichier
```

---

## 2. Modèle de Données (MySQL)

### Tables

| Table | PK | Colonnes | FK |
|-------|----|----------|----|
| `categorie` | IdCategorie (int) | Nom (varchar) | — |
| `client` | IdClient (int) | Nom (varchar), Adresse (varchar?), Telephone (varchar?) | — |
| `fournisseur` | IdFournisseur (int) | Nom (varchar), Adresse (varchar?), Telephone (varchar?) | — |
| `produit` | IdProduit (int) | Nom (varchar), Prix (decimal), QuantiteStock (int) | IdCategorie → categorie |
| `achat` | IdAchat (int) | DateAchat (date) | IdFournisseur → fournisseur |
| `ligneachat` | IdLigneAchat (int) | Quantite (int), PrixAchat (decimal) | IdAchat → achat, IdProduit → produit |
| `vente` | IdVente (int) | DateVente (date) | IdClient → client |
| `lignevente` | IdLigneVente (int) | Quantite (int), PrixVente (decimal) | IdVente → vente, IdProduit → produit |
| `utilisateur` | IdUtilisateur (int) | Nom (varchar), Prenom (varchar), Email (varchar unique), PWD (varchar) | — |

### Règles de cascade

| Parent | Enfant | Cascade activée ? |
|--------|--------|-------------------|
| Categorie | Produit | NON |
| Produit | LigneAchat | NON |
| Produit | LigneVente | NON |
| Client | Vente | NON |
| Fournisseur | Achat | NON |
| Achat | LigneAchat | OUI (EF par défaut) |
| Vente | LigneVente | OUI (EF par défaut) |

Tous les colonnes `varchar` sont configurées `varchar` non-Unicode via Fluent API.

---

## 3. DbContext (StockDbContext.cs)

Fichier : `Models/StockDbContext.cs`

- Type : `DbContext` avec `[DbConfigurationType(typeof(MySqlEFConfiguration))]`
- Connexion : chaîne `"StockDb"` depuis `Web.config`
- Initialiseur : `Database.SetInitializer<StockDbContext>(null)` (désactivé)
- 9 DbSet : `Categories`, `Clients`, `Fournisseurs`, `Produits`, `Achats`, `LigneAchats`, `Ventes`, `LigneVentes`, `Utilisateurs`
- Fluent API : mappe chaque entité à son nom de table, définit les clés primaires, relations et règles de cascade

---

## 4. Configuration (Web.config)

### Connexion MySQL
```xml
<connectionStrings>
  <add name="StockDb" providerName="MySql.Data.MySqlClient"
       connectionString="server=localhost;port=3306;database=gestion_stock;uid=root;password=;" />
</connectionStrings>
```

### Authentification
- Mode : Forms Authentication
- URL de connexion : `~/Account/Login`
- Timeout : 2880 minutes (48h)
- Cookie persistant via `RememberMe`

### Sécurité
- Filtre global `[Authorize]` sur tous les contrôleurs (sauf AccountController qui a `[AllowAnonymous]`)
- `[ValidateAntiForgeryToken]` sur tous les POST
- `[Bind(Include = "...")]` sur tous les Create/Edit

---

## 5. Packages NuGet (33)

| Package | Version |
|---------|---------|
| EntityFramework | 6.5.2 |
| MySql.Data | 6.9.12 |
| MySql.Data.Entity | 6.9.12 |
| Microsoft.AspNet.Mvc | 5.2.9 |
| Microsoft.AspNet.Razor | 3.2.9 |
| Microsoft.AspNet.WebPages | 3.2.9 |
| bootstrap | 5.2.3 |
| jQuery | 3.4.1 |
| jQuery.Validation | 1.17.0 |
| Microsoft.jQuery.Unobtrusive.Validation | 3.2.11 |
| Modernizr | 2.8.3 |
| Newtonsoft.Json | 12.0.2 |
| Microsoft.AspNet.Web.Optimization | 1.1.3 |
| BouncyCastle.Cryptography | 2.6.2 |
| Google.Protobuf | 3.32.0 |
| System.Configuration.ConfigurationManager | 8.0.0 |
| System.Memory | 4.5.5 |
| System.Buffers | 4.5.1 |
| System.Runtime.CompilerServices.Unsafe | 6.0.0 |
| System.Threading.Tasks.Extensions | 4.5.4 |
| System.IO.Pipelines | 5.0.2 |
| System.Numerics.Vectors | 4.5.0 |
| K4os.Compression.LZ4 | 1.3.8 |
| K4os.Compression.LZ4.Streams | 1.3.8 |
| K4os.Hash.xxHash | 1.0.8 |
| ZstdSharp.Port | 0.8.6 |
| WebGrease | 1.6.0 |
| Antlr | 3.5.0.2 |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform | 2.0.1 |
| Microsoft.Web.Infrastructure | 2.0.1 |
| Microsoft.Bcl.AsyncInterfaces | 5.0.0 |

---

## 6. Contrôleurs (11)

### AccountController
- `[AllowAnonymous]` (classe)
- `Login()` GET — affiche le formulaire
- `Login()` POST — vérifie Email + PWD dans `utilisateurs`, appelle `FormsAuthentication.SetAuthCookie`
- `Logout()` — `FormsAuthentication.SignOut()` → redirige vers login
- ⚠️ Mots de passe stockés en clair (PWD en varchar)

### HomeController
- Dashboard : compte des enregistrements dans chaque table + somme des stocks
- `About()` / `Contact()` — pages statiques

### Contrôleurs CRUD (9)
Tous suivent le même pattern :
- `Index()` — liste avec `.Include()` pour les noms liés
- `Details(int? id)` — un élément, `HttpStatusCodeResult(400)` si null, `HttpNotFound()` si absent
- `Create()` GET — `SelectList` pour les FKs, retourne `new ModelType()`
- `Create()` POST — `[Bind]`, `ModelState.IsValid`, `db.Add`, `SaveChanges()`
- `Edit()` GET — `db.Find(id)`, pré-remplit `SelectList`
- `Edit()` POST — `[Bind]`, `EntityState.Modified`, `SaveChanges()`
- `Delete()` GET — confirmation
- `DeleteConfirmed(int id)` — null guard, `db.Remove`, `SaveChanges()`
- `Dispose(bool)` — libère DbContext

Spécificités :
- **Produit** — `.Include(p => p.Categorie)`
- **Achat** — ViewModel `AchatViewModel`, lignes dynamiques JS
- **Vente** — ViewModel `VenteViewModel`, lignes dynamiques JS
- **Achat/Vente DeleteConfirmed** — chargement explicite des lignes enfants avant suppression

---

## 7. ViewModels (3)

### `LoginViewModel`
```
Email (string, [Required])
Password (string, [Required], [DataType.Password])
RememberMe (bool)
```

### `VenteViewModel`
```
IdVente (int)
DateVente (DateTime, default=now)
IdClient (int, [Required])
Lignes (List<LigneVenteItem>)
```
`LigneVenteItem` : `IdProduit [Range 1..]`, `Quantite [Range 1..]`, `PrixVente [Range positive]`

### `AchatViewModel`
```
IdAchat (int)
DateAchat (DateTime, default=now)
IdFournisseur (int, [Required])
Lignes (List<LigneAchatItem>)
```
`LigneAchatItem` : `IdProduit [Range 1..]`, `Quantite [Range 1..]`, `PrixAchat [Range positive]`

---

## 8. Vues (Razor, 45+ fichiers)

### `_Layout.cshtml`
- Sidebar sombre (250px) avec navigation vers toutes les entités
- Barre supérieure avec nom d'utilisateur
- Bootstrap 5 + Bootstrap Icons
- Classes : `table`, `btn`, `form-control`, `form-select`, `card`, `shadow-sm`, `rounded-4`

### `Account/Login.cshtml`
- `Layout = null`, page standalone centrée
- Carte avec Email/Password/RememberMe
- Validation anti-forgery + `jqueryval`

### `Home/Index.cshtml`
- 7 cartes statistiques : Produits, Catégories, Clients, Fournisseurs, Achats, Ventes, Stock total
- Actions rapides : Nouveau produit, client, achat, vente

### Vues CRUD
Chaque contrôleur a 5 vues : `Index`, `Details`, `Create`, `Edit`, `Delete`
- **Index** : table `.table.table-striped` + bouton Nouveau + liens Modifier/Détails/Supprimer
- **Details** : `<dl>` + table des lignes (Achat/Vente)
- **Create/Edit** : formulaires avec validation
- **Delete** : détails + confirmation
- **Achat/Vente Create/Edit** : table produits dynamique JS (ajout/suppression de lignes)

### Fichiers spéciaux
- `Error.cshtml` : `Layout = null`, page HTML complète
- `_ViewStart.cshtml` : définit le layout par défaut
- `Views/Web.config` : namespaces Razor (System.Linq, System.Web.Mvc, ...)

---

## 9. Routes

```csharp
routes.MapRoute(
    name: "Default",
    url: "{controller}/{action}/{id}",
    defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
);
```

---

## 10. Authentification

1. Non-authentifié → redirigé vers `/Account/Login` (filtre global `[Authorize]`)
2. Saisie Email + Mot de passe
3. Vérification dans `utilisateur` (Email + PWD en clair)
4. `FormsAuthentication.SetAuthCookie(email, rememberMe)`
5. Navigation autorisée sur toutes les pages
6. Déconnexion : `FormsAuthentication.SignOut()`

**⚠️ Sécurité** : Les mots de passe sont en clair. Recommandation : utiliser BCrypt ou `System.Web.Helpers.Crypto`.

---

## 11. Gestion des Achats / Ventes (Lignes Dynamiques)

### Création
1. Choix du client/fournisseur + date
2. Clic "Ajouter un produit" → ligne JS avec `<select>` (produits) + quantité + prix
3. Compteur JS (`Lignes[0]`, `Lignes[1]`, ...) lié en collection ASP.NET

### Modification
- Recharge lignes existantes depuis la DB
- Stratégie delete-all-insert-all : supprime toutes les lignes puis recrée
- Index JS reprend au nombre de lignes existantes

### Suppression
- Charge les lignes enfants explicitement avant suppression parent
- Null guard + HttpNotFound() si ID invalide

---

## 12. Bonnes Pratiques Appliquées

| Pratique | Statut |
|----------|--------|
| `[Bind(Include)]` sur Create/Edit | ✅ |
| `[ValidateAntiForgeryToken]` sur tous les POST | ✅ |
| `HttpStatusCodeResult(400)` si id null | ✅ |
| `HttpNotFound()` si entité absente | ✅ |
| `Dispose()` du DbContext | ✅ |
| `.Include()` pour chargement eager | ✅ |
| Null guard sur `DeleteConfirmed` | ✅ |
| Validation via Data Annotations | ✅ |
| ViewModels pour formulaires complexes | ✅ (Vente, Achat, Login) |
| `Database.SetInitializer(null)` | ✅ |
| Cascade delete désactivée sur FKs critiques | ✅ |
| Collection binding avec JS dynamique | ✅ |
| `int?` → `.Value` (compatibilité MySQL) | ✅ |
| `System.Linq` dans vues Razor | ✅ |
| `Layout = null` sur Error/Login | ✅ |
| Colonnes varchar (pas LONGTEXT) | ✅ |

---

## 13. Prérequis

- Windows + Visual Studio 2022
- .NET Framework 4.7.2 SDK
- MySQL 5.6+ / MariaDB 10+ (XAMPP, WAMP, ou serveur)
- Base de données `gestion_stock` avec les 9 tables

### Pour exécuter
1. Ouvrir le projet dans Visual Studio
2. Vérifier la connexion MySQL dans `Web.config`
3. Rebuild (Build → Rebuild Solution)
4. Lancer (F5) → redirigé vers `/Account/Login`
5. Se connecter avec un utilisateur existant dans `utilisateur`

---

## 14. Améliorations Futures Suggérées

- Hachage des mots de passe (BCrypt)
- Page d'erreur personnalisée (`<customErrors mode="RemoteOnly">`)
- Mode production (`debug="false"`)
- Pagination (`PagedList.Mvc`)
- Filtres de recherche
- Export Excel / PDF
- Dashboard avec graphiques (Chart.js)
- Gestion des rôles / permissions
- Historique des modifications
- Upload d'images pour les produits
