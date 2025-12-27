<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="Production_Report_IE_FR_ExportData_FRExport" CodeBehind="FRExport.aspx.cs" %>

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

            BindMultiPremises("DV_Premises", 0, {
                dropDownWidth: 200, dropDownHeight: 400, checkboxes: false, width: 150, height: 25, placeHolder: 'Premises ...'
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

            $(document).delegate("#DV_Premises", "igcomboselectionchanged", function (evt, ui) {
                GetTime_Confirm();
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

            $("#chkConfirm").change(function () {
                if ($("#chkConfirm").prop('checked')) {
                    $("#DV_Premises").igCombo({ disabled: false });
                    $("#btnConfirm").show();
                    $("#btnPreview").show();
                    $(".ClassToData").hide();
                }
                else {
                    $("#DV_Premises").igCombo({ disabled: true });
                    $("#btnConfirm").hide();
                    $("#btnPreview").hide();
                    $(".ClassToData").show();
                }
            });
            $("#btnConfirm").click(function () {
                var CompCode = $("#DV_Premises").igCombo("value");
                var FromDate = $('#txtFromDate').val();
                var ToDate = $('#txtToDate').val();

                $.ajax({
                    type: "POST",
                    url: "FRExport.aspx/SetConfirm_Time",
                    contentType: "application/json; charset=utf-8",
                    async: false,
                    data: JSON.stringify({ CompCode: CompCode, FromDate: FromDate, ToDate: ToDate }),
                    dataType: "json",
                    success: function (response) {
                        alert(response.d);
                        GetTime_Confirm()
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
            });
            $("#btnPreview").click(function () {
                var CompCode = $("#DV_Premises").igCombo("value");
                var FromDate = $('#txtFromDate').val();
                Linkurl = "/Production/Report/DOPReport/DOP_Mail.aspx?DDate=" + FromDate + "&CompCode=" + CompCode + "&ShowHTML=1";
                window.open(Linkurl, '_blank', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
            });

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

                if ($("#chkFRStyle").prop('checked'))
                    generateCsv(13, "FRStyle");

                if ($("#chkOBCMShipped").prop('checked'))
                    generateCsv(14, "OBCMShipped");

                if ($("#chkOBCMUnShipped").prop('checked'))
                    generateCsv(15, "OBCMUnShipped");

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

        function GetTime_Confirm() {

            var CompCode = $("#DV_Premises").igCombo("value");
            var FromDate = $('#txtFromDate').val();
            var ToDate = $('#txtToDate').val();

            $.ajax({
                type: "GET",
                url: "FRExport.aspx/GetConfirm_Time",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: { CompCode: JSON.stringify(CompCode), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate) },
                dataType: "json",
                success: function (response) {
                    if (response.d.length == 0) {
                        $("#lblConfirm").text("Pending");
                        //  $("#chkConfirm").prop('checked', false);
                    }
                    else {
                        $.each(response.d, function () {
                            if (this.DataID == "1") {
                                $("#lblConfirm").text(this.DataName);
                                //$("#chkConfirm").prop('checked', true);
                            }
                            else {
                                $("#lblConfirm").text("Pending");
                                //  $("#chkConfirm").prop('checked', false);
                            }
                        });
                    }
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

            if ($("#chkFRStyle").prop('checked'))
                CheckSelType = 1;

             if ($("#chkOBCMShipped").prop('checked'))
                    CheckSelType = 1;

             if ($("#chkOBCMUnShipped").prop('checked'))
                     CheckSelType = 1;

            if (CheckSelType == 0) {
                alert('Please Select at least one record from type of CSV !');
                return false;
            }

        }

        function BindMultiPremises(Ctrl, PartyType, args) {

            args = args || {};
            args.dropDownWidth = args.dropDownWidth || 400;
            args.dropDownHeight = args.dropDownHeight || 400;
            args.checkboxes = args.checkboxes || false;
            args.width = args.width || 200;
            args.height = args.height || 22;
            args.placeHolder = args.placeHolder || '';
            args.searchMode = args.searchMode || 'startsWith';
            args.autoComplete = args.autoComplete || false;
            args.visibleItemsCount = args.visibleItemsCount || 15;
            PartyType = PartyType || 1;

            var URL = "";
            $.get('/URL.txt', function (data) {
                URL = data.trim();
                URL += "/Api/Premises/BindPremises"
                $.get(URL, function (data) {
                    var sou = data;

                    $("#" + Ctrl).igCombo({
                        dataSource: sou,
                        width: args.width,
                        height: args.height,
                        dropDownWidth: args.dropDownWidth,
                        dropDownHeight: args.dropDownHeight,
                        textKey: "PremisesName",
                        valueKey: "CompCode",
                        filteringType: "local",
                        visibleItemsCount: 15,
                        filteringCondition: args.searchMode,
                        autoSelectFirstMatch: false,
                        disabled: true,
                        //highlightMatchesMode: "contains",                
                        //dropDownOrientation: "bottom",
                        // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: false,
                            showCheckboxes: false,
                        },
                        locale: { placeHolder: args.placeHolder }
                    });


                    //$("#" + Crtl).jqxComboBox({
                    //    dropDownWidth: args.dropDownWidth, dropDownHeight: args.dropDownHeight, selectedIndex: -1, displayMember: "Alias"
                    //    , valueMember: "Id", checkboxes: args.checkboxes, source: sou, width: args.width, height: args.height
                    //    , placeHolder: args.placeHolder, searchMode: args.searchMode, autoComplete: args.autoComplete, selectionMode: "dropDownList"

                    //});
                });


            }, 'text');

        };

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
                <td><b style="vertical-align: top;" class="ClassToData">To Date</b>
                    <input id="txtToDate" type="text" class="ClassToData" /></td>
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
                <td colspan="6">
                    <fieldset>
                        <legend>
                            <input id="chkConfirm" type="checkbox" />
                            Manpower Report Confirmation </legend>
                        <table>
                            <tr>
                                <td>
                                    <div id="DV_Premises"></div>
                                </td>
                                <td>
                                    <input id="btnPreview" value="Preview" class="btnNew" style="display: none;" type="button" />
                                    <input id="btnConfirm" value="Confirm" class="btnNew" style="display: none;" type="button" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <label id="lblConfirm" style="color: red;"></label>
                                </td>
                            </tr>
                        </table>


                    </fieldset>
                </td>
                <%--         <td colspan="2"><b style="vertical-align: top; width: 57px; display: inline-block;">Premises</b>

                   
                </td>
                <td>&nbsp;</td>
                <td>
                    <input id="btnConfirm" value="Confirm" class="btnNew" type="button" />
             
                </td>
                <td></td>
                <td></td>--%>
            </tr>
            <tr>
                <td colspan="7"></td>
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
                <td>
                    <label>
                        <input id="chkOBCMShipped" type="checkbox" />
                        OB/CM Data CSV (Shipped)
                    </label>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>
                    <label>
                        <input id="chkOBCMUnShipped" type="checkbox" />
                        OB/CM Data CSV (Un-Shipped)
                    </label>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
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
                        Update Plan through PPP(Last Run
                        <label id="lblPPPTime" style="color: red;"></label>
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
                        <input id="chkFRStyle" type="checkbox" />
                        Download FR Style Data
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

