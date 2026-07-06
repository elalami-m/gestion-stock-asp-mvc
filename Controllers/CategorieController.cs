using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    public class CategorieController : Controller
    {
        private StockDbContext db = new StockDbContext();

        public ActionResult Index()
        {
            return View(db.Categories.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorie categorie = db.Categories.Find(id);
            if (categorie == null)
                return HttpNotFound();

            return View(categorie);
        }

        public ActionResult Create()
        {
            return View(new Categorie());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nom")] Categorie categorie)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(categorie);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(categorie);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorie categorie = db.Categories.Find(id);
            if (categorie == null)
                return HttpNotFound();

            return View(categorie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdCategorie,Nom")] Categorie categorie)
        {
            if (ModelState.IsValid)
            {
                db.Entry(categorie).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(categorie);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorie categorie = db.Categories.Find(id);
            if (categorie == null)
                return HttpNotFound();

            return View(categorie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Categorie categorie = db.Categories.Find(id);
            if (categorie == null)
                return HttpNotFound();

            try
            {
                db.Categories.Remove(categorie);
                db.SaveChanges();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                ModelState.AddModelError("", "Impossible de supprimer cette catégorie : des produits y sont rattachés.");
                return View("Delete", categorie);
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
