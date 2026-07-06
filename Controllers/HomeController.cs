using System.Linq;
using System.Web.Mvc;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    public class HomeController : Controller
    {
        private StockDbContext db = new StockDbContext();

        public ActionResult Index()
        {
            ViewBag.ProduitsCount = db.Produits.Count();
            ViewBag.CategoriesCount = db.Categories.Count();
            ViewBag.ClientsCount = db.Clients.Count();
            ViewBag.FournisseursCount = db.Fournisseurs.Count();
            ViewBag.AchatsCount = db.Achats.Count();
            ViewBag.VentesCount = db.Ventes.Count();
            ViewBag.StockTotal = db.Produits.Sum(p => (int?)p.QuantiteStock) ?? 0;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Application de gestion de stock";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contactez-nous";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
