USE prep_order;
GO

/* ==== Procédures stockées du préparateur ==== */
-- Une préparation = une ligne de la table picking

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
