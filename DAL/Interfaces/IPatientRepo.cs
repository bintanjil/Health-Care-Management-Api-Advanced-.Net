using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IPatientRepo : IRepo<Patient, int, Patient>
    {
        Patient GetPatientByEmail(string email);
        int GetTotalPatientCount();
        List<Patient> SearchPatient(string name , string email);
    }
}
