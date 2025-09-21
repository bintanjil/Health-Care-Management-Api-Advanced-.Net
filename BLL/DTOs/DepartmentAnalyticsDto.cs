using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class DepartmentAnalyticsDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DoctorCount { get; set; }
        public int TotalAppointments { get; set; }
        public decimal TotalRevenue { get; set; }

    }
}
