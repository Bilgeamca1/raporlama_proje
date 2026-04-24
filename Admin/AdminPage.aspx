<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminPage.aspx.cs" Inherits="raporlama_proje.AdminPage" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="headContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .stats-dashboard {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }

        .stat-card-modern {
            background: white;
            border-radius: 15px;
            padding: 25px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.03);
            display: flex;
            align-items: center;
            gap: 20px;
            border: 1px solid #f1f5f9;
        }

        .stat-icon-wrapper {
            width: 60px;
            height: 60px;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 24px;
        }

        .bg-blue-light { background: #eff6ff; color: #3b82f6; }
        .bg-green-light { background: #f0fdf4; color: #22c55e; }
        .bg-purple-light { background: #faf5ff; color: #a855f7; }

        .stat-info h4 {
            font-size: 14px;
            color: #64748b;
            margin: 0;
            font-weight: 600;
        }

        .stat-info .value {
            font-size: 24px;
            font-weight: 800;
            color: #0f172a;
            margin: 0;
        }
    </style>
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="mainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h4 class="fw-bold m-0">Admin Dashboard</h4>
        <a href="Default.aspx" class="btn-modern btn-secondary-modern">
            <i class="fas fa-arrow-left"></i> BACK TO REPORTS
        </a>
    </div>

    <div class="stats-dashboard">
        <div class="stat-card-modern">
            <div class="stat-icon-wrapper bg-blue-light">
                <i class="fas fa-layer-group"></i>
            </div>
            <div class="stat-info">
                <h4>Total Report Types</h4>
                <div class="value" id="lblRaporTipiCount" runat="server">5</div>
            </div>
        </div>

        <div class="stat-card-modern">
            <div class="stat-icon-wrapper bg-purple-light">
                <i class="fas fa-database"></i>
            </div>
            <div class="stat-info">
                <h4>Total Silos</h4>
                <div class="value" id="lblSiloCount" runat="server">0</div>
            </div>
        </div>

        <div class="stat-card-modern">
            <div class="stat-icon-wrapper bg-green-light">
                <i class="fas fa-check-circle"></i>
            </div>
            <div class="stat-info">
                <h4>Active Reports</h4>
                <div class="value" id="lblAktifRapor" runat="server">3</div>
            </div>
        </div>
    </div>

    <div class="card-modern mb-4">
        <h5 class="fw-bold mb-3">Report Types Management</h5>
        <div class="report-table-container">
            <asp:GridView ID="gvRaporTipi" runat="server" AutoGenerateColumns="False" CssClass="report-table" GridLines="None" OnRowDataBound="gvRaporTipi_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" />
                    <asp:BoundField DataField="Adi" HeaderText="Report Name" />
                    <asp:BoundField DataField="Aciklama" HeaderText="Description" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkAktif" runat="server" Checked='<%# Eval("Aktif") %>' AutoPostBack="True" OnCheckedChanged="chkAktif_CheckedChanged" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <div class="card-modern">
        <h5 class="fw-bold mb-3">Silo Management</h5>
        <div class="row g-3 align-items-end mb-4">
            <div class="col-md-4">
                <label class="form-label fw-semibold small text-secondary">Silo Code</label>
                <asp:TextBox ID="txtSiloKodu" runat="server" CssClass="modern-input p-2" placeholder="Enter silo code..."></asp:TextBox>
            </div>
            <div class="col-md-4">
                <label class="form-label fw-semibold small text-secondary">Silo Name</label>
                <asp:TextBox ID="txtSiloAdi" runat="server" CssClass="modern-input p-2" placeholder="Enter silo name..."></asp:TextBox>
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnSiloEkle" runat="server" Text="Add Silo" CssClass="btn-modern btn-primary-modern w-100" OnClick="btnSiloEkle_Click" />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnSiloEkleDynamic" runat="server" Text="Auto Add" CssClass="btn-modern btn-secondary-modern w-100" OnClick="btnSiloEkleDynamic_Click" />
            </div>
        </div>

        <div class="report-table-container">
            <asp:GridView ID="gvSilo" runat="server" AutoGenerateColumns="False" CssClass="report-table" GridLines="None" OnRowDataBound="gvSilo_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" />
                    <asp:BoundField DataField="Kodu" HeaderText="Silo Code" />
                    <asp:BoundField DataField="Adi" HeaderText="Silo Name" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnSil" runat="server" CssClass="text-danger" CommandArgument='<%# Eval("Id") %>' OnClick="btnSil_Click">
                                <i class="fas fa-trash"></i> Delete
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
