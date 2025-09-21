using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IRepo<Patient, int, Patient> PatientData()
        {
            return new Repos.PatientRepo();
        }
        public static IRepo<Doctor, int, Doctor> DoctorData()
        {
            return new Repos.DoctorRepo();
        }
        public static IRepo<Admin, int, Admin> AdminData()
        {
            return new Repos.AdminRepo();
        }
        public static IRepo<Department, int, Department> DepartmentData()
        {
            return new Repos.DepartmentRepo();
        }
        public static IRepo<Appointment, int, Appointment> AppointmentData()
        {
            return new Repos.AppointmentRepo();
        }
        public static IRepo<Payment, int, Payment> PaymentData()
        {
            return new Repos.PaymentRepo();
        }
        public static IAdminRepo AdminRepo()
        {
            return new Repos.AdminRepo();
        }
        public static IPatientRepo PatientRepo()
        {
            return new Repos.PatientRepo();
        }
        public static IDoctorRepo DoctorRepo()
        {
            return new Repos.DoctorRepo();
        }
        public static IAppointmentRepo AppointmentRepo()
        {
            return new Repos.AppointmentRepo();
        }
        public static IDepartmentRepo DepartmentRepo()
        {
            return new Repos.DepartmentRepo();
        }
        public static IPaymentRepo PaymentRepo()
        {
            return new Repos.PaymentRepo();
        }

    }
}
