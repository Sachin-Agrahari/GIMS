var URL = "TNAGraph.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    $("#TxtglobalSearch").show();
    //$("#tblExcel").hide();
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

    $('#txtStyleNo').keypress(function (event) {
        if (event.which == 13) {
            SearchPopupStyle();
        }
    });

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
        SetGraph();
    })

    $("#btnSearchStyle").click(function () {
        var rowId = $("input[name='SelectStyle']:checked").val();
        var style = $('#JqGridStyleWise').jqGrid("getCell", rowId, 'StyleNO');
        var FDate = $('#JqGridStyleWise').jqGrid("getCell", rowId, 'Fdate');
        var TDate = $('#JqGridStyleWise').jqGrid("getCell", rowId, 'Tdate');
        var ShipStatus = $('#JqGridStyleWise').jqGrid("getCell", rowId, 'ShipStatus');
        RedirectPage('', 'All', style, FDate, TDate, ShipStatus);
    })

    $("#btnExport").click(function () {
        var ddlExportType = $("#ddlExportType").find("option:selected").val();
        if (ddlExportType == "1")
            ExportLapDIP();
        if (ddlExportType == "2")
            GetWIPReport()
        if (ddlExportType == "3")
            GetViewData();

    })
});

function ActivityLink(TNAType, Buyer) {

    var _arrStyle = $("#txtStyleNo").val().toString().split(',');

    var style = _arrStyle.length > 2 ? "" : _arrStyle[0];

    $("#hd_TNAUPDATE").val(Buyer);
    $("#hd_TNAType").val(TNAType);
    var GraphType = $("#ddl_GraphType").find("option:selected").val();
    if (GraphType == 2)
        RedirectPage(Buyer, TNAType, style, '', '', 0);
    //$("#tblExcel").show();
}

function RedirectPage(Buyer, TNAType, style, FDate, TDate, ShipStatus) {
    $.ajax({
        type: 'POST',
        url: URL + "/CreateSession",
        contentType: 'application/json; charset=utf-8',
        data: "{ Buyer:" + JSON.stringify(Buyer) + ",TNAType:" + JSON.stringify(TNAType)
            + ",style:" + JSON.stringify(style) + ",ShipStatus:" + JSON.stringify(ShipStatus) + "}",
        dataType: 'json',
        async: false,
        success: function (response) {
            window.open("TnAupdation.aspx?FromShipDate=" + FDate + "&ToFromShipDate=" + TDate + "&ShipStatus=" + ShipStatus);
        }
    });
}

