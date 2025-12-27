var URL = "DesignSample.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-3");

    CreateChallanGrid();

    BindMultiPartyApi("ddlParty", 6, { width: 250, height: 28, dropDownHeight: 500, placeHolder: "Select Party" })

    $(document).delegate("#ddlParty", "igcomboselectionchanged", function (evt, ui) {
        GenerateChallan();
        //changEvent(2);
        //alert("ds");
    });

    $("#DDLStatus").igCombo({ width: 150, height: 28 });

    $('#TxtTodate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtTodate').change(function () {
        BindGrid('', 0);
    });

    $('#LblChallanDate').text($('#TxtTodate').val());

    $('#TxtFromDate').change(function () {
        BindGrid('', 0);
    });
    $('#ddlType').change(function () {
        BindGrid('', 0);
    });

    $("#HCountPageload").val(0);

    //  GenerateRefNo();
    $('#TxtpurchaseDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#DvChallanPopup").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 500,
        width: 1050,
        title: "Challan"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    $("#DivaddSampleBuyer").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 480,
        width: 900,
        title: "Design Sample"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    $("#Div_Report").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 480,
        width: 900,
        title: "History"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    $("#BtnAddNewOrder").click(function () {

        BindMaterial("DDLBuyer", 4, '', '');
        BindMaterial("DDLBrand", 5, '', '');
        BindMaterial("DDLFabric", 0, '', '');
        BindMaterial("DDLPrint", 1, '', '');
        BindMaterial("DDLColour", 2, '', '');
        BindMaterial("DDLDesc", 7, '', '');
        BindMaterial("DDLPurchasedBy", 8, '', '');
        BindMaterial("DDLCurrency", 9, '', '');

        $("#BtnSave").val('Save');
        GenerateRefNo();
        ClearAllPopupFields();
        $("#DivaddSampleBuyer").dialog('open');

    });



    $('.ui-icon').click(function (event) {
        $("#DivaddSampleBuyer").hide();
    });
    BindDropDowns();
    TextBoxKeyUp();
    BindDatatableSketch("0");
    NanoEvent("2");

    BindGrid('', 1);

    $("#BtnSave").click(function () {
        //if (ValidateFields() == false)
        //   return;

        SaveSampleOrder();
        BindGrid('', 0);
        GenerateRefNo();
        $("#DivaddSampleBuyer").dialog('close');
    });

    $("#BtnViewSketch").click(function () {

        jQuery("#nanoGallery2").nanoGallery("destroy");

        BindDatatableSketch("0");
        NanoEvent("0");


        // jQuery("#nanoGallery2").nanoGallery('reload');

        //jQuery("#nanoGallery2").nanoGallery("destroy");
        //

        //var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
        //var AllrefNos = "";
        //for (var j = 0; j < idDetails.length; j++) {
        //    var CurrRow = j + 1;
        //    var Ref_No = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'KEY_NUMBER');
        //    var CompCode = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'CompCode');
        //    AllrefNos += CompCode + "*" + Ref_No + ",";
        //}

        //$("#HAllViewKeyCompcode").val(AllrefNos);

        //url = "Sketch/Default.aspx";
        //window.open(url, 'popup_windowview', 'width=800,height=600,left=200,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    });

    $('#TxtUniversalSearch').bind('input', function () {
        $("#HCountPageload").val(0);
        BindGrid($("#TxtUniversalSearch").val(), 0);
    });

    $("#TxtUniversalSearch").keypress(function (e) {
        if (e.which == 13) {
            $("#HCountPageload").val(0);
            BindGrid($("#TxtUniversalSearch").val(), 0);
            return false;
        }
    });
    //$("#DDLHead").change(function () {

    //    var Head = $("#DDLHead option:selected").val();
    //    if (Head == 0)
    //        window.location.href = '../BoughtSample/SampleBuyerOrder.aspx?BoughtOwn=0';
    //    else if (Head == 1)
    //        window.location.href = 'OrderDetail.aspx?BoughtOwn=1';
    //    else if (Head == 2)
    //        window.location.href = '../ProductionSample/OrderDetail.aspx';
    //    else if (Head == 3)
    //        window.location.href = '../SampleChallanRec/SampleChallanRec.aspx';
    //    else if (Head == 4)
    //        window.location.href = '../SampleChallanRec/SampleChallanRec.aspx?DesignType=1';

    //});
    $("#BtnPrint").click(function () {

        //url = " http://localhost:52624/Reports/SampleLabelViewer.aspx";
        //window.open(url, 'popup_windowprint', 'width=900,height=600,left=200,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        url = " http://192.168.41.4:99/SampleLabelViewer.aspx?KeyNo=" + $("#TxtAllprintKey").val();
        window.open(url, 'popup_windowprint', 'width=900,height=600,left=200,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    });

    $("#BtnGenerateChallan").click(function () {
        var GridJdata = GetChallanData();
        if (GridJdata == "") {
            alert("Select Ref No.");
            return;
        }
        var Reccount = 0;
        jQuery("#dvChallanGrid").jqGrid("clearGridData");

        for (var i = 0; i < GridJdata.length; i++) {
            Reccount += 1;
            jQuery("#dvChallanGrid").jqGrid('addRowData', Reccount, GridJdata[i]);
        }
        $("#DvChallanPopup").dialog('open');
    })

    $("#BtnChallanSave").click(function () {

        var Party = GetSelectedValue("ddlParty");
        if (Party == '0') {
            alert("Select party");
            return;
        }

        var GridJdata = new Array();
        var idDetails = jQuery("#dvChallanGrid").getDataIDs();
        var Arrindex = 0;
        for (var j = 0; j < idDetails.length; j++) {
            rowid = idDetails[j];
            var Qty = $("#txtQty-" + rowid).val();
            var Rate = $("#txtRate-" + rowid).val();
            var Remark = $("#txtRemark-" + rowid).val();

            GridJdata[Arrindex] = {
                "RefNo": $('#dvChallanGrid').jqGrid('getCell', rowid, 'KEY_NUMBER')
                , "Buyer": $('#dvChallanGrid').jqGrid('getCell', rowid, 'Buyer')
                , "Style": $('#dvChallanGrid').jqGrid('getCell', rowid, 'Style')
                , "StyleID": $('#dvChallanGrid').jqGrid('getCell', rowid, 'Style_ID')
                , "BuyerID": $('#dvChallanGrid').jqGrid('getCell', rowid, 'BUYER_NAME')
                , "DESCRIPTION": $('#dvChallanGrid').jqGrid('getCell', rowid, 'DESCRIPTION')
                , "FABRIC": $('#dvChallanGrid').jqGrid('getCell', rowid, 'FABRIC')
                , "Print": $('#dvChallanGrid').jqGrid('getCell', rowid, 'Print')
                , "Colour": $('#dvChallanGrid').jqGrid('getCell', rowid, 'Colour')
                , "Quality": $('#dvChallanGrid').jqGrid('getCell', rowid, 'Quality')
                , "SampleMerchandiser": $('#dvChallanGrid').jqGrid('getCell', rowid, 'SampleMerchandiser')
                , "SampleType": $('#dvChallanGrid').jqGrid('getCell', rowid, 'Sampling_Type')
                , "RefBy": $('#dvChallanGrid').jqGrid('getCell', rowid, 'MERCHANTID')
                , "CompCode": $("#HCompcode").val()
                , "LoginName": $("#HLoginName").val()
                , "Qty": Qty
                , "Rate": Rate
                , "Remarks": Remark
                , "retvalue": GetSelectedValue("DDLStatus")

            }

            if (Qty == "" || Qty == "0") {
                alert("Enter Qty");
                return;
            }

            if (Rate == "" || Rate == "0") {
                alert("Enter Rate");
                return;
            }

            Arrindex += 1;
        }

        var ChallanNo = $("#LblChallanNo").text();
        var Challandate = $("#LblChallanDate").text();

        var Compcode = $("#HCompcode").val();
        var LoginName = $("#HLoginName").val();

        $.ajax({
            type: 'POST',
            url: URL + "/SaveChallan",
            data: "{challandetail:" + JSON.stringify(GridJdata) + ",Party:" + JSON.stringify(Party) + ",Date:" + JSON.stringify(Challandate) +
                ",Compcode:" + JSON.stringify(Compcode) + ",LoginName:" + JSON.stringify(LoginName) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                alert("Record saved successfully !");
                printReport(response.d);
                $("#DvChallanPopup").dialog('close');
            }
        });


    })
});

function printReport(ChallanNo) {
    //ChallanNo = ChallanNo.source;
    var Compcode = $("#HCompcode").val();
    var pageURL = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&ReportName=SAMPLE";
    window.open(pageURL, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}

function GetSelectedValue(Dropdown) {
    var SelectedValue = '0';
    var items = $("#" + Dropdown).igCombo('selectedItems');
    if (items != null) {
        $.each(items, function (index) {
            if (Dropdown == "DDLStatus")
                SelectedValue = items[index].data.value;
            else
                SelectedValue = items[index].data.Id;

        });
    }
    //  SelectedValue = $("#" + Dropdown).igCombo('value');
    //alert(SelectedValue);
    return SelectedValue;
}
function GenerateChallan() {

    var CompCode = $("#HCompcode").val();
    var Party = GetSelectedValue("ddlParty");

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateSampleChallan",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Party:" + JSON.stringify(Party) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            $("#LblChallanNo").text(response.d);
        }
    });
}
function CreateChallanGrid() {

    $('#dvChallanGrid').jqGrid('GridUnload')
    $("#dvChallanGrid").jqGrid({
        datatype: "local",
        colNames: ['Ref No.', 'Buyer', 'Style', 'Desc', 'Fabric', 'Print', 'Colour', 'Quality', 'Merchandiser', 'Samp.Type', 'Order Qty', 'Issue Qty'
            , 'Rate', 'Remark', '', '', ''],
        colModel: [
                    { name: 'KEY_NUMBER', index: 'KEY_NUMBER', align: 'left', width: 55 },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 80, search: false },
                    { name: 'Style', index: 'Style', align: 'left', width: 50, search: false },
                    { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'left', width: 50, search: false },
                    { name: 'FABRIC', index: 'FABRIC', align: 'left', width: 80, search: false, },
                    { name: 'Print', index: 'Print', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60, search: false, },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'SampleMerchandiser', index: 'SampleMerchandiser', align: 'left', width: 80, search: false, },
                    { name: 'Sampling_Type', index: 'Sampling_Type', align: 'left', width: 50, search: false, },
                    { name: 'TOTAL_QUANTITY', index: 'TOTAL_QUANTITY', align: 'right', width: 50, search: false },
                    { name: 'Qty', index: 'Qty', align: 'right', width: 30, formatter: txtQty, search: false },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 30, formatter: txtRate, search: false },
                    { name: 'Remark', index: 'Remark', align: 'right', width: 80, formatter: txtRemark, search: false },
                    { name: 'BuyerID', index: 'BuyerID', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'StyleID', index: 'StyleID', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'MERCHANTID', index: 'MERCHANTID', align: 'left', width: 80, search: false, hidden: true },
        ],
        pager: '#dvChallanGridpaging',
        height: 300,
        width: 1000,
        rowNum: 3000,
        rowList: [3000, 4000, 6000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: false,
        multiselect: false,
        gridview: true,
        ignoreCase: true,
        cmTemplate: { sortable: true },
        loadComplete: function () {
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;
        }
    });
    //jQuery("#dvChallanGrid").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
}


