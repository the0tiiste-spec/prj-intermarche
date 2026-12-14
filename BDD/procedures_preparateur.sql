USE prep_order;
GO

/* ==== Procédures stockées du préparateur ==== */
-- Une préparation = une ligne de la table picking
-- Le code A04_E00_12 est fabriqué avec location (position), aisle (allée) et level (étage)

IF OBJECT_ID('ps_preparations_preparateur') IS NOT NULL DROP PROCEDURE ps_preparations_preparateur
GO
-- Préparations du préparateur, sauf terminées
-- COUNT = nombre de produits par préparation
CREATE PROCEDURE ps_preparations_preparateur (@employe_id INT)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT picking.id, picking.fk_customer_order_id AS commande, customer_order.store_name AS magasin,
           zone.label AS zone, picking.status AS statut, COUNT(order_line.id) AS nb_produits
    FROM picking
    INNER JOIN customer_order ON picking.fk_customer_order_id = customer_order.id
    INNER JOIN zone ON picking.fk_zone_id = zone.id
    INNER JOIN order_line ON order_line.fk_picking_id = picking.id
    WHERE picking.fk_employee_id = @employe_id
      AND picking.status <> N'Terminée'
    GROUP BY picking.id, picking.fk_customer_order_id, customer_order.store_name, zone.label, picking.status
    ORDER BY picking.id
END
GO

IF OBJECT_ID('ps_lignes_preparation') IS NOT NULL DROP PROCEDURE ps_lignes_preparation
GO
-- Produits d'une préparation et leur emplacement de picking
-- Code de l'emplacement fabriqué avec les 3 numéros : allée 4, étage 0, emplacement 12 -> A04_E00_12
-- Triés par allée puis emplacement : pas de retour en arrière
CREATE PROCEDURE ps_lignes_preparation (@preparation_id INT)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT order_line.id, product.code, product.name AS produit, order_line.quantity AS quantite,
           'A' + RIGHT('0' + CONVERT(VARCHAR(2), aisle.aisle_number), 2) + '_E' + RIGHT('0' + CONVERT(VARCHAR(2), level.level_number), 2)
           + '_' + RIGHT('0' + CONVERT(VARCHAR(2), location.position), 2) AS emplacement,
           order_line.status AS statut, order_line.comment AS commentaire
    FROM order_line
    INNER JOIN product ON order_line.fk_product_id = product.id
    INNER JOIN location ON product.fk_location_id = location.id
    INNER JOIN aisle ON location.fk_aisle_id = aisle.id
    INNER JOIN level ON location.fk_level_id = level.id
    WHERE order_line.fk_picking_id = @preparation_id
    ORDER BY aisle.aisle_number, location.position
END
GO

IF OBJECT_ID('ps_palettes_produit') IS NOT NULL DROP PROCEDURE ps_palettes_produit
GO
-- Palettes du produit en hauteur, de la plus basse à la plus haute
CREATE PROCEDURE ps_palettes_produit (@code VARCHAR(10))
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 'A' + RIGHT('0' + CONVERT(VARCHAR(2), aisle.aisle_number), 2) + '_E' + RIGHT('0' + CONVERT(VARCHAR(2), level.level_number), 2)
           + '_' + RIGHT('0' + CONVERT(VARCHAR(2), location.position), 2) AS emplacement,
           pallet.quantity AS quantite
    FROM pallet
    INNER JOIN product ON pallet.fk_product_id = product.id
    INNER JOIN location ON pallet.fk_location_id = location.id
    INNER JOIN aisle ON location.fk_aisle_id = aisle.id
    INNER JOIN level ON location.fk_level_id = level.id
    WHERE product.code = @code
    ORDER BY level.level_number
END
GO

IF OBJECT_ID('ps_changer_statut_preparation') IS NOT NULL DROP PROCEDURE ps_changer_statut_preparation
GO
-- Statut d'une préparation ("En cours" ou "Terminée") et sa date
CREATE PROCEDURE ps_changer_statut_preparation (@preparation_id INT, @statut NVARCHAR(20))
AS
BEGIN
    SET NOCOUNT ON;

    -- Seulement "En cours" (bouton Commencer) ou "Terminée" (bouton Terminer)
    IF (@statut <> N'En cours' AND @statut <> N'Terminée')
    BEGIN
        RAISERROR(N'Statut de préparation invalide', 12, 1)
        RETURN
    END

    -- Préparation qui n'existe pas : on refuse
    IF NOT EXISTS (SELECT * FROM picking WHERE id = @preparation_id)
    BEGIN
        RAISERROR(N'Préparation introuvable', 12, 1)
        RETURN
    END

    -- Déjà terminée : on refuse
    IF EXISTS (SELECT * FROM picking WHERE id = @preparation_id AND status = N'Terminée')
    BEGIN
        RAISERROR(N'Cette préparation est déjà terminée', 12, 1)
        RETURN
    END

    -- En problème : on ne la remet pas "En cours", le responsable doit voir le problème
    IF (@statut = N'En cours') AND EXISTS (SELECT * FROM picking WHERE id = @preparation_id AND status = N'Problème')
    BEGIN
        RAISERROR(N'Préparation en problème : vois avec le responsable', 12, 1)
        RETURN
    END

    -- Terminer seulement si tout est préparé
    IF (@statut = N'Terminée') AND EXISTS (SELECT * FROM order_line WHERE fk_picking_id = @preparation_id AND status <> N'Préparée')
    BEGIN
        RAISERROR(N'Impossible de terminer : il reste des produits non préparés', 12, 1)
        RETURN
    END

    UPDATE picking SET status = @statut WHERE id = @preparation_id

    -- Date de début : seulement la première fois
    IF (@statut = N'En cours')
        UPDATE picking SET start_date = GETDATE() WHERE id = @preparation_id AND start_date IS NULL

    IF (@statut = N'Terminée')
        UPDATE picking SET end_date = GETDATE() WHERE id = @preparation_id
