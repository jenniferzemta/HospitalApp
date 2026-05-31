using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models
{
    public class Patient
    {
        public int Id { get; set; }

        // --- Informations personnelles ---
        [Required, StringLength(50)]
        [Display(Name = "Nom")]
        public string Nom { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; }

        [Required]
        [Display(Name = "Date de naissance")]
        [DataType(DataType.Date)]
        public DateTime DateNaissance { get; set; }

        [Required]
        [Display(Name = "Sexe")]
        public string Sexe { get; set; } // "Masculin" ou "Féminin"

        [StringLength(20)]
        [Display(Name = "N° CNI / Passeport")]
        public string NumeroIdentite { get; set; }

        // --- Contact ---
        [Required, Phone]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(200)]
        [Display(Name = "Adresse")]
        public string Adresse { get; set; }

        [StringLength(50)]
        [Display(Name = "Ville")]
        public string Ville { get; set; }

        // --- Informations médicales ---
        [Display(Name = "Groupe sanguin")]
        public string GroupeSanguin { get; set; } // A+, A-, B+, B-, AB+, AB-, O+, O-

        [Display(Name = "Allergies connues")]
        public string Allergies { get; set; }

        [Display(Name = "Antécédents médicaux")]
        public string Antecedents { get; set; }

        [Display(Name = "Médecin traitant")]
        public string MedecinTraitant { get; set; }

        // --- Contact d'urgence ---
        [Display(Name = "Nom du contact d'urgence")]
        public string ContactUrgenceNom { get; set; }

        [Phone]
        [Display(Name = "Téléphone d'urgence")]
        public string ContactUrgenceTel { get; set; }

        [Display(Name = "Lien de parenté")]
        public string ContactUrgenceLien { get; set; }

        // --- Méta ---
        [Display(Name = "Date d'enregistrement")]
        public DateTime DateEnregistrement { get; set; } = DateTime.Now;

        [Display(Name = "Statut")]
        public string Statut { get; set; } = "Actif"; // Actif, Inactif
    }
}