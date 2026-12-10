using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace PrepOrder
{
    internal class Bdd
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
            // Paramètres envoyés à part : pas d'injection SQL
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@login", login));
            parametres.Add(new SqlParameter("@mot_de_passe", motDePasse));
            DataTable resultat = LireTable("ps_connexion", parametres);

            // Aucune ligne = identifiants faux ou compte désactivé
            if (resultat.Rows.Count == 0)
            {
                return null;
            }

            // Ligne du résultat -> objet Employe
            DataRow ligne = resultat.Rows[0];
            int id = int.Parse(ligne["id"].ToString());
            string prenom = ligne["prenom"].ToString();
            string nom = ligne["nom"].ToString();
            string role = ligne["role"].ToString();

            // Pas de zone (responsable, cariste) : 0
            int zoneId = 0;
            if (ligne["fk_zone_id"].ToString() != "")
            {
                zoneId = int.Parse(ligne["fk_zone_id"].ToString());
            }

            Employe employe = new Employe(id, prenom, nom, role, zoneId);
            return employe;
        }

        /* ==== Gestion des utilisateurs ==== */

        // Pas de paramètre : liste vide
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

        // zoneId = 0 si pas préparateur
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

        // Mot de passe vide = on garde l'ancien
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

        /* ==== Préparateur ==== */

        // Préparations du préparateur, sauf terminées
        public static DataTable PreparationsPreparateur(int employeId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@employe_id", employeId));
            return LireTable("ps_preparations_preparateur", parametres);
        }

        // Produits d'une préparation
        public static DataTable LignesPreparation(int preparationId)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@preparation_id", preparationId));
            return LireTable("ps_lignes_preparation", parametres);
        }

        // Palettes du produit en hauteur
        public static DataTable PalettesProduit(string code)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@code", code));
            return LireTable("ps_palettes_produit", parametres);
        }

        // "En cours" ou "Terminée"
        public static void ChangerStatutPreparation(int preparationId, string statut)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@preparation_id", preparationId));
            parametres.Add(new SqlParameter("@statut", statut));
            Executer("ps_changer_statut_preparation", parametres);
        }

        // "Préparée", "Rupture", "Endommagé" ou "Manquant"
        public static void ChangerStatutLigne(int ligneId, string statut, string commentaire)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            parametres.Add(new SqlParameter("@ligne_id", ligneId));
            parametres.Add(new SqlParameter("@statut", statut));
            parametres.Add(new SqlParameter("@commentaire", commentaire));
            Executer("ps_changer_statut_ligne", parametres);
        }
    }
}
