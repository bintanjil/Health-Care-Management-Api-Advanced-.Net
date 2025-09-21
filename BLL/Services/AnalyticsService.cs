using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class AnalyticsService
    {
        public static int GetTotalPatients()
        {
            return DataAccessFactory.PatientData().GetAll().Count;
        }
        public static int GetTotalDoctors()
        {
            return DataAccessFactory.DoctorData().GetAll().Count;
        }
        public static int GetTotalAppointments()
        {
            return DataAccessFactory.AppointmentData().GetAll().Count;
        }
        public static int GetTotalDepartments()
        {
            return DataAccessFactory.DepartmentData().GetAll().Count;
        }
        public static int GetTotalPayments()
        {
            return DataAccessFactory.PaymentData().GetAll().Count;
        }
        public static decimal GetTotalRevenue()
        {
            var payments = DataAccessFactory.PaymentData().GetAll();
            return payments.Sum(p => p.Amount);
        }
        public static decimal GetTotalPendingPayments()
        {
            var payments = DataAccessFactory.PaymentData().GetAll();
            return payments.Where(p => p.Status.ToLower() == "pending").Sum(p => p.Amount);
        }
        public static decimal GetTotalCompletedPayments()
        {
            var payments = DataAccessFactory.PaymentData().GetAll();
            return payments.Where(p => p.Status.ToLower() == "completed").Sum(p => p.Amount);
        }
        public static int GetActiveDoctorsCount()
        {
            var doctors = DataAccessFactory.DoctorData().GetAll();
            return doctors.Count(d => d.Status == "Active");
        }
        public static int GetInactiveDoctorsCount()
        {
            var doctors = DataAccessFactory.DoctorData().GetAll();
            return doctors.Count(d => d.Status == "Inactive");
        }
        public int GetDoctorCountByDepartment(int departmentId)
        {
            var doctors = DataAccessFactory.DoctorData().GetAll();
            return doctors.Count(d => d.DepartmentId == departmentId);
        }
        public int GetAppointmentCountByDoctor(int doctorId)
        {
            var appointments = DataAccessFactory.AppointmentData().GetAll();
            return appointments.Count(a => a.DoctorId == doctorId);
        }
        public int GetAppointmentCountByDepartment(int departmentId)
        {
            var appointments = DataAccessFactory.AppointmentData().GetAll();
            var doctors = DataAccessFactory.DoctorData().GetAll().Where(d => d.DepartmentId == departmentId).Select(d => d.Id).ToList();
            return appointments.Count(a => doctors.Contains(a.DoctorId));
        }
        public static decimal GetRevenueByDepartment(int departmentId)
        {
            var appointments = DataAccessFactory.AppointmentData().GetAll();
            var doctors = DataAccessFactory.DoctorData().GetAll().Where(d => d.DepartmentId == departmentId).Select(d => d.Id).ToList();
            var payments = DataAccessFactory.PaymentData().GetAll().Where(p => appointments.Any(a => a.Id == p.AppointmentId && doctors.Contains(a.DoctorId)));
            return payments.Sum(p => p.Amount);
        }
        public static decimal GetRevenueByDoctor(int doctorId)
        {
            var appointments = DataAccessFactory.AppointmentData().GetAll().Where(a => a.DoctorId == doctorId).Select(a => a.Id).ToList();
            var payments = DataAccessFactory.PaymentData().GetAll().Where(p => appointments.Contains(p.AppointmentId));
            return payments.Sum(p => p.Amount);
        }
        public static int GetPendingAppointmentsCount()
        {
            var appointments = DataAccessFactory.AppointmentData().GetAll();
            return appointments.Count(a => a.Status.ToLower() == "pending");
        }
        public static int GetCompletedAppointmentsCount()
        {
            var appointments = DataAccessFactory.AppointmentData().GetAll();
            return appointments.Count(a => a.Status.ToLower() == "completed");
        }
        public static int GetCancelledAppointmentsCount()
        {
            var appointments = DataAccessFactory.AppointmentData().GetAll();
            return appointments.Count(a => a.Status.ToLower() == "cancelled");
        }



        public static AnalyticsDto GetAnalytics()
        {
            var analytics = new AnalyticsDto
            {
                TotalPatients = GetTotalPatients(),
                TotalDoctors = GetTotalDoctors(),
                TotalAppointments = GetTotalAppointments(),
                TotalRevenue = GetTotalRevenue(),
                ActiveDoctors = GetActiveDoctorsCount(),
                InactiveDoctors = GetInactiveDoctorsCount(),
                PendingAppointments = GetPendingAppointmentsCount(),
                CompletedAppointments = GetCompletedAppointmentsCount(),
                CancelledAppointments = GetCancelledAppointmentsCount(),


            };
            return analytics;
        }
        
    }
}
