using System;
using System.Collections.Generic;
using System.Web.UI;

namespace raporlama_proje
{
    public partial class MamulRapor : Page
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
                new { MamulKodu = "M001", MamulAdi = "Grower Feed", IstenenKg = 10000.00, VerilenKg = 9990.00, HataKg = 10.00 },
                new { MamulKodu = "M002", MamulAdi = "Starter Feed", IstenenKg = 5000.00, VerilenKg = 5005.00, HataKg = -5.00 }
            };

            gvMamul.DataSource = data;
            gvMamul.DataBind();

            if (gvMamul.Rows.Count > 0)
            {
                gvMamul.HeaderRow.TableSection = System.Web.UI.WebControls.TableRowSection.TableHeader;
            }

            litRequestedTotal.Text = "15000.00";
            litGivenTotal.Text = "14995.00";
            litErrorTotal.Text = "5.00";
        }
    }
}
