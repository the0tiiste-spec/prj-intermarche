using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace PrepOrder.Fenetres
{
    // Écran du préparateur
    // Ses préparations
    public partial class UcPreparateur : UserControl
    {
        public UcPreparateur()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            lblBonjour.Text = "Bonjour " + Session.utilisateur.getPrenom() + " " + Session.utilisateur.getNom();

            ChargerPreparations();
        }

        /* ==== Chargement des listes ==== */

        private void ChargerPreparations()
        {
            DataTable resultat;
            try
            {
                resultat = Bdd.PreparationsPreparateur(Session.utilisateur.getId());
            }
            catch (SqlException)
            {
                lblMessage.Text = "Impossible de charger les préparations.";
                // On vide les listes et les cartes : pas d'anciennes données à l'écran
                lvPreparations.ItemsSource = null;
                lblNbAFaire.Text = "0";
                lblNbEnCours.Text = "0";
                lblNbProbleme.Text = "0";
                lblNbTotal.Text = "0";
                return;
            }

            // La liste affiche les lignes du résultat
            lvPreparations.ItemsSource = resultat.DefaultView;
            CompterPreparations(resultat);
        }

        // Remplit les 4 cartes du haut
        private void CompterPreparations(DataTable preparations)
        {
            int aFaire = 0;
            int enCours = 0;
            int probleme = 0;
            foreach (DataRow ligne in preparations.Rows)
            {
                string statut = ligne["statut"].ToString();
                if (statut == "Assignée")
                {
                    aFaire++;
                }
                else if (statut == "En cours")
                {
                    enCours++;
                }
                else if (statut == "Problème")
                {
                    probleme++;
                }
            }
            lblNbAFaire.Text = aFaire.ToString();
            lblNbEnCours.Text = enCours.ToString();
            lblNbProbleme.Text = probleme.ToString();
            lblNbTotal.Text = preparations.Rows.Count.ToString();
        }

        private void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            lblMessage.Text = "";
            ChargerPreparations();
        }
    }
}
