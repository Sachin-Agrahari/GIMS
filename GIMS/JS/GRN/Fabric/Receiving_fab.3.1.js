var URL = "Receiving.aspx";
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
            BindRefenceNO();
            GenerateGRNNo();
        }
    }).datepicker("setDate", "0");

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

    //$("#DDLRefNo").click(function () {
    //    $('#DDL_RefNo').slideToggle('fast');
    //});
    //$("#txtRefNO").click(function () {
    //    $('#DDL_RefNo').slideToggle('fast');
    //});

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
        BindRefenceNO();
        GenerateGRNNo();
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
        width: 625,
        id: 'Dialograckbin',
        title: "RACK BIN BREAKUP",
        beforeClose: (function () {

            var CurrRowId = $("#DialogAddMoreRackBin").data("CurrRowId");
            var rowCount = $('#TblRackBin tr').length;
            var RowWiseReackBin = "";

            for (var j = 1; j <= rowCount; j++) {

                var RackNo = $("#DDLPRackNo" + j).find("option:selected").text();
                var BinNo = $("#DDLpBinno" + j).find("option:selected").text();
                var Status = $("#DDLPStatus" + j).find("option:selected").text();
                var RecQty = $("#txtpRecQty" + j).val();
                var BaleNO = $("#TxtBaleNo" + j).val();
                var ConRecQty = $("#LblConvQty" + j).text();
                var IssuId = $("#IssuId" + j).val();
                var GSM_N = $("#TxtGSM" + j).val();

                if (BaleNO == "") {
                    $("#LblBreakUpQty-" + CurrRowId).text('0');
                    alert("Enter Bale Detail");
                    return false;
                }

                if (BinNo != "" && RecQty != "" && RecQty != "0" && BaleNO != "0" && BaleNO != "")
                    RowWiseReackBin += RackNo + '~' + BinNo + '~' + BaleNO + '~' + Status + '~' + RecQty + '~' + IssuId + '~' + GSM_N + '@';
            }

            if (RowWiseReackBin == "") {
                $("#LblBreakUpQty-" + CurrRowId).text('0');
                alert("Enter Bale Detail");
                return false;
            }

            if ($("#GRNTYpe").val() == '0') {
                if (RowWiseReackBin != "")
                    $("#GrdReceving").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
                else
                    $("#GrdReceving").jqGrid('setCell', CurrRowId, 'HAllRackBin', "0");
            }
            else {
                if (RowWiseReackBin != "")
                    $("#GrdRecevingGeneral").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
                else
                    $("#GrdRecevingGeneral").jqGrid('setCell', CurrRowId, 'HAllRackBin', "0");
            }

            CalCulateBreakUPQty(CurrRowId, $("#LblBreakUpQty-" + CurrRowId));

        })

    });

    $("#BtnNew").click(function () {
        location.reload();
    });

    $("#btn_Save").click(function () {
        var GRNTYpe = $("#GRNTYpe").val()
        if (GRNTYpe == 0) {
            if (ValidateSave()) {
                SaveGRN();
                $(this).hide();
            }
        } else {
            var AllRow = jQuery("#GrdRecevingGeneral").jqGrid('getGridParam', 'records');
            if (AllRow == 0) {
                alert("Empty Value can't be Save")
                return false;
            }
            SaveGeneralGRN()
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
        //kalert("fdfd");

        var CurrRowId = $("#DialogAddMoreRackBin").data("CurrRowId");

        var rowCount = $('#TblRackBin tr').length;
        var RowWiseReackBin = "";

        for (var j = 1; j <= rowCount; j++) {

            var RackNo = $("#DDLPRackNo" + j).find("option:selected").text();
            var BinNo = $("#DDLpBinno" + j).find("option:selected").text();
            var Status = $("#DDLPStatus" + j).find("option:selected").text();
            var RecQty = $("#txtpRecQty" + j).val();
            var BaleNO = $("#TxtBaleNo" + j).val();
            var ConRecQty = $("#LblConvQty" + j).text();
            var IssuId = $("#IssuId" + j).val();
            var GSM_N = $("#TxtGSM" + j).val();

            if (BinNo != "" && RecQty != "" && RecQty != "0" && BaleNO != "0" && BaleNO != "")
                RowWiseReackBin += RackNo + '~' + BinNo + '~' + BaleNO + '~' + Status + '~' + ConRecQty + '~' + IssuId + '~' + GSM_N + '@';
        }

        if (RowWiseReackBin == "") {
            $("#LblBreakUpQty-" + CurrRowId).text('0');
        }

        if ($("#GRNTYpe").val() == '0') {

            if (RowWiseReackBin != "")
                $("#GrdReceving").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
            else
                $("#GrdReceving").jqGrid('setCell', CurrRowId, 'HAllRackBin', "0");
        }
        else {
            if (RowWiseReackBin != "")
                $("#GrdRecevingGeneral").jqGrid('setCell', CurrRowId, 'HAllRackBin', RowWiseReackBin);
            else
                $("#GrdRecevingGeneral").jqGrid('setCell', CurrRowId, 'HAllRackBin', "0");
        }

    });

    /////update Work on Nayak
    EditiGrid();
    $("#btnPrint").hide();
    $("#btnPrintSketch").hide();

    $('#txtfdate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            BindGRNNO();
            EditiGrid();

        },
    }).datepicker("setDate", "-15");
    $('#txttdate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText, inst) {
            BindGRNNO();
            EditiGrid();

        },
    }).datepicker("setDate", "0");
    $("#btn_Edit").click(function () {
        PupopUponEditiable();
        $("#btnGeneral").attr('Disabled', true);
        BindGRNNO();

        $("#btn_Save").show();
        // EditiGrid();
    })
    $('#DDlGrnno').change(function () {
        EditiGrid();
    });
    $("#btnView").click(function () {
        //   var Edit = $("#HCheckAdaEdi").val();

        $("#btnPrint").show();
        $("#btnPrintSketch").show();

        var Checked = $('input[name="checkboxIsCC"]:checked').length;
        if (Checked == 0) {
            alert("Please Select At Least One Row!")
            return false;
        }
        ////Sushant
        var GRNTYpe = $("#GRNTYpe").val();
        if (GRNTYpe == 0) {
            $('#UpadateGoodsReceiving').dialog('close');
            getallchallno();
            BindEditGrid();
            EditableRebind();

        } else {

            //jQuery("#GrdRecevingGeneral").jqGrid("clearGridData");
            //var mydata = GetSetEdit();
            //for (var i = 0; i <= mydata.length; i++)
            //    jQuery("#GrdRecevingGeneral").jqGrid('addRowData', i + 1, mydata[i]);

            GetaGeneralllchallno();
            $('#UpadateGoodsReceiving').dialog('close');


        }


    })
    $("#DDLGRNno").hover(function () {
        $(this).css('cursor', 'pointer');
    });

    $("#DDLStyle").hover(function () {
        $(this).css('cursor', 'pointer');
    });
    $("#btnPrint").click(function () {
        OpenBarCodePrint();
    });
    $("#btnPrintSketch").click(function () {
        OpenBarCodePrintSketch();
    });
    ////
    $("#DivGeneral").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        height: 320,
        width: 752,
        id: 'DivGeneral',
        title: "General Receiving"
    });

    $("#btnGeneral").click(function () {

        var DDLVendor = $("#DDLVendor").find('option:selected').val();
        if (DDLVendor == 0) {
            alert('Please Select Vendor');
            return;
        }
        $("#DivGeneral").dialog("open");

        //$("#txtGenStyle").val('');
        //$("#HtxtGenStyle").val('');

        $("#EditRow").val('');
        $("#DDBuyer").val(0).attr('selected', 'Selected');
        // $("#DDLGStyle").val(0).attr('selected', 'Selected');
        $("#DDLGKeyNumber").val(0).attr('selected', 'Selected');
        $("#DDLGFabric").val(0).attr('selected', 'Selected');
        $("#DDLGPrint").val(0).attr('selected', 'Selected');
        $("#DDLGQuality").val(0).attr('selected', 'Selected');
        $("#DDLProcess").val(0).attr('selected', 'Selected');
        $("#DDLGUom").val(0).attr('selected', 'Selected');
        $("#DDLGWidth").val(0).attr('selected', 'Selected');
        $("#txtGenColour").val('');
        $("#txtGenStyle").val('');
        // GeneralPopup();

    });

    $("#DDBuyer").change(function () {
        BindGStyle();
    })
    $("#DDLGStyle").change(function () {

        //BindGBuyer();
        BindGKeynumber();
    })
    var IdI = 0;
    $("#BTNAdd").click(function () {

        //var DDBuyer = $("#DDBuyer").find('option:selected').val();
        //if (DDBuyer == "0") {
        //    alert("Please Select Buyer")
        //    return;
        //}
        //  $("#txtGenStyle").val('');
        //$("#HtxtGenStyle").val('');
        var DDLGStyle = $("#txtGenStyle").val();
        if (DDLGStyle == "") {
            alert("Please Select Style")
            return;
        }
        var DDLGFabric = $("#DDLGFabric").find('option:selected').val();
        if (DDLGFabric == "0") {
            alert("Please Select Fabric")
            return;
        }
        var DDLGWidth = $("#DDLGWidth").find('option:selected').val();
        if (DDLGWidth == "") {
            alert("Please Select Width")
            return;
        }

        var idCheck = $("#EditRow").val();
        if (idCheck != "") {

            var reccount = $("#GrdRecevingGeneral").getGridParam("reccount");

            if (reccount != "0") {
                var idDetails = jQuery("#GrdRecevingGeneral").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = j + 1;

                    var Fabric = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'FabricId')
                    var Print = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'PrintId')
                    var Colour = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Colour')
                    var Quality = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'QualityId')
                    var Process = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Process')
                    var DFabric = $("#DDLGFabric").find("Option:selected").val();
                    var DPrint = $("#DDLGPrint").find("Option:selected").val();
                    var DColour = $("#txtGenColour").val();
                    var DQuality = $("#DDLGQuality").find("Option:selected").val();
                    var DProcess = $("#DDLProcess").find("Option:selected").text();
                    /// $("#txtGenStyle").val(STYLENO);
                    var DStyle = $("#HtxtGenStyle").val();

                    //var DStyle = $("#DDLGStyle").find("Option:selected").val();
                    var Style = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Style')

                    var Width = $("#DDLGWidth").find('option:selected').val()
                    var DWidth = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Width')

                    if (Fabric == DFabric && Print == DPrint && Colour.trim() == DColour.trim() && Process == DProcess && DQuality == Quality && Style == DStyle && Width == DWidth) {
                        $('#DivGeneral').dialog('close');
                        return;
                        //alert("Record already exists!");

                    }
                }
            }

            EditAgain();
            $('#DivGeneral').dialog('close');
        } else {

            var reccount = $("#GrdRecevingGeneral").getGridParam("reccount");

            if (reccount != "0") {
                var idDetails = jQuery("#GrdRecevingGeneral").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = j + 1;

                    var Fabric = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'FabricId')
                    var Print = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'PrintId')
                    var Colour = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Colour')
                    var Quality = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'QualityId')
                    var Process = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Process')
                    var DFabric = $("#DDLGFabric").find("Option:selected").val();
                    var DPrint = $("#DDLGPrint").find("Option:selected").val();
                    var DColour = $("#txtGenColour").val();
                    var DQuality = $("#DDLGQuality").find("Option:selected").val();
                    var DProcess = $("#DDLProcess").find("Option:selected").text();


                    var DStyle = $("#HtxtGenStyle").val();
                    // var DStyle = $("#DDLGStyle").find("Option:selected").val();
                    var Style = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Style')

                    var Width = $("#DDLGWidth").find('option:selected').val()
                    var DWidth = $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Width')

                    if (Fabric == DFabric && Print == DPrint && Colour.trim() == DColour.trim() && Process == DProcess && DQuality == Quality && Style == DStyle && Width == DWidth) {
                        //      alert("Record already exists!");
                        //    return;
                        $('#DivGeneral').dialog('close');
                        return;

                    }
                }
            }

            IdI++;
            //  jQuery("#GrdRecevingGeneral").jqGrid("clearGridData");
            var mydata = GetSet();



            for (var i = 0; i <= mydata.length; i++) {
                jQuery("#GrdRecevingGeneral").jqGrid('addRowData', i + IdI, mydata[i]);
            }
            $("#LblFileProcess-" + IdI).text(mydata[0]['FileIndex']);
            $("#TxtFileIndex-" + IdI).val('0');

            $('#DivGeneral').dialog('close');
        }


    })

    $("#DDLGColour").click(function () {
        $('#DivGColour').slideDown('fast');

    });
    $("#txtGenColour").click(function () {
        $('#DivGColour').slideDown('fast');
    });
    $("#txtGenStyle").click(function () {
        $('#DivGStyle').slideDown('fast');
    });
    $("#DDLGStyle").click(function () {
        $('#DivGStyle').slideDown('fast');
    });

    $("#DDLGRNno").mouseleave(function () {
        $('#DivGColour').slideUp('fast');
    });

    $("#DDLStyle").mouseleave(function () {
        $('#DivGStyle').slideUp('fast');
    });

    //$("#DivGeneral").mouseleave(function () {
    //    $('#DivGColour').slideUp('fast');
    //});
    $('#DDLGFabric').change(function () {
        DDLGQuality();
    });
    $('#DDLGQuality').change(function () {
        BindGWidth();
    });
    BindGWidth();

    $("#txtGenStyle").on('mouseup', function () {
        $(this).select();
    });
    $("#txtGenColour").on('mouseup', function () {
        $(this).select();
    });

    $("#DDLProcess").change(function () {
        GetFileIndexGen();
    });

});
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
function OnLoadCallEditMethod(CompCode, MatType, LoginName, CompName, IPAddress, CompID, GRNTYpe, YARNType, DDate) {
    //   $("#TxtScanedChallan").val("");
    // $('#TxtScanedChallan').attr("autocomplete", "off");

    // $("input[type='password']").val('');
    $("#HCompcode").val(CompCode);
    $("#HMatType").val(MatType);
    $("#HLoginName").val(LoginName);
    $("#HCompname").val(CompName);
    $("#HIPAddress").val(IPAddress);
    $("#HComPID").val(CompID);
    $("#GRNTYpe").val(GRNTYpe);
    $("#HYARNType").val(YARNType);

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

    $('#TxtGRNDate').val(DDate);

    if (GRNTYpe == 0) {
        if (YARNType == 0)
            $("#LblHeader").text('Goods Receiving');
        else if (YARNType == 1)
            $("#LblHeader").text('Yarn Receiving');

        $("#DDLSample").find("option:selected").val('');
        $("#DDLSample").attr("Disabled", "Disabled");

        $("#DDLRecAgainst").val(2).attr("selected", "selected");
        $("#DDLRecAgainst").attr("Disabled", "Disabled");
        $("#TxtChallanNo").attr('disabled', true);
        $("#ChkBillable").hide();
        $("#btnGeneral").hide();
        $("#SpnBillable").hide();
        BindGrid();
    } else {

        $("#LblHeader").text('GENERAL Goods Receiving');
        //BindGStyle();
        BindGBuyer();
        BindGFabric();
        BindGPrint();
        BindGColour();
        DDLGQuality();
        BindGProcess();
        BindGUnits();
        BindGeneralGrid();

        $("#DDLRecAgainst").attr("Disabled", "Disabled");
        $("#DDLMRefNo").attr("Disabled", "Disabled");
        $("#txtRefNO").attr("Disabled", "Disabled");
        $("#TxtChallanNo").attr('disabled', false);
        $("#TxtChallanDate").attr('disabled', false);
        $("#ChkBillable").show();
        $("#SpnBillable").show();
        $("#btnGeneral").show();


    }


}
function GenerateGRNNo() {

    var CompCode = $("#HCompcode").val();
    var MatType = $("#HMatType").val();
    var Process = $("#DDLType").find("Option:selected").text();
    var Party = $("#DDLVendor").find("Option:selected").val();
    var YARNType = $("#HYARNType").val();
    var Date = $("#TxtGRNDate").val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateGRNNo",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Process:" + JSON.stringify(Process) + ",MatType:"
            + JSON.stringify(MatType) + ",Party:" + JSON.stringify(Party) + ",YARNType:" + JSON.stringify(YARNType) + ",Date:" + JSON.stringify(Date) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblGRNNo").text(response.d);

        }
    });
}

