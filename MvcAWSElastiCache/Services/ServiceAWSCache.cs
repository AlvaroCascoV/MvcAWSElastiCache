using MvcAWSElastiCache.Helpers;
using MvcAWSElastiCache.Models;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace MvcAWSElastiCache.Services
{
    public class ServiceAWSCache
    {
        private IDatabase cache;
        public ServiceAWSCache()
        {
            this.cache = HelperCache.Connection.GetDatabase();
        }

        public async Task<List<Coche>> GetCochesAsync()
        {
            //TENDREMOS EN CACHE UNA COLECCION DE COCHES EN JSON
            string jsonCoches = await this.cache.StringGetAsync("favoritos");
            if (jsonCoches == null)
            {
                return null;
            }
            else
            {
                List<Coche> cars = JsonConvert.DeserializeObject<List<Coche>>(jsonCoches);
                return cars;
            }
        }

        public async Task AddFavoritosAsync(Coche car)
        {
            //RECUPERAMOS LSO COCHES DEL CACHE
            List<Coche> coches = await this.GetCochesAsync();
            if (coches == null)
            {
                coches = new List<Coche>();
            }
            coches.Add(car);
            string json = JsonConvert.SerializeObject(coches);
            await this.cache.StringSetAsync("favoritos", json, TimeSpan.FromMinutes(30));
        }

        public async Task DeleteCocheAsync(int idCoche)
        {
            List<Coche> coches = await this.GetCochesAsync();
            if (coches != null)
            {
                Coche carDelete = coches.FirstOrDefault(z => z.IdCoche == idCoche);
                coches.Remove(carDelete);
                if (coches.Count == 0)
                {
                    await this.cache.KeyDeleteAsync("favoritos");
                }
                else
                {
                    string json = JsonConvert.SerializeObject(coches);
                    await this.cache.StringSetAsync("favoritos", json, TimeSpan.FromMinutes(30));
                }
            }
        }
    }
}
