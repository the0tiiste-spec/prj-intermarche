# Trigger `tr_rupture_demande_palette`

## À quoi il sert

Quand un préparateur arrive à un emplacement de picking vide, il clique sur « Rupture de stock ».
La ligne de commande passe alors en statut `Rupture`.
Le trigger crée tout seul une demande de palette pour le cariste, sans que le C# ait à le faire.

## Fiche

| | |
|---|---|
| Table surveillée | `order_line` |
| Événement | `AFTER UPDATE` (après une modification) |
| Condition | le statut passe à `Rupture` (et n'était pas déjà en `Rupture`), la préparation a un préparateur, et la ligne n'a pas déjà une demande pas encore `Terminée` |
| Action | `INSERT` dans `pallet_request` |
| Fichier | `BDD/triggers.sql` |

## Ce qui est inséré dans `pallet_request`

- `fk_product_id` : le produit en rupture
- `fk_order_line_id` : la ligne de commande concernée
- `fk_preparer_id` : le préparateur assigné à la préparation
- `status` : `En attente` (valeur par défaut)
- `request_date` : la date et l'heure du moment (valeur par défaut)

## Comment il marche

SQL Server donne au trigger deux tables temporaires :

- `inserted` : les lignes **après** la modification
- `deleted` : les lignes **avant** la modification

On compare les deux : si le statut est `Rupture` dans `inserted` et ne l'était pas dans `deleted`, la ligne vient de passer en rupture.
On fait une jointure avec `picking` (la préparation) pour retrouver le préparateur.
Si la préparation n'a pas encore de préparateur, aucune demande n'est créée : le préparateur est obligatoire dans `pallet_request`.
Si la ligne a déjà une demande qui n'est pas `Terminée` (rupture signalée, puis produit préparé, puis de nouveau en rupture), on n'en crée pas une 2e : le `NOT EXISTS` vérifie qu'il n'y en a pas déjà une en cours pour cette ligne.

## Exemple

À lancer dans SSMS après `BDD/test_preparateur.sql` (qui donne la préparation 1 au préparateur `prep.sec`, avec les lignes 1, 2 et 3).

```sql
-- La préparation 1 est commencée, puis la ligne 3 passe en rupture
EXEC ps_changer_statut_preparation 1, N'En cours';
EXEC ps_changer_statut_ligne 3, N'Rupture', '';

-- Une demande de palette a été créée
SELECT * FROM pallet_request;
```

Résultat : une ligne `En attente` pour le produit de la ligne 3, avec `prep.sec` comme préparateur. C'est cette demande que le cariste prendra en charge (`En cours`, puis `Terminée` quand la palette est au picking).
