using PrepOrder.Classes;
using PrepOrder.Classes.PrepOrder.Classes;
using PrepOrder.Fenetres;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace PrepOrder
{
    public partial class FenetrePrincipale : Window
    {
        public FenetrePrincipale()
        {
            InitializeComponent();

            Employe emp = Session.utilisateur;
            lblEmploye.Text = emp.getPrenom() + " " + emp.getNom();
            lblEmpRole.Text = emp.getRole();

            ChargerMenu(emp.getRole());

            Session.listePrd.Clear();

            foreach (DataRow ligne in Bdd.ListeProduits().Rows) // Récupère les produits et les mets dans un dictonnaire global avec le nom en clé et un objet produit en value
            {
                Produit p = new Produit(int.Parse(ligne["id"].ToString()), ligne["code"].ToString(), ligne["name"].ToString().Trim().ToLower(), int.Parse(ligne["picking_quantity"].ToString()), int.Parse(ligne["fk_location_id"].ToString()));
                Session.listePrd.Add(p.Nom, p);
            }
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

            string choix = lstMenu.SelectedItem.ToString(); // A enlever une fois que toutes les pages seront faites
            lblRoute.Text = lblMenu.Text + "  ›  " + choix; // Affichage de la route

            switch (choix) // Un cas pour chauqe fenêtre
            {
                case "Import CSV":
                    grdContenu.Content = new UcImportCSV();
                    break;
                case "Commandes":
                    grdContenu.Content = new UcRepartitionZone();
                    break;
                case "Affectation":
                    grdContenu.Content = new UcAffecterCommande();
                    break;
                case "Utilisateurs":
                    grdContenu.Content = new UcUtilisateurs();
                    break;
                case "Mes préparations":
                    grdContenu.Content = new UcPreparateur();
                    break;
                case "Ruptures signalées":
                    grdContenu.Content = new UcRuptures();
                    break;
                default:
                    grdContenu.Content = new TextBlock { Text = choix };  // écrans pas encore faits
                    break;
            }
        }
    }
}
