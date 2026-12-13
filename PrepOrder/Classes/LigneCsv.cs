using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Classes
{
    internal class LigneCsv
    {
        public string CleProduit { get; }
        public string Nom { get; }
        public int Quantite { get; }
        public string Zone { get; }

        public LigneCsv(string uneCle, string unNom, int uneQt, string uneZone)
        {
            CleProduit = uneCle;
            Nom = unNom;
            Quantite = uneQt;
            Zone = uneZone;
        }
    }
}
