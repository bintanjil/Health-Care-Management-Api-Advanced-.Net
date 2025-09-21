using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Degree { get; set; }
        public decimal AppointmentFee { get; set; }
        public int DepartmentId { get; set; }
        public string Status { get; set; }
        public string DepartmentName { get; set; }
        public int TotalAppointments { get; set; }

    }
}
