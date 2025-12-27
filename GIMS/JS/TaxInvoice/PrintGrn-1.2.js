var URL = "PrintGRN.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var GCurrStyle = "";
var GRow = "";
$(document).ready(function () {

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtTodate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#BtnView').click(function () {

        var ReportType = $("#HReportType").val();
        if (ReportType == 0)
            BindGrid();
        else
            BindIssueGrid();

        $('#BtnView').removeClass('btnNewHighlighted').addClass('Button');
    });

    var ReportType = $("#HReportType").val();
    if (ReportType == 0)
        BindGrid();
    else
        BindIssueGrid();

    $('#DDLPremises').change(function () {
        $('#BtnView').removeClass('Button').addClass('btnNewHighlighted');
    });

    $('#TxtFromDate').change(function () {
        $('#BtnView').removeClass('Button').addClass('btnNewHighlighted');
    });
    $('#TxtTodate').change(function () {
        $('#BtnView').removeClass('Button').addClass('btnNewHighlighted');
    });

});
function OnLoadCallEditMethod(compcode, LoginName, MattYpe, ReportType) {
    $("#HMatType").val(MattYpe);
    $("#HLoginName").val(LoginName);
    $("#HReportType").val(ReportType);

    if (ReportType == "0")
        $('#lblHead').text('GRN PRINTING');
    else if (ReportType == "1") {
        if (MattYpe == 'P')
            $('#lblHead').text('PRODUCTION PRINTING');
            else
        $('#lblHead').text('ISSUE PRINTING');
    }

    BindCommonDropDown('DDLPremises', 1);
}
function BindCommonDropDown(DDLCtr, Bindtype) {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownControl",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(Bindtype) },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {

            $('#' + DDLCtr).find('option').remove();

            $('#' + DDLCtr).append($("<option selected='selected' ></option>").attr("value", "0").text("-Select-"));

            $.each(response.d, function () {
                $('#' + DDLCtr).append($("<option  title='" + this.DataValue + "'></option>").attr("value", this.DataId).text(this.DataValue));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGrid() {

    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtTodate').val();
    var Premises = $("#DDLPremises option:selected").val();
    var MattYpe = $("#HMatType").val();
    var ReportType = $("#HReportType").val();

    $('#GrdGRNDetail').jqGrid('GridUnload')
    $("#GrdGRNDetail").jqGrid({
        url: URL + "/BindTaxInvoice",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            FromDate: FromDate, ToDate: ToDate, Premises: Premises, MattYpe: MattYpe, ReportType: ReportType
        },

        colNames: ['Premises', 'Grn No', 'Grn Date', 'Party', 'Invoice No', 'Invoice Date', 'Invoice Amount', ''],
        colModel: [
                    { name: 'Premises', index: 'Premises', align: 'left', width: 80, search: true },
                    { name: 'Grn_No', index: 'Grn_No', align: 'left', width: 100, search: true, formatter: OpenGRnReport },
                    { name: 'Grn_dt', index: 'Grn_dt', align: 'left', width: 60, 60: true },
                    { name: 'Party', index: 'Party', align: 'left', width: 150, search: true },
                    { name: 'Invoice_No', index: 'Invoice_No', align: 'left', width: 100, search: false },
                    { name: 'Invoice_dt', index: 'Invoice_dt', align: 'left', width: 60, search: false },
                    { name: 'Inv_Amt', index: 'Inv_Amt', align: 'right', width: 60, search: false },
                    { name: 'Compcode', index: 'Compcode', align: 'left', width: 150, search: false, hidden: true },
        ],
        pager: '#GrdGRNDetailpaging',
        height: 380,
        width: 1000,
        rowNum: 2000,
        rowList: [2000, 4000, 6000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
        autowidtha: false,
        cmTemplate: { sortable: false },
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

        },

    });
    jQuery("#GrdGRNDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}
function BindIssueGrid() {

    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtTodate').val();
    var Premises = $("#DDLPremises option:selected").val();
    var MattYpe = $("#HMatType").val();
    var ReportType = $("#HReportType").val();

    $('#GrdGRNDetail').jqGrid('GridUnload')
    $("#GrdGRNDetail").jqGrid({
        url: URL + "/BindTaxInvoice",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            FromDate: FromDate, ToDate: ToDate, Premises: Premises, MattYpe: MattYpe, ReportType: ReportType
        },

        colNames: ['Premises', 'Challan No', 'Challan Date', 'Party', 'Invoice No', 'Invoice Date', 'Invoice Amount', ''],
        colModel: [
                    { name: 'Premises', index: 'Premises', align: 'left', width: 80, search: true },
                    { name: 'Grn_No', index: 'Grn_No', align: 'left', width: 100, search: true, formatter: OpenGRnReport },
                    { name: 'Grn_dt', index: 'Grn_dt', align: 'left', width: 60, 60: true },
                    { name: 'Party', index: 'Party', align: 'left', width: 150, search: true },
                    { name: 'Invoice_No', index: 'Invoice_No', align: 'left', width: 100, search: false },
                    { name: 'Invoice_dt', index: 'Invoice_dt', align: 'left', width: 60, search: false },
                    { name: 'Inv_Amt', index: 'Inv_Amt', align: 'right', width: 60, search: false, hidden: true },
                    { name: 'Compcode', index: 'Compcode', align: 'left', width: 150, search: false, hidden: true },
        ],
        pager: '#GrdGRNDetailpaging',
        height: 380,
        width: 1000,
        rowNum: 2000,
        rowList: [2000, 4000, 6000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
        autowidtha: false,
        cmTemplate: { sortable: false },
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

        },

    });
    jQuery("#GrdGRNDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}

function OpenGRnReport(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="printReport(\'' + rowObject.Compcode + '\',\'' + rowObject.Grn_No + '\')">' + rowObject.Grn_No + '</a> ';
}

function printReport(Compcode, Grn_No) {
    var MattYpe = $("#HMatType").val();

    var ReportType = $("#HReportType").val();

    if (ReportType == "0") {
        var page = "/Reports/PrintReport.aspx?ChallanNo=" + Grn_No + "&CompCode=" + Compcode + "&MatType=" + MattYpe + "&ReportName=GRN&Option=0&Portrait=0&Locaton=GRN PRINTING";
        window.open(page, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
    }
    else {
        var page = "";
        if (MattYpe == "F")
            page = "/Reports/PrintReport.aspx?ChallanNo=" + Grn_No + "&CompCode=" + Compcode + "&MatType=" + MattYpe + "&ReportName=Fabric&Option=0&PrintCopy=Account Copy&Locaton=GRN PRINTING";        
        else if (MattYpe == "P")
            page = "/Reports/PrintReport.aspx?ChallanNo=" + Grn_No + "&MatType=P&Compcode=" + Compcode + "&ReportName=Production&Option=0";
        else
            page = "/Reports/PrintReport.aspx?ChallanNo=" + Grn_No + "&CompCode=" + Compcode + "&MatType=" + MattYpe + "&ReportName=Accessory&Option=0&PrintCopy=Account Copy&Locaton=GRN PRINTING";

        window.open(page, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

    }

}






