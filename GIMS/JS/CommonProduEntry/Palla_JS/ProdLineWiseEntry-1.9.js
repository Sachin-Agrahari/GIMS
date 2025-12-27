var URL = "ProductionEntry_StyleWiseNw.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var STYLE_Number = "";
var Holdstyle = "";
//|Global Variable.....................|.......................|
$(document).ready(function () {


    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
    BindGrid();

    $("#btnSave").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        if ($("#HdeptId").val() != 5) {
            InserData()
        }
        else {
            if ($("#lblPermises").text() == "GG236" && $("#HdeptId").val() == 5) {
                BindFabricationAvg();

            }
            else {

                GetGRidDetail();

                BindFabricIssueGrid();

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


            }
        }

    });
    $("#btnView").click(function () {

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
    });
    $("#TxtStyleWiseSearch").blur(function () {
        BindGrid()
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
function OnloadQueryString(lbl_Permises, lbl_Lineno, lbl_Hourno, lbl_Date, Type, Department, LblCompName, LblAddress, StyleID, DeptId, Key_number) {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $("#lbltype").text(Type);
    $("#lblPermises").text(lbl_Permises);
    $("#lblLineNo").text(lbl_Lineno);
    $("#lblHourNo").text(lbl_Hourno);
    $("#lblDate").text(lbl_Date);
    $("#lblDepartment").text(Department);
    $("#lblCompany").text(LblCompName);
    $("#lbladdress").text(LblAddress);
    $("#lblStyleId").text(StyleID);
    $("#HdeptId").val(DeptId);
    $("#HQKey_Number").val(Key_number);

}
function BindGrid() {

    var lblPermises = $("#lblPermises").text();
    var lblLineNo = $("#lblLineNo").text();
    var lblHourNo = $("#lblHourNo").text();
    var lblDate = $("#lblDate").text();
    var lblDepartment = $("#lblDepartment").text();
    var SearchStyle = $("#TxtStyleWiseSearch").val();
    var StyleId = $("#lblStyleId").text();
    var DeptId = $("#HdeptId").val();
    var Key_number = $("#HQKey_Number").val();
    $('#JQGridProductionEntry').jqGrid('GridUnload')
    $("#JQGridProductionEntry").jqGrid({
        url: URL + "/BindmainGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Premisess: lblPermises, Date: lblDate, Department: lblDepartment, LineNO: lblLineNo, Hourno: lblHourNo, CustomStyle: SearchStyle, Style: StyleId, DeptId: DeptId, Key_number: Key_number },
        colNames: ['Buyer Name', 'Style', 'Po Number', 'Party Name', 'Color', 'Print', 'Description', 'Plan Qty', 'Order Qty', 'Pre Rec</br>Qty', 'Current Rec </br> Qty', 'Bal Qty', 'Current Qty', '', '', '', '', '', ''],
        colModel: [
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 60 },
                        { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 100 },
                        { name: 'PONUMBER', index: 'PONUMBER', align: 'left', width: 60 },
                        { name: 'partyName', index: 'partyName', align: 'left', width: 140 },
                        { name: 'Color', index: 'Color', align: 'left', width: 60 },
                        { name: 'PRINT', index: 'PRINT', align: 'center', width: 60 },
                        { name: 'DESS', index: 'DESS', align: 'center', width: 60 },
                        { name: 'PLAnQty', index: 'PLAnQty', align: 'right', width: 45 },
                        { name: 'Orderqty', index: 'Orderqty', align: 'right', width: 50 },
                        { name: 'RecQty', index: 'RecQty', align: 'right', width: 45 },
                        { name: 'CQty', index: 'CQty', align: 'right', width: 60 },
                        { name: 'BalQty', index: 'BalQty', align: 'right', width: 50, formatter: LinkBalQty },
                        { name: 'CQty', index: 'CQty', align: 'right', width: 60, formatter: EdittxtCurrQty },
                        //HiddenField
                        { name: 'StyleID', index: 'StyleID', align: 'left', hidden: true },
                        { name: 'party', index: 'party', align: 'left', width: 1, hidden: true },
                        { name: 'ColorID', index: 'ColorID', align: 'left', width: 1, hidden: true },
                        { name: 'PRINTID', index: 'PRINTID', align: 'left', hidden: true, },
                        { name: 'KEY_NUMBER', index: 'KEY_NUMBER', align: 'left', hidden: true, },
                        { name: 'IncCnt', index: 'IncCnt', align: 'left', hidden: true, },
        ],
        pager: '#Pagging',
        height: 250,
        height: 450,
        width: 1100,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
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

        }
    });

}
function LinkBalQty(cellvalue, options, rowObject) {
    return '<label id="lblblQty' + options.rowId + '">' + cellvalue + '</label> ';
}
function EdittxtCurrQty(cellvalue, options, rowObject) {
    if (rowObject.IncCnt > 0)
        return ' <input type="text" id="txtcurrQty' + options.rowId + '" value="' + cellvalue + '" disabled="disabled" onkeypress="return restrictInput(this, event, integerOnly);" style="width:55px;text-align:right" min="0" max="80" intOnly="true" onblur="myFunction(' + options.rowId + ',' + cellvalue + ', this);"  onclick="this.select();"/>';
    else
        return ' <input type="text" id="txtcurrQty' + options.rowId + '" value="' + cellvalue + '" onkeypress="return restrictInput(this, event, integerOnly);" style="width:55px;text-align:right" min="0" max="80" intOnly="true" onblur="myFunction(' + options.rowId + ',' + cellvalue + ', this);"   onclick="this.select();"/>';
}
function myFunction(RowId, OldValue, CurrTextBox) {

    var idDetails = jQuery("#JQGridProductionEntry").getDataIDs();
    var findBalQty = $('#lblblQty' + RowId).text()
    var CurrQty = $('#txtcurrQty' + RowId).val();

    if (parseFloat(CurrQty) > parseFloat(findBalQty)) {
        alert("Current Qty can not greater than Balance Qty")
        $('#txtcurrQty' + RowId).val(0)
    }

    if (STYLE_Number == "" && CurrQty != "0") {
        STYLE_Number = $('#JQGridProductionEntry').jqGrid("getCell", RowId, 'STYLENO');
        Holdstyle = STYLE_Number;
    }
    else if (STYLE_Number != $('#JQGridProductionEntry').jqGrid("getCell", RowId, 'STYLENO')) {
        $('#txtcurrQty' + RowId).val(0);
    }
    else {
        STYLE_Number = Holdstyle;
        Holdstyle = "";
    }
    //  $("#lblCompareStyle").text(STYLENO)
}
function InserData() {


    //if ($("#lblPermises").text() == "GG192" || $("#lblPermises").text() == "GG193" || $("#lblPermises").text() == "GG411" || $("#lblPermises").text() == "GG165" || $("#lblPermises").text() == "GG506" || $("#lblPermises").text() == "GG239") {
    if ($("#HdeptId").val() == 5) {
        if ($("#lblPermises").text() == "GG236" || $("#lblPermises").text() == "GG192" || $("#lblPermises").text() == "GG193" || $("#lblPermises").text() == "GG411" || $("#lblPermises").text() == "GG208" || $("#lblPermises").text() == "GG165" || $("#lblPermises").text() == "GG506" || $("#lblPermises").text() == "GG239" || $("#lblPermises").text() == "GG225") {
            var Key_No = '';
            var idDetails = jQuery("#JQGridProductionEntry").getDataIDs();
            for (var i = 0; i < idDetails.length; i++) {
                var cornRow = i + 1;
                var KeyNo = $('#JQGridProductionEntry').jqGrid('getCell', cornRow, 'KEY_NUMBER');
                if ($('#txtcurrQty' + cornRow).val() != "" && $('#txtcurrQty' + cornRow).val() != "0" && Key_No != KeyNo) {
                    CheckPlan(KeyNo);
                    if ($("#HChekPlanValid").val() == "0") {
                        return;
                    }
                    Key_No = KeyNo;
                }
            }
        }
    }
    //  }

    var DeptId = $("#HdeptId").val();
    var lblPermises = $("#lblPermises").text();
    var lblLineNo = $("#lblLineNo").text();
    var lblHourNo = $("#lblHourNo").text();
    var lblDate = $("#lblDate").text();
    var FabAvgUniqId = $("#HFabricationUniqueID").text();
    var GridJdata = FindValueGrid();
    $.ajax({
        type: 'POST',
        url: URL + "/InsertGridData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) +
                 ",Premises:" + JSON.stringify(lblPermises) + ",LineNO:" + JSON.stringify(lblLineNo) +
                 ",Hour:" + JSON.stringify(lblHourNo) + ",Date:" + JSON.stringify(lblDate) + ",FabAvgUniqID:" + JSON.stringify(FabAvgUniqId) + ",DepTid:" + JSON.stringify(DeptId) +
                 " }",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert('Data Submitted Successfully.');
                OpenLink();
                self.close();

            }
            else {
                alert('Some Error Occured, Please Try Again.')
                return false;
            }
        }
    });
}
function FindValueGrid() {

    var MulStyle = "";
    var MulColor = "";
    var MulPrint = "";
    var MulPrint = "";
    var MulPono = "";
    var QstringMulColor = "";
    var QstringMulPrint = "";
    var StylesPrintColor = "";

    var GridJdata = new Array();
    var idDetails = jQuery("#JQGridProductionEntry").getDataIDs();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        if ($('#txtcurrQty' + CurrRow).val() != "" && $('#txtcurrQty' + CurrRow).val() != "0") {

            GridJdata[Arrindex] = {
                "StyleID": $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'StyleID')
                  , "BalQty": $('#lblblQty' + CurrRow).text()
                  , "ColorID": $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'ColorID')
                  , "PrintID": $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'PRINTID')
                  , "Party": $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'party')
                  , "PONUMBER": $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'PONUMBER')
                  , "CurrentQty": ($('#txtcurrQty' + CurrRow).val() == "" ? "0" : $('#txtcurrQty' + CurrRow).val())
                  , "DESS": $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'DESS')
                  , "KEY_NUMBER": $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'KEY_NUMBER')
            }

            Arrindex += 1;
            if ($('#txtcurrQty' + CurrRow).val() != "" && $('#txtcurrQty' + CurrRow).val() != "0") {
                MulStyle += $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'StyleID') + ",";
                MulColor += $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'ColorID') + ",";
                MulPrint += $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'PRINTID') + ",";
                MulPono += $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'PONUMBER') + ",";
                QstringMulColor = $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'ColorID');
                QstringMulPrint = $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'PRINTID');
                $('#HKey_Number').text($('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'KEY_NUMBER'));
                $('#HDesc').text($('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'DESS'));
                StylesPrintColor += $('#JQGridProductionEntry').jqGrid('getCell', CurrRow, 'StyleID') + "/" + (QstringMulPrint == "" ? 0 : QstringMulPrint) + "/" + (QstringMulColor == "" ? 0 : QstringMulColor) + ",";
            }
        }
    }

    $("#lblStyelID").text(MulStyle);
    $("#lblColor").text(MulColor);
    $("#lblPrint").text(MulPrint);
    $("#lblStylesPrintColor").text(StylesPrintColor);
    $("#lblpono").text(MulPono);
    return GridJdata;
}
function validationCheck() {
    var CheckGrid = 0;
    var idDetails = jQuery("#JQGridProductionEntry").getDataIDs();
    var CurrRow = "";
    for (var i = 0; i < idDetails.length; i++) {
        CurrRow = i + 1;

        var txtcurrQty = $('#txtcurrQty' + CurrRow).val();
        if (txtcurrQty <= 0)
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
function SvalidationCheck() {

    var idDetails = jQuery("#JQGridProductionEntry").getDataIDs();
    var CurrRow = "";
    for (var i = 0; i < idDetails.length; i++) {
        CurrRow = i + 1;
        var BalQty = $('#lblblQty' + CurrRow).text();
        var CQty = $('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'CQty')
        var txtcurrQty = $('#txtcurrQty' + CurrRow).val();

        if (parseFloat(BalQty) + parseFloat(CQty == "" ? 0 : CQty) < parseFloat(txtcurrQty)) {
            alert('Balance Qty not match.')
            return false;

        }
    }
}
function OpenLink() {

    //var Department = $("#lblDepartment").text();
    //var MulStyle = $("#lblStyelID").text();
    //var MulColor = $("#lblColor").text();
    //var MulPrint = $("#lblPrint").text();
    //var StylesPrintColor = $("#lblStylesPrintColor").text()
    //var MulPono = $("#lblpono").text();
    //var Desc = $("#HDesc").text();

    var ColorID = $('#JQGridProductionEntry').jqGrid("getCell", 1, 'ColorID');
    var PRINTID = $('#JQGridProductionEntry').jqGrid("getCell", 1, 'PRINTID');

    var lblDate = $("#lblDate").text();
    var Key_number = $("#HQKey_Number").val();
    var lblPermises = $("#lblPermises").text();
    var lblLineNo = $("#lblLineNo").text();
    var lblHourNo = $("#lblHourNo").text();
    var DeptId = $("#HdeptId").val();
  
    //var url = "/Production_New/View/Palla/LineWise/ProductionReceivingLineWiseDetail.aspx?Dept_Id=" + DeptId + "&Key_Number=" + Key_number + "&Print=" + PRINTID + "&Color=" + ColorID + "&LineNO=" + lblLineNo + "&Hour=" + lblHourNo + "&Premises=" + lblPermises + "&ChOrdDate=" + lblDate + "";
        var url = "/Production_New/View/Palla/LineWise/ProductionReceivingLineWiseDetail.aspx?Dept_Id=" + DeptId + "&Key_Number=" + Key_number + "&Print=" + PRINTID + "&Color=" + ColorID + "&LineNO=" + lblLineNo + "&Hour=" + lblHourNo + "&Premises=" + lblPermises + "&ChOrdDate=" + lblDate + "";

    $dialog = $('<div></div>')
              .html('<iframe style="border: 0px; " src="' + url + '" width="100%" height="100%"></iframe>')
              .dialog({
                  autoOpen: false,
                  modal: true,
                  //show: 'blind',
                  hide: 'blind',
                  show: 'highlight',
                  hide: 'scale',
                  minHeight: 500,
                  height: 500,
                  width: 1100,
                  title: "Size Wise Production Entry",

              });

  //  $dialog.dialog("open").prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");


    window.open(url, 'popup_window32ippedDetails', 'width=1050,height=650,left=150,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

}
function CheckSession() {

    return $.ajax(
  {
      type: "GET",
      url: URL + "/CountSession",
      contentType: "application/json; charset=utf-8",
      data: {},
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
function CheckPlan(KeyNo) {

    $("#HChekPlanValid").val(1);

    var lblPermises = $("#lblPermises").text();
    var lblLineNo = $("#lblLineNo").text();
    var lDate = $("#lblDate").text();
    var CalQty = 0;
    var idDetails = jQuery("#JQGridProductionEntry").getDataIDs();
    for (var i = 0; i < idDetails.length; i++) {
        var cornRow = i + 1;
        var Key_No = $('#JQGridProductionEntry').jqGrid('getCell', cornRow, 'KEY_NUMBER');
        if ($('#txtcurrQty' + cornRow).val() != "" && $('#txtcurrQty' + cornRow).val() != "0" && Key_No == KeyNo) {
            CalQty += parseFloat($('#txtcurrQty' + cornRow).val());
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
function BindFabricIssueGrid() {


    var lblPermises = $("#lblPermises").text();
    var lblLineNo = $("#lblLineNo").text();
    var lblHourNo = $("#lblHourNo").text();
    var lblDate = $("#lblDate").text();

    var HPrintId = $('#HPrintId').text();
    var HColorId = $('#HColorId').text();
    var HBalQty = $('#HBalQty').text();
    var HStyleId = $('#HStyleId').text();
    var HCurrQty = $('#HCurrQty').text();
    var HPoNo = $('#HPoNo').text();
    var HParty = $('#HParty').text();
    var DeptId = $("#HdeptId").val();
    var Hdesc = $('#HDesc').text();
    var HKey_Number = $('#HKey_Number').text();



    $('#grd_FabricIssue').jqGrid('GridUnload')
    $("#grd_FabricIssue").jqGrid({
        url: URL + "/BindFabricIssue",
        mtype: 'POST',
        datatype: 'json',
        //  loadonce: true, , ' Avg.', 'To Be Issue</br> As Per Prod. Qty'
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
                    //var CurrRow = j + 1;
                    CheckValue = $('#grd_FabricIssue').jqGrid('getCell', idDetails[j], 'Bal_to_Issue');
                    //CheckValue = $('#LblAbsoluteBalQty' + CurrRow).text();
                    if (parseFloat(CheckValue) > 0) {
                        CheckedTrue = 0;
                    }
                }
                if (CheckedTrue == 0) {
                    OpenDailogFabricIssu();
                }
                else {
                    InserData();
                }
            }
        },
    });
}
function lblBal_to_Issue(cellvalue, options, rowObject) {
    var Bal_to_IssueValue = rowObject.Bal_to_Issue;

    return '<label id="LblAbsoluteBalQty' + options.rowId + '">' + (Bal_to_IssueValue > 0 ? '<font color=red>' + cellvalue + '</font>' : '<font color=green>' + cellvalue * (-1) + '</font>') + '</label>';
    //return '<label id="LblAbsoluteBalQty' + options.rowId + '">' + (row.Bal_to_Issue > 0 ? '<font color=red>' + row.Bal_to_Issue + '</font>' : '<font color=green>' + row.Bal_to_Issue * (-1) + '</font>') + '</label>';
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
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);


    if (code == 27) { this.blur(); return false; }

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
function GetGRidDetail() {

    var idDetails = jQuery("#JQGridProductionEntry").getDataIDs();
    for (var i = 0; i < idDetails.length; i++) {
        var conrow = i + 1;

        if ($('#txtcurrQty' + conrow).val() != "" && $('#txtcurrQty' + conrow).val() != "0") {
            $('#HPrintId').text($('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'PRINTID'));
            $('#HColorId').text($('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'ColorID'));
            $('#HBalQty').text($('#lblblQty' + conrow).text() == "" ? 0 : $('#lblblQty' + conrow).text());
            $('#HStyleId').text($('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'StyleID'));
            $('#HCurrQty').text($('#txtcurrQty' + conrow).val())
            $('#HPoNo').text($('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'PONUMBER'));
            $('#HParty').text($('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'party'));
            $('#HDesc').text($('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'DESS'));
            $('#HKey_Number').text($('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'KEY_NUMBER'));
            //alert($('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'KEY_NUMBER'));
            //alert($('#HDesc').text());
        }
    }
}
function Popup() {

    var url = "../ProductionEntry_StyleWise/test.aspx?ID=1";
    window.open(url, 'popup_window32ippedDetails', 'width=500,height=250,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
}
function checkStyleID() {
    var idDetails = jQuery("#JQGridProductionEntry").getDataIDs();
    var checkDuplicateStyle = 1;
    for (var i = 0; i < idDetails.length; i++) {
        var cornRow = i + 1;
        var txtcurrQty = $('#txtcurrQty' + cornRow).val()
        var StyleID1 = $('#JQGridProductionEntry').jqGrid('getCell', idDetails[i], 'StyleID')
        if (txtcurrQty != "" && txtcurrQty != "0") {
            for (var j = 0; j < idDetails.length; j++) {
                var cornRow2 = j + 1;
                var txtcurrQty1 = $('#txtcurrQty' + cornRow2).val()
                if (txtcurrQty1 != "" && txtcurrQty1 != "0") {
                    var StyleID2 = $('#JQGridProductionEntry').jqGrid('getCell', idDetails[j], 'StyleID')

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
function BindFabricationAvg() {

    var KeyNo = $('#JQGridProductionEntry').jqGrid('getCell', 1, 'KEY_NUMBER');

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
function EditableAVG(cellvalue, options, rowObject) {

    return ' <input type="text" tabindex="1" id="TxtAVG-' + options.rowId + '"  class="maxmin" min="0" max="80" value=' + rowObject.consumption + ' onkeypress="return restrictInput(this, event, integerOnly);" onchange="return ChangeAvg(this,' + rowObject.consumption + ');"   style="width:50px;border: 1px solid #6bbad7;;border-radius:3px;margin-left:-1px;height:17px;box-shadow: 1px 1px 5px #6bbad7;text-align:right;" />';
}
function SaveFabricationAvg() {
    var GridJdata = GetFabricationAVgdata();
    $.ajax({
        type: 'POST',
        url: URL + "/SaveFabricationAVGData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) +
             " }",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                $("#HFabricationUniqueID").text(ret);
                // alert('Data Submitted Successfully.')

                // CheckPlan();

                GetGRidDetail();



                BindFabricIssueGrid();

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
    var KeyNo = $('#JQGridProductionEntry').jqGrid('getCell', 1, 'KEY_NUMBER');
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
    $("#lblStyelID").text(MulStyle);
    $("#lblColor").text(MulColor);
    $("#lblPrint").text(MulPrint);
    $("#lblStylesPrintColor").text(StylesPrintColor);
    $("#lblpono").text(MulPono);
    return GridJdata;

}
function ChangeAvg(Ctrl, CurrConsumption) {
    var CurrAvg = $(Ctrl).val();
    // alert(CurrAvg)
    // alert(CurrConsumption)

    var Max25 = ((CurrConsumption * 25) / 100 + CurrConsumption).toFixed(2);
    var Min25 = (CurrConsumption - (CurrConsumption * 25) / 100).toFixed(2);

    if (!(Max25 >= CurrAvg)) {
        // $(Ctrl).val(Max25)
        alert("Difference in Avg. is Greater Than 25%, pls Check..");
        return;

    }

    if (!(Min25 <= CurrAvg)) {
        alert("Difference in Avg. is Less Than 25%, pls Check..");
        return;
        // $(Ctrl).val(Max25)

    }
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