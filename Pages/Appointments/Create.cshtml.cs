using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using HCAMiniProject.Models;
using HCAMiniProject.Services;

namespace HCAMiniProject.Pages.Appointments
{
    public class CreateModel : PageModel
    {
        private readonly AppointmentService _apptService;
        private readonly PatientService _patientService;

        public CreateModel(AppointmentService apptService, PatientService patientService)
        {
            _apptService = apptService;
            _patientService = patientService;
        }

        public SelectList PatientOptions { get; set; }

        public async Task<IActionResult> OnGet()
        {
            var patients = await _patientService.GetPatientsAsync();
            PatientOptions = new SelectList(patients, "Id", "Name");
            return Page();
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            // ModelState might be invalid due to Patient navigation property being null, so we ignore it or handle it.
            // We only need PatientId.
            ModelState.Remove("Appointment.Patient");

            if (!ModelState.IsValid)
            {
                var patients = await _patientService.GetPatientsAsync();
                PatientOptions = new SelectList(patients, "Id", "Name");
                return Page();
            }

            // Calls the SP via service
            await _apptService.CreateAppointmentAsync(Appointment);

            return RedirectToPage("./Index");
        }
    }
}
