using System;
using System.Collections.Generic;
using raporlama_proje.DataAccessLayer;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.BusinessLogicLayer
{
    public class UretimBLL
    {
        private UretimDAL dal = new UretimDAL();

        public List<Uretim> GetAll()
        {
            return dal.GetAll();
        }

        public List<Uretim> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            return dal.GetByDateRange(startDate, endDate);
        }

        public List<Uretim> GetFiltered(string filterColumn, string filterValue)
        {
            return dal.GetFiltered(filterColumn, filterValue);
        }

        public void Add(Uretim uretim)
        {
            dal.Insert(uretim);
        }

        public void Update(Uretim uretim)
        {
            dal.Update(uretim);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}