END
GO

IF OBJECT_ID('ps_changer_statut_ligne') IS NOT NULL DROP PROCEDURE ps_changer_statut_ligne
GO
-- Statut d'une ligne : "Préparée", "Rupture", "Endommagé" ou "Manquant"
-- La ligne et la préparation changent ensemble : transaction
-- Erreur ou rien modifié : ROLLBACK, RAISERROR, RETURN
CREATE PROCEDURE ps_changer_statut_ligne (@ligne_id INT, @statut NVARCHAR(20), @commentaire NVARCHAR(255))
AS
BEGIN
    SET NOCOUNT ON;

    -- Infos de la ligne
    DECLARE @preparation_id AS INT
    DECLARE @statut_preparation AS NVARCHAR(20)

    -- Pas de commentaire : NULL
    IF (@commentaire = '')
        SET @commentaire = NULL

    BEGIN TRANSACTION

    -- La préparation de la ligne, puis son statut
    SELECT @preparation_id = fk_picking_id FROM order_line WHERE id = @ligne_id
    SELECT @statut_preparation = status FROM picking WHERE id = @preparation_id

    -- Ligne introuvable ou sans préparation : le statut reste NULL, on refuse
    IF (@statut_preparation IS NULL)
    BEGIN
        ROLLBACK TRANSACTION
        RAISERROR(N'Produit ou préparation introuvable', 12, 1)
        RETURN
    END

    -- Préparation terminée : on ne touche plus à ses produits
    IF (@statut_preparation = N'Terminée')
    BEGIN
        ROLLBACK TRANSACTION
        RAISERROR(N'Cette préparation est déjà terminée', 12, 1)
        RETURN
    END

    -- La préparation doit être commencée
    IF (@statut_preparation <> N'En cours' AND @statut_preparation <> N'Problème')
    BEGIN
        ROLLBACK TRANSACTION
        RAISERROR(N'Commence la préparation avant de préparer les produits', 12, 1)
        RETURN
    END

    -- 1) Nouveau statut de la ligne
    UPDATE order_line SET status = @statut, comment = @commentaire WHERE id = @ligne_id
    IF (@@ERROR <> 0) OR (@@ROWCOUNT = 0)
    BEGIN
        ROLLBACK TRANSACTION
        RAISERROR(N'Statut de la ligne invalide ou ligne introuvable', 12, 1)
        RETURN
    END

    -- 2) Endommagé ou manquant : préparation en "Problème"
    IF (@statut = N'Endommagé' OR @statut = N'Manquant')
    BEGIN
        UPDATE picking SET status = N'Problème' WHERE id = @preparation_id
        IF (@@ERROR <> 0) OR (@@ROWCOUNT = 0)
        BEGIN
            ROLLBACK TRANSACTION
            RAISERROR(N'Impossible de passer la préparation en problème', 12, 1)
            RETURN
        END
    END

    -- Tout est bon : on valide
    COMMIT TRANSACTION
END
GO

IF OBJECT_ID('ps_demandes_preparateur') IS NOT NULL DROP PROCEDURE ps_demandes_preparateur
GO
-- Demandes de palettes du préparateur (créées par le trigger quand il signale une rupture)
-- LEFT JOIN : garde aussi une demande sans ligne de commande
-- Date en français : 103 = jj/mm/aaaa, 108 = hh:mm:ss (on garde hh:mm)
CREATE PROCEDURE ps_demandes_preparateur (@employe_id INT)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT pallet_request.id, product.code, product.name AS produit,
           'A' + RIGHT('0' + CONVERT(VARCHAR(2), aisle.aisle_number), 2) + '_E' + RIGHT('0' + CONVERT(VARCHAR(2), level.level_number), 2)
           + '_' + RIGHT('0' + CONVERT(VARCHAR(2), location.position), 2) AS picking,
           order_line.fk_picking_id AS preparation,
           CONVERT(VARCHAR(10), pallet_request.request_date, 103) + ' ' + CONVERT(VARCHAR(5), pallet_request.request_date, 108) AS date_demande,
           pallet_request.status AS statut
    FROM pallet_request
    INNER JOIN product ON pallet_request.fk_product_id = product.id
    INNER JOIN location ON product.fk_location_id = location.id
    INNER JOIN aisle ON location.fk_aisle_id = aisle.id
    INNER JOIN level ON location.fk_level_id = level.id
    LEFT JOIN order_line ON pallet_request.fk_order_line_id = order_line.id
    WHERE pallet_request.fk_preparer_id = @employe_id
    ORDER BY pallet_request.request_date DESC, pallet_request.id DESC
END
GO
