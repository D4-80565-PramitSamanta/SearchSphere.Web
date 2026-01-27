using Microsoft.AspNetCore.Mvc.RazorPages;
using SearchSphere.Web.Services;

namespace SearchSphere.Web.Pages;

public class SyncElasticModel : PageModel
{
    private readonly MongoService _mongo;
    private readonly ElasticService _elastic;

    public string Message { get; set; }

    public SyncElasticModel(MongoService mongo, ElasticService elastic)
    {
        _mongo = mongo;
        _elastic = elastic;
    }

    public async Task OnGetAsync()
    {
        await _elastic.CreateIndexIfNotExistsAsync();

        var hotels = await _mongo.GetAllAsync();
        await _elastic.IndexManyAsync(hotels);

        Message = $"{hotels.Count} hotels synced to Elasticsearch successfully!";
    }
}
