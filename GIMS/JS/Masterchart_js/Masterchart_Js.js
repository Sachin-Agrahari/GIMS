var URL = "Default.aspx";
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
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    
    $("#dvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                $("#dvBuyer").jqxComboBox('close');
                setTimeout(function () {
                    BindStyle();
                }, 200);

            }
        }
    });
    $("#dvStyle").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindProdProcess();
            }
        }
    });

    $("#BtnShowReport").click(function () {
        BindReport();
    });
    BindReport();

    $('#BtnPrint').click(function () {
        PrintReport();
    });

    $('#TxtFromDate').change(function () {
        BindBuyer();
        BindStyle();
        BindProdProcess();
        BindUnits();
    })

    $('#TxtToDate').change(function () {
        BindBuyer();
        BindStyle();
        BindProdProcess();
        BindUnits();
    })


});
function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, PurchaseType, UserId, MatType, compname, CompanyUnit) {
    $("#HMatType").val(MatType);
    $("#HMode").val(0);
    $("#HCompanyName").val(compname);
    $("#HCompanyUnit").val(CompanyUnit);

    $("#HCompcode").val(LoginCompCode);
    $("#HCompName").val(LoginCompname);
    $("#HUserName").val(LoginUserName);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HSoftUser").val(SoftUserName);
    $("#HUserId").val(UserId);

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    
    BindBuyer();
    BindStyle();
    BindProdProcess();
    BindUnits();

    // var newWidth = $(window).width();

    //$("#DvReport").css({
    //    "maxWidth": newWidth - 100
    //});

}
function BindBuyer() {
    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtToDate').val();
    var Buyer = 0;
    var Style = '';
    var Units = '';
    var PoprocessType = '';

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Buyer: JSON.stringify(Buyer)
                , Style: JSON.stringify(Style), Units: JSON.stringify(Units), PoprocessType: JSON.stringify(PoprocessType), Bind: JSON.stringify(0)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvBuyer").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 100, height: 25, animationType: 'slide', placeHolder: 'Buyer...', });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle() {
    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtToDate').val();
    var Buyer = $("#dvBuyer").jqxComboBox('val');
    var Style = '';
    var Units = '';
    var PoprocessType = '';

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Buyer: JSON.stringify(Buyer)
                , Style: JSON.stringify(Style), Units: JSON.stringify(Units), PoprocessType: JSON.stringify(PoprocessType), Bind: JSON.stringify(1)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvStyle").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue",valueMember: "DataId", width: 120, height: 25, multiSelect: true, checkboxes: true, placeHolder: 'Style...', });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindProdProcess() {
    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtToDate').val();
    var Buyer = $("#dvBuyer").jqxComboBox('val');
    var Style = GetSelectedStyle('dvStyle');


    var Units = '';
    var PoprocessType = '';

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Buyer: JSON.stringify(Buyer)
                , Style: JSON.stringify(Style), Units: JSON.stringify(Units), PoprocessType: JSON.stringify(PoprocessType), Bind: JSON.stringify(2)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvProductionProcess").jqxComboBox({ selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", width: 200, checkboxes: true, height: 25, placeHolder: 'Process...', });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindUnits() {
    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtToDate').val();
    var Buyer = $("#dvBuyer").jqxComboBox('val');
    var Style = GetSelectedStyle('dvStyle');

    var Units = '';
    var PoprocessType = GetSelectedStyle('dvProductionProcess');

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Buyer: JSON.stringify(Buyer)
                , Style: JSON.stringify(Style), Units: JSON.stringify(Units), PoprocessType: JSON.stringify(PoprocessType), Bind: JSON.stringify(3)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#dvUnit").jqxComboBox({
                selectedIndex: -1, source: sou, displayMember: "DataValue", valueMember: "DataId", checkboxes: true,
                width: 100, height: 25, placeHolder: 'Units...',
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetSelectedStyle(Dropdown) {
    var items = $("#" + Dropdown).jqxComboBox('getCheckedItems');
    var checkedItems = "";
    $.each(items, function (index) {
        checkedItems += this.value + ", ";
    });
    return checkedItems;

}
function BindReport() {
    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtToDate').val();
    var Buyer = $("#dvBuyer").jqxComboBox('val');
    var Style = GetSelectedStyle('dvStyle');
    var Units = GetSelectedStyle('dvUnit');
    var PoprocessType = GetSelectedStyle('dvProductionProcess');
    var Jobwork = ($('#chkJobwork').prop('checked') == true ? '1' : '0');
    var RepType = $("input[name='RepType']:checked").val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Buyer: JSON.stringify(Buyer)
                , Style: JSON.stringify(Style), Units: JSON.stringify(Units), PoprocessType: JSON.stringify(PoprocessType)
                , Jobwork: JSON.stringify(Jobwork), Bind: JSON.stringify(0), RepType: JSON.stringify(RepType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            $("#DvReport").html('');

            $("#DvReport").append(sou);

            //var Tables = $('#TblReport').html();
            //var expr = new RegExp('>[ \t\r\n\v\f]*<', 'g');
            //Tables = Tables.replace(expr, '><');
            //$('#TblReport').html(Tables);
            //oTable = $('##TblReport').dataTable({
            //    "bPaginate": false,
            //    "bLengthChange": false,
            //    "bFilter": false,
            //    "bSort": true,
            //    "bInfo": true,
            //    "bAutoWidth": false,
            //    "sScrollY": ($(window).height() - 320),
            //    "sScrollX": "100%",
            //    "iDisplayLength": -1,
            //    "sDom": 'rt<"bottom"i flp>',
            //    "responsive": true,
            //    "bAutoWidth": true
            //});




            //var table = $('#TblReport').DataTable({
            //    "paging": false,
            //    "bFilter": false,
            //     "bInfo": false,
            //});
            //$('#DvReport').css('display', 'block');
            //table.columns.adjust().draw();


            //var oTable = $('#TblReport').DataTable({
            //    "scrollY": "450px",
            //    "scrollX": "1300px",
            //    "scrollCollapse": false,
            //    "paging": false,
            //    "bFilter": false,
            //    "bInfo": false,
            //    "ordering": false,


            //});

            //setTimeout(function () {
            //    showColumnCount(RepType);
            //},500);
            



        },
    });
}
function PrintReport() {

    var panel = document.getElementById("DvReport");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;} #TblReport ');
    printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}  #TblReport th {padding-left: 3px;padding-right: 3px;} ');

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
    printWindow.document.write('</style><title>Master Chart</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write('<br/>' + panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();

    }, 500);
    return false;
}
function showColumnCount(RepType) {
    if (RepType == 0) {
        Merge(6);
        Merge(5);
        Merge(4);
        Merge(1);        
        
        
        
    }
    else {        
       
        Merge(8);
        Merge(7);
        Merge(6);        
        Merge(3);
        Merge(2);
        Merge(1);
        
       
    }


}
function Merge(Column_number_to_Merge) {

    $('#TblReport').each(function () {

        // var Column_number_to_Merge = 1;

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
function MatchData(Column_number_to_Merge) {

    $('#TblReport').each(function () {

        // var Column_number_to_Merge = 1;
        debugger;
        // Previous_TD holds the first instance of same td. Initially first TD=null.
        var PreviousDate_TD = null;
        var PreviousQty_TD = null;
        var Previous_TD = null;
        var i = 1;
        $("tbody", this).find('tr').each(function () {
            // find the correct td of the correct column
            // we are considering the table column 1, You can apply on any table column
            var CurrentDate_td = $(this).find('td:nth-child(1)');

            var Current_td = $(this).find('td:nth-child(' + Column_number_to_Merge + ')');

            var CurrentQty_td = $(this).find('td:nth-child(' + (Column_number_to_Merge + 1) + ')');

            //alert(CurrentDate_td.text());

            if (PreviousDate_TD == null) {
                // for first row
                Previous_TD = Current_td;
                PreviousDate_TD = CurrentDate_td;
                PreviousQty_TD = CurrentQty_td;
                i = 1;
            }
            else if (CurrentDate_td.text() == PreviousDate_TD.text()) {

                if (Current_td.text() == "") {

                    Current_td.text(Previous_TD.text());
                    CurrentQty_td.remove();
                    PreviousQty_TD.attr('rowspan', i + 1);
                    i = i + 1;
                }

                if (Current_td.text() != "" && Previous_TD.text() == "") {

                    var x = Current_td.clone().attr('style');
                    Previous_TD.attr('style', x)

                    x = CurrentQty_td.clone().attr('style');
                    PreviousQty_TD.attr('style', x)

                    Previous_TD.text(Current_td.text());
                    Previous_TD.removeAttr('class');

                    PreviousQty_TD.text(CurrentQty_td.text());
                    PreviousQty_TD.removeAttr('class');

                    CurrentQty_td.remove();
                    PreviousQty_TD.attr('rowspan', i + 1);
                    i = i + 1;
                }

            }
            else {
                // means new value found in current td. So initialize counter variable i
                PreviousDate_TD = CurrentDate_td;
                Previous_TD = Current_td;
                PreviousQty_TD = CurrentQty_td;
                i = 1;
            }
        });


    });
}