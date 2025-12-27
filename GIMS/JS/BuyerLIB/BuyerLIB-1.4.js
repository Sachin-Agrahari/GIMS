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

    $('#txtTodate').datepicker({
        changeMonth: true,
        changeYear: true,
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#DDLBuyer").igCombo({
        dataSource: null,
        width: 142,
        height: 28,
    });

    $("#DDLStyle").igCombo({
        dataSource: null,
        width: 142,
        height: 28,
    });
    $("#DDLKeyNumber").igCombo({
        dataSource: null,
        width: 142,
        height: 28,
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

        BindKeyNumber(Buyer, Style, "");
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
        BindReport("");
    });

    $('#iframe').load(function () {
        $("#wait").css("display", "none");
    });

    $('#BtnPrint').click(function () {
        var panel = $("#Dv_Report").html();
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
        printWindow.document.write('<br/><br/>' + panel);
        printWindow.document.write('</body></html>');
        printWindow.document.close();
        // setTimeout(function () {
        printWindow.print();
    });


    $('#BtnExport').click(function () {

        var html = " <style> .ChkChallan{ display:none;}  </style>" + $("#Dv_Report").html();
        window.open('data:application/vnd.ms-excel,' + escape(html));

        //var Premises = $("#DDLPremises").igCombo("value");
        //var FromDate = $('#txtdate').val();
        //var Todate = $('#txtTodate').val();
        //var Buyer = ($("#DDLBuyer").igCombo("value") == "" ? "0" : $("#DDLBuyer").igCombo("value"));
        //var Style = ($("#DDLStyle").igCombo("value") == "" ? "0" : $("#DDLStyle").igCombo("value"));
        //var KeyNumber = $("#DDLKeyNumber").igCombo("value");

        //var ProdPremises = '';
        //var MultiPremises = $('#HMultiPremies').val();
        //if (MultiPremises == 1)
        //    ProdPremises = GetSelectedItemfromDropDown();
        //else
        //    ProdPremises = $("#DDLProdPremises").igCombo("value");

        //var ReportType = $('#HReportType').val();

        //var URL = "";
        //URL = "/Reports/DailyFinishing_Report.aspx?ProdPremises=" + ProdPremises + "&Premises=" + Premises + "&FDate=" + FromDate + "";
        //URL += "&TDate=" + Todate + "&ReportType=" + ReportType + "&Buyer=" + Buyer + "";
        //URL += "&Style=" + Style + "&Key_Number=" + KeyNumber + "&Export=1";
        //$('#iframe').attr('src', URL);
        //$('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');

    });
    $('#txtdate').change(function () {
        $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
    });
    $('#txtTodate').change(function () {
        $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
    });

    var KeyNo = $("#hdKeyno").val();
    BindReport(KeyNo);
});
function CommonLoad(CompCode, MatType, UserProfile, Export, ReportType, Lib_Type, KeyNo) {

    $('#hdMatType').val(MatType);
    $('#HMultiPremies').val(0);
    $('#hdReportType').val(ReportType);
    $('#hdLib_Type').val(Lib_Type);

    BindPremises(0);
    BindBuyer();

    if (Export == "1")
        $("#BtnExport").show();

    if (KeyNo != "") {
        $("#Mastermainmenu").hide();
        $("#2Div1024").hide();
        $("#hdKeyno").val(KeyNo);
        BindReport(KeyNo);
    }

    //$("#DDLPremises").igCombo("value", CompCode);


}
function BindPremises(MultiPremises) {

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
                    valueKey: "DataID",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Please select a Item",
                    dropDownOrientation: "bottom",
                    headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    multiSelection: {
                        enabled: (MultiPremises == 1 ? true : false),
                        showCheckboxes: (MultiPremises == 1 ? true : false),
                    },

                });

                $("#DDLProdPremises").igCombo({
                    dataSource: sou,
                    width: 142,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 300,
                    textKey: "DataValue",
                    valueKey: "DataID",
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

function BindReport(KeyNo) {

    //$("#wait").css("display", "block");
    var Premises = GetSelectedItemfromDropDown("DDLPremises"); //($("#DDLPremises").igCombo("value") == "" ? "0" : $("#DDLPremises").igCombo("value"));
    var FromDate = $('#txtdate').val();
    var Todate = $('#txtTodate').val();
    var BuyerId = GetSelectedItemfromDropDown("DDLBuyer");//($("#DDLBuyer").igCombo("value") == "" ? "0" : $("#DDLBuyer").igCombo("value"));
    var Style = GetSelectedItemfromDropDown("DDLStyle"); //($("#DDLStyle").igCombo("value") == "" ? "0" : $("#DDLStyle").igCombo("value"));
    var KeyNumber = GetSelectedItemfromDropDown("DDLKeyNumber"); //($("#DDLKeyNumber").igCombo("value") == "" ? "0" : $("#DDLKeyNumber").igCombo("value"));
    var ReportType = $("input[name='ReportType']:checked").val();
    var hdMatType = $("#hdMatType").val();
    var Lib_Type = $('#hdLib_Type').val();


    var MKeyno = KeyNo;
    //var MultiPremises = $('#HMultiPremies').val();
    //var ProdPremises = '';
    //if (MultiPremises == 1)
    //    ProdPremises = GetSelectedItemfromDropDown();
    //else
    //    ProdPremises = $("#DDLProdPremises").igCombo("value");
    //var ReportType = $('#HReportType').val();       


    $.ajax({
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(Todate)
            , Premises: JSON.stringify(Premises), BuyerId: JSON.stringify(BuyerId), Style: JSON.stringify(Style)
            , KeyNumbers: JSON.stringify(KeyNumber), ReportType: JSON.stringify(ReportType), MatType: JSON.stringify(hdMatType)
            , Lib_Type: JSON.stringify(Lib_Type), MKeyno: JSON.stringify(MKeyno)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $('#Dv_Report').html('');
            //   $('#Printarea').html('');
            $('#Dv_Report').append(response.d);
            // $('#Printarea').append(response.d);

            //$('#Tblmain').DataTable({
            //    "scrollY": "400px",
            //    "scrollCollapse": false,
            //    "paging": false,
            //    "scrollX": false,
            //    "ordering": false,
            //});

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}

function BindBuyer() {
    // BindPartyApi("DvBuyer", 1, { dropDownWidth: 200, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
    var MatType = $('#hdMatType').val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBuyer",
            contentType: "application/json; charset=utf-8",
            data: {
                MatType: JSON.stringify(MatType)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                var Ctrl = 'DDLBuyer';
                var MultiPremises = 0;

                $("#" + Ctrl).igCombo({
                    dataSource: sou,
                    width: 142,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 300,
                    textKey: "DataValue",
                    valueKey: "DataID",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Please select a Item",
                    dropDownOrientation: "bottom",
                    headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;display:" + (MultiPremises == 1 ? 'block' : 'none') + " '><input type='checkbox' id='ChkDDlCheckBuyerAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    multiSelection: {
                        enabled: (MultiPremises == 1 ? true : false),
                        showCheckboxes: (MultiPremises == 1 ? true : false),
                    },

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    //var URL = "";
    //$.get('/URL.txt', function (data) {
    //    URL = data.trim();
    //    URL += "/api/Buyer/1";
    //    $.get(URL, function (data) {
    //        var sou = data;

    //        var Ctrl = 'DDLBuyer';
    //        $("#" + Ctrl).igCombo({
    //            dataSource: sou,
    //            width: 142,
    //            height: 28,
    //            dropDownWidth: 250,
    //            dropDownHeight: 300,
    //            textKey: "DataValue",
    //            valueKey: "DataID",
    //            filteringType: "local",
    //            filteringCondition: "contains",
    //            highlightMatchesMode: "contains",
    //            placeHolder: "Please select a Item",
    //            dropDownOrientation: "bottom",
    //            // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
    //            footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
    //            multiSelection: {
    //                enabled: true,
    //                showCheckboxes: true,
    //            },

    //        });

    //    });


    //}, 'text');




}
function BindStyle(StyleID, BuyerId) {

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data.trim();
        URL += "/api/style/";
        URL += "?BuyerID=" + BuyerId + "&StatusCheck=0&Status=0&activeChk=N&StyleID=" + StyleID;

        $.get(URL, function (data) {
            var sou = data;

            var Ctrl = 'DDLStyle';
            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: true,
                    showCheckboxes: true,
                },

            });
        });

    }, 'text');



}
function BindKeyNumber(Buyer, Style, KeyNo) {

    var URL = "";
    $.get('/URL.txt', function (data) {
        URL = data.trim();
        URL += "/api/ExportOrderDetail/";
        URL += "?Style=" + Style + "&StatusCheck=0&Status=0&OrderType=1";

        $.get(URL, function (data) {
            var sou = data;
            var Ctrl = 'DDLKeyNumber';

            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: 142,
                height: 28,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataID",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select a Item",
                dropDownOrientation: "bottom",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                multiSelection: {
                    enabled: true,
                    showCheckboxes: true,
                },

            });
        });

    }, 'text');

}
function GetSelectedItemfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataID + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;

}
function CheckedAllItems(Ctrl, CtrlDDL) {

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}