var URL = "Grn_Approval.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var test = new FormData();
var CountFileAppend = 0;
$(document).ready(function () {
    $("#TxtChallano").change(function () {
        if ($(this).val() != '')
            $("#txtChallandate").prop("disabled", false);
        else
            $("#txtChallandate").prop("disabled", true);
    });
    $("#DDlChallano").change(function () {
        $("#txtChallandate").prop("disabled", true);
        $("#txtChallandate").val($(this).find('option:selected').val());
    });
    $("#BtnCancel").click(function () {
        $("#DialogDebitDetail").dialog('close');
    });

    $("#DDLQtyReturn").change(function () {
        if ($(this).find('option:selected').text() == 'Yes') {
            $("#DDlChallano").prop("disabled", false);
            $("#TxtChallano").prop("disabled", false);
        }
        else {
            $("#DDlChallano").prop("disabled", true);
            $("#TxtChallano").val('-Select-');
            $("#TxtChallano").prop("disabled", true);
            $("#txtChallandate").val('');
            $("#txtChallandate").prop("disabled", true);
        }
    });

    $("#txtDebitnoteno").keypress(function (e) {
        if (e.which == 13) {
            $("#DialogSearchDebitNote").dialog({
                title: "Approval",
                width: 600,
                height: 'auto',
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 100],
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


            BindOldDebitNote();
        }
    });
    $("#BtnOk").click(function () {
        var CurrRow = $("#DialogDebitDetail").data('SelRow');
        var reptype = $("#DialogDebitDetail").data('OpenFrom');


        var ChallanNo = ($("#TxtChallano").val() == '-Select-' ? '' : $("#TxtChallano").val());
        var ChallanDate = $("#txtChallandate").val();
        var Debitnoteno = $("#txtDebitnoteno").val();
        var Debitnotedate = $("#txtDebitnotedate").val();

        if (reptype == 'Debit') {
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'QtyReturn', $("#DDLQtyReturn").find('option:selected').text());
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'DebitChallanNo', ChallanNo);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'DebitChallanDt', ChallanDate);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'DebitNoteNo', Debitnoteno);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'DebitNoteDt', Debitnotedate);
            $("#DialogDebitDetail").dialog('close');
        }

        if (reptype == 'FOC') {
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'QtyReturn', $("#DDLQtyReturn").find('option:selected').text());
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'FOCChallanNo', ChallanNo);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'FOCChallanDt', ChallanDate);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'FOCNoteNo', Debitnoteno);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'FOCNoteDt', Debitnotedate);
            $("#DialogDebitDetail").dialog('close');
        }

        if (reptype == 'CutWaste') {
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'QtyReturn', $("#DDLQtyReturn").find('option:selected').text());
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'CutWasteChallanNo', ChallanNo);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'CutWasteChallanDt', ChallanDate);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'CutWasteNoteNo', Debitnoteno);
            $('#GrdApproveRecord').jqGrid('setCell', CurrRow, 'CutWasteNoteDt', Debitnotedate);
            $("#DialogDebitDetail").dialog('close');
        }



    });
    $(".btnApprove").click(function () {

        if (ValidateSave() == false)
            return;

        $("#LblConfirm").text('Are you sure to save record ?');

        var ReportType = $("#DDLSelectItem").find('option:selected').val();



        $("#ConfirmDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            title: 'Confirmation',
            buttons: {
                "Confirm": function () {
                    if (ReportType == 3 || ReportType == 4)
                        SaveRecord();
                    else if (ReportType == 8 || ReportType == 9) {
                        ApproveIssueRecord();
                    }
                    else if (ReportType == 11) {
                        ApprovePORecord();
                    }
                    else if (ReportType == 12) {
                        ApprovePORecord();
                    }
                    else if (ReportType == 13) {
                        ApproveAccLibRecord();
                    }
                    else if (ReportType == 14) {
                        ApproveAccLibRecord();
                    }
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                },
                "Cancel": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });
    $(".Refresh").click(function () {
        location.reload();
    });
    $("#DDLSelectItem").change(function () {
        if ($(this).find('option:selected').val() == 4 || $(this).find('option:selected').val() == 3 || $(this).find('option:selected').val() == 13)
            location.href = "Grn_Approval.aspx?ReportType=" + $(this).find('option:selected').val() + ""
        else
            location.href = "/ExportOrder/Entry/Approval/Approval.aspx?ReportType=" + $(this).find('option:selected').val() + ""
    });
    $('#test label').on('click', function (event) {
        var row = $(this).closest('tr');
        ROwHighLighted(row);

    });
});

function OnLoadJquery(UserName, CompCode, ReportType, MatType, CUserName, Compname, KeyNo) {
    $("#DDLSelectItem").val(ReportType).find('option:selected');
    $("#HCUserName").val(CUserName);
    $("#HCompName").val(Compname)
    $("#HMattype").val(MatType);

    $('#txtChallandate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
    });//.datepicker("setDate", "0");

    $('#txtDebitnotedate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
    });//.datepicker("setDate", "0");
    $("#HKeyNo").val(KeyNo);

    $("#HUserName").val(UserName);
    $("#HCompcode").val(CompCode);
    //  BindAllItem();

    if (ReportType == 3 || ReportType == 4)
        BindGrid();
    else if (ReportType == 8 || ReportType == 9) {
        BindIssueGrid();
    }
    else if (ReportType == 11) {
        BindPOGrid();
    }
    else if (ReportType == 12) {
        BindPOGrid();
    }
    else if (ReportType == 13) {
        AcceLiability();
        $("#lblHeader").text("");
    }
    else if (ReportType == 14) {
        FabLiability();
        $("#lblHeader").text("");
    }
    if (KeyNo != "") {
        $("#DDLSelectItem").prop("disabled", true);
        $("#lblHeader").hide();
    }
}

function AcceLiability() {
    var UserName = $("#HUserName").val();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var ReportType = $("#DDLSelectItem").find('option:selected').val();
    var KeyNo = $("#HKeyNo").val();
    if (KeyNo != "") {
        $("#2Div1024").hide();
        $("#Mastermainmenu").hide();
    }

    $('#GrdApproveRecord').jqGrid('GridUnload')
    $("#GrdApproveRecord").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { UserName: UserName, CompCode: CompCode, MatType: MatType, ReportType: ReportType, KeyNo: KeyNo },
        colNames: ['', 'REQ#/Date', 'REQ Date', 'Style', 'Key#','Order Qty', 'PD Merchant', 'Accessory', 'Type', 'Size', 'Colour', 'Req Qty'
            ,'Lib Type', 'Lib Qty', 'Lib Reason', '', ''],
        colModel: [
            { name: 'Select', index: 'Select', align: 'Left', width: 20, search: false, formatter: ChkSelect },
            { name: 'Req_no', index: 'Req_no', align: 'Left', width: 70, search:true, formatter: funReq_no  },
            { name: 'Req_date', index: 'Req_date', align: 'Left', width: 50, search: true, hidden: true },//, formatter: 'date', formatoptions: { srcformat: 'd/m/Y', newformat: 'd/m/Y' } },
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 80, search: true },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 60, search: false },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60, search: false },
            { name: 'MERCHANTName', index: 'MERCHANTName', align: 'Left', width: 60, search: false },
            { name: 'ACCESSORY', index: 'ACCESSORY', align: 'Left', width: 70, search: false },
            { name: 'Type', index: 'Type', align: 'Left', width: 50, search: false },
            { name: 'SIZEs', index: 'SIZEs', align: 'Left', width: 30, search: false},
            { name: 'Colour', index: 'Colour', align: 'Left', width: 50, search: false },
            { name: 'Quantity', index: 'Quantity', align: 'right', width: 50, search: false },
            { name: 'Lib_Type', index: 'Lib_Type', align: 'right', width: 50, search: false },
            { name: 'Lib_Qty', index: 'Lib_Qty', align: 'right', width: 50, search: false },
            { name: 'Lib_Reason', index: 'Lib_Reason', align: 'right', width: 50, formatter: txtLib_Reason, search: false },
            { name: 'Req_id', index: 'Req_id', align: 'Left', width: 80, hidden: true, search: false },
            { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 80, formatter: LinkBudStyle, search: false },
        ],
        height: 300,
        width: 1100,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids) {

        },
        gridComplete: function () {
            //  BindExtraReason();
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
    jQuery("#GrdApproveRecord").jqGrid('filterToolbar', {
        autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn"
    });
}

