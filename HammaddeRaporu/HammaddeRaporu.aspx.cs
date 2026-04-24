using System;
using System.Collections.Generic;
using System.Web.UI;
using raporlama_proje.EntityLayer;

namespace raporlama_proje
{
    public partial class HammaddeRaporu : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtBaslangicTarihi.Text = DateTime.Now.AddDays(-30).ToString("dd.MM.yyyy HH:mm");
                txtBitisTarihi.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                LoadData();
            }
        }

        protected void btnFiltrele_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            // Mock data
            var list = new List<object>
            {
                new { Id = 1, Tarih = DateTime.Now, Kodu = "H001", Adi = "Wheat", TalepKg = 1000.00, VerilenKg = 998.50, HataKg = 1.50, Sure = 15 },
                new { Id = 2, Tarih = DateTime.Now.AddDays(-1), Kodu = "H002", Adi = "Maize", TalepKg = 2000.00, VerilenKg = 2005.00, HataKg = -5.00, Sure = 25 }
            };
            gvHammadde.DataSource = list;
            gvHammadde.DataBind();
        }

        protected void btnExcelExport_Click(object sender, EventArgs e) { }
        protected void gvHammadde_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e) { }
    }
}
