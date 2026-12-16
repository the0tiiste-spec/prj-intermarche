using PrepOrder.Classes;
using PrepOrder.Classes.PrepOrder.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder
{
    internal class Session
    {
        public static Employe utilisateur;
        public static Dictionary<string, Produit> listePrd = new Dictionary<string, Produit>();
    }
}
