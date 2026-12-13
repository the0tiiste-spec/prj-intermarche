using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PrepOrder.Fenetres
{
    public partial class FenetreSaisieMagasin : Window
    {
        public string NomMagasin { get; private set; }

        public FenetreSaisieMagasin()
        {
            InitializeComponent();
        }

        private void btnValider_Click(object sender, RoutedEventArgs e)
        {
            string saisie = txtMagasin.Text.Trim();

            if (saisie.Length == 0)
            {
                MessageBox.Show("Veuillez saisir un nom de magasin.");
                return;
            }

            NomMagasin = saisie;
            DialogResult = true;   // ferme la fenêtre et renvoie true à ShowDialog()
        }
    }
}