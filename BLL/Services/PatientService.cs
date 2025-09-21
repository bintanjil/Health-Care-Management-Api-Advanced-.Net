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
            return GetMapper().Map<PatientDto>(res);
        }
        public static PatientDto Update(PatientDto obj)
        {
            var data = GetMapper().Map<Patient>(obj);
            var res = DataAccessFactory.PatientData().Update(data);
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
            if (obj.Age != null)
            {
                data = data.Where(p => p.Age == obj.Age).ToList();
            }
            return GetMapper().Map<List<PatientDto>>(data);
        }

    }
}
