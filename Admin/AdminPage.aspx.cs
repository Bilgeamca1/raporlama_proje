using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using raporlama_proje.BusinessLogicLayer;
using raporlama_proje.EntityLayer;

namespace raporlama_proje
{
    public partial class AdminPage : Page
    {
        private RaporTipiBLL raporTipiBLL = new RaporTipiBLL();
        private SiloBLL siloBLL = new SiloBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadRaporTipler();
                LoadSilos();
                UpdateStats();
            }
        }

        protected void gvRaporTipi_RowDataBound(object sender, GridViewRowEventArgs e)
        {
        }

        protected void chkAktif_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chk.NamingContainer;
            int id = Convert.ToInt32(row.Cells[0].Text);
            bool aktif = chk.Checked;
            raporTipiBLL.UpdateAktif(id, aktif);
            UpdateStats();
        }

        protected void gvSilo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
        }

        protected void btnSiloEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtSiloKodu.Text) && !string.IsNullOrWhiteSpace(txtSiloAdi.Text))
            {
                Silo silo = new Silo
                {
                    Kodu = txtSiloKodu.Text,
                    Adi = txtSiloAdi.Text,
                    Aktif = true
                };
                siloBLL.Add(silo);
                txtSiloKodu.Text = "";
                txtSiloAdi.Text = "";
                LoadSilos();
                UpdateStats();
            }
        }

        protected void btnSiloEkleDynamic_Click(object sender, EventArgs e)
        {
            int count = siloBLL.GetCount();
            Silo silo = new Silo
            {
                Kodu = "SILO" + (count + 1).ToString("D3"),
                Adi = "Silo " + (count + 1),
                Aktif = true
            };
            siloBLL.Add(silo);
            LoadSilos();
            UpdateStats();
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            int id = Convert.ToInt32(btn.CommandArgument);
            siloBLL.Delete(id);
            LoadSilos();
            UpdateStats();
        }

        private void LoadRaporTipler()
        {
            List<RaporTipi> list = raporTipiBLL.GetAll();
            gvRaporTipi.DataSource = list;
            gvRaporTipi.DataBind();
        }

        private void LoadSilos()
        {
            List<Silo> list = siloBLL.GetAll();
            gvSilo.DataSource = list;
            gvSilo.DataBind();
            lblSiloCount.InnerText = list.Count.ToString();
        }

        private void UpdateStats()
        {
            List<RaporTipi> raporTipler = raporTipiBLL.GetAll();
            lblRaporTipiCount.InnerText = raporTipler.Count.ToString();
            
            int aktifSayisi = 0;
            foreach (var rt in raporTipler)
            {
                if (rt.Aktif) aktifSayisi++;
            }
            lblAktifRapor.InnerText = aktifSayisi.ToString();
        }
    }
}
