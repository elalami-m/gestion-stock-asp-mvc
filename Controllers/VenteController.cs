using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Newtonsoft.Json;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    public class VenteController : Controller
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
            var ventes = db.Ventes.Include(v => v.Client).ToList();
            return View(ventes);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Vente vente = db.Ventes.Include(v => v.Client)
                                   .Include(v => v.LigneVentes.Select(l => l.Produit))
                                   .FirstOrDefault(v => v.IdVente == id.Value);
            if (vente == null)
                return HttpNotFound();

            return View(vente);
        }

        public ActionResult Create()
        {
            ViewBag.IdClient = new SelectList(db.Clients, "IdClient", "Nom");
            PopulateProduitsData();
            return View(new VenteViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VenteViewModel model)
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

                    foreach (var item in lignesValides)
                    {
                        if (!produits.ContainsKey(item.IdProduit))
                            ModelState.AddModelError("", $"Produit ID {item.IdProduit} introuvable.");
                        else if (produits[item.IdProduit].QuantiteStock < item.Quantite)
                            ModelState.AddModelError("", $"Stock insuffisant pour {produits[item.IdProduit].Nom} : disponible {produits[item.IdProduit].QuantiteStock}, demandé {item.Quantite}.");
                    }

                    if (ModelState.IsValid)
                    {
                        var vente = new Vente
                        {
                            DateVente = model.DateVente,
                            IdClient = model.IdClient
                        };
                        db.Ventes.Add(vente);
                        db.SaveChanges();

                        foreach (var item in lignesValides)
                        {
                            db.LigneVentes.Add(new LigneVente
                            {
                                IdVente = vente.IdVente,
                                IdProduit = item.IdProduit,
                                Quantite = item.Quantite,
                                PrixVente = item.PrixVente
                            });
                            produits[item.IdProduit].QuantiteStock -= item.Quantite;
                        }
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
            }

            ViewBag.IdClient = new SelectList(db.Clients, "IdClient", "Nom", model.IdClient);
            PopulateProduitsData();
            return View(model);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Vente vente = db.Ventes.Include(v => v.LigneVentes).FirstOrDefault(v => v.IdVente == id.Value);
            if (vente == null)
                return HttpNotFound();

            var model = new VenteViewModel
            {
                IdVente = vente.IdVente,
                DateVente = vente.DateVente,
                IdClient = vente.IdClient,
                Lignes = vente.LigneVentes.Select(l => new LigneVenteItem
                {
                    IdProduit = l.IdProduit,
                    Quantite = l.Quantite,
                    PrixVente = l.PrixVente
                }).ToList()
            };

            ViewBag.IdClient = new SelectList(db.Clients, "IdClient", "Nom", vente.IdClient);
            PopulateProduitsData();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(VenteViewModel model)
        {
            if (ModelState.IsValid)
            {
                var vente = db.Ventes.Include(v => v.LigneVentes).FirstOrDefault(v => v.IdVente == model.IdVente);
                if (vente == null)
                    return HttpNotFound();

                var newLines = model.Lignes.Where(l => l.IdProduit > 0).ToList();

                if (!newLines.Any())
                {
                    ModelState.AddModelError("", "Ajoutez au moins un produit.");
                }
                else
                {
                    var oldLines = vente.LigneVentes.ToDictionary(l => l.IdProduit, l => l.Quantite);
                    var allProductIds = newLines.Select(l => l.IdProduit).Concat(oldLines.Keys).Distinct().ToList();
                    var produits = db.Produits.Where(p => allProductIds.Contains(p.IdProduit)).ToDictionary(p => p.IdProduit);

                    foreach (var item in newLines)
                    {
                        oldLines.TryGetValue(item.IdProduit, out int oldQty);
                        if (produits.ContainsKey(item.IdProduit))
                        {
                            int available = produits[item.IdProduit].QuantiteStock + oldQty;
                            if (available < item.Quantite)
                                ModelState.AddModelError("", $"Stock insuffisant pour {produits[item.IdProduit].Nom} : disponible {available}, demandé {item.Quantite}.");
                        }
                    }

                    if (ModelState.IsValid)
                    {
                        foreach (var old in vente.LigneVentes.ToList())
                        {
                            produits[old.IdProduit].QuantiteStock += old.Quantite;
                            db.LigneVentes.Remove(old);
                        }

                        vente.DateVente = model.DateVente;
                        vente.IdClient = model.IdClient;

                        foreach (var item in newLines)
                        {
                            db.LigneVentes.Add(new LigneVente
                            {
                                IdVente = vente.IdVente,
                                IdProduit = item.IdProduit,
                                Quantite = item.Quantite,
                                PrixVente = item.PrixVente
                            });
                            produits[item.IdProduit].QuantiteStock -= item.Quantite;
                        }
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
            }

            ViewBag.IdClient = new SelectList(db.Clients, "IdClient", "Nom", model.IdClient);
            PopulateProduitsData();
            return View(model);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Vente vente = db.Ventes.Include(v => v.Client).FirstOrDefault(v => v.IdVente == id.Value);
            if (vente == null)
                return HttpNotFound();

            return View(vente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Vente vente = db.Ventes.Include(v => v.LigneVentes).FirstOrDefault(v => v.IdVente == id);
            if (vente == null)
                return HttpNotFound();

            foreach (var ligne in vente.LigneVentes.ToList())
            {
                db.AdjustStock(ligne.IdProduit, ligne.Quantite);
                db.LigneVentes.Remove(ligne);
            }

            db.Ventes.Remove(vente);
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
