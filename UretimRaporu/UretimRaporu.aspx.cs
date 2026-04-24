using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;
using raporlama_proje.BusinessLogicLayer;
using raporlama_proje.EntityLayer;

namespace raporlama_proje
{
    public partial class UretimRaporu : Page
    {
        private UretimBLL bll = new UretimBLL();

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

        protected void btnExcelExport_Click(object sender, EventArgs e)
        {
            List<Uretim> data = GetFilteredData();
            ExportToExcel(data);
        }

        private void LoadData()
        {
            List<Uretim> data = GetFilteredData();
            gvUretim.DataSource = data;
            gvUretim.DataBind();
        }

        private List<Uretim> GetFilteredData()
        {
            // Mock data as requested
            return new List<Uretim>
            {
                new Uretim { Id = 1, Tarih = DateTime.Now, Saat = DateTime.Now, Kodu = "P001", Adi = "Production Line A", TalepPart = 10, VerilenPart = 10, TalepKg = 1000, VerilenKg = 998, HataKg = 2, Sure = 120 },
                new Uretim { Id = 2, Tarih = DateTime.Now.AddDays(-1), Saat = DateTime.Now, Kodu = "P002", Adi = "Production Line B", TalepPart = 5, VerilenPart = 5, TalepKg = 500, VerilenKg = 505, HataKg = -5, Sure = 65 }
            };
        }

        private void ExportToExcel(List<Uretim> data)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Production Report");
                
                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Date";
                ws.Cell(1, 3).Value = "Time";
                ws.Cell(1, 4).Value = "Code";
                ws.Cell(1, 5).Value = "Name";
                ws.Cell(1, 6).Value = "Requested Batch";
                ws.Cell(1, 7).Value = "Given Batch";
                ws.Cell(1, 8).Value = "Requested Kg";
                ws.Cell(1, 9).Value = "Given Kg";
                ws.Cell(1, 10).Value = "Error Kg";
                ws.Cell(1, 11).Value = "Duration (min)";

                var range = ws.Range(1, 1, 1, 11);
                range.Style.Font.Bold = true;
                range.Style.Fill.BackgroundColor = XLColor.FromHtml("#764ba2");
                range.Style.Font.FontColor = XLColor.White;

                int row = 2;
                foreach (var item in data)
                {
                    ws.Cell(row, 1).Value = item.Id;
                    ws.Cell(row, 2).Value = item.Tarih;
                    ws.Cell(row, 3).Value = item.Saat;
                    ws.Cell(row, 4).Value = item.Kodu;
                    ws.Cell(row, 5).Value = item.Adi;
                    ws.Cell(row, 6).Value = item.TalepPart;
                    ws.Cell(row, 7).Value = item.VerilenPart;
                    ws.Cell(row, 8).Value = item.TalepKg;
                    ws.Cell(row, 9).Value = item.VerilenKg;
                    ws.Cell(row, 10).Value = item.HataKg;
                    ws.Cell(row, 11).Value = item.Sure;
                    row++;
                }

                ws.Columns().AdjustToContents();

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=ProductionReport_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
                using (MemoryStream ms = new MemoryStream())
                {
                    wb.SaveAs(ms);
                    Response.BinaryWrite(ms.ToArray());
                }
                Response.End();
            }
        }
    }
}
