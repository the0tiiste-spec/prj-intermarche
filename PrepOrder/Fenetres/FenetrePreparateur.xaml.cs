using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace PrepOrder
{
    // Écran du préparateur
    // Préparation -> ses produits -> palettes du produit
    // partial : les contrôles sont dans FenetrePreparateur.xaml
    public partial class FenetrePreparateur : Window
    {
        public FenetrePreparateur()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lblBonjour.Text = "Bonjour " + Session.utilisateur.getPrenom() + " " + Session.utilisateur.getNom();
            // "\n" = retour à la ligne
            lblEmploye.Text = Session.utilisateur.getPrenom() + " " + Session.utilisateur.getNom() + "\n" + Session.utilisateur.getRole();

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
                return;
            }

            // La liste affiche les lignes du résultat (colonnes reliées dans le .xaml)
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
            // La ligne choisie est une ligne du résultat (DataRowView)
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
            ChargerPreparations();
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
            // Refus de la procédure : on affiche son message
            catch (SqlException erreur)
            {
                lblMessage.Text = erreur.Message;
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

            // Assez au picking ? (la procédure revérifie)
            int quantite = int.Parse(produit["quantite"].ToString());
            int dispo = int.Parse(produit["dispo_picking"].ToString());
            if (dispo < quantite)
            {
                lblMessage.Text = "Pas assez de produits au picking, signale une rupture.";
                return;
            }

            ChangerStatutLigne("Préparée", "", "Produit passé en « Préparée ».");
        }

        private void btnRupture_Click(object sender, RoutedEventArgs e)
        {
            // La demande de palette est créée par le trigger
            // Déjà en rupture : le trigger ne crée rien
            if (lvLignes.SelectedItem != null)
            {
                DataRowView produit = (DataRowView)lvLignes.SelectedItem;
                if (produit["statut"].ToString() == "Rupture")
                {
                    lblMessage.Text = "Rupture déjà signalée pour ce produit.";
                    return;
                }
            }
            ChangerStatutLigne("Rupture", "", "Rupture signalée au cariste.");
        }

        private void btnSignaler_Click(object sender, RoutedEventArgs e)
        {
            // Commentaire facultatif
            // La préparation passe en "Problème"
            string commentaire = txtCommentaire.Text.Trim();
            ChangerStatutLigne(cboProbleme.Text, commentaire, "Problème signalé au responsable.");
        }

        // Pour les 3 boutons d'action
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
            // Refus de la procédure : on affiche son message
            catch (SqlException erreur)
            {
                lblMessage.Text = erreur.Message;
            }
        }
    }
}
