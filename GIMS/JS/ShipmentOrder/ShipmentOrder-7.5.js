var URL = "ShipmentOrder.aspx";
var ApiPort = "http://localhost:50229/api/";

var CheckHoverEvent = 0;
var CheckHoverKeyEvent = 0;
var CheckHoverPOEvent = 0;
var RefreshGrid = 0;
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {

    $('.InvDt').datepicker({
        dateFormat: 'dd-M-yy',
        beforeShow: function (i) { if ($(i).attr('readonly')) { return false; } }
    }).datepicker("setDate", "0");

    if ($(window).width() < 1024) {
        $('#dvGrd').attr('style', 'width:930px;overflow:auto');
    }
    else {
        $('#dvGrd').attr('style', 'width:100%;overflow:auto');
    }

    $('#DivBuyer').hover(function () {
        $('#DDL_Buyer').slideDown({ direction: "Left" }, 5);
    },
    function () {
        $('#DDL_Buyer').slideUp({ direction: "Left" }, "fast");
    });

    $('#DivStyle').hover(function () {
        $('#DDL_Style').show();//({ direction: "Left" }, 5);
    },
    function () {
        $('#DDL_Style').hide();//({ direction: "Left" }, "fast");

        if (CheckHoverEvent == 1) {
            $("#TxtKeyNumber").val("");
            $('#KeyNumberSelAll').prop('checked', false);
            CheckHoverEvent = 0;
            ChangeEventStyle("");
        }
    });

    $('#DDLInvNo').change(function () {
        $("#TxtGWeight").val('0');
    })

    $('#DivKeyNumber').hover(function () {
        $('#DDL_KeyNumber').show();//({ direction: "Left" }, 5);
    },
    function () {
        $('#DDL_KeyNumber').hide();//({ direction: "Left" }, "fast");
        if (CheckHoverKeyEvent == 1) {
            CheckHoverKeyEvent = 0;
            //       $("#Btn_Save").val("Save");
            ChangeEventKeyNo("");
        }
    });

    $('#DivPoNo').hover(function () {
        if (CheckHoverKeyEvent != 1)
            $('#DDL_PONo').show();//slideDown({ direction: "Left" }, 5);
    },
    function () {

        $('#DDL_PONo').hide();//({ direction: "Left" }, "fast");
        if (CheckHoverPOEvent == 1) {

            CheckHoverPOEvent = 0;
            ChangeEventPONo();
        }
    });

    $("#DDLJobber").change(function () {
        GetJobberAddress($(this).val());
    });

    $("#ChallDet").click(function () {

        $("#BtnPrint").removeClass("ButtonHide");
        $("#BtnDelete").removeClass("btn");
        $("#BtnOpen").removeClass("ButtonHide");
        $("#BtnNew").removeClass("ButtonHide");
        // $("#BtnImport").removeClass("ButtonHide");

        $("#BtnPrint").addClass("Button");
        $("#BtnDelete").addClass("ButtonHide");
        $("#BtnOpen").addClass("Button");
        $("#BtnNew").addClass("Button");
        //$("#BtnImport").addClass("Button");

        $("#Btn_Save").removeClass("btn");
        $("#Btn_Save").addClass("ButtonHide");
    });

    $("#ShpcartonDet").click(function () {

        $("#TblSecondtab").css('display', 'block');

        $("#BtnPrint").removeClass("Button");

        $("#BtnOpen").removeClass("Button");
        $("#BtnNew").removeClass("Button");
        // $("#BtnImport").removeClass("Button");

        $("#BtnPrint").addClass("ButtonHide");

        $("#BtnOpen").addClass("ButtonHide");
        $("#BtnNew").addClass("ButtonHide");

        CheckConfirmStatus();
        BindAllInvoiceDesc();
    });

    $("#BtnOpen").click(function () {
        var Dept = $("#HDeptId").val();
        $("#TxtChallanno").val("");
        $("#DDLParty").attr("option", "Selected").val('0');

        if (Dept == 31)
            $("#LblpopTitle").text("Search Shipment Challan");
        else
            $("#LblpopTitle").text("Search Merchant Exporter");

        $("#CheckImport").val(0);
        OpenSearchPopup();
    });

    //$("#BtnImport").click(function () {
    //    $("#TxtChallanno").val("");
    //    $("#DDLParty").attr("option", "Selected").val('0');
    //    $("#CheckImport").val(1);
    //    $("#LblpopTitle").text("Import Shipment Challan");

    //    OpenSearchPopup();

    //});
    $("#DDLParty").change(function () {
        BindChallan();
    });
    $("#DDLChallanno").change(function () {
        $("#TxtChallanno").val($(this).find("option:selected").text());

    });

    $("#BtnGetChallanOnServer").click(function () {
        var Challanno = $("#TxtChallanno").val();
        var PartyId = $('#DDLParty').find("option:selected").val();
        var Compcode = $("#HCompcode").val();
        var POProcessType = $("#HDeptId").val();
        var ChallanDate = $("#LblChallanDate").text();

        BindSearchBoxGrid(Challanno, PartyId, Compcode, POProcessType, ChallanDate);
    });

    $("#BtnAdd").click(function () {
        if (ValiDateThirdPage() == false)
            return;

        var DllInvoice = $('#DDLInvNo').find("option:selected").text()
        var DDLDesc = $('#DDLDesc').find("option:selected").text()
        var Type = $("#TxtType").val();
        var rowCount = $('#TblCartonDet tr').length;
        var duplicate = 0;
        for (var j = 1; j <= rowCount; j++) {

            var LblInvoiceNo = $('#LblInvoiceNo' + j).text();
            var LblType = $('#LblType' + j).text();
            var Desc = $('#LblDesc' + j).text();

            if (DllInvoice.trim() == LblInvoiceNo.trim() && DDLDesc.trim() == Desc.trim() && Type.trim() == LblType.trim()) {
                duplicate = 1;
            }
        }
        if (duplicate == 1) {
            alert("Duplicate Data Found !");
        }
        else {
            addMoreRows();

            $("#TxtType").val('');
            $("#TxtLength").val('0');
            $("#TxtWidth").val('0');
            $("#TxtHeight").val('0');
            $("#TxtCartons").val('0');
            $("#TxtVolWeight").val('0');
            // $("#TxtGWeight").val('0');
            $("#TxtNetWeight").val('0');
            $("#TxtNetNetWeight").val('0');
        }


    });
    $('#RCBCurrency').change(function () {
        BindCRate();
    });
    $("#TxtCurrencyRate").change(function () {
        CheckOriginalrate();
    });
    BindCurrency();
    BindBuyerAddress();
    $('#DDBuyer').change(function () {
        $("#TxtStyle").val("");
        $('#StyleSelAll').prop('checked', false);
        BindStyle($(this).val(), 0, "");
        GenerateChallan();
    });

    $("#Btn_Save").click(function () {
        if (ValidatePage() == false)
            return;
        if (ValiDateSecondPage() == false)
            return;

        $("#Btn_Save").addClass("ButtonHide");

        //if ($("#Btn_Save").val() == "Update") {
        //    DeleteChallan(1);
        //}
        //else {
        //    GenerateChallan();
        //}
        SaveMainGrid();
    });
    $(".TxtPONumber").click(function () {

        $(".cPONumber").prop('checked', $(this).prop('checked'));
        ChangeEventPONo();
        //var check = $(".cPONumber").prop('checked') == true;

        //if (check == true) {

        //    ChangeEventKeyNo();
        //} else {
        //    BindGrid();
        //}
    });

    $(".txtStyle").click(function () {
        $(".cStyle").prop('checked', $(this).prop('checked'));
        ChangeEventStyle("");
    });

    $(".txtKeyNumber").click(function () {

        $(".cKeyNumber").prop('checked', $(this).prop('checked'));
        var check = $(".cKeyNumber").prop('checked') == true;
        //  if (check == true) {
        ChangeEventKeyNo("");
        //   } else {
        //  BindGrid('', '');
        // }

    });

    $("#content").find("[id^='tab']").hide(); // Hide all content
    $("#tabs li:first").attr("id", "current"); // Activate the first tab
    $("#content #tab1").fadeIn(); // Show first tab's content
    $('#tabs a').click(function (e) {
        if (ValidatePage() == false)
            return false;

        e.preventDefault();
        if ($(this).closest("li").attr("id") == "current") { //detection for current tab
            return;
        }
        else {

            $("#content").find("[id^='tab']").hide(); // Hide all content
            $("#tabs li").attr("id", ""); //Reset id's
            $(this).parent().attr("id", "current"); // Activate this
            $('#' + $(this).attr('name')).fadeIn(); // Show content for the current tab
        }
    });
    $("#BtnShow").click(function () {
        $("#BtnEdpWise").hide();
        $("#Btn_Save").addClass("ButtonHide");
        $("#Btn_Save").val("Update");

        BindGridOnedit();
        $('#SearchGrid').dialog('close');

    })
    $("#BtnPrint").click(function () {
        ValidatePrint();// Change By Pawan Sir error of Abhishek

        //  PrintChallan($("#LblChallanNo").text());
    });

    $("#BtnTrackOrder").click(function () {
        TrackChallan($("#LblChallanNo").text());
    });

    if ($("#HDeptId").val() == 31) {
        $("#LblMainTitle").text("SHIPMENT ORDER");
    }
    else if ($("#HDeptId").val() == 490) {
        $("#LblMainTitle").text("MERCHANT EXPORTER");
    }

    $("#BtnDelete").click(function () {
        $("#DvDeleteConfirm").dialog({
            title: "Warning !",
            width: 330,
            height: 130,
            resizable: false,
            modal: true,
            autoOpen: true,
            buttons: {
                "Confirm": function () {

                    DeleteChallan(0);
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                    window.location.replace("ShipmentOrder.aspx?Dept_Id=" + $("#HDeptId").val() + "");

                },
                "Cancel": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");


                }
            },
            position: ['center', 'center']

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    });

    $("#BtnNew").click(function () {
        window.location.replace("ShipmentOrder.aspx?Dept_Id=" + $("#HDeptId").val() + "");
    });

    $("#BTNNext").click(function () {

        $("#current").removeClass("current");
        $("#ShpcartonDet").addClass("current");

        if (ValidatePage() == false)
            return false;

        //e.preventDefault();
        //$("#ShpcartonDet").addClass = "current"; 
        // $('#tabb2').attr("id", "current"); // Activate this
        // $('#ShpcartonDet').addClass('tabs-menu li.current');

        //   event.preventDefault();
        $('#ShpcartonDet').addClass("NewTab2");
        $('#tabb2').addClass("NewTab2");
        $('#current').closest("a").removeClass();
        $('#current').removeClass("current");
        //  $('#ShpcartonDet').addClass("current");

        $("#tab1").removeAttr("style")
        $("#tab2").removeAttr("style")
        $("#tab1").css("display", "none");
        $("#tab2").css("display", "Block");


        $("#BtnPrint").removeClass("Button");
        $("#BtnDelete").removeClass("Button");
        $("#BtnOpen").removeClass("Button");
        $("#BtnNew").removeClass("Button");
        ///$("#BtnImport").removeClass("Button");

        $("#BtnPrint").addClass("ButtonHide");
        $("#BtnDelete").addClass("ButtonHide");
        $("#BtnOpen").addClass("ButtonHide");
        $("#BtnNew").addClass("ButtonHide");
        //  $("#BtnImport").addClass("ButtonHide");

        //if ($("#Btn_Save").val() == "Update") {
        //    if ($("#CheckSaveBTN").val() == 1) {
        //        $("#Btn_Save").removeClass("ButtonHide");
        //        $("#Btn_Save").addClass("Button");
        //    }
        //}

        var date = new Date();
        var currdate = $.datepicker.formatDate("dd M yy", date)
        var HEditChall = $("#LblChallanDate").text();
        var Compcode = $("#HCompcode").val();



        if (currdate == HEditChall) {
            $("#Btn_Save").removeClass("ButtonHide");
            $("#Btn_Save").addClass("Button");
        } else {
            if ($("#Btn_Save").val() == "Update") {
                if ($("#CheckSaveBTN").val() == 0) {
                    $("#Btn_Save").removeClass("Button");
                    $("#Btn_Save").addClass("ButtonHide");
                }
            }
        }


        BindAllInvoiceDesc();
    });

    $("#BtnBack").click(function () {
        $("#BtnPrint").removeClass("ButtonHide");
        $("#BtnDelete").removeClass("ButtonHide");
        $("#BtnOpen").removeClass("ButtonHide");
        $("#BtnNew").removeClass("ButtonHide");
        //$("#BtnImport").removeClass("ButtonHide");

        $("#BtnPrint").addClass("Button");
        $("#BtnDelete").addClass("Button");
        $("#BtnOpen").addClass("Button");
        $("#BtnNew").addClass("Button");
        // $("#BtnImport").addClass("Button");

        $("#Btn_Save").removeClass("Button");
        $("#Btn_Save").addClass("ButtonHide");

        $('#current').closest("a").removeClass();
        $('#current').addClass("current");
        $('#ShpcartonDet').removeClass("current");



        $("#tab1").removeAttr("style")
        $("#tab2").removeAttr("style")
        $("#tab1").css("display", "Block");
        $("#tab2").css("display", "none");

    });

    $("#BtnEdpWise").click(function () {
        var Allkeys = $("#TxtKeyNumber").val();

        BindEDPWiseGrid(Allkeys);

        $("#DvEDPWiseGrd").dialog({
            width: 160,
            height: 260,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            title: "All edp's",

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    });
    $("#BtnSetEDPWise").click(function () {

        var AllEdpNo = "";
        var idDetails = jQuery("#GrdEdpWise").getDataIDs();

        for (var i = 1; i <= idDetails.length; i++) {

            if ($("#ChkEdPSelect" + i).prop('checked') == true) {
                var Edp_number = $('#GrdEdpWise').jqGrid("getCell", i, 'Edp_number');
                AllEdpNo += Edp_number + ',';
            }
        }
        var Allkeys = $("#TxtKeyNumber").val();

        BindGrid(Allkeys, AllEdpNo);
        $("#DvEDPWiseGrd").dialog('close');
    });

    $("#ddlChallanDt").change(function () {
        var CDate = $("#ddlChallanDt").find("option:selected").val();
        $("#LblChallanDate").text(CDate);
        $("#HCurrentDate").val(CDate);
        GenerateChallan();
    });

    BindCompany();

});

function BindCompany() {

    var Compcode = $("#HCompcode").val();

    $.get('/URL.txt', function (data) {

        $.get(ApiPort + "/Company?CompCode=" + Compcode, function (data) {
            var sou = data;

            $("#DDLCompany").igCombo({
                dataSource: sou,
                width: 150,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 600,
                textKey: "DataValue",
                valueKey: "DataId",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                autoSelectFirstMatch: false,
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
            });

            if (sou.length == 1) {
                $(".Company").hide();
                $("#DDLCompany").igCombo("index", 0);
            }
            else
                $(".Company").show();
        });
    })

}


function CalculateCBM() {

    var len = parseFloat($("#TxtLength").val());
    var widht = parseFloat($("#TxtWidth").val());
    var Height = parseFloat($("#TxtHeight").val());
    var Cart = parseFloat($("#TxtCartons").val());

    var E = parseFloat((len * widht * Height) / 1000000);

    $("#TxtCBM").val((E * Cart).toFixed(3));
}

function OnLoadCallEditMethod(Compcode, DeptId, UserName, prefix_c, CompanyID, Api_Port) {
    ApiPort = Api_Port;

    var NewDate = new Date();
    NewDate = ConvertInFormat(NewDate);
    //$("#LblChallanDate").text(NewDate);
    $("#HLoginName").val(UserName);

    $("#Hprefix_c").val(prefix_c);

    $("#HCompanyID").val(CompanyID);

    $("#DDL_Buyer").hide();
    $("#DDL_Style").hide();
    $("#DDL_KeyNumber").hide();
    $("#DDL_PONo").hide();
    $("#BtnSave").hide();
    $("#HCompcode").val(Compcode);
    $("#HDeptId").val(DeptId);
    BindGrid('0', '');
    SetPermission();
    BindBuyer(0, "");
    BindKeyNUmber();
    BindParty();
    BindSearchBoxGrid('', '', Compcode, DeptId, '');
    GetChallandate();
    BindCountry();
    BindJobber();

}

function BindGrid(KeyNo, AllEdpNo) {
    $("#HallselEdps").val(AllEdpNo);
    $('#GrdShipmentChallanDetail').jqGrid('GridUnload')
    //if (KeyNo == "")
    //    return;
    var Dept = $("#HDeptId").val();

    // var PoNo = $("#DDLPONO option:selected").val();
    var PoNo = "";

    $('.cPONumber:checked').each(function () {
        //  PoNo += $(this).val().trim() + ',';
        PoNo += "'" + $(this).val().trim() + "'" + ',';
    });
    PoNo = PoNo.substring(0, PoNo.length - 1);
    if (PoNo == "")
        PoNo = 0;
    var Compcode = $("#HCompcode").val();

    $("#GrdShipmentChallanDetail").jqGrid({
        url: URL + "/GetShipMentDetaildata",
        mtype: 'POST',
        datatype: 'json',
        // loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: KeyNo, Depid: Dept, PoNumber: PoNo, Compcode: Compcode, AllEdpNo: AllEdpNo },
        colNames: ['', '<span style="float: left;text-align: left;">Style</br>Key NO</span>', '<span style="float: left;text-align: left;">Print </br>Colour</span>', '<span style="float: left;">PO No</br>Desc.</span>', '', '<Label  id="LblHead1" /> </br> <Label  id="LblTotS1" />', '<Label  id="LblHead2" /> </br> <Label  id="LblTotS2" />'
                   , '<Label  id="LblHead3" /> </br> <Label  id="LblTotS3" />', '<Label  id="LblHead4" /> </br> <Label  id="LblTotS4" />', '<Label  id="LblHead5" /> </br> <Label  id="LblTotS5" />'
                   , '<Label  id="LblHead6" /> </br> <Label  id="LblTotS6" />', '<Label  id="LblHead7" /> </br> <Label  id="LblTotS7" />', '<Label  id="LblHead8" /> </br> <Label  id="LblTotS8" />'
                   , '<Label  id="LblHead9" /> </br> <Label  id="LblTotS9" />', '<Label  id="LblHead10" /> </br> <Label  id="LblTotS10" />', '<Label  id="LblHead11" /> </br> <Label  id="LblTotS11" />'
                   , '<Label  id="LblHead12" /> </br> <Label  id="LblTotS12" />'
                   , '<Label  id="LblHead13" /> </br> <Label  id="LblTotS13" />', '<Label  id="LblHead14" /> </br> <Label  id="LblTotS14" />', '<Label  id="LblHead15" /> </br> <Label  id="LblTotS15"/>'

                   , '<lable style="float: right;">Total</br>Qty</lable>', 'Store', 'Rate </br> <input type="checkbox" onclick="RateOnclick(event,this);" title="Replicate Rate "/>', 'Carton</br>From', 'Carton</br>To'
                   , '<lable style="float:left">COM. Invoice No.</br>COM. Inv. date</br>GST Invoice No</br>GST Inv. date</lable><input type="checkbox" onclick="InvoiceOnclick(event,this);" title="Replicate Invoice  "/>'

                   , '<lable style="float:left;text-align: left;">Prod <input type="checkbox" onclick="ProdPremisesOnclick(event,this);"  title="Replicate Premises "/> Premises </lable></br>Status'
                   , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
                   , 'GAC Date  </br><input type="checkbox" onclick="GACOnclick(event,this);" title="Replicate Rate "/>'
        ],
        colModel: [
                    {
                        name: 'Check_Box', index: 'Check_Box', editable: false, search: false, width: 20, align: 'center', resizable: false, edittype: 'checkbox',
                        formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false
                    },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 80, formatter: LblKeyStyle },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 80, formatter: LblPrintColour },
                    { name: 'PoNumber', index: 'PoNumber', align: 'left', width: 80, formatter: LblPONoDesc },
                    { name: 'PoNumber', index: 'PoNumber', align: 'left', width: 50, formatter: LblBoCurAAvailale },
                    { name: 'S1', index: 'S1', align: 'right', width: 40, formatter: LblS1BOQtyAvailCurrent },
                    { name: 'S2', index: 'S2', align: 'right', width: 40, formatter: LblS2BOQtyAvailCurrent },
                    { name: 'S3', index: 'S3', align: 'right', width: 40, formatter: LblS3BOQtyAvailCurrent },
                    { name: 'S4', index: 'S4', align: 'right', width: 40, formatter: LblS4BOQtyAvailCurrent },
                    { name: 'S5', index: 'S5', align: 'right', width: 40, formatter: LblS5BOQtyAvailCurrent },
                    { name: 'S6', index: 'S6', align: 'right', width: 40, formatter: LblS6BOQtyAvailCurrent },
                    { name: 'S7', index: 'S7', align: 'right', width: 40, formatter: LblS7BOQtyAvailCurrent },
                    { name: 'S8', index: 'S8', align: 'right', width: 40, formatter: LblS8BOQtyAvailCurrent },
                    { name: 'S9', index: 'S9', align: 'right', width: 40, formatter: LblS9BOQtyAvailCurrent },
                    { name: 'S10', index: 'S10', align: 'right', width: 40, formatter: LblS10BOQtyAvailCurrent },
                    { name: 'S11', index: 'S11', align: 'right', width: 40, formatter: LblS11BOQtyAvailCurrent },
                    { name: 'S12', index: 'S12', align: 'right', width: 40, formatter: LblS12BOQtyAvailCurrent },
                    { name: 'S13', index: 'S13', align: 'right', width: 50, formatter: LblS13BOQtyAvailCurrent, hidden: false },
                    { name: 'S14', index: 'S14', align: 'right', width: 50, formatter: LblS14BOQtyAvailCurrent, hidden: false },
                    { name: 'S15', index: 'S15', align: 'right', width: 50, formatter: LblS15BOQtyAvailCurrent, hidden: false },
                    { name: 'Total', index: 'Total', align: 'Left', width: 40, formatter: LblSTotalBOQtyAvailCurrent },
                    { name: 'Store', index: 'Store', align: 'Center', width: 60, },
                    { name: 'rate', index: 'rate', align: 'Center', width: 40, formatter: TextRate },
                    { name: 'contfr', index: 'contfr', align: 'Center', width: 40, formatter: Textcontfr },
                    { name: 'contto', index: 'contto', align: 'Center', width: 40, formatter: Textcontto },
                    { name: 'invno', index: 'invno', align: 'Center', width: 120, formatter: AddStatusDropDown },
                   { name: 'Act_CompCodeold', index: 'Act_CompCodeold', align: 'Center', width: 80, formatter: DDLProdPremise },
                   { name: 'Size1', index: 'Size1', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size2', index: 'Size2', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size3', index: 'Size3', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size4', index: 'Size4', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size5', index: 'Size5', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size6', index: 'Size6', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size7', index: 'Size7', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size8', index: 'Size8', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size9', index: 'Size9', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size10', index: 'Size10', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size11', index: 'Size11', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size12', index: 'Size12', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size13', index: 'Size13', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size14', index: 'Size14', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size15', index: 'Size15', align: 'Center', width: 50, hidden: true, },
                   { name: 'Row', index: 'Row', align: 'Center', width: 50, hidden: true, },
                   { name: 'PrintID', index: 'PrintID', align: 'Center', width: 50, hidden: true, },
                   { name: 'ColorID', index: 'ColorID', align: 'Center', width: 50, hidden: true, },
                   { name: 'PO_rowno', index: 'PO_rowno', align: 'Center', width: 50, hidden: true, },
                   { name: 'Act_CompCode', index: 'Act_CompCode', align: 'Center', width: 80, hidden: true, },
                   { name: 'StyleID', index: 'StyleID', align: 'Center', width: 50, hidden: true, },
                   { name: 'ord_rate', index: 'ord_rate', align: 'Center', width: 50, hidden: true, },
                   { name: 'GACDate', index: 'GACDate', align: 'Center', width: 80, formatter: GACDate }
        ],
        pager: '#pagingGrid',
        viewrecords: true,
        height: 320,
        rowNum: 1000,
        width: 1250,
        cellEdit: false,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        cmTemplate: { sortable: false },
        gridview: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {

            $('.InvDt').datepicker({
                dateFormat: 'dd-M-yy',
                showButtonPanel: false,
            }).datepicker("setDate", "0");

            $('.GACDate').datepicker({
                dateFormat: 'dd-M-yy',
                showButtonPanel: false,
            }).datepicker("setDate", "0");

            $('.InvDt').text($('#LblChallanDate').text());

            var HCompanyID = $("#HCompanyID").val();
            if (HCompanyID == 1 || HCompanyID == 27)
                $(".InvFo").mask($("#Hprefix_c").val() + "/9999/99-99");
            else {
                $(".InvFo").mask($("#Hprefix_c").val() + "a/9999/99-99");
            }

            if (HCompanyID == 14)
                $(".GSTInvFo").mask($("#Hprefix_c").val() + "a/ED/9999/99-99");
            else if (HCompanyID == 1 || HCompanyID == 27)
                $(".GSTInvFo").mask($("#Hprefix_c").val() + "/ES/9999/99-99");
            else
                $(".GSTInvFo").mask($("#Hprefix_c").val() + "a/ES/9999/99-99");

            //$(".Invno").mask("aa/aa/9999/99-99");
            BindProdPremises();
            total();

            var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();
            for (var i = 1; i <= idDetails.length; i++) {
                if ($("#Btn_Save").val() == "Update") {
                    EnableAllfield(i, 1);
                }
                else {
                    EnableAllfield(i, 0);
                }
                var PPremises = $('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'Act_CompCode');
                $("#DDLProdPremises-" + i).val(PPremises).attr("selected", "selected");
            }
            BOBalQty(0);
        },
        onSelectRow: function (ids) {

            GetAllSize(ids);
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;
        }
    });

}


function BindJobber() {

    $('#DDLJobber').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindJobber",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLJobber').append($("<option></option>").attr("value", this.Id).text(this.Jobber));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindProdPremises() {

    $('.ProdPremises').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindProdPremises",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('.ProdPremises').append($("<option></option>").attr("value", this.Compcode).text(this.Premises));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBuyer(Status, challano) {
    $('#DDBuyer').find('option').remove();

    var jobber = 0;
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindBuyer",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { Shipped: JSON.stringify(Status), Challanno: JSON.stringify(challano) },
        dataType: "json",
        success: function (response) {
            $('#DDBuyer').append($("<option></option>").attr("value", "0").text("-Select-"));


            $.each(response.d, function () {
                if (challano == "")
                    $('#DDBuyer').append($("<option></option>").attr("value", this.Id).text(this.BuyerName));
                else {
                    $('#DDBuyer').append($("<option selected='selected'></option>").attr("value", this.Id).text(this.BuyerName));
                    if (jobber == 0)
                        jobber = this.Jobber;
                }

                $("#DDLJobber").val(jobber).attr("selected", "selected");


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle(BuyerIds, status, challano) {

    $('#DDLStyle').find('label').remove();
    $('#DDLStyle').find('#RBS').remove();

    $('#DDLStyle').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindStyle",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { BuyerId: JSON.stringify(BuyerIds), Shipped: JSON.stringify(status), Challanno: JSON.stringify(challano) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                if (challano == "")
                    $('#DDLStyle').append($("<label><input type='checkbox' id='ChkStyle' class='cStyle' name='Style' value='" + this.Id + "' onchange='CheckHover();' />&nbsp;&nbsp;" + this.Style + "</label><br id='RBS'</br>"));
                else
                    $('#DDLStyle').append($("<label><input type='checkbox' id='ChkStyle' checked='checked'  class='cStyle' name='Style' value='" + this.Id + "' onchange='CheckHover();' />&nbsp;&nbsp;" + this.Style + "</label><br id='RBS'</br>"));
                //$('#DDLStyle').append($("<option></option>").attr("value", this.Id).text(this.Style));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKeyNUmber(BuyerIds, StyleIds, status, challano) {

    $('#DDLKeyNumber').find('label').remove();
    $('#DDLKeyNumber').find('#RBSK').remove();
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindKeyNumber",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { BuyerId: JSON.stringify(BuyerIds), StyleId: JSON.stringify(StyleIds), Shipped: JSON.stringify(status), Challanno: JSON.stringify(challano) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                if (challano == "")
                    $('#DDLKeyNumber').append($("<label><input type='checkbox' id='ChkKeyNumber' class='cKeyNumber' name='KeyNumber' value=" + this.KeyNumber + " onchange='CheckKeyHover()' />&nbsp;&nbsp;" + this.KeyNumber + "</label><br id='RBSK'</br>"));
                else
                    $('#DDLKeyNumber').append($("<label><input type='checkbox' id='ChkKeyNumber' checked='checked'  class='cKeyNumber' name='KeyNumber' value=" + this.KeyNumber + " onchange='CheckKeyHover()' />&nbsp;&nbsp;" + this.KeyNumber + "</label><br id='RBSK'</br>"));

                //  $('#DDLKeyNumber').append($("<option></option>").attr("value", this.KeyNumber).text(this.KeyNumber));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPONumber(KeyNo, status) {

    $('#DDLPONUmber').find('label').remove();
    $('#DDLPONUmber').find('#RBSPO').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPoNumber",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { KeyNo: JSON.stringify(KeyNo), Shipped: JSON.stringify(status) },
        dataType: "json",
        success: function (response) {
            $('#DDLPONO').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLPONUmber').append($("<label><input type='checkbox' id='ChkPONumber' class='cPONumber' name='PONUMber' onchange='CheckPOHover()' value='" + this.PONUMBER + "' />&nbsp;&nbsp;" + this.PONUMBER + "</label><br id='RBSPO'</br>"));
                //$('#DDLPONO').append($("<option></option>").attr("value", this.PONUMBER).text(this.PONUMBER));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GenerateChallan() {
    var compcode = $("#HCompcode").val();
    var DeptId = $("#HDeptId").val();
    var Ch_date = $("#LblChallanDate").text();
    var BuyerName = $('#DDBuyer').find("option:selected").text()

    // var BuyerId = 3;
    $.ajax(
    {

        type: "GET",
        url: URL + "/GetChallan",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { CompCode: JSON.stringify(compcode), ChDate: JSON.stringify(Ch_date), Buyer: JSON.stringify(BuyerName), Dept_Id: JSON.stringify(DeptId) },
        dataType: "json",
        success: function (r) {

            $("#LblChallanNo").text(r.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function AddStatusDropDown(cellvalue, options, rowObject) {
    var str = '<input id="Invno-' + options.rowId + '" onkeyup="InvKeyUp(this,event )"  type="text" Style="text-transform: uppercase;" class="Invno InvFo" tabindex="1" placeholder="COM. Invoice No."  disabled="disabled"/></br>';
    str += '<input id="InvDt-' + options.rowId + '" type="text" class="InvDt" readonly="readonly"  /></br>';
    str += '<input id="GSTInvno-' + options.rowId + '"  type="text" class="Invno GSTInvFo" tabindex="1"  onkeyup="InvKeyUp(this,event )"   Style="text-transform: uppercase;" placeholder="GST Invoice No."  disabled="disabled"/></br>';
    str += '<input id="GSTInvDt-' + options.rowId + '"  type="text" class="InvDt" tabindex="1" placeholder="GST Invoice Dt"  readonly="readonly" />';
    return str;
}

function GACDate(cellvalue, options, rowObject) {
    var str = '';
    str = '<input id="txtGACDate-' + options.rowId + '" type="text" class="GACDate" readonly="readonly" value="' + rowObject.GACDate + '"  /></br>';

    return str;
}

//function AddDropDown(cellvalue, options, rowObject) {
//    var str = '<input id="InvDt-' + options.rowId + '" type="text" class="InvDt"  />';

//    return str;
//}
function InvKeyUp(txtinv, event) {

    if (event.keyCode != 8 && event.keyCode != 46) {
        var inv = "", InvNO = "";
        var HCompanyID = $("#HCompanyID").val();

        if (txtinv.value.length == 1) {
            if (HCompanyID == 1)
                txtinv.value = $("#Hprefix_c").val() + "";
            else
                txtinv.value = $("#Hprefix_c").val() + "/";
        }


        if (txtinv.value.length == 4) {
            inv = txtinv.value.substring(3, 4);

            if (inv.toUpperCase() == "E") {
                if (HCompanyID == "14")
                    txtinv.value = txtinv.value + "D/";
                else
                    txtinv.value = txtinv.value + "S/";
            }
        }

        if (txtinv.value.length == 7) {
            inv = txtinv.value.substring(3, 4);
            if (inv.toUpperCase() != "E")
                txtinv.value = txtinv.value + "/";
        }

        if (txtinv.value.length == 10) {
            inv = txtinv.value.substring(3, 4);
            if (inv.toUpperCase() == "E")
                txtinv.value = txtinv.value + "/";
            else
                txtinv.value = txtinv.value + "-";
        }

        if (txtinv.value.length == 13) {
            inv = txtinv.value.substring(3, 4);
            if (inv.toUpperCase() == "E")
                txtinv.value = txtinv.value + "-";
        }

    }

}
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ChkSelect' + options.rowId + '"  onclick="checkBoxrow(' + options.rowId + ',this)" class="check" name="checkboxIsCC" >';
}
function LblKeyStyle(cellvalue, options, rowObject) {
    return '<Label id="LblStyle-' + options.rowId + '" >' + cellvalue + '</Label></Br><Label id="LblKey-' + options.rowId + '" >' + rowObject.KeyNo + '</Label>';
}
function LblPrintColour(cellvalue, options, rowObject) {
    return '<Label id="LblPrint-' + options.rowId + '" >' + cellvalue + ' </Label> </Br></Br> <Label id="LblColour-' + options.rowId + '" >' + rowObject.colorName + ' </Label>';
}
function LblPONoDesc(cellvalue, options, rowObject) {
    return '<Label id="LblPONo-' + options.rowId + '" >' + cellvalue + ' </Label> </Br><Label id="LblEDPGroup-' + options.rowId + '" >' + rowObject.EDPGroup + ' </Label></Br> <Label id="LblDesc-' + options.rowId + '" >' + rowObject.DESCRIPTION + ' </Label>';
}
function LblBoCurAAvailale(cellvalue, options, rowObject) {
    return '<Label id="LblBOName-' + options.rowId + '" >BO Qty </Label> </br><Label id="LblBOBalName-' + options.rowId + '" >BO Bal</Label> </br><Label id="LblAvailable-' + options.rowId + '" ><span style="color: green">Available</span></Label></Br><Label id="LblCurrrent-' + options.rowId + '" >Current</Label>';
}
function LblS1BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size1 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS1BOQty-' + options.rowId + '" style="text-align:right" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS1BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S1 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS1Available-' + options.rowId + '" title=' + rowObject.Bal1 + ' class="hide" >' + rowObject.Bal1 + '</Label>';
    Ctrlstring += ' </Br><input type="text" id="TxtS1Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox  ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',1)"  onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS2BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size2 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS2BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS2BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S2 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += ' </Br><Label id="LblS2Available-' + options.rowId + '" title=' + rowObject.Bal2 + ' class="hide" >' + rowObject.Bal2 + '</Label>'
    Ctrlstring += '</Br><input type="text" id="TxtS2Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0"  onblur="validQty(' + options.rowId + ',2)"  onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS3BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size3 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS3BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS3BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S3 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS3Available-' + options.rowId + '" title=' + rowObject.Bal3 + ' class="hide" >' + rowObject.Bal3 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS3Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',3)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS4BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size4 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS4BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS4BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S4 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS4Available-' + options.rowId + '" title=' + rowObject.Bal4 + ' class="hide" >' + rowObject.Bal4 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS4Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',4)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS5BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size5 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS5BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS5BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S5 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS5Available-' + options.rowId + '" title=' + rowObject.Bal5 + ' class="hide" >' + rowObject.Bal5 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS5Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',5)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS6BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size6 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS6BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS6BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S6 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS6Available-' + options.rowId + '" title=' + rowObject.Bal6 + ' class="hide" >' + rowObject.Bal6 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS6Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',6)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS7BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size7 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS7BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS7BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S7 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS7Available-' + options.rowId + '" title=' + rowObject.Bal7 + ' class="hide" >' + rowObject.Bal7 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS7Currrent-' + options.rowId + '"   disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',7)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS8BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size8 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS8BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS8BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S8 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS8Available-' + options.rowId + '" title=' + rowObject.Bal8 + ' class="hide" >' + rowObject.Bal8 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS8Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',8)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS9BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size9 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS9BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS9BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S9 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS9Available-' + options.rowId + '" title=' + rowObject.Bal9 + ' class="hide" >' + rowObject.Bal9 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS9Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',9)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS10BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size10 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS10BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS10BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S10 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS10Available-' + options.rowId + '" title=' + rowObject.Bal10 + ' class="hide" >' + rowObject.Bal10 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS10Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',10)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS11BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size11 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS11BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS11BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S11 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS11Available-' + options.rowId + '" title=' + rowObject.Bal11 + ' class="hide" >' + rowObject.Bal11 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS11Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',11)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS12BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size12 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS12BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS12BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S12 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS12Available-' + options.rowId + '"  title=' + rowObject.Bal12 + ' class="hide" >' + rowObject.Bal12 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS12Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',12)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS13BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size13 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS13BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS13BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S13 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS13Available-' + options.rowId + '" title=' + rowObject.Bal13 + ' class="hide" >' + rowObject.Bal13 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS13Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',13)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS14BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size14 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS14BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS14BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S14 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS14Available-' + options.rowId + '"  title=' + rowObject.Bal14 + ' class="hide" >' + rowObject.Bal14 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS14Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',14)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblS15BOQtyAvailCurrent(cellvalue, options, rowObject) {
    var ShoWHide = rowObject.Size15 != "" ? "Show" : "hide";
    var Ctrlstring = '<Label id="LblS15BOQty-' + options.rowId + '" class=' + ShoWHide + '>' + cellvalue + '</Label>';
    Ctrlstring += '</Br><Label id="LblS15BalBOQty-' + options.rowId + '" title=' + rowObject.Ship_S15 + ' class=' + ShoWHide + '></Label>';
    Ctrlstring += '</Br><Label id="LblS15Available-' + options.rowId + '" title=' + rowObject.Bal15 + ' class="hide" >' + rowObject.Bal15 + '</Label>';
    Ctrlstring += '</Br><input type="text" id="TxtS15Currrent-' + options.rowId + '"  disabled="disabled" class="SmalltextBox ' + ShoWHide + '" value="0" onblur="validQty(' + options.rowId + ',15)" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"></input>';
    return Ctrlstring;
}
function LblSTotalBOQtyAvailCurrent(cellvalue, options, rowObject) {
    return '<Label style="float: right;" id="LblSTotBOQty-' + options.rowId + '" >0</Label></Br><Label style="float: right;" id="LblBOBalQty-' + options.rowId
        + '" >0</Label></Br><Label style="float: right;text-decoration: underline;" onClick="AvailableShow(' + options.rowId + ')" id="LblSTotAvailable-' + options.rowId
        + '" ><span style="color: green"><u>' + rowObject.Bal15 + '</u></span></Label></Br><Label style="float: right;" id="LblTotCurrrent-' + options.rowId + '"></Label>';
}

function AvailableShow(rowid) {

    for (var i = 1; i <= 15; i++) {
        var Size = $('#GrdShipmentChallanDetail').jqGrid("getCell", rowid, ('Size' + i));
        if (Size != "") {
            if ($("#LblS" + i + "Available-" + rowid + "").hasClass("Show"))
                $("#LblS" + i + "Available-" + rowid + "").addClass("hide").removeClass("Show");
            else
                $("#LblS" + i + "Available-" + rowid + "").addClass("Show").removeClass("hide");
        }
        else {
            $("#LblS" + i + "Available-" + rowid + "").addClass("hide").removeClass("Show");
        }
    }
}

function TextRate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtRate-' + options.rowId + '" class="SmalltextBox"  disabled="disabled" onBlur=CheckRate(' + options.rowId + ') onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();"> </input> ';
}
function Textcontfr(cellvalue, options, rowObject) {
    return '<input type="text" id="Textcontfr-' + options.rowId + '" class="SmalltextBox"  disabled="disabled" onkeypress="return restrictInputWithDot(this, event, integerOnly,1);" onclick="this.select();"> </input> ';
}
function Textcontto(cellvalue, options, rowObject) {
    return '<input type="text" id="Textcontto-' + options.rowId + '" class="SmalltextBox"  disabled="disabled" onkeypress="return restrictInputWithDot(this, event, integerOnly,1);" onclick="this.select();"> </input> ';
}
function Textinvno(cellvalue, options, rowObject) {
    return '<input type="text" id="Textinvno-' + options.rowId + '"  disabled="disabled" class="TxtMaskTextBox" onclick="this.select();"></input> ';
}
function DDLProdPremise(cellvalue, options, rowObject) {
    var str = '<Select id="DDLProdPremises-' + options.rowId + '" class="ProdPremises"  disabled="disabled" onchange="ShipMentWarning(' + options.rowId + ',this);"></select> <br/>';
    str += '<Select id="DllInvoice-' + options.rowId + '"  disabled="disabled" class="DllInvoice"> <option Value=0>Partial</option><option Value=1>Shipped</option> <option Value=2>Short Shipped</option></select>';
    return str;
}

function CheckRate(RowID) {
    var Rate = $("#TxtRate-" + RowID).val();
    var ord_rate = $('#GrdShipmentChallanDetail').jqGrid("getCell", RowID, 'ord_rate');
    if (Rate != "") {
        if (parseFloat(Rate) > parseFloat(ord_rate)) {
            alert("Shipment rate (" + Rate + ") Not Match Buyer Order Rate(" + ord_rate + ") Please Check");
        }
    }
}

function checkBoxrow(index, Ctrl) {
    GetAllSize(index);

    if (Ctrl.checked == true) {
        EnableAllfield(index, 1);

        var TotAvb = $("#LblSTotAvailable-" + index).text();

        for (var col = 1; col <= 15; col++) {
            if (parseInt(TotAvb) > 0) {

                var Qty = (parseInt($("#LblS" + col + "BalBOQty-" + index).text()) > parseInt($("#LblS" + col + "Available-" + index).text()) ? $("#LblS" + col + "Available-" + index).text() : $("#LblS" + col + "BalBOQty-" + index).text());
                if (parseInt(TotAvb) < parseInt(Qty)) {
                    Qty = TotAvb;
                    TotAvb = 0;
                }

                if (parseInt(Qty) > 0)
                    $("#TxtS" + col + "Currrent-" + index).val(Qty);

            }
        }
    }
    else {
        EnableAllfield(index, 0);
        for (var col = 1; col <= 15; col++) {
            $("#TxtS" + col + "Currrent-" + index).val(0);
        }
    }
    CalclulateQty();
}

function GetAllSize(index) {


    var lbl_S1 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size1');
    var lbl_S2 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size2');
    var lbl_S3 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size3');
    var lbl_S4 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size4');
    var lbl_S5 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size5');
    var lbl_S6 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size6');
    var lbl_S7 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size7');
    var lbl_S8 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size8');
    var lbl_S9 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size9');
    var lbl_S10 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size10');
    var lbl_S11 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size11');
    var lbl_S12 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size12');
    var lbl_S13 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size13');
    var lbl_S14 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size14');
    var lbl_S15 = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Size15');


    $("#LblHead1").text(lbl_S1);
    $("#LblHead2").text(lbl_S2);
    $("#LblHead3").text(lbl_S3);
    $("#LblHead4").text(lbl_S4);
    $("#LblHead5").text(lbl_S5);
    $("#LblHead6").text(lbl_S6);
    $("#LblHead7").text(lbl_S7);
    $("#LblHead8").text(lbl_S8);
    $("#LblHead9").text(lbl_S9);
    $("#LblHead10").text(lbl_S10);
    $("#LblHead11").text(lbl_S11);
    $("#LblHead12").text(lbl_S12);
    $("#LblHead13").text(lbl_S13);
    $("#LblHead14").text(lbl_S14);
    $("#LblHead15").text(lbl_S15);


}
function ChangeQtyCheckBoxCheck(index, Cols) {
    GetAllSize(index);
    if (Validation(index, Cols) == false)
        return;
}
function Validation(index, column) {

    var txt_CBal1 = 0;
    var txt_CBal2 = 0;
    var txt_CBal3 = 0;
    var txt_CBal3 = 0;
    var txt_CBal4 = 0;
    var txt_CBal5 = 0;
    var txt_CBal6 = 0;
    var txt_CBal7 = 0;
    var txt_CBal8 = 0;
    var txt_CBal9 = 0;
    var txt_CBal10 = 0;
    var txt_CBal11 = 0;
    var txt_CBal12 = 0;
    var txt_CBal13 = 0;
    var txt_CBal14 = 0;
    var txt_CBal15 = 0;
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();

    var CHRowID = $('#GrdShipmentChallanDetail').jqGrid("getCell", index, 'Row');

    for (var i = 0; i < idDetails.length; i++) {
        var RowId = i + 1;

        var GHRowID = $('#GrdShipmentChallanDetail').jqGrid("getCell", RowId, 'Row');
        if (index != i && CHRowID == GHRowID) {

            var txt_C1 = $("#TxtS1Currrent-" + RowId);
            var txt_C2 = $("#TxtS2Currrent-" + RowId);
            var txt_C3 = $("#TxtS3Currrent-" + RowId);
            var txt_C4 = $("#TxtS4Currrent-" + RowId);
            var txt_C5 = $("#TxtS5Currrent-" + RowId);
            var txt_C6 = $("#TxtS6Currrent-" + RowId);
            var txt_C7 = $("#TxtS7Currrent-" + RowId);
            var txt_C8 = $("#TxtS8Currrent-" + RowId);
            var txt_C9 = $("#TxtS9Currrent-" + RowId);
            var txt_C10 = $("#TxtS10Currrent-" + RowId);
            var txt_C11 = $("#TxtS11Currrent-" + RowId);
            var txt_C12 = $("#TxtS12Currrent-" + RowId);
            var txt_C13 = $("#TxtS13Currrent-" + RowId);
            var txt_C14 = $("#TxtS14Currrent-" + RowId);
            var txt_C15 = $("#TxtS15Currrent-" + RowId);


            txt_CBal1 += parseInt(txt_C1.val());
            txt_CBal2 += parseInt(txt_C2.val());
            txt_CBal3 += parseInt(txt_C3.val());
            txt_CBal3 += parseInt(txt_C3.val());
            txt_CBal4 += parseInt(txt_C4.val());
            txt_CBal5 += parseInt(txt_C5.val());
            txt_CBal6 += parseInt(txt_C6.val());
            txt_CBal7 += parseInt(txt_C7.val());
            txt_CBal8 += parseInt(txt_C8.val());
            txt_CBal9 += parseInt(txt_C9.val());
            txt_CBal10 += parseInt(txt_C10.val());
            txt_CBal11 += parseInt(txt_C11.val());
            txt_CBal12 += parseInt(txt_C12.val());
            txt_CBal13 += parseInt(txt_C13.val());
            txt_CBal14 += parseInt(txt_C14.val());
            txt_CBal15 += parseInt(txt_C15.val());


        }

    }

    var MaxBal1 = parseInt(parseInt($("#LblS1Available-" + index).prop('title')) - parseInt(txt_CBal1));
    var CurrBoQty = parseInt($("#LblS1BOQty-" + index).text());
    if ((parseInt(CurrBoQty) > parseInt(MaxBal1) ? parseInt(MaxBal1) : parseInt(CurrBoQty)) < parseInt(txt_C1.val()) && column == 1) {

        alert("Current Qty should be less than or equal to Balance Qty: " + (parseInt(CurrBoQty) > parseInt(MaxBal1) ? parseInt(MaxBal1) : parseInt(CurrBoQty)));
        txt_C1.val((parseInt(CurrBoQty) > parseInt(MaxBal1) ? parseInt(MaxBal1) : parseInt(CurrBoQty)));
    }

    var MaxBal2 = parseInt(parseInt($("#LblS2Available-" + index).prop('title')) - parseInt(txt_CBal2));
    var CurrBoQty = parseInt($("#LblS2BOQty-" + index).text());


    if ((parseInt(CurrBoQty) > parseInt(MaxBal2) ? parseInt(MaxBal2) : parseInt(CurrBoQty)) < parseInt(txt_C2.val()) && column == 2) {

        alert("Current Qty should be less than or equal to Balance Qty :" + (parseInt(CurrBoQty) > parseInt(MaxBal2) ? parseInt(MaxBal2) : parseInt(CurrBoQty)));
        txt_C2.val((parseInt(CurrBoQty) > parseInt(MaxBal2) ? parseInt(MaxBal2) : parseInt(CurrBoQty)));
    }

    var MaxBal3 = parseInt(parseInt($("#LblS3Available-" + index).prop('title')) - parseInt(txt_CBal3));
    var CurrBoQty = parseInt($("#LblS3BOQty-" + index).text());

    if (parseInt(CurrBoQty) > parseInt(MaxBal3) ? parseInt(MaxBal3) : parseInt(CurrBoQty) < parseInt(txt_C3.val()) && column == 3) {

        alert("Current Qty should be less than or equal to Balance Qty  :" + (parseInt(CurrBoQty) > parseInt(MaxBal3) ? parseInt(MaxBal3) : parseInt(CurrBoQty)));
        txt_C3.val((parseInt($("#LblS3BOQty-" + index).text()) > parseInt(MaxBal3) ? parseInt(MaxBal3) : parseInt($("#LblS3BOQty-" + index).text())));
    }

    var MaxBal4 = parseInt(parseInt($("#LblS4Available-" + index).prop('title')) - parseInt(txt_CBal4));
    var CurrBoQty = parseInt($("#LblS4BOQty-" + index).text());

    if ((parseInt(CurrBoQty) > parseInt(MaxBal4) ? parseInt(MaxBal4) : parseInt(CurrBoQty)) < parseInt(txt_C4.val()) && column == 4) {

        alert("Current Qty should be less than or equal to Balance Qty  :" + (parseInt(CurrBoQty) > parseInt(MaxBal4) ? parseInt(MaxBal4) : parseInt(CurrBoQty)));
        txt_C4.val((parseInt(CurrBoQty) > parseInt(MaxBal4) ? parseInt(MaxBal4) : parseInt(CurrBoQty)));
    }

    var MaxBal5 = parseInt(parseInt($("#LblS5Available-" + index).prop('title')) - parseInt(txt_CBal5));
    var CurrBoQty = parseInt($("#LblS5BOQty-" + index).text());

    if ((parseInt(CurrBoQty) > parseInt(MaxBal5) ? parseInt(MaxBal5) : parseInt(CurrBoQty)) < parseInt(txt_C5.val()) && column == 5) {

        alert("Current Qty should be less than or equal to Balance Qty  :" + (parseInt(CurrBoQty) > parseInt(MaxBal5) ? parseInt(MaxBal5) : parseInt(CurrBoQty)));
        txt_C3.val((parseInt(CurrBoQty) > parseInt(MaxBal5) ? parseInt(MaxBal5) : parseInt(CurrBoQty)));
    }

    var MaxBal6 = parseInt(parseInt($("#LblS6Available-" + index).prop('title')) - parseInt(txt_CBal6));
    var CurrBoQty = parseInt($("#LblS6BOQty-" + index).text());

    if ((parseInt(CurrBoQty) > parseInt(MaxBal6) ? parseInt(MaxBal6) : parseInt(CurrBoQty)) < parseInt(txt_C6.val()) && column == 6) {

        alert("Current Qty should be less than or equal to Balance Qty  :" + (parseInt(CurrBoQty) > parseInt(MaxBal6) ? parseInt(MaxBal6) : parseInt(CurrBoQty)));
        txt_C6.val((parseInt(CurrBoQty) > parseInt(MaxBal6) ? parseInt(MaxBal6) : parseInt(CurrBoQty)));
    }

    var MaxBal7 = parseInt(parseInt($("#LblS7Available-" + index).prop('title')) - parseInt(txt_CBal7));
    var CurrBoQty = parseInt($("#LblS6BOQty-" + index).text());

    if ((parseInt(CurrBoQty) > parseInt(MaxBal7) ? parseInt(MaxBal7) : parseInt(CurrBoQty)) < parseInt(txt_C7.val()) && column == 7) {

        alert("Current Qty should be less than or equal to Balance Qty :" + (parseInt(CurrBoQty) > parseInt(MaxBal7) ? parseInt(MaxBal7) : parseInt(CurrBoQty)));
        txt_C7.val((parseInt(CurrBoQty) > parseInt(MaxBal7) ? parseInt(MaxBal7) : parseInt(CurrBoQty)));
    }

    var MaxBal8 = parseInt(parseInt($("#LblS8Available-" + index).prop('title')) - parseInt(txt_CBal8));
    var CurrBoQty = parseInt($("#LblS8BOQty-" + index).text());

    if ((parseInt(CurrBoQty) > parseInt(MaxBal8) ? parseInt(MaxBal8) : parseInt(CurrBoQty)) < parseInt(txt_C8.val()) && column == 8) {

        alert("Current Qty should be less than or equal to Balance Qty :" + (parseInt(CurrBoQty) > parseInt(MaxBal8) ? parseInt(MaxBal8) : parseInt(CurrBoQty)));
        txt_C8.val((parseInt(CurrBoQty) > parseInt(MaxBal8) ? parseInt(MaxBal8) : parseInt(CurrBoQty)));
    }


    var MaxBal9 = parseInt(parseInt($("#LblS9Available-" + index).prop('title')) - parseInt(txt_CBal9));
    var CurrBoQty = parseInt($("#LblS9BOQty-" + index).text());

    if ((parseInt(CurrBoQty) > parseInt(MaxBal9) ? parseInt(MaxBal9) : parseInt(CurrBoQty)) < parseInt(txt_C9.val()) && column == 9) {

        alert("Current Qty should be less than or equal to Balance Qty :" + (parseInt(CurrBoQty) > parseInt(MaxBal9) ? parseInt(MaxBal9) : parseInt(CurrBoQty)));
        txt_C9.val((parseInt(CurrBoQty) > parseInt(MaxBal9) ? parseInt(MaxBal9) : parseInt(CurrBoQty)));
    }


    var MaxBal10 = parseInt(parseInt($("#LblS10Available-" + index).prop('title')) - parseInt(txt_CBal10));
    var CurrBoQty = parseInt($("#LblS10BOQty-" + index).text());

    if ((parseInt(CurrBoQty) > parseInt(MaxBal10) ? parseInt(MaxBal10) : parseInt(CurrBoQty)) < parseInt(txt_C10.val()) && column == 10) {

        alert("Current Qty should be less than or equal to Balance Qty :" + (parseInt(CurrBoQty) > parseInt(MaxBal10) ? parseInt(MaxBal10) : parseInt(CurrBoQty)));
        txt_C10.val((parseInt(CurrBoQty) > parseInt(MaxBal10) ? parseInt(MaxBal10) : parseInt(CurrBoQty)));
    }

    var MaxBal11 = parseInt(parseInt($("#LblS11Available-" + index).prop('title')) - parseInt(txt_CBal11));
    var CurrBoQty = parseInt($("#LblS11BOQty-" + index).text());

    if ((parseInt(CurrBoQty) > parseInt(MaxBal11) ? parseInt(MaxBal11) : parseInt(CurrBoQty)) < parseInt(txt_C11.val()) && column == 11) {

        alert("Current Qty should be less than or equal to Balance Qty :" + (parseInt(CurrBoQty) > parseInt(MaxBal11) ? parseInt(MaxBal11) : parseInt(CurrBoQty)));
        txt_C11.val((parseInt(CurrBoQty) > parseInt(MaxBal11) ? parseInt(MaxBal11) : parseInt(CurrBoQty)));
    }

    var MaxBal12 = parseInt(parseInt($("#LblS12Available-" + index).prop('title')) - parseInt(txt_CBal12));
    var CurrBoQty = parseInt($("#LblS12BOQty-" + index).text());
    if ((parseInt(CurrBoQty) > parseInt(MaxBal12) ? parseInt(MaxBal12) : parseInt(CurrBoQty)) < parseInt(txt_C12.val()) && column == 12) {

        alert("Current Qty should be less than or equal to Balance Qty :" + (parseInt(CurrBoQty) > parseInt(MaxBal12) ? parseInt(MaxBal12) : parseInt(CurrBoQty)));
        txt_C12.val((parseInt(CurrBoQty) > parseInt(MaxBal12) ? parseInt(MaxBal12) : parseInt(CurrBoQty)));
    }

    CalculateallfieldOFgrid(index);
}

function restrictInputWithDot(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27 || (code >= 36 && code <= 38) || code == 40) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
        if (character.match(restrictionType)) {
            if (checkdot == 1 && character == ".") {
                return false;//!isNaN(myfield.value.toString() + character);
            } else {
                return true;
            }
        } else {
            return false;
        }
    }
}

function restrictInput(myfield, e, restrictionType) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27 || (code >= 36 && code <= 38) || code == 40) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
        if (character.match(restrictionType)) {
            return true;

        } else {
            return false;
        }
    }
}


