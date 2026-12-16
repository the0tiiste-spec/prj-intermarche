USE prep_order;
GO

/* ==== Trigger rupture ==== */

IF OBJECT_ID('tr_rupture_demande_palette') IS NOT NULL DROP TRIGGER tr_rupture_demande_palette
GO
-- Quand une ligne passe en "Rupture", on crée une demande de palette pour le cariste
-- inserted = la ligne après la modification, deleted = la ligne avant
CREATE TRIGGER tr_rupture_demande_palette
ON order_line
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO pallet_request (fk_product_id, fk_order_line_id, fk_preparer_id)
    SELECT inserted.fk_product_id, inserted.id, picking.fk_employee_id
    FROM inserted
    INNER JOIN deleted ON deleted.id = inserted.id
    INNER JOIN picking ON inserted.fk_picking_id = picking.id
    WHERE inserted.status = N'Rupture'
      AND deleted.status <> N'Rupture'
      AND picking.fk_employee_id IS NOT NULL
      -- Pas de 2e demande pour cette ligne tant que la 1re n'est pas terminée
      AND NOT EXISTS (SELECT * FROM pallet_request
                      WHERE pallet_request.fk_order_line_id = inserted.id
                        AND pallet_request.status <> N'Terminée')
END
GO
