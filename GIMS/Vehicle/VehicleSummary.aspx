<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="Vehicle_VehicleSummary" CodeFile="VehicleSummary.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<%@ Register Src="MaterialAnalysisUC.ascx" TagName="MaterialAnalysisUC" TagPrefix="uc1" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>


    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.dataTables.rowGrouping.js" type="text/javascript"></script>

    <style type="text/css">
        .TextBox {
            font-family: Calibri;
            font-size: 12px;
            width: 75px;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 12px;
            width: 80px;
        }

        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }

        .btnExceute {
            font: bold 12px Arial, Helvetica, sans-serif;
            color: #ff0000;
            text-align: center;
            width: 80px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        var URL = "VehicleSummary.aspx";

        function CommonLoad(CompCode, Avg) {
            $("#HAvg").val(Avg);

            $('#TxtFromDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#TxtFromDate').val("01-Apr-2022");

            $('#TxtToDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $("#BtnExecute").click(function () {
                var ReportType = $("#DDlReportType").find("option:selected").val();
                var FromDate = $("#TxtFromDate").val();
                var ToDate = $("#TxtToDate").val();

                BindReport(0, '', FromDate, ToDate, ReportType, '', '' );
            });

            $("#BtnExport").click(function () {
                var html = $("#dv_Report").html();
                window.open('data:application/vnd.ms-excel,' + escape(html));
            });
            $("#BtnDExport").click(function () {
                var html = $("#dv_Report").html();
                window.open('data:application/vnd.ms-excel,' + escape(html));
            });

        }

        function OpenEmployeeDetailPopup(CompanyID, CODE) {
            var url = "http://192.168.41.4:84/Report/CompleteDetail/Default.aspx?Code=" + CODE + "&Company=" + CompanyID + "";
            window.open(url, 'POpEmpDetail', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }

        function BindReport(Popup, EmpCode, FromDate, ToDate, ReportType, Type, Party) {
            var ScheduleType = $("#DDLSchedule").find("option:selected").val();
            var Avg = $("#HAvg").val();

            $.ajax({
                type: "GET",
                url: URL + "/BindReport",
                contentType: "application/json; charset=utf-8",
                data: {
                    FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate)
                    , ScheduleType: JSON.stringify(ScheduleType), ReportType: JSON.stringify(ReportType)
                    , EmpCode: JSON.stringify(EmpCode), Type: JSON.stringify(Type), Party: JSON.stringify(Party), Avg: JSON.stringify(Avg)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;
                    if (Popup == 0) {

                        $('#dv_Report').html(sou);
                        $('#tblReport').DataTable({
                            "scrollY": "450px",
                            "scrollCollapse": true,
                            "paging": false,
                            "scrollX": true,
                            "ordering": true,
                            "info": false,
                            "autoWidth": false,
                            //dom: 'Bfrtip',
                            //buttons: [
                            //    'copy', 'csv', 'excel', 'pdf', 'print'
                            //]
                        });


                    }
                    else {

                        $('#dv_ReportSummary').html(sou);
                        $("#dialog_Summary").dialog({
                            width: 1100,
                            height: 680,
                            resizable: false,
                            modal: true,
                            autoOpen: false,
                            position: ['center', 'center'],
                            title: 'Vehicle Detail'
                        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

                        $('#dialog_Summary').dialog('open');
                        $('#dialog_Summary').parent().appendTo($("form:first"))


                    }



                }
            });
        }


        function GetSelectedItemfromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID + ",";
                    checkedText += items[index].data.DataValue.trim() + ",";
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        <%--  function PrintPanel() {

            var panel = document.getElementById("<%=Panel1.ClientID %>");
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html><head>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            setTimeout(function () {
                printWindow.close();
            }, 500);
            return false;
        }

         function ExecuteCall() {
            var BtnExecute = document.getElementById("<%=BtnExecute.ClientID %>");
            BtnExecute.className = "btnExceute";
        }
        function AfterExecute() {
            var BtnExecute = document.getElementById("<%=BtnExecute.ClientID %>");
            BtnExecute.className = "btn";
        }--%>

    </script>


    <div>
        <input id="HAvg" type="hidden" />
        <%--  <center>--%>
        <table width="90%">
            <tr>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
                <td style="text-align: right; padding-right: 5px">&nbsp;</td>
                <td style="text-align: right; padding-right: 5px">&nbsp;</td>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
            </tr>

            <tr>
                <td style="text-align: left; padding-right: 5px">
                    <strong>Type : </strong>
                </td>
                <td style="text-align: left; padding-right: 5px">
                    <select id="DDLSchedule" class="DropDown">
                        <option value="1">Monthly</option>
                        <option value="3">Quarterly</option>
                        <option value="6">Half yearly</option>
                        <option value="12">Yearly</option>
                        <option value="0">Total</option>
                    </select>
                </td>
                <td style="text-align: left; padding-right: 5px">
                    <strong>Type Of Report : </strong>
                </td>
                <td style="text-align: left; padding-right: 5px">
                    <select id="DDlReportType" class="DropDown">
                        <option value="1">Vechile Summary</option>
                        <option value="3">Party Summary</option>
                        <option value="2">Detail</option>
                    </select>
                </td>
                <td style="text-align: right; padding-right: 5px"></td>
                <td style="text-align: right; padding-right: 5px">
                    <%--<asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px" AlternateText="Print" CssClass="myButtons"
                            ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" />--%>


                    <input id="BtnExecute" type="button" class="btnNew" value="Execute" />
                    <input id="BtnExport" type="button" class="btnNew" value="Export" />
                    <input type="button" id="BtnAdvancefilter" value="Advance Filter" class="btnNew" style="width: 90px; float: right; display: none;" />

                    <%--                         <input ID="Button1"  type="button" CssClass="btn" OnClientClick="return PrintPanel();" Text="Print" />--%>
                </td>
                <td style="text-align: left; padding-right: 5px">
                    <%--<asp:Button ID="Button2" runat="server" CssClass="btn" OnClick="Button2_Click" Text="Excel" />--%>
                    <%--<asp:ImageButton ID="ImgBtnExport" runat="server" Height="25px" ImageUrl="~/images/excel_icon.jpg" OnClick="ImgBtnExport_Click" Text="Button" Width="25px" />--%>
                </td>
            </tr>

            <tr>
                <td style="text-align: left; padding-right: 5px"><strong>From Date:</strong>
                </td>
                <td>
                    <input id="TxtFromDate" type="text" class="TextBox" />
                </td>
                <td style="text-align: left; padding-right: 5px"><strong>To Date:</strong>
                </td>
                <td>
                    <input id="TxtToDate" type="text" class="TextBox" />
                </td>
                <td style="text-align: left; padding-right: 5px" colspan="3"></td>
            </tr>
            <tr>
                <td style="text-align: left; padding-right: 5px" colspan="7"></td>
            </tr>
            <tr>
                <td style="text-align: left; padding-right: 5px" colspan="7">
                    <div>

                        <div id="dv_Report">
                        </div>
                    </div>
                </td>
            </tr>

        </table>

        <div id="dialog_Summary" style="display: none;">
             <input id="BtnDExport" type="button" class="btnNew" value="Export" />
            <div id="dv_ReportSummary">
            </div>
        </div>

        <%--  <asp:Panel ID="Panel1" runat="server"> style="height: 500px; max-width: 1200px; overflow: auto;"
                <uc1:MaterialAnalysisUC ID="MaterialAnalysisUC1" runat="server" />
                <asp:HiddenField ID="HFDate" runat="server" />
                <asp:HiddenField ID="HTdate" runat="server" />
                <asp:HiddenField ID="HKeys" runat="server" />
            </asp:Panel>--%>
        <%--   </center>--%>
    </div>



</asp:Content>

