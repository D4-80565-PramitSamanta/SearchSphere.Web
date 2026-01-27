using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SearchSphere.Web.Models;
using SearchSphere.Web.Services;

namespace SearchSphere.Web.Pages;

public class AddHotelModel : PageModel
{
    private readonly MongoService _mongo;

    public AddHotelModel(MongoService mongo)
    {
        _mongo = mongo;
    }

    [BindProperty]
    public Hotel Hotel { get; set; }

    [BindProperty]
    public string AmenitiesInput { get; set; }

    public bool Success { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        Hotel.Amenities = AmenitiesInput?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(a => a.Trim())
            .ToList();

        await _mongo.AddHotelAsync(Hotel);
        Success = true;
        return Page();
    }
}
