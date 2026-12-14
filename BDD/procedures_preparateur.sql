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
