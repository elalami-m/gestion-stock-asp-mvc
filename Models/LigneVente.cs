namespace Project_ASP_Gestion_Stock.Models
{
    public class LigneVente
    {
        public int IdLigneVente { get; set; }

        public int IdVente { get; set; }

        public int IdProduit { get; set; }

        public int Quantite { get; set; }

        public decimal PrixVente { get; set; }

        public Vente Vente { get; set; }
        public Produit Produit { get; set; }
    }
}
