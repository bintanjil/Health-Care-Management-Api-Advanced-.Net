using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IAppointmentRepo  : IRepo<Appointment, int, Appointment>
    {
        List<Appointment> GetByPatient(int patientId);
        List<Appointment> GetByDoctor(int doctorId);
        List<Appointment> GetByDate(DateTime date);
        List<Appointment> GetByStatus(string status);
        List<Appointment> GetUpcomingAppointments(int patientId);
        List<Appointment> GetPastAppointments(int patientId);
        List<Appointment> GetByPaymentStatus(bool isPaid);
        int GetTotalAppointmentCount();
        int GetAppointmentCountByDepartment(int departmentId);
        decimal GetTotalRevenue();
        decimal GetTotalRevenueByDepartment(int departmentId);
    }
}
