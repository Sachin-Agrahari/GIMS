var URL = "GSTJobberCheckList.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var BindProcessFlowCount = 0;
var FilterPopup = 0;
var Collapse1 = 0;
var ContentBind = 0;
var Globalsearch = 0;
$(document).ready(function () {

    //$('#spanJTM').hide();
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $('#BtnExecute').click(function () {
        //$('#TrAdvanceFilter').hide();
        //GetKeyNOs(1); tblReport
        BindReport();

        $('#BtnExecute').removeClass('btnNewHighlighted');
        $('#BtnExecute').addClass('btnNew');
    });
    $('#BtnExport').click(function () {
        var html = " <style> .ChkChallan{ display:none;}  </style>" + $("#Printarea").html();
        window.open('data:application/vnd.ms-excel,' + escape(html));
    });

    $("input[name='ChallanNo']").click(function () {

        var countCheckedCheckboxes = $("input[name='ChallanNo']").filter(':checked').length;
        var ChallanNo = "";
        if (countCheckedCheckboxes > 0) {
            $('input[name=ChallanNo]:checked').each(function (i) {
                ChallanNo = $(this).val();
            });
            alert(ChallanNo);
        }
        else {
            alert("Select Challan");
            return;
        }

    });
    $('#BtnExclude_Challan').click(function () {
        $("#Lblmsg").text('Are you sure to Exculde Challan in Check List ?');

        $("#DVConfirm").dialog({
            title: "Confirmation !",
            width: 300,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Confirm": function () {
                    ExcludeChallan();
                    $(this).dialog("close");
                },
                "Cancel": function () {
                    $(this).dialog("close");
                }
            }, position: ['center', 'center']
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    })
    $('#BtnExclude_Party').click(function () {

        $("#Lblmsg").text('Are you sure to Exculde Party in Check List ?');

        $("#DVConfirm").dialog({
            title: "Confirmation !",
            width: 300,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Confirm": function () {
                    ExcludeParty();
                    $(this).dialog("close");
                },
                "Cancel": function () {
                    $(this).dialog("close");
                }
            }, position: ['center', 'center']
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


    });
    $('#ddlType').change(function () {
        if ($("#ddlType").find("option:selected").val() == "1") {
            $('#spanMTJ').show();
            //$('#spanJTM').hide();
        }
        else {
            $('#spanMTJ').hide();
            //  $('#spanJTM').show();
        }


    });
    $('#txtFromDate').change(function () {
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
        BindVendor();

    });
    $('#txtToDate').change(function () {
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
        BindVendor();
    });
    $('#txtRecFromDate').change(function () {
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });
    $('#txtRecToDate').change(function () {
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });

    $("#dvPremises").on('select', function (event) {
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });

    $("#dvParty").on('select', function (event) {
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });

});
function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, PurchaseType
        , UserId, MatType, compname, CompanyUnit, Style, KeyNo, Buyer, UserGroupPremises, UserProfile) {

    $("#HMatType").val(MatType);

    DateFildBind();
    BindPremises();
    BindVendor();
    BindReport();

    //var sou = ["StyleNo", "Process", "TaxInvoiceNo", "Export Invoice No", "Date of Shipment"]

    //$("#dv_Column").jqxComboBox({
    //    source: sou, dropDownWidth: 200, width: 175, checkboxes: true, height: 25
    //    , placeHolder: 'Add Column ...', searchMode: 'containsignorecase', autoComplete: true
    //});




}

