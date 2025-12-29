using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASPA007_1.Pages
{
    public class CelebritiesModel : PageModel
    {
        private readonly IRepository _repo;

        public CelebritiesModel(IRepository repo)
        {
            _repo = repo;
        }

        public List<CelebrityDisplay> Photos { get; set; } = new List<CelebrityDisplay>();

        public void OnGet()
        {
            Photos = _repo.GetAllCelebrities()
                          .Select(c => new CelebrityDisplay
                          {
                              Id = c.Id,
                              FullName = c.FullName,
                              FileName = Path.GetFileName(c.ReqPhotoPath)
                          })
                          .ToList();
        }

        public class CelebrityDisplay
        {
            public int Id { get; set; }
            public string FullName { get; set; } = "";
            public string FileName { get; set; } = "";
        }
    }
}
