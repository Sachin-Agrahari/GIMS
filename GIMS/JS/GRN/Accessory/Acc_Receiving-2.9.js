var URL = "AccReceiving.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {

    $("#HCheckAdaEdi").val(1);
    $("#TxtScanedChallan").focus();
    $("#DDL_RefNO").hide();

    $('#TxtGRNDate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            var Gdate = $('#TxtGRNDate').val()
            $('#TxtGRNDate').val(Checkdate(Gdate));
        }
    }).datepicker("setDate", "0");
    $("#TxtGRNDate").prop("disabled", true);
    $('#TxtChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            var Gdate = $('#TxtChallanDate').val()
            $('#TxtChallanDate').val(Checkdate(Gdate));
        }
    }).datepicker("setDate", "0");

    $('#txtGateDate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            var Gdate = $('#txtGateDate').val()
            $('#txtGateDate').val(Checkdate(Gdate));
        }
    }).datepicker("setDate", "0");


    $("#DDLMRefNo").click(function () {
        $('#DDL_RefNo').slideDown('fast');
    });
    $("#txtRefNO").click(function () {
        $('#DDL_RefNo').slideDown('fast');
    });
    $("#DDLRefNO").mouseleave(function () {
        $('#DDL_RefNo').slideUp('fast');
    });
    GenerateGRNNo();
    BindVendor();
    $('#DDLVendor').change(function () {
        $('#DDLVendor').prop('title', $(this).find("Option:selected").text().trim());

        $("#txtRefNO").val("");
        $('#GrdReceving').jqGrid('clearGridData')

        $('#RefNOSelAll').attr('checked', false);
        var GRNTYpe = $("#GRNTYpe").val();
        if (GRNTYpe != "1")
            BindRefenceNO();

    });
    $("#TxtScanedChallan").keypress(function (e) {

        if (e.which == 13) {


            var ScannedText = $(this).val();


            var res = ScannedText.split("-");

            var Premises = res[0];
            var ChallanNo = res[1] + "-" + res[2];



            $("#HScannedPremisesID").val(Premises);
            $("#HScannedChallanNo").val(ChallanNo.toUpperCase());

            if (Premises == "")
                return;

            AutoSelectPremises();
            GetChallanDetail();

            var SelVendor = $("#DDLVendor").find("Option:selected").val();
            var Currvendor = $("#HCheckVendor").val();

            if (SelVendor != Currvendor)
                alert('Please check Vendor');

            if ($("#txtRefNO").val() != '') {
                $("#dialogMore").dialog("open");
            }
            else {
                BindRefenceNO();


                $('.cRefNo').each(function () {
                    if ($(this)[0].nextSibling.nodeValue.trim() == $("#HScannedChallanNo").val().trim()) {
                        $(this).prop("checked", true);
                    }
                });

                CheckSelect();

                BindGrid();
            }

            $(this).val('');
            return false;
        }


    });
    $("#dialogMore").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        buttons: {
            "Confirm": function () {
                $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");


                $('.cRefNo').each(function () {
                    if ($(this)[0].nextSibling.nodeValue.trim() == $("#HScannedChallanNo").val().trim()) {
                        $(this).prop("checked", true);
                    }
                });

                CheckSelect();


                BindGrid();
            },
            "Cancel": function () {
                $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");


            }
        }
    });
    $("#DialogAddMoreRackBin").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        height: 300,
        width: 580,
        id: 'Dialograckbin',
        title: "RACK BIN BREAKUP"
    });

    $("#BtnNew").click(function () {
        location.reload();

    });
    $("#btn_Save").click(function () {
        if ($("#HSavedType").val() == "1") {
            SaveGENERALGRN();
            $("#HSavedType").val(1);
        } else {
            if (ValidateSave()) {
                $(this).hide();
                SaveGRN();

            }
        }

    });
    $("#btn_Search").click(function () {
        OpenSerachPopup();
        // OpenBarCodePrint();
    });

    $('.ui-icon').click(function (event) {
        //var e = event.toElement || event.relatedTarget;
        //if (e.parentNode == this || e == this) {
        //    return true;
        //}

        var CurrRowId = $("#DialogAddMoreRackBin").data("CurrRowId");


        var rowCount = $('#TblRackBin tr').length;
        var RowWiseReackBin = "";
        for (var j = 1; j < rowCount; j++) {

            var RackNo = $("#DDLPRackNo" + j).find("option:selected").text();
            var BinNo = $("#DDLpBinno" + j).find("option:selected").text();
            var Status = $("#DDLPStatus" + j).find("option:selected").text();
            var RecQty = $("#txtpRecQty" + j).val();
            var BaleNO = $("#TxtBaleNo" + j).val();
            var ConRecQty = $("#LblConvQty" + j).text();
            var IssuId = $("#IssuId" + j).val();

            if (BinNo != "" && RecQty != "" && RecQty != "0" )
                RowWiseReackBin += RackNo + '~' + BinNo + '~' + BaleNO + '~' + Status + '~' + ConRecQty + '~' + IssuId + '@';
        }

        //if (RowWiseReackBin != "")
        //    $("#GrdReceving").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
        //else
        //    $("#GrdReceving").jqGrid('setCell', CurrRowId, 'HAllRackBin', "0");


        if ($("#GRNTYpe").val() == '0') {

            if (RowWiseReackBin != "")
                $("#GrdReceving").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
            else
                $("#GrdReceving").jqGrid('setCell', CurrRowId, 'HAllRackBin', "0");
        }
        else {
            if (RowWiseReackBin != "")
                $("#GrdReceving1").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
            else
                $("#GrdReceving1").jqGrid('setCell', CurrRowId, 'HAllRackBin', "0");
        }

    });
    /////update Work on Nayak
    EditiGrid();
    $('#txtfdate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            BindGRNNO();
            EditiGrid();

        },
    }).datepicker("setDate", "-10");
    $('#txttdate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            BindGRNNO();
            EditiGrid();

        },
    }).datepicker("setDate", "0");
    $("#btn_Edit").click(function () {

        PupopUponEditiable();
        BindGRNNO();
        $("#btn_Save").show();
        EditiGrid();


    })
    $('#DDlGrnno').change(function () {
        EditiGrid();
    });
    $("#btnView").click(function () {
        //   var Edit = $("#HCheckAdaEdi").val();

        $("#btnPrint").show();

        var Checked = $('input[name="checkboxIsCC"]:checked').length;
        if (Checked == 0) {
            alert("Please Select At Least One Row!")
            return false;
        }
        $('#UpadateGoodsReceiving').dialog('close');
        if ($("#HSavedType").val() == "0") {
            $("#DivGeneral").css("display", "none");
            getallchallno();
            EditableRebind();

        }
        else if ($("#HSavedType").val() == "1") {
            getallGeneralchallno()
            // BindEditableGENERALGRN();
        }
    });

    $("#btnPrint").click(function () {
        OpenBarCodePrint();
    });
    $("#btnPrintSketch").click(function () {
        OpenBarCodePrintSketch();
    });

    $("#btngeneral").click(function () {

        var Vendor = $("#DDLVendor").find("option:selected").val();
        if (Vendor == "0") {
            alert('Please select vendor !')
            return;
        }

        $("#EditRow").val('');
        //  $("#DDLGenBuyer").val(0).attr('selected', 'Selected');
        //  $("#DDLGenStyle").val(0).attr('selected', 'Selected');
        // $("#DDLGenKeyNumber").val(0).attr('selected', 'Selected');
        $("#DDLGenAccessory").val(0).attr('selected', 'Selected');
        $("#DDLGenType").val(0).attr('selected', 'Selected');
        $("#DDLGenSize").val(0).attr('selected', 'Selected');
        $("#DDLGenProcess").val(0).attr('selected', 'Selected');
        $("#DDLGenUOM").val(0).attr('selected', 'Selected');
        $("#DDLGWidth").val(0).attr('selected', 'Selected');
        $("#txtGenColour").val('');
        // $("#txtStyleColour").val('');
        $("#DDLGenImport").val(0).attr('selected', 'Selected');

        $("#DialogGENERAL").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            height: 400,
            width: 750,
            id: 'DialogGENERAL',
            title: "GENERAL RECEIVING"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue");
    });
    $("#DDLGenBuyer").change(function () {
        // BindGeneralStyle();
    })
    $("#DDLGenStyle").change(function () {
        BindGeneralBuyer();
        BindGeneralKeyNumber();
    })

    $('#DDLGenAccessory').change(function () {
        BindGeneralType();
        BindGeneralSize();
        BindGeneralColour("");
        BindGeneralUOM();
    })

    $("#DDLMGenColour").change(function () {
        $("#txtGenColour").val($(this).find("Option:selected").text())
    });

    //$("#txtGenColour").keyup(function () {

    //    $("#DDLMGenColour").find("Option").attr("size", "13");
    //    BindGeneralColour($(this).val());

    //});

    $("#txtGenColour").keypress(function (e) {
        if (e.which == 13) {
            $("#DDLMGenColour").find("Option").attr("size", "13");
            BindGeneralColour($(this).val());
        }


    });
    var idId = 0;
    $("#AddGenGrn").click(function () {

        //var DDLGenStyle = $("#DDLGenStyle").find("option:selected").val();
        //if (DDLGenBuyer == "0") {
        //    alert("Please Select Buyer")
        //    return;
        //}

        var DDLGenStyle = $("#DDLGenStyle").find("option:selected").val();
        if (DDLGenStyle == "0") {
            alert("Please Select Style")
            return;
        }
        var DDLGenAccessory = $("#DDLGenAccessory").find("option:selected").val();
        if (DDLGenAccessory == "0") {
            alert("Please Select Accessory ")
            return;
        }

        //var idDetails = jQuery("#GrdReceving1").getDataIDs();
        //for (var j = 0; j < idDetails.length; j++) {
        //    var NewRow = j + 1;
        //}



        var idCheck = $("#EditRow").val();
        if (idCheck != "") {

            var reccount = $("#GrdReceving1").getGridParam("reccount");
            if (reccount != "0") {
                var idDetails = jQuery("#GrdReceving1").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = j + 1;

                    var Accessory = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'ACCESSORYId')
                    var Type = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'TypeId')
                    var Size = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'SizeId')
                    var Colour = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'ColourID')
                    var Process = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'Process')
                    var DAccessory = $("#DDLGenAccessory").find("Option:selected").val();
                    var DType = $("#DDLGenType").find("Option:selected").val();
                    var DSize = $("#DDLGenSize").find("Option:selected").val();
                    var DColour = $("#DDLMGenColour").find("Option:selected").val();
                    var DProcess = $("#DDLProcess").find("Option:selected").text();
                    var DDLGenStyle = $("#DDLGenStyle").find("Option:selected").val();
                    var Style = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'Style')

                    if (Accessory == DAccessory && Type == DType && Size.trim() == DSize.trim() && Colour.trim() == DColour && DDLGenStyle == Style) {
                        alert("This record alredy exit!")
                        return;
                    }
                }
            }

            EditAgain();
            $("#DialogGENERAL").dialog("close");
        } else {

            var reccount = $("#GrdReceving1").getGridParam("reccount");
            if (reccount != "0") {
                var idDetails = jQuery("#GrdReceving1").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = j + 1;

                    var Accessory = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'ACCESSORYId')
                    var Type = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'TypeId')
                    var Size = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'SizeId')
                    var Colour = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'ColourID')
                    var Process = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'Process')
                    var DAccessory = $("#DDLGenAccessory").find("Option:selected").val();
                    var DType = $("#DDLGenType").find("Option:selected").val();
                    var DSize = $("#DDLGenSize").find("Option:selected").val();
                    var DColour = $("#DDLMGenColour").find("Option:selected").val();
                    var DProcess = $("#DDLProcess").find("Option:selected").text();
                    var DDLGenStyle = $("#DDLGenStyle").find("Option:selected").val();
                    var Style = $('#GrdReceving1').jqGrid('getCell', CurrRow, 'Style')

                    if (Accessory == DAccessory && Type == DType && Size.trim() == DSize.trim() && Colour.trim() == DColour && DDLGenStyle == Style) {
                        alert("This record already exist!")
                        return;
                    }
                }
            }
            idId++;

            $("#DivMainGrd").hide();
            BindGeneralGrid(idId);
            $("#DialogGENERAL").dialog("close");
        }


    });

    //---------------------------------

    $("#DDLGenStyle").change(function () {

        var Styletext = $(this).find("option:selected").text();
        $("#txtStyleColour").val(Styletext);
        BindGeneralBuyer();
        BindGeneralKeyNumber();
    });

    $("#txtStyleColour").keypress(function (e) {

        if (e.which == 13) {
            var Style = $("#txtStyleColour").val();
            BindGeneralStyle(Style);
            return false;
        }

    });

    // $("#DDLGenProcess").change(function () {
    //   GetFileIndexGen();
    // });


});
function GetChallanDetail() {

    var PremisesId = $("#HScannedPremisesID").val();

    $.ajax(
     {
         type: "GET",
         url: URL + "/ChallanDetail",

         contentType: "application/json; charset=utf-8",
         data: { PremisesId: JSON.stringify(PremisesId) },
         dataType: "json",
         async: false,
         success: function (response) {
             $.each(response.d, function () {
                 $("#HCheckVendor").val(this.Vendor);

                 if ($("#DDLVendor").length > 0) {
                     var Vendor = $("#DDLVendor").find("Option:selected").val();

                     if (Vendor == 0) {
                         $("#DDLVendor").val(this.Vendor).attr("selected", "selected");
                         return true;
                     }


                 }
             });

         },
         failure: function (errMsg) {
             $('#errorMessage').text(errMsg);
         }
     });
}
function AutoSelectPremises() {

    var PremisesId = $("#HScannedPremisesID").val();
    var ChallanNo = $("#HScannedChallanNo").val();

    $.ajax(
     {
         type: "GET",
         url: URL + "/AutoSelectPremises",

         contentType: "application/json; charset=utf-8",
         data: { PremisesId: JSON.stringify(PremisesId), ChallanNo: JSON.stringify(ChallanNo) },
         dataType: "json",
         async: false,
         success: function (response) {
             $.each(response.d, function () {
                 $("#ctl00_DDL_Premisis").val(this.Premises).attr("selected", "selected");


                 $("#HCompcode").val(this.CompCode);
                 $("#HComPID").val(this.Premises);
             });
         },
         failure: function (errMsg) {
             $('#errorMessage').text(errMsg);
         }
     });
}

