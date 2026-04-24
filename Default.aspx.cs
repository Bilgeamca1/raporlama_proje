using System;
using System.Web.UI;

namespace raporlama_proje
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnReport_Click(object sender, EventArgs e)
        {
            string reportType = "Hammadde";
            if (rbMamul.Checked) reportType = "Mamul";
            else if (rbDetayHammadde.Checked) reportType = "DetayHammadde";
            else if (rbDetayMamul.Checked) reportType = "DetayMamul";

            string start = txtStartDate.Text;
            string end = txtEndDate.Text;

            switch (reportType)
            {
                case "Hammadde":
                    Response.Redirect($"HammaddeRapor.aspx?start={start}&end={end}");
                    break;
                case "Mamul":
                    Response.Redirect($"MamulRapor.aspx?start={start}&end={end}");
                    break;
                case "DetayHammadde":
                    Response.Redirect($"DetayHammaddeRapor.aspx?start={start}&end={end}");
                    break;
                case "DetayMamul":
                    Response.Redirect($"DetayMamulRapor.aspx?start={start}&end={end}");
                    break;
            }
        }
    }
}
