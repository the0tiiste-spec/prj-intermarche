using Microsoft.Win32;
using PrepOrder.Classes;
using PrepOrder.Classes.PrepOrder.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PrepOrder.Fenetres
{
    /// <summary>
    /// Logique d'interaction pour UcImportCSV.xaml
    /// </summary>
    public partial class UcImportCSV : UserControl
    {

        private static List<LigneCsv> csv = new List<LigneCsv>();

        public UcImportCSV()
        {
            InitializeComponent();
        }

        private List<LigneCsv> LireFichier(string chemin, out int nbIgnorees)
        {
            List<LigneCsv> orderList = new List<LigneCsv>();

            nbIgnorees = 0;

            using (StreamReader read = new StreamReader(chemin, Encoding.UTF8))
            {
                string ligne;
                while ((ligne = read.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(ligne))
                    {
                        continue;
                    }

                    string[] champs = ligne.Split(',');
                    if (champs.Length != 4)
                    {
                        nbIgnorees++;
                        continue;
                    }

                    if (int.TryParse(champs[2].Trim(), out int quantite))
                    {
                        orderList.Add(new LigneCsv(champs[0].Trim(), champs[1].Trim(), quantite, champs[3].Trim()));
                    }
                    else
                    {
                        nbIgnorees++;
                    }
                }
            }

            return orderList;
        }

        private List<string> VerifProduits(List<LigneCsv> lignes)
        {
            List<string> listeProdErr = new List<string>();
            foreach(LigneCsv ligne in lignes)
            {
                if (!Globale.listePrd.ContainsKey(ligne.Nom.ToLower())) listeProdErr.Add(ligne.Nom);
            }
            return listeProdErr;
        }

        private void brdDepot_Drop(object sender, DragEventArgs e) { }
        private void brdDepot_Clic(object sender, MouseButtonEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog(); // Ouvre la fenêtre pour séléctionner un fichier
            dlg.Filter = "Fichiers CSV (*.csv)|*.csv"; // Seulement CSV possible

            if (dlg.ShowDialog() == true) // Si un fichier est ajouté
            {
                csv = LireFichier(dlg.FileName, out int nbIgnorees); // Recupère les info du fichier

                dgApercu.Items.Clear(); // Efface le tableau

                foreach(LigneCsv ligne in csv)
                {
                    dgApercu.Items.Add(ligne); // Ajoute une ligne
                }

                // On met les messages à jour
                lblNomFichier.Text = dlg.SafeFileName;
                lblFormat.Text = "✔ Format valide";
                lblInconnus.Text = "⚠ " + VerifProduits(csv).Count + " produits inconnu";
                lblNbLignes.Text = csv.Count + " lignes lues · " + nbIgnorees + " lignes non lues";

                btnImporter.IsEnabled = csv.Count > 0;
            }
        }

        private void btnImporter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<string> inconnus = VerifProduits(csv);

                if (inconnus.Count > 0)
                {
                    string message = "Les produits suivants sont inconnus et ne seront pas importés :\n\n"
                        + string.Join("\n", inconnus)
                        + "\n\nVoulez-vous continuer l'import ?";

                    MessageBoxResult reponse = MessageBox.Show(
                        message,
                        "Produits inconnus",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (reponse != MessageBoxResult.Yes)
                        return;
                }

                FenetreSaisieMagasin saisie = new FenetreSaisieMagasin();
                saisie.Owner = Window.GetWindow(this);   // 'this' est ton UserControl

                if (saisie.ShowDialog() != true)
                    return;                              // l'utilisateur a annulé

                string nomMagasin = saisie.NomMagasin;
                string nomFichier = lblNomFichier.Text;
                List<Classes.LigneCsv> lignesCsv = csv;

                ResultatCreationCommande res = Bdd.CreerCommande(nomMagasin, nomFichier, lignesCsv);

                MessageBox.Show("Commande " + res.CommandeId + " créée. Lignes ajoutées : "
                    + res.LignesAjoutees + " ; produits inconnus ignorés : " + res.ProduitsInconnus + ".");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Échec de l'import : " + ex.Message);
            }
        }
    }
}
