var URL = "SampleBuyerOrder.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    $("#HCountPageload").val(0);

    GenerateRefNo();
    $('#TxtpurchaseDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#DivaddSampleBuyer").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 480,
        width: 900,
        title: "Sample Purchase Detail"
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
        //openSampleBuyer();
    });

    $('.ui-icon').click(function (event) {
        $("#DivaddSampleBuyer").hide();
    });
    BindDropDowns();
    TextBoxKeyUp();
    BindGrid('');
    $("#BtnSave").click(function () {
        if (ValidateFields() == false)
            return;

        SaveSampleOrder();
        BindGrid('');
        GenerateRefNo();
        $("#DivaddSampleBuyer").dialog('close');
    });

    $("#BtnViewSketch").click(function () {

        var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
        var AllrefNos = "";
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            var Ref_No = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Ref_No');
            AllrefNos += Ref_No + ",";
        }

        document.cookie = "AllrefNos=" + AllrefNos + "";

        url = "Sketch/Default.aspx";
        window.open(url, 'popup_window', 'width=800,height=600,left=200,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    });


    $('#TxtUniversalSearch').bind('input', function () {
        $("#HCountPageload").val(0);
        BindGrid($("#TxtUniversalSearch").val());
    });

    $("#TxtUniversalSearch").keypress(function (e) {
        if (e.which == 13) {
            $("#HCountPageload").val(0);
            BindGrid($("#TxtUniversalSearch").val());
            return false;
        }
    });

    //$("#DDLHead").change(function () {
    //    var Head = $("#DDLHead option:selected").val();
    //    if (Head == 0)
    //        window.location.href = 'SampleBuyerOrder.aspx?BoughtOwn=0';
    //    else if (Head == 1)
    //        window.location.href = '../DesignSample/DesignSample.aspx?BoughtOwn=1';
    //    else if (Head == 2)
    //        window.location.href = '../ProductionSample/OrderDetail.aspx';
    //    else if (Head == 3)
    //        window.location.href = '../SampleChallanRec/SampleChallanRec.aspx';
    //    else if (Head == 4)
    //        window.location.href = '../SampleChallanRec/SampleChallanRec.aspx?DesignType=1';
    //});

});
function OnLoadCallEditMethod(CompCode, LoginName, IPAddress, BoughtOwn) {
    $("#HCompcode").val(CompCode);
    $("#HLoginName").val(LoginName);
    $("#HIPAddress").val(IPAddress);
    $("#HBoughtOwn").val(BoughtOwn);

    //if (BoughtOwn == 0) {
    //    $('#DDLHead option[value="0"]').attr("selected", "selected");
    //}
    //else if (BoughtOwn == 1) {
    //    $('#DDLHead option[value="1"]').attr("selected", "selected");
    //}
    //else {
    //    $('#DDLHead option[value="2"]').attr("selected", "selected");
    //}

    BindDatatable();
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


    $("#DDLBuyer").change(function () {
        $("#TxtBuyer").val($(this).find("option:selected").text());
    });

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

    $("#TxtBuyer").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLBuyer", 4, $("#TxtBuyer").val(), '');
            AutoExpandDropDown(DDLBuyer);
        }, 1000);
    });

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
            UploadFile(response.d);
            alert("Record saved successfully !");
            return;
        }
    });
}

function GetGridValue() {

    var GridJdata = new Array();

    var BuyerId = $("#TxtBuyer").val();
    var BrandId = $("#TxtBrand").val();
    var FabricId = $("#TxtFabric").val();
    var PrintId = $("#TxtPrint").val();
    var ColourId = $("#TxtColour").val();

    var QualityId = $("#TxtQuality").val();
    var DescId = $("#TxtDesc").val();
    var PurById = $("#TxtPurchasedBy").val();

    // var PurById = $("#DDLPurchasedBy").find("Option:selected").val();
    var Currency = $("#DDLCurrency").find("Option:selected").val();

    //var BuyerId = $("#DDLBuyer").find("Option:selected").val();
    //var BrandId = $("#DDLBrand").find("Option:selected").val();
    //var FabricId = $("#DDLFabric").find("Option:selected").val();
    //var PrintId = $("#DDLPrint").find("Option:selected").val();
    //var ColourId = $("#DDLColour").find("Option:selected").val();
    //var QualityId = $("#DDLQuality").find("Option:selected").val();
    //var DescId = $("#DDLDesc").find("Option:selected").val();
    //var PurById = $("#DDLPurchasedBy").find("Option:selected").val();
    var Season = $("#TxtSeason").val().toUpperCase();

    var Size = $("#TxtSize").val();
    var Style = $("#TxtNewStyle").val();
    var Price = $("#TxtPrice").val();
    var DateOfPurchase = $("#TxtpurchaseDate").val();
    var RefNo = $("#LblRefNo").text();

    var CompCode = $("#HCompcode").val();
    var LoginName = $("#HLoginName").val();
    var IPAddress = $("#HIPAddress").val();

    var remarks = $("#TxtRemarks").val();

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
    }
    return GridJdata;
}

