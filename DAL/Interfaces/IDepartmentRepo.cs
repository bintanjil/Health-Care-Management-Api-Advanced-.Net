using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IDepartmentRepo : IRepo<Department, int, Department>
    {
        Department GetByName(string name);
        List<Department> GetAllDepartmentsWithDoctors();
        List<Department> SearchDepartments(string name);
    }
}
