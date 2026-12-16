using Microsoft.Data.SqlClient;
using PrepOrder.Classes;
using PrepOrder.Classes.PrepOrder.Classes;
using System;
using System.Collections.Generic;
using System.Data;

namespace PrepOrder
{
    // Accès à la base pour toutes les fenêtres
    // Méthodes statiques : Bdd.Connexion(...) sans new
    // Seulement des procédures stockées
    internal static class Bdd
    {
        // Serveur et base, connexion avec le compte Windows
        private static string chaineConnexion =
            "Server=localhost;Database=prep_order;Integrated Security=True;TrustServerCertificate=True;";

        /* ==== Les 2 méthodes de base, utilisées par toutes les autres ==== */

        // Procédure qui renvoie des lignes (SELECT)
        public static DataTable LireTable(string procedure, List<SqlParameter> parametres)
        {
            // Fill ouvre et ferme la connexion tout seul
            SqlConnection connexion = new SqlConnection(chaineConnexion);

            SqlCommand commande = new SqlCommand(procedure, connexion);
            commande.CommandType = CommandType.StoredProcedure;
            foreach (SqlParameter parametre in parametres)
            {
                commande.Parameters.Add(parametre);
            }

            // Remplit le tableau avec le résultat
            DataTable resultat = new DataTable();
            SqlDataAdapter adaptateur = new SqlDataAdapter(commande);
            adaptateur.Fill(resultat);
            return resultat;
        }

        // Procédure qui modifie la base (INSERT, UPDATE)
        public static void Executer(string procedure, List<SqlParameter> parametres)
        {
            SqlConnection connexion = new SqlConnection(chaineConnexion);
            SqlCommand commande = new SqlCommand(procedure, connexion);
            commande.CommandType = CommandType.StoredProcedure;
            foreach (SqlParameter parametre in parametres)
            {
                commande.Parameters.Add(parametre);
            }

            // Erreur : on ferme, puis on renvoie l'erreur à la fenêtre
            try
            {
                connexion.Open();
                commande.ExecuteNonQuery();
                connexion.Close();
            }
            catch (SqlException)
            {
                connexion.Close();
                throw;
            }
        }

        /* ==== Connexion ==== */

        // Renvoie l'employé, ou null si identifiants faux
        public static Employe Connexion(string login, string motDePasse)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@login", SqlDbType.NVarChar, 50) { Value = login });
            parametres.Add(new SqlParameter("@mot_de_passe", SqlDbType.NVarChar, 100) { Value = motDePasse });
            DataTable resultat = LireTable("ps_connexion", parametres);

            if (resultat.Rows.Count == 0)
            {
                return null;
            }

            // Les noms des colonnes sont ceux réellement renvoyés par ps_connexion.
            DataRow ligne = resultat.Rows[0];
            int id = Convert.ToInt32(ligne["id"]);
            string prenom = ligne["first_name"].ToString();
            string nom = ligne["last_name"].ToString();
            string role = ligne["role"].ToString();

            // Pas de zone (responsable, cariste) : 0
            int zoneId = ligne["fk_zone_id"] == DBNull.Value ? 0 : Convert.ToInt32(ligne["fk_zone_id"]);
            return new Employe(id, prenom, nom, role, zoneId);
        }

        /* ==== Gestion des utilisateurs ==== */

        public static DataTable ListeEmployes()
        {
            return LireTable("ps_liste_employes", new List<SqlParameter>());
        }

        public static DataTable ListeRoles()
        {
            return LireTable("ps_liste_roles", new List<SqlParameter>());
        }

        public static DataTable ListeZones()
        {
            return LireTable("ps_liste_zones", new List<SqlParameter>());
        }

