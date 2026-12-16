using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Classes
{
    internal class Commande
    {
        public int id { get; }
        public string nomMagasin { get; }
        public string nomFichier { get; }
        public DateTime dateImport { get; }
        public string statut { get; }


        public Commande(int unId, string unNomMagasin,  string unNomFichier, DateTime uneDateImport, string unStatut)
        {
            id = unId;
            nomMagasin = unNomMagasin;
            nomFichier = unNomFichier;
            dateImport = uneDateImport;
            statut = unStatut;
        }
    }
}
