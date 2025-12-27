var URL = "Acc_StockReport.aspx";
$(document).ready(function () {


    var text = "";
    var Values = "";
    $('.cType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);

    $("#HAllSelType").val(NewValue);

    $("#TxtScanned").focus();
    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "01-Aug-2016");
    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    GetIpAddress();
    BindPremises();
    BindCommonControl(8, "DDLProcess"); //Process
    BindCommonControl(1, "DDLBuyer");  //Buyer
    BindCommonControl(4, "DDLAccessory");  //Accessory



    BindReport();
    $('input[type=radio][name=AssFav]').change(function () {
        HighLighteExecute();
    });

    $("#txtType").val(text);
    $('#txtType').prop('title', text);
    $('#DDLMType').prop('title', text);
    $("#DDLMType").click(function () {
        $('#DDL_Type').slideDown('fast');
    });
    $("#txtType").click(function () {
        $('#DDL_Type').slideDown('fast');
    });
    $('#TxtFromDate').change(function () {
        HighLighteExecute();
    });
    $('#TxtToDate').change(function () {
        HighLighteExecute();
    });

    $("#DDLStatus").change(function () {
        HighLighteExecute();
    });
    $("#DDLProcess").change(function () {
        HighLighteExecute();
    });
    $("#DDLType").mouseleave(function () {
        $('#DDL_Type').slideUp('fast');
    });
    $("#DDLBuyer").change(function () {
        HighLighteExecute();
        $('#DDL_ALLKey').stop(true, false).slideDown();
        var AccAlredysel = $("#DDLAccessory").find("option:selected").val();
        if (AccAlredysel == "0" || AccAlredysel == "")
            BindCommonControl(4, "DDLAccessory"); //Fabric       

        BindCommonControl(2, "DDLStyle"); //Style
        //BindCommonControl(8, "DDLProcess"); //Process

    });
    $("#DDLStyle").change(function () {
        HighLighteExecute();
        BindCommonControl(3, "DDLKeyNo");
        // BindCommonControl(4, "DDLAccessory"); //Fabric 

    });
    $('#DDL_ALLKey').mouseleave(function (event) {
        HighLighteExecute();
        var e = event.toElement || event.relatedTarget;
        if (e.parentNode == this || e == this) {
            return true;
        }

        $('#DDL_ALLKey').stop(true, false).slideUp();
    });
    $('#DDL_ALL').mouseleave(function (event) {

        var e = event.toElement || event.relatedTarget;
        if (e.parentNode == this || e == this) {
            return true;
        }
        $('#DDL_ALL').stop(true, false).slideUp();
    });
    $('#DDLAccessory').change(function () {
        HighLighteExecute();
        $('#DDL_ALL').stop(true, false).slideDown();

        BindCommonControl(5, "DDLAccType"); //Acc type              
        BindCommonControl(6, "DDLSize"); //Acc Size       
        BindCommonControl(7, "DDLColour"); //Colour      

    });

    $("#BtnExecute").click(function () {
        NormalExecute();
        BindReport();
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

            $("#HSortBy").val('Accessory');
            $("#HSortType").val('Desc');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('Accessory');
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


            $("#HSortBy").val('Type');
            $("#HSortType").val('Desc');
            BindReport();

        }
        else {
            var src = $(this).attr("src").replace("Up2", "Down1");
            $(this).attr("src", src);
            $("#HSortBy").val('Type');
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
            $("#HSortBy").val('QUANTITY Asc');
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
            $("#HSortBy").val('Shipped_Quantity asc');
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
    $('#BtnSketch').click(function () {

        var Premises = $("#DDLPremises").find("option:selected").val();
        var KeyNo = $("#DDLKeyNo").find("option:selected").val();
        var Buyer = $("#DDLBuyer").find("option:selected").val();
        var Style = $("#DDLStyle").find("option:selected").val();
        var Fabric = $("#DDLAccessory").find("option:selected").val();
        var Print = $("#DDLAccType").find("option:selected").val();
        var Color = $("#DDLSize").find("option:selected").val();
        var Quality = $("#DDLColour").find("option:selected").val();
        var Process = $("#DDLProcess").find("option:selected").val();
        JStatus = $("#DDLStatus").find("option:selected").val();
        var value = $("#txtType").val().replace(" ", "");
        var words = value.split(",");
        var NoType = words.length - 1;

        if (Process != "" || JStatus != 5 || Buyer != "" || (Style != "" && Style != "0") || KeyNo != "" || (Fabric != "" && Fabric != "0") || (Print != "" && Print != "0") || (Color != "" && Color != "0") || (Quality != "" && Quality != "0") || NoType == 1) {

            $("#DLLFilter").val("1").attr("selected", "selected");
        }
        else
            $("#DLLFilter").val("0").attr("selected", "selected");

        $("#Catalogdialog").dialog({
            autoOpen: false,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            closeOnEscape: true,
            width: 250,
            //  beforeClose: function (event, ui) { return false; },
            dialogClass: "noclose"


        });


        $("#Catalogdialog").dialog("open");
        $("input[name=Withfillter]").attr("checked", false);


    });
    $("#BtnView").click(function () {
        var JWithfillter = $("#DLLFilter").find("option:selected").val();
        var JStatus = "";
        var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
        JStatus = $("#DDLStatus").find("option:selected").val();
        var Premises = $("#DDLPremises").find("option:selected").val();
        var KeyNo = $("#DDLKeyNo").find("option:selected").val();
        var Buyer = $("#DDLBuyer").find("option:selected").val();
        var Style = $("#DDLStyle").find("option:selected").val();
        var AccId = $("#DDLAccessory").find("option:selected").val();
        var TypeId = $("#DDLAccType").find("option:selected").val();
        var SizeID = $("#DDLSize").find("option:selected").val();
        var ColourID = $("#DDLColour").find("option:selected").val();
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


        if (JWithfillter == '1') {
            url = "/TandAapproval/Popup/AccessorySketchPopup_New.aspx?Buyer=" + Buyer + "&Style=" + Style + "&Key_Number=" + KeyNo + "&AccId=" + AccId + "&TypeId=" + TypeId + "&SizeId=" + SizeID + "&ColourId=" + ColourID + "&Index=" + DLLIndex + "";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process=" + Process + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date=" + GreatDate + "";
        }
        else {
            url = "/TandAapproval/Popup/AccessorySketchPoppup.aspx?Buyer=0&Style=0&Key_Number=" + KeyNo + "&AccId=0&TypeId=0&SizeID=0&ColourId=0";
            url += "&Shipped=" + JStatus + "&Type=" + Jtype + "&Premises=" + Premises + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process=" + Process + "&Index=" + DLLIndex + "&FilterID=" + JWithfillter + "&F_Qty=" + GreatQty + "&F_Date=" + GreatDate + "";
        }
        window.open(url, 'popup_window', 'width=1000,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })

    $("#TxtScanned").keypress(function (e) {

        if (e.which == 13) {
            var ScannedText = $(this).val();
            var res = ScannedText.split("-");
            var Premises = res[0];
            var ChallanNo = res[1] + "-" + res[2];
            var MaterialGroup = res[3];
            BindScannedDetail(Premises, ChallanNo, MaterialGroup);
            BindReport();
            MouseOverMaterial(1, e);
            $(this).val('');
            return false;
        }


    });
    //////////////////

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

    $("#tab1").click(function () {
        var pathname = "Http://" + window.location.host;
        var page = pathname + "/test/stockreport.aspx";
        var newwindow = window.open(page, '_self');
    });

    $("#tab2").click(function () {
        var pathname = "Http://" + window.location.host;
        var page = pathname + "/Test/AccessoryStockReport/Acc_StockReport.aspx";
        var newwindow = window.open(page, '_self');
    });


});
function OnLoadCallEditMethod(Compcode) {
    $("#HCompcode").val(Compcode);
}
function BindCommonControl(Filter, DropDownName) {

    //CheckedAll();

    var JStatus = "";
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();

    JStatus = $("#DDLStatus").find("option:selected").val();

    var Premises = $("#DDLPremises").find("option:selected").val();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();
    var Fabric = $("#DDLAccessory").find("option:selected").val();
    var Print = $("#DDLAccType").find("option:selected").val();
    var Quality = $("#DDLSize").find("option:selected").val();
    var Color = $("#DDLColour").find("option:selected").val();
    var Process = $("#DDLProcess").find("option:selected").val();
    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();


    var Jtype = $("#HAllSelType").val();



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
            Key_Number: JSON.stringify(KeyNo), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Accessory: JSON.stringify(Fabric),
            Acctype: JSON.stringify(Print), AccSize: JSON.stringify(Color), AccColour: JSON.stringify(Quality), Premises: JSON.stringify(Premises),
            Type: JSON.stringify(Jtype), ShippedStatus: JSON.stringify(JStatus), DateFrom: JSON.stringify(JDateFrom), DateTo: JSON.stringify(JDateTo)
             , PType: JSON.stringify(JRadioBtn_Dates), Process: JSON.stringify(Process), FilterID: JSON.stringify(Filter)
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
                if (this.PREMISESID == "RCACCSTR")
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
function BindReport() {



    $("#TblStockReport").find("tr:gt(0)").remove();

    var JStatus = "";
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();

    JStatus = $("#DDLStatus").find("option:selected").val();
    var Premises = $("#DDLPremises").find("option:selected").val();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();
    var Fabric = $("#DDLAccessory").find("option:selected").val();
    var Print = $("#DDLAccType").find("option:selected").val();
    var Color = $("#DDLSize").find("option:selected").val();
    var Quality = $("#DDLColour").find("option:selected").val();
    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    var Jtype = $("#HAllSelType").val();
    var Process = $("#DDLProcess").find("option:selected").val();
    var SortBy = $("#HSortBy").val();
    var SortType = $("#HSortType").val();
    var Src = "";
    var JContent = $("#TxtUniversalSearch").val();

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
            , PType: JSON.stringify(JRadioBtn_Dates), Process: JSON.stringify(Process), SortBy: JSON.stringify(SortBy), SortType: JSON.stringify(SortType)
            , Content: JSON.stringify(JContent)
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
                    Src = "<img src='/images/Avimage.jpg' style='width:20px;height:20px' onclick='MouseOverMaterial(" + id + ",event)' />";
                    src1 = '<img id="GetImge' + id + '" src="ImageHander.ashx?ImgID=' + this.Image + '"  style="width:60px;height:60px" onmouseover="ImageMainOver(' + id + ')" onmouseout="OutImage(' + id + ')" />';
                } else {
                    Src = "<img src='/images/No_Image_Available.png' style='width:20px;height:20px;'/>";
                    src1 = '<img src="/images/No_Image_Available.png"  style="width:60px;height:60px" />';
                }

                StrTable += '<tr id="TR' + id + '" class="Trcl">';

                StrTable += '<td  style="width:40px"> <input type="hidden" id="HMaterialId' + id + '" value="' + this.MaterialID + '" /><input type="hidden" id="HTypeId' + id + '" value="' + this.TypeID + '" /><input type="hidden" id="HUOM' + id + '" value="' + this.UOM + '" /><input type="hidden" id="HImport' + id + '" value="' + this.import + '" /> '
                    + '<input type="hidden" id="HColourId' + id + '" value="' + this.ColorId + '" /><input type="hidden" id="HSizeId' + id + '" value="' + this.SizeID + '" /><b><span id="SpnSrNo' + id + '" class="SpanNo">' + RowNo + '</span></b><br/>' + Src + '</td>';
                if (Style1 != 0) {
                    $("#Imgaetd").show();
                    StrTable += '<td style="width: 81px;">' + src1 + '</td>';
                } else {
                    $("#Imgaetd").hide();
                }
                StrTable += '<td style="width:250px;"><div id="MoseOverDiv" onclick="MouseOverMaterial(' + id + ',event)"  class="MoseOverDiv1"><label id="lbl1fabric1' + id + '" class="MainFabric">' + this.Accessory + '</label></div><div id="MoseOverDiv" onclick="MouseOverMaterial(' + id + ')"  class="MoseOverDiv1"><label id="LblAccType' + id + '">' + this.AccType + '</label></div>';
                StrTable += '<div id="DivToolTrip">';
                StrTable += '<input type="hidden" id="TipMaterialID" /><input type="hidden" id="TipTypeId" /><input type="hidden" id="TipSizeId"/><input type="hidden" id="TipColourId" /> <input type="hidden" id="Process" />'
                StrTable += '<span style="padding-right: 8px; padding-left: 109px;"><div style="padding-left: 11px;font-size:12px" id="divAccessory"></div></span><span style="padding-right: 8px;"><label id="lblType"></label>'
                StrTable += '</span><span style="padding-right: 8px;"><label id="lblSize"></label></span><span style="padding-right: 8px;"><label id="LblColour"></span></label><img src="/images/Row_Delete.png" alt="de" style="width:20px;height:20px;float:right;margin-top: -40px;margin-right: -5px;" onclick="CloseDiv()" />';
                StrTable += '<div id="DivToolTrip1"></div><div class="ImageShow" id="ImageShow1"> <img alt="Setexample"  src="/images/No_Image_Available.png"  id="ShowImage" style="   width: 250px;height: 250px"/></div></div></td>';

                StrTable += '<td style="width:156px"><label class="lblOpen" onclick="lblMouseCouse(' + id + ',event)" id="lbl1' + id + '">' + this.Process + '</label></td>';
                StrTable += '<td style="width:260px"><div style="width: 228px;"><span onclick="lblMPrint(' + id + ',event)"><label  id="lbl1Print1' + id + '">' + this.Print + '</label></br><label id="lbl1Color1' + id + '">' + this.Color + '</label><span></div></td>';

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

                StrTable += '<td style="text-align:right; vertical-align:middle;width:110px"><a href="javascript:void(0)"  onclick="OpenLinkmain(' + id + ')" >' + this.LeftOverQty + '</a></td>';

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
function MouseOverMaterial(id, e) {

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



}
function BindStock_tooltip(id) {
    var MainID = id;
    $("#DivToolTrip1").empty();

    var JProcess = $("#lbl1" + id).text();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();
    var Premises = $("#DDLPremises").find("option:selected").val();
    var MaterialId = $("#HMaterialId" + id).val();
    var TypeId = $("#HTypeId" + id).val();
    var ColourId = $("#HColourId" + id).val();
    var SizeId = $("#HSizeId" + id).val();
    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    var text = "";
    var Values = "";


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
            Key_Number: JSON.stringify(KeyNo), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Fabric: JSON.stringify(MaterialId),
            Print: JSON.stringify(TypeId), Color: JSON.stringify(ColourId), Quality: JSON.stringify(SizeId), Process: JSON.stringify(JProcess),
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
            str = '<tr class="Trheader1"><td style="width:90px;height:30px"></td><td><table Style="margin-left: 27px;"><tbody><tr><td class="tddesignH" style="width:106px;">Style#</td><td class="tddesignH" style="width:95px">Key#</td><td class="tddesignH" style="width:122px">Premises </td><td class="tddesignH" style="width:62px">Rack/Bin#</td><td class="tddesignH" style="width:57px;text-align: right;">Qty</td><td class="tddesignH" style="width:20px;text-align: right;"></td></tr></tbody></table></td></tr>';
            $.each(response.d, function () {
                id++;

                $("#divAccessory").empty();
                $("#divAccessory").append(this.Material);

                var Fillter = 1;
                var URL_Req = "javascript:window.open('../Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_Number=" + this.Key_Number + "";
                var URL_PODetail = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?Key_Number=" + this.Key_Number + "&Type=F";
                var URL_ShippData = "javascript:window.open('../../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + this.Key_Number + "&Type=A&DataType=5&Fillter=" + Fillter;


                if (this.RackNo != "")
                    var hyphen = "-";
                else
                    var hyphen = "";

                var RowColor = "";
                if ($("#HScannedKeyNumber").val() == this.Key_Number) {
                    RowColor = "Style='color:red !important'";
                }
                if (img != this.ImgID) {
                    if (ii != 0) {
                        str += '</table></td></tr>';
                    }


                    ii++;
                    if (this.ImgID != 0) {
                        src = '<img class="MousOverImage" id="img1-' + id + '" src="ImageHander.ashx?ImgID=' + this.ImgID + '" style="width:90px;height:70px" onmouseover="Image(' + id + ')" onmouseout="OuteImage(' + id + ')"/>';
                    } else {
                        src = '<img class="MousOverImage" id="img1-' + id + '" src="/images/No_Image_Available.png" style="width:90px;height:70px"/>';
                    }
                    str += '<tr class="Trboder1" ' + RowColor + '> <td>';
                    str += '' + src + '';
                    str += '</td> <td style="vertical-align: middle;">';
                    str += '<table Style="margin-left: 27px;">';
                    str += '<tr><td>';
                    str += '<tr ' + RowColor + '><td Class="tddesign" style="width:100px;vertical-align: middle;">';
                    str += '<a href="javascript:void(0)" id="STYLE' + id + '"   onclick="OpenLinkSTYLE(' + id + ')" ' + RowColor + '>' + this.STYLE + '</a>';

                    str += '<input type="hidden" id="HAccIdTool' + id + '" value="' + this.Accessory + '" />';
                    str += '<input type="hidden" id="HTypeIdTool' + id + '" value="' + this.Type + '" />';
                    str += '<input type="hidden" id="HSizeIdTool' + id + '" value="' + this.Size + '" />';
                    str += '<input type="hidden" id="HColourIdTool' + id + '" value="' + this.Colour + '" />';
                    str += '<input type="hidden" id="HProcessTool' + id + '" value="' + JProcess + '" />';

                    str += '<input type="hidden" id="UOM' + id + '" value="' + this.UOM + '" /><input type="hidden" id="UNITIS' + id + '" value="' + this.UNITIS + '" />';
                    str += '<input type="hidden" id="Import' + id + '" value="' + this.Import + '" /><input type="hidden" id="BuyerName' + id + '" value="' + this.BuyerName + '" />';
                    str += '<input type="hidden" id="BuyerID' + id + '" value="' + this.BuyerID + '" /><input type="hidden" id="Styleid' + id + '" value="' + this.StyleId + '" /><input type="hidden" id="HRackNo-' + id + '" value="' + this.RackNo + '" /><input type="hidden" id="HBinNo-' + id + '" value="' + this.BinNo + '" />';
                    str += '</td><td Class="tddesign" style="width:100px"><label class="lblKey" id="lblKey_Number1' + id + '">' + this.Key_Number + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblRackBin" id="lblRackNo' + id + '">' + this.Premises + '</label></td>';
                    str += '<td Class="tddesign" style="width:103px"><label class="lblRackBin" id="lblBinNo' + id + '">' + this.RackNo + hyphen + this.BinNo + '</label></td>';



                    if ($("#IPLogin").val() != '') {
                        str += '<td  Class="tddesign" style="width:104px;text-align: right;vertical-align:top">';
                        str += " <ul id='menu-bar' > ";
                        str += " <li  Class='tddesign' style='width:36px;text-align: right;'> <a href='#' id='Act_LeftOver" + id + "'>" + this.Act_LeftOver + " </a> ";
                        str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ";
                        str += " <li style='text-align:left'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ")','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Bale Detail </a> </u></li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"javascript:void(0);\"    onclick='OpenLink(" + id + ")','mywiFabDetail +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Ledger Detail </a></u> </li> ";

                        str += " </ul>";
                        str += " </li>";
                        str += " </ul>";
                        str += '</td> <td  Class="tddesign" style="width:36px;text-align: right;"><img src="/images/1461420942_stock_folder-move.png" style="width:25px;height:25px" onclick="Intertra1(' + id + ')" /></td>';
                    }
                    else {
                        str += "<td  Class='tddesign' style='width:36px;text-align: right;'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ")','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">" + this.Act_LeftOver + "</a> </u></td>";
                    }
                    str += '</tr>';
                }
                else {
                    str += "<tr><td>";
                    str += '<tr style="border-bottom: 1px solid rgb(198, 226, 230); " ' + RowColor + '>';

                    str += '<td Class="tddesign" style="width:93px;vertical-align: middle;">';
                    str += '<a href="javascript:void(0)" id="STYLE1' + id + '" onclick="OpenLinkSTYLE(' + id + ')" ' + RowColor + '>' + this.STYLE + '</a>';


                    str += '<input type="hidden" id="HAccIdTool' + id + '" value="' + this.Accessory + '" />';
                    str += '<input type="hidden" id="HTypeIdTool' + id + '" value="' + this.Type + '" />';
                    str += '<input type="hidden" id="HSizeIdTool' + id + '" value="' + this.Size + '" />';
                    str += '<input type="hidden" id="HColourIdTool' + id + '" value="' + this.Colour + '" />';
                    str += '<input type="hidden" id="HProcessTool' + id + '" value="' + JProcess + '" />';

                    str += '<input type="hidden" id="UOM' + id + '" value="' + this.UOM + '" /><input type="hidden" id="UNITIS' + id + '" value="' + this.UNITIS + '" />';
                    str += '<input type="hidden" id="Import' + id + '" value="' + this.Import + '" /><input type="hidden" id="BuyerName' + id + '" value="' + this.BuyerName + '" />';
                    str += '<input type="hidden" id="BuyerID' + id + '" value="' + this.BuyerID + '" /><input type="hidden" id="Styleid' + id + '" value="' + this.StyleId + '" /><input type="hidden" id="HRackNo-' + id + '" value="' + this.RackNo + '" /><input type="hidden" id="HBinNo-' + id + '" value="' + this.BinNo + '" /></td>';


                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblKey_Number1' + id + '">' + this.Key_Number + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblRackNo1' + id + '">' + this.Premises + '</label></td>';
                    str += '<td Class="tddesign" style="width:100px"><label class="lblKey" id="lblBinNo1' + id + '">' + this.RackNo + hyphen + this.BinNo + '</label></td>';



                    if ($("#IPLogin").val() != '') {
                        str += '<td  Class="tddesign" style="width:104px;text-align: right;vertical-align:top">';
                        str += " <ul id='menu-bar' > ";
                        str += " <li  Class='tddesign' style='width:36px;text-align: right;'> <a href='#' id='Act_LeftOver" + id + "'>" + this.Act_LeftOver + " </a> ";
                        str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ";
                        str += " <li style='text-align:left'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ")','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Bale Detail </a> </u></li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"javascript:void(0);\"    onclick='OpenLink(" + id + ")','mywiFabDetail +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Ledger Detail </a></u> </li> ";

                        str += " </ul>";
                        str += " </li>";
                        str += " </ul>";

                        str += '</td> <td  Class="tddesign" style="width:36px;text-align: right;"><img src="images/1461420942_stock_folder-move.png" style="width:25px;height:25px" onclick="Intertra1(' + id + ')" /></td>';
                    }
                    else
                        str += "<td  Class='tddesign' style='width:36px;text-align: right;'><u><a   herf=\"javascript:void(0);\"   onclick='OpenBaleDetail(" + MainID + "," + id + ")','myPoDet +" + id + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">" + this.Act_LeftOver + "</a> </u></td>";


                    str += '</tr>';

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
function CloseDiv() {
    $(".SpanNo").removeClass('blink_me');
    $("#DivToolTrip").css('display', 'none');
}
function Image(id) {
    var src = $('#img1-' + id).attr('src');
    $('img[alt="Setexample"]').attr("src", src);
    $("#ImageShow1").fadeIn("slow");

}
function OuteImage(id) {
    $("#ImageShow1").fadeOut("slow");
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

    //BindCommonControl(1, "DDLBuyer");  //Buyer
    //BindCommonControl(4, "DDLFabric"); //Fabric
    //BindCommonControl(8, "DDLProcess"); //Process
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

    //BindCommonControl(1, "DDLBuyer");  //Buyer
    //BindCommonControl(4, "DDLFabric"); //Fabric
    //BindCommonControl(8, "DDLProcess"); //Process
    ////  BindReport();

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


    var Fabric = $("#HAccIdTool" + LocaId).val();
    var Print = $("#HTypeIdTool" + id).val();
    var Color = $("#HSizeIdTool" + id).val();
    var Quality = $("#HColourIdTool" + id).val();

    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    var Jtype = $("#HAllSelType").val();
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
    var JStatus = $("#DDLStatus").find("option:selected").val();

    var StrTable = "";
    var SubTable = "";
    var RowNo = 0;
    var id = 1;

    StrTable += '<tr>';
    StrTable += '<td colspan="4"> <img src="/images/Row_Delete.png" alt="de" style="width:20px;height:20px;float:right;margin-top: -11px;margin-right: -7px;" onclick="CloseBalePOpup()">';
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
function HighLighteExecute() {
    $("#BtnExecute").removeClass("Normalbutton");
    $("#BtnExecute").addClass("HighLightbutton");

}
function NormalExecute() {
    $("#BtnExecute").removeClass("HighLightbutton");
    $("#BtnExecute").addClass("Normalbutton");

}
function OpenLinkmain(id) {
    var MatId = $("#HMaterialId" + id).val();
    var TypeId = $("#HTypeId" + id).val();
    var SizeId = $("#HSizeId" + id).val();
    var ColourId = $("#HColourId" + id).val();
    var UOM = $("#HUOM" + id).val();
    var Import = $("#HImport" + id).val();
    var JProcess = $("#lbl1" + id).text();
    var url = "";

    url = "../../../Production/Report/MatCompleteDet/MatCompleteSummary.aspx?Style=&Key_Number=&Fab_ID=" + MatId + "&PrintID=0&ColorID=" + ColourId + "&QualityID=0&MType=A&Size=" + SizeId + "&AccType=" + TypeId + "&Filter=&Process=" + JProcess + "&Import=" + Import + "&Units=" + UOM + "";
    window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');


}
function ExportExcel() {
    var JStatus = "";
    var JRadioBtn_Dates = $('input[name=AssFav]:checked').val();
    JStatus = $("#DDLStatus").find("option:selected").val();

    var Premises = $("#DDLPremises").find("option:selected").val();
    var KeyNo = $("#DDLKeyNo").find("option:selected").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#DDLStyle").find("option:selected").val();
    var Accessory = $("#DDLAccessory").find("option:selected").val();
    var AType = $("#DDLAccType").find("option:selected").val();
    var Size = $("#DDLSize").find("option:selected").val();
    var Colour = $("#DDLColour").find("option:selected").val();
    var Content = $("#TxtUniversalSearch").val().trim();
    var JDateFrom = $("#TxtFromDate").val();
    var JDateTo = $("#TxtToDate").val();
    var Jtype = $("#HAllSelType").val();
    var Process = $("#DDLProcess").find("option:selected").val();
    var SortBy = $("#HSortBy").val();
    var SortType = $("#HSortType").val();
    var Src = "";
    var TotQty = 0;
    var StrTable = "";
    var RowNo = 0;
    window.open("/Test/StyleReportExcel_Acc.aspx?Key_Number=" + KeyNo + "&Buyer=" + Buyer + "&Style=" + Style + "&Accessory=" + Accessory + "&AType=" + AType + "&Size=" + Size + "&Colour=" + Colour + "&Premises=" + Premises + "&Type=" + Jtype + "&ShippedStatus=" + JStatus + "&DateFrom=" + JDateFrom + "&DateTo=" + JDateTo + "&PType=" + JRadioBtn_Dates + "&Process= " + Process + "&Content= " + Content + "&SortBy= " + SortBy + "&SortType=" + SortType + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;
}
/////////////////
function Intertra1(id) {

    var Accessory = $("#HAccIdTool" + id).val();
    var Type = $("#HTypeIdTool" + id).val();
    var Size = $("#HSizeIdTool" + id).val();
    var Color = $("#HColourIdTool" + id).val();
    var Process = $("#HProcessTool" + id).val();
    var Key_Number = $("#lblKey_Number1" + id).text();
    var STYLE = $("#Styleid" + id).val()
    var lblRackNo = $("#HRackNo-" + id).val();
    var lblBinNo = $("#HBinNo-" + id).val()
    var lblWidth = $("#lblWidth" + id).text();
    var Act_LeftOver = $("#Act_LeftOver" + id).text();
    var Item = $("#lbl1fabric1" + id).text() + ' ' + $("#LblAccType" + id).text() + ' ' + $("#lblSize").text() + ' ' + $("#LblColour").text();
    var StyleNo1 = $("#STYLE" + id).text();
    var BuyerName = $("#BuyerName" + id).val();
    var BuyerID = $("#BuyerID" + id).val();
    var UOM = $("#UOM" + id).val();
    var Import = $("#Import" + id).val();

    var pathname = "Http://" + window.location.host;
    var page = pathname + "/ExportOrder/Entry/IssueChallanUpdation/IntertransferChallan_Acc.aspx?Accessory=" + Accessory + "&Type=" + Type + "&Size=" + Size + "&Color=" + Color + "&KeyNumber=" + Key_Number + "&Style=" + STYLE + "&Rack=" + lblRackNo + "&Bin=" + lblBinNo + "&Qty=" + Act_LeftOver + "&Process=" + Process + "&Item=" + Item + "&StyleNO=" + StyleNo1 + "&Buyername=" + BuyerName + "&BuyerId=" + BuyerID + "&UOM=" + UOM + "&Import=" + Import + "";
    
    $dialog = $('<div></div>')
                  .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                  .dialog({
                      autoOpen: false,
                      modal: true,
                      show: 'blind',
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
///////////////
function CallCloseParentDialog() {
    $dialog.dialog('close');
}
window.CallParent = function () {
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
                StrTable += '<td  style="width:35px;text-align:right;font-family:Calibri;Font-size:12px !important;"><img src="/images/Delete.png" alt="Delete" style="width:15px;height:15px" onclick="DeleteunwantedItem(' + this.AccID + ',' + this.TypeID + ',' + this.SizeId + ',' + this.ColourId + ',\'' + this.Process + '\');"/>';
                StrTable += '<input type="hidden" id="HFabricID" value=' + this.AccID + '>';
                StrTable += '<input type="hidden" id="HPrintID" value=' + this.TypeID + '>';
                StrTable += '<input type="hidden" id="HColourID" value=' + this.SizeId + '>';
                StrTable += '<input type="hidden" id="HQualityID" value=' + this.ColourId + '>';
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

                var Compcode = $("#HCompcode").val();

                alert("Request Generated Successfully ! Challan No is  " + response.d);

                url = "/Reports/IssueChallanAcc.aspx?ChallanNo=" + response.d + "&MatType=A&Compcode=RCACCSTR";
                window.open(url, 'popup_windkow322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
            }
            else {
                alert("Some Error occur !");
            }
        }
    });



    $("#DvPendingcart").css('display', 'none');
}
function DeleteunwantedItem(AccId, TypeId, SizeId, ColourId, Process) {

    $.ajax({
        type: 'GET',
        url: URL + "/DeleteItem",
        data: { Accessory: JSON.stringify(AccId), TypeId: JSON.stringify(TypeId), SizeId: JSON.stringify(SizeId), ColourId: JSON.stringify(ColourId), Process: JSON.stringify(Process) },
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