function txtLib_Reason(cellvalue, options, rowObject) {
    StrText = '<input  id="txtLib_Reason-' + options.rowId + '"  value="' + rowObject.Lib_Reason + '" />'
    return StrText;
}


function FabLiability() {
    var UserName = $("#HUserName").val();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var ReportType = $("#DDLSelectItem").find('option:selected').val();
    var KeyNo = $("#HKeyNo").val();
    if (KeyNo != "") {
        $("#2Div1024").hide();
        $("#Mastermainmenu").hide();
    }

    $('#GrdApproveRecord').jqGrid('GridUnload')
    $("#GrdApproveRecord").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { UserName: UserName, CompCode: CompCode, MatType: MatType, ReportType: ReportType, KeyNo: KeyNo },
        colNames: ['', 'REQ#/Date', 'REQ Date', 'Style', 'Key#', 'Order Qty', 'PD Merchant', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Req. Qty'
            , 'Lib Qty', 'Lib Reason', '', ''],
        colModel: [
            { name: 'Select', index: 'Select', align: 'Left', width: 20, formatter: ChkSelect },
            { name: 'Req_no', index: 'Req_no', align: 'Left', width: 70, formatter: funReq_no },
            { name: 'Req_date', index: 'Req_date', align: 'Left', width: 50, hidden: true },//, formatter: 'date', formatoptions: { srcformat: 'd/m/Y', newformat: 'd/m/Y' }
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 80 },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 60 },
            { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60 },
            { name: 'MERCHANTName', index: 'MERCHANTName', align: 'Left', width: 60 },
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 70 },
            { name: 'Print', index: 'Print', align: 'Left', width: 50 },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 50 },
            { name: 'Quality', index: 'Quality', align: 'Left', width: 50 },
            { name: 'Process', index: 'Process', align: 'Left', width: 50 },
            { name: 'Quantity', index: 'Quantity', align: 'right', width: 50 },
            { name: 'Lib_Qty', index: 'Lib_Qty', align: 'right', width: 50 },
            { name: 'Lib_Reason', index: 'Lib_Reason', align: 'right', width: 50, formatter: txtLib_Reason },
            { name: 'Req_id', index: 'Req_id', align: 'Left', width: 80, hidden: true },
            { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 80, formatter: LinkBudStyle },
        ],
        height: 300,
        width: 1100,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids) {

        },
        //onSelectRow: function (id) {
        //    const rowData = $("#GrdApproveRecord").jqGrid('getRowData', id);

        //    const dialogHtml = `
        //            <div id="dynamicDialog" title="Row Details" style="font-family: Arial, sans-serif; font-size: 14px; padding: 10px; max-width: 500px; ">

        //                <table style="width: 100%; border-collapse: collapse;">
        //                    <tbody>
        //                        <tr>
        //                            <td style="padding: 8px; width: 30%;"><label for="qty">Qty:</label></td>
        //                            <td style="padding: 8px;"><input type="number" id="qty" style="width: 100%; padding: 6px;"/></td>
        //                        </tr>
        //                        <tr>
        //                            <td style="padding: 8px;"><label for="rate">Rate:</label></td>
        //                            <td style="padding: 8px;"><input type="number" id="rate" style="width: 100%; padding: 6px;" step="0.01"/></td>
        //                        </tr>
        //                        <tr>
        //                            <td style="padding: 8px;"><label for="amount">Amount:</label></td>
        //                            <td style="padding: 8px;"><input type="number" id="amount" style="width: 100%; padding: 6px;" step="0.01"/></td>
        //                        </tr>
        //                        <tr>
        //                            <td style="padding: 8px;"><label for="duedate">Due Date:</label></td>
        //                            <td style="padding: 8px;"><input type="date" id="duedate" style="width: 100%; padding: 6px;"/></td>
        //                        </tr>
        //                        <tr>
        //                            <td style="padding: 8px;"><label for="reason">Reason Drop:</label></td>
        //                            <td style="padding: 8px;"><input type="text" id="reason" style="width: 100%; padding: 6px;"/></td>
        //                        </tr>
        //                        <tr>
        //                            <td style="padding: 8px;"><label for="remarks">Remarks:</label></td>
        //                            <td style="padding: 8px;"><textarea id="remarks" rows="3" style="width: 100%; padding: 6px;"></textarea></td>
        //                        </tr>
        //                    </tbody>
        //                </table>
        //            </div>
        //        `;


            
        //    $("#dynamicDialog").remove();
            
        //    $("body").append(dialogHtml);
           
          
        //    $("#dynamicDialog").dialog({
        //        modal: true,
        //        width: 600,
        //        buttons: {
        //            "Save": function () {
        //                $(this).dialog("close");
        //            }
        //        },
        //        open: function () {
        //            $('.ui-dialog-titlebar').css({
        //                'background-color': '#008CBA',
        //                'color': 'white',
        //                'padding': '6px'
        //            });
        //        }
        //    });
        //},

        gridComplete: function () {
            //  BindExtraReason();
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


function BindPOLockGrid() {
    var JKey_Number = $("#HKey_Number").val();

    $('#GrdPOLock').jqGrid('GridUnload');
    $("#GrdPOLock").jqGrid({
        url: URL + "/BindPOLockGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_number: JKey_Number },
        colNames: ['PO Type', 'PO NO', 'PO Date', 'Vendor', 'Unit', 'Material', 'Type/Print', 'Colour', 'Size/Quality', 'Process'
            , 'Unlock type', 'Unlock remark', '', '', ''
            , '', '', '', '', ''],
        colModel: [
            { name: 'POType', index: 'POType', align: 'left', width: 35 },
            { name: 'po_no', index: 'po_no', align: 'left', width: 35 },
            { name: 'Po_date', index: 'Po_date', align: 'left', width: 35 },
            { name: 'Vendor', index: 'Vendor', align: 'left', width: 100 },
            { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 35 },
            { name: 'ACCESSORY', index: 'N_CompCode', align: 'left', width: 50 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 35 },
            { name: 'Color', index: 'Color', align: 'left', width: 35 },
            { name: 'SIZEs', index: 'SIZEs', align: 'left', width: 35 },
            { name: 'process', index: 'process', align: 'left', width: 35 },

            { name: 'UnclockType', index: 'UnclockType', align: 'left', width: 50, formatter: POUnclockType },
            { name: 'UnclockRemark', index: 'UnclockRemark', align: 'left', width: 60, formatter: POUnclockRemark },

            { name: 'Refresh', index: 'Refresh', align: 'left', width: 30, formatter: PORefreshLink },
            { name: 'Unclock', index: 'Unclock', align: 'left', width: 30, formatter: POUnclockLink },

            { name: 'CompCode', index: 'CompCode', hidden: true },
            { name: 'MatType', index: 'MatType', hidden: true },

            { name: 'AccID', index: 'AccID', hidden: true },
            { name: 'TypePrintID', index: 'TypePrintID', hidden: true },
            { name: 'ColourID', index: 'ColourID', hidden: true },
            { name: 'SizeQualityID', index: 'SizeQualityID', hidden: true }
        ],
        height: 280,
        width: 1000,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        gridComplete: function () {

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

function BindAllItem() {
    var UserName = $("#HUserName").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindItem",
            contentType: "application/json; charset=utf-8",
            data: { UserName: JSON.stringify(UserName) },
            dataType: "json",
            async: false,
            success: function (response) {

                //$('#DDLSelectItem option').each(function () {
                //    var AllItem = response.d;

                //    if (AllItem.indexOf(this.text.toString().toUpperCase()) > -1) {
                //        exists = true;

                //    }
                //    else {
                //        var RemoveItem = this.text;
                //        jQuery("#DDLSelectItem option").filter(function () {
                //            return $.trim($(this).text()) == RemoveItem
                //        }).remove();

                //        exists = false;
                //    }
                //});

                //$('#DDLSelectItem').append($("<option ></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    $('#DDLSelectItem').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                //});
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function funReq_no(cellvalue, options, rowObject) {
    var CtrlString = '<label>' + rowObject.Req_no + '</label><br/><br/>';
    CtrlString += '<label>' + rowObject.Req_date + '</label>';
    return CtrlString;
}

function ItemData(cellvalue, options, rowObject) {
    var MatType = $("#HMattype").val();
    var CtrlString = "";
    if (MatType == "F")
        CtrlString = "<a id='AnchorItem-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenItemPopup(this," + options.rowId
            + "," + rowObject.Sty_id + "," + rowObject.fid + "," + rowObject.pid + "," + rowObject.cid + "," + rowObject.qid + ",\"F\",\"" + rowObject.Process + "\"," + rowObject.Import + ",\"" + rowObject.UOM + "\");'>" + rowObject.Item + "</a>";
    else
        CtrlString = rowObject.Item;
    return CtrlString;
}

function OpenItemPopup(Ctrl, CurrRow, Sty_id, MaterialID, PrintID, ColorID, QualityID, MaterialType, Process, Import, Pur_UOM) {
    var url = "/Production/Report/MatCompleteDet/MatCompleteDetail.aspx?Style=" + Sty_id + "&Key_Number=&Fab_ID=" + MaterialID + "&PrintID=" + PrintID + "";
    url += "&ColorID=" + ColorID + "&QualityID=" + QualityID + "&MType=" + MaterialType + "&Size=&AccType=";
    url += "&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "";

    window.open(url, 'popup_MaterialCompleteDetail1', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
}

function BindGrid() {
    var UserName = $("#HUserName").val();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var ReportType = $("#DDLSelectItem").find('option:selected').val();
    var KeyNo = $("#HKeyNo").val();
    if (KeyNo != "") {
        $("#2Div1024").hide();
        $("#Mastermainmenu").hide();
    }

    $('#GrdApproveRecord').jqGrid('GridUnload')
    $("#GrdApproveRecord").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { UserName: UserName, CompCode: CompCode, MatType: MatType, ReportType: ReportType, KeyNo: KeyNo },
        colNames: ['', 'GRN#<br/>GRN Dt', 'PO No.', 'Vender', 'Buyer</br> StyleNo', 'StyleNo', 'Item', 'Process', 'UOM', 'PO<br/> Qty',
            'Already<br/> received', 'Iss Qty', 'Current<br/>GRNQty', 'Extra<br/> Qty', 'Debit <br/>Qty',
            'FOC <br/>Qty', 'CutWaste<br/> Qty', 'Rate', 'Extra <br/>Value', 'Reason', 'Remarks', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', ''],
        colModel: [

            { name: 'Select', index: 'Select', align: 'Left', width: 20, formatter: ChkSelect },
            { name: 'grn_no', index: 'grn_no', align: 'Left', width: 80, formatter: LblGrnNoDate },
            { name: 'PO_NO', index: 'PO_NO', align: 'Left', width: 50 },
            { name: 'Vendor', index: 'Vendor', align: 'Left', width: 70 },
            { name: 'buyer', index: 'buyer', align: 'Left', width: 60, formatter: LblBuyerStyle },
            { name: 'StyleNo', index: 'StyleNo', align: 'Left', width: 60, hidden: true },
            { name: 'Item', index: 'Item', align: 'Left', width: 70, formatter: ItemData },
            { name: 'Process', index: 'Process', align: 'Left', width: 50 },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 30 },
            {
                name: 'pO_Qty', index: 'pO_Qty', align: 'right', width: 50, formatter: 'number',
                formatoptions: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
            },
            {
                name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 50, formatter: 'number',
                formatoptions: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
            },
            {
                name: 'iss_qty', index: 'iss_qty', align: 'right', width: 50, formatter: 'number',
                formatoptions: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
            },
            {
                name: 'CurrentGrnQty', index: 'CurrentGrnQty', align: 'right', width: 50, formatter: 'number',
                formatoptions: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
            },
            {
                name: 'ExtraQty', index: 'ExtraQty', align: 'right', width: 50, formatter: 'number',
                formatoptions: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
            },
            { name: 'DebitQty', index: 'DebitQty', align: 'center', width: 50, formatter: TxtDebitQty },
            { name: 'FOCQty', index: 'FOCQty', align: 'right', width: 50, formatter: TxtFOCQty },
            { name: 'ReusableQty', index: 'ReusableQty', align: 'right', width: 50, formatter: TxtCutWasteQty },
            { name: 'Rate', index: 'Rate', align: 'right', width: 50 },
            {
                name: 'Extravalue', index: 'Extravalue', align: 'right', width: 70, formatter: 'number',
                formatoptions: { decimalSeparator: ".", decimalPlaces: 2, defaultValue: '0.00' }
            },
            { name: 'Extra_Reason', index: 'Extra_Reason', align: 'Left', width: 70, formatter: DDLExtraReason },
            { name: 'Remark', index: 'Remark', align: 'center', width: 75, formatter: TxtRemark },
            { name: 'UploadFile', index: 'UploadFile', align: 'Left', width: 60, formatter: LblUploadFile },
            { name: 'VendorId', index: 'VendorId', align: 'Left', hidden: true },
            { name: 'QtyReturn', index: 'QtyReturn', align: 'Left', hidden: true },
            { name: 'DebitChallanNo', index: 'DebitChallan', align: 'Left', hidden: true },
            { name: 'DebitChallanDt', index: 'DebitChallanDt', align: 'Left', hidden: true },
            { name: 'DebitNoteNo', index: 'DebitNoteNo', align: 'Left', hidden: true },
            { name: 'DebitNoteDt', index: 'DebitNoteDt', align: 'Left', hidden: true },
            { name: 'FOCChallanNo', index: 'FOCChallanNo', align: 'Left', hidden: true },
            { name: 'FOCChallanDt', index: 'FOCChallanDt', align: 'Left', hidden: true },
            { name: 'FOCNoteNo', index: 'FOCNoteNo', align: 'Left', hidden: true },
            { name: 'FOCNoteDt', index: 'FOCNoteDt', align: 'Left', hidden: true },
            { name: 'CutWasteChallanNo', index: 'CutWasteChallanNo', align: 'Left', hidden: true },
            { name: 'CutWasteChallanDt', index: 'CutWasteChallanDt', align: 'Left', hidden: true },
            { name: 'CutWasteNoteNo', index: 'CutWasteNoteNo', align: 'Left', hidden: true },
            { name: 'CutWasteNoteDt', index: 'CutWasteNoteDt', align: 'Left', hidden: true },
            { name: 'grnid', index: 'grnid', align: 'Left', hidden: true },
            { name: 'po_id', index: 'po_id', align: 'Left', hidden: true },
            { name: 'Grn_DT', index: 'Grn_DT', align: 'Left', hidden: true },

        ],
        height: 300,
        width: 1200,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids) {

        },
        gridComplete: function () {
            BindExtraReason();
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

    $('#GrdApproveRecord').jqGrid('setLabel', 'pO_Qty', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'Alreadymade', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'iss_qty', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'CurrentGrnQty', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'ExtraQty', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'DebitQty', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'FOCQty', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'ReusableQty', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'Rate', '', { 'text-align': 'right' });
    $('#GrdApproveRecord').jqGrid('setLabel', 'Extravalue', '', { 'text-align': 'right' });
}

function ChkSelect(cellvalue, options, rowObject) {
    var ReportType = $("#DDLSelectItem").find('option:selected').val();
    if (ReportType == 3 || ReportType == 4)
        return ' <input type="checkbox" id="ChkSelect-' + options.rowId + '" onchange="GRNcheckBox(event,this,' + options.rowId + ')"> ';
    else
        return ' <input type="checkbox" id="ChkSelect-' + options.rowId + '">';
}
function LblBuyerStyle(cellvalue, options, rowObject) {
    return ' <label id="LblBuyer-' + options.rowId + '">' + rowObject.buyer + '</label><br/>  <label id="LblStyleNo-' + options.rowId + '">' + rowObject.StyleNo + '</label>';
}
function LblGrnNoDate(cellvalue, options, rowObject) {
    return ' <label id="LblGrnNo-' + options.rowId + '">' + rowObject.grn_no + '</label><br/>  <label id="LblGrnDate-' + options.rowId + '">' + rowObject.Grn_DT + '</label>';
}
function TxtDebitQty(cellvalue, options, rowObject) {
    var Type = "Debit";
    return ' <input type="text" id="txtDebitQty-' + options.rowId + '"  class="txtNumeric" value=' + cellvalue + ' onkeyup="ChangeDebitQty(event,this,' + options.rowId + ',\'' + Type + '\');" onkeypress="return restrictInput(this, event, integerOnly);">';
}
function TxtFOCQty(cellvalue, options, rowObject) {
    var Type = "FOC";
    return ' <input type="text" id="txtFOCQty-' + options.rowId + '" class="txtNumeric" value=' + cellvalue + ' onkeyup="ChangeFOCQty(event,this,' + options.rowId + ',\'' + Type + '\');" onkeypress="return restrictInput(this, event, integerOnly);">';
}
function TxtCutWasteQty(cellvalue, options, rowObject) {
    var Type = "CutWaste";
    return ' <input type="text" id="txtCutWasteQty-' + options.rowId + '" class="txtNumeric" value=0  onkeyup="ChangeCutWaste(event,this,' + options.rowId + ',\'' + Type + '\');" onkeypress="return restrictInput(this, event, integerOnly);">';
}
function DDLExtraReason(cellvalue, options, rowObject) {
    return '<select id="DDLExtraReason-' + options.rowId + '" class="ExtraReason" onchange="ChangeExtrareason(this,' + options.rowId + ');"><option value="0">-Select-</option</select> ';
}
function TxtRemark(cellvalue, options, rowObject) {
    return ' <textarea rows="3" cols="5"  id="txtRemarks-' + options.rowId + '" class="txtNormal" onkeypress="ChangeRemarks(this,' + options.rowId + ');"></textarea>';
}
function BindExtraReason() {
    $('.ExtraReason').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindExtrareason",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $('.ExtraReason').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('.ExtraReason').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));


                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function ChangeExtrareason(Ctrl, Rowno) {
    ROwHighLighted(Rowno);
    $(Ctrl).attr('title', $(Ctrl).find('option:selected').text());
    $("#ChkSelect-" + Rowno).prop('checked', true);
}
function ChangeRemarks(Ctrl, Rowno) {
    ROwHighLighted(Rowno);
    $(Ctrl).attr('title', $(Ctrl).val());
    $("#ChkSelect-" + Rowno).prop('checked', true);
}
function ChangeCutWaste(e, Ctrl, Rowno, reptype) {
    ROwHighLighted(Rowno);
    if (validateQty() == false)
        return;

    $("#DialogDebitDetail").data('SelRow', Rowno);
    $(Ctrl).attr('title', $(Ctrl).val());
    $("#ChkSelect-" + Rowno).prop('checked', true);
    if (e.which == 13) {
        var PO_NO = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'PO_NO');
        OpenPOpup(reptype);
        BindChallanNo(PO_NO);
    }
}
function ChangeFOCQty(e, Ctrl, Rowno, reptype) {
    ROwHighLighted(Rowno);
    if (validateQty() == false)
        return;

    $("#DialogDebitDetail").data('SelRow', Rowno);
    $(Ctrl).attr('title', $(Ctrl).val());
    $("#ChkSelect-" + Rowno).prop('checked', true);
    if (e.which == 13) {
        var PO_NO = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'PO_NO');
        OpenPOpup(reptype);
        BindChallanNo(PO_NO);
    }
}
function ChangeDebitQty(e, Ctrl, Rowno, reptype) {
    ROwHighLighted(Rowno);
    if (validateQty() == false)
        return;

    $("#DialogDebitDetail").data('SelRow', Rowno);

    $(Ctrl).attr('title', $(Ctrl).val());
    $("#ChkSelect-" + Rowno).prop('checked', true);
    if (e.which == 13) {
        var PO_NO = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'PO_NO');
        OpenPOpup(reptype);
        BindChallanNo(PO_NO);
    }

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
function OpenPOpup(reptype) {
    var ids = $("#DialogDebitDetail").data('SelRow');


    var QtyReturn = $('#GrdApproveRecord').jqGrid('getCell', ids, 'QtyReturn');
    var ChallanNo = $('#GrdApproveRecord').jqGrid('getCell', ids, 'DebitChallanNo');
    var ChallanDate = $('#GrdApproveRecord').jqGrid('getCell', ids, 'DebitChallanDt');
    var Debitnoteno = $('#GrdApproveRecord').jqGrid('getCell', ids, 'DebitNoteNo');
    var Debitnotedate = $('#GrdApproveRecord').jqGrid('getCell', ids, 'DebitNoteDt');

    var FOCChallanNo = $('#GrdApproveRecord').jqGrid('getCell', ids, 'FOCChallanNo');
    var FOCChallanDt = $('#GrdApproveRecord').jqGrid('getCell', ids, 'FOCChallanDt');
    var FOCNoteNo = $('#GrdApproveRecord').jqGrid('getCell', ids, 'FOCNoteNo');
    var FOCNoteDt = $('#GrdApproveRecord').jqGrid('getCell', ids, 'FOCNoteDt');

    var CutWasteChallanNo = $('#GrdApproveRecord').jqGrid('getCell', ids, 'CutWasteChallanNo');
    var CutWasteChallanDt = $('#GrdApproveRecord').jqGrid('getCell', ids, 'CutWasteChallanDt');
    var CutWasteNoteNo = $('#GrdApproveRecord').jqGrid('getCell', ids, 'CutWasteNoteNo');
    var CutWasteNoteDt = $('#GrdApproveRecord').jqGrid('getCell', ids, 'CutWasteNoteDt');


    $("#DDLQtyReturn option").filter(function (index) { return $(this).text() === QtyReturn }).attr('selected', 'selected');

    if (reptype == 'Debit') {
        $("#TxtChallano").val(ChallanNo);
        $("#txtChallandate").val(ChallanDate);
        $("#txtDebitnoteno").val(Debitnoteno);
        $("#txtDebitnotedate").val(Debitnotedate);
    }

    if (reptype == 'FOC') {
        $("#TxtChallano").val(FOCChallanNo);
        $("#txtChallandate").val(FOCChallanDt);
        $("#txtDebitnoteno").val(FOCNoteNo);
        $("#txtDebitnotedate").val(FOCNoteDt);
    }

    if (reptype == 'CutWaste') {
        $("#TxtChallano").val(CutWasteChallanNo);
        $("#txtChallandate").val(CutWasteChallanDt);
        $("#txtDebitnoteno").val(CutWasteNoteNo);
        $("#txtDebitnotedate").val(CutWasteNoteDt);
    }


    //if (Debitnoteno == '') {
    //    $("#txtDebitnoteno").prop('disabled', false);
    //    $("#txtDebitnotedate").prop('disabled', false);
    //}
    //else {
    //    $("#txtDebitnoteno").prop('disabled', true);
    //    $("#txtDebitnotedate").prop('disabled', true);
    //}

    $("#DialogDebitDetail").dialog({
        title: "Approval",
        width: 275,
        height: 'auto',
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    $("#DialogDebitDetail").data('OpenFrom', reptype);
    return false;

}

function BindChallanNo(PO_No) {

    var ReportType = $("#DDLSelectItem").find('option:selected').val();
    $('#DDlChallano').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindChallanNo",
            contentType: "application/json; charset=utf-8",
            data: { PO_No: JSON.stringify(PO_No), ReportType: JSON.stringify(ReportType) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDlChallano').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDlChallano').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    $("#txtChallandate").prop("disabled", true);
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindOldDebitNote() {
    var UserName = $("#HUserName").val();
    var CompCode = $("#HCompcode").val();
    var CurrRow = $("#DialogDebitDetail").data('SelRow');
    var VendorId = $('#GrdApproveRecord').jqGrid('getCell', CurrRow, 'VendorId');
    var MatType = $("#HMattype").val();
    var ReportType = $("#DDLSelectItem").find('option:selected').val();

    $('#GrdSearchDebitNote').jqGrid('GridUnload')
    $("#GrdSearchDebitNote").jqGrid({
        url: URL + "/BindDebintNoteGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { UserName: UserName, CompCode: CompCode, VendorId: VendorId, MatType: MatType, ReportType: ReportType },
        colNames: ['Voucher#', 'VoucherDt.', 'Debit Note#', 'Debit NoteDt', 'Party', 'Amount'],
        colModel: [
            { name: 'voucher_no', index: 'voucher_no', align: 'Left', width: 100, search: false },
            { name: 'Voucher_dt', index: 'Voucher_dt', align: 'Left', width: 80, search: false },
            { name: 'invoice_no', index: 'invoice_no', align: 'Left', width: 100, search: true },
            { name: 'Invoice_dt', index: 'Invoice_dt', align: 'Left', width: 100, search: false },
            { name: 'v_name', index: 'v_name', align: 'Left', width: 100, search: false },
            { name: 'Amount', index: 'Amount', align: 'right', width: 80, search: false },

        ],
        height: 350,
        width: 550,
        rowNum: 2000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids) {

            var invoice_no = $('#GrdSearchDebitNote').jqGrid('getCell', ids, 'invoice_no');
            var Invoice_dt = $('#GrdSearchDebitNote').jqGrid('getCell', ids, 'Invoice_dt').replace(' ', '-').replace(' ', '-');

            $("#txtDebitnoteno").val(invoice_no);
            $("#txtDebitnotedate").val(Invoice_dt);
            //  $("#txtDebitnoteno").prop('disabled', true);
            //  $("#txtDebitnotedate").prop('disabled', true);

            $("#DialogSearchDebitNote").dialog('close');
        },
        gridComplete: function () {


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

    jQuery("#GrdSearchDebitNote").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
}

function ROwHighLighted(RowId) {
    $('#GrdApproveRecord .ui-state-highlight').css('background', 'none');
    $('#GrdApproveRecord .ui-widget-content').css('background', 'white');
    $('#GrdApproveRecord .jqgrow ui-row-ltr').css('background', 'none');
    $('#GrdApproveRecord .ui-state-highlight').css('background', 'none');
    $('#GrdApproveRecord tr:#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');
}

function SaveRecord() {
    var Grdmaindata = GetGridValue();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var CUserName = $("#HCUserName").val();
    var UserName = $("#HUserName").val();
    var CompName = $("#HCompName").val();


    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Grddata:" + JSON.stringify(Grdmaindata) + ",CompCode:" + JSON.stringify(CompCode) +
            ",MatType:" + JSON.stringify(MatType) + ",CUserName:" + JSON.stringify(CUserName) + ",UserName:" + JSON.stringify(UserName) +
            ",CompName:" + JSON.stringify(CompName) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            if (CountFileAppend > 0) {

                $.ajax({
                    url: "Uploader_Handler.ashx?ReportType=1",
                    type: "POST",
                    contentType: false,
                    processData: false,
                    data: test,
                    success: function (result) {
                        if (result == '0')
                            alert('Some error occur to file attachment please try again !');
                        else {
                            alert('Record Saved successfully ! ');
                            BindGrid();
                            return;
                        }
                    },
                    error: function (err) {
                        alert(err.statusText);
                    }
                });
            }
            else {
                alert('Record Saved successfully ! ');
                BindGrid();
                return;
            }

            test = new FormData();
            CountFileAppend = 0;

            //alert('Record Saved successfully ! ');
            //BindGrid();
            //return;
        }
    });
}
function GetGridValue() {

    var idDetails = jQuery("#GrdApproveRecord").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];

        if ($("#ChkSelect-" + RowNo).prop('checked')) {
            GridJdata[Arrindex] = {
                "grn_no": $('#LblGrnNo-' + RowNo).text()
                , "PO_NO": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'PO_NO')
                , "DebitQty": $('#txtDebitQty-' + RowNo).val()
                , "FOCQty": $('#txtFOCQty-' + RowNo).val()
                , "CutWasteQty": $('#txtCutWasteQty-' + RowNo).val()
                , "ExtraReason": ($('#DDLExtraReason-' + RowNo).find('option:selected').text() == '-Select-' ? '' : $('#DDLExtraReason-' + RowNo).find('option:selected').text())
                , "Remarks": $('#txtRemarks-' + RowNo).val().toUpperCase()
                , "grnid": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'grnid')
                , "po_id": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'po_id')
                , "VendorId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'VendorId')
                , "QtyReturn": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'QtyReturn')
                , "DebitChallanNo": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'DebitChallanNo')
                , "DebitChallanDt": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'DebitChallanDt')
                , "DebitNoteNo": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'DebitNoteNo')
                , "DebitNoteDt": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'DebitNoteDt')
                , "FOCChallanNo": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'FOCChallanNo')
                , "FOCChallanDt": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'FOCChallanDt')
                , "FOCNoteNo": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'FOCNoteNo')
                , "FOCNoteDt": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'FOCNoteDt')
                , "CUTChallanNo": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'CutWasteChallanNo')
                , "CUTChallanDt": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'CutWasteChallanDt')
                , "CUTNoteNo": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'CutWasteNoteNo')
                , "CUTNoteDt": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'CutWasteNoteDt')

            }
            Arrindex += 1;
        }
    }


    return GridJdata;
}
function ValidateSave() {
    var idDetails = jQuery("#GrdApproveRecord").getDataIDs();
    var Check = true;

    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];

        if ($("#ChkSelect-" + RowNo).prop('checked')) {
            Check = true;
            return true;
        }
        else {
            Check = false;
        }
    }
    if (idDetails.length == 0) {
        Check = false;
        alert('No record to approve !');
        return Check;
    }
    if (Check == false) {
        alert('Please select at least one record to approve !');
        return Check;
    }

}
function validateQty() {
    var ids = $("#DialogDebitDetail").data('SelRow');
    var CurrentGrnQty = $('#GrdApproveRecord').jqGrid('getCell', ids, 'CurrentGrnQty');
    var DebitQty = $("#txtDebitQty-" + ids).val();
    var FOCQty = $("#txtFOCQty-" + ids).val();
    var CutWatse = $("#txtCutWasteQty-" + ids).val();
    var TotalQty = parseFloat(DebitQty) + parseFloat(FOCQty) + parseFloat(CutWatse);

    if (TotalQty > parseFloat(CurrentGrnQty)) {
        alert('Total of (Debit Qty,FOC Qty,Wastage Qty)  can`t be greater than Grn Qty');
        $("#txtFOCQty-" + ids).val(0);
        $("#txtDebitQty-" + ids).val(0);
        $("#txtCutWasteQty-" + ids).val(0);
        return false;
    }
}

