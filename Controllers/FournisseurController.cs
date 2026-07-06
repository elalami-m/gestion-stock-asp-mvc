using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    public class FournisseurController : Controller
    {
        private StockDbContext db = new StockDbContext();

        public ActionResult Index()
        {
            return View(db.Fournisseurs.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Fournisseur fournisseur = db.Fournisseurs.Find(id);
            if (fournisseur == null)
                return HttpNotFound();

            return View(fournisseur);
        }

        public ActionResult Create()
        {
            return View(new Fournisseur());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nom,Adresse,Telephone")] Fournisseur fournisseur)
        {
            if (ModelState.IsValid)
            {
                db.Fournisseurs.Add(fournisseur);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(fournisseur);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Fournisseur fournisseur = db.Fournisseurs.Find(id);
            if (fournisseur == null)
                return HttpNotFound();

            return View(fournisseur);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdFournisseur,Nom,Adresse,Telephone")] Fournisseur fournisseur)
        {
            if (ModelState.IsValid)
            {
                db.Entry(fournisseur).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(fournisseur);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Fournisseur fournisseur = db.Fournisseurs.Find(id);
            if (fournisseur == null)
                return HttpNotFound();

            return View(fournisseur);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Fournisseur fournisseur = db.Fournisseurs.Find(id);
            if (fournisseur == null)
                return HttpNotFound();

            try
            {
                db.Fournisseurs.Remove(fournisseur);
                db.SaveChanges();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                ModelState.AddModelError("", "Impossible de supprimer ce fournisseur : des achats y sont rattachés.");
                return View("Delete", fournisseur);
            }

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
