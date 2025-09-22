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
    public class DoctorService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Doctor, DoctorDto>().ReverseMap();
                cfg.CreateMap<DoctorRegistrationDto, Doctor>().ReverseMap();
                cfg.CreateMap<DoctorDto, DoctorAppointmentDto>().ReverseMap();
                cfg.CreateMap<Appointment, AppointmentDto>().ReverseMap();
                cfg.CreateMap<DoctorSearchDto, Doctor>().ReverseMap();
                cfg.CreateMap<DoctorStatusDto, Doctor>().ReverseMap();
                cfg.CreateMap<DoctorUpdateDto, Doctor>().ReverseMap();

            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static List<DoctorDto> GetAll()
        {
            var data = DataAccessFactory.DoctorData().GetAll();
            var mapper = GetMapper();
            return mapper.Map<List<DoctorDto>>(data);
        }
        public static DoctorDto Get(int id)
        {
            var data = DataAccessFactory.DoctorData().Get(id);
            var mapper = GetMapper();
            return mapper.Map<DoctorDto>(data);
        }
        public static DoctorDto Create(DoctorRegistrationDto obj)
        {
            var emailCheck = DataAccessFactory.DoctorRepo().GetDoctorByEmail(obj.Email);
            if (emailCheck != null) return null;
            var data = GetMapper().Map<Doctor>(obj);
            var res = DataAccessFactory.DoctorData().Create(data);
            if(res != null)
            {
                EmailService.SendWelcomeEmail(res.Email, res.Name, "Doctor");
                return GetMapper().Map<DoctorDto>(res);
            }
            return null;
        }
        public static DoctorDto Update(DoctorDto obj)
        {
            var ex = DataAccessFactory.DoctorData().Get(obj.Id);
            if (ex == null) return null;
            ex.Name = obj.Name;
            ex.Email = obj.Email;
            var res = DataAccessFactory.DoctorData().Update(ex);
            return GetMapper().Map<DoctorDto>(res);

        }
        public static bool Delete(int id)
        {
            return DataAccessFactory.DoctorData().Delete(id);
        }
        public static List<DoctorDto> SearchDoctors(DoctorSearchDto obj)
        {
            var data = DataAccessFactory.DoctorData().GetAll();
            if(!string.IsNullOrEmpty(obj.Name))
            {
                data = data.Where(d => d.Name.ToLower().Contains(obj.Name.ToLower())).ToList();
            }
            if(obj.DepartmentId != null)
            {
                data = data.Where(d => d.DepartmentId == obj.DepartmentId).ToList();
            }
            if(!string.IsNullOrEmpty(obj.Email))
            {
                data = data.Where(d => d.Email.ToLower().Contains(obj.Email.ToLower())).ToList();
            }
            return GetMapper().Map<List<DoctorDto>>(data);


        }
        public static DoctorDto UpdateDoctorStatus(DoctorStatusDto obj)
        {
            var data = DataAccessFactory.DoctorData().Get(obj.Id);
            if (data == null) return null;
            data.Status = obj.Status;
            var res = DataAccessFactory.DoctorData().Update(data);
            if (res == null) return null;
            return GetMapper().Map<DoctorDto>(res);
        }
        public static DoctorDto GetByEmail(string email)
        {
            var data = DataAccessFactory.DoctorRepo().GetDoctorByEmail(email);
            return GetMapper().Map<DoctorDto>(data);
        }
        public static List<DoctorDto> GetByDepartment(int departmentId)
        {
            var data = DataAccessFactory.DoctorRepo().GetByDepartment(departmentId);
            return GetMapper().Map<List<DoctorDto>>(data);
        }
        public static int GetTotalDoctorCount()
        {
            return DataAccessFactory.DoctorData().GetAll().Count;
        }
        public static int GetDoctorCountByDepartment(int departmentId)
        {
            var data = DataAccessFactory.DoctorData().GetAll().Where(d => d.DepartmentId == departmentId).ToList();
            return data.Count;
        }
        public static List<DoctorAppointmentDto> GetDoctorAppointments(int doctorId)
        {
          var data = DataAccessFactory.DoctorData().Get(doctorId);
            if (data == null) return null;
            var mapper = GetMapper();
            var doctorDto = mapper.Map<DoctorAppointmentDto>(data);
            var appointments = DataAccessFactory.AppointmentData().GetAll().Where(a => a.DoctorId == doctorId).ToList();
            doctorDto.Appointments = mapper.Map<List<AppointmentDto>>(appointments);
            return new List<DoctorAppointmentDto> { doctorDto };
        }



    }
   
}