function Checkdate(ddate) {
    $.ajax(
   {
       type: "POST",
       url: URL + "/ValidDate",
       contentType: "application/json; charset=utf-8",
       data: "{ Dttime: " + JSON.stringify(ddate) + "}",
       dataType: "json",
       async: false,
       success: function (response) {
           ddate = response.d;

       },
       failure: function (errMsg) {
           $('#errorMessage').text(errMsg);
       }
   });

    return ddate;
}

function OnLoadCallEditMethod(CompCode, MatType, LoginName, CompName, IPAddress, CompID, GRNTYpe, DDate) {

    $("#btnPrint").hide();
    // $("input[type='password']").val('');
    $("#HCompcode").val(CompCode);
    $("#HMatType").val(MatType);
    $("#HLoginName").val(LoginName);
    $("#HCompname").val(CompName);
    $("#HIPAddress").val(IPAddress);
    $("#HComPID").val(CompID);
    $("#GRNTYpe").val(GRNTYpe);

    $('#TxtGRNDate').val(DDate);
    //function noSunday(date) {
    //    var day = date.getDay();
    //    return [(day > 0), ''];
    //};

    //$('#TxtGRNDate').datepicker({
    //    dateFormat: 'dd-M-yy',
    //    maxDate: 0,
    //    minDate: -minday,
    //    beforeShowDay: noSunday
    //});


    if (GRNTYpe == 0) {
        $("#LblHeaderName").text('Accessory Goods Receiving');
        $("#DDLSample").find("option:selected").val('');
        $("#DDLSample").attr("Disabled", "Disabled");

        $("#DDLRecAgainst").val(2).attr("selected", "selected");

        $("#ChkBillable").hide();
        $("#SpnBillable").hide();
        BindGrid();

    }
    else if (GRNTYpe == 1) {
        $("#LblHeaderName").text('General Accessory Goods Receiving');
        $("#HSavedType").val(1);
        $('#btngeneral').css('display', 'block');
        $("#DDLRecAgainst").attr("Disabled", "Disabled");
        $("#txtRefNO").attr("Disabled", "Disabled");
        $("#DDLMRefNo").attr("Disabled", "Disabled");
        $("#TxtChallanNo").attr("Disabled", false);
        $("#TxtChallanDate").attr("Disabled", false);

        //BindGeneralBuyer();
        BindGeneralStyle();
        BindGeneralAccessory();
        BindGeneralProcess();
        BindGeneralUOM();
        BindMainGrid();
    }

    if (GRNTYpe == 2) { // IE Receiving
        $("#LblHeaderName").text('IE Receiving');
        $("#DDLSample").find("option:selected").val('');
        $("#DDLSample").attr("Disabled", "Disabled");

        $("#DDLRecAgainst").val(2).attr("selected", "selected");

        $("#ChkBillable").hide();
        $("#SpnBillable").hide();
        $("#btnPrintSketch").hide();
        $("#btnPrint").hide();
        $("#LblBarCode").hide();
        $("#TxtScanedChallan").hide();
        BindGrid();
    }

}
function GenerateGRNNo() {

    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Process = $("#DDLType").find("Option:selected").text();
    var GRNTYpe = $("#GRNTYpe").val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateGRNNo",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Process:" + JSON.stringify(Process) + ",MatType:" + JSON.stringify(MatType) + ",GRNTYpe:" + JSON.stringify(GRNTYpe) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblGRNNo").text(response.d);

        }
    });

}
function BindVendor() {

    $('#DDLVendor').find('option').remove();  
    var CompCode = $("#HCompcode").val();
    var GRNTYpe = $("#GRNTYpe").val();
    var SaveType = $("#HSavedType").val();
    if (GRNTYpe == "2")
        GRNTYpe = "IE";
    else
        GRNTYpe = "R";
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",

        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(CompCode), SaveType: JSON.stringify(SaveType), GRNTYpe: JSON.stringify(GRNTYpe) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLVendor').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLVendor').append($("<option></option>").attr("value", this.Id).text(this.Vendor));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

//function BindVendor() {

//    $('#DDLVendor').find('option').remove();
//    var Status = $("#DDLStatus").find("Option:selected").val();
//    var CompCode = $("#HCompcode").val();
//    var SaveType = $("#HSavedType").val();

//    $.ajax(
//    {
//        type: "GET",
//        url: URL + "/BindVendor",

//        contentType: "application/json; charset=utf-8",
//        data: { Status: JSON.stringify(Status), Compcode: JSON.stringify(CompCode), SaveType: JSON.stringify(SaveType) },
//        dataType: "json",
//        async: false,
//        success: function (response) {
//            $('#DDLVendor').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
//            $.each(response.d, function () {
//                $('#DDLVendor').append($("<option></option>").attr("value", this.Id).text(this.Vendor));

//            });
//        },
//        failure: function (errMsg) {
//            $('#errorMessage').text(errMsg);
//        }
//    });
//}



function BindRefenceNO() {

    $('#DDLRefNO').find('label').remove();
    $('#DDLRefNO').find('br').remove();
    var CompCode = $("#HCompcode").val();
    var Vendor = $("#DDLVendor").find("Option:selected").val();
    var MatType = $("#HMatType").val();
    var GRNTYpe = $("#GRNTYpe").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReferenceNo",

        contentType: "application/json; charset=utf-8",
        data: { Vendor: JSON.stringify(Vendor), Compcode: JSON.stringify(CompCode), MatType: JSON.stringify(MatType), GRNTYpe: JSON.stringify(GRNTYpe) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLRefNO').append("<br/>");
            $.each(response.d, function () {
                $('#DDLRefNO').append($("<label><input type='checkbox' id='ChkrefNo' class='cRefNo' name='REfNo' value=" + this.CompCode + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.ChallanNo + "</label><br id='RBS'</br>"));
            });

            $("#txtRefNO").attr("placeholder", "-Select-");
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function CheckSelect() {


    var Checkedref = $(".cRefNo:checked").length;
    var AllRefNo = $(".cRefNo").length;

    if (Checkedref == AllRefNo) {
        $("#RefNOSelAll").prop("checked", true);
    }
    else {
        $("#RefNOSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cRefNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HChallanCompcode").val(Values);
    $("#HAllSelChallNo").val(text);
    $("#txtRefNO").val(text);
    $('#txtRefNO').prop('title', text);
    $('#DDLRefNo').prop('title', text);
    BindGrid();
}
function CheckedAll() {
    $(".cRefNo").prop('checked', $("#RefNOSelAll").prop('checked'));

    var text = "";
    var Values = "";
    $('.cRefNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HChallanCompcode").val(Values);
    $("#HAllSelChallNo").val(text);
    $("#txtRefNO").val(text);
    $('#txtRefNO').prop('title', text);
    $('#DDLRefNo').prop('title', text);

    BindGrid();
}
function BindGrid() {
    var GrdType = "60px";
    var GrdAccessory = "100px";
    var GrdSize = "80px";
    var GrdColour = "60px";
    var GrdRate = "60px";
    var GrdUnit = "60px";
    var GrdQty = "60px";
    var GrdQty_recvd = "60px";
    var AccHeaderName = "Accessory";
    var ColourHeaderName = "Colour";


    var GRNTYpe = $("#GRNTYpe").val();
    if (GRNTYpe == 2) {
        GrdType = "200px";
        GrdAccessory = "180px";
        GrdSize = "150px";
        GrdColour = "150px";
        GrdRate = "150px";
        GrdUnit = "150px";
        GrdQty = "150px";
        GrdQty_recvd = "100px";
        AccHeaderName = "Item";
        ColourHeaderName = "Brand";
    }

    var Type = $("#DDLType").find("Option:selected").text().trim();
    var Status = $("#DDLStatus").find("Option:selected").text();
    var Sample = $("#DDLSample").find("Option:selected").text();
    var RecAgainst = $("#DDLRecAgainst").find("Option:selected").text();
    var Vendor = $("#DDLVendor").find("Option:selected").val();
    var SelChallanNo = $("#txtRefNO").val();
    var LoginCompcode = $("#HCompcode").val();
    var SelChallanCompcode = $("#HChallanCompcode").val();
    var MatType = $("#HMatType").val();


    $('#GrdReceving').jqGrid('GridUnload')
    $("#GrdReceving").jqGrid({
        url: URL + "/GetGRNData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challanno: SelChallanNo, ChallanCompcode: SelChallanCompcode, MatType: MatType, GRNTYpe: GRNTYpe },
        colNames: ['Style', AccHeaderName, 'Type', 'Size', ColourHeaderName, 'Process', 'Index', 'Challan No', 'Challan Date', 'Rate', 'Unit', 'Qty', 'Rec. Qty', 'Con. Unit', 'Conv Qty', 'BreakUp', '', '', '', '', '', '', '', '', '', '', 'Conv Qty', '', '', '', '', '', '', '', '', '',''],
        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: GrdAccessory },
                    { name: 'TYPE', index: 'TYPE', align: 'left', width: GrdType },
                    { name: 'SIZEs', index: 'SIZEs', align: 'left', width: GrdSize },
                    { name: 'Colour', index: 'Colour', align: 'left', width: GrdColour },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'FileIndex', index: 'FileIndex', align: 'right', width: 60, formatter: TxtFileIndex },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: GrdRate },
                    { name: 'UNITS', index: 'UNITS', align: 'left', width: GrdUnit },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: GrdQty },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: GrdQty_recvd, formatter: TxtQtyRec },
                    { name: 'DDLConvUnit', index: 'DDLConvUnit', align: 'right', width: 40, formatter: DDLConvUnit },
                    { name: 'IssueId', index: 'IssueId', align: 'right', width: 60, hidden: true },
                    { name: 'ACCESSORYId', index: 'ACCESSORYId', align: 'right', width: 60, hidden: true },
                    { name: 'TypeId', index: 'TypeId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'SizeId', index: 'SizeId', align: 'right', width: 60, hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 60, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 60, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 60, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'right', width: 60, hidden: true },
                    { name: 'import', index: 'import', align: 'right', width: 60, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 60, hidden: true },
                    { name: 'TotrecBinWise', jsonmap: "Total_qty", index: 'TotrecBinWise', align: 'right', width: 40, hidden: true },
                    { name: 'LblConvQty', index: 'LblConvQty', align: 'right', width: 40, formatter: LblConvQty },
                    { name: 'LinkToBreakup', index: 'LinkToBreakup', align: 'right', width: 40, formatter: LinkToBreakup },
                    { name: 'ImageId', index: 'ImageId', align: 'right', width: 40, formatter: Attachimge },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 40, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, hidden: true },
                    { name: 'GRNId', index: 'GRNId', align: 'right', width: 60, hidden: true },
                    { name: 'FromKeyNumber', index: 'FromKeyNumber', align: 'right', width: 60, hidden: true },
                    { name: 'FromStyle', index: 'FromStyle', align: 'right', width: 60, hidden: true },
                    { name: 'FromBuyer', index: 'FromBuyer', align: 'right', width: 60, hidden: true },
                    { name: 'MainIssuedId', index: 'MainIssuedId', align: 'right', width: 60, hidden: true },
                    { name: 'Iss_Typ', index: 'Iss_Typ', align: 'right', width: 60, hidden: true },
        ],
        pager: '#GrdRecevingpaging',
        height: 350,
        width: 1050,
        rowNum: 1000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            BindRackNo();
            BindBinNo();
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

    if (GRNTYpe == 2) {

        jQuery("#GrdReceving").jqGrid('hideCol', "STYLENO");
        jQuery("#GrdReceving").jqGrid('hideCol', "Process");
        jQuery("#GrdReceving").jqGrid('hideCol', "Rate");
        jQuery("#GrdReceving").jqGrid('hideCol', "FileIndex");
        jQuery("#GrdReceving").jqGrid('hideCol', "DDLConvUnit");
        jQuery("#GrdReceving").jqGrid('hideCol', "LblConvQty");
        jQuery("#GrdReceving").jqGrid('hideCol', "LinkToBreakup");
        jQuery("#GrdReceving").jqGrid('hideCol', "ImageId");
        $('#GrdReceving').jqGrid('setGridWidth', '1000');
    }

}
function DDLRack(cellvalue, options, rowObject) {
    var DDlBin = "";
    DDlBin = '<Select id="DDLRack-' + options.rowId + '" class="CRackNo"  onclick="OPenRackbinPopup(this,' + options.rowId + ');" onchange="BindBinNo(' + options.rowId + ',this);"></Select>';
    return DDlBin;
}
function DDLBinNo(cellvalue, options, rowObject) {
    //var DDlBin = "";
    //DDlBin = '<Select id="DDLBinNo-' + options.rowId + '"  class="CBinNo" onclick="OpenSlide(this,' + options.rowId + ');"></Select>';

    //DDlBin += '<div id="slideMe" style="display: none" class="slide">'
    //DDlBin += '<table id="TblBin"><tr>';

    //DDlBin += '<td colspan="3">';
    //DDlBin += '<input type="Button" id="BtnAddMore" onclick="AddMore();" value="Add More" class="Button"></input>';
    //DDlBin += '</td>';
    //DDlBin += '</tr>';

    //DDlBin += '<tr>';
    //DDlBin += '<td>';
    //DDlBin += '<Select id="DDLPRackNo" class="CRackNo" ></Select>';
    //DDlBin += '</td>';

    //DDlBin += '<td>';
    //DDlBin += '<select id="DDLpBinno" onchange="CheckDuplicateBin(this);" class="CDDLBin"></select>';
    //DDlBin += '</td>';

    //DDlBin += '<td>';
    //DDlBin += '<input type="text" id="txtpRecQty" style="width:50px;text-align:right" onkeypress="return restrictInput(this, event, integerOnly);" onblur="MoreRecQtyChange(' + options.rowId + ',this,1);"></input>';
    //DDlBin += '</td>';

    //DDlBin += '</tr>';
    //DDlBin += '</table>';

    //DDlBin += '</div>';

    //return DDlBin;
}
function TxtFileIndex(cellvalue, options, rowObject) {

    var AllIndex = rowObject.FileProcess + rowObject.FileIndex;

    if (rowObject.FileIndex != '')
        return '<input type="text" id="TxtFileIndex1-' + options.rowId + '" value="' + rowObject.FileProcess + '" class="textGrid" style="width:20px;text-transform:uppercase;text-align:center" maxlength="2"   onkeypress="return restrictInput(this, event, alphaOnly);" onkeyup="ChangeProcess(' + options.rowId + ')" >-<input type="text" id="TxtFileIndex-' + options.rowId + '" value=' + rowObject.FileIndex + ' class="textGrid" style="width:30px"   onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" ></input>';
    else
        return '<input type="text" id="TxtFileIndex1-' + options.rowId + '" value="' + rowObject.FileProcess + '" class="textGrid" style="width:20px;text-transform:uppercase;text-align:center" maxlength="2"  onkeypress="return restrictInput(this, event, alphaOnly);" onkeyup="ChangeProcess(' + options.rowId + ')">-<input type="text" id="TxtFileIndex-' + options.rowId + '" value="0" class="textGrid" style="width:30px"   onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" ></input>';

}
function TxtQtyRec(cellvalue, options, rowObject) {
    var Edit = $("#HCheckAdaEdi").val();

    if ($("#HSavedType").val() == "1")
        return '<input type="text" id="TxtQtyrec-' + options.rowId + '" value=' + cellvalue + ' class="textGrid" style="width:50px"  onkeypress="return restrictInput(this, event, integerOnly);" />';

    if (Edit != 0)
        return '<input type="text" id="TxtQtyrec-' + options.rowId + '" value=' + cellvalue + ' class="textGrid" style="width:50px" onBlur="ValidateRecQty(this,' + rowObject.Total_qty + ',' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" />';
    else {

        return '<input type="text" id="TxtQtyrec-' + options.rowId + '" value=' + rowObject.Qty_to_be_issue + ' class="textGrid" style="width:50px" onBlur="ValidateRecQty(this,' + rowObject.Total_qty + ',' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" />';
    }
}
function TxtRate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtRate-' + options.rowId + '" value=' + cellvalue + ' class="textGrid" style="width:30px" onblur="Validtion(' + options.rowId + ')"   onkeypress="return restrictInput(this, event, integerOnly);" />';
}
function Validtion(id) {
    //var TxtRate = $("#TxtRate-" + id + "").val();
    //if (TxtRate > 100) {
    //    alert("Please Enter value less then 100")
    //    $("#TxtRate-" + id + "").val(0);
    //}
}
function DDLConvUnit(cellvalue, options, rowObject) {
    if (rowObject.UOM == "14")
        return '<Select id="DDLConvunit-' + options.rowId + '"  class="CConvUnit" onchange="ConvertMeasurementValue(this,' + options.rowId + ');" > <option value="2">MTR</option> <option value="14" Selected="Selected">YRD</option> </Select>';
    else
        return '<Select id="DDLConvunit-' + options.rowId + '"  class="CConvUnit" onchange="ConvertMeasurementValue(this,' + options.rowId + ');"   Disabled="Disabled"> <option value=' + rowObject.UOM + ' Selected="Selected">' + rowObject.UNITS + '</option></Select>';


}
function Attachimge(cellvalue, options, rowObject) {
    if (cellvalue != 0) {
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OpenImage(' + cellvalue + ')">Image</a>';
    } else {
        return '<label class="myLabel"><input type="file" id="Img' + options.rowId + '" class="ImgeC" onchange="Upload(' + options.rowId + ')"/><span>Upload</span></label>';
    }
}
function LinkToBreakup(cellvalue, options, rowObject) {

    var Edit = $("#HCheckAdaEdi").val();
    if (Edit != 0)
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OPenRackbinPopup(this,' + options.rowId + ')"><label id="LblBreakUpQty-' + options.rowId + '">BreakUp</label></a>';
    else
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OPenRackbinPopup(this,' + options.rowId + ')"><label id="LblBreakUpQty-' + options.rowId + '">' + rowObject.Qty_to_be_issue.toFixed(3) + '</label></a>';

}
function LblConvQty(cellvalue, options, rowObject) {
    var Edit = $("#HCheckAdaEdi").val();
    if (Edit != 0)
        return '<label id="LblConvQty-' + options.rowId + '">0</label>';
    else
        return '<label id="LblConvQty-' + options.rowId + '">' + rowObject.Qty_to_be_issue.toFixed(3) + '</label>';
}
function BindRackNo() {

    var CompCode = $("#HCompcode").val();

    $('.CRackNo').find('option').remove();
    $('#DDLPRackNo').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindRackNo",

        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('.CRackNo').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            // $('#DDLPRackNo').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('.CRackNo').append($("<option></option>").attr("value", this.Id).text(this.RackNo));
                // $('#DDLPRackNo').append($("<option></option>").attr("value", this.Id).text(this.RackNo));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBinNo(RowId, Ctrl) {

    //  $("#DDLpBinno").find('option').remove();
    $("#DDLBinNo-" + RowId).find('option').remove();
    var RackId = $(Ctrl).find("Option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBinNo",

        contentType: "application/json; charset=utf-8",
        data: { RackId: JSON.stringify(RackId) },
        dataType: "json",
        async: false,
        success: function (response) {
            $("#DDLBinNo-" + RowId).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $("#DDLpBinno").append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#DDLpBinno").append($("<option></option>").attr("value", this.Capacity).text(this.BinNo));
                $("#DDLBinNo-" + RowId).append($("<option></option>").attr("value", this.Capacity).text(this.BinNo));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function SaveGRN() {
    var GridJdata = GetGridValue();

    var SelVendor = $("#DDLVendor").find("Option:selected").val();
    var GRNTYpe = $("#GRNTYpe").val();
    $.ajax({
        type: 'POST',
        url: URL + "/SavedGRn",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",EditAdd:" + JSON.stringify($("#HCheckAdaEdi").val())
            + ",GRNNo:" + JSON.stringify($("#LblGRNNo").text()) + ",CompCode:" + JSON.stringify($("#HCompcode").val())
            + ",VendorCompCode:" + JSON.stringify(SelVendor) + ",GRNTYpe:" + JSON.stringify(GRNTYpe) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) == 3) {
                alert("Can not edit selected Grn, Issue challan already made.")
                return;
            } else {
                if (parseInt(response.d) > 0) {
                    alert("Record saved Sucessfully !");

                    var GRNTYpe = $("#GRNTYpe").val();
                    if (GRNTYpe != 2) {
                        OpenBarCodePrint();
                    }
                    else
                    {
                        location.reload();
                    }
                }
                else {
                    alert("Some Error occur !");
                }
            }

        }
    });
}

