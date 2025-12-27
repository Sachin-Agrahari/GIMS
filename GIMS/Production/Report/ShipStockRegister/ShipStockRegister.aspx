<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Production_Report_ShipStockRegister" Codebehind="ShipStockRegister.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>

    <script type="text/javascript">
        var URL = 'ShipStockRegister.aspx';

        $(document).ready(function () {

            $('#txtFromDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "-20");

            $('#txtToDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");

            //$('#txtDate').datepicker({
            //    dateFormat: 'dd-M-yy',
            //    maxDate: 0,
            //    changeMonth: true,
            //    changeYear: true,
            //}).datepicker("setDate", "0");

            $('#BtnExecute').click(function () {
                BindReport("", "", "", 1);
            });

            $('#txtFromDate').change(function () {
                //BindVendor();
            });
            $('#txtToDate').change(function () {
                // BindVendor();
            });
            $('#DDLCompany').change(function () {
                //  BindVendor();
            });

            $('#chkShip').change(function () {
                if (this.checked) {
                    $("#txtSaleQty").prop("disabled", false);
                }
                else
                    $("#txtSaleQty").prop("disabled", true);
            });

            $('#chkProd').change(function () {
                if (this.checked) {
                    $("#txtProdQty").prop("disabled", false);
                }
                else
                    $("#txtProdQty").prop("disabled", true);
            });

            $('#btnSave').click(function () {


                var InvNo = $("#lblInvNo").text();
                var Compcode = $("#hdcompcode").val();
                var Chorddt = $("#txtDate").val();
                var GroupPackQty = $("#txtProdQty").val();
                var ShipQty = $("#txtSaleQty").val();

                var chkProd = $('#chkProd').prop("checked") == true ? 1 : 0;
                var chkShip = $('#chkShip').prop("checked") == true ? 1 : 0;
                var chkCancel = $('#chkCancel').prop("checked") == true ? 1 : 0;

                $.ajax(
                {
                    type: "GET",
                    url: URL + "/SaveData",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        InvNo: JSON.stringify(InvNo), DDate: JSON.stringify(Chorddt), Compcode: JSON.stringify(Compcode), PackQty: JSON.stringify(GroupPackQty)
                        , ShipQty: JSON.stringify(ShipQty), chkProd: JSON.stringify(chkProd), chkShip: JSON.stringify(chkShip), chkCancel: JSON.stringify(chkCancel)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {

                        alert(response.d);

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });


            });

        });

        function OnLoadCallMethod(Type) {
            $("#HType").val(Type);

            if (Type == "1") {
                $('#txtFromDate').datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: '01-Apr-2018',
                    changeMonth: true,
                    changeYear: true,
                }).datepicker("setDate", "-20");
            }

            BindCompany();
            BindReport("", "", "", 1);
        }

        function BindReport(compcode, fromDate, toDate, Op) {
            var Party = GetValue('DV_Party');// $('#DDLParty').find('option:selected').val();
            var Type = "0";
            var FromDate = "";
            var ToDate = "";
            var Company = "";
            var Opening = "1";
            if (compcode == "") {
                Type = $('#HType').val();
                FromDate = $('#txtFromDate').val();
                ToDate = $('#txtToDate').val();
                Company = $('#DDLCompany').find('option:selected').val();
            }
            else {
                Type = "0";
                FromDate = fromDate;
                ToDate = toDate;
                Company = compcode;
                Opening = Op;
            }

            $.ajax({
                type: "GET",
                url: URL + "/BindReport",
                contentType: "application/json; charset=utf-8",
                data: {
                    FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Company: JSON.stringify(Company)
                        , Party: JSON.stringify(Party), Type: JSON.stringify(Type), Opening: JSON.stringify(Opening)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;

                    if (compcode == "") {
                        $('#MainDiv').html('');
                        $('#Printarea').html('');

                        $('#MainDiv').append(sou);

                        var pDiv = sou.toString().replace("Tblmain", "Tblmn").replace(/display:none;/g, "").replace(/rowspan/g, "R");

                        $('#Printarea').append(pDiv);

                        var table = $('#Tblmain').DataTable({
                            "scrollY": "400px",
                            "scrollCollapse": true,
                            "paging": false,
                            "scrollX": false,
                            "ordering": false,
                        });
                    }
                    else {
                        $('#divpop').html('');
                        $("#divpop").append(sou);
                        $("#divpop").dialog({
                            autoOpen: false,
                            modal: true,
                            resizable: false,
                            position: ['center', 'center'],
                            //show: 'blind',
                            //hide: 'blind',
                            height: 550,
                            width: "92%",
                            title: "Report"

                        });
                        $("#divpop").dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
                    }

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function ExportReport() {
            var html = $("#Printarea").html();
            window.open('data:application/vnd.ms-excel,' + escape(html));
        }

        function PrintReport() {

            var panel = document.getElementById("Printarea");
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
            printWindow.document.write('</style>');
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

        function BindCompany() {

            var Type = $('#HType').val();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindCompany",
                contentType: "application/json; charset=utf-8",
                data: { Type: JSON.stringify(Type) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLCompany').html('');
                    $.each(response.d, function () {
                        $('#DDLCompany').append($("<option></option>").attr("value", this.Id).text(this.CompanyName));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindVendor() {

            var FromDate = $('#txtFromDate').val();
            var ToDate = $('#txtToDate').val();
            var Company = $('#DDLCompany').find('option:selected').val();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindParty",
                contentType: "application/json; charset=utf-8",
                data: { FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Company: JSON.stringify(Company) },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;
                    $("#DV_Party").jqxComboBox({
                        dropDownWidth: 300,
                        selectedIndex: -1, displayMember: "Vendor"
                        , valueMember: "Id", source: sou, width: 200
                        , placeHolder: "Vendor", autoComplete: true, selectionMode: "dropDownList"
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function OpenReport(CurrRow) {
            var Datatype = $('#HDatatype' + CurrRow).val();
            var Vendor = $('#HVendor' + CurrRow).val();
            var CompCode = $('#HCompCode' + CurrRow).val();
            var Tax_Invoice_No = $('#HTax_Invoice_No' + CurrRow).val();
            var MatType = 'F';
            if (Datatype == 'Fabric')
                MatType = 'F';
            else if (Datatype == 'Accessory')
                MatType = 'A';
            else if (Datatype == 'Production')
                MatType = 'P';
            print(Tax_Invoice_No, CompCode, MatType);
        }

        function print(ChallanNo, Compcode, HMatType) {
            var page = "/Reports/TaxInvoicePrint.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + HMatType + "";
            window.open(page, "popUpWindow" + ChallanNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
        }

        function OpenChallanReport(ChallanNo, CurrRow) {
            var Datatype = $('#HDatatype' + CurrRow).val();
            var Vendor = $('#HVendor' + CurrRow).val();
            var CompCode = $('#HCompCode' + CurrRow).val();
            var Tax_Invoice_No = $('#HTax_Invoice_No' + CurrRow).val();
            var MatType = 'F';
            if (Datatype == 'Fabric')
                MatType = 'F';
            else if (Datatype == 'Accessory')
                MatType = 'A';
            else if (Datatype == 'Production')
                MatType = 'P';

            printChallan(ChallanNo, CompCode, MatType);
        }

        function printChallan(ChallanNo, CompCode, MatType) {
            var page = "";

            if (MatType == "F")
                page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=F&Compcode=" + CompCode + "&ReportName=Fabric&Option=0";
            else if (MatType == "A")
                page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=A&Compcode=" + CompCode + "&ReportName=Accessory&Option=0";
            else if (MatType == "P")
                page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=P&Compcode=" + CompCode + "&ReportName=Production&Option=0";

            window.open(page, "popUpWindow" + ChallanNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
        }

        function OpenDownloadAll(CurrRow) {
            var Datatype = $('#HDatatype' + CurrRow).val();
            var Vendor = $('#HVendor' + CurrRow).val();
            var CompCode = $('#HCompCode' + CurrRow).val();
            var Tax_Invoice_No = $('#HTax_Invoice_No' + CurrRow).val();

            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindInvoiceDetail",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        Datatype: JSON.stringify(Datatype), Vendor: JSON.stringify(Vendor), CompCode: JSON.stringify(CompCode)
                        , Tax_Invoice_No: JSON.stringify(Tax_Invoice_No)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var MatType = 'F';
                        if (Datatype == 'Fabric')
                            MatType = 'F';
                        else if (Datatype == 'Accessory')
                            MatType = 'A';
                        else if (Datatype == 'Production')
                            MatType = 'P';

                        var AllChallanNo = '';
                        $.each(response.d, function () {
                            AllChallanNo += this.ChallanNo + ',';

                        });

                        var lastChar = AllChallanNo.slice(-1);
                        if (lastChar == ',') {
                            AllChallanNo = AllChallanNo.slice(0, -1);
                        }

                        var page = "";
                        if (MatType == "F")
                            page = "/Reports/PrintReport.aspx?ChallanNo=" + AllChallanNo + "&MatType=F&Compcode=" + CompCode + "&ReportName=Fabric&Option=0";
                        else if (MatType == "A")
                            page = "/Reports/PrintReport.aspx?ChallanNo=" + AllChallanNo + "&MatType=A&Compcode=" + CompCode + "&ReportName=Accessory&Option=0";
                        else if (MatType == "P")
                            page = "/Reports/PrintReport.aspx?ChallanNo=" + AllChallanNo + "&MatType=P&Compcode=" + CompCode + "&ReportName=Production&Option=0";

                        window.open(page, "popUpWindow" + AllChallanNo, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
        }

        function OpenPopup(Compcode, InvNo, Chorddt, GroupPackQty, ShipQty) {

            $("#lblInvNo").text(InvNo);
            $("#hdcompcode").val(Compcode);
            $("#txtDate").val(Chorddt);
            $("#txtProdQty").val(GroupPackQty);
            $("#txtSaleQty").val(ShipQty);

            var Type = $('#HType').val();


            $.ajax(
            {
                type: "GET",
                url: URL + "/GetEdit",
                contentType: "application/json; charset=utf-8",
                data: { InvNo: JSON.stringify(InvNo), DDate: JSON.stringify(Chorddt), Compcode: JSON.stringify(Compcode) },
                dataType: "json",
                async: false,
                success: function (response) {

                    $.each(response.d, function () {

                        if (this.Packing != "0") {
                            $('#chkProd').prop("checked", true);
                            $('#txtProdQty').val(this.Packing);
                            $('#txtProdQty').prop("disabled", false);
                        }
                        else {
                            $('#chkProd').prop("checked", false);
                            $('#txtProdQty').prop("disabled", true);
                        }

                        if (this.ShipTaken == "True") {
                            $('#chkShip').prop("checked", true);
                            $('#txtSaleQty').val(this.ShipQty);
                            $('#txtSaleQty').prop("disabled", false);
                        }
                        else {
                            $('#chkShip').prop("checked", false);
                            $('#txtSaleQty').prop("disabled", true);
                        }

                        if (this.Cancel == "1")
                            $('#chkCancel').prop("checked", true);

                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });



            $("#DvEdit").dialog({
                autoOpen: true,
                modal: true,
                //show: 'blind',
                //hide: 'blind',
                height: 200,
                width: 600,
                title: "Edit..."
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }

    </script>

    <style type="text/css">
        td.details-control {
            background: url('/images/details_open.png') no-repeat center center;
            cursor: pointer;
        }

        tr.shown td.details-control {
            background: url('/images/details_close.png') no-repeat center center;
        }

        .HeadTd {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
        }

        .TxtDate {
            width: 69px;
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid #e0d4d4;
            height: 23px;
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

        /*a {
            text-decoration: none;
            color: black;
        }*/

        .DropDown {
            font-family: Calibri;
            border: 1px solid gray;
            height: 25px;
            width: 150px;
            font-size: 12px;
        }

        td.details-control {
            background: url('/images/details_open.png') no-repeat center center;
            cursor: pointer;
            padding-left: 27px !important;
        }

        .DownLoadAll {
            background: url('/images/download.png') no-repeat center center;
            cursor: pointer;
            padding-left: 27px !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HType" />
    <table>

        <tr>
            <td style="width: 160px;">
                <select id="DDLCompany" class="DropDown">
                    <option value="0">-Select-</option>
                </select>
            </td>
            <td style="font-family: Calibri; font-size: 12px; width: 200px"><b>From</b>
                <input type="text" id="txtFromDate" class="TxtDate" /><b>To </b>
                <input type="text" id="txtToDate" class="TxtDate" />

            </td>

            <td style="width: 20px;"><%--<b>Vendor</b>--%>
                <%--<select id="DDLParty" class="DropDown">
                    <option value="0">-Select-</option>
                </select>--%>
                
            </td>

            <td>
                <div id="DV_Party">
                </div>
            </td>

            <td></td>

            <td></td>

            <td></td>

            <td></td>
            <td class="HeadTd">
                <input type="button" id="BtnExecute" value="Execute" class="btnNew" />

            </td>

        </tr>
        <tr>
            <td colspan="8" style="width: 570px;">
                <hr style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 0em 0; padding: 0; width: 115%" />

            </td>
            <td align="right">
                <img src="../../../images/excel_icon.jpg" onclick="javascript:ExportReport();" alt="Export" style="width: 20px; height: 20px;" title="Export to Excel.." />
                <img src="../../../images/printerImage.jpg" onclick="javascript:PrintReport();" alt="Print" style="width: 20px; height: 20px;" title="Print Report.." />

            </td>
        </tr>
        <tr>
            <td colspan="9">
                <div id="MainDiv" style="width: 800px;">
                </div>

                <div id="Printarea" style="display: none">
                </div>

            </td>
        </tr>

    </table>

    <div id="divpop" style="display: none;">
    </div>

    <div id="DvEdit" style="display: none;">
        <table style="width: 100%;">
            <tr>
                <td style="font-weight: bold;">Inv No</td>
                <td colspan="2">
                    <label id="lblInvNo"></label>
                    <input id="hdcompcode" type="hidden" />
                </td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td style="font-weight: bold;">Date</td>
                <td style="font-weight: bold;">Prod Quantity</td>

                <td style="font-weight: bold;">Sale Quantity</td>
                <td style="font-weight: bold;">Cancel</td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <input id="txtDate" type="text" disabled />
                </td>
                <td>
                    <input id="chkProd" type="checkbox" />
                    <input id="txtProdQty" type="text" style="text-align: right; width: 60px;" disabled />
                </td>
                <td>
                    <input id="chkShip" type="checkbox" />
                    <input id="txtSaleQty" type="text" style="text-align: right; width: 60px;" disabled />
                </td>
                <td>
                    <input id="chkCancel" type="checkbox" />
                </td>
                <td>
                    <input id="btnSave" type="button" value="Save" class="btnNew" />
                </td>
            </tr>
        </table>
    </div>

    <div id="wait" style="display: none">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>
</asp:Content>

