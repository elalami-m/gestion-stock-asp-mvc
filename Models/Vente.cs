using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_ASP_Gestion_Stock.Models
{
    public class Vente
    {
        public int IdVente { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateVente { get; set; }

        public int IdClient { get; set; }

        public Client Client { get; set; }

        public ICollection<LigneVente> LigneVentes { get; set; }
    }
}
