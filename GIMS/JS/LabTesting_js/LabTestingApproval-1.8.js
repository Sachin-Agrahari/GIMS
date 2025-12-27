var URL = "LabTestingApproval.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var test = new FormData();
$(document).ready(function () {
    $('#txtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-1");

    $('#txtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    BindRequestDetail('');

    //$("#btnExit").click(function () {
    //    parent.window.close();
    //});

    $('#btnApproved').click(function () {
        var CommonData = GetDataFromBigToSmall();
        if (CommonData == "") {
            return;
        }

        if (CommonData.length == 0) {
            alert('No record to approved !');
            return;
        }
        $("#DvConfirm").dialog({
            title: "Warning !",
            width: 200,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Yes": function () {
                    $('#btnApproved').hide();
                    ApproveLeave();
                    $('#btnExecute').css('background-color', '#58ACF2');

                    $(this).dialog("close");
                },
                "No": function () {
                    $(this).dialog("close");
                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    });
    $('#btnExecute').click(function () {
        $('#btnExecute').css('background-color', '#58ACF2');
        test = new FormData();
        BindRequestDetail('');
    });
    $('#DDLStatus').change(function () {
        $('#btnExecute').css('background-color', 'red');
        if ($(this).find('option:selected').val() == "Complete" || $(this).find('option:selected').val() == 2) {
            $('#btnApproved').hide();
            $('#txtToDate').show();
            $('#txtFromDate').show();
            $('#LblFromDate').show();
            $('#LblToDate').show();
            $('#LblFromDot').show();
            $('#LblToDot').show();
        }
        else {
            $('#btnApproved').show();
            $('#txtToDate').hide();
            $('#txtFromDate').hide();
            $('#LblFromDate').hide();
            $('#LblToDate').hide();
            $('#LblFromDot').hide();
            $('#LblToDot').hide();
        }
        BindRequestDetail('');
    });
    $('#txtFromDate').change(function () {
        $('#btnExecute').css('background-color', 'red');
    });
    $('#txtToDate').change(function () {
        $('#btnExecute').css('background-color', 'red');
    });
    $('#BtnSearch').click(function () {
        OpenEmpSearchPopup();
    });

});
function GetEMPCode(rowid) {
    var EMPCode = $('#TblDetailSearch').jqGrid('getCell', rowid, 'CODE');
    $('#txtEmpCode').val(EMPCode);
    BindRequestDetail(EMPCode);
}
function LoadEventCalling(User, CompletePer, ALLPer, InternalPer, ExternalPer) {
    $('#HInternalPer').val(InternalPer);
    $('#HExternalPer').val(ExternalPer);

    $('#DDLStatus').val(0).find('option:selected');
    $('#HUser').val(User);
    $('#btnExecute').css('background-color', 'red');
    var strOption = '';
    if (InternalPer == 1) {
        if (CompletePer == 1) {
            strOption += '<option value="Complete">Complete</option>';
        }
        else if (ALLPer == 1) {
            var strOption = '<option value="AcceptencePending" selected="selected">Acceptence Pending</option>';
            strOption += '<option value="FabricPending">Fabric Pending</option>';
            strOption += '<option value="ReportPending">Report Pending</option>';
            strOption += '<option value="Complete">Complete</option>';
            strOption += '<option value="Hold">Hold</option>';
        }
    }
    else {
        strOption = '<option value="ReportPending"  selected="selected">Report Pending</option>';
        strOption += '<option value="Complete">Complete</option>';
    }

    $('#DDLStatus').html('');
    $('#DDLStatus').append(strOption);

    if ($('#DDLStatus').find('option:selected').val() == "Complete" || $('#DDLStatus').find('option:selected').val() == 2) {
        $('#btnApproved').hide();
        $('#txtToDate').show();
        $('#txtFromDate').show();
        $('#LblFromDate').show();
        $('#LblToDate').show();
        $('#LblFromDot').show();
        $('#LblToDot').show();
    }
    else {
        $('#btnApproved').show();
        $('#txtToDate').hide();
        $('#txtFromDate').hide();
        $('#LblFromDate').hide();
        $('#LblToDate').hide();
        $('#LblFromDot').hide();
        $('#LblToDot').hide();
    }

    test = new FormData();
}
function BindRequestDetail(EmpCode) {


    var Status = $('#DDLStatus').find('option:selected').val();
    var FromDate = $('#txtFromDate').val();
    var ToDate = $('#txtToDate').val();
    var CompID = $('#HCompId').val();
    var User = $('#HUser').val();
    var HideField = true;
    var CompleteDate = "Report Status";

    if (Status != "Complete") {
        HideField = false;
    }
    else {
        CompleteDate = "Complete Date";
    }

    var InternalPer = $('#HInternalPer').val();
    var ExternalPer = $('#HExternalPer').val();

    $('#GrdApprovalData').jqGrid('GridUnload');
    $("#GrdApprovalData").jqGrid({
        url: URL + "/BindData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Status: Status, FromDate: FromDate, ToDate: ToDate, CompID: CompID, User: User, EmpCode: "", InternalPer: InternalPer, ExternalPer: ExternalPer },
        colNames: ['<input type="checkbox" id="ChkAllItems" onclick="checkBoxAll(event,this)"/>'
                    , 'Premises', 'Request No', 'Request Dt', 'Buyer', 'Brand', 'Style', 'Vendor', 'TypeofTesting', 'SampleType', 'SubmittedBy'
                    , 'Accept', 'Fabric Status', 'Expected Date', CompleteDate, '', 'Attach', 'Remark', '', '', '', '', ''
        ],
        colModel: [
                { name: 'ChkChallan', index: 'ChkChallan', width: 20, align: 'center', resizable: false, search: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, sortable: false, formatter: ChkSelecItem, hidden: HideField },
                { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 40 },
                { name: 'RequestNo', index: 'RequestNo', align: 'left', width: 95 },
                { name: 'RequestDt', index: 'RequestDt', align: 'left', width: 60 },
                { name: 'Buyer', index: 'Buyer', align: 'left', width: 80 },
                { name: 'Brand', index: 'Brand', align: 'left', width: 65, search: false, hidden: true },
                { name: 'Style', index: 'Style', align: 'left', width: 90 },
                { name: 'Vendor', index: 'Vendor', align: 'left', width: 40, search: false },
                { name: 'TypeofTesting', index: 'TypeofTesting', align: 'left', width: 60, search: false },
                { name: 'SampleType', index: 'SampleType', align: 'left', width: 70, search: false },
                { name: 'SubmittedBy', index: 'SubmittedBy', align: 'left', width: 80, search: false },

                { name: 'AcceptRequest', index: 'AcceptRequest', width: 35, search: false, align: 'center', sortable: false, formatter: ChkAcceptRequest },
                { name: 'SampleStatus', index: 'SampleStatus', width: 70, search: false, align: 'center', sortable: false, formatter: SampleStatus },
                { name: 'ExpectedDate', index: 'ExpectedDate', width: 70, search: false, align: 'center', sortable: false, formatter: TxtExpectedDate },
                { name: 'Approval_Status', index: 'Approval_Status', width: 70, search: false, align: 'center', sortable: false, formatter: Approval_Status },
                { name: 'CloseDate', index: 'CloseDate', width: 70, search: false, align: 'center', sortable: false, hidden: true },
                { name: 'CompleteAttach', index: 'CompleteAttach', width: 60, search: false, align: 'center', sortable: false, formatter: AttachComplete, hidden: true },

                { name: 'Approval_Remark', index: 'Approval_Remark', width: 60, search: false, align: 'center', sortable: false, formatter: Approval_Remark },
                { name: 'AttchName', index: 'AttchName', width: 50, align: 'center', search: false, sortable: false, formatter: AttchName },
                { name: 'CompCode', index: 'CompCode', align: 'left', width: 90, hidden: true },
                { name: 'FileName1', index: 'FileName1', align: 'left', width: 90, hidden: true },
                { name: 'Report_Type', index: 'Report_Type', align: 'left', width: 90, hidden: true },
                { name: 'company', index: 'company', align: 'left', width: 90, hidden: true },

        ],
        height: 350,
        width: 1100,
        rowNum: 2000,
        rowList: [50, 100, 200, 200, 500, 600, 800, 1000, 5000, 10000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: false,
        shrinkToFit: false,
        ignoreCase: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {

            $('.CExpdate').datepicker({
                dateFormat: 'dd-M-yy',
            });



            //var Status = $('#DDLStatus').find('option:selected').text();
            //if (Status == "Approved") {
            //    $("#GrdApprovalData").jqGrid('hideCol', ["DeleteRec", "Approval_Status"]);
            //    $("#GrdApprovalData").jqGrid('showCol', ["SaviorStatus"]);
            //}
            //else {
            //    $("#GrdApprovalData").jqGrid('showCol', ["DeleteRec", "Approval_Status"]);
            //    $("#GrdApprovalData").jqGrid('hideCol', ["SaviorStatus"]);
            //}

        },
        ondblClickRow: function (rowid) {
        }
    });
    $("#GrdApprovalData").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}
function checkBoxAll(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdApprovalData").getDataIDs();
    var AllItem = $('.CItems').length;
    $(".CItems").prop('checked', $('#ChkAllItems').prop('checked'));
}
function CheckediTem(Ctrl) {
    var CheckedLen = $(".CItems:checked").length;
    var AllLen = $(".CItems").length;
    if (CheckedLen == AllLen)
        $("#ChkAllItems").prop('checked', true);
    else
        $("#ChkAllItems").prop('checked', false);
}
function ChkSelecItem(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ChkItems' + options.rowId + '" class="CItems" onchange=CheckediTem(this);>';
}
function ChkAcceptRequest(cellvalue, options, rowObject) {
    if (rowObject.AcceptRequest == "Y")
        return '<input type="checkbox" id="ChkAcceptRequest' + options.rowId + '" checked="checked" class="CItems" disabled="disabled" onchange=CheckedAcceptRequest(this,' + options.rowId + ');>';
    else {
        return '<input type="checkbox" id="ChkAcceptRequest' + options.rowId + '" class="CItems" onchange=CheckedAcceptRequest(this,' + options.rowId + ');>';
    }
}
function SampleStatus(cellvalue, options, rowObject) {
    var strDisabled = disabled = "disabled";

    if (rowObject.AcceptRequest == "Y" && rowObject.SampleStatus != 'Received') {
        strDisabled = "";
    }

    var strData = '';
    var Status = $('#DDLStatus').find('option:selected').val();

    if (Status != "Complete") {
        strData = '<select id="DDLSampleStatus' + options.rowId + '" class="GrdDropDown" title="" ' + strDisabled + ' onchange="SampleStatusChange(' + options.rowId + ')">';
        if (rowObject.SampleStatus == 'Received') {
            strData += '<option value="Pending">Pending </option>';
            strData += '<option value="Received" selected="selected">Received</option>';
        }
        else {
            strData += '<option value="Pending" selected="selected">Pending </option>';
            strData += '<option value="Received">Received</option>';
        }
        strData += '</select>';
    }
    else {
        strData = rowObject.Status;
    }
    return strData;
}
function Approval_Status(cellvalue, options, rowObject) {
    var strDisabled = disabled = "disabled";
    if (rowObject.SampleStatus == "Received") {
        strDisabled = "";
    }

    var strData = '';
    var Status = $('#DDLStatus').find('option:selected').val();

    if (Status != "Complete") {
        strData = '<select id="DDLApproval_Status' + options.rowId + '" class="GrdDropDown" title="" ' + strDisabled + ' onchange="ApprovalStatusChange(' + options.rowId + ')" >';
        strData += '<option value="Pending">Pending</option>';
        if (rowObject.Status == 'Complete')
            strData += '<option value="Complete" selected="selected">Complete</option>';
        else
            strData += '<option value="Complete">Complete</option>';

        strData += '<option value="Hold">Hold</option>';
        strData += '</select>';
    }
    else {
        strData = rowObject.CloseDate;
    }
    return strData;
}
function AttachComplete(cellvalue, options, rowObject) {
    var strData = '';

    if ($('#DDLStatus').find('option:selected').val() != 'Complete') {
        strData = '<input type="file" id="AttachFile1-' + options.rowId + '" style="width:99%;">';
    }
    else {
        if (rowObject.FileName1 != "") {
            strData = '<a href="javascript:void(0)" id="File1View-' + options.rowId + '" onclick="OpenFile1(' + options.rowId + ')"><u>Report</u></a>';
        }
        else {
            strData = '';
        }

        jQuery("#GrdApprovalData").jqGrid('showCol', ["CompleteAttach"]);
    }

    return strData;
}
function TxtExpectedDate(cellvalue, options, rowObject) {
    var strDisabled = disabled = "disabled";
    if (rowObject.SampleStatus == "Received") {
        strDisabled = "";
    }

    var Status = $('#DDLStatus').find('option:selected').val();
    var ExpectedDate = "";
    if (rowObject.ExpectedDate == null) {
        ExpectedDate = '';
    }
    else {
        ExpectedDate = rowObject.ExpectedDate
    }

    if (Status != "Complete") {
        return '<input type="text" id="txtExpectedDate' + options.rowId + '"  class="Grdtextbox CExpdate" value="' + ExpectedDate + '" ' + strDisabled + ' onchange="ExpectDateChange(' + options.rowId + ')" >';
    }
    else {
        return rowObject.ExpectedDate;
    }
}
function Approval_Remark(cellvalue, options, rowObject) {
    var strDisabled = disabled = "disabled";
    if (rowObject.SampleStatus == "Received") {
        strDisabled = "";
    }

    var Status = $('#DDLStatus').find('option:selected').val();
    if (Status != "Complete") {
        return '<input type="text" id="txtApprovalRemark' + options.rowId + '"  class="Grdtextbox" value="' + rowObject.CloseRemark + '" ' + strDisabled + ' onkeyup="Approval_RemarkChange(' + options.rowId + ')" >';
    }
    else {
        return rowObject.CloseRemark;
    }
}
function AttchName(cellvalue, options, rowObject) {
    if (rowObject.AttchName != '') {
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OpenImage(' + options.rowId + ')"><u>Request</u></a>';
    } else {
        return '';
    }
}
function DeleteRecord(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0)" id="ImgDelete-' + options.rowId + '" onclick="DeleteConfirm(' + options.rowId + ')"><u>Delete</u></a>';
}
function DeleteConfirm(RowID) {
    var LeaveID = $('#GrdApprovalData').jqGrid('getCell', RowID, 'LeaveID');
    var Empcode = $('#GrdApprovalData').jqGrid('getCell', RowID, 'Empcode');
    var DateOffice = $('#GrdApprovalData').jqGrid('getCell', RowID, 'DateOffice');

    var txt;
    var r = confirm("Want to Delete Leave " + Empcode + " " + DateOffice + " !");
    if (r == true) {
        DeleteLeave(LeaveID);
    }
    // alert(txt);
}
function OpenImage(RowID) {

    var InternalPer = $('#HInternalPer').val();
    var ExternalPer = $('#HExternalPer').val();
    var User = $('#HUser').val();
    var RequestNo = $('#GrdApprovalData').jqGrid('getCell', RowID, 'RequestNo');
    var CompCode = $('#GrdApprovalData').jqGrid('getCell', RowID, 'CompCode');
    var Report_Type = $('#GrdApprovalData').jqGrid('getCell', RowID, 'Report_Type');
    var company = $('#GrdApprovalData').jqGrid('getCell', RowID, 'company');

    var URL = "";
    if (InternalPer == "1") {
        URL = "/Reports/ReportGetData.aspx?RequestNo=" + RequestNo + "&Compcode=" + CompCode + "&ReportName=LABTesting_Request";
    }
    else {
        URL = "/Reports/ReportGetData.aspx?Request_No=" + RequestNo + "&Compcode=" + CompCode + "&ReportName=Testing_Request";
        URL += "&ReportType=" + Report_Type + "&Login=" + User + "&CompName=" + company + "&CookieConnection=" + CompCode + "";
    }

    window.open(URL, "MsgWindow", "width=500,height=600");

}
function DeleteLeave(LeaveID) {

    $.ajax({
        type: 'POST',
        url: URL + "/DeleteRecord",
        data: "{LeaveID:" + JSON.stringify(LeaveID) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d;
            if (ret > 0) {
                alert('Record Delete successfully !');
                BindRequestDetail();
                return;
            }
            else {
                alert('Some error occur ,please try again!');

            }
        }
    });
}
function ApproveLeave() {
    var CommonData = GetDataFromBigToSmall();
    var CompID = $('#HCompId').val();
    var User = $('#HUser').val();
    var InternalPer = $('#HInternalPer').val();
    var ExternalPer = $('#HExternalPer').val();

    $.ajax({
        type: 'POST',
        url: URL + "/ApprovedRecord",
        data: "{LabTesting:" + JSON.stringify(CommonData) + ",CompID:" + JSON.stringify(CompID) +
            ",User:" + JSON.stringify(User) + ",InternalPer:" + JSON.stringify(InternalPer) + ",ExternalPer:" + JSON.stringify(ExternalPer) + " }",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d;
            if (ret > 0) {
                UploadFiles();

                alert('Record Save Successfully !');
                $('#btnApproved').show();
                BindRequestDetail();
                return;
            }
            else {
                alert('Some error occur ,please try again!');
                $('#btnApproved').show();
            }
        }
    });
}
function UploadFiles() {

    $.ajax({
        url: "DocumentHandler.ashx",
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            //if (result == '0')
            //    alert('Some error occur to file attachment please try again !');
            //else {
            //    alert('Record Saved successfully ! ');
            //    return;
            //}
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
function GetDataFromBigToSmall() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdApprovalData").getDataIDs();
    var CheckFlag = 0;
    var InternalPer = $('#HInternalPer').val();
    var ExternalPer = $('#HExternalPer').val();

    if (idDetails.length > 0) {

        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {

            var CurrRow = idDetails[j];
            if ($('#ChkItems' + CurrRow).prop('checked')) {
                CheckFlag = 1;
                var RequestNo = $('#GrdApprovalData').jqGrid('getCell', CurrRow, 'RequestNo');
                var Status = $('#DDLApproval_Status' + CurrRow).find('option:selected').text();
                var CloseRemark = $('#txtApprovalRemark' + CurrRow).val();
                var ExpectedDate = $('#txtExpectedDate' + CurrRow).val();
                var AcceptRequest = ($('#ChkAcceptRequest' + CurrRow).prop('checked') == true ? 'Y' : 'N');
                var SampleStatus = $('#DDLSampleStatus' + CurrRow).find('option:selected').val();
                var fileUpload = $("#AttachFile1-" + CurrRow).get(0);
                var files = fileUpload.files;
                var FileName = '';

                if (Status.toUpperCase() == "COMPLETE") {
                    if (files.length == 0) {
                        alert('Please Select File to upload...');
                        return "";
                    }
                    if (InternalPer == "1") {
                        FileName = "F1-" + RequestNo;
                    }
                    else if (ExternalPer == "1") {
                        FileName = "F2-" + RequestNo;
                    }

                    var OldFileName = files[0].name;
                    var fileExt = "";

                    if (files[0].name != "") {
                        test.append(OldFileName, files[0], FileName);
                        fileExt = OldFileName.substr(OldFileName.lastIndexOf('.') + 1);
                        FileName = FileName + "." + fileExt;
                    }
                    else {
                        FileName = "";
                    }

                    if (FileName == "") {
                        alert('Please Select File to upload...');
                        return "";
                    }

                }
                else {
                    FileName = "";
                }

                if (SampleStatus != "Received") {
                    Status = "Pending";
                    CloseRemark = "";
                    ExpectedDate = "";
                }
                else {
                    if (ExpectedDate == "") {
                        alert('Please select expected Date !');
                        return "";
                    }
                }

                GridJdata[Countarr] = {
                    "RequestNo": RequestNo
                    , "Status": Status
                    , "CloseRemark": CloseRemark
                    , "ExpectedDate": ExpectedDate
                    , "AcceptRequest": AcceptRequest
                    , "SampleStatus": SampleStatus
                    , "FileName1": FileName
                }
                Countarr += 1;
            }

        }
    }
    if (CheckFlag == 0) {
        alert('No Record To Save !');
        return "";
    }

    return GridJdata;
}
function CheckedAcceptRequest(ctrl, RowId) {
    $('#ChkItems' + RowId).prop('checked', true);

    var disflag = "disabled";
    if ($(ctrl).prop('checked')) {
        disflag = "";
    }
    $('#DDLSampleStatus' + RowId).prop('disabled', disflag);

}
function SampleStatusChange(RowId) {
    var SampleStatus = $('#DDLSampleStatus' + RowId).find('option:selected').val();
    $('#ChkItems' + RowId).prop('checked', true);

    var disflag = "disabled";
    if (SampleStatus == "Received") {
        disflag = "";
    }
    else {
        $('#DDLApproval_Status' + RowId).val('Pending').find('option:selected');
    }

    $('#DDLApproval_Status' + RowId).prop('disabled', disflag);
    $('#txtExpectedDate' + RowId).prop('disabled', disflag);
    $('#txtApprovalRemark' + RowId).prop('disabled', disflag);
}
function ApprovalStatusChange(RowId) {
    $('#ChkItems' + RowId).prop('checked', true);

    var idDetails = jQuery("#GrdApprovalData").getDataIDs();
    var CompFLag = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];
        var Approval_Status = $('#DDLApproval_Status' + RowNo).find('option:selected').val();
        if (Approval_Status == 'Complete') {
            CompFLag += 1;
        }
    }

    if (CompFLag > 0) {
        jQuery("#GrdApprovalData").jqGrid('showCol', ["CompleteAttach"]);
    }
    else {
        jQuery("#GrdApprovalData").jqGrid('hideCol', ["CompleteAttach"]);
    }
}
function ExpectDateChange(RowId) {
    $('#ChkItems' + RowId).prop('checked', true);
}
function Approval_RemarkChange(RowId) {
    $('#ChkItems' + RowId).prop('checked', true);
}
function OpenFile1(RowId) {

    var FileName1 = $('#GrdApprovalData').jqGrid('getCell', RowId, 'FileName1');
    var URL = "";
    // URL = "/ExportOrder/Entry/Lab_Testing/Doc/" + FileName1;
    URL = "/GIMS_DOCUMENTS/LAB_Testing_Result/" + FileName1;
    window.open(URL, "MsgWindow", "width=500,height=600");

}






















































//// Sushant Kumar  Nayak ////   Last Module for this Co