using ArtGalleryMVC.Data;
using ArtGalleryMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArtGalleryMVC.Controllers
{
    public class ArtworksController : Controller
    {
        private readonly IArtworkRepository _repo;
        private readonly IWebHostEnvironment _env;

        public ArtworksController(IArtworkRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
        }

        // GET: /Artworks
        [HttpGet]
        public IActionResult Index()
        {
            var artworks = _repo.GetAll();
            return View(artworks);
        }

        // GET: /Artworks/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Artworks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Artwork artwork)
        {
            if (!ModelState.IsValid)
                return View(artwork);

            if (artwork.ImageFile != null && artwork.ImageFile.Length > 0)
            {
                artwork.ImagePath = await SaveFileAsync(artwork.ImageFile);
            }

            _repo.Add(artwork);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Artworks/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Artwork? found = _repo.GetById(id);
            if (found == null)
                return NotFound();
            return View(found);
        }

        // POST: /Artworks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Artwork artwork)
        {
            if (id != artwork.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(artwork);

            if (artwork.ImageFile != null && artwork.ImageFile.Length > 0)
            {
                artwork.ImagePath = await SaveFileAsync(artwork.ImageFile);
            }

            if (!_repo.Update(artwork))
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Artworks/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Artwork? found = _repo.GetById(id);
            if (found == null)
                return NotFound();
            return View(found);
        }

        // POST: /Artworks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            string folder = Path.Combine(_env.WebRootPath, "images", "artworks");
            Directory.CreateDirectory(folder);
            string fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            string fullPath = Path.Combine(folder, fileName);
            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/images/artworks/{fileName}";
        }
    }
}
