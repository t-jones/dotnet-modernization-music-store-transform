
using MvcMusicStore.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace MvcMusicStore.ViewComponents
{
    public class GenreMenuViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities storeDB;

        public GenreMenuViewComponent()
        {
            storeDB = new MusicStoreEntities();
        }

        public IViewComponentResult Invoke()
        {
            var genres = storeDB.Genres.ToList();

            return View("Default", genres);
        }
    }
}