using Microsoft.AspNetCore.Mvc.RazorPages;
using HCAMiniProject.Models;
using HCAMiniProject.Services;

namespace HCAMiniProject.Pages.Appointments
{
    public class IndexModel : PageModel
    {
        private readonly AppointmentService _service;

        public IndexModel(AppointmentService service)
        {
            _service = service;
        }

        public IList<Appointment> Appointments { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Appointments = await _service.GetAppointmentsAsync();
        }
    }
}
