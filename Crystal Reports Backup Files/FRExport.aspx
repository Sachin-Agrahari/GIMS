<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_IE_FR_ExportData_FRExport" CodeBehind="FRExport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>


    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>


    <script type="text/javascript">
        $(document).ready(function () {

            GetTime();
            $('#txtFromDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");
            $('#txtToDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");

            BindMultiPartyApi("DV_Buyer", 1, {
                dropDownWidth: 200, dropDownHeight: 400, checkboxes: true, width: 150, height: 25, placeHolder: 'Buyer ...'
                , searchMode: 'containsignorecase', autoComplete: true
            });

            $("#DV_Style").igCombo({
                dataSource: null,
                width: 150,
                height: 25,
            });

            $(document).delegate("#DV_Buyer", "igcomboselectionchanged", function (evt, ui) {

                var Buyer = $("#DV_Buyer").igCombo("value");
                if (Buyer == "") {
                    Buyer = 0;
                }

                BindStyle(0, Buyer);

            });

            //BindBuyerApi();

            //$("#DV_Style").jqxComboBox({
            //    width: 200, height: 22
            //});


            //$('#DV_Buyer').on('select', function (event) {
            //    var args = event.args;
            //    if (args != undefined) {
            //        var item = event.args.item;
            //        if (item != null) {
            //            var BuyerId = GetValue("DV_Buyer");
            //           // BindStyleApi(BuyerId);

            //            BindApiStyle("DV_Style", BuyerId, 1, 0, { checkboxes: true });

            //            // BindStyle(0);
            //        }
            //    }
            //});

            $('#btnExport').click(function () {
                if (ValidateDownload() == false)
                    return;

                if ($("#chkOrder").prop('checked'))
                    generateCsv(5, "Orders");

                if ($("#chkUpdate").prop('checked'))
                    generateCsv(2, "Update");

                if ($("#chkImageAttach").prop('checked'))
                    generateCsv(3, "ImageAttach");

                if ($("#chkEvent").prop('checked'))
                    generateCsv(1, "TNA");

                if ($("#chkProduct").prop('checked'))
                    generateCsv(4, "Products");


                if ($("#chkIEData").prop('checked'))
                    generateCsv(6, "SewingIEData");

                if ($("#chkCuttingDone").prop('checked'))
                    generateCsv(7, "CuttingDone");

                if ($("#chkCuttingReturn").prop('checked'))
                    generateCsv(8, "CuttingReturn");

                if ($("#chkCuttingIssue").prop('checked'))
                    generateCsv(9, "CuttingIssue");

                if ($("#chkSewingData").prop('checked'))
                    generateCsv(10, "SewingData");

                if ($("#chkManpowerDataTransferToFR").prop('checked'))
                    generateCsv(11, "SewingData");

                if ($("#chkPPP").prop('checked'))
                    generateCsv(12, "PPP");

            });


        });

        function BindStyle(StyleID, BuyerId) {
            BindApiMultiStyle("DV_Style", "DV_Style", BuyerId, 0, 3, {
                dropDownWidth: 250, dropDownHeight: 400, width: 180, checkboxes: true, CreateStyle: false, height: 25, placeHolder: 'Style ...'
                          , searchMode: 'containsignorecase', autoComplete: true
            });
        }
        function GetTime() {
            $.ajax({
                type: "GET",
                url: "FRExport.aspx/GetManpowerTransfer_Time",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {
                    
                    $.each(response.d, function () {
                        if (this.DataID == "MNP")
                            $("#lblTime").text(this.DataName);

                        if (this.DataID == "PPP")
                            $("#lblPPPTime").text(this.DataName);
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function generateCsv(ReportType, ReportName) {

            // var style = GetSelectedItemfromDropDown("DV_Style");
            var style = ($("#DV_Style").igCombo("value") == "" ? "0" : $("#DV_Style").igCombo("value")).toString();


            var FromDate = $('#txtFromDate').val();
            var ToDate = $('#txtToDate').val();

            $.ajax({
                type: "GET",
                url: "FRExport.aspx/BindReport",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: { style: JSON.stringify(style), ReportType: JSON.stringify(ReportType), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate) },
                dataType: "json",
                success: function (response) {
                    if (ReportType == 11 || ReportType == 12)
                        alert("Done");
                    else {
                        var sou = response.d;
                        // window.open('data:application/csv,' + escape(sou));
                        //   downloadCSV(sou, ReportName + ".csv");

                        var link = document.createElement("A");
                        link.href = 'data:application/csv,' + escape(sou);
                        link.download = ReportName + ".csv";
                        link.target = '_blank';
                        document.body.appendChild(link);
                        link.click();
                        document.body.removeChild(link);
                    }
                    GetTime();
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function downloadCSV(csv, filename) {
            var csvFile;
            var downloadLink;

            // CSV file
            csvFile = new Blob([csv], { type: "text/csv" });

            // Download link
            downloadLink = document.createElement("a");

            // File name
            downloadLink.download = filename;

            downloadLink.target = '_blank';
            // Create a link to the file
            downloadLink.href = window.URL.createObjectURL(csvFile);

            // Hide download link
            downloadLink.style.display = "none";

            // Add the link to DOM
            document.body.appendChild(downloadLink);

            // Click download link
            downloadLink.click();
            downloadLink.body.removeChild(link);

            //var link = document.createElement("A");
            //link.href = uri + base64(workbookXML);
            //link.download = wbname || 'Workbook.xls';
            //link.target = '_blank';

            //link.click();
            //document.body.removeChild(link);
        }

        function GetSelectedItemfromDropDown(Dropdown) {
            var items = $("#" + Dropdown).jqxComboBox('getCheckedItems');
            var checkedItems = "";
            var checkedText = "";
            $.each(items, function (index) {
                checkedItems += this.value + ",";
                checkedText += this.label + ",";
            });

            $("#" + Dropdown).attr('title', checkedText);
            return checkedItems;

        }

        function ValidateDownload() {
            //var BuyerId = GetValue("DV_Buyer");
            var BuyerId = ($("#DV_Buyer").igCombo("value") == "" ? "0" : $("#DV_Buyer").igCombo("value"));

            //if (BuyerId == 0 || BuyerId == "") {
            //    alert('Please Select Buyer to Download CSV !');
            //    return false;
            //}

            var style = ($("#DV_Style").igCombo("value") == "" ? "0" : $("#DV_Style").igCombo("value"));
            //  var style = GetSelectedItemfromDropDown("DV_Style");
            if (style == "") {
                alert('Please Select Style to Download CSV !');
                return false;
            }

            var CheckSelType = 0;

            if ($("#chkOrder").prop('checked'))
                CheckSelType = 1;

            if ($("#chkUpdate").prop('checked'))
                CheckSelType = 1;

            if ($("#chkImageAttach").prop('checked'))
                CheckSelType = 1;

            if ($("#chkEvent").prop('checked'))
                CheckSelType = 1;

            if ($("#chkProduct").prop('checked'))
                CheckSelType = 1;

            if ($("#chkIEData").prop('checked'))
                CheckSelType = 1;

            if ($("#chkCuttingDone").prop('checked'))
                CheckSelType = 1;

            if ($("#chkCuttingReturn").prop('checked'))
                CheckSelType = 1;

            if ($("#chkCuttingIssue").prop('checked'))
                CheckSelType = 1;

            if ($("#chkSewingData").prop('checked'))
                CheckSelType = 1;

            if ($("#chkManpowerDataTransferToFR").prop('checked'))
                CheckSelType = 1;

            if ($("#chkPPP").prop('checked'))
                CheckSelType = 1;

            if (CheckSelType == 0) {
                alert('Please Select at least one record from type of CSV !');
                return false;
            }

        }

    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <h2>Export FR Data </h2>
    </div>
    <div>
        <table>
            <tr>
                <td>
                    <b style="vertical-align: top;">From Date</b>
                    <input id="txtFromDate" type="text" />
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td><b style="vertical-align: top;">To Date</b>
                    <input id="txtToDate" type="text" /></td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td colspan="2"><b style="vertical-align: top; width: 57px; display: inline-block;">Buyer</b>

                    <%-- </td>
                <td>--%>
                    <div id="DV_Buyer"></div>
                </td>
                <td>&nbsp;</td>
                <td colspan="2"><b style="vertical-align: top; width: 40px; display: inline-block;">Style</b>

                    <%--  </td>
                <td>--%>
                    <div id="DV_Style"></div>
                </td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td>&nbsp;</td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>

            <tr>
                <td>
                    <label>
                        <input id="chkOrder" type="checkbox" />
                        Order CSV
                    </label>
                </td>
                <td></td>
                <td>&nbsp;</td>
                <td>
                    <label>
                        <input id="chkIEData" type="checkbox" />
                        Sewing IE Data CSV 
                    </label>
                </td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <label>
                        <input id="chkUpdate" type="checkbox" />
                        Update CSV</label>
                </td>
                <td></td>
                <td>&nbsp;</td>
                <td>
                    <label>
                        <input id="chkCuttingDone" type="checkbox" />
                        Cutting Done CSV 
                    </label>
                </td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <label>
                        <input id="chkImageAttach" type="checkbox" />
                        ImageAttach CSV</label>
                </td>
                <td></td>
                <td>&nbsp;</td>
                <td>
                    <label>
                        <input id="chkCuttingReturn" type="checkbox" />
                        Cutting Return CSV 
                    </label>
                </td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <label>
                        <input id="chkEvent" type="checkbox" />
                        TNA CSV
                    </label>
                </td>
                <td></td>
                <td>&nbsp;</td>
                <td>
                    <label>
                        <input id="chkCuttingIssue" type="checkbox" />
                        Cutting Issue CSV 
                    </label>
                </td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <label>
                        <input id="chkProduct" type="checkbox" />
                        Product CSV 
                    </label>
                </td>
                <td></td>
                <td>&nbsp;</td>
                <td>
                    <label>
                        <input id="chkSewingData" type="checkbox" />
                        Sewing Data CSV 
                    </label>
                </td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td colspan="4">
                    <label>
                        <input id="chkManpowerDataTransferToFR" type="checkbox" />
                        Manpower Data Transfer To FR (Last Run
                        <label id="lblTime" style="color: red;"></label>
                        )
                    </label>
                </td>

                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td colspan="4">
                    <label>
                        <input id="chkPPP" type="checkbox" />
                        Update Plan through PPP(Last Run <label id="lblPPPTime" style="color: red;"></label>)
                    </label>
                </td>

                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td></td>
                <td></td>
                <td>&nbsp;</td>
                <td>
                    <input id="btnExport" value="Export" class="btnNew" type="button" /></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
        </table>
    </div>
</asp:Content>

