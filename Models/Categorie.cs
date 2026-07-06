using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_ASP_Gestion_Stock.Models
{
    public class Categorie
    {
        public int IdCategorie { get; set; }

        [Required]
        public string Nom { get; set; }

        public ICollection<Produit> Produits { get; set; }
    }
}
