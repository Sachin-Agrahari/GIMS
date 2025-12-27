$(document).ready(function () {
    SetupDropdown("ddlSegment");

    $('#ddlReportType').change(function () {

        var ReportType = $("#ddlReportType").find("option:selected").val();
        if (ReportType == 0) {
            $('#TrDetailGrouping').hide();
            $('#TDShow1').show();
            $('#TDShow2').show();
            $('#TDHide1').hide();
            $('#TDHide2').hide();
            $('#TrWithData').show();

        }
        else {
            $('#TrDetailGrouping').show();
            $('#TDHide1').show();
            $('#TDHide2').show();
            $('#TDShow1').hide();
            $('#TDShow2').hide();
            $('#TrWithData').hide();
        }
    });

    $("#BtnReportExecute").click(function () {
        BindReport(2);
    });

    $('#BtnPrint').click(function () {
        var ReportType = $("#ddlReportType").val() == null ? "" : $("#ddlReportType").val().toString();
        printpage('DvReportPrint', ReportType)

    });

    $('#BtnExport').change(function () {
        // var ReportType = $("#ddlReportType").val() == null ? "" : $("#ddlReportType").val().toString();
        // ExportExcel('DvReportPrint', ReportType)
        //  Export();

    });

    $('#ddlExportData').change(function () {
        // Export();
        var ReportType = $("#ddlExportData").find("option:selected").val();
        if (ReportType != 2) {
            BindReport(ReportType);
        }
        $("#ddlExportData").val(2).find("option:selected");
    });


    $('#BtnPrintCrystal').click(function () {
        //FunCheckSession();
        //var Status = GetValue('DvStatus');

        var ReportType = $("#ddlReportType").val() == null ? "" : $("#ddlReportType").val().toString();
        //Status != 1 && 
        if (ReportType == 1) {
            $("#DvReportTypeSelecor").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                width: 350,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                buttons: {
                    "Ok": function () {
                        PrinCrystalReport();
                        $(this).dialog("close");
                    },
                    "Cancel": function () {
                        $(this).dialog("close");
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


        } else {

            PrinCrystalReport();
        }

    });

    BindReport(2);
});

function Export(ExportType) {
    var ReportType = $("#ddlReportType").val() == null ? "" : $("#ddlReportType").val().toString();
    ExportExcel('DvReportPrint', ReportType, ExportType)


}

function OnLoadCallMethod(Compcode, ApiPort, ReportType, ReportGroup, Status, DelDateType, FromDate, ToDate, Buyer, PDMerchant) {
    URLCTRL = ApiPort;

    //var SelBuyer = [];
    //var array_Buyer = Buyer.split(",");
    //for (var index = 0; index < array_Buyer.length; index++) {
    //    SelBuyer.push(array_Buyer[index]);
    //}
    if (Buyer != "")
        window.parent.SelectOption("ddlMasterBuyer", Buyer);
    //var SelCompCode = [];
    //SelCompCode.push(Compcode);
    if (Compcode != "")
        window.parent.SelectOption("ddlMasterPremises", Compcode);

    if (PDMerchant != "")
        window.parent.SelectOption("ddlMasterPDMerchant", PDMerchant);

    $("#ddlReportType option[value='" + ReportType + "']").attr("selected", "selected");
    $('#ddlReportType').multiselect('rebuild');

    $("#ddlReportGroup option[value='" + ReportGroup + "']").attr("selected", "selected");
    $('#ddlReportGroup').multiselect('rebuild');

    $("#ddlStatus  option[value='" + Status + "']").attr("selected", "selected");
    $('#ddlStatus').multiselect('rebuild');

    $("#ddlDelDateType option[value='" + DelDateType + "']").attr("selected", "selected");
    $('#ddlDelDateType').multiselect('rebuild');

    if (FromDate != "")
        $("#txtFrom", window.parent.document).val(FromDate);

    if (ToDate != "")
        $("#txtTo", window.parent.document).val(ToDate);

}

function SetupDropdown(ctrl) {
    $('#' + ctrl).multiselect({
        buttonWidth: '100%',
        maxHeight: 300,
        includeSelectAllOption: true,
        enableFiltering: true,
        enableCaseInsensitiveFiltering: true
    });

    $('#' + ctrl).multiselect('rebuild');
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

function ExportExcel(Ctrl, title, ExportType) {

    $("#" + Ctrl).find("a").removeAttr("href");
    //   $("td:hidden,th:hidden", "#" + Ctrl).remove();

    $(".TDHide").remove();

    var panel = $("#" + Ctrl).html().toString().replace('cellpadding="0"', 'cellpadding="2"');
    if (ExportType != 1)
        panel += $(".dataTables_scrollFoot").html().toString();

    window.open('data:application/vnd.ms-excel,' + encodeURIComponent(panel));
}

function OpenHistory(Style, key_number) {
    $("#dvHistoryReport").html('');

    $.ajax({
        type: "POST",
        url: URL + "/HistoryBudgeting",
        dataType: 'json',
        async: false,
        data: "{ Key_number:" + JSON.stringify(key_number) + ",Style:" + JSON.stringify(Style) + " }",
        contentType: "application/json; charset=utf-8",
        success: function (response) {

            $("#dvHistoryReport").html(response.d);

            $("#dvHistoryPopup").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                width: 1000,
                height: 400,
                position: ['center', 'center'],
                title: 'History'
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue")
                .css("padding-left", "15px").css("font-family", "Calibri");


        },
        error: function (textStatus, errorThrown) {
            Success = false;//doesnt goes here

        }
    });
}

function BindReport(ExportType) {

    var Fromdate = $("#txtFrom", window.parent.document).val();
    var ToDate = $("#txtTo", window.parent.document).val();
    var Premises = $("#ddlMasterPremises", window.parent.document).val() == null ? "" : $("#ddlMasterPremises", window.parent.document).val().toString();

    var BuyerIds = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).val().toString();
    var Buyers = "";// $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).find("option:selected").text().toString();

    $("#ddlMasterBuyer option:selected", window.parent.document).each(function () {
        var $this = $(this);
        if ($this.length) {
            var selText = $this.text();
            Buyers += selText + ',';
        }
    });

    var Brand = $("#ddlMasterBrand", window.parent.document).val() == null ? "" : $("#ddlMasterBrand", window.parent.document).val().toString();
    var Division = $("#ddlMasterDivision", window.parent.document).val() == null ? "" : $("#ddlMasterDivision", window.parent.document).val().toString();
    var Season = "";// $("#ddlMasterSeason", window.parent.document).val() == null ? "" : $("#ddlMasterSeason", window.parent.document).val().toString();

    $("#ddlMasterSeason option:selected", window.parent.document).each(function () {
        var $this = $(this);
        if ($this.length) {
            var selText = $this.text();
            Season += selText + ',';
        }
    });

    var SMerchandiser = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).val().toString();
    var ProdMerchandiser = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).val().toString();

    var SampleMerchantName = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).text().toString();
    var ProdMerchandiserName = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).text().toString();

    var DESCRIPTION = "";// $("#ddlMasterDesc", window.parent.document).val() == null ? "" : $("#ddlMasterDesc", window.parent.document).val().toString();

    $("#ddlMasterDesc option:selected", window.parent.document).each(function () {
        var $this = $(this);
        if ($this.length) {
            var selText = $this.text();
            DESCRIPTION += selText + ',';
        }
    });

    var ReportType = $("#ddlReportType").val() == null ? "" : $("#ddlReportType").val().toString();
    var ExportExcel = 0;

    if (ExportType != 2) {
        ReportType = ExportType;
        ExportExcel = 1;
    }

    var GroupDate = $("#ddlGroupDate").val() == null ? "" : $("#ddlGroupDate").val().toString();
    var ReportGroup = $("#ddlReportGroup").val() == null ? "" : $("#ddlReportGroup").val().toString();
    var Status = $("#ddlStatus").val() == null ? "" : $("#ddlStatus").val().toString();
    var Segment = $("#ddlSegment").val() == null ? "" : $("#ddlSegment").val().toString();
    var SegmentText = $("#ddlSegment").val() == null ? "" : $("#ddlSegment").val().toString();
    var DelDateType = $("#ddlDelDateType").val() == null ? "" : $("#ddlDelDateType").val().toString();


    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);
    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");

    var WithData = "0";
    if ($("#ChkValue").is(':checked')) {
        var GroupWithData = [];
        $.each($("input[name='WithDataVaue']:checked"), function () {
            GroupWithData.push($(this).val());
        });
        WithData = GroupWithData.join(",");
    }



    var project = ((Status == '2' || Status == '7') ? 1 : 0);

    if (ReportGroup == "Buyer C")//|| ReportGroup == "Buyer (Style Count)" || ReportGroup == "Buyer (Style Count)  C"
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
        , "Export": ExportExcel
        , "UserName": "developer"
        , "TBD": 0
    }
     
    if (ExportType == 2)
        $("#DvReport").empty();
    $("#DvReportPrint").empty();

    var URLnew = URLCTRL + "BuyerOrder_report/" + "BindBuyerOrderReport";

    $.ajax({
        type: "GET",
        url: URLnew,
        data: { modal: JSON.stringify(GridJdata) },
        success: function (data) {
            $.each(data, function (key, item) {
                if (ExportType == 2) {


                    $("#DvReport").empty();
                    $("#DvReport").append(item.table2);

                    var table = $('#personDataTable').DataTable({
                        "scrollY": "450px",
                        "scrollX": true,
                        "scrollCollapse": true,
                        "paging": false,
                        "bFilter": false,
                        "bInfo": false,
                        "ordering": false,
                        "footerCallback": function (row, data, start, end, display) {
                            var api = this.api(), data;
                            if (ReportType == 0) {
                                var i = 3, j = 0, TCol = 0;
                                if (ReportGroup == "BuyerBrand" || ReportGroup == "BuyingHouse Buyer" || ReportGroup == "BuyerWashProcess")
                                    i = 4;

                                for (i ; i <= data[0].length; i++) {
                                    TCol = 0;
                                    var Link = "";
                                    for (j = 1; j <= data.length; j++) {
                                        TCol += parseInt($("#ah-" + j + "-" + i).text().replace(/,/g, ''));
                                        Link = $("#ah-" + j + "-" + i).attr("onclick");
                                    }

                                   // var Link = "javascript:window.open('ShippedOrders/Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=1-Apr-2022&TDate=30-Apr-2022&IsProjected=1&Season=&DelDateType=1&Buyer=BELK&Brand=TRUE CRAFT&ReportType=BuyerBrand&Segment=Accessories,Home Furnishing,Knitted,Woven&Type=PCS&BuyerID=&QcQty=1&Status=2&WithValue=0','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                                    var URL = '<a href="javascript:void(0);" onclick="'+ Link + '">'+ TCol + '</a>';
                                    $(api.column((i - 1)).footer()).html(URL);
                                }
                            }
                        }
                    });

                    if (ReportType == 0) {
                        if (ReportGroup == "BuyerBrand" || ReportGroup == "BuyingHouse Buyer") {
                            Merge(2, 'personDataTable');
                        }
                        //if (ReportGroup == "BuyerWashProcess")
                        //    Merge(3, 'personDataTable');
                        Merge(1, 'personDataTable');

                        if (ReportGroup == "BuyerBrand" || ReportGroup == "BuyingHouse Buyer") {
                            Merge(2, 'personDataTable2');
                        }
                        Merge(1, 'personDataTable2');
                    }

                    if (ReportType == 1 && DelDateType == 5) {
                        Merge(3, 'personDataTable');
                        Merge(2, 'personDataTable');
                    }
                }

                $("#DvReportPrint").empty();
                $("#DvReportPrint").append(item.table2.replace('personDataTable', 'personDataTable2'));

                if (ExportType != 2)
                    Export(ExportType);

            })

        }
    });
}

