using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_ASP_Gestion_Stock.Models
{
    public class Produit
    {
        public int IdProduit { get; set; }

        [Required]
        public string Nom { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal Prix { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La quantité ne peut pas être négative")]
        public int QuantiteStock { get; set; }

        public int IdCategorie { get; set; }

        public Categorie Categorie { get; set; }

        public ICollection<LigneAchat> LigneAchats { get; set; }
        public ICollection<LigneVente> LigneVentes { get; set; }
    }
}
