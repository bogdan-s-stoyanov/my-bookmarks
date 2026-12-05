using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBookmarks.Services.Contracts;
using MyBookmarks.Services.DTOs.Faq;
using MyBookmarks.ViewModels.Faq;

namespace MyBookmarks.Controllers
{
    public class FaqController : Controller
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
    }
}
