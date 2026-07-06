using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Project_ASP_Gestion_Stock.Models;

namespace Project_ASP_Gestion_Stock.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private StockDbContext db = new StockDbContext();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Utilisateurs.FirstOrDefault(u => u.Email == model.Email && u.PWD == model.Password);
                if (user != null)
                {
                    FormsAuthentication.SetAuthCookie(user.Email, model.RememberMe);
                    return RedirectToLocal(Url.Action("Index", "Home"));
                }

                ModelState.AddModelError("", "Email ou mot de passe incorrect.");
            }

            return View(model);
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
