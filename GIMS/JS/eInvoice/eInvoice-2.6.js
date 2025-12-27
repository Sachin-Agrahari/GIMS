var URL = "eInvoice.aspx";
//var EwayURL = "http://localhost:63202";
var EwayURL = "http://192.168.41.4:84";
//var EwayURL = "http://localhost:51650";

var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var GCurrStyle = "";
var GRow = "";
var TaxInv = "";
var Premises = "";
var ChallanType = "";
var Party = "";
var Rcount = 0;

$(document).ready(function () {

    $("#DDLChallanType").change(function () {
        BindGrid('');
    });
    $("#txtSearchChallan").keypress(function (e) {

        if (e.keyCode == 13)
            BindGrid('');
    });
    $('#DDLHead').change(function () {
        var Head = $('#DDLHead').find("option:selected").val();

        BindGrid('');
    });
    $("#BtnView").click(function () {
        BindGrid('');
    });
    $("#BtnUpdate").click(function () {

        var challanType = $("#DDLChallanType").find("option:selected").val();
        var GridJdata = GetValue();
        if (GridJdata.length == 0) {
            return;
        }

        $("#dialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            show: 'blind',
            hide: 'blind',
            buttons: {
                "Confirm": function () {

                    $.ajax({
                        type: "GET",
                        url: URL + "/Update_ChallanStatus",
                        contentType: "application/json; charset=utf-8",
                        data: {
                            ChallanNos: JSON.stringify(GridJdata)
                        },
                        dataType: "json",
                        async: false,
                        success: function (response) {
                            BindGrid('');
                            $("#dialog").dialog("close");
                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });
                },
                "Close": function () {
                    $("#dialog").dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });
    $('#DDLApprovedType').change(function () {
        if ($(this).find('option:selected').val() == 0)
            $('#BtnUpdate').show();
        else
            $('#BtnUpdate').hide();

    });
});

function GetEwayValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = idDetails[j];


        var Status = $("#ddlStatus-" + CurrRow + "").find("Option:selected").text();

        if ($("#Chk" + CurrRow).is(':checked')) {
            GridJdata[Arrindex] = {
                ChallanNo: $("#ddlStatus-" + CurrRow + "").find("Option:selected").val(),
                Status: Status,
                EwayBillNo: $("#txt_EwayBillNo-" + CurrRow).val()
            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}

function GetValue() {
    debugger;
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var Status = $("#ddlStatus-" + CurrRow + "").find("Option:selected").text();

        if (Status == "No") {
            GridJdata[Arrindex] = {
                Tax_Invoice_No: $("#ddlStatus-" + CurrRow + "").find("Option:selected").val(),
                Compcode: $('#GrdOrderDetail').jqGrid('getCell', CurrRow, 'Compcode'),
                MatType: $('#GrdOrderDetail').jqGrid('getCell', CurrRow, 'MatType')
            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}

function BindBillToShippTo(DDLCtr, TxtCtrl, Bindtype, Dependval) {

    // $('#ddlBillTo').find('option').remove();
    //  $('#ddlShipTo').find('option').remove();

    var FilterText = ($("#" + TxtCtrl).val() == '-Select-' ? "" : $("#" + TxtCtrl).val());

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBillToShippTo",
            contentType: "application/json; charset=utf-8",
            data: { FilterText: JSON.stringify(FilterText) },
            dataType: "json",
            async: false,
            success: function (response) {

                $('#' + DDLCtr).find('option').remove();
                $('#' + DDLCtr).append($("<option selected='selected'></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#' + DDLCtr).append($("<option title='" + this.PartyName + "'></option>").attr("value", this.Id).text(this.PartyName));
                });

                //$.each(response.d, function () {
                //    $('#ddlBillTo').append($("<option></option>").attr("value", this.Id).text(this.PartyName));
                //    $('#ddlShipTo').append($("<option></option>").attr("value", this.Id).text(this.PartyName));
                //});
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function print(ChallanNo, Compcode, HMatType) {
    var page = "/Reports/TaxInvoicePrint.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + HMatType + "";
    window.open(page, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

}
function printChallan(InvoiceNo, Compcode, HMatType) {
    var page = "";
    var LoginName = $("#HLoginName").val();
    var LoginCompcode = $("#HCompcode").val();

    page = "/Reports/TaxInvoicePrint.aspx?ChallanNo=" + InvoiceNo + "&CompCode=" + Compcode + "&MatType=" + HMatType + "";

    //if (HMatType == "F")
    //    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=F&Compcode=" + Compcode + "&ReportName=Fabric&Option=0";
    //    //page = "/Reports/IssueChallan.aspx?ChallanNo=" + ChallanNo + "&MatType=F&Compcode=" + Compcode + "";
    //else if (HMatType == "A")
    //    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=A&Compcode=" + Compcode + "&ReportName=Accessory&Option=0";
    //else if (HMatType == "P")
    //    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=P&Compcode=" + Compcode + "&ReportName=Production&Option=0";
    //else if (HMatType == "S")
    //    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&ReportName=SAMPLE";

    window.open(page, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}

function OnLoadCallEditMethod(compcode, LoginName, type, SHIPMENT, LOCALSALE, CanceleInvoice) {

    $("#HLoginName").val(LoginName);
    $("#HCompcode").val(compcode);
    $("#HCanceleInvoice").val(CanceleInvoice);

    if (LOCALSALE == "1") {
        $("#DDLHead").append('<option value="All">- Select -</option>');
        $("#DDLHead").append('<option value="P">Production eInvoice</option>');
        $("#DDLHead").append('<option value="F">Fabric eInvoice</option>');
        $("#DDLHead").append('<option value="A">Accessory eInvoice</option>');
        $("#DDLHead").append('<option value="A">Sample eInvoice</option>');
    }
    if (SHIPMENT == "1") {
        $("#DDLHead").append('<option value="T">Shipment eInvoice</option>');
    }
    //$("#DDLHead").append('<option value="9">Sample Challan E-Way Approval</option>');

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-1");

    $('#TxtTodate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    BindCompany(LoginName);



    $("#dvCancel").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        buttons: {
            "Ok": function () {
                $("#DDLChallanType").val(2).find("option:selected");
                BindGrid('');
                $("#dvCancel").dialog("close");
            },
            "Close": function () {
                BindGrid('');
                $("#dvCancel").dialog("close");
            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}

function BindCompany(LoginName) {

    var i = 0;
    $('#DDLCompany').find('option').remove();
    $('#DDLCompany').append($("<option></option>").attr("value", "").text("-Select-"));
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCompany",
            contentType: "application/json; charset=utf-8",
            data: { UserName: JSON.stringify(LoginName) },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {
                    if (i == 0)
                        $('#DDLCompany').append($("<option></option>").attr("value", this.Id).text(this.CompanyName)).attr("selected", "selected");
                    else
                        $('#DDLCompany').append($("<option></option>").attr("value", this.Id).text(this.CompanyName));

                    i = i + 1

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindGrid(Universalsearch) {

    var LoginName = $("#HLoginName").val();

    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtTodate').val();
    var ChallanType = $("#DDLChallanType option:selected").val();
    var Company = $("#DDLCompany option:selected").val();
    // var ApprovedType = $('#DDLApprovedType').find('option:selected').val();

    var Mattype = $('#DDLHead').find('option:selected').val();

    var ColHide = true;
    var ColHide1 = true;
    var ColHide2 = true;
    var ColHide3 = true;
    var ColHide4 = true;

    if (ChallanType == 0) {
        ColHide = true;
        ColHide2 = false;
        ColHide1 = false;
        ColHide3 = false;
        ColHide4 = true;
    }

    if (ChallanType == 2 || ChallanType == 8) {
        ColHide = true;
        ColHide1 = false;
        ColHide2 = true;
        ColHide3 = false;
        ColHide4 = false;
    }

    if (ChallanType == 3) {
        ColHide = false;
        ColHide1 = false;
        ColHide3 = true;
        ColHide4 = false;
        ColHide2 = true;
    }

    if (ChallanType == 4 || ChallanType == 6 || ChallanType == 7) {
        ColHide = true;
        ColHide2 = false;
        ColHide1 = false;
        ColHide3 = false;
        ColHide4 = false;
    }

    if (ChallanType == 5) {
        ColHide = true;
        ColHide2 = true;
        ColHide1 = false;
        ColHide3 = false;
        ColHide4 = false;
    }

    var Universalsearch = $("#txtSearchChallan").val();

    TaxInv = "";
    Premises = "";
    Party = "";
    Rcount = 0;

    var PChallanType = ChallanType == "6" ? 4 : ChallanType;

    $('#GrdOrderDetail').jqGrid('GridUnload')
    $("#GrdOrderDetail").jqGrid({
        url: URL + "/BindTaxInvoice",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Universalsearch: Universalsearch, FromDate: FromDate, ToDate: ToDate, Company: Company, ChallanType: PChallanType, Mattype: Mattype, LoginName: LoginName
        },

        colNames: ['', 'Premises', 'Buyer/ Party', 'Tax Inv. No', 'Tax Inv. Date', 'Qty', 'Value', 'Creation DTTM', 'Status'
            , 'eInvoice No', 'eInvoice Date', 'Hours left<br/>for Cancellation'
            , 'E-Way BillNo', 'E-Way Date', 'Hours left<br/>for Cancellation'
            , 'CancelledBy'
            , 'Cancelled Date', 'Generate eInvoice', '', '', '', ''],
        colModel: [
            { name: 'Chk', index: 'Chk', align: 'left', width: 15, search: false, formatter: CheckBoxRow, hidden: true },
            { name: 'Premises', index: 'Premises', align: 'left', width: 30, search: true },
            { name: 'Party', index: 'Party', align: 'left', width: 100, search: true },
            { name: 'Tax_Invoice_No', index: 'Tax_Invoice_No', align: 'left', width: 40, search: true, formatter: ChallFrr },
            { name: 'Tax_Invoice_dt', index: 'Tax_Invoice_dt', align: 'left', width: 40, search: false },
            { name: 'Qty', index: 'Qty', align: 'right', width: 30, search: false, hidden: ColHide3 },
            { name: 'value', index: 'value', align: 'right', width: 40, search: false, hidden: ColHide3 },
            { name: 'Entry_dt', index: 'Entry_dt', align: 'left', width: 63, search: false, hidden: ColHide },
            { name: 'EwayBillStatus', index: 'EwayBillStatus', align: 'left', width: 40, search: false, hidden: true },
            { name: 'IRN', index: 'IRN', align: 'left', width: 40, search: false, hidden: ColHide4 },
            { name: 'IRN_dt', index: 'IRN_dt', align: 'left', width: 60, search: false, hidden: ColHide4 },
            {
                name: 'IrnTime', index: 'IrnTime', align: 'right', width: 50, formatter: function (cellvalue, options, rowObject) {
                    var Data = "";
                    if (rowObject.EwayBillNo == "") {
                        Data = "<span style='color:red;font-weight: bold;'>" + rowObject.IrnTime + "</span>"
                    }
                    else {
                        Data = "<span>" + rowObject.IrnTime + "</span>"
                    }

                    return Data;
                }, search: false, hidden: ColHide4
            },
            { name: 'EwayBillNo', index: 'EwayBillNo', align: 'left', width: 40, search: false, hidden: ColHide1 },
            { name: 'Ewaybill_dt', index: 'Ewaybill_dt', align: 'left', width: 60, search: false, hidden: ColHide1 },
            {
                name: 'EwayBillTime', index: 'EwayBillTime', align: 'right', width: 50, formatter: function (cellvalue, options, rowObject) {
                    var Data = "";
                    Data = "<span style='color:red;font-weight: bold;'>" + rowObject.EwayBillTime + "</span>"

                    return Data;
                }, search: false, hidden: ColHide4 },
            { name: 'CancelledBy', index: 'CancelledBy', align: 'left', width: 40, search: false, hidden: ColHide },
            { name: 'Cancelled_Date', index: 'Cancelled_Date', align: 'left', width: 40, search: false, hidden: ColHide },
            { name: 'TaxStatus', index: 'TaxStatus', align: 'left', width: 55, search: false, formatter: TaxStatus, hidden: ColHide2 },
            { name: 'ProductionUpdate', index: 'ProductionUpdate', align: 'left', width: 60, search: false, formatter: ProductionUpdate, hidden: ColHide1 },
            { name: 'Compcode', index: 'Compcode', align: 'left', search: false, hidden: true },
            { name: 'MatType', index: 'MatType', align: 'left', search: false, hidden: true },
            { name: 'EwayBillStatus', index: 'EwayBillStatus', align: 'left', search: false, hidden: true },
        ],
        pager: '#GrdOrderDetailpaging',
        height: 380,
        width: 1200,
        rowNum: 2000,
        rowList: [2000, 4000, 6000,],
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
    jQuery("#GrdOrderDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}
function ProductionUpdate(cellvalue, options, rowObject) {
    var ChallanType = $("#DDLChallanType option:selected").val();
    if (ChallanType == 0)
        return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="OpenEwayBill(' + options.rowId + ',0)">Generate eInvoice</a> ';

    else if (ChallanType == 2 || ChallanType == 3 || ChallanType == 8) {
        var changeEvnt = 'onchange=PrintCancelled(' + options.rowId + ')';
        var CanceleInvoice = $("#HCanceleInvoice").val();

        var str = '';
        if (rowObject.IRN !== '') {
            str = '<select id="ddlEwayBill-' + options.rowId + '" ' + changeEvnt + ' style="width:90%">';
            str += '<option value="0" selected="selected">-Select-</option> ';

            str += '<option value="TEMPLATE1">Print eInvoice(TEMPLATE1)</option> ';
            str += '<option value="TEMPLATE2">Print eInvoice(TEMPLATE2)</option> ';
            str += '<option value="TEMPLATE3">Print eInvoice(TEMPLATE3)</option> ';
            str += '<option value="TEMPLATE4">Print eInvoice(TEMPLATE4)</option> ';
            if ((ChallanType == 2 || ChallanType == 8) && CanceleInvoice == 1)
                str += '<option value="2">Cancel eInvoice</option> ';

            str += '</select>';
        }

        return str;//'<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="OpenEwayBill(' + options.rowId + ')">Edit EwayBill</a> ';
    }
    else if (ChallanType == 5) {
        var changeEvnt = 'onchange=PrintCancelled(' + options.rowId + ')';

        var str = '';
        if (rowObject.EwayBillNo !== '') {
            str = '<select id="ddlEwayBill-' + options.rowId + '" ' + changeEvnt + ' style="width:90%">';
            str += '<option value="0" selected="selected">-Select-</option> ';
            str += '<option value="BASIC">Basic Print</option> ';
            str += '<option value="DETAILED">Detailed Print</option> ';
            str += '<option value="6">Update E-Way Bill</option> ';
            if (ChallanType == 2 || ChallanType == 5)
                str += '<option value="2">Cancel E-way Bill</option> ';

            str += '</select>';
        }


        return str;//'<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="OpenEwayBill(' + options.rowId + ')">Edit EwayBill</a> ';
    }
    else if (ChallanType == 7)
        return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="OpenEwayBill(' + options.rowId + ',7)">Generate EwayBill</a> ';
    else
        return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="OpenEwayBill(' + options.rowId + ',1)">Generate EwayBill</a> ';
}
function OpenEwayBill(RowID, Type) {

    $("#Chk" + RowID).prop("checked", true);

    var ChallanNo = $("#ddlStatus-" + RowID + "").val();
    var MatType = $('#GrdOrderDetail').jqGrid('getCell', RowID, 'MatType');
    var Compcode = $('#GrdOrderDetail').jqGrid('getCell', RowID, 'Compcode');
    var ChallanType = $('#DDLChallanType').find('option:selected').val();
    var EwayBillNo = $('#GrdOrderDetail').jqGrid('getCell', RowID, 'EwayBillNo');
    var IRN = $('#GrdOrderDetail').jqGrid('getCell', RowID, 'IRN');
    var LoginName = $("#HLoginName").val();
    var PrintType = $('#ddlEwayBill-' + RowID).find("option:selected").val();

    var DlgHeight = 450;
    if (ChallanType == 2)
        DlgHeight = 480;
    else
        DlgHeight = 500;

    if (PrintType == 6 && MatType == "T")
        DlgHeight = 700;

    var page = "";
    var title = "eInvoice";

    if (Type == 0) {
        page = EwayURL + "/Forms/GIMS_eInvoice/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + MatType + "&ChallanType=" + ChallanType + "&EwayBillNo=" + EwayBillNo + "&LoginName=" + LoginName + "&TaskType=0&IRN=" + IRN + "";
    }
    else if (Type == 7) {
        //  page = EwayURL + "/Forms/GIMS_eInvoice/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + MatType + "&ChallanType=" + ChallanType + "&EwayBillNo=" + EwayBillNo + "&LoginName=" + LoginName + "&TaskType=4&IRN=" + IRN + "";
        page = EwayURL + "/Forms/GIMSEWAYBILL/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + MatType + "&ChallanType=0&EwayBillNo=" + EwayBillNo + "&LoginName=" + LoginName + "&TaskType=0";

    }
    else if (PrintType == 6) {
        page = EwayURL + "/Forms/GIMS_eInvoice/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + MatType + "&ChallanType=" + ChallanType + "&EwayBillNo=" + EwayBillNo + "&LoginName=" + LoginName + "&TaskType=4&IRN=" + IRN + "";
    }
    else {
        page = EwayURL + "/Forms/GIMS_eInvoice/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + MatType + "&ChallanType=" + ChallanType + "&EwayBillNo=" + EwayBillNo + "&LoginName=" + LoginName + "&TaskType=3&IRN=" + IRN + "";
    }

    if (ChallanType == 6) {
        title = "E-way Bill";
        // page = EwayURL + "/Forms/GIMSEWAYBILL/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + MatType + "&ChallanType=" + ChallanType + "&EwayBillNo=" + EwayBillNo + "&LoginName=" + LoginName + "&TaskType=0&Invoice=1";
    }

    var $dialog = $('<div Style="padding:0px !important "></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: false,
            resizable: true,
            position: ['center', 'center'],
            //show: 'blind',
            //hide: 'blind', 
            height: DlgHeight,
            width: "100%",
            minWidth: "800",
            maxWidth: "800",
            beforeClose: function () {
                BindGrid('');
            },
            title: "<span Style='padding-left:10px  !important;'>" + title + "</span>",
        });

    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "7px !important").css("font-family", "Calibri");

}

function image(cellvalue, options, rowObject) {
    if (rowObject.Tax_Invoice_No == "")
        return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="GetChallanDetail(\'' + rowObject.Compcode + '\',\'' + rowObject.ChallanNo + '\',\'' + rowObject.MatType + '\')">Generate</a> ';
    else
        return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="print(\'' + rowObject.Tax_Invoice_No + '\',\'' + rowObject.Compcode + '\',\'' + rowObject.MatType + '\')">Print</a>';
}
function ChallanProcess(cellvalue, options, rowObject) {

    var Ctrl = '';
    if (rowObject.MaterialRequireFor != '') {
        Ctrl = '<label id="lblToBePrint-' + options.rowId + '" style="display:none;" >' + rowObject.MaterialRequireFor + '</label> ';
        Ctrl += '<img src="/images/AddImange.jpg"  style="width:20px;height:20px" onClick="OpenJobberToBePrint(\'' + options.rowId + '\')" />  '
    }
    return Ctrl;

}
function OpenJobberToBePrint(Rowid) {

    $("#lbl_JobberToBePrint").text($("#lblToBePrint-" + Rowid).text());

    $("#DV_JobberToBePrint").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        width: 350,
        height: 80,
        show: 'blind',
        hide: 'blind',
        beforeClose: function () {
            // $("#" + Ctrl).val($("#txtRemark").val());
        }
    });

}
function ChallFrr(cellvalue, options, rowObject) {
    var Ctrl = '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="printChallan(\'' + rowObject.Tax_Invoice_No + '\',\'' + rowObject.Compcode + '\',\'' + rowObject.MatType + '\')">' + rowObject.Tax_Invoice_No + '</a>';
    if (rowObject.MatType == "T") {
        //Ctrl = rowObject.Tax_Invoice_No;
        Ctrl = '<a href="#" style="text-decoration: none;" id="lnkChallan' + options.rowId + '" >' + rowObject.Tax_Invoice_No + '</a>';

    }
    return Ctrl;
}
function CheckBoxRow(cellvalue, options, rowObject) {

    var ClassName = "ChkClass";

    //var challanType = $("#DDLChallanType").find("option:selected").val();

    //if (challanType == "7" || challanType == "9") {
    //    if (TaxInv != rowObject.Tax_Invoice_No) {
    //        TaxInv = rowObject.Tax_Invoice_No;
    //        Rcount++;
    //    }
    //}
    //else {
    //    if (Premises != rowObject.Premises || ChallanType != rowObject.ChallanType || Party != rowObject.Party) {
    //        Premises = rowObject.Premises;
    //        ChallanType = rowObject.ChallanType;
    //        Party = rowObject.Party;
    //        Rcount++;
    //    }
    //}

    if (Premises != rowObject.Premises || Party != rowObject.Party) {
        Premises = rowObject.Premises;
        ChallanType = rowObject.ChallanType;
        Party = rowObject.Party;
        Rcount++;
    }

    ClassName = "ChkClass" + Rcount;
    var str = '<input id="Chk' + options.rowId + '"  type="checkbox" value="' + rowObject.Tax_Invoice_No + '" onChange="ChangeCheckBOX(\'' + ClassName + '\',\'' + options.rowId + '\')"  name="ChkB" class="' + ClassName + '" />';
    return str;

    //return '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="printChallan(\'' + rowObject.ChallanNo + '\',\'' + rowObject.Compcode + '\',\'' + rowObject.MatType + '\')">' + rowObject.ChallanNo + '</a>';
}
function ChangeCheckBOX(Name, rowid) {

    var challanType = $("#DDLChallanType").find("option:selected").val();

    if (challanType != 10) {
        var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;

        if ($("#Chk" + rowid).is(':checked') == true) {
            var count = $("input[name='ChkB']").length;
            for (var i = 1; i <= count; i++) {
                if (Name == ("ChkClass" + i))
                    $("." + "ChkClass" + i).prop('disabled', false);
                else
                    $("." + "ChkClass" + i).prop('disabled', true);
            }
        }
        else {
            var count = $("input[name='ChkB']").length;
            for (var i = 1; (i <= count && countCheckedCheckboxes == 0); i++) {
                $("." + "ChkClass" + i).prop('disabled', false);
            }
        }
    }

}
function EwayBillNo(cellvalue, options, rowObject) {
    var txt_EwayBillNo = '<input id="txt_EwayBillNo-' + options.rowId + '" Style="width:64px" onblur=OnStatusChange(' + options.rowId + ') type="text" value="' + rowObject.EwayBillNo + '" /> ';

    return txt_EwayBillNo;
}
function TaxStatus(cellvalue, options, rowObject) {
    var disable = "";
    var challanType = $("#DDLChallanType").find("option:selected").val();

    disable = 'onchange=OnStatusChange(' + options.rowId + ')';

    var TaxStatus = ''
    if (rowObject.MatType == "T") {
        TaxStatus = '<select id="ddlStatus-' + options.rowId + '" ' + disable + ' style="width:65px;display:none;" title="Require eInvoice  Yes/No" >';
        TaxStatus += '<option value="' + rowObject.Tax_Invoice_No + '" selected="selected">Yes</option> ';
        TaxStatus += '<option value="' + rowObject.Tax_Invoice_No + '">No</option> ';
        TaxStatus += '</select>';
    }
    else {
        TaxStatus = '<select id="ddlStatus-' + options.rowId + '" ' + disable + ' style="width:65px" title="Require eInvoice  Yes/No" >';
        TaxStatus += '<option value="' + rowObject.Tax_Invoice_No + '" selected="selected">Yes</option> ';
        TaxStatus += '<option value="' + rowObject.Tax_Invoice_No + '">No</option> ';
        TaxStatus += '</select>';
    }

    return TaxStatus;
}
function OnStatusChange(rowID) {
    var status = $('#ddlStatus-' + rowID).find("option:selected").text();
    var EwayBillNo = $('#txt_EwayBillNo-' + rowID).val();
    if (EwayBillNo != "" || status == "No") {
        $("#Chk" + rowID).prop("checked", true);
    }
    else
        $("#Chk" + rowID).prop("checked", false);
}

function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
        if (character.match(restrictionType)) {
            if (checkdot == "checkdot") {
                return !isNaN(myfield.value.toString() + character);
            } else {
                return true;
            }
        } else {
            return false;
        }
    }
}

function PrintCancelled(RowID) {
    var Compcode = $('#GrdOrderDetail').jqGrid('getCell', RowID, 'Compcode');
    var EwayBillNo = $('#GrdOrderDetail').jqGrid('getCell', RowID, 'EwayBillNo');
    var MatType = $('#GrdOrderDetail').jqGrid('getCell', RowID, 'MatType');
    var ChallanNo = $('#lnkChallan' + RowID).text();
    var PrintType = $('#ddlEwayBill-' + RowID).find("option:selected").val();
    var ChallanType = $('#DDLChallanType').find('option:selected').val();
    var LoginName = $("#HLoginName").val();

    if (PrintType == "Re-Generate" || PrintType == "6") {
        OpenEwayBill(RowID);
    }
    else {
        if (PrintType != "2" && PrintType != "0") {

            var page = "";
            page = EwayURL + "/Forms/GIMS_eInvoice/DownloadeInvoice.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&Type=" + ChallanType;
            page += "&MatType=" + MatType + "&PrintType=" + PrintType + "";
            window.open(page, '_blank');
            $('#ddlEwayBill-' + RowID).val('0').find("option:selected");
        }
        else if (PrintType == 2) {

            if (ChallanType == 5)
                $("#lblH").text("Are you sure to cancelled E-Way Bill ?");
            else
                $("#lblH").text("Are you sure to cancelled E-Invoice ?");

            $("#DvConfirmEwaybill").dialog({
                title: "Warning !",
                width: 200,
                height: 150,
                resizable: false,
                modal: true,
                autoOpen: true,
                buttons: {
                    "Yes": function () {
                        page = EwayURL + "/Forms/GIMS_eInvoice/Default.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "";
                        page += "&MatType=" + MatType + "&ChallanType=" + ChallanType + "&EwayBillNo=" + EwayBillNo + "&TaskType=" + PrintType + "&LoginName=" + LoginName + " ";
                        window.open(page, 'popup_window' + ChallanNo, 'width=800,height=400,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,titlebar=0,location=no,scrollbars=1')
                        $('#DvConfirmEwaybill').dialog("close");
                    },
                    "No": function () {
                        $('#DvConfirmEwaybill').dialog("close");
                    }
                }, position: ['center', 'center']

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

        }
    }

}