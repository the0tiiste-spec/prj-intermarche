using PrepOrder.Fenetres;
using System.Windows;
using System.Windows.Controls;

namespace PrepOrder
{
    // Fenêtre principale d'Enki (à venir), remplace Form1
    public partial class FenetrePrincipale : Window
    {
        public FenetrePrincipale()
        {
            InitializeComponent();

            Employe emp = Session.utilisateur;
            lblEmploye.Text = emp.getPrenom() + " " + emp.getNom();
            lblEmpRole.Text = emp.getRole();

            ChargerMenu(emp.getRole());
        }

        private void ChargerMenu(string role)
        {
            lstMenu.Items.Clear();

            switch (role)
            {
                case "Responsable":
                    lblMenu.Text = "Espace Responsable".ToUpper();
                    lstMenu.Items.Add("Tableau de bord");
                    lstMenu.Items.Add("Import CSV");
                    lstMenu.Items.Add("Commandes");
                    lstMenu.Items.Add("Affectation");
                    lstMenu.Items.Add("Suivi");
                    lstMenu.Items.Add("Utilisateurs");
                    break;

                case "Cariste":
                    lblMenu.Text = "Espace Cariste".ToUpper();
                    lstMenu.Items.Add("Demandes de palettes");
                    lstMenu.Items.Add("Etat des racks");
                    break;

                case "Préparateur":
                    lblMenu.Text = "Espace Préparateur".ToUpper();
                    lstMenu.Items.Add("Mes préparations");
                    lstMenu.Items.Add("Ruptures signalées");
                    break;

                default:
                    MessageBox.Show("Rôle inconnu : " + role);
                    break;
            }

            lstMenu.SelectedIndex = 0;
        }

        private void lstMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstMenu.SelectedItem == null) return;

            string choix = lstMenu.SelectedItem.ToString();
            lblRoute.Text = lblMenu.Text + "  ›  " + choix;

            switch (choix)
            {
                case "Import CSV":
                    grdContenu.Content = new UcImportCSV();
                    break;
                default:
                    grdContenu.Content = new TextBlock { Text = choix };  // écrans pas encore faits
                    break;
            }
        }
    }
}