function OnLoadCallEditMethod(CompCode, LoginName, IPAddress, BoughtOwn, ChallanDate) {

    $("#HCompcode").val(CompCode);
    $("#HLoginName").val(LoginName);
    $("#HIPAddress").val(IPAddress);
    $("#HBoughtOwn").val(BoughtOwn);
    //  $("#HSelUnit").val(CompCode);
    BindDatatable("");
}

function txtQty(cellvalue, options, rowObject) {
    str = '<input id="txtQty-' + options.rowId + '" style="width:40px;text-align:right;" type="text" value="0" onKeyUp="CheckQty(' + options.rowId + ')" onkeypress="return restrictInput(this, event,  integerOnly,5);" /> ';
    return str;
}

function CheckQty(row) {
    var Qty = $("#txtQty-" + row).val();
    var TOTAL_QUANTITY = $('#dvChallanGrid').jqGrid('getCell', row, 'TOTAL_QUANTITY')
    if (parseFloat(Qty) > parseFloat(TOTAL_QUANTITY)) {
        alert("Qty Can't be greater than Order Qty");
        $("#txtQty-" + row).val(0);
    }

}

function txtRate(cellvalue, options, rowObject) {
    str = '<input id="txtRate-' + options.rowId + '" style="width:40px;text-align:right;" type="text" value="0" onkeypress="return restrictInput(this, event,  integerOnly,5);" /> ';
    return str;
}
function txtRemark(cellvalue, options, rowObject) {
    str = '<input id="txtRemark-' + options.rowId + '" style="width:100px;text-align:left;" type="text" value="" /> ';
    return str;
}


function GetChallanData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        rowid = idDetails[j];
        var ischecked = $("#jqg_GrdSampleBuyerOrder_" + rowid).is(':checked');
        if (ischecked) {
            GridJdata[Arrindex] = {
                "KEY_NUMBER": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'KEY_NUMBER')
                , "Buyer": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'Buyer')
                , "Style": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'Style')
                , "StyleID": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'Style_ID')
                , "BuyerID": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'BUYER_NAME')
                , "DESCRIPTION": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'DESCRIPTION')
                , "FABRIC": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'FABRIC')
                , "Print": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'Print')
                , "Colour": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'Colour')
                , "Quality": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'Quality')
                , "SampleMerchandiser": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'SampleMerchandiser')
                , "Sampling_Type": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'Sampling_Type')
                , "MERCHANTID": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'MERCHANTID')
                , "TOTAL_QUANTITY": $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'TOTAL_QUANTITY')
            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}


