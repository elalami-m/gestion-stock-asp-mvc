using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Newtonsoft.Json;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    public class AchatController : Controller
    {
        private StockDbContext db = new StockDbContext();

        private void PopulateProduitsData()
        {
            var produits = db.Produits.ToList();
            ViewBag.Produits = new SelectList(produits, "IdProduit", "Nom");
            ViewBag.ProduitsJson = JsonConvert.SerializeObject(
                produits.Select(p => new { id = p.IdProduit, nom = p.Nom, prix = p.Prix, stock = p.QuantiteStock })
            );
        }

        public ActionResult Index()
        {
            var achats = db.Achats.Include(a => a.Fournisseur).ToList();
            return View(achats);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Achat achat = db.Achats.Include(a => a.Fournisseur)
                                   .Include(a => a.LigneAchats.Select(l => l.Produit))
                                   .FirstOrDefault(a => a.IdAchat == id.Value);
            if (achat == null)
                return HttpNotFound();

            return View(achat);
        }

        public ActionResult Create()
        {
            ViewBag.IdFournisseur = new SelectList(db.Fournisseurs, "IdFournisseur", "Nom");
            PopulateProduitsData();
            return View(new AchatViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AchatViewModel model)
        {
            if (ModelState.IsValid)
            {
                var lignesValides = model.Lignes.Where(l => l.IdProduit > 0).ToList();

                if (!lignesValides.Any())
                {
                    ModelState.AddModelError("", "Ajoutez au moins un produit.");
                }
                else
                {
                    var ids = lignesValides.Select(l => l.IdProduit).ToList();
                    var produits = db.Produits.Where(p => ids.Contains(p.IdProduit)).ToDictionary(p => p.IdProduit);

                    if (ModelState.IsValid)
                    {
                        var achat = new Achat
                        {
                            DateAchat = model.DateAchat,
                            IdFournisseur = model.IdFournisseur
                        };
                        db.Achats.Add(achat);
                        db.SaveChanges();

                        foreach (var item in lignesValides)
                        {
                            db.LigneAchats.Add(new LigneAchat
                            {
                                IdAchat = achat.IdAchat,
                                IdProduit = item.IdProduit,
                                Quantite = item.Quantite,
                                PrixAchat = item.PrixAchat
                            });
                            produits[item.IdProduit].QuantiteStock += item.Quantite;
                        }
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
            }

            ViewBag.IdFournisseur = new SelectList(db.Fournisseurs, "IdFournisseur", "Nom", model.IdFournisseur);
            PopulateProduitsData();
            return View(model);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Achat achat = db.Achats.Include(a => a.LigneAchats).FirstOrDefault(a => a.IdAchat == id.Value);
            if (achat == null)
                return HttpNotFound();

            var model = new AchatViewModel
            {
                IdAchat = achat.IdAchat,
                DateAchat = achat.DateAchat,
                IdFournisseur = achat.IdFournisseur,
                Lignes = achat.LigneAchats.Select(l => new LigneAchatItem
                {
                    IdProduit = l.IdProduit,
                    Quantite = l.Quantite,
                    PrixAchat = l.PrixAchat
                }).ToList()
            };

            ViewBag.IdFournisseur = new SelectList(db.Fournisseurs, "IdFournisseur", "Nom", achat.IdFournisseur);
            PopulateProduitsData();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AchatViewModel model)
        {
            if (ModelState.IsValid)
            {
                var achat = db.Achats.Include(a => a.LigneAchats).FirstOrDefault(a => a.IdAchat == model.IdAchat);
                if (achat == null)
                    return HttpNotFound();

                var newLines = model.Lignes.Where(l => l.IdProduit > 0).ToList();

                if (!newLines.Any())
                {
                    ModelState.AddModelError("", "Ajoutez au moins un produit.");
                }
                else
                {
                    var oldLines = achat.LigneAchats.ToDictionary(l => l.IdProduit, l => l.Quantite);
                    var allProductIds = newLines.Select(l => l.IdProduit).Concat(oldLines.Keys).Distinct().ToList();
                    var produits = db.Produits.Where(p => allProductIds.Contains(p.IdProduit)).ToDictionary(p => p.IdProduit);

                    if (ModelState.IsValid)
                    {
                        foreach (var old in achat.LigneAchats.ToList())
                        {
                            produits[old.IdProduit].QuantiteStock -= old.Quantite;
                            db.LigneAchats.Remove(old);
                        }

                        achat.DateAchat = model.DateAchat;
                        achat.IdFournisseur = model.IdFournisseur;

                        foreach (var item in newLines)
                        {
                            db.LigneAchats.Add(new LigneAchat
                            {
                                IdAchat = achat.IdAchat,
                                IdProduit = item.IdProduit,
                                Quantite = item.Quantite,
                                PrixAchat = item.PrixAchat
                            });
                            produits[item.IdProduit].QuantiteStock += item.Quantite;
                        }
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
            }

            ViewBag.IdFournisseur = new SelectList(db.Fournisseurs, "IdFournisseur", "Nom", model.IdFournisseur);
            PopulateProduitsData();
            return View(model);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Achat achat = db.Achats.Include(a => a.Fournisseur).FirstOrDefault(a => a.IdAchat == id.Value);
            if (achat == null)
                return HttpNotFound();

            return View(achat);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Achat achat = db.Achats.Include(a => a.LigneAchats).FirstOrDefault(a => a.IdAchat == id);
            if (achat == null)
                return HttpNotFound();

            foreach (var ligne in achat.LigneAchats.ToList())
            {
                db.AdjustStock(ligne.IdProduit, -ligne.Quantite);
                db.LigneAchats.Remove(ligne);
            }

            db.Achats.Remove(achat);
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
