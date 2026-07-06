using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    public class ClientController : Controller
    {
        private StockDbContext db = new StockDbContext();

        public ActionResult Index()
        {
            return View(db.Clients.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Client client = db.Clients.Find(id);
            if (client == null)
                return HttpNotFound();

            return View(client);
        }

        public ActionResult Create()
        {
            return View(new Client());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nom,Adresse,Telephone")] Client client)
        {
            if (ModelState.IsValid)
            {
                db.Clients.Add(client);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(client);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Client client = db.Clients.Find(id);
            if (client == null)
                return HttpNotFound();

            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdClient,Nom,Adresse,Telephone")] Client client)
        {
            if (ModelState.IsValid)
            {
                db.Entry(client).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(client);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Client client = db.Clients.Find(id);
            if (client == null)
                return HttpNotFound();

            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Client client = db.Clients.Find(id);
            if (client == null)
                return HttpNotFound();

            try
            {
                db.Clients.Remove(client);
                db.SaveChanges();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                ModelState.AddModelError("", "Impossible de supprimer ce client : des ventes y sont rattachées.");
                return View("Delete", client);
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
