var URL = "IssueSample.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {


    $('#ChkReturnable').attr('checked', false);
    $('#TxtRetDate').val('');
    $("#TxtRemarks").val('');

    $("#TxtRecRemarks").val('');
    $('#TxtIssueDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $('#txtRecDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    BindParty('DDLParty');
    BindRefBy('DDLRefBy');

    $("#DDLRefBy").change(function () {
        $("#TxtEmailId").val($(this).find("option:selected").attr("title"));
        EmailValidate(TxtEmailId);
    });

    $("#ChkReturnable").change(function () {
        if (this.checked) {
            $("#TxtRetDate").prop('disabled', '');
            $('#TxtRetDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

        }
        else {
            $("#TxtRetDate").prop('disabled', 'disabled');
            $('#TxtRetDate').val('');
        }

    });

    $("#BtnSave").click(function () {
        if (validateIssue() == false)
            return;

        SaveIssueChallan();
        BindGrid();
        window.opener.location.reload();
    });

    BindGrid();

    $("#BtnSaveReceiving").click(function () {
        if (validateReceving() == false)
            return;
        SaveReceiving();
        window.opener.location.reload();
        $("#DivaddSampleEditIssue").dialog('close');

        //window.parent.location.reload();
    });
    $('#TxtEmailId').keyup(function () {
        EmailValidate(this);
    });
});

function OnLoadcallJs(Fabric, LoginName, ComPcode, RefNo, Buyer, Style) {
    if (LoginName == '') {
        alert('Session has been expired !');

        $("#BtnSaveReceiving").attr('disabled', 'disabled');
        $("#BtnSave").attr('disabled', 'disabled');

        $("#BtnSave").removeClass('Button');
        $("#BtnSave").addClass('DisableButton');

        $("#BtnSaveReceiving").removeClass('Button');
        $("#BtnSaveReceiving").addClass('DisableButton');
    }

    GenerateChallanNo();

    $("#HLogin").val(LoginName);
    $("#HCompcode").val(ComPcode);
    $("#LblBuyer").text(Buyer);
    $("#LblStyle").text(Style);
    $("#LblRefNo").text(RefNo.trim());

}

function BindParty(Ctrl) {
    $("#" + Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindParty",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {

            $("#" + Ctrl).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#" + Ctrl).append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindRefBy(Ctrl) {
    $("#" + Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindRefBy",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {

            $("#" + Ctrl).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#" + Ctrl).append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue).attr("title", this.RefEmail));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function SaveIssueChallan() {


    var Party = $("#DDLParty").find("Option:selected").val();
    var IssueDate = $("#TxtIssueDate").val();
    var RefBy = $("#DDLRefBy").find("Option:selected").val();
    var EmailId = $("#TxtEmailId").val();
    var retvalue = ($("#ChkReturnable").is(":checked") == true ? "1" : "0");
    var RetDate = $("#TxtRetDate").val();
    var Remarks = $("#TxtRemarks").val();
    var LoginName = $("#HLogin").val();
    var ComPcode = $("#HCompcode").val();
    var RefNo = $("#LblRefNo").text();
    var ChallanNo = $("#LblGenChallanNo").text();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveIssueChallan",
        data: "{Party:" + JSON.stringify(Party) + ",IssueDate:" + JSON.stringify(IssueDate) + ",RefBy:" + JSON.stringify(RefBy) + ",EmailId:" + JSON.stringify(EmailId) + ",retvalue:" + JSON.stringify(retvalue) + ",RetDate:" + JSON.stringify(RetDate) + ",Remarks:" + JSON.stringify(Remarks) + ",LoginName:" + JSON.stringify(LoginName) + ",ComPcode:" + JSON.stringify(ComPcode) + ",ChallanNo:" + JSON.stringify(ChallanNo) + ",RefNo:" + JSON.stringify(RefNo) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            alert("Record saved successfully !");
            return;


        }
    });
}

