<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DetayHammaddeRapor.aspx.cs" Inherits="raporlama_proje.DetayHammaddeRapor" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="mainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h4 class="fw-bold m-0">Detailed Raw Material Report</h4>
        <div class="d-flex gap-2">
            <a href="Default.aspx" class="btn-modern btn-secondary-modern">
                <i class="fas fa-home"></i> BACK TO DASHBOARD
            </a>
            <a href="#" class="btn-modern btn-primary-modern">
                <i class="fas fa-file-excel"></i> EXPORT TO EXCEL
            </a>
        </div>
    </div>

    <div class="summary-dashboard">
        <div class="summary-card">
            <span class="summary-label">START DATE</span>
            <span class="summary-value"><asp:Literal ID="litStartDate" runat="server"></asp:Literal></span>
        </div>
        <div class="summary-card">
            <span class="summary-label">END DATE</span>
            <span class="summary-value"><asp:Literal ID="litEndDate" runat="server"></asp:Literal></span>
        </div>
        <div class="summary-card">
            <span class="summary-label">REQUESTED TOTAL</span>
            <span class="summary-value"><asp:Literal ID="litRequestedTotal" runat="server"></asp:Literal></span>
        </div>
        <div class="summary-card">
            <span class="summary-label">GIVEN TOTAL</span>
            <span class="summary-value"><asp:Literal ID="litGivenTotal" runat="server"></asp:Literal></span>
        </div>
        <div class="summary-card">
            <span class="summary-label">TOTAL ERROR</span>
            <span class="summary-value text-danger"><asp:Literal ID="litErrorTotal" runat="server"></asp:Literal></span>
        </div>
    </div>

    <div class="report-table-container p-3">
        <asp:GridView ID="gvDetayHammadde" runat="server" AutoGenerateColumns="False" CssClass="report-table" GridLines="None" ShowHeaderWhenEmpty="true">
            <Columns>
                <asp:BoundField DataField="Tarih" HeaderText="Date" DataFormatString="{0:dd.MM.yyyy HH:mm}" />
                <asp:BoundField DataField="MamulKodu" HeaderText="Product Code" />
                <asp:BoundField DataField="MamulAdi" HeaderText="Product Name" />
                <asp:BoundField DataField="IstenenParti" HeaderText="Req. Batch" />
                <asp:BoundField DataField="VerilenParti" HeaderText="Giv. Batch" />
                <asp:BoundField DataField="HammaddeKodu" HeaderText="Material Code" />
                <asp:BoundField DataField="HammaddeAdi" HeaderText="Material Name" />
                <asp:BoundField DataField="IstenenKg" HeaderText="Requested (Kg)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="VerilenKg" HeaderText="Given (Kg)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="HataKg" HeaderText="Error (Kg)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="DozajSuresi" HeaderText="Dosing Time" />
            </Columns>
        </asp:GridView>
    </div>

    <script>
        $(document).ready(function () {
            var $table = $('.report-table');
            if ($table.length > 0 && $table.find('thead').length > 0) {
                if ($table.find('thead tr').length === 1) {
                    $table.find('thead tr').clone(true).addClass('filter-header').appendTo($table.find('thead'));
                }
                
                var table = $table.DataTable({
                    orderCellsTop: true,
                    fixedHeader: true,
                    pageLength: 25,
                    language: {
                        search: "Global Search:",
                        lengthMenu: "Show _MENU_ entries",
                        info: "Showing _START_ to _END_ of _TOTAL_ entries"
                    }
                });

                var activeFilters = {};

                function updateAllFilters() {
                    var api = table;
                    // Get data from ALL rows to populate filters, not just visible ones
                    var allData = api.rows().data().toArray();
                    
                    api.columns().eq(0).each(function (colIdx) {
                        var cell = $('.filter-header th').eq(colIdx);
                        var title = table.column(colIdx).header().innerText;
                        var selectedValues = activeFilters[colIdx] || [];
                        
                        // Collect all unique values for this column
                        var columnValues = [];
                        allData.forEach(function(row) {
                            var val = row[colIdx].replace(/<[^>]*>?/gm, '').trim();
                            if (columnValues.indexOf(val) === -1 && val !== "") columnValues.push(val);
                        });
                        columnValues.sort();

                        var container = cell.find('.filter-dropdown-container');
                        if (container.length === 0) {
                            container = $('<div class="filter-dropdown-container"></div>').appendTo(cell.empty());
                            var btn = $('<div class="filter-dropdown-button">Select ' + title + '</div>').appendTo(container);
                            var menu = $('<div class="filter-dropdown-menu"></div>').appendTo(container);
                            
                            btn.on('click', function(e) {
                                e.stopPropagation();
                                $('.filter-dropdown-menu').not(menu).removeClass('show');
                                menu.toggleClass('show');
                            });
                        }

                        var menu = container.find('.filter-dropdown-menu');
                        var btn = container.find('.filter-dropdown-button');

                        menu.empty();

                        // Add "Select All" / "Clear" options
                        var bulkActions = $('<div class="d-flex justify-content-between mb-2 pb-2 border-bottom"></div>');
                        var selectAllLink = $('<a href="#" class="text-primary small fw-bold text-decoration-none">Select All</a>');
                        var clearLink = $('<a href="#" class="text-danger small fw-bold text-decoration-none">Clear</a>');
                        
                        selectAllLink.on('click', function(e) {
                            e.preventDefault(); e.stopPropagation();
                            activeFilters[colIdx] = [...columnValues];
                            applyFilters();
                        });
                        
                        clearLink.on('click', function(e) {
                            e.preventDefault(); e.stopPropagation();
                            activeFilters[colIdx] = [];
                            applyFilters();
                        });

                        bulkActions.append(selectAllLink).append(clearLink);
                        menu.append(bulkActions);

                        columnValues.forEach(function(val) {
                            var isChecked = selectedValues.indexOf(val) !== -1;
                            var option = $('<div class="filter-option' + (isChecked ? ' selected' : '') + '"></div>');
                            var checkbox = $('<input type="checkbox"' + (isChecked ? ' checked' : '') + '>');
                            option.append(checkbox).append($('<span></span>').text(val));
                            
                            option.on('click', function(e) {
                                e.stopPropagation();
                                checkbox.prop('checked', !checkbox.prop('checked'));
                                checkbox.trigger('change');
                            });
                            
                            checkbox.on('change', function(e) {
                                e.stopPropagation();
                                var currentSelected = activeFilters[colIdx] || [];
                                if (this.checked) {
                                    if (currentSelected.indexOf(val) === -1) currentSelected.push(val);
                                } else {
                                    currentSelected = currentSelected.filter(v => v !== val);
                                }
                                activeFilters[colIdx] = currentSelected;
                                applyFilters();
                            });
                            menu.append(option);
                        });
                        updateButtonText(btn, title, selectedValues);
                    });
                }

                function updateButtonText(btn, title, selected) {
                    if (selected.length === 0) btn.text('Select ' + title);
                    else if (selected.length === 1) btn.text(selected[0]);
                    else btn.text(selected.length + ' items selected');
                }

                function applyFilters() {
                    table.columns().eq(0).each(function (colIdx) {
                        var selected = activeFilters[colIdx] || [];
                        if (selected.length > 0) {
                            var searchRegex = selected.map(function(v) {
                                return '^' + $.fn.dataTable.util.escapeRegex(v) + '$';
                            }).join('|');
                            table.column(colIdx).search(searchRegex, true, false);
                        } else {
                            table.column(colIdx).search('');
                        }
                    });
                    table.draw();
                    updateAllFilters();
                }

                updateAllFilters();
                $(document).on('click', function() {
                    $('.filter-dropdown-menu').removeClass('show');
                });
            }
        });
    </script>
</asp:Content>
