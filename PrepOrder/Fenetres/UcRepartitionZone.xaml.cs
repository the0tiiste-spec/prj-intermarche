using PrepOrder.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Policy;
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
    /// Logique d'interaction pour UcRepartitionZone.xaml
    /// </summary>
    public partial class UcRepartitionZone : UserControl
    {
        public UcRepartitionZone()
        {
            InitializeComponent();

            DataTable listeCommandes = Bdd.ListeCommandes();

            listeCommandes.Columns.Add("libelle", typeof(string), "store_name + ' (' + import_date + ')'");

            CmbCommandes.ItemsSource = listeCommandes.DefaultView;
        }

        private void CmbCommandes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            List<LigneCommande> listeSec = new List<LigneCommande>();
            List<LigneCommande> listeDPH = new List<LigneCommande>();
            List<LigneCommande> listeLiquide = new List<LigneCommande>();

            foreach (LigneCommande ligne in Bdd.LignesCommande(Convert.ToInt32(CmbCommandes.SelectedValue)))
            {
                if(ligne.zone == "Sec")
                {
                    listeSec.Add(ligne);
                }
                else if (ligne.zone == "DPH")
                {
                    listeDPH.Add(ligne);
                }
                else
                {
                    listeLiquide.Add(ligne);
                }
            }

            DgZone1.ItemsSource = listeSec;
            DgZone2.ItemsSource = listeDPH;
            DgZone3.ItemsSource = listeLiquide;
        }
    }
}
