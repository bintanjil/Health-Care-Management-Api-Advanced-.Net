using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class AdminRepo : Repo , IAdminRepo
    { 
        public Admin Create(Admin obj)
        {
            db.Admins.Add(obj);
            if (db.SaveChanges() > 0)
            {
                return obj;
            }
            return null;
        }
        public bool Delete(int id)
        {
            var ex = db.Admins.Find(id);
            db.Admins.Remove(ex);
            if(ex == null) return false;
            return db.SaveChanges() > 0;
        }
        public List<Admin> GetAll()
        {
           return db.Admins.ToList();
        }
        public Admin Get(int id)
        {
            return db.Admins.Find(id);
        }
        public Admin Update(Admin obj)
        {
            var ex = db.Admins.Find(obj.Id);
            if (ex == null) return null;
            db.Entry(ex).CurrentValues.SetValues(obj);
            if (db.SaveChanges() > 0)
            {
                return obj;
            }
            return null;
        }

        public Admin GetAdminByEmail(string email)
        {
            var admin = db.Admins.FirstOrDefault(a => a.Email == email);
            if(admin != null)
            {
                return admin;
            }
            return null;
        }
    }
}