function BindMaterial(Ctrl, CtrlIndex, FilterValue, Dependval) {
    $("#" + Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownControl",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(CtrlIndex), FilterValue: JSON.stringify(FilterValue), Dependval: JSON.stringify(Dependval) },
        dataType: "json",
        async: false,
        success: function (response) {

            $("#" + Ctrl).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#" + Ctrl).append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindDropDowns() {


    //$("#DDLBuyer").change(function () {
    //    $("#TxtBuyer").val($(this).find("option:selected").text());
    //});

    $("#DDLBrand").change(function () {
        $("#TxtBrand").val($(this).find("option:selected").text());
    });


    $("#DDLFabric").change(function () {
        $("#TxtFabric").val($(this).find("option:selected").text());
        $("#TxtQuality").val('');
        BindMaterial("DDLQuality", 3, '', $(this).find("option:selected").val());

    });


    $("#DDLPrint").change(function () {
        $("#TxtPrint").val($(this).find("option:selected").text());
    });
    $("#DDLColour").change(function () {
        $("#TxtColour").val($(this).find("option:selected").text());
    });

    $("#DDLQuality").change(function () {
        $("#TxtQuality").val($(this).find("option:selected").text());
    });

    $("#DDLDesc").change(function () {
        $("#TxtDesc").val($(this).find("option:selected").text());
    });
    $("#DDLPurchasedBy").change(function () {
        $("#TxtPurchasedBy").val($(this).find("option:selected").text());
    });
    BindMaterial("DDLBuyer", 4, '', '');
    BindMaterial("DDLBrand", 5, '', '');
    BindMaterial("DDLFabric", 0, '', '');
    BindMaterial("DDLPrint", 1, '', '');
    BindMaterial("DDLColour", 2, '', '');
    BindMaterial("DDLDesc", 7, '', '');
    BindMaterial("DDLPurchasedBy", 8, '', '');
    BindMaterial("DDLCurrency", 9, '', '');

}
function TextBoxKeyUp() {

    $("#TxtBrand").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLBrand", 5, $("#TxtBrand").val(), '');
            AutoExpandDropDown(DDLBrand);
        }, 1000);
    });

    $("#TxtFabric").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLFabric", 0, $("#TxtFabric").val(), '');
            AutoExpandDropDown(DDLFabric);
        }, 1000);
    });

    $("#TxtPrint").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLPrint", 1, $("#TxtPrint").val(), '');
            AutoExpandDropDown(DDLPrint);
        }, 1000);
    });

    $("#TxtColour").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLColour", 2, $("#TxtColour").val(), '');
            AutoExpandDropDown(DDLColour);
        }, 1000);
    });


    $("#TxtQuality").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLQuality", 3, $(this).val(), $("#TxtQuality").val());
            AutoExpandDropDown(DDLQuality);
        }, 1000);
    });

    $("#TxtDesc").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLDesc", 7, $("#TxtDesc").val(), '');
            AutoExpandDropDown(DDLDesc);
        }, 1000);
    });

    $("#TxtPurchasedBy").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLPurchasedBy", 8, $("#TxtPurchasedBy").val(), '');
            AutoExpandDropDown(DDLPurchasedBy);
        }, 1000);
    });
}
function GenerateRefNo() {

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateRefNo",
        data: "{}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblRefNo").text(response.d);

        }
    });

}

function SaveSampleOrder() {
    var GridJdata = GetGridValue();
    var Save = $("#BtnSave").val();
    var BoughtOwn = $("#HBoughtOwn").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveSampleOrder",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",Save:" + JSON.stringify(Save) + ",BoughtOwn:" + JSON.stringify(BoughtOwn) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            UploadFile();
            alert("Record saved successfully !");
            return;
        }
    });
}

function GetGridValue() {
    var CurrRowId = $("#DivaddSampleBuyer").data('GridRowid');
    var GridJdata = new Array();

    var BuyerId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'BUYER_NAME'); //$("#DDLBuyer").find("Option:selected").val();
    var BuyerName = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Buyer'); //$("#DDLBuyer").find("Option:selected").text();

    var BrandId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'brand');
    var FabricId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'FABRIC');

    var PrintId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Print');
    var ColourId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Colour');
    var QualityId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Quality');

    var DescId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'DESCRIPTION');
    var PurById = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'SampleMerchandiser');

    var CompCode = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'CompCode');
    var Currency = "0";


    var Season = "0";

    var Size = "0";
    var Style = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Style');
    var Price = "0";
    var DateOfPurchase = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'ORDER_DATE');


    var RefNo = $("#LblRefNo").text();

    //    var CompCode = $("#HCompcode").val();
    var LoginName = $("#HLoginName").val();
    var IPAddress = $("#HIPAddress").val();

    var remarks = "";

    var Arrindex = 0;
    GridJdata[Arrindex] = {
        "BuyerId": BuyerId
            , "BrandId": BrandId
            , "FabricId": FabricId
            , "PrintId": PrintId
            , "ColourId": ColourId
            , "QualityId": QualityId
            , "DescId": DescId
            , "PurById": PurById
            , "Size": Size
            , "Style": Style
            , "Price": Price
            , "Currency": Currency
            , "DateOfPurchase": DateOfPurchase
            , "RefNo": RefNo
            , "CompCode": CompCode
            , "LoginName": LoginName
            , "IPAddress": IPAddress
            , "remarks": remarks
            , "Season": Season
          , "BuyerName": BuyerName
    }
    return GridJdata;
}