function BindIssueGrid() {
    var UserName = $("#HUserName").val();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var ReportType = $("#DDLSelectItem").find('option:selected').val();
    var FabricHead = "Fabric";
    var PrintHead = "Print";
    var ColourHead = "Colour";
    var QualityHead = "Quality";
    if (MatType == "A") {
        FabricHead = "Accessory";
        PrintHead = "Type";
        ColourHead = "Colour";
        QualityHead = "Size";
    }

    var KeyNo = $("#HKeyNo").val();
    if (KeyNo != "") {
        $("#2Div1024").hide();
        $("#Mastermainmenu").hide();
    }

    $('#GrdApproveRecord').jqGrid('GridUnload');
    $("#GrdApproveRecord").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { UserName: UserName, CompCode: CompCode, MatType: MatType, ReportType: ReportType, KeyNo: KeyNo },
        colNames: ['', 'Challan#<br/>Challan Dt', 'Buyer', 'Style', FabricHead, PrintHead, ColourHead, QualityHead, 'Process', 'Rate',
            'Required Qty', 'Total Qty', 'Extra Qty', 'Remark', '', '', '', '', '', ''],
        colModel: [

            { name: 'Select', index: 'Select', align: 'Left', width: 20, formatter: ChkSelect },
            { name: 'Challanno', index: 'Challanno', align: 'Left', width: 80, formatter: LblChallanNoDate },
            { name: 'Buyer', index: 'Buyer', align: 'Left', width: 80 },
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 80 },
            { name: 'FABRIC', index: 'FABRIC', align: 'Left', width: 80 },
            { name: 'Print', index: 'Print', align: 'Left', width: 80 },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 80 },
            { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 80 },
            { name: 'Process', index: 'Process', align: 'Left', width: 80 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 80 },
            { name: 'ExtraBalQty', index: 'ExtraBalQty', align: 'right', width: 80 },
            { name: 'Qty_issue', index: 'Qty_issue', align: 'right', width: 80 },
            { name: 'ExtraQty', index: 'ExtraQty', align: 'right', width: 80 },
            { name: 'Remark', index: 'Remark', align: 'center', width: 70, formatter: TxtRemark },
            { name: 'BuyerId', index: 'BuyerId', align: 'Left', width: 1, hidden: true },
            { name: 'StyleId', index: 'StyleId', align: 'Left', width: 1, hidden: true },
            { name: 'FabId', index: 'FabId', align: 'Left', width: 1, hidden: true },
            { name: 'PrintId', index: 'PrintId', align: 'Left', width: 1, hidden: true },
            { name: 'ColourId', index: 'ColourId', align: 'Left', width: 1, hidden: true },
            { name: 'QualityId', index: 'QualityId', align: 'Left', width: 1, hidden: true },

        ],

        height: 300,
        width: 1100,
        rowNum: 20000,
        rowList: [1000, 2000, 4000, 6000, 10000, 50000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids) {

        },
        gridComplete: function () {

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
function LblChallanNoDate(cellvalue, options, rowObject) {
    return ' <label id="LblChallanNo-' + options.rowId + '">' + rowObject.Challanno + '</label><br/>  <label id="LblChallanDate-' + options.rowId + '">' + rowObject.ChallanDt + '</label>';
}
function ApproveIssueRecord() {
    var Grdmaindata = GetIssueGValue();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var CUserName = $("#HCUserName").val();
    var UserName = $("#HUserName").val();
    var CompName = $("#HCompName").val();


    $.ajax({
        type: 'POST',
        url: URL + "/ApproveIssueRecord",
        data: "{Grddata:" + JSON.stringify(Grdmaindata) + ",CompCode:" + JSON.stringify(CompCode) +
            ",MatType:" + JSON.stringify(MatType) + ",CUserName:" + JSON.stringify(CUserName) + ",UserName:" + JSON.stringify(UserName) +
            ",CompName:" + JSON.stringify(CompName) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            alert('Record Saved successfully ! ');
            BindIssueGrid();
            return;
        }
    });
}
function GetIssueGValue() {

    var idDetails = jQuery("#GrdApproveRecord").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];

        if ($("#ChkSelect-" + RowNo).prop('checked')) {

            GridJdata[Arrindex] = {
                "BuyerId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'BuyerId')
                , "StyleId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'StyleId')
                , "FabId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'FabId')
                , "PrintId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'PrintId')
                , "ColourId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'ColourId')
                , "QualityId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'QualityId')
                , "Remarks": $('#txtRemarks-' + RowNo).val()
                , "ChallanNo": $('#LblChallanNo-' + RowNo).text()
                , "Qty_issue": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'Qty_issue')
                , "ExtraQty": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'ExtraQty')
                , "Rate": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'Rate')

            }
            Arrindex += 1;
        }
    }


    return GridJdata;
}
function BindPOGrid() {
    var UserName = $("#HUserName").val();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var ReportType = $("#DDLSelectItem").find('option:selected').val();


    var KeyNo = $("#HKeyNo").val();
    if (KeyNo != "") {
        $("#2Div1024").hide();
        $("#Mastermainmenu").hide();
    }

    //uisition
    $('#GrdApproveRecord').jqGrid('GridUnload')
    $("#GrdApproveRecord").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { UserName: UserName, CompCode: CompCode, MatType: MatType, ReportType: ReportType, KeyNo: KeyNo },
        colNames: ['', 'Buyer', 'Style', 'Key #', 'BO Qty', 'PO#<br/>PO Dt', 'Item', 'Req#<br/>Req Dt', 'Required <br/>Qty'
            , 'Current <br/> Req. Qty', 'MOQ', 'Current<br/>PO Qty', 'PO Already <br/> Made', 'Total<br/> PO Qty', 'PO Rate', 'Current <br/>PO Amount'
            , 'Per Pcs<br/>Cost', 'Budgeted<br/> Cost', 'Remark', 'Attach'
            , '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'Select', index: 'Select', align: 'Left', width: 20, formatter: ChkSelect },
            { name: 'BUYER', index: 'BUYER', align: 'left', width: 80, cellattr: attrRow },
            { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 120, formatter: LinkStyle },
            { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 50, formatter: LinkKeyNo, cellattr: attrRow },
            { name: 'BOQty', index: 'BOQty', align: 'right', width: 60, cellattr: attrRow },
            { name: 'PO_NO', index: 'PO_NO', align: 'Left', width: 85, formatter: LblPONoDate },
            { name: 'ItemName', index: 'ItemName', align: 'left', width: 120 },
            { name: 'Req_no', index: 'Req_no', align: 'Left', width: 80, formatter: LblReqNoDate, hidden: true },
            { name: 'RequiredQty', index: 'RequiredQty', align: 'right', width: 60 },
            { name: 'ReqOrderQty', index: 'ReqOrderQty', align: 'right', width: 55, formatter: LblReqOrderQty },
            { name: 'MOQ', index: 'MOQ', align: 'right', width: 45 },
            { name: 'POOrderQty', index: 'POOrderQty', align: 'right', width: 50, formatter: LblPOOrderQty },
            { name: 'AlreadyMadeQty', index: 'AlreadyMadeQty', align: 'right', width: 60 },
            { name: 'TotalPOQty', index: 'TotalPOQty', align: 'right', width: 45 },
            { name: 'Rate', index: 'Rate', align: 'right', width: 50 },
            { name: 'Amount', index: 'Amount', align: 'right', width: 65 },
            { name: 'Cost', index: 'Cost', align: 'right', width: 50 },
            { name: 'BudgetingCost', index: 'BudgetingCost', align: 'right', width: 80 },
            { name: 'Remark', index: 'Remark', align: 'center', width: 70, formatter: TxtRemark },
            { name: 'UploadFile', index: 'UploadFile', align: 'Left', width: 60, formatter: LblUploadFile },
            { name: 'StyleID', index: 'StyleID', align: 'right', width: 1, hidden: true },
            { name: 'ItemID', index: 'ItemID', align: 'right', width: 1, hidden: true },
            { name: 'TypeID', index: 'TypeID', align: 'right', width: 1, hidden: true },
            { name: 'SizeID', index: 'SizeID', align: 'right', width: 1, hidden: true },
            { name: 'ColorID', index: 'ColorID', align: 'right', width: 1, hidden: true },
            { name: 'BuyerID', index: 'BuyerID', align: 'right', width: 1, hidden: true },
            { name: 'attr', index: 'attr', align: 'right', width: 1, hidden: true },
        ],
        height: 300,
        width: 1180,
        rowNum: 2000,
        rowList: [2000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids) {

        },
        gridComplete: function () {
            BindExtraReason();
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


    //var arrtSetting = function (rowId, val, rawObject, cm) {
    //    var attr = rawObject.attr[cm.name], result;
    //    if (rawObject.GroupSrn == "1") {
    //        result = ' rowspan=' + '"' + rawObject.GroupCnt + '"';
    //    } else if (attr.display) {
    //        result = ' style="display:none"';
    //    }
    //    return result;
    //};

}

function attrRow(rowId, val, rawObject, cm) {
    var result;
    if (rawObject.GroupSrn == "1") {
        result = ' rowspan=' + '"' + rawObject.GroupCnt + '"; style="vertical-align: top; padding-top: 25px;" ';
    } else {
        result = ' style="display:none"';
    }
    return result;
};

function LinkBudStyle(cellvalue, options, rowObject) {
    return '<a id="astyle' + options.rowId + '" class="tooltip"  onclick="OpenBudStyleDet(this,' + options.rowId + ');" title="Click to open display Style detail ( ' + cellvalue + ' ) ! " ><u>Budgeting </u></a>';
}
function OpenBudStyleDet(Ctrl, Rowno) {

    var KeyNo = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'Key_Number');

    var page = "";
    var MatType = $("#HMattype").val();
    if (MatType == "A")
        page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=A";
    else
        page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=F";
    page = "/ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + KeyNo + "&Key1=F";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="780px" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 570,
            width: 800,
            title: ""
        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function LinkStyle(cellvalue, options, rowObject) {
    return '<a id="astyle' + options.rowId + '" class="tooltip"  onclick="OpenStyleDet(this,' + options.rowId + ',0,1000);" title="Click to open display Style detail ( ' + cellvalue + ' ) ! " ><u>' + cellvalue + ' </u></a>';
}

function LinkKeyNo(cellvalue, options, rowObject) {
    var str = '<label id="LbKey-' + options.rowId + '" >' + rowObject.Key_Number + '</label>';
    if (rowObject.Import == "1")
        str += '<br/><label >Imported </label>';
    return str;
    //return '<a id="astyle' + options.rowId + '" class="tooltip"  onclick="OpenStyleDet(this,' + options.rowId + ');" title="Click to open display Style detail ( ' + cellvalue + ' ) ! " ><u>' + cellvalue + ' </u></a>';
}

function LblPOOrderQty(cellvalue, options, rowObject) {
    //return ' <label id="LblReqOrderQty-' + options.rowId + '">' + rowObject.ReqOrderQty + '</label> ';
    return '<a id="LnkReqOrderQty' + options.rowId + '" class="tooltip"  onclick="OpenStyleDet(this,' + options.rowId + ',2,1200);" title="Click to open display Style PO detail ! " ><u>' + rowObject.POOrderQty + '</u></a>';

}

function LblReqOrderQty(cellvalue, options, rowObject) {
    //return ' <label id="LblReqOrderQty-' + options.rowId + '">' + rowObject.ReqOrderQty + '</label> ';
    return '<a id="LnkReqOrderQty' + options.rowId + '" class="tooltip"  onclick="OpenStyleDet(this,' + options.rowId + ',1,1200);" title="Click to open display Style Requisition detail ! " ><u>' + rowObject.ReqOrderQty + '</u></a>';

}
function OpenStyleDet(Ctrl, Rowno, ReportType, width) {

    var KeyNo = $("#LbKey-" + Rowno).text();// $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'Key_Number');

    var StyleID = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'StyleID');
    var ItemID = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'ItemID');
    var TypeID = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'TypeID');
    var SizeID = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'SizeID');
    var ColorID = $('#GrdApproveRecord').jqGrid('getCell', Rowno, 'ColorID');

    var page = "";
    var MatType = $("#HMattype").val();

    if (ReportType == 0) {
        if (MatType == "A")
            page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=A";
        else
            page = "/TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=F";
    }
    if (ReportType == 1) {
        if (MatType == "A")
            page = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNo + "&MatId=" + ItemID + "&Colorid=" + ColorID
                + "&Print=0&Size=" + SizeID + "&AccType=" + TypeID + "&StyleID=" + StyleID + "&Type=A&Quality=&Process=Process&Import=0&Units=KGS&Reorder=0";
        else
            page = "";///TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=F";
    }
    if (ReportType == 2) {
        if (MatType == "A") {
            //page = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNo + "&MatId=" + ItemID + "&Colorid=" + ColorID
            //    + "&Print=0&Size=" + SizeID + "&AccType=" + TypeID + "&StyleID=" + StyleID + "&Type=A&Quality=&Process=Process&Import=0&Units=KGS&Reorder=0";
            page = "/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNo + "&MatId=" + ItemID + "&Colorid=" + ColorID + "&Print=0&Quality=&Type=A&Size=" + SizeID + "&AccType=" + TypeID + "&StyleID=" + StyleID + "&Process=Process&Import=0&Units=";
        }
        else
            page = "";///TandAapproval/FabricPop.aspx?Key=" + KeyNo + "&Key1=F";
    }


    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="' + width + 'px" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 570,
            width: width,
            title: ""
        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}



