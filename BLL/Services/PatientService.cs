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
    public class PatientService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Patient, DTOs.PatientDto>().ReverseMap();
                cfg.CreateMap<PatientRegistrationDto, Patient>().ReverseMap();
                cfg.CreateMap<PatientUpdateDto, Patient>().ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<DTOs.PatientDto> GetAll()
        {
            var data = DataAccessFactory.PatientData().GetAll();
            return GetMapper().Map<List<PatientDto>>(data);
        }
        public static PatientDto Get(int id)
        {
            var data = DataAccessFactory.PatientData().Get(id);
            return GetMapper().Map<PatientDto>(data);
        }
        public static PatientDto Create(PatientRegistrationDto obj)
        {
            var data = GetMapper().Map<Patient>(obj);
            var res = DataAccessFactory.PatientData().Create(data);
            if(res != null)
            {
                EmailService.SendWelcomeEmail(res.Email, res.Name, "Patient");
                return GetMapper().Map<PatientDto>(res);
            }
            return null;
        }
        public static PatientDto Update(PatientUpdateDto obj)
        {
            var ex = DataAccessFactory.PatientData().Get(obj.Id);
            if (ex == null) return null;   

            ex.Name = obj.Name;
            ex.Email = obj.Email;
            ex.Password = obj.Password;

            var res = DataAccessFactory.PatientData().Update(ex);
            return GetMapper().Map<PatientDto>(res);
        }
        public static bool Delete(int id)
        {
            return DataAccessFactory.PatientData().Delete(id);
        }
        public static PatientDto GetPatientByEmail(string email)
        {
            var data = DataAccessFactory.PatientRepo().GetPatientByEmail(email);
            return GetMapper().Map<PatientDto>(data);
        }
        public static List<PatientDto> SearchPatients(PatientSearchDto obj)
        {
            var data = DataAccessFactory.PatientData().GetAll();
            if (!string.IsNullOrEmpty(obj.Name))
            {
                data = data.Where(p => p.Name.ToLower().Contains(obj.Name.ToLower())).ToList();
            }
            if (!string.IsNullOrEmpty(obj.Email))
            {
                data = data.Where(p => p.Email.ToLower().Contains(obj.Email.ToLower())).ToList();
            }
            return GetMapper().Map<List<PatientDto>>(data);
        }

    }
}
