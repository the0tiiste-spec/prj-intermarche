# Prep'Order

Application de gestion et de suivi des préparations de commande pour la base logistique Intermarché d'Heudebouville.

## Équipe

- Théo : chef de projet
- Enki

## Technologies

- C# (Visual Studio, WPF, .NET 10)
- SQL Server (procédures stockées et trigger)
- Paquet NuGet `Microsoft.Data.SqlClient` pour la connexion à la base

## Modules

- **Responsable** : import des commandes (CSV), gestion des utilisateurs ; à venir : tableau de bord, écran des commandes, découpage par zone, assignation des préparateurs, suivi
- **Préparateur** : préparations qui lui sont affectées, détail avec les emplacements, statut des préparations, signalement des ruptures et des problèmes, suivi de ses demandes de palettes (ruptures signalées)
- **Cariste** (à venir) : demandes de palettes, confirmation de mise en place, état des racks

## Installation de la base de données

Dans SSMS, créer la base puis exécuter les scripts du dossier `BDD` dans cet ordre :

1. `CREATE DATABASE prep_order;` (le script de la base commence par `USE prep_order`)
2. `script_prep_order_bdd_v2.sql` : les tables et le jeu d'essai
3. `procedures_v2.sql` : les procédures de l'import CSV (il contient aussi d'anciennes versions de procédures `ps_...` : les scripts 4 à 6 les remplacent, c'est pour ça qu'on les lance après)
4. `procedures_connexion.sql`
5. `procedures_utilisateurs.sql`
6. `procedures_preparateur.sql`
7. `triggers.sql`
8. `test_preparateur.sql` (facultatif, une seule fois sur une base neuve) : donne la commande d'exemple aux préparateurs pour tester leur écran

Les scripts 4 à 7 suppriment puis recréent leurs procédures et leur trigger : on peut les relancer sans erreur.

## Lancer l'application

1. Ouvrir `PrepOrder.slnx` dans Visual Studio
2. Dans `PrepOrder/Classes/Bdd.cs`, mettre le nom du serveur SQL Server affiché dans SSMS (par défaut `localhost`)
3. Lancer avec F5

## Comptes de test

Mot de passe pour tous les comptes : `Azerty123!`

| Login | Rôle | Zone |
|---|---|---|
| `responsable` | Responsable | |
| `prep.sec` | Préparateur | Sec |
| `prep.sec2` | Préparateur | Sec |
| `prep.dph` | Préparateur | DPH |
| `prep.liquide` | Préparateur | Liquide |
| `cariste` | Cariste | |

## Organisation des fichiers

| Dossier | Contenu |
|---|---|
| `BDD/` | Scripts SQL (base et jeu d'essai, procédures, trigger) |
| `docs/` | MCD de la base (`mcd-prep-order.png`), fichier CSV des produits (pour tester l'import), documentation du trigger |
| `PrepOrder/Fenetres/` | Les fenêtres (connexion, principale, saisie du magasin) et les écrans affichés dedans (Uc...) |
| `PrepOrder/Classes/` | Bdd (accès à la base), Employe, Session et les classes de l'import CSV |
| `PrepOrder/Images/` | Logo |

## Règles de nommage

- Tables et colonnes en anglais, en minuscules avec `_`, au singulier
- Clé primaire `id`, clé étrangère `fk_<table>_id` (sauf `fk_preparer_id` et `fk_forklift_id` dans `pallet_request`, qui désignent un employé)
- Procédures stockées : `ps_<action>` (ex : `ps_connexion`), sauf celles de l'import CSV (`cree_commande`, `ajt_ligne_commande`, `liste_produits`)
- Triggers : `tr_<action>` (ex : `tr_rupture_demande_palette`)
- Fichiers C# en français (ex : `FenetreConnexion`, `UcPreparateur`)

## Trigger

- `tr_rupture_demande_palette` : crée une demande de palette pour le cariste quand une ligne passe en « Rupture » (voir `docs/trigger_rupture.md`)

## Branches

- `main` : version rendue
- `dev` : version de travail
- `feature/...` : une branche par fonctionnalité

## Rendu

16/12/2026
