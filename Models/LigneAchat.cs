namespace Project_ASP_Gestion_Stock.Models
{
    public class LigneAchat
    {
        public int IdLigneAchat { get; set; }

        public int IdAchat { get; set; }

        public int IdProduit { get; set; }

        public int Quantite { get; set; }

        public decimal PrixAchat { get; set; }

        public Achat Achat { get; set; }
        public Produit Produit { get; set; }
    }
}
