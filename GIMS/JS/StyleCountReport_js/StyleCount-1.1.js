var URL = "StyleCountReport.aspx";
var URL2 = "";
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

    $("#txtFromDate").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();
    $("#txtToDate").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();

    event("DDLPremises", "DDL_Premises", "DVPremises", "txtPremises", DVPremises, 2, LoadData);
    event("DDLBuyerMerch", "DDL_BuyerMerch", "DVBuyerMerch", "txtBuyerMerch", DVBuyerMerch, 4, LoadData);
    event("DDLBrand", "DDL_Brand", "DVBrand", "txtBrand", DVBrand, 0, LoadData);
    //event("DDLStyleNo", "DDL_StyleNo", "DVStyleNo", "txtStyleNo", DVStyleNo, 5, LoadData);
    //event("DDLKeyNo", "DDL_KeyNo", "DVKeyNo", "txtKeyNo", DVKeyNo, 0, LoadData);

    LoadData(1);
    setTimeout(function () {
        LoadData(2);
        // GetKeyNo();
        BindReport(5);
    }, 500)



    $("#ddl_Status").change(function () {
        if ($("#ddl_Status").find("option:selected").val() == "1" || $("#ddl_DateType").find("option:selected").val() == "6") {
            $("#txtToDate").show();
        }
        else {
            $("#txtToDate").hide();
        }

        Blank();
        $("#btnView").removeClass('btnNew');
        $("#btnView").addClass('btnNewHighlighted');
    })

    $("#ddl_GraphType").change(function () {
        //Blank();
        if ($("#ddl_DateType").find("option:selected").val() == "1")
            LoadData(3);
        else
            LoadData(2);
    })

    $("#txtToDate").change(function () {
        $("#btnView").removeClass('btnNew');
        $("#btnView").addClass('btnNewHighlighted');
    });
    $("#txtFromDate").change(function () {
        Blank();
        LoadData(2);
        $("#btnView").removeClass('btnNew');
        $("#btnView").addClass('btnNewHighlighted');
    });

    $("#ddl_DateType").change(function () {
        if ($("#ddl_DateType").find("option:selected").val() == "0"
            || $("#ddl_DateType").find("option:selected").val() == "1"
            || $("#ddl_Status").find("option:selected").val() == "1"
            || $("#ddl_DateType").find("option:selected").val() == "6") {
            $("#txtToDate").show();
        }
        else {
            $("#txtToDate").hide();
        }

        if ($("#ddl_DateType").find("option:selected").val() == "6") {
            $("#btnExcel").show();
        }
        else {
            $("#btnExcel").hide();
        }

        

        Blank();
        // alert();
        //  if($("#ddl_DateType").find("option:selected").val() == "1")
        LoadData(2);
    })

    $("#btnView").click(function () {
        BindReport(5);
        $("#btnView").removeClass('btnNewHighlighted');
        $("#btnView").addClass('btnNew');
    })

    $("#btnExcel").click(function () {
        BindReport(7);
        $("#btnView").removeClass('btnNewHighlighted');
        $("#btnView").addClass('btnNew');
    })

    if ($("#ddl_Status").find("option:selected").val() == "1") {
        $("#txtToDate").show();
    }
    else {
        $("#txtToDate").hide();
    }
    $("#txtToDate").show();
  

});
function printpage() {
    var HeaderName = "";
    var ReportType = $("#HReportType").val();
    if (ReportType == 0)
        HeaderName = "Bugeting";
    else
        HeaderName = "Order_Booking";

    var panel = document.getElementById("dvBugeting");

    var printWindow = window.open('', '', "left=100,top=50,width=0,height=0");

    printWindow.document.write('<html moznomarginboxes="" mozdisallowselectionprint=""><head><title>Style Detail</title><body>');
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

    printWindow.document.write('<br/>' + panel.innerHTML);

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

    $(".cBuyerMerch").prop('checked', false);
    $("#BuyerMerchSelAll").prop('checked', false);

    $(".cBrand").prop('checked', false);
    $("#BrandSelAll").prop('checked', false);
}
//function OnLoadMethod(ApiPort) {
//    URL2 = ApiPort;
//    BindReport();
//}
function OnLoadCallEditMethod(Fdate, TDate, ReportType) {
    $("#HReportType").val(ReportType);
    $("#txtFromDate").val(Fdate);
    $("#txtToDate").val(TDate);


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

    if (BindType == "1") {
        $('#DVPremises').find('label').remove();
        $('#DVPremises').find('br').remove();
    }

    if (BindType == "2") {
        $('#DVBuyerMerch').find('label').remove();
        $('#DVBuyerMerch').find('br').remove();
        $("#txtBuyerMerch").val('-Select-');
    }

    if (BindType == "4") {
        $('#DVBrand').find('label').remove();
        $('#DVBrand').find('br').remove();
        $("#txtBrand").val('-Select-');
    }

    //if (BindType == "4") {
    //    $('#DVStyleNo').find('label').remove();
    //    $('#DVStyleNo').find('br').remove();
    //}

    //if (BindType == "5") {
    //    $('#DVKeyNo').find('label').remove();
    //    $('#DVKeyNo').find('br').remove();
    //}

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            BindType: JSON.stringify(BindType), Compcode: JSON.stringify(CompCode), IsBuyer: JSON.stringify(IsBuyer), FromDate: JSON.stringify(FromDate)
            , ToDate: JSON.stringify(ToDate)
            , DateFillter: JSON.stringify(DateFillter), ShippedStatus: JSON.stringify(ShippedStatus)
            , BuyerID: JSON.stringify(BuyerID), BrandID: JSON.stringify(BrandID), StyleNo: JSON.stringify(StyleNo)
        },
        dataType: "json",
        async: false,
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
            else if (BindType == "4") {
                $('#DVBrand').append("<br/>");
                $.each(response.d, function () {
                    $('#DVBrand').append($("<label><input type='checkbox' id='ChkBrand' class='cBrand' name='Brand' value=" +
                        this.DataId + " onchange='CheckOption(\"cBrand\", \"BrandSelAll\",\"txtBrand\",\"HBrandId\",\"- Select -\");' />&nbsp;&nbsp;" +
                        this.DataValue + " </br id='RBSB'></label>"));
                });
            }
            //else if (BindType == "4") {
            //    $('#DVStyleNo').append("<br/>");
            //    $.each(response.d, function () {
            //        $('#DVStyleNo').append($("<label><input type='checkbox' id='ChkStyleNo' class='cStyleNo' name='StyleNo' value=" +
            //            this.DataId + " onchange='CheckOption(\"cStyleNo\", \"StyleNoSelAll\",\"txtStyleNo\",\"HStyleNoId\",\"- Select -\");' />&nbsp;&nbsp;" +
            //            this.DataValue + " </br id='RBSST'></label>"));
            //    });
            //}
            //else if (BindType == "5") {
            //    $('#DVKeyNo').append("<br/>");
            //    $.each(response.d, function () {
            //        $('#DVKeyNo').append($("<label><input type='checkbox' id='ChkKeyNo' class='cKeyNo' name='KeyNo' value=" +
            //            this.DataId + " onchange='CheckOption(\"cKeyNo\", \"KeyNoSelAll\",\"txtKeyNo\",\"HKeyNoId\",\"- Select -\");' />&nbsp;&nbsp;" +
            //            this.DataValue + " </br id='RBSST'></label>"));
            //    });
            //}

            //SetGraph();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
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
                //  SetGraph();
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

    $("#btnView").removeClass('btnNew');
    $("#btnView").addClass('btnNewHighlighted');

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

