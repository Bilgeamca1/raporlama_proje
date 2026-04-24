<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UretimRaporu.aspx.cs" Inherits="raporlama_proje.UretimRaporu" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="mainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h4 class="fw-bold m-0">Production Report</h4>
        <div class="d-flex gap-2">
            <a href="../Default.aspx" class="btn-modern btn-secondary-modern">
                <i class="fas fa-home"></i> BACK TO DASHBOARD
            </a>
            <a href="#" class="btn-modern btn-primary-modern">
                <i class="fas fa-file-excel"></i> EXPORT TO EXCEL
            </a>
        </div>
    </div>

    <div class="card-modern mb-4">
        <div class="row g-3 align-items-end">
            <div class="col-md-4">
                <label class="form-label fw-semibold small text-secondary">Start Date</label>
                <asp:TextBox ID="txtBaslangicTarihi" runat="server" CssClass="modern-input flatpickr p-2"></asp:TextBox>
            </div>
            <div class="col-md-4">
                <label class="form-label fw-semibold small text-secondary">End Date</label>
                <asp:TextBox ID="txtBitisTarihi" runat="server" CssClass="modern-input flatpickr p-2"></asp:TextBox>
            </div>
            <div class="col-md-4">
                <asp:Button ID="btnFiltrele" runat="server" Text="Generate Report" CssClass="btn-modern btn-primary-modern w-100" OnClick="btnFiltrele_Click" />
            </div>
        </div>
    </div>

    <div class="report-table-container">
        <asp:GridView ID="gvUretim" runat="server" AutoGenerateColumns="False" CssClass="report-table" GridLines="None">
            <Columns>
                <asp:BoundField DataField="Id" HeaderText="ID" />
                <asp:BoundField DataField="Tarih" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="Saat" HeaderText="Time" DataFormatString="{0:HH:mm}" />
                <asp:BoundField DataField="Kodu" HeaderText="Code" />
                <asp:BoundField DataField="Adi" HeaderText="Name" />
                <asp:BoundField DataField="TalepPart" HeaderText="Req. Batch" />
                <asp:BoundField DataField="VerilenPart" HeaderText="Giv. Batch" />
                <asp:BoundField DataField="TalepKg" HeaderText="Req. Kg" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="VerilenKg" HeaderText="Giv. Kg" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="HataKg" HeaderText="Err. Kg" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="Sure" HeaderText="Duration (min)" />
            </Columns>
        </asp:GridView>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function() {
            flatpickr(".flatpickr", {
                enableTime: true,
                dateFormat: "d.m.Y H:i",
                time_24hr: true,
                allowInput: true
            });
        });
    </script>
</asp:Content>
