using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace PrepOrder.Fenetres
{
    // Écran du préparateur
    public partial class UcPreparateur : UserControl
    {
        public UcPreparateur()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            lblBonjour.Text = "Bonjour " + Session.utilisateur.getPrenom() + " " + Session.utilisateur.getNom();

            // Mêmes textes que les statuts de order_line
            cboProbleme.Items.Add("Endommagé");
            cboProbleme.Items.Add("Manquant");
            cboProbleme.SelectedIndex = 0;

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
                lvLignes.ItemsSource = null;
                lvPalettes.ItemsSource = null;
                lblNbAFaire.Text = "0";
                lblNbEnCours.Text = "0";
                lblNbProbleme.Text = "0";
                lblNbTotal.Text = "0";
                return;
            }

            // La liste affiche les lignes du résultat
            lvPreparations.ItemsSource = resultat.DefaultView;
            CompterPreparations(resultat);

            if (lvPreparations.Items.Count == 0)
            {
                lvLignes.ItemsSource = null;
                lvPalettes.ItemsSource = null;
            }
            else
            {
                // On choisit la 1re préparation
                lvPreparations.SelectedIndex = 0;
            }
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

        private void ChargerLignes()
        {
            // Rien de choisi : on vide les produits
            if (lvPreparations.SelectedItem == null)
            {
                lvLignes.ItemsSource = null;
                lvPalettes.ItemsSource = null;
                return;
            }
            // La ligne choisie est une ligne du résultat
            DataRowView preparation = (DataRowView)lvPreparations.SelectedItem;
            int preparationId = int.Parse(preparation["id"].ToString());

            DataTable resultat;
            try
            {
                resultat = Bdd.LignesPreparation(preparationId);
            }
            catch (SqlException)
            {
                lblMessage.Text = "Impossible de charger les produits.";
                lvLignes.ItemsSource = null;
                lvPalettes.ItemsSource = null;
                return;
            }

            lvLignes.ItemsSource = resultat.DefaultView;
            if (lvLignes.Items.Count > 0)
            {
                lvLignes.SelectedIndex = 0;
            }
        }

        private void ChargerPalettes()
        {
            lvPalettes.ItemsSource = null;
            if (lvLignes.SelectedItem == null)
            {
                return;
            }
            DataRowView produit = (DataRowView)lvLignes.SelectedItem;
            string code = produit["code"].ToString();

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

        // Clic sur une préparation : ses produits
        private void lvPreparations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ChargerLignes();
        }

        // Clic sur un produit : ses palettes
        private void lvLignes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ChargerPalettes();
        }

        private void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            lblMessage.Text = "";
            // Rien de choisi : on recharge simplement
            if (lvPreparations.SelectedItem == null)
            {
                ChargerPreparations();
                return;
            }
            // Sinon on recharge et on rechoisit la même préparation
            DataRowView preparation = (DataRowView)lvPreparations.SelectedItem;
            int preparationId = int.Parse(preparation["id"].ToString());
            ChargerPreparations();
            ChoisirPreparation(preparationId);
        }

        /* ==== Statut de la préparation ==== */

        private void btnCommencer_Click(object sender, RoutedEventArgs e)
        {
            ChangerStatutPreparation("En cours");
        }

        private void btnTerminer_Click(object sender, RoutedEventArgs e)
        {
            ChangerStatutPreparation("Terminée");
        }

        // Pour Commencer et Terminer
        private void ChangerStatutPreparation(string statut)
        {
            if (lvPreparations.SelectedItem == null)
            {
                lblMessage.Text = "Choisis une préparation.";
                return;
            }
            DataRowView preparation = (DataRowView)lvPreparations.SelectedItem;
            int preparationId = int.Parse(preparation["id"].ToString());

            try
            {
                Bdd.ChangerStatutPreparation(preparationId, statut);
                lblMessage.Text = "Préparation n°" + preparationId + " : " + statut + ".";
                ChargerPreparations();
                // On rechoisit la même préparation
                ChoisirPreparation(preparationId);
            }
            // Refus de la procédure (RAISERROR = erreur 50000) : on affiche son message
            catch (SqlException erreur)
            {
                if (erreur.Number == 50000)
                {
                    lblMessage.Text = erreur.Message;
                }
                else
                {
                    lblMessage.Text = "Impossible de joindre la base de données.";
                }
            }
        }

        // Sélectionne la préparation qui a ce numéro
        private void ChoisirPreparation(int preparationId)
        {
            foreach (DataRowView ligne in lvPreparations.Items)
            {
                if (ligne["id"].ToString() == preparationId.ToString())
                {
                    lvPreparations.SelectedItem = ligne;
                }
            }
        }

        // Pareil pour un produit
        private void ChoisirLigne(int ligneId)
        {
            foreach (DataRowView ligne in lvLignes.Items)
            {
                if (ligne["id"].ToString() == ligneId.ToString())
                {
                    lvLignes.SelectedItem = ligne;
                }
            }
        }

        /* ==== Statut d'une ligne (un produit) ==== */

        private void btnPreparee_Click(object sender, RoutedEventArgs e)
        {
            if (lvLignes.SelectedItem == null)
            {
                lblMessage.Text = "Choisis un produit.";
                return;
            }

            DataRowView produit = (DataRowView)lvLignes.SelectedItem;
            if (produit["statut"].ToString() == "Préparée")
            {
                lblMessage.Text = "Ce produit est déjà préparé.";
                return;
            }

            ChangerStatutLigne("Préparée", "", "Produit passé en « Préparée ».");
        }

        private void btnRupture_Click(object sender, RoutedEventArgs e)
        {
            // Déjà en rupture : on ne le refait pas
            if (lvLignes.SelectedItem != null)
            {
                DataRowView produit = (DataRowView)lvLignes.SelectedItem;
                if (produit["statut"].ToString() == "Rupture")
                {
                    lblMessage.Text = "Rupture déjà signalée pour ce produit.";
                    return;
                }
            }
            ChangerStatutLigne("Rupture", "", "Rupture signalée : les palettes du produit sont en bas de l'écran.");
        }

        private void btnSignaler_Click(object sender, RoutedEventArgs e)
        {
            // La préparation passe en "Problème"
            string commentaire = txtCommentaire.Text.Trim();
            ChangerStatutLigne(cboProbleme.Text, commentaire, "Problème signalé au responsable.");
        }

        // Pour les boutons d'action sur un produit
        private void ChangerStatutLigne(string statut, string commentaire, string messageReussite)
        {
            if (lvLignes.SelectedItem == null)
            {
                lblMessage.Text = "Choisis un produit.";
                return;
            }
            DataRowView preparation = (DataRowView)lvPreparations.SelectedItem;
            DataRowView produit = (DataRowView)lvLignes.SelectedItem;
            int preparationId = int.Parse(preparation["id"].ToString());
            int ligneId = int.Parse(produit["id"].ToString());

            try
            {
                Bdd.ChangerStatutLigne(ligneId, statut, commentaire);
                lblMessage.Text = messageReussite;
                // On vide le commentaire envoyé
                if (commentaire != "")
                {
                    txtCommentaire.Clear();
                }

                // On recharge et on rechoisit la même ligne
                ChargerPreparations();
                ChoisirPreparation(preparationId);
                ChoisirLigne(ligneId);
            }
            // Refus de la procédure (RAISERROR = erreur 50000) : on affiche son message
            catch (SqlException erreur)
            {
                if (erreur.Number == 50000)
                {
                    lblMessage.Text = erreur.Message;
                }
                else
                {
                    lblMessage.Text = "Impossible de joindre la base de données.";
                }
            }
        }
    }
}