function GetGridValue() {
    var Billable = "";
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdReceving").getDataIDs();

    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {


        var RecQty = 0;
        var RackNo = 0;
        var BinNo = 0;
        var BaleNo = 0;
        var Status = "";
        var CurrRow = j + 1;

        var RowWiseReackBin = $("#GrdReceving").jqGrid('getCell', CurrRow, 'HAllRackBin');
        var ReckBin = RowWiseReackBin.split('@');
        var fileIndex = "";
        for (var i = 0; i < ReckBin.length; i++) {

            var AllFields = ReckBin[i].split('~');
            RackNo = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            Status = AllFields[3];
            RecQty = AllFields[4];
            IssueId = AllFields[5];


            if (RecQty != "" && RecQty != "0" && typeof RecQty !== "undefined") {
                var Billable = $("#ChkBillable").prop("checked");
                if ($("#TxtFileIndex-" + CurrRow).val() != "0")
                    fileIndex = $("#TxtFileIndex1-" + CurrRow).val() + "-" + $("#TxtFileIndex-" + CurrRow).val();

                GridJdata[Arrindex] = {

                    "Accessory": $('#GrdReceving').jqGrid('getCell', CurrRow, 'ACCESSORYId')
                    , "TypeId": $('#GrdReceving').jqGrid('getCell', CurrRow, 'TypeId')
                    , "Size": $('#GrdReceving').jqGrid('getCell', CurrRow, 'SizeId')
                    , "Colour": $('#GrdReceving').jqGrid('getCell', CurrRow, 'ColourID')
                    , "Process": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Process')
                    , "Rate": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Rate')
                    , "Qty": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Total_qty')
                    , "RecQty": RecQty
                    , "RackNo": RackNo
                    , "BinNo": BinNo
                    , "BaleNo": BaleNo
                    , "Type": $("#DDLType").find("option:selected").text()
                    , "Status": Status
                    , "Sample": $("#DDLSample").find("option:selected").text()
                    , "RecAgainst": $("#DDLRecAgainst").find("option:selected").text()
                    , "GRNNO": $("#LblGRNNo").text()
                    , "Billable": Billable
                    , "GRNDate": $("#TxtGRNDate").val()
                    , "Vendor": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Vendor')
                    , "ChallanNo": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Challanno')
                    , "ChallanDate": $('#GrdReceving').jqGrid('getCell', CurrRow, 'ChallanDate')
                    , "GateEntryNo": $('#txtGateNo').val()
                    , "GateEntryDate": $('#txtGateDate').val()
                    , "IssueId": $('#GrdReceving').jqGrid('getCell', CurrRow, 'IssueId')
                    , "Key_Number": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Key_Number')
                    , "Style": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Style')
                    , "Buyer": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Buyer')
                    , "LoginName": $("#HLoginName").val()
                    , "CompName": $("#HCompname").val()
                    , "IPAddress": $("#HIPAddress").val()
                     , "Import": $('#GrdReceving').jqGrid('getCell', CurrRow, 'import')
                    , "UOM": $("#DDLConvunit-" + CurrRow).find("option:selected").val()// $('#GrdReceving').jqGrid('getCell', CurrRow, 'UOM')
                    , "CompCode": $("#HCompcode").val()
                   , "CompID": $("#HComPID").val()
                   , "Width": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Width')
                   , "GrnID": $('#GrdReceving').jqGrid('getCell', CurrRow, 'GRNId')
                   , "FromKeyNumber": $('#GrdReceving').jqGrid('getCell', CurrRow, 'FromKeyNumber')
                   , "FromStyle": $('#GrdReceving').jqGrid('getCell', CurrRow, 'FromStyle')
                   , "FromBuyer": $('#GrdReceving').jqGrid('getCell', CurrRow, 'FromBuyer')
                   , "Fileindex": fileIndex
                   , "MainIssuedId": $('#GrdReceving').jqGrid('getCell', CurrRow, 'MainIssuedId')
                   , "MainIssue": IssueId
                   , "grn_Status": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Iss_Typ')
                }
                Arrindex += 1;
            }

        }
    }
    return GridJdata;
}
function OpenSerachPopup() {
    $("#GRNSearchDialog").dialog({
        //title: "Search GRN No",
        width: 800,
        height: 430,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center']
        //  show: 'blind',
        //  hide: 'blind',
    });
    $('#GRNSearchDialog').dialog('open');


}