function BindGrid(Universalsearch, Active) {

    var BoughtOwn = $("#HBoughtOwn").val();
    var Count = 0;
    var Selbuyer = $("#HSelBuyer").val();
    var SelBrand = $("#HSelBrand").val();
    var SelStyle = $("#HSelStyle").val();
    var SelMerchant = $("#HSelMerchant").val();
    var SelUnit = $("#HSelUnit").val();
    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtTodate').val();
    var Type = $('#ddlType').val();
    var Fillter_Style = "";
    if (typeof $("#gs_Style").val() !== "undefined")
        Fillter_Style = $("#gs_Style").val();

    $('#GrdSampleBuyerOrder').jqGrid('GridUnload')
    $("#GrdSampleBuyerOrder").jqGrid({
        url: URL + "/BindSampleOrder",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,

        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Universalsearch: Universalsearch, BoughtOwn: BoughtOwn, Selbuyer: Selbuyer, SelBrand: SelBrand, SelStyle: SelStyle
            , SelMerchant: SelMerchant, FromDate: FromDate, ToDate: ToDate, Unit: SelUnit, Type: Type
        },
        colNames: ['Unit', 'Ref No.', 'Order Date', 'Buyer', 'Brand', 'Style', 'Desc', 'Desc', 'Fabric', 'Print', 'Colour', 'Quality', 'Developed By', 'Samp.Type', 'Last Status'
            , '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

                    { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 35 },
                    { name: 'KEY_NUMBER', index: 'KEY_NUMBER', align: 'left', width: 55 },
                    { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 60, search: false },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 80, search: true },
                    { name: 'brand', index: 'brand', align: 'left', width: 70, search: true },
                    { name: 'Style', index: 'Style', align: 'left', width: 50, search: true },
                    { name: 'Descript', index: 'Descript', align: 'right', width: 40, formatter: lnkDescript, search: true, hidden: true },
                    { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'left', width: 50, search: true },
                    { name: 'FABRIC', index: 'FABRIC', align: 'left', width: 80, search: true, },
                    { name: 'Print', index: 'Print', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60, search: true, },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'SampleMerchandiser', index: 'SampleMerchandiser', align: 'left', width: 80, search: false },
                    { name: 'Sampling_Type', index: 'Sampling_Type', align: 'left', width: 50, search: false },
                    { name: 'LastStatus1', index: 'LastStatus1', align: 'left', width: 50, formatter: LnkLaststatus, search: true, stype: "select", searchoptions: { value: ":[All];Returnable:Returnable;Received:Received;Non Returnable:Non Returnable;In House:In House" } },
                    { name: 'LaststatusToolTip', index: 'LaststatusToolTip', align: 'left', width: 80, hidden: true },
                    { name: 'CompCode', index: 'CompCode', align: 'left', width: 80, hidden: true },
                    { name: 'Edit', index: 'Edit', align: 'right', width: 60, formatter: LnkEdit, search: false },
                    { name: 'Sample_Buyer', index: 'Sample_Buyer', align: 'left', width: 80, hidden: true },
                    { name: 'PicID', index: 'PicID', align: 'left', width: 80, hidden: true },
                    { name: 'LastStatus', index: 'LastStatus', align: 'left', width: 80, hidden: true },
                    { name: 'lblrowid', index: 'lblrowid', align: 'right', width: 40, formatter: lblrowid, search: false, hidden: true },
                    { name: 'BUYER_NAME', index: 'BUYER_NAME', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'PartyCode', index: 'PartyCode', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'Style_ID', index: 'Style_ID', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'MERCHANTID', index: 'MERCHANTID', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'DesignType', index: 'DesignType', align: 'left', width: 80, search: true, hidden: true },
                    { name: 'TOTAL_QUANTITY', index: 'TOTAL_QUANTITY', align: 'left', width: 80, search: true, hidden: true },
        ],
        pager: '#GrdSampleBuyerOrderpaging',
        height: 380,
        width: 1000,
        rowNum: 3000,
        rowList: [3000, 4000, 6000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        multiselect: true,
        gridview: true,
        ignoreCase: true,
        cmTemplate: { sortable: true },
        loadComplete: function () {

            var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();

            for (var j = 0; j < idDetails.length; j++) {

                var DesignType = $('#GrdSampleBuyerOrder').jqGrid('getCell', idDetails[j], 'DesignType');
                if (DesignType == '1') {
                    $("#jqg_GrdSampleBuyerOrder_" + idDetails[j]).attr("disabled", "disabled");
                }

            }

            var CountPageload = $("#HCountPageload").val();
            if (CountPageload == 1) {
                return;
            }
            CreateTreeView();
            $("#TxtAllprintKey").val("");

            if (Count == 0) {
                $("#gs_Style").val(Fillter_Style);
                setTimeout(function () {
                    
                    var postdata = $("#GrdSampleBuyerOrder").jqGrid('getGridParam', 'postData');

                    var filterArray = new Array();
                    var filterConidtion;

                    filterConidtion = new Object();
                    filterConidtion.field = "Style";
                    filterConidtion.op = "cn";
                    filterConidtion.data = Fillter_Style;
                    filterArray.push(filterConidtion);

                    jQuery.extend(postdata, {
                        filters: {
                            "groupOp": "and",
                            "rules": filterArray
                        }
                    });

                    $("#GrdSampleBuyerOrder").jqGrid('setGridParam', {
                        search: true,
                        postData: postdata
                    });

                    $("#GrdSampleBuyerOrder").trigger("reloadGrid", [{
                        page: 1
                    }]);


                }, 50);
                Count = 1;
            }
            if (Active == 1) {
                // setTimeout(function () {
                jQuery("#nanoGallery2").nanoGallery("destroy");
                BindDatatableSketch("0");
                NanoEvent("0");
                //  }, 100)
                Active = 0;
            }
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        beforeSelectRow: function (rowid) {

            var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'KEY_NUMBER');
            var CompCode = $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'CompCode');
            var DesignType = $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'DesignType');

            var ischecked = $("#jqg_GrdSampleBuyerOrder_" + rowid).is(':checked');

            if (ischecked && DesignType == "1")
                return false

            if (ischecked) {
                $("#TxtAllprintKey").val($("#TxtAllprintKey").val() + ',' + CompCode + '*' + Ref_No);
            }
            else {
                var AllKeys = $("#TxtAllprintKey").val();
                AllKeys = AllKeys.replace("," + CompCode + '*' + Ref_No, "");
                $("#TxtAllprintKey").val(AllKeys);
            }

        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;

        },
        ondblClickRow: function (rowid) {
            var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'KEY_NUMBER');
            jQuery("#nanoGallery2").nanoGallery("destroy");

            BindDatatableSketch(rowid);
            NanoEvent("0");
            //url = "Sketch/Default.aspx?Ref_No=" + Ref_No;
            //window.open(url, 'popup_window', 'width=800,height=600,left=200,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        }

    });

    jQuery("#GrdSampleBuyerOrder").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}

