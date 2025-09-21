using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class DepartmentRepo : Repo, IDepartmentRepo
    {
        public Department Create(Department obj)
        {
            db.Departments.Add(obj);
            if (db.SaveChanges() > 0)
            {
                return obj;
            }
            return null;
        }

        public bool Delete(int id)
        {
            var ex = Get(id);
           if (ex == null) return false;
            db.Departments.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public Department Get(int id)
        {
            return db.Departments.Find(id);
        }

        public List<Department> GetAll()
        {
            var data = db.Departments.ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public List<Department> GetAllDepartmentsWithDoctors()
        {
            var data = db.Departments.Include("Doctors").ToList();
            if (data != null)
            {
                return data;
            }
            return null;
        }

       

        public Department GetByName(string name)
        {
            var data = db.Departments.FirstOrDefault(d => d.Name == name);
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public List<Department> SearchDepartments(string name)
        {
            var data = (from dep in db.Departments
                        where dep.Name.Contains(name)
                        select dep).ToList();
            if (data.Count > 0)
            {
                return data;

            }
            return null;
        }

        public Department Update(Department obj)
        {
            var ex = Get(obj.Id);
            if (ex == null) return null;
            db.Entry(ex).CurrentValues.SetValues(obj);
            if (db.SaveChanges() > 0)
            {
                return obj;
            }
            return null;
        }
    }
}
