<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="raporlama_proje.Default" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="headContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .dashboard-wrapper {
            max-width: 900px;
            margin: 0 auto;
            text-align: center;
        }

        .section-title {
            font-size: 14px;
            font-weight: 700;
            color: #64748b;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 20px;
            display: block;
        }

        /* Modern Radio Cards */
        .report-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 15px;
            margin-bottom: 30px;
        }

        .rb-card-container input[type="radio"] {
            display: none;
        }

        .rb-card-container label {
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
            background: white;
            border: 2px solid #f1f5f9;
            border-radius: 15px;
            cursor: pointer;
            transition: all 0.3s ease;
            font-weight: 600;
            color: #475569;
            height: 100%;
            text-align: center;
            box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);
        }

        .rb-card-container input[type="radio"]:checked + label {
            border-color: #764ba2;
            background: rgba(118, 75, 162, 0.05);
            color: #764ba2;
            box-shadow: 0 10px 15px -3px rgba(118, 75, 162, 0.1);
            transform: translateY(-2px);
        }

        /* Date Selection */
        .date-picker-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
            margin-bottom: 40px;
        }

        .input-wrapper {
            position: relative;
            text-align: left;
        }

        .input-wrapper i {
            position: absolute;
            left: 15px;
            top: 50%;
            transform: translateY(-50%);
            color: #94a3b8;
            pointer-events: none;
        }

        .modern-input {
            width: 100%;
            padding: 12px 15px 12px 45px;
            border-radius: 12px;
            border: 1px solid #e2e8f0;
            background: white;
            font-size: 15px;
            color: #1e293b;
            outline: none;
            transition: all 0.3s;
        }

        .modern-input:focus {
            border-color: #764ba2;
            box-shadow: 0 0 0 4px rgba(118, 75, 162, 0.1);
        }

        .btn-report-large {
            background: var(--primary-gradient);
            color: white;
            border: none;
            padding: 16px 50px;
            font-size: 16px;
            font-weight: 700;
            border-radius: 15px;
            cursor: pointer;
            transition: all 0.3s;
            box-shadow: 0 10px 25px rgba(118, 75, 162, 0.3);
            display: inline-flex;
            align-items: center;
            gap: 10px;
        }

        .btn-report-large:hover {
            transform: translateY(-3px);
            box-shadow: 0 15px 30px rgba(118, 75, 162, 0.4);
        }

        .btn-report-large i {
            font-size: 18px;
        }
    </style>
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="mainContent" runat="server">
    <div class="dashboard-wrapper">
        <div class="card-modern">
            <span class="section-title">Select Report Type</span>
            <div class="report-grid">
                <div class="rb-card-container">
                    <asp:RadioButton ID="rbHammadde" runat="server" GroupName="ReportType" Checked="true" />
                    <asp:Label runat="server" AssociatedControlID="rbHammadde">
                        RAW MATERIAL REPORT
                    </asp:Label>
                </div>
                <div class="rb-card-container">
                    <asp:RadioButton ID="rbMamul" runat="server" GroupName="ReportType" />
                    <asp:Label runat="server" AssociatedControlID="rbMamul">
                        PRODUCT REPORT
                    </asp:Label>
                </div>
                <div class="rb-card-container">
                    <asp:RadioButton ID="rbDetayHammadde" runat="server" GroupName="ReportType" />
                    <asp:Label runat="server" AssociatedControlID="rbDetayHammadde">
                        DETAILED RAW MATERIAL
                    </asp:Label>
                </div>
                <div class="rb-card-container">
                    <asp:RadioButton ID="rbDetayMamul" runat="server" GroupName="ReportType" />
                    <asp:Label runat="server" AssociatedControlID="rbDetayMamul">
                        DETAILED PRODUCT REPORT
                    </asp:Label>
                </div>
            </div>

            <span class="section-title">Select Date Range</span>
            <div class="date-picker-row">
                <div class="input-wrapper">
                    <i class="fas fa-calendar-alt"></i>
                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="modern-input flatpickr" placeholder="Start Date & Time"></asp:TextBox>
                </div>
                <div class="input-wrapper">
                    <i class="fas fa-calendar-alt"></i>
                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="modern-input flatpickr" placeholder="End Date & Time"></asp:TextBox>
                </div>
            </div>

            <div class="mt-2">
                <button type="button" onclick="__doPostBack('<%= btnReport.UniqueID %>', '')" class="btn-report-large">
                    <i class="fas fa-chart-pie"></i> GENERATE REPORT
                </button>
                <asp:Button ID="btnReport" runat="server" OnClick="btnReport_Click" style="display:none;" />
            </div>
        </div>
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
