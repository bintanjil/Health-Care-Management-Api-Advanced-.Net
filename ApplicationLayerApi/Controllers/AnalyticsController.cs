using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ApplicationLayerApi.Controllers
{
    [RoutePrefix("api/analytics")]
    public class AnalyticsController : ApiController
    {
        [HttpGet]
        [Route("summary")]
        public HttpResponseMessage GetSummary()
        {
            try
            {
                var data = BLL.Services.AnalyticsService.GetAnalytics();
                if (data != null)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, data);
                }
                return Request.CreateResponse(HttpStatusCode.NotFound, new { Msg = "No data found" });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Msg = ex.Message });
            }
        }
        [HttpGet]
        [Route("totalPatients")]
        public HttpResponseMessage GetTotalPatients()
        {
            try
            {
                var data = BLL.Services.AnalyticsService.GetTotalPatients();
                return Request.CreateResponse(HttpStatusCode.OK, data);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Msg = ex.Message });
            }
        }
        [HttpGet]
        [Route("totalDoctors")]
        public HttpResponseMessage GetTotalDoctors()
        {
            try
            {
                var data = BLL.Services.AnalyticsService.GetTotalDoctors();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Msg = ex.Message });
            }
        }
        [HttpGet]
        [Route("totalAppointments")]
        public HttpResponseMessage GetTotalAppointments()
        {
            try
            {
                var data = BLL.Services.AnalyticsService.GetTotalAppointments();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Msg = ex.Message });
            }
        }
        [HttpGet]
        [Route("totalRevenue")]
        public HttpResponseMessage GetTotalRevenue()
        {
            try
            {
                var data = BLL.Services.AnalyticsService.GetTotalRevenue();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Msg = ex.Message });
            }
        }
        [HttpGet]
        [Route("activeDoctors")]
        public HttpResponseMessage GetActiveDoctors()
        {
            try
            {
                var data = BLL.Services.AnalyticsService.GetActiveDoctorsCount();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Msg = ex.Message });
            }
        }
        [HttpGet]
        [Route("appointmentStatus")]
        public HttpResponseMessage GetAppointmentStats()
        {
            try
            {
                var stats = new
                {
                    Pending = AnalyticsService.GetPendingAppointmentsCount(),
                    Completed = AnalyticsService.GetCompletedAppointmentsCount(),
                    Cancelled = AnalyticsService.GetCancelledAppointmentsCount()
                };
                return Request.CreateResponse(HttpStatusCode.OK, stats);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("revenue/by/Department/{departmentId}")]
        public HttpResponseMessage GetRevenueByDepartment(int departmentId)
        {
            try
            {
                var revenue = AnalyticsService.GetRevenueByDepartment(departmentId);
                return Request.CreateResponse(HttpStatusCode.OK, new { Revenue = revenue });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("revenue/by/doctor/{doctorId}")]
        public HttpResponseMessage GetRevenueByDoctor(int doctorId)
        {
            try
            {
                var revenue = AnalyticsService.GetRevenueByDoctor(doctorId);
                return Request.CreateResponse(HttpStatusCode.OK, new { Revenue = revenue });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
