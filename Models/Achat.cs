using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project_ASP_Gestion_Stock.Models
{
    public class Achat
    {
        public int IdAchat { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateAchat { get; set; }

        public int IdFournisseur { get; set; }

        public Fournisseur Fournisseur { get; set; }

        public ICollection<LigneAchat> LigneAchats { get; set; }
    }
}