function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
        if (character.match(restrictionType)) {
            if (checkdot == "checkdot") {
                return !isNaN(myfield.value.toString() + character);
            } else {
                return true;
            }
        } else {
            return false;
        }
    }
}
function ClearAllPopupFields() {
    $("#TxtBuyer").val('');
    $("#TxtBrand").val('');
    $("#TxtSize").val('');
    $("#TxtNewStyle").val('');
    $("#TxtFabric").val('');
    $("#TxtPrint").val('');
    $("#TxtColour").val('');
    $("#TxtQuality").val('');
    $("#TxtDesc").val('');
    $("#TxtPurchasedBy").val('');
    $("#TxtPrice").val('');
    $("#TxtQty").val('');
    $("#TxtRemarks").val('');

    $("#DivPic1").find('img').remove();
    $("#txtfileupload1").val('');
    $("#txtfileupload2").val('');
    $("#txtfileupload3").val('');
    $("#txtfileupload1").show();
    $("#txtfileupload2").show();
    $("#txtfileupload3").show();
    $("#DivPic1").css('display', 'none');
    $("#MainDiv1").show();

    $('#TxtpurchaseDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
}

function lblrowid(cellvalue, options, rowObject) {
    var str = "<label id='lblrowid-" + options.rowId + "'>" + options.rowId + "</label>";
    return str;
}

function lnkDescript(cellvalue, options, rowObject) {

    var Type = $('#ddlType').val();
    var url = "/SampleOrder/DesignSample/UploadDocument/ImageHanderView.ashx?Tbid=" + rowObject.PicID + "&RefNo=SO-18-5457&PicNo=1&t=1546084334574";
    if (Type == 1) {
        return " <a href='javascript:void(0)'>" + rowObject.DESCRIPTION + "<a>";
    }
    else {
        return "  <a style='display:none' id='ImageID-" + options.rowId + "' href='" + url + "'></a><a onmouseover='MouseOver("
            + options.rowId + ",event)' onmouseout='MouseOut(" + options.rowId + ",event)' href='javascript:void(0)'>" + rowObject.DESCRIPTION + "<a>";
    }
    //return '';
}

function OpenImage(id) {
    // var src = $('#Scontent-' + id).attr('src');
    var src = $('#ImageID-' + id).attr('href');
    window.open(src, 'popup_window', 'width=600,height=500,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    $("#ImageHandle").fadeOut("slow")
    return;
}

function MouseOver(id, e) {

    var src = $('#ImageID-' + id).attr('href');
    $("#ImageHandle").append("<div align='center' onmouseout='MouseOutTD(" + id + ",event)' style='background-color: white; width: 180px; height: 140px;position:absolute' id='DivShow' class='image-cropper1'>"
        + "<a onclick='OpenImage(" + id + ")' href='javascript:void(0)'><img id='Scontent-" + id + "' style='width: 150px;' align='center'  src='" + src + "' class='rounded1' /></a></div>")
    var o = {
        left: e.pageX - 200,
        top: e.pageY - 10
    };
    $("#ImageHandle").fadeIn("slow").offset(o);
}
function MouseOutTD(id) {
    $("#ImageHandle").fadeOut("slow")
}
function LnkLaststatus(cellvalue, options, rowObject) {
    //onclick="OpenIssueChallanPopUp(' + options.rowId + ');"
    return '<a href=javascript:void(0);  title="' + rowObject.LaststatusToolTip + '" >' + rowObject.LastStatus + '</a>';
}

function LnkEdit(cellvalue, options, rowObject) {
    var str = '<img  src="/images/Log.png" id="AHistory' + options.rowId + '" onclick="openHistory(' + options.rowId + ');" alt="History" title="Click To View History" style="width:20px;height:20px"></img>';
    str += '<img  src="/images/Edit1.png" id="AEdit' + options.rowId + '" onclick="openEditablepopup(' + options.rowId + ');" alt="Edit" title="Click to Edit" style="width:20px;height:20px"></img>';
    return str;
}

function openEditablepopup(CurrRowId) {

    $("#DivaddSampleBuyer").data('GridRowid', CurrRowId);
    var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'KEY_NUMBER');
    var Sample_Buyer = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Sample_Buyer');
    BindDatatable(Ref_No);


    var N_Compcode = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'N_Compcode');
    var Buyer = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Buyer');
    var Style = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Style');
    var description = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'DESCRIPTION');
    var Fabric = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'FABRIC');
    var Color = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Colour');


    $("#lblBuyer").text(Buyer);
    $("#lblBand").text();
    $("#lblStyle").text(Style);
    $("#lblDesc").text(description);
    $("#lblfabric").text(Fabric);
    $("#lblColor").text(Color);


    $("#DDLBuyer").val(Sample_Buyer).find('option:selected');
    //$("#DDLBuyer").val(Sample_Buyer).attr('selected', 'selected');
    $("#LblRefNo").text(Ref_No);
    $("#BtnSave").val('Update');
    $("#DivaddSampleBuyer").dialog('open');
}

function UploadFile() {
    var fileUpload1 = $("#txtfileupload1").get(0);
    var files1 = fileUpload1.files;
    var test = new FormData();
    if (files1.length != 0) {
        test.append(files1[0].name, files1[0]);
        SaveImage(test, 1);
    }
}

