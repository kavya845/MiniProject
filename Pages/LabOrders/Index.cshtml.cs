using Microsoft.AspNetCore.Mvc.RazorPages;
using HCAMiniProject.Models;
using HCAMiniProject.Services;

namespace HCAMiniProject.Pages.LabOrders
{
    public class IndexModel : PageModel
    {
        private readonly LabOrderService _service;

        public IndexModel(LabOrderService service)
        {
            _service = service;
        }

        public IList<LabOrder> LabOrders { get; set; } = default!;

        public async Task OnGetAsync()
        {
            LabOrders = await _service.GetLabOrdersAsync();
        }
    }
}
