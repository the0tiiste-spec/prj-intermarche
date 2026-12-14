using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace PrepOrder.Fenetres
{
    // Écran "Ruptures signalées" du préparateur : ses demandes de palettes au cariste
    // Une demande est créée par le trigger quand il clique sur "Rupture de stock"
    public partial class UcRuptures : UserControl
    {
        public UcRuptures()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            ChargerDemandes();
        }

        /* ==== Chargement des listes ==== */

        private void ChargerDemandes()
        {
            DataTable resultat;
            try
            {
                resultat = Bdd.DemandesPreparateur(Session.utilisateur.getId());
            }
            catch (SqlException)
            {
                lblMessage.Text = "Impossible de charger les demandes.";
                // On vide les listes et les cartes : pas d'anciennes données à l'écran
                lvDemandes.ItemsSource = null;
                lvPalettes.ItemsSource = null;
                lblNbAttente.Text = "0";
                lblNbEnCours.Text = "0";
                lblNbTerminees.Text = "0";
                return;
            }

            // La liste affiche les lignes du résultat
            lvDemandes.ItemsSource = resultat.DefaultView;
            CompterDemandes(resultat);

            if (lvDemandes.Items.Count == 0)
            {
                lvPalettes.ItemsSource = null;
            }
            else
            {
                // On choisit la 1re demande (la plus récente)
                lvDemandes.SelectedIndex = 0;
            }
        }

        // Remplit les 3 cartes du haut (mêmes textes que les statuts de pallet_request)
        private void CompterDemandes(DataTable demandes)
        {
            int enAttente = 0;
            int enCours = 0;
            int terminees = 0;
            foreach (DataRow ligne in demandes.Rows)
            {
                string statut = ligne["statut"].ToString();
                if (statut == "En attente")
                {
                    enAttente++;
                }
                else if (statut == "En cours")
                {
                    enCours++;
                }
                else if (statut == "Terminée")
                {
                    terminees++;
                }
            }
            lblNbAttente.Text = enAttente.ToString();
            lblNbEnCours.Text = enCours.ToString();
            lblNbTerminees.Text = terminees.ToString();
        }

        // Palettes en hauteur du produit de la demande choisie
        private void ChargerPalettes()
        {
            lvPalettes.ItemsSource = null;
            if (lvDemandes.SelectedItem == null)
            {
                return;
            }
            DataRowView demande = (DataRowView)lvDemandes.SelectedItem;
            string code = demande["code"].ToString();

            DataTable resultat;
            try
            {
                resultat = Bdd.PalettesProduit(code);
            }
            catch (SqlException)
            {
                lblMessage.Text = "Impossible de charger les palettes.";
                return;
            }

            lvPalettes.ItemsSource = resultat.DefaultView;
        }

        // Clic sur une demande : les palettes de son produit
        private void lvDemandes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ChargerPalettes();
        }

        private void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            lblMessage.Text = "";
            ChargerDemandes();
        }
    }
}
