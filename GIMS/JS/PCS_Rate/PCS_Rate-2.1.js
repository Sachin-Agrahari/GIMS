var URL = "Default.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {

    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $('#txtdate').datepicker({
        changeMonth: true,
        changeYear: true,
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    var currentTime = new Date();
    // First Date Of the month 
    var startDateFrom = new Date(currentTime.getFullYear(), currentTime.getMonth(), 1);
    // Last Date Of the Month 
    var startDateTo = new Date(currentTime.getFullYear(), currentTime.getMonth() + 1, 0);

    $('#TxtFromDate').datepicker({
        changeMonth: true,
        changeYear: true,
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", startDateFrom);

    $('#TxtToDate').datepicker({
        changeMonth: true,
        changeYear: true,
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");


    $('#txtdate').change(function () {
        BindLineNO();
        BindOpCOde("0", "0", "0");
        BindGrid();
    });

    BindLineNO();
    BindBuyer("", "");

    $("#DvBuyer").igCombo({ text: "", width: 150, });
    $("#DvStyle").igCombo({ text: "", width: 150, });
    $("#DvOperationName").igCombo({ text: "", width: 150, allowCustomValue: true, });
    $("#DvMCHead").igCombo({ text: "", width: 150, allowCustomValue: true, });
    $('#TxtQty').keyup(function () {
        CalculateTotalAmt();
    });
    $('#TxtPrice').keyup(function () {
        CalculateTotalAmt();
    });

    $('#BtnSave').click(function () {

        var LineNo = GetSelectedItemfromDropDown('DvLineNo');
        var Style = GetSelectedItemfromDropDown('DvStyle');
        var Buyer = GetSelectedItemfromDropDown('DvBuyer');
        var OperatorCode = GetSelectedItemfromDropDown('DvOpCodes');

        var OperationName = $("#DvOperationName").igCombo("text");
        var MCHead = $("#DvMCHead").igCombo("text");

        var Qty = $("#TxtQty").val();
        var Price = $("#TxtPrice").val();
        var TotalAmt = $("#TxtTotalAmt").val();
        var Mode = ($('#BtnSave').val() == 'Save' ? 0 : 1);

        BindProductionQty(Mode, OperatorCode);

        if (LineNo == "") {
            alert('Select Line No !');
            return;
        }
        if (Style == "") {
            alert('Select  Style No !');
            return;
        }
        if (Buyer == "") {
            alert('Select  Buyer !');
            return;
        }
        if (OperatorCode == "") {
            alert('Select  Operator !');
            return;
        }

        if (OperationName == "") {
            alert('Select  Operation Name !');
            return;
        }
        if (MCHead == "") {
            alert('Select  M/C Head !');
            return;
        }
        if (Qty == "" || Qty == "0") {
            alert('Enter Qty .!');
            return;
        }
        if (Price == "" || Price == "0") {
            alert('Enter Price .!');
            return;
        }

        if (CheckValidate(Price) == false)
            return;

        $('#LblMsg').text('Are you sure to save Record ? ');

        $("#DvConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            title: 'Save dialog',
            width: 'auto',
            buttons: {
                "Ok": function () {
                    $('#BtnSave').hide();
                    SaveRecord();

                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                },
                "Cancel": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });

    $('#BtnNew').click(function () {
        // location.reload();
        $("#DvLineNo").igCombo("index", -1);
        $("#DvStyle").igCombo("index", -1);
        $("#DvBuyer").igCombo("index", -1);
        $("#DvOpCodes").igCombo("index", -1);

        //$("#DvOperationName").igCombo("index", -1);
        //$("#DvMCHead").igCombo("index", -1);

        $("#DvOperationName").igCombo("comboWrapper").find("div.ui-igcombo-clear").trigger('click');
        $("#DvMCHead").igCombo("comboWrapper").find("div.ui-igcombo-clear").trigger('click');

        $('#TxtQty').val(0);
        $('#TxtPrice').val(0);
        $('#BtnSave').val('Save');
        $('#BtnSave').show();
        $("#DvOpCodes").igCombo('option', 'disabled', false);

    });

    BindOpCOde("0", "0", "0");
    BindGrid();
    $("input[name='ReportType']").change(function () {
        var RepType = $("input[name='ReportType']:checked").val();
        if (RepType == 1) {
            $('#TrMonth').show();
        }
        else {
            $('#TrMonth').hide();
        }

    });
    $('#BtnPrint').click(function () {
        $("input[name='ReportType']").filter("[value='0']").attr("checked", "checked");
        $('#TrMonth').hide();

        $("#DvPrintDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            title: 'Print dialog',
            width: 400,
            buttons: {
                "Print": function () {
                    var RepType = $("input[name='ReportType']:checked").val();
                    var FDate = $('#TxtFromDate').val();
                    var TDate = $('#TxtToDate').val();

                    BindReport(RepType, FDate, TDate);
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                },
                "Cancel": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });

    $(document).delegate("#DvStyle", "igcombodropdownclosed", function (evt, ui) {

        var LineId = GetSelectedItemfromDropDown('DvLineNo');
        //var StyleId = GetSelectedItemfromDropDown('DvStyle');   
        //  var LineId = GetSelectedItemfromDropDown('DvLineNo');
        var Style = GetSelectedItemfromDropDown('DvStyle');
        var BuyerId = GetSelectedItemfromDropDown('DvBuyer');


        BindOpCOde(LineId, Style, BuyerId);
        BindOperation(LineId, Style, BuyerId);
        BindMC(LineId, Style, BuyerId);
        BindProductionQty(0, '');
        $('#TxtQty').val('0');

    });

    $(document).delegate("#DvBuyer", "igcombodropdownclosed", function (evt, ui) {
        BindStyle('', 0,0);

        $('#TxtQty').val('0');
    });

    $(document).delegate("#DvLineNo", "igcombodropdownclosed", function (evt, ui) {
        var LineId = GetSelectedItemfromDropDown('DvLineNo');
        if (LineId != '') {
            // BindStyle(LineId,0);
            BindProductionQty(0, '');
            BindGrid();
        }
        $('#TxtQty').val('0');
    });
    $(document).delegate("#DvOpCodes", "igcombodropdownclosed", function (evt, ui) {
        BindProductionQty(0, '');
        $('#TxtQty').val('0');
    });
    $(document).delegate("#DvOperationName", "igcombodropdownclosed", function (evt, ui) {
        BindProductionQty(0, '');
        $('#TxtQty').val('0');
    });
    $(document).delegate("#DvMCHead", "igcombodropdownclosed", function (evt, ui) {
        BindProductionQty(0, '');
        $('#TxtQty').val('0');
    });
});
function CommonLoad(CompCode, Company, Factory, Username, Compname, UserId, EditRight) {
    $('#HCompcode').val(CompCode);
    $('#HUserName').val(Username);
    $('#HEditPer').val(EditRight);
}
function BindLineNO() {
    var Date = $('#txtdate').val();
    var CompCode = $('#HCompcode').val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindLineNo",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode), Date: JSON.stringify(Date) },
        dataType: "json",
        async: false,
        success: function (response) {

            var sou = response.d;


            $("#DvLineNo").igCombo({
                dataSource: sou,
                width: 150,
                dropDownWidth: 180,
                dropDownHeight: 150,
                textKey: "DataValue",
                valueKey: "DataId",
                virtualization: true,
                //headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",

                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },
                //dropDownClosed: function (evt, ui) {

                //    //var LineId = ui.owner.value();
                //    //BindStyle(LineId);
                //    //BindProductionQty(0, '');
                //    //BindGrid();

                //}
            });

        }
    });
}
function BindStyle(LineId, styleId, Buyer) {

    if (Buyer == "0")
        Buyer = GetSelectedItemfromDropDown('DvBuyer');

    BindApiMultiStyle("DvStyle", "", Buyer, 0, 0, { width: 150, dropDownWidth: 180, dropDownHeight: 150, height: 30, SelectedValue: styleId });

    ////var items = $("#DvStyle").igCombo('selectedItems');

    //////   if (items != null) {
    //////if (items.length > 0)
    ////$("#DvStyle").igCombo("destroy");
    //////  }

    ////var CompCode = $('#HCompcode').val();
    ////var Date = $('#txtdate').val();


    ////$.ajax(
    ////{
    ////    type: "GET",
    ////    url: URL + "/BindStyle",
    ////    contentType: "application/json; charset=utf-8",
    ////    data: { CompCode: JSON.stringify(CompCode), Date: JSON.stringify(Date), LineId: JSON.stringify(LineId) },
    ////    dataType: "json",
    ////    async: false,
    ////    success: function (response) {
    ////        var sou = response.d;

    ////        $("#DvStyle").igCombo({
    ////            dataSource: sou,
    ////            width: 150,
    ////            //height: 28,
    ////            dropDownWidth: 180,
    ////            dropDownHeight: 150,
    ////            textKey: "DataValue",
    ////            valueKey: "DataId",
    ////            virtualization: true,
    ////            //headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
    ////            footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
    ////            filteringType: "local",
    ////            filteringCondition: "contains",
    ////            highlightMatchesMode: "contains",
    ////            placeHolder: "Focus me...",
    ////            dropDownOrientation: "bottom",
    ////            multiSelection: {
    ////                enabled: false,
    ////                showCheckboxes: false,
    ////            },

    ////        });
    ////    }
    ////});
}
function BindBuyer(LineId, Style) {
    var CompCode = $('#HCompcode').val();
    var Date = $('#txtdate').val();

    //var items = $("#DvBuyer").igCombo('items');

    CompCode = "";
    Date = "";
    LineId = "";
    Style = "";

    //if (items != null) {
    //    if (items.length > 0)
    //        $("#DvBuyer").igCombo("destroy");
    //}

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode), Date: JSON.stringify(Date), LineId: JSON.stringify(LineId), Style: JSON.stringify(Style) },
        dataType: "json",
        async: false,
        success: function (response) {

            var sou = response.d;
            $("#DvBuyer").igCombo({
                dataSource: sou,
                width: 150,
                //height: 28,
                dropDownWidth: 180,
                dropDownHeight: 150,
                textKey: "DataValue",
                valueKey: "DataId",
                virtualization: true,
                //headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",

                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },
                //dropDownClosed: function (evt, ui) {
                //    var BuyerId = ui.owner.value();
                //    BindOpCOde(LineId, Style, BuyerId);
                //    BindOperation(LineId, Style, BuyerId);
                //    BindMC(LineId, Style, BuyerId);
                //}
            });

        }
    });
}
function BindOpCOde(LineId, Style, Buyer) {
    var CompCode = $('#HCompcode').val();
    var Date = $('#txtdate').val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindOperator",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode), Date: JSON.stringify(Date), LineId: JSON.stringify(LineId), Style: JSON.stringify(Style), Buyer: JSON.stringify(Buyer) },
        dataType: "json",
        async: false,
        success: function (response) {

            var sou = response.d;

            var DDLCtrl = "DvOpCodes";

            $("#" + DDLCtrl).igCombo({
                dataSource: sou,
                width: 150,

                dropDownWidth: 240,
                dropDownHeight: 150,
                textKey: "DataValue",
                valueKey: "DataId",
                virtualization: true,
                //  headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                //itemTemplate: "<div>${DataValue} ( ${DataId} )</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },
            });

        }
    });
}
function BindOperation(LineId, Style, Buyer) {
    var CompCode = $('#HCompcode').val();
    var Date = $('#txtdate').val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindOperation",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode), Date: JSON.stringify(Date), LineId: JSON.stringify(LineId), Style: JSON.stringify(Style), Buyer: JSON.stringify(Buyer) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;

            var DDLCtrl = "DvOperationName";
            $("#" + DDLCtrl).igCombo("destroy");

            $("#" + DDLCtrl).igCombo({
                dataSource: sou,
                width: 150,

                dropDownWidth: 240,
                dropDownHeight: 150,
                textKey: "DataValue",
                valueKey: "DataId",
                virtualization: true,
                //  headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                //   itemTemplate: "<div>${DataValue} (${DataId})</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                allowCustomValue: true,
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },
            });

        }
    });
}
function BindMC(LineId, Style, Buyer) {
    var CompCode = $('#HCompcode').val();
    var Date = $('#txtdate').val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMC",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode), Date: JSON.stringify(Date), LineId: JSON.stringify(LineId), Style: JSON.stringify(Style), Buyer: JSON.stringify(Buyer) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;

            var DDLCtrl = "DvMCHead";
            $("#" + DDLCtrl).igCombo("destroy");

            $("#" + DDLCtrl).igCombo({
                dataSource: sou,
                width: 150,

                dropDownWidth: 240,
                dropDownHeight: 150,
                textKey: "DataValue",
                valueKey: "DataId",
                virtualization: true,
                //  headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                //   itemTemplate: "<div>${DataValue} (${DataId})</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                allowCustomValue: true,
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },
            });

        }
    });
}
function CheckedAllItems(Ctrl, CtrlDDL) {
    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}