function LblPONoDate(cellvalue, options, rowObject) {
    return ' <label id="LblPONo-' + options.rowId + '">' + rowObject.PO_no + '</label><br/>  <label id="LblPODate-' + options.rowId + '">' + rowObject.Po_date + '</label>';
}


function LblReqNoDate(cellvalue, options, rowObject) {

    return ' <label id="LblReqNo-' + options.rowId + '">' + rowObject.Req_no + '</label><br/>  <label id="LblReqDate-' + options.rowId + '">' + rowObject.Req_date + '</label>';
}

function ApproveAccLibRecord() {
    var Grdmaindata = GetLibGValue();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var CUserName = $("#HCUserName").val();
    var UserName = $("#HUserName").val();
    var CompName = $("#HCompName").val();


    $.ajax({
        type: 'POST',
        url: URL + "/ApproveLibRecord",
        data: "{Grddata:" + JSON.stringify(Grdmaindata) + ",CompCode:" + JSON.stringify(CompCode) +
            ",MatType:" + JSON.stringify(MatType) + ",CUserName:" + JSON.stringify(CUserName) + ",UserName:" + JSON.stringify(UserName) +
            ",CompName:" + JSON.stringify(CompName) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            alert('Record Saved successfully ! ');
            AcceLiability();

        }
    });
}