function OpenAlreadyexistPopup() {
    $("#GRNAlreadyDialog").dialog({
        //title: "Search GRN No",
        width: 300,
        height: 430,
        resizable: false,
        modal: false,
        autoOpen: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
    });
    $('#GRNAlreadyDialog').dialog('open');


}
function OpenBarCodePrint() {

    var GRnNo = $("#LblGRNNo").text();
    var Compcode = $("#HCompcode").val();
    window.open("http://192.168.41.4:99//CS.aspx?GRNNo=" + GRnNo + "&Compcode=" + Compcode + "&type=0&MatType=A", "_blank", "toolbar=yes,scrollbars=yes,resizable=yes,top=100,left=100,width=500,height=400");
}
function OpenBarCodePrintSketch() {

    var GRnNo = $("#LblGRNNo").text();
    var Compcode = $("#HCompcode").val();

    //var page = "/ExportOrder/Entry/GRN/Accessory/SketchPrint.aspx";

    //var $dialog = $('<div></div>')
    //               .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
    //               .dialog({
    //                   autoOpen: false,
    //                   modal: true,
    //                   height: 500,
    //                   show: 'blind',
    //                   hide: 'blind',
    //                   width: 500,
    //                   title: "Size Breakup"
    //               });
    //$dialog.dialog('open');


    window.open("/ExportOrder/Entry/GRN/Accessory/SketchPrint.aspx", "ssss", "toolbar=no,scrollbars=yes,resizable=no,status=no,menubar=no,top=100,location=no,left=100,width=500,height=400");
}
function OpenImage(Image) {

    window.open("../../../../TandAapproval/MaterialImage.aspx?ImgID=" + Image + "");
}
function ValidateRecQty(Ctrl, TotalQty, CuurRowId) {


    if (parseFloat($(Ctrl).val()) > parseFloat(TotalQty)) {
        alert("Receive Qty can`t be greater than Total Qty.");
    }
    else
        $("#GrdReceving").jqGrid('setCell', CuurRowId, 'TotrecBinWise', $(Ctrl).val());

    var GRNTYpe = $("#GRNTYpe").val();
    if (GRNTYpe == 2) {
        $("#LblBreakUpQty-" + CuurRowId).text($(Ctrl).val());
    }

    ConvertMeasurementValue(Ctrl, CuurRowId);


}
function ValidateSave() {

    var idDetails = jQuery("#GrdReceving").getDataIDs();
    var CheckRecQty = 0;
    var CheckRackbin = 0;

    var CheckTotBinRecQty = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;

        var RecQty = $("#LblConvQty-" + CurrRow).text();
        var CurrenTRecQty = $("#LblBreakUpQty-" + CurrRow).text();

        if (parseFloat(CurrenTRecQty) != parseFloat(RecQty) || parseFloat(CurrenTRecQty) == 0) {

            CheckRecQty = 1;
        }

        AllRackBin = $("#GrdReceving").jqGrid('getCell', CurrRow, 'HAllRackBin');

        if (AllRackBin == 0) {
            CheckRackbin = 1;
        }

    }
    if (CheckRecQty == 1)
        alert("Please check Rec. Qty !");


    if (CheckRackbin == 1)
        alert("Please Enter Rack Bin Detail !");

    if (CheckRecQty == 0 && CheckRackbin == 0)
        return true;
    else
        return false;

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
function CheckSession() {
    return $.ajax(
  {
      type: "GET",
      url: URL + "/CountSession",
      contentType: "application/json; charset=utf-8",
      data: {},
      dataType: "json",
      async: false,
      success: function (response) {

          if (response.d == 0) {
              alert("Session Expired.Please Re-Login ...");
          }
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}
function Upload(id) {
    var fileUpload = $("#Img" + id).get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);

    var AccId = $('#GrdReceving').jqGrid('getCell', id, 'ACCESSORYId')
    var TypeId = $('#GrdReceving').jqGrid('getCell', id, 'TypeId')
    var SizeId = $('#GrdReceving').jqGrid('getCell', id, 'SizeId')
    var ColourID = $('#GrdReceving').jqGrid('getCell', id, 'ColourID')

    var Key_Number = $('#GrdReceving').jqGrid('getCell', id, 'FromKeyNumber')
    var UOM = $('#GrdReceving').jqGrid('getCell', id, 'UOM')
    var Process = $('#GrdReceving').jqGrid('getCell', id, 'Process')
    var Style = $('#GrdReceving').jqGrid('getCell', id, 'Style')
    var LoginName = $("#HLoginName").val()
    $.ajax({
        url: "../ImageHanler.ashx?FabricId=" + AccId + "&TypeId=" + TypeId + "&ColourID=" + ColourID + "&SizeID=" + SizeId + "&Key_Number=" + Key_Number + "&LoginName=" + LoginName
            + "&UOM=" + UOM + "&Process=" + Process + "&Style=" + Style + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            alert('Image Saved Successfully');
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
function OpenSlide(Ctrl, CurrRowId) {
    if ($(Ctrl).children('option').length > 1) {
        $('#slideMe' + CurrRowId).slideToggle('fast');
    }

}
var i = 2;
//var rowCount = 2;
function AddMore(RowId) {

    var rowCount = ($('#TblRackBin tr').length + 1) - 2;


    var recRow = '  <tr id="rowCount' + rowCount + '">';

    recRow += '<td>';
    recRow += '<Select id="DDLPRackNo' + rowCount + '" class="SDropDown" onchange="BindBinNoRowWise( ' + rowCount + ',this);" ></Select>';
    recRow += '</td>';

    recRow += '<td>';
    recRow += '<select id="DDLpBinno' + rowCount + '" onchange="CheckDuplicateBin(this);" class="SDropDown"></select>';
    recRow += '</td>';

    recRow += '<td>';
    recRow += '<input type="text" id="TxtBaleNo' + rowCount + '" style="width:50px;" />';
    recRow += '</td>';
    recRow += '<td>';
    recRow += '  <select id="DDLPStatus' + rowCount + '"  class="SDropDown" > <option value="0" selected="selected">Assorted</option>  <option value="1">Dead</option> <option value="2">Sample</option>  </select></td>';
    recRow += '<td>';
    recRow += '<input type="text" id="txtpRecQty' + rowCount + '" style="width:50px;text-align:right" onkeypress="return restrictInput(this, event, integerOnly);" onblur="CalCulateBreakUPQty(' + rowCount + ',this);" value="0" ></input>';
    recRow += '</td>';
    recRow += '<td style="text-align:right">';
    recRow += ' <input type="hidden" id="IssuId' + rowCount + '" value="0" /><label id="LblConvQty' + rowCount + '" class="PopLabel" style="text-align:right">0</label>'
    recRow += '</td>';

    recRow += '</tr>';


    jQuery('#TblRackBin').append(recRow);

    BindRowWiseRackNo(rowCount);
    rowCount++;
    if (rowCount > 6) {
        $("#DialogAddMoreRackBin").height
    }

}
function MoreRecQtyChange(CurrRowId, Ctrl, MoreCtrlNo) {

    var checkMaxVal = 0;
    var CurrVal = 0;

    var DDlCtr = $(Ctrl).closest("td").prev().find("select");
    checkMaxVal = $(DDlCtr).find("option:selected").val();
    CurrVal = $(Ctrl).val();

    if (parseFloat(CurrVal) > parseFloat(checkMaxVal)) {
        alert("Rec Qty can`t be greater than capacity");
        $(Ctrl).val(0);
        return;
    }
    var rowCount = $('#TblBin tr').length;
    var RecQty = 0;
    var TotlBinQty = 0;

    for (var i = 0; i < rowCount; i++) {
        if (i == 1) {
            RecQty = $("#txtpRecQty").val();
        }
        else if (i > 0) {
            RecQty = $("#txtpRecQty" + i).val();

        }
        TotlBinQty += parseFloat(RecQty);
    }

    var Total_qty = $('#GrdReceving').jqGrid('getCell', CurrRowId, 'Total_qty');
    if (TotlBinQty > Total_qty) {
        alert('Receiving Qty Can`t be greater than Total Qty.');
        $(Ctrl).val(0);
        return;
    }
    $("#GrdReceving").jqGrid('setCell', CurrRowId, 'TotrecBinWise', TotlBinQty);

}
function CheckDuplicate(Ctrl) {
    var rowCount = $('#TblBin tr').length;

    var OldRackNo = "0";
    var CurrRackNo = "0";
    var Check = 0;
    CurrRackNo = $(Ctrl).find("option:selected").val();

    for (var i = 0; i < rowCount; i++) {

        if (i == 1 && $(Ctrl).attr("id") != $("#DDLPRackNo").attr("id")) {

            OldRackNo = $("#DDLPRackNo").find("option:selected").val();
        }
        else if (i > 0 && $(Ctrl).attr("id") != $("#DDLPRackNo" + i).attr("id")) {
            OldRackNo = $("#DDLPRackNo" + i).find("option:selected").val();

        }

        if (OldRackNo == CurrRackNo && CurrRackNo != 0 && OldRackNo != 0) {
            Check = 1;
        }

    }

    if (Check == 1) {
        $(Ctrl).val(0).attr("selected", "selected");
        alert("Sorry! Rack No already Selected")
        return;
    }

}
function CheckDuplicateBin(Ctrl) {
    var rowCount = $('#TblBin tr').length;

    var OldBINNo = "0";
    var CurrBinNo = "0";
    var Check = 0;
    CurrBinNo = $(Ctrl).find("option:selected").text();

    for (var i = 0; i < rowCount; i++) {

        if (i == 1 && $(Ctrl).attr("id") != $("#DDLpBinno").attr("id")) {

            OldBINNo = $("#DDLpBinno").find("option:selected").text();
        }
        else if (i > 0 && $(Ctrl).attr("id") != $("#DDLpBinno" + i).attr("id")) {
            OldBINNo = $("#DDLpBinno" + i).find("option:selected").text();

        }

        if (OldBINNo.trim() == CurrBinNo.trim() && CurrBinNo != 0 && OldBINNo != 0) {
            Check = 1;
        }

    }

    if (Check == 1) {
        $(Ctrl).val(0).attr("selected", "selected");
        alert("Sorry! Bin No already Selected")
        return;
    }

}
function BindRowWiseRackNo(RowId) {

    var CompCode = $("#HCompcode").val();

    $("#DDLPRackNo" + RowId).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindRackNo",

        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(CompCode) },
        dataType: "json",
        async: false,
        success: function (response) {

            $("#DDLPRackNo" + RowId).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));

            $.each(response.d, function () {

                $("#DDLPRackNo" + RowId).append($("<option></option>").attr("value", this.Id).text(this.RackNo));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBinNoRowWise(RowNo, Ctrl) {
    $("#DDLpBinno" + RowNo).find('option').remove();
    var RackId = $(Ctrl).find("Option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBinNo",

        contentType: "application/json; charset=utf-8",
        data: { RackId: JSON.stringify(RackId) },
        dataType: "json",
        async: false,
        success: function (response) {
            $("#DDLpBinno" + RowNo).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#DDLpBinno" + RowNo).append($("<option></option>").attr("value", this.Capacity).text(this.BinNo));


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function OPenRackbinPopup(Ctrl, RowId) {

    var OldRowId = $("#DialogAddMoreRackBin").data("CurrRowId");

    var UNITS = $('#GrdReceving').jqGrid('getCell', RowId, 'UNITS');

    var SelUnit = $("#DDLConvunit-" + RowId).find("Option:selected").text();
    var ConvRate = 1;

    if (UNITS != "YRD" && UNITS.trim().toUpperCase() != SelUnit.trim().toUpperCase())
        ConvRate = GetConvRate(UNITS, SelUnit);

    var SelUnit = $("#DDLConvunit-" + RowId).find("Option:selected").text();
    $("#DialogAddMoreRackBin").data("CurrConvValue", ConvRate)

    $("#LblBaleQty").text(0);

    var RecQty = 0;
    var RackNo = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var IssueId = 0;
    var Status = "";
    var CurrRow = RowId;

    var RowWiseReackBin = $("#GrdReceving").jqGrid('getCell', CurrRow, 'HAllRackBin');
    var ReckBin = RowWiseReackBin.split('@');

    if ($("#TxtQtyrec-" + CurrRow).val() == "0" || $("#TxtQtyrec-" + CurrRow).val() == "") {
        alert('Please Enter Rec.Qty !');
        return;
    }
    // $("#LblTotalRecQty").text($("#LblConvQty-" + CurrRow).text());

    if (UNITS != "YRD" && UNITS.trim().toUpperCase() != SelUnit.trim().toUpperCase()) {
        $("#LblTotalRecQty").text($("#TxtQtyrec-" + CurrRow).val());

    }
    else {
        $("#LblTotalRecQty").text($("#LblConvQty-" + CurrRow).text());
    }

    var BalQty = parseFloat($("#LblBreakUpQty-" + CurrRow).text()).toFixed(3);
    if (BalQty.trim().toUpperCase() != "BREAKUP" && BalQty.trim().toUpperCase() != "NAN") {
        $("#LblBaleQty").text(BalQty);
    }


    $('#TblRackBin').find("tr:gt(1)").remove();

    if (ReckBin.length == 1)
        AppendRowOnRackBin(1, '', '', '', '', '', 0);
    var TotBaleQty = 0;
    for (var j = 1; j < ReckBin.length; j++) {

        var AllFields = ReckBin[j - 1].split('~');
        RackNo = AllFields[0];
        BinNo = AllFields[1];
        BaleNo = AllFields[2];
        Status = AllFields[3];
        RecQty = AllFields[4];
        IssueId = AllFields[5];

        TotBaleQty += parseFloat(RecQty);
        AppendRowOnRackBin(j, RackNo, BinNo, BaleNo, Status, RecQty, IssueId);

    }


    var rowCount = $('#TblRackBin tr').length;
    var TotrecQty = 0;
    var TotConvRecQty = 0;
    for (var j = 1; j < rowCount; j++) {

        if (typeof $("#txtpRecQty" + j).val() !== "undefined") {
            TotrecQty += parseFloat($("#txtpRecQty" + j).val());

        }
    }



    var RecQty = $("#LblTotalRecQty").text();
    var BaleQty = $("#LblBaleQty").text();

    var CHeckedQty = Math.abs(((RecQty == "" ? "0" : RecQty) - ($("#LblBaleQty").text() == "" ? "0" : $("#LblBaleQty").text()))).toFixed(2);
    $("#LblBalaceQty").text(CHeckedQty);


    $("#DialogAddMoreRackBin").data("CurrRowId", RowId)
    //var MainIssuedId = $("#GrdReceving").jqGrid('getCell', CurrRow, 'MainIssuedId');
    //if (MainIssuedId != '' && MainIssuedId != '0')
    //    $('#TblRackBin').find("input,button,textarea,select").attr("disabled", "disabled");

    $("#DialogAddMoreRackBin").dialog("open");
}
function AppendRowOnRackBin(Row_Id, Rack, Bin, BaleNo, Status, Qty, IssueId) {

    var recRow = '  <tr id="rowCount' + Row_Id + '">';

    recRow += '<td>';
    recRow += '<Select id="DDLPRackNo' + Row_Id + '" name="DDLPRackNo' + Row_Id + '" class="SDropDown" onchange="BindBinNoRowWise( ' + Row_Id + ',this);" ></Select>';
    recRow += '</td>';

    recRow += '<td>';
    recRow += '<select id="DDLpBinno' + Row_Id + '" name="DDLpBinno' + Row_Id + '" onchange="CheckDuplicateBin(this);" class="SDropDown"></select>';
    recRow += '</td>';
    recRow += '<td>';
    recRow += '<input type="text" id="TxtBaleNo' + Row_Id + '" style="width:50px;" />';
    recRow += '</td>';

    recRow += '<td>';
    recRow += '  <select id="DDLPStatus' + Row_Id + '"  name="DDLPStatus' + Row_Id + '" class="SDropDown" > <option value="0" selected="selected">Assorted</option> <option value="1">Dead</option><option value="2">Sample</option><option value="3">Liability</option></select>';
    recRow += '</td>';
    recRow += '<td>';
    recRow += '<input type="text" id="txtpRecQty' + Row_Id + '" style="width:50px;text-align:right" onkeypress="return restrictInput(this, event, integerOnly);" onblur="CalCulateBreakUPQty(' + Row_Id + ',this);" value="0" ></input>';
    recRow += '</td>';
    recRow += '<td style="text-align:right">';
    recRow += '<input type="hidden" id="IssuId' + Row_Id + '" value="' + IssueId + '" /><label id="LblConvQty' + Row_Id + '" class="PopLabel" style="text-align:right">0</label>'
    recRow += '</td>';

    recRow += '</tr>';

    jQuery('#TblRackBin').append(recRow);
    setTimeout(function () {
        var rowCount = $('#TblRackBin tr').length;
        for (var j = 1; j < rowCount; j++) {
            var IssueIdss = $("#IssuId" + j).val();

            //alert(IssueIdss)
            //if (IssueIdss != 0) {
            //    $("#DDLPRackNo" + j).prop("disabled", true);
            //    $("#DDLpBinno" + j).prop("disabled", true);
            //    $("#TxtBaleNo" + j).prop("disabled", true);
            //    $("#DDLPStatus" + j).prop("disabled", true);
            //    $("#txtpRecQty" + j).prop("disabled", true);
            //    $("#LblConvQty" + j).prop("disabled", true);
            //} else {
            //    $("#DDLPRackNo" + j).prop("disabled", false);
            //    $("#DDLpBinno" + j).prop("disabled", false);
            //    $("#TxtBaleNo" + j).prop("disabled", false);
            //    $("#DDLPStatus" + j).prop("disabled", false);
            //    $("#txtpRecQty" + j).prop("disabled", false);
            //    $("#LblConvQty" + j).prop("disabled", false);
            //}
        }
    }, 100)

    BindRowWiseRackNo(Row_Id);

    if (Rack != '' && Bin != '') {

        $('[name=DDLPRackNo' + Row_Id + '] option').filter(function () {
            return ($(this).text() == Rack.trim());
        }).prop('selected', true);


        BindBinNoRowWise(Row_Id, $("#DDLPRackNo" + Row_Id));
        $('[name=DDLpBinno' + Row_Id + '] option').filter(function () {
            return ($(this).text() == Bin.trim());
        }).prop('selected', true);

        $("#TxtBaleNo" + Row_Id).val(BaleNo);

        $('[name=DDLPStatus' + Row_Id + '] option').filter(function () {
            return ($(this).text() == Status.trim());
        }).prop('selected', true);


        var ConvValue = $("#DialogAddMoreRackBin").data("CurrConvValue");
        var ActualRecQty = parseFloat(Qty) / parseFloat(ConvValue);

        $("#txtpRecQty" + Row_Id).val(ActualRecQty.toFixed(2));

        $("#LblConvQty" + Row_Id).text(Qty);




    }

}
function CalCulateBreakUPQty(Row_Id, Ctrl) {
    debugger;
    var CurrRowId = $("#DialogAddMoreRackBin").data("CurrRowId");
    var ConvRate = $("#DialogAddMoreRackBin").data("CurrConvValue");

    //var ConvRate = $("#DDLConvunit-" + Row_Id).find("Option:selected").val();

    var rowCount = $('#TblRackBin tr').length;
    var TotRecQty = 0;
    var TotConvRecQty = 0;
    for (var j = 1; j < rowCount; j++) {

        if (typeof $("#txtpRecQty" + j).val() !== "undefined") {
            TotRecQty += parseFloat($("#txtpRecQty" + j).val());

        }

    }

    var currRecQty = parseFloat($("#txtpRecQty" + Row_Id).val());
    var CalQty = parseFloat(currRecQty) * parseFloat(ConvRate);


    for (var j = 1; j < rowCount; j++) {

        if (typeof $("#txtpRecQty" + j).val() !== "undefined") {
            TotConvRecQty += parseFloat($("#LblConvQty" + j).text());
        }

    }



    var CurrCapacity = $("#DDLpBinno" + Row_Id).find("Option:selected").val();
    var CurrRackNo = $("#DDLpBinno" + Row_Id).find("Option:selected").text();

    //var Checkvalidate = ValidateCapacity(CurrCapacity, Row_Id, CurrRackNo, Ctrl);
    //if (Checkvalidate == false)
    //    return;   
    var RecQty = $("#LblTotalRecQty").text();

    var TotRecQty1 = parseInt(TotRecQty);
    var RecQty1 = parseInt(RecQty);

    if (TotRecQty1 > RecQty1) {

        CHeckedQty = Math.abs(((RecQty == "" ? "0" : RecQty) - ($("#LblBaleQty").text() == "" ? "0" : $("#LblBaleQty").text()))).toFixed(2);

        alert('Bale Qty Can`t be Greater than  Bal. Qty ' + CHeckedQty);
        $(Ctrl).val(0);
        return;
    }

    $("#LblBreakUpQty-" + CurrRowId).text(TotRecQty.toFixed(3));

    $("#LblConvQty" + Row_Id).text(CalQty.toFixed(3));


    $("#LblBaleQty").text(TotRecQty.toFixed(3));

    var CHeckedQty = Math.abs(((RecQty == "" ? "0" : RecQty) - ($("#LblBaleQty").text() == "" ? "0" : $("#LblBaleQty").text()))).toFixed(3);
    $("#LblBalaceQty").text(CHeckedQty);


}
function ValidateCapacity(CurrCapacity, CurrRow_Id, CurrBin, CurrCtrl) {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdReceving").getDataIDs();
    var AllRackBin = "";
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;
        AllRackBin += $("#GrdReceving").jqGrid('getCell', CurrRow, 'HAllRackBin');
    }

    var ReckBin = AllRackBin.split('@');
    var AllRecQty = 0;
    for (var j = 1; j < ReckBin.length; j++) {

        var AllFields = ReckBin[j - 1].split('~');
        RackNo = AllFields[0];
        BinNo = AllFields[1];
        BaleNo = AllFields[2];
        Status = AllFields[3];
        RecQty = AllFields[4];

        if (CurrBin.trim() == BinNo.trim()) {
            AllRecQty += parseFloat(RecQty);
        }

    }
    var RemainingCapacity = parseFloat(CurrCapacity) - parseFloat(AllRecQty);

    var CurrQty = $(CurrCtrl).val();

    if (RemainingCapacity < CurrQty) {
        alert('Rec Qty Can`t be greater than Current Bin capacity');
        $(CurrCtrl).val(0);
        return false;
    }
    else
        return true;



}
function PupopUponEditiable() {
    $("#UpadateGoodsReceiving").dialog({
        width: 800,
        height: 430,
        resizable: false,
        modal: false,
        autoOpen: false,
        position: ['center', 'center'],
    });
    $('#UpadateGoodsReceiving').dialog('open');


}
function EditiGrid() {
    var CompCode = $("#HCompcode").val();
    var txtfdate = $("#txtfdate").val();
    var txttdate = $("#txttdate").val();
    var DDlGrnno = $("#DDlGrnno").find("Option:selected").val();

    var GrdType = "60px";
    var GrdAccessory = "100px";
    var GrdSize = "80px";
    var GrdColour = "60px";
    var GrdRate = "60px";
    var GrdUnit = "60px";
    var GrdQty = "60px";
    var GrdQty_recvd = "60px";
    var AccHeaderName = "Accessory";
    var ColourHeaderName = "Colour";

    var GRNTYpe = $("#GRNTYpe").val();
    if (GRNTYpe == 2) {
        GrdType = "100px";
        GrdAccessory = "150px";
        GrdSize = "100px";
        GrdColour = "100px";
        GrdRate = "150px";
        GrdUnit = "150px";
        GrdQty = "150px";
        GrdQty_recvd = "100px";
        AccHeaderName = "Item";
        ColourHeaderName = "Brand";
    }



    $('#GoodsReceiving').jqGrid('GridUnload')
    $("#GoodsReceiving").jqGrid({
        url: URL + "/EditReceive",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Compcode: CompCode, Fdate: txtfdate, Tdate: txttdate, GRn_NO: DDlGrnno, GRNTYpe: GRNTYpe },
        colNames: ['', 'GRN NO', AccHeaderName, 'Type', 'Size', ColourHeaderName
            , 'Challan No', 'Challan Date', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: '20', align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 100 },
                    { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: GrdAccessory },
                    { name: 'TypeName', index: 'TypeName', align: 'left', width: GrdType },
                    { name: 'Size', index: 'Size', align: 'left', width: GrdSize },
                    { name: 'ColourName', index: 'ColourName', align: 'left', width: GrdColour },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 80 },
                    { name: 'Challandt', index: 'Challandt', align: 'left', width: 80 },
                    { name: 'AccessoryID', index: 'AccessoryID', hidden: true },
                    { name: 'TypeId', index: 'TypeId', hidden: true },
                    { name: 'Colour', index: 'Colour', hidden: true },
                    { name: 'SizeId', index: 'SizeId', hidden: true },
                    { name: 'CompCode', index: 'CompCode', hidden: true },
                    { name: 'Buyer', index: 'Buyer', hidden: true },
                    { name: 'Style', index: 'Style', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'rate', index: 'rate', hidden: true },
                    { name: 'Process', index: 'Process', hidden: true },
                    { name: 'uom', index: 'uom', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'billable', index: 'billable', hidden: true },
                    { name: 'Grn_dt', index: 'Grn_dt', hidden: true },
                    { name: 'vendor', index: 'vendor', hidden: true },




        ],
        pager: '#GrdRecevingpaging',
        height: 280,
        width: 750,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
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

}
function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ckb' + options.rowId + '" class="checkEdit" name="checkboxIsCC" >';
}
function checkBox(e, ctrl) {
    e = e || event;

    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
    var idDetails = jQuery("#GoodsReceiving").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;


        if (ctrl.checked == true) {

            $('#ckb' + CurrRow).prop('checked', true);

        }
        else {
            $('#ckb' + CurrRow).prop('checked', false);

        }
    }
}
function BindGRNNO() {

    var CompCode = $("#HCompcode").val();
    var txtfdate = $("#txtfdate").val();
    var txttdate = $("#txttdate").val();
    var JGRNTYpe = $("#GRNTYpe").val();
    $('#DDlGrnno').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGRNNO",

        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode), Fdate: JSON.stringify(txtfdate), Tdate: JSON.stringify(txttdate), GRNTYpe: JSON.stringify(JGRNTYpe) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDlGrnno').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDlGrnno').append($("<option></option>").attr("value", this.GRNNO).text(this.GRNNO));


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function getallchallno() {
    var AllChallanno = "";

    var idDetails = jQuery("#GoodsReceiving").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ckb" + CurrRow + "").prop('checked') == true;
        if (check == true) {
            var Challanno = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Challanno')
            var ACCESSORYId = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'ACCESSORYId')
            var TypeId = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'TypeId')
            var ColourID = $('#GoodsReceiving').jqGrid('getCell', 2, 'ColourID')
            var SizeId = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'SizeId')
            var Grnno = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Grn_no')
            AllChallanno += Challanno + ',';
        }
        $("#HAllChallano").val(AllChallanno)
        $("#HAccID").val(ACCESSORYId)
        $("#HType").val(TypeId)
        $("#HColour").val(ColourID)
        $("#HSize").val(SizeId)
        $("#txtRefNO").val(AllChallanno);


    }
    $("#LblGRNNo").text(Grnno)
    BindEditGrid(Grnno);
    $("#HCheckAdaEdi").val(0)
}
function EditableRebind() {

    var SelChallanCompcode = $("#HCompcode").val();
    var AllChallanno = $("#HAllChallano").val()
    var AccID = $("#HAccID").val();
    var TypeId = $("#HType").val();
    var SizeId = $("#HSize").val();
    var Colour = $("#HColour").val();
    var GRNTYpe = $("#GRNTYpe").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/REBindAllField",

        contentType: "application/json; charset=utf-8",
        data: {
            Challanno: JSON.stringify(AllChallanno), ChallanCompcode: JSON.stringify(SelChallanCompcode)
            , AccID: JSON.stringify(AccID), TypeId: JSON.stringify(TypeId), SizeId: JSON.stringify(SizeId), ColorId: JSON.stringify(Colour), GRNTYpe: JSON.stringify(GRNTYpe)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                var DDLVendor = this.DDLVendorCompCode;
                //$("#LblGRNNo").text(this.LblGRNNo)
                $("#TxtChallanNo").val(this.TxtChallanNo)
                $("#TxtChallanDate").val(this.TxtChallanDate)
                $("#txtGateNo").val(this.txtGateNo)
                $("#txtGateDate").val(this.txtGateDate)
                $("#TxtGRNDate").val(this.TxtGRNDate)
                $("#DDLVendor").val(DDLVendor).attr("selected", "selected");

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindEditGrid(Grnno) {

    var GrdType = "60px";
    var GrdAccessory = "100px";
    var GrdSize = "80px";
    var GrdColour = "60px";
    var GrdRate = "60px";
    var GrdUnit = "60px";
    var GrdQty = "60px";
    var GrdQty_recvd = "60px";
    var GRNTYpe = $("#GRNTYpe").val();
    if (GRNTYpe == 2) {
        GrdType = "200px";
        GrdAccessory = "180px";
        GrdSize = "150px";
        GrdColour = "150px";
        GrdRate = "150px";
        GrdUnit = "150px";
        GrdQty = "150px";
        GrdQty_recvd = "100px";
    }


    //var Grnno = $("#DDlGrnno").find("Option:selected").val();
    var LoginCompcode = $("#HCompcode").val();

    $('#GrdReceving').jqGrid('GridUnload')
    $("#GrdReceving").jqGrid({
        url: URL + "/BindEDitGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { GRN_No: Grnno, Compcode: LoginCompcode },
        colNames: ['Style', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'Index', 'Challan No', 'Challan Date', 'Rate', 'Unit', 'Qty', 'Rec. Qty', 'Con. Unit', 'BreakUp', '', '', '', '', '', '', '', '', '', '', '', 'Conv Qty', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: GrdAccessory },
                    { name: 'TYPE', index: 'TYPE', align: 'left', width: GrdType },
                    { name: 'SIZE', index: 'SIZE', align: 'left', width: GrdSize },
                    { name: 'Colour', index: 'Colour', align: 'left', width: GrdColour },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'FileIndex', index: 'FileIndex', align: 'right', width: 60, formatter: TxtFileIndex },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: GrdRate },
                    { name: 'UNITS', index: 'UNITS', align: 'left', width: GrdUnit },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: GrdQty },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: GrdQty_recvd, formatter: TxtQtyRec },
                    { name: 'DDLConvUnit', index: 'Qty_recvd', align: 'right', width: 40, formatter: DDLConvUnit },
                    { name: 'IssueId', index: 'IssueId', align: 'right', width: 60, hidden: true },
                    { name: 'ACCESSORYId', index: 'ACCESSORYId', align: 'right', width: 60, hidden: true },
                    { name: 'TypeId', index: 'TypeId', align: 'right', width: 60, hidden: true },
                    { name: 'SizeId', index: 'SizeId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 60, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 60, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 60, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'right', width: 60, hidden: true },
                    { name: 'import', index: 'import', align: 'right', width: 60, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 60, hidden: true },
                    { name: 'TotrecBinWise', jsonmap: "Total_qty", index: 'TotrecBinWise', align: 'right', width: 40, hidden: true },
                    { name: 'LblConvQty', index: 'LblConvQty', align: 'right', width: 40, formatter: LblConvQty },
                    { name: 'LinkToBreakup', index: 'LinkToBreakup', align: 'right', width: 40, formatter: LinkToBreakup },
                    { name: 'ImageId', index: 'ImageId', align: 'right', width: 40, formatter: Attachimge },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 40, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, hidden: true },
                    { name: 'GRNId', index: 'GRNId', align: 'right', width: 60, hidden: true },

                    { name: 'FromKeyNumber', index: 'FromKeyNumber', align: 'right', width: 60, hidden: true },
                    { name: 'FromStyle', index: 'FromStyle', align: 'right', width: 60, hidden: true },
                    { name: 'FromBuyer', index: 'FromBuyer', align: 'right', width: 60, hidden: true },
                    { name: 'MainIssuedId', index: 'MainIssuedId', align: 'right', width: 60, hidden: true },

        ],
        pager: '#GrdRecevingpaging',
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            BindRackNo();
            BindBinNo();

            var idDetails = jQuery("#GrdReceving").getDataIDs();
            for (var j = 0; j < idDetails.length; j++) {
                var Rowno = j + 1;

                var UNITS = $('#GrdReceving').jqGrid('getCell', Rowno, 'UNITS');

                var SelUnit = $("#DDLConvunit-" + Rowno).find("Option:selected").text();
                var ConvRate = 1;
                if (UNITS != "YRD" && UNITS.trim().toUpperCase() != SelUnit.trim().toUpperCase())
                    ConvRate = GetConvRate(SelUnit, UNITS);
                var ConVertQty = $("#LblConvQty-" + Rowno).text();
                var COnvQty = ConvRate * ConVertQty;
                $("#TxtQtyrec-" + Rowno).val(COnvQty.toFixed(2));

            }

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
    if (GRNTYpe == 2) {

        jQuery("#GrdReceving").jqGrid('hideCol', "STYLENO");
        jQuery("#GrdReceving").jqGrid('hideCol', "Process");
        jQuery("#GrdReceving").jqGrid('hideCol', "FileIndex");
        jQuery("#GrdReceving").jqGrid('hideCol', "DDLConvUnit");
        jQuery("#GrdReceving").jqGrid('hideCol', "LblConvQty");
        jQuery("#GrdReceving").jqGrid('hideCol', "LinkToBreakup");
        jQuery("#GrdReceving").jqGrid('hideCol', "ImageId");
        $('#GrdReceving').jqGrid('setGridWidth', '1000');
    }
}
function ConvertMeasurementValue(Ctrl, Row_Id) {
    var UNITS = $("#GrdReceving").jqGrid('getCell', Row_Id, 'UNITS');
    var SelUnit = $("#DDLConvunit-" + Row_Id).find("Option:selected").text();

    $("#DDLConvunit-" + Row_Id).prop('title', SelUnit);

    var ConvRate = 1;
    // if (UNITS != "YRD" && UNITS.trim().toUpperCase() != SelUnit.trim().toUpperCase())

    ConvRate = GetConvRate(UNITS, SelUnit);
    var CurrRecQty = $("#TxtQtyrec-" + Row_Id).val();
    var ConvQty = parseFloat(CurrRecQty) * parseFloat(ConvRate);

    $("#LblConvQty-" + Row_Id).text(ConvQty.toFixed(3));

    var SelUnit = $("#DDLConvunit-" + Row_Id).find("Option:selected").text();
    $("#DialogAddMoreRackBin").data("CurrConvValue", ConvRate)

    return ConvRate;

}
function GetConvRate(CurrUnit, SelUnit) {


    var ConvRate = 0;
    if (CurrUnit.toUpperCase().trim() != SelUnit.toUpperCase().trim() && CurrUnit.toUpperCase().trim() != "KG") {
        if (CurrUnit.toUpperCase().trim() == "YRD" && SelUnit.toUpperCase().trim() == "MTR") {
            ConvRate = 0.9144;
        }
        else if (CurrUnit.toUpperCase().trim() == "MTR" && SelUnit.toUpperCase().trim() == "YRD") {
            ConvRate = 1.09361;
        }
        else
            ConvRate = 1;
    }
    else
        ConvRate = 1;

    return ConvRate;
}
function BindGeneralBuyer() {
    var DDLGStyle = $("#DDLGenStyle").find('option:selected').val();
    $('#DDLGenBuyer').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALBuyer",

        contentType: "application/json; charset=utf-8",
        data: { StyleID: JSON.stringify(DDLGStyle) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGenBuyer').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            var GBuyerID = "";
            $.each(response.d, function () {
                GBuyerID = this.BuyerID
                $('#DDLGenBuyer').append($("<option></option>").attr("value", this.BuyerID).text(this.BuyerName));
            });
            $("#DDLGenBuyer").val(GBuyerID).attr('selected', 'selected')
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralStyle(Style) {

    $('#DDLGenStyle').find('option').remove();
    var BuyerId = Style;
    if (typeof BuyerId == "undefined") {
        BuyerId = "";
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALSTYLE",

        contentType: "application/json; charset=utf-8",
        data: { BuyerId: JSON.stringify(BuyerId) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGenStyle').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGenStyle').append($("<option selected='true'></option>").attr("value", this.StyleID).text(this.StyleNo));
                $('#txtStyleColour').val(this.StyleNo);
                BindGeneralBuyer();
                BindGeneralKeyNumber();


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralKeyNumber() {

    $('#DDLGenKeyNumber').find('option').remove();

    var StyleNo = $("#DDLGenStyle").find("option:selected").text();

    var StyleId = $("#DDLGenStyle").find("option:selected").val();
    var CurrKey = "";
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALKey_Number",

        contentType: "application/json; charset=utf-8",
        data: { StyleNo: JSON.stringify(StyleNo), StyleId: JSON.stringify(StyleId) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGenKeyNumber').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                CurrKey = this.KeyNumber;
                $('#DDLGenKeyNumber').append($("<option></option>").attr("value", this.KeyNumber).text(this.KeyNumber));
            });

            $("#DDLGenKeyNumber").val(CurrKey).attr('selected', 'selected');
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralAccessory() {
    $('#DDLGenAccessory').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALAccessory",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGenAccessory').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGenAccessory').append($("<option></option>").attr("value", this.Id).text(this.Accessory));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralType() {

    $('#DDLGenType').find('option').remove();

    var Accessory = $("#DDLGenAccessory").find("option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALType",

        contentType: "application/json; charset=utf-8",
        data: { Accessory: JSON.stringify(Accessory) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGenType').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGenType').append($("<option></option>").attr("value", this.Id).text(this.TypeName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralSize() {

    $('#DDLGenSize').find('option').remove();

    var Accessory = $("#DDLGenAccessory").find("option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALSize",

        contentType: "application/json; charset=utf-8",
        data: { Accessory: JSON.stringify(Accessory) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGenSize').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGenSize').append($("<option></option>").attr("value", this.Id).text(this.SizeName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralColour(SearchStr) {

    $('#DDLMGenColour').find('option').remove();

    var Accessory = $("#DDLGenAccessory").find("option:selected").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALColour",

        contentType: "application/json; charset=utf-8",
        data: { Accessory: JSON.stringify(Accessory), SearchStr: JSON.stringify(SearchStr) },
        dataType: "json",
        async: false,
        success: function (response) {

            $('#DDLMGenColour').append($("<option></option>").attr("value", "0").text(""));
            $.each(response.d, function () {
                $('#DDLMGenColour').append($("<option></option>").attr("value", this.Id).text(this.ColourName));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralProcess() {

    $('#DDLGenProcess').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALProcess",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGenProcess').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));

            $.each(response.d, function () {
                $('#DDLGenProcess').append($("<option></option>").attr("value", this.Id).text(this.Process));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralUOM() {

    var Accessory = $("#DDLGenAccessory").find("option:selected").val();
    $('#DDLGenUOM').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGENERALUOM",
        contentType: "application/json; charset=utf-8",
        data: { AccId: JSON.stringify(Accessory) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGenUOM').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));

            $.each(response.d, function () {
                $('#DDLGenUOM').append($("<option></option>").attr("value", this.Id).text(this.Units));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetGENERALValues() {

    var GridJdata = new Array();

    var Arrindex = 0;
    var DDLGenAccessory = "";
    var DDLGenType = "";
    var DDLGenSize = "";
    var DDLGenProcess = "";
    var DDLGenUOM = "";

    DDLGenAccessory = $("#DDLGenAccessory").find("option:selected").text()
    if (DDLGenAccessory == "-Select-") {
        DDLGenAccessory = "";
    } else {
        DDLGenAccessory = $("#DDLGenAccessory").find("option:selected").text()
    }
    DDLGenType = $("#DDLGenType").find("option:selected").text()
    if (DDLGenType.trim() == "-Select-") {
        DDLGenType = "";
    } else {
        DDLGenType = $("#DDLGenType").find("option:selected").text()
    }
    DDLGenSize = $("#DDLGenSize").find("option:selected").text()
    if (DDLGenSize.trim() == "-Select-") {
        DDLGenSize = "";
    } else {
        DDLGenSize = $("#DDLGenSize").find("option:selected").text()
    }
    DDLGenProcess = $("#DDLGenProcess").find("option:selected").text()
    if (DDLGenProcess.trim() == "-Select-") {
        DDLGenProcess = "";
    } else {
        DDLGenProcess = $("#DDLGenProcess").find("option:selected").text()
    }
    DDLGenUOM = $("#DDLGenUOM").find("option:selected").text()
    if (DDLGenUOM.trim() == "-Select-") {
        DDLGenUOM = "";
    } else {
        DDLGenUOM = $("#DDLGenUOM").find("option:selected").text()
    }
    var FileIndex = $("#HGenProcessIndex").val();

    var Color = $("#DDLMGenColour").find("option:selected").text();

    GridJdata[Arrindex] = {
        "BuyerName": $("#DDLGenBuyer").find("option:selected").text()
                , "Buyer": $("#DDLGenBuyer").find("option:selected").val()
                , "STYLENO": $("#DDLGenStyle").find("option:selected").text()
                , "Style": $("#DDLGenStyle").find("option:selected").val()
                , "Key_Number": $("#DDLGenKeyNumber").find("option:selected").val()
                , "ACCESSORY": DDLGenAccessory //$("#DDLGenAccessory").find("option:selected").text()
                , "ACCESSORYId": $("#DDLGenAccessory").find("option:selected").val()
                , "TYPE": DDLGenType//$("#DDLGenType").find("option:selected").text()
                , "TypeId": $("#DDLGenType").find("option:selected").val()
                , "SIZEs": DDLGenSize //$("#DDLGenSize").find("option:selected").text()
                , "SizeId": $("#DDLGenSize").find("option:selected").val()
                , "Colour": $("#DDLMGenColour").find("option:selected").text()
                , "ColourID": $("#DDLMGenColour").find("option:selected").val()
                , "MainIssuedId": 0
                , "FromBuyer": $("#DDLGenBuyer").find("option:selected").val()
                , "FromStyle": $("#DDLGenStyle").find("option:selected").val()
                , "FromKeyNumber": $("#DDLGenKeyNumber").find("option:selected").val()
                , "GRNId": ""
                , "Width": 0
                , "HAllRackBin": ""
                , "ImageId": "0"
                , "UOM": $("#DDLGenUOM").find("option:selected").val()
                , "import": $("#DDLGenImport").find("option:selected").val()
                , "Vendor": $("#DDLVendor").find("option:selected").val()
                , "IssueId": "0"
                , "Qty_recvd": "0"
                , "Total_qty": "0"
                , "UNITS": DDLGenUOM//$("#DDLGenUOM").find("option:selected").text()
                , "Rate": "0"
                , "ChallanDate": "0"
                , "Challanno": "0"
                , "Process": DDLGenProcess//$("#DDLGenProcess").find("option:selected").text()
                , "FileIndex": FileIndex
                , "Processvalue": $("#DDLGenProcess").find("option:selected").val()

    }

    Arrindex += 1;

    return GridJdata;
}
function BindMainGrid() {

    $('#GrdReceving1').jqGrid('GridUnload');
    jQuery("#GrdReceving1").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Style', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'Index', 'Rate', 'Unit', 'Qty', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],

        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: 100 },
                    { name: 'TYPE', index: 'TYPE', align: 'left', width: 60 },
                    { name: 'SIZEs', index: 'SIZEs', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'FileIndex', index: 'FileIndex', align: 'right', width: 60, formatter: TxtFileIndex },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 25, formatter: TxtRate },
                    { name: 'UNITS', index: 'UNITS', align: 'left', width: 30 },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: 60, formatter: TxtQtyRec },
                    { name: 'EditButton', index: 'EditButton', align: 'center', width: 30, formatter: EditButton },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40, hidden: true },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'DDLConvUnit', index: 'DDLConvUnit', align: 'right', width: 40, hidden: true },
                    { name: 'IssueId', index: 'IssueId', align: 'right', width: 60, hidden: true },
                    { name: 'ACCESSORYId', index: 'ACCESSORYId', align: 'right', width: 60, hidden: true },
                    { name: 'TypeId', index: 'TypeId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'SizeId', index: 'SizeId', align: 'right', width: 60, hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 60, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 60, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 60, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'right', width: 60, hidden: true },
                    { name: 'import', index: 'import', align: 'right', width: 60, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 60, hidden: true },
                    { name: 'TotrecBinWise', jsonmap: "Total_qty", index: 'TotrecBinWise', align: 'right', width: 40, hidden: true },
                    { name: 'LblConvQty', index: 'LblConvQty', align: 'right', width: 40, hidden: true },
                    { name: 'LinkToBreakup', index: 'LinkToBreakup', align: 'right', width: 40, hidden: true },
                    { name: 'ImageId', index: 'ImageId', align: 'right', width: 40, hidden: true },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 40, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, hidden: true },
                    { name: 'GRNId', index: 'GRNId', align: 'right', width: 60, hidden: true },
                    { name: 'FromKeyNumber', index: 'FromKeyNumber', align: 'right', width: 60, hidden: true },
                    { name: 'FromStyle', index: 'FromStyle', align: 'right', width: 60, hidden: true },
                    { name: 'FromBuyer', index: 'FromBuyer', align: 'right', width: 60, hidden: true },
                    { name: 'MainIssuedId', index: 'MainIssuedId', align: 'right', width: 60, hidden: true },
                    { name: 'Processvalue', index: 'Processvalue', align: 'right', width: 60, hidden: true },
                    { name: 'LinkToBreakup', index: 'LinkToBreakup', align: 'right', width: 40, formatter: LinkGenToBreakup },

        ],
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

        },
    });
}
function EditButton(cellvalue, options, rowObject) {
    return '<img src="../../../../images/Edit1.png"  style="width:24px;height:24px" id="ImgEdit' + options.rowId + '" onclick="Edit(' + options.rowId + ')" />';
}
function SaveGENERALGRN() {
    var GridJdata = GetGENERALGridValue();
    var SelVendor = $("#DDLVendor").find("Option:selected").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveGENERALGRN",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",EditAdd:" + JSON.stringify($("#HCheckAdaEdi").val()) + ",GRNNo:" + JSON.stringify($("#LblGRNNo").text()) + ",CompCode:" + JSON.stringify($("#HCompcode").val()) + ",VendorCompCode:" + JSON.stringify(SelVendor) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d > 0) {
                alert("Record saved Sucessfully !");
                //    OpenBarCodePrint();
            }
            //if (parseInt(response.d) == 3) {
            //    alert("Can not edit selected Grn, Issue challan already made.")
            //    return;
            //} else {
            //    if (parseInt(response.d) > 0) {
            //        alert("Record saved Sucessfully !");
            //        OpenBarCodePrint();
            //    }
            //    else {
            //        alert("Some Error occur !");
            //    }
            //}

        }
    });
}
function GetGENERALGridValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdReceving1").getDataIDs();

    var Arrindex = 0;
    var Billable = $("#ChkBillable").prop("checked");
    for (var j = 0; j < idDetails.length; j++) {
        var NewRow = j + 1;

        var IssueId = 0;
        var RecQty = 0;
        var RackNo = 0;
        var BinNo = 0;
        var BaleNo = 0;
        var Status = "";
        var CurrRow = j + 1;

        var RowWiseReackBin = $("#GrdReceving1").jqGrid('getCell', CurrRow, 'HAllRackBin');
        var ReckBin = RowWiseReackBin.split('@');
        var fileIndex = "";
        for (var i = 0; i < ReckBin.length; i++) {

            var AllFields = ReckBin[i].split('~');
            RackNo = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            Status = AllFields[3];
            RecQty = AllFields[4];
            IssueId = AllFields[5];

            if (RecQty != "" && RecQty != "0" && typeof RecQty !== "undefined") {
                if ($("#TxtFileIndex-" + CurrRow).val() != "0")
                    fileIndex = $("#TxtFileIndex1-" + CurrRow).val() + "-" + $("#TxtFileIndex-" + CurrRow).val();

                GridJdata[Arrindex] = {
                    "Accessory": $('#GrdReceving1').jqGrid('getCell', NewRow, 'ACCESSORYId')
                    , "TypeId": $('#GrdReceving1').jqGrid('getCell', NewRow, 'TypeId')
                    , "Size": $('#GrdReceving1').jqGrid('getCell', NewRow, 'SizeId')
                    , "Colour": $('#GrdReceving1').jqGrid('getCell', NewRow, 'ColourID')
                    , "SizeId": $('#GrdReceving1').jqGrid('getCell', NewRow, 'SizeId')
                    , "Buyer": $('#GrdReceving1').jqGrid('getCell', NewRow, 'Buyer')
                    , "Style": $('#GrdReceving1').jqGrid('getCell', NewRow, 'Style')
                    , "Key_Number": $('#GrdReceving1').jqGrid('getCell', NewRow, 'Key_Number')
                    , "RecQty": RecQty// $("#TxtQtyrec-" + NewRow).val()
                    , "Rate": $("#TxtRate-" + NewRow).val()
                    , "Process": $('#GrdReceving1').jqGrid('getCell', NewRow, 'Process')
                    , "UOM": $('#GrdReceving1').jqGrid('getCell', NewRow, 'UOM')
                    , "import": $('#GrdReceving1').jqGrid('getCell', NewRow, 'import')
                    , "Billable": Billable
                    , "LoginName": $("#HLoginName").val()
                    , "CompName": $("#HCompname").val()
                    , "IPAddress": $("#HIPAddress").val()
                    , "CompCode": $("#HCompcode").val()
                    , "CompID": $("#HComPID").val()
                    , "FromKeyNumber": $('#GrdReceving1').jqGrid('getCell', NewRow, 'Key_Number')
                    , "FromStyle": $('#GrdReceving1').jqGrid('getCell', NewRow, 'Style')
                    , "FromBuyer": $('#GrdReceving1').jqGrid('getCell', NewRow, 'Buyer')
                    , "MainIssuedId": $('#GrdReceving1').jqGrid('getCell', NewRow, 'MainIssuedId')
                    , "Vendor": $("#DDLVendor").find("option:selected").val()
                    , "Qty": 0
                    , "RackNo": RackNo
                    , "BinNo": BinNo
                    , "Type": $("#DDLType").find("option:selected").text()
                    , "Status": Status //$("#DDLStatus").find("option:selected").text()
                    , "Sample": $("#DDLSample").find("option:selected").text()
                    , "RecAgainst": $("#DDLRecAgainst").find("option:selected").text()
                    , "GRNNO": $("#LblGRNNo").text()
                    , "GRNDate": $("#TxtGRNDate").val()
                    , "ChallanNo": $("#TxtChallanNo").val()
                    , "ChallanDate": $("#TxtChallanDate").val()
                    , "GateEntryNo": $("#txtGateDate").val()
                    , "GateEntryDate": $("#txtGateNo").val()
                    , "IssueId": IssueId
                    , "Width": "0"
                    , "GrnID": $('#GrdReceving1').jqGrid('getCell', NewRow, 'GRNId')
                    , "BaleNo": BaleNo
                    , "Fileindex": fileIndex
                    , "MainIssue": IssueId
                    , "grn_Status":""
                }
                Arrindex += 1;
            }
        }
    }
    return GridJdata;
}

function BindGeneralGrid(idId) {
    // jQuery("#GrdReceving1").jqGrid("clearGridData");

    var currRecord = jQuery("#GrdReceving1").jqGrid('getGridParam', 'records');
    var mydata = GetGENERALValues();
    for (var i = 0; i <= mydata.length; i++) {
        currRecord += 1;
        jQuery("#GrdReceving1").jqGrid('addRowData', i + currRecord, mydata[i]);
    }

    // $("#LblFileProcess-" + idId).text(mydata[0]['FileIndex']);
    $("#TxtFileIndex1-" + idId).val('');
    $("#TxtFileIndex-" + idId).val('');
}
function BindEditableGENERALGRN() {
    var NewRow = 1;
    var Grn_no = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Grn_no');
    var Accessory = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'AccessoryID');
    var TypeId = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'TypeId');
    var Colour = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Colour');
    var SizeId = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'SizeId');
    var Buyer = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Buyer');
    var Style = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Style');
    var Key_Number = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Key_Number');
    var rate = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'rate');
    var Process = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Process');
    var uom = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'uom');
    var Import = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Import');
    var billable = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'billable');
    var Grn_dt = $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Grn_dt');

    var GridJdata = new Array();

    var Arrindex = 0;

    GridJdata[Arrindex] = {
        "BuyerName": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'BuyerName')
                , "Buyer": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Buyer')
                , "STYLENO": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'STYLENO')
                , "Style": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Style')
                , "Key_Number": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Key_Number')
                , "ACCESSORY": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'ACCESSORY')
                , "ACCESSORYId": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'AccessoryID')
                , "TYPE": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'TypeName')
                , "TypeId": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Type')
                , "SIZEs": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Size')
                , "SizeId": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'SizeId')
                , "Colour": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'ColourName')
                , "ColourID": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Colour')
                , "MainIssuedId": 0
                , "FromBuyer": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Buyer')
                , "FromStyle": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Style')
                , "FromKeyNumber": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Key_Number')
                , "GRNId": 0
                , "Width": 0
               , "HAllRackBin": ""
               , "ImageId": "0"
               , "UOM": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'uom')
               , "import": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Import')
               , "Vendor": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'vendor')
               , "IssueId": "0"
               , "Qty_recvd": "0"
               , "Total_qty": "0"
               , "UNITS": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'UNITS')
               , "Rate": "0"
               , "ChallanDate": "0"
               , "Challanno": "0"
               , "Process": $('#GoodsReceiving').jqGrid('getCell', NewRow, 'Process')

    }

    Arrindex += 1;


    //$('#DDLGenBuyer option').filter(function () {
    //    return ($(this).val() == Buyer.trim());
    //}).prop('selected', true);   

    //$('#DDLGenStyle option').filter(function () {
    //    return ($(this).val() == Style.trim());
    //}).prop('selected', true);

    //$('#DDLGenKeyNumber option').filter(function () {
    //    return ($(this).val() == Key_Number.trim());
    //}).prop('selected', true);

    //$('#DDLGenAccessory option').filter(function () {
    //    return ($(this).val() == Accessory.trim());
    //}).prop('selected', true);


    //$('#DDLGenType option').filter(function () {
    //    return ($(this).val() == Accessory.trim());
    //}).prop('selected', true);

}
function BindMainGenerlGrid(Grnno) {
    var LoginCompcode = $("#HCompcode").val();

    $('#GrdReceving1').jqGrid('GridUnload')
    $("#GrdReceving1").jqGrid({
        url: URL + "/BindEDitGeneralGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { GRN_No: Grnno, Compcode: LoginCompcode },
        height: 250,
        colNames: ['Style', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'Index', 'Challan No', 'Challan Date', 'Rate', 'Unit', 'Qty', 'Rec. Qty', 'Con. Unit', 'Conv Qty', 'BreakUp', '', '', '', '', '', '', '', '', '', '', 'Conv Qty', '', '', '', '', '', '', '', '', '', ''],

        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'ACCESSORY', index: 'ACCESSORY', align: 'left', width: 100 },
                    { name: 'TYPE', index: 'TYPE', align: 'left', width: 60 },
                    { name: 'SIZEs', index: 'SIZEs', align: 'left', width: 80 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'FileIndex', index: 'FileIndex', align: 'right', width: 60, formatter: TxtFileIndex },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 25, formatter: TxtRate },
                    { name: 'UNITS', index: 'UNITS', align: 'left', width: 30 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40, hidden: true },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: 60, formatter: TxtQtyRec },
                    { name: 'DDLConvUnit', index: 'DDLConvUnit', align: 'right', width: 40, hidden: true },
                    { name: 'IssueId', index: 'IssueId', align: 'right', width: 60, hidden: true },
                    { name: 'ACCESSORYId', index: 'ACCESSORYId', align: 'right', width: 60, hidden: true },
                    { name: 'TypeId', index: 'TypeId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'SizeId', index: 'SizeId', align: 'right', width: 60, hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 60, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 60, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 60, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'right', width: 60, hidden: true },
                    { name: 'import', index: 'import', align: 'right', width: 60, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 60, hidden: true },
                    { name: 'TotrecBinWise', jsonmap: "Total_qty", index: 'TotrecBinWise', align: 'right', width: 40, hidden: true },
                    { name: 'LblConvQty', index: 'LblConvQty', align: 'right', width: 40, hidden: true },
                    { name: 'LinkToBreakup', index: 'LinkToBreakup', align: 'right', width: 40 },
                    { name: 'ImageId', index: 'ImageId', align: 'right', width: 40, hidden: true },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 40, hidden: true },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, hidden: true },
                    { name: 'GRNId', index: 'GRNId', align: 'right', width: 60, hidden: true },
                    { name: 'FromKeyNumber', index: 'FromKeyNumber', align: 'right', width: 60, hidden: true },
                    { name: 'FromStyle', index: 'FromStyle', align: 'right', width: 60, hidden: true },
                    { name: 'FromBuyer', index: 'FromBuyer', align: 'right', width: 60, hidden: true },
                    { name: 'MainIssuedId', index: 'MainIssuedId', align: 'right', width: 60, hidden: true },
                    { name: 'LinkToBreakup', index: 'LinkToBreakup', align: 'right', width: 40, formatter: LinkGenToBreakup },
        ],
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        gridview: true,
        cmTemplate: { sortable: false },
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
}
function getallGeneralchallno() {
    var AllChallanno = "";

    var idDetails = jQuery("#GoodsReceiving").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var check = $("#ckb" + CurrRow + "").prop('checked') == true;
        if (check == true) {
            var Challanno = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Challanno')
            var Challandt = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Challandt')
            var billable = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'billable')
            var Grn_dt = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Grn_dt')
            var Vendor = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'vendor')
            var Grnno = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Grn_no')
            //   AllChallanno += Challanno + ',';
        }
    }
    $("#LblGRNNo").text(Grnno);
    $("#TxtGRNDate").val(Grn_dt);
    $("#TxtChallanNo").val(Challanno);
    $("#TxtChallanDate").val(Challandt);
    $("#txtGateDate").val(Grn_dt);
    BindMainGenerlGrid(Grnno)
    $('#DDLVendor').val(Vendor).attr("selected", "selected")
    if (billable == "N") {
        $('#ChkBillable').prop('checked', false);
    } else {
        $('#ChkBillable').prop('checked', true);
    }

    $("#txtGateDate").attr("disabled", "disabled")
    $("#TxtGRNDate").attr("disabled", "disabled")
    $("#DDLVendor").attr("disabled", "disabled")
    $("#ChkBillable").attr("disabled", "disabled")
    $("#txtGateNo").attr("disabled", "disabled")
    $("#DDLType").attr("disabled", "disabled")
    $("#DDLSample").attr("disabled", "disabled")
    $("#TxtChallanNo").attr("disabled", "disabled")
    $("#TxtChallanDate").attr("disabled", "disabled")
    //  $("#HCheckAdaEdi").val(0)
}
///////////////////25
function Edit(id) {
    $("#EditRow").val(id);

    var Buyer = $('#GrdReceving1').jqGrid('getCell', id, 'Buyer')
    $("#DDLGenBuyer").val(Buyer).attr('selected', 'selected');

    var Style = $('#GrdReceving1').jqGrid('getCell', id, 'Style')
    $("#DDLGenStyle").val(Style).attr('selected', 'selected');
    var Styletext = $("#DDLGenStyle").find("option:selected").text()
    $("#txtStyleColour").val(Styletext);


    BindGeneralKeyNumber();
    var Key_Number = $('#GrdReceving1').jqGrid('getCell', id, 'Key_Number')
    $("#DDLGenKeyNumber").val(Key_Number).attr('selected', 'selected');
    var ACCESSORYId = $('#GrdReceving1').jqGrid('getCell', id, 'ACCESSORYId')
    $("#DDLGenAccessory").val(ACCESSORYId).attr('selected', 'selected');
    BindGeneralType();
    BindGeneralUOM();
    var TypeId = $('#GrdReceving1').jqGrid('getCell', id, 'TypeId')
    $("#DDLGenType").val(TypeId).attr('selected', 'selected');
    var UOM = $('#GrdReceving1').jqGrid('getCell', id, 'UOM')
    $("#DDLGenUOM").val(UOM).attr('selected', 'selected');
    BindGeneralSize();
    var SizeId = $('#GrdReceving1').jqGrid('getCell', id, 'SizeId')
    $("#DDLGenSize").val(SizeId).attr('selected', 'selected');
    var Processvalue = $('#GrdReceving1').jqGrid('getCell', id, 'Processvalue')
    $("#DDLGenProcess").val(Processvalue).attr('selected', 'selected');


    var Colour = $('#GrdReceving1').jqGrid('getCell', id, 'Colour')
    $("#txtGenColour").val(Colour);
    var ColourID = $('#GrdReceving1').jqGrid('getCell', id, 'ColourID')
    $("#DDLMGenColour").val(ColourID).attr('selected', 'selected');

    $("#DialogGENERAL").dialog("open");
}
function EditAgain() {


    var DDLGenAccessory = "";
    var DDLGenType = "";
    var DDLGenSize = "";
    var DDLGenProcess = "";
    var DDLGenUOM = "";

    DDLGenAccessory = $("#DDLGenAccessory").find("option:selected").text()
    if (DDLGenAccessory == "-Select-") {
        DDLGenAccessory = "";
    } else {
        DDLGenAccessory = $("#DDLGenAccessory").find("option:selected").text()
    }
    DDLGenType = $("#DDLGenType").find("option:selected").text()
    if (DDLGenType.trim() == "-Select-") {
        DDLGenType = "";
    } else {
        DDLGenType = $("#DDLGenType").find("option:selected").text()
    }
    DDLGenSize = $("#DDLGenSize").find("option:selected").text()
    if (DDLGenSize.trim() == "-Select-") {
        DDLGenSize = "";
    } else {
        DDLGenSize = $("#DDLGenSize").find("option:selected").text()
    }
    DDLGenProcess = $("#DDLGenProcess").find("option:selected").text()
    if (DDLGenProcess.trim() == "-Select-") {
        DDLGenProcess = "";
    } else {
        DDLGenProcess = $("#DDLGenProcess").find("option:selected").text()
    }
    DDLGenUOM = $("#DDLGenUOM").find("option:selected").text()
    if (DDLGenUOM.trim() == "-Select-") {
        DDLGenUOM = "";
    } else {
        DDLGenUOM = $("#DDLGenUOM").find("option:selected").text()
    }

    var Buyer = $("#DDLGenBuyer").find("option:selected").val()
    var STYLENO = $("#DDLGenStyle").find("option:selected").text()
    var Style = $("#DDLGenStyle").find("option:selected").val()
    var Key_Number = $("#DDLGenKeyNumber").find("option:selected").val()
    var ACCESSORY = DDLGenAccessory //$("#DDLGenAccessory").find("option:selected").text()
    var ACCESSORYId = $("#DDLGenAccessory").find("option:selected").val()
    var TYPE = DDLGenType//$("#DDLGenType").find("option:selected").text()
    var TypeId = $("#DDLGenType").find("option:selected").val()
    var SIZEs = DDLGenSize //$("#DDLGenSize").find("option:selected").text()
    var SizeId = $("#DDLGenSize").find("option:selected").val()
    var Colour = $("#DDLMGenColour").find("option:selected").text()
    var ColourID = $("#DDLMGenColour").find("option:selected").val()
    var MainIssuedId = 0
    var FromBuyer = $("#DDLGenBuyer").find("option:selected").val()
    var FromStyle = $("#DDLGenStyle").find("option:selected").val()
    var FromKeyNumber = $("#DDLGenKeyNumber").find("option:selected").val()
    var GRNId = ""
    var Width = 0
    var HAllRackBin = ""
    var ImageId = "0"
    var UOM = $("#DDLGenUOM").find("option:selected").val()
    var Import = $("#DDLGenImport").find("option:selected").val()
    var Vendor = $("#DDLVendor").find("option:selected").val()
    var IssueId = "0"
    var Qty_recvd = "0"
    var Total_qty = "0"
    var UNITS = DDLGenUOM//$("#DDLGenUOM").find("option:selected").text()
    var Rate = "0"
    var ChallanDate = "0"
    var Challanno = "0"
    var Process = DDLGenProcess//$("#DDLGenProcess").find("option:selected").text()

    var idchek = $("#EditRow").val();
    var idDetails = jQuery("#GrdReceving1").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        if (CurrRow == idchek) {
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Buyer', Buyer)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'STYLENO', STYLENO)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Style', Style)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Key_Number', Key_Number)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'ACCESSORY', ACCESSORY)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'ACCESSORYId', ACCESSORYId)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'TYPE', TYPE)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'TypeId', TypeId)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'SIZEs', SIZEs)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'SizeId', SizeId)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Colour', Colour)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'ColourID', ColourID)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'MainIssuedId', MainIssuedId)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'FromBuyer', FromBuyer)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'FromStyle', FromStyle)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'FromKeyNumber', FromKeyNumber)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Width', Width)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'UOM', UOM)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'import', Import)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Qty_recvd', Qty_recvd)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Total_qty', Total_qty)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Rate', Rate)
            $('#GrdReceving1').jqGrid('setCell', CurrRow, 'Process', Process)
        }

    }
}
function GetFileIndexGen() {

    Process = $("#DDLGenProcess").find('option:selected').text();
    return $.ajax(
  {
      type: "GET",
      url: URL + "/GetProcessIndex",
      contentType: "application/json; charset=utf-8",
      data: { ProcessName: JSON.stringify(Process) },
      dataType: "json",
      async: false,
      success: function (response) {
          $("#HGenProcessIndex").val(response.d);

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}
function LinkGenToBreakup(cellvalue, options, rowObject) {

    var Edit = $("#HCheckAdaEdi").val();
    if (Edit != 0)
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OPenGenRackbinPopup(this,' + options.rowId + ')"><label id="LblBreakUpQty-' + options.rowId + '">BreakUp</label></a>';
    else
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OPenGenRackbinPopup(this,' + options.rowId + ')"><label id="LblBreakUpQty-' + options.rowId + '">' + rowObject.Qty_to_be_issue.toFixed(3) + '</label></a>';
}
function OPenGenRackbinPopup(Ctrl, RowId) {

    var OldRowId = $("#DialogAddMoreRackBin").data("CurrRowId");

    var UNITS = $('#GrdReceving1').jqGrid('getCell', RowId, 'UNITS');

    var SelUnit = $("#DDLConvunit-" + RowId).find("Option:selected").text();
    var ConvRate = 1;

    if (UNITS != "YRD" && UNITS.trim().toUpperCase() != SelUnit.trim().toUpperCase())
        ConvRate = GetConvRate(UNITS, SelUnit);

    var SelUnit = $("#DDLConvunit-" + RowId).find("Option:selected").text();
    $("#DialogAddMoreRackBin").data("CurrConvValue", ConvRate)

    $("#LblBaleQty").text(0);

    var RecQty = 0;
    var RackNo = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var IssueId = 0;
    var Status = "";
    var CurrRow = RowId;



    var RowWiseReackBin = $("#GrdReceving1").jqGrid('getCell', CurrRow, 'HAllRackBin');
    var ReckBin = RowWiseReackBin.split('@');

    if ($("#TxtQtyrec-" + CurrRow).val() == "0" || $("#TxtQtyrec-" + CurrRow).val() == "") {
        alert('Please Enter Rec.Qty !');
        return;
    }
    // $("#LblTotalRecQty").text($("#LblConvQty-" + CurrRow).text());

    if (UNITS != "YRD" && UNITS.trim().toUpperCase() != SelUnit.trim().toUpperCase()) {
        $("#LblTotalRecQty").text($("#TxtQtyrec-" + CurrRow).val());

    }
    else {
        $("#LblTotalRecQty").text($("#LblConvQty-" + CurrRow).text());
    }

    var BalQty = parseFloat($("#LblBreakUpQty-" + CurrRow).text()).toFixed(3);
    if (BalQty.trim().toUpperCase() != "BREAKUP" && BalQty.trim().toUpperCase() != "NAN") {
        $("#LblBaleQty").text(BalQty);
    }

    $('#TblRackBin').find("tr:gt(1)").remove();

    if (ReckBin.length == 1 || RowWiseReackBin == '')
        AppendRowOnRackBin(1, '', '', '', '', '', 0);

    var TotBaleQty = 0;
    for (var j = 1; j < ReckBin.length; j++) {

        var AllFields = ReckBin[j - 1].split('~');
        RackNo = AllFields[0];
        BinNo = AllFields[1];
        BaleNo = AllFields[2];
        Status = AllFields[3];
        RecQty = AllFields[4];
        IssueId = AllFields[5];

        TotBaleQty += parseFloat(RecQty);
        AppendRowOnRackBin(j, RackNo, BinNo, BaleNo, Status, RecQty, IssueId);

    }


    var rowCount = $('#TblRackBin tr').length;
    var TotrecQty = 0;
    var TotConvRecQty = 0;
    for (var j = 1; j < rowCount; j++) {

        if (typeof $("#txtpRecQty" + j).val() !== "undefined") {
            TotrecQty += parseFloat($("#txtpRecQty" + j).val());

        }
    }



    var RecQty = $("#LblTotalRecQty").text();
    var BaleQty = $("#LblBaleQty").text();

    var CHeckedQty = Math.abs(((RecQty == "" ? "0" : RecQty) - ($("#LblBaleQty").text() == "" ? "0" : $("#LblBaleQty").text()))).toFixed(2);
    $("#LblBalaceQty").text(CHeckedQty);


    $("#DialogAddMoreRackBin").data("CurrRowId", RowId)


    $("#DialogAddMoreRackBin").dialog("open");
}
function ChangeProcess(rowid) {

    var Lenprocess = $("#TxtFileIndex1-" + rowid).val().length;
    if (Lenprocess == 2)
        $("#TxtFileIndex-" + rowid).prop("disabled", "");
    else
        $("#TxtFileIndex-" + rowid).prop("disabled", "disabled");
}
