var URL = "BoBreakup.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var OldSetCount = 1;
//RowColor Explain
//0 For  Save 
//2 For  Delete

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

function OnLoadCallEditMethod(CompCode, Company, Factory, Username, Compname, Key_number, Buyer, Style
    , Qty, SamePremises, Edp_Number, STATUS, FIRST_MODE, ord_rate) {

    if (Key_number == '') {
        alert('Key Number Not Found !');
        return;
    }

    if (Style == '' || Style == 0) {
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

    $("#lblEdpNo").text(Edp_Number);
    $("#HKey_Number").val(Key_number);
    $("#HEdp_Number").val(Edp_Number);

    $("#LblKey_number").text(Key_number);
    $("#LblBuyerName").text(Buyer);
    $("#LblStyle").text(Style);

    $("#TxtorderQty").val(Qty);
    $("#HCompcode").val(CompCode);

    GetEdpSize(Edp_Number);

    $("#HSTATUS").val(STATUS);
    $("#HFIRST_MODE").val(FIRST_MODE);
    $("#Hord_rate").val(ord_rate);

    //$("#HMinExfactdate").val(MinDeliveryDate);
    //
    //$("#HKey_Number").val(Key_number);
    //$("#HStyleId").val(StyleId);
    //$("#HStyle_Category").val(Style_Category);
    //$("#HStyleType").val(StyleType);

    //$("#HCompany").val(Company);
    //$("#HFactory").val(Factory);
    //$("#HUsername").val(Username);
    //$("#HCompname").val(Compname);
    //$("#HBuyerId").val(BuyerId);
    //$("#HDel_term").val(Del_term);

    //BindAlleditDropDown("DDL_Desc", 5, "0", "", "");
    //BindAlleditDropDown("LongDDL_Desc", 5, "0", "", "");
    //BindAlleditDropDown("DDL_Premises", 6, "0", "", "");
    //BindAlleditDropDown("DDL_Type", 7, "0", "", "");
    //BindAlleditDropDown("DDL_Store", 8, "0", "", "");

    //BindAlleditDropDown("DDL_Fabric", 2, "0", "", "");

    BindAlleditDropDown("DDL_Country", 1, "0", "", "");
    /////  BindAlleditDropDown("DDL_Print", 3, "0", "", "");
    ////  BindAlleditDropDown("DDL_Color", 4, "0", "", "");

    //BindPrint("DDL_Print", 0, 0);
    //BindColour("DDL_Color", 0, 0);

    //GetPCDDays(CompCode, Style_Category, 0);

    EnableDisable(0);
    SetBlank();
    ReadyEvent();
}

function ReadyEvent() {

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

    var PCDDays = $('#HPCDDays').val();

    var ExFactoryDate = $('#TxtExFactoryDate').val().replace('-', ' ').replace('-', ' ');;

    BindOrderBreakupGrid();

    $("#DDL_Type").change(function () {
        if ($(this).find('option:selected').val() == 7) {
            OldSetCount = $("#TxtSetValue").val();
            $("#TxtSetValue").val(2);
            $("#TxtSetValue").show();
        }
        else {
            OldSetCount = $("#TxtSetValue").val();
            $("#HgroupNm").val($("#TxtBreakEDPNo").val());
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

        var dateNew = new Date(ExFactoryDate);
        dateNew.AddDays(7);
        dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
        $("#TxtExCountryDate").val(dateNew);

        $('#TxtBuyerDelDate').val(dateNew);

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

        $('#TxtBuyerDelDate').val(ExCountryDate);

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
        //var ProdQty = $("#HProdQty").val();
        //if (parseFloat($(this).val()) < parseFloat(ProdQty)) {
        //    alert('Qty should be greater than or equal to the :-' + ProdQty);
        //    $("#TxtQty").val($("#HActQuantity").val());
        //    return;
        //}
        //$("#TxtFQty").val($(this).val());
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

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px")
            .css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    });

    $("#BTNAddEDp").click(function () {

        $("#HSelectedRow").val(0);
        $("#BTNUpdate").val('Add');
        $(".TbLPanel").show();
        $("#BtnDelete").hide();
        $("#BtnCopy").hide();

        SetBlank();
        CompleteEDPNo();
        EnableDisable(0);

        $('#TxtExFactoryDate').datepicker('destroy');
        $('#TxtExFactoryDate').datepicker({
            dateFormat: 'dd-M-yy',
        }).datepicker("setDate", "0");

        var TotalordQty = $("#TxtorderQty").val();

        //var TotQty = CheckAvailableQty();
        //var RemBal = (TotalordQty - TotQty);
        //$('#TxtQty').val(RemBal);

        //var MAxEDP = GetMaxEDpFromGrid();
        //if (parseInt(MAxEDP) < 10)
        //    MAxEDP = $("#LblKey_number").text() + "-0" + MAxEDP;
        //else
        //    MAxEDP = $("#LblKey_number").text() + "-" + MAxEDP;

        //$('#HMaxEDPNo').val(MAxEDP);
        //$('#TxtBreakEDPNo').val(MAxEDP);
        //$("#HgroupNm").val(MAxEDP);

        //GetMaxEdpNo();

    });

    $("#BTNUpdate").click(function () {
        if (validate() == false)
            return;

        //var TotQty = CheckAvailableQty();
        //var TotalordQty = $("#TxtorderQty").val();
        //if (parseFloat(TotQty) > parseFloat(TotalordQty)) {
        //    alert('Qty Not Available for new EDP !');
        //    return false;
        //}

        if (CheckAvailableQty() == false) {
            alert("Qty and Qty Breakup not matched");
            return;
        }

        if ($(this).val() == 'Add') {

            $("#BoBreak_ID").val('0');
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

        $("#BTNUpdate").val('Add');
        //var CurrQty = $("#TxtQty").val();

        //var TotQty = CheckAvailableQty();
        //var TotalordQty = $("#TxtorderQty").val();
        //var SetType = $("#DDL_Type").find('option:selected').text();
        //if (SetType != 'PCS')
        //    TotQty = TotQty - CurrQty;

        //var BalQty = parseFloat(TotalordQty) - parseFloat(TotQty);
        //if (BalQty > 0)
        //    $("#TxtQty").val(BalQty);
        //else {
        //    alert('Qty Not Available for new EDP !');
        //    return false;
        //}

        //var TotQty = CheckAvailableQty();

        //BalQty = parseFloat(TotalordQty) - parseFloat(TotQty);

        //if (BalQty < 0) {
        //    alert('Qty Not Available for new EDP !');
        //    return false;
        //}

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

        SetBlank();
        //var TotQty = CheckAvailableQty();
        //var TotalordQty = $("#TxtorderQty").val();
        //if (parseFloat(TotQty) != parseFloat(TotalordQty)) {
        //    alert('Qty Not Matched ! Please check ');
        //    return false;
        //}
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
    var Edp_Number = $("#HEdp_Number").val();

    $('#GrdMainOrderBreakup').jqGrid('GridUnload')
    $("#GrdMainOrderBreakup").jqGrid({
        url: URL + "/BindmainGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Edp_Number: Edp_Number },// , 'Ord rate'
        colNames: ['EdpNo', 'QUANTITY', 'EDP_NUMBER_BREAKUP', 'GROUP_NM_BREAKUP', 'PONUMBER_BREAKUP', 'BREAK QTY'
           , 'EX_FACTORY_DATE', 'EX_COUNTRY_DATE', 'BO_DELIVERY_DATE', 'MODE_BREAKUP', 'SHIPPED_STATUS', 'AVG_RATE'
           , 'S1', 'S2', 'S3', 'S4', 'S5', 'S6', 'S7', 'S8', 'S9', 'S10', 'S11', 'S12', 'S13', 'S14', 'S15'
           , 'group', 'breakNo', 'CompCode', 'STATUS', 'BoBreak_ID', 'po_Date', 'PO_Type'
          , '', '', ''
        ],
        colModel: [
                    { name: 'EDP_NUMBER', index: 'EDP_NUMBER', align: 'left', width: 70 },
                    { name: 'QUANTITY', index: 'QUANTITY', align: 'left', width: 50 },
                    { name: 'EDP_NUMBER_BREAKUP', index: 'EDP_NUMBER_BREAKUP', align: 'left', width: 100 },
                    { name: 'GROUP_NM_BREAKUP', index: 'GROUP_NM_BREAKUP', align: 'left', width: 100, hidden: true },
                    { name: 'PONUMBER_BREAKUP', index: 'PONUMBER_BREAKUP', align: 'left', width: 100 },
                    { name: 'QUANTITY_BREAKUP', index: 'QUANTITY_BREAKUP', align: 'left', width: 50 },

                    { name: 'EX_FACTORY_DATE', index: 'EX_FACTORY_DATE', align: 'left', width: 80 },
                    { name: 'EX_COUNTRY_DATE', index: 'EX_COUNTRY_DATE', align: 'left', width: 80 },
                    { name: 'BO_DELIVERY_DATE', index: 'BO_DELIVERY_DATE', align: 'left', width: 100, hidden: true },
                    { name: 'MODE_BREAKUP', index: 'MODE_BREAKUP', align: 'right', width: 30 },
                    { name: 'SHIPPED_STATUS', index: 'SHIPPED_STATUS', align: 'left', width: 100, hidden: true },
                    { name: 'AVG_RATE', index: 'AVG_RATE', align: 'left', width: 30 },
                    { name: 's1', index: 's1', align: 'left', width: 40 },
                    { name: 's2', index: 's2', align: 'left', width: 40 },
                    { name: 's3', index: 's3', align: 'left', width: 40 },
                    { name: 's4', index: 's4', align: 'left', width: 40 },
                    { name: 's5', index: 's5', align: 'left', width: 40 },
                    { name: 's6', index: 's6', align: 'left', width: 40 },
                    { name: 's7', index: 's7', align: 'left', width: 40 },
                    { name: 's8', index: 's8', align: 'left', width: 40 },
                    { name: 's9', index: 's9', align: 'left', width: 40 },
                    { name: 's10', index: 's10', align: 'left', width: 40 },
                    { name: 's11', index: 's11', align: 'left', width: 40 },
                    { name: 's12', index: 's12', align: 'left', width: 40 },
                    { name: 's13', index: 's13', align: 'left', width: 40 },
                    { name: 's14', index: 's14', align: 'left', width: 40 },
                    { name: 's15', index: 's15', align: 'left', width: 40 },
                    { name: 'group', index: 'group', align: 'left', width: 40 },
                    { name: 'breakNo', index: 'breakNo', align: 'left', width: 100, hidden: true },
                    { name: 'CompCode', index: 'CompCode', align: 'left', width: 100, hidden: true },
                    { name: 'STATUS', index: 'STATUS', align: 'left', width: 50 },
                    { name: 'BoBreak_ID', index: 'BoBreak_ID', align: 'left', width: 100, hidden: true },
                    { name: 'po_Date', index: 'po_Date', align: 'left', width: 70 },
                    { name: 'PO_Type', index: 'PO_Type', align: 'left', width: 70 },

                    { name: 'size_type', index: 'size_type', align: 'left', width: 40, hidden: true },
                    { name: 'RowColor', index: 'RowColor', align: 'left', width: 40, hidden: true },
                    { name: 'Country', index: 'Country', align: 'left', width: 40, hidden: true }
        ],
        height: 200,
        shrinkToFit: false,
        width: 1050,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: true },
        sortcolumn: 'EDP_NUMBER_BREAKUP',
        sortdirection: 'asc',
        loadComplete: function () {
            //var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();

            //for (var i = 0; i < idDetails.length; i++) {
            //    var Reccount = i + 1;
            //    var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', Reccount, 'RowColor');
            //    if (RowColor == 2 || RowColor == 3)
            //        $('#GrdMainOrderBreakup').find('#' + Reccount).css('text-decoration', 'line-through').css('color', 'red');
            //}

            //  $("#GrdMainOrderBreakup").jqGrid('setGridParam', { page: 1 }).trigger("reloadGrid");
            // $("#GrdMainOrderBreakup").jqxGrid('sortby', 'EDP_NUMBER_BREAKUP', 'asc');
        },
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



    if (i == 0) {

        $("#TxtPO_No").prop('disabled', false);
        $("#DDLPOType").prop('disabled', false);
        $("#TxtPO_Date").prop('disabled', false);

        $("#TxtExFactoryDate").prop('disabled', false);
        $("#TxtExCountryDate").prop('disabled', false);

        $("#TxtQty").prop('disabled', false);
        $("#TxtSetValue").prop('disabled', false);

        $("#DDLPriceType").prop('disabled', false);
        $("#TxtOrderPrice").prop('disabled', false);
        $("#DDL_FirstMode").prop('disabled', false);

        $("#DDL_Premises").prop('disabled', false);
        $("#DDL_ShippedMode").prop('disabled', false);
        $("#DDL_Status").prop('disabled', false);
        $("#DDL_Country").prop('disabled', false);

    }
    else {

        $("#TxtPO_No").prop('disabled', true);
        $("#DDLPOType").prop('disabled', true);
        $("#TxtPO_Date").prop('disabled', true);

        $("#TxtExFactoryDate").prop('disabled', true);
        $("#TxtExCountryDate").prop('disabled', true);

        $("#TxtQty").prop('disabled', true);
        $("#TxtSetValue").prop('disabled', true);

        $("#DDL_Type").prop('disabled', true);
        $("#DDLPriceType").prop('disabled', true);
        $("#TxtOrderPrice").prop('disabled', true);
        $("#DDL_FirstMode").prop('disabled', true);

        $("#DDL_Premises").prop('disabled', true);
        $("#DDL_ShippedMode").prop('disabled', true);
        $("#DDL_Status").prop('disabled', true);
        $("#DDL_Country").prop('disabled', true);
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

    var EDPNo = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'EDP_NUMBER');

    if ($("#LblKey_number").text() + "-01" == EDPNo)
        $("#BtnDelete").hide();

    $("#BtnCopy").show();
    $(".TbLPanel").show();
    $("#HSelectedRow").val(RowNo);

    EnableDisable(0);

    $("#lblEdpNo").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'EDP_NUMBER'));

    $("#TxtBreakEDPNo").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'EDP_NUMBER_BREAKUP'));
    $("#HBreakgroupNm").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'GROUP_NM_BREAKUP'));

    $("#TxtExFactoryDate").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'EX_FACTORY_DATE'));
    $("#TxtExCountryDate").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'EX_COUNTRY_DATE'));

    $("#TxtBuyerDelDate").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'BO_DELIVERY_DATE'));

    $("#TxtPO_Date").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'po_Date'));
    $("#TxtPO_No").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PONUMBER_BREAKUP'));

    var PO_Type = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'PO_Type');
    $("#DDLPOType  option").filter(function () {
        return this.text == PO_Type;
    }).attr('selected', true);

    var MODE_BREAKUP = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'MODE_BREAKUP');
    $("#DDL_FirstMode option").filter(function () {
        return this.text.toString().toUpperCase().trim() == MODE_BREAKUP.toString().toUpperCase().trim();
    }).attr('selected', true);

    $("#TxtQty").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'QUANTITY_BREAKUP'));

    $("#TxtOrderPrice").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'AVG_RATE'));

    var STATUS = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'STATUS');

    $("#DDL_Status option").filter(function () {
        return this.value.toString().toUpperCase().trim() == STATUS.toString().toUpperCase().trim();
    }).attr('selected', true);

    var Country = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Country');
    $("#DDL_Country option").filter(function () {
        return this.value.toString().toUpperCase().trim() == Country.toString().toUpperCase().trim();
    }).attr('selected', true);

    $("#lblsize_type").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'size_type'));
    $("#BoBreak_ID").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'BoBreak_ID'));


    //$("#lblS1").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s1'));
    //$("#lblS2").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s2'));
    //$("#lblS3").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s3'));
    //$("#lblS4").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s4'));
    //$("#lblS5").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s5'));
    //$("#lblS6").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s6'));
    //$("#lblS7").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s7'));
    //$("#lblS8").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s8'));
    //$("#lblS9").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s9'));
    //$("#lblS10").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s10'));
    //$("#lblS11").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s11'));
    //$("#lblS12").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s12'));
    //$("#lblS13").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s13'));
    //$("#lblS14").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s14'));
    //$("#lblS15").text($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Name_s15'));

    $("#txtS1").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's1'));
    $("#txtS2").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's2'));
    $("#txtS3").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's3'));
    $("#txtS4").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's4'));
    $("#txtS5").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's5'));
    $("#txtS6").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's6'));
    $("#txtS7").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's7'));
    $("#txtS8").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's8'));
    $("#txtS9").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's9'));
    $("#txtS10").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's10'));
    $("#txtS11").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's11'));
    $("#txtS12").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's12'));
    $("#txtS13").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's13'));
    $("#txtS14").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's14'));
    $("#txtS15").val($('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 's15'));

    Edp_Enable_Disable("lblS2", "txtS2");
    Edp_Enable_Disable("lblS3", "txtS3");
    Edp_Enable_Disable("lblS4", "txtS4");
    Edp_Enable_Disable("lblS5", "txtS5");
    Edp_Enable_Disable("lblS6", "txtS6");
    Edp_Enable_Disable("lblS7", "txtS7");
    Edp_Enable_Disable("lblS8", "txtS8");
    Edp_Enable_Disable("lblS9", "txtS9");
    Edp_Enable_Disable("lblS10", "txtS10");
    Edp_Enable_Disable("lblS11", "txtS11");
    Edp_Enable_Disable("lblS12", "txtS12");
    Edp_Enable_Disable("lblS13", "txtS13");
    Edp_Enable_Disable("lblS14", "txtS14");
    Edp_Enable_Disable("lblS15", "txtS15");



}

function Edp_Enable_Disable(lbl, txt) {
    if ($("#" + lbl).text() == "") {
        $("#" + txt).attr("disabled", "disabled");
        $("#" + txt).val("");
    }
    else
        $("#" + txt).removeAttr("disabled");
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

            $.each(response.d, function () {

                $("#lblsize_type").text(this.SizeType);

                if (this.SizeName1 != "") {
                    $("#lblS1").text(this.SizeName1);
                    $("#txtS1").val(this.SizeQty1);
                }
                else {
                    $("#lblS1").text("");
                    $("#txtS1").val("");
                    $("#txtS1").attr("disabled", true);
                }

                if (this.SizeName2 != "") {
                    $("#lblS2").text(this.SizeName2);
                    $("#txtS2").val(this.SizeQty2);
                }
                else {
                    $("#lblS2").text("");
                    $("#txtS2").val("");
                    $("#txtS2").attr("disabled", true);
                }

                if (this.SizeName3 != "") {
                    $("#lblS3").text(this.SizeName3);
                    $("#txtS3").val(this.SizeQty3);
                }
                else {
                    $("#lblS3").text("");
                    $("#txtS3").val("");
                    $("#txtS3").attr("disabled", true);
                }

                if (this.SizeName4 != "") {
                    $("#lblS4").text(this.SizeName4);
                    $("#txtS4").val(this.SizeQty4);
                }
                else {
                    $("#lblS4").text("");
                    $("#txtS4").val("");
                    $("#txtS4").attr("disabled", true);
                }

                if (this.SizeName5 != "") {
                    $("#lblS5").text(this.SizeName5);
                    $("#txtS5").val(this.SizeQty5);
                }
                else {
                    $("#lblS5").text("");
                    $("#txtS5").val("");
                    $("#txtS5").attr("disabled", true);
                }

                if (this.SizeName6 != "") {
                    $("#lblS6").text(this.SizeName6);
                    $("#txtS6").val(this.SizeQty6);
                }
                else {
                    $("#lblS6").text("");
                    $("#txtS6").val("");
                    $("#txtS6").attr("disabled", true);
                }

                if (this.SizeName7 != "") {
                    $("#lblS7").text(this.SizeName7);
                    $("#txtS7").val(this.SizeQty7);
                }
                else {
                    $("#lblS7").text("");
                    $("#txtS7").val("");
                    $("#txtS7").attr("disabled", true);
                }

                if (this.SizeName8 != "") {
                    $("#lblS8").text(this.SizeName8);
                    $("#txtS8").val(this.SizeQty8);
                }
                else {
                    $("#lblS8").text("");
                    $("#txtS8").val("");
                    $("#txtS8").attr("disabled", true);
                }

                if (this.SizeName9 != "") {
                    $("#lblS9").text(this.SizeName9);
                    $("#txtS9").val(this.SizeQty9);
                }
                else {
                    $("#lblS9").text("");
                    $("#txtS9").val("");
                    $("#txtS9").attr("disabled", true);
                }

                if (this.SizeName10 != "") {
                    $("#lblS10").text(this.SizeName10);
                    $("#txtS10").val(this.SizeQty10);
                }
                else {
                    $("#lblS10").text("");
                    $("#txtS10").val("");
                    $("#txtS10").attr("disabled", true);
                }

                if (this.SizeName11 != "") {
                    $("#lblS11").text(this.SizeName11);
                    $("#txtS11").val(this.SizeQty11);
                }
                else {
                    $("#lblS11").text("");
                    $("#txtS11").val("");
                    $("#txtS11").attr("disabled", true);
                }

                if (this.SizeName12 != "") {
                    $("#lblS12").text(this.SizeName12);
                    $("#txtS12").val(this.SizeQty12);
                }
                else {
                    $("#lblS12").text("");
                    $("#txtS12").val("");
                    $("#txtS12").attr("disabled", true);
                }


                if (this.SizeName13 != "") {
                    $("#lblS13").text(this.SizeName13);
                    $("#txtS13").val(this.SizeQty13);
                }
                else {
                    $("#lblS13").text("");
                    $("#txtS13").val("");
                    $("#txtS13").attr("disabled", true);
                }

                if (this.SizeName14 != "") {
                    $("#lblS14").text(this.SizeName14);
                    $("#txtS14").val(this.SizeQty14);
                }
                else {
                    $("#lblS14").text("");
                    $("#txtS14").val("");
                    $("#txtS14").attr("disabled", true);
                }

                if (this.SizeName15 != "") {
                    $("#lblS15").text(this.SizeName15);
                    $("#txtS15").val(this.SizeQty15);
                }
                else {
                    $("#lblS15").text("");
                    $("#txtS15").val("");
                    $("#txtS15").attr("disabled", true);
                }


            });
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

function DeleteSigned(Rowno) {

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    var EDpNo = $("#TxtBreakEDPNo").val();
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
            var currEdp = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRow, 'EDP_NUMBER_BREAKUP');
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

    if ($('#BTNUpdate').val() != 'Add' && CopyFlag != 1) {
        if (OldTYPE != NewTYPE) {
            if (OldTYPE == 'SET' && NewTYPE == 'PCS') {
                ExistedGrpNo = $('#GrdMainOrderBreakup').jqGrid('getCell', RowNo, 'Group_Num');
            }
        }
    }

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    var ActSet = $("#HActSetVal").val();
    var CurrSet = $("#TxtSetValue").val();
    var ArrEDp = $("#TxtBreakEDPNo").val() + ",";
    var j = 0;
    var ArrCount = 0;
    if (idDetails.length > 0) {
        for (j = 0; j < idDetails.length; j++) {
            var EDPNo = $("#TxtBreakEDPNo").val();

            if (ArrEDp.indexOf($('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER_BREAKUP') + ',') == -1 || ExistedGrpNo != '') {

                if (CopyFlag != 1) {
                    ConverGropNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER_BREAKUP');
                    NewTYPE = $('#DDL_Type').find('option:selected').text();
                    // if (NewTYPE == 'SET') {
                    NewQty = $("#TxtQty").val();
                    //}
                    //else {
                    //    NewQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
                    //}
                }
                else {
                    NewTYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TYPE');
                    NewQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
                }

                GridJdata[ArrCount] = {

                    "EDP_NUMBER": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER')
                    , "QUANTITY": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'QUANTITY')
                    , "EDP_NUMBER_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER_BREAKUP')
                    , "GROUP_NM_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'GROUP_NM_BREAKUP')
                    , "PONUMBER_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PONUMBER_BREAKUP')
                    , "QUANTITY_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'QUANTITY_BREAKUP')
                    , "EX_FACTORY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EX_FACTORY_DATE')
                    , "EX_COUNTRY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EX_COUNTRY_DATE')
                    , "BO_DELIVERY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'BO_DELIVERY_DATE')
                    , "MODE_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'MODE_BREAKUP')
                    , "SHIPPED_STATUS": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'SHIPPED_STATUS')
                    , "AVG_RATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'AVG_RATE')

                    , "s1": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's1')
                    , "s2": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's2')
                    , "s3": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's3')
                    , "s4": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's4')
                    , "s5": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's5')
                    , "s6": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's6')
                    , "s7": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's7')
                    , "s8": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's8')
                    , "s9": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's9')
                    , "s10": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's10')
                    , "s11": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's11')
                    , "s12": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's12')
                    , "s13": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's13')
                    , "s14": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's14')
                    , "s15": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's15')

                    , "group": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'group')
                    , "breakNo": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'breakNo')
                    , "CompCode": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'CompCode')
                    , "STATUS": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'STATUS')
                    , "BoBreak_ID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'BoBreak_ID')
                    , "po_Date": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'po_Date')
                    , "PO_Type": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PO_Type')

                    , "RowColor": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RowColor')
                    , "Country": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Country')
                    , "size_type": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'size_type')
                }
                ArrCount += 1;
            }
        }
    }

    var Reccount = 0;
    if ($('#BTNUpdate').val() != 'Add' && CopyFlag != 1 && ExistedGrpNo != '') {
        var mydata = GridJdata;
    }
    else {
        var mydata = AddNewData(j, GridJdata, CopyFlag);
    }

    mydata = sortResults(mydata, 'EDP_NUMBER_BREAKUP', true);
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
    //$("#GrdMainOrderBreakup").jqGrid('sortby', 'EDP_NUMBER_BREAKUP', 'asc');
    //$("#GrdMainOrderBreakup")[0].refreshIndex();
    // $('#GrdMainOrderBreakup').jqGrid().sortGrid('EDP_NUMBER_BREAKUP', true);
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
    var Count = 1;

    var GroupNum = "";
    var EdpNO = $("#TxtBreakEDPNo").val();

    //if ($('#BTNUpdate').val() != 'Add' && CopyFlag != 1) {
    //    Count = 1;
    //}
    var RowNo = $("#HSelectedRow").val();

    //if ($('#BTNUpdate').val() == 'Add' || CopyFlag == 1) {
    //    EdpNO = GetMaxEDpFromGrid();
    //}

    //if (OldTYPE != NewTYPE && NewTYPE == 'SET') {
    //    EdpNO = parseInt(EdpNO.replace(($("#LblKey_number").text() + "-"), "0"));
    //}

    var MAxEDP = "";
    for (var k = 0; k < Count; k++) {

        MAxEDP = EdpNO;

        //if (k == 0) {
        //    //ChkEDPNO(EdpNO);
        //    if (EdpNO != GetMaxEDpFromGrid()) {
        //        EdpNO = GetMaxEDpFromGrid();
        //        //  EdpNO = parseInt(EdpNO) + 1;
        //    }
        //    GroupNum = MAxEDP;
        //}

        var RowColor = ($('#DDL_Status').find('option:selected').text() == 'Cancelled' ? '3' : 1);

        GridJdata[MaxRow] = {

            "EDP_NUMBER": $("#lblEdpNo").text()
            , "QUANTITY": $("#TxtorderQty").val()
            , "EDP_NUMBER_BREAKUP": MAxEDP
            , "GROUP_NM_BREAKUP": MAxEDP
            , "PONUMBER_BREAKUP": $('#TxtPO_No').val()
            , "QUANTITY_BREAKUP": $('#TxtQty').val()
            , "EX_FACTORY_DATE": $("#TxtExFactoryDate").val()
            , "EX_COUNTRY_DATE": $("#TxtBuyerDelDate").val()
            , "BO_DELIVERY_DATE": $("#TxtBuyerDelDate").val()
            , "MODE_BREAKUP": ($('#DDL_FirstMode').find('option:selected').text() == '-Select-' ? ' ' : $('#DDL_FirstMode').find('option:selected').text())
            , "STATUS": ((CopyFlag == 1 && $("#DDL_Status").find('option:selected').text() != "Projected") ? 'Un Shipped' : $("#DDL_Status").find('option:selected').text())
            , "AVG_RATE": $("#TxtOrderPrice").val()
            , "s1": $("#txtS1").val()
            , "s2": $("#txtS2").val()
            , "s3": $("#txtS3").val()
            , "s4": $("#txtS4").val()
            , "s5": $("#txtS5").val()
            , "s6": $("#txtS6").val()
            , "s7": $("#txtS7").val()
            , "s8": $("#txtS8").val()
            , "s9": $("#txtS9").val()
            , "s10": $("#txtS10").val()
            , "s11": $("#txtS11").val()
            , "s12": $("#txtS12").val()
            , "s13": $("#txtS13").val()
            , "s14": $("#txtS14").val()
            , "s15": $("#txtS15").val()

            , "group": 'NO'
            , "breakNo": 0
            , "CompCode": $("#HCompcode").val()
            , "BoBreak_ID": $("#BoBreak_ID").val()
            , "RowColor": (CopyFlag == 1 ? 0 : RowColor)
            , "PO_Type": ($('#DDLPOType').find('option:selected').text() == '-Select-' ? ' ' : $('#DDLPOType').find('option:selected').text())
            , "po_Date": ($('#TxtPO_Date').val() == '' ? '' : $('#TxtPO_Date').val())
            , "Country": ($('#DDL_Country').find('option:selected').text() == '-Select-' ? '0' : $('#DDL_Country').find('option:selected').val()) 
            , "size_type": $("#lblsize_type").text()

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
    var CFQty = $("#TxtFQty");
    var CProdPremises = $("#DDL_Premises");
    var CStatus = $("#DDL_Status");
    var CSetValue = $("#TxtSetValue");
    var po_Date = $("#TxtPO_Date");
    var PO_No = $("#TxtPO_No");

    var DDL_DelTerms = $("#DDL_DelTerms");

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

    if (CExfactory.val() == "") {
        alert("Please Enter ExFactory Date.");
        CExfactory.focus();
        CExfactory.addClass('Error');
        return false;
    }
    else {
        CExfactory.removeClass('Error');
    }

    if (po_Date.val() == "" && PO_No.val() != "") {
        alert("Please Enter PO Date.");
        po_Date.focus();
        po_Date.addClass('Error');
        return false;
    }
    else {
        po_Date.removeClass('Error');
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
    $("#BoBreak_ID").val('0');
    // $("#TxtExtra").val('');
    // $("#DDL_Store").val(0).find('option:selected');
    // $("#DDLPriceType").val(2).find('option:selected');
    // $("#DDL_Type").val(0).find('option:selected');
    $("#TxtBuyerDelDate").val('');
    //$("#TxtCostRef").val('');
    //$("#TxtPShippedQty").val('');
    $("#TxtExFactoryDate").val('');
    $("#TxtQty").val('');
    $("#TxtOrderPrice").val('');
    $("#TxtExCountryDate").val('');
    //$("#TxtPCDDate").val('');
    //$("#TxtFQty").val('');
    // $("#DDL_FirstMode").val(0).find('option:selected');
    //$("#DDL_Premises").val(0).find('option:selected');

    var STATUS = $("#HSTATUS").val();
    $("#DDL_Status").val(STATUS).find('option:selected');

    var FIRST_MODE = $("#HFIRST_MODE").val();
    $("#DDL_FirstMode option").filter(function () {
        return this.text.toString().toUpperCase().trim() == FIRST_MODE.toString().toUpperCase().trim();
    }).attr('selected', true);

    var ord_rate = $("#Hord_rate").val();
    $("#TxtOrderPrice").val(ord_rate);

    // $("#DDL_PMode").val(0).find('option:selected');
    // var Del_term = $("#HDel_term").val();

    // $("#DDL_DelTerms  option").filter(function () {
    //   return this.text == Del_term;
    // }).attr('selected', true);

    // $("#DDL_DelTerms").val(0).find('option:selected');
    $("#DDLPOType").val(0).find('option:selected');

    $('#TxtPO_Date').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $("#TxtPO_Date").prop('disabled', false);

    $("#txtS1").val(0);
    $("#txtS2").val(0);
    $("#txtS3").val(0);
    $("#txtS4").val(0);
    $("#txtS5").val(0);
    $("#txtS6").val(0);
    $("#txtS7").val(0);
    $("#txtS8").val(0);
    $("#txtS9").val(0);
    $("#txtS10").val(0);
    $("#txtS11").val(0);
    $("#txtS12").val(0);
    $("#txtS13").val(0);
    $("#txtS14").val(0);
    $("#txtS15").val(0);

    CheckAvailableQty1();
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
            var CurrEDpNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER_BREAKUP');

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

    var TotorderQty = parseFloat($("#TxtorderQty").val());
    // var CurrQty = ($("#TxtQty").val() == '' ? '0' : $("#TxtQty").val());
    $("#TxtQty").val((parseFloat(TotorderQty) - parseFloat(TotQty)) < 0 ? 0 : (parseFloat(TotorderQty) - parseFloat(TotQty)));
    // return parseFloat(TotQty) + parseFloat(CurrQty);
}

function GetMaxEDpFromGrid() {

    var MaxEDP = 0;
    var CurEDP = 0;
    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrEDpNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER_BREAKUP');
        CurEDP = CurrEDpNo.replace(($("#lblEdpNo").text() + '-'), 0);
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
        data: { EDPNO: JSON.stringify($("#lblEdpNo").text()), MaxEDP: JSON.stringify(MaxEDP) },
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
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Grddata:" + JSON.stringify(Grddata) + ",CompCode:" + JSON.stringify(CompCode) + ",Key_number:" + JSON.stringify(Key_number) +
             ",Username:" + JSON.stringify(Username) + ",Compname:" + JSON.stringify(Compname) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            alert('Record Saved successfully ! ');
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
                "EDP_NUMBER": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER')
                , "QUANTITY": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'QUANTITY')
                , "EDP_NUMBER_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER_BREAKUP')
                , "GROUP_NM_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'GROUP_NM_BREAKUP')
                , "PONUMBER_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PONUMBER_BREAKUP')
                , "QUANTITY_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'QUANTITY_BREAKUP')
                , "EX_FACTORY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EX_FACTORY_DATE')
                , "EX_COUNTRY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EX_COUNTRY_DATE')
                , "BO_DELIVERY_DATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'BO_DELIVERY_DATE')
                , "MODE_BREAKUP": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'MODE_BREAKUP')
                , "SHIPPED_STATUS": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'SHIPPED_STATUS')
                , "AVG_RATE": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'AVG_RATE')

                , "s1": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's1')
                , "s2": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's2')
                , "s3": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's3')
                , "s4": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's4')
                , "s5": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's5')
                , "s6": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's6')
                , "s7": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's7')
                , "s8": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's8')
                , "s9": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's9')
                , "s10": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's10')
                , "s11": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's11')
                , "s12": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's12')
                , "s13": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's13')
                , "s14": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's14')
                , "s15": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 's15')

                , "group": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'group')
                , "breakNo": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'breakNo')
                , "CompCode": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'CompCode')
                , "STATUS": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'STATUS')
                , "BoBreak_ID": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'BoBreak_ID')
                , "po_Date": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'po_Date')
                , "PO_Type": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'PO_Type')
                , "RowColor": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RowColor')
                , "Country": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Country')
                , "size_type": $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'size_type')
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
        MAxEDP = $("#lblEdpNo").text() + "-0" + EdpNO;
    else
        MAxEDP = $("#lblEdpNo").text() + "-" + EdpNO;

    $("#TxtBreakEDPNo").val(MAxEDP);
    $("#HBreakgroupNm").val(MAxEDP);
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

    var S1Qty = ($("#txtS1").val() == "" ? "0" : $("#txtS1").val());
    var S2Qty = ($("#txtS2").val() == "" ? "0" : $("#txtS2").val());
    var S3Qty = ($("#txtS3").val() == "" ? "0" : $("#txtS3").val());
    var S4Qty = ($("#txtS4").val() == "" ? "0" : $("#txtS4").val());
    var S5Qty = ($("#txtS5").val() == "" ? "0" : $("#txtS5").val());
    var S6Qty = ($("#txtS6").val() == "" ? "0" : $("#txtS6").val());
    var S7Qty = ($("#txtS7").val() == "" ? "0" : $("#txtS7").val());
    var S8Qty = ($("#txtS8").val() == "" ? "0" : $("#txtS8").val());
    var S9Qty = ($("#txtS9").val() == "" ? "0" : $("#txtS9").val());
    var S10Qty = ($("#txtS10").val() == "" ? "0" : $("#txtS10").val());
    var S11Qty = ($("#txtS11").val() == "" ? "0" : $("#txtS11").val());
    var S12Qty = ($("#txtS12").val() == "" ? "0" : $("#txtS12").val());
    var S13Qty = ($("#txtS13").val() == "" ? "0" : $("#txtS13").val());
    var S14Qty = ($("#txtS14").val() == "" ? "0" : $("#txtS14").val());
    var S15Qty = ($("#txtS15").val() == "" ? "0" : $("#txtS15").val());

    var Qty = ($("#TxtQty").val() == "" ? "0" : $("#TxtQty").val());

    if (parseInt(Qty) != (parseInt(S1Qty) + parseInt(S2Qty) + parseInt(S3Qty) + parseInt(S4Qty) + parseInt(S5Qty) + parseInt(S6Qty) + parseInt(S7Qty) +
        parseInt(S8Qty) + parseInt(S9Qty) + parseInt(S10Qty) + parseInt(S11Qty) + parseInt(S12Qty) + parseInt(S13Qty) + parseInt(S14Qty) + parseInt(S15Qty))
        ) {
        return false;
    }
    return true;
    //var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    //var CheckGrpNM = "";
    //var TotQty = 0;

    //var CurrRow = $("#HSelectedRow").val();
    //var OldGroupNm = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRow, 'Group_Num');
    //var OldTYPE = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRow, 'TYPE');
    //var NewTYPE = $('#DDL_Type').find('option:selected').text();

    //if (idDetails.length > 0) {

    //    var Allgrpnm = "";
    //    for (var j = 0; j < idDetails.length; j++) {
    //        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'RowColor');
    //        var CurrEDpNo = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'EDP_NUMBER_BREAKUP');
    //        var GridGroupNm = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Group_Num');
    //        var SameGrpmNm = $("#HgroupNm").val();

    //        if (RowColor != 2 && (CurrRow != idDetails[j] || NewTYPE == '-Select-')) {

    //            if (OldTYPE == 'SET' && NewTYPE == 'PCS' || NewTYPE == '-Select-') {
    //                if (($('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TYPE') == 'PCS')
    //                    || (($('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'TYPE') == 'SET') && NewTYPE == '-Select-')) {

    //                    if ((Allgrpnm.indexOf(GridGroupNm + ',') == -1 && SameGrpmNm != GridGroupNm)) {
    //                        var CurrQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
    //                        TotQty += parseFloat(CurrQty);
    //                        CheckGrpNM = GridGroupNm;
    //                        Allgrpnm += GridGroupNm + ',';
    //                    }

    //                }
    //            }
    //            else if ((Allgrpnm.indexOf(GridGroupNm + ',') == -1 && SameGrpmNm != GridGroupNm)) {
    //                var CurrQty = $('#GrdMainOrderBreakup').jqGrid('getCell', idDetails[j], 'Qty');
    //                TotQty += parseFloat(CurrQty);
    //                CheckGrpNM = GridGroupNm;
    //                Allgrpnm += GridGroupNm + ',';
    //            }

    //        }

    //    }
    //}
    //var CurrQty = 0;
    //if (OldTYPE == 'SET' && NewTYPE == 'PCS') {
    //    CurrQty = ($("#TxtQty").val() == '' ? '0' : $("#TxtQty").val()) * OldSetCount;
    //}
    //else
    //    CurrQty = $("#TxtQty").val() == '' ? '0' : $("#TxtQty").val();

    //return parseFloat(TotQty) + parseFloat(CurrQty);

}

function ReplicatePermises(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var PREMISES = $('#GrdMainOrderBreakup').jqGrid('getCell', 1, 'PREMISES');

    var idDetails = jQuery("#GrdMainOrderBreakup").getDataIDs();
    for (var j = 1; j < idDetails.length; j++) {
        var CurrRowId = idDetails[j];
        var RowColor = $('#GrdMainOrderBreakup').jqGrid('getCell', CurrRowId, 'RowColor');
        if (RowColor != '3') {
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
        if (RowColor != '3') {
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
        if (RowColor != '3') {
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
        if (RowColor != '3') {
            $('#GrdMainOrderBreakup').jqGrid('setCell', CurrRowId, 'ord_rate', ord_rate);
        }
    }

}