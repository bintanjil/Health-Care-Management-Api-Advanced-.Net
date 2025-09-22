using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class DoctorAppointmentDto : DoctorDto
    {
        public List<AppointmentDto> Appointments { get; set; }
        public DoctorAppointmentDto()
        {
            Appointments = new List<AppointmentDto>();
        }
    }
}
