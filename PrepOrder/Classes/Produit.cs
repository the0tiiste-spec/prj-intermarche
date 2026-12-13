using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Classes
{
    namespace PrepOrder.Classes
    {
        internal class Produit
        {
            private int id;
            private string code;
            private string nom;
            private int quantitePicking;
            private int emplacementId;

            public Produit(int id, string code, string nom, int quantitePicking, int emplacementId)
            {
                this.id = id;
                this.code = code;
                this.nom = nom;
                this.quantitePicking = quantitePicking;
                this.emplacementId = emplacementId;
            }

            public int Id { get { return id; } }
            public string Code { get { return code; } }
            public string Nom { get { return nom; } }
            public int QuantitePicking { get { return quantitePicking; } }
            public int EmplacementId { get { return emplacementId; } }
        }
    }
}
