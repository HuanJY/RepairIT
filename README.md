# RepairIT

**Binôme :** YEN Huanjie MYCHALSKI Ronan

Application de gestion d'un prestataire de **vente et de réparation d'ordinateurs**, développée en microservices avec ASP.NET Core, Blazor et EF Core (projet ALTN71 – EFREI 2026-2027).

## Sommaire

1. [Architecture](#architecture)
2. [Lancer le projet](#lancer-le-projet)
3. [Microservices et endpoints](#microservices-et-endpoints)
4. [Modèle de données](#modèle-de-données)
5. [Choix techniques](#choix-techniques)
6. [Tests unitaires](#tests-unitaires)
7. [Intégration continue](#intégration-continue)



## Architecture

```
RepairIT.sln
├── RepairIT.Client                   Front Blazor WebAssembly (port 5000)
├── RepairIT.Gateway                  Gateway YARP : point d'entrée unique des API (port 5010)
├── RepairIT.CatalogService           API du catalogue d'ordinateurs (port 5101)
├── RepairIT.UsersService             API des utilisateurs (port 5102)
├── RepairIT.RepairService            API des réparations (port 5103)
├── RepairIT.SalesService             API des ventes et du tableau de bord (port 5104)
├── RepairIT.CustomersService         API des clients (port 5105)
├── RepairIT.AuthentificationService  API d'authentification (Keycloak) – squelette (port 5106)
├── RepairIT.Shared                   Modèles, énumérations et DTO partagés (classlib)
├── RepairIT.CatalogService.Tests     Tests unitaires du catalogue (xUnit, Moq)
├── RepairIT.UsersService.Tests       Tests unitaires des utilisateurs (xUnit, Moq)
├── RepairIT.CustomersService.Tests   Tests unitaires des clients (xUnit, Moq)
├── RepairIT.RepairService.Tests      Tests unitaires des réparations (xUnit, Moq)
└── RepairIT.SalesService.Tests       Tests unitaires des ventes (xUnit, Moq)
```

Flux des appels :

```
Client Blazor (5000)
      │
      ▼
Gateway YARP (5010)
      ├── /api/ordinateurs/**  → CatalogService   (5101) → PostgreSQL (catalog_db)
      ├── /api/utilisateurs/** → UsersService     (5102) → PostgreSQL (users_db)
      ├── /api/reparations/**  → RepairService    (5103) → PostgreSQL (repair_db)
      ├── /api/ventes/**       → SalesService     (5104) → PostgreSQL (sales_db) + CatalogService (stock)
      └── /api/clients/**      → CustomersService (5105) → PostgreSQL (customers_db)
```

Organisation interne d'un microservice :

```
RepairIT.CatalogService
├── Controllers/   Endpoints REST (reçoivent le service par injection)
├── Services/      Interface + implémentation de la logique métier
├── Data/          Contexte EF Core + initialisation de la base
├── Migrations/    Migrations EF Core (générées avec dotnet ef)
├── Program.cs     Injection des dépendances, base, Swagger
└── appsettings.json  Chaîne de connexion et niveaux de log
```

## Lancer le projet

### Prérequis

- SDK **.NET 10**
- Outil EF Core : `dotnet tool install --global dotnet-ef`
- **Docker Desktop** (pour PostgreSQL)

### Base de données

PostgreSQL 17 tourne dans un conteneur Docker (`docker-compose.yml`, port 5432). Au premier démarrage, le script `docker/postgres/init.sql` crée une base par microservice : `catalog_db`, `users_db`, `customers_db`, `repair_db` et `sales_db`.

```
docker compose up -d --wait
```

Cette commande est lancée automatiquement par `lancer-repairit.bat`. Les migrations EF Core sont versionnées dans les dossiers `Migrations` : chaque API les applique au démarrage (`Database.Migrate()`) puis insère son jeu de données de départ si la table est vide.

Pour repartir d'une base vide : `docker compose down -v`.

### Lancer tous les projets en une fois

Double-cliquer sur **`lancer-repairit.bat`** (ou le lancer depuis un terminal à la racine).

Le script compile la solution, puis ouvre une fenêtre par projet. Le front est accessible sur **http://localhost:5000**.

| Projet | Adresse |
|---|---|
| Client Blazor | http://localhost:5000 |
| Gateway | http://localhost:5010 |
| CatalogService | http://localhost:5101/swagger |
| UsersService | http://localhost:5102/swagger |
| RepairService | http://localhost:5103/swagger |
| SalesService | http://localhost:5104/swagger |
| CustomersService | http://localhost:5105/swagger |
| AuthentificationService | http://localhost:5106/swagger |

Au premier lancement, chaque base est remplie avec un jeu de données de départ : 6 ordinateurs ; utilisateurs user1, user2 et user3 (les mêmes comptes que dans Keycloak) ; 4 clients ; 6 réparations (une par statut) ; 8 ventes sur les 3 derniers mois. Ce chargement peut être désactivé avec `BaseDeDonnees:ChargerJeuDeDonnees` dans `appsettings.json`.

## Microservices et endpoints

### CatalogService – `/api/ordinateurs`

| Verbe | Route | Réponses |
|---|---|---|
| GET | `/api/ordinateurs` | 200 : liste triée par marque puis nom |
| GET | `/api/ordinateurs/{id}` | 200, 404 si introuvable |
| POST | `/api/ordinateurs` | 201 + en-tête `Location`, 400 si données invalides |
| PUT | `/api/ordinateurs/{id}` | 204, 404 si introuvable |
| DELETE | `/api/ordinateurs/{id}` | 204, 404 si introuvable |

### UsersService – `/api/utilisateurs`

| Verbe | Route | Réponses |
|---|---|---|
| GET | `/api/utilisateurs` | 200 : liste triée par nom |
| GET | `/api/utilisateurs/{id}` | 200, 404 si introuvable |
| POST | `/api/utilisateurs` | 201, 400 si données invalides, 409 si l'e-mail est déjà utilisé |

### CustomersService – `/api/clients`

| Verbe | Route | Réponses |
|---|---|---|
| GET | `/api/clients` | 200 : liste triée par nom puis prénom |
| GET | `/api/clients/{id}` | 200, 404 si introuvable |
| POST | `/api/clients` | 201 + en-tête `Location`, 400 si données invalides |
| PUT | `/api/clients/{id}` | 204, 404 si introuvable |
| GET | `/api/clients/export` | 200 : fichier `clients.csv` (séparateur `;`, UTF-8 avec BOM pour Excel) |

### RepairService – `/api/reparations`

| Verbe | Route | Corps | Réponses |
|---|---|---|---|
| GET | `/api/reparations` | – | 200 : liste, plus récentes en premier |
| GET | `/api/reparations/{id}` | – | 200, 404 si introuvable |
| POST | `/api/reparations` | `ClientId`, `OrdinateurId`, `UtilisateurId`, `Type`, `Description` | 201 (statut `EnAttente`, montant 0), 400 si données invalides |
| PUT | `/api/reparations/{id}/statut` | `Statut` | 204, 404, 409 si la transition est interdite |
| PUT | `/api/reparations/{id}/cloture` | `Montant` | 204, 404, 409 si déjà terminée, livrée ou annulée |

> **Archivage d'une réparation :** cette fonction (slide 19) n'est pas implémentée car dans le mail il est dit que ce n'est pas nécessaire.

### SalesService – `/api/ventes`

Les routes de lecture acceptent `debut` et `fin` (`yyyy-MM-dd`, facultatifs, jour de fin inclus).

| Verbe | Route | Réponses |
|---|---|---|
| GET | `/api/ventes` | 200 : historique, plus récentes en premier |
| GET | `/api/ventes/{id}` | 200, 404 si introuvable |
| POST | `/api/ventes` | 201 ; 400 si ordinateur inconnu ; 409 si stock insuffisant ; 503 si le catalogue ne répond pas |
| GET | `/api/ventes/chiffre-affaires` (+ `/export`) | 200 : total et détail par mois (CSV pour l'export) |
| GET | `/api/ventes/top-produits?nombre=5` (+ `/export`) | 200 : produits les plus vendus, `nombre` borné entre 1 et 50 |
| GET | `/api/ventes/statistiques` | 200 : nombre de ventes, CA, panier moyen, nombre de clients |
| GET | `/api/ventes/tableau-de-bord` | 200 : statistiques, CA par mois, top produits et dernières ventes en un seul appel |

Une vente vérifie puis décrémente le stock dans le CatalogService, et copie le nom et le prix de l'ordinateur. La page front `/tableau-de-bord` affiche ces indicateurs ; tous les calculs sont faits par l'API.

### Service squelette

`AuthentificationService` expose pour l'instant `GET /api/statut`, qui confirme que le service répond.


## Modèle de données

Chaque microservice possède **sa propre base** (principe des microservices) : `catalog_db`, `users_db`, `customers_db`, `repair_db` et `sales_db`, hébergées sur le même serveur PostgreSQL.

```mermaid
erDiagram
    ORDINATEUR {
        int Id PK
        string Nom
        string Marque
        string Processeur
        int RamGo
        int StockageGo
        string Type "Portable, Fixe, ToutEnUn, Serveur"
        decimal Prix "numeric(10,2)"
        int Stock
    }
    UTILISATEUR {
        int Id PK
        string UserKeycloak "valeur par défaut en V1"
        string Nom
        string Prenom
        string Email UK
        string Role "Gestionnaire, Administrateur"
        bool EstActif
        datetime DateCreation
    }
    CLIENT {
        int Id PK
        string Nom
        string Prenom
        string Telephone
        string Email "facultatif"
        string AdressePostale
        datetime DateCreation
    }
    REPARATION {
        int Id PK
        datetime DateDepot
        datetime DateCloture "null tant que non clôturée"
        string Statut "EnAttente, Diagnostic, EnCours, Termine, Livre, Annule"
        string Type "Diagnostic, ReinstallationWindows, ... (9 types)"
        string Description
        decimal Montant "numeric(10,2)"
        int ClientId "Id dans customers_db"
        int OrdinateurId "Id dans catalog_db"
        int UtilisateurId "Id dans users_db"
    }
    CLIENT ||..o{ REPARATION : "ClientId"
    ORDINATEUR ||..o{ REPARATION : "OrdinateurId"
    UTILISATEUR ||..o{ REPARATION : "UtilisateurId"
    VENTE {
        int Id PK
        datetime DateVente
        int OrdinateurId "Id dans catalog_db"
        string NomOrdinateur "copié à la vente"
        int Quantite
        decimal PrixUnitaire "numeric(10,2), copié à la vente"
        decimal Montant "numeric(10,2)"
        int ClientId "Id dans customers_db"
        int UtilisateurId "Id dans users_db"
    }
    CLIENT ||..o{ VENTE : "ClientId"
    ORDINATEUR ||..o{ VENTE : "OrdinateurId"
    UTILISATEUR ||..o{ VENTE : "UtilisateurId"
```

- **Aucun mot de passe** n'est stocké : l'authentification sera déléguée à Keycloak.
- `UserKeycloak` vaut `non-lie-keycloak` tant que les comptes ne sont pas reliés à Keycloak.
- L'e-mail d'un utilisateur est **unique** (index unique en base, vérifié aussi par le service).
- L'e-mail d'un client est facultatif ; il est enregistré en minuscules, et `null` s'il est vide.
- Les liens d'une réparation vers le client, l'ordinateur et l'utilisateur sont de **simples Id** (lignes en pointillé) : chaque table est dans une base différente, il n'y a donc pas de clé étrangère. La vérification de leur existence via la Gateway est prévue pour la V4.

### Cycle de vie d'une réparation

```mermaid
stateDiagram-v2
    [*] --> EnAttente : POST /api/reparations
    EnAttente --> Diagnostic
    Diagnostic --> EnCours
    EnAttente --> EnCours
    EnAttente --> Annule
    Diagnostic --> Annule
    EnCours --> Annule
    EnAttente --> Termine : clôture
    Diagnostic --> Termine : clôture
    EnCours --> Termine : clôture
    Termine --> Livre
    Livre --> [*]
    Annule --> [*]
```

- Tant qu'une réparation n'est pas terminée, son statut peut passer librement entre `EnAttente`, `Diagnostic` et `EnCours`, ou vers `Annule`.
- `Termine` n'est accessible que par **la clôture** (`PUT /cloture`), qui fixe le montant et la date de clôture.
- `Livre` n'est possible que depuis `Termine`.
- `Livre` et `Annule` sont **définitifs** ; une réparation terminée ne peut pas être clôturée une deuxième fois (409).


## Choix techniques

| Sujet | Choix | Raison |
|---|---|---|
| Modèles partagés | `RepairIT.Shared` (sans dépendance à EF Core) | Le front et les API utilisent les mêmes classes ; les règles de validation (`[Required]`, `[Range]`…) sont écrites une seule fois |
| Injection de dépendances | Interface + implémentation (`IOrdinateurService`), `AddScoped` | Le contrôleur ne dépend que du contrat, ce qui permet de le tester avec un mock |
| Configuration | Chaînes de connexion, URL de la Gateway, origine CORS et section `BaseDeDonnees` (`ChargerJeuDeDonnees`, `NombreMaxTentatives`) dans `appsettings.json`, lue avec `GetSection().Get<T>()` | Rien n'est écrit en dur ; une chaîne de connexion absente arrête l'API avec un message clair |
| Logging | `ILogger<T>` injecté ; services : actions métier en `Information`, lectures en `Debug`, refus en `Warning` ; contrôleurs : 404 en `Warning` | Pas de doublon entre contrôleur et service ; `Debug` activé seulement en Development (`"RepairIT": "Debug"`) |
| Résilience | `EnableRetryOnFailure(NombreMaxTentatives)` | L'API réessaie si PostgreSQL n'est pas encore prêt au démarrage |
| Base de données | EF Core + PostgreSQL 17 sous Docker (port 5432), une base par microservice | SQLite en V1, remplacé en V2 comme demandé ; Docker évite d'installer PostgreSQL sur chaque poste |
| Prix | `decimal` en C#, `numeric(10,2)` en base | Montant exact au centime, sans erreur d'arrondi |
| Initialisation de la base | `Migrate()` sur PostgreSQL, `EnsureCreated()` sur la base InMemory des tests | Le même initialiseur est testé sans dépendre de SQLite ni d'un serveur PostgreSQL |
| Accès aux données | LINQ asynchrone (`ToListAsync`, `FirstOrDefaultAsync`…) | Le serveur n'est pas bloqué pendant les requêtes |
| Gateway | YARP, routes dans `appsettings.json` | Point d'entrée unique pour le front, CORS géré à un seul endroit |
| Front | Blazor WebAssembly + clients HTTP typés (`AddHttpClient<IService, Service>`) | HttpClientFactory, recommandé par le cours ; design personnalisé (pas le thème Blazor par défaut) |
| Énumérations | Sérialisées en texte (`JsonStringEnumConverter`) | JSON lisible (`"Portable"` plutôt que `0`) dans Swagger et le front |
| Résultat d'une opération | Énumération `ResultatOperation` (`Reussi`, `Introuvable`, `Refuse`) renvoyée par le service des réparations | Le service ne connaît pas HTTP ; le contrôleur traduit en 204, 404 ou 409 |
| Export CSV | Séparateur `;`, valeurs contenant `;` ou `"` entourées de guillemets, UTF-8 avec BOM | S'ouvre directement dans Excel en français, accents compris |
| Statistiques de ventes | LINQ `GroupBy` / `Sum` / `Take` asynchrone, traduit en SQL ; tailles du tableau de bord dans la section `TableauDeBord` (`IOptions`) | Seuls les résultats agrégés sortent de la base |
| Appel au catalogue | `ICatalogueClient` via `AddHttpClient` (HttpClientFactory) | Le stock reste géré par le catalogue ; simulé avec Moq dans les tests |


## Tests unitaires

Outils : **xUnit**, **Moq**, **EF Core InMemory**.

- Les **services** sont testés sur une base en mémoire, recréée vide pour chaque test.
- Les **contrôleurs** sont testés avec un service simulé (Moq), pour vérifier les codes HTTP renvoyés.

| Projet | Ce qui est testé |
|---|---|
| CatalogService.Tests | CRUD des ordinateurs, tri, initialisation de la base |
| UsersService.Tests | Création (e-mail unique), lecture, initialisation de la base |
| CustomersService.Tests | Ajout et nettoyage des champs, modification, tri, export CSV (échappement), initialisation de la base |
| RepairService.Tests | Enregistrement, clôture, transitions de statut autorisées et interdites, codes HTTP 204/404/409, initialisation de la base |
| SalesService.Tests | Enregistrement d'une vente (stock, refus, catalogue injoignable), filtre par période, CA par mois, top produits, statistiques, tableau de bord, exports CSV, codes HTTP, initialisation de la base |

```
dotnet test
```

Couverture de code (objectif : 50 % minimum) :

```
dotnet test --settings coverlet.runsettings --collect:"XPlat Code Coverage"
```

Les rapports `coverage.cobertura.xml` sont générés dans le dossier `TestResults` de chaque projet de tests.


## Intégration continue

Le workflow GitHub Actions `.github/workflows/ci.yml` s'exécute à chaque commit (toutes les branches) et sur les Pull Requests vers `main` et `production`. Il est dédié uniquement à l'intégration continue :

1. restauration des dépendances (`dotnet restore`) ;
2. compilation (`dotnet build`) ;
3. exécution des tests (`dotnet test`) ;
4. calcul et publication de la couverture de code (ReportGenerator).

Le pourcentage de couverture est affiché dans le résumé de chaque exécution (onglet **Actions**) et le rapport détaillé est téléchargeable en bas de la page. Les migrations EF Core, les `Program.cs` et le code OpenAPI généré automatiquement sont exclus du calcul (`coverlet.runsettings`).


## Organisation Git

| Branche | Rôle |
|---|---|
| `production` | Dernière version livrée et corrigée |
| `main` | Branche d'intégration du binôme |
| `feature/...` | Une branche par fonctionnalité, fusionnée dans `main` |