function ChangeEventStyle(Ch_ordNo) {

    var CheckedStyler = $(".cStyle:checked").length;
    var AllStyle = $(".cStyle").length;
    if (AllStyle == CheckedStyler) {
        $("#StyleSelAll").prop("checked", true);
    }
    else {
        $("#StyleSelAll").prop("checked", false);
    }

    var text = "";
    var StyleID = "";

    $('.cStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        StyleID += $(this).val().trim() + ',';
    });

    if (Ch_ordNo == "")
        BindKeyNUmber($('#DDBuyer').val(), StyleID, 0, "");
    else
        BindKeyNUmber($('#DDBuyer').val(), StyleID, 1, Ch_ordNo);

    text = text.substring(0, text.length - 1);
    $("#TxtStyle").val(text);
    $('#TxtStyle').prop('title', text);
    // $("#TxtStyle").title(text);
}
function ChangeEventKeyNo(Ch_ordNo) {


    var CheckedKeyNo = $(".cKeyNumber:checked").length;
    var AllKeyNUmber = $(".cKeyNumber").length;

    if (AllKeyNUmber == CheckedKeyNo) {
        $("#KeyNumberSelAll").prop("checked", true);
    }
    else {
        $("#KeyNumberSelAll").prop("checked", false);
    }

    var text = "";
    var Keynos = "";

    $('.cKeyNumber:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Keynos += $(this).val().trim() + ',';

    });


    text = text.substring(0, text.length - 1);

    $("#TxtKeyNumber").val(text);

    $('#TxtKeyNumber').prop('title', text);
    var count = $("[name='KeyNumber']:checked").length;
    if (count == 0) {
        BindGrid('', '');

    } else {
        BindPONumber(Keynos, 0);
        if (Ch_ordNo == "")
            BindGrid(Keynos, '');
        // else
        // BindGridOnedit();

    }
    // $("#TxtKeyNumber").title(text);

    if ($("#Btn_Save").val() != 'Update')
        $("#BtnEdpWise").show();
}
function ChangeEventPONo() {

    var CheckedPONo = $(".cPONumber:checked").length;
    var AllPONO = $(".cPONumber").length;

    if (AllPONO == CheckedPONo) {
        $("#PONumberSelAll").prop("checked", true);
    }
    else {
        $("#PONumberSelAll").prop("checked", false);
    }

    var text = "";
    var Keynos = "";

    $('.cKeyNumber:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Keynos += $(this).val().trim() + ',';

    });


    BindGrid(Keynos, '');

    var count = $("[name='PONUMber']:checked").length;


    var PONoText = "";
    var PONoVal = "";
    $('.cPONumber:checked').each(function () {
        PONoText += $(this)[0].nextSibling.nodeValue.trim() + ',';
        PONoVal += $(this).val().trim() + ',';

    });

    PONoText = PONoText.substring(0, PONoText.length - 1);

    $("#TxtPONo").val(PONoText);
    $('#TxtPONo').prop('title', PONoText);

}