        // zoneId = 0 si pas préparateur ; la procédure accepte NULL pour l'absence de zone.
        public static void AjouterEmploye(string login, string motDePasse, string prenom, string nom, int roleId, int zoneId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@login", SqlDbType.NVarChar, 50) { Value = login });
            parametres.Add(new SqlParameter("@mot_de_passe", SqlDbType.NVarChar, 100) { Value = motDePasse });
            parametres.Add(new SqlParameter("@prenom", SqlDbType.NVarChar, 100) { Value = prenom });
            parametres.Add(new SqlParameter("@nom", SqlDbType.NVarChar, 100) { Value = nom });
            parametres.Add(new SqlParameter("@role_id", SqlDbType.Int) { Value = roleId });
            parametres.Add(new SqlParameter("@zone_id", SqlDbType.Int) { Value = zoneId == 0 ? (object)DBNull.Value : zoneId });
            Executer("ps_ajouter_employe", parametres);
        }

        // Mot de passe vide = on garde l'ancien
        public static void ModifierEmploye(int id, string login, string motDePasse, string prenom, string nom, int roleId, int zoneId, bool actif)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@id", SqlDbType.Int) { Value = id });
            parametres.Add(new SqlParameter("@login", SqlDbType.NVarChar, 50) { Value = login });
            parametres.Add(new SqlParameter("@mot_de_passe", SqlDbType.NVarChar, 100) { Value = String.IsNullOrEmpty(motDePasse) ? (object)DBNull.Value : motDePasse });
            parametres.Add(new SqlParameter("@prenom", SqlDbType.NVarChar, 100) { Value = prenom });
            parametres.Add(new SqlParameter("@nom", SqlDbType.NVarChar, 100) { Value = nom });
            parametres.Add(new SqlParameter("@role_id", SqlDbType.Int) { Value = roleId });
            parametres.Add(new SqlParameter("@zone_id", SqlDbType.Int) { Value = zoneId == 0 ? (object)DBNull.Value : zoneId });
            parametres.Add(new SqlParameter("@actif", SqlDbType.Bit) { Value = actif });
            Executer("ps_modifier_employe", parametres);
        }

        /* ==== Produits et commandes ==== */

        // La procédure renvoie id, code, name, picking_quantity et fk_location_id.
        // fk_location_id référence l'emplacement ; l'allée et la zone se résolvent
        // avec v_emplacement (clé métier d'emplacement : emplacement + allée + zone).
        public static DataTable ListeProduits()
        {
            return LireTable("liste_produits", new List<SqlParameter>());
        }

        // Récupère toutes les ligne de commandes (id, store_name, file_name, import_date, status)
        public static DataTable ListeCommandes()
        {
            return LireTable("liste_commandes", new List<SqlParameter>());
        }

        public static List<LigneCommande> LignesCommande(int id)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@idCmd", SqlDbType.Int) { Value = id });

            List<LigneCommande> listLignesCommande = new List<LigneCommande>();

            foreach (DataRow row in LireTable("recup_lignes_commande", parametres).Rows)
            {
                listLignesCommande.Add(new LigneCommande(Convert.ToInt32(row[0]), Convert.ToInt32(row[1]), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString()));
            }

            return listLignesCommande;
        }

        // Crée la commande et les lignes de commandes correspondantes
        public static ResultatCreationCommande CreerCommande(string nomMagasin, string nomFichier, List<LigneCsv> lignes)
        {
            if (lignes == null)
                throw new ArgumentNullException("lignes");

            int idCmd;
            int lignesAjoutees = 0;
            int produitsInconnus = 0;

            using (SqlConnection connexion = new SqlConnection(chaineConnexion))
            {
                connexion.Open();

                using (SqlTransaction transaction = connexion.BeginTransaction())
                {
                    try
                    {
                        DataTable resultat = new DataTable();

                        using (SqlCommand commande = new SqlCommand("cree_commande", connexion))
                        {
                            commande.CommandType = CommandType.StoredProcedure;
                            commande.Transaction = transaction;

                            commande.Parameters.Add(
                                new SqlParameter("@nomMagasin", SqlDbType.VarChar, 100)
                                { Value = nomMagasin ?? String.Empty });

                            commande.Parameters.Add(
                                new SqlParameter("@nomFichier", SqlDbType.VarChar, 100)
                                { Value = nomFichier ?? String.Empty });

                            using (SqlDataAdapter adaptateur = new SqlDataAdapter(commande))
                            {
                                adaptateur.Fill(resultat);
                            }
                        }

                        if (resultat.Rows.Count == 0 ||
                            resultat.Columns.Count == 0 ||
                            resultat.Rows[0][0] == DBNull.Value)
                        {
                            throw new InvalidOperationException(
                                "cree_commande n'a pas renvoyé l'identifiant de la commande.");
                        }

                        idCmd = Convert.ToInt32(resultat.Rows[0][0]);

                        foreach (LigneCsv ligne in lignes)
                        {
                            string nomProduit = ligne.Nom.ToLower();

                            Produit produit;
                            if (!Session.listePrd.TryGetValue(nomProduit, out produit))
                            {
                                produitsInconnus++;
                                continue;
                            }

                            using (SqlCommand commandeLigne = new SqlCommand("ajt_ligne_commande", connexion))
                            {
                                commandeLigne.CommandType = CommandType.StoredProcedure;
                                commandeLigne.Transaction = transaction;

                                commandeLigne.Parameters.Add(
                                    new SqlParameter("@qt", SqlDbType.Int) { Value = ligne.Quantite });
                                commandeLigne.Parameters.Add(
                                    new SqlParameter("@cmdId", SqlDbType.Int) { Value = idCmd });
                                commandeLigne.Parameters.Add(
                                    new SqlParameter("@prodId", SqlDbType.Int) { Value = produit.Id });

                                commandeLigne.ExecuteNonQuery();
                            }

                            lignesAjoutees++;
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        try { transaction.Rollback(); }
                        catch { }
                        throw;
                    }
                }
            }

            return new ResultatCreationCommande(idCmd, lignesAjoutees, produitsInconnus);
        }

        /* ==== Préparateur ==== */

        // Préparations du préparateur, sauf terminées
        public static DataTable PreparationsPreparateur(int employeId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@employe_id", SqlDbType.Int) { Value = employeId });
            return LireTable("ps_preparations_preparateur", parametres);
        }

        // Produits d'une préparation
        public static DataTable LignesPreparation(int preparationId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@preparation_id", SqlDbType.Int) { Value = preparationId });
            return LireTable("ps_lignes_preparation", parametres);
        }

        // Forme à privilégier : ps_palettes_produit attend l'identifiant INT du produit.
        public static DataTable PalettesProduit(int produitId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@produit_id", SqlDbType.Int) { Value = produitId });
            return LireTable("ps_palettes_produit", parametres);
        }

        // Compatibilité avec l'interface existante, qui fournit le code produit.
        // Résout ce code en id puis appelle la procédure avec son paramètre réel @produit_id INT.
        public static DataTable PalettesProduit(string code)
        {
            DataTable produits = ListeProduits();
            foreach (DataRow produit in produits.Rows)
            {
                if (String.Equals(Convert.ToString(produit["code"]), code, StringComparison.OrdinalIgnoreCase))
                {
                    return PalettesProduit(Convert.ToInt32(produit["id"]));
                }
            }

            throw new ArgumentException("Code produit introuvable : " + code, "code");
        }

        // "En cours" ou "Terminée"
        public static void ChangerStatutPreparation(int preparationId, string statut)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@preparation_id", SqlDbType.Int) { Value = preparationId });
            parametres.Add(new SqlParameter("@statut", SqlDbType.NVarChar, 20) { Value = statut });
            Executer("ps_changer_statut_preparation", parametres);
        }

        // "Préparée", "Rupture", "Endommagé" ou "Manquant"
        public static void ChangerStatutLigne(int ligneId, string statut, string commentaire)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@ligne_id", SqlDbType.Int) { Value = ligneId });
            parametres.Add(new SqlParameter("@statut", SqlDbType.NVarChar, 20) { Value = statut });
            parametres.Add(new SqlParameter("@commentaire", SqlDbType.NVarChar, 255) { Value = String.IsNullOrEmpty(commentaire) ? (object)DBNull.Value : commentaire });
            Executer("ps_changer_statut_ligne", parametres);
        }
    }
}

