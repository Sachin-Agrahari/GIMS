var URL = "OrderBreakup.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var OldSetCount = 1;
//RowColor Explain
//0 For  Save 
//2 For  Delete
var CheckAdd = 0;
var CancelStyle = 0;
var myColors = [
    '#8A2BE2', '#5F9EA0', '#008B8B', '#9370DB', '#33CC99', '#1589FF', '#9E7BFF', '#808000', '#1F88A7'
];

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
});

function OnLoadCallEditMethod(CompCode, Company, Factory, Username, Compname, Key_number, StyleId, Style_Category
    , BuyerId, StyleType, Del_term, SamePremises, MinDeliveryDate, EditPCD, strProject, BoBreakup, holdEnable, CANCELLEDStyle) {

    CancelStyle = CANCELLEDStyle;
    $("#HholdEnable").val(holdEnable);

    if (BuyerId == 3282) {
        PORevisionPopup(Key_number);
    }

    if (Key_number == '') {
        alert('Key Number Not Found !');
        return;
    }

    if (StyleId == '' || StyleId == 0) {
        alert('Style not Found !');
        return;
    }

    if (CompCode == '') {
        alert('Session Expired !');
        return;
    }
    if (SamePremises == 0) {
        $("#BtnFinalSave").hide();
    }

    if (strProject != "0") {
        $("#DDL_Status option[value='Un Shipped']").remove();
        $("#DDL_Status option[value='Partial']").remove();
        $("#DDL_Status").append('<option value="Projected">Projected</option>');
    }

    $("#HBoBreakup").val(BoBreakup);

    $("#HEditPCD").val(EditPCD);

    $("#HMinExfactdate").val(MinDeliveryDate);
    $("#HCompcode").val(CompCode);
    $("#HKey_Number").val(Key_number);
    $("#HStyleId").val(StyleId);
    $("#HStyle_Category").val(Style_Category);
    $("#HStyleType").val(StyleType);

    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);
    $("#HBuyerId").val(BuyerId);
    $("#HDel_term").val(Del_term);

    BindAlleditDropDown("DDL_Desc", 5, "0", "", "");
    BindAlleditDropDown("LongDDL_Desc", 5, "0", "", "");
    BindAlleditDropDown("DDL_Premises", 6, "0", "", "");
    BindAlleditDropDown("DDL_Type", 7, "0", "", "");
    BindAlleditDropDown("DDL_Store", 8, "0", "", "");
    BindAlleditDropDown("DDL_Fabric", 2, "0", "", "");
    BindAlleditDropDown("DDL_Country", 1, "0", "", "");
    ///  BindAlleditDropDown("DDL_Print", 3, "0", "", "");
    //  BindAlleditDropDown("DDL_Color", 4, "0", "", "");

    BindPrint("DDL_Print", 0, 0);
    //BindColour("DDL_Color", 0, 0);

    GetPCDDays(CompCode, Style_Category, 0);
    GetMaxBuyerRate(CompCode, BuyerId);
    BindHeader();
    EnableDisable(0);
    SetBlank();
    ReadyEvent();

}