function CalculateTotalAmt() {
    var Qty = parseFloat($('#TxtQty').val().trim() == '' ? '0' : $('#TxtQty').val());
    var Price = parseFloat($('#TxtPrice').val().trim() == '' ? '0' : $('#TxtPrice').val());

    var TotalAmt = Qty * Price;
    $('#TxtTotalAmt').val(TotalAmt.toFixed(3));
}
function SaveRecord() {

    var Compcode = $("#HCompcode").val();
    var Username = $('#HUserName').val();
    var Date = $("#txtdate").val();
    var LineNo = GetSelectedItemfromDropDown('DvLineNo');
    var Style = GetSelectedItemfromDropDown('DvStyle');
    var Buyer = GetSelectedItemfromDropDown('DvBuyer');
    var OperatorCode = GetSelectedItemfromDropDown('DvOpCodes');
    // var OperationName = GetSelectedItemfromDropDown('DvOperationName');
    // var MCHead = GetSelectedItemfromDropDown('DvMCHead');

    var OperationName = $("#DvOperationName").igCombo("text");
    var MCHead = $("#DvMCHead").igCombo("text");

    var Qty = $("#TxtQty").val();
    var Price = $("#TxtPrice").val();
    var TotalAmt = $("#TxtTotalAmt").val();
    var Mode = ($('#BtnSave').val() == 'Save' ? 0 : 1);

    var OldOperator_Code = $("#HOldOperator_Code").val();
    var OldMCHead = $("#HMCHead").val();
    var OldOperation_Name = $("#HOldOperation_Name").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Compcode:" + JSON.stringify(Compcode) + ",Date:" + JSON.stringify(Date) + ",LineNo:" + JSON.stringify(LineNo) + ",Style:" + JSON.stringify(Style)
             + ",Buyer:" + JSON.stringify(Buyer) + ",OperatorCode:" + JSON.stringify(OperatorCode) + ",OperationName:" + JSON.stringify(OperationName)
             + ",MCHead:" + JSON.stringify(MCHead) + ",Qty:" + JSON.stringify(Qty) + ",Price:" + JSON.stringify(Price) + ",TotalAmt:" + JSON.stringify(TotalAmt) +
             ",Mode:" + JSON.stringify(Mode) + ",Username:" + JSON.stringify(Username) +
             ",OldOperatorCode:" + JSON.stringify(OldOperator_Code) + ",OldOperationName:" + JSON.stringify(OldOperation_Name) + ",OldMCHead:" + JSON.stringify(OldMCHead) +
            "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var RetArr = response.d;
            var Retcheck = RetArr.split('#');
            if (parseInt(Retcheck[1]) == 1) {
                alert('Duplicate Record Found ! Please Check ..');
                $('#BtnSave').show();
                return;
            }

            if (parseInt(Retcheck[0]) > 0) {
                RefreshControl();
                alert('Record saved successfully !');
                BindGrid();

            }
            else {
                alert('Something going wrong  !');
                $('#BtnSave').show();
            }

        },
        error: function (textStatus, errorThrown) {
            alert('Something going wrong  !');
        }

    });
}
function BindGrid() {

    var Compcode = $("#HCompcode").val();
    var Date = $("#txtdate").val();
    var LineNo = GetSelectedItemfromDropDown('DvLineNo');
    var Style = GetSelectedItemfromDropDown('DvStyle');
    var Buyer = GetSelectedItemfromDropDown('DvBuyer');
    var OperatorCode = GetSelectedItemfromDropDown('DvOpCodes');
    var OperationName = GetSelectedItemfromDropDown('DvOperationName');
    var MCHead = GetSelectedItemfromDropDown('DvMCHead');
    var Qty = $("#TxtQty").val();
    var Price = $("#TxtPrice").val();
    var TotalAmt = $("#TxtTotalAmt").val();

    $('#TblGrid').jqGrid('GridUnload');
    $("#TblGrid").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: Compcode, Date: Date, LineNo: LineNo, Style: Style, Buyer: Buyer, OperatorCode: OperatorCode, OperationName: OperationName
           , MCHead: MCHead
        },

        colNames: ['Date', 'Line No', 'Style', 'Buyer', 'Code', 'Name', 'Operation', 'M/C Head', 'Qty', 'Price', 'Total Amt.', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Prod_Date', index: 'Prod_Date', align: 'Left', width: 100 },
                    { name: 'lineNo', index: 'lineNo', align: 'left', width: 60, },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 120, },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 120 },
                    { name: 'Operator_Code', index: 'Operator_Code', align: 'left', width: 120 },
                    { name: 'Empl_name', index: 'Empl_name', align: 'left', width: 120 },
                    { name: 'Operation_Name', index: 'Operation_Name', align: 'left', width: 120 },
                    { name: 'MCHead', index: 'MCHead', align: 'left', width: 40, },
                    { name: 'Qty', index: 'Qty', align: 'right', width: 40 },
                    { name: 'Price', index: 'Price', align: 'right', width: 40 },
                    { name: 'Total_Amt', index: 'Total_Amt', align: 'right', width: 40 },
                    { name: 'LineId', index: 'LineId', align: 'right', width: 1, hidden: true },
                    { name: 'StyleId', index: 'StyleId', align: 'right', width: 1, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'right', width: 1, hidden: true },
                    { name: 'Valid', index: 'Valid', align: 'right', width: 1, hidden: true },
                    { name: 'OldOperator_Code', index: 'OldOperator_Code', align: 'right', width: 1, hidden: true },
                    { name: 'OldMCHead', index: 'OldMCHead', align: 'right', width: 1, hidden: true },
                    { name: 'OldOperation_Name', index: 'OldOperation_Name', align: 'right', width: 1, hidden: true },
        ],
        pager: '#TblGridpaging',
        height: 350,
        width: 1050,
        rowNum: 20000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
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
        onSelectRow: function (ids) {
            var EditRight = $('#HEditPer').val();
            var Valid = $('#TblGrid').jqGrid('getCell', ids, 'Valid');
            if (EditRight == 1 || Valid == 1)
                ReSelectToUpdateIssue(ids);
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;
        }
    });

}
function ReSelectToUpdateIssue(CurrRow) {
    $('#HMode').val(1);
    $('#BtnSave').show();
    var LineId = $('#TblGrid').jqGrid('getCell', CurrRow, 'LineId');
    var StyleId = $('#TblGrid').jqGrid('getCell', CurrRow, 'StyleId');
    var BuyerId = $('#TblGrid').jqGrid('getCell', CurrRow, 'BuyerId');
    var Operator_Code = $('#TblGrid').jqGrid('getCell', CurrRow, 'Operator_Code');
    var Operation_Name = $('#TblGrid').jqGrid('getCell', CurrRow, 'Operation_Name');
    var MCHead = $('#TblGrid').jqGrid('getCell', CurrRow, 'MCHead');
    var Qty = $('#TblGrid').jqGrid('getCell', CurrRow, 'Qty');
    var Price = $('#TblGrid').jqGrid('getCell', CurrRow, 'Price');
    var Total_Amt = $('#TblGrid').jqGrid('getCell', CurrRow, 'Total_Amt');




    BindBuyer(LineId, StyleId);
    BindOperation(LineId, StyleId, BuyerId);
    BindMC(LineId, StyleId, BuyerId);
    setTimeout(function () {


        $("#DvLineNo").igCombo('value', LineId);
        BindStyle('', StyleId, BuyerId);
        //$("#DvStyle").igCombo('value', StyleId);
        $("#DvBuyer").igCombo('value', BuyerId);
        $("#DvOpCodes").igCombo('value', Operator_Code);
        $("#DvOperationName").igCombo('value', Operation_Name);
        $("#DvMCHead").igCombo('value', MCHead);

        $("#HOldOperator_Code").val(Operator_Code);
        $("#HOldOperation_Name").val(Operation_Name);
        $("#HMCHead").val(MCHead);

        $('#TxtQty').val(Qty);
        $('#TxtPrice').val(Price);
        $('#TxtTotalAmt').val(Total_Amt);
        $('#BtnSave').val('Update');
        $("#DvOpCodes").igCombo('option', 'disabled', true);
        BindProductionQty(1, Operator_Code);

    }, 500);
}
function GetSelectedItemfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            if (Dropdown == "DvStyle") {
                checkedItems += items[index].data.DataID + ",";
                checkedText += items[index].data.DataValue.trim() + ",";
            }
            else {
                checkedItems += items[index].data.DataId + ",";
                checkedText += items[index].data.DataValue.trim() + ",";
            }
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    var n = checkedItems.lastIndexOf(",");
    return checkedItems.slice(0, n);

}
function BindReport(RepType, FDate, TDate) {
    var Date = $('#txtdate').val();
    var CompCode = $('#HCompcode').val();
    var LineNo = "", Style = 0, Buyer = 0, OperatorCode = "", OperationName = "", MCHead = "";
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            CompCode: JSON.stringify(CompCode), Date: JSON.stringify(Date), LineNo: JSON.stringify(LineNo),
            Style: JSON.stringify(Style), Buyer: JSON.stringify(Buyer), OperatorCode: JSON.stringify(OperatorCode)
            , OperationName: JSON.stringify(OperationName), MCHead: JSON.stringify(MCHead)
            , RepType: JSON.stringify(RepType), FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $('#DVReport').html('');
            $('#DVReport').append(sou);

            PrintSummary(RepType);


        }
    });
}
function PrintSummary(RepType) {

    var PrintOriantation = " @media print{@page {size: landscape}}";

    var FileName = 'PCS Rate';
    if (RepType == 0) {
        FileName = 'Daily_Basis_Report';
        // PrintOriantation = "size: landscape;";
        PrintOriantation = " @media print{@page {size: landscape}}";
    }
    else {
        FileName = 'Month_Wise_Report';
        // PrintOriantation = "size: landscape;";
        PrintOriantation = " @media print{@page {size: portrait}}";
    }

    var panel = document.getElementById("DVReport");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    //  printWindow.document.write(' <style> @page    {   size:  auto;  margin: 0mm 2mm 0mm 10mm; ' + PrintOriantation + ' } ');
    printWindow.document.write(' <style  type = "text/css"> ');

    // printWindow.document.write(' @page { size: 2in 3in landscape; }');

    //printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
    //printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
    //printWindow.document.write('.btnNew {');
    //printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
    //printWindow.document.write('color: #FFFFFF;');
    //printWindow.document.write('text-align: center;');
    //printWindow.document.write('width: 75px;');
    //printWindow.document.write('height: 25px; cursor: pointer;');
    //printWindow.document.write(' background: url(/images/btn1.png);');
    //printWindow.document.write('}');
    //printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');

    printWindow.document.write(' ' + PrintOriantation + '');
    printWindow.document.write('</style><title>' + FileName + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 300);
    //setTimeout(function () {
    //    printWindow.close();
    //}, 300);

    return false;
}
function BindProductionQty(Mode, OperatorCode) {
    var Date = $('#txtdate').val();
    var CompCode = $('#HCompcode').val();

    var LineNo = GetSelectedItemfromDropDown('DvLineNo');
    var Style = 0, Buyer = 0;
    Style = GetSelectedItemfromDropDown('DvStyle');
    Buyer = GetSelectedItemfromDropDown('DvBuyer');

    OperatorCode = GetSelectedItemfromDropDown('DvOpCodes');
    var OperationName = GetSelectedItemfromDropDown('DvOperationName');
    var MCHead = GetSelectedItemfromDropDown('DvMCHead');

    $('#LblQty').text(0);
    $('#HTotalStyleQty').val(0);

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetQty",
        contentType: "application/json; charset=utf-8",
        data: {
            CompCode: JSON.stringify(CompCode), Date: JSON.stringify(Date), LineNo: JSON.stringify(LineNo),
            Style: JSON.stringify(Style), Buyer: JSON.stringify(Buyer), OperatorCode: JSON.stringify(OperatorCode)
            , OperationName: JSON.stringify(OperationName), MCHead: JSON.stringify(MCHead), Mode: JSON.stringify(Mode)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = (response.d).split('#');
            var ProdTot = sou[0];
            var StyleWiseTot = sou[1];
            $('#LblQty').text(0);
            $('#HTotalStyleQty').val(0);
            var CurrQty = $('#TxtQty').val();

            $('#HTotalStyleQty').val(StyleWiseTot);
            $('#LblQty').text(ProdTot);




        }
    });
}
function CheckValidate(CurrValue) {
    var Mode = $('#HMode').val();

    var CurrQty = parseFloat($('#TxtQty').val().trim() == '' ? '0' : $('#TxtQty').val());

    var IssuedQty = parseFloat($('#HTotalStyleQty').val() == '' ? '0' : $('#HTotalStyleQty').val());
    var ProdQty = parseFloat($('#LblQty').text() == '' ? '0' : $('#LblQty').text());
    IssuedQty += CurrQty;

    var BalanceQty = ProdQty - IssuedQty;
    if (parseFloat(BalanceQty) < 0) {
        alert('Can not enter More than Production Qty..');
        $('#TxtQty').val('0');
        return false;
    }
}
function RefreshControl() {

    $("#DvLineNo").igCombo("deselectAll");
    $("#DvStyle").igCombo("deselectAll");
    $("#DvBuyer").igCombo("deselectAll");
    $("#DvOpCodes").igCombo("deselectAll");
    $("#DvOperationName").igCombo("deselectAll");
    $("#DvMCHead").igCombo("deselectAll");
    $("#DvOperationName").igCombo("text", '');
    $("#DvMCHead").igCombo("text", '');

    $('#TxtQty').val('0');
    $('#TxtPrice').val('0');
    $('#TxtTotalAmt').val('0');
    $('#LblQty').text('0');
}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if (character == '.')
    //  return false;

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //var count = (myfield.value.toString().match(/./g) || []).length;
    //if (count > 1 && character == '.')
    //    return false;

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