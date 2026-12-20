using GymSystem.Services;
using GymSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public IActionResult Index()
        {
            var trainers = _trainerService.GetAll();
            return View(trainers);
        }

        public IActionResult Details(int id)
        {
            var trainer = _trainerService.GetDetails(id);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var created = _trainerService.Create(model);
            if (!created)
            {
                ModelState.AddModelError("", "Email or phone is already used by another trainer");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var trainer = _trainerService.GetForEdit(id);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UpdateTrainerViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var updated = _trainerService.Update(id, model);
            if (!updated)
            {
                ModelState.AddModelError("", "Trainer not found, or email / phone is already used");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var trainer = _trainerService.GetById(id);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var deleted = _trainerService.Delete(id);
            if (deleted)
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            else
                TempData["ErrorMessage"] = "Trainer can't be deleted. Not found or has sessions on record";

            return RedirectToAction(nameof(Index));
        }
    }
}