function ReadyEvent() {

    $('#txtRateConfirm_date').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtPO_Date').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $('#TxtExFactoryDate').datepicker('destroy');
    $('#TxtExFactoryDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtExCountryDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtBuyerDelDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtNDCDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    var PCDDays = $('#HPCDDays').val();

    var ExFactoryDate = $('#TxtExFactoryDate').val().replace('-', ' ').replace('-', ' ');;

    $('#TxtPCDDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    if (ExFactoryDate != "") {
        var dateNew = new Date(ExFactoryDate);
        dateNew.AddDays(PCDDays);
        dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
        $("#TxtPCDDate").val(dateNew);
    }

    BindOrderBreakupGrid();

    $("#DDL_Fabric").change(function () {
        BindAlleditDropDown("DDL_Quality", 9, "0", "", "");
    });

    //$("#TxtPrint").bind("keyup click", function (e) {
    //    BindAlleditDropDown("DDL_Print", 3, "0", $(this).val(), "");
    //    ExpandDropdown("#DDL_Print", "#TxtPrint");
    //});
    //$("#DDL_Print").change(function () {
    //    $("#TxtPrint").val($(this).find('option:selected').text());
    //});
    //$("#TxtColour").bind("keyup click", function (e) {
    //    BindAlleditDropDown("DDL_Color", 4, "0", $(this).val(), "");
    //    ExpandDropdown("#DDL_Color", "#TxtColour");
    //});
    //$("#DDL_Color").change(function () {
    //    $("#TxtColour").val($(this).find('option:selected').text());
    //});

    $("#DDLPriceType").change(function () {
        var DDLPriceType = $("#DDLPriceType").find("option:selected").val();

        if (DDLPriceType == "1")
            $("#txtRateConfirm_date").prop('disabled', false);
        else
            $("#txtRateConfirm_date").prop('disabled', true);

    })

    $("#DDL_Type").change(function () {
        if ($(this).find('option:selected').val() == 7) {
            OldSetCount = $("#TxtSetValue").val();
            $("#TxtSetValue").val(2);
            $("#TxtSetValue").show();
        }
        else {
            OldSetCount = $("#TxtSetValue").val();
            $("#HgroupNm").val($("#TxtEDPNo").val());
            $("#TxtSetValue").val(1);
            $("#TxtSetValue").hide();
        }
    });

    $('#TxtExFactoryDate').change(function () {
        var ExFactoryDate = $('#TxtExFactoryDate').val().replace('-', ' ').replace('-', ' ');

        var Check = CheckHoliday($(this).val());
        var number = Check.replace(/[^0-9]/g, '');

        if (number == 1) {
            alert('Selected date is holiday !');
            var dateNew = new Date(ExFactoryDate);
            dateNew.AddDays(1);
            dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
            $(this).val(dateNew);
        }

        var PCDDays = $('#HPCDDays').val();

        if (ExFactoryDate != "") {
            var dateNew = new Date(ExFactoryDate);
            dateNew.AddDays(PCDDays);
            dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
            $("#TxtPCDDate").val(dateNew);
        }



        var dateNewMinCountry = new Date(ExFactoryDate);

        $('#TxtPCDDate').datepicker('destroy');
        $('#TxtPCDDate').datepicker({
            dateFormat: 'dd-M-yy',
            maxDate: dateNewMinCountry
        });

        $('#TxtExCountryDate').datepicker('destroy');
        $('#TxtExCountryDate').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: dateNewMinCountry
        });

        $('#TxtBuyerDelDate').datepicker('destroy');
        $('#TxtBuyerDelDate').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: dateNewMinCountry
        });

        $('#TxtNDCDate').datepicker('destroy');
        $('#TxtNDCDate').datepicker({
            dateFormat: 'dd-M-yy',
            minDate: dateNewMinCountry
        });

        $('#txtRateConfirm_date').datepicker('destroy');
        $('#txtRateConfirm_date').datepicker({
            dateFormat: 'dd-M-yy'
        });

        var dateNew = new Date(ExFactoryDate);
        dateNew.AddDays(7);
        dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
        $("#TxtExCountryDate").val(dateNew);

        // $('#TxtBuyerDelDate').val(dateNew);
        $('#TxtNDCDate').val(dateNew);

    });

    $('#TxtExCountryDate').change(function () {

        var ExCountryDate = $('#TxtExCountryDate').val().replace('-', ' ').replace('-', ' ');

        var Check = CheckHoliday($(this).val());
        var number = Check.replace(/[^0-9]/g, '');
        if (number == 1) {
            alert('Selected date is holiday !');
            var dateNew = new Date(ExCountryDate);
            dateNew.AddDays(1);
            dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
            $(this).val(dateNew);
        }

        // $('#TxtBuyerDelDate').val(ExCountryDate);

        //var PCDDays = $('#HPCDDays').val();
        //if (ExCountryDate != "") {
        //    var dateNew = new Date(ExCountryDate);
        //    dateNew.AddDays(PCDDays);
        //    dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
        //    $("#TxtPCDDate").val(dateNew);
        //}

        //var ExCountryDate = $('#TxtExCountryDate').val().replace('-', ' ').replace('-', ' ');
        //var dateNew = new Date(ExCountryDate);
        //dateNew.AddDays(7);
        //dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);


    });

    $("#BTNPreview").click(function () {

        var KeyNo = $('#LblKey_number').text();
        window.open("../../Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + KeyNo + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
        return false;
    });

    //$("#BTNSizeBreakup").click(function () {


    //});

    $("#TxtExtra").keyup(function () {
        if (parseFloat($(this).val()) > 100) {
            alert('Extra % Can not more than 100');
            $(this).val(0);
            return
        }
    });

    $("#TxtQty").blur(function () {
        var ProdQty = $("#HProdQty").val();
        if (parseFloat($(this).val()) < parseFloat(ProdQty)) {
            alert('Qty should be greater than or equal to the :-' + ProdQty);
            $("#TxtQty").val($("#HActQuantity").val());
            return;
        }
        $("#TxtFQty").val($(this).val());
    });

    $("#BtnDelete").click(function () {
        $("#Lblmsg").text('Are you sure to Delete Record ? its can`t be undo !');

        $("#DVConfirm").dialog({
            title: "Warning !",
            width: 300,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Confirm": function () {
                    $(this).dialog("close");
                    var RowNo = $("#HSelectedRow").val();
                    DeleteSigned(RowNo);
                    SetBlank();
                    $("#HLoseFlag").val(1);
                },
                "Cancel": function () {
                    $(this).dialog("close");

                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    });

    $("#BTNAddEDp").click(function () {

        $("#HSelectedRow").val(0);
        $("#BTNUpdate").val('Add');
        $(".TbLPanel").show();
        $("#BtnDelete").hide();
        $("#BtnCopy").hide();
        $("#BtnStyleSplit").hide();

        if (CheckAdd == 0) {
            CheckAdd == 1;
            BindColour("DDL_Color", 0, 0);
        }

        SetBlank();
        // CompleteEDPNo();
        EnableDisable(0);

        $('#TxtExFactoryDate').datepicker('destroy');
        $('#TxtExFactoryDate').datepicker({
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "0");

        var TotalordQty = $("#TxtorderQty").val();
        var TotQty = CheckAvailableQty();
        var RemBal = (TotalordQty - TotQty);
        $('#TxtQty').val(RemBal);


        //var MAxEDP = GetMaxEDpFromGrid();
        //if (parseInt(MAxEDP) < 10)
        //    MAxEDP = $("#LblKey_number").text() + "-0" + MAxEDP;
        //else
        //    MAxEDP = $("#LblKey_number").text() + "-" + MAxEDP;

        //$('#HMaxEDPNo').val(MAxEDP);
        //$('#TxtEDPNo').val(MAxEDP);
        //$("#HgroupNm").val(MAxEDP);

        //GetMaxEdpNo();
    });

    $("#BTNUpdate").click(function () {
        if (validate() == false)
            return;

        var TotQty = CheckAvailableQty();
        var TotalordQty = $("#TxtorderQty").val();

        if (parseFloat(TotQty) > parseFloat(TotalordQty)) {
            alert('Qty Not Available for new EDP !');
            return false;
        }
        if ($(this).val() == 'Add') {

            GetGridData(0);
            $("#HSelectedRow").val(1);
            $("#BTNUpdate").val('Update');

        }
        else {

            var RowNo = $("#HSelectedRow").val();
            GetGridData(0);
        }
        SetBlank();
        $("#HLoseFlag").val(1);
    });

    $("#BtnCopy").click(function () {
        if (validate() == false)
            return;

        var CurrQty = $("#TxtQty").val();

        var TotQty = CheckAvailableQty();
        var TotalordQty = $("#TxtorderQty").val();
        var SetType = $("#DDL_Type").find('option:selected').text();
        //if (SetType != 'PCS')
          //  TotQty = TotQty - CurrQty;

        var BalQty = parseFloat(TotalordQty) - parseFloat(TotQty);
        if (BalQty > 0)
            $("#TxtQty").val(BalQty);
        else {
            alert('Qty Not Available for new EDP !');
            return false;
        }

        var TotQty = CheckAvailableQty();

        BalQty = parseFloat(TotalordQty) - parseFloat(TotQty);

        if (BalQty < 0) {
            alert('Qty Not Available for new EDP !');
            return false;

        }

        CompleteEDPNo();

        //if (parseFloat(TotQty) > parseFloat(TotalordQty) || BalQty <= 0) {
        //    alert('Qty Not Available for new EDP !');
        //    return false;
        //}


        GetGridData(1);
        $("#HLoseFlag").val(1);

        var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
        $('#HSelectedRow').val(idDetails.length);

    });

    $("#BtnFinalSave").click(function () {

        // SetBlank();
        var TotQty = CheckAvailableQty();
        var TotalordQty = $("#TxtorderQty").val();
        if (parseFloat(TotQty) != parseFloat(TotalordQty)) {
            alert('Total Qty(' + TotalordQty + ') Not Matched with allocated Qty(' + TotQty + ') ! Please check ');
            return false;
        }
        if (ValidateGrid() == false)
            return;


        $("#Lblmsg").text('Are you sure to save Record ? ');

        $("#DVConfirm").dialog({
            title: "Warning !",
            width: 215,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Confirm": function () {
                    $(this).dialog("close");
                    $("#BtnFinalSave").hide();
                    SaveRecord();
                    $("#HLoseFlag").val(0);
                },
                "Cancel": function () {
                    $(this).dialog("close");

                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


    });

}

function OpenSizeBreakup() {
    var page = "/ExportOrder/Entry/Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + $("#LblKey_number").text() + "&BuyerId=" + $("#HBuyerId").val() + "&StyleId=" + $("#HStyleId").val() + "&StyleType=";

    $dialog = window.parent.$('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            resizable: false,
            position: ['center', 'center'],
            height: 500,
            width: "87%",
            title: "Size Breakup",
        });

    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}

function BindOrderBreakupGrid() {
    var KeyNo = $("#HKey_Number").val();
    var StyleId = $("#HStyleId").val();

    $('#GrdMainOrderBreakup').jqGrid('GridUnload')
    $("#GrdMainOrderBreakup").jqGrid({
        url: URL + "/BindmainGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNo: KeyNo, StyleId: StyleId },// , 'Ord rate'
        colNames: ['Style', 'EdpNo', 'Group EDP', 'PO No.', 'PO Type', 'Country'
            , '<input id="CheckFabric" type="checkbox" onclick="ReplicateFabric(event,this)" /> Fabric', 'Print', 'Colour'
            , '<input id="CheckQuality" type="checkbox" onclick="ReplicateQuality(event,this)" /> Quality'
            , '<input id="CheckQuality" type="checkbox" onclick="ReplicateDesc(event,this)" /> Desc', '', 'Qty', 'TYPE'
            , '<input id="CheckExPer" type="checkbox" onclick="ReplicateExtraPer(event,this)" /> Extra<br/>%'
            , 'Shipped mode'
            , '<input id="CheckOrdRate" type="checkbox" onclick="ReplicateOrdRate(event,this)" /> Ord rate'
            , 'Ship Mode', 'Status'
            , '<input id="CheckExPer" type="checkbox" onclick="ReplicatePermises(event,this)" /> PREMISES'
            , 'Store'
            , '<input id="CheckExfactDate" type="checkbox" onclick="ReplicateOrderDate(event,this)" /> Ex-Factory Date', '', 'FIRST_QUANTITY',
            'SECOND_DELIVERY_DATE', 'PARTIAL_QTY', 'Refrence_No', 'del_term', 'previous_mode', 'PCD', 'BUYER_DELIVERY_DATE',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '<input id="CheckNDCDate" type="checkbox" onclick="ReplicateNDCDate(event,this)" />NDC Date', '','','',''
        ],
        colModel: [
            { name: 'STYLENO', index: 'SrNo', align: 'left', width: 40, hidden: true },
            { name: 'EDPNo', index: 'EDPNo', align: 'left', width: 50 },
            { name: 'Group_Num', index: 'Group_Num', align: 'left', width: 50 },
            { name: 'PONo', index: 'PONo', align: 'left', width: 50 },
            { name: 'PO_TYPE', index: 'PO_TYPE', align: 'left', width: 40 },
            { name: 'Country', index: 'Country', align: 'left', width: 40 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 80 },
            { name: 'Print', index: 'Print', align: 'left', width: 40 },
            { name: 'Color', index: 'Color', align: 'left', width: 50 },
            { name: 'Quality', index: 'Quality', align: 'left', width: 60 },
            { name: 'Desc', index: 'Desc', align: 'left', width: 40 },
            { name: 'LongDesc', index: 'LongDesc', align: 'left', width: 40, hidden: true },
            { name: 'Qty', index: 'Qty', align: 'right', width: 25 },
            { name: 'TYPE', index: 'TYPE', align: 'left', width: 25 },
            { name: 'ExtraPer', index: 'ExtraPer', align: 'right', width: 20 },
            { name: 'shipped_mode', index: 'shipped_mode', align: 'left', width: 32, hidden: true },

            { name: 'ord_rate', index: 'ord_rate', align: 'right', width: 40 },
            { name: 'FIRST_MODE', index: 'FIRST_MODE', align: 'left', width: 32 },
            { name: 'Shipp_Status', index: 'Shipp_Status', align: 'left', width: 45 },
            { name: 'PREMISES', index: 'PREMISES', align: 'left', width: 40 },

            { name: 'Store', index: 'Store', align: 'left', width: 30 },
            { name: 'FIRST_DELIVERY_DATE', index: 'FIRST_DELIVERY_DATE', align: 'left', sortable: false, width: 50 },

            { name: 'FIRST_QUANTITY', index: 'FIRST_QUANTITY', align: 'left', width: 40, hidden: true },
            { name: 'FIRST_QUANTITY', index: 'FIRST_QUANTITY', align: 'left', width: 40, hidden: true },
            { name: 'SECOND_DELIVERY_DATE', index: 'SECOND_DELIVERY_DATE', align: 'left', width: 40, hidden: true },

            { name: 'PARTIAL_QTY', index: 'PARTIAL_QTY', align: 'left', width: 40, hidden: true },
            { name: 'Refrence_No', index: 'Refrence_No', align: 'left', width: 40, hidden: true },
            { name: 'del_term', index: 'del_term', align: 'left', width: 40, hidden: true },

            { name: 'previous_mode', index: 'previous_mode', align: 'left', width: 40, hidden: true },
            { name: 'PCD', index: 'PCD', align: 'left', width: 40, hidden: true },
            { name: 'BUYER_DELIVERY_DATE', index: 'BUYER_DELIVERY_DATE', align: 'left', width: 40, hidden: true },
            { name: 'STYLE', index: 'STYLE', align: 'left', hidden: true },
            { name: 'STATUS', index: 'STATUS', align: 'left', hidden: true },
            { name: 'CountryID', index: 'CountryID', align: 'left', hidden: true },
            { name: 'FabricID', index: 'FabricID', align: 'left', hidden: true },
            { name: 'PrintID', index: 'PrintID', align: 'left', hidden: true },
            { name: 'ColorID', index: 'ColorID', align: 'left', hidden: true },
            { name: 'RowColor', index: 'RowColor', align: 'left', hidden: true },
            { name: 'QualityID', index: 'QualityID', align: 'left', hidden: true },

            { name: 'StoreID', index: 'StoreID', align: 'left', hidden: true },

            { name: 'Approx', index: 'Approx', align: 'left', hidden: true },
            //{ name: 'PO_TYPE', index: 'PO_TYPE', align: 'left', hidden: true },
            { name: 'PO_Date', index: 'PO_Date', align: 'left', hidden: true },
            { name: 'TotalGrop_nm', index: 'TotalGrop_nm', align: 'left', hidden: true },
            { name: 'ProdQty', index: 'ProdQty', align: 'left', hidden: true },
            { name: 'RCcount', index: 'RCcount', align: 'left', hidden: true },
            { name: 'RFcount', index: 'RFcount', align: 'left', hidden: true },
            { name: 'ShipQty', index: 'ShipQty', align: 'left', hidden: true },
            { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', hidden: true },
            { name: 'RFcount_Colour', index: 'RFcount_Colour', align: 'left', hidden: true },
            { name: 'RFcount_Print', index: 'RFcount_Print', align: 'left', hidden: true },
            { name: 'RAcount_Colour', index: 'RAcount_Colour', align: 'left', hidden: true },
            { name: 'BreakUp', index: 'BreakUp', align: 'left', hidden: true },
            { name: 'E_No', index: 'E_No', align: 'left', hidden: true },
            { name: 'RateConfirm_date', index: 'RateConfirm_date', align: 'left', hidden: true },
            { name: 'NDCDate', index: 'NDCDate', align: 'left', sortable: false, width: 60 },
            { name: 'BOBreakLink', index: 'BOBreakLink', align: 'left', width: 30, formatter: BOBreakLink },
            { name: 'StyleActSegments', index: 'StyleActSegments', align: 'left', hidden: true },
            { name: 'PackingType', index: 'PackingType', align: 'left', hidden: true },
            { name: 'FIRSTMODEPAYMENT', index: 'FIRSTMODEPAYMENT', align: 'left', hidden: true },
        ],

        height: 200,
        width: 1050,
        rowNum: 1000,

        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: true },
        sortcolumn: 'EDPNo',
        sortdirection: 'asc',
        loadComplete: function () {
            var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();

            for (var i = 0; i < idDetails.length; i++) {
                var Reccount = i + 1;
                var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', Reccount, 'RowColor');
                if (RowColor == 2 || RowColor == 3)
                    $('#GrdMainOrderBreakup').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');

                //var CheckGroupNum = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[i], 'Group_Num');

                //for (var k = 0; k < idDetails.length; k++) {
                //    var Group_Num = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[k], 'Group_Num');
                //    if (CheckGroupNum == Group_Num) {
                //        $('#GrdMainOrderBreakup').find('#' + idDetails[k]).css('color', myColors[i]);
                //    }
                //}

            }

            //  $("#GrdMainOrderBreakup").jqGrid('setGridParam', { page: 1 }).trigger("reloadGrid");
            // $("#GrdMainOrderBreakup").jqxGrid('sortby', 'EDPNo', 'asc');
        },
        //onSelectRow ondblClickRow
        onSelectRow: function (ids) {
            RowClick(ids);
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
    });


}

function BOBreakLink(cellvalue, options, rowObject) {
    if ($("#HBoBreakup").val() == "1" && rowObject.BreakUp == "1")
        return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="OpenBreakPopup(\'' + rowObject.EDPNo + '\')">Break</a> ';
    else
        return '';
}

function OpenBreakPopup(EDPNo) {

    var page = "/ExportOrder/Entry/Order_Breakup/BoBreakup.aspx?KeyNo=" + $("#HKey_Number").val() + "&Edp_Number=" + EDPNo;

    window.open(page, '_blank', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');

    //$dialog = $('<div></div>')
    //        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
    //        .dialog({
    //            autoOpen: false,
    //            modal: false,
    //            resizable: true,
    //            position: ['center', 'center'],
    //            height: 550,
    //            width: "100%",
    //            title: "Bo Breakup",
    //            of: window,
    //            collision: "none"
    //            , create: function (event, ui) {
    //                $(event.target).parent().css('position', 'fixed');
    //            }
    //        });
    //$dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function BindAlleditDropDown(Ctrl, BindType, Selval, SearchText, FabricId) {
    var KeyNo = $("#HKey_Number").val();
    if (FabricId == "")
        FabricId = $("#DDL_Fabric").find('option:selected').val();

    if (typeof (FabricId) === "undefined") {
        FabricId = 0;
    }

    $('#' + Ctrl).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCommonDropDown",
            contentType: "application/json; charset=utf-8",
            data: { KeyNo: JSON.stringify(KeyNo), BindType: JSON.stringify(BindType), Fabric: JSON.stringify(FabricId), SearchText: JSON.stringify(SearchText) },
            dataType: "json",
            async: true,
            success: function (response) {
                var Count = 1;

                if (SearchText == "")
                    $('#' + Ctrl).append($("<option></option>").attr("value", '0').text('-Select-'));

                $.each(response.d, function () {
                    if (Selval == this.DataId)
                        $('#' + Ctrl).append($("<option selected='true'></option>").attr("value", this.DataId).text(this.DataValue));
                    else
                        $('#' + Ctrl).append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function EnableDisable(i) {
    //  $("#TxtEDPNo").prop('disabled', false);
    if (i == 0) {
        $("#TxtPO_No").prop('disabled', false);
        $("#DDLPOType").prop('disabled', false);
        $("#TxtPO_Date").prop('disabled', false);
        $("#DDL_Country").prop('disabled', false);
        $("#DDL_Fabric").prop('disabled', false);
        //  $("#DDL_Print").prop('disabled', false);
        // $("#DDL_Color").prop('disabled', false);
        $("#DDL_Print").jqxComboBox({ disabled: false });
        $("#DDL_Color").jqxComboBox({ disabled: false });

        //  $("#TxtColour").prop('disabled', false);
        $("#DDL_Quality").prop('disabled', false);
        $("#DDL_Desc").prop('disabled', false);
        $("#TxtExFactoryDate").prop('disabled', false);
        $("#TxtExCountryDate").prop('disabled', false);
        $("#TxtNDCDate").prop('disabled', false);
        $("#TxtBuyerDelDate").prop('disabled', false);
        // $("#TxtPCDDate").prop('disabled', false);
        if ($("#HEditPCD").val() == "1")
            $("#TxtPCDDate").prop('disabled', false);
        $("#TxtQty").prop('disabled', false);
        $("#TxtSetValue").prop('disabled', false);
        $("#TxtExtra").prop('disabled', false);
        $("#DDL_Type").prop('disabled', false);
        $("#DDLPriceType").prop('disabled', false);
        $("#TxtOrderPrice").prop('disabled', false);
        $("#txtRateConfirm_date").prop('disabled', false);
        $("#DDL_FirstMode").prop('disabled', false);
        $("#DDL_FirstModePayment").prop('disabled', false);
        //  $("#TxtFQty").prop('disabled', false);
        $("#DDL_Premises").prop('disabled', false);
        $("#DDL_ShippedMode").prop('disabled', false);
        $("#DDL_Status").prop('disabled', false);
        $("#DDL_PMode").prop('disabled', false);
        $("#DDL_DelTerms").prop('disabled', false);
        $("#DDL_Store").prop('disabled', false);
        $("#TxtPrint").prop('disabled', false);
        $("#LongDDL_Desc").prop('disabled', false);
        $("#ddlPackingType").prop('disabled', false);
    }
    else {
        $("#TxtPO_No").prop('disabled', true);
        $("#DDLPOType").prop('disabled', true);
        $("#TxtPO_Date").prop('disabled', true);
        $("#DDL_Country").prop('disabled', true);
        $("#DDL_Fabric").prop('disabled', true);
        // $("#DDL_Print").prop('disabled', true);
        //   $("#DDL_Color").prop('disabled', true);
        $("#DDL_Print").jqxComboBox({ disabled: true });
        $("#DDL_Color").jqxComboBox({ disabled: true });
        $("#TxtColour").prop('disabled', true);
        $("#TxtPrint").prop('disabled', true);
        $("#DDL_Quality").prop('disabled', true);
        $("#DDL_Desc").prop('disabled', true);
        $("#TxtExFactoryDate").prop('disabled', true);
        $("#TxtExCountryDate").prop('disabled', true);
        $("#TxtNDCDate").prop('disabled', true);
        // $("#TxtBuyerDelDate").prop('disabled', true);
        // $("#TxtPCDDate").prop('disabled', true);
        $("#TxtQty").prop('disabled', true);
        $("#TxtSetValue").prop('disabled', true);
        $("#TxtExtra").prop('disabled', true);
        $("#DDL_Type").prop('disabled', true);
        $("#DDLPriceType").prop('disabled', true);
        $("#TxtOrderPrice").prop('disabled', true);
        $("#txtRateConfirm_date").prop('disabled', true);
        $("#DDL_FirstMode").prop('disabled', true);
        $("#DDL_FirstModePayment").prop('disabled', true);
        //  $("#TxtFQty").prop('disabled', true);
        $("#DDL_Premises").prop('disabled', true);
        $("#DDL_ShippedMode").prop('disabled', true);
        $("#DDL_Status").prop('disabled', true);
        $("#DDL_PMode").prop('disabled', true);
        $("#DDL_DelTerms").prop('disabled', true);
        $("#DDL_Store").prop('disabled', true);

        $("#LongDDL_Desc").prop('disabled', true);
        $("#ddlPackingType").prop('disabled', true);
    }
}
$(document).click(function (e) {
    $("#Clone1").remove();
});

function ExpandDropdown(DDlCtrl, TxtCtrl) {
    setTimeout(function () {
        $("#Clone1").remove();

        var $target = $(DDlCtrl);// $("#DDLParty");
        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });
        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        $clone.val($target.val()).css({
            overflow: "auto",
            position: 'absolute',
            'z-index': 9999,
            left: $target.offset().left,
            top: $target.offset().top + $target.outerHeight(),
            width: $target.outerWidth() + 50,
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            return false;

        }).on('click blur', function () {
            $(this).remove();
        }).on('click keypress', function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            $(this).remove();
            return false;
        });
        $('body').append($clone);

        $(TxtCtrl).keypress(function (e) {
            if (e.which == 0) {
                $clone.focus();
            }
        });

        $clone.keypress(function (e) {
            if (e.which == 8) {
                $(TxtCtrl).focus();
            }
        });


    }, 100);

}

function RowClick(RowNo) {

    $("#BTNUpdate").val('Update');

    $("#BtnDelete").show();

    var EDPNo = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'EDPNo');

    if ($("#LblKey_number").text() + "-01" == EDPNo)
        $("#BtnDelete").hide();

    $("#BtnCopy").show();
    $(".TbLPanel").show();
    $("#HSelectedRow").val(RowNo);
    $("#BtnStyleSplit").show();

    EnableDisable(0);

    var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Shipp_Status');
    var STATUS = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'STATUS');
    var ShippedStatus = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'ShippedStatus');
    //setTimeout(function () {

    if (Shipp_Status.toString().trim() == "Projected") {
        $("#DDL_Status").append('<option value="Projected">Projected</option>')
    }

    if ($('#DDL_Status option:contains("Shipped")').length != 0) {
        $("#DDL_Status option[value='Shipped']").remove();
    }

    if ($('#DDL_Status option:contains("Hold")').length != 0) {
        $("#DDL_Status option[value='Hold']").remove();
    }

    if (CancelStyle == 0) {
        $("#DDL_Status option[value='Cancelled']").remove();
    }
    else {
        if ($('#DDL_Status option:contains("Cancelled")').length == 0) {
            $("#DDL_Status").append('<option value="Cancelled" >Cancelled</option>')
        }
    }

    var holdEnable = $("#HholdEnable").val();

    if (STATUS.toString().trim() == "Hold" || holdEnable == 1) {
        $("#DDL_Status").append('<option value="Hold" >Hold</option>')
    }

    if (Shipp_Status.toString().trim() == "Shipped") {
        $("#DDL_Status").append('<option value="Shipped">Shipped</option>')
    }

    if (Shipp_Status.toString().trim() == "Cancelled") {
        $("#DDL_Status").append('<option value="Cancelled">Cancelled</option>')
    }


    $("#DDL_Status option").filter(function () {
        return this.value.toString().trim() == Shipp_Status.toString().trim();
    }).attr('selected', true);

    if (STATUS.toString().trim() == "Hold") {
        $("#DDL_Status").attr("disabled", "disabled");
    }
    else {
        $("#DDL_Status").removeAttr("disabled");
    }
    // $("#DDL_Status").removeAttr("disabled");
    //$("#DDL_Status").attr("title", OStatus);

    if ((Shipp_Status.toString().trim() == "Cancelled" && ShippedStatus == "1") || Shipp_Status.toString().trim() == "Projected" || Shipp_Status.toString().trim() == "Shipped"
        || Shipp_Status.toString().trim() == "Short Shipped") {

        $("#DDL_Status").attr('disabled', true);
        $("#BtnDelete").hide();
        EnableDisable(1);

        if (Shipp_Status.toString().trim() == "Projected") {
            $("#TxtExFactoryDate").attr('disabled', false);
            $("#TxtQty").attr('disabled', false);
            $("#DDL_DelTerms").attr('disabled', false);
        }

    }

    // }, 500);

    var CurrGroupNm = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Group_Num');
    // $("#TxtGrpNo").val(CurrGroupNm);

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    var CountGropno = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RowColor');
        var RowWiseGroupNm = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Group_Num');
        if (RowColor != 2 && RowWiseGroupNm == CurrGroupNm) {
            CountGropno += 1;
        }
    }

    //var TotalGrop_nm = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'TotalGrop_nm');
    $("#TxtSetValue").val(CountGropno);
    $("#HActSetVal").val(CountGropno);

    var ProdQty = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'ProdQty');
    var RCcount = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'RCcount');
    var RFcount = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'RFcount');
    var ShipQty = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'ShipQty');

    var RFcount_Colour = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'RFcount_Colour');
    var RFcount_Print = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'RFcount_Print');

    var RAcount_Colour = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'RAcount_Colour');
    $("#HProdQty").val(ProdQty);

    $("#HRCcount").val(RCcount);
    $("#HRFcount").val(RFcount);
    $("#HShipQty").val(ShipQty);

    if (RFcount_Colour > 0 || RAcount_Colour > 0) {
        $("#DDL_Color").jqxComboBox({ disabled: true });
    }

    if (RFcount_Print > 0) {
        $("#DDL_Print").jqxComboBox({ disabled: true });
    }

    if (ProdQty > 0 || RCcount > 0 || RFcount > 0) {
        //$("#DDL_Status option[value='Cancelled']").remove();
        $("#BtnDelete").hide();
    }
    else if ($('#DDL_Status option:contains("Cancelled")').length == 0) {
        $("#DDL_Status").append($("<option></option>").attr("value", "Cancelled").text("Cancelled"));
    }




    var CompCode = $("#HCompcode").val();
    var Style_Category = $("#HStyle_Category").val();

    GetPCDDays(CompCode, Style_Category, $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Qty'), function () { });

    GetMinEXFactDate(EDPNo);

    $("#TxtEDPNo").val(EDPNo);
    var Group_Num = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Group_Num');
    $("#HgroupNm").val(Group_Num);
    var PONo = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PONo');
    $("#TxtPO_No").val(PONo);
    var PO_TYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PO_TYPE');

    $("#DDLPOType  option").filter(function () {
        return this.text == PO_TYPE;
    }).attr('selected', true);

    var PO_Date = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PO_Date').replace(' ', '-').replace(' ', '-');
    $("#TxtPO_Date").val(PO_Date);

    var FabricId = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'FabricID');
    $("#DDL_Fabric option").filter(function () {
        return this.value == FabricId;
    }).attr('selected', true);

 
    var CountryID = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'CountryID');
    //setTimeout(function () {

    $("#DDL_Country").val(CountryID).find('option:selected');



    var StyleActSegments = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'StyleActSegments');
    //setTimeout(function () {

    $("#ddlActSegments").val(StyleActSegments).find('option:selected');


    var PackingType = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PackingType');
  
    $("#ddlPackingType").val(PackingType).find('option:selected');

    //$("#DDL_Country option").filter(function () {
    //    return this.value == CountryID;
    //}).attr('selected', true);

    //}, 500);


    var PrintID = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PrintID');
    var Print = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Print');
    // BindAlleditDropDown("DDL_Print", 3, PrintID, Print, "");
    //if (Print == '')
    //    $("#TxtPrint").val('-Select-');
    //else
    //    $("#TxtPrint").val(Print);

    BindPrint("DDL_Print", 0, PrintID);



    var ColorID = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'ColorID');
    var Color = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Color');

    // $("#DDL_Color").jqxComboBox('selectItem', ColorID);
    // $("#DDL_Print").jqxComboBox('selectItem', PrintID);

    //   BindAlleditDropDown("DDL_Color", 4, ColorID, Color, "");
    BindColour("DDL_Color", 0, ColorID);

    //if (Color == '')
    //    $("#TxtColour").val('-Select-');
    //else
    //    $("#TxtColour").val(Color);

    var QualityID = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'QualityID');
    BindAlleditDropDown("DDL_Quality", 9, QualityID, "", FabricId);

    var Desc = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Desc');
    var LongDesc = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'LongDesc');
    //setTimeout(function () {

    //  $("#DDL_Desc option:contains('" + Desc + "')").attr('selected', true);

    //$("#DDL_Desc option").filter(function () {
    //    return this.text == Desc;
    //}).prop("selected", true);

    $("#DDL_Desc").val(Desc).find('option:selected');
    $("#LongDDL_Desc").val(LongDesc).find('option:selected');

    //$("#LongDDL_Desc option").filter(function () {
    //    return this.text == LongDesc;
    //}).prop("selected", true);

    //}, 500);


    var FIRST_DELIVERY_DATE = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'FIRST_DELIVERY_DATE').replace(' ', '-').replace(' ', '-');
    $("#TxtExFactoryDate").val(FIRST_DELIVERY_DATE);


    var SECOND_DELIVERY_DATE = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'SECOND_DELIVERY_DATE').replace(' ', '-').replace(' ', '-');
    $("#TxtExCountryDate").val(SECOND_DELIVERY_DATE);

    var NDCDate = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'NDCDate').replace(' ', '-').replace(' ', '-');
    $("#TxtNDCDate").val(NDCDate);

    var BUYER_DELIVERY_DATE = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'BUYER_DELIVERY_DATE').replace(' ', '-').replace(' ', '-');
    $("#TxtBuyerDelDate").val(BUYER_DELIVERY_DATE);
    var pcd = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PCD').replace(' ', '-').replace(' ', '-');
    $("#TxtPCDDate").val(pcd);

    var dateNewMinCountry = new Date(FIRST_DELIVERY_DATE.replace('-', ' ').replace('-', ' '));

    $('#TxtPCDDate').datepicker('destroy');
    $('#TxtPCDDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: dateNewMinCountry
    });

    var QUANTITY = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Qty');
    $("#TxtQty").val(QUANTITY);
    $("#HActQuantity").val(QUANTITY);

    var TYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'TYPE');

    $("#DDL_Type option").filter(function () {
        return this.text == TYPE;
    }).attr('selected', true);


    if (TYPE == "SET") {
        $("#TxtSetValue").show();
    }
    else {
        $("#TxtSetValue").hide();
    }

    // $("#DDL_Type").prop('disabled', true);

    var ExtraPer = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'ExtraPer');
    $("#TxtExtra").val(ExtraPer);

    var PARTIAL_QTY = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PARTIAL_QTY');
    $("#TxtPShippedQty").val(PARTIAL_QTY);
    var Refrence_No = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Refrence_No');
    $("#TxtCostRef").val(Refrence_No);

    var StoreID = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'StoreID');
    $("#DDL_Store option").filter(function () {
        return this.value == StoreID;
    }).attr('selected', true);

    var Approx = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Approx');
    $("#DDLPriceType option").filter(function () {
        return this.value == Approx;
    }).attr('selected', true);

    var ord_rate = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'ord_rate');
    $("#TxtOrderPrice").val(ord_rate);

    if (Approx == 1)
        $("#txtRateConfirm_date").prop('disabled', false);
    else
        $("#txtRateConfirm_date").prop('disabled', true);

    var RateConfirm_date = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'RateConfirm_date');
    $("#txtRateConfirm_date").val(RateConfirm_date);

    var del_term = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'del_term');

    if (del_term == '' || del_term == 0) {
        $("#DDL_DelTerms option").filter(function () {
            return this.value == 0;
        }).attr('selected', true);

    }
    else {
        $("#DDL_DelTerms option").filter(function () {
            return this.text == del_term;
        }).attr('selected', true);
    }
    var shipped_mode = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'shipped_mode');
    $("#DDL_ShippedMode option").filter(function () {
        return this.text == shipped_mode;
    }).attr('selected', true);


    //if (ShipQty != "0") {
    $("#DDL_ShippedMode").attr('disabled', true);
    //}
    //else
    //    $("#DDL_ShippedMode").attr('disabled', false);

    var PREMISES = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PREMISES');
    $("#DDL_Premises").val(PREMISES).find('option:selected');

    //$("#DDL_Premises option").filter(function () {
    //    return this.text.toString().toUpperCase().trim() == PREMISES.toUpperCase().trim();
    //}).attr('selected', true);


    var previous_mode = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'previous_mode');
    $("#DDL_PMode option").filter(function () {
        return this.text.toString().toUpperCase().trim() == previous_mode.toUpperCase().trim();
    }).attr('selected', true);


    var FIRST_MODE = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'FIRST_MODE');
    $("#DDL_FirstMode option").filter(function () {
        return this.text.toString().toUpperCase().trim() == FIRST_MODE.toUpperCase().trim();
    }).attr('selected', true);

    var FIRSTMODEPAYMENT = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'FIRSTMODEPAYMENT');
    $("#DDL_FirstModePayment option").filter(function () {
        return this.text.toString().toUpperCase().trim() == FIRSTMODEPAYMENT.toUpperCase().trim();
    }).attr('selected', true);

    var FIRST_QUANTITY = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'FIRST_QUANTITY');
    $("#TxtFQty").val(FIRST_QUANTITY);

    GetEdpSize(EDPNo);
}

