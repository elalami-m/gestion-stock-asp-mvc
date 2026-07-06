using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_ASP_Gestion_Stock.Models
{
    public class VenteViewModel
    {
        public int IdVente { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de vente")]
        public DateTime DateVente { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le client est requis")]
        [Display(Name = "Client")]
        public int IdClient { get; set; }

        public List<LigneVenteItem> Lignes { get; set; } = new List<LigneVenteItem>();
    }

    public class LigneVenteItem
    {
        [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un produit")]
        public int IdProduit { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être supérieure à 0")]
        public int Quantite { get; set; } = 1;

        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal PrixVente { get; set; }
    }
}
