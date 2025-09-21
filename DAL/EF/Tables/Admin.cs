using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Core.Mapping;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        [Column(TypeName = "varchar")]
        public string Name { get; set; }
        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar")]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [StringLength(15)]
        public string Password { get; set; }
    }
}
