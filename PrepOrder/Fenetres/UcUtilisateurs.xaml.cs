using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace PrepOrder.Fenetres
{
    // Gestion des comptes par le responsable
    public partial class UcUtilisateurs : UserControl
    {
        // Pour retrouver l'id à partir du nom affiché
        private Dictionary<string, int> lesRoles = new Dictionary<string, int>();
        private Dictionary<string, int> lesZones = new Dictionary<string, int>();

        public UcUtilisateurs()
        {
            InitializeComponent();

            // On remplit les listes déroulantes, puis la liste des comptes
            try
            {
                ChargerRoles();
                ChargerZones();
                ChargerEmployes();
                Vider();
            }
            catch (SqlException)
            {
                AfficherErreur("Impossible de joindre la base de données.");
                // Sans rôles ni zones : boutons bloqués
                btnAjouter.IsEnabled = false;
                btnModifier.IsEnabled = false;
            }
        }

        /* ==== Chargement ==== */

        private void ChargerRoles()
        {
            DataTable roles = Bdd.ListeRoles();
            foreach (DataRow ligne in roles.Rows)
            {
                cboRole.Items.Add(ligne["label"].ToString());
                lesRoles.Add(ligne["label"].ToString(), int.Parse(ligne["id"].ToString()));
            }
        }

        private void ChargerZones()
        {
            DataTable zones = Bdd.ListeZones();
            foreach (DataRow ligne in zones.Rows)
            {
                cboZone.Items.Add(ligne["label"].ToString());
                lesZones.Add(ligne["label"].ToString(), int.Parse(ligne["id"].ToString()));
            }
        }

        // On remplit la liste des comptes
        private void ChargerEmployes()
        {
            DataTable resultat = Bdd.ListeEmployes();

            // Colonne en plus pour afficher Oui ou Non au lieu de True ou False
            resultat.Columns.Add("etat");
            foreach (DataRow ligne in resultat.Rows)
            {
                if (ligne["actif"].ToString() == "True")
                {
                    ligne["etat"] = "Oui";
                }
                else
                {
                    ligne["etat"] = "Non";
                }
            }

            lvEmployes.ItemsSource = resultat.DefaultView;
        }

        /* ==== Messages ==== */

        private void AfficherSucces(string texte)
        {
            lblErreur.Text = "";
            lblSucces.Text = texte;
        }

        private void AfficherErreur(string texte)
        {
            lblSucces.Text = "";
            lblErreur.Text = texte;
        }

        private void EffacerMessages()
        {
            lblSucces.Text = "";
            lblErreur.Text = "";
        }

        /* ==== Formulaire ==== */

        // Remplit le formulaire avec le compte choisi
        private void lvEmployes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvEmployes.SelectedItem == null)
            {
                return;
            }

            DataRowView compte = (DataRowView)lvEmployes.SelectedItem;
            txtLogin.Text = compte["login"].ToString();
            txtPrenom.Text = compte["prenom"].ToString();
            txtNom.Text = compte["nom"].ToString();
            // Mot de passe jamais réaffiché (seulement le hash en base)
            txtMotDePasse.Clear();
            // Choisit le rôle dans la liste
            cboRole.SelectedItem = compte["role"].ToString();
            // Zone remplie seulement si le compte en a une
            if (compte["zone"].ToString() != "")
            {
                cboZone.SelectedItem = compte["zone"].ToString();
            }
            else
            {
                cboZone.SelectedIndex = 0;
            }
            if (compte["actif"].ToString() == "True")
            {
                chkActif.IsChecked = true;
            }
            else
            {
                chkActif.IsChecked = false;
            }
            EffacerMessages();
        }

        // La zone sert seulement pour les préparateurs
        private void cboRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Liste vidée : rien à faire
            if (cboRole.SelectedItem == null)
            {
                return;
            }
            if (cboRole.SelectedItem.ToString() == "Préparateur")
            {
                cboZone.IsEnabled = true;
            }
            else
            {
                cboZone.IsEnabled = false;
            }
        }

        // Id de la zone, 0 si pas préparateur
        private int ZoneChoisie()
        {
            if (cboZone.IsEnabled == false || cboZone.SelectedIndex < 0)
            {
                return 0;
            }
            return lesZones[cboZone.SelectedItem.ToString()];
        }

        // Champs remplis ? (mot de passe obligatoire pour un ajout)
        private bool ChampsRemplis(bool motDePasseObligatoire)
        {
            if (txtLogin.Text.Trim() == "" || txtPrenom.Text.Trim() == "" || txtNom.Text.Trim() == "")
            {
                AfficherErreur("Remplis le login, le prénom et le nom.");
                return false;
            }
            if (motDePasseObligatoire && txtMotDePasse.Password == "")
            {
                AfficherErreur("Il faut un mot de passe pour un nouveau compte.");
                return false;
            }
            return true;
        }

        // Remet le formulaire à zéro
        private void Vider()
        {
            txtLogin.Clear();
            txtMotDePasse.Clear();
            txtPrenom.Clear();
            txtNom.Clear();
            chkActif.IsChecked = true;
            // Premier rôle et première zone
            if (cboRole.Items.Count > 0)
            {
                cboRole.SelectedIndex = 0;
            }
            if (cboZone.Items.Count > 0)
            {
                cboZone.SelectedIndex = 0;
            }
            lvEmployes.SelectedItem = null;
        }

        /* ==== Boutons ==== */

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ChampsRemplis(true))
            {
                return;
            }
            // La procédure crée toujours le compte actif
            if (chkActif.IsChecked == false)
            {
                AfficherErreur("Un nouveau compte est forcément actif. Pour le désactiver, ajoute-le puis modifie-le.");
                return;
            }

            try
            {
                Bdd.AjouterEmploye(txtLogin.Text.Trim(), txtMotDePasse.Password, txtPrenom.Text.Trim(),
                    txtNom.Text.Trim(), lesRoles[cboRole.SelectedItem.ToString()], ZoneChoisie());
                ChargerEmployes();
                Vider();
                AfficherSucces("Compte ajouté.");
            }
            // Refus de la procédure (ex : login pris, RAISERROR = erreur 50000) : on affiche son message
            catch (SqlException erreur)
            {
                if (erreur.Number == 50000)
                {
                    AfficherErreur(erreur.Message);
                }
                else
                {
                    AfficherErreur("Impossible de joindre la base de données.");
                }
            }
        }

        // On désactive au lieu de supprimer (historique gardé)
        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (lvEmployes.SelectedItem == null)
            {
                AfficherErreur("Choisis un compte dans la liste.");
                return;
            }
            if (!ChampsRemplis(false))
            {
                return;
            }
            DataRowView compte = (DataRowView)lvEmployes.SelectedItem;
            int employeId = int.Parse(compte["id"].ToString());
            // IsChecked == true : case cochée
            bool actif = chkActif.IsChecked == true;

            // Le responsable ne peut pas se désactiver ni changer son rôle
            if (employeId == Session.utilisateur.getId())
            {
                if (actif == false || cboRole.SelectedItem.ToString() != "Responsable")
                {
                    AfficherErreur("Tu ne peux pas désactiver ton compte ni changer ton rôle.");
                    return;
                }
            }

            try
            {
                Bdd.ModifierEmploye(employeId, txtLogin.Text.Trim(), txtMotDePasse.Password, txtPrenom.Text.Trim(),
                    txtNom.Text.Trim(), lesRoles[cboRole.SelectedItem.ToString()], ZoneChoisie(), actif);
                ChargerEmployes();
                Vider();
                AfficherSucces("Compte modifié.");
            }
            // Refus de la procédure (ex : login pris, RAISERROR = erreur 50000) : on affiche son message
            catch (SqlException erreur)
            {
                if (erreur.Number == 50000)
                {
                    AfficherErreur(erreur.Message);
                }
                else
                {
                    AfficherErreur("Impossible de joindre la base de données.");
                }
            }
        }

        private void btnVider_Click(object sender, RoutedEventArgs e)
        {
            Vider();
            EffacerMessages();
        }
    }
}
