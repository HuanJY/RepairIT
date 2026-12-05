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
├── RepairIT.RepairService            API des réparations – squelette (port 5103)
├── RepairIT.SalesService             API des ventes – squelette (port 5104)
├── RepairIT.CustomersService         API des clients – squelette (port 5105)
├── RepairIT.AuthentificationService  API d'authentification (Keycloak) – squelette (port 5106)
├── RepairIT.Shared                   Modèles, énumérations et DTO partagés (classlib)
├── RepairIT.CatalogService.Tests     Tests unitaires du catalogue (xUnit, Moq)
└── RepairIT.UsersService.Tests       Tests unitaires des utilisateurs (xUnit, Moq)
```

Flux des appels :

```
Client Blazor (5000)
      │
      ▼
Gateway YARP (5010)
      ├── /api/ordinateurs/**  → CatalogService (5101) → PostgreSQL (catalog_db)
      └── /api/utilisateurs/** → UsersService   (5102) → PostgreSQL (users_db)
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

PostgreSQL 17 tourne dans un conteneur Docker (`docker-compose.yml`, port 5432). Au premier démarrage, le script `docker/postgres/init.sql` crée une base par microservice : `catalog_db`, `users_db`, `customers_db` et `repair_db`.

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

Au premier lancement, chaque base est remplie avec un jeu de données de départ (6 ordinateurs ; utilisateurs user1, user2 et user3, les mêmes comptes que dans Keycloak).

### Base de données

PostgreSQL 17 tourne dans un conteneur Docker (`docker-compose.yml`, port 5432).
Au premier démarrage, le script `docker/postgres/init.sql` crée une base par microservice :
`catalog_db`, `users_db`, `customers_db` et `repair_db`.

    docker compose up -d --wait

`lancer-repairit.bat` lance cette commande automatiquement. Chaque API applique ensuite
ses migrations EF Core au démarrage (`Database.Migrate()`) et insère un jeu de données de départ.

Pour repartir d'une base vide : `docker compose down -v`.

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

### Services squelettes

`RepairService`, `SalesService`, `CustomersService` et `AuthentificationService` exposent pour l'instant `GET /api/statut`, qui confirme que le service répond.


## Modèle de données

Chaque microservice possède **sa propre base** (principe des microservices) : `catalog_db` pour le catalogue, `users_db` pour les utilisateurs, toutes hébergées sur le même serveur PostgreSQL.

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
```

- **Aucun mot de passe** n'est stocké : l'authentification sera déléguée à Keycloak.
- `UserKeycloak` vaut `non-lie-keycloak` tant que les comptes ne sont pas reliés à Keycloak.
- L'e-mail d'un utilisateur est **unique** (index unique en base, vérifié aussi par le service).


## Choix techniques

| Sujet | Choix | Raison |
|---|---|---|
| Modèles partagés | `RepairIT.Shared` (sans dépendance à EF Core) | Le front et les API utilisent les mêmes classes ; les règles de validation (`[Required]`, `[Range]`…) sont écrites une seule fois |
| Injection de dépendances | Interface + implémentation (`IOrdinateurService`), `AddScoped` | Le contrôleur ne dépend que du contrat, ce qui permet de le tester avec un mock |
| Configuration | Chaînes de connexion, URL de la Gateway, origine CORS et section `BaseDeDonnees` (`ChargerJeuDeDonnees`, `NombreMaxTentatives`) dans `appsettings.json`, lue avec `GetSection().Get<T>()` | Rien n'est écrit en dur ; une chaîne de connexion absente arrête l'API avec un message clair |
| Logging | `ILogger<T>` injecté dans les services et contrôleurs | Trace des créations, modifications, suppressions et des erreurs 404/409 |
| Résilience | `EnableRetryOnFailure(NombreMaxTentatives)` | L'API réessaie si PostgreSQL n'est pas encore prêt au démarrage |
| Base de données | EF Core + PostgreSQL 17 sous Docker (port 5432), une base par microservice | SQLite en V1, remplacé en V2 comme demandé ; Docker évite d'installer PostgreSQL sur chaque poste |
| Prix | `decimal` en C#, `numeric(10,2)` en base | Montant exact au centime, sans erreur d'arrondi |
| Initialisation de la base | `Migrate()` sur PostgreSQL, `EnsureCreated()` sur la base InMemory des tests | Le même initialiseur est testé sans dépendre de SQLite ni d'un serveur PostgreSQL |
| Accès aux données | LINQ asynchrone (`ToListAsync`, `FirstOrDefaultAsync`…) | Le serveur n'est pas bloqué pendant les requêtes |
| Gateway | YARP, routes dans `appsettings.json` | Point d'entrée unique pour le front, CORS géré à un seul endroit |
| Front | Blazor WebAssembly + clients HTTP typés (`AddHttpClient<IService, Service>`) | HttpClientFactory, recommandé par le cours ; design personnalisé (pas le thème Blazor par défaut) |
| Énumérations | Sérialisées en texte (`JsonStringEnumConverter`) | JSON lisible (`"Portable"` plutôt que `0`) dans Swagger et le front |


## Tests unitaires

Outils : **xUnit**, **Moq**, **EF Core InMemory**.

- Les **services** sont testés sur une base en mémoire, recréée vide pour chaque test.
- Les **contrôleurs** sont testés avec un service simulé (Moq), pour vérifier les codes HTTP renvoyés.

```
dotnet test
```

Couverture de code (objectif : 50 % minimum) :

```
dotnet test --collect:"XPlat Code Coverage"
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
