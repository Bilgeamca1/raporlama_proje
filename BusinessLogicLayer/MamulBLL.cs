using System;
using System.Collections.Generic;
using raporlama_proje.DataAccessLayer;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.BusinessLogicLayer
{
    public class MamulBLL
    {
        private MamulDAL dal = new MamulDAL();

        public List<Mamul> GetAll()
        {
            return dal.GetAll();
        }

        public List<Mamul> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            return dal.GetByDateRange(startDate, endDate);
        }

        public List<Mamul> GetFiltered(string filterColumn, string filterValue)
        {
            return dal.GetFiltered(filterColumn, filterValue);
        }

        public void Add(Mamul mamul)
        {
            dal.Insert(mamul);
        }

        public void Update(Mamul mamul)
        {
            dal.Update(mamul);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}
