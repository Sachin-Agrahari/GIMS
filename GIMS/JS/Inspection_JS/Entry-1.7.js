var URL2 = "";
var URL = "Entry.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    $('#txtDDate').datepicker({
        dateFormat: 'dd-M-yy',
    });//.datepicker("setDate", 0);

    //$("#btnView").click(function () {
    //    BindLineNo();
    //});

    $("#txtDDate").change(function () {
        BindLineNo();
    });
    $("#ddlPremises").change(function () {
        BindLineNo();

        BindQA_incharge("ddlIncharge", "Incharge");
        BindQA_incharge("ddlQA", "QA");
    });
    $("#ddlLineNo").change(function () {
        //BindBuyer();
        BindInspectionData();
        BindStyle();
    });
    $("#ddlStyle").change(function () {        //  BindLineNo();

        BindKey_Number($(this).find('option:selected').val(), '');

    });
    $("#btnCancel").click(function () {
        $("#ddlResult").prop('disabled', false);
        $("#btnAdd").val('Add');
        $("#HSelRow").val(0);

        $("#btnCancel").hide();
        $("#btnAdd").css('width', '75px');

    });
    $("#ddlKeyNumber").change(function () {
        GetRemBal();
    });
    $("#btnView").click(function () {
        var Premises = $("#ddlPremises").find('option:selected').val();
        var Date = $("#txtDDate").val();
        if (Premises == 0) {
            alert('Please select Premises !');
            return;
        }
        if (Date == '') {
            alert('Please select Date !');
            return;
        }


        Bind_Buyer(0, "");

        $("#DvBuyerSelPopup").dialog({
            title: "Choose Buyer",
            width: 350,
            height: 100,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });

    $("#BtnDone").click(function () {

        var Buyer = $("#DDLBuyers").find('option:selected').val();
        if (Buyer == 0) {
            alert('Please select Buyer To view report !');
            return;
        }

      //  $("#DvBuyerSelPopup").dialog('close');

        BindPrintData();

        $("#dvPrint_Table").dialog({
            title: "Inspection Report",
            width: 950,
            height: 600,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });

    $("#btnAdd").click(function () {

        if (Validate() == false)
            return;


        if ($("#btnAdd").val() == 'Update') {

            if (ValidateQty(0, 0) == false)
                return;

            UpdateRecord();
            $("#btnAdd").val('Add');
            $("#HSelRow").val(0);
        }
        else {
            if (ValidateQty(0, 1) == false)
                return;

            addMoreRows();
        }
        ResetControl();
        GetRemBal();


    });
    $("#btnSave").click(function () {
        if (ValidateQty(1, 3) == false)
            return;

        if ($("#ddlIncharge").find("option:selected").val() == "0") {
            alert('Select Incharge');
            return;
        }

        if ($("#ddlQA").find("option:selected").val() == "0") {
            alert('Select QA');
            return;
        }

        SaveRecord();
    });
    $("#BtnPrint").click(function () {
        printpage();
    });
    $('#BtnExcel').click(function () {
        var Buyer = $("#DDLBuyers").find('option:selected').val();
        if (Buyer == 0) {
            alert('Please select Buyer To Export report !');
            return;
        }

        BindPrintData();

        setTimeout(function () {
            ExportToExcel();
        }, 500);

    });
    $("#TxtAuditQty").bind("keyup paste", function (e) {
        setTimeout($.proxy(function () {
            var RecQty = parseFloat(($("#ddlKeyNumber").find('option:selected').val() == "" ? "0" : $("#ddlKeyNumber").find('option:selected').val()));
            var AuditQt = parseFloat($(this).val());
            if (AuditQt > RecQty) {
                alert('Audit Qty can`t be more than Rec. Qty. !');
                $(this).val(0);
                return false;
            }
        }, this), 100);
    });
    $("#TxtPullAudit").bind("keyup paste", function (e) {
        setTimeout($.proxy(function () {
            var AuditQty = parseFloat(($("#TxtAuditQty").val() == "" ? "0" : $("#TxtAuditQty").val()));
            var PULLAuditQt = parseFloat($(this).val());

            if (PULLAuditQt > AuditQty) {
                alert('PULL Audit Qty can`t be more than Audit Qty. !');
                $(this).val(0);
                return false;
            }
        }, this), 100);
    });
    $("#TxtSpec").bind("keyup paste", function (e) {
        setTimeout($.proxy(function () {
            var PULLAuditQty = parseFloat(($("#TxtPullAudit").val() == "" ? "0" : $("#TxtPullAudit").val()));
            var SPEQty = parseFloat($(this).val());

            if (SPEQty > PULLAuditQty) {
                alert('SPEC can`t be more than PULL Audit Qty. !');
                $(this).val(0);
                return false;
            }
        }, this), 100);
    });
    $("#DDLReaudit").change(function () {
        if ($(this).find('option:selected').text() == 'RE AUDIT')
            GetReAuditBal();
    });

});
function addMoreRows() {

    var rowCount = $('#tblInspectData tr').length - 2;

    rowCount++;
    var Failed = "";
    var Passed = "";
    var Res = $("#ddlResult").find("option:selected").val();
    if (Res == 'FAIL') {
        Failed = 'FAIL';
    }
    else {
        Passed = 'PASS';
    }

    var recRow = '  <tr id="rowCount' + rowCount + '" >';
    recRow = recRow + '<td class="InHead"> ' + rowCount + '</td>';
    recRow = recRow + '<td class="InHead" style="text-align: left;"> <Label id="LblLineNo' + rowCount + '" name="LineNo">' + $("#ddlLineNo").find("option:selected").text() + ' </label> ';
    recRow = recRow + '<input type="hidden" id="HLineId' + rowCount + '" value="' + $("#ddlLineNo").find("option:selected").val() + '"/></td>';
    recRow = recRow + '<td class="InHead"  style="text-align: left;"> <Label id="LblStyleNo' + rowCount + '" name="StyleNo">' + $("#ddlStyle").find("option:selected").text() + ' </label>';
    recRow = recRow + '<input type="hidden" id="HStyleId' + rowCount + '" value="' + $("#ddlStyle").find("option:selected").val() + '"/></td>';
    recRow = recRow + '<td class="InHead"  style="text-align: left;"> <Label id="LblKeyNumber' + rowCount + '" name="KeyNumber">' + $("#ddlKeyNumber").find("option:selected").text() + ' </label></td>';
    recRow = recRow + '<td class="InHeadright" style="text-align: left;"> <Label id="LblKP' + rowCount + '" name="KP"  >' + $("#TxtKP").val() + ' </label> </td>';
    recRow = recRow + '<td class="InHeadright" > <Label id="LblAuditQty' + rowCount + '" name="AuditQty"  >' + $("#TxtAuditQty").val() + ' </label> </td>';
    recRow = recRow + '<td class="InHeadright" > <Label id="LblPullAudit' + rowCount + '" name="PullAudit"  >' + $("#TxtPullAudit").val() + ' </label> </td>';
    recRow = recRow + '<td class="InHeadright" > <Label id="LblSpec' + rowCount + '" name="Spec"  >' + $("#TxtSpec").val() + ' </label> </td>';
    recRow = recRow + '<td class="InHeadright" style="text-align: left;" > <Label id="LblResult' + rowCount + '" name="Result"  >' + Passed + ' </label> </td>';
    recRow = recRow + '<td class="InHeadright" style="text-align: left;" > <Label id="LblFail' + rowCount + '" name="Fail"  >' + Failed + ' </label> </td>';
    recRow = recRow + '<td class="InHeadright" > <Label id="LblALT' + rowCount + '" name="ALT"  >' + $("#TxtALT").val() + ' </label> </td>';
    recRow = recRow + '<td class="InHeadright" > <Label id="LblVisual' + rowCount + '" name="Visual"  >' + $("#TxtVisual").val() + ' </label> </td>';
    recRow = recRow + '<td class="InHeadright" style="text-align: left;"> <Label id="LblReAudit' + rowCount + '" name="ReAudit"  >' + $("#DDLReaudit").find('option:selected').text() + '</label> </td>';
    recRow = recRow + '<td class="InHeadright" > <Label id="LblPassQty' + rowCount + '" name="PassQty"  >' + $("#TxtPassQty").val() + ' </label> </td>';
    recRow = recRow + '<td class="InHead" > <Label id="LblRemark' + rowCount + '" name="Remark" style="text-align:Left;" >' + $("#TxtRemark").val() + ' </label> </td>';
    recRow = recRow + '<td class="InHead" >';

    recRow = recRow + '<img src="../../../../images/Edit1.png" style="width:20px;height:20px" id="Del' + rowCount + '" onClick="RowEditRecord(' + rowCount + ')" title="Edit Record"/>'
    recRow = recRow + '<img src="../../../../images/Delete.png" style="width:20px;height:20px;padding-left:5px;" id="Del' + rowCount + '" onClick="DeleteRow(' + rowCount + ')" title="Delete  Record"/>'
    recRow = recRow + '</td>';
    recRow = recRow + ' </tr>';

    $('#tblInspectData').append(recRow);

}
function DeleteRow(id) {


    var TblRowCount = $('#tblInspectData tr').length - 1;
    var rowCount = 0;
    var recRow = "";
    for (var row = 1; row < TblRowCount; row++) {



        if (id == row)
            continue;

        rowCount++;

        recRow += '  <tr id="rowCount' + rowCount + '">';
        recRow = recRow + '<td class="InHead"> ' + rowCount + '</td>';
        recRow = recRow + '<td class="InHead" style="text-align: left;"> <Label id="LblLineNo' + rowCount + '" name="LineNo">' + $('#LblLineNo' + row).text() + ' </label> ';
        recRow = recRow + '<input type="hidden" id="HLineId' + rowCount + '" value="' + $('#HLineId' + rowCount).val() + '"/></td>';
        recRow = recRow + '<td class="InHead"  style="text-align: left;"> <Label id="LblStyleNo' + rowCount + '" name="StyleNo">' + $('#LblStyleNo' + row).text() + ' </label>';
        recRow = recRow + '<input type="hidden" id="HStyleId' + rowCount + '" value="' + $('#HStyleId' + rowCount).val() + '"/></td>';
        recRow = recRow + '<td class="InHead"  style="text-align: left;"> <Label id="LblKeyNumber' + rowCount + '" name="KeyNumber">' + $('#LblKeyNumber' + row).text() + ' </label></td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblKP' + rowCount + '" name="KP"  >' + $('#LblKP' + rowCount).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblAuditQty' + rowCount + '" name="AuditQty"  >' + $('#LblAuditQty' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblPullAudit' + rowCount + '" name="PullAudit"  >' + $('#LblPullAudit' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblSpec' + rowCount + '" name="Spec"  >' + $('#LblSpec' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblResult' + rowCount + '" name="Result"  >' + $('#LblResult' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblFail' + rowCount + '" name="Fail"  >' + $('#LblFail' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblALT' + rowCount + '" name="ALT"  >' + $('#LblALT' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblVisual' + rowCount + '" name="Visual"  >' + $('#LblVisual' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblReAudit' + rowCount + '" name="ReAudit"  >' + $('#LblReAudit' + row).text() + '</label> </td>';
        recRow = recRow + '<td class="InHeadright" > <Label id="LblPassQty' + rowCount + '" name="PassQty"  >' + $('#LblPassQty' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHead" > <Label id="LblRemark' + rowCount + '" name="Remark" style="text-align:Left;" >' + $('#LblRemark' + row).text() + ' </label> </td>';
        recRow = recRow + '<td class="InHead" >';

        recRow = recRow + '<img src="../../../../images/Edit1.png" style="width:20px;height:20px" id="Del' + rowCount + '" onClick="RowEditRecord(' + row + ')" title="Edit Record"/>'
        recRow = recRow + '<img src="../../../../images/Delete.png" style="width:20px;height:20px;padding-left:5px;" id="Del' + rowCount + '" onClick="DeleteRow(' + row + ')" title="Delete  Record"/>'
        recRow = recRow + '</td>';

        // recRow = recRow + '<td class="InHead" ><img src="../../../../images/Delete.png" style="width:14px;height:14px" id="Del' + row + '" onClick="DeleteRow(' + row + ')"/></td>';
        recRow = recRow + ' </tr>';



    }
    $("#tblInspectData").find("tr:gt(1)").remove();
    $('#tblInspectData').append(recRow);




    return GridJdata;

    // $('#rowCount' + id).remove();
}
function OnLoadMethod(ApiPort, UserName) {
    $("#HUserName").val(UserName);
    URL2 = ApiPort;
    BindDropdown("#ddlPremises", 1);
}
function BindDropdown(Ctrl) {
    //var Fabric_Yarn_Ledger = GetParameter(Type); NewModal: JSON.stringify(Fabric_Yarn_Ledger)      

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Premises/BindPremises",
            data: { Fillter: "Prod" },
            success: function (data) {

                $(Ctrl).find('option').remove();
                $(Ctrl).append($("<option></option>").attr("value", "0").text("-Select-"));

                $.each(data, function (key, item) {
                    $(Ctrl).append($("<option></option>").attr("value", item.CompCode).text(item.N_CompCode));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindLineNo() {

    var DDate = $("#txtDDate").val();
    var CompCode = $("#ddlPremises").find("option:selected").val();
    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Production/Get_LineNo",
            data: { PoProcessType: 5, Date: DDate, CompCode: CompCode },
            success: function (data) {
                $("#ddlLineNo").find('option').remove();
                $("#ddlLineNo").append($("<option></option>").attr("value", "0").text("-Select-"));

                $.each(data, function (key, item) {
                    $("#ddlLineNo").append($("<option title=" + item.ProdQty + "></option>").attr("value", item.LineID).text(item.LineNo));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindKey_Number(StyleId, SelKeyNo) {

    var DDate = $("#txtDDate").val();
    var CompCode = $("#ddlPremises").find("option:selected").val();
    var LineID = $("#ddlLineNo").find("option:selected").val();
    var StyleId = $("#ddlStyle").find("option:selected").val();
    var Incharge = $("#ddlIncharge").find("option:selected").text();
    var QA = $("#ddlQA").find("option:selected").text();

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Production/Get_Key_Number",
            data: { PoProcessType: 5, Date: DDate, CompCode: CompCode, LineID: LineID, StyleId: StyleId, Incharge: Incharge, QA: QA },
            success: function (data) {

                $("#ddlKeyNumber").find('option').remove();
                $("#ddlKeyNumber").append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(data, function (key, item) {
                    if (SelKeyNo == item.KEY_NUMBER)
                        $("#ddlKeyNumber").append($("<option selected='selected'></option>").attr("value", item.ProdQty).text(item.KEY_NUMBER));
                    else {
                        $("#ddlKeyNumber").append($("<option></option>").attr("value", item.ProdQty).text(item.KEY_NUMBER));
                        $("#TxtAuditQty").val(item.ProdQty);
                    }
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindStyle() {

    var DDate = $("#txtDDate").val();
    var CompCode = $("#ddlPremises").find("option:selected").val();
    var LineID = $("#ddlLineNo").find("option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Production/Get_LineStyle",
            data: { PoProcessType: 5, Date: DDate, CompCode: CompCode, LineID: LineID },
            success: function (data) {

                $("#ddlStyle").find('option').remove();
                $("#ddlStyle").append($("<option></option>").attr("value", "0").text("-Select-"));

                $.each(data, function (key, item) {
                    $("#ddlStyle").append($("<option></option>").attr("value", item.StyleID).text(item.StyleName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindQA_incharge(Ctrl, desgination) {

    var CompCode = $("#ddlPremises").find("option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/employee/Get_QA_Incharge",
            data: { compcode: CompCode, Desgination: desgination },
            success: function (data) {
                $("#" + Ctrl).find('option').remove();
                $("#" + Ctrl).append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(data, function (key, item) {
                    $("#" + Ctrl).append($("<option></option>").attr("value", item.Code).text(item.EmployeeName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindInspectionData() {

    var DDate = $("#txtDDate").val();
    var compcode = $("#ddlPremises").find("option:selected").val();
    var lineID = $("#ddlLineNo").find("option:selected").val();
    var styleID = $("#ddlStyle").find("option:selected").val();
    var inchargeName = $("#ddlIncharge").find("option:selected").text();
    var QA = $("#ddlQA").find("option:selected").text();

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Inspection/Get_InspectionData",
            data: { Compcode: compcode, Date: DDate, LineID: lineID, StyleID: styleID, InchargeName: inchargeName, QA: QA, Print: 0, BuyerId: 0 },
            success: function (data) {

                var rowCount = 0;

                $("#tblInspectData").find("tr:gt(1)").remove();

                $.each(data, function (key, item) {

                    rowCount++;

                    var recRow = '  <tr id="rowCount' + rowCount + '">';
                    recRow = recRow + '<td class="InHead"> ' + rowCount + '</td>';
                    recRow = recRow + '<td class="InHead" style="text-align: left;"> <Label id="LblLineNo' + rowCount + '" name="LineNo">' + item.Lineno + ' </label> ';
                    recRow = recRow + '<input type="hidden" id="HLineId' + rowCount + '" value="' + item.LineID + '"/></td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left;"> <Label id="LblStyleNo' + rowCount + '" name="StyleNo">' + item.StyleName + ' </label>';
                    recRow = recRow + '<input type="hidden" id="HStyleId' + rowCount + '" value="' + item.StyleID + '"/></td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left;"> <Label id="LblKeyNumber' + rowCount + '" name="KeyNumber">' + item.Key_Number + ' </label></td>';
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;"> <Label id="LblKP' + rowCount + '" name="KP"  >' + item.K_P + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblAuditQty' + rowCount + '" name="AuditQty"  >' + item.Audit_Qty + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblPullAudit' + rowCount + '" name="PullAudit"  >' + item.Audit_Pull + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblSpec' + rowCount + '" name="Spec"  >' + item.Spec + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;"> <Label id="LblResult' + rowCount + '" name="Result"  >' + item.Result_Pass + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;"> <Label id="LblFail' + rowCount + '" name="Fail"  >' + item.Fail + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblALT' + rowCount + '" name="ALT"  >' + item.ALT + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblVisual' + rowCount + '" name="Visual"  >' + item.Visual + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright"  style="text-align: left;"> <Label id="LblReAudit' + rowCount + '" name="ReAudit"  >' + item.ReAudit + '</label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblPassQty' + rowCount + '" name="PassQty"  >' + item.PassQty + ' </label> </td>';
                    recRow = recRow + '<td class="InHead" > <Label id="LblRemark' + rowCount + '" name="Remark" style="text-align:Left;" >' + item.TypeOfDefect + ' </label> </td>';
                    recRow = recRow + '<td class="InHead" >';
                    recRow = recRow + '<img src="../../../../images/Edit1.png" style="width:20px;height:20px" id="Del' + rowCount + '" onClick="RowEditRecord(' + rowCount + ')" title="Edit Record"/>'
                    recRow = recRow + '<img src="../../../../images/Delete.png" style="width:20px;height:20px;padding-left:5px;" id="Del' + rowCount + '" onClick="DeleteRow(' + rowCount + ')" title="Delete  Record"/>'
                    recRow = recRow + '</td>';



                    recRow = recRow + ' </tr>';

                    $('#tblInspectData').append(recRow);

                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    if (character == '.')
        return false;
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
function SaveRecord1() {
    var TblData = GetTableData();

    $.ajax(
     {
         type: "GET",
         url: URL2 + "/Inspection/SaveRecord",
         data: { TblData: JSON.stringify(TblData) },
         dataType: "json",
         beforeSend: function (x) {
             if (x && x.overrideMimeType) {
                 x.overrideMimeType("application/j-son;charset=UTF-8");
             }
         },
         success: function (response) {
             alert('Record Save Successfully !');

         },
         failure: function (errMsg) {
             $('#errorMessage').text(errMsg);
         }
     });

}
function SaveRecord() {

    var TblData = GetTableData();
    var UserName = $("#HUserName").val();
    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{result:" + JSON.stringify(TblData) + ",UserName:" + JSON.stringify(UserName) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) >= 1) {
                alert("Record saved Sucessfully !");
                location.reload();
            }
            else {
                alert("Some Error occur !");
            }
        }
    });
}
function GetTableData() {
    var Arrindex = 0;
    var GridJdata = new Array();
    var rowCount = $('#tblInspectData tr').length - 1;

    for (var row = 1; row < rowCount; row++) {

        GridJdata[Arrindex] = {

            "LineID": $("#HLineId" + row).val()
            , "Compcode": $("#ddlPremises").find('option:selected').val()
            , "InchargeName": $("#ddlIncharge").find('option:selected').text()
            , "Date": $("#txtDDate").val()
            , "QA": $("#ddlQA").find('option:selected').text()
            , "StyleID": $("#HStyleId" + row).val()
            , "K_P": $("#LblKP" + row).text()
            , "Audit_Qty": $("#LblAuditQty" + row).text()
            , "Audit_Pull": $("#LblPullAudit" + row).text()
            , "Spec": $("#LblSpec" + row).text()
            , "Result_Pass": $("#LblResult" + row).text()
            , "Fail": $("#LblFail" + row).text()
            , "ALT": $("#LblALT" + row).text()
            , "Visual": $("#LblVisual" + row).text()
            , "ReAudit": $("#LblReAudit" + row).text()
            , "PassQty": $("#LblPassQty" + row).text()
            , "TypeOfDefect": $("#LblRemark" + row).text()
            , "Key_Number": $("#LblKeyNumber" + row).text()
        }
        Arrindex += 1;

    }




    return GridJdata;
}
function Validate() {
    var LineId = $("#ddlLineNo").find('option:selected').val();
    var StyleId = $("#ddlStyle").find('option:selected').val();
    var KeyNumber = $("#ddlKeyNumber").find('option:selected').val();
    var AuditQty = $("#TxtAuditQty").val();
    if (LineId == 0) {
        alert('Please select Line No !');
        return false;
    }
    if (StyleId == 0) {
        alert('Please select Style No!');
        return false;
    }
    if (KeyNumber == '0') {
        alert('Please select Key No!');
        return false;
    }
    if (AuditQty == '0' || AuditQty == '') {
        alert('Audit Qty Qty can`t be 0 !');
        return false;
    }
}
function BindPrintData() {

    var DDate = $("#txtDDate").val();
    var compcode = $("#ddlPremises").find("option:selected").val();
    var lineID = $("#ddlLineNo").find("option:selected").val();
    var styleID = $("#ddlStyle").find("option:selected").val();
    var inchargeName = $("#ddlIncharge").find("option:selected").text();
    var QA = $("#ddlQA").find("option:selected").text();
    var BuyerId = $("#DDLBuyers").find("option:selected").val();

    $("#LblPrintdate").text(DDate);

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Inspection/Get_InspectionData",
            data: { Compcode: compcode, Date: DDate, LineID: lineID, StyleID: styleID, InchargeName: inchargeName, QA: QA, Print: 1, BuyerId: BuyerId },
            success: function (data) {

                var rowCount = 0;

                $("#tblPrintInspectData").find("tr:gt(1)").remove();
                var recRow = "";
                var LineNOGrp = "";
                var QAName = "";
                var SRNo = 1;
                var TotAuditQty = 0;
                var TotPULLAuditQty = 0;
                var TotSPE = 0;
                var TotALT = 0;
                var CountCommon = 1;
                var CountDefect = "";
                var CountFail = 0;
                var CountgroupWise = 0;
                $.each(data, function (key, item) {
                    if (CountCommon == 1)
                        $("#LBlReportBuyer").text(item.BuyerName.toString().toLocaleUpperCase() + '-  Production');


                    rowCount++;
                    if (LineNOGrp != item.Lineno) {

                        if (rowCount != 1) {
                            recRow = recRow + '<tr id="rowCount' + rowCount + '">';
                            recRow = recRow + '<td class="InHead"></td>';
                            recRow = recRow + '<td class="InHead" style="text-align: left;"> </td>';
                            recRow = recRow + '<td class="InHead"  style="text-align: left;"></td>';
                            recRow = recRow + '<td class="InHead"  style="text-align: left;"> </td>';
                            recRow = recRow + '<td class="InHeadright" style="text-align: left;font-weight:bold;padding-left:5px;"> <Label id="LblKP' + rowCount + '" name="KP"  >TOTAL </label> </td>';
                            recRow = recRow + '<td class="InHeadright" style="font-weight:bold"> <Label id="LblAuditQty' + rowCount + '" name="AuditQty"  >' + TotAuditQty.toFixed(0) + '</label> </td>';
                            recRow = recRow + '<td class="InHeadright" style="font-weight:bold"> <Label id="LblPullAudit' + rowCount + '" name="PullAudit"  >' + TotPULLAuditQty.toFixed(0) + '</label> </td>';
                            recRow = recRow + '<td class="InHeadright" style="font-weight:bold"> <Label id="LblSpec' + rowCount + '" name="Spec"  >' + TotSPE.toFixed(0) + ' </label> </td>';
                            recRow = recRow + '<td class="InHeadright" style="text-align: left;"></td>';
                            recRow = recRow + '<td class="InHeadright" style="text-align: left;">  </td>';
                            recRow = recRow + '<td class="InHeadright" style="font-weight:bold">' + TotALT.toFixed(0) + ' </td>';
                            recRow = recRow + '<td class="InHeadright" >  </td>';
                            recRow = recRow + '<td class="InHeadright"  style="text-align: left;">  </td>';
                            recRow = recRow + '<td class="InHeadright" >  </td>';
                            recRow = recRow + '<td class="InHeadright" >  </td>';
                            recRow = recRow + '<td class="InHead" >' + CountDefect + ' </td>';
                            recRow = recRow + ' </tr>';

                            var Per = (parseInt(CountFail) * 100 / parseInt(CountgroupWise)).toFixed(2);

                            recRow = recRow + '<tr id="rowCount' + rowCount + '">';
                            recRow = recRow + '<td class="InHead"></td>';
                            recRow = recRow + '<td class="InHead" style="text-align: left;"> </td>';
                            recRow = recRow + '<td class="InHead"  style="text-align: left;font-weight:bold" colspan="3">FAIL AUDIT % =' + Per + '%</td>';
                            recRow = recRow + '<td class="InHeadright" style="font-weight:bold"></td>';
                            recRow = recRow + '<td class="InHeadright" style="font-weight:bold"></td>';
                            recRow = recRow + '<td class="InHeadright" style="text-align: left;"></td>';
                            recRow = recRow + '<td class="InHeadright" style="text-align: left;">  </td>';
                            recRow = recRow + '<td class="InHeadright" style="font-weight:bold"> </td>';
                            recRow = recRow + '<td class="InHeadright" >  </td>';
                            recRow = recRow + '<td class="InHeadright"  style="text-align: left;">  </td>';
                            recRow = recRow + '<td class="InHeadright" >  </td>';
                            recRow = recRow + '<td class="InHeadright" >  </td>';
                            recRow = recRow + '<td class="InHead" ></td>';
                            recRow = recRow + '<td class="InHead" ></td>';
                            recRow = recRow + ' </tr>';

                            CountDefect = '';
                            CountCommon = 1;
                            CountFail = 0;
                            CountgroupWise = 0;

                        }

                        recRow = recRow + '<tr>';
                        recRow = recRow + '<td colspan="8" style="border-right:0;font-weight:bold;font-size:12px;font-family:Calibri;padding-left:5px;">INCHARGE -' + item.InchargeName + ' </td>';
                        recRow = recRow + '<td colspan="8" style="border-left:0;font-weight:bold;font-size:12px;font-family:Calibri;">Q.A. -' + item.QA + ' </td>';
                        recRow = recRow + ' </tr>';
                        LineNOGrp = item.Lineno;
                        QAName = item.QA;
                        SRNo = 1;

                        TotAuditQty = 0;
                        TotPULLAuditQty = 0;
                        TotSPE = 0;
                        TotALT = 0;



                    }


                    if (CountCommon < parseInt(item.CommonDefectOfTheDay)) {
                        CountCommon = parseInt(item.CommonDefectOfTheDay);
                        CountDefect = item.TypeOfDefect;
                    }

                    if (item.Fail.trim().toString().toLocaleUpperCase() == 'FAIL')
                        CountFail += 1;

                    CountgroupWise++;

                    recRow = recRow + '  <tr id="rowCount' + rowCount + '">';
                    recRow = recRow + '<td class="InHead"> ' + SRNo + '</td>';
                    recRow = recRow + '<td class="InHead" style="text-align: left;"> <Label id="LblLineNo' + rowCount + '" name="LineNo">' + item.Lineno + ' </label> ';
                    recRow = recRow + '<input type="hidden" id="HLineId' + rowCount + '" value="' + item.LineID + '"/></td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left;"> <Label id="LblStyleNo' + rowCount + '" name="StyleNo">' + item.StyleName + ' </label>';
                    recRow = recRow + '<input type="hidden" id="HStyleId' + rowCount + '" value="' + item.StyleID + '"/></td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left;"> <Label id="LblKeyNumber' + rowCount + '" name="KeyNumber">' + item.Key_Number + ' </label></td>';
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;padding-left:5px;"> <Label id="LblKP' + rowCount + '" name="KP"  >' + (item.K_P.trim() == "0" ? "" : item.K_P) + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblAuditQty' + rowCount + '" name="AuditQty"  >' + (item.Audit_Qty.trim() == "0" ? "" : item.Audit_Qty) + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblPullAudit' + rowCount + '" name="PullAudit"  >' + (item.Audit_Pull.trim() == "0" ? "" : item.Audit_Pull) + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblSpec' + rowCount + '" name="Spec" >' + (item.Spec == "0" ? "" : item.Spec) + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;padding-left:5px;"> <Label id="LblResult' + rowCount + '" name="Result"  >' + item.Result_Pass + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;padding-left:5px;"> <Label id="LblFail' + rowCount + '" name="Fail"  >' + item.Fail + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblALT' + rowCount + '" name="ALT"  >' + (item.ALT == "0" ? "" : item.ALT) + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblVisual' + rowCount + '" name="Visual"  >' + (item.Visual.trim() == "0" ? "" : item.Visual) + ' </label> </td>';
                    recRow = recRow + '<td class="InHeadright"  style="text-align: left;"> <Label id="LblReAudit' + rowCount + '" name="ReAudit"  >' + item.ReAudit + '</label> </td>';
                    recRow = recRow + '<td class="InHeadright" > <Label id="LblPassQty' + rowCount + '" name="PassQty"  >' + (item.PassQty.trim() == "0" ? "" : item.PassQty) + ' </label> </td>';
                    recRow = recRow + '<td class="InHead" > <Label id="LblRemark' + rowCount + '" name="Remark" style="text-align:Left;" >' + item.TypeOfDefect + ' </label> </td>';
                    recRow = recRow + '<td class="InHead" > <Label id="LblRemark' + rowCount + '" name="Remark" style="text-align:Left;" > </label> </td>';
                    recRow = recRow + ' </tr>';
                    SRNo++;

                    if (item.ReAudit.toString().toUpperCase().trim() != 'RE AUDIT') {
                        TotAuditQty += parseFloat((item.Audit_Qty.trim() != "" ? item.Audit_Qty : "0"));
                        TotPULLAuditQty += parseFloat((item.Audit_Pull.trim() != "" ? item.Audit_Pull : "0"));
                        TotSPE += parseFloat((item.Spec.trim() != "" ? item.Spec : "0"));
                        TotALT += parseFloat((item.ALT.trim() != "" ? item.ALT : "0"));
                    }
                });

                recRow = recRow + '<tr id="rowCount' + rowCount + '">';
                recRow = recRow + '<td class="InHead"></td>';
                recRow = recRow + '<td class="InHead" style="text-align: left;"> </td>';
                recRow = recRow + '<td class="InHead"  style="text-align: left;"></td>';
                recRow = recRow + '<td class="InHead"  style="text-align: left;"> </td>';
                recRow = recRow + '<td class="InHeadright" style="text-align: left;font-weight:bold;padding-left:5px;"> <Label id="LblKP' + rowCount + '" name="KP"  >TOTAL </label> </td>';
                recRow = recRow + '<td class="InHeadright" style="font-weight:bold"> <Label id="LblAuditQty' + rowCount + '" name="AuditQty"  >' + TotAuditQty.toFixed(0) + '</label> </td>';
                recRow = recRow + '<td class="InHeadright" style="font-weight:bold"> <Label id="LblPullAudit' + rowCount + '" name="PullAudit"  >' + TotPULLAuditQty.toFixed(0) + '</label> </td>';
                recRow = recRow + '<td class="InHeadright" style="font-weight:bold"> <Label id="LblSpec' + rowCount + '" name="Spec"  >' + TotSPE.toFixed(0) + ' </label> </td>';
                recRow = recRow + '<td class="InHeadright" style="text-align: left;"></td>';
                recRow = recRow + '<td class="InHeadright" style="text-align: left;">  </td>';
                recRow = recRow + '<td class="InHeadright" style="font-weight:bold">' + TotALT.toFixed(0) + ' </td>';
                recRow = recRow + '<td class="InHeadright" >  </td>';
                recRow = recRow + '<td class="InHeadright"  style="text-align: left;">  </td>';
                recRow = recRow + '<td class="InHeadright" >  </td>';
                recRow = recRow + '<td class="InHead" > </td>';
                recRow = recRow + '<td class="InHead" >' + CountDefect + ' </td>';

                recRow = recRow + ' </tr>';

                var Per = (parseInt(CountFail) * 100 / parseInt(CountgroupWise)).toFixed(2);

                recRow = recRow + '<tr id="rowCount' + rowCount + '">';
                recRow = recRow + '<td class="InHead"></td>';
                recRow = recRow + '<td class="InHead" style="text-align: left;"> </td>';
                recRow = recRow + '<td class="InHead"  style="text-align: left;font-weight:bold" colspan="3">FAIL AUDIT % =' + Per + '%</td>';
                recRow = recRow + '<td class="InHeadright" style="font-weight:bold"></td>';
                recRow = recRow + '<td class="InHeadright" style="font-weight:bold"></td>';
                recRow = recRow + '<td class="InHeadright" style="text-align: left;"></td>';
                recRow = recRow + '<td class="InHeadright" style="text-align: left;">  </td>';
                recRow = recRow + '<td class="InHeadright" style="font-weight:bold"> </td>';
                recRow = recRow + '<td class="InHeadright" >  </td>';
                recRow = recRow + '<td class="InHeadright"  style="text-align: left;">  </td>';
                recRow = recRow + '<td class="InHeadright" >  </td>';
                recRow = recRow + '<td class="InHeadright" >  </td>';
                recRow = recRow + '<td class="InHead" ></td>';
                recRow = recRow + '<td class="InHead" > </td>';
                recRow = recRow + ' </tr>';

                $('#tblPrintInspectData').append(recRow);

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function printpage() {
    $("#BtnPrint").hide();
    $("#BtnExcel").hide();
    var ReportName = "Inspection Report"
    var panel = document.getElementById("dvPrint_Table");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write(' .InHead {      padding-left: 3px;   }');
    printWindow.document.write(' .InHeadright {   text-align: right;        padding-right: 3px;    }');
    printWindow.document.write(' @media screen {  .myButtons {  visibility: visible;        }    }');
    printWindow.document.write('@media print {    .myButtons {  visibility: hidden; }    }   .TblClass td{    padding-left:5px;   padding-right:5px;}');
    printWindow.document.write('</style><title>' + ReportName + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');
    // printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    $("#BtnPrint").show();
    // $("#BtnExcel").show();
    return false;
}
function RowEditRecord(RowNo) {
    $("#btnAdd").val('Update');
    $("#HSelRow").val(RowNo);
    $("#btnCancel").show();
    $("#btnAdd").css('width', '50px');

    var LineNo = $('#LblLineNo' + RowNo).text();
    var StyleNo = $('#LblStyleNo' + RowNo).text();
    var StyleId = $('#HStyleId' + RowNo).val();

    var Key_Number = $('#LblKeyNumber' + RowNo).text();
    var KP = $('#LblKP' + RowNo).text();
    var AuditQty = $('#LblAuditQty' + RowNo).text();
    var PullAudit = $('#LblPullAudit' + RowNo).text();
    var Spec = $('#LblSpec' + RowNo).text();
    var Result = $('#LblResult' + RowNo).text();
    var Fail = $('#LblFail' + RowNo).text();
    var ALT = $('#LblALT' + RowNo).text();
    var Visual = $('#LblVisual' + RowNo).text();
    var ReAudit = $('#LblReAudit' + RowNo).text();
    var PassQty = $('#LblPassQty' + RowNo).text();
    var Remark = $('#LblRemark' + RowNo).text();
    setTimeout(function () {
        BindKey_Number(StyleId, Key_Number.trim());
    }, 500);


    $("#ddlLineNo option").filter(function (index) { return $(this).text().trim() === LineNo.trim(); }).attr('selected', 'selected');
    $("#ddlStyle option").filter(function (index) { return $(this).text().trim() === StyleNo.trim(); }).attr('selected', 'selected');
    //  $("#ddlKeyNumber option").filter(function (index) { return $(this).text().trim() === Key_Number.trim(); }).attr('selected', 'selected');
    $('#TxtKP').val(KP.trim());
    $('#TxtAuditQty').val(AuditQty.trim());
    $('#TxtPullAudit').val(PullAudit.trim());
    $('#TxtSpec').val(Spec.trim());
    $("#ddlResult option").filter(function (index) { return $(this).text().trim() === Result.trim(); }).attr('selected', 'selected');
    $('#TxtFail').val(Fail);
    $('#TxtALT').val(ALT.trim());
    $('#TxtVisual').val(Visual.trim());
    $("#DDLReaudit option").filter(function (index) { return $(this).text().trim() === ReAudit.trim(); }).attr('selected', 'selected');
    $('#TxtPassQty').val(PassQty.trim());
    $('#TxtRemark').val(Remark);

    $("#ddlResult").attr('disabled', 'disabled');
}
function UpdateRecord() {
    var RowNo = $("#HSelRow").val();

    var LineNo = $("#ddlLineNo").find('option:selected').text();
    var StyleNo = $("#ddlStyle").find('option:selected').text();
    var Key_Number = $("#ddlKeyNumber").find('option:selected').text();
    var LineID = $("#ddlLineNo").find('option:selected').val();
    var StyleId = $("#ddlStyle").find('option:selected').val();
    var KP = $('#TxtKP').val();
    var AuditQty = $('#TxtAuditQty').val();
    var PullAudit = $('#TxtPullAudit').val();
    var Spec = $('#TxtSpec').val();
    var Result = $("#ddlResult").find('option:selected').text();
    var Fail = $('#TxtFail').val();
    var ALT = $('#TxtALT').val();
    var Visual = $('#TxtVisual').val();
    var ReAudit = $("#DDLReaudit").find('option:selected').text();
    var PassQty = $('#TxtPassQty').val();
    var Remark = $('#TxtRemark').val();
    var FailedRes = "";
    var PassedRes = "";
    if (Result == 'FAIL')
        FailedRes = 'FAIL';
    else
        PassedRes = 'PASS';

    $('#LblLineNo' + RowNo).text(LineNo);
    $('#HLineId' + RowNo).val(LineID);
    $('#LblStyleNo' + RowNo).text(StyleNo);
    $('#HStyleId' + RowNo).val(StyleId);
    $('#LblKeyNumber' + RowNo).text(Key_Number);
    $('#LblKP' + RowNo).text(KP);
    $('#LblAuditQty' + RowNo).text(AuditQty);
    $('#LblPullAudit' + RowNo).text(PullAudit);
    $('#LblSpec' + RowNo).text(Spec);
    $('#LblResult' + RowNo).text(PassedRes);
    $('#LblFail' + RowNo).text(FailedRes);
    $('#LblALT' + RowNo).text(ALT);
    $('#LblVisual' + RowNo).text(Visual);
    $('#LblReAudit' + RowNo).text(ReAudit);
    $('#LblPassQty' + RowNo).text(PassQty);
    $('#LblRemark' + RowNo).text(Remark);

}
function GetRemBal() {
    var TotalAuditQty = 0;
    var TotProdQty = $("#ddlKeyNumber").find('option:selected').val();
    var Style = $("#ddlStyle").find('option:selected').text();

    var rowCount = $('#tblInspectData tr').length - 1;

    for (var row = 1; row < rowCount; row++) {
        var MatchStyle = $("#LblStyleNo" + row).text();
        var ReAudit = $("#LblReAudit" + row).text();
        if (Style.trim() === MatchStyle.trim()) {
            if (ReAudit == '') {
                TotalAuditQty += parseFloat($("#LblAuditQty" + row).text());
            }
        }
    }
    var RemBal = parseFloat(TotProdQty) - parseFloat(TotalAuditQty);
    $("#TxtAuditQty").val(RemBal);
}
function ResetControl() {

    //   $("#ddlLineNo option").filter(function (index) { return $(this).val().trim() === 0; }).attr('selected', 'selected');
    // $("#ddlStyle option").filter(function (index) { return $(this).val().trim() === 0; }).attr('selected', 'selected');
    // $("#ddlKeyNumber option").filter(function (index) { return $(this).text().trim() === '-Select-'.trim(); }).attr('selected', 'selected');
    $('#TxtKP').val(0);
    $('#TxtAuditQty').val(0);
    $('#TxtPullAudit').val(0);
    $('#TxtSpec').val(0);
    $("#ddlResult option").filter(function (index) { return $(this).text() === 'PASS'; }).attr('selected', 'selected');
    $('#TxtFail').val('');
    $('#TxtALT').val(0);
    $('#TxtVisual').val(0);
    $("#DDLReaudit option").filter(function (index) { return $(this).text() === ''; }).attr('selected', 'selected');
    $('#TxtPassQty').val(0);
    $('#TxtRemark').val('');
}
function ExportToExcel() {
    //var TableHtml = "<html xmlns='http://www.w3.org/1999/xhtml>";
    //TableHtml += "<head></head>";
    //TableHtml += "<Body>";
    //TableHtml += $('#DvExcel').html()
    //TableHtml += "</Body>";
    //TableHtml += "</html>";
    //window.open('data:application/vnd.ms-excel;filename=exportData.xlsx;' + encodeURIComponent(TableHtml));

  
   window.open('data:application/vnd.ms-excel;filename=ABD; ,' + encodeURIComponent($('#dvPrint_Table').html()));
}
function GetReAuditBal() {
    var TotalAuditQty = 0;
    var TotalPULLAuditQty = 0;
    var TotalSPEC = 0;
    var TotProdQty = $("#ddlKeyNumber").find('option:selected').val();
    var Style = $("#ddlStyle").find('option:selected').text();

    var rowCount = $('#tblInspectData tr').length - 1;

    for (var row = 1; row < rowCount; row++) {
        var MatchStyle = $("#LblStyleNo" + row).text();
        var FailResult = $("#LblFail" + row).text();
        if (Style.trim() === MatchStyle.trim()) {
            if (FailResult.trim() == 'FAIL'.trim()) {
                TotalAuditQty += parseFloat($("#LblAuditQty" + row).text());
                TotalPULLAuditQty += parseFloat($("#LblPullAudit" + row).text());
                TotalSPEC += parseFloat($("#LblSpec" + row).text());
            }
        }
    }

    $("#TxtAuditQty").val(TotalAuditQty);
    $("#TxtAuditQty").attr('title', TotalAuditQty);
    $("#TxtPullAudit").val(TotalPULLAuditQty);
    $("#TxtSpec").val(TotalSPEC);
}
function ValidateQty(Cond, AddUpdate) {
    var ReAudit = $("#DDLReaudit").find('option:selected').val();
    if (ReAudit == 1) {
        if (AddUpdate == 1)
            var OldAuditQty = $("#TxtAuditQty").attr("title");
        var CurrAuditQty = $("#TxtAuditQty").val();
        if (parseFloat(OldAuditQty) < parseFloat(CurrAuditQty)) {
            alert('Re Audit Qty can`t be more than Failed Qty !');
            return false;
        }
        else {
            return true;
        }
    }


    var SelRow = $("#HSelRow").val();

    var TotalAuditQty = 0;
    var rowCount = $('#tblInspectData tr').length - 1;

    var KeyNumber = $("#ddlKeyNumber").find("option:selected").text();

    for (var row = 1; row < rowCount; row++) {
        var LblKeyNumber = $("#LblKeyNumber" + row).text();
        var Reaudit = $("#LblReAudit" + row).text();
        if (Reaudit.trim() != 'RE AUDIT'.trim() && (KeyNumber == LblKeyNumber || Cond == 1)) {
            if (AddUpdate == 0 && SelRow == row)
                continue;

            TotalAuditQty += parseFloat($("#LblAuditQty" + row).text());
        }
    }

    var CurrAuduitQty = parseFloat($("#TxtAuditQty").val() == "" ? "0" : $("#TxtAuditQty").val());

    var AlreadyQty = (parseFloat(TotalAuditQty) + parseFloat(CurrAuduitQty));

    if (Cond == 0) {
        var ProdQty = $("#ddlKeyNumber").find("option:selected").val();
        if (AlreadyQty > parseFloat(ProdQty)) {
            alert('Production Qty (' + ProdQty + ') not match with Audit Qty (' + AlreadyQty + ')')
            return false;
        }
    }

    if (Cond == 1) {
        var ProdQty = $("#ddlLineNo").find("option:selected").attr("title");
        if (parseFloat(TotalAuditQty) != parseFloat(ProdQty)) {
            alert('Production Qty (' + ProdQty + ') not match with Audit Qty (' + TotalAuditQty + ')')
            return false;
        }
    }

}
function Bind_Buyer(StyleId, SelKeyNo) {

    var DDate = $("#txtDDate").val();
    var CompCode = $("#ddlPremises").find("option:selected").val();
    var LineID = $("#ddlLineNo").find("option:selected").val();
    var StyleId = $("#ddlStyle").find("option:selected").val();
    var Incharge = $("#ddlIncharge").find("option:selected").text();
    var QA = $("#ddlQA").find("option:selected").text();

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Production/BindBuyer",
            data: { Date: DDate, CompCode: CompCode },
            success: function (data) {

                $("#DDLBuyers").find('option').remove();
                $("#DDLBuyers").append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(data, function (key, item) {
                    $("#DDLBuyers").append($("<option></option>").attr("value", item.BuyerID).text(item.BuyerName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

