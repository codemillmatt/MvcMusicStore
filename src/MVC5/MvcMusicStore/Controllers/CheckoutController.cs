using System;
using System.Linq;
using MvcMusicStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MvcMusicStore.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly MusicStoreEntities _storeDB;
        const string PromoCode = "FREE";

        public CheckoutController(MusicStoreEntities storeDB)
        {
            _storeDB = storeDB;
        }

        //
        // GET: /Checkout/

        public ActionResult AddressAndPayment()
        {
            return View();
        }

        //
        // POST: /Checkout/AddressAndPayment

        [HttpPost]
        public ActionResult AddressAndPayment(Order order, string promoCode)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (string.Equals(promoCode, PromoCode,
                        StringComparison.OrdinalIgnoreCase) == false)
                    {
                        return View(order);
                    }
                    else
                    {
                        order.Username = User.Identity.Name;
                        order.OrderDate = DateTime.Now;

                        //Add the Order
                        _storeDB.Orders.Add(order);

                        //Process the order
                        var cart = ShoppingCart.GetCart(_storeDB, this.HttpContext);
                        cart.CreateOrder(order);

                        // Save all changes
                        _storeDB.SaveChanges();

                        return RedirectToAction("Complete",
                            new { id = order.OrderId });
                    }

                }
                catch
                {
                    //Invalid - redisplay with errors
                    return View(order);
                }
            }
            
            return View(order);
        }

        //
        // GET: /Checkout/Complete

        public ActionResult Complete(int id)
        {
            // Validate customer owns this order
            bool isValid = _storeDB.Orders.Any(
                o => o.OrderId == id &&
                o.Username == User.Identity.Name);

            if (isValid)
            {
                return View(id);
            }
            else
            {
                return View("Error");
            }
        }
    }
}