using AutoMapper;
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
    public class AppointmentService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Appointment, AppointmentDto>().ReverseMap();
                cfg.CreateMap<CreateAppointmentDto, Appointment>();
            });
            return new Mapper(config);
        }
        public static List<AppointmentDto> GetAll()
        {
            var data = DataAccessFactory.AppointmentData().GetAll();
            var patients = DataAccessFactory.PatientData().GetAll();
            var doctors = DataAccessFactory.DoctorData().GetAll();
            return data.Join(patients, a => a.PatientId, p => p.Id, (a, p) => new { a, p })
                       .Join(doctors, ap => ap.a.DoctorId, d => d.Id, (ap, d) => new AppointmentDto
                       {
                           Id = ap.a.Id,
                           PatientId = ap.a.PatientId,
                           DoctorId = ap.a.DoctorId,
                           AppointmentDate = ap.a.AppointmentDate,
                           Status = ap.a.Status,
                           PatientName = ap.p.Name,
                           DoctorName = d.Name
                       }).ToList();
        }
        public static AppointmentDto Get(int id)
        {
            var data = DataAccessFactory.AppointmentData().Get(id);
            if (data == null) return null;
            var patient = DataAccessFactory.PatientData().Get(data.PatientId);
            var doctor = DataAccessFactory.DoctorData().Get(data.DoctorId);
            var dto = GetMapper().Map<AppointmentDto>(data);
            dto.PatientName = patient?.Name;
            dto.DoctorName = doctor?.Name;
            return dto;
        }
        public static AppointmentDto Create(CreateAppointmentDto obj)
        {
            var doctor = DataAccessFactory.DoctorData().Get(obj.DoctorId);
            if (doctor == null) return null;

            var patient = DataAccessFactory.PatientData().Get(obj.PatientId);
            if (patient == null) return null; 

            var appointment = new Appointment
            {
                PatientId = obj.PatientId,
                DoctorId = obj.DoctorId,
                AppointmentDate = obj.AppointmentDate,
                Status = "Pending",
                AppointmentFee = doctor.AppointmentFee,
                IsPaid = false,

            };

            var res = DataAccessFactory.AppointmentData().Create(appointment);
            return GetMapper().Map<AppointmentDto>(res);
        }

        public static AppointmentDto Update(AppointmentDto obj)
        {
            var data = GetMapper().Map<Appointment>(obj);
            var res = DataAccessFactory.AppointmentData().Update(data);
            return GetMapper().Map<AppointmentDto>(res);
        }
        public static bool Delete(int id)
        {
            return DataAccessFactory.AppointmentData().Delete(id);
        }
        public static bool UpdateAppointmentStatus(int id, string status)
        {
            var appointment = DataAccessFactory.AppointmentData().Get(id);
            if (appointment == null) return false;
            appointment.Status = status;
            var res = DataAccessFactory.AppointmentData().Update(appointment);
            return res != null;
        }
        public static List<AppointmentDto> GetAppointmentsByPatient(int patientId)
        {
            var data = DataAccessFactory.AppointmentData().GetAll().Where(a => a.PatientId == patientId).ToList();
            var res = (from a in data
                       join d in DataAccessFactory.DoctorData().GetAll() on a.DoctorId equals d.Id
                       select new AppointmentDto
                       {
                           Id = a.Id,
                           PatientId = a.PatientId,
                           PatientName = DataAccessFactory.PatientData().Get(a.PatientId).Name,
                           DoctorId = a.DoctorId,
                           AppointmentDate = a.AppointmentDate,
                           Status = a.Status,
                           DoctorName = d.Name
                       }).ToList();
            if (res != null) { 
                return res;

            }
            return null;
        }
        public static List<AppointmentDto> GetAppointmentsByDoctor(int doctorId)
        {
            var data = DataAccessFactory.AppointmentRepo().GetByDoctor(doctorId);
            var patients = DataAccessFactory.PatientData().GetAll();
            var res = (from a in data
                       join p in patients on a.PatientId equals p.Id
                       select new AppointmentDto
                       {
                           Id = a.Id,
                           PatientId = a.PatientId,
                           DoctorId = a.DoctorId,
                           DoctorName = DataAccessFactory.DoctorData().Get(a.DoctorId).Name,
                           AppointmentDate = a.AppointmentDate,
                           Status = a.Status,
                           PatientName = p.Name
                       }).ToList();
            if (res != null)
            {
                return res;
            }
            return null;
        }
        public static AppointmentDto UpdateAppointmentStatus(AppointmentStatusDto obj)
        {
            var data = DataAccessFactory.AppointmentData().Get(obj.AppointmentId);
            if (data == null) return null;
            data.Status = obj.Status;
            var res = DataAccessFactory.AppointmentData().Update(data);
            return GetMapper().Map<AppointmentDto>(res);
        }

    }
}
