using System;
using System.Collections.Generic;
using System.Web.UI;

namespace raporlama_proje
{
    public partial class HammaddeRapor : Page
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
            // Mock data for display
            var data = new List<object>
            {
                new { HammaddeKodu = "H001", HammaddeAdi = "Wheat", IstenenKg = 5000.00, VerilenKg = 4995.50, HataKg = 4.50 },
                new { HammaddeKodu = "H002", HammaddeAdi = "Maize", IstenenKg = 3000.00, VerilenKg = 3002.00, HataKg = -2.00 },
                new { HammaddeKodu = "H003", HammaddeAdi = "Barley", IstenenKg = 2000.00, VerilenKg = 1990.00, HataKg = 10.00 }
            };

            gvHammadde.DataSource = data;
            gvHammadde.DataBind();

            if (gvHammadde.Rows.Count > 0)
            {
                gvHammadde.HeaderRow.TableSection = System.Web.UI.WebControls.TableRowSection.TableHeader;
            }

            litRequestedTotal.Text = "10000.00";
            litGivenTotal.Text = "9987.50";
            litErrorTotal.Text = "12.50";
        }
    }
}
