using MongoDB.Driver;
using SearchSphere.Web.Models;

namespace SearchSphere.Web.Services;

public class MongoService
{
    private readonly IMongoCollection<Hotel> _hotels;

    public MongoService(IConfiguration config)
    {
        var client = new MongoClient("mongodb://localhost:27017");
        var database = client.GetDatabase("SearchSphereDb");
        _hotels = database.GetCollection<Hotel>("Hotels");
    }

    public async Task AddHotelAsync(Hotel hotel)
    {
        await _hotels.InsertOneAsync(hotel);
    }

    public async Task<List<Hotel>> GetAllAsync()
    {
        return await _hotels.Find(_ => true).ToListAsync();
    }

    // Weak search: Mongo basic regex
    public async Task<List<Hotel>> SearchAsync(string query)
    {
        var filter = Builders<Hotel>.Filter.Or(
            Builders<Hotel>.Filter.Regex(h => h.Name, query),
            Builders<Hotel>.Filter.Regex(h => h.City, query),
            Builders<Hotel>.Filter.Regex(h => h.Description, query)
        );

        return await _hotels.Find(filter).ToListAsync();
    }
}
