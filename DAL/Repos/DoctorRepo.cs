using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class DoctorRepo : Repo, IDoctorRepo
    {
        public Doctor Create(Doctor obj)
        {
            db.Doctors.Add(obj);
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
            db.Doctors.Remove(ex);
            return db.SaveChanges() > 0;
        }
        public List<Doctor> GetAll()
        {
           return db.Doctors.ToList();
        }
        public Doctor Get(int id)
        {
            return db.Doctors.Find(id);
        }
        public Doctor Update(Doctor obj)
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

        public Doctor GetDoctorByEmail(string email)
        {
            var doc = db.Doctors.FirstOrDefault(d => d.Email == email);
            if (doc != null)
            {
                return doc;
            }
            return null;
        }

        public List<Doctor> GetByDepartment(int departmentId)
        {
            var data = (from doc in db.Doctors
                        where doc.DepartmentId == departmentId
                        select doc).ToList();
            if (data.Count > 0)
            {
                return data;
            }
            return null;
        }

        public List<Doctor> SearchDoctors(string name, int? departmentId)
        {
            var data = (from doc in db.Doctors
                       where (string.IsNullOrEmpty(name) || doc.Name.Contains(name)) &&
                             (!departmentId.HasValue || doc.DepartmentId == departmentId.Value)
                       select doc).ToList();
            if(data.Count > 0)
            {
                return data;
            }
            return null;


        }

        public List<Doctor> GetActiveDoctors()
        {
            var data = (from doc in db.Doctors
                        where doc.Status == "Active"
                        select doc).ToList();
            if (data.Count > 0)
            {
                return data;
            }
            return null;
        }

        public List<Doctor> GetByStatus(string status)
        {
           var data = (from doc in db.Doctors
                        where doc.Status == status
                        select doc).ToList();
            if (data.Count > 0)
            {
                return data;
            }
            return null;
        }
    }
}
