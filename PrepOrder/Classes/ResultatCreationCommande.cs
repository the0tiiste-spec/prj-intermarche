using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder.Classes
{
    internal sealed class ResultatCreationCommande
    {
        public int CommandeId { get; private set; }
        public int LignesAjoutees { get; private set; }
        public int ProduitsInconnus { get; private set; }

        public ResultatCreationCommande(int commandeId, int lignesAjoutees, int produitsInconnus)
        {
            CommandeId = commandeId;
            LignesAjoutees = lignesAjoutees;
            ProduitsInconnus = produitsInconnus;
        }
    }
}
