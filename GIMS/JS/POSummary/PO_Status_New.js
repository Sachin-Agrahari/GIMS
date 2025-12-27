var URL = "PoStatus_New.aspx";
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

    $("#DDLBuyer").igCombo({
        dataSource: null,
        width: 200,
        height: 30,
    });

    $("#DDLStyle").igCombo({
        dataSource: null,
        width: 200,
        height: 30,
    });

    $("#DDLKeyNumber").igCombo({
        dataSource: null,
        width: 200,
        height: 30,
    });

    $(document).delegate("#DDLBuyer", "igcomboselectionchanged", function (evt, ui) {

        var Buyer = $("#DDLBuyer").igCombo("value");
        if (Buyer == "") {
            Buyer = 0;
        }


        BindStyle(0, Buyer);
        var Item = $(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    });

    $(document).delegate("#DDLStyle", "igcomboselectionchanged", function (evt, ui) {
        var Style = $("#DDLStyle").igCombo("value");
        var Buyer = $("#DDLBuyer").igCombo("value");
        if (Style == "") {
            Style = 0;
        }
        if (Buyer == "") {
            Buyer = 0;
        }

        BindKeyNumber(Style);
        var Item = $(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

    });
    $(document).delegate("#DDLKeyNumber", "igcomboselectionchanged", function (evt, ui) {
        var Item = $(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    });
    $(document).delegate("#DDLProdPremises", "igcomboselectionchanged", function (evt, ui) {
        var Item = $(this).igCombo("value");
        if (Item != '')
            $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
        else
            $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    });
    $('#BtnShow').click(function () {
        $("#wait").css("display", "block");
        var Premises = $("#DDLPremises").igCombo("value");
        var FromDate = $('#txtdate').val();
        var Todate = $('#txtTodate').val();
        var Buyer = ($("#DDLBuyer").igCombo("value") == "" ? "0" : $("#DDLBuyer").igCombo("value"));
        var Style = ($("#DDLStyle").igCombo("value") == "" ? "0" : $("#DDLStyle").igCombo("value"));
        var KeyNumber = $("#DDLKeyNumber").igCombo("value");
        var ProdPremises = $("#DDLProdPremises").igCombo("value");

        var ReportType = $('#HReportType').val();
        BindRequisitionSummary(KeyNumber);
        //var URL = "";
        //URL = "/Reports/DailyFinishing_Report.aspx?ProdPremises=" + ProdPremises + "&Premises=" + Premises + "&FDate=" + FromDate + "";
        //URL += "&TDate=" + Todate + "&ReportType=" + ReportType + "&Buyer=" + Buyer + "";
        //URL += "&Style=" + Style + "&Key_Number=" + KeyNumber + "";

        //$('#iframe').attr('src', URL);
        $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
    });  
    $('#BtnPrint').click(function () {
        PrintSummary();
    });

   

});

function CommonLoad(CompCode, ReportType, UserProfile) {
    BindBuyer();
}

function BindPremises() {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: {

        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            var Ctrl = 'DDLPremises';


            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataId",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },

            });

            $("#DDLProdPremises").igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataId",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindBuyer() {
    BindMultiPartyApi("DDLBuyer", 1, {
        dropDownWidth: 200, dropDownHeight: 200, width: 200, height: 30, placeHolder: 'Buyer ...'
        , searchMode: 'containsignorecase', autoComplete: true
    });
}
function BindStyle(StyleID, BuyerId) {
    BindApiMultiStyle("DDLStyle", "DDLStyle", BuyerId, 0, 0, {
        dropDownWidth: 250, dropDownHeight: 200, width: 200, checkboxes: false,CreateStyle:false, height: 30, placeHolder: 'Style ...'
                  , searchMode: 'containsignorecase', autoComplete: true
    });
}

function BindKeyNumber(Style) {
    BindMultiKeyNoApi("DDLKeyNumber", Style, 0, 1, {
        dropDownWidth: 250, dropDownHeight: 200, width: 200, checkboxes: false, height: 30, placeHolder: 'Key Number ...'
                    , searchMode: 'containsignorecase', autoComplete: true, OrderType: 1
    });

}
function GetSelectedItemfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataId + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;

}
function BindRequisitionSummary(KeyNO) {
    var LoginCompCode = "";
    var Req_No = "", StyleId = "0";


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReqSummary",
        contentType: "application/json; charset=utf-8",
        data: {
            Req_No: JSON.stringify(Req_No), StyleId: JSON.stringify(StyleId)
            , Compcode: JSON.stringify(LoginCompCode), KeyNo: JSON.stringify(KeyNO)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DvReqSummary').html('');
            $('#DvReqSummaryPrint').html('');
            var sou = response.d;
            $('#DvReqSummary').append(sou);
            $('#DvReqSummaryPrint').append(sou);
            var table = $('#Tblmain').DataTable({
                "scrollY": "450px",
                "scrollX": true,
                "scrollCollapse": true,
                "paging": false,
                "bFilter": false,
                "bInfo": false,
                "ordering": false,         
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function PrintSummary() {

    $("#TRHeader").show();
    var panel = document.getElementById("DvReqSummaryPrint");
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
    printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }  ');
    printWindow.document.write('.CTable {width: 135px;height: 100%;font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;border: thin;} ');
    printWindow.document.write('.CTable td:nth-child(1) {text-align: right;width: 50px;padding-right: 5px;}.CTable td:nth-child(2) {padding-left: 5px;} ');

    printWindow.document.write('</style><title>PO Status Summary</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
        $("#TRHeader").hide();
     
    }, 500);
    return false;
}