function PrinCrystalReport() {


    var Fromdate = $("#txtFrom", window.parent.document).val();
    var ToDate = $("#txtTo", window.parent.document).val();
    var Premises = $("#ddlMasterPremises", window.parent.document).val() == null ? "" : $("#ddlMasterPremises", window.parent.document).val().toString();

    var BuyerIds = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).val().toString();
    var Buyers = $("#ddlMasterBuyer", window.parent.document).val() == null ? "" : $("#ddlMasterBuyer", window.parent.document).text().toString();
    var Brand = $("#ddlMasterBrand", window.parent.document).val() == null ? "" : $("#ddlMasterBrand", window.parent.document).val().toString();
    var Division = $("#ddlMasterDivision", window.parent.document).val() == null ? "" : $("#ddlMasterDivision", window.parent.document).val().toString();
    var Season = $("#ddlMasterSeason", window.parent.document).val() == null ? "" : $("#ddlMasterSeason", window.parent.document).val().toString();

    var SMerchandiser = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).val().toString();
    var ProdMerchandiser = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).val().toString();

    var SampleMerchantName = $("#ddlMasterPDMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterPDMerchant", window.parent.document).text().toString();
    var ProdMerchandiserName = $("#ddlMasterProdMerchant", window.parent.document).val() == null ? "" : $("#ddlMasterProdMerchant", window.parent.document).text().toString();

    var DESCRIPTION = $("#ddlMasterDesc", window.parent.document).val() == null ? "" : $("#ddlMasterDesc", window.parent.document).val().toString();

    var ReportType = $("#ddlReportType").val() == null ? "" : $("#ddlReportType").val().toString();
    var GroupDate = $("#ddlGroupDate").val() == null ? "" : $("#ddlGroupDate").val().toString();
    var ReportGroup = $("#ddlReportGroup").val() == null ? "" : $("#ddlReportGroup").val().toString();
    var Status = $("#ddlStatus").val() == null ? "" : $("#ddlStatus").val().toString();
    var Segment = $("#ddlSegment").val() == null ? "" : $("#ddlSegment").val().toString();
    var SegmentText = $("#ddlSegment").val() == null ? "" : $("#ddlSegment").val().toString();
    var DelDateType = $("#ddlDelDateType").val() == null ? "" : $("#ddlDelDateType").val().toString();

    var GroupArr = [];
    $.each($("input[name='GroupName']:checked"), function () {
        GroupArr.push($(this).val());
    });
    var DataGroupBy = GroupArr.join(",");
    var ChkQC_Qty = ($("#ChkQC_Qty").is(':checked') == true ? 1 : 0);


    var WithData = 0;
    WithData = $("input[name='WithData']:checked").val();
    if (typeof WithData === 'undefined')
        WithData = 0;

    var ReportTypeSelecor = 0;
    ReportTypeSelecor = $("input[name='ReportTypeSelector']:checked").val();
    if (typeof ReportTypeSelecor === 'undefined')
        ReportTypeSelecor = 0;

    var ChkPremisesWiseReport = ($("#ChkPremisesWiseReport").is(':checked') == true ? 1 : 0);
    var ChkPremisesConsolidate = ($("#ChkPremisesConsolidate").is(':checked') == true ? 1 : 0);

    var KeyNo = "";
    var URl = "";

    if (Status == "1")
        WithData = "1";

    URl = "/Reports/ReportGetData.aspx?ReportType=" + ReportType + "&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
    URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + SegmentText + "";
    URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "&GroupDate=" + GroupDate + "";
    URl += "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "&DelDateType=" + DelDateType
        + "&Season=" + Season + "&QC_Qty=" + ChkQC_Qty + "&Consolidate=" + ChkPremisesConsolidate + "";
    // var URl = "/Reports/PrintReport.aspx?KeyNo=" + KeyNo + "&ReportName=BOReport";
    window.open(URl, "popUpWindow" + ReportType, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    if (Status != "1" && ReportType != "1" && ChkPremisesWiseReport == 1) {
        URl = "/Reports/ReportGetData.aspx?ReportType=2&ReportGroup=" + ReportGroup + "&Premises=" + Premises + "";
        URl += "&BuyerIds=" + BuyerIds + "&Fromdate=" + Fromdate + "&ToDate=" + ToDate + "&Status=" + Status + "&SegmentText=" + SegmentText + "";
        URl += "&Brand=" + Brand + "&Division=" + Division + "&SMerchandiser=" + SMerchandiser + "&ProdMerchandiser=" + ProdMerchandiser + "&GroupDate=" + GroupDate + "";
        URl += "&ReportName=BOReport&DataGroupBy=" + DataGroupBy + "&WithData=" + WithData + "&ReportTypeSelecor=" + ReportTypeSelecor + "&DelDateType=" + DelDateType + "&Season=" + Season + "&QC_Qty=" + ChkQC_Qty + "&Consolidate=" + ChkPremisesConsolidate + "";
        window.open(URl, "popUpWindowSec" + ReportType, "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    }

    return false;

}