using Microsoft.AspNetCore.Mvc;
using MyBookmarks.Services.Contracts;
using MyBookmarks.Services.DTOs.Faq;
using MyBookmarks.ViewModels.Faq;

namespace MyBookmarks.Areas.Admin.Controllers
{
    public class FaqController : BaseAdminController
    {
        private readonly IFaqService faqService;

        public FaqController(IFaqService faqService)
        {
            this.faqService = faqService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<FaqListItemDto> entries = await faqService.GetAllAsync();

            List<FaqListItemViewModel> model = entries
                .Select(f => new FaqListItemViewModel
                {
                    Id = f.Id,
                    Question = f.Question,
                    Answer = f.Answer
                })
                .ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new FaqCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(FaqCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            FaqCreateDto dto = new()
            {
                Question = model.Question,
                Answer = model.Answer
            };

            await faqService.CreateAsync(dto);

            TempData["SuccessMessage"] = "The FAQ entry has been created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!ModelState.IsValid || id <= 0)
            {
                return BadRequest("Invalid FAQ entry id.");
            }

            FaqEditDto? entry = await faqService.GetForEditAsync(id);

            if (entry == null)
            {
                return NotFound();
            }

            FaqEditViewModel model = new()
            {
                Id = entry.Id,
                Question = entry.Question,
                Answer = entry.Answer
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, FaqEditViewModel model)
        {
            if (id <= 0 || id != model.Id)
            {
                return BadRequest("Invalid FAQ entry id.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            FaqEditDto dto = new()
            {
                Id = model.Id,
                Question = model.Question,
                Answer = model.Answer
            };

            bool updated = await faqService.EditAsync(dto);

            if (!updated)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "The FAQ entry has been updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid || id <= 0)
            {
                return BadRequest("Invalid FAQ entry id.");
            }

            FaqDeleteDto? entry = await faqService.GetForDeleteAsync(id);

            if (entry == null)
            {
                return NotFound();
            }

            FaqDeleteViewModel model = new()
            {
                Id = entry.Id,
                Question = entry.Question
            };

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!ModelState.IsValid || id <= 0)
            {
                return BadRequest("Invalid FAQ entry id.");
            }

            bool deleted = await faqService.TryDeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "The FAQ entry has been deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