function BindColour(ObjectName, ids, IDVal) {
    BindColourApi(ObjectName, { dropDownWidth: 250, SelectedValue: IDVal, dropDownHeight: 200, width: 195, height: 25, placeHolder: 'Colour ...', searchMode: 'startswithignorecase', autoComplete: true });

}

function BindPrint(ObjectName, ids, IDVal) {
    BindPrintApi(ObjectName, { dropDownWidth: 250, SelectedValue: IDVal, dropDownHeight: 200, width: 195, height: 25, placeHolder: 'Print ...', searchMode: 'startswithignorecase', autoComplete: true });
}

function GetEdpSize(EDPNo) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetSizeDetail",
            contentType: "application/json; charset=utf-8",
            data: { EDPNo: JSON.stringify(EDPNo) },
            dataType: "json",
            async: true,
            success: function (response) {
                $('#Dv_EdpSize').html('');
                $('#Dv_EdpSize').append(response.d);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function GetMinEXFactDate(EDPNo) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetMinEXFactDate",
            contentType: "application/json; charset=utf-8",
            data: { EDPNo: JSON.stringify(EDPNo) },
            dataType: "json",
            async: true,
            success: function (response) {
                $('#HMinExfactdate').val(response.d);

                var CurrentDate = $("#HMinExfactdate").val();
                var SplitCurr = CurrentDate.split('-');
                var Year = SplitCurr[2];
                var Month = SplitCurr[1];
                var Days = SplitCurr[0];
                $('#TxtExFactoryDate').datepicker('destroy');
                $('#TxtExFactoryDate').datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: new Date(Year, Month, Days),
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function GetPCDDays(Compcode, PCDType, OrderQty, callback) {

    var KeyNo = $("#HKey_Number").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetPCDDays",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode), PCDType: JSON.stringify(PCDType), OrderQty: JSON.stringify(OrderQty), KeyNo: JSON.stringify(KeyNo) },
            dataType: "json",
            async: true,
            success: function (response) {
                $('#HPCDDays').val(response.d);
                callback();
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function CheckHoliday(CheckDate) {

    return $.ajax(
        {
            type: "GET",
            url: URL + "/CheckHoliday",
            contentType: "application/json; charset=utf-8",
            data: { CheckDate: JSON.stringify(CheckDate) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#HCheckHoliday').val(response.d);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;

}
Date.prototype.AddDays = function (noOfDays) {
    this.setTime(this.getTime() + (noOfDays * (1000 * 60 * 60 * 24)));
    return this;
}
function GetMaxBuyerRate(Compcode, BuyerId) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetMaxBuyerRate",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode), BuyerId: JSON.stringify(BuyerId) },
            dataType: "json",
            async: true,
            success: function (response) {
                $('#HBuyerMaxRate').val(response.d);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindHeader() {
    var Key_Number = $("#HKey_Number").val();
    var Style = $("#HStyleId").val();
    var StyleType = $("#HStyleType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetHeaderDetail",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(Key_Number), Style: JSON.stringify(Style), StyleType: JSON.stringify(StyleType) },
            dataType: "json",
            async: true,
            success: function (response) {
                $.each(response.d, function () {
                    $("#LblKey_number").text(Key_Number);
                    $("#LblBuyerName").text(this.Buyer);
                    $("#LblStyle").text(this.Style);
                    $("#LblCurrencyType").text(this.CurrencyType);
                    $("#TxtPRICE").val(this.Avg_Rate);
                    $("#LblCurrency").text(this.CurrencyType);
                    $("#TxtorderQty").val(this.OrderQty);
                    $("#LblOrderType").text(this.TypeName);
                    $('#DDLRateType').val(this.ApproxRate).find('option:selected');


                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function DeleteSigned(Rowno) {

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    var EDpNo = $("#TxtEDPNo").val();
    var Type = $("#DDL_Type").find('option:selected').text();

    var ProdQty = $('#GrdMainOrderBreakup').jqGrid('getCell', Rowno, 'ProdQty');
    var RCcount = $('#GrdMainOrderBreakup').jqGrid('getCell', Rowno, 'RCcount');
    var RFcount = $('#GrdMainOrderBreakup').jqGrid('getCell', Rowno, 'RFcount');
    if (ProdQty == 0 && RCcount == 0 && RFcount == 0) {
        $('#GrdMainOrderBreakup').find('#' + Rowno).css('text-decoration', 'line-through').css('color', 'red');
        $('#GrdMainOrderBreakup').jqGrid('setCell', Rowno, 'RowColor', 2);
    }
    else {
        if (ProdQty != 0) {
            alert('Sorry can`t be delete Production already made !');
            return;
        }
        if (RCcount != 0) {
            alert('Sorry can`t be delete Accessory Requisition already made !');
            return;
        }
        if (RFcount != 0) {
            alert('Sorry can`t be delete Fabric Requisition already made !');
            return;
        }
    }

    var CheckEdPNO = $('#GrdMainOrderBreakup').jqGrid('getCell', Rowno, 'Group_Num');

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];
        var Group_Num = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRow, 'Group_Num');


        if (Group_Num.toUpperCase().trim() == CheckEdPNO.toUpperCase().trim() && Type.toUpperCase().trim() == "SET") {
            var currEdp = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRow, 'EDPNo');
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRow, 'Group_Num', currEdp);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRow, 'TYPE', "PCS");
        }
    }
}
function GetGridData(CopyFlag) {
    var GridJdata = new Array();
    var LastIndex = 0;
    var ExistedGrpNo = "";
    var ConverGropNo = "";
    var NewQty = 0;

    var RowNo = $("#HSelectedRow").val();
    var OldTYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'TYPE');
    var NewTYPE = $('#DDL_Type').find('option:selected').text();

    var ActSet = $("#HActSetVal").val();
    var CurrSet = $("#TxtSetValue").val();

    if ($('#BTNUpdate').val() != 'Add' && CopyFlag != 1) {
        if ((OldTYPE != NewTYPE) || ActSet != CurrSet) {
            if ((OldTYPE == 'SET' && NewTYPE == 'PCS') || ActSet != CurrSet) {
                ExistedGrpNo = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Group_Num');
            }
        }
    }

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();

    var ArrEDp = $("#TxtEDPNo").val() + ",";

    var ArrCount = 0;
    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {
            var EDPNo = $("#TxtEDPNo").val();

            if (ArrEDp.indexOf($('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDPNo') + ',') == -1 || ExistedGrpNo != '') {

                if ($('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Group_Num') == ExistedGrpNo && CopyFlag != 1  ) {//&& ActSet == CurrSet
                    ConverGropNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDPNo');
                    NewTYPE = $('#DDL_Type').find('option:selected').text();

                    // if (NewTYPE == 'SET') {
                    NewQty = $("#TxtQty").val();
                    //}
                    //else {
                    //    NewQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
                    //}
                }
                else {
                    var CurrGroupNo = $("#HgroupNm").val();

                    ConverGropNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Group_Num');
                    NewTYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TYPE');

                    if (NewTYPE == 'SET' && CopyFlag != 1 && ConverGropNo == CurrGroupNo) {//&& RowNo == idDetails[j]
                        NewQty = $("#TxtQty").val();
                    }
                    else {
                        NewQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
                    }
                }

                GridJdata[ArrCount] = {

                    "STYLENO": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'STYLENO')
                    , "EDPNo": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDPNo')
                    , "PONo": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PONo')
                    , "Country": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Country')
                    , "Fabric": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Fabric')
                    , "Print": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Print')
                    , "Color": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Color')
                    , "Quality": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Quality')
                    , "Desc": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Desc')
                    , "LongDesc": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'LongDesc')
                    , "Qty": NewQty//$('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty')
                    , "TYPE": NewTYPE
                    , "ExtraPer": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ExtraPer')
                    , "shipped_mode": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'shipped_mode')
                    , "Store": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Store')
                    , "FIRST_DELIVERY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FIRST_DELIVERY_DATE')
                    , "FIRST_MODE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FIRST_MODE')
                    , "FIRSTMODEPAYMENT": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FIRSTMODEPAYMENT')
                    , "FIRST_QUANTITY": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FIRST_QUANTITY')
                    , "SECOND_DELIVERY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'SECOND_DELIVERY_DATE')
                    , "PREMISES": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PREMISES')
                    , "PARTIAL_QTY": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PARTIAL_QTY')
                    , "Refrence_No": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Refrence_No')
                    , "del_term": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'del_term')
                    , "ord_rate": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ord_rate')
                    , "previous_mode": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'previous_mode')
                    , "PCD": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PCD')
                    , "BUYER_DELIVERY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'BUYER_DELIVERY_DATE')
                    , "STYLE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'STYLE')
                    , "STATUS": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'STATUS')
                    , "CountryID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'CountryID')
                    , "StyleActSegments": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'StyleActSegments')
                    , "PackingType": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PackingType')
                    , "FabricID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FabricID')
                    , "PrintID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PrintID')
                    , "ColorID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ColorID')
                    , "RowColor": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RowColor')
                    , "QualityID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'QualityID')
                    , "Shipp_Status": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Shipp_Status')
                    , "StoreID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'StoreID')
                    , "Group_Num": ConverGropNo
                    , "Approx": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Approx')
                    , "PO_TYPE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PO_TYPE')
                    , "PO_Date": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PO_Date')
                    , "TotalGrop_nm": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TotalGrop_nm')
                    , "ProdQty": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ProdQty')
                    , "RCcount": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RCcount')
                    , "RFcount": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RFcount')
                    , "ShipQty": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ShipQty')
                    , "RFcount_Colour": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RFcount_Colour')
                    , "RFcount_Print": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RFcount_Print')
                    , "RAcount_Colour": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RAcount_Colour')
                    , "RateConfirm_date": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RateConfirm_date')
                    , "NDCDate": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'NDCDate')
                }
                ArrCount += 1;
            }
        }

    }


    var Reccount = 0;
    if ($('#BTNUpdate').val() != 'Add' && CopyFlag != 1 && ExistedGrpNo != '' && ActSet == CurrSet) {
        var mydata = GridJdata;
    }
    if ((OldTYPE == 'SET' && $('#DDL_Type').find('option:selected').text() == 'PCS')) {
        var mydata = GridJdata;
    }
    else {
        var mydata = AddNewData(j, GridJdata, CopyFlag);
    }

    mydata = sortResults(mydata, 'EDPNo', true);

    jQuery("#GrdMainOrderBreakup").jqGrid("clearGridData");

    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdMainOrderBreakup").jqGrid('addRowData', Reccount, mydata[i]);

        var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', Reccount, 'RowColor');
        if (RowColor == 2 || RowColor == 3)
            $('#GrdMainOrderBreakup').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
    }

    //var Griddata = jQuery("#GrdMainOrderBreakup").jqGrid('getGridParam', 'data');
    //var g = $("#GrdMainOrderBreakup");
    //g.setGridParam({ data: mydata });
    //g[0].refreshIndex();
    //g.trigger("reloadGrid");

    //  $("#GrdMainOrderBreakup").trigger("reloadGrid");
    //$("#GrdMainOrderBreakup").jqGrid('sortby', 'EDPNo', 'asc');
    //$("#GrdMainOrderBreakup")[0].refreshIndex();
    // $('#GrdMainOrderBreakup').jqGrid().sortGrid('EDPNo', true);
}

