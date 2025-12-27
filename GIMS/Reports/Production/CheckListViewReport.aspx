<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_Production_CheckListViewReport" Codebehind="CheckListViewReport.aspx.cs" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>

<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
<link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
<script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
<script src="/JS/CommnUserControl/Validation.js"></script>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CheckList</title>
    <script type="text/javascript">

        var URL = "CheckListViewReport.aspx";

        function Save() {

            var chk = 0;
            var Countarr = 0;
            var CurrRow = 0;

            $(".RowQty").each(function () {

                CurrRow = $(this).val();

                var Total = $("#lblTotal-" + CurrRow).text();
                var ActTotal = $("#lblActTotal-" + CurrRow).text();
                if (parseFloat(Total == "" ? "0" : Total) != parseFloat(ActTotal == "" ? "0" : ActTotal)) {
                    chk = 1;
                    return;
                }


                //var colcnt = 0;
                //$(".csQty-" + CurrRow).each(function () {
                //    colcnt += 1;
                //    //  CurrRow += 1;

                //    var mnth = $("#hdmnth" + CurrRow + "-" + colcnt).val();
                //    var Yr = $("#hdYR" + CurrRow + "-" + colcnt).val();


                //    if ((Yr == 2022 && (mnth == 2 || mnth == 3 || mnth == 4)) || (Yr == 2021 && (mnth == 9 || mnth == 10 || mnth == 11 || mnth == 13))) {
                //        var Total = $("#lblTotal-" + colcnt).text();
                //        var ActTotal = $("#lblActTotal-" + colcnt).text();
                //        if (parseFloat(Total == "" ? "0" : Total) != parseFloat(ActTotal == "" ? "0" : ActTotal)) {
                //            chk = 1;
                //        }
                //        Countarr += 1;
                //    }

                //});

            })


            if (chk != 0) {
                alert("Total Quantitiy not matched");
                return;
            }

            var GridMaindata = GetMainGridJsonData();

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
                     "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    alert("DataSave Successfully");
                },
                error: function (textStatus, errorThrown) {
                    alertWithoutNotice('Something going wrong  !');
                }

            });

        }
        function GetMainGridJsonData() {

            var GridJdata = new Array();
            var Countarr = 0;
            var CurrRow = 0;

            $(".RowQty").each(function () {
                CurrRow = $(this).val();
                var colcnt = 0;
                $(".csQty-" + CurrRow).each(function () {
                    colcnt += 1;
                    //  CurrRow += 1;
                    var Key_Number = $("#hdKey_Number-" + CurrRow).val();
                    var StyleID = $("#hdStyleID-" + CurrRow).val();
                    var PoProcessType = $("#hdPoProcessType-" + CurrRow).val();
                    var ProdCompcode = $("#hdProdCompcode-" + CurrRow).val();
                    var mnth = $("#hdmnth" + CurrRow + "-" + colcnt).val();
                    var Yr = $("#hdYR" + CurrRow + "-" + colcnt).val();
                    var NewQty = $("#txtQty" + CurrRow + "-" + colcnt).val();
                    var OldQty = $("#lblQty" + CurrRow + "-" + colcnt).text();
                    var Mis = $("#hdMis" + CurrRow).val();

                    if ((Yr == 2022 && (mnth == 2 || mnth == 3 || mnth == 4)) || (Yr == 2021 && (mnth == 9 || mnth == 10 || mnth == 11 || mnth == 13))) {
                        GridJdata[Countarr] = {
                            "Key_Number": Key_Number
                           , "StyleID": StyleID
                           , "PoProcessType": PoProcessType
                           , "Compcode": ProdCompcode
                           , "mnth": mnth
                           , "Yr": Yr
                           , "OldQty": OldQty
                           , "NewQty": NewQty
                           , "mis": Mis
                        }
                        Countarr += 1;
                    }

                })

            })
            return GridJdata;
        }

        function AutoTotal() {
            $(".RowQty").each(function () {
                var Curr = $(this).val();
                GetTotal(Curr);
            });
        }

        function GetTotal(row) {
            var Total = 0;
            $(".csQty-" + row).each(function () {
                Total = Total + parseFloat($(this).val() == "" ? "0" : $(this).val());
            });

            $("#lblTotal-" + row).text(Total);
        }

        function Maximize() {
            // IncreseFont();         
            window.innerWidth = 1000;
            window.innerHeight = 800;
            window.screenX = 10;
            window.screenY = 10;
            alwaysLowered = false;
        }

        function printpage(Ctrl) {


            $(".print").hide();
            var panel = document.getElementById(Ctrl);
            var printWindow = window.open('', '', 'height=650,width=700,scrollbars=1');
            printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
            printWindow.document.write(' <style> @page    {   size:  auto;      margin: 5mm;  }');
            printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
            printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
            printWindow.document.write('.btnNew {');
            printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
            printWindow.document.write('color: #FFFFFF;');
            printWindow.document.write('text-align: center;');
            printWindow.document.write('width: 75px;');
            printWindow.document.write('height: 25px; cursor: pointer;');
            printWindow.document.write(' background: url(/images/btn1.png);');
            printWindow.document.write('}');
            printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
            printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }  ');
            printWindow.document.write('.CTable {width: 135px;height: 100%;font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;border: thin;} ');
            printWindow.document.write('.CTable td:nth-child(1) {text-align: right;width: 50px;padding-right: 5px;}.CTable td:nth-child(2) {padding-left: 5px;} ');
            printWindow.document.write('</style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            setTimeout(function () {
                printWindow.close();
                $(".print").show()

            }, 500);
            return false;
        }
    </script>

    <style>
        @page {
            size: auto;
            margin: 0mm;
        }

        @media print {
            a:after {
                display: none !important;
            }
        }
    </style>
</head>
<body onload="Maximize();">
    <form id="form1" runat="server">
        <div>


            <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="True" BestFitPage="False" SeparatePages="False"
                ToolPanelView="None" HasToggleGroupTreeButton="false" HasCrystalLogo="False" HasToggleParameterPanelButton="false" />
            <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
            </CR:CrystalReportSource>

            <asp:Literal ID="LtrLineWiseChcklist" runat="server"></asp:Literal>



        </div>
    </form>
</body>
</html>
