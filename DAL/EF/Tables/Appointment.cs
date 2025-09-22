using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Pending";
        [Required]
        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        [Required]
        [ForeignKey("Patient")]
        public int PatientId { get; set; }
        [Required]
        public decimal AppointmentFee { get; set; }
        [Required]
        public bool IsPaid { get; set; } = false;
        public DateTime Created { get; set; } = DateTime.Now;
        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patient { get; set; }
        


        }
}
