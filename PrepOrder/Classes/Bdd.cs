using Microsoft.Data.SqlClient;
using PrepOrder.Classes;
using PrepOrder.Classes.PrepOrder.Classes;
using System;
using System.Collections.Generic;
using System.Data;

namespace PrepOrder
{
    internal static class Bdd
    {
        private static string chaineConnexion = "Server=localhost;Database=prep_order;Integrated Security=True;TrustServerCertificate=True;";

        // Lance une procédure qui renvoie des lignes
        public static DataTable LireTable(string procedure, List<SqlParameter> parametres)
        {
            SqlConnection connexion = new SqlConnection(chaineConnexion);

            // On dit quelle procédure on appelle
            SqlCommand commande = new SqlCommand(procedure, connexion);
            commande.CommandType = CommandType.StoredProcedure;

            // On ajoute les paramètres un par un
            foreach (SqlParameter parametre in parametres)
            {
                commande.Parameters.Add(parametre);
            }

            // On remplit le tableau avec le résultat
            DataTable resultat = new DataTable();
            SqlDataAdapter adaptateur = new SqlDataAdapter(commande);
            adaptateur.Fill(resultat);

            return resultat;
        }

        // Lance une procédure qui modifie la base
        public static void Executer(string procedure, List<SqlParameter> parametres)
        {
            SqlConnection connexion = new SqlConnection(chaineConnexion);

            SqlCommand commande = new SqlCommand(procedure, connexion);
            commande.CommandType = CommandType.StoredProcedure;

            foreach (SqlParameter parametre in parametres)
            {
                commande.Parameters.Add(parametre);
            }

            try
            {
                connexion.Open();
                commande.ExecuteNonQuery();
                connexion.Close();
            }
            catch
            {
                connexion.Close();
                throw;
            }
        }

        // Connexion

        // Renvoie l'employé si les identifiants sont bons
        public static Employe Connexion(string login, string motDePasse)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@login", login));
            parametres.Add(new SqlParameter("@mot_de_passe", motDePasse));

            DataTable resultat = LireTable("ps_connexion", parametres);

            // Si on ne trouve aucun employé
            if (resultat.Rows.Count == 0)
            {
                return null;
            }

            DataRow ligne = resultat.Rows[0];

            int id = int.Parse(ligne["id"].ToString());
            string prenom = ligne["first_name"].ToString();
            string nom = ligne["last_name"].ToString();
            string role = ligne["role"].ToString();

            // Le responsable et le cariste n'ont pas de zone
            int zoneId = 0;

            if (ligne["fk_zone_id"].ToString() != "")
            {
                zoneId = int.Parse(ligne["fk_zone_id"].ToString());
            }

            return new Employe(id, prenom, nom, role, zoneId);
        }

        // Gestion des employés

        public static DataTable ListeEmployes()
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            return LireTable("ps_liste_employes", parametres);
        }

        public static DataTable ListeRoles()
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            return LireTable("ps_liste_roles", parametres);
        }

        public static DataTable ListeZones()
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            return LireTable("ps_liste_zones", parametres);
        }

        // On ajoute un nouvel employé
        // zoneId vaut 0 si ce n'est pas un préparateur
        public static void AjouterEmploye(string login, string motDePasse, string prenom, string nom, int roleId, int zoneId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@login", login));
            parametres.Add(new SqlParameter("@mot_de_passe", motDePasse));
            parametres.Add(new SqlParameter("@prenom", prenom));
            parametres.Add(new SqlParameter("@nom", nom));
            parametres.Add(new SqlParameter("@role_id", roleId));
            parametres.Add(new SqlParameter("@zone_id", zoneId));

            Executer("ps_ajouter_employe", parametres);
        }

        // Si le mot de passe est vide on garde l'ancien
        public static void ModifierEmploye(int id, string login, string motDePasse, string prenom, string nom, int roleId, int zoneId, bool actif)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@id", id));
            parametres.Add(new SqlParameter("@login", login));
            parametres.Add(new SqlParameter("@mot_de_passe", motDePasse));
            parametres.Add(new SqlParameter("@prenom", prenom));
            parametres.Add(new SqlParameter("@nom", nom));
            parametres.Add(new SqlParameter("@role_id", roleId));
            parametres.Add(new SqlParameter("@zone_id", zoneId));
            parametres.Add(new SqlParameter("@actif", actif));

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

        // Préparateur

        // On récupère les préparations qui ne sont pas terminées
        public static DataTable PreparationsPreparateur(int employeId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@employe_id", employeId));

            return LireTable("ps_preparations_preparateur", parametres);
        }

        // On récupère les produits de la préparation
        public static DataTable LignesPreparation(int preparationId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@preparation_id", preparationId));

            return LireTable("ps_lignes_preparation", parametres);
        }

        // On récupère les palettes du produit rangées en hauteur
        public static DataTable PalettesProduit(string code)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@code", code));

            return LireTable("ps_palettes_produit", parametres);
        }

        // On change le statut de la préparation
        public static void ChangerStatutPreparation(int preparationId, string statut)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@preparation_id", preparationId));
            parametres.Add(new SqlParameter("@statut", statut));

            Executer("ps_changer_statut_preparation", parametres);
        }

        // On change le statut d'un produit de la préparation
        public static void ChangerStatutLigne(int ligneId, string statut, string commentaire)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@ligne_id", ligneId));
            parametres.Add(new SqlParameter("@statut", statut));
            parametres.Add(new SqlParameter("@commentaire", commentaire));

            Executer("ps_changer_statut_ligne", parametres);
        }

        // On récupère les demandes de palettes du préparateur
        public static DataTable DemandesPreparateur(int employeId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@employe_id", employeId));

            return LireTable("ps_demandes_preparateur", parametres);
        }
    }
}

<<<<<<< HEAD
=======
        
>>>>>>> feature/classe-bdd
