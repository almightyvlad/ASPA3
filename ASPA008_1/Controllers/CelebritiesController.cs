using ASPA008_1.Filters;
using ASPA008_1.Models;
using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ASPA008_1.Controllers
{
    public class CelebritiesController : Controller
    {
        private readonly IRepository repo;
        private readonly IOptions<CelebritiesConfig> config;

        public CelebritiesController(IRepository repo, IOptions<CelebritiesConfig> config)
        {
            this.repo = repo;
            this.config = config;
        }

        public record IndexModel(string PhotosRequestPath, List<Celebrity> Celebrities);

        public IActionResult Index()
        {
            return View(new IndexModel(
                config.Value.PhotosRequestPath,
                repo.GetAllCelebrities()));
        }

        public record HumanModel(
            string photosrequestpath,
            Celebrity celebrity,
            List<Lifeevent> lifeevents,
            Dictionary<string, string>? references);

        [InfoAsyncActionFilter(infotype: "WIKI, FACE")]
        public IActionResult Human(int id)
        {
            var celebrity = repo.GetCelebrityById(id);
            if (celebrity == null) return NotFound();

            var references =
                (Dictionary<string, string>?)HttpContext.Items[InfoAsyncActionFilter.Wikipedia];

            return View(new HumanModel(
                config.Value.PhotosRequestPath,
                celebrity,
                repo.GetLifeeventsByCelebrityId(id),
                references));
        }

        // ===========================
        //       CREATE / EDIT / DELETE FORM
        // ===========================

        [HttpGet]
        public IActionResult NewHumanForm(int? id, FormMode mode = FormMode.Create)
        {
            var pathReq = config.Value.PhotosRequestPath;
            NewHumanFormModel model;

            if ((mode == FormMode.Edit || mode == FormMode.Delete) && id.HasValue)
            {
                var c = repo.GetCelebrityById(id.Value);
                if (c == null) return RedirectToAction("Index");

                model = new NewHumanFormModel
                {
                    Mode = mode,
                    Id = c.Id,
                    FullName = c.FullName,
                    Nationality = c.Nationality,
                    TempFileName = c.ReqPhotoPath,
                    Confirm = true,
                    PhotosRequestPath = pathReq
                };
            }
            else
            {
                model = new NewHumanFormModel
                {
                    Mode = FormMode.Create,
                    PhotosRequestPath = pathReq
                };
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> NewHumanForm(
            int? id,
            string? fullname,
            string? nationality,
            IFormFile? upload,
            string? press,
            string? tempfilename,
            FormMode mode)
        {
            var folder = config.Value.PhotosFolder;
            var pathReq = config.Value.PhotosRequestPath;

            // ================= DELETE CONFIRM =================
            if (mode == FormMode.Delete && press == "Confirm")
            {
                repo.DelCelebrity(id!.Value);
                return RedirectToAction("Index");
            }

            // ================= PREVIEW =================
            if (press == null && upload != null)
            {
                var tmp = Path.GetFileName(Path.GetTempFileName());
                await using var fs = System.IO.File.Create(Path.Combine(folder, tmp));
                await upload.CopyToAsync(fs);

                return View(new NewHumanFormModel
                {
                    Mode = mode,
                    Id = id,
                    FullName = fullname,
                    Nationality = nationality,
                    TempFileName = tmp,
                    Confirm = true,
                    PhotosRequestPath = pathReq
                });
            }

            // ================= CONFIRM CREATE / EDIT =================
            if (press == "Confirm")
            {
                var namePart = fullname!.Replace(" ", "_");
                var finalName = $"{namePart}.{tempfilename}.jpg";

                System.IO.File.Move(
                    Path.Combine(folder, tempfilename),
                    Path.Combine(folder, finalName),
                    overwrite: true);

                if (mode == FormMode.Create)
                {
                    repo.AddCelebrity(new Celebrity
                    {
                        FullName = fullname,
                        Nationality = nationality,
                        ReqPhotoPath = finalName
                    });
                }
                else
                {
                    var celeb = repo.GetCelebrityById(id!.Value)!;
                    celeb.FullName = fullname;
                    celeb.Nationality = nationality;
                    celeb.ReqPhotoPath = finalName;
                    repo.UpdCelebrity(celeb.Id, celeb);
                }

                return RedirectToAction("Index");
            }

            // ================= CANCEL =================
            if (press == "Cancel")
                return RedirectToAction("Index");

            return RedirectToAction("NewHumanForm");
        }

        // ================= BUTTON SHORTCUTS =================

        [HttpGet]
        public IActionResult Edit(int id)
            => RedirectToAction("NewHumanForm", new { id, mode = FormMode.Edit });

        [HttpGet]
        public IActionResult Delete(int id)
            => RedirectToAction("NewHumanForm", new { id, mode = FormMode.Delete });
    }
}
