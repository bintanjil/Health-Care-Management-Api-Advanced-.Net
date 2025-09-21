using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IDoctorRepo : IRepo<Doctor, int, Doctor>
    {
        Doctor GetDoctorByEmail(string email);
        List<Doctor> GetByDepartment(int departmentId);
        List<Doctor> SearchDoctors(string name, int? departmentId);
        List<Doctor> GetActiveDoctors();
        List<Doctor> GetByStatus(string status);
    }
}