function sortResults(JsonStr, prop, asc) {
    JsonStr = JsonStr.sort(function (a, b) {
        if (asc) {
            return (a[prop] > b[prop]) ? 1 : ((a[prop] < b[prop]) ? -1 : 0);
        } else {
            return (b[prop] > a[prop]) ? 1 : ((b[prop] < a[prop]) ? -1 : 0);
        }
    });
    return JsonStr;
}

function AddNewData(MaxRow, GridJdata, CopyFlag) {
    var LastIndex = 0;
    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    var SetPC = $('#DDL_Type').find('option:selected').val();

    var Count = parseInt($("#TxtSetValue").val());

    var GroupNum = "";
    var EdpNO = $("#TxtEDPNo").val();

    //if ($('#BTNUpdate').val() != 'Add' && CopyFlag != 1) {
    //    Count = 1;
    //}
    var RowNo = $("#HSelectedRow").val();
    var OldTYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'TYPE');
    var NewTYPE = $('#DDL_Type').find('option:selected').text();
    var ActSet = $("#HActSetVal").val();
    var SetValue = $("#TxtSetValue").val();

    if ($('#BTNUpdate').val() != 'Add' && CopyFlag != 0 || OldTYPE == NewTYPE) {//&& ( && NewTYPE == 'SET')
        Count = Count - ActSet;

        if (Count == 0)
            Count = 1;
    }

    if (CopyFlag == 1) {
        Count = parseInt(SetValue);
    }

    if ($('#BTNUpdate').val() == 'Add' || CopyFlag == 1 || SetValue != ActSet) {
        EdpNO = GetMaxEDpFromGrid();
    }

    if (OldTYPE != NewTYPE && NewTYPE == 'SET') {
        if ($('#BTNUpdate').val() != 'Add'){
            Count = Count - ActSet;
            if (Count == 0)
                Count = 1;
        }

        EdpNO = parseInt(EdpNO.replace(($("#LblKey_number").text() + "-"), "0"));
    }

    var MAxEDP = "";
    for (var k = 0; k < Count; k++) {
        MAxEDP = EdpNO;

        if ($('#BTNUpdate').val() == 'Add' || CopyFlag == 1 || OldTYPE != NewTYPE || SetValue != ActSet) {
            EdpNO = parseInt(EdpNO) + 1;

            if (k > 0 && CopyFlag != 0) {
                MAxEDP = parseInt(MAxEDP);//+ 1;
            }

            if (parseInt(MAxEDP) < 10)
                MAxEDP = $("#LblKey_number").text() + "-0" + MAxEDP;
            else
                MAxEDP = $("#LblKey_number").text() + "-" + MAxEDP;
        }

        if (k == 0) {
            //ChkEDPNO(EdpNO);
            //var MEDp = GetMaxEDpFromGrid() ;
            //if (EdpNO != MEDp) {
            //    EdpNO = MEDp;
            //    //  EdpNO = parseInt(EdpNO) + 1;
            //}
            GroupNum = MAxEDP;


            if ($('#BTNUpdate').val() != 'Add' && CopyFlag == 0) {
                var GroupNum = $("#HgroupNm").val();
                //var RowNo = $("#HSelectedRow").val();
                //GroupNum = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Group_Num');
            }
        }

        var RowColor = ($('#DDL_Status').find('option:selected').text() == 'Cancelled' ? '3' : 1);

        var Print = "", PrintId = 0;
        if ($("#DDL_Print").jqxComboBox('getSelectedItem') != null) {
            Print = $("#DDL_Print").jqxComboBox('getSelectedItem').label;
            PrintId = $("#DDL_Print").jqxComboBox('val');
        }

        var Colour = "", ColourId = 0;
        if ($("#DDL_Color").jqxComboBox('getSelectedItem') != null) {
            Colour = $("#DDL_Color").jqxComboBox('getSelectedItem').label;
            ColourId = $("#DDL_Color").jqxComboBox('val');
        }

        //if (MAxEDP.length == 10) {
        // alert(substring(MAxEDP))
        //}

        GridJdata[MaxRow] = {

            "STYLENO": $('#LblStyle').text()
            , "EDPNo": MAxEDP
            , "PONo": $('#TxtPO_No').val()
            , "Country": ($('#DDL_Country').find('option:selected').text() == '-Select-' ? '' : $('#DDL_Country').find('option:selected').text())
            , "Fabric": ($('#DDL_Fabric').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_Fabric').find('option:selected').text())
            , "Print": Print
            , "Color": Colour
            , "Quality": ($('#DDL_Quality').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_Quality').find('option:selected').text())
            , "Desc": ($('#DDL_Desc').find('option:selected').text() == '-Select-' ? '' : $('#DDL_Desc').find('option:selected').text())
            , "LongDesc": ($('#LongDDL_Desc').find('option:selected').text() == '-Select-' ? '' : $('#LongDDL_Desc').find('option:selected').text())
            , "Qty": $('#TxtQty').val()
            , "TYPE": ($('#DDL_Type').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_Type').find('option:selected').text())
            , "ExtraPer": ($('#TxtExtra').val() == '' ? '0' : $('#TxtExtra').val())
            , "shipped_mode": $('#DDL_ShippedMode').find('option:selected').text()
            , "Store": ($('#DDL_Store').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_Store').find('option:selected').text())
            , "FIRST_DELIVERY_DATE": $("#TxtExFactoryDate").val()
            , "FIRST_MODE": ($('#DDL_FirstMode').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_FirstMode').find('option:selected').text())
            , "FIRSTMODEPAYMENT": ($('#DDL_FirstModePayment').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_FirstModePayment').find('option:selected').text())
            , "FIRST_QUANTITY": $("#TxtFQty").val()
            , "SECOND_DELIVERY_DATE": $("#TxtExCountryDate").val()
            , "PREMISES": ($('#DDL_Premises').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_Premises').find('option:selected').text())
            , "PARTIAL_QTY": $("#TxtPShippedQty").val()
            , "Refrence_No": $("#TxtCostRef").val()
            , "del_term": ($('#DDL_DelTerms').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_DelTerms').find('option:selected').text())
            , "ord_rate": $("#TxtOrderPrice").val()
            , "RateConfirm_date": $("#txtRateConfirm_date").val()
            , "previous_mode": ($("#DDL_PMode option").find('option:selected').text() == '-Select-' ? ' ' : $("#DDL_PMode option").find('option:selected').text())
            , "PCD": $("#TxtPCDDate").val()
            , "BUYER_DELIVERY_DATE": $("#TxtBuyerDelDate").val()
            , "STYLE": $("#HStyleId").val()
            , "STATUS": ((CopyFlag == 1 && $("#DDL_Status").find('option:selected').text() != "Projected") ? 'Un Shipped' : $("#DDL_Status").find('option:selected').text())
            , "CountryID": $("#DDL_Country").find('option:selected').val()
            , "StyleActSegments": $("#ddlActSegments").find('option:selected').val()
            , "PackingType": $("#ddlPackingType").find('option:selected').val()
            , "FabricID": $('#DDL_Fabric').find('option:selected').val()
            , "PrintID": PrintId
            , "ColorID": ColourId
            , "RowColor": (CopyFlag == 1 ? 0 : RowColor)
            , "QualityID": $('#DDL_Quality').find('option:selected').val()
            , "Shipp_Status": ((CopyFlag == 1 && $("#DDL_Status").find('option:selected').text() != "Projected") ? 'Un Shipped' : $("#DDL_Status").find('option:selected').text())
            , "StoreID": $('#DDL_Store').find('option:selected').val()
            , "Group_Num": GroupNum
            , "Approx": $("#DDLPriceType").find('option:selected').val()
            , "PO_TYPE": ($('#DDLPOType').find('option:selected').text() == '-Select-' ? ' ' : $('#DDLPOType').find('option:selected').text())
            , "PO_Date": ($('#TxtPO_No').val() == '' ? '' : $('#TxtPO_Date').val())
            , "RateConfirm_date": ($('#txtRateConfirm_date').val() == '' ? '' : $('#txtRateConfirm_date').val())
            , "TotalGrop_nm": 2
            , "ProdQty": $("#HProdQty").val()
            , "RCcount": $("#HRCcount").val()
            , "RFcount": $("#HRFcount").val()
            , "ShipQty": $("#HShipQty").val()
            , "RFcount_Colour": 0
            , "RFcount_Print": 0
            , "RAcount_Colour": 0
            , "NDCDate": $("#TxtNDCDate").val()
        }
        MaxRow += 1;
    }

    return GridJdata;
}

function validate() {

    var cc = $("#DDL_Country");
    var CFab = $("#DDL_Fabric");
    var CQuality = $("#DDL_Quality");
    var CDesc = $("#DDL_Desc");
    var CLongDesc = $("#LongDDL_Desc");

    var CExfactory = $("#TxtExFactoryDate");
    var CExCountry = $("#TxtExCountryDate");
    var CBDelDate = $("#TxtBuyerDelDate");
    var CPCDDate = $("#TxtPCDDate");
    var CQty = $("#TxtQty");
    var CExtraper = $("#TxtExtra");
    var CType = $("#DDL_Type");
    var CPriceType = $("#DDLPriceType");
    var CPriceTypeValue = $("#TxtOrderPrice");
    var CFirstMode = $("#DDL_FirstMode");
    var CFirstModePayment = $("#DDL_FirstModePayment");
    var CFQty = $("#TxtFQty");
    var CProdPremises = $("#DDL_Premises");
    var CStatus = $("#DDL_Status");
    var CSetValue = $("#TxtSetValue");
    var PO_Date = $("#TxtPO_Date");
    var PO_No = $("#TxtPO_No");
    var NDCDate = $("#TxtNDCDate");

    var DDL_DelTerms = $("#DDL_DelTerms");


    var DDLPriceType = $("#DDLPriceType").find("option:selected").val();

    if (DDLPriceType == "1" && $("#txtRateConfirm_date").val() == "") {
        alert("Please Select To Be Confirmed Date");
        return false;
    }

    if (cc.find('option:selected').val() == "0") {
        alert("Please Select Country.");
        cc.focus();
        cc.addClass('Error');
        return false;
    }
    else {
        cc.removeClass('Error');

    }

    if (CFab.find('option:selected').val() == "0") {
        alert("Please Select Fabric.");
        CFab.focus();
        CFab.addClass('Error');
        return false;

    }
    else {
        CFab.removeClass('Error');
    }


    var ddlCount = CQuality.length;

    if (ddlCount > 0) {
        if (CQuality.find('option:selected').val() == "0") {
            alert("Please Select Quality.");
            CQuality.focus();
            CQuality.addClass('Error');
            return false;
        }
        else {
            CQuality.removeClass('Error');
        }
    }
    else {
        CQuality.removeClass('Error');
    }
    if (CDesc.find('option:selected').val() == "0") {
        alert("Please Select Description.");
        CDesc.focus();
        CDesc.addClass('Error');
        return false;
    }
    else {
        CDesc.removeClass('Error');
    }
    if (CLongDesc.find('option:selected').val() == "0") {
        alert("Please Select Long Description.");
        CLongDesc.focus();
        CLongDesc.addClass('Error');
        return false;
    }
    else {
        CLongDesc.removeClass('Error');
    }

    if (NDCDate.val() == "") {
        alert("Please Enter NDC Date.");
        NDCDate.focus();
        NDCDate.addClass('Error');
        return false;
    }
    else {
        NDCDate.removeClass('Error');
    }

    if (CExfactory.val() == "") {
        alert("Please Enter ExFactory Date.");
        CExfactory.focus();
        CExfactory.addClass('Error');
        return false;
    }
    else {
        CExfactory.removeClass('Error');
    }

    if (PO_Date.val() == "" && PO_No.val() != "") {
        alert("Please Enter PO Date.");
        PO_Date.focus();
        PO_Date.addClass('Error');
        return false;
    }
    else {
        PO_Date.removeClass('Error');
    }

    if (CExCountry.val() == "") {
        alert("Please Enter Excountry Date.");
        CExCountry.focus();
        CExCountry.addClass('Error');
        return false;
    }
    else {
        CExCountry.removeClass('Error');
    }

    if (CBDelDate.find('option:selected').val() == "") {
        alert("Please Enter Buyer Delivery Date.");
        CBDelDate.focus();
        CBDelDate.addClass('Error');

        return false;
    }
    else {
        CBDelDate.removeClass('Error');
    }

    if (CPCDDate.find('option:selected').val() == "") {
        alert("Please Enter PCD Date.");
        CPCDDate.focus();
        CPCDDate.addClass('Error');
        return false;
    }
    else {
        CPCDDate.removeClass('Error');
    }

    if (CQty.val() == "" || parseFloat(CQty.val()) == 0) {
        alert("Please Enter Qty.");
        CQty.focus();
        CQty.addClass('Error');
        return false;
    }
    else {
        CQty.removeClass('Error');
    }

    if (CType.find('option:selected').val() == "0") {
        alert("Please select Type.");
        CType.focus();
        CType.addClass('Error');
        return false;
    }
    else {
        CType.removeClass('Error');
        if (CType.find('option:selected').val() == "7") {
            if (CSetValue.val() < 2) {
                alert("Set can`t be less than 2.");
                CSetValue.focus();
                CSetValue.addClass('Error');
                return false;
            }
            else {
                CSetValue.removeClass('Error');
            }
        }
    }


    if (CExtraper.val() == "") {
        alert("Please Enter  Extra %.");
        CExtraper.focus();
        CExtraper.addClass('Error');
        return false;
    }
    else {
        CExtraper.removeClass('Error');
    }

    if (CPriceType.find('option:selected').val() == "2") {
        alert("Please Select Order Price Type.");
        CPriceType.focus();
        CPriceType.addClass('Error');
        return false;
    }

    else {
        CPriceType.removeClass('Error');
    }
    if (CPriceTypeValue.val() == "") {
        alert("Please Enter Order Price.");
        CPriceTypeValue.focus();
        CPriceTypeValue.addClass('Error');
        return false;
    }

    else {
        CPriceTypeValue.removeClass('Error');
    }


    if (CFirstMode.find('option:selected').val() == "0") {
        alert("Please Select 1st Mode.");
        CFirstMode.focus();
        CFirstMode.addClass('Error');
        return false;
    }
    else {
        CFirstMode.removeClass('Error');
    }

    //if (CFirstModePayment.find('option:selected').val() == "0") {
    //    alert("select mode Payment Type");
    //    CFirstModePayment.focus();
    //    CFirstModePayment.addClass('Error');
    //    return false;
    //}
    //else {
    //    CFirstModePayment.removeClass('Error');
    //}

    if (CFQty.val() == "") {
        alert("Please enter 1st Qty.");
        CFQty.focus();
        CFQty.addClass('Error');
        return false;
    }

    else {
        CFQty.removeClass('Error');
    }
    if (CProdPremises.find('option:selected').val() == "0") {
        alert("Please Select Prod Premises.");
        CProdPremises.focus();
        CProdPremises.addClass('Error');
        return false;
    }


    else {
        CProdPremises.removeClass('Error');
    }
    if (CStatus.find('option:selected').val() == " ") {
        alert("Please Select  Status.");
        CStatus.focus();
        CStatus.addClass('Error');
        return false;
    }
    else {
        CStatus.removeClass('Error');
    }

    if (DDL_DelTerms.find('option:selected').val() == "0") {
        alert("Please Select Del Terms.");
        DDL_DelTerms.focus();
        DDL_DelTerms.addClass('Error');
        return false;
    }
    else {
        DDL_DelTerms.removeClass('Error');
    }

}
function SetBlank() {
    $("#TxtPO_No").val('');
    $("#DDL_Country").val(0).find('option:selected');
    $("#DDL_Fabric").val(0).find('option:selected');
    //   $("#DDL_Print").val(0).find('option:selected');
    // $("#TxtPrint").val('-Select-');
    //  $("#DDL_Color").val(0).find('option:selected');
    $("#DDL_Print").jqxComboBox('selectItem', 0);
    $("#DDL_Color").jqxComboBox('selectItem', 0);
    //$("#TxtColour").val('-Select-');
    $("#DDL_Quality").val(0).find('option:selected');
    $("#DDL_Desc").val(0).find('option:selected');
    $("#LongDDL_Desc").val(0).find('option:selected');

    $("#TxtQty").val('');
    $("#TxtExtra").val('');
    $("#DDL_Store").val(0).find('option:selected');
    $("#DDLPriceType").val(2).find('option:selected');
    $("#DDL_Type").val(0).find('option:selected');
    $("#TxtBuyerDelDate").val('');
    $("#TxtCostRef").val('');
    $("#TxtPShippedQty").val('');
    $("#TxtExFactoryDate").val('');
    $("#TxtQty").val('');
    $("#TxtOrderPrice").val('');
    $("#TxtExCountryDate").val('');
    $("#TxtNDCDate").val('');
    $("#TxtPCDDate").val('');
    $("#TxtFQty").val('');
    $("#DDL_FirstMode").val(0).find('option:selected');
    $("#DDL_FirstModePayment").val(0).find('option:selected');
    $("#DDL_Premises").val(0).find('option:selected');
    $("#DDL_Status").val(0).find('option:selected');
    $("#DDL_PMode").val(0).find('option:selected');
    var Del_term = $("#HDel_term").val();

    $("#DDL_DelTerms  option").filter(function () {
        return this.text == Del_term;
    }).attr('selected', true);

    // $("#DDL_DelTerms").val(0).find('option:selected');
    $("#DDLPOType").val(0).find('option:selected');

    $('#TxtPO_Date').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    CompleteEDPNo();

}
function CheckAvailableQty1() {
    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    var CheckGrpNM = "";
    var TotQty = 0;

    var CurrRow = $("#HSelectedRow").val();

    if (idDetails.length > 0) {

        var Allgrpnm = "";
        for (var j = 0; j < idDetails.length; j++) {
            var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RowColor');
            var CurrEDpNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDPNo');

            if (RowColor != 2) {
                var SameGrpmNm = $("#HgroupNm").val();
                var CurrGroupNm = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Group_Num');
                if (Allgrpnm.indexOf(CurrGroupNm) == -1 && SameGrpmNm != CurrGroupNm) {

                    var CurrQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
                    TotQty += parseFloat(CurrQty);
                    CheckGrpNM = CurrGroupNm;
                    Allgrpnm += CurrGroupNm + ',';
                }

            }
        }
    }

    var CurrQty = ($("#TxtQty").val() == '' ? '0' : $("#TxtQty").val());
    return parseFloat(TotQty) + parseFloat(CurrQty);

}
function GetMaxEDpFromGrid() {

    var MaxEDP = 0;
    var CurEDP = 0;
    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrEDpNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDPNo');
        CurEDP = CurrEDpNo.replace(($("#LblKey_number").text() + "-"), "0");
        if (parseInt(CurEDP) > parseInt(MaxEDP))
            MaxEDP = CurEDP;
    }

    MaxEDP = parseInt(MaxEDP) + 1;

    MaxEDP = ChkEDPNO(MaxEDP);

    return MaxEDP;

}
function ChkEDPNO(MaxEDP) {
    $.ajax({
        type: "GET",
        url: URL + "/GetMaxEDPNo",
        contentType: "application/json; charset=utf-8",
        data: { Key_number: JSON.stringify($("#HKey_Number").val()), EDPNO: JSON.stringify(MaxEDP) },
        dataType: "json",
        async: false,
        success: function (response) {
            MaxEDP = response.d;
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    }).responseText;

    return MaxEDP;
}
function SaveRecord() {
    var Grddata = GetGridDataForSave();

    var CompCode = $("#HCompcode").val();
    var Key_number = $("#HKey_Number").val();
    var StyleId = $("#HStyleId").val();
    var Style_Category = $("#HStyle_Category").val();
    var StyleType = $("#HStyleType").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var BuyerId = $("#HBuyerId").val();
    var OrderQty = $("#TxtorderQty").val();
    var TxtPRICE = $("#TxtPRICE").val();
    var ApproxRate = $('#DDLRateType').find('option:selected').val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Grddata:" + JSON.stringify(Grddata) + ",CompCode:" + JSON.stringify(CompCode) + ",Key_number:" + JSON.stringify(Key_number) +
            ",StyleId:" + JSON.stringify(StyleId) + ",Style_Category:" + JSON.stringify(Style_Category) + ",StyleType:" + JSON.stringify(StyleType) +
            ",Company:" + JSON.stringify(Company) + ",Factory:" + JSON.stringify(Factory) + ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) + ",BuyerId:" + JSON.stringify(BuyerId) + ",OrderQty:" + JSON.stringify(OrderQty) +
            ",AvgPrice:" + JSON.stringify(TxtPRICE) + ",ApproxRate:" + JSON.stringify(ApproxRate) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            alert(response.d);
            BindOrderBreakupGrid();
            return;
        }
    });
}
function GetGridDataForSave() {
    var GridJdata = new Array();
    var LastIndex = 0;

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {
            GridJdata[j] = {

                "STYLENO": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'STYLENO')
                , "EDPNo": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDPNo')
                , "PONo": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PONo')
                , "Country": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Country')
                , "Fabric": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Fabric')
                , "Print": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Print')
                , "Color": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Color')
                , "Quality": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Quality')
                , "Desc": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Desc')
                , "LongDesc": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'LongDesc')
                , "Qty": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty')
                , "TYPE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TYPE')
                , "ExtraPer": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ExtraPer')
                , "shipped_mode": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'shipped_mode')
                , "Store": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Store')
                , "FIRST_DELIVERY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FIRST_DELIVERY_DATE')
                , "FIRST_MODE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FIRST_MODE')
                , "FIRSTMODEPAYMENT": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FIRSTMODEPAYMENT')
                , "FIRST_QUANTITY": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FIRST_QUANTITY')
                , "SECOND_DELIVERY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'SECOND_DELIVERY_DATE')
                , "PREMISES": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PREMISES')
                , "PARTIAL_QTY": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PARTIAL_QTY')
                , "Refrence_No": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Refrence_No')
                , "del_term": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'del_term')
                , "ord_rate": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ord_rate')
                , "previous_mode": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'previous_mode')
                , "PCD": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PCD')
                , "BUYER_DELIVERY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'BUYER_DELIVERY_DATE')
                , "STYLE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'STYLE')
                , "STATUS": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'STATUS')
                , "CountryID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'CountryID')
                , "StyleActSegments": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'StyleActSegments')
                , "PackingType": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PackingType')
                , "FabricID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'FabricID')
                , "PrintID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PrintID')
                , "ColorID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ColorID')
                , "RowColor": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RowColor')
                , "QualityID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'QualityID')
                , "Shipp_Status": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Shipp_Status')
                , "StoreID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'StoreID')
                , "Group_Num": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Group_Num')
                , "Approx": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Approx')
                , "PO_TYPE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PO_TYPE')
                , "PO_Date": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PO_Date')
                , "TotalGrop_nm": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TotalGrop_nm')
                , "ProdQty": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'ProdQty')
                , "RCcount": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RCcount')
                , "RFcount": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RFcount')
                , "RFcount_Colour": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RFcount_Colour')
                , "RFcount_Print": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RFcount_Print')
                , "RAcount_Colour": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RAcount_Colour')
                , "RateConfirm_date": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RateConfirm_date')
                , "NDCDate": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'NDCDate')
            }
        }

    }
    else {
        alert('No record to save !');
        return false;
    }
    return GridJdata;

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
function CompleteEDPNo() {
    var EdpNO = 0;
    var MAxEDP = "";

    EdpNO = GetMaxEDpFromGrid();
    if (parseInt(EdpNO) < 10)
        MAxEDP = $("#LblKey_number").text() + "-0" + EdpNO;
    else
        MAxEDP = $("#LblKey_number").text() + "-" + EdpNO;

    $("#TxtEDPNo").val(MAxEDP);
    $("#HgroupNm").val(MAxEDP);
}
function ValidateGrid() {
    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    if (idDetails.length <= 0) {
        alert('No Record to save ! ');
        return false;
    }
    var CheckGrpnum = "";
    var CheckDesc = "";
    var CheckSetPCS = "0";
    var FirstSetPCS = "";
    var Result = true;

    //for (var j = 0; j < idDetails.length; j++) {
    //    var CheckDesc = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Desc');
    //    var CheckGrpnum = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Group_Num');

    //    var FirstSetPCS = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[0], 'TYPE');
    //    var NewSetPCS = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TYPE');
    //    if (FirstSetPCS != NewSetPCS) {
    //        CheckSetPCS = 1;
    //        alert('Type can`t be different !');
    //        return false;
    //    }

    //for (var k = 0; k < idDetails.length; k++) {
    //    if (j != k) {
    //        var Desc = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[k], 'Desc');
    //        var Group_Num = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[k], 'Group_Num');

    //        if (CheckGrpnum == Group_Num) {
    //            if (CheckDesc == Desc) {
    //                Result = false;
    //                if (Result == false) {
    //                    alert('Description can`t be same in Same Set !');
    //                    return false;
    //                }

    //            } else {
    //                Result = true;

    //            }
    //        }
    //    }
    //}
    //}
}
function CheckAvailableQty() {
    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    var CheckGrpNM = "";
    var TotQty = 0;

    var CurrRow = $("#HSelectedRow").val();
    var OldGroupNm = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRow, 'Group_Num');
    var OldTYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRow, 'TYPE');
    var NewTYPE = $('#DDL_Type').find('option:selected').text();
    var EDPNo = $('#TxtEDPNo').val(); 

    if (idDetails.length > 0) {

        var Allgrpnm = "";
        for (var j = 0; j < idDetails.length; j++) {
            var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RowColor');
            var CurrEDpNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDPNo');
            var GridGroupNm = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Group_Num');
            var SameGrpmNm = $("#HgroupNm").val();
            var OldTYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRow, 'TYPE');

            if (RowColor != 2) {//&& (CurrRow != idDetails[j] || NewTYPE == '-Select-')

                var CurrQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
                if (CurrEDpNo == GridGroupNm) {
                   
                    TotQty += parseFloat(CurrQty);
                }

                if (EDPNo == CurrEDpNo && OldTYPE == "SET" && NewTYPE == "PCS") {
                    TotQty += parseFloat(CurrQty) * (OldSetCount-1);
                }

                //if (OldTYPE == 'SET' && NewTYPE == 'PCS' || NewTYPE == '-Select-') {
                //    if (($('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TYPE') == 'PCS')
                //        || (($('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TYPE') == 'SET') && NewTYPE == '-Select-')) {

                //        if ((Allgrpnm.indexOf(GridGroupNm + ',') == -1 && SameGrpmNm != GridGroupNm)) {
                //            var CurrQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
                //            TotQty += parseFloat(CurrQty);
                //            CheckGrpNM = GridGroupNm;
                //            Allgrpnm += GridGroupNm + ',';
                //        }

                //    }
                //}
                //else if ((Allgrpnm.indexOf(GridGroupNm + ',') == -1 && SameGrpmNm != GridGroupNm)) {
                //    var CurrQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
                //    TotQty += parseFloat(CurrQty);
                //    CheckGrpNM = GridGroupNm;
                //    Allgrpnm += GridGroupNm + ',';
                //}

            }

        }
    }
    var CurrQty = 0;
    if (OldTYPE == 'SET' && NewTYPE == 'PCS') {
        CurrQty = ($("#TxtQty").val() == '' ? '0' : $("#TxtQty").val()) * OldSetCount;
    }
    else
        CurrQty = $("#TxtQty").val() == '' ? '0' : $("#TxtQty").val();
   // alert(TotQty);
    return parseFloat(TotQty);// + parseFloat(CurrQty);

}
function OpenSplit() {
    $("#btnSplit").show();
    $('#DDLSplitStyleType1').val($('#HStyleType').val());

    var BuyerID = $("#HBuyerId").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: {
                BuyerID: JSON.stringify(BuyerID), FilterText: JSON.stringify(''), KeyNO: JSON.stringify('')
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                $("#dv_SplitStyle1").jqxComboBox({
                    selectedIndex: 0, source: sou, displayMember: "StyleNo", valueMember: "Id", width: 170, height: 25
                });
                $("#dv_SplitStyle1").jqxComboBox('val', $("#HStyleId").val());

                $("#DVStyleChange").dialog({
                    autoOpen: true,
                    modal: true,
                    resizable: false,
                    position: ['center', 'center'],
                    //show: 'blind',
                    //hide: 'blind',
                    height: 150,
                    width: 300,
                    title: "",
                }).dialog("open").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


    $("#btnChangeStyle").click(function () {
        $("#Lblmsg").text('Do you want to change Style / Style Type ?');

        $("#DVConfirm").dialog({
            title: "Warning !",
            width: 300,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Confirm": function () {
                    $(this).dialog("close");

                    var HStyleType = $('#DDLSplitStyleType1').find("option:selected").val(); // $("#HStyleType").val();
                    var HStyleId = $("#dv_SplitStyle1").jqxComboBox('val');
                    var KeyNo = $("#LblKey_number").text();
                    var EdpNo = $("#TxtEDPNo").val();

                    $("#btnSplit").hide();
                    $.ajax({
                        type: "GET",
                        url: URL + "/ChangeStyle",
                        contentType: "application/json; charset=utf-8",
                        timeout: 5000,
                        data: {
                            KeyNo: JSON.stringify(KeyNo),
                            EdpNo: JSON.stringify(EdpNo), StyleType: JSON.stringify(HStyleType), Style: JSON.stringify(HStyleId)
                        },
                        dataType: "json",
                        success: function (response) {
                            alert(response.d);
                            BindOrderBreakupGrid();
                            $("#DVStyleChange").dialog('close');


                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });

                },
                "Cancel": function () {
                    $(this).dialog("close");

                }
            }, position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


    })

}
function ReplicatePermises(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var PREMISES = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'PREMISES');



    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');

        var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'Shipp_Status');

        if (RowColor != '3' && (Shipp_Status.toString().trim() != "Shipped" && Shipp_Status.toString().trim() != "Short Shipped" && Shipp_Status.toString().trim() != "Cancelled")) {
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'PREMISES', PREMISES);
        }
    }

}
function ReplicateExtraPer(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var ExtraPer = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'ExtraPer');

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');
        var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'Shipp_Status');

        if (RowColor != '3' && (Shipp_Status.toString().trim() != "Shipped" && Shipp_Status.toString().trim() != "Short Shipped" && Shipp_Status.toString().trim() != "Cancelled")) {
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'ExtraPer', ExtraPer);
        }
    }

}
function ReplicateOrderDate(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var ExFactoryDate = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'FIRST_DELIVERY_DATE');
    var SECOND_DELIVERY_DATE = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'SECOND_DELIVERY_DATE');
    var BUYER_DELIVERY_DATE = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'BUYER_DELIVERY_DATE');
    var PCD = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'PCD');

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();

    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');

        var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'Shipp_Status');

        if (RowColor != '3' && (Shipp_Status.toString().trim() != "Shipped" && Shipp_Status.toString().trim() != "Short Shipped" && Shipp_Status.toString().trim() != "Cancelled")) {

            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'FIRST_DELIVERY_DATE', ExFactoryDate);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'SECOND_DELIVERY_DATE', SECOND_DELIVERY_DATE);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'BUYER_DELIVERY_DATE', BUYER_DELIVERY_DATE);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'PCD', PCD);
        }
    }
}
function ReplicateOrdRate(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var ord_rate = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'ord_rate');

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');
        var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'Shipp_Status');

        if (RowColor != '3' && (Shipp_Status.toString().trim() != "Shipped" && Shipp_Status.toString().trim() != "Short Shipped" && Shipp_Status.toString().trim() != "Cancelled")) {
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'ord_rate', ord_rate);
        }
    }
}
function ReplicateFabric(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var Fabric = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'Fabric');
    var FabricID = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'FabricID');

    var Quality = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'Quality');
    var QualityID = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'QualityID');

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];

        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');
        var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'Shipp_Status');

        if (RowColor != '3' && (Shipp_Status.toString().trim() != "Shipped" && Shipp_Status.toString().trim() != "Short Shipped" && Shipp_Status.toString().trim() != "Cancelled")) {
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'Fabric', Fabric);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'FabricID', FabricID);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'Quality', Quality);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'QualityID', QualityID);
        }

    }
}
function ReplicateQuality(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;


    var FabricID = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'FabricID');
    var Quality = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'Quality');
    var QualityID = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'QualityID');

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];

        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');
        var CurFabricID = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'FabricID');

        var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'Shipp_Status');


        if (RowColor != '3' && FabricID == CurFabricID && (Shipp_Status.toString().trim() != "Shipped" && Shipp_Status.toString().trim() != "Short Shipped" && Shipp_Status.toString().trim() != "Cancelled")) {
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'Quality', Quality);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'QualityID', QualityID);
        }

    }
}
function ReplicateDesc(e, ctrl) {

    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var Desc = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'Desc');
    var LongDesc = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'LongDesc');

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];

        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');
        var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'Shipp_Status');

        if (RowColor != '3' && (Shipp_Status.toString().trim() != "Shipped" && Shipp_Status.toString().trim() != "Short Shipped" && Shipp_Status.toString().trim() != "Cancelled")) {
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'Desc', Desc);
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'LongDesc', LongDesc);
        }

    }

}
function PORevisionPopup(KeyNumber) {
    var page = "";


    page = "/ExportOrder/Report/POSummary/PO_Revision.aspx?Key_number=" + KeyNumber + "";

    window.open(page, "popPORev", "height=650,width=1200,left=10,top=10,,scrollbars=yes,menubar=no")

    //window.parent.$('<div></div>')
    //           .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
    //           .dialog({
    //               autoOpen: true,
    //               modal: true,
    //               resizable: false,
    //               position: ['center', 'center'],
    //               height:700,
    //               width: "87%",
    //               title: "PO Revision...",
    //           }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}

function ReplicateNDCDate(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var NDCDate = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'NDCDate');
    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();

    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');

        var Shipp_Status = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'Shipp_Status');

        if (RowColor != '3' && (Shipp_Status.toString().trim() != "Shipped" && Shipp_Status.toString().trim() != "Short Shipped" && Shipp_Status.toString().trim() != "Cancelled")) {

            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'NDCDate', NDCDate);
        }
    }
}