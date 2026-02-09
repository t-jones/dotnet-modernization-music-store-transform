
using MvcMusicStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace MvcMusicStore.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities storeDB;

        public CartSummaryViewComponent()
        {
            storeDB = new MusicStoreEntities();
        }

        public IViewComponentResult Invoke()
        {
            var cart = ShoppingCart.GetCart(this.HttpContext);

            ViewData["CartCount"] = cart.GetCount();

            return View("Default");
        }
    }
}