using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IPaymentRepo : IRepo<Payment, int, Payment>
    {
        List<Payment> GetPaymentsByPatient(int patientId);
        List<Payment> GetPaymentByStatus(string status);

        decimal GetTotalPaymentsByPatient(int patientId);
        decimal GetTotalRevenueByDepartment(int departmentId);
    }
}
