using System;
using System.Collections.Generic;
using System.Web.UI;

namespace raporlama_proje
{
    public partial class DetayMamulRapor : Page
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
                new { Tarih = DateTime.Now, MamulKodu = "M001", MamulAdi = "Grower Feed", IstenenParti = 10, VerilenParti = 10, IstenenKg = 5000.00, VerilenKg = 4995.00, HataKg = 5.00 },
                new { Tarih = DateTime.Now.AddHours(-1), MamulKodu = "M002", MamulAdi = "Starter Feed", IstenenParti = 5, VerilenParti = 5, IstenenKg = 2500.00, VerilenKg = 2502.00, HataKg = -2.00 }
            };

            gvDetayMamul.DataSource = data;
            gvDetayMamul.DataBind();

            if (gvDetayMamul.Rows.Count > 0)
            {
                gvDetayMamul.HeaderRow.TableSection = System.Web.UI.WebControls.TableRowSection.TableHeader;
            }

            litRequestedTotal.Text = "7500.00";
            litGivenTotal.Text = "7497.00";
            litErrorTotal.Text = "3.00";
        }
    }
}
