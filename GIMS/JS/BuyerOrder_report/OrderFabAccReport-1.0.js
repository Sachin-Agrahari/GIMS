var URL = "OrderFabAccReport.aspx";
var URLCTRL = "http://localhost:50229/api/";

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $("#BtnAdvanceFilter").click(function () {
        if ($("#DvAdvanceFilter").is(":hidden")) {
            $("#DvAdvanceFilter").show(1000);
            $('#SpnAdvan').attr('tooltip', 'Hide advance Filter...');
        }
        else {
            $("#DvAdvanceFilter").hide(1000);
            $('#SpnAdvan').attr('tooltip', 'Show advance Filter...');

        }
    });
    $('#ImgClose').click(function () {
        $("#DvAdvanceFilter").hide(1000);
        $('#SpnAdvan').attr('tooltip', 'Show advance Filter...');
    });
    $("#DvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                var BuyerId = GetValue('DvBuyer');
                BindBrand(BuyerId);
                BindDivision();
                if ($('#ChkHideonAdvFilter').prop('checked') == false) {
                    if ($("#DvAdvanceFilter").is(":hidden"))
                        $("#DvAdvanceFilter").show(1000);
                }

                $('#BtnExecute').removeClass('btnNew');
                $('#BtnExecute').addClass('btnNewHighlighted');
            }
        }
    });

    //$('#DvGroupDate').on('select', function (event) {
    //    if (event.args) {
    //        if ($('#ChkHideonAdvFilter').prop('checked') == false) {

    //            if ($("#DvAdvanceFilter").is(":hidden"))
    //                $("#DvAdvanceFilter").show(1000);
    //        }

    //        $('#BtnExecute').removeClass('btnNew');
    //        $('#BtnExecute').addClass('btnNewHighlighted');
    //    }
    //});

    //$('#DvReportType').on('select', function (event) {
    //    if (event.args) {
    //        if ($('#ChkHideonAdvFilter').prop('checked') == false) {
    //            if ($("#DvAdvanceFilter").is(":hidden"))
    //                $("#DvAdvanceFilter").show(1000);
    //        }
    //        $('#BtnExecute').removeClass('btnNew');
    //        $('#BtnExecute').addClass('btnNewHighlighted');
    //        var ReportType = GetValue('DvReportType');

    //        if (ReportType == 0) {
    //            $('#TrDetailGrouping').hide();
    //            $('#TDShow1').show();
    //            $('#TDShow2').show();
    //            $('#TDHide1').hide();
    //            $('#TDHide2').hide();
    //            $('#TrWithData').show();

    //        }
    //        else {
    //            $('#TrDetailGrouping').show();
    //            $('#TDHide1').show();
    //            $('#TDHide2').show();
    //            $('#TDShow1').hide();
    //            $('#TDShow2').hide();
    //            $('#TrWithData').hide();
    //        }
    //    }
    //});
    //$('#DvReportGroup').on('select', function (event) {
    //    if (event.args) {
    //        if ($('#ChkHideonAdvFilter').prop('checked') == false) {
    //            if ($("#DvAdvanceFilter").is(":hidden"))
    //                $("#DvAdvanceFilter").show(1000);
    //        }
    //        $('#BtnExecute').removeClass('btnNew');
    //        $('#BtnExecute').addClass('btnNewHighlighted');
    //    }
    //});

    $('#TxtFromDate').change(function () {
        if ($('#ChkHideonAdvFilter').prop('checked') == false) {
            if ($("#DvAdvanceFilter").is(":hidden"))
                $("#DvAdvanceFilter").show(1000);
        }
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });
    $('#TxtToDate').change(function () {
        if ($('#ChkHideonAdvFilter').prop('checked') == false) {
            if ($("#DvAdvanceFilter").is(":hidden"))
                $("#DvAdvanceFilter").show(1000);
        }
        $('#BtnExecute').removeClass('btnNew');
        $('#BtnExecute').addClass('btnNewHighlighted');
    });
    $('#DvStatus').on('select', function (event) {
        if (event.args) {
            if ($('#ChkHideonAdvFilter').prop('checked') == false) {
                if ($("#DvAdvanceFilter").is(":hidden"))
                    $("#DvAdvanceFilter").show(1000);
            }
            $('#BtnExecute').removeClass('btnNew');
            $('#BtnExecute').addClass('btnNewHighlighted');
        }
    });
    $('#DvSegment').on('select', function (event) {
        if (event.args) {
            if ($('#ChkHideonAdvFilter').prop('checked') == false) {
                if ($("#DvAdvanceFilter").is(":hidden"))
                    $("#DvAdvanceFilter").show(1000);
            }

            $('#BtnExecute').removeClass('btnNew');
            $('#BtnExecute').addClass('btnNewHighlighted');
        }
    });
    $("#wait").css("display", "block");
    setTimeout(function () {
        BindReport();
        $("#wait").css("display", "none");
    }, 1000);

    $('#BtnExecute').click(function () {
        $(document).ajaxStart(function () {
            $("#wait").css("display", "block");
        });

        $(document).ajaxComplete(function () {
            $("#wait").css("display", "none");
        });

        BindReport();
        $("#DvAdvanceFilter").hide(1000);

        $('#BtnExecute').removeClass('btnNewHighlighted');
        $('#BtnExecute').addClass('btnNew');
    });

    //$('#BtnPrint').click(function () {

    //    var ReportType = GetText('DvReportGroup');
    //    printpage('DvReportPrint', ReportType)

    //});

    $('#BtnExport').click(function () {
        var ReportType = "";//GetText('DvReportGroup');
        ExportExcel('DvReportPrint', ReportType)
    });

    //$('#BtnPrintCrystal').click(function () {
    //    var Status = GetValue('DvStatus');
    //    var ReportType = GetValue('DvReportType');

    //    if (Status != 1 && ReportType == 1) {
    //        $("#DvReportTypeSelecor").dialog({
    //            autoOpen: true,
    //            modal: true,
    //            draggable: false,
    //            resizable: false,
    //            width: 350,
    //            position: ['center', 'center'],
    //            show: 'blind',
    //            hide: 'blind',
    //            buttons: {
    //                "Ok": function () {
    //                    PrinCrystalReport();
    //                    $(this).dialog("close");
    //                },
    //                "Cancel": function () {
    //                    $(this).dialog("close");
    //                }
    //            }
    //        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    //    } else {

    //        PrinCrystalReport();
    //    }



    //});
});
function OnLoadCallMethod(Compcode, ApiPort) {
    URLCTRL = ApiPort;

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "0");
    $('#TxtFromDate').val('01-Apr-2020');

    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "30");
    $('#TxtToDate').val('31-Mar-2021');

    //var DataRepType = [
    //       { DataId: "0", DataValue: "Summary" },
    //       { DataId: "1", DataValue: "Detail" },
    //];

    // $("#DvReportType").jqxComboBox({ selectedIndex: 0, source: DataRepType, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 100, width: 100, placeHolder: 'Report Type..' });

    //var DataRepGrp = [
    //       { DataId: "Premises", DataValue: "Premises" },
    //       { DataId: "Status", DataValue: "Status" },
    //       { DataId: "Premises C", DataValue: "Premises C&P" },
    //       { DataId: "Buyer", DataValue: "Buyer" },
    //       { DataId: "Buyer C", DataValue: "Buyer C&P" },
    //       { DataId: "Buyer (Style Count)", DataValue: "Buyer (Style Count)" },
    //       { DataId: "Buyer (Style Count)  C", DataValue: "Buyer (Style Count)  C&P" },
    //       { DataId: "PD Merchant", DataValue: "Sample Merchant" },
    //       { DataId: "Prod Merchant", DataValue: "Prod Merchant" },
    //       { DataId: "BuyerBrand", DataValue: "Buyer + Brand" },
    //];

    //$("#DvReportGroup").jqxComboBox({ selectedIndex: 0, source: DataRepGrp, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Report Group..' });
    //$("#DvReportGroup").jqxComboBox('val', 'BuyerBrand');

    var DataRepStatus = [
        { DataId: "3", DataValue: "All" },
         { DataId: "0", DataValue: "Un Shipped" },
         { DataId: "1", DataValue: "Cancelled" },
         { DataId: "2", DataValue: "Hold" },
    ];

    $("#DvStatus").jqxComboBox({ source: DataRepStatus, selectedIndex: 1, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Status..' });
    $("#DvStatus").jqxComboBox('val', 0);


    var DataSegment = [
         { DataId: "0", DataValue: "Accessories" },
         { DataId: "1", DataValue: "Home Furnishing" },
         { DataId: "2", DataValue: "Knitted" },
         { DataId: "3", DataValue: "Woven" },
    ];

    $("#DvSegment").jqxComboBox({ selectedIndex: 0, source: DataSegment, checkboxes: true, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Segment..' });
    $("#DvSegment").jqxComboBox('checkAll');


    //var DataSegment = [
    //     { DataId: "3", DataValue: "Weekly" },
    //     { DataId: "1", DataValue: "Monthly" },
    //     { DataId: "5", DataValue: "Quarterly" },
    //     { DataId: "6", DataValue: "Half-yearly" },
    //];

    //$("#DvGroupDate").jqxComboBox({ selectedIndex: 0, source: DataSegment, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Date Group..' });
    //$("#DvGroupDate").jqxComboBox('val', 1);

    var DataDelDate = [
          { DataId: "1", DataValue: "Ex-Factory" },
          { DataId: "2", DataValue: "Ex-Country" },
    ];
    $("#DvDelDateType").jqxComboBox({ selectedIndex: 1, source: DataDelDate, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 100, placeHolder: 'Del.Date..' });

    BindBuyer();
    BindPremises();
    $("#HCompcode").val(Compcode);
    $("#DvBrand").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Brand..' });
    $("#DvDivision").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Division..' });
    $("#DvSMerchandiser").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Sample Merchant..' });
    $("#DvProdMerchandiser").jqxComboBox({ selectedIndex: 0, source: null, displayMember: "DataValue", valueMember: "DataId", dropDownWidth: 250, dropDownHeight: 250, width: 150, placeHolder: 'Prod.Merchant..' });
    BindSampleMerchant();
    BindProdMerchant();
    BindSeason();
}
function BindBuyer() {
    BindPartyApi("DvBuyer", 1, { dropDownWidth: 300, checkboxes: true, dropDownHeight: 250, width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindBrand(BuyerId) {
    BindBrandApi("DvBrand", BuyerId, { dropDownWidth: 200, width: 150, height: 25, placeHolder: 'Brand ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindPremises() {
    var Compcode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {
            var DataSource = response.d;
            $("#DvPremises").jqxComboBox({ selectedIndex: -1, source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Premises..' });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindDivision() {
    var Buyers = GetMultipleValue('DvBuyer');

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDivision",
        contentType: "application/json; charset=utf-8",
        data: { Buyers: JSON.stringify(Buyers) },
        dataType: "json",
        success: function (response) {
            var DataSource = response.d;
            $("#DvDivision").jqxComboBox({ source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Division..' });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindSeason() {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindSeason",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {
            var DataSource = response.d;
            $("#DvSeason").jqxComboBox({ source: DataSource, displayMember: "DataValue", valueMember: "DataId", dropDownHeight: 230, dropDownWidth: 230, width: 150, placeHolder: 'Season..' });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindSampleMerchant() {
    BindUserApi("DvSMerchandiser", 1, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Sample Mer ...', searchMode: 'containsignorecase', autoComplete: true });
}
function BindProdMerchant() {
    BindUserApi("DvProdMerchandiser", 2, { dropDownWidth: 250, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Prod. Mer ...', searchMode: 'containsignorecase', autoComplete: true });
}

function BindReport() {

    var ReportType = "0";// GetValue('DvReportType');
    var ReportGroup = "";// GetValue('DvReportGroup');
    var Premises = GetValue('DvPremises');
    var BuyerIds = GetMultipleValue('DvBuyer');
    var Buyers = GetMultipleText('DvBuyer');
    var Fromdate = $("#TxtFromDate").val();
    var ToDate = $("#TxtToDate").val();
    var Status = GetValue('DvStatus');
    var Segment = GetMultipleValue('DvSegment');
    var SegmentText = GetMultipleText('DvSegment');
    var Brand = GetValue('DvBrand');
    var Division = GetValue('DvDivision');
    var SMerchandiser = GetValue('DvSMerchandiser');
    var ProdMerchandiser = GetValue('DvProdMerchandiser');
    var GroupDate = "0";//GetValue('DvGroupDate');
    var DelDateType = GetValue('DvDelDateType');
    var Season = GetValue('DvSeason');
    var SampleMerchantName = GetText('DvSMerchandiser');
    var ProdMerchandiserName = GetText('DvProdMerchandiser');
    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);

    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");

    var GroupWithData = [];
    $.each($("input[name='WithData']:checked"), function () {
        GroupWithData.push($(this).val());
    });

    var project = ((GetValue('DvStatus') == '2' || GetValue('DvStatus') == '7') ? 1 : 0);

    var WithData = GroupWithData.join(",");

    if (ReportGroup == "Buyer C" || ReportGroup == "Buyer (Style Count)" || ReportGroup == "Buyer (Style Count)  C")
        ReportGroup = "Buyer";

    var GridJdata = new Array();
    GridJdata[0] = {
        "GroupDate": GroupDate
        , "ReportType": ReportType
        , "ReportGroup": ReportGroup
        , "Premises": Premises
        , "BuyerIds": BuyerIds
        , "Buyers": Buyers
        , "Fromdate": Fromdate
        , "ToDate": ToDate
        , "Status": Status
        , "Segment": Segment
        , "SegmentText": SegmentText
        , "Brand": Brand
        , "Division": Division
        , "SMerchandiser": SMerchandiser
        , "ProdMerchandiser": ProdMerchandiser
        , "DataGroupBy": DataGroupBy
        , "WithData": WithData
        , "ChkQC_Qty": ChkQC_Qty
        , "DelDateType": DelDateType
        , "Season": Season
        , "SampleMerchantName": SampleMerchantName
        , "project": project
        , "ProdMerchandiserName": ProdMerchandiserName
    }
    $("#DvReport").empty();
    $("#DvReportPrint").empty();

    var URLnew = URLCTRL + "BuyerOrder_report/" + "BindOrderFabAccReport";

    $.ajax({
        type: "GET",
        url: URLnew,
        data: { modal: JSON.stringify(GridJdata) },
        success: function (data) {
            $.each(data, function (key, item) {
                $("#DvReport").empty();
                $("#DvReportPrint").empty();
                $("#DvReport").append(item.table1);

                $("#DvReportPrint").append(item.table1.replace('personDataTable', 'personDataTable2'));

                var table = $('#personDataTable').DataTable({
                    "scrollY": "450px",
                    "scrollX": "1000px",
                    "scrollCollapse": true,
                    "paging": false,
                    "bFilter": false,
                    "bInfo": false,
                    "ordering": false,
                    //"footerCallback": function (row, data, start, end, display) {
                    //    var api = this.api(), data;

                    //    var i = 3, j = 0, TCol = 0;
                    //    if (ReportGroup == "BuyerBrand")
                    //        i = 4;

                    //    for (i ; i <= data[0].length; i++) {
                    //        TCol = 0;
                    //        for (j = 1; j < data.length; j++) {
                    //            TCol += parseInt($("#ah-" + j + "-" + i).text());
                    //        }
                    //        $(api.column((i - 1)).footer()).html(TCol);
                    //    }
                    //}
                });

                //if (ReportType == 0) {
                //    if (ReportGroup == "BuyerBrand") {
                //        Merge(2, 'personDataTable');
                //    }
                //    Merge(1, 'personDataTable');

                //    if (ReportGroup == "BuyerBrand") {
                //        Merge(2, 'personDataTable2');
                //    }
                //    Merge(1, 'personDataTable2');
                //}



            })

        }
    });
}

function printpage(Ctrl, title) {

    var panel = $("#" + Ctrl).html();//.toString().replace('cellpadding="0"', 'cellpadding="2"');


    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style>  @page    {   size:  auto;      margin: 0mm;  }  @media print {a:after {display: none !important;}}');
    printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
    printWindow.document.write('</style>');

    printWindow.document.write('<title>' + title + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel);
    printWindow.document.write('</body></html>');

    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);

    return false;
}

function ExportExcel(Ctrl, title) {

    $("#" + Ctrl).find("a").removeAttr("href");
    //   $("td:hidden,th:hidden", "#" + Ctrl).remove();

    $(".TDHide").remove();

    var panel = $("#" + Ctrl).html().toString().replace('cellpadding="0"', 'cellpadding="2"');

    window.open('data:application/vnd.ms-excel,' + encodeURIComponent(panel));
}
function PrinCrystalReport() {

    var ReportType = "0";// GetValue('DvReportType');
    var ReportGroup = "";// GetValue('DvReportGroup');
    var Premises = GetValue('DvPremises');
    var BuyerIds = GetMultipleValue('DvBuyer');
    var Buyers = GetMultipleText('DvBuyer');
    var Fromdate = $("#TxtFromDate").val();
    var ToDate = $("#TxtToDate").val();
    var Status = GetValue('DvStatus');
    var Segment = GetMultipleValue('DvSegment');
    var SegmentText = GetMultipleText('DvSegment');
    var Brand = GetValue('DvBrand');
    var Division = GetValue('DvDivision');
    var SMerchandiser = GetValue('DvSMerchandiser');
    var ProdMerchandiser = GetValue('DvProdMerchandiser');
    var GroupDate = "0";// GetValue('DvGroupDate');
    var DelDateType = GetValue('DvDelDateType');
    var Season = GetValue('DvSeason');
    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");
    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);


    //var GroupWithData = [];
    //$.each($("input[name='WithData']:checked"), function () {
    //    GroupWithData.push($(this).val());
    //});

    var WithData = 0;
    WithData = $("input[name='WithData']:checked").val();
    if (typeof WithData === 'undefined')
        WithData = 0;

    var ReportTypeSelecor = 0;
    ReportTypeSelecor = $("input[name='ReportTypeSelector']:checked").val();
    if (typeof ReportTypeSelecor === 'undefined')
        ReportTypeSelecor = 0;


    var KeyNo = "";
    var URl = "";

    if (Status == "1")
        WithData = "1";

    URl = "/Reports/PrintReport.aspx?ReportType=" + ReportType + "&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
    URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + SegmentText + "";
    URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "&GroupDate=" + GroupDate + "";
    URl += "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "&DelDateType=" + DelDateType + "&Season=" + Season + "&QC_Qty=" + ChkQC_Qty + "";
    // var URl = "/Reports/PrintReport.aspx?KeyNo=" + KeyNo + "&ReportName=BOReport";
    window.open(URl, "popUpWindow" + ReportType, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    if (Status != "1" & ReportType != "1") {
        URl = "/Reports/PrintReport.aspx?ReportType=2&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
        URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + SegmentText + "";
        URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "&GroupDate=" + GroupDate + "";
        URl += "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "&DelDateType=" + DelDateType + "&Season=" + Season + "&QC_Qty=" + ChkQC_Qty + "";
        window.open(URl, "popUpWindowSec" + ReportType, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    }

    return false;

}