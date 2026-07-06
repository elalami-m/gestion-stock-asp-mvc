using System.Data.Entity;
using MySql.Data.Entity;

namespace Project_ASP_Gestion_Stock.Models
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class StockDbContext : DbContext
    {
        public StockDbContext() : base("StockDb")
        {
        }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Achat> Achats { get; set; }
        public DbSet<LigneAchat> LigneAchats { get; set; }
        public DbSet<Vente> Ventes { get; set; }
        public DbSet<LigneVente> LigneVentes { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }

        public void AdjustStock(int idProduit, int delta)
        {
            var p = Produits.Find(idProduit);
            if (p != null)
                p.QuantiteStock += delta;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Properties<string>().Configure(c => c.HasColumnType("varchar").IsUnicode(false));

            modelBuilder.Entity<Categorie>()
                .ToTable("categorie")
                .HasKey(c => c.IdCategorie);

            modelBuilder.Entity<Client>()
                .ToTable("client")
                .HasKey(c => c.IdClient);

            modelBuilder.Entity<Fournisseur>()
                .ToTable("fournisseur")
                .HasKey(f => f.IdFournisseur);

            modelBuilder.Entity<Produit>()
                .ToTable("produit")
                .HasKey(p => p.IdProduit);

            modelBuilder.Entity<Achat>()
                .ToTable("achat")
                .HasKey(a => a.IdAchat);

            modelBuilder.Entity<LigneAchat>()
                .ToTable("ligneachat")
                .HasKey(l => l.IdLigneAchat);

            modelBuilder.Entity<Vente>()
                .ToTable("vente")
                .HasKey(v => v.IdVente);

            modelBuilder.Entity<LigneVente>()
                .ToTable("lignevente")
                .HasKey(l => l.IdLigneVente);

            modelBuilder.Entity<Utilisateur>()
                .ToTable("utilisateur")
                .HasKey(u => u.IdUtilisateur);

            modelBuilder.Entity<Produit>()
                .HasRequired(p => p.Categorie)
                .WithMany(c => c.Produits)
                .HasForeignKey(p => p.IdCategorie)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Achat>()
                .HasRequired(a => a.Fournisseur)
                .WithMany(f => f.Achats)
                .HasForeignKey(a => a.IdFournisseur)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LigneAchat>()
                .HasRequired(l => l.Achat)
                .WithMany(a => a.LigneAchats)
                .HasForeignKey(l => l.IdAchat);

            modelBuilder.Entity<LigneAchat>()
                .HasRequired(l => l.Produit)
                .WithMany(p => p.LigneAchats)
                .HasForeignKey(l => l.IdProduit)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Vente>()
                .HasRequired(v => v.Client)
                .WithMany(c => c.Ventes)
                .HasForeignKey(v => v.IdClient)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LigneVente>()
                .HasRequired(l => l.Vente)
                .WithMany(v => v.LigneVentes)
                .HasForeignKey(l => l.IdVente);

            modelBuilder.Entity<LigneVente>()
                .HasRequired(l => l.Produit)
                .WithMany(p => p.LigneVentes)
                .HasForeignKey(l => l.IdProduit)
                .WillCascadeOnDelete(false);
        }
    }
}
