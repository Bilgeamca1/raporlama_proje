using System;
using System.Collections.Generic;
using System.Web.UI;

namespace raporlama_proje
{
    public partial class MamulRaporu : Page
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
                new { Id = 1, Tarih = DateTime.Now, Kodu = "M001", Adi = "Grower Feed", TalepKg = 5000.00, VerilenKg = 4995.00, HataKg = 5.00, Sure = 45 },
                new { Id = 2, Tarih = DateTime.Now.AddDays(-1), Kodu = "M002", Adi = "Starter Feed", TalepKg = 3000.00, VerilenKg = 3002.00, HataKg = -2.00, Sure = 35 }
            };
            gvMamul.DataSource = list;
            gvMamul.DataBind();
        }

        protected void btnExcelExport_Click(object sender, EventArgs e) { }
        protected void gvMamul_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e) { }
    }
}