function GetJobberAddress(jobber) {


    $.ajax(
    {

        type: "GET",
        url: URL + "/GetJobberAddress",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { jobber: JSON.stringify(jobber) },
        dataType: "json",
        success: function (r) {

            $("#LblJobberAddress").text(r.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function ConvertInFormat(CurrDate) {
    var m_names = new Array("Jan", "Feb", "Mar",
    "Apr", "May", "Jun", "Jul", "Aug", "Sep",
    "Oct", "Nov", "Dec");

    var d = CurrDate;
    var curr_date = d.getDate();
    var curr_month = d.getMonth();
    var curr_year = d.getFullYear();
    //document.write(curr_date + "-" + m_names[curr_month]
    //+ "-" + curr_year);
    var newDate = (curr_date + "-" + m_names[curr_month]
          + "-" + curr_year);
    return newDate;
}
function BindParty() {
    $('#DDLParty').find('option').remove();
    var Compcode = $("#HCompcode").val();

    if ($("#CheckImport").val() == 0)
        var POProcessType = $("#HDeptId").val();
    else
        var POProcessType = "31";


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindParty",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(Compcode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLParty').append($("<option></option>").attr("value", this.Id).text(this.Name));



            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindChallan() {
    $('#DDLChallanno').find('option').remove();

    var PartyId = $('#DDLParty').find("option:selected").val();
    var Compcode = $("#HCompcode").val();
    if ($("#CheckImport").val() == 0)
        var POProcessType = $("#HDeptId").val();
    else
        var POProcessType = "31";

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindChallanNo",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(Compcode), PartyId: JSON.stringify(PartyId), PoProcessType: JSON.stringify(POProcessType) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLChallanno').append($("<option></option>").attr("value", this.ChordNo).text(this.ChordNo));



            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function EdiTChallan() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSearchChallan").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ChkSelectCh" + CurrRow).prop('checked') == true;
        if (check == true) {
            var Ch_Ord_No = $('#GrdSearchChallan').jqGrid("getCell", CurrRow, 'Ch_Ord_No');
        }
    }

    var Deptid = $("#HDeptId").val();
    //   Ch_OrdNo: JSON.stringify(Ch_Ord_No) ,Deptid:JSON.stringify(Deptid),TypeFlag:JSON.stringify(1)
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindEditChallan1",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            //  alert("asdasf");
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindSearchBoxGrid(Challanno, PartyId, Compcode, POProcessType, ChallanDate) {

    if ($("#CheckImport").val() == 0)
        POProcessType = POProcessType;
    else
        POProcessType = "31";

    $('#GrdSearchChallan').jqGrid('GridUnload');
    $("#GrdSearchChallan").jqGrid({
        url: URL + "/BindJquerySearchGrid",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Ch_ordNo: Challanno.trim(), CompCode: Compcode, POProcessType: POProcessType, PartyId: PartyId, Ch_ordDate: ChallanDate, PopupType: 1 },
        colNames: ['', 'Party Name', 'Challan No', 'Key Number', 'STYLE NO'],
        colModel: [
            {
                name: 'Check_Box', index: 'Check_Box', editable: false, search: false, width: 20, align: 'center', resizable: false, edittype: 'checkbox',
                formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxSearcFormatter, sortable: false
            },
              { name: 'PartyName', index: 'PartyName', width: 80, align: 'left', editable: false, search: true },
              { name: 'Ch_Ord_No', index: 'Ch_Ord_No', width: 60, align: 'left', editable: false, search: true },
              { name: 'keyNo', index: 'keyNo', width: 50, align: 'left', editable: false, search: true },
              { name: 'STYLENO', index: 'STYLENO', width: 50, align: 'left', editable: false, search: true },

        ],
        viewrecords: true,
        height: 230,
        pager: '#GrdSearchChallanPagging',
        width: 600,
        rowNum: 200,
        rowList: [200, 400],
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
        //multiselect: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,

        },
        onSelectRow: function (rowId, status, e) {
            var Ch_Ord_No = $('#GrdSearchChallan').jqGrid("getCell", rowId, 'Ch_Ord_No');
            document.getElementById('<%=HSelectedChalan.ClientID %>').value = Ch_Ord_No;

            if (rowId == lastSel) {
                $(this).jqGrid("resetSelection");
                lastSel = undefined;
                status = false;
            } else {
                lastSel = rowId;
            }
        },

        beforeSelectRow: function (rowid, e) {
            jQuery("#GrdSearchChallan").jqGrid('resetSelection');
            return (true);
        }
    });
    jQuery("#GrdSearchChallan").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
function checkboxSearcFormatter(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ChkSelectCh' + options.rowId + '" onclick="checkBoxrowch(' + options.rowId + ',this)" class="checkch" name="checkboxIsCCchh" >';
}
function OpenSearchPopup() {
    $("#SearchGrid").dialog({
        //title: "Search GRN No",
        width: 660,
        height: 450,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center']

    });
    $('#SearchGrid').dialog('open');


}
var rowCount = 0;
function addMoreRows() {

    var rowCount = $('#TblCartonDet tr').length - 3;

    rowCount++;

    var recRow = '  <tr id="rowCount' + rowCount + '">';
    recRow = recRow + '<td style="text-align: left;"> <Label id="LblInvoiceNo' + rowCount + '" name="InvoivceNo">' + $("#DDLInvNo option:selected").text() + ' </label> </td>';
    recRow = recRow + '<td style="text-align: left;"> <Label id="LblType' + rowCount + '" name="Type">' + $("#TxtType").val() + ' </label> </td>';
    recRow = recRow + '<td style="text-align: left;"> <Label id="LblDesc' + rowCount + '" name="Desc">' + $("#DDLDesc option:selected").text() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblLength' + rowCount + '" name="Length">' + $("#TxtLength").val() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblWidth' + rowCount + '" name="Width">' + $("#TxtWidth").val() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblHeight' + rowCount + '" name="Height">' + $("#TxtHeight").val() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblUOM' + rowCount + '" name="UOM">' + $("#TxtUOM").val() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblCartns' + rowCount + '" name="Cartns">' + $("#TxtCartons").val() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblVolWeight' + rowCount + '" name="VolWeight">' + $("#TxtVolWeight").val() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblGrossWeight' + rowCount + '" name="GrossWeight">' + $("#TxtGWeight").val() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblNetWeight' + rowCount + '" name="NetWeight">' + $("#TxtNetWeight").val() + '</label> </td>';
    recRow = recRow + '<td> <Label id="LblNetNetWeight' + rowCount + '" name="NetNetWeight">' + $("#TxtNetNetWeight").val() + ' </label> </td>';
    recRow = recRow + '<td> <Label id="LblCBM' + rowCount + '" name="CBM">' + $("#TxtCBM").val() + ' </label> </td>';
    recRow = recRow + '<td><img src="../../../../images/Delete.png" style="width:14px;height:14px" id="Del' + rowCount + '" onClick="DeleteRow(' + rowCount + ')"/></td>';
    recRow = recRow + ' </tr>';

    $('#TblCartonDet').append(recRow);

}
function BindCurrency() {
    $('#RCBCurrency').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCurrency",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $('#RCBCurrency').append($("<option></option>").attr("value", 0).text("-Select-"));

            $.each(response.d, function () {
                if (this.Currency == 'US$')
                    $('#RCBCurrency').append($("<option selected='selected'></option>").attr("value", this.Currency).text(this.Currency));
                else
                    $('#RCBCurrency').append($("<option></option>").attr("value", this.Currency).text(this.Currency));
            });

            BindCRate();
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function GetChallandate() {

    $('#ddlChallanDt').find('option').remove();

    var Cdate = "";
    var cnt = 0
    $.ajax({

        type: "GET",
        url: URL + "/BindChallanDate",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                if (cnt == 0) {
                    $("#LblChallanDate").text(this.CDate);
                    $("#HCurrentDate").val(this.CDate);
                }
                cnt = cnt + 1;
                $('#ddlChallanDt').append($("<option></option>").attr("value", this.CDate).text(this.CDate));
            });
            if (cnt > 1) {
                $('#ddlChallanDt').show();
                $('#LblChallanDate').hide();
            }
            else {
                $('#ddlChallanDt').hide();
                $('#LblChallanDate').show();
            }
        }

        //type: 'POST', DDBuyer
        //url: URL + "/BindChallanDate",
        //data: {},
        //contentType: 'application/json; charset=utf-8',
        //dataType: 'json',     
        //success: function (r) {
        //    $("#LblChallanDate").text(r.d);
        //    $("#HCurrentDate").val(r.d);
        //}
    });

}

function BindCRate() {
    var CurrName = $('#RCBCurrency').attr("Option", "Selected").val();
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindCurrRate",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { CurrName: JSON.stringify(CurrName) },
        dataType: "json",
        success: function (r) {
            $("#TxtCurrencyRate").val(r.d);
            $("#HActualRate").val(r.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function CheckOriginalrate() {

    var currRate = $("#TxtCurrencyRate").val();
    var Actualrate = $("#HActualRate").val();

    var CalMargin = parseFloat(Actualrate) + (parseFloat(Actualrate) * 10) / 100;

    if (parseFloat(currRate) > CalMargin) {
        alert("Currency rate more than 10%  of actual rate  : " + Actualrate);
    }
}
function BindBuyerAddress() {

    $('#RCBBuyerAddress').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindBuyerAddress",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $('#RCBBuyerAddress').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#RCBBuyerAddress').append($("<option></option>").attr("value", this.Id).text(this.NAME));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindCountry() {

    $('#RCBFinalDestination').find('option').remove();

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindCountry",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $('#RCBFinalDestination').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#RCBFinalDestination').append($("<option></option>").attr("value", this.Id).text(this.Country));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function SaveMainGrid() {
    var AllEdpNo = $("#HallselEdps").val();
    var GridJdata = GetMainGridData();

    var manuPremises = $('#MainProdPremises').find("option:selected").val();

    var WorkFrom = $('#MainWorkFrom').find("option:selected").val();

    var GridJdataCart = gettableData();
    var Challnano = $("#LblChallanNo").text();
    var Compcode = $("#HCompcode").val();

    var Ch_date = $("#LblChallanDate").text();
    var BuyerName = $('#DDBuyer').find("option:selected").text()

    var UpdateFlag = "0";
    if ($("#Btn_Save").val() == "Update")
        UpdateFlag = "1";

    var AliasCompany = '0';
    //if ($("#DDLCompany").igCombo("value").length > 0)
    AliasCompany = $("#DDLCompany").igCombo("value");

    if (AliasCompany == '0' || AliasCompany == '') {
        alert("Select Company");
        $("#btnSaveRateCheck").show();
        return;
    }


    $.ajax({
        type: 'POST',
        url: URL + "/SaveMainGrid",
        data: "{GridJdatam:" + JSON.stringify(GridJdata) + ",manuPremises:" + JSON.stringify(manuPremises) + ",AllEdpNo:"
            + JSON.stringify(AllEdpNo) + ",WorkFrom:" + JSON.stringify(WorkFrom) + ",GridJdata:"
            + JSON.stringify(GridJdataCart) + ",CartonChallanNo:" + JSON.stringify(Challnano) + ",Compcode:" + JSON.stringify(Compcode)
            + ",UpdateFlag:" + JSON.stringify(UpdateFlag) + ",ChallanDt:" + JSON.stringify(Ch_date)
            + ",BuyerName:" + JSON.stringify(BuyerName) + ",AliasCompany:" + JSON.stringify(AliasCompany) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            // if (parseInt(r.d) > 0) {

            alert("Record saved successfully");
            PrintChallan(r.d);
            window.location.replace("ShipmentOrder.aspx?Dept_Id=" + $("#HDeptId").val() + "");

            // SaveTableDataShipment();
            // }
            //alert("Record saved Sucessfully !");
        }
    });

}

function GetMainGridData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();
    var OwnVehcle = 0;
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var check = $("#ChkSelect" + CurrRow).prop('checked') == true;

        var OwnVehicle = $("input[type='ChkOwnVehicle']").val();
        if ($('#ChkOwnVehicle').prop('checked')) {
            OwnVehcle = 1;
        }

        var ChkCourier = $("input[type='ChkCourier']").val();
        if ($('#ChkCourier').prop('checked')) {
            ChkCourier = 1;
        }

        if (check == true) {

            GridJdata[Arrindex] = {

                "KeyNo": $("#LblKey-" + CurrRow).text()
                , "Print": $('#GrdShipmentChallanDetail').jqGrid('getCell', CurrRow, 'PrintID')
                , "Colour": $('#GrdShipmentChallanDetail').jqGrid('getCell', CurrRow, 'ColorID')
                , "ChallanNo": $("#LblChallanNo").text()
                , "CurrQty1": $("#TxtS1Currrent-" + CurrRow).val()
                , "CurrQty2": $("#TxtS2Currrent-" + CurrRow).val()
                , "CurrQty3": $("#TxtS3Currrent-" + CurrRow).val()
                , "CurrQty4": $("#TxtS4Currrent-" + CurrRow).val()
                , "CurrQty5": $("#TxtS5Currrent-" + CurrRow).val()
                , "CurrQty6": $("#TxtS6Currrent-" + CurrRow).val()
                , "CurrQty7": $("#TxtS7Currrent-" + CurrRow).val()
                , "CurrQty8": $("#TxtS8Currrent-" + CurrRow).val()
                , "CurrQty9": $("#TxtS9Currrent-" + CurrRow).val()
                , "CurrQty10": $("#TxtS10Currrent-" + CurrRow).val()
                , "CurrQty11": $("#TxtS11Currrent-" + CurrRow).val()
                , "CurrQty12": $("#TxtS12Currrent-" + CurrRow).val()
                , "CurrQty13": $("#TxtS13Currrent-" + CurrRow).val()
                , "CurrQty14": $("#TxtS14Currrent-" + CurrRow).val()
                , "CurrQty15": $("#TxtS15Currrent-" + CurrRow).val()
                , "Rate": $("#TxtRate-" + CurrRow).val()
                , "CartnFrom": $("#Textcontfr-" + CurrRow).val()
                , "CartnTo": $("#Textcontto-" + CurrRow).val()
                , "Status": $('#DllInvoice-' + CurrRow).find("option:selected").text()
                , "PoProcessType": $("#HDeptId").val()
                , "Remarks": $("#TxtRemarks").val()
                , "OrderDate": $("#LblChallanDate").text()
                , "CompCode": $("#HCompcode").val()
                , "InvoiceNo": $("#Invno-" + CurrRow).val()
                , "GSTInvoiceNo": $("#GSTInvno-" + CurrRow).val()
                , "Jobber": $("#DDLJobber").attr("Option", "Selected").val()
                , "ComputerName": "1321244"
                , "LoginName": $("#HLoginName").val()
                , "VehicleNo": $("#TxtVehicleNo").val()
                , "Currency": $("#RCBCurrency :selected").text()
                , "CurrRate": $("#TxtCurrencyRate").val()
                , "BuyerAddress": $("#RCBBuyerAddress :selected").val()
                , "Duty": $("#TxtDuty").val()
                , "Stax": $("#TxtStax").val()
                , "Disc_Per": $("#TxtDiscount").val()
                , "Freight": $("#TxtFreight").val()
                , "Penalty": $("#TxtPenalty").val()
                , "ShippedMode": $("#RCBShippedMode :selected").text()
                , "ContainerNo": $("#TxtContainerNo").val()
                , "DriverName": $("#TxtDriverName").val()
                , "DriverID": $("#TxtDriverID").val()
                , "FinalDestination": $("#RCBFinalDestination :selected").val()
                , "OwnVehicle": OwnVehcle
                , "FreightType": $("#RCBFreight :selected").val()
                , "ActCompcode": $('#DDLProdPremises-' + CurrRow).find("option:selected").val()
                , "BalCurrent": $("#LblTotCurrrent-" + CurrRow).text()
                , "PoNumber": $("#LblPONo-" + CurrRow).text()
                , "DESCRIPTION": $("#LblDesc-" + CurrRow).text()
                , "EDPGroup": $("#LblEDPGroup-" + CurrRow).text()
                , "Disc_HeadType": $("#ddl_Disc_head").find("option:selected").val()
                , "InvoiceDt": $("#InvDt-" + CurrRow).val()
                , "GSTInvoiceDt": $("#GSTInvDt-" + CurrRow).val()
                , "chkTobePrint": $("#chkTobePrint").prop("checked") == true ? 1 : 0
                , "ChkCourier": ChkCourier
                , "StyleID": $('#GrdShipmentChallanDetail').jqGrid('getCell', CurrRow, 'StyleID')
                , "GACDate": $("#txtGACDate-" + CurrRow).val()
            }
            Arrindex += 1;
        }
    }

    return GridJdata;
}
function gettableData() {

    var GridJdata = new Array();
    var rowCount = $('#TblCartonDet tr').length;

    var Arrindex = 0;
    var CurrRow = 1;
    //for (var j = 3; j < rowCount; j++) {

    GridJdata[Arrindex] = {
        "InvoiceNO": ""
       , "Type": ""
       , "Desc": ""
       , "Length": ""
       , "Width": ""
       , "Height": ""
       , "Uom": ""
       , "Cartns": ""
       , "VolWeight": ""
       , "GrossWeight": $('#txtTotalGrossW').val()
       , "NetWeight": $('#txtTotalNetW').val()
       , "NetNetWeight": ""
       , "CBM": $('#txtTotalCBM').val()
    }
    Arrindex += 1;
    CurrRow += 1;
    //}

    //for (var j = 3; j < rowCount; j++) {

    //    GridJdata[Arrindex] = {
    //        "InvoiceNO": ($('#LblInvoiceNo' + CurrRow).text() == "" ? "0" : $('#LblInvoiceNo' + CurrRow).text())
    //       , "Type": ($('#LblType' + CurrRow).text() == "" ? "0" : $('#LblType' + CurrRow).text())
    //       , "Desc": ($('#LblDesc' + CurrRow).text() == "" ? "0" : $('#LblDesc' + CurrRow).text())
    //       , "Length": ($('#LblLength' + CurrRow).text() == "" ? "0" : $('#LblLength' + CurrRow).text())
    //       , "Width": ($('#LblWidth' + CurrRow).text() == "" ? "0" : $('#LblWidth' + CurrRow).text())
    //       , "Height": ($('#LblHeight' + CurrRow).text() == "" ? "0" : $('#LblHeight' + CurrRow).text())
    //       , "Uom": ($('#LblUOM' + CurrRow).text() == "" ? "0" : $('#LblUOM' + CurrRow).text())
    //       , "Cartns": ($('#LblCartns' + CurrRow).text() == "" ? "0" : $('#LblCartns' + CurrRow).text())
    //       , "VolWeight": ($('#LblVolWeight' + CurrRow).text() == "" ? "0" : $('#LblVolWeight' + CurrRow).text())
    //       , "GrossWeight": ($('#LblGrossWeight' + CurrRow).text() == "" ? "0" : $('#LblGrossWeight' + CurrRow).text())
    //       , "NetWeight": ($('#LblNetWeight' + CurrRow).text() == "" ? "0" : $('#LblNetWeight' + CurrRow).text())
    //       , "NetNetWeight": ($('#LblNetNetWeight' + CurrRow).text() == "" ? "0" : $('#LblNetNetWeight' + CurrRow).text())
    //       , "CBM": ($('#LblCBM' + CurrRow).text() == "" ? "0" : $('#LblCBM' + CurrRow).text())
    //    }
    //    Arrindex += 1;
    //    CurrRow += 1;
    //}
    return GridJdata;

}
function SaveTableDataShipment() {

    var GridJdata = gettableData();
    var Challnano = $("#LblChallanNo").text();
    var Compcode = $("#HCompcode").val();

    $.ajax({
        type: 'POST',
        url: URL + "/InsertData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",CartonChallanNo:" + JSON.stringify(Challnano) + ",Compcode:" + JSON.stringify(Compcode) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            if (r.d != "") {
                alert("Record saved successfully");
                PrintChallan(r.d);
                window.location.replace("ShipmentOrder.aspx?Dept_Id=" + $("#HDeptId").val() + "");
            }
            else
                alert("Some error ocuur !");

            //alert("Record saved Sucessfully !");
        }
    });
}
var AllInvoice = "";
var AllDesc = "";
function BindAllInvoiceDesc() {

    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();

    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;
        var check = $("#ChkSelect" + CurrRow).prop('checked') == true;

        var Txtinvoice = $("#Invno-" + CurrRow).val();
        var lblItemDesc = $("#LblDesc-" + CurrRow).text();
        if (check == true) {

            if (AllInvoice.indexOf(Txtinvoice) < 0) {
                AllInvoice += Txtinvoice + ",";
                $('#DDLInvNo').append($("<option></option>").attr("value", Txtinvoice).text(Txtinvoice));
            }


            if (AllDesc.indexOf(lblItemDesc) < 0) {
                AllDesc += lblItemDesc + ",";
                $('#DDLDesc').append($("<option></option>").attr("value", lblItemDesc).text(lblItemDesc));
            }
        }
    }
}
function CheckHover() {
    CheckHoverEvent = 1;
}
function CheckKeyHover() {

    CheckHoverKeyEvent = 1;
}
function CheckPOHover() {

    CheckHoverPOEvent = 1;
}

