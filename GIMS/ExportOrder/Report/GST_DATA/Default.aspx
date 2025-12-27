<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_GST_DATA_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <style>
        .DDL {
            -webkit-border-radius: 2px;
            -webkit-box-shadow: 0px 1px 3px rgba(0, 0, 0, 0.1);
            -webkit-padding-end: 20px;
            -webkit-padding-start: 2px;
            -webkit-user-select: none;
            border: 1px solid #AAA;
            color: #555;
            font-size: inherit;
            overflow: hidden;
            padding: 5px 10px;
            text-overflow: ellipsis;
            white-space: nowrap;
        }

        .Heading {
            font-family: Calibri;
            font-size: 15px;
            font-weight: bold;
            padding-left: 5px;
            padding-right: 5px;
        }

        .Txtdate {
            font-family: Calibri;
            font-size: 12px;
        }
    </style>
    <style type="text/css">
        /* -------------------- Page Styles (not required) */


        /* -------------------- Select Box Styles: bavotasan.com Method (with special adaptations by ericrasch.com) */
        /* -------------------- Source: http://bavotasan.com/2011/style-select-box-using-only-css/ */
        .styled-select {
            background: url(http://i62.tinypic.com/15xvbd5.png) no-repeat 96% 0;
            height: 29px;
            overflow: hidden;
            width: 240px;
        }

            .styled-select select {
                background: transparent;
                border: none;
                font-size: 14px;
                height: 29px;
                padding: 5px; /* If you add too much padding here, the options won't show in IE */
                width: 268px;
            }

            .styled-select.slate {
                background: url(http://i62.tinypic.com/2e3ybe1.jpg) no-repeat right center;
                height: 34px;
                width: 240px;
            }

                .styled-select.slate select {
                    border: 1px solid #ccc;
                    font-size: 16px;
                    height: 34px;
                    width: 268px;
                }

        /* -------------------- Rounded Corners */
        .rounded {
            -webkit-border-radius: 20px;
            -moz-border-radius: 20px;
            border-radius: 20px;
        }

        .semi-square {
            -webkit-border-radius: 5px;
            -moz-border-radius: 5px;
            border-radius: 5px;
        }

        /* -------------------- Colors: Background */
        .slate {
            background-color: #ddd;
        }

        .green {
            background-color: #779126;
        }

        .blue {
            background-color: #3b8ec2;
        }

        .yellow {
            background-color: #eec111;
        }

        .black {
            background-color: #000;
        }

        /* -------------------- Colors: Text */
        .slate select {
            color: #000;
        }

        .green select {
            color: #fff;
        }

        .blue select {
            color: #fff;
        }

        .yellow select {
            color: #000;
        }

        .black select {
            color: #fff;
        }


        /* -------------------- Select Box Styles: danielneumann.com Method */
        /* -------------------- Source: http://danielneumann.com/blog/how-to-style-dropdown-with-css-only/ */
        #mainselection select {
            border: 0;
            color: #EEE;
            background: transparent;
            font-size: 20px;
            font-weight: bold;
            padding: 2px 10px;
            width: 378px;
            *width: 350px;
            *background: #58B14C;
            -webkit-appearance: none;
        }

        #mainselection {
            overflow: hidden;
            width: 350px;
            -moz-border-radius: 9px 9px 9px 9px;
            -webkit-border-radius: 9px 9px 9px 9px;
            border-radius: 9px 9px 9px 9px;
            box-shadow: 1px 1px 11px #330033;
            background: #58B14C url("http://i62.tinypic.com/15xvbd5.png") no-repeat scroll 319px center;
        }


        /* -------------------- Select Box Styles: stackoverflow.com Method */
        /* -------------------- Source: http://stackoverflow.com/a/5809186 */
        select#soflow, select#soflow-color {
            -webkit-appearance: button;
            -webkit-border-radius: 2px;
            -webkit-box-shadow: 0px 1px 3px rgba(0, 0, 0, 0.1);
            -webkit-padding-end: 20px;
            -webkit-padding-start: 2px;
            -webkit-user-select: none;
            background-image: url(http://i62.tinypic.com/15xvbd5.png), -webkit-linear-gradient(#FAFAFA, #F4F4F4 40%, #E5E5E5);
            background-position: 97% center;
            background-repeat: no-repeat;
            border: 1px solid #AAA;
            color: #555;
            font-size: inherit;
            margin: 20px;
            overflow: hidden;
            padding: 5px 10px;
            text-overflow: ellipsis;
            white-space: nowrap;
            width: 300px;
        }

        select#soflow-color {
            color: #fff;
            background-image: url(http://i62.tinypic.com/15xvbd5.png), -webkit-linear-gradient(#779126, #779126 40%, #779126);
            background-color: #779126;
            -webkit-border-radius: 20px;
            -moz-border-radius: 20px;
            border-radius: 20px;
            padding-left: 15px;
        }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {

            $('#TxtFromDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#TxtFromDate').val("01-Apr-2017");

            $('#TxtToDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");
            $('#TxtToDate').val("31-Mar-2018");

            $('#txtGST_InvoiceFrom').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            $('#txtGST_InvoiceFrom').val("01-Apr-2017");
            
            $('#txtGST_InvoiceTo').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            $('#txtGST_InvoiceTo').val("31-Mar-2018");

            $('#txtInvoiceFrom').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            $('#txtInvoiceFrom').val("01-Apr-2017");

            $('#txtInvoiceTo').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            $('#txtInvoiceTo').val("31-Mar-2018");


            $('#txtGrnFrom').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            $('#txtGrnFrom').val("01-Apr-2017");

            $('#txtGrnTo').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            $('#txtGrnTo').val("31-Mar-2018");

            $('#txtVoucherFrom').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            $('#txtVoucherFrom').val("01-Apr-2017");

            $('#txtVoucherTo').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            $('#txtVoucherTo').val("31-Mar-2018");

            $("#BtnExecute").click(function () {
                BindReport();
            });
            $("#BtnExport").click(function () {
                var html = $("#DV_Report").html();
                window.open('data:application/vnd.ms-excel,' + escape(html));
            });

            $("input[name='DateType']").change(function () {
                var DateType = $("input[name='DateType']:checked").val();

                if (DateType == "1") 
                    $("#lblDate").text("GST Invoice Date");
                else
                    $("#lblDate").text("Shipping Bill Date");                

            });

            $('#chkGSTInvoice').click(function(){
                if($(this).prop("checked") == true)
                    $(".Class_GSTinv").removeAttr("disabled");                
                else
                    $(".Class_GSTinv").attr("disabled","disabled");
            });
            
            $('#chkInvoice').click(function () {
                if ($(this).prop("checked") == true)
                    $(".Class_inv").removeAttr("disabled");
                else
                    $(".Class_inv").attr("disabled", "disabled");
            });

            $('#chkGRN').click(function () {
                if ($(this).prop("checked") == true)
                    $(".Class_GRN").removeAttr("disabled");
                else
                    $(".Class_GRN").attr("disabled", "disabled");
            });

            $('#chkVoucher').click(function () {
                if ($(this).prop("checked") == true)
                    $(".Class_Voucher").removeAttr("disabled");
                else
                    $(".Class_Voucher").attr("disabled", "disabled");
            });

            $("#ddlExport").change(function () {
                var CompanyID = $("#ddlCompnay").find("option:selected").val();
                var ExportType = $("#ddlExport").find("option:selected").val();
                var DateType = $("input[name='DateType']:checked").val();
                var FromDate = $('#txtGST_InvoiceFrom').val();
                var ToDate = $('#txtGST_InvoiceTo').val();

                var chkGSTInvoice = $("#chkGSTInvoice").prop("checked") == true ? 1 : 0;
                var chkInvoice = $("#chkInvoice").prop("checked") == true ? 1 : 0;
                var ddlInvoiceDate = $('#ddlInvoiceDate').find("option:selected").val();
                var InvoiceFrom = $('#txtInvoiceFrom').val();
                var InvoiceTo = $('#txtInvoiceTo').val();

                var chkGRN = $("#chkGRN").prop("checked") == true ? 1 : 0;
                var ddlGrnDate = $('#ddlGrnDate').find("option:selected").val();
                var GrnFrom = $('#txtGrnFrom').val();
                var GrnTo = $('#txtGrnTo').val();

                var chkVoucher = $("#chkVoucher").prop("checked") == true ? 1 : 0;
                var ddlVoucherDate = $('#ddlVoucherDate').find("option:selected").val();
                var VoucherFrom = $('#txtVoucherFrom').val();
                var VoucherTo = $('#txtVoucherTo').val();

                if (ExportType != '0') {
                    var UR = "Gst_detail.ashx?CompanyID=" + CompanyID + "&AccountHead=&ReportType=0&DateType=0&ExportType=" + ExportType;
                    UR += "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&chkGSTInvoice=" + chkGSTInvoice
                    + "&chkInvoice=" + chkInvoice + "&ddlInvoiceDate=" + ddlInvoiceDate + "&InvoiceFrom=" + InvoiceFrom
                    + "&InvoiceTo=" + InvoiceTo + "&chkGRN=" + chkGRN + "&ddlGrnDate=" + ddlGrnDate
                    + "&GrnFrom=" + GrnFrom + "&GrnTo=" + GrnTo + "&chkVoucher=" + chkVoucher
                    + "&ddlVoucherDate=" + ddlVoucherDate + "&VoucherFrom=" + VoucherFrom + "&VoucherTo=" + VoucherTo;

                    //var UR = "";
                    //if (CompanyID == "1") {
                    //    if (ExportType == "1")
                    //        UR = "RC_Fabric_Data.xlsx";
                    //    if (ExportType == "2")
                    //        UR = "RC_Accessory_Data.xlsx";
                    //    if (ExportType == "3")
                    //        UR = "RC_Production_Data.xlsx";
                    //    if (ExportType == "4")
                    //        UR = "RC_Testing_Data.xlsx";
                    //    if (ExportType == "5")
                    //        UR = "RC_All.xlsx";
                    //}
                    //if (CompanyID == "2") {
                    //    if (ExportType == "1")
                    //        UR = "GI_Fabric_Data.xlsx";
                    //    if (ExportType == "2")
                    //        UR = "GI_Accessory_Data.xlsx";
                    //    if (ExportType == "3")
                    //        UR = "GI_Production_Data.xlsx";
                    //    if (ExportType == "4")
                    //        UR = "GI_Testing_Data.xlsx";
                    //    if (ExportType == "5")
                    //        UR = "GI_All.xlsx";
                    //}
                    //if (CompanyID == "3") {
                    //    if (ExportType == "1")
                    //        UR = "RCD_Fabric_Data.xlsx";
                    //    if (ExportType == "2")
                    //        UR = "RCD_Accessory_Data.xlsx";
                    //    if (ExportType == "3")
                    //        UR = "RCD_Production_Data.xlsx";
                    //    if (ExportType == "4")
                    //        UR = "RCD_Testing_Data.xlsx";
                    //    if (ExportType == "5")
                    //        UR = "RCD_All.xlsx";
                    //}
                    window.open(UR);

                    $("#ddlExport").val(0).find("option:selected");
                }
            });

            BindReport();

            $('#BtnSave').click(function () {
                SaveRecord();
            });

            $('#BtnFillter').click(function () {

                $("#DVFillterPopup").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: true,
                    resizable: false,
                    width: 1200,
                    height: 400,
                    position: ['center', 'center'],
                    title: 'Fillter...',
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
            })

            //$("#Dv_Buyer").igCombo({ width: 250, height: 28, locale: { placeHolder: "Buyer" } });
            //$("#Dv_Style").igCombo({ width: 250, height: 28, locale: { placeHolder: "Style" } });
            //$("#Dv_KeyNumber").igCombo({ width: 250, height: 28, locale: { placeHolder: "Key Number" } });

            $('#DDLBuyer').change(function () {
                var buyerName = $('#DDLBuyer').find('option:selected').text();
                _BindStyle(buyerName, '');
            });
            $('#DDLStyle').change(function () {
                var buyerName = $('#DDLBuyer').find('option:selected').text();
                var Style = $('#DDLStyle').find('option:selected').text();
                _BindKey_Number(buyerName, Style, '');
            });

            $('#DDLKeyNumber').change(function () {
                var Key_Number = $('#DDLKeyNumber').find('option:selected').text();
                _BindGSTInvoiceNo(Key_Number);

            });
            $('#DDLGSTInvoiceNo').change(function () {
                var Key_Number = $('#DDLKeyNumber').find('option:selected').text();
                BindExtrafields(Key_Number);
            });

        });

        function BindReport() {

            var Company = $("#ddlCompnay").find("option:selected").val();
            var DateType = $("input[name='DateType']:checked").val();

            
            var FromDate = $('#txtGST_InvoiceFrom').val();
            var ToDate = $('#txtGST_InvoiceTo').val();

            var chkGSTInvoice = $("#chkGSTInvoice").prop("checked") == true ? 1 : 0;
            var chkInvoice = $("#chkInvoice").prop("checked") == true ? 1 : 0;
            var ddlInvoiceDate = $('#ddlInvoiceDate').find("option:selected").val();
            var InvoiceFrom = $('#txtInvoiceFrom').val();
            var InvoiceTo = $('#txtInvoiceTo').val();

            var chkGRN = $("#chkGRN").prop("checked") == true ? 1 : 0;
            var ddlGrnDate = $('#ddlGrnDate').find("option:selected").val();
            var GrnFrom = $('#txtGrnFrom').val();
            var GrnTo = $('#txtGrnTo').val();

            var chkVoucher = $("#chkVoucher").prop("checked") == true ? 1 : 0;
            var ddlVoucherDate = $('#ddlVoucherDate').find("option:selected").val();
            var VoucherFrom = $('#txtVoucherFrom').val();
            var VoucherTo = $('#txtVoucherTo').val();
            

            $.ajax({
                type: "GET",
                url: "Default.aspx/BindReport",
                contentType: "application/json; charset=utf-8",
                data: {
                    Company: JSON.stringify(Company), DateType: JSON.stringify(DateType)
                    , chkGSTInvoice: JSON.stringify(chkGSTInvoice), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate)
                    , chkInvoice: JSON.stringify(chkInvoice), ddlInvoiceDate: JSON.stringify(ddlInvoiceDate), InvoiceFrom: JSON.stringify(InvoiceFrom), InvoiceTo: JSON.stringify(InvoiceTo)
                    , chkGRN: JSON.stringify(chkGRN), ddlGrnDate: JSON.stringify(ddlGrnDate), GrnFrom: JSON.stringify(GrnFrom), GrnTo: JSON.stringify(GrnTo)
                    , chkVoucher: JSON.stringify(chkVoucher), ddlVoucherDate: JSON.stringify(ddlVoucherDate), VoucherFrom: JSON.stringify(VoucherFrom), VoucherTo: JSON.stringify(VoucherTo)

                },
                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;
                    $('#DV_Report').html('');
                    $('#DV_Report').append(response.d);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function OpenLink(CompanyID, AccountHead, ReportType) {
            var DateType = $("input[name='DateType']:checked").val();
            var ReportMode = $("input[name='ReportMode']:checked").val();

            var FromDate = $('#txtGST_InvoiceFrom').val();
            var ToDate = $('#txtGST_InvoiceTo').val();

            var chkGSTInvoice = $("#chkGSTInvoice").prop("checked") == true ? 1 : 0;
            var chkInvoice = $("#chkInvoice").prop("checked") == true ? 1 : 0;
            var ddlInvoiceDate = $('#ddlInvoiceDate').find("option:selected").val();
            var InvoiceFrom = $('#txtInvoiceFrom').val();
            var InvoiceTo = $('#txtInvoiceTo').val();

            var chkGRN = $("#chkGRN").prop("checked") == true ? 1 : 0;
            var ddlGrnDate = $('#ddlGrnDate').find("option:selected").val();
            var GrnFrom = $('#txtGrnFrom').val();
            var GrnTo = $('#txtGrnTo').val();

            var chkVoucher = $("#chkVoucher").prop("checked") == true ? 1 : 0;
            var ddlVoucherDate = $('#ddlVoucherDate').find("option:selected").val();
            var VoucherFrom = $('#txtVoucherFrom').val();
            var VoucherTo = $('#txtVoucherTo').val();

            if (ReportMode == 0) {
                var UR = "Gst_detail.ashx?CompanyID=" + CompanyID + "&AccountHead=" + AccountHead + "&ReportType=" + ReportType + "&ExportType=0&DateType="
                    + DateType + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&chkGSTInvoice=" + chkGSTInvoice
                    + "&chkInvoice=" + chkInvoice + "&ddlInvoiceDate=" + ddlInvoiceDate + "&InvoiceFrom=" + InvoiceFrom
                    + "&InvoiceTo=" + InvoiceTo + "&chkGRN=" + chkGRN + "&ddlGrnDate=" + ddlGrnDate
                    + "&GrnFrom=" + GrnFrom + "&GrnTo=" + GrnTo + "&chkVoucher=" + chkVoucher
                    + "&ddlVoucherDate=" + ddlVoucherDate + "&VoucherFrom=" + VoucherFrom + "&VoucherTo=" + VoucherTo;
                window.open(UR);
            }
            else {
                OpenDetailPopup(CompanyID, AccountHead, ReportType, DateType);
            }

        }

        function OpenDetailPopup(CompanyID, AccountHead, ReportType, DateType) {
            BindDetailGrid(CompanyID, AccountHead, ReportType, DateType);

            $("#DvDetailReport").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                width: 1200,
                height: 400,
                position: ['center', 'center'],
                title: 'Detail Record...',

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }

        function BindDetailGrid(CompanyID, AccountHead, ReportType, DateType) {

            var Mattype = $('#ddlExport').find('option:selected').val();

            var FromDate = $('#txtGST_InvoiceFrom').val();
            var ToDate = $('#txtGST_InvoiceTo').val();

            var chkGSTInvoice = $("#chkGSTInvoice").prop("checked") == true ? 1 : 0;
            var chkInvoice = $("#chkInvoice").prop("checked") == true ? 1 : 0;
            var ddlInvoiceDate = $('#ddlInvoiceDate').find("option:selected").val();
            var InvoiceFrom = $('#txtInvoiceFrom').val();
            var InvoiceTo = $('#txtInvoiceTo').val();

            var chkGRN = $("#chkGRN").prop("checked") == true ? 1 : 0;
            var ddlGrnDate = $('#ddlGrnDate').find("option:selected").val();
            var GrnFrom = $('#txtGrnFrom').val();
            var GrnTo = $('#txtGrnTo').val();

            var chkVoucher = $("#chkVoucher").prop("checked") == true ? 1 : 0;
            var ddlVoucherDate = $('#ddlVoucherDate').find("option:selected").val();
            var VoucherFrom = $('#txtVoucherFrom').val();
            var VoucherTo = $('#txtVoucherTo').val();


            $('#TblDetailgrd').jqGrid('GridUnload');
            $("#TblDetailgrd").jqGrid({
                url: "Default.aspx/BindGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: {
                    CompanyID: CompanyID, AccountHead: AccountHead, ReportType: ReportType, DateType: DateType
                   , chkGSTInvoice: JSON.stringify(chkGSTInvoice), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate)
                    , chkInvoice: JSON.stringify(chkInvoice), ddlInvoiceDate: JSON.stringify(ddlInvoiceDate), InvoiceFrom: JSON.stringify(InvoiceFrom), InvoiceTo: JSON.stringify(InvoiceTo)
                    , chkGRN: JSON.stringify(chkGRN), ddlGrnDate: JSON.stringify(ddlGrnDate), GrnFrom: JSON.stringify(GrnFrom), GrnTo: JSON.stringify(GrnTo)
                    , chkVoucher: JSON.stringify(chkVoucher), ddlVoucherDate: JSON.stringify(ddlVoucherDate), VoucherFrom: JSON.stringify(VoucherFrom), VoucherTo: JSON.stringify(VoucherTo)

                },
                colNames: [
                  '', '', 'GRN#', 'GRn Date', 'Inv#', 'Inv Date', 'Party Name', 'Key_Number', 'Buyer', 'Styleno'
                  , 'Material', 'Qty', 'Rate'
                  , 'Export_invoice_no', 'Export_Invoice_DT'
                  , 'Export_GST_Invoice_no', 'Export_GST_Invoice_date', 'SB_No', 'SB_Date'
                  , 'SB_DataType', 'DataType', 'New Key_Number'
                  , 'New Buyer', 'New Styleno', 'New Export_invoice_no', 'New Export_Invoice_DT'
                  , 'New Export_GST_Invoice_no', 'New Export_GST_Invoice_date', 'New SB_No', 'New SB_Date'
                  , 'New SB_DataType', 'New DataType'
                   , ''
                ],
                colModel: [
                            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelect, hidden: true },
                            { name: 'RecordId', index: 'RecordId', align: 'left', hidden: true },

                            { name: 'grn_no', index: 'grn_no', align: 'left', width: 100, search: true },
                            { name: 'grn_dt', index: 'grn_no', align: 'left', width: 100, search: false },
                            { name: 'Invoice No', index: 'Invoice No', align: 'left', width: 100, search: true },
                            { name: 'Invoice Date', index: 'Invoice Date', align: 'left', width: 100, search: false },
                            { name: 'Party Name', index: 'Party Name', align: 'left', width: 100, search: false },
                            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100, search: false },
                            { name: 'Buyer', index: 'Buyer', align: 'left', width: 100, search: false },
                            { name: 'styleno', index: 'styleno', align: 'left', width: 100, search: true },
                            { name: 'MaterialName', index: 'MaterialName', align: 'left', width: 100, search: false },
                            { name: 'Qty', index: 'Qty', align: 'right', width: 100, search: false },
                            { name: 'Rate', index: 'Rate', align: 'right', width: 100, search: false },
                            { name: 'Export_invoice_no', index: 'Export_invoice_no', align: 'left', width: 100, search: false },
                            { name: 'Export_Invoice_DT', index: 'Export_Invoice_DT', align: 'left', width: 100, search: false },
                            { name: 'Export_GST_Invoice_no', index: 'Export_GST_Invoice_no', align: 'left', width: 100, search: false },
                            { name: 'Export_GST_Invoice_date', index: 'Export_GST_Invoice_date', align: 'left', width: 100, search: false },
                            { name: 'SB_No', index: 'SB_No', align: 'left', width: 100, search: false },
                            { name: 'SB_Date', index: 'SB_Date', align: 'left', width: 100, search: false },
                            { name: 'SB_DataType', index: 'SB_DataType', align: 'left', width: 100, search: false },
                            { name: 'DataType', index: 'DataType', align: 'left', width: 100, search: false },

                            { name: 'N_Key_Number', index: 'N_Key_Number', align: 'left', width: 100, formatter: TextN_Key_Number, hidden: true, search: false },
                            { name: 'N_Buyer', index: 'N_Buyer', align: 'left', width: 100, formatter: TextN_Buyer, hidden: true, search: false },
                            { name: 'N_styleno', index: 'N_styleno', align: 'left', width: 100, formatter: TextN_styleno, hidden: true, search: false },
                            { name: 'N_Export_invoice_no', index: 'N_Export_invoice_no', align: 'left', width: 100, formatter: TextN_Export_invoice_no, hidden: true, search: false },
                            { name: 'N_Export_Invoice_DT', index: 'N_Export_Invoice_DT', align: 'left', width: 100, formatter: TextN_Export_Invoice_DT, hidden: true, search: false },
                            { name: 'N_Export_GST_Invoice_no', index: 'N_Export_GST_Invoice_no', align: 'left', width: 100, formatter: TextN_Export_GST_Invoice_no, hidden: true, search: false },
                            { name: 'N_Export_GST_Invoice_date', index: 'N_Export_GST_Invoice_date', align: 'left', width: 100, formatter: TextN_Export_GST_Invoice_date, hidden: true, search: false },
                            { name: 'N_SB_No', index: 'N_SB_No', align: 'left', width: 100, formatter: TextN_SB_No, hidden: true, search: false },
                            { name: 'N_SB_Date', index: 'N_SB_Date', align: 'left', width: 100, formatter: TextN_SB_Date, hidden: true, search: false },
                            { name: 'N_SB_DataType', index: 'N_SB_DataType', align: 'left', width: 100, formatter: TextN_SB_DataType, hidden: true, search: false },
                            { name: 'N_DataType', index: 'N_DataType', align: 'left', width: 100, formatter: TextN_DataType, hidden: true, search: false },
                            { name: 'MatType', index: 'MatType', align: 'left', hidden: true, search: false },

                ],

                height: 600,
                width: 1160,
                rowNum: 50000,
                rowList: [50000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                loadonce: true,
                ignoreCase: true,
                footerrow: false,
                cmTemplate: { sortable: false },
                ondblClickRow: function (ids) {
                    EditOpen(ids);
                },
                loadComplete: function () {

                },
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                afterEditCell: function (id, name, val, IRow, ICol) {
                    saverow = IRow;
                    savecol = ICol;
                }
            });

            jQuery("#TblDetailgrd").jqGrid('filterToolbar', {
                autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn"
            });
        }
        function ChkSelect(cellvalue, options, rowObject) {
            return '<input type="checkbox" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
        }
        function TextN_Key_Number(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_Key_Number' + options.rowId + '" value="' + rowObject.N_Key_Number + '" class="GrdText" ';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_Buyer(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_Buyer' + options.rowId + '" value="' + rowObject.N_Buyer + '" class="GrdText" ';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_styleno(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_styleno' + options.rowId + '" value="' + rowObject.N_styleno + '" class="GrdText"';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_Export_invoice_no(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_Export_invoice_no' + options.rowId + '" value="' + rowObject.N_Export_invoice_no + '" class="GrdText"';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_Export_Invoice_DT(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_Export_Invoice_DT' + options.rowId + '" value="' + rowObject.N_Export_Invoice_DT + '" class="GrdText"';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_Export_GST_Invoice_no(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_Export_GST_Invoice_no' + options.rowId + '" value="' + rowObject.N_Export_GST_Invoice_no + '" class="GrdText" ';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_Export_GST_Invoice_date(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_Export_GST_Invoice_date' + options.rowId + '" value="' + rowObject.N_Export_GST_Invoice_date + '" class="GrdText"';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_SB_No(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_SB_No' + options.rowId + '" value="' + rowObject.N_SB_No + '" class="GrdText" ';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_SB_Date(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_SB_Date' + options.rowId + '" value="' + rowObject.N_SB_Date + '" class="GrdText" ';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_SB_DataType(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_SB_DataType' + options.rowId + '" value="' + rowObject.N_SB_DataType + '" class="GrdText"';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }
        function TextN_DataType(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtN_DataType' + options.rowId + '" value="' + rowObject.N_DataType + '" class="GrdText"';
            strRet += ' onchange="ChangeEvent(' + options.rowId + ');" />';
            return strRet;
        }

        function SaveRecord() {
            var Mattype = $('#ddlExport').find('option:selected').val();
            var Compnay = $('#ddlCompnay').find('option:selected').val();
            var GridMaindata = GetGridJsonData();

            if (GridMaindata.length == 0) {
                alert('No change found to save !');
                return;
            }

            $.ajax({
                type: 'POST',
                url: "Default.aspx/UpdateRecord",
                data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
                     ",Mattype:" + JSON.stringify(Mattype) +
                      ",Compnay:" + JSON.stringify(Compnay) +
                  "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    alert('Record Updated successfully !');
                },
                error: function (textStatus, errorThrown) {
                    alertWithoutNotice('Something going wrong  !');
                }

            });
        }
        function GetGridJsonData() {

            var GrdName = 'TblDetailgrd';
            var GridJdata = new Array();
            var idDetails = jQuery("#" + GrdName).getDataIDs();

            var Countarr = 0;
            var RecordId = $("#DVEditPopup").data('RecordId');
            var MatType = $("#DVEditPopup").data('MatType');

            GridJdata[Countarr] = {
                "N_Key_Number": $('#DDLKeyNumber').find('option:selected').text()
                , "N_Buyer": $('#DDLBuyer').find('option:selected').text()
                , "N_styleno": $('#DDLStyle').find('option:selected').text()
                , "N_Export_invoice_no": $('#LblInvoiceNo').text()
                , "N_Export_Invoice_DT": $('#LblInvoiceDate').text()
                , "N_Export_GST_Invoice_no": $('#DDLGSTInvoiceNo').find('option:selected').text()
                , "N_Export_GST_Invoice_date": $('#LblGSTInvoiceDate').text()
                , "N_SB_No": $('#LblShipBilNo').text()
                , "N_SB_Date": $('#LblShipBilDate').text()
                , "N_SB_DataType": ''
                , "N_DataType": ''
                , "RecordId": RecordId
                , "MatType": MatType

            }
            return GridJdata;
        }
        function ChangeEvent(RowId) {
            $('#ChkSelect-' + RowId).prop('checked', true);
        }
        function EditOpen(CurrRow) {
            RebindEditMode(CurrRow);
            var RecordId = $('#TblDetailgrd').jqGrid('getCell', CurrRow, 'RecordId');
            var MatType = $('#TblDetailgrd').jqGrid('getCell', CurrRow, 'MatType');
            $("#DVEditPopup").data('RecordId', RecordId);
            $("#DVEditPopup").data('MatType', MatType);

            $("#DVEditPopup").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                width: 500,
                height: 400,
                position: ['center', 'center'],
                title: 'Edit Record...',

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
        function GetSelectedValue(Dropdown) {

            var SelectedValue = '0';

            var items = $("#" + Dropdown).igCombo('selectedItems');

            if (items != null) {
                $.each(items, function (index) {
                    if (Dropdown == "Dv_Buyer")
                        SelectedValue = items[index].data.Id;
                    else if (Dropdown == "Dv_Style")
                        SelectedValue = items[index].data.DataID;
                    else
                        SelectedValue = items[index].data.DataId;
                });
            }

            return SelectedValue;
        }
        function _BindBuyer(buyerName) {
            $('#DDLBuyer').find('option').remove();

            $.ajax(
            {
                type: "GET",
                url: "Default.aspx/BindBuyer",
                contentType: "application/json; charset=utf-8",
                data: { buyerName: JSON.stringify(buyerName) },

                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        if (this.SelectItem == 1)
                            $('#DDLBuyer').append($("<option selected='selected'></option>").attr("value", this.DataId).text(this.DataValue));
                        else
                            $('#DDLBuyer').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    });


                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function _BindStyle(buyerName, Style) {
            $('#DDLStyle').find('option').remove();

            $.ajax(
            {
                type: "GET",
                url: "Default.aspx/BindStyle",
                contentType: "application/json; charset=utf-8",
                data: { buyerName: JSON.stringify(buyerName), Style: JSON.stringify(Style) },

                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        if (this.SelectItem == 1)
                            $('#DDLStyle').append($("<option selected='selected'></option>").attr("value", this.DataId).text(this.DataValue));
                        else
                            $('#DDLStyle').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    });


                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }
        function _BindKey_Number(buyerName, Style, Key_Number) {
            $('#DDLKeyNumber').find('option').remove();

            $.ajax(
            {
                type: "GET",
                url: "Default.aspx/BindKeyNumber",
                contentType: "application/json; charset=utf-8",
                data: { buyerName: JSON.stringify(buyerName), Style: JSON.stringify(Style), Key_Number: JSON.stringify(Key_Number) },

                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        if (this.SelectItem == 1)
                            $('#DDLKeyNumber').append($("<option selected='selected'></option>").attr("value", this.DataId).text(this.DataValue));
                        else
                            $('#DDLKeyNumber').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    });

                    var Key_Number = $('#DDLKeyNumber').find('option:selected').text();
                    _BindGSTInvoiceNo(Key_Number);
                    BindExtrafields(Key_Number);

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }
        function _BindGSTInvoiceNo(Key_Number) {
            $('#DDLGSTInvoiceNo').find('option').remove();

            $.ajax(
            {
                type: "GET",
                url: "Default.aspx/BindGSTInVoiceNo",
                contentType: "application/json; charset=utf-8",
                data: { Key_Number: JSON.stringify(Key_Number), Type: 0, GSTInvoiceNo: '' },

                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        $('#DDLGSTInvoiceNo').append($("<option></option>").attr("value", this.gstInv_no).text(this.gstInv_no));
                    });
                    BindExtrafields(Key_Number);

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }
        function BindExtrafields(Key_Number) {

            var GSTInvoiceNo = $('#DDLGSTInvoiceNo').find('option:selected').val();

            $('#LblGSTInvoiceDate').text('');
            $('#LblInvoiceNo').text('');
            $('#LblInvoiceDate').text('');
            $('#LblShipBilNo').text('');
            $('#LblShipBilDate').text('');

            $.ajax(
            {
                type: "GET",
                url: "Default.aspx/BindGSTInVoiceNo",
                contentType: "application/json; charset=utf-8",
                data: { Key_Number: JSON.stringify(Key_Number), Type: 1, GSTInvoiceNo: JSON.stringify(GSTInvoiceNo) },

                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        $('#LblGSTInvoiceDate').text(this.GstInv_Dt);
                        $('#LblInvoiceNo').text(this.InvNo);
                        $('#LblInvoiceDate').text(this.invDT);
                        $('#LblShipBilNo').text(this.SBNO);
                        $('#LblShipBilDate').text(this.SBDT);
                    });


                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }
        function RebindEditMode(CurrRow) {
            var Buyer = $('#TblDetailgrd').jqGrid('getCell', CurrRow, 'Buyer');
            var styleno = $('#TblDetailgrd').jqGrid('getCell', CurrRow, 'styleno');
            var Key_Number = $('#TblDetailgrd').jqGrid('getCell', CurrRow, 'Key_Number');

            _BindBuyer(Buyer);
            _BindStyle(Buyer, styleno);
            _BindKey_Number(Buyer, styleno, Key_Number);
            _BindGSTInvoiceNo(Key_Number);

        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table style="width: 1200px;">
        <tr>
            <td class="HeadTd" style="font-weight: bold;">
                <select id="ddlCompnay" style="width: 100px;">
                    <option value="1">Richa</option>
                    <option value="2">Garuav</option>
                    <option value="3">Richa Delhi</option>
                </select>
            </td>
            <%-- <td colspan="2">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <input type="checkbox" id="chkGRN" />
                        </td>
                        <td></td>
                        <td>
                            <b>GRN Date</b>
                        </td>
                        <td>
                            <input type="text" id="BtnGrnFrom" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td>
                            <input type="text" id="BtnGrnTo" value="" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="checkbox" id="chkInvoice" />
                        </td>
                        <td>
                            <select id="ddlInvoiceDate">
                                <option value="AND">AND</option>
                                <option value="OR">OR</option>
                            </select>
                        </td>
                        <td>
                            <b>Invoice Date</b>
                        </td>
                        <td>
                            <input type="text" id="BtnInvoiceFrom" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td>
                            <input type="text" id="BtnInvoiceTo" value="" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="checkbox" id="chkGSTInvoice" />
                        </td>
                        <td>
                            <select id="ddlGSTInvoiceDate">
                                <option value="AND">AND</option>
                                <option value="OR">OR</option>
                            </select>
                        </td>
                        <td>
                            <b>GST Invoice Date</b>
                        </td>
                        <td>
                            <input type="text" id="BtnGST_InvoiceFrom" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td>
                            <input type="text" id="BtnGST_InvoiceTo" value="" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="checkbox" id="chkVoucher" />
                        </td>
                        <td>
                            <select id="ddlVoucherDate">
                                <option value="AND">AND</option>
                                <option value="OR">OR</option>
                            </select>
                        </td>
                        <td>
                            <b>Voucher Date</b>
                        </td>
                        <td>
                            <input type="text" id="BtnVoucherFrom" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td>
                            <input type="text" id="BtnVoucherTo" value="" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="checkbox" id="chkShipBill" />
                        </td>
                        <td>
                            <select id="ddlShipBillDate">
                                <option value="AND">AND</option>
                                <option value="OR">OR</option>
                            </select>
                        </td>
                        <td>
                            <b>Shipping Bill Date</b>
                        </td>
                        <td>
                            <input type="text" id="BtnShipBillFrom" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td>
                            <input type="text" id="BtnShipBillTo" value="" />
                        </td>
                    </tr>
                </table>
            </td>--%>
            <%--  <td>
                From date
                <input type="text" id="TxtFromDate" style="width: 70px;" class="Txtdate" />
                To date
                <input type="text" id="TxtToDate" style="width: 70px;" class="Txtdate" />

            </td>
            --%>

            <td style="font-weight: bold;">
                <input type="radio" name="DateType" value="1" checked="checked" />
                GST Invoice Date
                <input type="radio" name="DateType" value="2" />
                Shipping Bill Date
            </td>
            <td style="text-align: right;">
                <%--<div class="styled-select blue semi-square" style="float: right">--%>
                <select id="ddlExport" style="float: right; height: 25px; width: 225px;">
                    <option value="0">Export Detail</option>
                    <option value="5">Export All Data</option>
                    <option value="7">Export All Data(Purchase After Sep 2017)</option>
                    <option value="1">Export Fabric</option>
                    <option value="2">Export Accessory</option>
                    <option value="3">Export Production</option>
                    <option value="4">Export Testing</option>
                </select>
                <%-- </div>--%>
                <input type="button" id="BtnExport" value="Export" class="btnNew" style="float: right; padding-right: 10px;" />
                <input type="button" id="BtnExecute" value="Execute" class="btnNew" style="float: right; padding-right: 10px;" />&nbsp;

                <%--<input type="button" id="BtnExportDetail" value="Export Detail" class="btnNew" />--%>              

            </td>

            <td>
                <label>
                    <input type="radio" id="Report" name="ReportMode" checked="checked" value="0" />Excel Mode</label>
                <label>
                    <input type="radio" id="Edit" name="ReportMode" value="1" />Update Mode</label>
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <table style="width: 100%;">
                    <tr>
                        <td>
                            <input type="checkbox" id="chkGSTInvoice" />
                        </td>
                        <td>
                           
                        </td>
                        <td>
                            <b>
                                <label id="lblDate">GST Invoice Date </label>
                            </b>
                        </td>
                        <td>
                            >=
                            <input type="text" id="txtGST_InvoiceFrom" class="Class_GSTinv" disabled="disabled" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td>
                            <=
                            <input type="text" id="txtGST_InvoiceTo" class="Class_GSTinv" disabled="disabled" value="" />
                        </td>
                        <td>
                            <input type="checkbox" id="chkInvoice" />
                        </td>
                        <td>
                            <select id="ddlInvoiceDate" class="Class_inv" disabled="disabled">
                                <option value="1">AND</option>
                                <option value="0">OR</option>
                            </select>
                        </td>
                        <td>
                            <b>Invoice Date</b>
                        </td>
                        <td>
                            >=
                            <input type="text" id="txtInvoiceFrom" class="Class_inv" disabled="disabled" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td><=
                            <input type="text" id="txtInvoiceTo" class="Class_inv" disabled="disabled" value="" />
                        </td>

                    </tr>
                    <tr>


                        <td>
                            <input type="checkbox" id="chkGRN" />
                        </td>
                        <td>
                            <select id="ddlGrnDate" class="Class_GRN" disabled="disabled">
                                <option value="1">AND</option>
                                <option value="0">OR</option>
                            </select>
                        </td>
                        <td>
                            <b>GRN Date</b>
                        </td>
                        <td>
                            >=
                            <input type="text" id="txtGrnFrom" class="Class_GRN" disabled="disabled" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td>
                            <=
                            <input type="text" id="txtGrnTo" class="Class_GRN" disabled="disabled" value="" />
                        </td>


                        <td>
                            <input type="checkbox" id="chkVoucher" />
                        </td>
                        <td>
                            <select id="ddlVoucherDate" class="Class_Voucher" disabled="disabled">
                                <option value="1">AND</option>
                                <option value="0">OR</option>
                            </select>
                        </td>
                        <td>
                            <b>Voucher Date</b>
                        </td>
                        <td>
                            >=
                            <input type="text" id="txtVoucherFrom" class="Class_Voucher" disabled="disabled" value="" />
                        </td>
                        <td>
                            <b>To</b>
                        </td>
                        <td><=
                            <input type="text" id="txtVoucherTo" class="Class_Voucher" disabled="disabled" value="" />
                        </td>
                    </tr>
                    

                </table>
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <div id="DV_Report">
                </div>
                <div id="DvDetailReport" style="display: none">
                    <table>

                        <tr>
                            <td>

                                <table id="TblDetailgrd"></table>
                            </td>
                        </tr>
                    </table>
                </div>
                <div id="DVEditPopup" style="display: none">
                    <table style="width: 100%;">
                        <tr>
                            <td colspan="3" align="center">
                                <input type="button" id="BtnSave" value="Save" class="btnNew" />
                            </td>
                        </tr>

                        <tr>
                            <td colspan="3" align="center">
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td class="Heading">Buyer </td>
                            <td class="Heading">:</td>
                            <td>
                                <select id="DDLBuyer" class="DDL" style="width: 250px;"></select>
                            </td>

                        </tr>
                        <tr>
                            <td class="Heading">Style</td>
                            <td class="Heading">:</td>
                            <td>
                                <select id="DDLStyle" class="DDL" style="width: 250px;"></select>

                            </td>
                        </tr>
                        <tr>

                            <td class="Heading">Key Number</td>
                            <td class="Heading">:</td>
                            <td>

                                <select id="DDLKeyNumber" class="DDL" style="width: 250px;"></select>
                            </td>
                        </tr>
                        <tr>

                            <td class="Heading">GST Invoice No</td>
                            <td class="Heading">:</td>
                            <td>

                                <select id="DDLGSTInvoiceNo" class="DDL" style="width: 250px;"></select>
                            </td>
                        </tr>

                        <tr>
                            <td class="Heading">GSt Invoice Date</td>
                            <td class="Heading">:</td>
                            <td>
                                <label id="LblGSTInvoiceDate"></label>
                            </td>
                        </tr>

                        <tr>
                            <td class="Heading">Invoice No</td>
                            <td class="Heading">:</td>
                            <td>
                                <label id="LblInvoiceNo"></label>
                            </td>
                        </tr>
                        <tr>
                            <td class="Heading">Invoice Date</td>
                            <td class="Heading">:</td>
                            <td>
                                <label id="LblInvoiceDate"></label>
                            </td>
                        </tr>

                        <tr>
                            <td class="Heading">Shiping Bill# </td>
                            <td class="Heading">:</td>
                            <td>
                                <label id="LblShipBilNo"></label>
                            </td>
                        </tr>
                        <tr>
                            <td class="Heading">Shiping Bill Date </td>
                            <td class="Heading">:</td>
                            <td>
                                <label id="LblShipBilDate"></label>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>

    <%--    <div id="DVFillterPopup" style="display: none">
        <table style="width: 100%;">
            <tr>
                <td>
                    <input type="checkbox" id="chkGRN" />
                </td>
                <td></td>
                <td>
                    <b>GRN Date</b>
                </td>
                <td>
                    <input type="text" id="BtnGrnFrom" value="" />
                </td>
                <td>
                    <b>To</b>
                </td>
                <td>
                    <input type="text" id="BtnGrnTo" value="" />
                </td>
            </tr>
            <tr>
                <td>
                    <input type="checkbox" id="chkInvoice" />
                </td>
                <td>
                    <select id="ddlInvoiceDate">
                        <option value="AND">AND</option>
                        <option value="OR">OR</option>
                    </select>
                </td>
                <td>
                    <b>Invoice Date</b>
                </td>
                <td>
                    <input type="text" id="BtnInvoiceFrom" value="" />
                </td>
                <td>
                    <b>To</b>
                </td>
                <td>
                    <input type="text" id="BtnInvoiceTo" value="" />
                </td>
            </tr>
            <tr>
                <td>
                    <input type="checkbox" id="chkGSTInvoice" />
                </td>
                <td>
                    <select id="ddlGSTInvoiceDate">
                        <option value="AND">AND</option>
                        <option value="OR">OR</option>
                    </select>
                </td>
                <td>
                    <b>GST Invoice Date</b>
                </td>
                <td>
                    <input type="text" id="BtnGST_InvoiceFrom" value="" />
                </td>
                <td>
                    <b>To</b>
                </td>
                <td>
                    <input type="text" id="BtnGST_InvoiceTo" value="" />
                </td>
            </tr>
            <tr>
                <td>
                    <input type="checkbox" id="chkVoucher" />
                </td>
                <td>
                    <select id="ddlVoucherDate">
                        <option value="AND">AND</option>
                        <option value="OR">OR</option>
                    </select>
                </td>
                <td>
                    <b>Voucher Date</b>
                </td>
                <td>
                    <input type="text" id="BtnVoucherFrom" value="" />
                </td>
                <td>
                    <b>To</b>
                </td>
                <td>
                    <input type="text" id="BtnVoucherTo" value="" />
                </td>
            </tr>
            <tr>
                <td>
                    <input type="checkbox" id="chkShipBill" />
                </td>
                <td>
                    <select id="ddlShipBillDate">
                        <option value="AND">AND</option>
                        <option value="OR">OR</option>
                    </select>
                </td>
                <td>
                    <b>Shipping Bill Date</b>
                </td>
                <td>
                    <input type="text" id="BtnShipBillFrom" value="" />
                </td>
                <td>
                    <b>To</b>
                </td>
                <td>
                    <input type="text" id="BtnShipBillTo" value="" />
                </td>
            </tr>
        </table>
    </div>--%>
</asp:Content>