function DateFildBind() {
    $('#txtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-1");

    $('#txtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtRecFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-1");

    $('#txtRecToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

}
function BindPremises() {

    var LoginCompCode = "";//$("#HCompcode").val();
    var UserGroupPremises = "";//$("#HUserGroupPremises").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(LoginCompCode), UserGroupPremises: JSON.stringify(UserGroupPremises) },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;

            $("#dvPremises").jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataId", checkboxes: true, width: 150, height: 25, placeHolder: 'Premises ...', searchMode: 'containsignorecase', autoComplete: true });
            //  $("#dvPremises").jqxComboBox('checkItem', Factory);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function ExcludeParty() {

    var Party = $("#dvParty").jqxComboBox('val');

    $.ajax(
    {
        type: "GET",
        url: URL + "/UpdateParty",
        contentType: "application/json; charset=utf-8",
        data: { Party: JSON.stringify(Party) },
        dataType: "json",
        async: false,
        success: function (response) {
            BindVendor();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function ExcludeChallan() {

    var Party = $("#dvParty").jqxComboBox('val');
    var MatType = $("#HMatType").val();

    var countCheckedCheckboxes = $("input[name='ChallanNo']").filter(':checked').length;
    var ChallanNo = "";
    if (countCheckedCheckboxes > 0) {
        $('input[name=ChallanNo]:checked').each(function (i) {
            ChallanNo += $(this).val() + ",";
        });
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/UpdateChallan",
        contentType: "application/json; charset=utf-8",
        data: { ChallanNo: JSON.stringify(ChallanNo), MatType: JSON.stringify(MatType) },
        dataType: "json",
        async: false,
        success: function (response) {
            BindVendor();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindVendor() {

    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();

    var FRecDate = $("#txtRecFromDate").val();
    var TRecDate = $("#txtRecToDate").val();

    var MatType = $("#HMatType").val();

    var ChallanType = 0;

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindParty",
        contentType: "application/json; charset=utf-8",
        data: {
            Premises: JSON.stringify(Premises), FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate)
            , ChallanType: JSON.stringify(ChallanType), MatType: JSON.stringify(MatType), FRecDate: JSON.stringify(FRecDate)
            , TRecDate: JSON.stringify(TRecDate)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvParty").jqxComboBox({
                selectedIndex: 0, source: sou, dropDownWidth: 400, displayMember: "DataValue"
                , valueMember: "DataId", width: 200, height: 25, placeHolder: 'Party ...', searchMode: 'containsignorecase', autoComplete: true
            });

            //$("#dvParty").jqxComboBox('val', 10058);


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetSelectedItemfromDropDown(Dropdown) {
    var items = $("#" + Dropdown).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    var checkedText = "";
    $.each(items, function (index) {
        checkedItems += this.value + ",";
        checkedText += this.label + ",";
    });

    $("#" + Dropdown).attr('title', checkedText);
    return checkedItems;

}
function BindReport() {

    var Premises = GetSelectedItemfromDropDown('dvPremises');
    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();

    var FRecDate = $("#txtRecFromDate").val();
    var TRecDate = $("#txtRecToDate").val();

    var MatType = $("#HMatType").val();

    var Party = $("#dvParty").jqxComboBox('val');
    var ReportType = $("#ddlType").find("option:selected").val();

    var ChallanType = 0;// $("input[name='ChallanType']:checked").val();

    var ExculdeChallan = "N";
    if ($("#Ch_ShowExclude").is(':checked'))
        ExculdeChallan = "Y";

    var AddColumn = "";
    if ($("#Ch_StyleNo").is(':checked'))
        AddColumn = "1,";
    if ($("#Ch_Process").is(':checked'))
        AddColumn += "2,";
    if ($("#Ch_TaxInvoiceNo").is(':checked'))
        AddColumn += "3,";
    if ($("#Ch_Export_Invoice").is(':checked'))
        AddColumn += "4,";
    if ($("#Ch_DateOfShipment").is(':checked'))
        AddColumn += "5,";
    //if ($("#Ch_Value").is(':checked'))
    //    AddColumn += "6,";

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            Premises: JSON.stringify(Premises), FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate)
            , ChallanType: JSON.stringify(ChallanType), MatType: JSON.stringify(MatType), FRecDate: JSON.stringify(FRecDate)
            , TRecDate: JSON.stringify(TRecDate), Party: JSON.stringify(Party), ReportType: JSON.stringify(ReportType)
            , ExculdeChallan: JSON.stringify(ExculdeChallan), AddColumn: JSON.stringify(AddColumn)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $('#Printarea').html('');
            $('#Printarea').append(response.d);

            // MergeCell('#tblReport', 6);
            //  MergeCell('#tblReport', 7);
            // MergeCell('#tblReport', 8);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function PrintReport() {

    var panel = document.getElementById("Printarea");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
    printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
    printWindow.document.write('.btnNew {');
    printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('color: #FFFFFF;');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('width: 75px;');
    printWindow.document.write('height: 25px; cursor: pointer;');
    printWindow.document.write(' background: url(/images/btn1.png);');
    printWindow.document.write('}');
    printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
    printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }');
    printWindow.document.write('</style><title>Fabric Status Report</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write('<br/><br/>' + panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();

    // setTimeout(function () {
    printWindow.print();
    //   }, 1000);
    // setTimeout(function () {
    printWindow.close();
    //}, 500);
    return false;
}
function MergeCell(TblName, Column_number_to_Merge) {

    $(TblName).each(function () {

        //  var Column_number_to_Merge = 1;

        // Previous_TD holds the first instance of same td. Initially first TD=null.
        var Previous_TD = null;
        var i = 1;
        $("tbody", this).find('tr').each(function () {
            // find the correct td of the correct column
            // we are considering the table column 1, You can apply on any table column
            var Current_td = $(this).find('td:nth-child(' + Column_number_to_Merge + ')');

            if (Previous_TD == null) {
                // for first row
                Previous_TD = Current_td;
                i = 1;
            }
            else if (Current_td.text() == Previous_TD.text()) {
                // the current td is identical to the previous row td
                // remove the current td
                Current_td.remove();
                // increment the rowspan attribute of the first row td instance
                Previous_TD.attr('rowspan', i + 1);
                i = i + 1;
            }
            else {
                // means new value found in current td. So initialize counter variable i
                Previous_TD = Current_td;
                i = 1;
            }
        });
    });

}