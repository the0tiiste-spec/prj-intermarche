using System.Windows;
using Microsoft.Data.SqlClient;

namespace PrepOrder
{
    public partial class FenetreConnexion : Window
    {
        public FenetreConnexion()
        {
            InitializeComponent();
        }

        // Fenêtre affichée : le curseur est directement dans l'identifiant
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtLogin.Focus();
        }

        private void btnConnexion_Click(object sender, RoutedEventArgs e)
        {
            lblErreur.Text = "";
            string login = txtLogin.Text.Trim();
            string motDePasse = txtMotDePasse.Password;

            if (login == "" || motDePasse == "")
            {
                lblErreur.Text = "Remplis l'identifiant et le mot de passe.";
                return;
            }

            try
            {
                // Le mot de passe est haché dans ps_connexion
                Employe employe = Bdd.Connexion(login, motDePasse);
                if (employe == null)
                {
                    // On ne dit pas lequel est faux
                    lblErreur.Text = "Identifiant ou mot de passe incorrect.";
                    txtMotDePasse.Clear();
                    return;
                }

                Session.utilisateur = employe;

                FenetrePrincipale principale = new FenetrePrincipale();
                principale.Show();
                this.Close();
            }
            // Serveur SQL injoignable
            catch (SqlException)
            {
                lblErreur.Text = "Impossible de joindre la base de données.";
            }
        }
    }
}
