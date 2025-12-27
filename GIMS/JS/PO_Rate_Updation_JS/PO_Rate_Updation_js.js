var URL = "PO_RateUpdation.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var RefreshGrid = 0;
$(document).ready(function () {

});
function OnLoadCallEditMethod(DP_Date, Compcode, UID, Buyer, Style, Process, Key_No, MatType) {
    $("#HDP_Date").val(DP_Date);
    $("#HCompcode").val(Compcode);
    $("#HUID").val(UID);
    $("#HBuyer").val(Buyer);
    $("#HStyle").val(Style);
    $("#HProcess").val(Process);
    $("#HKey_No").val(Key_No);
    $("#HMatType").val(MatType);
    if (MatType == 'A')
        $("#LblHeader").text('Accessory Rate & Delivery Details');
    else if (MatType == 'F')
        $("#LblHeader").text('Fabric Rate & Delivery Details');

    BindGrid();
}
function BindGrid() {

    var DP_Date = $("#HDP_Date").val();
    var Compcode = $("#HCompcode").val();
    var UID = $("#HUID").val();
    var Buyer = $("#HBuyer").val();
    var Style = $("#HStyle").val();
    var Process = $("#HProcess").val();
    var Key_No = $("#HKey_No").val();
    var MatType = $("#HMatType").val();
    var WidthHide = false;
    if (MatType == "A")
        WidthHide = true;

    $('#GrdPorateUpdation').jqGrid('GridUnload');
    $("#GrdPorateUpdation").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            DP_Date: DP_Date, Compcode: Compcode, UID: UID, Buyer: Buyer, Style: Style, Process: Process, Key_No: Key_No, MatType: MatType
        },
        colNames: ['Buyer', 'Key Number', 'Po no <br/> Po_date', 'PO_no', 'Vendor', 'Item', 'width', 'Process', 'Style', 'Approx', 'Rate'
            , 'Currency', 'Order <br/>Received <br/>Balance', 'Bal. Qty', 'To. RecQty', 'Unit', 'Close <br/>PO', 'Sup. 	StartDt <br/> Rev.	StartDt'
            , 'Sup.EndDt <br/> Rev.EndDt', 'PO <br/> Remarks', 'Remarks <br/>(Itemwise)', '', ''],

        colModel: [
                { name: 'BUYER', index: 'BUYER', align: 'left', width: 80 },
                { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 1, hidden: true },
                { name: 'Po_date', index: 'Po_date', align: 'left', width: 75, formatter: PODetail },
                { name: 'PO_no', index: 'PO_no', align: 'left', width: 1, hidden: true },
                { name: 'Vendor', index: 'Vendor', align: 'left', width: 120 },
                { name: 'Item1', index: 'Item1', align: 'left', width: 200 },
                { name: 'width', index: 'width', align: 'left', width: 40, hidden: WidthHide },
                { name: 'Process', index: 'Process', align: 'left', width: 100 },
                { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 100 },
                { name: 'Approx', index: 'Approx', align: 'left', width: 35, formatter: ApproxDet },
                { name: 'Rate', index: 'Rate', align: 'right', width: 80, formatter: RateDetail },
                { name: 'Currency', index: 'Currency', align: 'left', width: 1, hidden: true },
                { name: 'ordered_qty', index: 'ordered_qty', align: 'right', width: 60, formatter: OrderQtyDet },
                { name: 'Balance_Qty', index: 'Balance_Qty', align: 'left', width: 1, hidden: true },
                { name: 'Totrecvd_qty', index: 'Totrecvd_qty', align: 'left', width: 1, hidden: true },
                { name: 'UNITS', index: 'UNITS', align: 'left', width: 40 },
                { name: 'fpoClose', index: 'fpoClose', align: 'left', width: 40, formatter: PoClose },
                { name: 'delDate', index: 'delDate', align: 'left', width: 80, formatter: DelDateDet },
                { name: 'NuDel_date', index: 'NuDel_date', align: 'left', width: 80, formatter: NuDelDateDet },
                { name: 'Remark', index: 'Remark', align: 'left', width: 100, formatter: LblRemark },
                { name: 'Remark2', index: 'Remark2', align: 'left', width: 100, formatter: LblRemark2 },

                { name: 'Dt_TNAStatus', index: 'Dt_TNAStatus', align: 'left', width: 1, hidden: true },
                { name: 'RevDt_TNAStatus', index: 'RevDt_TNAStatus', align: 'left', width: 1, hidden: true },

        ],
        height: 350,
        width: 1250,
        rowNum: 10000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: true },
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

}
function PODetail(cellvalue, options, rowObject) {
    var StrCtrl = "";
    StrCtrl = '<label id="LblPONo-' + options.rowId + '">' + rowObject.PO_no + ' </label><br/>';
    StrCtrl += '<label id="LblPODate-' + options.rowId + '">' + rowObject.Po_date + ' </label>';
    return StrCtrl;
}
function RateDetail(cellvalue, options, rowObject) {
    var StrCtrl = "";
    StrCtrl = '<label id="LblRate-' + options.rowId + '">' + rowObject.Rate + ' </label>&nbsp;';
    StrCtrl += '<label id="LblCurrency-' + options.rowId + '">' + rowObject.Currency + ' </label>';
    return StrCtrl;

}
function OrderQtyDet(cellvalue, options, rowObject) {
    var StrCtrl = "";
    StrCtrl = '<label id="LblOrderQty-' + options.rowId + '">' + rowObject.ordered_qty + ' </label><br/>';
    StrCtrl += '<label id="LblRecQty-' + options.rowId + '">' + rowObject.Totrecvd_qty + ' </label><br/>';
    StrCtrl += '<label id="LblBalQty-' + options.rowId + '">' + rowObject.Balance_Qty + ' </label>';
    return StrCtrl;
}
function ApproxDet(cellvalue, options, rowObject) {
    var Approxdet = (rowObject.Approx == "0" ? "Fixed" : "Approx");

    var StrCtrl = "";
    StrCtrl = '<label id="LblApprox-' + options.rowId + '">' + Approxdet + ' </label><br/>';
    return StrCtrl;
}
function PoClose(cellvalue, options, rowObject) {
    var Closedet = (rowObject.fpoClose == "N" ? "No" : "Yes");

    var StrCtrl = "";
    StrCtrl = '<label id="LblPoClose-' + options.rowId + '">' + Closedet + ' </label><br/>';
    return StrCtrl;
}
function LblRemark(cellvalue, options, rowObject) {
    var Remark1 = "";
    if (rowObject.Remark != "" && rowObject.Remark != "\r\n")
        Remark1 = rowObject.Remark.slice(0, 10) + '<br/><a href="javascript:void(0);" title="' + rowObject.Remark + '" onclick="OpenEditPopup(1,' + options.rowId + ')"> Read more..</a>';
    var StrCtrl = "";
    StrCtrl = '<label id="LblRemark1-' + options.rowId + '" title="' + rowObject.Remark + '">' + Remark1 + ' </label><br/>';
    return StrCtrl;
}
function LblRemark2(cellvalue, options, rowObject) {
    var Remark2 = "";
    if (rowObject.Remark2 != "" && rowObject.Remark2 != "\r\n")
        Remark2 = rowObject.Remark2.slice(0, 10) + '<br/><a href="javascript:void(0);" title="' + rowObject.Remark2 + '" onclick="OpenEditPopup(2,' + options.rowId + ')"> Read more..</a>';
    var StrCtrl = "";
    StrCtrl = '<label id="LblRemark2-' + options.rowId + '" title="' + rowObject.Remark2 + '">' + Remark2 + ' </label><br/>';
    return StrCtrl;
}
function DelDateDet(cellvalue, options, rowObject) {
    var StrCtrl = "";
    StrCtrl = '<label id="Lbldel_date-' + options.rowId + '">' + rowObject.del_date + ' </label><br/>';
    StrCtrl += '<label id="LblNuDel_date-' + options.rowId + '">' + rowObject.Rev_Del_Date + ' </label><br/>';
    return StrCtrl;
}
function NuDelDateDet(cellvalue, options, rowObject) {
    var StrCtrl = "";


    if (rowObject.Dt_TNAStatus == 1)
        StrCtrl = '<label id="LblRev_Del_Date-' + options.rowId + '" style="color:red">' + rowObject.NuDel_date + ' </label><br/>';
    else
        StrCtrl = '<label id="LblRev_Del_Date-' + options.rowId + '">' + rowObject.NuDel_date + ' </label><br/>';

    if (rowObject.RevDt_TNAStatus==1)
        StrCtrl += '<label id="LblRev_NuDel_Date-' + options.rowId + '" style="color:red">' + rowObject.Rev_NuDel_Date + ' </label><br/>';
    else
        StrCtrl += '<label id="LblRev_NuDel_Date-' + options.rowId + '">' + rowObject.Rev_NuDel_Date + ' </label><br/>';

    return StrCtrl;

}
function OpenEditPopup(Type, RowNo) {
    var DialogTitle = "";

    if (Type == 1) {
        DialogTitle = "PO Remarks";
    }
    else {
        DialogTitle = "Remarks (Itemwise)";
    }
    var Remark = $("#LblRemark" + Type + '-' + RowNo).attr('title');
    $("#LblRemark").text(Remark);

    $("#DialogRemark").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 250,
        width: 400,
        hide: 'fold',
        show: 'blind',
        title: DialogTitle
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}