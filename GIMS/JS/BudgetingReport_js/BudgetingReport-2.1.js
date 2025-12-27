var URL = "SummaryReport.aspx";
var URL2 = "";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {

    
});

function ready() {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    $("#txtFromDate").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();
    $("#txtToDate").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();

    event("DDLPremises", "DDL_Premises", "DVPremises", "txtPremises", DVPremises, 2, LoadData);
    event("DDLBuyerMerch", "DDL_BuyerMerch", "DVBuyerMerch", "txtBuyerMerch", DVBuyerMerch, 3, LoadData);
    event("DDLBrand", "DDL_Brand", "DVBrand", "txtBrand", DVBrand, 4, LoadData);
    event("DDLStyleNo", "DDL_StyleNo", "DVStyleNo", "txtStyleNo", DVStyleNo, 5, LoadData);
    event("DDLKeyNo", "DDL_KeyNo", "DVKeyNo", "txtKeyNo", DVKeyNo, 0, LoadData);

    LoadData(1);
    setTimeout(function () {
        LoadData(2);

    }, 500)

    $("#ddl_Status").change(function () {
        if ($("#ddl_Status").find("option:selected").val() == "1") {
            $("#txtToDate").show();
        }
        else {
            $("#txtToDate").hide();
        }
    })

    $("#ddl_GraphType").change(function () {
        Blank();
        LoadData(2);
    })

    $("#txtFromDate").change(function () {
        Blank();
        LoadData(2);

    })
    $("#ddl_DateType").change(function () {
        Blank();

    })

    $("#btnView").click(function () {
        BindBugeting('', 0);
        // GetKeyNo();
    })
}

