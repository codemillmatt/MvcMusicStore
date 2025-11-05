using System;
using System.Threading.Tasks;
using MvcMusicStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Identity.Web;
using Microsoft.AspNetCore.Http;

namespace MvcMusicStore.Controllers
{
    [Authorize]
    [AuthorizeForScopes(Scopes = new[] { "user.read" })]
    public class AccountController : Controller
    {
        private readonly MusicStoreEntities _storeDB;

        public AccountController(MusicStoreEntities storeDB)
        {
            _storeDB = storeDB;
        }

        private void MigrateShoppingCart(string userName)
        {
            var storeDb = _storeDB;

            // Associate shopping cart items with logged-in user
            var cart = ShoppingCart.GetCart(storeDb, this.HttpContext);
            cart.MigrateCart(userName);
            storeDb.SaveChanges();

            HttpContext.Session.SetString(ShoppingCart.CartSessionKey, userName);
        }

        //
        // GET: /Account/SignIn
        [AllowAnonymous]
        public IActionResult SignIn(string returnUrl = "/")
        {
            // Microsoft Identity Web handles the authentication automatically
            // This will redirect to Microsoft Entra ID for authentication
            return Challenge(
                new AuthenticationProperties { RedirectUri = returnUrl },
                OpenIdConnectDefaults.AuthenticationScheme);
        }

        //
        // GET: /Account/SignOut
        [HttpGet]
        public IActionResult SignOut()
        {
            // Sign out from the application and from Microsoft Entra ID
            var callbackUrl = Url.Action("SignedOut", "Account", values: null, protocol: Request.Scheme);
            return SignOut(
                new AuthenticationProperties { RedirectUri = callbackUrl },
                CookieAuthenticationDefaults.AuthenticationScheme,
                OpenIdConnectDefaults.AuthenticationScheme);
        }

        //
        // GET: /Account/SignedOut
        [AllowAnonymous]
        public IActionResult SignedOut()
        {
            if (User.Identity.IsAuthenticated)
            {
                // Redirect to home page if the user is authenticated
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        //
        // GET: /Account/AccessDenied
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #region Helpers

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        #endregion
    }
}