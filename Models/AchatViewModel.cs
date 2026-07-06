using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_ASP_Gestion_Stock.Models
{
    public class AchatViewModel
    {
        public int IdAchat { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date d'achat")]
        public DateTime DateAchat { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le fournisseur est requis")]
        [Display(Name = "Fournisseur")]
        public int IdFournisseur { get; set; }

        public List<LigneAchatItem> Lignes { get; set; } = new List<LigneAchatItem>();
    }

    public class LigneAchatItem
    {
        [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un produit")]
        public int IdProduit { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être supérieure à 0")]
        public int Quantite { get; set; } = 1;

        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal PrixAchat { get; set; }
    }
}
