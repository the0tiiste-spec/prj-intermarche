USE prep_order;
GO

/* ==== Données pour tester le module préparateur ==== */

-- En attendant l'écran de découpage : on découpe la commande 1 à la main
-- La commande 1 a 8 lignes (voir BDD/script_prep_order_bdd_v2.sql) :
--   lignes 1, 2, 3 = zone Sec (1), lignes 4, 5, 6 = zone DPH (2), lignes 7, 8 = zone Liquide (3)
-- Une préparation par zone, donnée au préparateur de la zone :
--   employé 2 = prep.sec, employé 4 = prep.dph, employé 5 = prep.liquide
-- À lancer une fois, sur une base neuve
INSERT INTO picking (fk_customer_order_id, fk_zone_id, fk_employee_id, status) VALUES (1, 1, 2, N'Assignée');
INSERT INTO picking (fk_customer_order_id, fk_zone_id, fk_employee_id, status) VALUES (1, 2, 4, N'Assignée');
INSERT INTO picking (fk_customer_order_id, fk_zone_id, fk_employee_id, status) VALUES (1, 3, 5, N'Assignée');

-- Chaque ligne va dans la préparation de sa zone
UPDATE order_line SET fk_picking_id = 1 WHERE id IN (1, 2, 3);
UPDATE order_line SET fk_picking_id = 2 WHERE id IN (4, 5, 6);
UPDATE order_line SET fk_picking_id = 3 WHERE id IN (7, 8);

UPDATE customer_order SET status = N'Découpée' WHERE id = 1;
GO

-- Vérification
SELECT picking.id, zone.label AS zone, employee.login AS preparateur, picking.status
FROM picking
INNER JOIN zone ON picking.fk_zone_id = zone.id
INNER JOIN employee ON picking.fk_employee_id = employee.id;
GO
