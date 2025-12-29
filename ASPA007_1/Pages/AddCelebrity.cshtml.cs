using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages; 
using Microsoft.Extensions.Options;

namespace ASPA007_1.Pages
{
    public class AddCelebrityModel : PageModel
    {
        private IRepository _repo;
        private CelebritiesConfig _options;
        public AddCelebrityModel(IRepository repo, IOptions<CelebritiesConfig> options)
        {
            _repo = repo;
            _options = options.Value;
        }

        [BindProperty]
        public string FullName { get; set; }
        [BindProperty]
        public string Nationality { get; set; }
        [BindProperty]
        public IFormFile? Photo { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Photo == null)
                return Page();

            string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(Photo.FileName);

            string tmpDir = Path.Combine(_options.PhotosFolder, "tmp");
            Directory.CreateDirectory(tmpDir);

            string tmpPath = Path.Combine(tmpDir, fileName);

            using (FileStream stream = new FileStream(tmpPath, FileMode.Create))
            {
                await Photo.CopyToAsync(stream);
            }

            return RedirectToPage("/ConfirmCelebrity", new
            {
                FullName,
                Nationality,
                FileName = fileName
            });
        }
    }
}
