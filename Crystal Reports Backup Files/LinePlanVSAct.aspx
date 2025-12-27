<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_LinePlan_LinePlanVsAvt" Codebehind="LinePlanVSAct.aspx.cs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript" src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <%--    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>--%>

    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>

    <script type="text/javascript">
        var URL = "LinePlanVSAct.aspx";

        $(document).ready(function () {
            BindPremises();
            BindLineNo();

            $("#TxtglobalSearch").show();

            $('#TxtFDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "-10");

            $('#TxtTDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", new Date());

            $('#ddl_Premises').change(function () {
                BindLineNo();
            });

            $('#ddlReportType').change(function () {
       

                var URL = "";
                var ReportType = $('#ddlReportType').find("option:selected").val();
                var compcode = $('#ddl_Premises').find("option:selected").val();
                var FromDate = $('#TxtFDate').val();
                var ToDate = $('#TxtTDate').val();
                if (ReportType == "Planned")
                    URL = "/Production/Report/LinePlan/Default.aspx?CompCode=" + compcode + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&ChangeMasterPage=true";
                if (ReportType == "Available")
                    URL = "/Production/Report/LinePlan_Available/Default.aspx?CompCode=" + compcode + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&ChangeMasterPage=true";
                if (ReportType  == "Both")
                    URL = "/Production/Report/LinePlan/LinePlanVSAct.aspx?CompCode=" + compcode + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&ChangeMasterPage=true";
                window.open(URL);

            });

            $('#BtnView').click(function () {
                BindData('');
            });
            $('#BtnPrint').click(function () {
                PrintPanel();
            });


        });

        function BindData(KeyNo) {

            var CompCode = $("#ddl_Premises").find("option:selected").val();
            var Lineno = $("#DDLLine").find("option:selected").val();
            var FDate = $("#TxtFDate").val();
            var TDate = $("#TxtTDate").val();

            if (KeyNo == "") {
                if (FDate == "" || TDate == "") {
                    alert("Select Date");
                    return;
                }
            }

            $("#DvReport").empty();

            $.ajax(
            {
                type: "GET",
                url: URL + "/FillData",
                contentType: "application/json; charset=utf-8",
                data: { CompCode: JSON.stringify(CompCode), FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate), Lineno: JSON.stringify(Lineno), KeyNo: JSON.stringify(KeyNo) },
                dataType: "json",
                async: false,
                success: function (response) {

                    $("#DvReport").append(response.d);
                },
                failure: function (errMsg) {
                    $('#DvReport').text(errMsg);
                }
            });
        }

        function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {
            var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();
            var KeyNumber = ""
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];

                if ($('#checkboxFormatterStyleMaster-' + CurrRow).is(":checked")) {

                    var StyleID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
                    var BuyerID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'BuyerID');
                    var StyleNO = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleNO');

                    KeyNumber += $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber') + ",";
                }
            }

            BindData(KeyNumber)
        }


        function PrintPanel() {
            var panel = $("#DvReport");
            var printWindow = window.open('', '', 'height=600,width=800,scrollbars=1');
            printWindow.document.write('<html><head><title>DIV Contents</title>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.html());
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

        function BindPremises() {

            $('#ddl_Premises').find('option').remove();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPremises",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                async: false,
                success: function (response) {

                    $.each(response.d, function () {
                        $('#ddl_Premises').append($("<option></option>").attr("value", this.DataID).text(this.DataValue));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindLineNo() {
            var compcode = $("#ddl_Premises").find("option:selected").val();

            $('#DDLLine').find('option').remove();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindLineNo",
                contentType: "application/json; charset=utf-8",
                data: { compcode: JSON.stringify(compcode) },
                dataType: "json",
                async: false,
                success: function (response) {

                    $.each(response.d, function () {
                        $('#DDLLine').append($("<option></option>").attr("value", this.DataID).text(this.DataValue));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }


    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table style="width: 90%">
        <tr>
            <td colspan="2">
                <span id="ctl00_ContentPlaceHolder1_lblRptHeader" style="color: rgb(0, 12, 255);">PLANNED /</span>                           
                             <span id="ctl00_ContentPlaceHolder1_lblRptHeader1" style="color: rgb(210, 60, 11);">ACTUAL</span>
                            <span id="ctl00_ContentPlaceHolder1_lblRptHeader2">PRODUCTION DETAIL</span>

            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td></td>
        </tr>
        <tr>
            <td colspan="2">
                <table style="width: 50%">
                    <tr>
                        <td>Premises</td>

                        <td>Date</td>
                        <td>To</td>
                        <td>Line No</td>
                        <td></td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <select id="ddl_Premises"></select></td>

                        <td>
                            <input type="text" id="TxtFDate" /></td>
                        <td>
                            <input type="text" id="TxtTDate" /></td>
                        <td>
                            <select id="DDLLine" class="DropDown"></select>

                        </td>
                        <td>
                            <select id="ddlReportType">
                                <option value="Planned">Planned</option>
                                <option value="Available">Available</option>
                                <option value="Both" selected="selected" >Both</option>
                            </select>
 
                        </td>
                        <td>
                            <input type="button" id="BtnView" value="View" class="Button" /></td>
                        <td>
                            <input type="button" id="BtnPrint" value="Print" class="Button" /></td>

                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="7" style="text-align: Left;">
                <div id="DvReport"></div>
            </td>
        </tr>

    </table>
</asp:Content>

