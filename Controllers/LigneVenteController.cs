using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    public class LigneVenteController : Controller
    {
        private StockDbContext db = new StockDbContext();

        public ActionResult Index()
        {
            var lignes = db.LigneVentes.Include(l => l.Vente).Include(l => l.Produit).ToList();
            return View(lignes);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LigneVente ligne = db.LigneVentes.Include(l => l.Vente).Include(l => l.Produit)
                                             .FirstOrDefault(l => l.IdLigneVente == id.Value);
            if (ligne == null)
                return HttpNotFound();

            return View(ligne);
        }

        public ActionResult Create()
        {
            ViewBag.IdVente = new SelectList(db.Ventes, "IdVente", "IdVente");
            ViewBag.IdProduit = new SelectList(db.Produits, "IdProduit", "Nom");
            return View(new LigneVente());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdVente,IdProduit,Quantite,PrixVente")] LigneVente ligne)
        {
            if (ModelState.IsValid)
            {
                db.LigneVentes.Add(ligne);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdVente = new SelectList(db.Ventes, "IdVente", "IdVente", ligne.IdVente);
            ViewBag.IdProduit = new SelectList(db.Produits, "IdProduit", "Nom", ligne.IdProduit);
            return View(ligne);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LigneVente ligne = db.LigneVentes.Find(id);
            if (ligne == null)
                return HttpNotFound();

            ViewBag.IdVente = new SelectList(db.Ventes, "IdVente", "IdVente", ligne.IdVente);
            ViewBag.IdProduit = new SelectList(db.Produits, "IdProduit", "Nom", ligne.IdProduit);
            return View(ligne);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdLigneVente,IdVente,IdProduit,Quantite,PrixVente")] LigneVente ligne)
        {
            if (ModelState.IsValid)
            {
                db.Entry(ligne).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdVente = new SelectList(db.Ventes, "IdVente", "IdVente", ligne.IdVente);
            ViewBag.IdProduit = new SelectList(db.Produits, "IdProduit", "Nom", ligne.IdProduit);
            return View(ligne);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LigneVente ligne = db.LigneVentes.Include(l => l.Vente).Include(l => l.Produit)
                                             .FirstOrDefault(l => l.IdLigneVente == id.Value);
            if (ligne == null)
                return HttpNotFound();

            return View(ligne);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LigneVente ligne = db.LigneVentes.Find(id);
            if (ligne == null)
                return HttpNotFound();

            db.LigneVentes.Remove(ligne);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
