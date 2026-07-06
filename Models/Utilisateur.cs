using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_ASP_Gestion_Stock.Models
{
    [Table("utilisateur")]
    public class Utilisateur
    {
        public int IdUtilisateur { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required]
        public string Prenom { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PWD { get; set; }
    }
}
