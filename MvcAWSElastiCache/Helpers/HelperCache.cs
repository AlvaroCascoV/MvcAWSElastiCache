using StackExchange.Redis;

namespace MvcAWSElastiCache.Helpers
{
    public class HelperCache
    {
        private static Lazy<ConnectionMultiplexer> CreateConnection = new Lazy<ConnectionMultiplexer>(() =>
        {
            //NUESTRA CADENA DE CONEXION...
            return ConnectionMultiplexer.Connect("cache-coches.gsbqvq.ng.0001.use1.cache.amazonaws.com:6379");
        });

        public static ConnectionMultiplexer Connection
        {
            get
            {
                return CreateConnection.Value;
            }
        }
    }
}