//function AutoOpen() {
function AutoOpen(keynumber, mattype) {
    var $dialog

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
                  height: 330,
                  width: 400,
                  title: ""

              });

    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "white").css("padding-left", "15px").css("font-family", "Calibri");

}
function BindReport(BindType) {

  //  var BindType = "5";
    var IsBuyer = $("#ddl_GraphType").find("option:selected").val(); //$("input[name='GraphType']:checked").val();
    var CompCode = $('#HPremisesId').val();

    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();
    var DateFillter = $("#ddl_DateType").find("option:selected").val(); //$("input[name='DateType']:checked").val();
    var ShippedStatus = $("#ddl_Status").find("option:selected").val();
    var BuyerID = $("#HBuyerMerchId").val();
    var BrandID = $("#HBrandId").val();
    var StyleNo = $("#txtStyleNo").val();
    var count = 0;
    var StrRep = "";

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            BindType: JSON.stringify(BindType), Compcode: JSON.stringify(CompCode), IsBuyer: JSON.stringify(IsBuyer), FromDate: JSON.stringify(FromDate)
            , ToDate: JSON.stringify(ToDate)
            , DateFillter: JSON.stringify(DateFillter), ShippedStatus: JSON.stringify(ShippedStatus)
            , BuyerID: JSON.stringify(BuyerID), BrandID: JSON.stringify(BrandID), StyleNo: JSON.stringify(StyleNo)
        },
        dataType: "json",
        async: true,
            success: function (response) {
                if (BindType == 5) {
                    $("#dvBugeting").empty();
                    $("#dvBugeting").append(response.d);
                }
                if (BindType == 7) {
               

                    window.open('data:application/vnd.ms-excel;filename=WIP; ,' + encodeURIComponent(response.d));

                }
            
            //$.each(response.d, function () {

            //    if (count == 0) {
            //        //StrRep = " <div style='width:100%;font-weight:bold;font-size: 16px;text-align:center' > " + item.Company + " </div> ";

            //        StrRep += '<table id="tblBugetingData" class="table" style="width: 1100px; font-size: 13px;text-align:right;" cellspacing="2" cellpadding="2" border="1" >';

            //        //StrRep += " <thead> <tr>";
            //        //StrRep += "<th style='text-align:left; font-size: 10px' colspan='2'>Based On :- Order Booking Date </th>";
            //        //StrRep += "<th style='text-align:center;' colspan='6'> <b> List Of Orders All Orders- Buyer Wise </b>Date from " + FDate + " to " + TDate + "   </th>";
            //        //StrRep += "<th style='text-align:right;font-size: 10px' colspan='3' >Report Criteria :- Order Booking Date</th>";
            //        //StrRep += "</tr>";


            //        StrRep += "<thead><tr style='border-bottom: solid 1px #000000;height:25px;' class='headerColor'>";
            //        StrRep += "<th style='text-align:Center;font-weight:bold' RowSpan=2 >MONTH</th>";
            //        StrRep += "<th style='text-align:Center;font-weight:bold' Colspan='2' >UP TO 1000</th>";
            //        StrRep += "<th style='text-align:Center;font-weight:bold' Colspan='2' >1001 to 2000</th>";
            //        StrRep += "<th style='text-align:Center;font-weight:bold' Colspan='2' >2001 to 3000</th>";
            //        StrRep += "<th style='text-align:Center;font-weight:bold' Colspan='2' >3001 to 4000</th>";
            //        StrRep += "<th style='text-align:Center;font-weight:bold' Colspan='2' >4001 to 5000</th>";
            //        StrRep += "<th style='text-align:Center;font-weight:bold' Colspan='2' > 5000 ABOVE </th>";
            //        StrRep += "<th style='text-align:Center;font-weight:bold' RowSpan=2 >TOTAL</th>";
            //        StrRep += "</tr>";
            //        StrRep += "<tr style='border-bottom: solid 1px #000000;height:25px;' class='headerColor'>";
            //        StrRep += "<th style='text-align:right;font-weight:bold' > Count </th>";
            //        StrRep += "<th style='text-align:right;font-weight:bold' > Qty </th>";

            //        StrRep += "<th style='text-align:right;font-weight:bold' > Count </th>";
            //        StrRep += "<th style='text-align:right;font-weight:bold' > Qty </th>";

            //        StrRep += "<th style='text-align:right;font-weight:bold' > Count </th>";
            //        StrRep += "<th style='text-align:right;font-weight:bold' > Qty </th>";

            //        StrRep += "<th style='text-align:right;font-weight:bold' > Count </th>";
            //        StrRep += "<th style='text-align:right;font-weight:bold' > Qty </th>";

            //        StrRep += "<th style='text-align:right;font-weight:bold' > Count </th>";
            //        StrRep += "<th style='text-align:right;font-weight:bold' > Qty </th>";

            //        StrRep += "<th style='text-align:right;font-weight:bold' > Count </th>";
            //        StrRep += "<th style='text-align:right;font-weight:bold' > Qty </th>";

            //        StrRep += "</tr>";
            //        StrRep += "</tr> </thead> <tbody>";

            //        count = 1;
            //    }

            //    StrRep += "<tr>";
            //    StrRep += "<td style='text-align:Left;'>" + this.Month + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Count_UPTo_1000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Sum_UPTo_1000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Count_1001_2000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Sum_1001_2000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Count_2001_3000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Sum_2001_3000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Count_3001_4000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Sum_3001_4000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Count_4001_5000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Sum_4001_5000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Count_Above_5000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Sum_Above_5000 + "</td>";
            //    StrRep += "<td style='text-align:right;'>" + this.Total + "</td>";
            //    StrRep += "</tr>";
            //});
            //StrRep += " </tbody> </table>";

            //$("#dvBugeting").append(StrRep.toString());
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
