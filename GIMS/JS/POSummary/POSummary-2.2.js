var URL = "POSummary.aspx";
$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });
    $(document).delegate("#DDLPremises", "igcomboselectionchanged", function (evt, ui) {
        BindCommonDDL("DDLVendor", 5, 200, 300, false);
        BindCommonDDL("DDLBuyer", 1, 200, 300, false);
        //BindCommonDDL("DDLStyle", 2, 200, 300, false);
        //BindCommonDDL("DDLKey_Number", 4, 200, 300, false);
        //BindCommonDDL("DDLItem", 6, 200, 300, false);
        //BindCommonDDL("DDLItemType", 7, 200, 300, false);

    });
    $(document).delegate("#DDLVendor", "igcomboselectionchanged", function (evt, ui) {
        BindCommonDDL("DDLBuyer", 1, 200, 300, false);
        //BindCommonDDL("DDLItem", 6, 200, 300, false);
        //BindCommonDDL("DDLItemType", 7, 200, 300, false);
    });
    $(document).delegate("#DDLBuyer", "igcomboselectionchanged", function (evt, ui) {
        BindCommonDDL("DDLStyle", 2, 200, 300, true);
        BindCommonDDL("DDLKey_Number", 4, 120, 300, false);
        BindCommonDDL("DDLItem", 6, 200, 300, false);
        BindCommonDDL("DDLItemType", 7, 200, 300, false);
    });
    $(document).delegate("#DDLStyle", "igcomboselectionchanged", function (evt, ui) {
        BindCommonDDL("DDLKey_Number", 4, 120, 300, false);
        BindCommonDDL("DDLAccessory", 6, 200, 300, true);
        BindCommonDDL("DDLType", 7, 200, 300, false);
    });
    $(document).delegate("#DDLKey_Number", "igcomboselectionchanged", function (evt, ui) {
        BindCommonDDL("DDLItem", 6, 200, 300, false);
        BindCommonDDL("DDLItemType", 7, 200, 300, false);
    });
    $("#DDLItem").change(function () {
        $(this).prop('title', $(this).find('option:selected').text());
        BindCommonDDL("DDLItemType", 7, 200, 300, false);
    });
    $("#DDLItemType").change(function () {
        $(this).prop('title', $(this).find('option:selected').text());
    });
    $("#ImgPrint").click(function () {
        printDiv('DvReportPrint');

    });
    $("#txFromDate").change(function () {

        BindCommonDDL("DDLPremises", 3, 200, 300, false);
        BindCommonDDL("DDLBuyer", 1, 200, 300, false);
        BindCommonDDL("DDLStyle", 2, 200, 300, false);

        BindCommonDDL("DDLKey_Number", 4, 200, 300, false);
        BindCommonDDL("DDLVendor", 5, 200, 300, false);
        BindCommonDDL("DDLItem", 6, 200, 300, false);
        BindCommonDDL("DDLItemType", 7, 200, 300, false);
    });
    $("#txTODate").change(function () {
        BindCommonDDL("DDLPremises", 3, 200, 300, false);
        BindCommonDDL("DDLBuyer", 1, 200, 300, false);
        BindCommonDDL("DDLStyle", 2, 200, 300, false);

        BindCommonDDL("DDLKey_Number", 4, 200, 300, false);
        BindCommonDDL("DDLVendor", 5, 200, 300, false);
        BindCommonDDL("DDLItem", 6, 200, 300, false);
        BindCommonDDL("DDLItemType", 7, 200, 300, false);
    });
    $("#btnSearchStyle").click(function () {
        var rowId = $("input[name='SelectStyle']:checked").val();
        var style = $('#JqGridStyleWise').jqGrid("getCell", rowId, 'StyleNO');
        $("#HStyle").val(style);
        BindReport(0);
    })
    $('#BtnExecute').click(function () {
        var Buyer = 0;
        Buyer = GetAllSelectedValue('DDLBuyer');
        if (typeof Buyer === 'undefined' || Buyer === null) {
            Buyer = 0;
        }
        var Style = GetAllSelectedValue('DDLStyle');
        if (typeof Style === 'undefined' || Style === null) {
            Style = 0;
        }

        var Key_Number = GetAllSelectedValue('DDLKey_Number');
        if (typeof Key_Number === 'undefined' || Key_Number === null) {
            Key_Number = 0;
        }
        if (Key_Number == 0)
            Key_Number = $("#DDLKey_Number").val();
        //  $("#dropdownlistWrapperdvKeyNumber input").val(Key_NUmber);

        BindReport(0, Buyer, Style, Key_Number,0);
        $('#TrAdvanceFilter').hide(1000);
    });
    $('#BtnAdvancefilter').click(function () {

        if ($('#TrAdvanceFilter').is(':visible'))
            $('#TrAdvanceFilter').hide(1000);
        else
            $('#TrAdvanceFilter').show(1000);
    });
    $('#ChkEnableDelDate').change(function () {
        if ($(this).prop('checked')) {
            $('#TxtBuyerFromDelDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");
            $('#TxtBuyerToDelDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");

            $('#TxtBuyerFromDelDate').prop('disabled', false);
            $('#TxtBuyerToDelDate').prop('disabled', false);

        }
        else {
            $('#TxtBuyerFromDelDate').prop('disabled', true);
            $('#TxtBuyerToDelDate').prop('disabled', true);
            $('#TxtBuyerToDelDate').val('');
            $('#TxtBuyerFromDelDate').val('');
        }
    });
    $('#TxtBuyerFromDelDate').change(function () {
        $('#TxtBuyerToDelDate').val($(this).val());
    });
    $('#ChkEnablePODate').change(function () {
        if ($(this).prop('checked')) {
            $('#txtPOFromDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");

            $('#txtPOToDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");

            $('#txtPOFromDate').prop('disabled', false);
            $('#txtPOToDate').prop('disabled', false);

        }
        else {
            $('#txtPOFromDate').prop('disabled', true);
            $('#txtPOToDate').prop('disabled', true);
            $('#txtPOFromDate').val('');
            $('#txtPOToDate').val('');
        }
    });
    $('#txtPOFromDate').change(function () {
        BindCommonDDL("DDLPoEnterBy", 13, 200, 300, false);
       // $('#txtPOToDate').val($(this).val());
    });
    $('#ChkEnablePONO').change(function () {
        if ($(this).prop('checked')) {

            $('#txtPONOFrom').prop('disabled', false);
            $('#txtPONOTo').prop('disabled', false);
        }
        else {
            $('#txtPONOFrom').prop('disabled', true);
            $('#txtPONOTo').prop('disabled', true);
            $('#txtPONOFrom').val('');
            $('#txtPONOTo').val('');
        }
    });
    $('#txtPONOFrom').keyup(function () {
        $('#txtPONOTo').val($(this).val());
    });
    $('#ChkEnableExpectedDate').change(function () {
        if ($(this).prop('checked')) {

            $('#txtExpectedFromDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");

            $('#txtExpectedToDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");

            $('#txtExpectedFromDate').prop('disabled', false);
            $('#txtExpectedToDate').prop('disabled', false);
        }
        else {
            $('#txtExpectedFromDate').prop('disabled', true);
            $('#txtExpectedToDate').prop('disabled', true);
            $('#txtExpectedFromDate').val('');
            $('#txtExpectedToDate').val('');
        }
    });
    $('#txtExpectedFromDate').change(function () {
        $('#txtExpectedToDate').val($(this).val());
    });
    $('input').bind("paste", function (e) {
        $(this).trigger('keyup');
    });
    $("#TxtglobalSearch").show();
});
function OnLoadCallMethod(Compcode, UnitName) {

    $('#TxtBuyerFromDelDate').datepicker({
        dateFormat: 'dd-M-yy'
    });

    $('#TxtBuyerToDelDate').datepicker({
        dateFormat: 'dd-M-yy'
    });
    $('#txTODate').datepicker({
        dateFormat: 'dd-M-yy'
    });
    $('#ChkEnablePODate').prop('checked', true);

    $('#txtPOFromDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "-2");

    $('#txtPOToDate').datepicker({
        dateFormat: 'dd-M-yy'
    }).datepicker("setDate", "0");

    $("#HCompcode").val(Compcode);

    $("#DDLStyle").igCombo({ dataSource: null, textKey: "DataValue", valueKey: "DataID", width: 150, height: 28, });
    $("#DDLKey_Number").igCombo({ dataSource: null, textKey: "DataValue", valueKey: "DataID", allowCustomValue: true, width: 150, height: 28, });


    BindCommonDDL("DDLPremises", 3, 150, 300, true);
   
    BindCommonDDL("DDLBuyer", 1, 200, 300, false);
    BindCommonDDL("DDLAccessory", 6, 200, 300, true);
    BindCommonDDL("DDLType", 7, 200, 300, false);
    BindCommonDDL("DDLSize", 8, 200, 300, false);
    BindCommonDDL("DDLColour", 9, 200, 300, false);
    BindCommonDDL("DDLProcess", 10, 200, 300, false);
    BindCommonDDL("DDLSamplingMerchant", 11, 200, 300, false);
    BindCommonDDL("DDLProdMerchant", 12, 200, 300, false);
    $("#DDLPremises").igCombo('value', Compcode);
    BindCommonDDL("DDLVendor", 5, 200, 300, false);
    BindCommonDDL("DDLPoEnterBy", 13, 200, 300, false);
    BindSeason();

    BindReport(Compcode, 0, 0, 0,0);
}
function BindCommonDDL(ctrl, Bind, _Width, _DropdownWidth, _checkbox) {

    var FromDate = $("#txtPOFromDate").val();
    var ToDate = $("#txtPOToDate").val();
    var Compcode = $("#HCompcode").val();
    if (Bind > 3)
        Compcode = GetAllSelectedValue('DDLPremises');

    if (typeof Compcode === 'undefined' || Compcode === null) {
        Compcode = $("#HCompcode").val();
    }

    var Buyer = 0;
    Buyer = GetAllSelectedValue('DDLBuyer');
    if (typeof Buyer === 'undefined' || Buyer === null) {
        Buyer = 0;
    }

    var Style = 0;
    Style = GetAllSelectedValue('DDLStyle');

    if (typeof Style === 'undefined' || Style === null) {
        Style = 0;
    }

    var Key_Number = "";
    Key_Number = GetAllSelectedValue('DDLKey_Number');

    if (typeof Key_Number === 'undefined' || Key_Number === null) {
        Key_Number = 0;
    }
    var vendor = 0;
    if (Bind > 4)
        vendor = GetAllSelectedValue('DDLVendor');

    if (typeof vendor === 'undefined' || vendor === null) {
        vendor = 0;
    }
    var Item = 0;
    var ItemType = 0;
    var Status = 0;

    var chkmulti = "";
    if (_checkbox == false)
        chkmulti = "style = 'display:none'";

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",

        contentType: "application/json; charset=utf-8",
        data: { Bind: JSON.stringify(Bind), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Compcode: JSON.stringify(Compcode), Key_Number: JSON.stringify(Key_Number), vendor: JSON.stringify(vendor), Item: JSON.stringify(Item), ItemType: JSON.stringify(ItemType), Status: JSON.stringify(Status) },
        dataType: "json",
        async: false,
        success: function (response) {
            var data = response.d;

            $("#" + ctrl).igCombo({
                dataSource: data,
                width: _Width,
                height: 28,
                dropDownWidth: _DropdownWidth,
                dropDownHeight: 600,
                textKey: "DataValue",
                valueKey: "DataID",
                virtualization: false,
                allowCustomValue: true,
                autoComplete: true,
                headerTemplate: "<div class='dropDownHeaderFooter' " + chkmulti + "><label style='font-weight: bold;'><input type='checkbox'  onchange='CheckedAllItems(this,\"" + ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "<div>${DataValue}</div>",
                placeHolder: "Please select a Item",
                filterExprUrlKey: 'contains',
                highlightMatchesMode: "contains",
                filteringCondition: "contains",
                //autoSelectFirstMatch: false,
                multiSelection: {
                    enabled: _checkbox,
                    showCheckboxes: _checkbox,
                }, locale: {
                    noMatchFoundText: "No match found",
                    // placeHolder: "Please select a Item"
                }

            });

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
        async: false,
        success: function (response) {
         
            var data = response.d;

            $("#dvSeason").igCombo({
                dataSource: data,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "DataValue",
                valueKey: "DataID",
                virtualization: false,
                allowCustomValue: true,
                autoComplete: true,
                placeHolder: "Please select a Item",
                filterExprUrlKey: 'contains',
                highlightMatchesMode: "contains",
                filteringCondition: "contains",
                //autoSelectFirstMatch: false,
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                }, locale: {
                    noMatchFoundText: "No match found",
                    // placeHolder: "Please select a Item"
                }

            });

            //$("#dvSeason").jqxComboBox({
            //    selectedIndex: -1, source: sou, dropDownWidth: 200, displayMember: "DataValue", valueMember: "DataID"
            //    , width: 100, height: 25, placeHolder: 'Season ...', searchMode: 'containsignorecase', autoComplete: true
            //});
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReport(Compcode, Buyer, Style, Key_Number,Export) {


    var Fromdate = $("#txtPOFromDate").val();
    var ToDate = $("#txtPOToDate").val();

    var Dateas = "Date as on : " + Fromdate + ' ' + 'To' + ' ' + ToDate;
    if (Key_Number != "")
        Dateas = "";
    var Compcode = GetAllSelectedValue('DDLPremises');
    if (Compcode == 0)
        Compcode = $("#HCompcode").val();

    var vendor = GetAllSelectedValue('DDLVendor');
    if (typeof vendor === 'undefined' || vendor === null) {
        vendor = 0;
    }


    var PurchaseType = $("[name='PurchaseType']:checked").val();

    var BuyerFromDelDate = $('#TxtBuyerFromDelDate').val();
    var BuyerToDelDate = $('#TxtBuyerToDelDate').val();

    var SamplingMerchant = GetAllSelectedValue('DDLSamplingMerchant');
    if (typeof SamplingMerchant === 'undefined' || SamplingMerchant === null) {
        SamplingMerchant = 0;
    }
    var ProdMerchant = GetAllSelectedValue('DDLProdMerchant');
    if (typeof ProdMerchant === 'undefined' || ProdMerchant === null) {
        ProdMerchant = 0;
    }
    var Accessory = GetAllSelectedValue('DDLAccessory');
    if (typeof Accessory === 'undefined' || Accessory === null) {
        Accessory = 0;
    }
    var Type = GetAllSelectedValue('DDLType');
    if (typeof Type === 'undefined' || Type === null) {
        Type = 0;
    }
    var Size = GetAllSelectedValue('DDLSize');
    if (typeof Size === 'undefined' || Size === null) {
        Size = 0;
    }
    var Colour = GetAllSelectedValue('DDLColour');
    if (typeof Colour === 'undefined' || Colour === null) {
        Colour = 0;
    }
    var Process = GetAllSelectedValue('DDLProcess');
    if (typeof Process === 'undefined' || Process === null) {
        Process = 0;
    }

    var PoEnterBy = GetAllSelectedValue('DDLPoEnterBy');
    if (typeof PoEnterBy === 'undefined' || PoEnterBy === null) {
        PoEnterBy = 0;
    }

    var Sorting = $("[name='rdSorting']:checked").val();
    var OrderType = $("[name='OrderType']:checked").val();
    var PONOFrom = $('#txtPONOFrom').val();
    var PONOTo = $('#txtPONOTo').val();
    var ExpectedFromDate = $('#txtExpectedFromDate').val();
    var ExpectedToDate = $('#txtExpectedToDate').val();
    var Status = $("[name='RdStatus']:checked").val();
    var Season = GetAllSelectedValue('dvSeason');
    if (typeof Season === 'undefined' || Season === null) {
        Season = "";
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            Fromdate: JSON.stringify(Fromdate), ToDate: JSON.stringify(ToDate), Buyer: JSON.stringify(Buyer),
            Style: JSON.stringify(Style), Compcode: JSON.stringify(Compcode), Key_Number: JSON.stringify(Key_Number),
            vendor: JSON.stringify(vendor),
            Status: JSON.stringify(Status), PurchaseStatus: JSON.stringify(PurchaseType),
            BuyerFromDelDate: JSON.stringify(BuyerFromDelDate),
            BuyerToDelDate: JSON.stringify(BuyerToDelDate),
            SamplingMerchant: JSON.stringify(SamplingMerchant),
            ProdMerchant: JSON.stringify(ProdMerchant),
            Accessory: JSON.stringify(Accessory),
            Type: JSON.stringify(Type),
            Size: JSON.stringify(Size),
            Colour: JSON.stringify(Colour),
            Process: JSON.stringify(Process),
            Sorting: JSON.stringify(Sorting),
            OrderType: JSON.stringify(OrderType),
            PONOFrom: JSON.stringify(PONOFrom),
            PONOTo: JSON.stringify(PONOTo),
            ExpectedFromDate: JSON.stringify(ExpectedFromDate),
            ExpectedToDate: JSON.stringify(ExpectedToDate),
            Season: JSON.stringify(Season),
            Export: JSON.stringify(Export),
            PoEnterBy: JSON.stringify(PoEnterBy)
        },
        dataType: "json",
        success: function (response) {
            var strRows1 = "";
            var strRows2 = "";
            var strRows3 = "";
            var Count = 1;

            strRows1 = " <table id='TblPoSummary' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; width: 1150px;'>";
            strRows1 += "  <thead>";
            strRows1 += " <tr>";
            strRows1 += "      <th align='left' style='font-weight: bold;font-size:15px;border-right:none'colspan=9>PO Status Summary</th>";
            strRows1 += "      <th align='right' style='font-weight: bold;font-size:12px;border-left:none'colspan=7>" + Dateas + "</th>";

            strRows1 += "   </tr>";


            strRows1 += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>S.No</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>PO NO</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>PI NO</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>BUYER</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>STYLE NO</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold; white-space: nowrap'>GRMNT DEL<br /> DT</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>UNIT</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>REQ.NO</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>VENDOR NAME</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>ITEM</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>RATE</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>ORDER QTY</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>RECV. QTY</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>BAL.</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold; white-space: nowrap'>PARTY DELDT<br />Start/End </th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold;'>STATUS</th>";
            strRows1 += "      <th align='left' valign='top' style='font-weight: bold'>REMARKS</th>";
            strRows1 += "   </tr>";

            strRows1 += "  </thead>";
            strRows1 += "<tbody>";

            $.each(response.d, function () {


                strRows1 += "<tr style='border-bottom: solid 1px Gray;'>";
                strRows1 += "<td align='center' valign='middle' style='font-weight:normal; '>" + Count + "";
                strRows1 += "  <input type='hidden' id='HUOM-" + Count + "' value=" + this.UOM + ">";
                strRows1 += "  <input type='hidden' id='HAccessory-" + Count + "' value=" + this.Accessory + ">";
                strRows1 += "  <input type='hidden' id='HType-" + Count + "' value=" + this.Type + ">";
                strRows1 += "  <input type='hidden' id='HSize-" + Count + "' value=" + this.Size + ">";
                strRows1 += "  <input type='hidden' id='HColour-" + Count + "' value=" + this.Colour + ">";
                strRows1 += "  <input type='hidden' id='HImport-" + Count + "' value=" + this.Import + ">";
                strRows1 += "  <input type='hidden' id='Hprocess-" + Count + "' value=" + this.process + ">";
                strRows1 += "  <input type='hidden' id='HKeyNumber-" + Count + "' value=" + this.Key_Number + ">";
                strRows1 += "  <input type='hidden' id='HPONumber-" + Count + "' value=" + this.po_no + ">";
                strRows1 += "  <input type='hidden' id='HReq_no-" + Count + "' value=" + this.Req_no + ">";
                strRows1 += "  <input type='hidden' id='HReqNoComp-" + Count + "' value='" + this.ReqNoComp + "'>";
                strRows1 += "   </td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal;white-space: nowrap'>" + this.po_no + "<br/><br/> " + this.Po_date + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal;white-space: nowrap'>" + this.PINo + "<br/><br/> " + this.PIDATE + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal; '>" + this.Buyer + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal;'>" + this.STYLENO + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal;white-space:nowrap '>" + this.GDdate + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal; '>" + this.PREMISES + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal;'> " + this.Req_no + "<br/><br/><span style='white-space:nowrap'>" + this.Req_date + "</span></td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal; '>" + this.Vendor + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal; '>" + this.Item + "</td>";
                strRows1 += "<td align='right' valign='middle' style='font-weight:normal;'>" + this.Rate + "</td>";
                strRows1 += "<td align='right' valign='middle' style='font-weight:normal;'>" + this.ordered_qty + "<br/> " + this.UOM + "</td>";
                strRows1 += "<td align='right' valign='middle' style='font-weight:normal;'>" + this.RecQty + "</td>";
                strRows1 += "<td align='right' valign='middle' style='font-weight:normal; '>" + this.BalQty + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal;white-space:nowrap'>" + this.Del_date + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal; '>" + this.STATUS + "</td>";
                strRows1 += "<td align='left' valign='middle' style='font-weight:normal; '>" + this.Remarks + "</td>";
                strRows1 += " </tr>";
                Count += 1;
            });

            strRows1 += "</tbody>";
            strRows1 += " </table>";

            $("#DvReport").empty();
            $("#DvReportPrint").empty();

            $("#DvReport").append(strRows1);
            $("#DvReportPrint").append(strRows1);

            var html = $("#DvReportPrint").html();

            if (Export == "1") {
                window.open('data:application/vnd.ms-excel,' + escape(html));
            }
            else {
                $('#TblPoSummary').DataTable({
                    "scrollY": "450px",
                    "scrollX": true,
                    "scrollCollapse": true,
                    "paging": false,
                    "bFilter": true,
                    "bInfo": false,
                    "ordering": false,
                    //"sScrollXInner": "98%",
                });
            }

           
            // window.open('data:application/vnd.ms-excel,' + escape(html));

            //table = $('#TblPoSummary').DataTable({
            //    "scrollY": "450px",

            //    "paging": false,
            //    "bFilter": true,
            //    "bInfo": false,
            //    "ordering": false,
            //    "bRetrieve": true,
            //    //"iDisplayLength": -1,
            //    "bPaginate": false,
            //    //"iCookieDuration": 60,
            //    //"bStateSave": false,
            //    // "bAutoWidth": false,                   
            //    //"bScrollAutoCss": true,
            //    //"bProcessing": true,
            //    "bRetrieve": true,
            //    //"bJQueryUI": true,               
            //    //"sDom": '<"H"CTrf>t<"F"lip>',
            //    //"aLengthMenu": [[25, 50, 100, -1], [25, 50, 100, "All"]],                 
            //    //"sScrollXInner": "90%",
            //    //"fnInitComplete": function () {
            //    //    this.css("visibility", "visible");
            //    //}
            //});



        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });


}
function printDiv(elementId) {
    var b = document.getElementById(elementId).innerHTML;
    var returntable = b;
    var a = document.getElementById('printing-css').value;

    window.frames["print_frame"].document.title = "Po Status Summary";
    window.frames["print_frame"].document.body.innerHTML = '<style>' + a + '</style>' + returntable;
    window.frames["print_frame"].window.focus();
    window.frames["print_frame"].window.print();

}
function PODetail(RowO) {

    var KeyNo = $('#HKeyNumber-' + RowO).val();
    var Acc = $('#HAccessory-' + RowO).val();
    var Type = $('#HType-' + RowO).val();
    var Size = $('#HSize-' + RowO).val();
    var Colour = $('#HColour-' + RowO).val();
    var Import = $('#HImport-' + RowO).val();
    var Process = $('#Hprocess-' + RowO).val();
    var UOM = $('#HUOM-' + RowO).val();
    window.open("/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNo + "&MatId=" + Acc + "&Colorid=" + Colour + "&Print=0&Quality=&Type=A&Size=" + Size + "&AccType=" + Type + "&Process=" + Process + "&Import=" + Import + "&Units=" + UOM + "", "popUpWindow", "height=650,width=1300,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;



}
function ReqDetail(RowO) {

    var KeyNo = $('#HKeyNumber-' + RowO).val();
    var Acc = $('#HAccessory-' + RowO).val();
    var Type = $('#HType-' + RowO).val();
    var Size = $('#HSize-' + RowO).val();
    var Colour = $('#HColour-' + RowO).val();
    var Import = $('#HImport-' + RowO).val();
    var Process = $('#Hprocess-' + RowO).val();
    var UOM = $('#HUOM-' + RowO).val();
    var ReqNo = $('#HReq_no-' + RowO).val();
    var ReqCompcode = $('#HReqNoComp-' + RowO).val();



    window.open("/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNo + "&MatId=" + Acc + "&Colorid=" + Colour + "&Print=0&Size=" + Size + "&AccType=" + Type + "&Type=A&Quality=&Process=" + Process + "&Import=" + Import + "&Units=" + UOM + "&Reorder=0&ReqCompcode=" + ReqCompcode + "", "popUpWindow", "height=650,width=1300,left=10,top=10,,scrollbars=yes,menubar=no");

    return false;



}
function GetAllSelectedValue(Dropdown) {
    var SelectedValue = '';
    var items = null;
    try {
        items = $("#" + Dropdown).igCombo('selectedItems');
    }
    catch (err) {
    }

    if (items != null) {
        $.each(items, function (index) {
            SelectedValue += items[index].data.DataID + ',';
        });
    }
    SelectedValue = SelectedValue.replace(/,\s*$/, "");

    if (SelectedValue == "") {
        SelectedValue = "0";
    }

    return SelectedValue;
}
function GetAllSelectedText(Dropdown) {

    var SelectedText = '';
    var items = null;
    try {
        items = $("#" + Dropdown).igCombo('selectedItems');
    }
    catch (err) {
    }
    if (items != null) {
        $.each(items, function (index) {
            SelectedText += items[index].data.DataValue + ',';
        });
    }
    SelectedText = SelectedValue.replace(/,\s*$/, "");

    return SelectedText;
}
function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {
    var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();
    var Key_NUmber = "";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        if ($('#checkboxFormatterStyleMaster-' + CurrRow).is(":checked")) {
            var StyleID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
            var BuyerID = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'BuyerID');
            Key_NUmber += $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');


        }
    }
    $("#DDLKey_Number").val(Key_NUmber);
    BindReport(0, BuyerID, StyleID, 0);




}
function ExportReport() {

    var Buyer = 0;
    Buyer = GetAllSelectedValue('DDLBuyer');
    if (typeof Buyer === 'undefined' || Buyer === null) {
        Buyer = 0;
    }
    var Style = GetAllSelectedValue('DDLStyle');
    if (typeof Style === 'undefined' || Style === null) {
        Style = 0;
    }

    var Key_Number = GetAllSelectedValue('DDLKey_Number');
    if (typeof Key_Number === 'undefined' || Key_Number === null) {
        Key_Number = 0;
    }
    if (Key_Number == 0)
        Key_Number = $("#DDLKey_Number").val();
    //  $("#dropdownlistWrapperdvKeyNumber input").val(Key_NUmber);

    BindReport(0, Buyer, Style, Key_Number,1);

   // var html = $("#DvReportPrint").html();
   // window.open('data:application/vnd.ms-excel,' + escape(html));
}
function PrintReport() {

    var panel = document.getElementById("DvReportPrint");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
    printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
    printWindow.document.write('.btnNew {');
    printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
    printWindow.document.write('color: #FFFFFF;');
    printWindow.document.write('text-align: center;');
    printWindow.document.write('width: 75px;');
    printWindow.document.write('height: 25px; cursor: pointer;');
    printWindow.document.write(' background: url(/images/btn1.png);');
    printWindow.document.write('}');
    printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
    printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }');
    printWindow.document.write('</style><title>Fabric Status Report</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write('<br/><br/>' + panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();

    // setTimeout(function () {
    printWindow.print();
    //   }, 1000);
    // setTimeout(function () {
    printWindow.close();
    //}, 500);
    return false;
}