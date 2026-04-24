using System;
using System.Collections.Generic;
using raporlama_proje.DataAccessLayer;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.BusinessLogicLayer
{
    public class HammaddeBLL
    {
        private HammaddeDAL dal = new HammaddeDAL();

        public List<Hammadde> GetAll()
        {
            return dal.GetAll();
        }

        public List<Hammadde> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            return dal.GetByDateRange(startDate, endDate);
        }

        public List<Hammadde> GetFiltered(string filterColumn, string filterValue)
        {
            return dal.GetFiltered(filterColumn, filterValue);
        }

        public void Add(Hammadde hammadde)
        {
            dal.Insert(hammadde);
        }

        public void Update(Hammadde hammadde)
        {
            dal.Update(hammadde);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}
