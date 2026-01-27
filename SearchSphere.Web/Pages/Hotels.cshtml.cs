using Microsoft.AspNetCore.Mvc.RazorPages;
using SearchSphere.Web.Models;
using SearchSphere.Web.Services;

namespace SearchSphere.Web.Pages;

public class HotelsModel : PageModel
{
    private readonly MongoService _mongo;

    public HotelsModel(MongoService mongo)
    {
        _mongo = mongo;
    }

    public List<Hotel> Hotels { get; set; } = new();

    public async Task OnGetAsync()
    {
        Hotels = await _mongo.GetAllAsync();
    }
}
