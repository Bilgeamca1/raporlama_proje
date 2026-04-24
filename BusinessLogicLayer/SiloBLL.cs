using System.Collections.Generic;
using raporlama_proje.DataAccessLayer;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.BusinessLogicLayer
{
    public class SiloBLL
    {
        private SiloDAL dal = new SiloDAL();

        public List<Silo> GetAll()
        {
            return dal.GetAll();
        }

        public Silo GetById(int id)
        {
            return dal.GetById(id);
        }

        public void Add(Silo silo)
        {
            dal.Insert(silo);
        }

        public void Update(Silo silo)
        {
            dal.Update(silo);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }

        public int GetCount()
        {
            return dal.GetCount();
        }
    }
}
