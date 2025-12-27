$(document).ajaxStart(function () {
    $("#wait").css("display", "block");
});

$(document).ajaxComplete(function () {
    $("#wait").css("display", "none");
});

var URL = "Dashboard.aspx";

function OnLoadCallEditMethod() { }

$(document).ready(function () {


    $('#ddl_Segment').multiselect({
        columns: 1,
        placeholder: 'Select Segment',
        selectAll: false,
        maxwidth: 150,
    });

    $('.clsYear').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();

    $('#txtFDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();

    $('#txtTDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();

    $('#txtFrom1').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();

    $('#txtFrom2').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();

    $('#txtTo1').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();

    $('#txtTo2').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker();


    $('#txtFDate').change(function () {

        //  PopupDialog();
        //  SetGraph('', '', '', 0);
        //  SetGraphQty('', '', '', 0);
        //  SetGraphComparisonQty('', '', '', 0);

    })

    $('#txtTDate').change(function () {

        //  PopupDialog();
        //  SetGraph('', '', '', 0);
        //  SetGraphQty('', '', '', 0);
        //  SetGraphComparisonQty('', '', '', 0);

    })

    $('#txtStyle').keypress(function (event) {
        if (event.which == 13 && $('#txtStyle').val() != "") {

            page = "/TandAapproval/buyerwise-performance.aspx?ID=1&Style_no=" + $('#txtStyle').val() + "";

            var $dialog = $('<div></div>')
                           .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                           .dialog({
                               autoOpen: false,
                               modal: true,
                               resizable: false,
                               position: ['center', 'center'],
                               //show: 'blind',
                               //hide: 'blind',
                               height: 690,
                               width: "98%",
                               title: "Buyer Performance"
                           });
            $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
    })


    //$('#ddl_RepTypeVal').change(function () {

    //    if ($('#ddl_RepTypeVal').find("option:selected").val() == "0")
    //        $('#ddl_PNBVal').hide();
    //    else
    //        $('#ddl_PNBVal').show();
    //    //  PopupDialog();
    //    //SetGraph('', '', '', 0);
    //    //SetGraphQty('', '', '', 0);
    //    //  SetGraphComparisonQty('', '', '', 0);
    //})
    $('#btnView').click(function () {
        SetGraph('', '', '', '', 0, $('#txtFDate').val(), $('#txtTDate').val());
        SetGraphQty('', '', '', '', 0, $('#txtFDate').val(), $('#txtTDate').val());
    })

    $('#btnReport').click(function () {
        $("#div_Graph").empty();
        $("#div_Graph").append($("#HDDiv1_Export").val());
    })

    $('#btnExec').click(function () {
        // SetGraphComparisonQty('', '', '',1,1);
        ClickDialog();
    })

    $('#btnExport1').click(function () {
        window.open('data:application/vnd.ms-excel,' + encodeURIComponent($("#HDDiv1_Export").val()));
    })

    $('#btnExport2').click(function () {
        window.open('data:application/vnd.ms-excel,' + encodeURIComponent($("#HDDiv2_Export").val()));
    })

    $("#div1").click(function () {

        $('#txtFrom1').val($('#txtFDate').val());
        $('#txtTo1').val($('#txtTDate').val());

        $("#GraphType").val("1");
        $("#ddl_RepOnTime").hide();
        //$("#ddl_RepShortShipped").hide();
        $("#ddl_PNBVal").show();
        $("#ddl_Curr").show();

        $(".dv_dateFillter").hide();
        $("#dv_OtherFillter").show();

        SetGraph('', '', '', '', 1, $('#txtFDate').val(), $('#txtTDate').val());
        PopupDialog();
    });

    $("#divQty").click(function () {

        $('#txtFrom1').val($('#txtFDate').val());
        $('#txtTo1').val($('#txtTDate').val());

        $("#GraphType").val("2");
        $("#ddl_RepOnTime").show();
        //$("#ddl_RepShortShipped").show();
        $("#ddl_PNBVal").hide();
        $("#ddl_Curr").hide();
        $(".dv_dateFillter").hide();
        $("#dv_OtherFillter").show();
        SetGraphQty('', '', '', '', 1, $('#txtFDate').val(), $('#txtTDate').val());
        PopupDialog();
    });

    $("#divCompaireValue").click(function () {

        //  $('#txtFrom1').val('01-Apr-2018');
        //  $('#txtTo1').val('31-Mar-2019');
        $('#txtFrom1').val('01-Apr-2019');
        $('#txtTo1').val('31-Mar-2020');


        $("#GraphType").val("3");

        $(".dv_dateFillter").show();
        $("#dv_OtherFillter").hide();
        SetGraphComparisonValue('', '', '', 1, 1);
        PopupDialog();
    });

    $("#divComp").click(function () {

        //   $('#txtFrom1').val('01-Apr-2019');
        //   $('#txtTo1').val('31-Mar-2020');
        $('#txtFrom2').val('01-Apr-2020');
        $('#txtTo2').val('31-Mar-2021');

        $("#GraphType").val("4");

        $(".dv_dateFillter").show();
        $("#dv_OtherFillter").hide();
        SetGraphComparisonQty('', '', '', 1, 1);
        PopupDialog();
    });

    $("#txtFValDate1").change(function () {
        SetGraphComparisonValue('', '', '', 0, 1);
    });
    $("#txtTValDate1").change(function () {
        SetGraphComparisonValue('', '', '', 0, 1);
    });
    $("#txtFValDate2").change(function () {
        SetGraphComparisonValue('', '', '', 0, 1);
    });
    $("#txtTValDate2").change(function () {
        SetGraphComparisonValue('', '', '', 0, 1);
    });
    $("#chkValProjected").change(function () {
        if ($('#chkValProjected').prop("checked"))
            $("#lblShowvalPro").show();
        else
            $("#lblShowvalPro").hide();
        SetGraphComparisonValue('', '', '', 0, 1);
    });
    $("#chkShowValProjected").change(function () {
        SetGraphComparisonValue('', '', '', 0, 1);
    });


    $("#txtFQtyDate1").change(function () {
        SetGraphComparisonQty('', '', '', 0, 1);
    });
    $("#txtTQtyDate1").change(function () {
        SetGraphComparisonQty('', '', '', 0, 1);
    });
    $("#txtFQtyDate2").change(function () {
        SetGraphComparisonQty('', '', '', 0, 1);
    });
    $("#txtTQtyDate2").change(function () {
        SetGraphComparisonQty('', '', '', 0, 1);
    });
    $("#chkQtyProjected").change(function () {
        if ($('#chkQtyProjected').prop("checked"))
            $("#lblShowQtyPro").show();
        else
            $("#lblShowQtyPro").hide();
        SetGraphComparisonQty('', '', '', 0, 1);
    });
    $("#chkShowQtyProjected").change(function () {
        SetGraphComparisonQty('', '', '', 0, 1);
    });
})

function ShowGraph(ApiPort, ShowNo, From1, To1, LoginName, Report) {
    URL = ApiPort;

    if (Report == 1) {

        //BindPartyMultiApi("ddl_Buyer", 1);
        // $('#ddl_Buyer').fSelect();

        BindPartyApi("Dv_Buyer", 1, {
            dropDownWidth: 200, dropDownHeight: 200, width: 150, height: 25, placeHolder: 'Buyer ...'
            , searchMode: 'containsignorecase', autoComplete: true, checkboxes: true
        });
    }

    $('.clsYear').empty();
    var start_year = new Date().getFullYear();
    //for (var i = start_year + 1; i > start_year - 5; i--) {
    //    $('.clsYear').append('<option value="' + i + '">' + i + '</option>');
    //}

    $("#txtFValDate1").val("01-Apr-" + (start_year - 1));
    $("#txtTValDate1").val("31-Mar-" + start_year);
    $("#txtFValDate2").val("01-Apr-" + start_year);
    $("#txtTValDate2").val("31-Mar-" + (start_year + 1));

    $("#txtFQtyDate1").val("01-Apr-" + (start_year - 1));
    $("#txtTQtyDate1").val("31-Mar-" + start_year);
    $("#txtFQtyDate2").val("01-Apr-" + start_year);
    $("#txtTQtyDate2").val("31-Mar-" + (start_year + 1));

    //$('#txtFrom1').val('01-Apr-2019');
    //$('#txtTo1').val('31-Mar-2020');
    //$('#txtFrom2').val('01-Apr-2020');
    //$('#txtTo2').val('31-Mar-2021');

    $("#PopType").val('N');
    BindDropdown("#ddl_Premises");
    //  URL = ApiPort + "Dashboard/";
    ShowHide();
    $("#hdLoginName").val(LoginName);

    if (LoginName.toUpperCase() != 'AJAYGUPTA' && LoginName.toUpperCase() != 'DEVELOPER' && LoginName.toUpperCase() != 'SHYAM' && LoginName.toUpperCase() != 'DILLIP') {
        $("#ddl_RepTypeVal option[value='1']").remove();
    }

    if (ShowNo == 0) {
        $('#btnPrint').hide();
        $('#btnReport').hide();

        //$('#txtFDate').val('23-Feb-2017');
        //$('#txtTDate').val('24-Mar-2017');

        $('#txtFDate').val(From1);
        $('#txtTDate').val(To1);


        $("#ddl_GroupDate").hide();
        SetGraph('', '', '', '', 0, $('#txtFDate').val(), $('#txtTDate').val());
        SetGraphQty('', '', '', '', 0, $('#txtFDate').val(), $('#txtTDate').val());
        SetGraphComparisonQty('', '', '', 0, 1);
        SetGraphComparisonValue('', '', '', 0, 1);
        $("#PopType").val('Y');
    }

    if (ShowNo == 1) {

        if (Report == 1) {
            $('#btnBack').hide();
            $('#btnReport').hide();
            $('#ddl_RepGroupVal').append($("<option value='BuyerBrand' Selected='Selected' >Buyer + Brand</option>"));
        }
        else
            $('#ddl_RepGroupVal').append($("<option value='BuyerBrand'>Buyer + Brand</option>"));

        $('#hdReport').val(Report);
        $('#div_GarphDialog').show();
        $('#txtFrom1').val(From1);
        $('#txtTo1').val(To1);

        $('#txtFDate').val(From1);
        $('#txtTDate').val(To1);

        $("#ddl_RepTypeVal").val("0");
        $("#GraphType").val("2");
        //$("#ddl_RepOnTime").show();
        //$("#ddl_RepShortShipped").show();
        $("#ddl_PNBVal").hide();
        $("#ddl_Curr").hide();
        $(".dv_dateFillter").hide();
        $("#dv_OtherFillter").show();
        SetGraphQty('', '', '', '', 1, From1, To1);
    }
}

function BindDropdown(Ctrl) {
    //var Fabric_Yarn_Ledger = GetParameter(Type); NewModal: JSON.stringify(Fabric_Yarn_Ledger)      

    $.ajax(
        {
            type: "GET",
            url: URL + "/Premises/BindPremises",
            data: { Fillter: "Prod" },
            success: function (data) {

                $(Ctrl).find('option').remove();
                $(Ctrl).append($("<option selected='selected'></option>").attr("value", "").text("-Select-"));

                $.each(data, function (key, item) {
                    $(Ctrl).append($("<option value='" + item.CompCode + "'></option>").text(item.N_CompCode));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function Export() {
    var panel = $("#div_Print").html().toString().replace('cellpadding="0"', 'cellpadding="2"');

    window.open('data:application/vnd.ms-excel,' + encodeURIComponent(panel));
}

function printpage() {


    var Party = "Buyer Order Report";
    // var panel = document.getElementById("div_Graph");

    var panel = $("#div_Print").html().toString().replace('cellpadding="0"', 'cellpadding="2"');


    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');

    // printWindow.document.write('<script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>');
    //  printWindow.document.write('<link href="/css/jquery.dataTables.min.css" rel="stylesheet" />');
    //printWindow.document.write('<script src="/JS/CommnUserControl/jquery.dataTables.min.js"></script>');

    //  printWindow.document.write(' <link href="/css/Stock_ledger_css/ledger.css" rel="stylesheet" />');

    // printWindow.document.write('<link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />');    
    //printWindow.document.write('<script type="text/javascript" src="/JS/CommnUserControl/jquery-1.7.2.js"></script>');
    //printWindow.document.write('<script type="text/javascript" src="/JS/CommnUserControl/Merge.js"></script>');
    printWindow.document.write(' <style>  @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write('a { text-decoration: none ;color:black   }    a:hover    {        color:white;        text-decoration:none;        cursor:pointer;    }');
    printWindow.document.write('</style>');
    //var RepGroup = $("#ddl_RepGroupVal").find("option:selected").val();
    //if (RepGroup == "BuyerBrand")
    //printWindow.document.write(' Merge(2); ');
    //printWindow.document.write(' Merge(1); }); ');

    printWindow.document.write('<title>' + Party + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel);
    printWindow.document.write('</body></html>');
    // printWindow.document.open();
    //printWindow.document.close();

    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);


    return false;

}
function ShowHide() {
    var Reptype = $("#ddl_RepTypeVal").find("option:selected").val();

    if ($("#GraphType").val() == "1" && Reptype == "1")
        $("#ddl_PNBVal").show();
    else
        $("#ddl_PNBVal").hide();

    if (Reptype == "1" && $("#GraphType").val() == "2") {
        //$("#ddl_PNBVal").show();
        $("#ddl_RepOnTime").show();
        $("#ddl_RepShortShipped").show();
    }
    else {
        // $("#ddl_PNBVal").hide();
        $("#ddl_RepOnTime").hide();
        $("#ddl_RepShortShipped").hide();
    }

}

function ClickDialog() {

    i = 1;
    //$("#hdPremises").val('');
    //$("#hdBuyer").val('');
    //$("#hdPDMerchant").val('');
    //$("#hdProdMerchant").val('');

    var CompCode = $("#hdPremises").val();
    var Buyer = $("#hdBuyer").val();
    var PDMerch = $("#hdPDMerchant").val();
    var ProdMerch = $("#hdProdMerchant").val();


    // $('#ddl_PNBVal').show();
    if ($("#GraphType").val() == "1") {
        SetGraph(CompCode, Buyer, PDMerch, ProdMerch, 1, $('#txtFrom1').val(), $('#txtTo1').val());
    }

    if ($("#GraphType").val() == "2") {
        SetGraphQty(CompCode, Buyer, PDMerch, ProdMerch, 1, $('#txtFrom1').val(), $('#txtTo1').val());
    }
    if ($("#GraphType").val() == "3") {
        SetGraphComparisonValue(CompCode, Buyer, PDMerch, 1, 1);
    }

    if ($("#GraphType").val() == "4") {
        SetGraphComparisonQty(CompCode, Buyer, PDMerch, 1, 1);
    }

}

function PopupDialog() {

    if ($("#PopType").val() == "Y") {
        $("#div_GarphDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            closeOnEscape: false,
            width: 900,
            height: 400,
            //  beforeClose: function (event, ui) { return false; },
            dialogClass: "noclose"
        });
    }
}

function PopupComparisonDialog() {

    $("#Div_ComparisonDialog").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        closeOnEscape: false,
        width: 250,
        height: 200,
        //  beforeClose: function (event, ui) { return false; },
        dialogClass: "noclose"
    });

}

var i = 1;

function FirstGraphClick(CompCode, Buyer, PDMerch, ProdMerch, Bar1, FDate, TDate, GraphType) {

    $("#hdPremises").val(CompCode.trim());
    $("#hdBuyer").val(Buyer.trim());
    $("#hdPDMerchant").val(PDMerch.trim());
    $("#hdProdMerchant").val(ProdMerch.trim());

    i += 1;

    PopupDialog();
    if (($("#GraphType").val() == "1" || $("#GraphType").val() == "3") && GraphType == 1)
        SetGraph(CompCode, Buyer, PDMerch, ProdMerch, 1, FDate, TDate)
    else if (($("#GraphType").val() == "2" || $("#GraphType").val() == "4") && GraphType == 1)
        SetGraphQty(CompCode, Buyer, PDMerch, ProdMerch, 1, FDate, TDate)
    else if ($("#GraphType").val() == "3" && GraphType == 2)
        SetGraphComparisonValue(CompCode, Buyer, PDMerch, 1, 2)
    else if ($("#GraphType").val() == "4" && GraphType == 2)
        SetGraphComparisonQty(CompCode, Buyer, PDMerch, 1, 2)

}

function back() {

    var CompCode = "", Buyer = "", PDMerch = "", ProdMerch = "";

    $("#hdPremises").val('');
    $("#hdBuyer").val('');
    $("#hdPDMerchant").val('');
    $("#hdProdMerchant").val('');
    //CompCode = $("#hdPremises").val();
    //Buyer = $("#hdBuyer").val();
    //PDMerch = $("#hdPDMerchant").val();
    //ProdMerch = $("#hdProdMerchant").val();

    //if (i > 1) {

        if ($("#ddl_RepGroupVal").find("option:selected").val() == "Premises") {
            if (Buyer != "") {
                Buyer = "";
                $("#hdBuyer").val("");
            }
            else if (CompCode != "") {
                CompCode = "";
            }
        }

        if ($("#ddl_RepGroupVal").find("option:selected").val() == "Buyer") {
            if (Buyer != "") {
                Buyer = "";
                $("#hdBuyer").val("");
            }
        }

        if ($("#ddl_RepGroupVal").find("option:selected").val() == "PD Merchant") {
            if (Buyer != "") {
                Buyer = "";
                $("#hdBuyer").val("");
            }
            else if (PDMerch != "") {
                PDMerch = "";
                $("#hdPDMerchant").val("");
            }
        }

        if ($("#ddl_RepGroupVal").find("option:selected").val() == "Prod Merchant") {
            if (Buyer != "") {
                Buyer = "";
                $("#hdBuyer").val("");
            }
            else if (ProdMerch != "") {
                ProdMerch = "";
                $("#hdProdMerchant").val("");
            }
        }

        SetGraphQty(CompCode, Buyer, PDMerch, ProdMerch, 1, $("#txtFrom1").val(), $("#txtTo1").val())

     //   i -= 1;
   // }
}

//function SetGraph(FDate, TDate, State, Type, Bar1, Bar2, ColumnName) {
function SetGraph(CompCode, Buyer, PDMerch, ProdMerch, SubNo, FDate, TDate) {

    $("#div_Graph").empty();
    if (SubNo == "1")
        PopupDialog();

    var header = "";

    if (CompCode != "") {
        header = CompCode + " : ";
    }

    if (Buyer != "") {
        header += Buyer + " : ";
    }

    if (PDMerch != "") {
        header += PDMerch + " : ";
    }
    if (header == "")
        header = $("#ddl_RepGroupVal").find("option:selected").text().toUpperCase() + " WISE";

    header += " SALES GRAPH ";
    $("#divGraphHeader").empty();
    $("#divGraphHeader").append(header);

    $("#ddl_RepShortShipped").hide();
    $("#ddl_RepOnTime").hide();
    //  var FDate = $('#txtFDate').val();// "16-Feb-2017";
    //  var TDate = $('#txtTDate').val();//"18-Mar-2017";
    var State = "1";
    var Neg = $("#ddl_PNBVal").find("option:selected").val(); //$('input[type=radio][name=TypeVal]:checked').val();
    var Bar1 = "Cost";
    var Bar2 = "Net";
    if ($("#ddl_Curr").find("option:selected").val() == "US$") {
        Bar1 = "CostUs";
        Bar2 = "NetUS";
    }
    var project = $("#ddl_RepTypeVal").find("option:selected").val();
    var RepGroup = $("#ddl_RepGroupVal").find("option:selected").val();

    if (RepGroup != "Premises")
        $(".btn1").css("overflow-x", "scroll");
    else {
        $(".btn1").removeClass("overflow-x");
    }

    var Segment = "";
    $('#ddl_Segment :selected').each(function (i, selected) {
        Segment += $(selected).val() + ",";
    });

    if (project == "1") {
        $('#dv_PNBVal').show();
    }
    else {
        $('#dv_PNBVal').hide();
    }

    var ExcelType = $('#hdReport').val();


    var GridJdata = new Array();

    GridJdata[0] = {
        "FDate": FDate
        , "TDate": TDate
        , "Neg": Neg
        , "project": project
        , "Bar1": Bar1
        , "Bar2": Bar2
        , "CompCode": CompCode
        , "Buyer": Buyer
        , "PDMerch": PDMerch
        , "ProdMerch": ProdMerch
        , "RepGroup": RepGroup
        , "ExcelType": ExcelType
        , "Segment": Segment
        , "LoginName": $("#hdLoginName").val()
    }

    $.ajax({

        // type: 'POST',
        // url: URL + "/BindSalesGraph",
        //contentType: 'application/json; charset=utf-8',
        //async: false,
        // data: "{FDate:" + JSON.stringify(FDate) + ",TDate:" + JSON.stringify(TDate) + ",Neg:" + JSON.stringify(Neg) + ",project:" + JSON.stringify(project) +
        //  ",Bar1:" + JSON.stringify(Bar1) + ",Bar2:" + JSON.stringify(Bar2) + ",CompCode:" + JSON.stringify(CompCode) + ",Buyer:" + JSON.stringify(Buyer)
        //  + ",PDMerch:" + JSON.stringify(PDMerch) + ",ProdMerch:" + JSON.stringify(ProdMerch) + ",RepGroup:"
        //  + JSON.stringify(RepGroup) + ",ExcelType:" + JSON.stringify(ExcelType) + ",Segment:" + JSON.stringify(Segment) + "}",
        //dataType: 'json',

        type: "GET",
        url: URL + "Dashboard/" + "BindSalesGraph",
        data: { modal: JSON.stringify(GridJdata) },


        success: function (data) {

            $.each(data, function (key, item) {
                if (SubNo == 0) {
                    $(".div1").empty();
                    $(".div1").append(item.table1);

                }
                if (SubNo == 1) {
                    $("#div_Graph").empty();
                    $("#div_Graph").append(item.table1);
                }
                $("#HDDiv1_Export").val(item.table2);

                $("#div_Print").empty();
                $("#div_Print").append(item.table2.toString().replace('personDataTable', 'PrintTable'));

            });


            //$.each(data.d, function () {
            //    if (SubNo == 0) {
            //        $(".div1").empty();
            //        $(".div1").append(this.table1);

            //    }
            //    if (SubNo == 1) {
            //        $("#div_Graph").empty();
            //        $("#div_Graph").append(this.table1);
            //    }
            //    $("#HDDiv1_Export").val(this.table2);
            //})
        }
    });
}

function SetGraphQty(CompCode, Buyer, PDMerch, ProdMerch, SubNo, FData1, TDate1) {

    var header = "";

    if (CompCode != "") {
        header = CompCode + " : ";
    }

    if (Buyer != "") {
        header += Buyer + " : ";
    }

    if (PDMerch != "") {
        header += PDMerch + " : ";
    }
    if (ProdMerch != "") {
        header += ProdMerch + " : ";
    }

    if (header == "")
        header = $("#ddl_RepGroupVal").find("option:selected").text().toUpperCase() + " WISE";

    var BuyerID = '';
    if ($('#hdReport').val() == "1") {
        //if ( $("#ddl_RepGroupVal").find("option:selected").text().toUpperCase() == "Premises" )
        //    CompCode = $("#ddl_Premises").find("option:selected").text();
        //else
        //    CompCode = $("#ddl_Premises").find("option:selected").val();
        CompCode = $("#ddl_Premises").find("option:selected").text();
        if (typeof CompCode === 'undefined')
            CompCode = '';
        header += " REPORT ";
        BuyerID = GetMultipleValue("Dv_Buyer");
    }
    else
        header += " GRAPH ";


    var Segment = "";
    $('#ddl_Segment :selected').each(function (i, selected) {
        Segment += $(selected).val() + ",";
    });


    $("#divGraphHeader").empty();
    $("#divGraphHeader").append(header);

    $("#div_Graph").empty();

    var FDate = $('#txtFDate').val();// "16-Feb-2017";
    var TDate = $('#txtTDate').val();//"18-Mar-2017";
    if (FData1 != "")
        FDate = FData1;

    if (TDate1 != "")
        TDate = TDate1;

    var State = "1";
    var Neg = $("#ddl_PNBVal").find("option:selected").val();
    var Bar1 = "OrderQty";
    var Bar2 = "";
    var project = $("#ddl_RepTypeVal").find("option:selected").val();
    var RepGroup = $("#ddl_RepGroupVal").find("option:selected").val();

    if (project == "1") {
        //Bar1 = "ShipQty";
        Bar1 = $("#ddl_RepOnTime").find("option:selected").val();
        var RepShortShipped = $("#ddl_RepShortShipped").find("option:selected").val();
        project = RepShortShipped;

    }
    else {
        Bar1 = "OrderQty";
    }
    var ExcelType = $("#ddl_GroupDate").find("option:selected").val(); // $('#hdReport').val();;

    var GridJdata = new Array();
    GridJdata[0] = {
        "FDate": FDate
        , "TDate": TDate
        , "Neg": Neg
        , "project": project
        , "Bar1": Bar1
        , "Bar2": Bar2
        , "CompCode": CompCode
        , "Buyer": Buyer
        , "PDMerch": PDMerch
        , "ProdMerch": ProdMerch
        , "RepGroup": RepGroup
        , "ExcelType": ExcelType
        , "Segment": Segment
        , "LoginName": $("#hdLoginName").val()
        , "BuyerID": BuyerID
    }

    $.ajax({
        //type: 'POST',
        //url: URL + "/BindSalesGraph",
        //contentType: 'application/json; charset=utf-8',
        //data: "{FDate:" + JSON.stringify(FDate) + ",TDate:" + JSON.stringify(TDate) + ",Neg:" + JSON.stringify(Neg) + ",project:" + JSON.stringify(project) +
        // ",Bar1:" + JSON.stringify(Bar1) + ",Bar2:" + JSON.stringify(Bar2) + ",CompCode:" + JSON.stringify(CompCode) + ",Buyer:" + JSON.stringify(Buyer)
        // + ",PDMerch:" + JSON.stringify(PDMerch) + ",ProdMerch:" + JSON.stringify(ProdMerch) + ",RepGroup:"
        // + JSON.stringify(RepGroup) + ",ExcelType:" + JSON.stringify(ExcelType) + ",Segment:" + JSON.stringify(Segment) + "}",
        //dataType: 'json',
        //async: false,
        type: "GET",
        url: URL + "Dashboard/" + "BindSalesGraph",//AURL,
        data: { modal: JSON.stringify(GridJdata) },

        success: function (data) {

            $.each(data, function (key, item) {
                if (SubNo == 0) {
                    $("#divQty").empty();
                    $("#divQty").append(item.table1);

                }
                if (SubNo == 1) {
                    $("#div_Graph").empty();
                    $("#div_Graph").append(item.table1);
                }

                $("#HDDiv1_Export").val(item.table2);

                $("#div_Print").empty();
                $("#div_Print").append(item.table2.toString().replace('personDataTable', 'PrintTable'));

                if ($('#hdReport').val() == "1") {
                    $("#div_Graph").empty();
                    $("#div_Graph").append($("#HDDiv1_Export").val());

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

                            var i = 3, j = 0, TCol = 0;
                            if (RepGroup == "BuyerBrand")
                                i = 4;

                            for (i ; i <= data[0].length; i++) {
                                TCol = 0;
                                for (j = 1; j < data.length; j++) {
                                    TCol += parseInt($("#ah-" + j + "-" + i).text());
                                }
                                $(api.column((i - 1)).footer()).html(TCol);
                            }

                            //// Remove the formatting to get integer data for summation
                            //var intVal = function (i) {
                            //    return typeof i === 'string' ?
                            //        i.replace(/[\$,]/g, '') * 1 :
                            //        typeof i === 'number' ?
                            //        i : 0;
                            //};

                            //// Total over all pages
                            //total = api
                            //    .column(5)
                            //    .data()
                            //    .reduce(function (a, b) {
                            //        return intVal(a) + intVal(b);
                            //    }, 0);

                            //// Total over this page
                            //pageTotal = api
                            //    .column(5, { page: 'current' })
                            //    .data()
                            //    .reduce(function (a, b) {
                            //        return intVal(a) + intVal(b);
                            //    }, 0);

                            // Update footer
                            //$(api.column(5).footer()).html(
                            //    '$' + pageTotal + ' ( $' + total + ' total)'
                            //);
                        }
                    });

                    //table.columns('.sum').every(function () {
                    //    var sum = this
                    //        .data()
                    //        .reduce(function (a, b) {
                    //            return a + b;
                    //        });

                    //    $(this.footer()).html('Sum: ' + sum);
                    //});

                    if (RepGroup == "BuyerBrand") {
                        Merge(2, 'personDataTable');
                        Merge(2, 'PrintTable');
                    }
                    Merge(1, 'personDataTable');
                    Merge(1, 'PrintTable');
                }

            })

        }
    });
}


function SetGraphComparisonQty(CompCode, Buyer, PDMerch, SubNo, State) {

    //$("#div_Graph").empty();
    //var FDate1 = $('#txtFrom1').val();// "16-Feb-2017";
    //var TDate1 = $('#txtTo1').val();//"18-Mar-2017";
    //var FDate2 = $('#txtFrom2').val();// "16-Feb-2017";
    //var TDate2 = $('#txtTo2').val();//"18-Mar-2017";

    var FDate1 = $('#txtFQtyDate1').val();// "16-Feb-2017";
    var TDate1 = $('#txtTQtyDate1').val();//"18-Mar-2017";
    var FDate2 = $('#txtFQtyDate2').val();// "16-Feb-2017";
    var TDate2 = $('#txtTQtyDate2').val();//"18-Mar-2017";



    var Neg = 3;
    var Bar1 = "QUANTITY1";
    var Bar2 = "QUANTITY2";
    $("#divGraphHeader").empty();
    $("#divGraphHeader").append('Sales Comparison Qty (In Lac.)');

    var Projected = $('#chkQtyProjected').prop("checked") == true ? 1 : 0;
    var chkShowValProjected = $('#chkShowQtyProjected').prop("checked") == true ? 1 : 0;

    //var project = $("#ddl_RepTypeOTS").find("option:selected").val();
    //var RepGroup = $("#ddl_RepGroupOTS").find("option:selected").val();
    //if (RepGroup != "Premises")
    //    $("#btn3").css("overflow-x", "scroll");
    //else {
    //    $("#btn3").removeClass("overflow-x");
    //}
    var ExcelType = 1;

    var GridJdata = new Array();
    GridJdata[0] = {
        "Bar1": Bar1
        , "Bar2": Bar2
        , "FDate1": FDate1
        , "TDate1": TDate1
        , "FDate2": FDate2
        , "TDate2": TDate2
        , "State": State
        , "compcode": CompCode
        , "LoginName": $("#hdLoginName").val()
        , "Projected": Projected
        , "ShowProjected": chkShowValProjected
    }

    $.ajax({
        //type: 'POST',
        //url: URL + "/BindSalesComparison",
        //contentType: 'application/json; charset=utf-8',
        //data: "{Bar1:" + JSON.stringify(Bar1) + ",Bar2:" + JSON.stringify(Bar2) + ",FDate1:" + JSON.stringify(FDate1) + ",TDate1:" + JSON.stringify(TDate1)
        //    + ",FDate2:" + JSON.stringify(FDate2) + ",TDate2:" + JSON.stringify(TDate2) + ",State:" + JSON.stringify(State) + ",compcode:" + JSON.stringify(CompCode) + "}",
        //dataType: 'json',
        //async: false,
        type: "GET",
        url: URL + "Dashboard/" + "BindSalesComparison",//AURL,
        data: { CompModal: JSON.stringify(GridJdata) },
        success: function (data) {

            if (SubNo == 0) {
                $("#divComp").empty();
                $("#divComp").append(data);

            }
            if (SubNo == 1) {
                $("#div_Graph").empty();
                $("#div_Graph").append(data);
            }

        }
    });
}

function SetGraphComparisonValue(CompCode, Buyer, PDMerch, SubNo, State) {

    //$("#div_Graph").empty();
    //var FDate1 = $('#txtFrom1').val();// "16-Feb-2017";
    //var TDate1 = $('#txtTo1').val();//"18-Mar-2017";
    //var FDate2 = $('#txtFrom2').val();// "16-Feb-2017";
    //var TDate2 = $('#txtTo2').val();//"18-Mar-2017";


    var FDate1 = $('#txtFValDate1').val();// "16-Feb-2017";
    var TDate1 = $('#txtTValDate1').val();//"18-Mar-2017";
    var FDate2 = $('#txtFValDate2').val();// "16-Feb-2017";
    var TDate2 = $('#txtTValDate2').val();//"18-Mar-2017";

    var Neg = 3;
    var Bar1 = "Cost1";
    var Bar2 = "Cost2";
    $("#divGraphHeader").empty();
    $("#divGraphHeader").append('Sales Comparison Value (In Cr.)');

    var Projected = $('#chkValProjected').prop("checked") == true ? 1 : 0;
    var chkShowValProjected = $('#chkShowValProjected').prop("checked") == true ? 1 : 0;


    var ExcelType = 1;

    var GridJdata = new Array();
    GridJdata[0] = {
        "Bar1": Bar1
        , "Bar2": Bar2
        , "FDate1": FDate1
        , "TDate1": TDate1
        , "FDate2": FDate2
        , "TDate2": TDate2
        , "State": State
        , "compcode": CompCode
        , "LoginName": $("#hdLoginName").val()
        , "Projected": Projected
        , "ShowProjected": chkShowValProjected
    }

    $.ajax({
        //type: 'POST',
        //url: URL + "/BindSalesComparison",
        //contentType: 'application/json; charset=utf-8',
        //data: "{Bar1:" + JSON.stringify(Bar1) + ",Bar2:" + JSON.stringify(Bar2) + ",FDate1:" + JSON.stringify(FDate1) + ",TDate1:" + JSON.stringify(TDate1)
        //    + ",FDate2:" + JSON.stringify(FDate2) + ",TDate2:" + JSON.stringify(TDate2) + ",State:" + JSON.stringify(State) + ",compcode:" + JSON.stringify(CompCode) + "}",
        //dataType: 'json',
        //async: false,
        type: "GET",
        url: URL + "Dashboard/" + "BindSalesComparison",//AURL,
        data: { CompModal: JSON.stringify(GridJdata) },
        success: function (response) {

            if (SubNo == 0) {
                $("#divCompaireValue").empty();
                $("#divCompaireValue").append(response);

            }
            if (SubNo == 1) {
                $("#div_Graph").empty();
                $("#div_Graph").append(response);
            }


        }
    });
}

