using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASPA007_1.Pages
{
    public class CelebrityModel : PageModel
    {
        private readonly IRepository _repo;
        public CelebrityModel(IRepository repo) => _repo = repo;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }      

        public string FileName { get; set; } = "";
        public string FullName { get; set; } = "";

        public IActionResult OnGet()
        {
            Celebrity celebrity = _repo.GetCelebrityById(Id);

            if (celebrity == null)
            {
                return NotFound();
            }

            FileName = celebrity.ReqPhotoPath;  
            FullName = celebrity.FullName;

            return Page();
        }
    }
}
