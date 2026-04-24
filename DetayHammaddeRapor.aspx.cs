using System;
using System.Collections.Generic;
using System.Web.UI;

namespace raporlama_proje
{
    public partial class DetayHammaddeRapor : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                litStartDate.Text = Request.QueryString["start"] ?? "01.12.2025";
                litEndDate.Text = Request.QueryString["end"] ?? "01.12.2025";
                BindData();
            }
        }

        private void BindData()
        {
            var data = new List<object>
            {
                new { Tarih = DateTime.Now, MamulKodu = "M001", MamulAdi = "Grower Feed", IstenenParti = 1, VerilenParti = 1, HammaddeKodu = "H001", HammaddeAdi = "Wheat", IstenenKg = 500.00, VerilenKg = 499.50, HataKg = 0.50, DozajSuresi = "00:02:15" },
                new { Tarih = DateTime.Now, MamulKodu = "M001", MamulAdi = "Grower Feed", IstenenParti = 1, VerilenParti = 1, HammaddeKodu = "H002", HammaddeAdi = "Maize", IstenenKg = 300.00, VerilenKg = 300.20, HataKg = -0.20, DozajSuresi = "00:01:45" }
            };

            gvDetayHammadde.DataSource = data;
            gvDetayHammadde.DataBind();

            if (gvDetayHammadde.Rows.Count > 0)
            {
                gvDetayHammadde.HeaderRow.TableSection = System.Web.UI.WebControls.TableRowSection.TableHeader;
            }

            litRequestedTotal.Text = "800.00";
            litGivenTotal.Text = "799.70";
            litErrorTotal.Text = "0.30";
        }
    }
}
