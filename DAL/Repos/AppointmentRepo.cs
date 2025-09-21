using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace DAL.Repos
{
    internal class AppointmentRepo : Repo, IAppointmentRepo
    {
        public Appointment Create(Appointment obj)
        {
            db.Appointments.Add(obj);
            if (db.SaveChanges() > 0)
            {
                return obj;
            }
            return null;
        }

        public bool Delete(int id)
        {
            var app = Get(id);
            if (app == null) return false;
            db.Appointments.Remove(app);
            return db.SaveChanges() > 0;
        }

        public Appointment Get(int id)
        {
            var app = db.Appointments.Find(id);
            if (app != null)
            {
                return app;
            }
            return null;
        }

        public List<Appointment> GetAll()
        {
            return db.Appointments.Include("Doctor").Include("Patient").ToList();
        }

        public int GetAppointmentCountByDepartment(int departmentId)
        {
            var data = (from app in db.Appointments
                        join doc in db.Doctors on app.DoctorId equals doc.Id
                        where doc.DepartmentId == departmentId
                        select app).Count();
            return data;
        }

        public List<Appointment> GetByDate(DateTime date)
        {
            var apps = db.Appointments.Where(a => a.AppointmentDate.Date == date.Date).ToList();
            if (apps != null)
            {
                return apps;
            }
            return null;
        }

        public List<Appointment> GetByDoctor(int doctorId)
        {
            var data = db.Appointments.Where(a => a.DoctorId == doctorId).ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public List<Appointment> GetByPatient(int patientId)
        {
            var data = db.Appointments.Where(a => a.PatientId == patientId).ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public List<Appointment> GetByPaymentStatus(bool isPaid)
        {
            var data = db.Appointments.Where(a => a.IsPaid == isPaid).ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public List<Appointment> GetByStatus(string status)
        {
            var data = db.Appointments.Where(a => a.Status == status).ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public List<Appointment> GetPastAppointments(int patientId)
        {
            var data = db.Appointments.Where(a => a.PatientId == patientId && a.AppointmentDate < DateTime.Now).ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public int GetTotalAppointmentCount()
        {
            var data = db.Appointments.Count();
            return data;
        }

        public decimal GetTotalRevenue()
        {
            var data = db.Appointments.Where(a => a.IsPaid).Sum(a => a.AppointmentFee);
            return data;

        }

        public decimal GetTotalRevenueByDepartment(int departmentId)
        {
           var data = (from app in db.Appointments
                        join doc in db.Doctors on app.DoctorId equals doc.Id
                        where doc.DepartmentId == departmentId && app.IsPaid
                        select app.AppointmentFee).Sum();
            return data;
        }

        public List<Appointment> GetUpcomingAppointments(int patientId)
        {
            var data = db.Appointments.Where(a => a.PatientId == patientId && a.AppointmentDate >= DateTime.Now).ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public Appointment Update(Appointment obj)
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
