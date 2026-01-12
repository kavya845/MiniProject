using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HCAMiniProject.Models;
using HCAMiniProject.Services;

namespace HCAMiniProject.Pages.Patients
{
    public class CreateModel : PageModel
    {
        private readonly PatientService _service;

        public CreateModel(PatientService service)
        {
            _service = service;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Patient Patient { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _service.CreatePatientAsync(Patient);

            return RedirectToPage("./Index");
        }
    }
}
