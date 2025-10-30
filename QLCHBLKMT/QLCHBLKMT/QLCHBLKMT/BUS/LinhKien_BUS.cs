using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;
using System.Data;

namespace BUS
{
  public  class LinhKien_BUS
    {
        KetNoiDatabase c = new KetNoiDatabase();
        LinhKien_DAL bus = new LinhKien_DAL();
        
        public DataTable GetData(string Condition)
        {
            return bus.GetData(Condition);
        }
        public DataTable PhatSinhMa(string condition)
        {
            return bus.PhatSinMa(condition);
        }
        
        public DataTable GetSearch(string Condition)
        {
            return bus.GetSearch(Condition);
        }
        
        public void AddData(LinhKien ex)
        {
            bus.AddData(ex);
        }
        public void EditData(LinhKien ex)
        {
            bus.EditData(ex);
        }
        public void DeleteData(LinhKien ex)
        {
            bus.DeleteData(ex);
        }

       

        public DataRow GetThongTinLK(string maLK)
        {
            return bus.GetThongTinLK(maLK);
        }
    }
}
