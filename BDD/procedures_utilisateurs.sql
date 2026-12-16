USE prep_order;
GO

/* ==== Procédures de la gestion des utilisateurs (responsable) ==== */

IF OBJECT_ID('ps_liste_employes') IS NOT NULL DROP PROCEDURE ps_liste_employes
GO
-- Tous les comptes
-- LEFT JOIN : garde aussi les employés sans zone
CREATE PROCEDURE ps_liste_employes
AS
BEGIN
    SET NOCOUNT ON;

    SELECT employee.id, employee.login, employee.first_name AS prenom, employee.last_name AS nom,
           role.label AS role, zone.label AS zone,
           employee.is_active AS actif
    FROM employee
    INNER JOIN role ON employee.fk_role_id = role.id
    LEFT JOIN zone ON employee.fk_zone_id = zone.id
    ORDER BY role.label, employee.last_name
END
GO

IF OBJECT_ID('ps_liste_roles') IS NOT NULL DROP PROCEDURE ps_liste_roles
GO
-- Pour remplir la liste déroulante Rôle
CREATE PROCEDURE ps_liste_roles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, label FROM role ORDER BY label
END
GO

IF OBJECT_ID('ps_liste_zones') IS NOT NULL DROP PROCEDURE ps_liste_zones
GO
-- Pour remplir la liste déroulante Zone
CREATE PROCEDURE ps_liste_zones
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, label FROM zone ORDER BY label
END
GO

IF OBJECT_ID('ps_ajouter_employe') IS NOT NULL DROP PROCEDURE ps_ajouter_employe
GO
-- Ajoute un compte (mot de passe haché)
-- @zone_id = 0 : pas de zone (NULL)
CREATE PROCEDURE ps_ajouter_employe (@login NVARCHAR(50), @mot_de_passe NVARCHAR(100),
    @prenom NVARCHAR(100), @nom NVARCHAR(100), @role_id INT, @zone_id INT)
AS
BEGIN
    SET NOCOUNT ON;

    -- Login déjà pris : on refuse
    IF EXISTS (SELECT * FROM employee WHERE login = @login)
    BEGIN
        RAISERROR(N'Ce login existe déjà', 12, 1)
        RETURN
    END

    IF (@zone_id = 0)
        SET @zone_id = NULL

    INSERT INTO employee (login, password_hash, first_name, last_name, fk_role_id, fk_zone_id)
    VALUES (@login, CONVERT(CHAR(64), HASHBYTES('SHA2_256', CONVERT(VARCHAR(100), @mot_de_passe)), 2),
            @prenom, @nom, @role_id, @zone_id)
END
GO

IF OBJECT_ID('ps_modifier_employe') IS NOT NULL DROP PROCEDURE ps_modifier_employe
GO
-- Modifie un compte (mot de passe vide = on garde l'ancien)
-- @actif : 1 = actif, 0 = désactivé
CREATE PROCEDURE ps_modifier_employe (@id INT, @login NVARCHAR(50), @mot_de_passe NVARCHAR(100),
    @prenom NVARCHAR(100), @nom NVARCHAR(100), @role_id INT, @zone_id INT, @actif BIT)
AS
BEGIN
    SET NOCOUNT ON;

    -- Login pris par un autre compte : on refuse
    IF EXISTS (SELECT * FROM employee WHERE login = @login AND id <> @id)
    BEGIN
        RAISERROR(N'Ce login existe déjà', 12, 1)
        RETURN
    END

    IF (@zone_id = 0)
        SET @zone_id = NULL

    UPDATE employee
    SET login = @login,
        first_name = @prenom,
        last_name = @nom,
        fk_role_id = @role_id,
        fk_zone_id = @zone_id,
        is_active = @actif
    WHERE id = @id

    -- UPDATE raté : on s'arrête
    IF (@@ERROR <> 0)
        RETURN

    -- Nouveau mot de passe seulement s'il est rempli
    IF (@mot_de_passe <> '')
        UPDATE employee
        SET password_hash = CONVERT(CHAR(64), HASHBYTES('SHA2_256', CONVERT(VARCHAR(100), @mot_de_passe)), 2)
        WHERE id = @id
END
GO
