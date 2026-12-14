USE prep_order;
GO

/* ==== Procédure de connexion ==== */

IF OBJECT_ID('ps_connexion') IS NOT NULL DROP PROCEDURE ps_connexion
GO
-- Renvoie l'employé si le login et le mot de passe sont bons
-- On hache le mot de passe tapé et on compare
-- Compte désactivé : pas de connexion
CREATE PROCEDURE ps_connexion (@login NVARCHAR(50), @mot_de_passe NVARCHAR(100))
AS
BEGIN
    SET NOCOUNT ON;

    SELECT employee.id, employee.first_name, employee.last_name, role.label AS role, employee.fk_zone_id
    FROM employee
    INNER JOIN role ON employee.fk_role_id = role.id
    WHERE employee.login = @login
      AND employee.password_hash = CONVERT(CHAR(64), HASHBYTES('SHA2_256', CONVERT(VARCHAR(100), @mot_de_passe)), 2)
      AND employee.is_active = 1
END
GO
