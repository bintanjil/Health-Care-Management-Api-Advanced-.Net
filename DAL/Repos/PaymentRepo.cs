using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class PaymentRepo : Repo, IPaymentRepo
    {
        public Payment Create(Payment obj)
        {
            db.Payments.Add(obj);
            if (db.SaveChanges() > 0)
            {
                return obj;
            }
            return null;
        }

        public bool Delete(int id)
        {
            var ex = Get(id);
            if (ex == null) return false;
            db.Payments.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public Payment Get(int id)
        {
            return db.Payments.Find(id);
        }

        public List<Payment> GetAll()
        {
            var data = db.Payments.ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public List<Payment> GetPaymentByStatus(string status)
        {
            var data = (from pay in db.Payments
                        where pay.Status == status
                        select pay).ToList();
            if (data.Count > 0)
            {
                return data;
            }
            return null;
        }

        public List<Payment> GetPaymentsByPatient(int patientId)
        {
            var data = (from pay in db.Payments
                        join app in db.Appointments on pay.AppointmentId equals app.Id
                        where app.PatientId == patientId
                        select pay).ToList();
            if (data.Count > 0)
            {
                return data;
            }
            return null;
        }

        public decimal GetTotalPaymentsByPatient(int patientId)
        {
            var data = (from pay in db.Payments
                        join app in db.Appointments on pay.AppointmentId equals app.Id
                        where app.PatientId == patientId
                        select pay.Amount).Sum();
            return (decimal)data;

        }

        public decimal GetTotalRevenueByDepartment(int departmentId)
        {
            var data = (from pay in db.Payments
                        join app in db.Appointments on pay.AppointmentId equals app.Id
                        join doc in db.Doctors on app.DoctorId equals doc.Id
                        where doc.DepartmentId == departmentId && pay.Status == "Completed"
                        select pay.Amount).Sum();
            return (decimal)data;
        }

        public Payment Update(Payment obj)
        {
            var ex = Get(obj.Id);
            if (ex == null) return null;
            db.Entry(ex).CurrentValues.SetValues(obj);
            if (db.SaveChanges() > 0)
            {
                return obj;
            }
            return null;
        }
        }
}
