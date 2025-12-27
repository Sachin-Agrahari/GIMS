var URL = "ProductionReceivingLineWiseDetail.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    $("#BtnSave").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        if ($("#HDeptId").val() != 5) {
            CheckPlandata();
            if ($("#HChekPlanValid").val() == "0")
                return;
            SaveRecord();
        }
        else {
            if ($("#HPremises").text() == "GG236" && $("#HDeptId").val() == 5) {
                BindFabricationAvg();
            }
            else {
                if (SvalidationCheck() == false)
                    return;
                var checkvalidate = validationCheck();
                if (checkvalidate == false) {
                    return;
                }

                var CheckStyle = checkStyleID();
                if (CheckStyle == false) {
                    return;
                }
                GetGRidDetail();
                BindFabricIssueGrid();
            }
        }

    });
    $("#BtnDelete").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        DeleteRecord();
    });
    $("#BtnClosePndingIss").click(function () {

        $('#FabricIssue').dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
    });
    $("#BtnCloseFabAVG").click(function () {
        $('#FabricationAVG').dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
    });
    $("#BtnSaveFabAVG").click(function () {
        if (ValidateFabricationAvg() == false)
            return;
        SaveFabricationAvg();
        $('#FabricationAVG').dialog("close");
    });

});
function OnLoadData(DeptId, Key_Number, Print, Color, LineNo, Hour, Premises, ChOrdDate) {

    $("#HDeptId").val(DeptId);
    $("#HKey_Number").val(Key_Number);
    $("#HPrint").val(Print);
    $("#HColor").val(Color);

    $("#lblLineNo").text(LineNo);
    $("#lblHourNo").text(Hour);
    $("#HPremises").val(Premises);
    $("#HChallanDate").val(ChOrdDate);
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    BindGrid();


}
function BindGrid() {

    var DeptId = $("#HDeptId").val();
    var Key_Number = $("#HKey_Number").val();
    var Print = $("#HPrint").val();
    var Color = $("#HColor").val();
    var Premises = $("#HPremises").val();
    var ChOrdDate = $("#HChallanDate").val();

    var LineNo = $("#lblLineNo").text();
    var HourNo = $("#lblHourNo").text();


    $('#ProductionGrid').jqGrid('GridUnload')
    $("#ProductionGrid").jqGrid({
        url: URL + "/BindGrd",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { DeptID: DeptId, Key_Number: Key_Number, printID: Print, ColourID: Color, CompCode: Premises, ChOrdDate: ChOrdDate, Line: LineNo, Hour: HourNo },
        colNames: ['', 'Party<br/>Order No', 'Print<br/>Colour', 'PO Number<br/>Desc.', '', '<label id="LblS1"></label>'
            , '<label id="LblS2"></label>'
            , '<label id="LblS3"></label>'
            , '<label id="LblS4"></label>'
            , '<label id="LblS5"></label>'
            , '<label id="LblS6"></label>'
            , '<label id="LblS7"></label>'
            , '<label id="LblS8"></label>'
            , '<label id="LblS9"></label>'
            , '<label id="LblS10"></label>'
            , '<label id="LblS11"></label>'
            , '<label id="LblS12"></label>'
            , '<label id="LblS13"></label>'
            , '<label id="LblS14"></label>'
            , '<label id="LblS15"></label>'
            , 'Total', '', '', '', ''],
        colModel: [
                      { name: 'Check_Box', index: 'Check_Box', width: 20, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, sortable: false, formatter: checkboxSelect },
                        { name: 'Party', index: 'Party', align: 'left', width: 150, search: false, formatter: lblPartyChallan },
                        { name: 'PrintName', index: 'PrintName', align: 'left', width: 60, search: false, formatter: lblPrintColour },
                        { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: 80, search: false, formatter: lblPODescription },
                        { name: 'RowName', index: 'RowName', align: 'left', width: 50, search: false, formatter: lblRowName },
                        { name: 'S1', index: 'S1', align: 'center', width: 36, search: false, formatter: lblBalcurrS1 },
                        { name: 'S2', index: 'S2', align: 'center', width: 36, search: false, formatter: lblBalcurrS2 },
                        { name: 'S3', index: 'S3', align: 'center', width: 36, search: false, formatter: lblBalcurrS3 },
                        { name: 'S4', index: 'S4', align: 'center', width: 36, search: false, formatter: lblBalcurrS4 },
                        { name: 'S5', index: 'S5', align: 'center', width: 36, search: false, formatter: lblBalcurrS5 },
                        { name: 'S6', index: 'S6', align: 'center', width: 36, search: false, formatter: lblBalcurrS6 },
                        { name: 'S7', index: 'S7', align: 'center', width: 36, search: false, formatter: lblBalcurrS7 },
                        { name: 'S8', index: 'S8', align: 'center', width: 36, search: false, formatter: lblBalcurrS8 },
                        { name: 'S9', index: 'S9', align: 'center', width: 36, search: false, formatter: lblBalcurrS9 },
                        { name: 'S10', index: 'S10', align: 'center', width: 36, search: false, formatter: lblBalcurrS10 },
                        { name: 'S11', index: 'S11', align: 'center', width: 36, search: false, formatter: lblBalcurrS11 },
                        { name: 'S12', index: 'S12', align: 'center', width: 36, search: false, formatter: lblBalcurrS12 },
                        { name: 'S13', index: 'S13', align: 'center', width: 36, search: false, formatter: lblBalcurrS13 },
                        { name: 'S14', index: 'S14', align: 'center', width: 36, search: false, formatter: lblBalcurrS14 },
                        { name: 'S15', index: 'S15', align: 'center', width: 36, search: false, formatter: lblBalcurrS15 },
                        { name: 'Total', index: 'Total', align: 'center', width: 36, search: false, formatter: lblTotal },
                        { name: 'Style', index: 'Style', align: 'center', width: 36, search: false, hidden: true },
                        { name: 'PrintID', index: 'PrintID', align: 'center', width: 36, search: false, hidden: true },
                        { name: 'PartyId', index: 'PartyId', align: 'center', width: 36, search: false, hidden: true },
                        { name: 'ColourID', index: 'ColourID', align: 'center', width: 36, search: false, hidden: true },


        ],
        //  pager: '#ProductionGridPaging',
        height: 450,
        //  width: "1270",
        multiselect: false,
        rowNum: 2000,
        rowList: [50, 100, 200, 200, 500, 600, 800, 1000, 5000, 10000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: false,
        ignoreCase: true,
        multiSearch: true,
        cmTemplate: { sortable: false },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        gridComplete: function () {

            BindGridHeaderText();
        }
    });

}
function lblPODescription(cellvalue, options, rowObject) {
    var ctrlstring = "<label id='LblPONo-" + options.rowId + "'  class='Grdlabel'>" + rowObject.PONUMBER + "</label>";
    ctrlstring += "<br/><br/><label id='LblDescription-" + options.rowId + "' class='Grdlabel'>" + rowObject.DESCRIPTION + "</label>";
    return ctrlstring;
}
function lblPrintColour(cellvalue, options, rowObject) {
    var ctrlstring = "<label id='LblPrint-" + options.rowId + "'  class='Grdlabel'>" + rowObject.PrintName + "</label>";
    ctrlstring += "<br/><br/><label id='LblColour-" + options.rowId + "' class='Grdlabel'>" + rowObject.ColourName + "</label>";
    return ctrlstring;
}
function lblPartyChallan(cellvalue, options, rowObject) {
    var ctrlstring = "<label id='LblParty-" + options.rowId + "'  class='Grdlabel'>" + rowObject.Party + "</label>";
    ctrlstring += "<br/><br/><label id='LblChallan-" + options.rowId + "' class='Grdlabel'>" + rowObject.Ch_Ord_No + "</label>";
    return ctrlstring;
}
function lblRowName(cellvalue, options, rowObject) {
    var ctrlstring = "<label id='LblBalQtyName1-" + options.rowId + "' class='RowHeading'>Balance</label>";
    ctrlstring += "<br/><br/><label id='LblBalQtyName2-" + options.rowId + "' class='RowHeading'>Current</label>";
    return ctrlstring;
}
function lblBalcurrS1(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty1 != "0" ? "TxtBoxHightlight" : "GrdTextBox");

    var CHideShow = (rowObject.S1 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS1-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S1 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS1-" + options.rowId + "' value=" + rowObject.CQty1 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",1,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();'/>";
    return ctrlstring;
}
function lblBalcurrS2(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty2 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S2 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS2-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S2 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS2-" + options.rowId + "' value=" + rowObject.CQty2 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",2,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS3(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty3 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S3 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS3-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S3 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS3-" + options.rowId + "' value=" + rowObject.CQty3 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",3,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS4(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty4 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S4 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS4-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S4 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS4-" + options.rowId + "' value=" + rowObject.CQty4 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",4,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS5(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty5 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S5 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS5-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S5 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS5-" + options.rowId + "' value=" + rowObject.CQty5 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",5,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS6(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty6 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S6 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS6-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S6 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS6-" + options.rowId + "' value=" + rowObject.CQty6 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",6,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS7(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty7 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S7 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS7-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S7 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS7-" + options.rowId + "' value=" + rowObject.CQty7 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",7,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS8(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty8 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S8 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS8-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S8 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS8-" + options.rowId + "' value=" + rowObject.CQty8 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",8,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS9(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty9 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S9 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS9-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S9 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS9-" + options.rowId + "' value=" + rowObject.CQty9 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",9,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS10(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty10 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S10 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS10-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S10 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS10-" + options.rowId + "' value=" + rowObject.CQty10 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",10,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS11(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty11 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S11 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS11-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S11 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS11-" + options.rowId + "' value=" + rowObject.CQty11 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",11,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS12(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty12 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S12 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS12-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S12 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS12-" + options.rowId + "' value=" + rowObject.CQty12 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",12,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS13(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty13 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S13 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS13-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S13 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS13-" + options.rowId + "' value=" + rowObject.CQty13 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",13,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS14(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty14 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S14 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS14-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S14 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS14-" + options.rowId + "' value=" + rowObject.CQty14 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",14,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblBalcurrS15(cellvalue, options, rowObject) {
    var ClassName = (rowObject.CQty15 != "0" ? "TxtBoxHightlight" : "GrdTextBox");
    var CHideShow = (rowObject.S15 == "0" ? "Hide" : "Show");
    ClassName = ClassName + " " + CHideShow;
    var ctrlstring = "<label id='LblBalQtyS15-" + options.rowId + "' class=" + CHideShow + ">" + rowObject.S15 + "</label>";
    ctrlstring += "<br/><br/><input type='textbox' id='txtCurrQtyS15-" + options.rowId + "' value=" + rowObject.CQty15 + " class='" + ClassName + "' onkeyup='ValidateQty(" + options.rowId + ",15,this.value);' onkeypress='return restrictInput(this, event, integerOnly);' onclick='this.select();' class=" + CHideShow + "/>";
    return ctrlstring;
}
function lblTotal(cellvalue, options, rowObject) {
    var TotalBal = parseInt(rowObject.S1) + parseInt(rowObject.S2) + parseInt(rowObject.S3) + parseInt(rowObject.S4) + parseInt(rowObject.S5) + parseInt(rowObject.S6) + parseInt(rowObject.S7) + parseInt(rowObject.S8) +
        parseInt(rowObject.S9) + parseInt(rowObject.S10) + parseInt(rowObject.S11) + parseInt(rowObject.S12) + parseInt(rowObject.S13) + parseInt(rowObject.S14) + parseInt(rowObject.S15);

    var TotalCurrrQty = parseInt(rowObject.CQty1) + parseInt(rowObject.CQty2) + parseInt(rowObject.CQty3) + parseInt(rowObject.CQty4) + parseInt(rowObject.CQty5) + parseInt(rowObject.CQty6) + parseInt(rowObject.CQty7) + parseInt(rowObject.CQty8) +
      parseInt(rowObject.CQty9) + parseInt(rowObject.CQty10) + parseInt(rowObject.CQty11) + parseInt(rowObject.CQty12) + parseInt(rowObject.CQty13) + parseInt(rowObject.CQty14) + parseInt(rowObject.CQty15);


    var ctrlstring = "<label id='LblTotBalQty-" + options.rowId + "' title=" + TotalBal + ">" + TotalBal + "</label>";
    ctrlstring += "<br/><br/><label id='LblTotCurrQty-" + options.rowId + "'>" + TotalCurrrQty + "</label>";
    return ctrlstring;
}
function ValidateQty(RowNo, ColNo, CurrQty) {
    var BalQty = $("#LblBalQtyS" + ColNo + "-" + RowNo).text();
    if (parseInt(CurrQty) > parseInt(BalQty)) {
        alert('Current Qty can`t be more than Bal Qty. !');
        $("#txtCurrQtyS" + ColNo + "-" + RowNo).val(0);
    }
    else {
        var TotCurrQty = 0;
        for (var C = 1; C <= 15; C++) {
            TotCurrQty += parseInt($("#txtCurrQtyS" + C + "-" + RowNo).val());

        }

        var TotCurrQty = (isNaN(TotCurrQty)) ? 0 : TotCurrQty;
        $("#LblTotCurrQty-" + RowNo).text(TotCurrQty);
        $("#ckselect" + RowNo).attr('checked', true);
    }
}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //alert(e.which)
    if (character == "." && e.which == 46) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40 || e.which == 46) {
        if (character.match(restrictionType) || code == 39) {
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
function SaveRecord() {
    var GridJdata = GetGridData();

    $.ajax({
        type: 'POST',
        url: URL + "/InsertData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert("Record saved Successfully !");
                BindGrid();

            } else {
                alert('Some Error Occured, Please Try Again.');
            }
        }
    });


}
function GetGridData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#ProductionGrid").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var TotQty = $("#LblTotCurrQty-" + CurrRow).text();

        if (parseInt(TotQty) != 0 || $('#ckselect' + CurrRow).is(':checked')) {

            GridJdata[Arrindex] = {

                "OrderNum": $("#LblChallan-" + CurrRow).text()
                , "Style": $('#ProductionGrid').jqGrid('getCell', CurrRow, 'Style')
                , "ColorID": $('#ProductionGrid').jqGrid('getCell', CurrRow, 'ColourID')
                , "s1": ($('#txtCurrQtyS1-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS1-' + CurrRow).val())
                , "s2": ($('#txtCurrQtyS2-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS2-' + CurrRow).val())
                , "s3": ($('#txtCurrQtyS3-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS3-' + CurrRow).val())
                , "s4": ($('#txtCurrQtyS4-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS4-' + CurrRow).val())
                , "s5": ($('#txtCurrQtyS5-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS5-' + CurrRow).val())
                , "s6": ($('#txtCurrQtyS6-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS6-' + CurrRow).val())
                , "s7": ($('#txtCurrQtyS7-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS7-' + CurrRow).val())
                , "s8": ($('#txtCurrQtyS8-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS8-' + CurrRow).val())
                , "s9": ($('#txtCurrQtyS9-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS9-' + CurrRow).val())
                , "s10": ($('#txtCurrQtyS10-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS10-' + CurrRow).val())
                , "s11": ($('#txtCurrQtyS11-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS11-' + CurrRow).val())
                , "s12": ($('#txtCurrQtyS12-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS12-' + CurrRow).val())
                , "s13": ($('#txtCurrQtyS13-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS13-' + CurrRow).val())
                , "s14": ($('#txtCurrQtyS14-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS14-' + CurrRow).val())
                , "s15": ($('#txtCurrQtyS15-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS15-' + CurrRow).val())
                , "Date": $("#HChallanDate").val()
                , "Compcode": $("#HPremises").val()
                , "Line_No": $("#lblLineNo").text()
                , "Hour_No": $("#lblHourNo").text()
                , "PrintID": $('#ProductionGrid').jqGrid('getCell', CurrRow, 'PrintID')
                , "ponumber": $("#LblPONo-" + CurrRow).text()
                , "party": $('#ProductionGrid').jqGrid('getCell', CurrRow, 'PartyId')
                , "DeptId": $("#HDeptId").val()
                , "Desc": $("#LblDescription-" + CurrRow).text()
                , "Key_Number": $("#HKey_Number").val()

            }
            Arrindex += 1;
        }

    }
    return GridJdata;

}
function CheckSession() {
    var JCompCode = $("#HCompcode").val();
    var JLoginName = $("#HLoginname").val();

    return $.ajax(
  {
      type: "GET",
      url: URL + "/CountSession",
      contentType: "application/json; charset=utf-8",
      data: { CompCode: JSON.stringify(JCompCode), LoginName: JSON.stringify(JLoginName) },
      dataType: "json",
      async: false,
      success: function (response) {

          if (response.d == 0) {
              alert("Session Expired.Please Re-Login ...");
          }
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}
function DeleteRecord() {
    var GridJdata = GetGridData();

    $.ajax({
        type: 'POST',
        url: URL + "/DeleteRecord",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert("Record Deleted Sucessfully !");
                BindGrid();
            } else {
                alert('Some Error Occured, Please Try Again.');
            }
        }
    });


}
function GetDelGridData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#ProductionGrid").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var TotQty = $("#LblTotCurrQty-" + CurrRow).text();
        if (parseInt(TotQty) != 0) {

            GridJdata[Arrindex] = {

                "OrderNum": $("#LblChallan-" + CurrRow).text()
                , "Style": $('#ProductionGrid').jqGrid('getCell', CurrRow, 'Style')
                , "ColorID": $('#ProductionGrid').jqGrid('getCell', CurrRow, 'ColourID')
                , "Date": $("#HChallanDate").val()
                , "Compcode": $("#HPremises").val()
                , "Line_No": $("#lblLineNo").text()
                , "Hour_No": $("#lblHourNo").text()
                , "PrintID": $('#ProductionGrid').jqGrid('getCell', CurrRow, 'PrintID')
                , "DeptId": $("#HDeptId").val()


            }
            Arrindex += 1;
        }

    }
    return GridJdata;

}
function BindGridHeaderText() {
    var Key_Number = $("#HKey_Number").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGridHeaderText",
        contentType: "application/json; charset=utf-8",
        data: { Key_Number: JSON.stringify(Key_Number) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                $("#LblS1").text(this.s1);
                $("#LblS2").text(this.s2);
                $("#LblS3").text(this.s3);
                $("#LblS4").text(this.s4);
                $("#LblS5").text(this.s5);
                $("#LblS6").text(this.s6);
                $("#LblS7").text(this.s7);
                $("#LblS8").text(this.s8);
                $("#LblS9").text(this.s9);
                $("#LblS10").text(this.s10);
                $("#LblS11").text(this.s11);
                $("#LblS12").text(this.s12);
                $("#LblS13").text(this.s13);
                $("#LblS14").text(this.s14);
                $("#LblS15").text(this.s15);
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindFabricationAvg() { // Done by Sanjay

    var KeyNo = $("#HKey_Number").val();

    $('#grd_FabricationAVG').jqGrid('GridUnload')
    $("#grd_FabricationAVG").jqGrid({
        url: URL + '/BindFabricationAVG',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNo: KeyNo },
        colNames: ['Item', 'UOM', 'Consumption<br/> on(PCS)', 'AVG', '', '', '', '', '', '', '', ''],
        colModel: [

              { name: 'Item', index: 'Item', align: 'left', width: '420', },
              { name: 'UOM', index: 'UOM', align: 'left', width: '50', },
              { name: 'AVGon', index: 'AVGon', align: 'right', width: '80', },
              { name: 'AVG', index: 'AVG', align: 'left', width: '60', formatter: EditableAVG },

              { name: 'AccId', index: 'AccId', align: 'right', width: '80', hidden: true },
              { name: 'TypeID', index: 'TypeID', align: 'right', width: '80', hidden: true },
              { name: 'SizeID', index: 'SizeID', align: 'right', width: '80', hidden: true },
              { name: 'ColourID', index: 'ColourID', align: 'right', width: '80', hidden: true },
              { name: 'UOMID', index: 'UOMID', align: 'right', width: '80', hidden: true },
              { name: 'Process', index: 'Process', align: 'right', width: '80', hidden: true },
              { name: 'Style_fab_Id', index: 'Style_fab_Id', align: 'right', width: '80', hidden: true },
             { name: 'consumption', index: 'consumption', align: 'right', width: '80', hidden: true },
        ],
        pager: '#grd_FabricationAVGgpaging',
        viewrecords: true,
        height: 300,
        //  width: pageWidth,
        cmTemplate: { sortable: false },
        width: 600,
        rowNum: 1000,
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        loadComplete: function () {
            var idDetails = jQuery("#grd_FabricationAVG").getDataIDs();
            if (idDetails.length > 0)
                OpenDailogFabricationAVG();
            else {
                alert('Please Check BOM')
            }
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
function BindFabricIssueGrid() {   /// Final by sanjay
    var lblPermises = $("#HPremises").val();
    var lblLineNo = $("#lblLineNo").text();
    var lblHourNo = $("#lblHourNo").text();
    var lblDate = $("#HChallanDate").val();

    var HPrintId = $('#HPrint').val();
    var HColorId = $('#HColor').val();
    var HBalQty = $('#HBalQty').val();
    var HStyleId = $('#ProductionGrid').jqGrid('getCell', 1, 'Style');  //Grid
    var HCurrQty = $('#HCurrQty').text();
    var HPoNo = $("#LblPONo-1").text(); //Grid
    var HParty = $('#ProductionGrid').jqGrid('getCell', 1, 'PartyId');   //Grid
    var DeptId = $("#HDeptId").val();
    var Hdesc = $("#LblDescription-1").text(); //Grid
    var HKey_Number = $("#HKey_Number").val();

    $('#grd_FabricIssue').jqGrid('GridUnload')
    $("#grd_FabricIssue").jqGrid({
        url: URL + "/BindFabricIssue",
        mtype: 'POST',
        datatype: 'json',
        //  loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },

        postData: {
            Premisess: lblPermises, LineNO: lblLineNo, Hourno: lblHourNo, Date: lblDate, ColorID: HColorId, PrintID: HPrintId
            , StyleID: HStyleId, PONUMBER: HPoNo, BalQty: HBalQty, CurrentQty: HCurrQty, Party: HParty, DeptId: DeptId, Desc: Hdesc, Key_Number: HKey_Number
        },
        colNames: ['Item', 'UOM', 'Order Qty', 'Prod. Qty Including</br> Current'
            , 'Avg.', 'Total to be Issued</br> As Per Avg', 'Already</br> Issued'
           , 'Balance </br>To Be Issued', ''],
        colModel: [
                        { name: 'Item', index: 'Item', align: 'left', width: 200, search: false },
                        //{ name: 'Fab_Acc_Process', index: 'Fab_Acc_Process', align: 'right', width: 50, search: false },
                        { name: 'UOM_Name', index: 'UOM_Name', align: 'left', width: 30, search: false },
                        { name: 'Edp_Qty', index: 'Edp_Qty', align: 'right', width: 40, search: false },
                        { name: 'Prod_Qty', index: 'Prod_Qty', align: 'right', width: 50, search: false },
                        { name: 'Final_Avg', index: 'Final_Avg', align: 'right', width: 30, search: false },
                        { name: 'Qty_To_Be_Issue', index: 'Qty_To_Be_Issue', align: 'right', width: 50, search: false },
                        { name: 'Issue_Qty', index: 'Issue_Qty', align: 'right', width: 50, search: false },

                       // { name: 'Final_Avg', index: 'Final_Avg', align: 'right', width: 50, search: false },
                      //  { name: 'Fab_Iss_Per_Cut', index: 'Fab_Iss_Per_Cut', align: 'right', width: 80, search: false },
                        { name: 'AbsoluteBal', index: 'AbsoluteBal', align: 'right', width: 50, search: false, formatter: lblBal_to_Issue },
                        { name: 'Bal_to_Issue', index: 'Bal_to_Issue', align: 'right', width: 50, search: false, hidden: true },
        ],
        height: 250,
        pager: '#Pagging',
        height: 290,
        width: 1000,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 200, 500, 1000, 10000],
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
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
        loadComplete: function (data) {

            if (data != null) {
                var CheckValue = 0;
                var CheckedTrue = 1;
                var idDetails = jQuery("#grd_FabricIssue").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {
                    CheckValue = $('#grd_FabricIssue').jqGrid('getCell', idDetails[j], 'Bal_to_Issue');
                    if (parseFloat(CheckValue) > 0) {
                        CheckedTrue = 0;
                        break;
                    }
                }

                if (CheckedTrue == 0) {
                    OpenDailogFabricIssu();
                }
                else {
                    CheckPlandata();
                    if ($("#HChekPlanValid").val() == "0")
                        return;
                    SaveRecord();
                }
            }
        },
    });
}
function lblBal_to_Issue(cellvalue, options, rowObject) {
    var Bal_to_IssueValue = rowObject.Bal_to_Issue;
    return '<label id="LblAbsoluteBalQty' + options.rowId + '">' + (Bal_to_IssueValue > 0 ? '<font color=red>' + cellvalue + '</font>' : '<font color=green>' + cellvalue * (-1) + '</font>') + '</label>';

}
function OpenDailogFabricationAVG() {
    $("#FabricationAVG").dialog({
        width: 635,
        height: 430,
        resizable: false,
        modal: true,
        autoOpen: false,
        closeOnEscape: true,
        //   close: function () { $(this).remove() },
        draggable: true,
        position: ['center', 'center'],
        open: function (event, ui) {
            $('#FabricationAVG').css('overflow', 'hidden');
        }
    });

    $('#FabricationAVG').dialog('open');
    return false;

}
function OpenDailogFabricIssu() {
    $("#FabricIssue").dialog({
        width: 1040,
        height: 440,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center']
    });

    $('#FabricIssue').dialog('open');
    return false;

}
function ValidateFabricationAvg() {
    var idDetails = jQuery("#grd_FabricationAVG").getDataIDs();
    var check = 1;
    for (var j = 1; j < idDetails.length; j++) {
        if ($('#TxtAVG-' + j).val() == '0' || $('#TxtAVG-' + j).val() == '') {
            check = 0;
        }
    }

    if (check == '0') {
        alert('Avg must be greater than 0');
        return false;
    }
    else {
        return true;
    }


}
function SaveFabricationAvg() {
    var GridJdata = GetFabricationAVgdata();
    $.ajax({
        type: 'POST',
        url: URL + "/SaveFabricationAVGData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                $("#HFabricationUniqueID").text(ret);
                if (SvalidationCheck() == false)
                    return;
                var checkvalidate = validationCheck();

                if (checkvalidate == false) {
                    return;
                }
                var CheckStyle = checkStyleID();
                if (CheckStyle == false) {
                    return;
                }
                GetGRidDetail();
                BindFabricIssueGrid();


            }
            else {
                alert('Some Error Occured, Please Try Again.')
                return false;
            }
        }
    });
}
function GetFabricationAVgdata() {
    var MulStyle = "";
    var MulColor = "";
    var MulPrint = "";
    var MulPrint = "";
    var MulPono = "";
    var QstringMulColor = "";
    var QstringMulPrint = "";
    var StylesPrintColor = "";

    var GridJdata = new Array();
    var idDetails = jQuery("#grd_FabricationAVG").getDataIDs();
    var Arrindex = 0;
    var KeyNo = $("#HKey_Number").val();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        if ($('#TxtAVG-' + CurrRow).val() != "" && $('#TxtAVG-' + CurrRow).val() != "0") {
            GridJdata[Arrindex] = {
                "KeyNumber": KeyNo
                    , "AccID": $('#grd_FabricationAVG').jqGrid('getCell', CurrRow, 'AccId')
                    , "TypeID": $('#grd_FabricationAVG').jqGrid('getCell', CurrRow, 'TypeID')
                    , "SizeID": $('#grd_FabricationAVG').jqGrid('getCell', CurrRow, 'SizeID')
                    , "ColorID": $('#grd_FabricationAVG').jqGrid('getCell', CurrRow, 'ColourID')
                    , "UOMID": $('#grd_FabricationAVG').jqGrid('getCell', CurrRow, 'UOMID')
                    , "Process": $('#grd_FabricationAVG').jqGrid('getCell', CurrRow, 'Process')
                    , "Style_fab_Id": $('#grd_FabricationAVG').jqGrid('getCell', CurrRow, 'Style_fab_Id')
                    , "CurrAVG": $('#TxtAVG-' + CurrRow).val()
                    , "CompName": $("#lblCompany").text()
            }
            Arrindex += 1;

        }
    }

    return GridJdata;
}
function GetGRidDetail() {

    var idDetails = jQuery("#ProductionGrid").getDataIDs();
    var TotBalQty = 0;
    var TotCurrQty = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var conrow = i + 1;

        if ($('#LblTotCurrQty-' + conrow).text() != "" && $('#LblTotCurrQty-' + conrow).text() != "0") {

            //  $('#HPrintId').text($('#ProductionGrid').jqGrid('getCell', idDetails[i], 'PRINTID'));
            // $('#HColorId').text($('#ProductionGrid').jqGrid('getCell', idDetails[i], 'ColorID'));
            TotBalQty += parseInt($('#LblTotBalQty-' + conrow).text() == "" ? 0 : $('#LblTotBalQty-' + conrow).text());

            $('#HStyleId').text($('#ProductionGrid').jqGrid('getCell', conrow, 'Style'));
            TotCurrQty += parseInt($('#LblTotCurrQty-' + conrow).text());

            $('#HPoNo').text($('#LblPONo-' + conrow).text());
            $('#HParty').text($('#ProductionGrid').jqGrid('getCell', conrow, 'PartyId'));
            $('#HDesc').text($('#LblDescription-' + conrow).text());
            $('#HKey_Number').text($("#HKey_Number").val());




        }
    }
    $('#HBalQty').val(TotBalQty);
    $('#HCurrQty').text(TotCurrQty);
}
function SvalidationCheck() {
    var idDetails = jQuery("#ProductionGrid").getDataIDs();

    var CurrRow = "";
    for (var i = 0; i < idDetails.length; i++) {
        CurrRow = i + 1;
        var BalQty = $('#LblTotBalQty-' + CurrRow).text();
        var currQty = $('#LblTotCurrQty-' + CurrRow).text();

        if (parseFloat(BalQty) < parseFloat(currQty)) {
            alert('Balance Qty not match.')
            return false;
        }
    }
}
function validationCheck() {
    var CheckGrid = 0;
    var idDetails = jQuery("#ProductionGrid").getDataIDs();
    var CurrRow = "";
    for (var i = 0; i < idDetails.length; i++) {
        CurrRow = i + 1;
        var C1 = ($('#txtCurrQtyS1-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS1-' + CurrRow).val());
        var C2 = ($('#txtCurrQtyS2-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS2-' + CurrRow).val());
        var C3 = ($('#txtCurrQtyS3-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS3-' + CurrRow).val());
        var C4 = ($('#txtCurrQtyS4-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS4-' + CurrRow).val());
        var C5 = ($('#txtCurrQtyS5-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS5-' + CurrRow).val());
        var C6 = ($('#txtCurrQtyS6-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS6-' + CurrRow).val());
        var C7 = ($('#txtCurrQtyS7-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS7-' + CurrRow).val());
        var C8 = ($('#txtCurrQtyS8-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS8-' + CurrRow).val());
        var C9 = ($('#txtCurrQtyS9-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS9-' + CurrRow).val());
        var C10 = ($('#txtCurrQtyS10-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS10-' + CurrRow).val());
        var C11 = ($('#txtCurrQtyS11-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS11-' + CurrRow).val());
        var C12 = ($('#txtCurrQtyS12-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS12-' + CurrRow).val());
        var C13 = ($('#txtCurrQtyS13-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS13-' + CurrRow).val());
        var C14 = ($('#txtCurrQtyS14-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS14-' + CurrRow).val());
        var C15 = ($('#txtCurrQtyS15-' + CurrRow).val() == "" ? "0" : $('#txtCurrQtyS15-' + CurrRow).val());


        if (C1 <= 0 && C2 <= 0 && C3 <= 0 && C4 <= 0 && C5 <= 0 && C6 <= 0 && C7 <= 0 && C8 <= 0 && C9 <= 0 && C10 <= 0 && C11 <= 0 && C12 <= 0 && C13 <= 0 && C14 <= 0 && C15 <= 0)
            CheckGrid = 0;
        else {
            CheckGrid = 1;
            break;
        }
    }
    if (CheckGrid == 0) {
        alert('Order can not be saved,Current Qty must be greater than zero');
        return false;
    }
    else {
        return true;
    }

}
function checkStyleID() {
    var idDetails = jQuery("#ProductionGrid").getDataIDs();
    var checkDuplicateStyle = 1;
    for (var i = 0; i < idDetails.length; i++) {
        var cornRow = i + 1;
        var txtcurrQty = $('#LblTotCurrQty-' + cornRow).text();

        var StyleID1 = $('#ProductionGrid').jqGrid('getCell', idDetails[i], 'Style')
        if (txtcurrQty != "" && txtcurrQty != "0") {
            for (var j = 0; j < idDetails.length; j++) {
                var cornRow2 = j + 1;
                var txtcurrQty1 = $('#LblTotCurrQty-' + cornRow).text();
                if (txtcurrQty1 != "" && txtcurrQty1 != "0") {
                    var StyleID2 = $('#ProductionGrid').jqGrid('getCell', idDetails[j], 'Style')

                    if (StyleID1 != StyleID2) {
                        checkDuplicateStyle = 0;

                    }
                }
            }
        }
    }
    if (checkDuplicateStyle == 0) {
        alert("Only Same Style Number Insert")
        return false;
    }
    else
        return true;
}
function CheckPlandata() {
    if ($("#HDeptId").val() == 5) {
        if ($("#HPremises").val() == "GG236" || $("#HPremises").val() == "GG192" || $("#HPremises").val() == "GG193" || $("#HPremises").val() == "GG411" || $("#HPremises").val() == "GG208" || $("#HPremises").val() == "GG165" || $("#HPremises").val() == "GG506" || $("#HPremises").val() == "GG239" || $("#HPremises").val() == "GG225") {
            var Key_No = '';
            var idDetails = jQuery("#ProductionGrid").getDataIDs();
            for (var i = 0; i < idDetails.length; i++) {
                var cornRow = i + 1;
                var KeyNo = $("#HKey_Number").val();

                if ($('#LblTotCurrQty-' + cornRow).text() != "" && $('#LblTotCurrQty-' + cornRow).text() != "0" && Key_No != KeyNo) {
                    CheckPlan(KeyNo);
                    if ($("#HChekPlanValid").val() == "0") {
                        return;
                    }
                    Key_No = KeyNo;
                }
            }
        }
    }
}
function CheckPlan(KeyNo) {

    $("#HChekPlanValid").val(1);

    var lblPermises = $("#HPremises").val();
    var lblLineNo = $("#lblLineNo").text();
    var lDate = $("#HChallanDate").text();
    var CalQty = 0;
    var idDetails = jQuery("#ProductionGrid").getDataIDs();
    for (var i = 0; i < idDetails.length; i++) {
        var cornRow = i + 1;
        var Key_No = $("#HKey_Number").val();
        if ($('#LblTotCurrQty-' + cornRow).text() != "" && $('#LblTotCurrQty' + cornRow).text() != "0" && Key_No == KeyNo) {
            CalQty += parseFloat($('#LblTotCurrQty-' + cornRow).text());
        }
    }



    return $.ajax(
  {
      type: "GET",
      url: URL + "/CheckPlan",
      contentType: "application/json; charset=utf-8",
      data: { Key_Number: JSON.stringify(KeyNo), Line: JSON.stringify(lblLineNo), Qty: JSON.stringify(CalQty), Pdate: JSON.stringify(lDate), CompCode: JSON.stringify(lblPermises) },
      dataType: "json",
      async: false,
      success: function (response) {
          var planCheck = response.d;
          if (planCheck != "") {
              $("#HChekPlanValid").val(0);
              alert(planCheck);

          }


      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}
function checkboxSelect(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ckselect' + options.rowId + '"  class="check" style="margin-left:0px;" name="ProdCheck" >';
}