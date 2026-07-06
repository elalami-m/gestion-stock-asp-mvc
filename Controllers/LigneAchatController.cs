using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    public class LigneAchatController : Controller
    {
        private StockDbContext db = new StockDbContext();

        public ActionResult Index()
        {
            var lignes = db.LigneAchats.Include(l => l.Achat).Include(l => l.Produit).ToList();
            return View(lignes);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LigneAchat ligne = db.LigneAchats.Include(l => l.Achat).Include(l => l.Produit)
                                             .FirstOrDefault(l => l.IdLigneAchat == id.Value);
            if (ligne == null)
                return HttpNotFound();

            return View(ligne);
        }

        public ActionResult Create()
        {
            ViewBag.IdAchat = new SelectList(db.Achats, "IdAchat", "IdAchat");
            ViewBag.IdProduit = new SelectList(db.Produits, "IdProduit", "Nom");
            return View(new LigneAchat());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdAchat,IdProduit,Quantite,PrixAchat")] LigneAchat ligne)
        {
            if (ModelState.IsValid)
            {
                db.LigneAchats.Add(ligne);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdAchat = new SelectList(db.Achats, "IdAchat", "IdAchat", ligne.IdAchat);
            ViewBag.IdProduit = new SelectList(db.Produits, "IdProduit", "Nom", ligne.IdProduit);
            return View(ligne);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LigneAchat ligne = db.LigneAchats.Find(id);
            if (ligne == null)
                return HttpNotFound();

            ViewBag.IdAchat = new SelectList(db.Achats, "IdAchat", "IdAchat", ligne.IdAchat);
            ViewBag.IdProduit = new SelectList(db.Produits, "IdProduit", "Nom", ligne.IdProduit);
            return View(ligne);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdLigneAchat,IdAchat,IdProduit,Quantite,PrixAchat")] LigneAchat ligne)
        {
            if (ModelState.IsValid)
            {
                db.Entry(ligne).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdAchat = new SelectList(db.Achats, "IdAchat", "IdAchat", ligne.IdAchat);
            ViewBag.IdProduit = new SelectList(db.Produits, "IdProduit", "Nom", ligne.IdProduit);
            return View(ligne);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            LigneAchat ligne = db.LigneAchats.Include(l => l.Achat).Include(l => l.Produit)
                                             .FirstOrDefault(l => l.IdLigneAchat == id.Value);
            if (ligne == null)
                return HttpNotFound();

            return View(ligne);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LigneAchat ligne = db.LigneAchats.Find(id);
            if (ligne == null)
                return HttpNotFound();

            db.LigneAchats.Remove(ligne);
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
