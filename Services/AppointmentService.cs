using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using HCAMiniProject.Data;
using HCAMiniProject.Models;

namespace HCAMiniProject.Services
{
    public class AppointmentService
    {
        private readonly HCAMiniEHRContext _context;

        public AppointmentService(HCAMiniEHRContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.LabOrders)
                .ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.LabOrders)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task CreateAppointmentAsync(Appointment appt)
        {
            // Requirement: Primary SQL procedure invoked from C#
            var pId = new SqlParameter("@PatientId", appt.PatientId);
            var date = new SqlParameter("@Date", appt.Date);
            var reason = new SqlParameter("@Reason", appt.Reason ?? "");
            var doctor = new SqlParameter("@DoctorName", appt.DoctorName ?? (object)DBNull.Value);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC [Healthcare].[sp_CreateAppointment] @PatientId, @Date, @Reason, @DoctorName", 
                pId, date, reason, doctor);
        }

        public async Task UpdateAppointmentAsync(Appointment appt)
        {
            _context.Entry(appt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAppointmentAsync(int id)
        {
            var appt = await _context.Appointments.FindAsync(id);
            if (appt != null)
            {
                _context.Appointments.Remove(appt);
                await _context.SaveChangesAsync();
            }
        }
    }
}
