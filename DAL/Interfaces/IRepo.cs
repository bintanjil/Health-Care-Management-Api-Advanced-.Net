using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepo<CLASS , ID , RET>
    {
        RET Create(CLASS obj);
        RET Get(ID id);
        List<CLASS> GetAll();
        RET Update(CLASS obj);
        bool Delete(ID id);
       
    }
}
