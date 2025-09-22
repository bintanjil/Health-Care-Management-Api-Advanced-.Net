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
    public class AdminService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Admin, AdminDto>().ReverseMap();
                cfg.CreateMap<AdminRegistrationDto, Admin>().ReverseMap();
                cfg.CreateMap<AdminUpdateDto, Admin>().ReverseMap();

            });
            return new Mapper(config);
        }
        public static List<AdminDto> GetAll()
        {
            var data = DataAccessFactory.AdminData().GetAll();
            return GetMapper().Map<List<AdminDto>>(data);
        }
        public static AdminDto Get(int id)
        {
            var data = DataAccessFactory.AdminData().Get(id);
            return GetMapper().Map<AdminDto>(data);
        }
        public static AdminDto Create(AdminRegistrationDto obj)
        {
            var emailCheck = DataAccessFactory.AdminRepo().GetAdminByEmail(obj.Email);
            if (emailCheck != null) return null;
            var data = GetMapper().Map<Admin>(obj);
            var res = DataAccessFactory.AdminData().Create(data);
            if(res != null)
            {
                EmailService.SendWelcomeEmail(res.Email, res.Name, "Admin");
                return GetMapper().Map<AdminDto>(res);
            }
            return null;
        }
        public static AdminDto Update(AdminDto obj)
        {
            var ex = DataAccessFactory.AdminData().Get(obj.Id);
            if (ex == null) return null;
            ex.Name = obj.Name;
            ex.Email = obj.Email;
            ex.Password = obj.Password;
            var res = DataAccessFactory.AdminData().Update(ex);
            return GetMapper().Map<AdminDto>(res);
        }
        public static bool Delete(int id)
        {
            return DataAccessFactory.AdminData().Delete(id);
        }
        public static AdminDto GetAdminByEmail(string email)
        {
            var data = DataAccessFactory.AdminRepo().GetAdminByEmail(email);
            return GetMapper().Map<AdminDto>(data);
        }

    }
}
