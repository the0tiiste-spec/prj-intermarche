using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace PrepOrder
{
    // Gestion des comptes par le responsable
    // partial : les contrôles sont dans FenetreUtilisateurs.xaml
    public partial class FenetreUtilisateurs : Window
    {
        // Libellé affiché -> id dans la base
        private Dictionary<string, int> lesRoles = new Dictionary<string, int>();
        private Dictionary<string, int> lesZones = new Dictionary<string, int>();

        public FenetreUtilisateurs()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // "\n" = retour à la ligne
            lblEmploye.Text = Session.utilisateur.getPrenom() + " " + Session.utilisateur.getNom() + "\n" + Session.utilisateur.getRole();

            try
            {
                DataTable roles = Bdd.ListeRoles();
                foreach (DataRow ligne in roles.Rows)
                {
                    cboRole.Items.Add(ligne["label"].ToString());
                    lesRoles.Add(ligne["label"].ToString(), int.Parse(ligne["id"].ToString()));
                }

                DataTable zones = Bdd.ListeZones();
                foreach (DataRow ligne in zones.Rows)
                {
                    cboZone.Items.Add(ligne["label"].ToString());
                    lesZones.Add(ligne["label"].ToString(), int.Parse(ligne["id"].ToString()));
                }

                ChargerEmployes();
                Vider();
            }
            catch (SqlException)
            {
                lblMessage.Text = "Impossible de joindre la base de données.";
                // Sans rôles ni zones : boutons bloqués
                btnAjouter.IsEnabled = false;
                btnModifier.IsEnabled = false;
            }
        }

        // La liste affiche les lignes du résultat (colonnes reliées dans le .xaml)
        private void ChargerEmployes()
        {
            DataTable resultat = Bdd.ListeEmployes();
            lvEmployes.ItemsSource = resultat.DefaultView;
        }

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
            chkActif.IsChecked = compte["actif"].ToString() == "True";
            lblMessage.Text = "";
        }

        // La zone sert seulement pour les préparateurs
        private void cboRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Liste vidée : rien à faire
            if (cboRole.SelectedItem == null)
            {
                return;
            }
            // SelectedItem et pas Text : Text n'est pas encore à jour pendant cet événement
            cboZone.IsEnabled = cboRole.SelectedItem.ToString() == "Préparateur";
        }

        // Id de la zone, 0 si pas préparateur
        private int ZoneChoisie()
        {
            if (!cboZone.IsEnabled || cboZone.SelectedIndex < 0)
            {
                return 0;
            }
            return lesZones[cboZone.Text];
        }

        // Champs remplis ? (mot de passe obligatoire pour un ajout)
        private bool ChampsRemplis(bool motDePasseObligatoire)
        {
            if (txtLogin.Text.Trim() == "" || txtPrenom.Text.Trim() == "" || txtNom.Text.Trim() == "")
            {
                lblMessage.Text = "Remplis le login, le prénom et le nom.";
                return false;
            }
            if (motDePasseObligatoire && txtMotDePasse.Password == "")
            {
                lblMessage.Text = "Il faut un mot de passe pour un nouveau compte.";
                return false;
            }
            return true;
        }

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ChampsRemplis(true))
            {
                return;
            }

            try
            {
                Bdd.AjouterEmploye(txtLogin.Text.Trim(), txtMotDePasse.Password, txtPrenom.Text.Trim(),
                    txtNom.Text.Trim(), lesRoles[cboRole.Text], ZoneChoisie());
                ChargerEmployes();
                Vider();
                lblMessage.Text = "Compte ajouté.";
            }
            // Refus de la procédure (ex : login pris) : on affiche son message
            catch (SqlException erreur)
            {
                lblMessage.Text = erreur.Message;
            }
        }

        // On désactive au lieu de supprimer (historique gardé)
        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (lvEmployes.SelectedItem == null)
            {
                lblMessage.Text = "Choisis un compte dans la liste.";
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
            if (employeId == Session.utilisateur.getId() && (!actif || cboRole.Text != "Responsable"))
            {
                lblMessage.Text = "Tu ne peux pas désactiver ton compte ni changer ton rôle.";
                return;
            }

            try
            {
                Bdd.ModifierEmploye(employeId, txtLogin.Text.Trim(), txtMotDePasse.Password, txtPrenom.Text.Trim(),
                    txtNom.Text.Trim(), lesRoles[cboRole.Text], ZoneChoisie(), actif);
                ChargerEmployes();
                Vider();
                lblMessage.Text = "Compte modifié.";
            }
            // Refus de la procédure (ex : login pris) : on affiche son message
            catch (SqlException erreur)
            {
                lblMessage.Text = erreur.Message;
            }
        }

        private void btnVider_Click(object sender, RoutedEventArgs e)
        {
            Vider();
            lblMessage.Text = "";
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
    }
}
