using System.Collections.Generic;
using raporlama_proje.DataAccessLayer;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.BusinessLogicLayer
{
    public class RaporTipiBLL
    {
        private RaporTipiDAL dal = new RaporTipiDAL();

        public List<RaporTipi> GetAll()
        {
            return dal.GetAll();
        }

        public RaporTipi GetById(int id)
        {
            return dal.GetById(id);
        }

        public void UpdateAktif(int id, bool aktif)
        {
            dal.UpdateAktif(id, aktif);
        }

        public void Add(RaporTipi raporTipi)
        {
            dal.Insert(raporTipi);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}