function GetLibGValue() {

    var idDetails = jQuery("#GrdApproveRecord").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];

        if ($("#ChkSelect-" + RowNo).prop('checked')) {

            GridJdata[Arrindex] = {
                "Req_id": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'Req_id'),
                "Lib_Reason": $('#txtLib_Reason-' + idDetails[j]).val()
            }
            Arrindex += 1;
        }
    }


    return GridJdata;
}

function ApprovePORecord() {
    var Grdmaindata = GetPOGValue();
    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMattype").val();
    var CUserName = $("#HCUserName").val();
    var UserName = $("#HUserName").val();
    var CompName = $("#HCompName").val();


    $.ajax({
        type: 'POST',
        url: URL + "/ApprovePORecord",
        data: "{Grddata:" + JSON.stringify(Grdmaindata) + ",CompCode:" + JSON.stringify(CompCode) +
            ",MatType:" + JSON.stringify(MatType) + ",CUserName:" + JSON.stringify(CUserName) + ",UserName:" + JSON.stringify(UserName) +
            ",CompName:" + JSON.stringify(CompName) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            if (CountFileAppend > 0) {

                //   if (MatType == 'A') {

                $.ajax({
                    url: "Uploader_Handler.ashx?ReportType=0&MatType=" + MatType + " ",
                    type: "POST",
                    contentType: false,
                    processData: false,
                    data: test,
                    success: function (result) {
                        if (result == '0')
                            alert('Some error occur to file attachment please try again !');
                        else {
                            alert('Record Saved successfully ! ');
                            BindPOGrid();
                            return;
                        }
                    },
                    error: function (err) {
                        alert(err.statusText);
                    }
                });
                //}
            }
            else {
                alert('Record Saved successfully ! ');
                BindPOGrid();
                return;
            }

            test = new FormData();
            CountFileAppend = 0;

        }
    });
}
function GetPOGValue() {

    var idDetails = jQuery("#GrdApproveRecord").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];

        if ($("#ChkSelect-" + RowNo).prop('checked')) {

            GridJdata[Arrindex] = {
                "BuyerId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'BuyerID')
                , "StyleId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'StyleID')
                , "FabId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'ItemID')
                , "PrintId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'TypeID')
                , "QualityId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'SizeID')
                , "ColourId": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'ColorID')
                , "Remarks": $('#txtRemarks-' + RowNo).val()
                , "PO_NO": $('#LblPONo-' + RowNo).text()
                , "POOrderQty": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'POOrderQty')
                , "ReqOrderQty": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'ReqOrderQty')
                , "Rate": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'Rate')
                , "Key_Number": $('#LbKey-' + RowNo).text()
                // , "Key_Number": $('#GrdApproveRecord').jqGrid('getCell', idDetails[j], 'Key_Number')

            }
            Arrindex += 1;
        }
    }


    return GridJdata;
}
function LblUploadFile(cellvalue, options, rowObject) {
    var ReportType = $("#DDLSelectItem").find('option:selected').val();
    if (ReportType != 3 && ReportType != 4)
        return '<label class="myLabel"><input type="file" id="Img' + options.rowId + '" class="ImgeC" onchange="FileUploadChange(' + options.rowId + ')"/><span id="Spn' + options.rowId + '">Upload</span></label>';
    else
        return '<label class="myLabel"><input type="file" id="Img' + options.rowId + '" class="ImgeC" onchange="GRN_FileUploadChange(' + options.rowId + ')"/><span id="Spn' + options.rowId + '">Upload</span></label>';

}
function FileUploadChange(id) {

    var fileUpload = $("#Img" + id).get(0);
    var files = fileUpload.files;

    var extension = files[0].name.replace(/^.*\./, '');
    if (extension === 'pdf' || extension === 'jpg' || extension === 'jpeg' || extension === 'png' || extension === 'doc' || extension === 'docx') {

    }
    else {
        alert('File is not compatible ! select (pdf/jpg/jpeg/png/doc) type of file.');
        return;
    }

    $("#Spn" + id).text('Attached');
    $("#Spn" + id).attr('title', 'File has been Attached !');
    $("#Spn" + id).css("color", "green");


    var PO_NO = $('#LblPONo-' + id).text();
    var KeyNo = $('#GrdApproveRecord').jqGrid('getCell', id, 'Key_Number');
    var StyleID = $('#GrdApproveRecord').jqGrid('getCell', id, 'StyleID');
    var BuyerID = $('#GrdApproveRecord').jqGrid('getCell', id, 'BuyerID');
    var ItemID = $('#GrdApproveRecord').jqGrid('getCell', id, 'ItemID');
    var TypeID = $('#GrdApproveRecord').jqGrid('getCell', id, 'TypeID');
    var SizeID = $('#GrdApproveRecord').jqGrid('getCell', id, 'SizeID');
    var ColorID = $('#GrdApproveRecord').jqGrid('getCell', id, 'ColorID');

    var item = PO_NO + '$' + KeyNo + '$' + BuyerID + '$' + StyleID + '$' + ItemID + '$' + TypeID + '$' + SizeID + '$' + ColorID;

    test.append(files[0].name, files[0], item);
    CountFileAppend += 1;


}
function GRN_FileUploadChange(id) {

    var fileUpload = $("#Img" + id).get(0);
    var files = fileUpload.files;

    var extension = files[0].name.replace(/^.*\./, '');
    if (extension === 'pdf' || extension === 'jpg' || extension === 'jpeg' || extension === 'png' || extension === 'doc' || extension === 'docx') {

    }
    else {
        alert('File is not compatible ! select (pdf/jpg/jpeg/png/doc) type of file.');
        return;
    }

    $("#Spn" + id).text('Attached');
    $("#Spn" + id).attr('title', 'File has been Attached !');
    $("#Spn" + id).css("color", "green");


    var GrnNo = $('#LblGrnNo-' + id).text();
    var PO_NO = $('#GrdApproveRecord').jqGrid('getCell', id, 'PO_NO');
    var StyleNo = $('#LblStyleNo-' + id).text();
    var buyer = $('#LblBuyer-' + id).text();
    buyer = "";
    var Item = $('#GrdApproveRecord').jqGrid('getCell', id, 'Item');
    Item = ""

    var item = GrnNo + '$' + PO_NO + '$' + StyleNo + '$' + buyer + '$' + Item;

    test.append(files[0].name, files[0], item);
    CountFileAppend += 1;


}
function GRNcheckBox(e, ctrl, CurrRowNo) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdApproveRecord").getDataIDs();

    var MainGRNNo = $('#LblGrnNo-' + CurrRowNo).text();
    var MainRemarks = $('#txtRemarks-' + CurrRowNo).val();

    if (ctrl.checked == true) {

        for (var j = 0; j < idDetails.length; j++) {
            var RowNo = idDetails[j];
            var childGRNNo = $('#LblGrnNo-' + RowNo).text();
            if (MainGRNNo == childGRNNo) {
                $("#ChkSelect-" + RowNo).prop('checked', true);
                $("#txtRemarks-" + RowNo).val(MainRemarks);
            }

            if (CurrRowNo == RowNo)
                continue;
        }
    }

    //else {


    //    for (var j = 0; j < idDetails.length; j++) {
    //        var RowNo = idDetails[j];
    //        var childGRNNo = $('#LblGrnNo-' + RowNo).text();
    //        if (MainGRNNo == childGRNNo) {
    //            $("#ChkSelect-" + RowNo).prop('checked', false);
    //        }

    //        if (CurrRowNo == RowNo)
    //            continue;
    //    }
    //}
}