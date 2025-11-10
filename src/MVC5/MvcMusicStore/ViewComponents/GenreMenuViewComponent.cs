using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MvcMusicStore.ViewComponents
{
    public class GenreMenuViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities _storeDB;

        public GenreMenuViewComponent(MusicStoreEntities storeDB)
        {
            _storeDB = storeDB;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var genres = _storeDB.Genres
                .OrderByDescending(
                    g => g.Albums.Sum(
                    a => a.OrderDetails.Sum(
                    od => od.Quantity)))
                .Take(9)
                .ToList();

            return View(genres);
        }
    }
}
