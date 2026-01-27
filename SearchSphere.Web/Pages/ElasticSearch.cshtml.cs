using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SearchSphere.Web.Models;
using SearchSphere.Web.Services;

namespace SearchSphere.Web.Pages
{
    public class ElasticSearchModel : PageModel
    {
        private readonly ElasticService _elastic;

        public ElasticSearchModel(ElasticService elastic)
        {
            _elastic = elastic;
        }

        [BindProperty(SupportsGet = true)]
        public string Query { get; set; }

        public List<Hotel> Results { get; set; } = new();

        public async Task OnGetAsync()
        {
            if (!string.IsNullOrWhiteSpace(Query))
            {
                Results = await _elastic.IntentSearchAsync(Query);
            }
        }
    }
}