function printpage() {
    var HeaderName = "";
    var ReportType = $("#HReportType").val();
    if (ReportType == 0)
        HeaderName = "Bugeting";
    else
        HeaderName = "Order_Booking";

    var panel = document.getElementById("dvBugeting");

    var printWindow = window.open('', '', "left=100,top=50,width=0,height=0");

    printWindow.document.write('<html moznomarginboxes="" mozdisallowselectionprint=""><head><title>IE Stock</title><body>');
    printWindow.document.write("<style type='text/css'> @page    {   size : landscape;      margin: 2mm;  };  ");

    printWindow.document.write(" @media print{ .headerColor { background-color: #c0c0c0 !important;   -webkit-print-color-adjust: exact; }  } ");

    printWindow.document.write("  .headerColor { background-color: #c0c0c0;  }  table thead {display: table-header-group;margin-top:20px;}  table tfoot { display: table-footer-group;}  table tbody { display: table-row-group;}  .page-break { page-break-before:always;}");
    printWindow.document.write(".MainHeading {  font-family: Tahoma;  font-size: 16px; font-weight: bold;margin-top:20px;   }");
    printWindow.document.write('.table { font: normal 12px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
    printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
    printWindow.document.write(".MainTable {font: normal 14px tahoma;border-collapse: collapse;} ");
    printWindow.document.write("#pageFooter {display: table-footer-group; } #pageFooter:after { counter-increment: page;   content: 'Page ' counter(page);}");


    printWindow.document.write(" [background-color] { z-index: 0; position: relative; -webkit-print-color-adjust: exact !important; } ");
    printWindow.document.write(" [background-color] canvas { display: block; position:absolute;z-index: -1;top: 0;left: 0;width: 100%;height: 100%;} ");

    printWindow.document.write(" </style> </head><body style='-webkit-print-color-adjust: exact !important;'>");

    printWindow.document.write(panel.innerHTML);

    printWindow.document.write(' <script>  var containers = document.querySelectorAll("[background-color]"); ');

    printWindow.document.write(" for (i = 0; i < containers.length; i++) {  ");
    printWindow.document.write("     var container = containers[i];  ");
    printWindow.document.write("     container.insertAdjacentHTML('beforeend', '<canvas id='canvas-' + i + ''></canvas>'); ");
    printWindow.document.write("    var color = container.getAttribute('background-color'); ");
    printWindow.document.write("     container.style.backgroundColor = color;         ");
    printWindow.document.write("    var canvas = document.getElementById('canvas-' + i); ");
    printWindow.document.write("     canvas.width = container.offsetWidth; ");
    printWindow.document.write("    canvas.height = container.offsetHeight; ");
    printWindow.document.write("  var ctx = canvas.getContext('2d'); ");
    printWindow.document.write("  ctx.fillStyle = color; ");
    printWindow.document.write("  ctx.fillRect(0, 0, canvas.width, canvas.height); ");
    printWindow.document.write("  } </script> ");

    printWindow.document.write('</body></html>');
    printWindow.document.close();

    //var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    //printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    //printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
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

    //printWindow.document.write('</style><title>' + HeaderName + '</title>');
    //printWindow.document.write('</head><body>');
    //printWindow.document.write(panel.innerHTML);
    //printWindow.document.write('</body></html>');
    //printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    return false;

}


function Blank() {
    $("#HBuyerMerchId").val('');
    $("#HBrandId").val('');
    $("#HStyleNoId").val('');
    $("#txtKeyNo").val('');
    $("#txtBuyerMerch").val('');
    $("#txtBrand").val('');
    $("#txtStyleNo").val('');
    $("#txtKeyNo").val('');
}
//function OnLoadMethod(ApiPort) {
//    URL2 = ApiPort;
//    BindReport();
//}
function OnLoadCallEditMethod(DDate, FDate, ApiPort, ReportType, Bud_Dashboard) {
    ready();

    $("#HReportType").val(ReportType);
    $("#HBud_Dashboard").val(Bud_Dashboard);
    
    URL2 = ApiPort;
    $("#txtFromDate").val(DDate);
    $("#txtToDate").val(DDate);
    // BindReport();
    if (ReportType == 1) {
        $("#txtFromDate").val(FDate);
        $("#ddl_DateType").val(2).find('option:selected');
        $("#ddl_DateType").attr('disabled', 'disabled');

        $("#txtToDate").show();
        $("#txtFromDate").css('width', '65px').css('font-size', '11px');
        $("#txtToDate").css('width', '65px').css('font-size', '11px');
        $("#DDLPremises").css('width', '100px');
        $("#DvPremises").css('width', '100px');
        $("#txtPremises").css('width', '100px');
    }

    BindBugeting('', Bud_Dashboard);
    //if (Bud_Dashboard == "1") {
    //  //  $(".Bud_Dashboard").hide();
    //    BindBugeting('', Bud_Dashboard);
    //}
    //else {
    //    GetKeyNo();
    //}


}


var LoadData = function Bind(BindType) {

    var IsBuyer = $("#ddl_GraphType").find("option:selected").val(); //$("input[name='GraphType']:checked").val();
    var CompCode = $('#HPremisesId').val();

    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();
    var DateFillter = $("#ddl_DateType").find("option:selected").val(); //$("input[name='DateType']:checked").val();
    var ShippedStatus = $("#ddl_Status").find("option:selected").val();
    var BuyerID = $("#HBuyerMerchId").val();
    var BrandID = $("#HBrandId").val();
    var StyleNo = $("#txtStyleNo").val();
    var KeyNo = $("#txtKeyNo").val();
    if (BindType == "1") {
        $('#DVPremises').find('label').remove();
        $('#DVPremises').find('br').remove();
    }

    if (BindType == "2") {
        $('#DVBuyerMerch').find('label').remove();
        $('#DVBuyerMerch').find('br').remove();
    }

    if (BindType == "3") {
        $('#DVBrand').find('label').remove();
        $('#DVBrand').find('br').remove();
    }

    if (BindType == "4") {
        $('#DVStyleNo').find('label').remove();
        $('#DVStyleNo').find('br').remove();
    }

    if (BindType == "5") {
        $('#DVKeyNo').find('label').remove();
        $('#DVKeyNo').find('br').remove();
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            BindType: JSON.stringify(BindType), Compcode: JSON.stringify(CompCode), IsBuyer: JSON.stringify(IsBuyer), FromDate: JSON.stringify(FromDate)
            , ToDate: JSON.stringify(ToDate)
            , DateFillter: JSON.stringify(DateFillter), ShippedStatus: JSON.stringify(ShippedStatus)
            , BuyerID: JSON.stringify(BuyerID), BrandID: JSON.stringify(BrandID), StyleNo: JSON.stringify(StyleNo), KeyNo: JSON.stringify(KeyNo)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            if (BindType == "1") {
                $('#DVPremises').append("<br/>");
                var i = 0;
                $.each(response.d, function () {
                    if (i == 0) {
                        $('#DVPremises').append($("<label><input type='checkbox' id='ChkPremises' class='cPremises' name='PremisesNo' Checked='Checked' value=" +
                            this.DataId + " onchange='CheckOption(\"cPremises\", \"PremisesSelAll\",\"txtPremises\",\"HPremisesId\",\"- Select -\");' />&nbsp;&nbsp;" +
                            this.DataValue + " </br id='RBS'></label>"));
                        $('#HPremisesId').val(this.DataId);
                    }
                    else {
                        $('#DVPremises').append($("<label><input type='checkbox' id='ChkPremises' class='cPremises' name='PremisesNo'  value=" +
                            this.DataId + " onchange='CheckOption(\"cPremises\", \"PremisesSelAll\",\"txtPremises\",\"HPremisesId\",\"- Select -\");' />&nbsp;&nbsp;" +
                            this.DataValue + " </br id='RBS'></label>"));
                    }
                    i += 1;
                });
                CheckOption("cPremises", "PremisesSelAll", "txtPremises", "HPremisesId", "- Select -");
            }
            else if (BindType == "2") {
                $('#DVBuyerMerch').append("<br/>");
                $.each(response.d, function () {
                    $('#DVBuyerMerch').append($("<label><input type='checkbox' id='ChkBuyerMerch' class='cBuyerMerch' name='BuyerMerch'  value=" +
                        this.DataId + " onchange='CheckOption(\"cBuyerMerch\", \"BuyerMerchSelAll\",\"txtBuyerMerch\",\"HBuyerMerchId\",\"- Select -\");' />&nbsp;&nbsp;" +
                        this.DataValue + " </br id='RBSS'></label>"));
                });
            }
            else if (BindType == "3") {
                $('#DVBrand').append("<br/>");
                $.each(response.d, function () {
                    $('#DVBrand').append($("<label><input type='checkbox' id='ChkBrand' class='cBrand' name='Brand' value=" +
                        this.DataId + " onchange='CheckOption(\"cBrand\", \"BrandSelAll\",\"txtBrand\",\"HBrandId\",\"- Select -\");' />&nbsp;&nbsp;" +
                        this.DataValue + " </br id='RBSB'></label>"));
                });
            }
            else if (BindType == "4") {
                $('#DVStyleNo').append("<br/>");
                $.each(response.d, function () {
                    $('#DVStyleNo').append($("<label><input type='checkbox' id='ChkStyleNo' class='cStyleNo' name='StyleNo' value=" +
                        this.DataId + " onchange='CheckOption(\"cStyleNo\", \"StyleNoSelAll\",\"txtStyleNo\",\"HStyleNoId\",\"- Select -\");' />&nbsp;&nbsp;" +
                        this.DataValue + " </br id='RBSST'></label>"));
                });
            }
            else if (BindType == "5") {
                $('#DVKeyNo').append("<br/>");
                $.each(response.d, function () {
                    $('#DVKeyNo').append($("<label><input type='checkbox' id='ChkKeyNo' class='cKeyNo' name='KeyNo' value=" +
                        this.DataId + " onchange='CheckOption(\"cKeyNo\", \"KeyNoSelAll\",\"txtKeyNo\",\"HKeyNoId\",\"- Select -\");' />&nbsp;&nbsp;" +
                        this.DataValue + " </br id='RBSST'></label>"));
                });
            }

            //SetGraph();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function GetKeyNo() {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    var IsBuyer = $("#ddl_GraphType").find("option:selected").val(); //$("input[name='GraphType']:checked").val();
    var CompCode = $('#HPremisesId').val();

    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();
    var DateFillter = $("#ddl_DateType").find("option:selected").val(); //$("input[name='DateType']:checked").val();
    var ShippedStatus = $("#ddl_Status").find("option:selected").val();
    var BuyerID = $("#HBuyerMerchId").val();
    var BrandID = $("#HBrandId").val();
    var StyleNo = $("#HStyleNoId").val();
    var KeyNo = $("#txtKeyNo").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetKeyNumber",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(CompCode), RadioBtn_Buyer: JSON.stringify(IsBuyer), txt_DateFrom: JSON.stringify(FromDate)
            , txt_DateTo: JSON.stringify(ToDate)
            , RadioBtn_Dates: JSON.stringify(DateFillter), ShippedStatus: JSON.stringify(ShippedStatus)
            , BuyerID: JSON.stringify(BuyerID), BrandID: JSON.stringify(BrandID)
            , StyleID: JSON.stringify(StyleNo), KeyNo: JSON.stringify(KeyNo)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            BindReport(response.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

}


function event(MainDDL, DIV_DDL, DIVDDL, TextObject, ctrl, BindPara, funcToExecute) {
    $("#" + MainDDL).click(function () {
        $("#" + DIV_DDL).slideToggle();
    });


    $("#" + DIVDDL).mouseout(function (event) {

        var list = traverseChildren(ctrl);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }

        $("#" + DIV_DDL).slideToggle();

        if ($("#" + TextObject).val() != $('#' + MainDDL).attr('title')) {
            if (BindPara != 0) {
                funcToExecute(BindPara);
            }
            else {
                SetGraph();
            }
            $('#' + MainDDL).attr('title', $("#" + TextObject).val());
        }


    });
    $("#" + TextObject).click(function () {
        $("#" + DIV_DDL).slideToggle();
    });

    $("#" + TextObject).keyup(function () {
        var filter = $(this).val(), count = 0;
        $("#" + DIVDDL + " label").each(function () {
            if ($(this).text().search(new RegExp(filter, "i")) < 0) {
                $(this).hide();
            } else {
                $(this).show();
            }
        });
    });
}

function CheckOption(OptionClass, SelectAllID, TextObject, SelectedValueID, DefaultValue) {

    var CheckedData = $("." + OptionClass + ":checked").length;
    var AllData = $("." + OptionClass).length;

    if (CheckedData == AllData) {
        $("#" + SelectAllID).prop("checked", true);
    }
    else {
        $("#" + SelectAllID).prop("checked", false);
    }

    var text = "";
    var Values = "";
    $("." + OptionClass + ":checked").each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#" + SelectedValueID).val(Values);
    $('#' + TextObject).attr('title', text);

    if (text != '') {
        $('#' + TextObject).val(text);
    }
    else {
        $('#' + TextObject).val(DefaultValue);

    }
}
function CheckedAll(OptionClass, SelectAllID, TextObject, SelectedValueID, DefaultValue) {

    $("." + OptionClass).prop('checked', $("#" + SelectAllID).prop('checked'));
    var text = "";
    var Values = "";
    $("." + OptionClass + ':checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });
    $('#' + SelectedValueID).val(Values);
    ///$('#DDLPremises').attr('title', text);
    $('#' + TextObject).attr('title', text);
    if (text != '') {
        $('#' + TextObject).val(text);
        $('#' + TextObject).attr('title', text);
    }
    else {
        $('#' + TextObject).val(DefaultValue);
    }

}
function traverseChildren(elem) {
    var children = [];
    var q = [];
    q.push(elem);
    while (q.length > 0) {
        var elem = q.pop();
        children.push(elem);
        pushAll(elem.children);
    }
    function pushAll(elemArray) {
        for (var i = 0; i < elemArray.length; i++) {
            q.push(elemArray[i]);
        }
    }
    return children;
}

function BindReport(KeyNumber) {
    var ReportType = $("#HReportType").val();

    if (ReportType == 1)
        OrderBookingReport(KeyNumber);
    else
        BindBugeting(KeyNumber, 0);

    //if (ReportType == 0)
    //    BindBugeting(KeyNumber);
    //else if (ReportType == 1)

}

function BindBugeting(KeyNumber, Bud_Dashboard) {
    //formData = new FormData();
    //formData.append('KeyNo', KeyNumber);

    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });

    var IsBuyer = $("#ddl_GraphType").find("option:selected").val(); //$("input[name='GraphType']:checked").val();
    var CompCode = $('#HPremisesId').val();

    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();
    var DateFillter = $("#ddl_DateType").find("option:selected").val(); //$("input[name='DateType']:checked").val();
    var ShippedStatus = $("#ddl_Status").find("option:selected").val();
    var BuyerID = $("#HBuyerMerchId").val();
    var BrandID = $("#HBrandId").val();
    var StyleNo = $("#HStyleNoId").val();
    var KeyNo = $("#txtKeyNo").val();

    var RateType = $("#ddlRateType").find("option:selected").val();

    var ddlBudgetType = $("#ddlBudgetPer").find("option:selected").val();
    var BudPer = $("#txtBudPer").val();

    var ddlQtyPer = $("#ddlQtyPer").find("option:selected").val();
    var txtQtyPer = $("#txtQtyPer").val();
    var BudgetFilter = $("#ddlFilterType").find("option:selected").val();

    if (KeyNumber != "") {
        IsBuyer = 1;
        CompCode = '';
        FromDate = '';
        ToDate = '';
        DateFillter = 1;
        ShippedStatus = 0;
        BuyerID = 0;
        BrandID = 0;
        StyleNo = 0;
        KeyNo = KeyNumber;
        RateType = '';
        ddlBudgetType = 0;
        BudPer = 0;
        ddlQtyPer = 0;
        txtQtyPer = 0;
        BudgetFilter = "";

    }
    else {
        IsBuyer = $("#ddl_GraphType").find("option:selected").val();
        CompCode = $('#HPremisesId').val();
        FromDate = $("#txtFromDate").val();
        ToDate = $("#txtToDate").val();
        DateFillter = $("#ddl_DateType").find("option:selected").val();
        ShippedStatus = $("#ddl_Status").find("option:selected").val();
        BuyerID = $("#HBuyerMerchId").val();
        BrandID = $("#HBrandId").val();
        StyleNo = $("#HStyleNoId").val();
        KeyNo = $("#txtKeyNo").val();
    }
    //var Bud_Dashboard = $("#HBud_Dashboard").val();

    $("#dvBugeting").empty();
    $.ajax(
        {
            type: "GET",
            url: URL + "/Get_BudgetingSummary",
            contentType: "application/json; charset=utf-8",
            data: {
                ShippedStatus: JSON.stringify(ShippedStatus), RadioBtn_Buyer: JSON.stringify(IsBuyer)
                , Compcode: JSON.stringify(CompCode), txt_DateFrom: JSON.stringify(FromDate)
                , txt_DateTo: JSON.stringify(ToDate)
                , RadioBtn_Dates: JSON.stringify(DateFillter)
                , BuyerID: JSON.stringify(BuyerID), BrandID: JSON.stringify(BrandID)
                , StyleID: JSON.stringify(StyleNo), KeyNo: JSON.stringify(KeyNo)
                , RateType: JSON.stringify(RateType)
                , BudgetType: JSON.stringify(ddlBudgetType), BudPer: JSON.stringify(BudPer)
                , Bud_Dashboard: JSON.stringify(Bud_Dashboard)
                , QtyType: JSON.stringify(ddlQtyPer), Qty: JSON.stringify(txtQtyPer), BudgetFilter: JSON.stringify(BudgetFilter)
            },
            dataType: "json",
            async: true,

            //type: "GET",
            //url: URL2 + "Budgeting/Get_BudgetingSummary",          
            //data: { Key_Numbers: KeyNumber },
            //// data: formData,
            //success: function (data) {
            success: function (response) {
                $("#dvBugeting").append(response.d);

                // var tbl = '<table id="tblBugetingData" style="width: 1100px; font-size: 11px;text-align:left" cellspacing="0" cellpadding="2" >';
                //// $.each(data, function (key, item) {
                //     $.each(response.d, function () {

                //     tbl += '<tr> ';
                //     tbl += '<td style="width:80px;border-left:1px solid;border-top:1px solid;border-bottom:1px dashed;font-weight: bold; " >Our Ref. No.</td>';

                //     tbl += ' <td style="width:190px;border-top:1px solid;border-bottom:1px dashed;">' + this.KEY_NUMBER + ' ' + this.ORDER_DATE + '</td> ';
                //     tbl += ' <td class="InHead" style="width:65px;border-top:1px solid;border-left:1px solid;border-bottom:1px dashed;font-weight: bold;" >Fabric</td> ';
                //     tbl += ' <td class="InHead" style="width:220px;border-top:1px solid;border-bottom:1px dashed;" >' + this.FABRIC + ' </td> ';
                //     tbl += ' <td class="InHead" style="width:150px;border-top:1px solid;border-left:1px solid;border-bottom:1px solid;text-align:center;font-weight: bold;" rowspan="4"> ';


                //     if (this.SpecSheetID != "")
                //         tbl += ' <img alt="Sketch" style="height: 102px;width: 100px;" src="../../../ImageGenerator/getBOMimg.aspx?id=' + this.SpecSheetID + '" /> ';
                //     else
                //         tbl += ' Sketch ';

                //     tbl += ' </td> ';
                //     tbl += ' <td class="InHead" style="width:150px;border-top:1px solid;border-left:1px solid;border-bottom:1px solid;text-align:center;font-weight: bold;" rowspan="4"> ';

                //     if (this.SpecSheetID != "")
                //         tbl += ' <img alt="Garment Image" style="height: 102px;width: 100px" src="../../../ImageGenerator/getBOMimg2.aspx?id=' + this.SpecSheetID + '"  /> ';
                //     else
                //         tbl += ' Garment Image ';

                //     tbl += ' </td> ';

                //     tbl += ' <td class="InHead"  style="border-bottom:1px solid;" rowspan="4"> ';
                //     tbl += ' <table style="width: 100%; font-size: 9px;text-align:left; " class="main" border="1" cellspacing="0" cellpadding="1" > ';
                //     tbl += ' <tr style="font-weight:bold;"> ';
                //     tbl += ' <td >Cost</td> ';
                //     tbl += ' <td style="text-align:right;">Allocated</td> ';
                //     tbl += ' <td style="text-align:right;">%</td> ';
                //     tbl += ' </tr> ';
                //     tbl += ' <tr>';
                //     tbl += ' <td onclick=AutoOpen(\"' + this.KEY_NUMBER + '\",\"F\") ><u>Fabric</u></td>';
                //     //tbl += ' <td onClick=AutoOpen(' + item.KEY_NUMBER + ',F) >Fabric</td>';
                //     tbl += ' <td style="text-align:right;">' + this.FabAllocate.toFixed(2) + '</td> ';
                //     tbl += ' <td style="text-align:right;">' + this.FabAllocatePer.toFixed(2) + '</td> ';
                //     tbl += ' </tr> ';
                //     tbl += ' <tr>';
                //     tbl += ' <td  onclick=AutoOpen(\"' + this.KEY_NUMBER + '\",\"A\") ><u>Accessory</u></td> ';
                //     tbl += ' <td style="text-align:right;">' + this.AccAllocate.toFixed(2) + '</td> ';
                //     tbl += ' <td style="text-align:right;">' + this.AccAllocatePer.toFixed(2) + '</td> ';
                //     tbl += ' </tr> ';
                //     tbl += ' <tr> ';
                //     tbl += ' <td  onclick=AutoOpen(\"' + this.KEY_NUMBER + '\",\"P\") ><u>Production</u></td> ';
                //     tbl += ' <td style="text-align:right;">' + this.ProdAllocate.toFixed(2) + '</td> ';
                //     tbl += ' <td style="text-align:right;">' + this.ProdAllocatePer.toFixed(2) + '</td> ';
                //     tbl += ' </tr> ';
                //     tbl += ' <tr> ';
                //     tbl += ' <td  onclick=AutoOpen(\"' + this.KEY_NUMBER + '\",\"O\") ><u>Other</u></td>';
                //     tbl += ' <td style="text-align:right;">' + this.OtherAllocate.toFixed(2) + '</td> ';
                //     tbl += ' <td style="text-align:right;">' + this.OtherAllocatePer.toFixed(2) + '</td> ';
                //     tbl += ' </tr> ';
                //     tbl += ' <tr style="background-color: #c0c0c0;font-weight:bold;"> ';
                //     tbl += ' <td>Total</td> ';
                //     tbl += ' <td style="text-align:right;">' + this.TotalAllocate.toFixed(2) + '</td> ';
                //     tbl += ' <td style="text-align:right;">' + this.TotalAllocatePer.toFixed(2) + '</td> ';
                //     tbl += '  </tr> ';
                //     tbl += ' </table> ';
                //     tbl += ' </td>';
                //     tbl += ' </tr>';

                //     tbl += ' <tr >';
                //     tbl += ' <td style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Buyer</td>';
                //     tbl += '  <td style="border-bottom:1px dashed;">' + this.BuyerAlias + ' </td>';
                //     tbl += ' <td class="InHead" style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Desc.</td>';
                //     tbl += ' <td class="InHead" style="border-bottom:1px dashed;" >' + this.long_description + '  <span style="padding-left:30px;">' + this.TOTAL_QUANTITY + ' ' + this.Qty_Unit + '</span> </td>';
                //     tbl += ' </tr>';

                //     tbl += ' <tr >';
                //     tbl += ' <td style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;"  >Style</td>';
                //     tbl += ' <td style="border-bottom:1px dashed;">' + this.STYLENO + '</td>';
                //     tbl += ' <td class="InHead" style="border-left:1px solid;font-weight: bold;border-bottom:1px dashed;" >Avg. Rate </td>';
                //     tbl += ' <td class="InHead" style="border-bottom:1px dashed;" >' + this.Avg_Rate_Nu + ' ' + this.Currency_Type + ' ' + this.DELVERY_TERM + ' ' + this.Approx + ' <span style="float: right;width: 80px;"><b> Conv.</b> ' + this.Ccurr_conv + '</span> </td>';
                //     tbl += ' </tr>';

                //     tbl += ' <tr >';
                //     tbl += ' <td style="border-left:1px solid;border-bottom:1px solid;font-weight: bold;"  >Samp / Prod.</td>';
                //     tbl += ' <td Style="border-bottom:1px solid;" >' + this.Merchant + '/' + this.ProdMerchant + ' </td>';
                //     tbl += ' <td Style="border-bottom:1px solid;border-left:1px solid;font-weight: bold;" class="InHead" >Ex-Factory</td>';
                //     tbl += ' <td Style="border-bottom:1px solid;" class="InHead" >' + this.Ex_Factory_Date + ' <span style="float: right;width: 80px;"><b> SMV</b> ' + this.SMV + ' </span> </td>';
                //     tbl += ' </tr>';

                // });


                // tbl += "</table>";
                // $("#dvBugeting").append(tbl.toString());
                $(document).ajaxComplete(function () {
                    $("#wait").css("display", "none");
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
                $(document).ajaxComplete(function () {
                    $("#wait").css("display", "none");
                });
            }
        });
}
//function AutoOpen() {
function AutoOpen(keynumber, mattype) {
    var $dialog

    var width = 400;
    var height = 330;

    if (mattype == "B") {
        page = "/ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + keynumber;
        width = 1000;
        height = 700;
    }
    else
        page = "/ExportOrder/Report/Budgeting/DetailReport.aspx?KeyNo=" + keynumber + "&MatType=" + mattype;

    $dialog = $('<div></div>')
              .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
              .dialog({
                  autoOpen: false,
                  modal: true,
                  resizable: false,
                  position: ['center', 'center'],
                  //show: 'blind',
                  //hide: 'blind',
                  height: height,
                  width: width,
                  title: ""

              });

    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "white").css("padding-left", "15px").css("font-family", "Calibri");

}
function OrderBookingReport(KeyNumber) {

    var FDate = $("#txtFromDate").val();
    var TDate = $("#txtToDate").val();
    var Isproject = "5";
    var Merchantids = 0;
    var BuyerIds = 0;

    var BuyerMer = $("#ddl_GraphType").find('option:selected').val();
    if (BuyerMer == 1)
        Merchantids = $("#HBuyerMerchId").val();
    else
        BuyerIds = $("#HBuyerMerchId").val();

    var PremisesId = $("#HPremisesId").val();
    var BuyerMerchant = $("#HBuyerMerchId").val();
    var BrandId = $("#HBrandId").val();
    var StyleId = $("#HStyleNoId").val();
    var KeyNoId = $("#HKeyNoId").val();

    $.ajax(
        {
            type: "GET",
            url: URL2 + "Budgeting/GetOrderBookingDetail",

            data: { FDate: FDate, TDate: TDate, Isproject: Isproject, PremisesId: PremisesId, BuyerIds: BuyerIds, Merchantids: Merchantids, BrandId: BrandId, StyleId: StyleId, KeyNoId: KeyNoId },
            success: function (data) {
                $("#dvBugeting").empty();

                var StrRep = '';

                var BuyerName
                var TotOrderQty = 0;
                var TotBalQty = 0;
                var CountRow = 0;

                var GTotOrderQty = 0;
                var GTotBalQty = 0;
                var count = 0;

                $.each(data, function (key, item) {

                    if (count == 0) {
                        StrRep = " <div style='width:100%;font-weight:bold;font-size: 16px;text-align:center' > " + item.Company + " </div> ";


                        StrRep += '<table id="tblBugetingData" class="table" style="width: 1100px; font-size: 13px;text-align:left" cellspacing="0" cellpadding="0" border="1" >';

                        StrRep += " <thead> <tr>";
                        StrRep += "<th style='text-align:left; font-size: 10px' colspan='2'>Based On :- Order Booking Date </th>";
                        StrRep += "<th style='text-align:center;' colspan='6'> <b> List Of Orders All Orders- Buyer Wise </b>Date from " + FDate + " to " + TDate + "   </th>";
                        StrRep += "<th style='text-align:right;font-size: 10px' colspan='3' >Report Criteria :- Order Booking Date</th>";
                        StrRep += "</tr>";


                        StrRep += "<tr style='border-bottom: solid 1px #000000;height:25px;' class='headerColor'>";
                        StrRep += "<th style='text-align:left;font-weight:bold'>Booking</br> Date</th>";
                        StrRep += "<th style='text-align:left;font-weight:bold'>Style No</th>";
                        StrRep += "<th style='text-align:left;font-weight:bold'>Key Number</th>";
                        StrRep += "<th style='text-align:left;font-weight:bold'>Merchant</th>";
                        StrRep += "<th style='text-align:left;font-weight:bold'>Description</th>";
                        StrRep += "<th style='text-align:left;font-weight:bold'>Ex-Factory</br>(Max)</th>";
                        StrRep += "<th style='text-align:right;font-weight:bold'>Order Qty</th>";
                        StrRep += "<th style='text-align:right;font-weight:bold'>Shipped </br>Qty</th>";
                        StrRep += "<th style='text-align:right;font-weight:bold'>Bal Qty</th>";
                        StrRep += "<th style='text-align:left;font-weight:bold'>Shipped </br>Date</th>";
                        StrRep += "<th style='text-align:left;font-weight:bold'>Status</th>";
                        StrRep += "</tr> </thead> <tbody>";

                        count = 1;
                    }

                    if (BuyerName != item.BuyerAlias) {

                        if (CountRow != 0) {
                            StrRep += "<tr>";
                            StrRep += "<td style='text-align:right;font-weight:bold' colspan='6'>Total For " + BuyerName + "</td>";
                            StrRep += "<td style='text-align:right;font-weight:bold'>" + TotOrderQty + "</td>";
                            StrRep += "<td style='text-align:right;'></td>";
                            StrRep += "<td style='text-align:right;font-weight:bold'>" + TotBalQty + "</td>";
                            StrRep += "<td style='text-align:left;'></td>";
                            StrRep += "<td style='text-align:left;'></td>";
                            StrRep += "</tr>";

                            TotOrderQty = 0;
                            TotBalQty = 0;

                        }


                        StrRep += "<tr>";
                        StrRep += "<td style='text-align:left;font-weight:bold' colspan='11'>" + item.BuyerAlias + "</td>";
                        StrRep += "</tr>";
                        BuyerName = item.BuyerAlias;
                    }


                    StrRep += "<tr>";
                    StrRep += "<td style='text-align:left;'>" + item.ORDER_DATE + "</td>";
                    StrRep += "<td style='text-align:left;'>" + item.STYLENO + "</td>";
                    StrRep += "<td style='text-align:left;'>" + item.KEY_NUMBER + "</td>";
                    StrRep += "<td style='text-align:left;'>" + item.Merchant + "</td>";
                    StrRep += "<td style='text-align:left;'>" + item.long_description + "</td>";
                    StrRep += "<td style='text-align:left;'>" + item.Ex_Factory_Date + "</td>";
                    StrRep += "<td style='text-align:right;'>" + item.TOTAL_QUANTITY + "</td>";
                    StrRep += "<td style='text-align:right;'>" + (item.Shipped_Quantity == "0" ? "" : item.Shipped_Quantity) + "</td>";
                    StrRep += "<td style='text-align:right;'>" + item.BalQty + "</td>";
                    StrRep += "<td style='text-align:left;'>" + item.ShippedDate + "</td>";
                    StrRep += "<td style='text-align:left;'>" + item.Status + "</td>";
                    StrRep += "</tr>";

                    TotOrderQty += parseFloat(item.TOTAL_QUANTITY);
                    TotBalQty += parseFloat(item.BalQty);

                    GTotOrderQty += parseFloat(item.TOTAL_QUANTITY);
                    GTotBalQty += parseFloat(item.BalQty);

                    CountRow += 1;

                });

                if (CountRow != 0) {
                    StrRep += "<tr>";
                    StrRep += "<td style='text-align:right;font-weight:bold' colspan='6'>Total For " + BuyerName + "</td>";
                    StrRep += "<td style='text-align:right;font-weight:bold'>" + TotOrderQty + "</td>";
                    StrRep += "<td style='text-align:right;'></td>";
                    StrRep += "<td style='text-align:right;font-weight:bold'>" + TotBalQty + "</td>";
                    StrRep += "<td style='text-align:left;'></td>";
                    StrRep += "<td style='text-align:left;'></td>";
                    StrRep += "</tr>";
                }

                StrRep += "<tr>";
                StrRep += "<td style='text-align:right;font-weight:bold' colspan='6'>Grand Total</td>";
                StrRep += "<td style='text-align:right;font-weight:bold'>" + GTotOrderQty + "</td>";
                StrRep += "<td style='text-align:right;'></td>";
                StrRep += "<td style='text-align:right;font-weight:bold'>" + GTotBalQty + "</td>";
                StrRep += "<td style='text-align:left;'></td>";
                StrRep += "<td style='text-align:left;'></td>";
                StrRep += "</tr>";

                StrRep += " </tbody> </table>";
                $("#dvBugeting").append(StrRep.toString());
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