function DeleteRow(id) {
    // $('#rowCount' + id).remove();
    var TblRowCount = $('#TblCartonDet tr').length - 3;
    var rowCount = 0;
    var recRow = "";

    for (var row = 1; row <= TblRowCount; row++) {



        if (id == row)
            continue;

        rowCount++;

        recRow += '  <tr id="rowCount' + rowCount + '">';
        recRow = recRow + '<td style="text-align: left;"> <Label id="LblInvoiceNo' + rowCount + '" name="InvoivceNo">' + $('#LblInvoiceNo' + row).text() + ' </label> </td>';
        recRow = recRow + '<td style="text-align: left;"> <Label id="LblType' + rowCount + '" name="Type">' + $('#LblType' + row).text() + ' </label> </td>';
        recRow = recRow + '<td style="text-align: left;"> <Label id="LblDesc' + rowCount + '" name="Desc">' + $('#LblDesc' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblLength' + rowCount + '" name="Length">' + $('#LblLength' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblWidth' + rowCount + '" name="Width">' + $('#LblWidth' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblHeight' + rowCount + '" name="Height">' + $('#LblHeight' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblUOM' + rowCount + '" name="UOM">' + $('#LblUOM' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblCartns' + rowCount + '" name="Cartns">' + $('#LblCartns' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblVolWeight' + rowCount + '" name="VolWeight">' + $('#LblVolWeight' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblGrossWeight' + rowCount + '" name="GrossWeight">' + $('#LblGrossWeight' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblNetWeight' + rowCount + '" name="NetWeight">' + $('#LblNetWeight' + row).text() + '</label> </td>';
        recRow = recRow + '<td> <Label id="LblNetNetWeight' + rowCount + '" name="NetNetWeight">' + $('#LblNetNetWeight' + row).text() + ' </label> </td>';
        recRow = recRow + '<td> <Label id="LblCBM' + rowCount + '" name="CBM">' + $('#LblCBM' + row).text() + ' </label> </td>';
        recRow = recRow + '<td><img src="../../../../images/Delete.png" style="width:14px;height:14px" id="Del' + rowCount + '" onClick="DeleteRow(' + rowCount + ')"/></td>';
        recRow = recRow + ' </tr>';


    }

    $("#TblCartonDet").find("tr:gt(2)").remove();
    $('#TblCartonDet').append(recRow);

}



function validQty(id, col) {

    CalclulateQty(1, id, col);

    var BoQty = parseInt(parseInt($("#LblS" + col + "BOQty-" + id).text()));
    var BoBalQty = parseInt(parseInt($("#LblS" + col + "BalBOQty-" + id).text()));
    var AvailBoQty = parseInt($("#LblS" + col + "Available-" + id).text());
    var CurrBoQty = parseInt($("#TxtS" + col + "Currrent-" + id).val());
    var AvailableTotal = parseInt($("#LblSTotAvailable-" + id).text());

    var TotCurrrent = parseInt($("#LblTotCurrrent-" + id).text());

    if (BoBalQty > 0)
        BoBalQty = BoBalQty + 10;

    //var FHRowID = $('#GrdShipmentChallanDetail').jqGrid("getCell", id, 'Row');
    //var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();
    //var TotColorWise = 0;
    //for (var j = 1; j <= idDetails.length; j++) {

    //    if (FHRowID == $('#GrdShipmentChallanDetail').jqGrid("getCell", j, 'Row')) {
    //        TotColorWise += RoundChk(parseInt($("#TxtS1Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS2Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS3Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS4Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS5Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS6Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS7Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS8Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS9Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS10Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS11Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS12Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS13Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS14Currrent-" + j).val()));
    //        TotColorWise += RoundChk(parseInt($("#TxtS15Currrent-" + j).val()));
    //    }
    //}

    //var TotalAvilabe = RoundChk($("#LblS1Available-" + k).prop('title')) +
    //RoundChk($("#LblS2Available-" + k).prop('title')) +
    //RoundChk($("#LblS3Available-" + k).prop('title')) +
    //RoundChk($("#LblS4Available-" + k).prop('title')) +
    //RoundChk($("#LblS5Available-" + k).prop('title')) +
    //RoundChk($("#LblS6Available-" + k).prop('title')) +
    //RoundChk($("#LblS7Available-" + k).prop('title')) +
    //RoundChk($("#LblS8Available-" + k).prop('title')) +
    //RoundChk($("#LblS9Available-" + k).prop('title')) +
    //RoundChk($("#LblS10Available-" + k).prop('title')) +
    //RoundChk($("#LblS11Available-" + k).prop('title')) +
    //RoundChk($("#LblS12Available-" + k).prop('title')) +
    //RoundChk($("#LblS13Available-" + k).prop('title')) +
    //RoundChk($("#LblS14Available-" + k).prop('title')) +
    //RoundChk($("#LblS15Available-" + k).prop('title'));


    // As per discuss with shyam sir, Dillip and pawan sir Size wise production not manage only maintain Bo Qty and Overall production Qty.. 
    if (CurrBoQty > AvailableTotal) {
        alert('Current Qty can`t be greater than Total Available Qty :' + AvailableTotal)
        $("#TxtS" + col + "Currrent-" + id).val(0);
    }

    else if (BoBalQty < CurrBoQty) {
        alert('Current Qty can`t be greater than Buyer Order Qty :' + BoBalQty)
        $("#TxtS" + col + "Currrent-" + id).val(0);
    }

    //var balQty = 0
    //BoQty = BoBalQty;

    //if (BoQty < AvailBoQty) {
    //    balQty = BoQty;
    //}
    //else {
    //    balQty = AvailBoQty;
    //}

    //if (AvailBoQty < CurrBoQty) {
    //    alert('Current Qty can`t be greater than  available Qty :' + AvailBoQty)
    //    $("#TxtS" + col + "Currrent-" + id).val(0);
    //    //CurrBoQty = AvailableTotal;
    //}
    //else if (BoBalQty >= CurrBoQty) {
    //    if (AvailableTotal < CurrBoQty) {
    //        alert('Current Qty can`t be greater than  total available Qty :' + AvailableTotal)
    //        $("#TxtS" + col + "Currrent-" + id).val(0);
    //        //CurrBoQty = AvailableTotal;
    //    }
    //}
    //else {
    //    alert('Current Qty can`t be greater than  Balance Qty : ' + BoBalQty)
    //    $("#TxtS" + col + "Currrent-" + id).val(0);
    //}


    CalclulateQty();
    BOBalQty(0);
}


function RoundChk(value) {
    if (value < 0)
        return 0
    else
        return value
}

function CalclulateQty(act, r, c) {

    var FHRowID = 0;
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();
    for (var i = 1; i <= idDetails.length; i++) {

        //   if (FHRowID != $('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'Row')) {

        FHRowID = $('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'Row');
        var C1 = 0;
        var C2 = 0;
        var C3 = 0;
        var C4 = 0;
        var C5 = 0;
        var C6 = 0;
        var C7 = 0;
        var C8 = 0;
        var C9 = 0;
        var C10 = 0;
        var C11 = 0;
        var C12 = 0;
        var C13 = 0;
        var C14 = 0;
        var C15 = 0;

        var TotC1 = 0;
        var TotC2 = 0;
        var TotC3 = 0;
        var TotC4 = 0;
        var TotC5 = 0;
        var TotC6 = 0;
        var TotC7 = 0;
        var TotC8 = 0;
        var TotC9 = 0;
        var TotC10 = 0;
        var TotC11 = 0;
        var TotC12 = 0;
        var TotC13 = 0;
        var TotC14 = 0;
        var TotC15 = 0;

        for (var j = 1; j <= idDetails.length; j++) {

            if (FHRowID == $('#GrdShipmentChallanDetail').jqGrid("getCell", j, 'Row')) {

                if (r == j) {
                    TotC1 += RoundChk(((c == 1) ? 0 : parseInt($("#TxtS1Currrent-" + j).val())));
                    TotC2 += RoundChk(((c == 2) ? 0 : parseInt($("#TxtS2Currrent-" + j).val())));
                    TotC3 += RoundChk(((c == 3) ? 0 : parseInt($("#TxtS3Currrent-" + j).val())));
                    TotC4 += RoundChk(((c == 4) ? 0 : parseInt($("#TxtS4Currrent-" + j).val())));
                    TotC5 += RoundChk(((c == 5) ? 0 : parseInt($("#TxtS5Currrent-" + j).val())));
                    TotC6 += RoundChk(((c == 6) ? 0 : parseInt($("#TxtS6Currrent-" + j).val())));
                    TotC7 += RoundChk(((c == 7) ? 0 : parseInt($("#TxtS7Currrent-" + j).val())));
                    TotC8 += RoundChk(((c == 8) ? 0 : parseInt($("#TxtS8Currrent-" + j).val())));
                    TotC9 += RoundChk(((c == 9) ? 0 : parseInt($("#TxtS9Currrent-" + j).val())));
                    TotC10 += RoundChk(((c == 10) ? 0 : parseInt($("#TxtS10Currrent-" + j).val())));
                    TotC11 += RoundChk(((c == 11) ? 0 : parseInt($("#TxtS11Currrent-" + j).val())));
                    TotC12 += RoundChk(((c == 12) ? 0 : parseInt($("#TxtS12Currrent-" + j).val())));
                    TotC13 += RoundChk(((c == 13) ? 0 : parseInt($("#TxtS13Currrent-" + j).val())));
                    TotC14 += RoundChk(((c == 14) ? 0 : parseInt($("#TxtS14Currrent-" + j).val())));
                    TotC15 += RoundChk(((c == 15) ? 0 : parseInt($("#TxtS15Currrent-" + j).val())));

                    //alert($("#TxtS5Currrent-" + j).val());

                    C1 = RoundChk(parseInt($("#TxtS1Currrent-" + j).val()));
                    C2 = RoundChk(parseInt($("#TxtS2Currrent-" + j).val()));
                    C3 = RoundChk(parseInt($("#TxtS3Currrent-" + j).val()));
                    C4 = RoundChk(parseInt($("#TxtS4Currrent-" + j).val()));
                    C5 = RoundChk(parseInt($("#TxtS5Currrent-" + j).val()));
                    C6 = RoundChk(parseInt($("#TxtS6Currrent-" + j).val()));
                    C7 = RoundChk(parseInt($("#TxtS7Currrent-" + j).val()));
                    C8 = RoundChk(parseInt($("#TxtS8Currrent-" + j).val()));
                    C9 = RoundChk(parseInt($("#TxtS9Currrent-" + j).val()));
                    C10 = RoundChk(parseInt($("#TxtS10Currrent-" + j).val()));
                    C11 = RoundChk(parseInt($("#TxtS11Currrent-" + j).val()));
                    C12 = RoundChk(parseInt($("#TxtS12Currrent-" + j).val()));
                    C13 = RoundChk(parseInt($("#TxtS13Currrent-" + j).val()));
                    C14 = RoundChk(parseInt($("#TxtS14Currrent-" + j).val()));
                    C15 = RoundChk(parseInt($("#TxtS15Currrent-" + j).val()));

                }
                else {
                    TotC1 += RoundChk(parseInt($("#TxtS1Currrent-" + j).val()));
                    TotC2 += RoundChk(parseInt($("#TxtS2Currrent-" + j).val()));
                    TotC3 += RoundChk(parseInt($("#TxtS3Currrent-" + j).val()));
                    TotC4 += RoundChk(parseInt($("#TxtS4Currrent-" + j).val()));
                    TotC5 += RoundChk(parseInt($("#TxtS5Currrent-" + j).val()));
                    TotC6 += RoundChk(parseInt($("#TxtS6Currrent-" + j).val()));
                    TotC7 += RoundChk(parseInt($("#TxtS7Currrent-" + j).val()));
                    TotC8 += RoundChk(parseInt($("#TxtS8Currrent-" + j).val()));
                    TotC9 += RoundChk(parseInt($("#TxtS9Currrent-" + j).val()));
                    TotC10 += RoundChk(parseInt($("#TxtS10Currrent-" + j).val()));
                    TotC11 += RoundChk(parseInt($("#TxtS11Currrent-" + j).val()));
                    TotC12 += RoundChk(parseInt($("#TxtS12Currrent-" + j).val()));
                    TotC13 += RoundChk(parseInt($("#TxtS13Currrent-" + j).val()));
                    TotC14 += RoundChk(parseInt($("#TxtS14Currrent-" + j).val()));
                    TotC15 += RoundChk(parseInt($("#TxtS15Currrent-" + j).val()));
                }

                $("#LblTotCurrrent-" + j).text(C1 + C2 + C3 + C4 + C5 + C6 + C7 + C8 + C9 + C10 + C11 + C12 + C13 + C14 + C15);
            }
        }

        for (var k = 1; k <= idDetails.length; k++) {

            if (FHRowID == $('#GrdShipmentChallanDetail').jqGrid("getCell", k, 'Row')) {
                $("#LblS1Available-" + k).text(($("#LblS1Available-" + k).prop('title') - TotC1));
                $("#LblS2Available-" + k).text(($("#LblS2Available-" + k).prop('title') - TotC2));
                $("#LblS3Available-" + k).text(($("#LblS3Available-" + k).prop('title') - TotC3));
                $("#LblS4Available-" + k).text(($("#LblS4Available-" + k).prop('title') - TotC4));
                $("#LblS5Available-" + k).text(($("#LblS5Available-" + k).prop('title') - TotC5));
                $("#LblS6Available-" + k).text(($("#LblS6Available-" + k).prop('title') - TotC6));
                $("#LblS7Available-" + k).text(($("#LblS7Available-" + k).prop('title') - TotC7));
                $("#LblS8Available-" + k).text(($("#LblS8Available-" + k).prop('title') - TotC8));
                $("#LblS9Available-" + k).text(($("#LblS9Available-" + k).prop('title') - TotC9));
                $("#LblS10Available-" + k).text(($("#LblS10Available-" + k).prop('title') - TotC10));
                $("#LblS11Available-" + k).text(($("#LblS11Available-" + k).prop('title') - TotC11));
                $("#LblS12Available-" + k).text(($("#LblS12Available-" + k).prop('title') - TotC12));
                $("#LblS13Available-" + k).text(($("#LblS13Available-" + k).prop('title') - TotC13));
                $("#LblS14Available-" + k).text(($("#LblS14Available-" + k).prop('title') - TotC14));
                $("#LblS15Available-" + k).text(($("#LblS15Available-" + k).prop('title') - TotC15));

                //$("#LblS1Available-" + k).text(RoundChk($("#LblS1Available-" + k).prop('title') - TotC1));
                //$("#LblS2Available-" + k).text(RoundChk($("#LblS2Available-" + k).prop('title') - TotC2));
                //$("#LblS3Available-" + k).text(RoundChk($("#LblS3Available-" + k).prop('title') - TotC3));
                //$("#LblS4Available-" + k).text(RoundChk($("#LblS4Available-" + k).prop('title') - TotC4));
                //$("#LblS5Available-" + k).text(RoundChk($("#LblS5Available-" + k).prop('title') - TotC5));
                //$("#LblS6Available-" + k).text(RoundChk($("#LblS6Available-" + k).prop('title') - TotC6));
                //$("#LblS7Available-" + k).text(RoundChk($("#LblS7Available-" + k).prop('title') - TotC7));
                //$("#LblS8Available-" + k).text(RoundChk($("#LblS8Available-" + k).prop('title') - TotC8));
                //$("#LblS9Available-" + k).text(RoundChk($("#LblS9Available-" + k).prop('title') - TotC9));
                //$("#LblS10Available-" + k).text(RoundChk($("#LblS10Available-" + k).prop('title') - TotC10));
                //$("#LblS11Available-" + k).text(RoundChk($("#LblS11Available-" + k).prop('title') - TotC11));
                //$("#LblS12Available-" + k).text(RoundChk($("#LblS12Available-" + k).prop('title') - TotC12));
                //$("#LblS13Available-" + k).text(RoundChk($("#LblS13Available-" + k).prop('title') - TotC13));
                //$("#LblS14Available-" + k).text(RoundChk($("#LblS14Available-" + k).prop('title') - TotC14));
                //$("#LblS15Available-" + k).text(RoundChk($("#LblS15Available-" + k).prop('title') - TotC15));
            }
        }

        //}
    }
    total();

}
var TotRuntime = 0;
function total() {

    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();

    for (var i = 1; i <= idDetails.length; i++) {
        var BoQty = 0;
        var AvbQty = 0;
        var CurQty = 0;

        for (var k = 1; k <= 15; k++) {
            BoQty += parseInt($("#LblS" + k + "BOQty-" + i).text())
            AvbQty += parseInt($("#LblS" + k + "Available-" + i).text())
            CurQty += parseInt($("#TxtS" + k + "Currrent-" + i).val())

        }
        $("#LblSTotBOQty-" + i).text(BoQty);
        $("#LblSTotAvailable-" + i).text(AvbQty);
        $("#LblTotCurrrent-" + i).text(CurQty);
    }
}

function ValidatePage() {
    var CheckedI = 0;
    var CheckedP = 1;
    var CheckCheck = 0;
    var GSTChk = 0;
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();

    var Jobber = $('#DDLJobber').find("option:selected").val();
    if (Jobber == 0) {
        alert("Please  Select jobber From List.");
        return false;
    }

    for (var i = 1; i <= idDetails.length; i++) {
        var check = $("#ChkSelect" + i).prop('checked') == true;

        if (check == true) {

            var InvoiceNo = $("#Invno-" + i).val();
            var GSTInvno = $("#GSTInvno-" + i).val();

            if (InvoiceNo == "") {
                alert("Please Enter Invoice No.");
                return false;
            }

            if (GSTInvno == "") {
                alert("Please Enter GSTInvoice No.");
                return false;
            }

            if (InvoiceNo.toString().substring(3, 7) == "0000") {
                alert("Invoice No. Can't 0000");
                return false;
            }

            if (GSTInvno.toString().substring(6, 10) == "0000") {
                alert("GSTInvoice No. Can't 0000");
                return false;
            }

            var CntInfYearChk = parseInt(InvoiceNo.toString().substring(11, 13)) - parseInt(InvoiceNo.toString().substring(8, 10));
            if (CntInfYearChk != 1) {
                alert("Enter Valid Invoice No." + InvoiceNo);
                return false;
            }

            var CntGSTInfYearChk = parseInt(GSTInvno.toString().substring(14, 16)) - parseInt(GSTInvno.toString().substring(11, 13));
            if (CntGSTInfYearChk != 1) {
                alert("Enter Valid GST Invoice No." + GSTInvno);
                return false;
            }


            var date1 = new Date($("#GSTInvDt-" + i).val());
            var d = new Date($("#LblChallanDate").text());

            //if (typeof date1 !== undefined && date1 !== null) {
            //    if (date1.getMonth() != d.getMonth())
            //        GSTChk = 1;
            //}
            //else
            //    GSTChk = 0;

            //alert(date1.getMonth());
            //alert(d.getMonth());

            var ChallanDt = $("#LblChallanDate").text();
            var gsDt = $("#GSTInvDt-" + i).val();

            //$.ajax({
            //    type: 'POST',
            //    url: URL + "/MatchDate",
            //    data: "{ChallanDt:" + JSON.stringify(ChallanDt) + ",GSTDt:" + JSON.stringify(gsDt) + "}",
            //    contentType: 'application/json; charset=utf-8',
            //    dataType: 'json',
            //    success: function (r) {
            //        if (r.d == "1")
            //            GSTChk = 1;
            //    }
            //});


            $.ajax({
                type: "POST",
                url: URL + "/MatchDate",
                dataType: 'json',
                async: false,
                data: "{ChallanDt:" + JSON.stringify(ChallanDt) + ",GSTDt:" + JSON.stringify(gsDt) + "}",
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    if (response.d != "0") {
                        Success = true;
                    }
                    else {
                        Success = false;

                    }
                },
                error: function (textStatus, errorThrown) {
                    Success = false;//doesnt goes here

                }

            });
            if (Success == true) {
                alert("Month of Challan date and month of GST Invoice date should be same");
                return false;
            }



            var TxtRate = $("#TxtRate-" + i).val();
            if (TxtRate == "" || TxtRate == "0") {
                CheckedI = 1;
            }

            var Textcontfr = $("#Textcontfr-" + i).val();
            if (Textcontfr == "" || Textcontfr == "0") {
                CheckedI = 2;
            }

            var Textcontto = $("#Textcontto-" + i).val();
            if (Textcontto == "" || Textcontto == "0") {
                CheckedI = 3;
            }


            if (InvoiceNo == "") {
                CheckedI = 4;
            }
            else {
                if ($("#Btn_Save").val() != "Update")
                    VaidGetCurr(InvoiceNo);
            }
            //var GSTInvoiceNo = $("#GSTInvno-" + i).val();
            //if (GSTInvoiceNo == "") {
            //    CheckedI = 5
            //}

            var compcode = $('#DDLProdPremises-' + i).find("option:selected").val()
            if (compcode == "0") {
                CheckedP = 0;
            }

            CheckCheck = 1;
        }
    }


    if (CheckedI == 4) {
        alert("Please  Enter Invoice No.");
        return false;
    }

    //if (CheckedI == 5) {
    //    alert("GSTInvoice No. is Must, please contact to shipping department");
    //    return false;
    //}

    if (CheckedI == 1) {
        alert("Please Enter Rate");
        return false;
    }

    if (CheckedI == 2) {
        alert("Please Enter Carton From");
        return false;
    }

    if (CheckedI == 3) {
        alert("Please Enter Carton To");
        return false;
    }

    if (GSTChk == 1) {
        alert("Month of Challan date and month of GST Invoice date should be same");
        return false;
    }

    if (CheckedP == 0) {
        alert("Please  Select Prod Premises.");
        return false;
    }
    if (CheckCheck == 0) {
        alert("Please  Select at least one record from Grid.");
        return false;
    }

    return true;

}

function ValiDateSecondPage() {

    var Disc_head = $("#ddl_Disc_head").val();
    var disc_amtfob = $("#TxtDiscount").val();

    if (Disc_head == 1 && parseFloat(disc_amtfob) >= 100) {
        alert("Discount % Can't be Greater than 100%");
        return false;
    }

    var Currency = $('#RCBCurrency').find("option:selected").val();
    if (Currency == 0) {
        alert("Please Select Currency .");
        return false;
    }

    var CurrencyRate = $('#TxtCurrencyRate').val();
    if (CurrencyRate == 0 || CurrencyRate == "") {
        alert("Enter Currency Rate");
        return false;
    }

    var BuyerAdd = $('#RCBBuyerAddress').find("option:selected").val();
    if (BuyerAdd == 0) {
        alert("Please Select Buyer Address .");
        return false;
    }

    var txtTotalCBM = $('#txtTotalCBM').val();
    if (txtTotalCBM == 0 || txtTotalCBM == "") {
        alert("Enter CBM");
        return false;
    }
    var txtTotalGrossW = $('#txtTotalGrossW').val();
    if (txtTotalGrossW == 0 || txtTotalGrossW == "") {
        alert("Enter Gross Weight");
        return false;
    }
    var txtTotalNetW = $('#txtTotalNetW').val();
    if (txtTotalNetW == 0 || txtTotalNetW == "") {
        alert("Enter Net Weight");
        return false;
    }
    //var rowCount = $('#TblCartonDet tr').length;
    //if (rowCount <= 3) {
    //    alert("Add Carton Detail");
    //    return false;
    //}
}

function ValiDateThirdPage() {

    var Length = $('#TxtLength').val();
    if (Length == 0 || Length == "") {
        alert("Length must be enter !");
        return false;
    }

    var Width = $('#TxtWidth').val();
    if (Width == 0 || Width == "") {
        alert("Width must be enter !");
        return false;
    }

    var Height = $('#TxtHeight').val();
    if (Height == 0 || Height == "") {
        alert("Height must be enter !");
        return false;
    }

    var Cartons = $('#TxtCartons').val();
    if (Cartons == 0 || Cartons == "") {
        alert("No. Of Cartons must be enter !");
        return false;
    }

    var VolWeight = $('#TxtVolWeight').val();
    if (VolWeight == 0 || VolWeight == "") {
        alert("Vol Weight must be enter !");
        return false;
    }
    var TxtGWeight = $('#TxtGWeight').val();
    if (TxtGWeight == 0 || TxtGWeight == "") {
        alert("Gross Weight must be enter !");
        return false;
    }



}

function PrintChallan(Ch_ord_No) {
    var URL = "";
    URL = "ReportViewer_Shipment.aspx?Ch_ord_No=" + Ch_ord_No + "";
    URL = "../../../../Reports/ShipChallanVeiwer.aspx?Ch_ord_No=" + Ch_ord_No + "";
    window.open(URL, 'PopupShipmentOrder', 'width=900,height=1000,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

    TrackChallan(Ch_ord_No);

}


function TrackChallan(Ch_ord_No) {

    var URL = "";
    URL = "/Production/TrackShipOrder?ChallanNo=" + Ch_ord_No + "";
    var $dialog = $('<div></div>')
                     .html('<iframe style="border: 0px; " src="' + URL + '" width="100%" height="100%"></iframe>')
                     .dialog({
                         autoOpen: false,
                         modal: true,
                         height: 600,
                         width: 1050,
                         title: ""
                     });//.prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
    $dialog.dialog('open');

}

function BindGridOnedit() {
    $('#ddlChallanDt').hide();
    $('#LblChallanDate').show();

    $('#GrdShipmentChallanDetail').jqGrid('GridUnload')
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSearchChallan").getDataIDs();
    var Ch_Ord_No = "";
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ChkSelectCh" + CurrRow).prop('checked') == true;
        if (check == true) {
            Ch_Ord_No = $('#GrdSearchChallan').jqGrid("getCell", CurrRow, 'Ch_Ord_No');

        }
    }
    var Deptid = 0;
    if ($("#CheckImport").val() == 0)
        Deptid = $("#HDeptId").val();
    else
        Deptid = 31;

    $("#GrdShipmentChallanDetail").jqGrid({
        url: URL + "/BindEditChallan1",
        mtype: 'POST',
        datatype: 'json',
        // loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },//, Deptid: Deptid, TypeFlag: 1 
        postData: { Ch_ordNo: Ch_Ord_No, Dept_id: Deptid, TypeFlag: 1 },
        colNames: ['', '<span style="float: left;text-align: left;">Style</br>Key NO</span>', '<span style="float: left;text-align: left;">Print </br>Colour</span>', '<span style="float: left;">PO No</br>Desc.</span>', '', '<Label  id="LblHead1" /> </br> <Label  id="LblTotS1" />', '<Label  id="LblHead2" /> </br> <Label  id="LblTotS2" />'
             , '<Label  id="LblHead3" /> </br> <Label  id="LblTotS3" />', '<Label  id="LblHead4" /> </br> <Label  id="LblTotS4" />', '<Label  id="LblHead5" /> </br> <Label  id="LblTotS5" />'
             , '<Label  id="LblHead6" /> </br> <Label  id="LblTotS6" />', '<Label  id="LblHead7" /> </br> <Label  id="LblTotS7" />', '<Label  id="LblHead8" /> </br> <Label  id="LblTotS8" />'
             , '<Label  id="LblHead9" /> </br> <Label  id="LblTotS9" />', '<Label  id="LblHead10" /> </br> <Label  id="LblTotS10" />', '<Label  id="LblHead11" /> </br> <Label  id="LblTotS11" />'
             , '<Label  id="LblHead12" /> </br> <Label  id="LblTotS12" />'
             , '<Label  id="LblHead13" /> </br> <Label  id="LblTotS13" />', '<Label  id="LblHead14" /> </br> <Label  id="LblTotS14" />', '<Label  id="LblHead15" /> </br> <Label  id="LblTotS15"/>'
             , '<lable style="float: right;">Total</br>Qty</lable>', 'Store', 'Rate </br> <input type="checkbox" onclick="RateOnclick(event,this);" title="Replicate Rate "/>', 'Carton</br>From', 'Carton</br>To'
//             , '<lable style="float:left">Invoice</br>Status</lable><input type="checkbox" onclick="InvoiceOnclick(event,this);" title="Replicate Invoice  "/>'

             , '<lable style="float:left">COM. Invoice No</br>COM. Inv. date</br>GST Invoice No.</br>GST Inv. date</lable><input type="checkbox" onclick="InvoiceOnclick(event,this);" title="Replicate Invoice  "/>'

             , '<lable style="float:left;text-align: left;">Prod <input type="checkbox" onclick="ProdPremisesOnclick(event,this);"  title="Replicate Premises "/> Premises <br/> <br/> Status </lable>'
             , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',
             '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
               , 'GAC Date  </br><input type="checkbox" onclick="GACOnclick(event,this);" title="Replicate Rate "/>'
        ],
        colModel: [
                    {
                        name: 'Check_Box', index: 'Check_Box', editable: false, search: false, width: 20, align: 'center', resizable: false, edittype: 'checkbox',
                        formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false
                    },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 80, formatter: LblKeyStyle },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 80, formatter: LblPrintColour },
                    { name: 'PoNumber', index: 'PoNumber', align: 'left', width: 80, formatter: LblPONoDesc },
                    { name: 'PoNumber', index: 'PoNumber', align: 'left', width: 50, formatter: LblBoCurAAvailale },
                    { name: 'S1', index: 'S1', align: 'right', width: 40, formatter: LblS1BOQtyAvailCurrent },
                    { name: 'S2', index: 'S2', align: 'right', width: 40, formatter: LblS2BOQtyAvailCurrent },
                    { name: 'S3', index: 'S3', align: 'right', width: 40, formatter: LblS3BOQtyAvailCurrent },
                    { name: 'S4', index: 'S4', align: 'right', width: 40, formatter: LblS4BOQtyAvailCurrent },
                    { name: 'S5', index: 'S5', align: 'right', width: 40, formatter: LblS5BOQtyAvailCurrent },
                    { name: 'S6', index: 'S6', align: 'right', width: 40, formatter: LblS6BOQtyAvailCurrent },
                    { name: 'S7', index: 'S7', align: 'right', width: 40, formatter: LblS7BOQtyAvailCurrent },
                    { name: 'S8', index: 'S8', align: 'right', width: 40, formatter: LblS8BOQtyAvailCurrent },
                    { name: 'S9', index: 'S9', align: 'right', width: 40, formatter: LblS9BOQtyAvailCurrent },
                    { name: 'S10', index: 'S10', align: 'right', width: 40, formatter: LblS10BOQtyAvailCurrent },
                    { name: 'S11', index: 'S11', align: 'right', width: 40, formatter: LblS11BOQtyAvailCurrent },
                    { name: 'S12', index: 'S12', align: 'right', width: 40, formatter: LblS12BOQtyAvailCurrent },
                    { name: 'S13', index: 'S13', align: 'right', width: 50, formatter: LblS13BOQtyAvailCurrent, hidden: false },
                    { name: 'S14', index: 'S14', align: 'right', width: 50, formatter: LblS14BOQtyAvailCurrent, hidden: false },
                    { name: 'S15', index: 'S15', align: 'right', width: 50, formatter: LblS15BOQtyAvailCurrent, hidden: false },
                    { name: 'Total', index: 'Total', align: 'Left', width: 40, formatter: LblSTotalBOQtyAvailCurrent },
                    { name: 'Store', index: 'Store', align: 'Center', width: 60, },
                    { name: 'rate', index: 'rate', align: 'Center', width: 40, formatter: TextRate },
                    { name: 'contfr', index: 'contfr', align: 'Center', width: 40, formatter: Textcontfr },
                    { name: 'contto', index: 'contto', align: 'Center', width: 40, formatter: Textcontto },
                    { name: 'invno', index: 'invno', align: 'Center', width: 100, formatter: AddStatusDropDown },
                   { name: 'Act_CompCode', index: 'Act_CompCode', align: 'Center', width: 80, formatter: DDLProdPremise },
                   { name: 'Size1', index: 'Size1', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size2', index: 'Size2', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size3', index: 'Size3', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size4', index: 'Size4', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size5', index: 'Size5', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size6', index: 'Size6', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size7', index: 'Size7', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size8', index: 'Size8', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size9', index: 'Size9', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size10', index: 'Size10', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size11', index: 'Size11', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size12', index: 'Size12', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size13', index: 'Size13', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size14', index: 'Size14', align: 'Center', width: 50, hidden: true, },
                   { name: 'Size15', index: 'Size15', align: 'Center', width: 50, hidden: true, },
                   { name: 'Row', index: 'Row', align: 'Center', width: 50, hidden: true, },
                   { name: 'PrintID', index: 'PrintID', align: 'Center', width: 50, hidden: true, },
                   { name: 'ColorID', index: 'ColorID', align: 'Center', width: 50, hidden: true, },
                    { name: 'CQty1', index: 'CQty1', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty2', index: 'CQty2', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty3', index: 'CQty3', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty4', index: 'CQty4', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty5', index: 'CQty5', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty6', index: 'CQty6', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty7', index: 'CQty7', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty8', index: 'CQty8', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty9', index: 'CQty9', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty10', index: 'CQty10', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty11', index: 'CQty11', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty12', index: 'CQty12', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty13', index: 'CQty13', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty14', index: 'CQty14', align: 'Center', width: 50, hidden: true, },
                   { name: 'CQty15', index: 'CQty15', align: 'Center', width: 50, hidden: true, },

                    { name: 'invnoEdit', index: 'invnoEdit', jsonmap: "invno", align: 'Center', width: 100, hidden: true, },
                    { name: 'GST_InvNo', index: 'GST_InvNo', jsonmap: "GST_InvNo", align: 'Center', width: 100, hidden: true, },
                    { name: 'Act_CompCodeEdit', index: 'Act_CompCodeEdit', jsonmap: "Act_CompCode", align: 'Center', width: 100, hidden: true, },
                    { name: 'status', index: 'status', align: 'Center', width: 100, hidden: true, },

                    { name: 'rateEdit', index: 'rateEdit', jsonmap: "rate", align: 'Center', width: 100, hidden: true, },
                    { name: 'conttoEdit', index: 'conttoEdit', jsonmap: "contto", align: 'Center', width: 100, hidden: true, },
                    { name: 'contfrEdit', index: 'contfrEdit', jsonmap: "contfr", align: 'Center', width: 100, hidden: true, },
                    { name: 'Jobber', index: 'Jobber', align: 'Center', width: 100, hidden: true, },
                    { name: 'Ch_Ord_Dt', index: 'Ch_Ord_Dt', align: 'Center', width: 100, hidden: true, },
                    { name: 'remark', index: 'remark', align: 'Center', width: 100, hidden: true, },
                    { name: 'ManuFrom', index: 'ManuFrom', align: 'Center', width: 100, hidden: true, },
                    { name: 'PO_rowno', index: 'PO_rowno', align: 'Center', width: 50, hidden: true, },
                    { name: 'WorkFrom', index: 'WorkFrom', align: 'Center', width: 50, hidden: true, },

                    { name: 'Inv_Dt', index: 'Inv_Dt', align: 'Center', width: 50, hidden: true, },
                    { name: 'GSTInv_Dt', index: 'GSTInv_Dt', align: 'Center', width: 50, hidden: true, },
                    { name: 'StyleID', index: 'StyleID', align: 'Center', width: 50, hidden: true, },
                    { name: 'ord_rate', index: 'ord_rate', align: 'Center', width: 50, hidden: true, },
                    { name: 'GACDate', index: 'GACDate', align: 'Center', width: 80, formatter: GACDate }
        ],
        pager: '#pagingGrid',
        viewrecords: true,
        height: 320,
        width: 1200,
        rowNum: 1000,
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        cmTemplate: { sortable: false },
        gridview: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {

            $('.InvDt').datepicker({
                dateFormat: 'dd-M-yy',
                showButtonPanel: false,
            }).datepicker("setDate", "0");

            $("#LblChallanDate").text($('#GrdShipmentChallanDetail').jqGrid("getCell", 1, 'Ch_Ord_Dt'));


            $('.GACDate').datepicker({
                dateFormat: 'dd-M-yy',
                showButtonPanel: false,
            });//.datepicker("setDate", "0");

            BindGridOnedit2(Ch_Ord_No, Deptid, 1);

            // $(".InvFo").mask($("#Hprefix_c").val() + "/9999/99-99");

            var HCompanyID = $("#HCompanyID").val();
            if (HCompanyID == 1 || HCompanyID == 27)
                $(".InvFo").mask($("#Hprefix_c").val() + "/9999/99-99");
            else {
                $(".InvFo").mask($("#Hprefix_c").val() + "a/9999/99-99");
            }

            if (HCompanyID == 14)
                $(".GSTInvFo").mask($("#Hprefix_c").val() + "a/ED/9999/99-99");
            else if (HCompanyID == 1 || HCompanyID == 27)
                $(".GSTInvFo").mask($("#Hprefix_c").val() + "/ES/9999/99-99");
            else
                $(".GSTInvFo").mask($("#Hprefix_c").val() + "a/ES/9999/99-99");

            //$(".InvFo").mask($("#Hprefix_c").val() + 'A/9999/99-99', {
            //    'translation': {
            //        A: { pattern: /[A-Za-z]/, recursive: true },
            //    }
            //});

            //var HCompanyID = $("#HCompanyID").val();
            //if (HCompanyID == 14)
            //    $(".GSTInvFo").mask($("#Hprefix_c").val() + "/ED/9999/99-99");
            //else
            //    $(".GSTInvFo").mask($("#Hprefix_c").val() + "/ES/9999/99-99");

            //$(".Invno").mask("aa/aa/9999/99-99");
            BindProdPremises();

            $("#MainProdPremises").val($('#GrdShipmentChallanDetail').jqGrid("getCell", 1, 'ManuFrom')).attr("selected", "selected");

            $("#MainWorkFrom").val($('#GrdShipmentChallanDetail').jqGrid("getCell", 1, 'WorkFrom')).attr("selected", "selected");


            var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();

            for (var i = 1; i <= idDetails.length; i++) {

                $("#TxtS1Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty1'));
                $("#TxtS2Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty2'));
                $("#TxtS3Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty3'));
                $("#TxtS4Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty4'));
                $("#TxtS5Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty5'));
                $("#TxtS6Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty6'));
                $("#TxtS7Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty7'));
                $("#TxtS8Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty8'));
                $("#TxtS9Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty9'));
                $("#TxtS10Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty10'));
                $("#TxtS11Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty11'));
                $("#TxtS12Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty12'));
                $("#TxtS13Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty13'));
                $("#TxtS14Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty14'));
                $("#TxtS15Currrent-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'CQty15'));
                $("#Invno-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'invnoEdit'));
                $("#GSTInvno-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'GST_InvNo'));

                $("#InvDt-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'Inv_Dt'));
                $("#GSTInvDt-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'GSTInv_Dt'));

                $("#DDLProdPremises-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'Act_CompCodeEdit')).attr("selected", "selected");
                var Status = $('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'status');
                if (Status == "Shipped")
                    $("#DllInvoice-" + i).val(1).attr("selected", "selected");
                else if (Status == "Short Shipped")
                    $("#DllInvoice-" + i).val(2).attr("selected", "selected");
                else if (Status == "Partial")
                    $("#DllInvoice-" + i).val(0).attr("selected", "selected");

                $("#TxtRate-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'rateEdit'));
                $("#Textcontfr-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'contfrEdit'));
                $("#Textcontto-" + i).val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'conttoEdit'));

                if ($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'remark') != "")
                    $("#TxtRemarks").val($('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'remark'));

                if ($("#Invno-" + i).val() != '') {
                    $("#ChkSelect" + i).prop('checked', 'checked');
                    EnableAllfield(i, 1);
                }


            }
            CalclulateQty();
            GetAllSize(1);
            total();
            BOBalQty(1);

        },
        onSelectRow: function (ids) {
            GetAllSize(ids)
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;

        }
    });
}

function BindGridOnedit2(Ch_Ord_No, Deptid, TYPE) {
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindEditChallan2",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { Ch_ordNo: JSON.stringify(Ch_Ord_No), Dept_id: JSON.stringify(Deptid), TypeFlag: JSON.stringify(TYPE) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $("#TxtVehicleNo").val(this.vehicleNo);
                $("#TxtCurrencyRate").val(this.cur_rt);
                $("#TxtDuty").val(this.duty);
                $("#TxtStax").val(this.stax);
                $("#TxtDiscount").val(this.disc_per);

                if (this.disc_amtfob != 0 && this.disc_per == 0) {
                    $("#ddl_Disc_head").val(2).find("option:selected");
                    $("#TxtDiscount").val(this.disc_amtfob);
                }
                else {
                    $("#TxtDiscount").val(this.disc_per);
                }

                $("#TxtPenalty").val(this.penalty_per);
                $("#TxtFreight").val(this.freight);
                $("#TxtContainerNo").val(this.Container);
                $("#TxtDriverName").val(this.Driver);
                $("#TxtDriverID").val(this.DriverID);
                $("#RCBCurrency").val(this.curr).attr("selected", "selected");
                $("#RCBFreight").val(this.freight).attr("selected", "selected");
                // $("#RCBShippedMode").val(this.shipped_mode).attr("selected", "selected");
                var SHippedstatus = this.shipped_mode;
                $("#RCBShippedMode option").each(function () {

                    if ($(this).text() == SHippedstatus) {
                        $(this).attr("selected", "selected");
                        return;
                    }
                });
                $("#RCBBuyerAddress").val(this.buyer_add).attr("selected", "selected");
                $("#RCBFinalDestination").val(this.Final_Destination).attr("selected", "selected");

                if (this.ByCourier == "1")
                    $("#ChkCourier").prop("checked", true);
                else
                    $("#ChkCourier").prop("checked", false);

                $("#DDLCompany").igCombo("value", this.companyid);

            });
            BindGridOnedit3(Ch_Ord_No, Deptid, TYPE);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });



}
function BindGridOnedit3(Ch_Ord_No, Deptid, TYPE) {
    var CtrlNo = 0;

    //var rowCount = $('#TblCartonDet tr').length -3 ;
    //for (var r = rowCount; r > 0; r--) {
    //    DeleteRow(r);
    //}

    $.ajax(
    {

        type: "GET",
        url: URL + "/BindEditChallan3",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { Ch_ordNo: JSON.stringify(Ch_Ord_No), Dept_id: JSON.stringify(Deptid), TypeFlag: JSON.stringify(TYPE) },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                CtrlNo += 1;
                // addMoreRows(this.form);                
                $("#txtTotalGrossW").val(this.GrossWeight);
                $("#txtTotalNetW").val(this.NetWeight);
                $("#txtTotalCBM").val(this.Crtn_CBM);
                // BindMultipleStyle(CtrlNo, this);
            });

            BindGridOnedit4(Ch_Ord_No, Deptid, TYPE);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });



}
function BindMultipleStyle(CtrlNo, Data) {

    $("#LblInvoiceNo" + CtrlNo).text(Data.InvNo)
    $("#LblType" + CtrlNo).text(Data.Type);
    $("#LblDesc" + CtrlNo).text(Data.Description);
    $("#LblLength" + CtrlNo).text(Data.Length);
    $("#LblWidth" + CtrlNo).text(Data.Width);
    $("#LblHeight" + CtrlNo).text(Data.Height);
    $("#LblUOM" + CtrlNo).text(Data.UOM);
    $("#LblCartns" + CtrlNo).text(Data.Ctns);
    $("#LblVolWeight" + CtrlNo).text(Data.VolWeight);
    $("#LblGrossWeight" + CtrlNo).text(Data.GrossWeight);
    $("#LblNetWeight" + CtrlNo).text(Data.NetWeight);
    $("#LblNetNetWeight" + CtrlNo).text(Data.NetNetWeight);
    $("#LblCBM" + CtrlNo).text(Data.Crtn_CBM);

}
function BindGridOnedit4(Ch_Ord_No, Deptid, TYPE) {

    var Ch_Ord_Dt = $('#GrdShipmentChallanDetail').jqGrid("getCell", 1, 'Ch_Ord_Dt');
    if ($("#HDeptId").val() == 31) {
        $("#LblChallanDate").text(Ch_Ord_Dt);
        $("#LblChallanNo").text(Ch_Ord_No);
    }
    else {
        GenerateChallan();
    }

    BindBuyer(1, Ch_Ord_No);
    BindStyle($("#DDBuyer").val(), 1, Ch_Ord_No);
    ChangeEventStyle(Ch_Ord_No);
    ChangeEventKeyNo(Ch_Ord_No);

    var SelJober = $('#GrdShipmentChallanDetail').jqGrid("getCell", 1, 'Jobber');

    $("#DDLJobber").val(SelJober).attr("selected", "selected");




}
function GetVolWeight() {

    var TxtLength = $("#TxtLength").val();
    var Txtwidth = $("#TxtWidth").val();
    var TxtHeight = $("#TxtHeight").val();
    var TxtCartons = $("#TxtCartons").val();
    var TxtvolWeight = $("#TxtVolWeight").val();
    //  var HstorVolQty = document.getElementById("ctl00_ContentPlaceHolder1_HVolQty");

    var volWeight = ((parseFloat((TxtLength == "" ? "0" : TxtLength)) * parseFloat((Txtwidth == "" ? "0" : Txtwidth))
          * parseFloat((TxtHeight == "" ? "0" : TxtHeight))) / 6000) * parseFloat((TxtCartons == "" ? "0" : TxtCartons));
    TxtvolWeight.value = volWeight.toFixed(2);
    if (TxtLength != 0 || Txtwidth != 0 || TxtHeight != 0 || TxtCartons != 0)
        $("#TxtVolWeight").val(volWeight.toFixed(2));

    //  HstorVolQty.innerHTML = TxtvolWeight.value.toFixed(2);
}
function SetPermission() {
    var LoginName = $("#HLoginName").val();

    var Dept = $("#HDeptId").val();


    $.ajax(
{

    type: "GET",
    url: URL + "/GetPermission",
    contentType: "application/json; charset=utf-8",
    async: false,
    data: { LoginName: JSON.stringify(LoginName) },
    dataType: "json",
    success: function (response) {
        $.each(response.d, function () {

            if (this.SAVE != "1")
                $("#CheckSaveBTN").val(0);
                //$("#Btn_Save").hide();
                //$("#BtnOpen").hide();
            else
                $("#CheckSaveBTN").val(1);
            // $("#Btn_Save").show();
            //$("#BtnOpen").show();

            //if (this.DELETE != "1")
            //    $("#BtnDelete").hide();
            //else
            //    $("#BtnDelete").show();

            //if (this.IMPORT != "1" || Dept == 31)
            //    $("#BtnImport").hide();
            //else
            //    $("#BtnImport").show();

            if (this.PRINT != "1")
                $("#BtnPrint").hide();
            else
                $("#BtnPrint").show();

        });
    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});
}
function DeleteChallan(LocCheck) {
    var Dept = $("#HDeptId").val();
    var ChallanNo = $("#LblChallanNo").text();
    $.ajax(
{

    type: "GET",
    url: URL + "/DeleteChallan",
    contentType: "application/json; charset=utf-8",
    async: false,
    data: { challanNo: JSON.stringify(ChallanNo), DeptId: JSON.stringify(Dept) },
    dataType: "json",
    success: function (response) {
        if (LocCheck == 0)
            alert('Challan Delete successfully');
    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});
}

function ValidatePrint() {
    var CurrChallanno = $("#LblChallanNo").text();

    $.ajax(
{

    type: "GET",
    url: URL + "/ValiDateCurrChallanExist",
    contentType: "application/json; charset=utf-8",
    async: false,
    data: { ChallaNo: JSON.stringify(CurrChallanno) },
    dataType: "json",
    success: function (r) {

        if (r.d == "1")
            PrintChallan($("#LblChallanNo").text());
        else
            alert('Record not found !');
    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});
}
function EnableAllfield(CurrRow, Checkvalue) {


    if (Checkvalue == 1) {

        $("#TxtS1Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS2Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS3Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS4Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS5Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS6Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS7Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS8Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS9Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS10Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS11Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS12Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS13Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS14Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtS15Currrent-" + CurrRow).prop("disabled", false);
        $("#TxtRate-" + CurrRow).prop("disabled", false);
        $("#Textcontfr-" + CurrRow).prop("disabled", false);
        $("#Textcontto-" + CurrRow).prop("disabled", false);
        $("#Invno-" + CurrRow).prop("disabled", false);
        $("#GSTInvno-" + CurrRow).prop("disabled", false);
        $("#DllInvoice-" + CurrRow).prop("disabled", false);
        $("#DDLProdPremises-" + CurrRow).prop("disabled", false);

        $("#InvDt-" + CurrRow).prop("disabled", false);
        $("#GSTInvDt-" + CurrRow).prop("disabled", false);

    }
    else {
        $("#TxtS1Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS2Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS3Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS4Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS5Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS6Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS7Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS8Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS9Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS10Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS11Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS12Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS13Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS14Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtS15Currrent-" + CurrRow).prop("disabled", true);
        $("#TxtRate-" + CurrRow).prop("disabled", true);
        $("#Textcontfr-" + CurrRow).prop("disabled", true);
        $("#Textcontto-" + CurrRow).prop("disabled", true);
        $("#Invno-" + CurrRow).prop("disabled", true);
        $("#GSTInvno-" + CurrRow).prop("disabled", true);
        $("#DllInvoice-" + CurrRow).prop("disabled", true);
        $("#DDLProdPremises-" + CurrRow).prop("disabled", true);
        $("#InvDt-" + CurrRow).prop("disabled", true);
        $("#GSTInvDt-" + CurrRow).prop("disabled", true);
    }
}

function ShipMentWarning(RowId, Ctrl) {
    var BOQty = $("#LblSTotBOQty-" + RowId).text();
    var CurrQty = $("#LblTotCurrrent-" + RowId).text();
    var SelStatus = $('#DllInvoice-' + RowId).find("option:selected").val();
    if (SelStatus == 0 && BOQty == CurrQty)
        alert('Status should be Shipped ! Please check');
}

function VaidGSTinvDt(GSTinvdt) {
    var ChallanDt = $("#LblChallanDate").text();
    var gsDt = $("#" + GSTinvdt).val();

    $.ajax({
        type: 'POST',
        url: URL + "/MatchDate",
        data: "{ChallanDt:" + JSON.stringify(ChallanDt) + ",GSTDt:" + JSON.stringify(gsDt) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            $("#LblChallanDate").text(r.d);
            $("#HCurrentDate").val(r.d);
        }
    });
}

function VaidGetCurr(invNo) {

    $.ajax({
        type: 'POST',
        url: URL + "/GetCurr",
        data: "{InvoiceNo:" + JSON.stringify(invNo) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            if (r.d != "" && r.d != "0") {
                $('#RCBCurrency').val(r.d).attr("selected", "selected").attr("disabled", "disabled");
            }
        }
    });
}


function RateOnclick(e, Ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();
    var FirstRate = 0;
    for (var j = 1; j <= idDetails.length; j++) {
        var check = $("#ChkSelect" + j).prop('checked') == true;
        var RateCheck = $(Ctrl).prop('checked') == true;
        if (RateCheck == true) {
            if (check == true) {
                if (FirstRate == 0 || FirstRate == "")
                    FirstRate = $("#TxtRate-" + j).val();

                $("#TxtRate-" + j).val(FirstRate);
            }
        }
        else {
            if (check == true) {
                $("#TxtRate-" + j).val(0);
            }
        }


    }
}

function GACOnclick(e, Ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();
    var GACDate = "";
    for (var j = 1; j <= idDetails.length; j++) {
        var check = $("#ChkSelect" + j).prop('checked') == true;
        var RateCheck = $(Ctrl).prop('checked') == true;
        if (RateCheck == true) {
            if (check == true) {
                if (GACDate == "")
                    GACDate = $("#txtGACDate-" + j).val();

                $("#txtGACDate-" + j).val(GACDate);
            }
        }
        else {
            if (check == true) {
                $("#txtGACDate-" + j).val("");
            }
        }


    }
}


function ProdPremisesOnclick(e, Ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();
    var FirstPremises = 0;
    for (var j = 1; j <= idDetails.length; j++) {
        var check = $("#ChkSelect" + j).prop('checked') == true;
        var PremisesCheck = $(Ctrl).prop('checked') == true;
        if (PremisesCheck == true) {
            if (check == true) {
                if (FirstPremises == 0)
                    FirstPremises = $("#DDLProdPremises-" + j).attr('selected', 'selected').val();
                $("#DDLProdPremises-" + j).attr("option", "Selected").val(FirstPremises);

            }
        }
        else {
            if (check == true) {
                $("#DDLProdPremises-" + j).attr("option", "Selected").val(0);
            }
        }


    }


}
function InvoiceOnclick(e, Ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();
    var FirstInv = 0;
    var FirstGSTInv = 0;
    var FirstStatus = 0;
    var FirstInvDt = '';
    var FirstGSTInvDt = '';

    for (var j = 1; j <= idDetails.length; j++) {
        var check = $("#ChkSelect" + j).prop('checked') == true;
        var PremisesCheck = $(Ctrl).prop('checked') == true;
        if (PremisesCheck == true) {
            if (check == true) {
                if (FirstInv == 0) {
                    FirstInv = $("#Invno-" + j).val();
                    FirstStatus = $("#DllInvoice-" + j).attr('selected', 'selected').val();
                }
                if (FirstGSTInv == 0) {
                    FirstGSTInv = $("#GSTInvno-" + j).val();
                }

                if (FirstInvDt == '') {
                    FirstInvDt = $("#InvDt-" + j).val();
                }
                if (FirstGSTInvDt == '') {
                    FirstGSTInvDt = $("#GSTInvDt-" + j).val();
                }
                // $("#DllInvoice-" + j).attr("option", "Selected").val(FirstStatus);

                $("#Invno-" + j).val(FirstInv);
                $("#GSTInvno-" + j).val(FirstGSTInv);

                $("#InvDt-" + j).val(FirstInvDt);
                $("#GSTInvDt-" + j).val(FirstGSTInvDt);
            }
        }
        else {
            if (check == true) {
                $("#Invno-" + j).val('');
                // $("#DllInvoice-" + j).attr("option", "Selected").val(0);
            }
        }


    }


}
function BindEDPWiseGrid(KeyNo) {

    $('#GrdEdpWise').jqGrid('GridUnload')
    $("#GrdEdpWise").jqGrid({
        url: URL + "/GetEdpWsiedata",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: KeyNo },
        colNames: ['', 'Edp Number'],
        colModel:
          [
                {
                    name: 'Check_Box', index: 'Check_Box', editable: false, search: false, width: 20, align: 'center', resizable: false, edittype: 'checkbox',
                    formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: EDPWiseCheckBox, sortable: false
                },

            { name: 'Edp_number', index: 'Edp_number', align: 'left', width: 95 },
          ],
        pager: '#pagingGrid',
        viewrecords: true,
        height: 150,
        rowNum: 1000,
        width: 120,
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        cmTemplate: { sortable: false },
        gridview: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function () {

        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;

        }
    });

}
function EDPWiseCheckBox(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ChkEdPSelect' + options.rowId + '"  onclick="checkEDProw(' + options.rowId + ',this)" class="EDPcheck" >';
}
function BOBalQty(Fillter) {
    var idDetails = jQuery("#GrdShipmentChallanDetail").getDataIDs();

    var ShipedQty1 = 0;
    var ShipedQty3 = 0;
    var ShipedQty4 = 0;
    var ShipedQty5 = 0;
    var ShipedQty6 = 0;
    var ShipedQty7 = 0;
    var ShipedQty8 = 0;
    var ShipedQty2 = 0;
    var ShipedQty9 = 0;
    var ShipedQty11 = 0;
    var ShipedQty10 = 0;
    var ShipedQty12 = 0;
    var ShipedQty13 = 0;
    var ShipedQty14 = 0;
    var ShipedQty15 = 0;

    var BalQty1 = 0;
    var BalQty3 = 0;
    var BalQty4 = 0;
    var BalQty5 = 0;
    var BalQty6 = 0;
    var BalQty7 = 0;
    var BalQty8 = 0;
    var BalQty2 = 0;
    var BalQty9 = 0;
    var BalQty11 = 0;
    var BalQty10 = 0;
    var BalQty12 = 0;
    var BalQty13 = 0;
    var BalQty14 = 0;
    var BalQty15 = 0;

    var POnoSimilar = "";
    for (var i = 1; i <= idDetails.length; i++) {
        var POnoFisrt = $('#GrdShipmentChallanDetail').jqGrid("getCell", i, 'PO_rowno');
        var TotC1 = 0;
        var TotC3 = 0;
        var TotC4 = 0;
        var TotC5 = 0;
        var TotC6 = 0;
        var TotC7 = 0;
        var TotC8 = 0;
        var TotC2 = 0;
        var TotC9 = 0;
        var TotC11 = 0;
        var TotC10 = 0;
        var TotC12 = 0;
        var TotC13 = 0;
        var TotC14 = 0;
        var TotC15 = 0;

        //if (Fillter == 0) {
        //    for (var j = 1; j <= idDetails.length; j++) {

        //        if (POnoFisrt == $('#GrdShipmentChallanDetail').jqGrid("getCell", j, 'PO_rowno')) {

        //            TotC1 += parseInt($("#TxtS1Currrent-" + j).val());
        //            TotC3 += parseInt($("#TxtS3Currrent-" + j).val());
        //            TotC4 += parseInt($("#TxtS4Currrent-" + j).val());
        //            TotC5 += parseInt($("#TxtS5Currrent-" + j).val());
        //            TotC6 += parseInt($("#TxtS6Currrent-" + j).val());
        //            TotC7 += parseInt($("#TxtS7Currrent-" + j).val());
        //            TotC8 += parseInt($("#TxtS8Currrent-" + j).val());
        //            TotC2 += parseInt($("#TxtS2Currrent-" + j).val());
        //            TotC9 += parseInt($("#TxtS9Currrent-" + j).val());
        //            TotC10 += parseInt($("#TxtS10Currrent-" + j).val());
        //            TotC11 += parseInt($("#TxtS11Currrent-" + j).val());
        //            TotC12 += parseInt($("#TxtS12Currrent-" + j).val());
        //            TotC13 += parseInt($("#TxtS13Currrent-" + j).val());
        //            TotC14 += parseInt($("#TxtS14Currrent-" + j).val());
        //            TotC15 += parseInt($("#TxtS15Currrent-" + j).val());


        //        }
        //    }
        //}

        for (var k = 1; k <= idDetails.length; k++) {

            if ($('#GrdShipmentChallanDetail').jqGrid("getCell", k, 'PO_rowno') == POnoFisrt) {

                BalQty1 = (parseInt($("#LblS1BOQty-" + k).text()) - (parseInt($("#LblS1BalBOQty-" + k).prop('title')) + TotC1));
                BalQty1 = (BalQty1 > 0 ? BalQty1 : "0");

                $("#LblS1BalBOQty-" + k).text(BalQty1);

                BalQty2 = (parseInt($("#LblS2BOQty-" + k).text()) - (parseInt($("#LblS2BalBOQty-" + k).prop('title')) + TotC2));
                BalQty2 = (BalQty2 > 0 ? BalQty2 : "0");
                $("#LblS2BalBOQty-" + k).text(BalQty2);

                BalQty3 = (parseInt($("#LblS3BOQty-" + k).text()) - (parseInt($("#LblS3BalBOQty-" + k).prop('title')) + TotC3));
                BalQty3 = (BalQty3 > 0 ? BalQty3 : "0");
                $("#LblS3BalBOQty-" + k).text(BalQty3);

                BalQty4 = (parseInt($("#LblS4BOQty-" + k).text()) - (parseInt($("#LblS4BalBOQty-" + k).prop('title')) + TotC4));
                BalQty4 = (BalQty4 > 0 ? BalQty4 : "0");
                $("#LblS4BalBOQty-" + k).text(BalQty4);

                BalQty5 = (parseInt($("#LblS5BOQty-" + k).text()) - (parseInt($("#LblS5BalBOQty-" + k).prop('title')) + TotC5));
                BalQty5 = (BalQty5 > 0 ? BalQty5 : "0");
                $("#LblS5BalBOQty-" + k).text(BalQty5);

                BalQty6 = (parseInt($("#LblS6BOQty-" + k).text()) - (parseInt($("#LblS6BalBOQty-" + k).prop('title')) + TotC6));
                BalQty6 = (BalQty6 > 0 ? BalQty6 : "0");
                $("#LblS6BalBOQty-" + k).text(BalQty6);

                BalQty7 = (parseInt($("#LblS7BOQty-" + k).text()) - (parseInt($("#LblS7BalBOQty-" + k).prop('title')) + TotC7));
                BalQty7 = (BalQty7 > 0 ? BalQty7 : "0");
                $("#LblS7BalBOQty-" + k).text(BalQty7);

                BalQty8 = (parseInt($("#LblS8BOQty-" + k).text()) - (parseInt($("#LblS8BalBOQty-" + k).prop('title')) + TotC8));
                BalQty8 = (BalQty8 > 0 ? BalQty8 : "0");
                $("#LblS8BalBOQty-" + k).text(BalQty8);

                BalQty9 = (parseInt($("#LblS9BOQty-" + k).text()) - (parseInt($("#LblS9BalBOQty-" + k).prop('title')) + TotC9));
                BalQty9 = (BalQty9 > 0 ? BalQty9 : "0");
                $("#LblS9BalBOQty-" + k).text(BalQty9);

                BalQty10 = (parseInt($("#LblS10BOQty-" + k).text()) - (parseInt($("#LblS10BalBOQty-" + k).prop('title')) + TotC10));
                BalQty10 = (BalQty10 > 0 ? BalQty10 : "0");
                $("#LblS10BalBOQty-" + k).text(BalQty10);

                BalQty11 = (parseInt($("#LblS11BOQty-" + k).text()) - (parseInt($("#LblS11BalBOQty-" + k).prop('title')) + TotC11));
                BalQty11 = (BalQty11 > 0 ? BalQty11 : "0");
                $("#LblS11BalBOQty-" + k).text(BalQty11);

                BalQty12 = (parseInt($("#LblS12BOQty-" + k).text()) - (parseInt($("#LblS12BalBOQty-" + k).prop('title')) + TotC12));
                BalQty12 = (BalQty12 > 0 ? BalQty12 : "0");
                $("#LblS12BalBOQty-" + k).text(BalQty12);

                BalQty13 = (parseInt($("#LblS13BOQty-" + k).text()) - (parseInt($("#LblS13BalBOQty-" + k).prop('title')) + TotC13));
                BalQty13 = (BalQty13 > 0 ? BalQty13 : "0");
                $("#LblS13BalBOQty-" + k).text(BalQty13);

                BalQty14 = (parseInt($("#LblS14BOQty-" + k).text()) - (parseInt($("#LblS14BalBOQty-" + k).prop('title')) + TotC14));
                BalQty14 = (BalQty14 > 0 ? BalQty14 : "0");
                $("#LblS14BalBOQty-" + k).text(BalQty14);

                BalQty15 = (parseInt($("#LblS15BOQty-" + k).text()) - (parseInt($("#LblS15BalBOQty-" + k).prop('title')) + TotC15));
                BalQty15 = (BalQty15 > 0 ? BalQty15 : "0");
                $("#LblS15BalBOQty-" + k).text(BalQty15);
                var TotBoBalQty = parseInt(BalQty1) + parseInt(BalQty2) + parseInt(BalQty3) + parseInt(BalQty4) + parseInt(BalQty5) + parseInt(BalQty6)
                    + parseInt(BalQty7) + parseInt(BalQty8) + parseInt(BalQty9) + parseInt(BalQty10) + parseInt(BalQty11)
                    + parseInt(BalQty12) + parseInt(BalQty13) + parseInt(BalQty14) + parseInt(BalQty15);

                $("#LblBOBalQty-" + k).text(TotBoBalQty);
            }
        }


    }

}

function CheckConfirmStatus() {
    var ChallanDate = $("#LblChallanDate").text();



    $.ajax(
{

    type: "GET",
    url: URL + "/ConfirmStatus",
    contentType: "application/json; charset=utf-8",
    async: false,
    data: { ChallanDate: JSON.stringify(ChallanDate) },
    dataType: "json",
    success: function (response) {

        if (response.d != 0) {

            if ($("#CheckSaveBTN").val() == 0) {
                $("#Btn_Save").removeClass("Button ButtonHide");
                $("#Btn_Save").addClass("btn");
            }

            if ($("#Btn_Save").val() == 'Update') {

                $("#BtnDelete").removeClass("Button ButtonHide");
                $("#BtnDelete").addClass("btn");
            }


        } else {
            if ($("#Btn_Save").val() == "Update") {

                if ($("#CheckSaveBTN").val() == 0) {
                    $("#Btn_Save").removeClass("btn Button");
                    $("#Btn_Save").addClass("ButtonHide");

                    $("#BtnDelete").removeClass("btn Button");
                    $("#BtnDelete").addClass("ButtonHide");
                }
                else {
                    $("#Btn_Save").removeClass("Button ButtonHide");
                    $("#Btn_Save").addClass("btn");
                }
            }
        }


    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});

    //if (ChallanDate == "03 july 2017") {
    //    $("#Btn_Save").removeClass("Button ButtonHide");
    //    $("#Btn_Save").addClass("btn");
    //}

}