function BindVendor() {

    $('#DDLVendor').find('option').remove();
    var Status = $("#DDLStatus").find("Option:selected").val();
    var CompCode = $("#HCompcode").val();
    var JGRNTYpe = $("#GRNTYpe").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",

        contentType: "application/json; charset=utf-8",
        data: { Status: JSON.stringify(Status), Compcode: JSON.stringify(CompCode), GrnType: JSON.stringify(JGRNTYpe) },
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

function BindRefenceNO() {

    $('#DDLRefNO').find('label').remove();
    $('#DDLRefNO').find('br').remove();
    var CompCode = $("#HCompcode").val();
    var Vendor = $("#DDLVendor").find("Option:selected").val();
    var G_Date = $("#TxtGRNDate").val()

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReferenceNo",
        contentType: "application/json; charset=utf-8",
        data: {
            Vendor: JSON.stringify(Vendor)
            , Compcode: JSON.stringify(CompCode), G_Date: JSON.stringify(G_Date)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLRefNO').append("<br/>");
            $.each(response.d, function () {
                $('#DDLRefNO').append($("<label><input type='checkbox' id='ChkrefNo' class='cRefNo' name='REfNo' value=" + this.CompCode + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.ChallanNo + "</label><br id='RBS'</br>"));
            });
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

    var Type = $("#DDLType").find("Option:selected").text().trim();
    var Status = $("#DDLStatus").find("Option:selected").text();
    var Sample = $("#DDLSample").find("Option:selected").text();
    var RecAgainst = $("#DDLRecAgainst").find("Option:selected").text();
    var Vendor = $("#DDLVendor").find("Option:selected").val();
    var SelChallanNo = $("#txtRefNO").val();
    var LoginCompcode = $("#HCompcode").val();
    var SelChallanCompcode = $("#HChallanCompcode").val();

    $('#GrdReceving').jqGrid('GridUnload')
    $("#GrdReceving").jqGrid({
        url: URL + "/GetGRNData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Challanno: SelChallanNo, ChallanCompcode: SelChallanCompcode },
        colNames: ['Style', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Index', 'Challan No', 'Challan Date', 'Rate', 'Unit', 'Qty', 'Rec. Qty', 'Con. Unit', 'Conv Qty', 'BreakUp', '', '', '', '', '', '', '', '', '', '', 'Conv Qty', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'FileIndex', index: 'FileIndex', align: 'right', width: 60, formatter: TxtFileIndex },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 25, formatter: TxtRate },
                    { name: 'UNITS', index: 'UNITS', align: 'left', width: 30 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40 },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: 60, formatter: TxtQtyRec },
                    { name: 'DDLConvUnit', index: 'Qty_recvd', align: 'right', width: 40, formatter: DDLConvUnit },
                    { name: 'IssueId', index: 'IssueId', align: 'right', width: 60, hidden: true },
                    { name: 'FabricId', index: 'FabricId', align: 'right', width: 60, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'right', width: 60, hidden: true },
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
        ],
        pager: '#GrdRecevingpaging',
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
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

}
function DDLRack(cellvalue, options, rowObject) {


    // return '<Select id="DDLRack-' + options.rowId + '" class="CRackNo"  onclick="BindAlreadyExistsrecord(' + options.rowId + ');" onchange="BindBinNo(' + options.rowId + ',this);"></Select>';

    var DDlBin = "";
    // DDlBin = '<Select id="DDLBinNo-' + options.rowId + '"  class="CBinNo" onclick="OpenSlide(this,' + options.rowId + ');"></Select>';
    DDlBin = '<Select id="DDLRack-' + options.rowId + '" class="CRackNo"  onclick="OPenRackbinPopup(this,' + options.rowId + ');" onchange="BindBinNo(' + options.rowId + ',this);"></Select>';

    //DDlBin += '<div id="slideMe' + options.rowId + '" style="display: none" class="slide">'
    //DDlBin += '<table id="TblBin' + options.rowId + '"><tr>';

    //DDlBin += '<td colspan="3">';
    //DDlBin += '<input type="Button" id="BtnAddMore" onclick="AddMore(' + options.rowId + ');" value="Add More" class="Button"></input>';
    //DDlBin += '</td>';
    //DDlBin += '</tr>';

    //DDlBin += '<tr>';
    //DDlBin += '<td>';
    //DDlBin += '<Select id="DDLPRackNo1" class="CRackNo" ></Select>';
    //DDlBin += '</td>';

    //DDlBin += '<td>';
    //DDlBin += '<select id="DDLpBinno1" onchange="CheckDuplicateBin(this);" class="CDDLBin"></select>';
    //DDlBin += '</td>';

    //DDlBin += '<td>';
    //DDlBin += '<input type="text" id="txtpRecQty1" style="width:50px;text-align:right" onkeypress="return restrictInput(this, event, integerOnly);" onblur="MoreRecQtyChange(' + options.rowId + ',this,1);"></input>';
    //DDlBin += '</td>';

    //DDlBin += '</tr>';
    //DDlBin += '</table>';

    //DDlBin += '</div>';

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
function TxtRate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtRate-' + options.rowId + '" value=' + rowObject.Rate
        + ' class="textGrid" style="width:25px" onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
}
function TxtRateRec(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtRate-' + options.rowId + '" value=' + rowObject.Rate
        + ' class="textGrid" style="width:25px" onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
}
function TxtQtyRec(cellvalue, options, rowObject) {
    var Edit = $("#HCheckAdaEdi").val();
    if (Edit != 0)
        return '<input type="text" id="TxtQtyrec-' + options.rowId + '" value=' + cellvalue + ' class="textGrid" style="width:50px" onBlur="ValidateRecQty(this,' + rowObject.Total_qty + ',' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
    else {

        return '<input type="text" id="TxtQtyrec-' + options.rowId + '" value=' + rowObject.Qty_to_be_issue + ' class="textGrid" style="width:50px" onBlur="ValidateRecQty(this,' + rowObject.Total_qty + ',' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
    }
}
function TxtFileIndex(cellvalue, options, rowObject) {

    var AllIndex = rowObject.FileProcess + rowObject.FileIndex;


    if (rowObject.FileIndex != '')
        return '<label id="LblFileProcess-' + options.rowId + '">' + rowObject.FileProcess + '</label><input type="text" id="TxtFileIndex-' + options.rowId + '" value=' + rowObject.FileIndex + ' class="textGrid" style="width:50px"   onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
        //return '<label id="LblFileProcess-' + options.rowId + '">' + rowObject.FileProcess + '</label><input type="text" id="TxtFileIndex-' + options.rowId + '" value=' + rowObject.FileIndex + ' class="textGrid" style="width:50px" onBlur="CheckFIleIndex(this.value,\'' + rowObject.FileProcess + '\',' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
    else
        return '<label id="LblFileProcess-' + options.rowId + '">' + rowObject.FileProcess + '</label><input type="text" id="TxtFileIndex-' + options.rowId + '" value="0" class="textGrid" style="width:50px"   onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
    //return '<label id="LblFileProcess-' + options.rowId + '">' + rowObject.FileProcess + '</label><input type="text" id="TxtFileIndex-' + options.rowId + '" value="0" class="textGrid" style="width:50px" onBlur="CheckFIleIndex("",' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" ></Select>';
}
function DDLConvUnit(cellvalue, options, rowObject) {
    if (rowObject.UOM == "5")
        return '<Select id="DDLConvunit-' + options.rowId + '"  class="CConvUnit" onchange="ConvertMeasurementValue(this,' + options.rowId + ');" Disabled="Disabled"> <option value="2">MTR</option> <option value="6">PCS</option>  <option value="14" >YRD</option> <option value="5" selected="selected">KGS</option></Select>';
    else if (rowObject.UOM == "14")
        return '<Select id="DDLConvunit-' + options.rowId + '"  class="CConvUnit" onchange="ConvertMeasurementValue(this,' + options.rowId + ');"> <option value="2" >MTR</option> <option value="14" selected="selected">YRD</option> <option value="6">PCS</option><option value="5" >KGS</option></Select>';
    else if (rowObject.UOM == "2")
        return '<Select id="DDLConvunit-' + options.rowId + '"  class="CConvUnit" onchange="ConvertMeasurementValue(this,' + options.rowId + ');"> <option value="2" selected="selected">MTR</option> <option value="14" >YRD</option><option value="6">PCS</option> <option value="5" >KGS</option></Select>';
    else if (rowObject.UOM == "6")
        return '<Select id="DDLConvunit-' + options.rowId + '"  class="CConvUnit" onchange="ConvertMeasurementValue(this,' + options.rowId + ');"> <option value="2" >MTR</option> <option value="14" >YRD</option><option value="6" selected="selected" >PCS</option> <option value="5" >KGS</option></Select>';
}
function Attachimge(cellvalue, options, rowObject) {
    if (cellvalue != 0) {
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OpenImage(' + cellvalue + ')">Image</a>';
    } else {
        return '<label class="myLabel" id="lblimg-' + options.rowId + '" > <input type="file" id="Img' + options.rowId + '" class="ImgeC" onchange="Upload(' + options.rowId + ')"/><span>Upload</span> </label>';
    }
}
function AttachimgeGENERAL(cellvalue, options, rowObject) {
    if (cellvalue != 0) {
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OpenImage(' + cellvalue + ')">Image</a>';
    } else {
        return '<label class="myLabel"><input type="file" id="Img' + options.rowId + '" class="ImgeC" onchange="UploadGENERAL(' + options.rowId + ')"/><span>Upload</span></label>';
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
    var SelParty = $("#DDLVendor").find("Option:selected").text();
    var YARNType = $("#HYARNType").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SavedGRn",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",EditAdd:" + JSON.stringify($("#HCheckAdaEdi").val()) + ",GRNNo:" + JSON.stringify($("#LblGRNNo").text())
            + ",CompCode:" + JSON.stringify($("#HCompcode").val()) + ",VendorCompCode:" + JSON.stringify(SelVendor) + ",YARNType:" + JSON.stringify(YARNType)
            + ",Party:" + JSON.stringify(SelParty) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) == 3) {
                alert("Can not edit selected Grn, Issue challan already made.")
                return;
            } else {
                if (parseInt(response.d) > 0) {
                    alert("Record saved Sucessfully !");
                    OpenBarCodePrint();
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
        var GSM_N = "";

        var CurrRow = j + 1;
        var RowWiseReackBin = $("#GrdReceving").jqGrid('getCell', CurrRow, 'HAllRackBin');
        var ReckBin = RowWiseReackBin.split('@');
        for (var i = 0; i < ReckBin.length; i++) {


            var AllFields = ReckBin[i].split('~');
            RackNo = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            Status = AllFields[3];
            RecQty = AllFields[4];
            IssueId = AllFields[5];
            GSM_N = AllFields[6];
            var fileIndex = "";
            if (RecQty != "" && RecQty != "0" && typeof RecQty !== "undefined") {
                var Billable = $("#ChkBillable").prop("checked");

                if ($("#TxtFileIndex-" + CurrRow).val() != "0")
                    fileIndex = $("#LblFileProcess-" + CurrRow).text() + $("#TxtFileIndex-" + CurrRow).val();

                GridJdata[Arrindex] = {

                    "Fabric": $('#GrdReceving').jqGrid('getCell', CurrRow, 'FabricId')
                    , "Print": $('#GrdReceving').jqGrid('getCell', CurrRow, 'PrintId')
                    , "Colour": $('#GrdReceving').jqGrid('getCell', CurrRow, 'ColourID')
                    , "Quality": $('#GrdReceving').jqGrid('getCell', CurrRow, 'QualityId')
                    , "Process": $('#GrdReceving').jqGrid('getCell', CurrRow, 'Process')
                    , "Rate": $("#TxtRate-" + CurrRow).val() //$('#GrdReceving').jqGrid('getCell', CurrRow, 'Rate')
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
                    , "MainIssuedId": $('#GrdReceving').jqGrid('getCell', CurrRow, 'MainIssuedId')
                    , "GSM_N": GSM_N
                    , "Fileindex": fileIndex
                    , "MainIssue": IssueId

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
function BindAlreadyExistsrecord(CurrRow) {

    var FabricId = $('#GrdReceving').jqGrid('getCell', CurrRow, 'FabricId')
    var PrintId = $('#GrdReceving').jqGrid('getCell', CurrRow, 'PrintId')
    var ColourID = $('#GrdReceving').jqGrid('getCell', CurrRow, 'ColourID')
    var QualityId = $('#GrdReceving').jqGrid('getCell', CurrRow, 'QualityId')

    var LoginCompcode = $("#HCompcode").val();

    $('#GrdAlreadyReceving').jqGrid('GridUnload')
    $("#GrdAlreadyReceving").jqGrid({
        url: URL + "/GetAlreadyGRNData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Fabric: FabricId, Print: PrintId, Colour: ColourID, Quality: QualityId, CompCode: LoginCompcode },
        colNames: ['RackNO', 'BinNO', 'Qty'],
        colModel: [
                    { name: 'Rack', index: 'Rack', align: 'left', width: 100 },
                    { name: 'BinNO', index: 'BinNO', align: 'left', width: 100 },
                    { name: 'Recvd_qty', index: 'Recvd_qty', align: 'right', width: 60 },


        ],
        pager: '#GrdAlreadyRecevingpaging',
        height: 300,
        width: 260,
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        loadComplete: function () {
            var Count = $("#GrdAlreadyReceving").getGridParam("reccount");
            if (Count > 0)
                OpenAlreadyexistPopup();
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
    window.open("http://192.168.41.4:99//CS.aspx?GRNNo=" + GRnNo + "&Compcode=" + Compcode + "&type=0&MatType=F", "_blank", "toolbar=yes,scrollbars=yes,resizable=yes,top=100,left=100,width=500,height=400");
}
function OpenBarCodePrintSketch() {

    var GRnNo = $("#LblGRNNo").text();
    var Compcode = $("#HCompcode").val();
    window.open("http://192.168.41.4:99//CS.aspx?GRNNo=" + GRnNo + "&Compcode=" + Compcode + "&type=1&MatType=F", "_blank", "toolbar=yes,scrollbars=yes,resizable=yes,top=100,left=100,width=500,height=400");
}
function OpenImage(Image) {

    window.open("../../../../TandAapproval/MaterialImage.aspx?ImgID=" + Image + "");
}
function ValidateRecQty(Ctrl, TotalQty, CuurRowId) {

    if (parseFloat($(Ctrl).val()) > parseFloat(TotalQty)) {
        alert("Receive Qty can`t be greater than Total Qty.")
        $(Ctrl).val(TotalQty);
        //   return false;
    }
    else
        $("#GrdReceving").jqGrid('setCell', CuurRowId, 'TotrecBinWise', $(Ctrl).val());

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

    var FabricId = $('#GrdReceving').jqGrid('getCell', id, 'FabricId')
    var PrintId = $('#GrdReceving').jqGrid('getCell', id, 'PrintId')
    var ColourID = $('#GrdReceving').jqGrid('getCell', id, 'ColourID')
    var QualityId = $('#GrdReceving').jqGrid('getCell', id, 'QualityId')
    var Key_Number = $('#GrdReceving').jqGrid('getCell', id, 'FromKeyNumber')
    var UOM = $('#GrdReceving').jqGrid('getCell', id, 'UOM')
    var Process = $('#GrdReceving').jqGrid('getCell', id, 'Process')
    var Style = $('#GrdReceving').jqGrid('getCell', id, 'Style')
    var LoginName = $("#HLoginName").val()

    var Import = $('#GrdReceving').jqGrid('getCell', id, 'import')

    var GrnNo = $("#LblGRNNo").text();

    $.ajax({
        url: "../ImageHanler.ashx?FabricId=" + FabricId + "&PrintId=" + PrintId + "&ColourID=" + ColourID + "&QualityId=" + QualityId + "&Key_Number=" + Key_Number + "&LoginName=" + LoginName
            + "&UOM=" + UOM + "&Process=" + Process + "&Style=" + Style + "&GrnNo=" + GrnNo + "&Import=" + Import,
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            if (result != "0") {
                alert("File Uploaded Successfully!");

                $('#lblimg-' + id).text("Image");
                $('#lblimg-' + id).click(function () {
                    OpenImage(result);
                });

            }
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
function UploadGENERAL(id) {
    var fileUpload = $("#Img" + id).get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);

    var FabricId = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'FabricId')
    var PrintId = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'PrintId')
    var ColourID = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'ColourID')
    var QualityId = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'QualityId')
    var Key_Number = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'FromKeyNumber')
    var UOM = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'UOM')
    var Process = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Process')
    var Style = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Style')
    var LoginName = $("#HLoginName").val()

    var Import = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Import')
    var GrnNo = $("#LblGRNNo").text();

    $.ajax({
        url: "../ImageHanler.ashx?FabricId=" + FabricId + "&PrintId=" + PrintId + "&ColourID=" + ColourID + "&QualityId=" + QualityId + "&Key_Number=" + Key_Number + "&LoginName=" + LoginName
            + "&UOM=" + UOM + "&Process=" + Process + "&Style=" + Style + "&Import=" + Import + "&GrnNo=" + GrnNo,
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            if (result != "0") {
                alert("File Uploaded Successfully!");

                $('#Img-' + id).text("Image");
                $('#Img-' + id).click(function () {
                    OpenImage(result);
                });

            }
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
    recRow += '<input type="text" id="TxtGSM' + rowCount + '" style="width:50px;text-align:right"/>';
    recRow += '</td>';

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
    var GSM_N = "";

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
        AppendRowOnRackBin(1, '', '', '', '', '', 0, 0);
    var TotBaleQty = 0;
    for (var j = 1; j < ReckBin.length; j++) {

        var AllFields = ReckBin[j - 1].split('~');
        RackNo = AllFields[0];
        BinNo = AllFields[1];
        BaleNo = AllFields[2];
        Status = AllFields[3];
        RecQty = AllFields[4];
        IssueId = AllFields[5];
        GSM_N = AllFields[6];
        TotBaleQty += parseFloat(RecQty);
        AppendRowOnRackBin(j, RackNo, BinNo, BaleNo, Status, RecQty, IssueId, GSM_N);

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
function AppendRowOnRackBin(Row_Id, Rack, Bin, BaleNo, Status, Qty, IssueId, GSM_N) {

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
    recRow += '<input type="text" id="TxtGSM' + Row_Id + '" style="width:50px;text-align:right"></input>';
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
            if (IssueIdss != 0) {
                $("#DDLPRackNo" + j).prop("disabled", true);
                $("#DDLpBinno" + j).prop("disabled", true);
                $("#TxtBaleNo" + j).prop("disabled", true);
                $("#DDLPStatus" + j).prop("disabled", true);
                $("#txtpRecQty" + j).prop("disabled", true);
                $("#LblConvQty" + j).prop("disabled", true);
            } else {
                $("#DDLPRackNo" + j).prop("disabled", false);
                $("#DDLpBinno" + j).prop("disabled", false);
                $("#TxtBaleNo" + j).prop("disabled", false);
                $("#DDLPStatus" + j).prop("disabled", false);
                $("#txtpRecQty" + j).prop("disabled", false);
                $("#LblConvQty" + j).prop("disabled", false);
            }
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
        $("#TxtGSM" + Row_Id).val(GSM_N);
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
    var GRNTYpe = $("#GRNTYpe").val()
    var YARNType = $("#HYARNType").val();

    // var CompCode = $("#HCompcode").val();
    $('#GoodsReceiving').jqGrid('GridUnload')
    $("#GoodsReceiving").jqGrid({
        url: URL + "/EditReceive",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },//<input type="checkbox" id="cboxAll" onclick="checkBox(event,this)" style="padding-right:20px" />
        postData: { Compcode: CompCode, Fdate: txtfdate, Tdate: txttdate, GRn_NO: DDlGrnno, GRNType: GRNTYpe, YARNType: YARNType },
        colNames: ['', 'GRN NO', 'Fabric', 'Print', 'Colour', 'Quality'
            , 'Challan No', 'Challan Date', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: '20', align: 'center', resizable: false, edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false },
                    { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 100 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'PrintName', index: 'PrintName', align: 'left', width: 60 },
                    { name: 'ColourName', index: 'ColourName', align: 'left', width: 60 },
                    { name: 'Quality', index: 'Quality', align: 'left', width: 80 },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60 },
                    { name: 'Challandt', index: 'Challandt', align: 'left', width: 60 },
                    { name: 'FabricID', index: 'FabricID', hidden: true },
                    { name: 'Print', index: 'Print', hidden: true },
                    { name: 'Colour', index: 'Colour', hidden: true },
                    { name: 'qualityID', index: 'qualityID', hidden: true },
                    { name: 'CompCode', index: 'CompCode', hidden: true },
                    //
                    { name: 'StyleID', index: 'StyleID', hidden: true },
                    { name: 'STYLENO', index: 'STYLENO', hidden: true },
                    { name: 'BuyerID', index: 'BuyerID', hidden: true },
                    { name: 'BuyerName', index: 'BuyerName', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', hidden: true },
                    { name: 'Recvd_qty', index: 'Recvd_qty', hidden: true },
                    { name: 'billable', index: 'billable', hidden: true },
                    { name: 'Grn_dt', index: 'Grn_dt', hidden: true },
                    { name: 'Process', index: 'Process', hidden: true },
                    { name: 'uom', index: 'uom', hidden: true },
                    { name: 'Import', index: 'Import', hidden: true },
                    { name: 'UNITS', index: 'UNITS', hidden: true },
                    { name: 'Vendor', index: 'Vendor', hidden: true },
                    { name: 'grn_id', index: 'grn_id', hidden: true },
                    { name: 'rate', index: 'rate', hidden: true },
                    { name: 'Width', index: 'Width', hidden: true },


        ],
        pager: '#GrdRecevingpaging',
        height: 280,
        width: 750,
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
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
    var GRNTYpe = $("#GRNTYpe").val()
    var CompCode = $("#HCompcode").val();
    var txtfdate = $("#txtfdate").val();
    var txttdate = $("#txttdate").val();
    var YARNType = $("#HYARNType").val();

    $('#DDlGrnno').find('option').remove();
    $('#DDlGrnno').trigger("chosen:updated");
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGRNNO",

        contentType: "application/json; charset=utf-8",
        data: {
            CompCode: JSON.stringify(CompCode), Fdate: JSON.stringify(txtfdate), Tdate: JSON.stringify(txttdate), GRNTYpe: JSON.stringify(GRNTYpe), YARNType: JSON.stringify(YARNType)
        },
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
            var FabricID = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'FabricID')
            var Print = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Print')
            var Colour = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Colour')
            var quality = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'qualityID')
            var Grnno = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Grn_no')
            AllChallanno += Challanno + ',';
        }
        $("#HAllChallano").val(AllChallanno)
        $("#HFabricID").val(FabricID)
        $("#HPrint").val(Print)
        $("#HColour").val(Colour)
        $("#Hquality").val(quality)
        $("#txtRefNO").val(AllChallanno);
        $("#LblGRNNo").text(Grnno)

    }
    BindEditGrid(Grnno);
    $("#HCheckAdaEdi").val(0);
}
function EditableRebind() {

    var SelChallanCompcode = $("#HCompcode").val();
    var AllChallanno = $("#HAllChallano").val()
    var FabricID = $("#HFabricID").val();
    var Print = $("#HPrint").val();
    var Colour = $("#HColour").val();
    var quality = $("#Hquality").val();
    var GRN_No = $("#LblGRNNo").text();
    $.ajax(
    {
        type: "GET",
        url: URL + "/REBindAllField",

        contentType: "application/json; charset=utf-8",
        data: {
            Challanno: JSON.stringify(AllChallanno), ChallanCompcode: JSON.stringify(SelChallanCompcode)
            , FabricID: JSON.stringify(FabricID), Print: JSON.stringify(Print), Color: JSON.stringify(Colour), Quality: JSON.stringify(quality), Grn_No: JSON.stringify(GRN_No)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                var DDLVendor = this.DDLVendorCompCode;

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
        colNames: ['Style', 'Fabric', 'Print', 'Colour', 'Quality', 'Process', 'Index', 'Challan No', 'Challan Date', 'Rate', 'Unit', 'Qty', 'Rec. Qty', 'Con. Unit', 'BreakUp', '', '', '', '', '', '', '', '', '', '', '', 'Conv Qty', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 90 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'FileIndex', index: 'FileIndex', align: 'right', width: 60, formatter: TxtFileIndex },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 25, formatter: TxtRateRec },
                    { name: 'UNITS', index: 'UNITS', align: 'left', width: 30 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40 },
                    { name: 'Qty_recvd', index: 'Qty_recvd', align: 'right', width: 60, formatter: TxtQtyRec },
                    { name: 'DDLConvUnit', index: 'Qty_recvd', align: 'right', width: 40, formatter: DDLConvUnit },
                    { name: 'IssueId', index: 'IssueId', align: 'right', width: 60, hidden: true },
                    { name: 'FabricId', index: 'FabricId', align: 'right', width: 60, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'right', width: 60, hidden: true },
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
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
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

}
function ConvertMeasurementValue(Ctrl, Row_Id) {
    var UNITS = $("#GrdReceving").jqGrid('getCell', Row_Id, 'UNITS');
    var SelUnit = $("#DDLConvunit-" + Row_Id).find("Option:selected").text();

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
////Sushant Kumar Nayak
function BindGBuyer() {
    var DDLGStyle = $("#HtxtGenStyle").val(); //$("#DDLGStyle").find('option:selected').val();
    $('#DDBuyer').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGBuyer",

        contentType: "application/json; charset=utf-8",
        data: { StyleID: JSON.stringify(DDLGStyle) },
        dataType: "json",
        async: false,
        success: function (response) {
            var GBuyerID = "";
            $('#DDBuyer').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));

            $.each(response.d, function () {
                GBuyerID = this.BuyerID
                $('#DDBuyer').append($("<option></option>").attr("value", this.BuyerID).text(this.BuyerName));

            });
            $("#DDBuyer").val(GBuyerID).attr('selected', 'selected')

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGStyle() {
    // var JDDBuyer = "0";//$("#DDBuyer").find('option:selected').val();
    //  $('#DDLGStyle').find('option').remove();
    var Genbuyer = $("#DDBuyer").find('option:selected').val();
    var GenStyle = $("#txtGenStyle").val();
    $('#DDLStyle').find('a').remove();
    $('#DDLStyle').find('#DivGStyle').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGStyle",

        contentType: "application/json; charset=utf-8",
        data: { GenStyle: JSON.stringify(GenStyle), Genbuyer: JSON.stringify(Genbuyer) },
        dataType: "json",
        async: false,
        success: function (response) {
            //  $('#DDLGStyle').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            var id = 0
            $.each(response.d, function () {
                //      $('#DDLGStyle').append($("<option></option>").attr("value", this.StyleID).text(this.StyleNo));
                id++
                $('#DDLStyle').append($("<div  id='DivGStyle' onclick='lblStyleClick(" + id + ")' class='lblStyleDiv' style='width: 131px;'><a class='AGStyle'  id='AGlStyle" + id + "'  title=" + this.StyleID + " >" + this.StyleNo + "</div></a>"));


            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGKeynumber() {
    var JStyleNo = $("#txtGenStyle").val();//$("#DDLGStyle").find('option:selected').text();
    var JDDLGStyle = $("#HtxtGenStyle").val(); //$("#DDLGStyle").find('option:selected').val();
    $('#DDLGKeyNumber').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGKeynumber",

        contentType: "application/json; charset=utf-8",
        data: { StyleNo: JSON.stringify(JStyleNo), StyleId: JSON.stringify(JDDLGStyle) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGKeyNumber').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGKeyNumber').append($("<option></option>").attr("value", this.KeyNumber).text(this.KeyNumber));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGFabric() {

    $('#DDLGFabric').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGFabric",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGFabric').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGFabric').append($("<option></option>").attr("value", this.Id).text(this.Fabric));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGPrint() {

    $('#DDLGPrint').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGPrint",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGPrint').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGPrint').append($("<option></option>").attr("value", this.Id).text(this.Print));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGColour() {
    var GenColour = $("#txtGenColour").val();
    // $('#DDLGColour').find('option').remove();
    $('#DDLGRNno').find('a').remove();
    $('#DDLGRNno').find('#DivGColour').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGColour",

        contentType: "application/json; charset=utf-8",
        data: { SearchAble: JSON.stringify(GenColour) },
        dataType: "json",
        async: false,
        success: function (response) {
            var id = 0
            // $('#DDLGColour').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                id++
                //  $('#DDLGColour').append($("<option></option>").attr("value", this.Id).text(this.Colour));
                //  $('#DDLGRNno').append($("<label class='lblDiv' id='lblGlColour" + id + "' onclick='lblClick(" + id + ")' title=" + this.Id + ">" + this.Colour + "</label><br id='RBRNNO'</br>"));
                $('#DDLGRNno').append($("<div  id='DivGColour' onclick='lblClick(" + id + ")' class='lblDiv' style='width: 131px;'><a class='AGClour'  id='AGlColour" + id + "'  title=" + this.Id + " >" + this.Colour + "</div></a>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function DDLGQuality() {

    var GQuality = $("#DDLGFabric").find('option:selected').val();
    $('#DDLGQuality').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGQuality",
        contentType: "application/json; charset=utf-8",
        data: { Fabric: JSON.stringify(GQuality) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGQuality').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGQuality').append($("<option></option>").attr("value", this.Id).text(this.Quality));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGProcess() {

    $('#DDLProcess').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGProcess",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLProcess').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLProcess').append($("<option></option>").attr("value", this.Id).text(this.Process));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGUnits() {

    $('#DDLGUom').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGUnits",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGUom').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLGUom').append($("<option></option>").attr("value", this.Id).text(this.UNITS));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGWidth() {
    var JFabric = $("#DDLGFabric").find('option:selected').val();
    var JQuality = $("#DDLGQuality").find('option:selected').val();
    $('#DDLGWidth').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGWidth",

        contentType: "application/json; charset=utf-8",
        data: { Fabric: JSON.stringify(JFabric), Quality: JSON.stringify(JQuality) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLGWidth').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $('#DDLGWidth').append($("<option></option>").attr("value", "0").text("0"));
            $.each(response.d, function () {
                $('#DDLGWidth').append($("<option></option>").attr("value", this.width).text(this.width));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGeneralGrid() {

    $('#GrdRecevingGeneral').jqGrid('GridUnload')
    $("#GrdRecevingGeneral").jqGrid({
        datatype: "local",
        height: 250,
        colNames: ['Style', 'Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Process', 'Index', 'Rate', 'Unit', 'Qty', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'FileIndex', index: 'FileIndex', align: 'right', width: 60, formatter: TxtFileIndex },
                    { name: 'Rate', index: 'Rate', align: 'center', width: 40, formatter: TxtIssueQty },
                    { name: 'UNITS', index: 'UNITS', align: 'center', width: 30 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40, formatter: TxtIssueQtyD },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 40, hidden: true },
                    { name: 'LinkToBreakup', index: 'LinkToBreakup', align: 'right', width: 40, formatter: LinkToBreakupGeneral },

                    { name: 'EditButton', index: 'EditButton', align: 'center', width: 30, formatter: EditButton },
                    { name: 'FabricId', index: 'FabricId', align: 'right', width: 60, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'right', width: 60, hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 60, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 60, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 60, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'right', width: 60, hidden: true },
                    { name: 'Import', index: 'Import', align: 'right', width: 60, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 60, hidden: true },
                    { name: 'GRNId', index: 'GRNId', align: 'right', width: 60, hidden: true },
                    { name: 'FromKeyNumber', index: 'FromKeyNumber', align: 'right', width: 60, hidden: true },
                    { name: 'FromStyle', index: 'FromStyle', align: 'right', width: 60, hidden: true },
                    { name: 'FromBuyer', index: 'FromBuyer', align: 'right', width: 60, hidden: true },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'Processvalue', index: 'Processvalue', align: 'left', width: 60, hidden: true },
                    { name: 'ImageId', index: 'ImageId', align: 'right', width: 40, formatter: AttachimgeGENERAL },
        ],
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 40,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
        },
    });

}
function TxtIssueQty(cellvalue, options, rowObject) {

    return '<input type="text" id="TxtIssueRate-' + options.rowId + '" style="width:40px"  class="SmalltextBox" onblur="Validtion(' + options.rowId + ')"  onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakup(' + options.rowId + ');" value="' + cellvalue + '"> </input> ';


}
function Validtion(id) {
    //var TxtRate = $("#TxtIssueRate-" + id + "").val();
    //if (TxtRate > 100) {
    //    alert("Please Enter value less then 100")
    //    $("#TxtIssueRate-" + id + "").val(0);
    //}
}
function TxtIssueQtyD(cellvalue, options, rowObject) {

    return '<input type="text" id="TxtIssueQtyD-' + options.rowId + '" style="width:40px"  class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onblur="OpenrackBinBreakup(' + options.rowId + ');" value="' + cellvalue + '"> </input> ';


}
function EditButton(cellvalue, options, rowObject) {
    return '<img src="../../../../images/Edit1.png"  style="width:24px;height:24px" id="ImgEdit' + options.rowId + '" onclick="Edit(' + options.rowId + ')" />';
}
function GetSet() {
    var GridJdata = new Array();
    var Arrindex = 0;
    var DDLGPrint = '';
    var DDLGQuality = '';
    var DDLProcess = '';
    var DDLGUom = '';

    DDLGPrint = $("#DDLGPrint").find('option:selected').text()
    if (DDLGPrint.trim() == '-Select-') {
        DDLGPrint = '';
    } else {
        DDLGPrint = $("#DDLGPrint").find('option:selected').text()
    }
    DDLGQuality = $("#DDLGQuality").find('option:selected').text()
    if (DDLGQuality.trim() == '-Select-') {
        DDLGQuality = '';
    } else {
        DDLGQuality = $("#DDLGQuality").find('option:selected').text()
    }
    DDLProcess = $("#DDLProcess").find('option:selected').text()
    if (DDLProcess.trim() == '-Select-') {
        DDLProcess = '';
    } else {
        DDLProcess = $("#DDLProcess").find('option:selected').text()
    }
    DDLGUom = $("#DDLGUom").find('option:selected').text()
    if (DDLGUom.trim() == '-Select-') {
        DDLGUom = '';
    } else {
        DDLGUom = $("#DDLGUom").find('option:selected').text()
    }

    var FileIndex = $("#HGenProcessIndex").val();


    //  $("#txtGenStyle").val(StyleNo.trim());
    // $("#HtxtGenStyle").val(Styleid);

    GridJdata[Arrindex] = {
        STYLENO: $("#txtGenStyle").val()//$("#DDLGStyle").find('option:selected').text()
            , Fabric: $("#DDLGFabric").find('option:selected').text()
            , Print: DDLGPrint//$("#DDLGPrint").find('option:selected').text()
            , Colour: $("#txtGenColour").val()
            , QUALITY: DDLGQuality //$("#DDLGQuality").find('option:selected').text()
            , Process: DDLProcess//$("#DDLProcess").find('option:selected').text()
            , Challanno: $("#DDLGStyle").find('option:selected').val()
            , ChallanDate: $("#DDLGStyle").find('option:selected').val()
            , Rate: 0
            , UNITS: DDLGUom//$("#DDLGUom").find('option:selected').text()
            , Total_qty: 0
            , Qty_recvd: 0
            , DDLConvUnit: $("#DDLGStyle").find('option:selected').val()
            , IssueId: 0
            , FabricId: $("#DDLGFabric").find('option:selected').val()
            , PrintId: $("#DDLGPrint").find('option:selected').val()
            , ColourID: $("#HtxtGenColour").val() //$("#DDLGColour").find('option:selected').val()
            , QualityId: $("#DDLGQuality").find('option:selected').val()
            , Key_Number: $("#DDLGKeyNumber").find('option:selected').val()
            , Style: $("#HtxtGenStyle").val()//$("#DDLGStyle").find('option:selected').val()
            , Buyer: $("#DDBuyer").find('option:selected').val()
            , Width: $("#DDLGWidth").find('option:selected').val()
            , Vendor: 0
            , Import: $("#DDLGImported").find('option:selected').val()
            , UOM: $("#DDLGUom").find('option:selected').val()
            , Processvalue: $("#DDLProcess").find('option:selected').val()
            , FileIndex: FileIndex
            , HAllRackBin: ""
            , LinkToBreakup: "Breakup"
            , ImageId: 0
    }
    Arrindex += 1;
    return GridJdata;
}
function GetGeneralValue() {
    var Billable = "";
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdRecevingGeneral").getDataIDs();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;

        var Qty = $("#TxtIssueQtyD-" + CurrRow).val()
        if (Qty == "0" || Qty == "") {
            alert('Please Enter Quantity')
            return;
        }
        var Rate = $("#TxtIssueRate-" + CurrRow).val()
        if (Rate == "0" || Rate == "") {
            alert('Please Enter Rate')
            return;
        }

        var RecQty = 0;
        var RackNo = 0;
        var BinNo = 0;
        var BaleNo = 0;
        var Status = "";
        var GSM_N = "";

        var CurrRow = j + 1;
        var RowWiseReackBin = $("#GrdRecevingGeneral").jqGrid('getCell', CurrRow, 'HAllRackBin');
        var ReckBin = RowWiseReackBin.split('@');
        for (var i = 0; i < ReckBin.length; i++) {


            var AllFields = ReckBin[i].split('~');
            RackNo = AllFields[0];
            BinNo = AllFields[1];
            BaleNo = AllFields[2];
            Status = AllFields[3];
            RecQty = AllFields[4];
            IssueId = AllFields[5];
            GSM_N = AllFields[6];
            var fileIndex = "";
            if (RecQty != "" && RecQty != "0" && typeof RecQty !== "undefined" && IssueId == 0) {
                var Billable = $("#ChkBillable").prop("checked");

                if ($("#TxtFileIndex-" + CurrRow).val() != "0")
                    fileIndex = $("#LblFileProcess-" + CurrRow).text() + $("#TxtFileIndex-" + CurrRow).val();

                GridJdata[Arrindex] = {

                    "Fabric": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'FabricId')
                    , "Print": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'PrintId')
                    , "Colour": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'ColourID')
                    , "Quality": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'QualityId')
                    , "Process": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Process')
                    , "Rate": $("#TxtIssueRate-" + CurrRow).val()
                    , "Qty": $("#TxtIssueQtyD-" + CurrRow).val()
                    //      , "RecQty": $("#TxtIssueQtyD-" + CurrRow).val()
                    , "RecQty": RecQty
                    , "RackNo": RackNo
                    , "BinNo": BinNo
                    , "BaleNo": BaleNo
                    , "Type": $("#DDLType").find("option:selected").text()
                    , "Status": Status //$("#DDLStatus").find('option:selected').text()
                    , "Sample": $("#DDLSample").find("option:selected").text()
                    , "RecAgainst": $("#DDLRecAgainst").find("option:selected").text()
                    , "GRNNO": $("#LblGRNNo").text()
                    , "Billable": $("#ChkBillable").prop('checked') == true
                    , "GRNDate": $("#TxtGRNDate").val()
                    , "Vendor": $("#DDLVendor").find("option:selected").val()
                    , "ChallanNo": $('#TxtChallanNo').val()
                    , "ChallanDate": $('#TxtChallanDate').val()
                    , "GateEntryNo": $('#txtGateNo').val()
                    , "GateEntryDate": $('#txtGateDate').val()
                    , "IssueId": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'IssueId')
                    , "Key_Number": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Key_Number')
                    , "Style": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Style')
                    , "Buyer": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Buyer')
                    , "LoginName": $("#HLoginName").val()
                    , "CompName": $("#HCompname").val()
                    , "IPAddress": $("#HIPAddress").val()
                    , "Import": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Import')
                    , "UOM": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'UOM')
                    , "CompCode": $("#HCompcode").val()
                    , "CompID": $("#HComPID").val()
                    , "Width": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'Width')
                    , "GrnID": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'GRNId')
                    , "FromKeyNumber": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'FromKeyNumber')
                    , "FromStyle": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'FromStyle')
                    , "FromBuyer": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'FromBuyer')
                    , "MainIssuedId": $('#GrdRecevingGeneral').jqGrid('getCell', CurrRow, 'MainIssuedId')
                    , "GSM_N": 0
                    , "FileIndex": $("#LblFileProcess-" + CurrRow).text() + $("#TxtFileIndex-" + CurrRow).val()

                }
                Arrindex += 1;
            }

        }
    }
    return GridJdata;
}
function SaveGeneralGRN() {

    var GridJdataG = GetGeneralValue();

    var SelVendor = $("#DDLVendor").find("Option:selected").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SavedGeneralGRn",
        data: "{GridJdata:" + JSON.stringify(GridJdataG) + ",EditAdd:" + JSON.stringify($("#HCheckAdaEdi").val()) + ",GRNNo:" + JSON.stringify($("#LblGRNNo").text())
            + ",CompCode:" + JSON.stringify($("#HCompcode").val()) + ",VendorCompCode:" + JSON.stringify(SelVendor) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert("Record saved Sucessfully !");
                OpenBarCodePrint();
            }
            else {
                alert("Some Error occur !");
            }
        }
    });
}
function SearchGenColour() {
    $('#DivGColour').slideDown('fast');
    BindGColour();
}
function SearchGenStyle() {
    $('#DivGStyle').slideDown('fast');
    BindGStyle();
}
function lblClick(id) {
    var Colour = $("#AGlColour" + id).text();
    var Colourid = $("#AGlColour" + id).attr('title')
    $("#txtGenColour").val(Colour);
    $("#HtxtGenColour").val(Colourid);
    $('#DivGColour').slideUp('fast');
}
function GetSetEdit() {
    var GridJdata = new Array();
    var Arrindex = 0;
    var idDetails = jQuery("#GoodsReceiving").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var Checked = $("#ckb" + CurrRow).prop('checked') == true
        if (Checked == true) {
            GridJdata[Arrindex] = {
                STYLENO: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'STYLENO')
                    , Fabric: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Fabric')
                    , Print: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'PrintName')
                    , Colour: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'ColourName')
                    , QUALITY: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Quality')
                    , Process: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Process')
                    , Challanno: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Challanno')
                    , ChallanDate: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Challandt')
                    , Rate: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'rate')
                    , UNITS: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'UNITS')
                    , Total_qty: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Recvd_qty')
                    , Qty_recvd: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Recvd_qty')
                    , DDLConvUnit: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Width')
                    , IssueId: 0
                    , FabricId: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'FabricID')
                    , PrintId: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Print')
                    , ColourID: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Colour')
                    , QualityId: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'qualityID')
                    , Key_Number: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Key_Number')
                    , Style: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'StyleID')
                    , Buyer: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'BuyerID')
                    , Width: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Width')
                    , Vendor: 0
                    , Import: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Import')
                    , UOM: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'uom')
                    , GRNId: $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'grn_id')

            }
        }
        Arrindex += 1;
    }
    return GridJdata;
}
function GetaGeneralllchallno() {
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
            var Vendor = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Vendor')
            var Grnno = $('#GoodsReceiving').jqGrid('getCell', CurrRow, 'Grn_no')
        }
    }
    $("#LblGRNNo").text(Grnno);
    $("#TxtGRNDate").val(Grn_dt);
    $("#TxtChallanNo").val(Challanno);
    $("#TxtChallanDate").val(Challandt);
    $("#txtGateDate").val(Grn_dt);
    BindGeneralGridEdit(Grnno)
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


}
function BindGeneralGridEdit(Grnno) {

    var LoginCompcode = $("#HCompcode").val();

    $('#GrdRecevingGeneral').jqGrid('GridUnload')
    $("#GrdRecevingGeneral").jqGrid({
        url: URL + "/BindGeneralEDitGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { GRN_No: Grnno, Compcode: LoginCompcode },
        height: 250,
        colNames: ['Style', 'Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Process', 'Index', 'Rate', 'Unit', 'Qty', 'Rec. Qty', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                    { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
                    { name: 'Print', index: 'Print', align: 'left', width: 60 },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                    { name: 'QUALITY', index: 'QUALITY', align: 'left', width: 80 },
                    { name: 'Width', index: 'Width', align: 'right', width: 60, },
                    { name: 'Process', index: 'Process', align: 'left', width: 60 },
                    { name: 'FileIndex', index: 'FileIndex', align: 'right', width: 60, formatter: TxtFileIndex },
                    { name: 'Rate', index: 'Rate', align: 'center', width: 40, formatter: TxtIssueQty },
                    { name: 'UNITS', index: 'UNITS', align: 'center', width: 30 },
                    { name: 'Total_qty', index: 'Total_qty', align: 'right', width: 40, formatter: TxtIssueQtyD },
                    { name: 'FabricId', index: 'FabricId', align: 'right', width: 60, hidden: true },
                    { name: 'PrintId', index: 'PrintId', align: 'right', width: 60, hidden: true },
                    { name: 'ColourID', index: 'ColourID', align: 'right', width: 60, hidden: true },
                    { name: 'QualityId', index: 'QualityId', align: 'right', width: 60, hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'right', width: 60, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 60, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 60, hidden: true },
                    { name: 'Vendor', index: 'Vendor', align: 'right', width: 60, hidden: true },
                    { name: 'Import', index: 'Import', align: 'right', width: 60, hidden: true },
                    { name: 'UOM', index: 'UOM', align: 'right', width: 60, hidden: true },
                    { name: 'GRNId', index: 'GRNId', align: 'right', width: 60, hidden: true },
                    { name: 'FromKeyNumber', index: 'FromKeyNumber', align: 'right', width: 60, hidden: true },
                    { name: 'FromStyle', index: 'FromStyle', align: 'right', width: 60, hidden: true },
                    { name: 'FromBuyer', index: 'FromBuyer', align: 'right', width: 60, hidden: true },
                    { name: 'Challanno', index: 'Challanno', align: 'left', width: 60, hidden: true },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 60, hidden: true },
                    { name: 'HAllRackBin', index: 'HAllRackBin', align: 'right', width: 40, hidden: true },
                    { name: 'LinkToBreakup', index: 'LinkToBreakup', align: 'right', width: 40, formatter: LinkToBreakupGeneral },
                    { name: 'ImageId', index: 'ImageId', align: 'right', width: 40, formatter: AttachimgeGENERAL },
        ],
        height: 250,
        height: 350,
        width: 1050,
        rowNum: 40,
        rowList: [40, 80, 120, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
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
////25
function Edit(id) {
    $("#EditRow").val(id);
    $("#DivGeneral").dialog("open");

    var Buyer = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Buyer')
    $("#DDBuyer").val(Buyer).attr('selected', 'selected');
    //  BindGStyle();
    var Style = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Style')
    var STYLENO = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'STYLENO')
    // $("#DDLGStyle").val(Style).attr('selected', 'selected');
    $("#txtGenStyle").val(STYLENO);
    $("#HtxtGenStyle").val(Style);

    BindGKeynumber();
    var Key_Number = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Key_Number')
    $("#DDLGKeyNumber").val(Key_Number).attr('selected', 'selected');
    var Fabric = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'FabricId')
    $("#DDLGFabric").val(Fabric).attr('selected', 'selected');
    DDLGQuality();
    var Quality = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'QualityId')
    $("#DDLGQuality").val(Quality).attr('selected', 'selected');
    BindGWidth()
    var Width = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Width')
    $("#DDLGWidth").val(Width).attr('selected', 'selected');

    var Print = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'PrintId')
    $("#DDLGPrint").val(Print).attr('selected', 'selected');

    var Process = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Processvalue');
    $("#DDLProcess").val(Process).attr('selected', 'selected');
    var UNITS = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'UOM');
    $("#DDLGUom").val(UNITS).attr('selected', 'selected');

    var GColourt = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'ColourID')
    var GColourv = $('#GrdRecevingGeneral').jqGrid('getCell', id, 'Colour')

    var DDLGColour = $('.lblDiv').length
    for (var i = 0; i < DDLGColour; i++) {
        var id = i + 1;
        var Colourt = $("#AGlColour" + id).text();
        var Colourv = $("#AGlColour" + id).attr('title')
        if (GColourt == Colourv && Colourt.trim() == GColourv.trim()) {
            $("#txtGenColour").val(GColourv);
            $("#HtxtGenColour").val(GColourt);
        }

    }


}
function EditAgain() {


    var DDLGPrint = '';
    var DDLGQuality = '';
    var DDLProcess = '';
    var DDLGUom = '';

    DDLGPrint = $("#DDLGPrint").find('option:selected').text()
    if (DDLGPrint.trim() == '-Select-') {
        DDLGPrint = '';
    } else {
        DDLGPrint = $("#DDLGPrint").find('option:selected').text()
    }
    DDLGQuality = $("#DDLGQuality").find('option:selected').text()
    if (DDLGQuality.trim() == '-Select-') {
        DDLGQuality = '';
    } else {
        DDLGQuality = $("#DDLGQuality").find('option:selected').text()
    }
    DDLProcess = $("#DDLProcess").find('option:selected').text()
    if (DDLProcess.trim() == '-Select-') {
        DDLProcess = '';
    } else {
        DDLProcess = $("#DDLProcess").find('option:selected').text()
    }
    DDLGUom = $("#DDLGUom").find('option:selected').text()
    if (DDLGUom.trim() == '-Select-') {
        DDLGUom = '';
    } else {
        DDLGUom = $("#DDLGUom").find('option:selected').text()
    }



    var STYLENO = $("#txtGenStyle").val();//$("#DDLGStyle").find('option:selected').text()
    var Fabric = $("#DDLGFabric").find('option:selected').text()
    var Print = DDLGPrint
    var Colour = $("#txtGenColour").val()
    var QUALITY = DDLGQuality
    var Process = DDLProcess
    var Challanno = ""
    var ChallanDate = ""
    var Rate = 0
    var UNITS = DDLGUom
    var Total_qty = 0
    var Qty_recvd = 0
    var DDLConvUnit = $("#DDLGUom").find('option:selected').val()
    var IssueId = 0
    var FabricId = $("#DDLGFabric").find('option:selected').val()
    var PrintId = $("#DDLGPrint").find('option:selected').val()
    var ColourID = $("#HtxtGenColour").val() //$("#DDLGColour").find('option:selected').val()
    var QualityId = $("#DDLGQuality").find('option:selected').val()
    var Key_Number = $("#DDLGKeyNumber").find('option:selected').val()
    var Style = $("#HtxtGenStyle").val();// $("#DDLGStyle").find('option:selected').val()
    var Buyer = $("#DDBuyer").find('option:selected').val()
    var Width = $("#DDLGWidth").find('option:selected').val()
    var Vendor = 0
    var Import = $("#DDLGImported").find('option:selected').val()
    var UOM = $("#DDLGUom").find('option:selected').val()
    var idchek = $("#EditRow").val();
    var idDetails = jQuery("#GrdRecevingGeneral").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        if (CurrRow == idchek) {
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'STYLENO', STYLENO)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Fabric', Fabric)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Print', Print)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Colour', Colour)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'QUALITY', QUALITY)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Process', Process)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Challanno', Challanno)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'ChallanDate', ChallanDate)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Rate', Rate)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'UNITS', UNITS)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Total_qty', Total_qty)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Qty_recvd', Qty_recvd)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'DDLConvUnit', DDLConvUnit)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'FabricId', FabricId)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'PrintId', PrintId)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'ColourID', ColourID)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'QualityId', QualityId)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Key_Number', Key_Number)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Style', Style)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Buyer', Buyer)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Width', Width)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Vendor', Vendor)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'Import', Import)
            $('#GrdRecevingGeneral').jqGrid('setCell', CurrRow, 'UOM', UOM)
        }

    }
}
function lblStyleClick(id) {
    var StyleNo = $("#AGlStyle" + id).text();
    var Styleid = $("#AGlStyle" + id).attr('title');
    $("#txtGenStyle").val(StyleNo.trim());
    $("#HtxtGenStyle").val(Styleid);
    $('#DivGStyle').slideUp('fast');

    // BindGBuyer();
    BindGKeynumber();
}
function CheckFIleIndex(Findex, Process, RowNo) {

    Findex = Process + Findex;
    return $.ajax(
  {
      type: "GET",
      url: URL + "/CheckDuplicateIndex",
      contentType: "application/json; charset=utf-8",
      data: { FileIndex: JSON.stringify(Findex) },
      dataType: "json",
      async: false,
      success: function (response) {
          if (response.d >= 1) {
              alert("Index already exists!");
              $("#TxtFileIndex-" + RowNo).val('');
          }
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}

function GetFileIndexGen() {

    var Process = $("#DDLProcess").find('option:selected').text();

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

function LinkToBreakupGeneral(cellvalue, options, rowObject) {

    var Edit = $("#HCheckAdaEdi").val();
    if (Edit != 0)
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OPenRackbinPopupGeneral(this,' + options.rowId + ')"><label id="LblBreakUpQty-' + options.rowId + '">BreakUp</label></a>';
    else
        return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OPenRackbinPopupGeneral(this,' + options.rowId + ')"><label id="LblBreakUpQty-' + options.rowId + '">' + rowObject.Qty_to_be_issue.toFixed(3) + '</label></a>';
}

function OPenRackbinPopupGeneral(Ctrl, RowId) {

    // var OldRowId = $("#DialogAddMoreRackBin").data("CurrRowId");

    var UNITS = $('#GrdRecevingGeneral').jqGrid('getCell', RowId, 'UNITS');

    // var SelUnit = $("#DDLConvunit-" + RowId).find("Option:selected").text();
    var ConvRate = 1;

    //  if (UNITS != "YRD" && UNITS.trim().toUpperCase() != SelUnit.trim().toUpperCase())
    //    ConvRate = GetConvRate(UNITS, SelUnit);

    //var SelUnit = $("#DDLConvunit-" + RowId).find("Option:selected").text();
    $("#DialogAddMoreRackBin").data("CurrConvValue", ConvRate)

    $("#LblBaleQty").text(0);

    var RecQty = 0;
    var RackNo = 0;
    var BinNo = 0;
    var BaleNo = 0;
    var IssueId = 0;
    var Status = "";
    var CurrRow = RowId;
    var GSM_N = "";

    var RowWiseReackBin = $("#GrdRecevingGeneral").jqGrid('getCell', CurrRow, 'HAllRackBin');
    var ReckBin = RowWiseReackBin.split('@');

    if ($("#TxtIssueQtyD-" + CurrRow).val() == "0" || $("#TxtIssueQtyD-" + CurrRow).val() == "") {
        alert('Please Enter Qty !');
        return;
    }

    $("#LblTotalRecQty").text($("#TxtIssueQtyD-" + CurrRow).val());


    var BalQty = parseFloat($("#LblBreakUpQty-" + CurrRow).text()).toFixed(3);
    if (BalQty.trim().toUpperCase() != "BREAKUP" && BalQty.trim().toUpperCase() != "NAN") {
        $("#LblBaleQty").text(BalQty);
    }


    $('#TblRackBin').find("tr:gt(1)").remove();

    if (ReckBin.length == 1)
        AppendRowOnRackBin(1, '', '', '', '', '', 0, 0);
    var TotBaleQty = 0;
    for (var j = 1; j < ReckBin.length; j++) {

        var AllFields = ReckBin[j - 1].split('~');
        RackNo = AllFields[0];
        BinNo = AllFields[1];
        BaleNo = AllFields[2];
        Status = AllFields[3];
        RecQty = AllFields[4];
        IssueId = AllFields[5];
        GSM_N = AllFields[6];
        TotBaleQty += parseFloat(RecQty);
        AppendRowOnRackBin(j, RackNo, BinNo, BaleNo, Status, RecQty, IssueId, GSM_N);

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