function SaveImage(test, ImgeNo) {
    var CompCode = $("#HCompcode").val();

    var RefNo = $("#LblRefNo").text();
    $.ajax({
        url: "UploadDocument/Handler.ashx?RefNo=" + RefNo + "&ImgeNo=" + ImgeNo + "&Compcode=" + CompCode + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}

function BindDatatable(RefNo) {

    var CompCode = $("#HCompcode").val();

    $("#txtfileupload1").val('');
    $("#DivPic1").find('img').remove();
    $("#DivPic1").css('display', 'none');
    $("#txtfileupload1").hide();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDatatable",
        contentType: "application/json; charset=utf-8",
        data: { Refno: JSON.stringify(RefNo), CompCode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            var src1 = "";
            var src2 = "";
            var RowId = 1;

            $("#MainDiv1").show();
            $("#txtfileupload1").show();
            src1 = '<img id="GetImge1' + RowId + '" src="/images/NoImageAvailable.jpg"  style="width:200px;height:200px;display:none"  ondblclick="return UploadImag(1,this);"  />';

            $.each(response.d, function () {

                if (this.Pic1 == '') {
                    $("#MainDiv1").show();
                    $("#txtfileupload1").show();
                    src1 = '<img id="GetImge1' + RowId + '" src="/images/NoImageAvailable.jpg"  style="width:200px;height:200px;display:none"  ondblclick="return UploadImag(1,this);"  />';
                }
                else {
                    $("#DivPic1").css('display', '');
                    $("#MainDiv1").hide();
                    $("#txtfileupload1").hide();
                    src1 = '<img id="GetImge1' + RowId + '" src="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=1&t=' + new Date().getTime() + '"  style="width:200px;height:200px" ondblclick="return UploadImag(1,this);" />';
                }

            });

            $("#DivPic1").append(src1);

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function UploadImag(PicNo, Ctrl) {
    if (PicNo == 1) {
        $('#txtfileupload1').trigger('click');
    }

}
function UploadImag1(PicNo, Ctrl) {

    var UpdateSave = $("#BtnSave").val();
    if (UpdateSave == 'Update') {
        if (PicNo == 1) {
            $("#txtfileupload1").hide();
            $("#GetImge11").css('display', '');
            $("#GetImge11").attr("src", "/images/Active.png");
            $("#DivPic1").css('display', '');
            $("#MainDiv1").hide();
        }
    }
    else {
        if (PicNo == 1) {
            var src1 = '<img id="GetImge11" src="/images/Active.png"  style="width:200px;height:200px"  ondblclick="return UploadImag(1,this);"  />';
            $("#txtfileupload1").hide();
            $("#DivPic1").append(src1);
            $("#DivPic1").css('display', '');
            $("#MainDiv1").hide();
        }
    }
}

function ValidateFields() {
    //var Buyer = $("#TxtBuyer").val();
    var BuyerId = $("#DDLBuyer").find("option:selected").val();
    var DescId = $("#DDLDesc").find("option:selected").val();
    var PurchasedByID = $("#DDLPurchasedBy").find("option:selected").val();
    var FabricId = $("#DDLFabric").find("option:selected").val();
    var Style = $("#TxtNewStyle").val();
    var Desc = $("#TxtDesc").val();
    var Qty = $("#TxtQty").val();
    var Price = $("#TxtPrice").val();
    var PurchaseDate = $("#TxtpurchaseDate").val();
    var PurchasedBy = $("#TxtPurchasedBy").val();
    var Fabric = $("#TxtFabric").val();

    var Currency = $("#DDLCurrency").find("option:selected").val();

    if (Buyer == '') {
        alert('Please Enter Buyer !');
        return false;
    }

    if (Style == '') {
        alert('Please enter Style !');
        return false;
    }

    if (Desc == '') {
        alert('Please Enter description !');
        return false;
    }

    if (Qty == '') {
        alert('Please enter Qty !');
        return false;
    }

    if (Price == '') {
        alert('Please enter Price !');
        return false;
    }

    if (Currency == 0) {
        alert('Please Enter Currency !');
        return false;
    }

    if (PurchaseDate == '') {
        alert('Please Enter Puchase Date !');
        return false;
    }

    if (PurchasedBy == '') {
        alert('Please Enter Puchase By !');
        return false;
    }

    if (Fabric == '') {
        alert('Please Enter Fabric !');
        return false;
    }


    return true;
}

function AutoExpandDropDown(Ctrl) {

    var size = $(Ctrl).find("option").size();
    if (size != $(Ctrl).prop('size')) {
        $(Ctrl).prop('size', size);
    }
    else {
        $(Ctrl).prop('size', 1);
    }

}

function DrpDownSelect(Ctrl) {
    var PareCtrlName = $(Ctrl).parent();
    $(PareCtrlName).prop('size', 1);

    if (PareCtrlName == 'DDLFabric')
        BindMaterial("DDLQuality", 3, '', $(PareCtrlName).find("option:selected").val());
}

function OpenIssueChallanPopUp(RowId) {

    var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'KEY_NUMBER');
    var Buyer = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'Buyer').replace("&", "@");
    var Style = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'Style');
    var CompCode = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'PartyCode');
    url = "IssueSample/IssueSample.aspx?RefNo=" + Ref_No + "&Buyer=" + Buyer + "&Style=" + Style + "&CompCode=" + CompCode + "&SampleType=D";
    window.open(url, 'popup_window', 'width=520,height=600,left=350,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
}

function FilterCatalogue() {
    $("#DivFilterCatalogue").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 300,
        width: 300,
        title: "Search Catalogue"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

}
function SelTreeChange() {
    $("#HCountPageload").val(1);
    var Selbuyer = "";
    var Selbrand = "";
    var SelStyle = "";
    var SelMerchant = "";
    var SelUnit = "";


    $('.CTUnit:checked').each(function () {
        SelUnit += $(this).attr('value') + ',';
        //[0].nextSibling.nodeValue.trim() + ',';
    });
    SelUnit = SelUnit.substring(0, SelUnit.length - 1);
    $("#HSelUnit").val(SelUnit);



    $('.CTBuyer:checked').each(function () {
        Selbuyer += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });
    var Selbuyer = Selbuyer.substring(0, Selbuyer.length - 1);
    $("#HSelBuyer").val(Selbuyer);


    $('.CTBrand:checked').each(function () {
        Selbrand += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });
    var Selbrand = Selbrand.substring(0, Selbrand.length - 1);
    $("#HSelBrand").val(Selbrand);

    $('.CTStyle:checked').each(function () {
        SelStyle += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });
    var SelStyle = SelStyle.substring(0, SelStyle.length - 1);
    $("#HSelStyle").val(SelStyle);

    $('.CTMerchant:checked').each(function () {
        SelMerchant += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });
    var SelStyle = SelMerchant.substring(0, SelMerchant.length - 1);
    $("#HSelMerchant").val(SelMerchant);

    var CTUnit = $(".CTUnit:checked").length;
    var CAllUnit = $(".CTUnit").length;

    if (CTUnit == CAllUnit) {
        $(".CAllUnit").prop("checked", true);
        $("#HSelUnit").val('');
    }
    else {
        $(".CAllUnit").prop("checked", false);
    }

    var CTBuyer = $(".CTBuyer:checked").length;
    var AllBuyer = $(".CTBuyer").length;

    if (CTBuyer == AllBuyer) {
        $(".CAllBuyer").prop("checked", true);
        $("#HSelBuyer").val('');
    }
    else {
        $(".CAllBuyer").prop("checked", false);
    }

    var CTBrand = $(".CTBrand:checked").length;
    var AllBrand = $(".CTBrand").length;

    if (CTBrand == AllBrand) {
        $(".CAllBrand").prop("checked", true);
        $("#HSelBrand").val('');

    }
    else {
        $(".CAllBrand").prop("checked", false);
    }

    var CTStyle = $(".CTStyle:checked").length;
    var AllStyle = $(".CTStyle").length;

    if (CTStyle == AllStyle) {
        $(".CAllStyle").prop("checked", true);
        $("#HSelStyle").val('');
    }
    else {
        $(".CAllStyle").prop("checked", false);
    }

    var CTMerchant = $(".CTMerchant:checked").length;
    var AllMerchant = $(".CTMerchant").length;

    if (CTMerchant == AllMerchant) {
        $(".CAllMerchant").prop("checked", true);
        $("#HSelMerchant").val('');
    }
    else {
        $(".CAllMerchant").prop("checked", false);
    }



    BindGrid('',0);


}
function CreateTreeView() {

    CountPageload = 1;

    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var oldBuyer = "";
    var oldBrand = "";
    var oldStyle = "";
    var oldprodMerchandiser = "";
    var oldN_CompCode = "";
    $("#ULBuyer").empty();
    $("#ULBrand").empty();
    $("#ULStyle").empty();
    $("#ULMerchant").empty();
    $("#ULUnit").empty();
    //$("#gs_LastStatus").empty();


    //$("#gs_LastStatus").append($("<option></option>").attr("value", '').text('[All]'));
    //$("#gs_LastStatus").append($("<option></option>").attr("value", 'Returnable').text('Returnable'));
    //$("#gs_LastStatus").append($("<option></option>").attr("value", 'Received').text('Received'));
    //$("#gs_LastStatus").append($("<option></option>").attr("value", 'Non Returnable').text('Non Returnable'));
    //$("#gs_LastStatus").append($("<option></option>").attr("value", 'In House').text('In House'));



    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvUnitAll"><input type="checkbox" onchange="SelAllUnit();" class="CAllUnit" value="All" checked="Checked">ALL</div></li>'
    $("#ULUnit").append(str);


    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBuyerAll"><input type="checkbox" onchange="SelAllBuyer();" class="CAllBuyer" value="All" checked="Checked">ALL</div></li>'
    $("#ULBuyer").append(str);


    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBrandAll"><input type="checkbox" onchange="SelAllBrand();" class="CAllBrand" value="All" checked="Checked">ALL</div></li>'
    $("#ULBrand").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvStyleAll"><input type="checkbox" onchange="SelAllStyle();" class="CAllStyle" value="All" checked="Checked">ALL</div></li>'
    $("#ULStyle").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvMerchantAll"><input type="checkbox" onchange="SelAllMerchant();" class="CAllMerchant" value="All" checked="Checked">ALL</div></li>'
    $("#ULMerchant").append(str);

    for (var j = 0; j < idDetails.length; j++) {
        var N_CompCode = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'N_CompCode');
        var CompCode = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'CompCode');
        var divContent = $('#ULUnit').text();
        //if (j % 2 == 0)
        ///    $('#GrdSampleBuyerOrder').jqGrid('setRowData', idDetails[j], false, "GridRowSelFOrImage");

        if (N_CompCode != "" && oldN_CompCode != N_CompCode && divContent.indexOf(N_CompCode) == -1) {
            var str = '<li data-position=' + N_CompCode + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvUnit"><input type="checkbox" onchange="SelTreeChange();" class="CTUnit" value=' + CompCode + ' checked="Checked">' + N_CompCode + '</div></li>'
            $("#ULUnit").append(str);
            //   $("#gs_LastStatus").append($("<option></option>").attr("value", N_CompCode.trim().replace('GI', '').replace('RC', '')).text(N_CompCode.trim().replace('GI', '').replace('RC', '')));
            oldN_CompCode = N_CompCode;


        }
        var Buyer = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Buyer');
        var divContent = $('#ULBuyer').text();

        if (Buyer != "" && oldBuyer != Buyer && divContent.indexOf(Buyer) == -1) {
            var str = '<li data-position=' + Buyer + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBuyer"><input type="checkbox" onchange="SelTreeChange();" class="CTBuyer" value=' + Buyer + ' checked="Checked">' + Buyer + '</div></li>'
            $("#ULBuyer").append(str);
            oldBuyer = Buyer;
        }
        var Brand = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'brand');
        var divContent = $('#ULBrand').text();
        if (Brand != "" && oldBuyer != Brand && divContent.indexOf(Brand) == -1) {
            var str = '<li data-position=' + Brand + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBrand"><input type="checkbox" onchange="SelTreeChange();" class="CTBrand" checked="Checked">' + Brand + '</div></li>'
            $("#ULBrand").append(str);
            oldBrand = Brand;
        }

        var Style = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Style');
        var divContent = $('#ULStyle').text();
        if (Style != "" && oldStyle != Style && divContent.indexOf(Style) == -1) {
            var str = '<li data-position=' + Style + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvStyle"><input type="checkbox" onchange="SelTreeChange();" class="CTStyle" checked="Checked">' + Style + '</div></li>'
            $("#ULStyle").append(str);
            oldStyle = Style;
        }

        var prodMerchandiser = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'SampleMerchandiser');
        var divContent = $('#ULMerchant').text();

        if (prodMerchandiser != "" && oldprodMerchandiser.trim().toUpperCase() != prodMerchandiser.trim().toUpperCase() && divContent.indexOf(prodMerchandiser) == -1) {
            var str = '<li data-position=' + prodMerchandiser + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvMerchant"><input type="checkbox" onchange="SelTreeChange();" class="CTMerchant" checked="Checked">' + prodMerchandiser + '</div></li>'
            $("#ULMerchant").append(str);
            oldprodMerchandiser = prodMerchandiser;
        }

    }

    $(".Buyerlist li").sort(sort_li).appendTo('.Buyerlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }

    $(".Brandlist li").sort(sort_li).appendTo('.Brandlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }


    $(".Stylelist li").sort(sort_li).appendTo('.Stylelist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }
    $(".Merchantlist li").sort(sort_li).appendTo('.Merchantlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }
}
function SelAllBuyer() {
    $(".CTBuyer").prop('checked', $(".CAllBuyer").prop('checked'));
    SelTreeChange();
}
function SelAllBrand() {
    $(".CTBrand").prop('checked', $(".CAllBrand").prop('checked'));
    SelTreeChange();
}
function SelAllStyle() {
    $(".CTStyle").prop('checked', $(".CAllStyle").prop('checked'));
    SelTreeChange();
}
function SelAllMerchant() {
    $(".CTMerchant").prop('checked', $(".CAllMerchant").prop('checked'));
    SelTreeChange();
}
function SelAllUnit() {
    $(".CTUnit").prop('checked', $(".CAllUnit").prop('checked'));
    SelTreeChange();
}
function LnkEdit(cellvalue, options, rowObject) {

    var Type = $('#ddlType').val();
    var url = "/SampleOrder/DesignSample/UploadDocument/ImageHanderView.ashx?Tbid=" + rowObject.PicID + "&RefNo=SO-18-5457&PicNo=1&t=1546084334574";

    var str = "";
    if (Type == 1) {
        str = '<img  src="/images/Log.png" id="AHistory' + options.rowId + '" onclick="openHistory(' + options.rowId + ');" alt="History" title="Click To View History" style="width:20px;height:20px"></img>';
        str += '<img  src="/images/Edit1.png" id="AEdit' + options.rowId + '" onclick="openEditablepopup(' + options.rowId + ');" alt="Edit" title="Click to Edit" style="width:20px;height:20px"></img>';
    }
    else {
        str = '<img  src="/images/ImageIco.png" id="AEdit' + options.rowId + '"   onclick="MouseOver(' + options.rowId + ',event);" alt="Style Image" title="Style Image" style="width:20px;height:20px"></img>';
        str += '<img  src="/images/Log.png" id="AHistory' + options.rowId + '" onclick="openHistory(' + options.rowId + ');" alt="History" title="Click To View History" style="width:20px;height:20px"></img>';
        str += '<img  src="/images/Edit1.png" id="AEdit' + options.rowId + '" onclick="openEditablepopup(' + options.rowId + ');" alt="Edit" title="Click to Edit" style="width:20px;height:20px"></img>';

    }
    return str;
}

function openHistory(RowId) {
    var ChallanNo = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'KEY_NUMBER');
    var Compcode = $("#GrdSampleBuyerOrder").jqGrid('getCell', RowId, 'CompCode');
    $("#dv_container").empty();
    $.ajax({
        type: 'POST',
        url: URL + "/ViewHistory",
        data: "{Refno:" + JSON.stringify(ChallanNo) + ",CompCode:" + JSON.stringify(Compcode) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#dv_container").append(response.d);
            $("#Div_Report").dialog("open");
        }
    });
}

function BindDatatableSketch(CurrRowId) {

    var src1 = "";

    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    imageID = 0;

    var GridLength = (CurrRowId == "0" ? idDetails.length : parseInt(CurrRowId));

    if (CurrRowId == 0) {
        for (var j = 0; j < idDetails.length; j++) {

            var TableSrc = "";
            var Buyer = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Buyer');
            var Style = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Style');
            var DESCRIPTION = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'DESCRIPTION');
            var FABRIC = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'FABRIC');
            var SampleMerchandiser = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'SampleMerchandiser');
            var KEY_NUMBER = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'KEY_NUMBER');
            var PicID = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PicID');
            var LastStatus = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'LastStatus');

            var lblrowid = $("#lblrowid-" + idDetails[j]).text();

            TableSrc = "<table style='width:100%;text-align:left'>";
            TableSrc += "<tr><td style='width:100%;text-align:left'>Buyer : ";
            TableSrc += Buyer + "</td>";
            TableSrc += "</tr>";
            TableSrc += "<tr><td style='width:100%;text-align:left'>Style : ";
            TableSrc += Style + "</td>";
            TableSrc += "</tr>";

            TableSrc += "<tr><td style='width:100%;text-align:left'>Desc : ";
            TableSrc += DESCRIPTION + " </td>";
            TableSrc += "</tr>";

            TableSrc += "<tr><td style='width:100%;text-align:left'>Fabric : ";
            TableSrc += FABRIC + "</td>";
            TableSrc += "</tr>";

            TableSrc += "<tr><td style='width:100%;text-align:left;min-width:80px'>Purchased By : ";
            TableSrc += SampleMerchandiser + "</td>";
            TableSrc += "</tr>";
            //onclick='OpenIssueChallanPopUp(" + lblrowid + ");'
            TableSrc += "<tr><td style='width:100%;text-align:left;min-width:80px' >Status : <u> ";
            TableSrc += LastStatus + " </u></td>";
            TableSrc += "</tr>";

            TableSrc += "<tr><td style='width:100%;text-align:left;min-width:80px' onclick='openEditablepopup(" + lblrowid + ");'> </td> ";
            TableSrc += "</tr>";

            TableSrc += "<tr><td style='width:100%;text-align:right;min-width:80px' onclick='openHistory(" + lblrowid + ");'>History </td> ";
            TableSrc += "</tr>";

            TableSrc += "<tr><td style='width:100%;text-align:center;min-width:80px' onclick='openEditablepopup(" + lblrowid + ");'>Edit </td> ";
            TableSrc += "</tr>";

            TableSrc += "</table>";

            src1 += '<a href="/SampleOrder/DesignSample/UploadDocument/ImageHanderView.ashx?Tbid=' + PicID + '&RefNo=' + KEY_NUMBER + '&PicNo=1&t=' + new Date().getTime() + '" data-ngthumb="/SampleOrder/DesignSample/UploadDocument/ImageHanderView.ashx?Tbid=' + PicID + '&RefNo=' + KEY_NUMBER + '&PicNo=1&t=' + new Date().getTime() + '" data-ngdesc="' + TableSrc + '">' + KEY_NUMBER + '</a>';

        }
    }
    else {
        //   for (var j = CurrRowId - 1; j < CurrRowId; j++) {

        var TableSrc = "";
        var Buyer = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowId, 'Buyer');
        var Style = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowId, 'Style');
        var DESCRIPTION = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowId, 'DESCRIPTION');
        var FABRIC = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowId, 'FABRIC');
        var SampleMerchandiser = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowId, 'SampleMerchandiser');
        var KEY_NUMBER = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowId, 'KEY_NUMBER');
        var PicID = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowId, 'PicID');
        var LastStatus = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'LastStatus');

        var lblrowid = $("#lblrowid-" + idDetails[j]).text();

        TableSrc = "<table style='width:100%;text-align:left'>";

        TableSrc += "<tr><td style='width:100%;text-align:left'>Buyer : ";
        TableSrc += Buyer + "</td>";
        TableSrc += "</tr>";

        TableSrc += "<tr><td style='width:100%;text-align:left'>Style : ";
        TableSrc += Style + "</td>";
        TableSrc += "</tr>";

        TableSrc += "<tr><td style='width:100%;text-align:left'>Desc : ";
        TableSrc += DESCRIPTION + " </td>";
        TableSrc += "</tr>";

        TableSrc += "<tr><td style='width:100%;text-align:left'>Fabric : ";
        TableSrc += FABRIC + "</td>";
        TableSrc += "</tr>";

        TableSrc += "<tr><td style='width:100%;text-align:left;min-width:80px'>Purchased By : ";
        TableSrc += SampleMerchandiser + "</td>";
        TableSrc += "</tr>";
        //onclick='OpenIssueChallanPopUp(" + lblrowid + ");
        TableSrc += "<tr><td style='width:100%;text-align:left;min-width:80px' '>Status : <u> ";
        TableSrc += LastStatus + " </u></td>";
        TableSrc += "</tr>";

        TableSrc += "<tr><td style='width:100%;text-align:left;min-width:80px' onclick='openEditablepopup(" + lblrowid + ");'> </td> ";
        TableSrc += "</tr>";

        TableSrc += "<tr><td style='width:100%;text-align:left;min-width:80px' onclick='openHistory(" + lblrowid + ");'>History </td> ";
        TableSrc += "</tr>";

        TableSrc += "<tr><td style='width:100%;text-align:center;min-width:80px' onclick='openEditablepopup(" + lblrowid + ");'>Edit </td> ";
        TableSrc += "</tr>";


        TableSrc += "</table>";

        src1 += '<a href="/SampleOrder/DesignSample/UploadDocument/ImageHanderView.ashx?Tbid=' + PicID + '&RefNo=' + KEY_NUMBER + '&PicNo=1&t=' + new Date().getTime() + '" data-ngthumb="/SampleOrder/DesignSample/UploadDocument/ImageHanderView.ashx?Tbid=' + PicID + '&RefNo=' + KEY_NUMBER + '&PicNo=1&t=' + new Date().getTime() + '" data-ngdesc="' + TableSrc + '">' + KEY_NUMBER + '</a>';
        //}
    }
    $("#nanoGallery2").append(src1);
}

function NanoEvent(evId) {

    jQuery("#nanoGallery2").nanoGallery({
        fnThumbnailInit: null,
        fnThumbnailHoverInit: null,
        fnThumbnailHoverResize: null,
        thumbnailWidth: 175, thumbnailHeight: 175,
        itemsBaseURL: '',
        thumbnailHoverEffect: [{ 'name': 'scaleLabelOverImage', 'duration': 300 }, { 'name': 'borderLighter' }],
        colorScheme: 'clean',
        locationHash: false,
        thumbnailLabel: { display: true, position: 'overImageOnTop', align: 'center' },
        viewerDisplayLogo: true,
        containerViewerDisplayed: false

    });

    if (evId != 2) {

        $("#DVSkecth").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 550,
            width: 1000,
            title: "Design Sample Sketch"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    }

}