function BindGrid(Universalsearch) {

    var CompCode = $("#HCompcode").val();

    var BoughtOwn = $("#HBoughtOwn").val();

    var Selbuyer = $("#HSelBuyer").val();
    var SelBrand = $("#HSelBrand").val();
    var SelStyle = $("#HSelStyle").val();
    var SelMerchant = $("#HSelMerchant").val();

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
            Universalsearch: Universalsearch, BoughtOwn: BoughtOwn, Selbuyer: Selbuyer, SelBrand: SelBrand
            , SelStyle: SelStyle, SelMerchant: SelMerchant, CompCode: CompCode
        },
        colNames: ['Ref No.', 'Purchase Date', 'Buyer', 'Brand', 'Style', 'Desc', 'Size', 'Fabric', 'Print', 'Colour', 'Quality', 'Purchased By', '', 'Last Status', 'Season'
       , '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

                    { name: 'Ref_No', index: 'Ref_No', align: 'left', width: 50 },
                    { name: 'DOP', index: 'DOP', align: 'left', width: 60, search: false },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 100, search: true },
                    { name: 'Brand', index: 'Brand', align: 'left', width: 80, search: false },
                    { name: 'Style', index: 'Style', align: 'left', width: 50, search: true },
                    { name: 'Desc', index: 'Desc', align: 'left', width: 80, search: false },
                    { name: 'Size', index: 'Size', align: 'left', width: 40, hidden: true },

                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'Print', index: 'Print', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80, search: false, hidden: true },

                    { name: 'PurchaseBy', index: 'PurchaseBy', align: 'left', width: 80 },
                    { name: 'Price', index: 'Price', align: 'right', width: 60, hidden: true },
                    {
                        name: 'LastStatus', index: 'LastStatus', align: 'left', width: 50, formatter: LnkLaststatus, search: true, stype: "select"
                            , searchoptions: { value: ":[All];Returnable:Returnable;Received:Received;Non Returnable:Non Returnable;193:193;In House:In House" }
                    },
                    { name: 'Season', index: 'Season', align: 'left', width: 60 },
                    { name: 'Edit', index: 'Edit', align: 'right', width: 25, formatter: LnkEdit, search: false },
                    { name: 'Ref_No', index: 'Ref_No', align: 'left', width: 80, hidden: true },
                    { name: 'BuyerId', index: 'BuyerId', align: 'left', width: 80, hidden: true },
                    { name: 'BrandId', index: 'BrandId', align: 'left', width: 80, hidden: true },
                    { name: 'DescId', index: 'DescId', align: 'left', width: 80, hidden: true },
                    { name: 'FabId', index: 'FabId', align: 'left', width: 80, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'left', width: 80, hidden: true },
                    { name: 'ColourId', index: 'ColourId', align: 'left', width: 80, hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'left', width: 80, hidden: true },
                    { name: 'PurchaseById', index: 'PurchaseById', align: 'left', width: 80, hidden: true },
                    { name: 'Compcode', index: 'Compcode', align: 'left', width: 80, hidden: true },
                    { name: 'Qty', index: 'Qty', align: 'left', width: 80, hidden: true },
                    { name: 'Remarks', index: 'Remarks', align: 'left', width: 80, hidden: true },
                    { name: 'Currency', index: 'Currency', align: 'left', width: 80, hidden: true },
                    { name: 'LaststatusToolTip', index: 'LaststatusToolTip', align: 'left', width: 80, hidden: true },

        ],
        pager: '#GrdSampleBuyerOrderpaging',
        height: 380,
        width: 1000,
        rowNum: 2000,
        rowList: [2000, 4000, 6000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var CountPageload = $("#HCountPageload").val();
            if (CountPageload == 1)
                return;
            CreateTreeView();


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

        },
        ondblClickRow: function (rowid) {
            var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'Ref_No');
            url = "Sketch/Default.aspx?Ref_No=" + Ref_No;
            window.open(url, 'popup_window', 'width=800,height=600,left=200,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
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

    $("#dv_Image").empty();

    var src = ' <div style="border: 1px solid black;float:left;width:150px;height:150px" > ';
    src += ' <img id="GetImg1"  src="/images/Expand.jpg"  title="0"  Style="margin-top: 48px;" onclick="return UploadImag(1,this);"/>';
    src += ' <input type="file" id="txtfileupload1" class="upload" title="0" style="width: 189px;display:none;" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(1,this);" /> ';
    src += ' </div> ';
    $("#dv_Image").append(src);    
    $('#dv_Image').attr('Style', 'width:155px;');

    //$("#DivPic1").find('img').remove();
    //$("#DivPic2").find('img').remove();
    //$("#DivPic3").find('img').remove();
    //$("#txtfileupload1").val('');
    //$("#txtfileupload2").val('');
    //$("#txtfileupload3").val('');
    //$("#txtfileupload1").show();
    //$("#txtfileupload2").show();
    //$("#txtfileupload3").show();
    //$("#DivPic1").css('display', 'none');
    //$("#DivPic2").css('display', 'none');
    //$("#DivPic3").css('display', 'none');

    $("#MainDiv1").show();
    $("#MainDiv2").show();
    $("#MainDiv3").show();

    $('#TxtpurchaseDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

}
function LnkLaststatus(cellvalue, options, rowObject) {

    return '<a href=javascript:void(0); onclick="OpenIssueChallanPopUp(' + options.rowId + ');" title="' + rowObject.LaststatusToolTip + '" >' + rowObject.LastStatus + '</a>';
}

function LnkEdit(cellvalue, options, rowObject) {
    return '<img  src="/images/Edit1.png" id="AEdit' + options.rowId + '" onclick="openEditablepopup(' + options.rowId + ');" alt="Edit" title="Click to Edit" style="width:20px;height:20px"></img>';
}

function openEditablepopup(CurrRowId) {
    ClearAllPopupFields();
    $("#BtnSave").val('Update');

    var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Ref_No');

    BindDatatable(Ref_No);

    var BuyerId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'BuyerId');
    var Buyer = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Buyer');
    BindMaterial("DDLBuyer", 4, '', BuyerId);

    var BrandId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'BrandId');
    BindMaterial("DDLBrand", 5, '', BrandId);
    var Brand = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Brand');


    var FabId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'FabId');
    var Fabric = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Fabric');
    BindMaterial("DDLFabric", 0, '', FabId);

    var PrintId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'PrintId');
    var Print = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Print');
    BindMaterial("DDLPrint", 1, '', PrintId);

    var ColourId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'ColourId');
    var Colour = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Colour');
    BindMaterial("DDLColour", 2, '', ColourId);

    var QualityId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'QualityId');
    var Quality = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Quality');
    BindMaterial("DDLQuality", 3, '', QualityId);

    var PurchaseById = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'PurchaseById');
    var PurchaseBy = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'PurchaseBy');
    BindMaterial("DDLPurchasedBy", 8, '', PurchaseBy);

    var DescId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'DescId');
    var Desc = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Desc');
    BindMaterial("DDLDesc", 7, '', DescId);

    var Size = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Size');
    var Style = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Style');
    var Price = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Price');
    var DOP = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'DOP');

    var Qty = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Qty');
    var Remarks = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Remarks');
    var Currency = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Currency');
    var Season = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Season');

    $("#TxtSeason").val(Season);

    $("#TxtQty").val(Qty);
    $("#TxtRemarks").val(Remarks);

    $("#LblRefNo").text(Ref_No);

    $("#DDLBuyer option").filter(function (index) { return $(this).text() === BuyerId }).attr('selected', 'selected');

    //$('#DDLBuyer option[text=' + BuyerId + ']').attr("selected", "selected");
    $("#TxtBuyer").val(Buyer);

    $("#DDLBrand option").filter(function (index) { return $(this).text() === BrandId }).attr('selected', 'selected');
    // $('#DDLBrand option[text=' + BrandId + ']').attr("selected", "selected");
    $("#TxtBrand").val(Brand);

    $("#DDLFabric option").filter(function (index) { return $(this).text() === FabId }).attr('selected', 'selected');
    //$('#DDLFabric option[text=' + FabId + ']').attr("selected", "selected");
    $("#TxtFabric").val(Fabric);

    $("#DDLPrint option").filter(function (index) { return $(this).text() === PrintId }).attr('selected', 'selected');

    // $('#DDLPrint option[text=' + PrintId + ']').attr("selected", "selected");
    $("#TxtPrint").val(Print);

    $("#DDLColour option").filter(function (index) { return $(this).text() === ColourId }).attr('selected', 'selected');

    // $('#DDLColour option[text=' + ColourId + ']').attr("selected", "selected");
    $("#TxtColour").val(Colour);

    $("#DDLQuality option").filter(function (index) { return $(this).text() === QualityId }).attr('selected', 'selected');

    //$('#DDLQuality option[text=' + QualityId + ']').attr("selected", "selected");
    $("#TxtQuality").val(Quality);

    $("#DDLDesc option").filter(function (index) { return $(this).text() === DescId }).attr('selected', 'selected');
    //$('#DDLDesc option[text=' + DescId + ']').attr("selected", "selected");
    $("#TxtDesc").val(Desc);

    $("#DDLPurchasedBy option").filter(function (index) { return $(this).text() === PurchaseBy }).attr('selected', 'selected');

    //  $('#DDLPurchasedBy option[value=' + PurchaseById + ']').attr("selected", "selected");
    $("#TxtPurchasedBy").val(PurchaseBy);

    $("#DDLCurrency option").filter(function (index) { return $(this).text() === Currency }).attr('selected', 'selected');

    $("#TxtSize").val(Size);
    $("#TxtNewStyle").val(Style);
    $("#TxtPrice").val(Price);
    $("#TxtpurchaseDate").val(DOP);

    $("#DivaddSampleBuyer").dialog('open');
}

