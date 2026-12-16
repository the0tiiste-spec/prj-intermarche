using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PrepOrder.Classes
{
    internal class LigneCommande
    {
        public int id { get; }
        public int quantite { get; }
        public string statut { get; }
        public string commentaire { get; }
        public string produit { get; }
        public string zone { get; }

        public LigneCommande(int unId, int uneQuantite, string unStatut, string unCom, string unProd, string uneZone)
        {
            id = unId;
            quantite = uneQuantite;
            statut = unStatut;
            commentaire = unCom;
            produit = unProd;
            zone = uneZone;
        }
    }
}
