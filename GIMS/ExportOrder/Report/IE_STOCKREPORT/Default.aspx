<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_IE_STOCKREPORT_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>--%>

    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <link href="../../../css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.dataTables.min.js"></script>
    <script src="../../../JS/CommnUserControl/dataTables.fixedColumns.min.js"></script>
    <script src="../../../JS/IE_StockReport/IEstockreport-1.2.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../css/IE_StockReport/IeStockReport.css" rel="stylesheet" />

    <script language="JavaScript" type="text/javascript">
        function printReport() {

            //  var printContent = document.getElementById("pnlreport");
            //  var date = document.getElementById("lbldate");
            var printContent = document.getElementById("Dv_PrintTable");


            var windowUrl = "about:blank";
            var uniqueName = new Date();
            var windowName = "Print" + uniqueName.getTime();
            var printWindow = window.open(windowUrl, windowName, "left=100,top=50,width=0,height=0");
            printWindow.document.write('<html moznomarginboxes="" mozdisallowselectionprint=""><head><title>IE Stock</title><body>');
            //printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  } </style> ');

            printWindow.document.write("<style type='text/css'> @page    {   size:  auto;      margin: 2mm;  };  table thead {display: table-header-group;margin-top:20px;}  table tfoot { display: table-footer-group;}  table tbody { display: table-row-group;}  .page-break { page-break-before:always;}");
            printWindow.document.write(".MainHeading {  font-family: Tahoma;  font-size: 16px; font-weight: bold;margin-top:20px;   }");
            printWindow.document.write(".MainTable {font: normal 14px tahoma;border-collapse: collapse;} ");
            printWindow.document.write("#pageFooter {display: table-footer-group; } #pageFooter:after { counter-increment: page;   content: 'Page ' counter(page);}");
            printWindow.document.write("</style></head><body style='-webkit-print-color-adjust: exact !important;'>");

            printWindow.document.write(printContent.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();

            printWindow.focus();
            printWindow.print();
            printWindow.close();
        }
    </script>
    <style>
        th, td {
            white-space: nowrap;
        }

        div.dataTables_wrapper {
            width: 1100px;
            margin: 0 auto;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="Dv_PrintTable" style="display: none;"></div>

    <table>
        <tr>
            <td colspan="9" style="font-weight: bold; padding-left: 15px">IE STOCK REPORT
           
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 1000px">
                    <tr>
                        <td class="Heading">Item
                        </td>
                        <td class="Heading">Type
                        </td>

                        <td class="Heading">Size
                        </td>
                        <td class="Heading">Brand
                        </td>
                        <td class="Heading">Premises
                        </td>
                        <td class="Heading">as on Date
                        </td>
                        <td class="Heading">Stock Type
                        </td>
                        <td rowspan="2" style="vertical-align: bottom">
                            <input type="button" class="Button" value="Show" id="Btnshow" /></td>
                        <td rowspan="2" style="vertical-align: bottom">
                            <input id="btnPrint" type="button" class="Button" value="Print" onclick="printReport();" /></td>
                        <td rowspan="2" style="vertical-align: bottom"></td>
                    </tr>
                    <tr>
                        <td class="Heading">
                            <select id="DDLItem" class="BDropDown">
                                <option value="0">-Select-</option>
                            </select>
                        </td>
                        <td class="Heading">
                            <select id="DDLtype" class="BDropDown">
                                <option value="0">-Select-</option>
                            </select>
                        </td>
                        <td class="Heading">
                            <select id="DDLSize" class="BDropDown">
                                <option value="0">-Select-</option>
                            </select>
                        </td>

                        <td class="Heading">
                            <select id="DDLBrand" class="BDropDown">
                                <option value="0">-Select-</option>
                            </select>
                        </td>

                        <td class="Heading">
                            <select id="DDLPremises" class="BDropDown">
                                <option value="">-Select-</option>
                            </select>
                        </td>
                        <td class="Heading">
                            <input type="text" id="TxtDateOn" class="Datetext" />
                        </td>
                        <td class="Heading">
                            <select id="DDLStockType" class="BDropDown">
                                <option value="">Fresh</option>
                                <option value="Damage">Damage</option>
                            </select>
                        </td>
                    </tr>
                </table>
                <table>
                    <tr>
                        <td>
                            <%--height:450px; overflow:auto;--%>
                            <div id="DvHtmlTable">
                            </div>

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>



</asp:Content>