function UploadFile(RefID) {

    var Title = "";
    //$('.upload').each(function () {
    //    Title += this.title + ',';
    //});
    //alert(Title);

    $('.upload').each(function () {

        var test = new FormData();
        var FileUpload = this.files;
        var id = this.title;
        if (FileUpload.length != 0) {
            test.append(FileUpload[0].name, FileUpload[0]);
            SaveImage(test, RefID, id);
        }

    });

    //var fileUpload1 = $("#txtfileupload1").get(0);
    //var files1 = fileUpload1.files;

    //var fileUpload2 = $("#txtfileupload2").get(0);
    //var files2 = fileUpload2.files;

    //var fileUpload3 = $("#txtfileupload3").get(0);
    //var files3 = fileUpload3.files;


    //var test = new FormData();


    //if (files1.length != 0) {
    //    test.append(files1[0].name, files1[0]);
    //    SaveImage(test, 1);
    //}

    //if (files2.length != 0) {
    //    test.append(files2[0].name, files2[0]);
    //    SaveImage(test, 2);
    //}

    //if (files3.length != 0) {
    //    test.append(files3[0].name, files3[0]);
    //    SaveImage(test, 3);
    //}
}

function SaveImage(test, RefID, Title) {
    
    var RefNo = $("#LblRefNo").text();
    $.ajax({
        url: "UploadDocument/Handler.ashx?RefNo=" + RefID + "&RefID=" + Title,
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
    $("#txtfileupload1").val('');
    $("#txtfileupload2").val('');
    $("#txtfileupload3").val('');
    $("#DivPic1").find('img').remove();
    $("#DivPic2").find('img').remove();
    $("#DivPic3").find('img').remove();

    $("#DivPic1").css('display', 'none');
    $("#DivPic2").css('display', 'none');
    $("#DivPic3").css('display', 'none');
    $("#txtfileupload1").hide();
    $("#txtfileupload2").hide();
    $("#txtfileupload3").hide();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDatatable",
        contentType: "application/json; charset=utf-8",
        data: { Refno: JSON.stringify(RefNo) },
        dataType: "json",
        async: false,

        success: function (response) {
            var src1 = "";
            var src2 = "";
            var RowId = 1
            var ID = 0;
            $.each(response.d, function () {

                ID = this.Id;

                //if (this.Pic1 == '') {
                //    $("#MainDiv1").show();
                //    $("#txtfileupload1").show();
                //    src1 = '<img id="GetImge1' + RowId + '" src="/images/NoImageAvailable.jpg"  style="width:200px;height:200px;display:none"  ondblclick="return UploadImag(1,this);"  />';
                //}
                //else {
                //    $("#DivPic1").css('display', '');
                //    $("#MainDiv1").hide();
                //    $("#txtfileupload1").hide();
                //    src1 = '<img id="GetImge1' + RowId + '" src="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=1&t=' + new Date().getTime() + '"  style="width:200px;height:200px" ondblclick="return UploadImag(1,this);" />';
                //}

                //$("#DivPic1").append(src1);

                //if (this.Pic2 == '') {
                //    $("#MainDiv2").show();
                //    $("#txtfileupload2").show();
                //    src2 = '<img id="GetImge2' + RowId + '" src="/images/NoImageAvailable.jpg"  style="width:200px;height:200px;display:none"  ondblclick="return UploadImag(2,this);"  />';
                //}
                //else {
                //    $("#DivPic2").css('display', '');
                //    $("#MainDiv2").hide();
                //    $("#txtfileupload2").hide();
                //    src2 = '<img id="GetImge2' + RowId + '" src="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=2&t=' + new Date().getTime() + '"  style="width:200px;height:200px"  ondblclick="return UploadImag(2,this);" />';
                //}
                //$("#DivPic2").append(src2);

                //if (this.Pic3 == '') {
                //    $("#MainDiv3").show();
                //    $("#txtfileupload3").show();
                //    src3 = '<img id="GetImg3' + RowId + '" src="/images/NoImageAvailable.jpg"  style="width:200px;height:200px;display:none"   ondblclick="return UploadImag(3,this);"  />';
                //}
                //else {
                //    $("#DivPic3").css('display', '');
                //    $("#MainDiv3").hide();
                //    $("#txtfileupload3").hide();
                //    src3 = '<img id="GetImg3' + RowId + '" src="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=3&t=' + new Date().getTime() + '"  style="width:200px;height:200px"   ondblclick="return UploadImag(3,this);"/>';
                //}
                //$("#DivPic3").append(src3);



            });
            BindImages(ID);

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindImages(RefID) {
    $("#dv_Image").empty();
    var src = "";
    $.ajax({
        type: "GET",
        url: URL + "/BindImage",
        contentType: "application/json; charset=utf-8",
        data: { RefID: JSON.stringify(RefID) },
        dataType: "json",
        async: false,
        success: function (response) {
            var i = 1;
            var width = 0;
            $.each(response.d, function () {
                src += ' <div style="border: 1px solid black;float:left;margin-right: 5px;" > ';
                src += ' <img id="GetImg' + i + '" style="width:150px;height:150px" title="1"  src="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Pic1 + '"  ondblclick="return UploadImag(' + i + ',this);"/>';
                src += ' <input type="file" id="txtfileupload' + i + '" name="txtfileupload' + i + '" title=' + this.Pic1 + ' value="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Pic1 + '" class="upload" style="width: 189px;display:none;" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(' + i + ',this);" /> ';
                src += ' </div> ';
                i++;
                //alert(this.Pic1);class="zoomin frame"
            });

            src += ' <div style="border: 1px solid black;float:left;width:150px;height:150px" > ';
            src += ' <img id="GetImg' + i + '"  src="/images/Expand.jpg"  title="0"  Style="margin-top: 48px;" onclick="return UploadImag(' + i + ',this);"/>';
            src += ' <input type="file" id="txtfileupload' + i + '" class="upload" title="0" style="width: 189px;display:none;" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(' + i + ',this);" /> ';
            src += ' </div> ';
            $("#dv_Image").append(src);
            width = (i + 1) * 155;
            $('#dv_Image').attr('Style', 'width:' + width + 'px;');

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function UploadImag(PicNo, Ctrl) {

    $('#txtfileupload' + PicNo).trigger('click');
    //if (PicNo == 1) {
    //    $('#txtfileupload1').trigger('click');
    //}

    //if (PicNo == 2) {
    //    $('#txtfileupload2').trigger('click');
    //}

    //if (PicNo == 3) {
    //    $('#txtfileupload3').trigger('click');
    //}
}

function UploadImag1(PicNo, Ctrl) {

    if (Ctrl.files && Ctrl.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#GetImg' + PicNo).attr('src', e.target.result);
            $('#GetImg' + PicNo).removeAttr('Style');
            $('#GetImg' + PicNo).attr('Style', 'width:150px;height:150px');
        }
       // Ctrl.title = '0';
        reader.readAsDataURL(Ctrl.files[0]);

        if ($('#GetImg' + PicNo).attr('title') == "0") {
            $('#GetImg' + PicNo).attr('title', '1');
            var i = PicNo + 1;
            var src = ' <div style="border: 1px solid black;float:left;width:150px;height:150px" > ';
            src += ' <img  id="GetImg' + i + '"  src="/images/Expand.jpg"  title="0"  Style="margin-top: 48px;" onclick="return UploadImag(' + i + ',this);"/>';
            src += ' <input type="file" id="txtfileupload' + i + '" class="upload" title="0"  style="width: 189px;display:none;" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(' + i + ',this);" /> ';
            src += ' </div> ';
            $("#dv_Image").append(src);

            var width = (i + 1) * 155;
            $('#dv_Image').attr('Style', 'width:' + width + 'px;');
        }
    }


    //if (this.files && this.files[0]) {

    //    var filerdr = new FileReader();

    //    filerdr.onload = function (e) {
    //        $('#GetImg' + PicNo).attr('src', e.target.result);
    //    };

    //    reader.readAsDataURL(this.files[0]);

    //    var i = PicNo + 1;
    //    var src = ' <div style="border: 1px solid black;float:left;width:150px;height:150px" > ';
    //    src += ' <img  id="GetImg' + i + '"  src="/images/Expand.jpg" Style="margin-top: 48px;" onclick="return UploadImag(' + i + ',this);"/>';
    //    src += ' <input type="file" id="txtfileupload' + i + '" class="upload" style="width: 189px;display:none;" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(' + i + ',this);" /> ';
    //    src += ' </div> ';
    //    $("#dv_Image").append(src);

    //}

    //var UpdateSave = $("#BtnSave").val();
    //if (UpdateSave == 'Update') {

    //    if (PicNo == 1) {
    //        $("#txtfileupload1").hide();
    //        $("#GetImge11").css('display', '');
    //        $("#GetImge11").attr("src", "/images/Active.png");
    //        $("#DivPic1").css('display', '');
    //        $("#MainDiv1").hide();
    //    }
    //    if (PicNo == 2) {

    //        $("#txtfileupload2").hide();
    //        $("#GetImge21").css('display', '');
    //        $("#GetImge21").attr("src", "/images/Active.png");
    //        $("#DivPic2").css('display', '');
    //        $("#MainDiv2").hide();

    //    }
    //    if (PicNo == 3) {
    //        $("#txtfileupload3").hide();
    //        $("#GetImg31").css('display', '');
    //        $("#GetImg31").attr("src", "/images/Active.png");
    //        $("#DivPic3").css('display', '');
    //        $("#MainDiv3").hide();

    //    }
    //}
    //else {



    //    if (PicNo == 1) {
    //        var src1 = '<img id="GetImge11" src="/images/Active.png"  style="width:200px;height:200px"  ondblclick="return UploadImag(1,this);"  />';
    //        $("#txtfileupload1").hide();
    //        $("#DivPic1").append(src1);
    //        $("#DivPic1").css('display', '');
    //        $("#MainDiv1").hide();
    //    }
    //    if (PicNo == 2) {
    //        var src1 = '<img id="GetImge21" src="/images/Active.png"  style="width:200px;height:200px"  ondblclick="return UploadImag(1,this);"  />';
    //        $("#txtfileupload2").hide();
    //        $("#DivPic2").append(src1);
    //        $("#DivPic2").css('display', '');
    //        $("#MainDiv2").hide();
    //    }
    //    if (PicNo == 3) {
    //        var src1 = '<img id="GetImge31" src="/images/Active.png"  style="width:200px;height:200px"  ondblclick="return UploadImag(1,this);"  />';
    //        $("#txtfileupload3").hide();
    //        $("#DivPic3").append(src1);
    //        $("#DivPic3").css('display', '');
    //        $("#MainDiv3").hide();

    //    }


    //}

}


function ValidateFields() {
    var Buyer = $("#TxtBuyer").val();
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

    var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'Ref_No');
    var Buyer = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'Buyer').replace("&", "@");
    var Style = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'Style');

    url = "IssueSample/IssueSample.aspx?RefNo=" + Ref_No + "&Buyer=" + Buyer + "&Style=" + Style + "";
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


    var CTBuyer = $(".CTBuyer:checked").length;
    var AllBuyer = $(".CTBuyer").length;

    if (CTBuyer == AllBuyer) {
        $(".CAllBuyer").prop("checked", true);
    }
    else {
        $(".CAllBuyer").prop("checked", false);
    }

    var CTBrand = $(".CTBrand:checked").length;
    var AllBrand = $(".CTBrand").length;

    if (CTBrand == AllBrand) {
        $(".CAllBrand").prop("checked", true);
    }
    else {
        $(".CAllBrand").prop("checked", false);
    }

    var CTStyle = $(".CTStyle:checked").length;
    var AllStyle = $(".CTStyle").length;

    if (CTStyle == AllStyle) {
        $(".CAllStyle").prop("checked", true);
    }
    else {
        $(".CAllStyle").prop("checked", false);
    }

    var CTMerchant = $(".CTMerchant:checked").length;
    var AllMerchant = $(".CTMerchant").length;

    if (CTMerchant == AllMerchant) {
        $(".CAllMerchant").prop("checked", true);
    }
    else {
        $(".CAllMerchant").prop("checked", false);
    }

    if ($(".CAllBuyer").prop("checked") == false) {
        $('.CTBuyer:checked').each(function () {
            Selbuyer += $(this)[0].nextSibling.nodeValue.trim() + ',';
        });
        var Selbuyer = Selbuyer.substring(0, Selbuyer.length - 1);
        $("#HSelBuyer").val(Selbuyer);
    }


    if ($(".CAllBrand").prop("checked") == false) {
        $('.CTBrand:checked').each(function () {
            Selbrand += $(this)[0].nextSibling.nodeValue.trim() + ',';
        });
        var Selbrand = Selbrand.substring(0, Selbrand.length - 1);
        $("#HSelBrand").val(Selbrand);
    }

    if ($(".CAllStyle").prop("checked") == false) {

        $('.CTStyle:checked').each(function () {
            SelStyle += $(this)[0].nextSibling.nodeValue.trim() + ',';
        });
        var SelStyle = SelStyle.substring(0, SelStyle.length - 1);
        $("#HSelStyle").val(SelStyle);
    }

    if ($(".CAllMerchant").prop("checked") == false) {

        $('.CTMerchant:checked').each(function () {
            SelMerchant += $(this)[0].nextSibling.nodeValue.trim() + ',';
        });
        var SelStyle = SelMerchant.substring(0, SelMerchant.length - 1);
        $("#HSelMerchant").val(SelMerchant);
    }

    BindGrid('');


}
function CreateTreeView() {

    CountPageload = 1;

    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var oldBuyer = "";
    var oldBrand = "";
    var oldStyle = "";
    var oldprodMerchandiser = "";
    $("#ULBuyer").empty();
    $("#ULBrand").empty();
    $("#ULStyle").empty();
    $("#ULMerchant").empty();

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBuyerAll"><input type="checkbox" onchange="SelAllBuyer();" class="CAllBuyer" value="All" checked="Checked">ALL</div></li>'
    $("#ULBuyer").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBrandAll"><input type="checkbox" onchange="SelAllBrand();" class="CAllBrand" value="All" checked="Checked">ALL</div></li>'
    $("#ULBrand").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvStyleAll"><input type="checkbox" onchange="SelAllStyle();" class="CAllStyle" value="All" checked="Checked">ALL</div></li>'
    $("#ULStyle").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvMerchantAll"><input type="checkbox" onchange="SelAllMerchant();" class="CAllMerchant" value="All" checked="Checked">ALL</div></li>'
    $("#ULMerchant").append(str);

    for (var j = 0; j < idDetails.length; j++) {
        var Buyer = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Buyer');
        var divContent = $('#ULBuyer').text();

        if (Buyer != "" && oldBuyer != Buyer && divContent.indexOf(Buyer) == -1) {
            var str = '<li data-position=' + Buyer + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBuyer"><input type="checkbox" onchange="SelTreeChange();" class="CTBuyer" value=' + Buyer + ' checked="Checked">' + Buyer + '</div></li>'
            $("#ULBuyer").append(str);
            oldBuyer = Buyer;
        }
        var Brand = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Brand');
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

        var prodMerchandiser = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PurchaseBy');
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