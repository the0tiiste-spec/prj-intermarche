using System;
using System.Collections.Generic;
using System.Text;

namespace PrepOrder
{
    internal class Employe
    {
        private int id;
        private string prenom;
        private string nom;
        private string role;    // "Responsable", "Préparateur" ou "Cariste"
        private int zoneId;   // 0 si pas de zone

        // Constructeur
        public Employe(int unId, string unPrenom, string unNom, string unRole, int uneZoneId)
        {
            this.id = unId;
            this.prenom = unPrenom;
            this.nom = unNom;
            this.role = unRole;
            this.zoneId = uneZoneId;
        }

        // Pas de setters : il ne change pas
        public int getId() { return this.id; }
        public string getPrenom() { return this.prenom; }
        public string getNom() { return this.nom; }
        public string getRole() { return this.role; }
        public int getZoneId() { return this.zoneId; }
    }
}
