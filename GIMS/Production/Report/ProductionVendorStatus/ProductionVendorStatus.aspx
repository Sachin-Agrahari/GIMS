<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_Vendor_Status" Codebehind="ProductionVendorStatus.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">



      <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <script src="/JS/ProductionVendorStatus_JS/ProductionVendorStatus-0.1.js"></script>

  

    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />

    <script type="text/javascript">
        function printDiv(elementId) {
            var a = document.getElementById('printing-css').value;
            var b = document.getElementById(elementId).innerHTML;
            window.frames["print_frame"].document.write('<html moznomarginboxes mozdisallowselectionprint><head><style>@media print {div { page-break-inside: avoid;} @page{margin:.9cm;} body{margin:0;}}</style></head><body><center>');
            window.frames["print_frame"].document.write('</body></html>');
            window.frames["print_frame"].document.body.innerHTML = b;
            window.frames["print_frame"].window.focus();
            window.frames["print_frame"].window.print();
        }
    </script>

    <style type="text/css">
        #TblMain td {
            word-wrap: break-word;
        }

        .txtgrid {
            border: 1px solid #808080;
            width: 50px;
            text-align: center;
        }

        .headerGrid {
            float: left;
            font-size: 10px;
        }

        .headerGridtxt {
            font-size: 10px;
        }

        .auto-style1 {
            width: 268435456px;
        }

        .HighLightBtn {
            font-family: Arial;
            font-weight: bold;
            /*color: #ff0000;*/
            text-align: center;
            width: 70px;
            height: 30px;
            cursor: pointer;
            background: red;
            color: white;
        }

        ::-moz-placeholder { /* Firefox 19+ */
            color: black;
            opacity: 1;
        }

        :-moz-placeholder { /* Firefox 4 - 18 */
            color: black;
            opacity: 1;
        }

        input {
            color: black;
            opacity: 1;
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HGroupCompcode" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HAllStyle" value="0" />
    <input type="hidden" id="HReportType" value="0" />

    <label class="header"></label>
    <table style="">
        <tr>
            <td colspan="10" style="font-family: Calibri; font-size: 21px; font-weight: bold">
                <label id="lblRptHead">Production Jobber Status</label></td>
        </tr>
        <tr>

            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
            <td style="text-align: center; font-family: Calibri; font-weight: bold; font-size: 13px; text-align: left"></td>

            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>

            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
            <td></td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px;"></td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Calibri; width: 210px;">
                <div id="dv_Party">
                </div>
            </td>
            <td align="left" style="width: 80px;">
                <input type="text" id="Txt_DateFrom" class="DateTextBox" style="width: 70px; height: 19px" /></td>
            <td style="text-align: left;">

                <input type="text" id="Txt_DateTo" class="DateTextBox" style="width: 70px; height: 19px;" />
            </td>

            <td style="text-align: left;"></td>
            <td style="text-align: left;"></td>
            <td style="text-align: left;"></td>
            <td style="text-align: left;"></td>
            <td style="text-align: left;"></td>
            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 13px; width: 180px;">
                <input name="ReportType" value="0" type="radio" checked />
                All
                <input name="ReportType" value="1" type="radio" />
                Pending
                <input name="ReportType" value="2" type="radio" />
                Billed
            </td>
            <td style="width: 240px;">
                <input type="button" value="Execute" id="BtnExecute" class="btnNew" />
                <input type="button" value="Export" id="BtnExport" class="btnNew" />
                <input type="button" value="Print" id="btnPrint" class="btnNew" onclick="printDiv('print-area-2')"  />
                <%--         <input type="button" value="Edit" id="BtnEdit" class="btn" style="display: none" />--%>
            </td>
        </tr>
        <tr>

            <td  align="center" colspan="10">


                <div id="print-area-2" style="width: 1000px; height: 400px; border: none;">
                </div>
                <div id="DvPrint" style="display: none">
                </div>

            </td>

        </tr>
    </table>

    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>
</asp:Content>

