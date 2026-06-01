using Microsoft.AspNetCore.Mvc;
using MvcAWSElastiCache.Models;
using MvcAWSElastiCache.Repositories;
using MvcAWSElastiCache.Services;

namespace MvcAWSElastiCache.Controllers
{
    public class CochesController : Controller
    {
        private RepositoryCoches repo;
        private ServiceAWSCache serviceCache;
        public CochesController(RepositoryCoches repo, ServiceAWSCache serviceCache)
        {
            this.repo = repo;
            this.serviceCache = serviceCache;
        }
        public IActionResult Index()
        {
            List<Coche> cars = this.repo.GetCoches();
            return View(cars);
        }
        public IActionResult Details(int id)
        {
            Coche car = this.repo.FindCoche(id);
            return View(car);
        }
        public async Task<IActionResult> Favoritos()
        {
            List<Coche> cars = await this.serviceCache.GetCochesAsync();
            return View(cars);
        }
        public async Task<IActionResult> SeleccionarFavorito(int id)
        {
            Coche favorito = this.repo.FindCoche(id);
            await this.serviceCache.AddFavoritosAsync(favorito);
            return RedirectToAction("Favoritos");
        }
        public async Task<IActionResult> DeleteFavorito(int id)
        {
            await this.serviceCache.DeleteCocheAsync(id);
            return RedirectToAction("Favoritos");
        }
    }
}
