using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_ASP_Gestion_Stock.Models
{
    public class Fournisseur
    {
        public int IdFournisseur { get; set; }

        [Required]
        public string Nom { get; set; }

        public string Adresse { get; set; }

        public string Telephone { get; set; }

        public ICollection<Achat> Achats { get; set; }
    }
}
