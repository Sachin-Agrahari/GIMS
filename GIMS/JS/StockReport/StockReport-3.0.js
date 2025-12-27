var URL = "StockReport.aspx";
var $dialog = "";
$(document).ready(function () {

    $(window).on('beforeunload', function () {
        return '0';
    });
    $("#TxtScanned").focus();
    GetIpAddress();
    BindUOM();
    SetPermission();
    //BindMainType();

    //disabled = "disabled"
    //if ($("#IPLogin").val() == '')
     //   $('#DDLPremises').prop("disabled", "disabled");

    var text = "";
    var Values = "";
    $('.cType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);;


    $("#HAllSelType").val(Values);
    //  $("#HAllSelChallNo").val(text);
    $("#txtType").val(text);
    $('#txtType').prop('title', text);
    $('#DDLMType').prop('title', text);
    $("#DDLMType").click(function () {
        $('#DDL_Type').slideDown('fast');
    });
    $("#txtType").click(function () {
        $('#DDL_Type').slideDown('fast');
    });
    $("#DDLType").mouseleave(function () {
        $('#DDL_Type').slideUp('fast');
       // ChangeTypeItem();
    });

    $(".cType").change(function () {
        ChangeTypeItem();
    });

    $("#BtnAddMinus").hide();
    $('#BtnAddMore').removeClass('blinkimg');
    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "01-Apr-2016");

    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    BindPremises();

    $('#DDL_ALL').mouseleave(function (event) {

        var e = event.toElement || event.relatedTarget;
        if (e.parentNode == this || e == this) {
            return true;
        }
        $('#DDL_ALL').stop(true, false).slideUp();
    });
    $('#DDL_ALLKey').mouseleave(function (event) {

        var e = event.toElement || event.relatedTarget;
        if (e.parentNode == this || e == this) {
            return true;
        }
        $('#DDL_ALLKey').stop(true, false).slideUp();
    });
    $('#BtnSketch').click(function () {
        var Premises = $("#DDLPremises").find("option:selected").val();
        var KeyNo = $("#DDLKeyNo").find("option:selected").val();
        var Buyer = $("#DDLBuyer").find("option:selected").val();
        var Style = $("#DDLStyle").find("option:selected").val();
        var Fabric = $("#DDLFabric").find("option:selected").val();
        var Print = $("#DDLPrint").find("option:selected").val();
        var Color = $("#DDLColor").find("option:selected").val();
        var Quality = $("#DDLQuality").find("option:selected").val();
        var Process = $("#DDLProcess").find("option:selected").val();
        JStatus = $("#DDLStatus").find("option:selected").val();

        var value = $("#txtType").val().replace(" ", "");
        var words = value.split(",");
        var NoType = words.length - 1;
        //   alert(words.length-1)


        if (Process != "" || JStatus != 5 || Buyer != "" || (Style != "" && Style != "0") || KeyNo != "" || (Fabric != "" && Fabric != "0") || (Print != "" && Print != "0") || (Color != "" && Color != "0") || (Quality != "" && Quality != "0") || NoType == 1) {

            $("#DLLFilter").val("1").attr("selected", "selected");
        }
        else
            $("#DLLFilter").val("0").attr("selected", "selected");
        $('#TxtGreaterDate').val("");

        $("#Catalogdialog").dialog("open");


        $("input[name=Withfillter]").attr("checked", false);

        //  var JStatus = "";
        //  var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
        //  JStatus = $("#DDLStatus").find("option:selected").val();
        //  var Premises = $("#DDLPremises").find("option:selected").val();
        //  var KeyNo = $("#DDLKeyNo").find("option:selected").val();
        //  var Buyer = $("#DDLBuyer").find("option:selected").val();
        //  var Style = $("#DDLStyle").find("option:selected").val();
        //  var Fabric = $("#DDLFabric").find("option:selected").val();
        //  var Print = $("#DDLPrint").find("option:selected").val();
        //  var Color = $("#DDLColor").find("option:selected").val();
        //  var Quality = $("#DDLQuality").find("option:selected").val();
        //  var Process = $("#DDLProcess").find("option:selected").val();
        //  var JDateFrom = $("#TxtFromDate").val();
        //  var JDateTo = $("#TxtToDate").val();
        ////  var Jtype = $("#DDLType").find("option:selected").val();
        //  var Jtype = $("#HAllSelType").val();
        //  url = "../../TandAapproval/Popup/FabricSketchPopUp.aspx?Buyer=" + Buyer + "&Style=" + Style + "&Key_Number=" + KeyNo + "&Fabric=" + Fabric + "&Print=" + Print + "&Color=" + Color + "&Quality=" + Quality + "";
        //  url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process=" + Process + "";
        //  window.open(url, 'popup_window', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');


    });
    $('input[name="Withfillter"]').click(function () {

        var JWithfillter = $('input[name=Withfillter]:checked').val();

        var JStatus = "";
        var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
        JStatus = $("#DDLStatus").find("option:selected").val();
        var Premises = $("#DDLPremises").find("option:selected").val();
        var KeyNo = $("#DDLKeyNo").find("option:selected").val();
        var Buyer = $("#DDLBuyer").find("option:selected").val();
        var Style = $("#DDLStyle").find("option:selected").val();
        var Fabric = $("#DDLFabric").find("option:selected").val();
        var Print = $("#DDLPrint").find("option:selected").val();
        var Color = $("#DDLColor").find("option:selected").val();
        var Quality = $("#DDLQuality").find("option:selected").val();
        var Process = $("#DDLProcess").find("option:selected").val();
        var JDateFrom = $("#TxtFromDate").val();
        var JDateTo = $("#TxtToDate").val();

        var Jtype = $("#HAllSelType").val();

        if (JWithfillter == '1') {
            url = "../../TandAapproval/Popup/FabricSketchPopUp.aspx?Buyer=" + Buyer + "&Style=" + Style + "&Key_Number=" + KeyNo + "&Fabric=" + Fabric + "&Print=" + Print + "&Color=" + Color + "&Quality=" + Quality + "";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process=" + Process + "&FilterID=" + JWithfillter + "";
        }
        else {
            url = "../../TandAapproval/Popup/FabricSketchPopUp.aspx?Buyer=0&Style=0&Key_Number=" + KeyNo + "&Fabric=0&Print=0&Color=0&Quality=0";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process=" + Process + "&FilterID=" + JWithfillter + "";
        }
        window.open(url, 'popup_window', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');



    });
    $("#DDLProcess").change(function () {
        HighLighteExecute();
    });
    $("#DDLBuyer").change(function () {
        HighLighteExecute();
        $('#DDL_ALLKey').stop(true, false).slideDown();
        var FabricAlredysel = $("#DDLFabric").find("option:selected").val();
        if (FabricAlredysel == "0" || FabricAlredysel == "")
            BindCommonControl(4, "DDLFabric"); //Fabric       

        BindCommonControl(2, "DDLStyle"); //Style
      //  BindCommonControl(8, "DDLProcess"); //Process
        //   BindCommonControl(9, "DDLContent"); //Content
        //BindStyle();
        // BindReport();
    });
    $("#DDLContent").change(function () {
        HighLighteExecute();
    });
    $("#DDLStyle").change(function () {
        HighLighteExecute();
        //$('#DDL_ALLKey').stop(true, false).slideUp();
        BindCommonControl(3, "DDLKeyNo");  //Key Number 
        // BindKeyNumber();
     //   BindCommonControl(4, "DDLFabric"); //Fabric 
        //  BindFabric();
        //BindCommonControl(5, "DDLPrint"); //Print 
        ////BindPrint();
        //BindCommonControl(6, "DDLColor"); //Colour
        //BindColour();
        // BindReport();
    });
    $("#DDLKeyNo").change(function () {
        HighLighteExecute();
        BindCommonControl(4, "DDLFabric"); //Fabric 

        // BindFabric();
        // BindCommonControl(5, "DDLPrint"); //Print 
        // //  BindPrint();
        // BindCommonControl(6, "DDLColor"); //Colour
        //// BindColour();
        // BindCommonControl(7, "DDLQuality"); //Colour
        //  BindQuality();
        //  BindReport();
    });
    $('#DDLFabric').change(function () {
        HighLighteExecute();
        // $("#BtnAddMore").addClass('blinkimg');
        $('#DDL_ALL').stop(true, false).slideDown();
        BindCommonControl(5, "DDLPrint"); //Print 
        // BindPrint();        
        BindCommonControl(6, "DDLColor"); //Colour
        //BindColour();
        BindCommonControl(7, "DDLQuality"); //Colour
        BindCommonControl(8, "DDLProcess"); //Process
        // BindQuality();
        // BindReport();

    });
    $('#DDLPrint').change(function () {
        HighLighteExecute();
        BindCommonControl(6, "DDLColor"); //Colour
        //  BindColour();
        //  BindReport();

    });
    $('#DDLColor').change(function () {
        HighLighteExecute();
        //$('#DDL_ALL').stop(true, false).slideUp();
        // BindQuality();
        BindCommonControl(7, "DDLQuality"); //Colour
        //  BindReport();
     //   BindCommonControl(8, "DDLProcess"); //Colour
    });
    $('#DDLQuality').change(function () {
        HighLighteExecute();
        //$('#DDL_ALL').stop(true, false).slideUp();
        //    BindReport();
    });
    $('#DDLStatus').change(function () {
        HighLighteExecute();
      //  BindCommonControl(1, "DDLBuyer");  //Buyer
      //  BindCommonControl(4, "DDLFabric"); //Fabric
       // BindCommonControl(8, "DDLProcess"); //Process
        // BindReport();
    });
    //$('#DDLType').change(function () {
    BindCommonControl(1, "DDLBuyer");  //Buyer
    BindCommonControl(4, "DDLFabric"); //Fabric
    BindCommonControl(8, "DDLProcess"); //Process
    // BindCommonControl(9, "DDLContent"); //Content

    //  });
    $('#DDLPremises').change(function () {
        HighLighteExecute();
      //  BindCommonControl(1, "DDLBuyer");  //Buyer
     //   BindCommonControl(4, "DDLFabric"); //Fabric
      //  BindCommonControl(8, "DDLProcess"); //Process
        // BindReport();
    });
    $('#TxtFromDate').change(function () {
        HighLighteExecute();
     //   BindCommonControl(1, "DDLBuyer");  //Buyer
      //  BindCommonControl(4, "DDLFabric"); //Fabric
      //  BindCommonControl(8, "DDLProcess"); //Process
        //   BindReport();
    });
    $('#TxtToDate').change(function () {
        HighLighteExecute();
      //  BindCommonControl(1, "DDLBuyer");  //Buyer
      //  BindCommonControl(4, "DDLFabric"); //Fabric
      //  BindCommonControl(8, "DDLProcess"); //Process
        //  BindReport();
    });
    $("#BtnAddMore").click(function () {

        $("#DvMoreFilter").stop().slideToggle();
        $("#BtnAddMore").hide();
        $("#BtnAddMinus").show();
        return false;
    });
    $("#BtnAddMinus").click(function () {
        $("#DvMoreFilter").stop().slideUp();
        $("#BtnAddMore").show();
        $("#BtnAddMinus").hide();
        return false;
    });
    $("#BtnAddMore").hover(function () {
        $(this).stop().css({
            "cursor": "pointer"
        })
    });
    $("#RDAssorted").click(function () {
    //    BindCommonControl(1, "DDLBuyer");  //Buyer
      //  BindCommonControl(4, "DDLFabric"); //Fabric
    //    BindCommonControl(8, "DDLProcess"); //Process
        //     BindReport();
    });
    $("#RDFabric").click(function () {
    //    BindCommonControl(1, "DDLBuyer");  //Buyer
     //   BindCommonControl(4, "DDLFabric"); //Fabric
     //   BindCommonControl(8, "DDLProcess"); //Process
        //   BindReport();
    });

    $("#TxtScanned").keypress(function (e) {

        if (e.which == 13) {
            var scanedType = 0;
            var ScannedText = $(this).val();


            if (ScannedText.length == 16) {
                var Premises = ScannedText.substr(1, 2);
                var ChallanType = ScannedText.substr(3, 1) == 0 ? "P" : "G";
                var ChallanYear = ScannedText.substr(4, 2);
                var ChallanNo = ChallanType + ChallanYear + '-' + ScannedText.substr(7, 5);
                var MaterialGroup = parseInt(ScannedText.substr(12, 3));
                BindScannedDetail(Premises, ChallanNo, MaterialGroup, scanedType);
            }
            else if (ScannedText.length == 18) {
                //5017078300 0002 010 005

                var ChallanType = ScannedText.substr(1, 1) == 0 ? "P" : "G";
                var ChallanYear = ScannedText.substr(2, 2);
                var ChallanMonth = ScannedText.substr(4, 2);
                var Premises = ScannedText.substr(6, 2);
                var wowenType = ScannedText.substr(9, 1) == 0 ? "W" : "K";
                var ChallanNo = ScannedText.substr(10, 4);
                var MaterialGroup = parseInt(ScannedText.substr(14, 3));

                ChallanNo = ChallanType + ChallanYear + ChallanMonth + '-' + Premises + '-' + wowenType + '-' + ChallanNo;

                BindScannedDetail(Premises, ChallanNo, MaterialGroup, scanedType);
            }
            else if (ScannedText.length == 20) {
                scanedType = 1;
                var Premises = ScannedText.substr(1, 2);
                var ChallanType = ScannedText.substr(3, 1) == 0 ? "P" : "G";
                var ChallanYear = ScannedText.substr(4, 2);
                var ChallanNo = ChallanType + ChallanYear + '-' + ScannedText.substr(7, 5);

                var FileIndexASC = String.fromCharCode(ScannedText.substr(12, 2));
                var FileIndexNo = parseInt(ScannedText.substr(15, 3));
                var MaterialGroup = FileIndexASC + '-' + FileIndexNo;

                BindScannedDetail(Premises, ChallanNo, MaterialGroup, scanedType);
            }
            else if (ScannedText.length == 22) {
                scanedType = 1;

                var ChallanType = ScannedText.substr(1, 1) == 0 ? "P" : "G";
                var ChallanYear = ScannedText.substr(2, 2);
                var ChallanMonth = ScannedText.substr(4, 2);
                var Premises = ScannedText.substr(6, 2);
                var wowenType = ScannedText.substr(8, 1) == 0 ? "W" : "K";
                var ChallanNo = ScannedText.substr(9, 4);
                ChallanNo = ChallanType + ChallanYear + ChallanMonth + '-' + Premises + '-' + wowenType + '-' + ChallanNo;

                var MaterialGroup = parseInt(ScannedText.substr(13, 3));

                var FileIndexASC = String.fromCharCode(ScannedText.substr(16, 2));
                var FileIndexNo = parseInt(ScannedText.substr(18, 3));
                var MaterialGroup = FileIndexASC + '-' + FileIndexNo;

                BindScannedDetail(Premises, ChallanNo, MaterialGroup, scanedType);
            }
            else {
                var res = ScannedText.split("-");
                var Premises = res[0];
                var ChallanNo = res[1] + "-" + res[2];
                var MaterialGroup = res[3];
                if (res.length == 4)
                    BindScannedDetail(Premises, ChallanNo, MaterialGroup, scanedType);
                else if (res.length == 5) {
                    scanedType = 1;
                    MaterialGroup = res[3] + '-' + res[4];
                    BindScannedDetail(Premises, ChallanNo, MaterialGroup, scanedType);
                }
            }

            BindReport();
            MouseCouse(1, e);
            $(this).val('');
            return false;
        }


    });

    $("#Sortmaterial").click(function () {
        var src = $(this).attr('src').split('/');
        var file = src[src.length - 1];

        if (file.contains('Down1')) {

            var src = $(this).attr("src").replace("Down1", "Up2");
            $(this).attr("src", src);
            var src1 = $(this).attr("src").replace("Up2", "Down1");

            $("#SortProcess").attr("src", src1);
            $("#SortPrintColour").attr("src", src1);
            $("#LastShippDt").attr("src", src1);
            $("#OrderQty").attr("src", src1);
            $("#ShipPer").attr("src", src1);
            $("#SortQty").attr("src", src1);

            $("#HSortBy").val('Fabric');
            $("#HSortType").val('Desc');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('Fabric');
            $("#HSortType").val('Asc');
            BindReport();
        }
    });
    $("#SortProcess").click(function () {
        var src = $(this).attr('src').split('/');
        var file = src[src.length - 1];

        if (file.contains('Down1')) {
            var src = $(this).attr("src").replace("Down1", "Up2");
            $(this).attr("src", src);

            var src1 = $(this).attr("src").replace("Up2", "Down1");

            $("#Sortmaterial").attr("src", src1);
            $("#SortPrintColour").attr("src", src1);
            $("#LastShippDt").attr("src", src1);
            $("#OrderQty").attr("src", src1);
            $("#ShipPer").attr("src", src1);
            $("#SortQty").attr("src", src1);




            $("#HSortBy").val('Process');
            $("#HSortType").val('Desc');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('Process');
            $("#HSortType").val('Asc');
            BindReport();
        }
    });
    $("#SortPrintColour").click(function () {
        var src = $(this).attr('src').split('/');
        var file = src[src.length - 1];

        if (file.contains('Down1')) {
            var src = $(this).attr("src").replace("Down1", "Up2");
            $(this).attr("src", src);

            var src1 = $(this).attr("src").replace("Up2", "Down1");

            $("#SortProcess").attr("src", src1);
            $("#Sortmaterial").attr("src", src1);
            $("#LastShippDt").attr("src", src1);
            $("#OrderQty").attr("src", src1);
            $("#ShipPer").attr("src", src1);
            $("#SortQty").attr("src", src1);


            $("#HSortBy").val('Print');
            $("#HSortType").val('Desc');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('Print');
            $("#HSortType").val('Asc');
            BindReport();
        }
    });
    $("#LastShippDt").click(function () {
        var src = $(this).attr('src').split('/');
        var file = src[src.length - 1];

        if (file.contains('Down1')) {
            var src = $(this).attr("src").replace("Down1", "Up2");
            $(this).attr("src", src);

            var src1 = $(this).attr("src").replace("Up2", "Down1");

            $("#SortProcess").attr("src", src1);
            $("#Sortmaterial").attr("src", src1);
            $("#SortPrintColour").attr("src", src1);
            $("#OrderQty").attr("src", src1);
            $("#ShipPer").attr("src", src1);
            $("#SortQty").attr("src", src1);

            $("#HSortBy").val('LastShippedDt_Sort Desc');
            $("#HSortType").val('');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('LastShippedDt_Sort Asc');
            $("#HSortType").val('');
            BindReport();
        }
    });
    $("#OrderQty").click(function () {
        var src = $(this).attr('src').split('/');
        var file = src[src.length - 1];

        if (file.contains('Down1')) {
            var src = $(this).attr("src").replace("Down1", "Up2");
            $(this).attr("src", src);

            var src1 = $(this).attr("src").replace("Up2", "Down1");

            $("#SortProcess").attr("src", src1);
            $("#Sortmaterial").attr("src", src1);
            $("#SortPrintColour").attr("src", src1);
            $("#LastShippDt").attr("src", src1);
            $("#ShipPer").attr("src", src1);
            $("#SortQty").attr("src", src1);

            $("#HSortBy").val('QUANTITY Desc');
            $("#HSortType").val('');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('QUANTITY asc');
            $("#HSortType").val('');
            BindReport();
        }
    });
    $("#ShipPer").click(function () {
        var src = $(this).attr('src').split('/');
        var file = src[src.length - 1];

        if (file.contains('Down1')) {
            var src = $(this).attr("src").replace("Down1", "Up2");
            $(this).attr("src", src);
            var src1 = $(this).attr("src").replace("Up2", "Down1");
            $("#SortProcess").attr("src", src1);
            $("#Sortmaterial").attr("src", src1);
            $("#SortPrintColour").attr("src", src1);
            $("#LastShippDt").attr("src", src1);
            $("#OrderQty").attr("src", src1);
            $("#SortQty").attr("src", src1);

            $("#HSortBy").val('Shipped_Quantity Desc');
            $("#HSortType").val('');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('Shipped_Quantity Asc');
            $("#HSortType").val('');
            BindReport();
        }
    });
    $("#SortQty").click(function () {
        var src = $(this).attr('src').split('/');
        var file = src[src.length - 1];

        if (file.contains('Down1')) {
            var src = $(this).attr("src").replace("Down1", "Up2");
            $(this).attr("src", src);
            var src1 = $(this).attr("src").replace("Up2", "Down1");

            $("#SortProcess").attr("src", src1);
            $("#Sortmaterial").attr("src", src1);
            $("#SortPrintColour").attr("src", src1);
            $("#LastShippDt").attr("src", src1);
            $("#OrderQty").attr("src", src1);
            $("#ShipPer").attr("src", src1);

            $("#HSortBy").val('Act_LeftOver');
            $("#HSortType").val('Desc');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('Act_LeftOver');
            $("#HSortType").val('Asc');
            BindReport();
        }
    });

    $("#Catalogdialog").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        closeOnEscape: true,
        width: 260,
        //  beforeClose: function (event, ui) { return false; },
        dialogClass: "noclose"


    });

    BindReport();
    $("#BtnView").click(function () {

        var JWithfillter = $("#DLLFilter").find("option:selected").val();
        var JStatus = "";
        var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
        JStatus = $("#DDLStatus").find("option:selected").val();
        var Premises = $("#DDLPremises").find("option:selected").val();
        var KeyNo = $("#DDLKeyNo").find("option:selected").val();
        var Buyer = $("#DDLBuyer").find("option:selected").val();
        var Style = $("#DDLStyle").find("option:selected").val();
        var Fabric = $("#DDLFabric").find("option:selected").val();
        var Print = $("#DDLPrint").find("option:selected").val();
        var Color = $("#DDLColor").find("option:selected").val();
        var Quality = $("#DDLQuality").find("option:selected").val();
        var Process = $("#DDLProcess").find("option:selected").val();
        var JDateFrom = $("#TxtFromDate").val();
        var JDateTo = $("#TxtToDate").val();

        var DLLIndex = $("#DLLIndex").find("option:selected").val();

        var Jtype = $("#HAllSelType").val();
        var GreatQty = $("#TxtGreaterQty").val();
        var GreatDate = $("#TxtGreaterDate").val();

        var DDLQtyLessGreater = $("#DDLQtyLessGreater").find("option:selected").val();
        var DDLDateLessGreater = $("#DDLDateLessGreater").find("option:selected").val();

        var UOM = $("#DDLUOM").find("option:selected").val();

        if (GreatQty != "" && GreatQty != "0") {
            GreatQty = DDLQtyLessGreater + " " + GreatQty;
        }

        if (GreatDate != "") {
            GreatDate = DDLDateLessGreater + " @" + GreatDate + "@ ";
        }

        var Univalserach = $("#TxtUniversalSearch").val().trim();

        //if ($("#ChkQty").checked) {
        //    if (GreatQty == "" || GreatQty == "0") {
        //        alert("Enter Value");
        //        return;
        //    }
        //}

        //if ($("#ChkShipped").checked) {
        //    if (GreatDate == "") {
        //        alert("Enter Date");
        //        return;
        //    }
        //}

        if (Univalserach.toString().indexOf('+') > 0)
            Univalserach = Univalserach.replace('+','PlusS')

        var pathname = "Http://" + window.location.host;

        if (JWithfillter == '1') {
            url = pathname + "/TandAapproval/Popup/FabricSketchPopUp.aspx?Buyer=" + Buyer + "&Style=" + Style + "&Key_Number=" + KeyNo + "&Fabric=" + Fabric + "&Print=" + Print + "&Color=" + Color + "&Quality=" + Quality + "&Index=" + DLLIndex + "";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType="
                + JRadioBtn_Dates + "&Process=" + Process + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date=" + GreatDate
                + "&Univalserach=" + Univalserach + "&UOM=" + UOM + "";
        }
        else {
            url = pathname + "/TandAapproval/Popup/FabricSketchPopUp.aspx?Buyer=0&Style=0&Key_Number=" + KeyNo + "&Fabric=0&Print=0&Color=0&Quality=0";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType="
                + JRadioBtn_Dates + "&Process=" + Process + "&Index=" + DLLIndex + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date="
                + GreatDate + "&Univalserach=" + Univalserach + "&UOM=" + UOM + "";
        }

        window.open(url, 'popup_window', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })
    $("#BtnPreview").click(function () {

        var JWithfillter = $("#DLLFilter").find("option:selected").val();
        var JStatus = "";
        var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
        JStatus = $("#DDLStatus").find("option:selected").val();
        var Premises = $("#DDLPremises").find("option:selected").val();
        var KeyNo = $("#DDLKeyNo").find("option:selected").val();
        var Buyer = $("#DDLBuyer").find("option:selected").val();
        var Style = $("#DDLStyle").find("option:selected").val();
        var Fabric = $("#DDLFabric").find("option:selected").val();
        var Print = $("#DDLPrint").find("option:selected").val();
        var Color = $("#DDLColor").find("option:selected").val();
        var Quality = $("#DDLQuality").find("option:selected").val();
        var Process = $("#DDLProcess").find("option:selected").val();
        var JDateFrom = $("#TxtFromDate").val();
        var JDateTo = $("#TxtToDate").val();

        var DLLIndex = $("#DLLIndex").find("option:selected").val();

        var Jtype = $("#HAllSelType").val();
        var GreatQty = $("#TxtGreaterQty").val();
        var GreatDate = $("#TxtGreaterDate").val();

        var DDLQtyLessGreater = $("#DDLQtyLessGreater").find("option:selected").val();
        var DDLDateLessGreater = $("#DDLDateLessGreater").find("option:selected").val();

        if (GreatQty != "" && GreatQty != "0") {
            GreatQty = DDLQtyLessGreater + " " + GreatQty;
        }

        if (GreatDate != "") {
            GreatDate = DDLDateLessGreater + " @" + GreatDate + "@ ";
        }

        var UOM = $("#DDLUOM").find("option:selected").val();

        var Univalserach = $("#TxtUniversalSearch").val().trim();

        //if ($("#ChkQty").checked) {
        //    if (GreatQty == "" || GreatQty == "0") {
        //        alert("Enter Value");
        //        return;
        //    }
        //}

        //if ($("#ChkShipped").checked) {
        //    if (GreatDate == "") {
        //        alert("Enter Date");
        //        return;
        //    }
        //}

        var pathname = "Http://" + window.location.host;
        if (Univalserach.toString().indexOf('+') > 0)
            Univalserach = Univalserach.replace('+', 'PlusS')


        if (JWithfillter == '1') {
            url = pathname + "/TandAapproval/Popup/FabricSketchPopUpView.aspx?Buyer=" + Buyer + "&Style=" + Style + "&Key_Number=" + KeyNo + "&Fabric=" + Fabric + "&Print=" + Print + "&Color=" + Color + "&Quality=" + Quality + "&Index=" + DLLIndex + "";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType="
                + JRadioBtn_Dates + "&Process=" + Process + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date=" + GreatDate
                + "&Univalserach=" + Univalserach + "&UOM=" + UOM + "";
        }
        else {
            url = pathname + "/TandAapproval/Popup/FabricSketchPopUpView.aspx?Buyer=0&Style=0&Key_Number=" + KeyNo + "&Fabric=0&Print=0&Color=0&Quality=0";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType="
                + JRadioBtn_Dates + "&Process=" + Process + "&Index=" + DLLIndex + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date="
                + GreatDate + "&Univalserach=" + Univalserach + "&UOM=" + UOM + "";
        }
        //if (JWithfillter == '1') {
        //    url = pathname + "/TandAapproval/Popup/FabricSketchPopUp.aspx?Buyer=" + Buyer + "&Style=" + Style + "&Key_Number=" + KeyNo + "&Fabric=" + Fabric + "&Print=" + Print + "&Color=" + Color + "&Quality=" + Quality + "&Index=" + DLLIndex + "";
        //    url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process=" + Process + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date=" + GreatDate + "&Univalserach=" + Univalserach + "";
        //}
        //else {
        //    url = pathname + "/TandAapproval/Popup/FabricSketchPopUp.aspx?Buyer=0&Style=0&Key_Number=" + KeyNo + "&Fabric=0&Print=0&Color=0&Quality=0";
        //    url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process=" + Process + "&Index=" + DLLIndex + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date=" + GreatDate + "&Univalserach=" + Univalserach + "";
        //}

        window.open(url, 'popup_window', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })
    $("#BtnExecute").click(function () {
        NormalExecute();
        BindReport();
    });
    $('#TxtGreaterDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $("#ChkQty").change(function () {
        if (this.checked) {

        }
        else {
            $("#TxtGreaterQty").val("0");
        }
    });
    $("#TxtUniversalSearch").keypress(function (e) {
        if (e.which == 13) {
            BindReport();
            return false;
        }
    });
    $("#BtnExcel").click(function () {
        ExportExcel();
    })
    $("#BtnPendingCart").click(function () {
        SavePendingTask();
    });
    $("#BtnCancelCart").click(function () {

        window.location.reload();

    });
    $("#BtnAcc").click(function () {
        var pathname = "Http://" + window.location.host;
        var page = pathname + "/Test/AccessoryStockReport/Acc_StockReport.aspx";
        var newwindow = window.open(page, '_blank');

    });
    $("#tab1").click(function () {
        //var pathname = "Http://" + window.location.host;
        //var page = pathname + "/test/stockreport.aspx";
        //var newwindow = window.open(page, '_self');

        $("#HYarn").val(0);
        BindReport();

    });
    $("#tab2").click(function () {
        var pathname = "Http://" + window.location.host;
        var page = pathname + "/Test/AccessoryStockReport/Acc_StockReport.aspx";
        var newwindow = window.open(page, '_self');
    });
    $("#tab3").click(function () {
        $("#HYarn").val(1);
        BindReport();
    });
    $('#DDLPDFType').change(function () {
        var PDFType = $('#DDLPDFType').val();

        var JWithfillter = $("#DLLFilter").find("option:selected").val();
        var JStatus = "";
        var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
        JStatus = $("#DDLStatus").find("option:selected").val();
        var Premises = $("#DDLPremises").find("option:selected").val();
        var KeyNo = $("#DDLKeyNo").find("option:selected").val();
        var Buyer = $("#DDLBuyer").find("option:selected").val();
        var Style = $("#DDLStyle").find("option:selected").val();
        var Fabric = $("#DDLFabric").find("option:selected").val();
        var Print = $("#DDLPrint").find("option:selected").val();
        var Color = $("#DDLColor").find("option:selected").val();
        var Quality = $("#DDLQuality").find("option:selected").val();
        var Process = $("#DDLProcess").find("option:selected").val();
        var JDateFrom = $("#TxtFromDate").val();
        var JDateTo = $("#TxtToDate").val();

        var DLLIndex = $("#DLLIndex").find("option:selected").val();

        var Jtype = $("#HAllSelType").val();
        var GreatQty = $("#TxtGreaterQty").val();
        var GreatDate = $("#TxtGreaterDate").val();

        var DDLQtyLessGreater = $("#DDLQtyLessGreater").find("option:selected").val();
        var DDLDateLessGreater = $("#DDLDateLessGreater").find("option:selected").val();

        if (GreatQty != "" && GreatQty != "0") {
            GreatQty = DDLQtyLessGreater + " " + GreatQty;
        }

        if (GreatDate != "") {
            GreatDate = DDLDateLessGreater + " @" + GreatDate + "@ ";
        }

        var UOM = $("#DDLUOM").find("option:selected").val();

        var Univalserach = $("#TxtUniversalSearch").val().trim();
        var pathname = "Http://" + window.location.host;

        if (JWithfillter == '1') {
            url = pathname + "/TandAapproval/Popup/FabricSketchPopUpView.aspx?Buyer=" + Buyer + "&Style=" + Style + "&Key_Number=" + KeyNo + "&Fabric=" + Fabric + "&Print=" + Print + "&Color=" + Color + "&Quality=" + Quality + "&Index=" + DLLIndex + "";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType="
                + JRadioBtn_Dates + "&Process=" + Process + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date=" + GreatDate
                + "&Univalserach=" + Univalserach + "&UOM=" + UOM + "&PDFType=" + PDFType + "";
        }
        else {
            url = pathname + "/TandAapproval/Popup/FabricSketchPopUpView.aspx?Buyer=0&Style=0&Key_Number=" + KeyNo + "&Fabric=0&Print=0&Color=0&Quality=0";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType="
                + JRadioBtn_Dates + "&Process=" + Process + "&Index=" + DLLIndex + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date="
                + GreatDate + "&Univalserach=" + Univalserach + "&UOM=" + UOM + "&PDFType=" + PDFType + "";
        }
        $('#DDLPDFType').val(0).find('option:selected');
        window.open(url, 'popup_window', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');

    });
});
function destroyPopUps() {
    // window.opener.location = '../../ExportOrder/Entry/IssueChallanUpdation/IntertransferChallan.aspx';
    InterChallanwindow.close();
}

function OnLoadCallEditMethod(ScannedText, LoginName, Yarn) {
    $("#HYarn").val(Yarn);



    $("#HLogin").val(LoginName);
    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-15d");

    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#DDLType").val("0").attr("selected", "selected");
    $("#DDLStatus").val("").attr("selected", "selected");
    $("#DDLPremises").val("").attr("selected", "selected");

    // BindCommonControl(8, "DDLProcess"); //Process
    // BindPremises();
    // BindCommonControl(1, "DDLBuyer");  //Buyer
    //  BindCommonControl(4, "DDLFabric"); //Fabric




    $("#TxtScanned").val(ScannedText);
    var res = ScannedText.split("-");
    var Premises = res[0];
    var ChallanNo = res[1] + "-" + res[2];
    var MaterialGroup = res[3];

    BindScannedDetail(Premises, ChallanNo, MaterialGroup);
    //BindReport();



}
function BindScannedDetail(Premises, ChallanNo, MaterialGroup, scandType) {


    $.ajax(
    {
        type: "GET",
        url: URL + "/GetScannedDetail",
        contentType: "application/json; charset=utf-8",
        data: { PremisesId: JSON.stringify(Premises), ChallanNo: JSON.stringify(ChallanNo), MaterialGroup: JSON.stringify(MaterialGroup), scandType: JSON.stringify(scandType) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $("#TxtFromDate").val(this.GRN_Date);
                $("#DDLType").val("0").attr("selected", "selected");
                $("#DDLProcess").val(this.Process).attr("selected", "selected");
                $("#DDLStatus").val("").attr("selected", "selected");
                $("#DDLBuyer").val(this.Buyer).attr("selected", "selected");
                BindCommonControl(2, "DDLStyle"); //Style
                // $("#DDLStyle").val(this.Style).attr("selected", "selected");
                // BindCommonControl(3, "DDLKeyNo");  //Key Number 
                //    $("#DDLKeyNo").val(this.Key_Number).attr("selected", "selected");
                // $("#HScannedKeyNumber").val(this.Key_Number);
                BindCommonControl(4, "DDLFabric"); //Fabric                                              
                $("#DDLFabric").val(this.Fabric).attr("selected", "selected");
                BindCommonControl(5, "DDLPrint"); //Print 
                $("#DDLPrint").val(this.Print).attr("selected", "selected");
                BindCommonControl(6, "DDLColor"); //Colour
                $("#DDLColor").val(this.Colour).attr("selected", "selected");
                BindCommonControl(7, "DDLQuality"); //Colour
                $("#DDLQuality").val(this.Quality).attr("selected", "selected");
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindCommonControl(Filter, DropDownName) {



    var JStatus = "";
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();

    JStatus = $("#DDLStatus").find("option:selected").val();

    var Premises = $("#DDLPremises").find("option:selected").val();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();

    var Style = $("#DDLStyle").find("option:selected").val();
    var Fabric = $("#DDLFabric").find("option:selected").val();
    var Print = $("#DDLPrint").find("option:selected").val();
    var Color = $("#DDLColor").find("option:selected").val();
    var Quality = $("#DDLQuality").find("option:selected").val();
    var Process = $("#DDLProcess").find("option:selected").val();
    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    var Content = $("#TxtUniversalSearch").val().trim();

    var Jtype = $("#HAllSelType").val();

    if (typeof Buyer === "undefined")
        Buyer = "0";

    if (typeof Style === "undefined")
        Style = "0";

    if (typeof Fabric === "undefined")
        Fabric = "0";

    if (typeof Process === "undefined")
        Process = "";
    //var Jtype = $("#DDLType").find("option:selected").val();

    var Src = "";

    var StrTable = "";
    var RowNo = 0;
    $('#' + DropDownName).find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonControlDropDown",

        contentType: "application/json; charset=utf-8",
        data: {
            Key_Number: JSON.stringify(KeyNo), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Fabric: JSON.stringify(Fabric),
            Print: JSON.stringify(Print), Color: JSON.stringify(Color), Quality: JSON.stringify(Quality), Premises: JSON.stringify(Premises),
            Type: JSON.stringify(Jtype), ShippedStatus: JSON.stringify(JStatus), DateFrom: JSON.stringify(JDateFrom), DateTo: JSON.stringify(JDateTo)
             , PType: JSON.stringify(JRadioBtn_Dates), Process: JSON.stringify(Process), Content: JSON.stringify(Content), FilterID: JSON.stringify(Filter)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#' + DropDownName).append($("<option selected='true'></option>").attr("value", "").text("-Select-"));
            $.each(response.d, function () {
                $('#' + DropDownName).append($("<option></option>").attr("value", this.DataId).text(this.Datavalue));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindUOM() {
    $('#DDLUOM').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindUOM",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLUOM').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLUOM').append($("<option></option>").attr("value", this.PREMISESID).text(this.PREMISES));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPremises() {


    $('#DDLPremises').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLPremises').append($("<option selected='true'></option>").attr("value", "").text("-Select-"));
            $.each(response.d, function () {
                if (this.PREMISESID == "RCMAN403")
                    $('#DDLPremises').append($("<option selected='selected'></option>").attr("value", this.PREMISESID).text(this.PREMISES));
                else
                    $('#DDLPremises').append($("<option></option>").attr("value", this.PREMISESID).text(this.PREMISES));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBuyer() {

    var Premises = $("#DDLPremises").find("option:selected").val();
    var JStatus = $("#DDLStatus").find("option:selected").val();
    var JFromDate = $("#TxtFromDate").val();
    var JToDate = $("#TxtToDate").val();

    $('#DDLBuyer').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBuyer",

        contentType: "application/json; charset=utf-8",
        data: { Premises: JSON.stringify(Premises), status: JSON.stringify(JStatus), fromdate: JSON.stringify(JFromDate), todate: JSON.stringify(JToDate) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLBuyer').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLBuyer').append($("<option></option>").attr("value", this.Id).text(this.Buyer));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBrand() {
    BindStyle();
    var BuyerId = $("#DDLBuyer").find("option:selected").val();
    $('#DDLBrand').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBrand",

        contentType: "application/json; charset=utf-8",
        data: { BuyerId: JSON.stringify(BuyerId) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLBrand').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLBrand').append($("<option></option>").attr("value", this.Id).text(this.Brand));

            });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStyle() {
    var Premises = $("#DDLPremises").find("option:selected").val();
    var BuyerId = $("#DDLBuyer").find("option:selected").val();

    $('#DDLStyle').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStyle",
        contentType: "application/json; charset=utf-8",
        data: { BuyerId: JSON.stringify(BuyerId), Premises: JSON.stringify(Premises) },
        dataType: "json",
        async: false,
        success: function (response) {

            $('#DDLStyle').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLStyle').append($("<option></option>").attr("value", this.Id).text(this.Style));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKeyNumber() {
    var Premises = $("#DDLPremises").find("option:selected").val();
    var StyleId = $("#DDLStyle").find("option:selected").val();
    $('#DDLKeyNo').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindKey_Number",
        contentType: "application/json; charset=utf-8",
        data: { StyleId: JSON.stringify(StyleId), Premises: JSON.stringify(Premises) },
        dataType: "json",
        async: false,
        success: function (response) {

            $('#DDLKeyNo').append($("<option selected='true'></option>").attr("value", "").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLKeyNo').append($("<option></option>").attr("value", this.Key_Number).text(this.Key_Number));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindFabric() {

    var Premises = $("#DDLPremises").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();

    var KeyNo = $("#DDLKeyNo").find("option:selected").val();

    $('#DDLFabric').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindFabric",
        contentType: "application/json; charset=utf-8",
        data: { Key_Number: JSON.stringify(KeyNo), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Premises: JSON.stringify(Premises) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLFabric').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLFabric').append($("<option></option>").attr("value", this.Id).text(this.Fabric));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPrint() {
    var Premises = $("#DDLPremises").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();

    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var FabId = $("#DDLFabric").find("option:selected").val();
    $('#DDLPrint').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPrint",
        contentType: "application/json; charset=utf-8",
        data: { Key_Number: JSON.stringify(KeyNo), FabId: JSON.stringify(FabId), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Premises: JSON.stringify(Premises) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLPrint').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLPrint').append($("<option></option>").attr("value", this.Id).text(this.PrintName));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindColour() {
    var Premises = $("#DDLPremises").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();

    var FabId = $("#DDLFabric").find("option:selected").val();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var PrintId = $("#DDLPrint").find("option:selected").val();

    $('#DDLColor').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindColour",
        contentType: "application/json; charset=utf-8",
        data: { Key_Number: JSON.stringify(KeyNo), Fabric: JSON.stringify(FabId), PrintID: JSON.stringify(PrintId), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Premises: JSON.stringify(Premises) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLColor').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLColor').append($("<option></option>").attr("value", this.Id).text(this.ColourName));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindQuality() {
    var Premises = $("#DDLPremises").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();

    var FabId = $("#DDLFabric").find("option:selected").val();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Color = $("#DDLColor").find("option:selected").val();
    $('#DDLQuality').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindQuality",
        contentType: "application/json; charset=utf-8",
        data: { Key_Number: JSON.stringify(KeyNo), Fabric: JSON.stringify(FabId), Colour: JSON.stringify(Color), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Premises: JSON.stringify(Premises) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLQuality').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLQuality').append($("<option></option>").attr("value", this.Id).text(this.Quality));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReport() {

    $("#TblStockReport").find("tr:gt(0)").remove();

    var JStatus = "";
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();

    JStatus = $("#DDLStatus").find("option:selected").val();

    var Premises = $("#DDLPremises").find("option:selected").val();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();
    var Fabric = $("#DDLFabric").find("option:selected").val();
    var Print = $("#DDLPrint").find("option:selected").val();
    var Color = $("#DDLColor").find("option:selected").val();
    var Quality = $("#DDLQuality").find("option:selected").val();
    var Content = $("#TxtUniversalSearch").val().trim();
    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    // var Jtype = $("#DDLType").find("option:selected").val();

    var Jtype = $("#HAllSelType").val();
    var Premises = $("#DDLPremises").find("option:selected").val();
    var Process = $("#DDLProcess").find("option:selected").val();
    var UOM = $("#DDLUOM").find("option:selected").val();
    var SortBy = $("#HSortBy").val();
    var SortType = $("#HSortType").val();
    var Src = "";
    var Yarn = $("#HYarn").val();
    var TotQty = 0;
    var StrTable = "";
    var RowNo = 0;

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStock",
        contentType: "application/json; charset=utf-8",

        data: {
            Key_Number: JSON.stringify(KeyNo), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Fabric: JSON.stringify(Fabric),
            Print: JSON.stringify(Print), Color: JSON.stringify(Color), Quality: JSON.stringify(Quality), Premises: JSON.stringify(Premises),
            Type: JSON.stringify(Jtype), ShippedStatus: JSON.stringify(JStatus), DateFrom: JSON.stringify(JDateFrom), DateTo: JSON.stringify(JDateTo)
            , PType: JSON.stringify(JRadioBtn_Dates), Process: JSON.stringify(Process), Content: JSON.stringify(Content), SortBy: JSON.stringify(SortBy)
            , SortType: JSON.stringify(SortType), Yarn: JSON.stringify(Yarn), UOM: JSON.stringify(UOM)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var id = 0;
            var ido = 0;
            var src1 = "";
            var Style1 = $("#DDLStyle").find("option:selected").val();
            var LoginName = $("#HLogin").val();
            $.each(response.d, function () {
                RowNo += 1;
                id++;
                TotQty += parseFloat(this.LeftOverQty);
                if (this.Image != 0) {
                    Src = "<img src='images/Avimage.jpg' style='width:20px;height:20px' onclick='MouseCouse(" + id + ",event)' />";
                    src1 = '<img id="GetImge' + id + '" src="ImageHander.ashx?ImgID=' + this.Image + '"  style="width:60px;height:60px" onmouseover="ImageMainOver(' + id + ')" onmouseout="OutImage(' + id + ')" />';
                } else {
                    Src = "<img src='images/No_Image_Available.png' style='width:20px;height:20px;'/>";
                    src1 = '<img src="images/No_Image_Available.png"  style="width:60px;height:60px" />';
                }
                StrTable += '<tr id="TR' + id + '" class="Trcl">';

                StrTable += '<td  style="width:40px"> <input type="hidden" id="Htxt1" value="" /><input type="hidden" id="Htxt1' + id + '" value="' + this.FabricId + '" /><input type="hidden" id="Htxt2' + id + '" value="' + this.PrintId + '" /><input type="hidden" id="Htxt5' + id + '" value="' + this.UOM + '" /><input type="hidden" id="Htxt6' + id + '" value="' + this.import + '" /> '
                    + '<input type="hidden" id="Htxt3' + id + '" value="' + this.ColorId + '" /><input type="hidden" id="Htxt4' + id + '" value="' + this.QualityId + '" /><b><span id="SpnSrNo' + id + '" class="SpanNo">' + RowNo + '</span></b><br/>' + Src + '</td>';
                if (Style1 != 0) {
                    $("#Imgaetd").show();
                    StrTable += '<td style="width: 81px;">' + src1 + '</td>';
                } else {
                    $("#Imgaetd").hide();
                }
                StrTable += '<td style="width:250px;"><div id="MoseOverDiv" onclick="MouseCouse(' + id + ',event)"  class="MoseOverDiv1"><label id="lbl1fabric1' + id + '" class="MainFabric">' + this.Fabric + '</label></div><div id="MoseOverDiv" onclick="MouseCouse(' + id + ')"  class="MoseOverDiv1"><label id="lbl3' + id + '">' + this.Quality + '</label></div><div id="DivToolTrip">'
                    + '<input type="hidden" id="ColorId"/><input type="hidden" id="QualityId" /><input type="hidden" id="FabricId" /><input type="hidden" id="PrintId" /> <input type="hidden" id="Process" />'
                    + '<span style="padding-right: 8px; padding-left: 109px;"><label style="padding-left: 11px;" id="lblfav"></label></span><span style="padding-right: 8px;"><label id="lblprint"></label>'
                    + '</span><span style="padding-right: 8px;"><label id="lblColor"></label></span><span style="padding-right: 8px;"><label id="lblQuality"></span></label><img src="images/Row_Delete.png" alt="de" style="width:20px;height:20px;float:right;margin-top: -12px;margin-right: -5px;" onclick="CloseDiv()" /><div id="DivToolTrip1"></div><div class="ImageShow" id="ImageShow1"> <img alt="Setexample"  src="images/No_Image_Available.png"  id="ShowImage" style="   width: 250px;height: 250px;z-index: 999999 !important; position: absolute;"/></div></div></td>';
                StrTable += '<td style="width:156px"><label class="lblOpen" onclick="lblMouseCouse(' + id + ',event)" id="lbl1' + id + '">' + this.Process + '</label></td>';
                StrTable += '<td style="width:260px"><div style="width: 228px;"><span onclick="lblMPrint(' + id + ',event)"><label  id="lbl1Print1' + id + '">' + this.Print + '</label></br><label id="lbl1Color1' + id + '">' + this.Color + '</label><span></div></td>';
                if (this.RackNo != "")
                    var Hyphen = "-";
                else
                    var Hyphen = "";

                // StrTable += '<td><label id="lblRackNo' + id + '">' + this.RackNo + '</label>' + Hyphen + '<label id="lblRackNo' + id + '">' + this.BinNo + '</label></td>';
                StrTable += '<td style="text-align:right; vertical-align:middle;width:126px"><label id="lblLastShippDt ' + id + '">' + this.LastShippedDt + '</label></td>';

                if (LoginName.trim().toUpperCase() == "AJAYGUPTA") {
                    $("#Imgaetd1").removeClass("TD2");
                    $("#Imgaetd2").removeClass("TD3");
                    $("#Imgaetd3").removeClass("TD4");
                    $("#Imgaetd4").removeClass("TD5");
                    $("#Imgaetd5").removeClass("TD1");

                    $("#Imgaetd").addClass("Imgaetd");
                    $("#Imgaetd1").addClass("Imgaetd1");
                    $("#Imgaetd2").addClass("Imgaetd2");
                    $("#Imgaetd3").addClass("Imgaetd3");
                    $("#Imgaetd4").addClass("Imgaetd4");
                    $("#Imgaetd5").addClass("Imgaetd5");
                    $("#TdOrderQty").removeClass("TdOrderQty");
                    $("#TdShipPer").removeClass("TdOrderQty");

                    $("#TdOrderQty").addClass("OrderQty");
                    $("#TdShipPer").addClass("OrderQty1");
                    $("#AQty").addClass("ADQty")

                    StrTable += '<td style="text-align:right; vertical-align:middle;width:110px"><label id="lblOrderQty ' + id + '">' + this.QUANTITY + '</label></td>';
                    StrTable += '<td style="text-align:right; vertical-align:middle;width:110px"><label id="lblShipPEr' + id + '">' + this.Shipped_Quantity + '</label></td>';


                } else {
                    $("#TdOrderQty").addClass("TdOrderQty");
                    $("#TdShipPer").addClass("TdOrderQty");
                    $("#AQty").addClass("ADQty")
                    StrTable += '<td style="text-align:right;display:none; vertical-align:middle;width:110px"><label id="lblOrderQty ' + id + '">' + this.QUANTITY + '</label></td>';
                    StrTable += '<td style="text-align:right;display:none; vertical-align:middle;width:110px"><label id="lblShipPEr' + id + '">' + this.Shipped_Quantity + '</label></td>';
                }
                // if ($("#IPLogin").val() != "") {
                StrTable += '<td style="text-align:right; vertical-align:middle;width:110px"><a href="javascript:void(0)"  onclick="OpenLinkmain(' + id + ')" >' + this.LeftOverQty + '</a></td>';
                //}
                //else
                //    StrTable += '<td style="text-align:right; vertical-align:middle;">' + this.LeftOverQty + '</td>';
                StrTable += '<td style="text-align:right; vertical-align:middle;width: 16px;"></td>';
                StrTable += '</tr>';
            });
            $("#LblGrandTotal").text(TotQty);
            $("#TblStockReport").append(StrTable);


        },
        failure: function (errMsg) {
            $("#LblGrandTotal").text(0);
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindStock_tooltip(id) {
    var MainID = id;
    $("#DivToolTrip1").empty();

    var JProcess = $("#lbl1" + id).text();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();
    var Premises = $("#DDLPremises").find("option:selected").val();
    var Fabric = $("#Htxt1" + id).val();
    var Print = $("#Htxt2" + id).val();
    var Color = $("#Htxt3" + id).val();
    var Quality = $("#Htxt4" + id).val();
    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    //   var Jtype = $("#DDLType").find("option:selected").val();
    var Jtype = $("#HAllSelType").val();
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
    var JStatus = $("#DDLStatus").find("option:selected").val();
    
    var StrTable = "";
    var SubTable = "";
    var RowNo = 0;

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStock_tooltip1",
        contentType: "application/json; charset=utf-8",

        data: {
            Key_Number: JSON.stringify(KeyNo), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Fabric: JSON.stringify(Fabric),
            Print: JSON.stringify(Print), Color: JSON.stringify(Color), Quality: JSON.stringify(Quality), Process: JSON.stringify(JProcess),
            Premises: JSON.stringify(Premises), Type: JSON.stringify(Jtype), ShippedStatus: JSON.stringify(JStatus), DateFrom: JSON.stringify(JDateFrom),
            DateTo: JSON.stringify(JDateTo), PType: JSON.stringify(JRadioBtn_Dates)
        },

        dataType: "json",
        async: false,
        success: function (response) {

            var id = 0;
            var img = "";
            var ii = 0;
            var src = "";
            var str = '<table style="width:750px">';
            str = '<tr class="Trheader1"><td style="width:90px;height:30px"></td>';
            str += '<td><table Style="margin-left: 27px;"><tbody><tr><td class="tddesignH" style="width:88px;">Buyer</td><td class="tddesignH" style="width:88px;">Style#</td><td class="tddesignH" style="width:79px">Key#</td><td class="tddesignH" style="width:100px">Premises </td><td class="tddesignH" style="width:75px">Rack/Bin#</td><td class="tddesignH" style="width:20px;text-align: right;">Width</td><td class="tddesignH" style="width:55px;text-align: right;">GSM</td><td class="tddesignH" style="width:57px;text-align: right;">Qty</td><td class="tddesignH" style="width:40px;text-align: right;"></td></tr></tbody></table></td></tr>';
            $.each(response.d, function () {
                id++;
                var Fillter = 1;
                var URL_Req = "javascript:window.open('../Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_Number=" + this.Key_Number + "";
                var URL_PODetail = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?Key_Number=" + this.Key_Number + "&Type=F";
                var URL_ShippData = "javascript:window.open('../../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + this.Key_Number + "&Type=F&DataType=5&Fillter=" + Fillter;


                if (this.RackNo != "")
                    var hyphen = "-";
                else
                    var hyphen = "";

                var RowColor = "";
                if ($("#HScannedKeyNumber").val() == this.Key_Number) {
                    RowColor = "Style='color:red !important'";
                    //RowColor = "style=background-color:red";
                }
                if (img != this.ImgID) {
                    if (ii != 0) {
                        str += '</table></td></tr>';
                    }


                    ii++;
                    if (this.ImgID != 0) {
                        src = '<img class="MousOverImage" id="img1-' + id + '" src="ImageHander.ashx?ImgID=' + this.ImgID + '" style="width:90px;height:70px" onmouseover="Image(' + id + ')" onmouseout="OuteImage(' + id + ')"/>';
                    } else {
                        src = '<img class="MousOverImage" id="img1-' + id + '" src="images/No_Image_Available.png" style="width:90px;height:70px" />';
                    }
                    str += '<tr class="Trboder1" ' + RowColor + '> <td>';
                    str += '' + src + '';
                    str += '</td> <td style="vertical-align: middle;">';
                    str += '<table Style="margin-left: 27px;">';
                    str += '<tr><td>';
                    str += '<tr ' + RowColor + '>';

                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey">' + this.BuyerName + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px;vertical-align: middle;">';
                    str += '<a href="javascript:void(0)" id="STYLE' + id + '"   onclick="OpenLinkSTYLE(' + id + ')" ' + RowColor + '>' + this.STYLE + '</a>';
                    str += '<input type="hidden" id="UOM' + id + '" value="' + this.UOM + '" /><input type="hidden" id="UNITIS' + id + '" value="' + this.UNITIS + '" />';
                    str += '<input type="hidden" id="Import' + id + '" value="' + this.Import + '" /><input type="hidden" id="BuyerName' + id + '" value="' + this.BuyerName + '" />';
                    str += '<input type="hidden" id="BuyerID' + id + '" value="' + this.BuyerID + '" /><input type="hidden" id="HRackNo-' + id + '" value="' + this.RackNo + '" /><input type="hidden" id="HBinNo-' + id + '" value="' + this.BinNo + '" /><input type="hidden" id="Styleid' + id + '" value="' + this.StyleId + '" />';
                    str += '</td><td Class="tddesign" style="width:100px"><label class="lblKey" id="lblKey_Number1' + id + '">' + this.Key_Number + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblRackNo' + id + '">' + this.Premises + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblBinNo' + id + '">' + this.RackNo + hyphen + this.BinNo + '</label></td>';
                    str += '<td  Class="tddesign" style="width:36px;"><label class="lblKey" id="lblWidth' + id + '">' + this.Width + '</label>"</td>';
                    str += '<td  Class="tddesign" style="width:36px;text-align:right"><label class="lblGSM" id="lblGSM' + id + '"></label></td>';

                    //if ($("#IPLogin").val() != '') {
                    //    str += '<td  Class="tddesign" style="width:36px;text-align: right;"><a href="javascript:void(0)" id="Act_LeftOver' + id + '"  onclick="OpenLink(' + id + ')" ' + RowColor + '>' + this.Act_LeftOver + '</a></td><td  Class="tddesign" style="width:36px;text-align: right;"><img src="images/1461420942_stock_folder-move.png" style="width:25px;height:25px" onclick="Intertra(' + id + ')" /></td></tr>';
                    //}


                    str += '<td  Class="tddesign" style="width:104px;text-align: right;vertical-align:top">';
                    if ($("#IPLogin").val() != '') {
                        str += " <ul id='menu-bar' > ";
                        str += " <li  Class='tddesign' style='width:36px;text-align: right;'> <a href='#' id='Act_LeftOver" + id + "'>" + this.Act_LeftOver + " </a> ";
                        str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ";
                        str += " <li style='text-align:left'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ")','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Bale Detail </a> </u></li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"javascript:void(0);\"    onclick='OpenLink(" + id + ")','mywiFabDetail +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Ledger Detail </a></u> </li> ";

                        str += " </ul>";
                        str += " </li>";
                        str += " </ul>";
                        str += '</td> <td  Class="tddesign" style="width:36px;text-align: right;"><img src="images/1461420942_stock_folder-move.png" style="width:25px;height:25px" onclick="Intertra1(' + id + ')" title="Fabric Request" /></td></tr>';
                    }
                    else {
                        str += "</td><td  Class='tddesign' style='width:36px;text-align: right;'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ")','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\" id='Act_LeftOver" + id + "'>" + this.Act_LeftOver + "</a> </u></td><td  Class='tddesign' style='width:36px;text-align: right;'></td>";
                        str += '<td  Class="tddesign" style="width:36px;text-align: right;"><img src="images/1461420942_stock_folder-move.png" style="width:25px;height:25px" onclick="Intertra1(' + id + ')" title="Fabric Request" /></td></tr>';
                    }
                    str += '</td></tr>';
                }
                else {
                    str += "<tr><td>";
                    str += '<tr style="border-bottom: 1px solid rgb(198, 226, 230); " ' + RowColor + '>';

                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey">' + this.BuyerName + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px;vertical-align: middle;">';
                    str += '<a href="javascript:void(0)" id="STYLE1' + id + '" onclick="OpenLinkSTYLE(' + id + ')" ' + RowColor + '>' + this.STYLE + '</a>';
                    str += '<input type="hidden" id="UOM' + id + '" value="' + this.UOM + '" /><input type="hidden" id="UNITIS' + id + '" value="' + this.UNITIS + '" />';
                    str += '<input type="hidden" id="Import' + id + '" value="' + this.Import + '" /><input type="hidden" id="BuyerName' + id + '" value="' + this.BuyerName + '" />';
                    str += '<input type="hidden" id="BuyerID' + id + '" value="' + this.BuyerID + '" /><input type="hidden" id="Styleid' + id + '" value="' + this.StyleId + '" /></td>';


                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblKey_Number1' + id + '">' + this.Key_Number + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblRackNo1' + id + '">' + this.Premises + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblBinNo1' + id + '">' + this.RackNo + hyphen + this.BinNo + '</label></td>';
                    str += '<td  Class="tddesign" style="width:36px;"><label class="lblKey" id="lblWidth1' + id + '">' + this.Width + '</label>"</td>';
                    str += '<td  Class="tddesign" style="width:36px;text-align:right"><label class="lblGSM" id="lblGSM' + id + '"></label></td>';

                    str += '<td  Class="tddesign" style="width:104px;text-align: right;vertical-align:top">';
                    if ($("#IPLogin").val() != '') {
                        str += " <ul id='menu-bar' > ";
                        str += " <li  Class='tddesign' style='width:36px;text-align: right;'> <a href='#' id='Act_LeftOver" + id + "'>" + this.Act_LeftOver + " </a> ";

                        str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ";
                        str += " <li style='text-align:left'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ")','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Bale Detail </a> </u></li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"javascript:void(0);\"    onclick='OpenLink(" + id + ")','mywiFabDetail +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Ledger Detail </a></u> </li> ";

                        str += " </ul>";
                        str += " </li>";
                        str += " </ul>";

                        str += '</td> <td  Class="tddesign" style="width:36px;text-align: right;"><img src="images/1461420942_stock_folder-move.png" style="width:25px;height:25px" onclick="Intertra1(' + id + ')" title="Fabric Request" /></td></tr>';
                    }
                    else
                        str += "</td><td  Class='tddesign' style='width:36px;text-align: right;'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ")','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\" id='Act_LeftOver" + id + "'>" + this.Act_LeftOver + "</a> </u></td><td  Class='tddesign' style='width:36px;text-align: right;'></td></tr>";

                    str += '</td></tr>';

                }

                img = this.ImgID;
            });
            $("#DivToolTrip1").append(str);

        },
        failure: function (errMsg) {
            alert(errMsg)
            $('#errorMessage').text(errMsg);
        }
    });
}
function MouseCouse(id, e) {

    var o = {
        //left: e.pageX,
        //top: e.pageY
        left: 350,
        top: 200
    };
    $("#DivToolTrip").css('display', 'block').offset(o);

    $(".SpanNo").removeClass('blink_me');
    $("#SpnSrNo" + id).toggleClass('blink_me');

    BindStock_tooltip(id);
    var lblfav = $("#lbl1fabric1" + id).text();
    var lblprint = $("#lbl1Print1" + id).text();
    var lblColor = $("#lbl1Color1" + id).text();
    var lblQuality = $("#lbl3" + id).text();

    $("#lblfav").text(lblfav);
    $("#lblprint").text(lblprint);
    $("#lblColor").text(lblColor);
    $("#lblQuality").text(lblQuality);

    var lblfav1 = $("#Htxt1" + id).val();
    var lblprint1 = $("#Htxt2" + id).val();
    var lblColor1 = $("#Htxt3" + id).val();
    var lblQuality1 = $("#Htxt4" + id).val();
    var Process = $("#lbl1" + id).text();

    $("#FabricId").val(lblfav1);
    $("#PrintId").val(lblprint1);
    $("#ColorId").val(lblColor1);
    $("#QualityId").val(lblQuality1);
    $("#Process").val(Process);


}
function MouseOut(id) {

    $("#TblStocKDet").empty();
}
function lblMouseCouse(id, e) {
    var o = {
        //left: e.pageX,
        //top: e.pageY
        left: 350,
        top: 200
    };

    $(".SpanNo").removeClass('blink_me');
    $("#SpnSrNo" + id).toggleClass('blink_me');

    $("#DivToolTrip").css('display', 'block').offset(o);


    BindStock_tooltip(id);
    var lblfav = $("#lbl1fabric1" + id).text();
    var lblprint = $("#lbl1Print1" + id).text();
    var lblColor = $("#lbl1Color1" + id).text();
    var lblQuality = $("#lbl3" + id).text();

    $("#lblfav").text(lblfav);
    $("#lblprint").text(lblprint);
    $("#lblColor").text(lblColor);
    $("#lblQuality").text(lblQuality);
}
function lblMPrint(id, e) {
    var o = {
        //left: e.pageX,
        //top: e.pageY
        left: 350,
        top: 200
    };

    $(".SpanNo").removeClass('blink_me');
    $("#SpnSrNo" + id).toggleClass('blink_me');

    $("#DivToolTrip").css('display', 'block').offset(o);
    BindStock_tooltip(id);
    var lblfav = $("#lbl1fabric1" + id).text();
    var lblprint = $("#lbl1Print1" + id).text();
    var lblColor = $("#lbl1Color1" + id).text();
    var lblQuality = $("#lbl3" + id).text();

    $("#lblfav").text(lblfav);
    $("#lblprint").text(lblprint);
    $("#lblColor").text(lblColor);
    $("#lblQuality").text(lblQuality);


}
function Image(id) {
    var src = $('#img1-' + id).attr('src');

    $('img[alt="Setexample"]').attr("src", src);

    $("#ImageShow1").fadeIn("slow");

}
function OuteImage(id) {
    $("#ImageShow1").fadeOut("slow");
}
function CloseDiv() {
    $(".SpanNo").removeClass('blink_me');
    $("#DivToolTrip").css('display', 'none');
}
function OpenLink(id) {
    var Key_Number = $("#lblKey_Number1" + id).text();
    var Style = $("#Styleid" + id).val();
    var Fabid = $("#FabricId").val();
    var Print = $("#PrintId").val();
    var Color = $("#ColorId").val();
    var Quality = $("#QualityId").val();
    var Process = $("#Process").val();
    var Import = $("#Import" + id).val();
    var Units = $("#UNITIS" + id).val();
    //var AccType = $("#lblKey_Number1" + id).text();

    var url = "";
    url = "../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&Fab_ID=" + Fabid + "&PrintID=" + Print
        + "&ColorID=" + Color + "&QualityID=" + Quality + "&MType=F&Size=0&AccType=0&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Units + "";
    window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
}
function OpenLinkmain(id) {
    var FabricId = $("#Htxt1" + id).val();
    var PrintId = $("#Htxt2" + id).val();
    var ColorId = $("#Htxt3" + id).val();
    var QualityId = $("#Htxt4" + id).val();
    var UOM = $("#Htxt5" + id).val();
    var Import = $("#Htxt6" + id).val();
    var JProcess = $("#lbl1" + id).text();
    var url = "";

    url = "../../../Production/Report/MatCompleteDet/MatCompleteSummary.aspx?Style=&Key_Number=&Fab_ID=" + FabricId + "&PrintID=" + PrintId + "&ColorID=" + ColorId + "&QualityID=" + QualityId + "&MType=F&Size=0&AccType=%20&Filter=&Process=" + JProcess + "&Import=" + Import + "&Units=" + UOM + "";
    window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');


}
function OpenLinkSTYLE(id) {
    var Key_Number = $("#lblKey_Number1" + id).text();
    var url = "";
    //    url = "../../TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + Key_Number + "&KeyVisibility=1";
    url = "../../../TandAapproval/Popup/viewSketchpopup.aspx?KeyNumbers=" + Key_Number + ",&Check=ViewSketch";
    window.open(url, 'popup_window', 'width=360,height=400,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
}
function ImageMainOver(id) {
    var src = $('#GetImge' + id).attr('src');
    $('img[alt="ImgeOpen"]').attr("src", src);
    $(".DivOpen").fadeIn("slow");
}
function OutImage(id) {
    $(".DivOpen").fadeOut("slow");
}///
function Intertra(id) {

    var lblfav1 = $("#FabricId").val();
    var lblprint1 = $("#PrintId").val();
    var lblColor1 = $("#ColorId").val();
    var lblQuality1 = $("#QualityId").val();
    var Process = $("#Process").val();
    var Key_Number = $("#lblKey_Number1" + id).text();
    var STYLE = $("#Styleid" + id).val();
    var lblRackNo = $("#lblRackNo" + id).text();
    var lblBinNo = $("#lblBinNo" + id).text();
    var lblWidth = $("#lblWidth" + id).text();
    var Act_LeftOver = $("#Act_LeftOver" + id).text();
    var Item = "(0" + $("#lblfav").text() + "(1" + $("#lblprint").text() + "(2" + $("#lblColor").text() + "(3" + $("#lblQuality").text();
    var StyleNo = $("#STYLE" + id).text();
    var BuyerName = $("#BuyerName" + id).val();
    var BuyerID = $("#BuyerID" + id).val();
    var UOM = $("#UOM" + id).val();
    var Import = $("#Import" + id).val();

    url = "../../ExportOrder/Entry/IssueChallanUpdation/IntertransferChallan.aspx?Fabric=" + lblfav1 + "&Print=" + lblprint1 + "&Colour=" + lblColor1 + "&Quality=" + lblQuality1 + "&KeyNumber=" + Key_Number + "&Style=" + STYLE + "&Rack=" + lblRackNo + "&Bin=" + lblBinNo + "&Width=" + lblWidth + "&Qty=" + Act_LeftOver + "&Process=" + Process + "&Item=" + Item + "&StyleNO=" + StyleNo + "&Buyername=" + BuyerName + "&BuyerId=" + BuyerID + "&UOM=" + UOM + "&Import=" + Import + "";
    window.open(url, 'popup_window', 'width=620,height=470,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');


}
function Intertra1(id) {
    var lblfav1 = $("#FabricId").val();
    var lblprint1 = $("#PrintId").val();
    var lblColor1 = $("#ColorId").val();
    var lblQuality1 = $("#QualityId").val();
    var Process = $("#Process").val();
    var Key_Number = $("#lblKey_Number1" + id).text();
    var STYLE = $("#Styleid" + id).val()
    var lblRackNo = $("#HRackNo-" + id).val();
    var lblBinNo = $("#HBinNo-" + id).val()
    var lblWidth = $("#lblWidth" + id).text();
    var Act_LeftOver = $("#Act_LeftOver" + id).text();
    var Item = $("#lblfav").text() + $("#lblprint").text() + $("#lblColor").text() + $("#lblQuality").text();
    var StyleNo1 = $("#STYLE" + id).text();
    var BuyerName = $("#BuyerName" + id).val();
    var BuyerID = $("#BuyerID" + id).val();
    var UOM = $("#UOM" + id).val();
    var Import = $("#Import" + id).val();

    var pathname = "Http://" + window.location.host;
    var page = pathname + "/ExportOrder/Entry/IssueChallanUpdation/IntertransferChallan.aspx?Fabric=" + lblfav1 + "&Print=" + lblprint1 + "&Colour=" + lblColor1 + "&Quality=" + lblQuality1 + "&KeyNumber=" + Key_Number + "&Style=" + STYLE + "&Rack=" + lblRackNo + "&Bin=" + lblBinNo + "&Width=" + lblWidth + "&Qty=" + Act_LeftOver + "&Process=" + Process + "&Item=" + Item + "&StyleNO=" + StyleNo1 + "&Buyername=" + BuyerName + "&BuyerId=" + BuyerID + "&UOM=" + UOM + "&Import=" + Import + "";

    //   window.open(url, 'InterChallanwindow', 'width=650,height=500,left=200,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    //  var page = "../Order_Breakup/OrderBreakupNew.aspx?Key_Number=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBrand").val() + "";

    $dialog = $('<div></div>')
                  .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                  .dialog({
                      autoOpen: false,
                      modal: true,
                      show: 'blind',
                      //hide: 'blind',

                      //show: 'highlight',
                      hide: 'scale',
                      minHeight: 500,
                      height: 500,
                      width: "50%",
                      title: "Inter Transfer",

                  });

    $dialog.dialog("open").prev(".ui-dialog-titlebar").css("background", "#1DADE6").css("padding-left", "15px").css("font-family", "Calibri").css("color", "white");


}
function GetIpAddress() {

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetIPAddress",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $("#IPLogin").val(response.d);
        }

    });
}
function OpenBaleDetail(id, LocaId) {

    $("#TblBaleDetail").empty();

    var Key_Number = $("#lblKey_Number1" + LocaId).text();
    var Style = 0;
    var Buyer = 0;
    var Process = $("#Process").val();
    var Import = $("#Import" + id).val();
    var Units = 0;
    var JProcess = $("#lbl1" + id).text();
    var Premises = $("#DDLPremises").find("option:selected").val();

    var Fabric = $("#Htxt1" + id).val();
    var Print = $("#Htxt2" + id).val();
    var Color = $("#Htxt3" + id).val();
    var Quality = $("#Htxt4" + id).val();

    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    var Jtype = $("#HAllSelType").val();
    // var Jtype = $("#DDLType").find("option:selected").val();
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
    var JStatus = $("#DDLStatus").find("option:selected").val();

    var StrTable = "";
    var SubTable = "";
    var RowNo = 0;
    var id = 1;

    StrTable += '<tr>';
    StrTable += '<td colspan="4"> <img src="images/Row_Delete.png" alt="de" style="width:20px;height:20px;float:right;margin-top: -11px;margin-right: -7px;" onclick="CloseBalePOpup()">';
    StrTable += '</td></tr>';

    StrTable += '<tr id="TR' + id + '" class="Trcl">';
    StrTable += '<td  style="width:35px; font-weight:bold;Font-size:12px">SrNo. </td>';
    StrTable += '<td  style="width:35px;font-weight:bold;Font-size:12px">GRN No</td>';
    StrTable += '<td  style="width:35px;font-weight:bold;Font-size:12px;text-align:right;">Bale No</td>';
    StrTable += '<td  style="width:35px;font-weight:bold;Font-size:12px;text-align:right;padding-right: 15px !important;">Bale Qty </td>';
    StrTable += '</tr>';

    StrTable += '<tr id="TR' + id + '" class="Trcl">';
    StrTable += '<td Colspan="4"><hr/> </td>';


    StrTable += '</tr>';
    var TotBaleQty = 0;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBaleDetail",
        contentType: "application/json; charset=utf-8",

        data: {
            Key_Number: JSON.stringify(Key_Number), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Fabric: JSON.stringify(Fabric),
            Print: JSON.stringify(Print), Color: JSON.stringify(Color), Quality: JSON.stringify(Quality), Process: JSON.stringify(JProcess),
            Premises: JSON.stringify(Premises), Type: JSON.stringify(Jtype), ShippedStatus: JSON.stringify(JStatus), DateFrom: JSON.stringify(JDateFrom),
            DateTo: JSON.stringify(JDateTo), PType: JSON.stringify(JRadioBtn_Dates)
        },

        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                StrTable += '<tr id="TR' + id + '" class="Trcl">';
                StrTable += '<td  style="width:35px"><label id="LblSRNo' + id + '">' + id + '</label> </td>';
                StrTable += '<td  style="width:35px"><label id="LblGRnNo' + id + '">' + this.GRN_No + '</label> </td>';
                StrTable += '<td  style="width:35px;text-align:right;"><label id="LblBaleNo' + id + '">' + this.Bale_No + '</label> </td>';
                StrTable += '<td  style="width:50px;text-align:right;"><label id="LblGRnNo' + id + '" style="padding-right: 15px;">' + this.Act_LeftOver + '</label> </td>';
                StrTable += '</tr>';
                id++;
                TotBaleQty += parseFloat(this.Act_LeftOver);
            });
        }
    });

    StrTable += '<tr id="TR' + id + '" class="Trcl">';
    StrTable += '<td Colspan="4"><hr/> </td>';
    StrTable += '</tr>';
    StrTable += '<tr id="TR' + id + '" class="Trcl">';
    StrTable += '<td  style="width:35px"><label id="LblSRNoTot' + id + '"></label> </td>';
    StrTable += '<td  style="width:35px"><label id="LblGRnNoTot' + id + '"> Total </label> </td>';
    StrTable += '<td  style="width:35px"> </td>';
    StrTable += '<td  style="width:50px;text-align:right;"><label id="LblGRnNoTot' + id + '" style="padding-right: 15px;">' + TotBaleQty + '</label> </td>';
    StrTable += '</tr>';

    $("#TblBaleDetail").append(StrTable);
    var o = {

        left: 350,
        top: 200
    };
    $("#DivBaleDetail").css('display', 'block').offset(o);

}
function CloseBalePOpup() {
    $("#DivBaleDetail").css('display', 'none');
}
function CheckedAll() {
    HighLighteExecute();
    $(".cType").prop('checked', $("#TypeSelAll").prop('checked'));

    var text = "";
    var Values = "";
    $('.cType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);;



    $("#HAllSelType").val(Values);
    //  $("#HAllSelChallNo").val(text);
    $("#txtType").val(text);
    $('#txtType').prop('title', text);
    $('#DDLMType').prop('title', text);

    BindCommonControl(1, "DDLBuyer");  //Buyer
    BindCommonControl(4, "DDLFabric"); //Fabric
    BindCommonControl(8, "DDLProcess"); //Process
    //   BindReport();

}
function ChangeTypeItem() {
    HighLighteExecute();
    var Checkedref = $(".cType:checked").length;
    var AllRefNo = $(".cType").length;

    if (Checkedref == AllRefNo) {
        $("#TypeSelAll").prop("checked", true);
    }
    else {
        $("#TypeSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';

    });
    var NewValue = Values.substring(0, Values.length - 1);;

    $("#HAllSelType").val(NewValue);
    // $("#HAllSelChallNo").val(text);
    $("#txtType").val(text);
    $('#txtType').prop('title', text);
    $('#DDLMType').prop('title', text);

    BindCommonControl(1, "DDLBuyer");  //Buyer
  //  BindCommonControl(4, "DDLFabric"); //Fabric
    //BindCommonControl(8, "DDLProcess"); //Process

    //  BindReport();

}
function HighLighteExecute() {
    $("#BtnExecute").removeClass("Normalbutton");
    $("#BtnExecute").addClass("HighLightbutton blink_me");

}
function NormalExecute() {
    $("#BtnExecute").removeClass("HighLightbutton blink_me");
    $("#BtnExecute").addClass("Normalbutton");

}
function BindMainType() {
    // if ($("#IPLogin").val() == '') 
    $("#DDLType").append(' <input id="TypeSample" type="checkbox" value="5" checked="checked" class="cType"/> Sample<br />');
    //else
    //{
    //  $("#DDLType").append(' <input id="TypeSelAll" onchange="CheckedAll();" type="checkbox" /> Select All<br />');
    //    $("#DDLType").append(' <input id="TypeSample" type="checkbox" value="5" checked="checked" class="cType"/> Sample<br />');
    //    $("#DDLType").append(' <input id="TypeFresh" type="checkbox" value="0" class="cType"/> Fresh<br />');
    //    $("#DDLType").append('  <input id="TypeAssorted" type="checkbox" value="1" checked="checked" class="cType"/> Assorted<br />');
    //    $("#DDLType").append('  <input id="TypeReusable" type="checkbox" value="4" class="cType"/> Reusable<br />');
    //    $("#DDLType").append('   <input id="TypeDead" type="checkbox" value="2" class="cType"/> Dead<br />');
    $("#DDLType").append('   <input id="TypeLiability" type="checkbox" value="3" class="cType"/> Liability<br />');
    //}
}
function SetPermission() {
    var LoginName = $("#HLogin").val();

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
            if (this.ASSORTED == '1')
                $("#DDLType").append('  <input id="TypeAssorted" type="checkbox" value="1" class="cType"/> Assorted<br />');
            if (this.SAMPLE == '1')
                $("#DDLType").append(' <input id="TypeSample" type="checkbox" value="5" checked="checked" class="cType"/> Sample<br />');
            if (this.FRESH == '1')
                $("#DDLType").append(' <input id="TypeFresh" type="checkbox" value="0" class="cType"/> Fresh<br />');
            if (this.REUSABLE == '1')
                $("#DDLType").append('  <input id="TypeReusable" type="checkbox" value="4" class="cType"/> Reusable<br />');
            if (this.DEAD == '1')
                $("#DDLType").append('   <input id="TypeDead" type="checkbox" value="2" class="cType"/> Dead<br />');
            if (this.LIABILITY == '1')
                $("#DDLType").append('   <input id="TypeLiability" type="checkbox" value="3" class="cType"/> Liability<br />');

            // if (this.LIABILITY == '1')
            $("#DDLType").append('   <input id="TypeLiability" type="checkbox" value="6" class="cType"/> For Sale<br />');

        });
    },
    failure: function (errMsg) {
        $('#errorMessage').text(errMsg);
    }
});
}
function ExportExcel() {
    var JStatus = "";
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();

    JStatus = $("#DDLStatus").find("option:selected").val();

    var Premises = $("#DDLPremises").find("option:selected").val();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();
    var Fabric = $("#DDLFabric").find("option:selected").val();
    var Print = $("#DDLPrint").find("option:selected").val();
    var Color = $("#DDLColor").find("option:selected").val();
    var Quality = $("#DDLQuality").find("option:selected").val();
    var Content = $("#TxtUniversalSearch").val().trim();
    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    // var Jtype = $("#DDLType").find("option:selected").val();

    var Jtype = $("#HAllSelType").val();

    var withimg = $("#ckbReport").is(':checked') == true ? 1 : 0;

    var Process = $("#DDLProcess").find("option:selected").val();
    var UOM = $("#DDLUOM").find("option:selected").val();
    var SortBy = $("#HSortBy").val();
    var SortType = $("#HSortType").val();
    var Src = "";
    var Yarn = $("#HYarn").val();
    var TotQty = 0;
    var StrTable = "";
    var RowNo = 0;

    window.open("/Test/StyleReportExcel.aspx?Key_Number=" + KeyNo + "&Buyer=" + Buyer + "&Style=" + Style + "&Fabric=" + Fabric + "&Print="
        + Print + "&Color=" + Color + "&Quality=" + Quality + "&Premises=" + Premises + "&Type=" + Jtype + "&ShippedStatus=" + JStatus
        + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process= " + Process + "&Content= "
        + Content + "&SortBy= " + SortBy + "&SortType=" + SortType + "&withimg=" + withimg + "&Yarn=" + Yarn + "&UOM=" + UOM + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;
}

window.CallParent = function () {
    debugger
    GetPendingChallan();
    // alert(" Parent window Alert");
}

function GetPendingChallan() {
    var StrTable = "";
    var id = 1;


    $("#TblPendingCart").empty();

    $.ajax(
    {
        type: "GET",
        url: URL + "/GetPendingChallan",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                StrTable += '<tr id="TR' + id + '" class="Trcl">';
                StrTable += '<td  style="width:145px;font-family:Calibri;Font-size:12px !important;"><label id="LblItem' + id + '" style="Font-size:12px !important;">' + this.Item + '</label> </td>';
                StrTable += '<td  style="width:35px;text-align:right;font-family:Calibri;Font-size:12px !important;"><label id="LblQty' + id + '" style="Font-size:12px !important;">' + this.Qty + '</label> </td>';
                StrTable += '<td  style="width:35px;text-align:right;font-family:Calibri;Font-size:12px !important;"><img src="/images/Delete.png" alt="Delete" style="width:15px;height:15px" onclick="DeleteunwantedItem(' + this.FabricID + ',' + this.PRINTID + ',' + this.COLOURID + ',' + this.QualityID + ',\'' + this.Process + '\');"/>';
                StrTable += '<input type="hidden" id="HFabricID" value=' + this.FabricID + '>';
                StrTable += '<input type="hidden" id="HPrintID" value=' + this.PRINTID + '>';
                StrTable += '<input type="hidden" id="HColourID" value=' + this.COLOURID + '>';
                StrTable += '<input type="hidden" id="HQualityID" value=' + this.QualityID + '>';
                StrTable += '<input type="hidden" id="HProcess" value=' + this.Process + '>';
                StrTable += '</td>';
                StrTable += '</tr>';
                id += 1;

            });

            $("#TblPendingCart").append(StrTable);
            if (id > 1)
                $("#DvPendingcart").css('display', '');
            else {
                $("#DvPendingcart").css('display', 'none');
                window.location.reload();
            }


        }

    });

}
function SavePendingTask() {
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
    var ProcessName = "Process";
    if (JRadioBtn_Dates == 0)
        ProcessName = "Grey";
    else
        ProcessName = "Process";

    $.ajax({
        type: 'POST',
        url: URL + "/FinalSaveChallan",
        data: "{Process:" + JSON.stringify(ProcessName) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != "") {

                alert("Request Generated Successfully ! Challan No is  " + response.d);
                url = "/Reports/IssueChallan.aspx?ChallanNo=" + response.d + "&MatType=F&CompCode=RCMAN403&PrintCopy=Record Copy";
                window.open(url, 'popup_windkow322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
            }
            else {
                alert("Some Error occur !");
            }
        }
    });
    $("#DvPendingcart").css('display', 'none');
}

function CallCloseParentDialog() {
    $dialog.dialog('close');
}

function DeleteunwantedItem(FabId, PrintId, ColourId, QualityId, Process) {

    $.ajax({
        type: 'GET',
        url: URL + "/DeleteItem",
        data: { Fabric: JSON.stringify(FabId), PrintId: JSON.stringify(PrintId), ColourId: JSON.stringify(ColourId), QualityId: JSON.stringify(QualityId), Process: JSON.stringify(Process) },
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != "0") {
                GetPendingChallan();
            }
            else {
                alert("Some Error occur !");
            }
        }
    });



}

