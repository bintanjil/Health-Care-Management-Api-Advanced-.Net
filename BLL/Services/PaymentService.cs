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
    public class PaymentService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Payment, PaymentDto>().ReverseMap();
                cfg.CreateMap<MakePaymentDto, Payment>().ReverseMap();
            });
            return new Mapper(config);
        }
        public static List<PaymentDto> GetAll()
        {
            var data = DataAccessFactory.PaymentData().GetAll();
            return GetMapper().Map<List<PaymentDto>>(data);
        }
        public static PaymentDto Get(int id)
        {
            var data = DataAccessFactory.PaymentData().Get(id);
            return GetMapper().Map<PaymentDto>(data);
        }
        public static PaymentDto Create(MakePaymentDto obj)
        {
          var data = DataAccessFactory.AppointmentData().Get(obj.AppointmentId);
           
          if (data == null) return null;
          var payment = new Payment
            {
                AppointmentId = obj.AppointmentId,
                Amount = obj.Amount,
                PaymentDate = DateTime.Now,
                Status = "Completed",
                PaymentMethod = obj.PaymentMethod

          };
            var res = DataAccessFactory.PaymentData().Create(payment);
            if(res != null)
            {
                data.IsPaid = true;
                DataAccessFactory.AppointmentData().Update(data);
                EmailService.SendPaymentEmail(data.Patient.Email,data.Patient.Name,data.AppointmentFee,DateTime.Now);
            }
            return GetMapper().Map<PaymentDto>(res);
        }
        public static PaymentDto Update(PaymentDto obj)
        {
            var data = GetMapper().Map<Payment>(obj);
            var res = DataAccessFactory.PaymentData().Update(data);
            return GetMapper().Map<PaymentDto>(res);
        }
        public static bool Delete(int id)
        {
            return DataAccessFactory.PaymentData().Delete(id);
        }
        


    }
}