function GlobalMasterSearchByStyle(AllStyle, AllKeyNO) {
    window.open("TnAupdation.aspx?StyleID=" + AllStyle + "&StyleNo=" + $("#TxtglobalSearch").val());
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
function OnLoadCallEditMethod(DDate) {
    $("#txtFromDate").val(DDate);
    $("#txtToDate").val(DDate);
}
function SetGraph() {
    // $("#tblExcel").hide();
    var CompCode = $("#HPremisesId").val();
    var GraphType = $("#ddl_GraphType").find("option:selected").val();
    var ShippedStatus = $("#ddl_Status").find("option:selected").val();
    var IsBuyer = $("#ddl_GraphType").find("option:selected").val(); //$("input[name='GraphType']:checked").val();
    var BuyerID = $("#HBuyerMerchId").val();
    var BrandID = $("#HBrandId").val();
    var StyleID = $("#HStyleNoId").val();
    var txtKeyNo = ($("#txtKeyNo").val() == '- Select -' ? '' : $("#txtKeyNo").val());
    var DateFillter = $("#ddl_DateType").find("option:selected").val();
    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();

    $.ajax({
        type: 'POST',
        url: URL + "/GetBuyerGraph",
        contentType: 'application/json; charset=utf-8',
        data: "{CompCode:" + JSON.stringify(CompCode) + ",GraphType:" + JSON.stringify(GraphType) + ",ShippedStatus:" + JSON.stringify(ShippedStatus)
            + ",GroupType:" + JSON.stringify(IsBuyer) + ",BuyerMerchID:" + JSON.stringify(BuyerID) + ",BrandID:" + JSON.stringify(BrandID)
            + ",StyleID:" + JSON.stringify(StyleID) + ",KeyNo:" + JSON.stringify(txtKeyNo) + ",DateType:" + JSON.stringify(DateFillter)
            + ",DDate:" + JSON.stringify(FromDate) + "}",
        dataType: 'json',
        async: false,
        success: function (response) {
            $("#DivGraph").empty();
            $("#DivGraph").append(response.d);
        }
    });
}
function ExportLapDIP() {
    var CompCode = $("#HPremisesId").val();
    var GraphType = $("#ddl_GraphType").find("option:selected").val();
    var ShippedStatus = $("#ddl_Status").find("option:selected").val();
    var IsBuyer = $("#ddl_GraphType").find("option:selected").val(); //$("input[name='GraphType']:checked").val();
    var BuyerID = $("#HBuyerMerchId").val();
    var BrandID = $("#HBrandId").val();
    var StyleNo = $("#HStyleNoId").val();
    var txtKeyNo = $("#txtKeyNo").val();
    var DateFillter = $("#ddl_DateType").find("option:selected").val();
    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();
    $.ajax({
        type: 'GET',
        url: URL + "/LabDIP_Report",
        contentType: 'application/json; charset=utf-8',
        data: {
            Compcode: JSON.stringify(CompCode), ShippedStatus: JSON.stringify(ShippedStatus)
                , GraphType: JSON.stringify(IsBuyer)
                , BuyerID: JSON.stringify(BuyerID), brandID: JSON.stringify(BrandID)
                , StyleList: JSON.stringify(StyleNo), FromDate: JSON.stringify(FromDate), DateFillter: JSON.stringify(DateFillter)
        },
        dataType: 'json',
        async: false,
        success: function (response) {
            window.open('data:application/vnd.ms-excel,' + encodeURIComponent(response.d));
        }
    });
}
function GetWIPReport() {
    var CompCode = $("#HPremisesId").val();
    var GraphType = $("#ddl_GraphType").find("option:selected").val();
    var ShippedStatus = $("#ddl_Status").find("option:selected").val();
    var IsBuyer = $("#ddl_GraphType").find("option:selected").val(); //$("input[name='GraphType']:checked").val();
    var BuyerID = $("#HBuyerMerchId").val();
    var BrandID = $("#HBrandId").val();
    var StyleNo = $("#HStyleNoId").val();
    var txtKeyNo = $("#txtKeyNo").val();
    var DateFillter = $("#ddl_DateType").find("option:selected").val();
    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();

    $.ajax({
        type: 'GET',
        url: URL + "/GetWIPReport",
        contentType: 'application/json; charset=utf-8',
        data: {
            Compcode: JSON.stringify(CompCode), ShippedStatus: JSON.stringify(ShippedStatus)
            , GraphType: JSON.stringify(IsBuyer)
            , BuyerID: JSON.stringify(BuyerID), brandID: JSON.stringify(BrandID)
            , StyleList: JSON.stringify(StyleNo), FromDate: JSON.stringify(FromDate), DateFillter: JSON.stringify(DateFillter)
        },
        dataType: 'json',
        async: false,
        success: function (response) {
            //window.open('data:application/vnd.ms-excel,' + encodeURIComponent(response.d));
            var tableToExcel = (function () {
                var uri = 'data:application/vnd.ms-excel;base64,'
                  , template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]-->       <style>table tr:nth-of-type(4n) td {    border-bottom: 3px solid #f00;            }</style></head><body><table>{table}</table></body></html>'
                  , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
                  , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }
                var ctx = { worksheet: "WIP" || 'Worksheet', table: response.d }
                window.location.href = uri + base64(format(template, ctx))

            })()



        }
    });
}
function GetViewData() {
    var CompCode = $("#HPremisesId").val();
    var GraphType = $("#ddl_GraphType").find("option:selected").val();
    var ShippedStatus = $("#ddl_Status").find("option:selected").val();
    var IsBuyer = $("#ddl_GraphType").find("option:selected").val(); //$("input[name='GraphType']:checked").val();
    var BuyerID = $("#HBuyerMerchId").val();
    var BrandID = $("#HBrandId").val();
    var StyleNo = $("#HStyleNoId").val();
    var txtKeyNo = $("#txtKeyNo").val();
    var DateFillter = $("#ddl_DateType").find("option:selected").val();
    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();

    $.ajax({
        type: 'GET',
        url: URL + "/GetViewData",
        contentType: 'application/json; charset=utf-8',
        data: {
            Compcode: JSON.stringify(CompCode), ShippedStatus: JSON.stringify(ShippedStatus)
                , GraphType: JSON.stringify(IsBuyer)
                , BuyerID: JSON.stringify(BuyerID), brandID: JSON.stringify(BrandID)
                , StyleList: JSON.stringify(StyleNo), FromDate: JSON.stringify(FromDate), DateFillter: JSON.stringify(DateFillter)
        },
        dataType: 'json',
        async: false,
        success: function (response) {
            window.open('data:application/vnd.ms-excel,' + encodeURIComponent(response.d));
        }
    });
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
    //  var StyleNo = $("#txtStyleNo").val();
    var StyleNo = $("#HStyleNoId").val();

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
            , BuyerID: JSON.stringify(BuyerID), BrandID: JSON.stringify(BrandID), StyleNo: JSON.stringify(StyleNo)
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

            SetGraph();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function event(MainDDL, DIV_DDL, DIVDDL, TextObject, ctrl, BindPara, funcToExecute) {


    $("#" + MainDDL).click(function () {
        $(".MainDdl").hide();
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
                if (BindPara == 2) {
                    $("#txtBuyerMerch").val('');
                    $("#txtBrand").val('');
                    $("#txtStyleNo").val('');
                    $("#txtKeyNo").val('');
                    $(".cBuyerMerch").prop('checked', false);
                    $(".cBrand").prop('checked', false);
                    $(".cStyleNo").prop('checked', false);
                    $(".cKeyNo").prop('checked', false);
                    $("#BuyerMerchSelAll").prop('checked', false);
                    $("#BrandSelAll").prop('checked', false);
                    $("#StyleNoSelAll").prop('checked', false);
                    $("#KeyNoSelAll").prop('checked', false);

                }

                if (BindPara == 3) {
                    $("#txtBrand").val('');
                    $("#txtStyleNo").val('');
                    $("#txtKeyNo").val('');

                    $(".cBrand").prop('checked', false);
                    $(".cStyleNo").prop('checked', false);
                    $(".cKeyNo").prop('checked', false);
                    $("#BrandSelAll").prop('checked', false);
                    $("#StyleNoSelAll").prop('checked', false);
                    $("#KeyNoSelAll").prop('checked', false);

                }

                if (BindPara == 4) {
                    $("#txtStyleNo").val('');
                    $("#txtKeyNo").val('');

                    $(".cStyleNo").prop('checked', false);
                    $(".cKeyNo").prop('checked', false);
                    $("#StyleNoSelAll").prop('checked', false);
                    $("#KeyNoSelAll").prop('checked', false);
                }
                if (BindPara == 5) {
                    $("#txtKeyNo").val('');
                    $(".cKeyNo").prop('checked', false);
                    $("#KeyNoSelAll").prop('checked', false);


                }

                funcToExecute(BindPara);
            }
            else {
                SetGraph();
            }
            $('#' + MainDDL).attr('title', $("#" + TextObject).val());
        }


    });
    $("#" + TextObject).click(function () {
        $(".MainDdl").hide();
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

//function SearchPopupStyle() {

//    var StyleID = $("#txtStyleNo").val();
//    var CStyle = $("#txtStyleNo").val();

//    BindGridStyleWise(StyleID, CStyle, '');

//    $("#DivStyle").dialog({        
//        width: 950,
//        height: 500,
//        resizable: false,
//        modal: true,
//        autoOpen: false,
//        position: ['center', 'center'],  
//    });
//    $('#DivStyle').dialog('open');
//    $('#DivStyle').parent().appendTo($("form:first"))
//    return false;
//};

//function BindGridStyleWise(StyleID, CStyle, Fabric) {

//    $('#JqGridStyleWise').jqGrid('GridUnload')
//    $("#JqGridStyleWise").jqGrid({
//        url: URL + "/GridStyle",
//        mtype: 'POST',
//        datatype: 'json',
//        serializeGridData: function (getData) {
//            return JSON.stringify(getData);
//        },
//        ajaxGridOptions: { contentType: "application/json" },
//        postData: { StyleID: StyleID.trim(), CustomStyle: CStyle.trim(), Fabric: Fabric.trim() },
//        colNames: ['','Premises', 'Key N0', 'Style',
//            'Buyer/Marchent', 'Brand', 'Order Date', 'Order<br/> Qty', 'Shipped<br/> Qty', 'Shipped<br/> Date', 'Shipped <br/>Status', 'Fabric', '', '', '', ''],
//        colModel: [
//                       // { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 60, align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatterStyle, sortable: false, search: false },
//                        { name: 'CheckBox', index: 'CheckBox', align: 'left', width: 20, search: false, formatter: RdCheck },
//                        { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: false },
//                        { name: 'Key_NUmber', index: 'Key_NUmber', align: 'left', width: 70, search: false },
//                        { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 80, search: false },
//                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 120, search: false },
//                        { name: 'BrandName', index: 'BrandName', align: 'left', width: 60, search: false },
//                        { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 80, search: false },
//                        { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 50, search: false },
//                        { name: 'ShippedQty', index: 'ShippedQty', align: 'right', width: 50, search: false },
//                        { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'right', width: 80, search: false },
//                        { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', width: 60, search: false },
//                        { name: 'Item', index: 'Item', align: 'left', width: 200, search: false, formatter: ChallFrr },
//                        { name: 'is_Checked', index: 'is_Checked', align: 'left', hidden: true },
//                        { name: 'Fdate', index: 'Fdate', align: 'left', hidden: true },
//                        { name: 'Tdate', index: 'Tdate', align: 'left', hidden: true },
//                        { name: 'ShipStatus', index: 'ShipStatus', align: 'left', hidden: true },
//        ],
//        pager: '#JqGridStyleWisePagging',
//        height: 300,
//        width: 900,
//        rowNum: 20,
//        rowList: [30, 60, 90, 100, 130, 160, 190, 200],
//        sortorder: 'desc',
//        cellsubmit: 'clientArray',
//        editurl: 'clientArray',
//        edittext: 'Edit',
//        sortorder: 'desc',
//        emptyrecords: 'Record Not Found',
//        viewrecords: true,
//        gridview: true,
//        multiselect: false,
//        jsonReader: {
//            page: function (obj) { return 1; },
//            total: function (obj) { return 1; },
//            records: function (obj) { return obj.d.length; },
//            root: function (obj) { return obj.d; },
//            repeatitems: false,
//        },
//        loadComplete: function (data) {        
//        },
//    });
//    $("#JqGridStyleWise").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
//}

//function ChallFrr(cellvalue, options, rowObject) {
//    return '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="OpenFabric(\'' + rowObject.Key_NUmber + '\')"> <u> ' + rowObject.Item + ' </u> </a>';
//}

//function RdCheck(cellvalue, options, rowObject) {
//    return ' <input type="radio" id="RdCheck' + options.rowId + '"  name="SelectStyle" value="' + options.rowId + '" />';
//}