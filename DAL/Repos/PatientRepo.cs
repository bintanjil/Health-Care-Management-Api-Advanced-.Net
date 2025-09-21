using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class PatientRepo : Repo, IPatientRepo,IRepo<Patient, int, Patient>
    {
        public Patient Create(Patient obj)
        {
            db.Patients.Add(obj);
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
            db.Patients.Remove(ex);
            return db.SaveChanges() > 0;

        }

        public List<Patient> GetAll()
        {
           return db.Patients.ToList();
        }

        public Patient Get(int id)
        {
            return db.Patients.Find(id);
        }

        public Patient Update(Patient obj)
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

        public Patient GetPatientByEmail(string email)
        {
            var data = db.Patients.FirstOrDefault(p => p.Email == email);
            if (data != null)
            {
                return data;
            }
            return null;
        }

        public int GetTotalPatientCount()
        {
            return db.Patients.Count();
        }

        public List<Patient> SearchPatient(string name, string email)
        {
            var data = (from p in db.Patients
                       where (string.IsNullOrEmpty(name) || p.Name.Contains(name)) &&
                             (string.IsNullOrEmpty(email) || p.Email.Contains(email))
                       select p).ToList();
            if (data.Count > 0)
            {
                return data;
            }
            return null;
        }
    }
}
