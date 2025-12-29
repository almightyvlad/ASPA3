using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace ASPA007_1.Pages
{
    public class ConfirmCelebrityModel : PageModel
    {
        private IRepository _repo;
        private CelebritiesConfig _options;
        public ConfirmCelebrityModel(IRepository repo, IOptions<CelebritiesConfig> options)
        {
            _repo = repo;
            _options = options.Value;
        }

        [BindProperty(SupportsGet = true)]
        public string FullName { get; set; }
        [BindProperty(SupportsGet = true)]
        public string Nationality { get; set; }
        [BindProperty(SupportsGet = true)]
        public string FileName { get; set; }

        public IActionResult OnPost(string action)
        {
            string tmpPath = Path.Combine(_options.PhotosFolder, "tmp", FileName);
            string finalPath = Path.Combine(_options.PhotosFolder, FileName);

            if (action == "cancel")
            {
                if (System.IO.File.Exists(tmpPath))
                {
                    System.IO.File.Delete(tmpPath);
                }

                return RedirectToPage("/AddCelebrity");
            }

            if (action == "confirm")
            {
                if (System.IO.File.Exists(tmpPath))
                {
                    System.IO.File.Move(tmpPath, finalPath);
                }

                Celebrity celebrity = new Celebrity()
                {
                    FullName = FullName,
                    Nationality = Nationality,
                    ReqPhotoPath = FileName
                };

                _repo.AddCelebrity(celebrity);

                return RedirectToPage("/Celebrities");
            }

            return Page();
        }
    }
}