function BindGrid() {

    var RefNo = $("#LblRefNo").text();

    $('#GrdSampleIssue').jqGrid('GridUnload');

    $("#GrdSampleIssue").jqGrid({
        url: URL + "/BindIssueChallan",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { RefNo: RefNo },
        colNames: ['Challan No', 'Party', 'Issue Date', 'Ref.By', 'Ret. Date','Email Id', '', '', '', '',''],
        colModel: [

                    { name: 'ChallanNo', index: 'ChallanNo', align: 'left', width: 80, search: true },
                    { name: 'Party', index: 'Party', align: 'left', width: 80, search: false },
                    { name: 'Issue_Date', index: 'Issue_Date', align: 'left', width: 80, search: true },
                    { name: 'Ref_By', index: 'Ref_By', align: 'left', width: 60, search: false },
                    { name: 'RetDate', index: 'RetDate', align: 'left', width: 60, search: false },
                    { name: 'EmailId', index: 'EmailId', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'Edit', index: 'Edit', align: 'right', width: 25, formatter: LnkEdit, search: false },                    
                    { name: 'Id', index: 'Id', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'Rec_Remarks', index: 'Rec_Remarks', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'Rec_date', index: 'Rec_date', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'Returnable', index: 'Returnable', align: 'left', width: 80, search: true, hidden: true },

        ],
        //  pager: '#GrdSampleIssuepaging',
        height: 200,
        width: 500,
        rowNum: 50,
        rowList: [50, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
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

        }

    });

}

function LnkEdit(cellvalue, options, rowObject) {
    if (rowObject.Returnable == 1)
        return '<a herf=javascript:void(0); onclick="openEditablepopup(' + options.rowId + ');">Edit</a>';
    else
        return '';
}

function openEditablepopup(RowId) {
    $("#BtnSaveReceiving").removeAttr("background");

    var Party = $('#GrdSampleIssue').jqGrid('getCell', RowId, 'Party');
    var ChallanNo = $('#GrdSampleIssue').jqGrid('getCell', RowId, 'ChallanNo');
    var Id = $('#GrdSampleIssue').jqGrid('getCell', RowId, 'Id');
    var Rec_Remarks = $('#GrdSampleIssue').jqGrid('getCell', RowId, 'Rec_Remarks');
    var Rec_date = $('#GrdSampleIssue').jqGrid('getCell', RowId, 'Rec_date');

    $("#HRecId").val(Id);
    $("#LblParty").text(Party);
    $("#LblChallanNo").text(ChallanNo);
    $("#txtRecDate").val(Rec_date);
    $("#TxtRecRemarks").val(Rec_Remarks);

    $("#txtRecDate").datepicker("disable");

    $("#DivaddSampleEditIssue").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 250,
        width: 310,
        title: "Receiving"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    $("#txtRecDate").datepicker("enable");



}

function SaveReceiving() {
    var MainChallanNo = $("#LblChallanNo").text();
    var RecDate = $("#txtRecDate").val();
    var RecRemarks = $("#TxtRecRemarks").val();
    var MainId = $("#HRecId").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecChallan",
        data: "{MainChallanNo:" + JSON.stringify(MainChallanNo) + ",RecDate:" + JSON.stringify(RecDate) + ",RecRemarks:" + JSON.stringify(RecRemarks) + ",MainId:" + JSON.stringify(MainId) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            alert("Record saved successfully !");
            return;


        }
    });
}

function validateIssue() {
    var Party = $("#DDLParty").find("Option:selected").val();
    var RefBy = $("#DDLRefBy").find("Option:selected").val();
    var EmailId = $("#TxtEmailId").val();


    if (Party == 0) {
        alert('Please Select Party !');
        return false;
    }

    if (RefBy == 0) {
        alert('Please Select Ref By !');
        return false;
    }

    if (RefBy == 0) {
        alert('Please Select Ref By !');
        return false;
    }

    if (EmailId == '') {
        alert('Please Enter email id !');
        return false;
    }

}

function validateReceving() {
    var MainChallanNo = $("#LblChallanNo").text();
    var RecDate = $("#txtRecDate").val();
    var RecRemarks = $("#TxtRecRemarks").val();
    var MainId = $("#HRecId").val();

    if (MainChallanNo == '') {
        alert('Challan No not found !');
        return false;
    }

    if (RecDate == '') {
        alert('Please Select Receiving Date !');
        return false;
    }

    if (RecRemarks == '') {
        alert('Please enter Remarks !');
        return false;
    }

    if (MainId == '' || MainId == 0) {
        alert('Nothing to save !');
        return false;
    }

}

function GenerateChallanNo() {

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateChallanNo",
        data: "{}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblGenChallanNo").text(response.d);

        }
    });

}


function EmailValidate(ctrl) {
    var value = $(ctrl).val();
    var valid = validateEmail(value);

    if (!valid) {


        $(ctrl).css('color', 'red');

    } else {


        $(ctrl).css('color', '#000');

    }
}
var validateEmail = function (elementValue) {
    var emailPattern = /^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$/;
    return emailPattern.test(elementValue);
}