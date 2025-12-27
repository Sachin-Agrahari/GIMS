<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ImportModule_TrimsBondDetails_BondDetailsReport" Codebehind="BondDetailsReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <script type="text/javascript">
        var URL = "BondDetailsReport.aspx";

        $(document).ready(function () {

            $('#txtCI_FromDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
                changeMonth: true,
                changeYear: true,
                onSelect: function (dateText) {
                    BindCINO();
                }
            }).datepicker("setDate", "-20");

            $('#txtCI_ToDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
                changeMonth: true,
                changeYear: true,
                onSelect: function (dateText) {
                    BindCINO();
                }
            }).datepicker("setDate", "0");

            BindVendor();
            BindCINO();

            $("#btnView").click(function () {
                BindReport();
            });

            $("#btnPrint").click(function () {
                PrintReport();
            });

            $("#btnSave").click(function () {
                Save(0);
            });

            $("#btnBondPrint").click(function () {

                var CINo = GetSelectedItemValuefromDropDown("dvCINo");
                if (CINo == "") {
                    alert("Select CINo");
                    return;
                }

                var CertificateNo = $("#txtCertificateNo").val();

                if (CertificateNo == "") {
                    alert("Enter CertificateNo ")
                    return;
                }
                var pageURL = "/Reports/ReportGetData.aspx?ReportName=ImportBOND_Detail&CINo=" + CINo + "";

                var $dialog = $('<div></div>')
                               .html('<iframe style="border: 0px; " src="' + pageURL + '" width="100%" height="100%"></iframe>')
                               .dialog({
                                   autoOpen: true,
                                   modal: true,
                                   //show: 'blind',
                                   //hide: 'blind',
                                   height: 700,
                                   width: "1200px",
                                   title: "Print Bond Print"
                               }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

            });

        });

        function Save(Type) {
            var CINo = GetSelectedItemValuefromDropDown("dvCINo");
            if (CINo == "") {
                alert("Select CINo");
                return;
            }
            var Grdmaindata = GetValue(Type);

            if (Grdmaindata.length > 0) {             

                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRecord",
                    data: "{Grddata:" + JSON.stringify(Grdmaindata) + ",MasterUpdate:" + JSON.stringify(Type) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        if (response.d != '0') {
                            if (confirm('Do you want to update country of origin in master ?')) {
                                Save(1);
                            }                            
                        }
                        else
                            alert('Record Saved successfully ! ');

                        BindReport()
                    }
                });

            }
        }

        function BindReport() {
            var CINo = GetSelectedItemValuefromDropDown("dvCINo");
            if (CINo == "") {
                alert("Select CINo");
                return;
            }
            $("#DvReportEdit").empty();
            $("#DvReport").empty();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindReport",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: { CINO: JSON.stringify(CINo) },
                dataType: "json",
                success: function (response) {

                    var RData = response.d.split('-Split-');

                    $("#DvReportEdit").append(RData[0]);

                    $("#DvReport").append(RData[1]);

                    $('#txtDated').datepicker({
                        dateFormat: 'dd-M-yy',
                        maxDate: 0,
                        changeMonth: true,
                        changeYear: true
                    }).datepicker("setDate", "0");

                    BindTransporter();

                    var hdVendor = $("#hdVendor").val();
                    $("#dvVendor").igCombo("value", hdVendor);

                  
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function GetValue() {

            var GridJdata = new Array();
            var Arrindex = 0;
            var RowNo = 1;
            var DebitCount = 0;
            $('#tblEditReport > tbody  > tr').each(function (index, tr) {

                var paymentType = $("#ddlpaymentType-" + RowNo).find("option:selected").text().trim();
                var Accessory = $("#lblAccessory-" + RowNo).text();
                var Dated = $("#txtDated").val();
                var TransporterID = GetSelectedItemValuefromDropDown("dvTransporter");
                var CINo = GetSelectedItemValuefromDropDown("dvCINo");
                if (CINo == "") {
                    alert("Select CINo");
                    return;
                }
                var AliasName = $("#txtAliasName-" + RowNo).val();
                var CertificateNo = $("#txtCertificateNo").val();
                var VendorCountry = $("#txtVendorCountry").val();

                GridJdata[Arrindex] = {
                    "CINo": CINo
                    , "paymentType": paymentType
                    , "CertificateNo": CertificateNo
                    , "Accessory": Accessory
                    , "Dated": Dated
                    , "TransporterID": TransporterID
                    , "AliasName": AliasName
                    , "VendorCountry": VendorCountry
                  
                }
                Arrindex += 1;

                RowNo += 1;
            });

            //if (DebitCount > 0) {
            //    alert('Please select party !');
            //    return "";
            //}

            return GridJdata;
        }


        function PrintReport() {

            var panel = document.getElementById("DvReport");
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
            printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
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
            printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }');
            printWindow.document.write('</style><title>Fabric Status Report</title>');
            printWindow.document.write('</head><body>');
            printWindow.document.write('<br/><br/>' + panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();



            // setTimeout(function () {
            printWindow.print();
            //   }, 1000);
            // setTimeout(function () {
            printWindow.close();
            //}, 500);
            return false;

        }

        function BindVendor() {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindVendor",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {
                    var sou = response.d;
                    var MultiPremises = 0;

                    $("#dvVendor").igCombo({
                        dataSource: sou,
                        width: 250,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        locale: {
                            placeHolder: "Vendor",
                        },
                        dropDownOrientation: "bottom",
                        headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlProdCheckAll' onchange='CheckedAllItems(this,\"ddlLocation\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: (MultiPremises == 1 ? true : false),
                            showCheckboxes: (MultiPremises == 1 ? true : false),
                        },

                    });

                    $(document).delegate("#dvVendor", "igcomboselectionchanged", function (evt, ui) {
                        BindCINO();
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });


        }

        function BindTransporter() {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindTransporter",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {
                    var sou = response.d;
                    var MultiPremises = 0;

                    $("#dvTransporter").igCombo({
                        dataSource: sou,
                        width: 230,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        locale: {
                            placeHolder: "Transporter",
                        },
                        dropDownOrientation: "bottom",
                        headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlProdCheckAll' onchange='CheckedAllItems(this,\"ddlLocation\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: (MultiPremises == 1 ? true : false),
                            showCheckboxes: (MultiPremises == 1 ? true : false),
                        },

                    });


                    var hdTrans = $("#hdTrans").val();
                    $("#dvTransporter").igCombo("value", hdTrans);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }


        function GetSelectedItemValuefromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems = items[index].data.DataID
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        function BindCINO() {

            var Vendor = GetSelectedItemValuefromDropDown("dvVendor");
            var FDate = $("#txtCI_FromDate").val();
            var TDate = $("#txtCI_ToDate").val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindCINO",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: { Vendor: JSON.stringify(Vendor), FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate) },
                dataType: "json",
                success: function (response) {
                    var sou = response.d;
                    var MultiPremises = 0;

                    $("#dvCINo").igCombo({
                        dataSource: sou,
                        width: 170,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Please select a Item",
                        dropDownOrientation: "bottom",
                        headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlProdCheckAll' onchange='CheckedAllItems(this,\"ddlLocation\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        multiSelection: {
                            enabled: (MultiPremises == 1 ? true : false),
                            showCheckboxes: (MultiPremises == 1 ? true : false),
                        },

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
    <table>
        <tr>
            <td colspan="7">
                <h2>Import Trims Bond Details</h2>
            </td>
        </tr>
        <tr>
            <td>Vendor
            </td>
            <td>
                <div id="dvVendor"></div>
            </td>
            <td>CI Date
            </td>
            <td>
                <input id="txtCI_FromDate" type="text" style="width: 80px;" />To
                <input id="txtCI_ToDate" type="text" style="width: 80px;" />
            </td>
            <td>CI No.
            </td>
            <td>
                <div id="dvCINo"></div>
            </td>
            <td>
                <input id='btnSave' type='button' value='Save' />
                <input id="btnView" type="button" value="View" />

                <input id="btnPrint" type="button" value="Print" />
                <input id="btnBondPrint" type="button" value="Bond Print" />
            </td>
        </tr>
        <tr>
            <td colspan="7">
                <div id="DvReportEdit">
                </div>
                <div id="DvReport">
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

