using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_ASP_Gestion_Stock.Models
{
    public class Client
    {
        public int IdClient { get; set; }

        [Required]
        public string Nom { get; set; }

        public string Adresse { get; set; }

        public string Telephone { get; set; }

        public ICollection<Vente> Ventes { get; set; }
    }
}
