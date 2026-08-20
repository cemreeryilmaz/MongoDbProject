using AutoMapper;
using MongoDB.Driver;
using Travel.Web.DTOs.RouteDtos;
using Route = Travel.Web.Entities.Route;
using Travel.Web.Settings;
using MongoDB.Driver.Linq;

namespace Travel.Web.Services.RouteServices
{
    public class RouteService : IRouteService
    {
        IMongoCollection<Route> _routeCollection;
        IMapper _mapper;

        public RouteService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            _mapper = mapper;
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _routeCollection = database.GetCollection<Route>(databaseSettings.RouteCollectionName);
        }


        public async Task CreateAsync(CreateRouteDto createRouteDto)
        {
            var route = _mapper.Map<Route>(createRouteDto);
            await _routeCollection.InsertOneAsync(route);
        }

        public async Task DeleteAsync(string id)
        {
            await _routeCollection.DeleteOneAsync(x => x.Id == id);
        }

        public async Task<List<ResultRouteDto>> GetAllAsync()
        {
            var routes = await _routeCollection.AsQueryable().ToListAsync();
            return _mapper.Map<List<ResultRouteDto>>(routes);
        }

        public async Task<ResultRouteDto> GetByIdAsync(string id)
        {
            var route = await _routeCollection.Find(x=>x.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<ResultRouteDto>(route);
        }

        public async Task<List<ResultRouteDto>> GetlAllByCityAsync(string city)
        {
            var routes = await _routeCollection.Find(x => x.City.ToLower().Contains(city.ToLower())).ToListAsync();
            return _mapper.Map<List<ResultRouteDto>>(routes);
        }

        public async Task UpdateAsync(UpdateRouteDto updateRouteDto)
        {
            var route = _mapper.Map<Route>(updateRouteDto);
            await _routeCollection.FindOneAndReplaceAsync(x=>x.Id == route.Id, route);
        }
    }
}
