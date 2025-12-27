var URL = "IEManPowerEntry.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var Adnew = 0;
var DontRefresh = 0;

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
    });

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $('#txtdate').datepicker({
        dateFormat: 'dd-M-yy',
        onSelect: function (dateText) {
            BindMerchantCost();

            //BindManPowerDetails();
            //BindManPowerDetails2();
            //BindHeader(0);
        }
    }).datepicker("setDate", "0");

    $("#DDLSHifr").change(function () {
        BindMerchantCost();
        //BindManPowerDetails();
        //BindManPowerDetails2();
        //BindHeader(0);
    })

    $("#DDLUnit").change(function () {
        BindDept();
        BindMerchantCost();

        //BindManPowerDetails();
        //BindManPowerDetails2();
        //BindHeader(0);

    })

    $("#DDLDept").change(function () {
        BindMerchantCost();
        //BindManPowerDetails();
        //setTimeout(function () {
        //    BindManPowerDetails2();
        //    BindHeader(0);
        //    StyleProd("", 0);
        //}, 1000);
    });

    $("#BtnSaveMerchantCost").click(function () {

        var Edit = "", Add = "", FGetStyledeails = "";
        var GridJdata = new Array();
        var DDLDept = $("#DDLDept").find('option:selected').text();
        var idDetails = $("#gv_MerchantCost").getDataIDs();

        var Arrindex = 0;
        var lbllength = $(".Hspan").length;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;

            var StyleID = $('#gv_MerchantCost').jqGrid('getCell', CurrRow, 'StyleID');
            var keyNo = $('#gv_MerchantCost').jqGrid('getCell', CurrRow, 'keyNo');
            var DESCRIPTION = $('#gv_MerchantCost').jqGrid('getCell', CurrRow, 'DESCRIPTION');
            var MerchnatTargetCost = $("#txtMerchnatTargetCost-" + CurrRow).val();

            if (MerchnatTargetCost == "" || MerchnatTargetCost == "0") {
                alert("Target Cost Can't be Blank");
                return;
            }

            GridJdata[Arrindex] = {
                "style_id": StyleID
                , "Key_no": keyNo
                , "Description": DESCRIPTION
                , "TargetCost_Merch": MerchnatTargetCost
            }
            GridJdata[Arrindex]
            Arrindex += 1;
        }
        //return GridJdata;

        $.ajax({
            type: 'POST',
            url: URL + "/SaveMerchantTargetCost",
            data: "{Ieline_Style:" + JSON.stringify(GridJdata) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (r) {
                $('#DivMerchant').dialog("close");
                BindMerchantCost();

                //var ret = r.d
                //if (ret != 0) {
                //    alert("Save Successfully!");
                //    window.location.reload();
                //    $("#btnApproved").show();
                //    $("#btnApproved").val("Approved");
                //} else {
                //    alert("Error.......!")
                //}
            }
        });

    });

    $("#btnSaveLineSetting").click(function () {
         
        var Edit = "", Add = "", FGetStyledeails = "";
        var GridJdata = new Array();
        var DDLDept = $("#DDLDept").find('option:selected').text();
        var idDetails = $("#StyleProd").getDataIDs();

        var Arrindex = 0;
        var lbllength = $(".Hspan").length;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;

            //var StyleID = $('#StyleProd').jqGrid('getCell', CurrRow, 'StyleID');
            var EDP_NUMBER = $('#StyleProd').jqGrid('getCell', CurrRow, 'EDP_NUMBER');
            var Key_no = $('#StyleProd').jqGrid('getCell', CurrRow, 'keyNo');
            var LineID = $('#StyleProd').jqGrid('getCell', CurrRow, 'LineID');
            var StyleID = GetSelectedValue("DvStyle-" + CurrRow);
            GridJdata[Arrindex] = {

                "dt": $("#txtdate").val()
                , "compcd": $("#DDLUnit").find('option:selected').text()
                , "Shift": $("#DDLSHifr").find('option:selected').val()
                , "Key_no": Key_no
                , "Style": StyleID  
                , "Line_No": $("#dll_Line-" + CurrRow).find('option:selected').val() 
                , "EDP_NUMBER": EDP_NUMBER 
            }
            GridJdata[Arrindex]
            Arrindex += 1;
        }
        //return GridJdata;
        var Date = $("#txtdate").val();
        var DDLUnit = $("#DDLUnit").find('option:selected').text();
        var shift = $("#DDLSHifr").find('option:selected').val();

        $.ajax({
            type: 'POST',
            url: URL + "/SaveLineSetting",
            data: "{LineSetting:" + JSON.stringify(GridJdata) + ", Date: " + JSON.stringify(Date) + ", compcd:" + JSON.stringify(DDLUnit) + ", Shift: " + JSON.stringify(shift) +"}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (r) {
                //$('#DivIEdetails').dialog("close");
                alert("Record saved");
            }
        });

    });


    $("#BtnSavePlanEntry").click(function () {

        $("#BtnSavePlanEntry").hide();
        var Edit = "", Add = "", FGetStyledeails = "";
        var GridJdata = new Array();
        var DDLDept = $("#DDLDept").find('option:selected').text();
        var idDetails = $("#gv_PlanEntry").getDataIDs();

        var Arrindex = 0;
        var lbllength = $(".Hspan").length;
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;

            var styleid = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'style');
            var StyleNo = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'StyleNo');
            var Key_no = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'Key_no');
            var Desc = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'Desc');
            var OP = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'OP');
            var Line_No = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'Line_No');
            var hours = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'hours');
            var Eff = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'Eff');
            var Days = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'Days');
            var OldSMV = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'SAM');
            var ManualPlan = $('#gv_PlanEntry').jqGrid('getCell', CurrRow, 'ManualPlan');
            var PlanPCS = $("#txtPlanPCS-" + CurrRow).val();
            var SAM = $("#txtSAM-" + CurrRow).val();

            if (PlanPCS == "" || PlanPCS == "0") {
                alert("Plan PCS Can't be Blank");
                return;
            }

            if (OP == "" || OP == "0") {
                alert("OP Can't be Blank");
                return;
            }

            if (SAM == "" || SAM == "0") {
                alert("SAM Can't be Blank");
                return;
            }

            GridJdata[Arrindex] = {

                "dt": $("#txtdate").val()
                , "compcd": $("#DDLUnit").find('option:selected').text()
                , "Shift": $("#DDLSHifr").find('option:selected').val()
                , "Key_no": Key_no
                , "Style": styleid
                , "StyleNo": StyleNo
                , "Desc": Desc
                , "Line_No": Line_No
                , "OP": OP
                , "Wrk_Hr": hours
                , "Days": Days
                , "Eff": Eff
                , "PlanPCS": PlanPCS
                , "SAM": SAM
                , "OldSMV": OldSMV
                , "ManualPlan": ManualPlan
            }
            GridJdata[Arrindex]
            Arrindex += 1;
        }
        //return GridJdata;

        $.ajax({
            type: 'POST',
            url: URL + "/SaveManualPlan",
            data: "{Manual_Plan:" + JSON.stringify(GridJdata) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (r) {
                $('#DivPlanEntry').dialog("close");
                $("#BtnSavePlanEntry").show();
                Insert_CST_TempStyle(2);

            }
        });

    });
    $("#BtnSavePlanEntry").show();

    $("#btnAddLineSetting").click(function () {

        $("#btnSaveLineSetting").show();
        StyleProdLineSetting('', '');
        jQuery("#StyleProd").jqGrid('showCol', ["LineDll"]);

        $("#DivIEdetails").dialog({
            width: 1140,
            height: 400,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            title: "LINE SETTING",
            beforeClose: function () {

                var idDetails = $("#StyleProd").getDataIDs();


                // GetCalculatedData(Col);
                //   $('#DivIEdetails').dialog("option", "show", { effect: "explode", pieces: 20, duration: 600 }).dialog("close");

            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");


    });

    $("#btnProductionTRF").click(function () {
         
        var Date = $("#txtdate").val();
        var DDLUnit = $("#DDLUnit").find('option:selected').text();

        var pageURL = "/IE/Prod_StyleTransfer?CompCode=" + DDLUnit +"&Date=" + Date;
        var $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + pageURL + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: true,
                modal: true,
                height: 400,
                width: "700px",
                title: "Production Line Data Transfer"
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


    });

    $("#btnProduction").click(function () {

        var Date = $("#txtdate").val();
        var DDLUnit = $("#DDLUnit").find('option:selected').text();

        var pageURL = "/Production/Graph/Graph/SewingRec.aspx?ID=1&ChangeMasterPage=true&CompCode=" + DDLUnit;
        var $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + pageURL + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: true,
                modal: true,
                height: 600,
                width: "1100px",
                title: "Production Line Data Transfer"
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


    });

    ButtonReadyEvent();
});

function OnloadJsIEManPower(Compcode, UName, CompanyName, softUserName, CompID, ApprovePermission) {
    $("#HCompCode").val(Compcode);
    BindPremises();
    BindsHIFT();
    BindManPowerDetails2();
    BindManPowerDetails();
    $("#ApprovePermission").val(ApprovePermission);

    $('html, body').css({
        overflow: 'hidden',
        height: '100%'
    });
    // BindHeader();
}
//////// ALL DDL METHOD 
function BindsHIFT() {
    var HCompcode = $("#HCompCode").val();
    $('#DDLSHifr').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindShift",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(HCompcode) },
            dataType: "json",
            success: function (response) {
                // $('#DDLSHifr').append($("<option></option>").attr("value", 0).text('-Select-'));
                $.each(response.d, function () {
                    $('#DDLSHifr').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindPremises() {

    var HCompcode = $("#HCompCode").val();
    $('#DDLUnit').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPremises",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(HCompcode) },
            dataType: "json",
            success: function (response) {
                $('#DDLUnit').append($("<option></option>").attr("value", 0).text('-Select-'));
                $.each(response.d, function () {
                    $('#DDLUnit').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindDept() {

    var HCompcode = $("#HCompCode").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').val();
    $('#DDLDept').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDept",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(DDLUnit), unit_cd: JSON.stringify(DDLUnit) },
            dataType: "json",
            success: function (response) {
                $('#DDLDept').append($("<option></option>").attr("value", 0).text('-Select-'));
                $.each(response.d, function () {
                    $('#DDLDept').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).done(function () {

            // BindManPowerDetails()
            // BindManPowerDetails2();
            // BindHeader();
        })

}

function BindHeader(refresh) {

    var HCompcode = $("#HCompCode").val();
    var Htxtdate = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    var DDLSHifr = $("#DDLSHifr").find('option:selected').val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindHeader",
            contentType: "application/json; charset=utf-8",
            data: {
                Date: JSON.stringify(Htxtdate), shift: JSON.stringify(DDLSHifr), compCd: JSON.stringify(DDLUnit)
                , deptId: JSON.stringify(DDLDept), Refresh: JSON.stringify(refresh)
            },
            dataType: "json",
            success: function (response) {
                var Col = 1;
                var Head = "";

                var PTotalQty = 0;

                $.each(response.d, function () {
                    $("#HID").val(this.ID)
                    if (this.col1 != "") {
                        if (Head != this.col1) {
                            Head = this.col1;
                            $("#col" + Col).text(this.col1);

                            if (this.col5 != "") {
                                $(".Styletxtcol" + Col).val(this.col5);
                            }
                            $(".Qtytxtcol" + Col).val(this.col2);

                            if (this.col2 != "L/S" && this.col2 != "")
                                PTotalQty = PTotalQty + parseFloat(this.col2);

                            $("#HStyletxtcol" + Col).val(this.col10);

                            var ID = $('#IEManPower').jqGrid('getCell', 2, 'ID');
                            if (ID == "") {
                                var idDetails = $("#IEManPower").getDataIDs();
                                for (var j = 0; j < idDetails.length; j++) {
                                    var CurrRow = j + 1;
                                    var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');

                                    if (descrip2 == "QTY PRODUCED") {
                                        $("#txtcol" + Col + "-" + CurrRow).val(this.col2);
                                    }
                                    if (descrip2 == "SAM") {
                                        $("#txtcol" + Col + "-" + CurrRow).val(this.col3);
                                    }
                                    if (descrip2 == "TARGET EFF% GIVEN BY IE") {
                                        $("#txtcol" + Col + "-" + CurrRow).val(this.col4);
                                    }
                                    if (descrip2 == "STYLES" && this.col5 != "") {
                                        $("#txtcol" + Col + "-" + CurrRow).val(this.col5);

                                    }
                                }
                            }

                            Col += 1;
                        }

                        //TOTALPROD(Col, this.col2, this.col3, this.col4, this.col5, 0, this.col6, this.col7, this.col8, this.col9)
                        //  var ID = $('#IEManPower').jqGrid('getCell', 2, 'ID');
                        // if (ID == "")
                        //    TOTALPROD(Col, this.col2, this.col3, this.col4, this.col5, 0, this.col6, this.col7, this.col8);
                        //if (this.col2 != "Edit") {
                        //  TOTALPROD(Col, this.col2, this.col3, this.col4, this.col5, 0, this.col6, this.col7, this.col8)
                        //}

                    } else {
                        $("#IEManPower").jqGrid('hideCol', ["col" + Col + "", "col" + Col + ""]);
                        Col += 1;
                    }

                });

                var lbllength = $(".Hspan").length;
                for (var I = 0; I < lbllength; I++) {
                    var ID = I + 1;
                    var H = $("#col" + ID).text()
                    if ($("#col" + ID).text() == "") {
                        $("#IEManPower").jqGrid('hideCol', ["col" + ID + "", "col" + ID + ""]);
                    }
                    var idDetails = $("#IEManPower").getDataIDs();
                    for (var j = 0; j < idDetails.length; j++) {
                        var CurrRow = j + 1;
                        var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
                        if (descrip2 == "STYLES") {
                            $("#Htxtcol" + ID + "-" + CurrRow).val(H)
                        }

                        if (descrip2 == "QTY PRODUCED") {
                            $("#lblal-" + CurrRow).text(PTotalQty);
                        }

                    }
                }


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        })


}

//////// WORKING HRS
function TOTALPROD(Col, col2, col3, col4, col5, Edit, KeyNo, styleID, DESCRIPTION, Per) {
    var Detil = "", mcno = 0, ConCost = 0, ConAbleCost = 0, HProcess = "", targetCostmer = 0, Process = "", Item = "";
    if (col5 != "") {
        Detil += col5 + '~' + KeyNo + '~' + DESCRIPTION + '~' + Process + '~' + col2 + '~' + Per + '~' + mcno + '~' + ConCost + '~'
            + ConAbleCost + '~' + col3 + '~' + styleID + '~' + col5 + '~' + KeyNo + '~' + DESCRIPTION + '~' + HProcess + '~' + targetCostmer + '@';
    }
    return Detil;
    //if (Edit == "0") {
    //    var FianTotalProd = 0
    //    var idDetails = $("#IEManPower").getDataIDs();
    //    for (var j = 0; j < idDetails.length; j++) {
    //        var CurrRow = j + 1;
    //        var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
    //        if (descrip2 == "QTY PRODUCED") {
    //            $("#txtcol" + Col + "-" + CurrRow).val(col2)
    //        }
    //        if (descrip2 == "SAM") {
    //            $("#txtcol" + Col + "-" + CurrRow).val(col3)
    //        }
    //        if (descrip2 == "TARGET EFF% GIVEN BY IE") {
    //            $("#txtcol" + Col + "-" + CurrRow).val(col4)
    //        }
    //        if (descrip2 == "STYLES") {
    //            $("#txtcol" + Col + "-" + CurrRow).val(col5)
    //            $("#HStyleAddtxtcol" + Col + "-" + CurrRow).val(Detil)
    //        }
    //    }
    //}

    //else {

    //    var idDetails = $("#IEManPower").getDataIDs();
    //    var clww = 0;
    //    for (var j = 0; j < idDetails.length; j++) {
    //        var CurrRow = j + 1;
    //        var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
    //        if (descrip2 == "QTY PRODUCED") {

    //            var rcol1 = $("#txtcol1-" + CurrRow).val() == "" || $("#txtcol1-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol1-" + CurrRow).val()
    //            var rcol2 = $("#txtcol2-" + CurrRow).val() == "" || $("#txtcol2-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol2-" + CurrRow).val()
    //            var rcol3 = $("#txtcol3-" + CurrRow).val() == "" || $("#txtcol3-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol3-" + CurrRow).val()
    //            var rcol4 = $("#txtcol4-" + CurrRow).val() == "" || $("#txtcol4-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol4-" + CurrRow).val()
    //            var rcol5 = $("#txtcol5-" + CurrRow).val() == "" || $("#txtcol5-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol5-" + CurrRow).val()
    //            var rcol6 = $("#txtcol6-" + CurrRow).val() == "" || $("#txtcol6-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol6-" + CurrRow).val()
    //            var rcol7 = $("#txtcol7-" + CurrRow).val() == "" || $("#txtcol7-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol7-" + CurrRow).val()
    //            var rcol8 = $("#txtcol8-" + CurrRow).val() == "" || $("#txtcol8-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol8-" + CurrRow).val()
    //            var rcol9 = $("#txtcol9-" + CurrRow).val() == "" || $("#txtcol9-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol9-" + CurrRow).val()
    //            var rcol10 = $("#txtcol10-" + CurrRow).val() == "" || $("#txtcol10-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol10-" + CurrRow).val()
    //            var rcol11 = $("#txtcol11-" + CurrRow).val() == "" || $("#txtcol11-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol11-" + CurrRow).val()
    //            var rcol12 = $("#txtcol12-" + CurrRow).val() == "" || $("#txtcol12-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol12-" + CurrRow).val()
    //            var rcol13 = $("#txtcol13-" + CurrRow).val() == "" || $("#txtcol13-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol13-" + CurrRow).val()
    //            var rcol14 = $("#txtcol14-" + CurrRow).val() == "" || $("#txtcol14-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol14-" + CurrRow).val()
    //            var rcol15 = $("#txtcol15-" + CurrRow).val() == "" || $("#txtcol15-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol15-" + CurrRow).val()
    //            var rcol16 = $("#txtcol16-" + CurrRow).val() == "" || $("#txtcol16-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol16-" + CurrRow).val()
    //            var rcol17 = $("#txtcol17-" + CurrRow).val() == "" || $("#txtcol17-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol17-" + CurrRow).val()
    //            var rcol18 = $("#txtcol18-" + CurrRow).val() == "" || $("#txtcol18-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol18-" + CurrRow).val()
    //            var rcol19 = $("#txtcol19-" + CurrRow).val() == "" || $("#txtcol19-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol19-" + CurrRow).val()
    //            var rcol20 = $("#txtcol20-" + CurrRow).val() == "" || $("#txtcol10-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol20-" + CurrRow).val()
    //            var rcol21 = $("#txtcol21-" + CurrRow).val() == "" || $("#txtcol21-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol21-" + CurrRow).val()
    //            var rcol22 = $("#txtcol22-" + CurrRow).val() == "" || $("#txtcol22-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol22-" + CurrRow).val()
    //            var rcol23 = $("#txtcol23-" + CurrRow).val() == "" || $("#txtcol23-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol23-" + CurrRow).val()
    //            var rcol24 = $("#txtcol24-" + CurrRow).val() == "" || $("#txtcol24-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol24-" + CurrRow).val()
    //            var rcol25 = $("#txtcol25-" + CurrRow).val() == "" || $("#txtcol25-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol25-" + CurrRow).val()
    //            var rcol26 = $("#txtcol26-" + CurrRow).val() == "" || $("#txtcol26-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol26-" + CurrRow).val()
    //            var rcol27 = $("#txtcol27-" + CurrRow).val() == "" || $("#txtcol27-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol27-" + CurrRow).val()
    //            var rcol28 = $("#txtcol28-" + CurrRow).val() == "" || $("#txtcol28-" + CurrRow).val() == "L/S" ? "0" : $("#txtcol28-" + CurrRow).val()
    //            var FinalVal = parseFloat(rcol1) + parseFloat(rcol2) + parseFloat(rcol3) + parseFloat(rcol4) + parseFloat(rcol5) + parseFloat(rcol6) + parseFloat(rcol7)
    //            + parseFloat(rcol8) + parseFloat(rcol9) + parseFloat(rcol10) + parseFloat(rcol11) + parseFloat(rcol12) + parseFloat(rcol13) + parseFloat(rcol14) + parseFloat(rcol15)
    //            + parseFloat(rcol16) + parseFloat(rcol17) + parseFloat(rcol18) + parseFloat(rcol19) + parseFloat(rcol20) + parseFloat(rcol21) + parseFloat(rcol22) + parseFloat(rcol23)
    //            + parseFloat(rcol24) + parseFloat(rcol25) + parseFloat(rcol26) + parseFloat(rcol27) + parseFloat(rcol28)


    //        }
    //    }
    //    var idDetails = $("#IEManPower2").getDataIDs();
    //    for (var j = 0; j < idDetails.length; j++) {
    //        var CurrRow1 = j + 1;
    //        var descrip2 = $("#IEManPower2").jqGrid('getCell', CurrRow1, 'descrip2');
    //        if (descrip2 == "QTY PRODUCED") {
    //            $("#lblal-" + CurrRow1).text(FinalVal)
    //        }
    //    }


    //}
}

function BindManPowerDetails() {

    var HCompcode = $("#HCompCode").val();
    var Htxtdate = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    var DDLSHifr = $("#DDLSHifr").find('option:selected').val();

    $('#IEManPower').jqGrid('GridUnload')
    $("#IEManPower").jqGrid({
        url: URL + "/BindManPowerDetails",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Date: Htxtdate, shift: DDLSHifr, compCd: DDLUnit, deptId: DDLDept, GrdType: 1 },

        colNames: ['TYPE', 'DESIGNATION'
            , '<span class="Hspan" id="col1"></span><input type="hidden" id="HID" /> '
            , '<span id="col2" class="Hspan"></span>', '<span class="Hspan" id="col3"></span>', '<span class="Hspan" id="col4"></span>'
            , '<span class="Hspan" id="col5"></span>', '<span class="Hspan" id="col6"></span>', '<span class="Hspan" id="col7"></span>'
            , '<span class="Hspan" id="col8"></span>', '<span class="Hspan" id="col9"></span>', '<span class="Hspan" id="col10"></span>'
            , '<span class="Hspan" id="col11"></span>', '<span class="Hspan" id="col12"></span>', '<span class="Hspan" id="col13"></span>'
            , '<span class="Hspan" id="col14"></span>', '<span class="Hspan" id="col15"></span>', '<span class="Hspan" id="col16"></span>'
            , '<span class="Hspan" id="col17"></span>', '<span class="Hspan" id="col18"></span>', '<span class="Hspan" id="col19"></span>'
            , '<span class="Hspan" id="col20"></span>', '<span class="Hspan" id="col21"></span>', '<span class="Hspan" id="col22"></span>'
            , '<span class="Hspan" id="col23"></span>', '<span class="Hspan" id="col24"></span>', '<span class="Hspan" id="col25"></span>'
            , '<span class="Hspan" id="col26"></span>', '<span class="Hspan" id="col27"></span>', '<span class="Hspan" id="col28"></span>'
            , '<span class="Hspan" id="colID"></span>', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            {
                name: 'descrip1', index: 'descrip1', align: 'Left', width: 110, frozen: true, cellattr: function (rowId, tv, rawObject, cm, rdata) {
                    return 'id=\'descrip1' + rowId + "\'";
                },
            },
            {
                name: 'descrip2', index: 'descrip2', align: 'Left', width: 150, frozen: true
            },
            { name: 'col1', index: 'col1', align: 'right', width: 55, formatter: txtcol1, },
            { name: 'col2', index: 'col2', align: 'right', width: 55, formatter: txtcol2, },
            { name: 'col3', index: 'col3', align: 'right', width: 55, formatter: txtcol3, },
            { name: 'col4', index: 'col4', align: 'right', width: 55, formatter: txtcol4, },
            { name: 'col5', index: 'col5', align: 'right', width: 55, formatter: txtcol5, },
            { name: 'col6', index: 'col6', align: 'right', width: 55, formatter: txtcol6, },
            { name: 'col7', index: 'col7', align: 'right', width: 55, formatter: txtcol7, },
            { name: 'col8', index: 'col8', align: 'right', width: 55, formatter: txtcol8, },
            { name: 'col9', index: 'col9', align: 'right', width: 55, formatter: txtcol9, },
            { name: 'col10', index: 'col10', align: 'right', width: 55, formatter: txtcol10, },
            { name: 'col11', index: 'col11', align: 'right', width: 55, formatter: txtcol11, },
            { name: 'col12', index: 'col12', align: 'right', width: 55, formatter: txtcol12, },
            { name: 'col13', index: 'col13', align: 'right', width: 55, formatter: txtcol13, },
            { name: 'col14', index: 'col14', align: 'right', width: 55, formatter: txtcol14, },
            { name: 'col15', index: 'col15', align: 'right', width: 55, formatter: txtcol15, },
            { name: 'col16', index: 'col16', align: 'right', width: 55, formatter: txtcol16, },
            { name: 'col17', index: 'col17', align: 'right', width: 55, formatter: txtcol17, },
            { name: 'col18', index: 'col18', align: 'right', width: 55, formatter: txtcol18, },
            { name: 'col19', index: 'col19', align: 'right', width: 55, formatter: txtcol19, },
            { name: 'col20', index: 'col20', align: 'right', width: 55, formatter: txtcol20, },
            { name: 'col21', index: 'col21', align: 'right', width: 55, formatter: txtcol21, },
            { name: 'col22', index: 'col22', align: 'right', width: 55, formatter: txtcol22, },
            { name: 'col23', index: 'col23', align: 'right', width: 55, formatter: txtcol23, },
            { name: 'col24', index: 'col24', align: 'right', width: 55, formatter: txtcol24, },
            { name: 'col25', index: 'col25', align: 'right', width: 55, formatter: txtcol25, },
            { name: 'col26', index: 'col26', align: 'right', width: 55, formatter: txtcol26, },
            { name: 'col27', index: 'col27', align: 'right', width: 55, formatter: txtcol27, },
            { name: 'col28', index: 'col28', align: 'right', width: 55, formatter: txtcol28, },
            { name: 'ID', index: 'ID', align: 'right', hidden: true },
            { name: 'sncton_std', index: 'sncton_std', align: 'right', hidden: true },
            { name: 'deptId', index: 'deptId', align: 'right', hidden: true },
            { name: 'dept', index: 'dept', align: 'right', hidden: true },
            { name: 'tblRoId', index: 'tblRoId', align: 'right', hidden: true },
            { name: 'FixSal', index: 'FixSal', align: 'right', hidden: true },
            { name: 'GS', index: 'GS', align: 'right', hidden: true },
            { name: 'Pads', index: 'Pads', align: 'right', hidden: true },
            { name: 'Remarks', index: 'Remarks', align: 'right', hidden: true },
            { name: 'grdRoId', index: 'grdRoId', align: 'right', hidden: true },
            { name: 'descrip3', index: 'descrip3', align: 'right', hidden: true },
            { name: 'Lock', index: 'Lock', align: 'right', hidden: true },
            { name: 'OT', index: 'OT', align: 'right', hidden: true },
            { name: 'SaviorFlag', index: 'SaviorFlag', align: 'right', hidden: true },
            { name: 'tot_line', index: 'SaviorFlag', align: 'right', hidden: true },
            { name: 'DiffDay', index: 'DiffDay', align: 'right', hidden: true },

        ],
        // pager: '#IEManPowerPagging',
        height: 500,
        width: 1155,
        rowNum: 400,
        rownumbers: true,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: false,
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {

            var ID = $('#IEManPower').jqGrid('getCell', 2, 'ID');
            var Lock = $('#IEManPower').jqGrid('getCell', 2, 'Lock');
            var SaviorFlag = $('#IEManPower').jqGrid('getCell', 2, 'SaviorFlag');
            var DiffDay = $('#IEManPower').jqGrid('getCell', 2, 'DiffDay');

            if (DiffDay == 0)
                $("#btnAddLineSetting").show();
            else
                $("#btnAddLineSetting").hide();

            if (Lock == 0 || SaviorFlag == 0) {
                $(".IEtxt").attr('disabled', false);
                $("#btnApproved").val("Approved");
            } else {
                $(".IEtxt").attr('disabled', true);
                $("#btnApproved").val("Un-Approved");
            }
            if (ID == "") {
                $("#btnAddSave").val("Save")
                $("#btnProductionTRF").show();
                $("#btnProduction").show();
            } else {
                $("#btnProductionTRF").hide();
                $("#btnProduction").show();
                $("#btnAddSave").val("Update")
            }

            //var start = Htxtdate;

            //var d = new Date();
            //var end = d.getFullYear() + "/" + (d.getMonth() + 1) + "/" + d.getDate();

            ////var end = $('#end_date').val();

            //// end - start returns difference in milliseconds 
            //var diff = new Date(Date.parse(end) - Date.parse(start));

            //// get days
            //var days = diff / 1000 / 60 / 60 / 24;

            if (ID != "" && $("#ApprovePermission").val() == "1" && DiffDay <= 7) {
                $("#btnApproved").show();
                //  $("#btnApproved").val("Approved");
            } else {
                $("#btnApproved").hide();
                //  $("#btnApproved").val("Un-Approved");
            }

            var gridName = "IEManPower";
            Merger(gridName, 'descrip1');
            ChangeRowColor(gridName);
            GrandTotal();

            //   setTimeout(function () {

            LineCostEdit();
            //   CalTARGETPCS(0, 0, 0);
            // ACTUALEFF(0, 0, 0);

            ADDLFIXEDCOSTONLINE();
            TotalCost();
            AVGCOSTPERGERMENT();

            // }, 500)

            //setTimeout(function () {

            //    BindHeader(0);
            //    setTimeout(function () {
            //        BindManPowerDetails2();
            //        StyleProd("", 0);
            //    }, 2000)
            //}, 500);

            //setTimeout(function () {
            //    BindManPowerDetails2();
            //    BindHeader(0);
            //    setTimeout(function () {
            //        StyleProd("", 0);
            //    }, 500)
            //}, 500);

            var tot_line = $('#IEManPower').jqGrid('getCell', 2, 'tot_line');
            var Remarks = $('#IEManPower').jqGrid('getCell', 2, 'Remarks');

            if (tot_line != false)
                $("#TotalNoLine").val(tot_line);
            else
                $("#TotalNoLine").val('');

            if (Remarks != false)
                $("#Remark").val(Remarks);
            else
                $("#Remark").val('');
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        onSelectRow: function (ids) {
            ChangeWorkingRowCOlor(ids)
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;
        }
    })
    $("#IEManPower").jqGrid('setFrozenColumns');

    var mygrid = $("#IEManPower")[0];
    $(mygrid.grid.bDiv).scroll(function (e) {
        var scrollPosition = jQuery("#IEManPower").closest(".ui-jqgrid-bdiv").scrollTop()

        jQuery("#IEManPower2").closest(".ui-jqgrid-bdiv").scrollTop(scrollPosition);
    });

}

function txtcol1(cellvalue, options, rowObject) {
    var txt = "txtcol1";
    var lbl = "lblcol1";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 1)
}
function txtcol2(cellvalue, options, rowObject) {
    var txt = "txtcol2";
    var lbl = "lblcol2";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 2)
}
function txtcol3(cellvalue, options, rowObject) {
    var txt = "txtcol3";
    var lbl = "lblcol3";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 3)

}
function txtcol4(cellvalue, options, rowObject) {
    var txt = "txtcol4";
    var lbl = "lblcol4";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 4)
}
function txtcol5(cellvalue, options, rowObject) {
    var txt = "txtcol5";
    var lbl = "lblcol5";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 5)
}
function txtcol6(cellvalue, options, rowObject) {
    var txt = "txtcol6";
    var lbl = "lblcol6";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 6)
}
function txtcol7(cellvalue, options, rowObject) {
    var txt = "txtcol7";
    var lbl = "lblcol7";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 7)
}
function txtcol8(cellvalue, options, rowObject) {
    var txt = "txtcol8";
    var lbl = "lblcol8";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 8)

}
function txtcol9(cellvalue, options, rowObject) {
    var txt = "txtcol9";
    var lbl = "lblcol9";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 9)
}
function txtcol10(cellvalue, options, rowObject) {
    var txt = "txtcol10";
    var lbl = "lblcol10";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 10)

}
function txtcol11(cellvalue, options, rowObject) {
    var txt = "txtcol11";
    var lbl = "lblcol11";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 11)
}
function txtcol12(cellvalue, options, rowObject) {
    var txt = "txtcol12";
    var lbl = "lblcol12";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 12)

}
function txtcol13(cellvalue, options, rowObject) {
    var txt = "txtcol13";
    var lbl = "lblcol13";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 13)
}
function txtcol14(cellvalue, options, rowObject) {
    var txt = "txtcol14";
    var lbl = "lblcol14";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 14)
}
function txtcol15(cellvalue, options, rowObject) {
    var txt = "txtcol15";
    var lbl = "lblcol15";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 15)
}
function txtcol16(cellvalue, options, rowObject) {
    var txt = "txtcol16";
    var lbl = "lblcol16";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 16)

}
function txtcol17(cellvalue, options, rowObject) {
    var txt = "txtcol17";
    var lbl = "lblcol17";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 17)
}
function txtcol18(cellvalue, options, rowObject) {
    var txt = "txtcol18";
    var lbl = "lblcol18";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 18)
}
function txtcol19(cellvalue, options, rowObject) {
    var txt = "txtcol19";
    var lbl = "lblcol19";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 19)
}
function txtcol20(cellvalue, options, rowObject) {
    var txt = "txtcol20";
    var lbl = "lblcol20";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 20)
}
function txtcol21(cellvalue, options, rowObject) {
    var txt = "txtcol21";
    var lbl = "lblcol21";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 21)
}
function txtcol22(cellvalue, options, rowObject) {
    var txt = "txtcol22";
    var lbl = "lblcol22";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 22)

}
function txtcol23(cellvalue, options, rowObject) {
    var txt = "txtcol23";
    var lbl = "lblcol23";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 23)
}
function txtcol24(cellvalue, options, rowObject) {
    var txt = "txtcol24";
    var lbl = "lblcol24";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 24)
}
function txtcol25(cellvalue, options, rowObject) {
    var txt = "txtcol25";
    var lbl = "lblcol25";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 25)
}
function txtcol26(cellvalue, options, rowObject) {
    var txt = "txtcol26";
    var lbl = "lblcol26";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 26)

}
function txtcol27(cellvalue, options, rowObject) {
    var txt = "txtcol27";
    var lbl = "lblcol27";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 27)
}
function txtcol28(cellvalue, options, rowObject) {
    var txt = "txtcol28";
    var lbl = "lblcol28";
    return Createtxtlbl(cellvalue, options, rowObject, txt, lbl, 28)
}

//////// COMMON All
function Createtxtlbl(cellvalue, options, rowObject, txt, lbl, cal) {

    var funcol = 'GetCalculatedData(' + cal + ')';

    if (rowObject.descrip2 == "GRAND TOTAL") {
        return '<label  id="' + lbl + '-' + options.rowId + '" class="GrandTotal' + cal + '" >' + cellvalue + '</label>';
    }
    else if (rowObject.descrip2 == "OTHRES" || rowObject.descrip2 == "LINE COST" || rowObject.descrip2 == "ADDL. FIXED COST ON LINE" || rowObject.descrip2 == "AVG. COST PER GERMENT") {
        return '<label  id="' + lbl + '-' + options.rowId + '" >' + cellvalue + '</label>';
    }
    else if (rowObject.descrip2 == "WORKING HOURS") {
        return '<input type="text" onkeypress="return restrictInputOnlyNumber(this, event);"   onkeyup="workinghours(this,' + cal + ',' + options.rowId + ') " onblur="' + funcol + '" class="IEtxt HourChk WOH' + cal + '"  value="' + cellvalue + '" id="' + txt + '-' + options.rowId + '" />';
    }
    else if (rowObject.descrip2 == "WORKING HOURS(OT)") {
        var Wcal = cal - 1;
        return '<input type="text" onkeypress="return restrictInputOnlyNumber(this, event);"   onkeyup="workinghoursot(this,' + cal + ',' + options.rowId + ',' + Wcal + ')" onblur="' + funcol + '"  class="IEtxt HourChkOT  OTHour' + cal + '"  value="' + cellvalue + '" id="' + txt + '-' + options.rowId + '" />';
    }
    else if (rowObject.descrip2 == "STYLES") {
        return '<input onclick="IELinkStyle(this,' + cal + ',' + options.rowId + ')" style="cursor:pointer" class="Disabled Style' + txt + '" readonly="readonly"  id="' + txt + '-' + options.rowId + '" value="' + cellvalue + '" ><input id="H' + txt + '-' + options.rowId + '" type="hidden" /><input id="HStyle' + txt + '" type="hidden" /><input id="HStyleAdd' + txt + '-' + options.rowId + '" type="hidden" />';
    } else if (rowObject.descrip2 == "QTY PRODUCED") {
        return '<input onclick="IELinkStyle(this,' + cal + ',' + options.rowId + ')" style="cursor:pointer" class="Disabled Qty' + txt + '" readonly="readonly"  id="' + txt + '-' + options.rowId + '" value="' + cellvalue + '" ><input id="H' + txt + '-' + options.rowId + '" type="hidden" /><input id="HStyle' + txt + '" type="hidden" /><input id="HStyleAdd' + txt + '-' + options.rowId + '" type="hidden" />';
    }
    else if (rowObject.descrip2 == "CONSUMABLE COST" || rowObject.descrip2 == "TOTAL COST") {
        return '<input onclick="IELinkStyle(this,' + cal + ',' + options.rowId + ')" style="cursor:pointer" class="Disabled" readonly="readonly"  id="' + txt + '-' + options.rowId + '" value="' + cellvalue + '" ><input id="H' + txt + '-' + options.rowId + '" type="hidden" /><input id="HStyle' + txt + '" type="hidden" /><input id="HStyleAdd' + txt + '-' + options.rowId + '" type="hidden" />';
    }
    else if (rowObject.descrip2 == "TARGET EFF% GIVEN BY IE") {
        return '<input onclick="IELinkStyle(this,' + cal + ',' + options.rowId + ')" style="cursor:pointer" class="Disabled Class_TargetEff_per-' + cal + '" readonly="readonly"  id="' + txt + '-' + options.rowId + '" value="' + cellvalue + '" >';
    }
    else if (rowObject.descrip2 == "TARGET QTY") {
        return '<input onclick="IELinkStyle(this,' + cal + ',' + options.rowId + ')" style="cursor:pointer" class="Disabled Class_TargetPCS-' + cal + '" readonly="readonly"  id="' + txt + '-' + options.rowId + '" value="' + cellvalue + '" >';
    }
    else if (rowObject.descrip2 == "ACTUAL EFF%") {
        return '<input onclick="IELinkStyle(this,' + cal + ',' + options.rowId + ')" style="cursor:pointer" class="Disabled Class_Actual_Eff-' + cal + '" readonly="readonly"  id="' + txt + '-' + options.rowId + '" value="' + cellvalue + '" >';
    } else if (rowObject.descrip2 == "SAM") {
        return '<input type="text" onkeypress="return restrictInputsam(this, event);" onmousedown="ChangeWorkingRowCOlor(' + options.rowId + ')" onkeyup="IECalculation(this,' + cal + ',' + options.rowId + ')"  class="IEtxt"  value="' + cellvalue + '" id="' + txt + '-' + options.rowId + '" />';
    } else if (rowObject.descrip2 == "OPERATOR(OT)") {
        if (cellvalue == "0") {
            cellvalue = "";
        }
        return '<input type="text" onkeypress="return restrictInput(this, event);" onmousedown="ChangeWorkingRowCOlor(' + options.rowId
            + ')"  onkeyup="IECalculation(this,' + cal + ',' + options.rowId + ')" onblur="' + funcol + '"  class="IEtxt OTOperator' + cal + '"  value="'
            + cellvalue + '" id="' + txt + '-' + options.rowId + '" />';
    }
    else {
        if (cellvalue == "0") {
            cellvalue = "";
        }
        return '<input type="text" onkeypress="return restrictInput(this, event);" onmousedown="ChangeWorkingRowCOlor(' + options.rowId
            + ')"  onkeyup="IECalculation(this,' + cal + ',' + options.rowId + ')"  onblur="' + funcol + '" class="IEtxt"  value="' + cellvalue
            + '" id="' + txt + '-' + options.rowId + '" />';
    }
}

function Merger(gridName, CellName) {

    var mya = $("#" + gridName + "").getDataIDs();
    var length = mya.length;
    for (var i = 0; i < length; i++) {
        var before = $("#" + gridName + "").jqGrid('getRowData', mya[i]);
        var rowSpanTaxCount = 1;
        for (j = i + 1; j <= length; j++) {
            var end = $("#" + gridName + "").jqGrid('getRowData', mya[j]);
            if (before[CellName] == end[CellName]) {
                rowSpanTaxCount++;
                $("#" + gridName + "").setCell(mya[j], CellName, '', {
                    display: 'none'
                });
            } else {
                rowSpanTaxCount = 1;
                break;
            }
            $("#" + CellName + "" + mya[i] + "").attr("rowspan", rowSpanTaxCount);
        }
    }
    SetOparatorOT();
}
////////
function BindManPowerDetails2() {

    var HCompcode = $("#HCompCode").val();
    var Htxtdate = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    var DDLSHifr = $("#DDLSHifr").find('option:selected').val();


    $('#IEManPower2').jqGrid('GridUnload')
    $("#IEManPower2").jqGrid({
        url: URL + "/BindManPowerDetails",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Date: Htxtdate, shift: DDLSHifr, compCd: DDLUnit, deptId: DDLDept, GrdType: 2 },
        colNames: ['Line<br/>Allocated', 'Line OT<br/> Allocate', 'Fixed', 'Fixed <br/> OT ', 'Pads', 'Sanctioned', '', '', '', '', '', '', '', 'Pads<br/>OT', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
            { name: 'Allocated', index: 'Allocated', align: 'right', width: 40, formatter: lblAllocated, },
            { name: 'AllOther', index: 'AllOther', align: 'right', width: 40, formatter: lblOtherOT, },
            { name: 'FixPads', index: 'FixPads', align: 'right', width: 30, },
            { name: 'AllFixedOther', index: 'AllFixedOther', align: 'right', width: 40, formatter: lblOtherFixedOT  },
            { name: 'Pads', index: 'Pads', align: 'right', width: 40, },
            { name: 'Sanctioned', index: 'Sanctioned', align: 'right', width: 60, hidden: true },
            { name: 'descrip2', index: 'descrip2', align: 'Left', hidden: true },
            { name: 'descrip1', index: 'descrip1', align: 'Left', hidden: true },
            { name: 'GS', index: 'GS', align: 'Left', hidden: true },
            { name: 'OT', index: 'OT', align: 'right', hidden: true },
            { name: 'HoursWorked', index: 'HoursWorked', align: 'right', hidden: true },
            { name: 'OTEmp', index: 'OTEmp', align: 'right', hidden: true },
            { name: 'OTFixedEmp', index: 'OTFixedEmp', align: 'right', hidden: true },
            { name: 'OT_R', index: 'OT_R', align: 'right', width: 40 },
            { name: 'OtDurationWithDouble', index: 'OtDurationWithDouble', align: 'right', hidden: true },

            { name: 'Basic', index: 'Basic', align: 'right', hidden: true },
            { name: 'PF_COUNT', index: 'PF_COUNT', align: 'right', hidden: true },
            { name: 'PF_Limit', index: 'PF_Limit', align: 'right', hidden: true },
            { name: 'ESI_COUNT', index: 'ESI_COUNT', align: 'right', hidden: true },
            { name: 'ESI_Limit', index: 'ESI_Limit', align: 'right', hidden: true },
            { name: 'ESI_OT', index: 'ESI_OT', align: 'right', hidden: true },
            { name: 'BONUS_COUNT', index: 'BONUS_COUNT', align: 'right', hidden: true },
            { name: 'BONUS_Limit', index: 'BONUS_Limit', align: 'right', hidden: true },
            { name: 'Gratuity_COUNT', index: 'Gratuity_COUNT', align: 'right', hidden: true },
        ],
        // pager: '#IEManPowerPagging2',
        height: 500,
        width: 330,
        rowNum: 400,
        rownumbers: true,
        ajaxRowOptions: { async: false },
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: false,
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        gridComplete: function () {
            var gridName = "IEManPower2";

            setTimeout(function () {
                ChangeRowColor(gridName);
                Padsgrid();

                calcAllocated();

                AutoWorkingOT();

                AutoWorking();

            }, 1000)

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
    })

    var mygrid = $("#IEManPower2")[0];
    $(mygrid.grid.bDiv).scroll(function (e) {
        var scrollPosition = jQuery("#IEManPower2").closest(".ui-jqgrid-bdiv").scrollTop()

        jQuery("#IEManPower").closest(".ui-jqgrid-bdiv").scrollTop(scrollPosition);
    });

}

function SetOparatorOT() {
    var Pads = 0, descrip3 = 0, OT = "", GS = 0
    var idDetails = $("#IEManPower").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var FPads = $("#IEManPower").jqGrid('getCell', CurrRow, 'Pads');
        var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
        var descrip1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip1');
        if (descrip1 == "TAILOR") {
            if (descrip2.trim() == "OPERATOR") {
                Pads = $("#IEManPower").jqGrid("getCell", CurrRow, "Pads");
                descrip3 = $("#IEManPower").jqGrid("getCell", CurrRow, "descrip3");
                OT = $("#IEManPower").jqGrid("getCell", CurrRow, "OT");
                GS = $("#IEManPower").jqGrid("getCell", CurrRow, "GS");
            }
            if (descrip2.trim() == "OPERATOR(OT)" || descrip2.trim() == "OPERATOR(CONT)") {
                $("#IEManPower").jqGrid("setCell", CurrRow, "Pads", Pads);
                $("#IEManPower").jqGrid("setCell", CurrRow, "descrip3", descrip3);
                $("#IEManPower").jqGrid("setCell", CurrRow, "OT", OT);
                $("#IEManPower").jqGrid("setCell", CurrRow, "GS", GS);
            }
        }
    }
}

function lblOtherOT(cellvalue, options, rowObject) {
    var Department = $('#DDLDept').find('option:selected').val();

    if (rowObject.descrip2 == "GRAND TOTAL" || rowObject.descrip2 == "OTHRES") {
        return '<input id="txtOtherOT-' + options.rowId + '" onblur="validOTEmployee(' + options.rowId + ',1)" onkeypress="return restrictInput(this, event);" style="width:30px;text-align: right;font-size: 11px;" type="text" value="' + rowObject.OTEmp + '" />';
    } else {

        var Status = "disabled='disabled'";

        if ((rowObject.OtDurationWithDouble == "" || rowObject.OtDurationWithDouble == "0" || rowObject.descrip2 == "OPERATOR") && Department == 25)
            Status = "disabled='disabled'";

        // return '<input id="txtOtherOT-' + options.rowId + '" onblur="validOTEmployee(' + options.rowId + ',1)" onkeypress="return restrictInput(this, event);"  style="width:30px;text-align: right;font-size: 11px;" type="text" value="' + rowObject.OTEmp + '" />';

        return '<input id="txtOtherOT-' + options.rowId + '" onblur="validOTEmployee(' + options.rowId + ',1)" onkeypress="return restrictInput(this, event);" ' + Status
            + ' style="width:30px;text-align: right;font-size: 11px;" type="text" value="' + rowObject.OTEmp + '" />';
    }
}

function lblOtherFixedOT(cellvalue, options, rowObject) {

   
    //if (rowObject.OTFixedEmp < 1)
    //    Da = rowObject.Pads;
 

    if (rowObject.descrip2 == "GRAND TOTAL" || rowObject.descrip2 == "OTHRES") {
        return '<input id="txtOtherFixOT-' + options.rowId + '" onblur="validOTEmployee(' + options.rowId + ',2)" onkeypress="return restrictInput(this, event);" style="width:30px;text-align: right;font-size: 11px;" type="text"  value="' + rowObject.OTFixedEmp + '" />';
    } else {

        if (rowObject.OtDurationWithDouble == "" || rowObject.OtDurationWithDouble == "0")
            return '<input id="txtOtherFixOT-' + options.rowId + '" onblur="validOTEmployee(' + options.rowId + ',2)" onkeypress="return restrictInput(this, event);" disabled="disabled"  style="width:30px;text-align: right;font-size: 11px;" type="text"  value="' + rowObject.OTFixedEmp + '"  />';
        else {
            var Da = rowObject.OTFixedEmp;
            if ((rowObject.OTEmp == "" || rowObject.OTEmp == "0") || (rowObject.OTFixedEmp == "" || rowObject.OTFixedEmp == "0")) {
                Da = 1;
            }

            return '<input id="txtOtherFixOT-' + options.rowId + '" onblur="validOTEmployee(' + options.rowId + ',2)" onkeypress="return restrictInput(this, event);" style="width:30px;text-align: right;font-size: 11px;" type="text"  value="' + Da + '"  />';
        }

    }
}

function validOTEmployee(Row, Type) {
    if (Type == 1) {
        var al = $("#lblal-" + Row).text();
        var OtherOT = $("#txtOtherOT-" + Row).val();
        if (al != "" && OtherOT != "") {
            if (parseFloat(al) < parseFloat(OtherOT)) {
                alert("Other Employee can't greater than Allocated Employee");
                $("#txtOtherOT-" + Row).val(al);
            }
        }
    }
    if (Type == 2) {
        var FixPads = $("#IEManPower2").jqGrid('getCell', Row, 'FixPads');
        var OtherFixOT = $("#txtOtherFixOT-" + Row).val();
        if (FixPads != "" && OtherFixOT != "") {
            if (parseFloat(FixPads) < parseFloat(OtherFixOT)) {
                alert("Other Fixed Employee can't greater than Allocated Fixed Employee");
                $("#txtOtherFixOT-" + Row).val(FixPads);
            }
        }
    }
    AutoWorking();
}

function lblAllocated(cellvalue, options, rowObject) {
    if (rowObject.descrip2 == "GRAND TOTAL" || rowObject.descrip2 == "OTHRES") {
        return '<label id="lblal-' + options.rowId + '" >' + rowObject.Allocated + '</label>';
    } else {
        return '<label id="lblal-' + options.rowId + '" >' + rowObject.Allocated + '</label>';
    }
}

//////// STYLE GRID 
function StyleProd(LineNo, Style) {
    $("#btnSaveLineSetting").hide();
    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    var DDLSHifr = $("#DDLSHifr").find('option:selected').val();
    $('#StyleProd').jqGrid('GridUnload');

    $("#StyleProd").jqGrid({
        url: URL + "/BindStyledetails",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { LineNo: LineNo, Style: Style, DDLUnit: DDLUnit, deptId: DDLDept, Shift: DDLSHifr, Date: Date },
        //'Line',
        colNames: ['', 'Style', 'Key Number', 'Item Description', 'Process',  'Qty', '%', 'M/C No.', 'Cont. Cost Type', 'Cont. Cost', 'Consum-<br>Able Cost', 'Sam', 'Target Cost <br>Given To Merchant'
            , '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'LineDll', index: 'LineDll', align: 'right', width: 80, formatter: DLLLine, },
          
            //{ name: 'LineDll', index: 'LineDll', align: 'right', width: 150, formatter: DLLStyle, },
            { name: 'StyleDll', index: 'StyleDll', align: 'right', width: 150, formatter: DLLStyle, },
            { name: 'KeyNumber', index: 'KeyNumber', align: 'right', width: 125, formatter: DllKeyNumber, },
            { name: 'Item', index: 'Item', align: 'right', width: 100, formatter: DDLItem, },
            { name: 'Process', index: 'Sanctioned', align: 'right', width: 100, formatter: DLLProcess, },
            { name: 'Qty', index: 'Qty', align: 'right', width: 50, formatter: ProdQty },
            { name: 'Per', index: 'Per', align: 'right', width: 60, formatter: txtPer },
            { name: 'mcno', index: 'mcno', align: 'right', width: 60, formatter: mcno },
            { name: 'ddlCostType', index: 'ddlCostType', align: 'right', width: 70, formatter: ddlContCostType },
            { name: 'ConCost', index: 'ConCost', align: 'right', width: 60, formatter: ConCost },
            { name: 'ConAbleCost', index: 'ConAbleCost', align: 'right', width: 60, formatter: ConAbleCost },
            { name: 'SMV', index: 'SMV', align: 'right', width: 60, },
            { name: 'TarCostGivmerchent', index: 'TarCostGivmerchent', align: 'right', width: 100, formatter: TarCostGivmerchent },
            { name: 'Delete', index: 'Delete', align: 'right', width: 20, formatter: Delete },
            { name: 'StyleID', index: 'StyleID', hidden: true },
            { name: 'STYLENO', index: 'STYLENO', hidden: true },
            { name: 'keyNo', index: 'keyNo', hidden: true },
            { name: 'DESCRIPTION', index: 'DESCRIPTION', hidden: true },
            { name: 'HProcess', index: 'HProcess', hidden: true },
            { name: 'ContCostType', index: 'ContCostType', hidden: true },
            { name: 'EDP_NUMBER', index: 'EDP_NUMBER', hidden: true },
        ],
        height: 260,
        width: 1100,
        rowNum: 400,
        rownumbers: true,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: false,
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var DDLDept = $("#DDLDept").find("option:selected").text();
            if (DDLDept != "SEWING") {
                jQuery("#StyleProd").jqGrid('hideCol', ["TarCostGivmerchent", "TarCostGivmerchent"]);

            }
            $("#HQty").val("100");
            BindStyleCall();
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
    })
}


function StyleProdLineSetting(LineNo, Style) {

    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    var DDLSHifr = $("#DDLSHifr").find('option:selected').val();
    $('#StyleProd').jqGrid('GridUnload');

    $("#StyleProd").jqGrid({
        url: URL + "/BindStyleLineSetting",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { LineNo: LineNo, Style: Style, DDLUnit: DDLUnit, deptId: DDLDept, Shift: DDLSHifr, Date: Date },

        colNames: ['Line', 'Style', 'Key Number', 'Item Description', 'Process', 'Qty', '%', 'M/C No.', 'Cont. Cost Type', 'Cont. Cost', 'Consum-<br>Able Cost', 'Sam', 'Target Cost <br>Given To Merchant'
            , '', '', '', '', '', '', '', '',''
        ],
        colModel: [
            { name: 'LineDll', index: 'LineDll', align: 'right', width: 80, formatter: DLLLine, },
            { name: 'StyleDll', index: 'StyleDll', align: 'right', width: 150, formatter: DLLStyle, },
            { name: 'KeyNumber', index: 'KeyNumber', align: 'right', width: 125, formatter: DllKeyNumber, },
            { name: 'Item', index: 'Item', align: 'right', width: 100, formatter: DDLItem, },
            { name: 'Process', index: 'Sanctioned', align: 'right', width: 100, formatter: DLLProcess, },
            { name: 'Qty', index: 'Qty', align: 'right', width: 50, formatter: ProdQty },
            { name: 'Per', index: 'Per', align: 'right', width: 60, formatter: txtPer },
            { name: 'mcno', index: 'mcno', align: 'right', width: 60, formatter: mcno },
            { name: 'ddlCostType', index: 'ddlCostType', align: 'right', width: 70, formatter: ddlContCostType },
            { name: 'ConCost', index: 'ConCost', align: 'right', width: 60, formatter: ConCost },
            { name: 'ConAbleCost', index: 'ConAbleCost', align: 'right', width: 60, formatter: ConAbleCost },
            { name: 'SMV', index: 'SMV', align: 'right', width: 60, },
            { name: 'TarCostGivmerchent', index: 'TarCostGivmerchent', align: 'right', width: 100, formatter: TarCostGivmerchent, hidden: true },
            { name: 'Delete', index: 'Delete', align: 'right', width: 20, formatter: Delete },
            { name: 'StyleID', index: 'StyleID', hidden: true },
            { name: 'STYLENO', index: 'STYLENO', hidden: true },
            { name: 'keyNo', index: 'keyNo', hidden: true },
            { name: 'DESCRIPTION', index: 'DESCRIPTION', hidden: true },
            { name: 'HProcess', index: 'HProcess', hidden: true },
            { name: 'ContCostType', index: 'ContCostType', hidden: true },
            { name: 'LineID', index: 'LineID', hidden: true },
            { name: 'EDP_NUMBER', index: 'EDP_NUMBER', hidden: true },
        ],
        height: 260,
        width: 1100,
        rowNum: 400,
        rownumbers: true,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: false,
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var DDLDept = $("#DDLDept").find("option:selected").text();
            if (DDLDept != "SEWING") {
                jQuery("#StyleProd").jqGrid('hideCol', ["TarCostGivmerchent", "TarCostGivmerchent"]);

            }
            $("#HQty").val("100");
            BindStyleCall();
            var idDetails = jQuery("#StyleProd").getDataIDs();
            for (var i = 0; i < idDetails.length; i++) {
                var CurrRow = idDetails[i];

                var LineID = $("#StyleProd").jqGrid('getCell', CurrRow, 'LineID');
                BindLine(CurrRow, LineID);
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
    })
}

function CheckValidKey_number(Style, KeyNumber) {

    return $.ajax(
        {
            type: "GET",
            url: URL + "/ValidKey_number",
            contentType: "application/json; charset=utf-8",
            data: { Style: JSON.stringify(Style), KeyNumber: JSON.stringify(KeyNumber) },
            dataType: "json",
            async: false,
            success: function (response) {

                if (response.d == '0') {
                    alert("Select Valid Key#");
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;

}


function CheckProductionEntry() {

    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();

    return $.ajax(
        {
            type: "GET",
            url: URL + "/CheckProductionEntry",
            contentType: "application/json; charset=utf-8",
            data: { DDate: JSON.stringify(Date), DDLUnit: JSON.stringify(DDLUnit), DDLDept: JSON.stringify(DDLDept) },
            dataType: "json",
            async: false,
            success: function (response) {

                if (response.d == '1') {
                    alert("Production entry pending.");
                }


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;

}

function CheckAttendanceConfirm() {

    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();

    return $.ajax(
        {
            type: "GET",
            url: URL + "/CheckAttendanceConfirm",
            contentType: "application/json; charset=utf-8",
            data: { DDate: JSON.stringify(Date), DDLUnit: JSON.stringify(DDLUnit), DDLDept: JSON.stringify(DDLDept) },
            dataType: "json",
            async: false,
            success: function (response) {

                if (response.d == '1') {
                    alert("Attendance not confirmed. Contact HR Department.");
                }

                if (response.d == '2') {
                    alert("Planning Not Found");
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;

}

function BindMerchantCost() {

    if ($("#DDLUnit").find('option:selected').val() == "0" || $("#DDLDept").find('option:selected').val() == "0") {
        return;
    }

    var Check = CheckAttendanceConfirm();
    var number = Check.replace(/[^0-9]/g, '')

    if (number != 0)
        return;

    Check = CheckProductionEntry();
    number = Check.replace(/[^0-9]/g, '')
    if (number != 0)
        return;

    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();



    $('#gv_MerchantCost').jqGrid('GridUnload');

    $("#gv_MerchantCost").jqGrid({
        url: URL + "/BindMerchantTargetCost",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { DDLUnit: DDLUnit, deptId: DDLDept, Date: Date },

        colNames: ['Style', 'Key Number', 'Description', 'SMV', 'Target Cost <br>Given To Merchant', ''],
        colModel: [
            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 100, },
            { name: 'keyNo', index: 'keyNo', align: 'Left', width: 100, },
            { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'Left', width: 80, },
            { name: 'SMV', index: 'SMV', align: 'right', width: 60, },
            { name: 'TarCostGivmerchent', index: 'TarCostGivmerchent', align: 'right', width: 100, formatter: CostGivmerchent },
            { name: 'StyleID', index: 'StyleID', hidden: true },
        ],
        height: 260,
        width: 500,
        rowNum: 400,
        rownumbers: true,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: false,
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            BindManpowerGrid();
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
    })

}

function CostGivmerchent(cellvalue, options, rowObject) {
    if (typeof cellvalue === "undefined") {
        cellvalue = "";
    }
    return '<input type="text" onkeypress="return restrictInput(this, event);"  style="text-align:right;width: 80px;"   class="txtPer"  value="' + cellvalue + '" id="txtMerchnatTargetCost-' + options.rowId + '" />';
}

function BindManpowerGrid() {

    var idDetails = $("#gv_MerchantCost").getDataIDs().length;
    var DDLDept = $("#DDLDept").find("option:selected").text();

    var Htxtdate = $("#txtdate").val().replace(' ', '-');

    //var date = new Date(Htxtdate.replace(/(\d{2})-(\d{2})-(\d{4})/, "$2/$1/$3"))

    // var Cutdate = new Date('25-Feb-2019'.replace(/(\d{2})-(\d{2})-(\d{4})/, "$2/$1/$3"))
    // alert(date); && date >= Cutdate


    if (DDLDept == "SEWING" && idDetails > 0) {
        $("#DivMerchant").dialog({
            width: 540,
            height: 400,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            title: "Enter Target Cost",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");
    }
    else {
        var DDLDept = $("#DDLDept").find('option:selected').val();
        if (DDLDept != 0) {
            BindManPowerDetails();
            setTimeout(function () {

                BindHeader(0);
                setTimeout(function () {
                    BindManPowerDetails2();
                    StyleProd("", 0);
                }, 1000)
            }, 1000);
        }
    }
}

function DLLStyle(cellvalue, options, rowObject) {
    //return '<label class="custom-select"><select id="DLLStyle-' + options.rowId + '" onchange="ChangeStyle(this,' + options.rowId + ')"  style="width: 104px;border: 1px solid Grey;" class="Style"></select></label>';
    //return '<label class="custom-select"><div id="DvStyle-' + options.rowId + '" class="Style StyleDdl " onchange=OnChangeStyle(' + options.rowId + ',this);></div></label>';
    return '<div id="DvStyle-' + options.rowId + '" class="Style StyleDdl " ></div>';
}

function DLLLine(cellvalue, options, rowObject) {    
    return '<label class="custom-select"><select id="dll_Line-' + options.rowId + '"   style="width: 80px;border: 1px solid Grey;" class="Item"></select></label>';
}

function DllKeyNumber(cellvalue, options, rowObject) {
    var OptionkeyNo = "<option value=" + rowObject.keyNo + ">" + rowObject.keyNo + "</option>";

    return '<label class="custom-select"><select id="DLLKeyNumber-' + options.rowId + '"  onchange="ChangeKeyNumber(this,' + options.rowId
        + ')"  style="width: 104px;border: 1px solid Grey;" class="KeyNumber">' + OptionkeyNo + '</select></label><img src="/images/Refresh.jpg" onclick="BindKeyNumber(' + options.rowId + ', ' + options.rowId + ');" style="width:20px;vertical-align: middle" />';
}

function ChangeKeyNumber(thisv, Roid) {
    var K = $(thisv).find('option:selected').val();
    $("#StyleProd").jqGrid("setCell", Roid, "keyNo", K);
    BindItem(Roid);
    GetQtySmV(Roid);
}

function DDLItem(cellvalue, options, rowObject) {
    //onchange="ChangeItem(this,' + options.rowId + ')"
    var ItemOption = "<option value='" + rowObject.DESCRIPTION + "'>" + rowObject.DESCRIPTION + "</option>";
    return '<label class="custom-select"><select id="DLLItem-' + options.rowId + '"   style="width: 104px;border: 1px solid Grey;" class="Item">' + ItemOption + '</select></label>';
}

function DLLProcess(cellvalue, options, rowObject) {
    return '<label class="custom-select"><select id="DLLProcess-' + options.rowId + '" onchange="ChangeProcess(this,' + options.rowId + ')"  style="width: 104px;border: 1px solid Grey;" class="Process"></select></label>';
}

function ChangeProcess(thisv, Roid) {
    //  WASHING
    var Dept = $("#DDLDept").find("option:selected").text()
    var P = $(thisv).find('option:selected').val();
    if (Dept.trim() == "WASHING") {
        if (P.trim() == "SAMPLING" || P.trim() == "FABRIC IN (MTRS)") {
            $("#txtQyt1-" + Roid).attr('readonly', false);
        } else {
            $("#txtQyt1-" + Roid).attr('readonly', true);
        }

    }
    if (P == 'STYLE NOT ASSIGNED') {
     
        $("#DvStyle-" + Roid).igCombo("value", 41313);
        BindKeyNumber("2222222222", Roid);
         
    }
    //if (P == 'LINE SETTING') {
    //    $("#txtQyt1-" + Roid).attr('readonly', true);
    //}
    //else {
    //$("#txtQyt1-" + Roid).attr('readonly', true);
    //$("#txtQyt1-" + Roid).val('0');
    //}

    $("#StyleProd").jqGrid("setCell", Roid, "HProcess", P);

}

function ProdQty(cellvalue, options, rowObject) {
    if (typeof cellvalue === "undefined") {
        cellvalue = "0";
    }
    return '<input type="text" onkeypress="return restrictInput(this, event);" readonly="readonly"  style="text-align:right;width: 44px;"    class="txtPer"  value="' + cellvalue + '" id="txtQyt1-' + options.rowId + '" />';
}

function txtPer(cellvalue, options, rowObject) {
    if (typeof cellvalue === "undefined") {
        cellvalue = "0";
    }

    return '<input type="text" onkeypress="return restrictInput(this, event);"  style="text-align:right;width: 44px;"  onkeyup="StyletxtPer(this,' + options.rowId + ',this.value)"  class="txtPer"  value="' + cellvalue + '" id="txtPer1-' + options.rowId + '" />';
}

function StyletxtPer(thisval, rowid, CQty) {

    if (CQty > 100 || CQty == '') {
        $(thisval).val(0);
        return;
    }

    var Qty = 0;
    var idDetails = $("#StyleProd").getDataIDs();

    var RowQty = 0, TotalPer = 0, BlankPer = 0, Current_RowPer = parseFloat($("#txtPer1-" + rowid).val());
    for (var j = 0; j < idDetails.length; j++) {
        var ID = j + 1;
        if (ID != rowid) {
            RowQty = parseFloat(typeof $("#txtQyt1-" + ID).val() === "undefined" || $("#txtQyt1-" + ID).val() == "" ? "0" : $("#txtQyt1-" + ID).val());
            if (RowQty == 0) {
                BlankPer += parseFloat($("#txtPer1-" + ID).val());
            }
        }
    }


    var C_Per = 100 - (Current_RowPer + BlankPer);
    for (var j = 0; j < idDetails.length; j++) {
        var ID = j + 1;
        if (ID != rowid) {
            Qty += parseFloat(typeof $("#txtQyt1-" + ID).val() === "undefined" || $("#txtQyt1-" + ID).val() == "" ? "0" : $("#txtQyt1-" + ID).val())
        }
    }


    for (var j = 0; j < idDetails.length; j++) {
        var ID = j + 1;
        if (ID != rowid) {
            RowQty = parseFloat(typeof $("#txtQyt1-" + ID).val() === "undefined" || $("#txtQyt1-" + ID).val() == "" ? "0" : $("#txtQyt1-" + ID).val());
            if (RowQty != 0) {
                RowQty = ((RowQty / Qty) * C_Per).toFixed(2);
                TotalPer += RowQty;
                $("#txtPer1-" + ID).val(RowQty);
            }
        }
    }
    //TotalPer += parseFloat($("#txtPer1-" + rowid).val());
    TotalPer += Current_RowPer;
    if (TotalPer > 100)
        $("#txtPer1-" + rowid).val(0);

    TotalPer = 100 - TotalPer;

    if ((idDetails.length + 1) == rowid)
        $("#txtPer1-" + idDetails.length).val(parseFloat($("#txtPer1-" + idDetails.length).val()) + TotalPer);
    else
        $("#txtPer1-" + (idDetails.length + 1)).val(parseFloat($("#txtPer1-" + (idDetails.length + 1)).val()) + TotalPer);


    //var Qty = 0;
    //var idDetails = $("#StyleProd").getDataIDs();
    //for (var j = 0; j < idDetails.length; j++) {
    //    var ID = j + 1;
    //    if (ID != 1) {
    //        Qty += parseFloat(typeof $("#txtPer1-" + ID).val() === "undefined" || $("#txtPer1-" + ID).val() == "" ? "0" : $("#txtPer1-" + ID).val())
    //    }
    //}
    //var Qtty = $("#HQty").val();

    //if (CQty >= 100 || Qty >= 100) {
    //    $(thisval).val(0);
    //    return;
    //}
    //var Final = parseFloat(Qtty) - parseFloat(Qty);
    //$("#txtPer1-" + 1).val(Final);


    //var Qty = 0;    
    //var idDetails = $("#StyleProd").getDataIDs();
    //for (var j = 0; j < idDetails.length; j++) {
    //    var ID = j + 1;
    //    if (ID != 1) {
    //        Qty += parseFloat(typeof $("#txtPer1-" + ID).val() === "undefined" || $("#txtPer1-" + ID).val() == "" ? "0" : $("#txtPer1-" + ID).val())
    //    }
    //}
    //var Qtty = $("#HQty").val();
    //if (CQty <= Qtty) {
    //    $(thisval).val(0);
    //}
    //var Final = parseFloat(Qtty) - parseFloat(Qty);
    //$("#txtPer1-" + 1).val(Final);

}

function mcno(cellvalue, options, rowObject) {
    if (typeof cellvalue === "undefined") {
        cellvalue = "";
    }
    return '<input type="text" onkeypress="return restrictInput(this, event);"  style="text-align:right;width: 44px;"   class="txtPer"  value="' + cellvalue + '" id="txtmcno1-' + options.rowId + '" />';
    //onkeyup="txtmcno(this,' + options.rowId + ')" 
}

function ConCost(cellvalue, options, rowObject) {
    if (typeof cellvalue === "undefined") {
        cellvalue = "";
    }
    return '<input type="text" onkeypress="return restrictInput(this, event);"  style="text-align:right;width: 44px;"    class="txtPer"  value="' + cellvalue + '" id="txtConCost1-' + options.rowId + '" />';
    //onkeyup = "txtConCost(this,' + options.rowId + ')"
}

function ddlContCostType(cellvalue, options, rowObject) {

    str = '<select id="ddlContCostType-' + options.rowId + '" style="width: 70px;"> ';
    str += '<option value="" ></option> ';
    str += '<option value="PER PCS" ' + (rowObject.ContCostType == "PER PCS" ? "selected='selected'" : "") + ' >PER PCS</option> ';
    str += '<option value="SALARY+COM."  ' + (rowObject.ContCostType == "SALARY+COM." ? "selected='selected'" : "") + ' >SALARY+COM.</option> ';
    str += '</select> ';

    return str;
}

function ConAbleCost(cellvalue, options, rowObject) {
    if (typeof cellvalue === "undefined") {
        cellvalue = "";
    }
    return '<input type="text" onkeypress="return restrictInput(this, event);"  style="text-align:right;width: 44px;"   class="txtPer"  value="' + cellvalue + '" id="txtConAbleCost1-' + options.rowId + '" />';
    //onkeyup = "txtConAbleCost(this,' + options.rowId + ')"
}

function TarCostGivmerchent(cellvalue, options, rowObject) {
    if (typeof cellvalue === "undefined") {
        cellvalue = "";
    }
    return '<input type="text" onkeypress="return restrictInput(this, event);"  style="text-align:right;width: 44px;"  onkeyup="txtTargetCost(this,' + options.rowId + ')"  class="txtPer"  value="' + cellvalue + '" id="txtTargetCost1-' + options.rowId + '" />';
}

function Delete(cellvalue, options, rowObject) {
    return '<img src="/images/del.png" title="DELETE" onclick="DeleteRow(this,' + options.rowId + ')" />';
}

function DeleteRow(thisval, rowId) {
    if (rowId != 1) {
        BindState = 0;

        setTimeout(function () {

            // $('#StyleProd').jqGrid('delRowData', rowId);
            var mydata = CreateDuplicatteCopy(rowId);

            $("#StyleProd").jqGrid("clearGridData");
            for (var i = 1; i <= mydata.length; i++) {
                jQuery("#StyleProd").jqGrid('addRowData', i, mydata[i - 1]);

            }

            BindStyle("DvStyle-", 0);

        }, 200)

        //for (var i = 0; i < mydata.length; i++) {
        //    jQuery("#StyleProd").jqGrid('addRowData', i + Incren, mydata[i]);
        //    BindStyle("DvStyle-", 0);
        //    $("#txtPer1-" + Incren).val(0);
        //}
        //var idDetails = jQuery("#StyleProd").getDataIDs();
        //for (var j = 0; j < idDetails.length; j++) {
        //    var CurrRow = idDetails[j];
        //    BindStyle(CurrRow, 0)
        //}
    }
}

function CreateDuplicatteCopy(DelRow) {

    var GridJdata = new Array();
    var idDetails = jQuery("#StyleProd").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        if (DelRow != CurrRow) {

            GridJdata[Arrindex] = {
                "StyleDll": "" //$("#DLLStyle-" + CurrRow).find('option:selected').val()
                , "KeyNumber": "" //$("#DLLKeyNumber-" + CurrRow).find('option:selected').val()
                , "Item": "" //$("#DLLItem-" + CurrRow).find('option:selected').val()
                , "Process": ""//$("#DLLProcess-" + CurrRow).find('option:selected').val()
                , "Qty": $("#txtQyt1-" + CurrRow).val()
                , "Per": $("#txtPer1-" + CurrRow).val()
                , "mcno": $("#txtmcno1-" + CurrRow).val()
                , "ConCost": $("#txtConCost1-" + CurrRow).val()
                , "ConAbleCost": $("#txtConAbleCost1-" + CurrRow).val()
                , "SMV": $('#StyleProd').jqGrid('getCell', CurrRow, 'SMV')
                , "StyleID": $('#StyleProd').jqGrid('getCell', CurrRow, 'StyleID')
                , "STYLENO": $('#StyleProd').jqGrid('getCell', CurrRow, 'STYLENO')
                , "keyNo": $('#StyleProd').jqGrid('getCell', CurrRow, 'keyNo')
                , "DESCRIPTION": $('#StyleProd').jqGrid('getCell', CurrRow, 'DESCRIPTION')
                , "HProcess": $('#StyleProd').jqGrid('getCell', CurrRow, 'HProcess')
                , "ContCostType": $('#StyleProd').jqGrid('getCell', CurrRow, 'ContCostType')
            }
            Arrindex += 1;
        }
    }
    return GridJdata;

}
var BindState = 0;

function BindStyle(ctrl, RowID) {

    var date = $("#txtdate").val();
    var HCompcode = $("#HCompCode").val();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    var SHifr = $("#DDLSHifr").find('option:selected').text();

    //$.ajax({
    //    type: "GET",
    //    url: URL + "/BindStyle",
    //    contentType: "application/json; charset=utf-8",
    //    data: { CompCode: JSON.stringify(HCompcode), LineNo: JSON.stringify(0), Date: JSON.stringify(date), Dept: JSON.stringify(DDLDept) },
    //    dataType: "json",
    //    success: function (response) {

    //        var sou = response.d;
    //        $(".Style").jqxComboBox({
    //            selectedIndex: 0, source: sou, displayMember: "VALUES", valueMember: "IDVAL", dropDownWidth: 270, width: 100, height: 25
    //        });

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //})
    var StyleURL = "";
    $.get('/URL.txt', function (data) {
        StyleURL = data;
        StyleURL += "/api/IEManpower/";
        StyleURL += "?dept=" + DDLDept + "&shift=" + SHifr + "&CompCode=" + HCompcode + "&Date=" + date;

        $.get(StyleURL, function (data) {
            var sou = data;
            //  var sou = new $.jqx.dataAdapter(data);

            var idDetails = $("#StyleProd").getDataIDs();

            $(".StyleDdl").igCombo({
                dataSource: sou,
                width: 150,
                height: 25,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataId",
                filteringType: "local",
                enableClearButton: false,
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select Wash Type",
                dropDownOrientation: "bottom",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },

            });

            for (var i = 0; i < idDetails.length; i++) {
                var G = idDetails[i];
                var StyleID = $("#StyleProd").jqGrid('getCell', G, 'StyleID');
                var HProcess = $("#StyleProd").jqGrid('getCell', G, 'HProcess');

                //$("#DvStyle-" + G).jqxComboBox('val', StyleID);
                $("#DvStyle-" + G).igCombo("value", StyleID);
            }

            if (RowID == 0) {

                //$(".StyleDdl").jqxComboBox({
                //    selectedIndex: 0, source: sou, displayMember: "STYLENO", valueMember: "id", dropDownWidth: 270, width: 100, height: 25
                //})

                for (var i = 0; i < idDetails.length; i++) {
                    var G = idDetails[i];//i + 1;
                    //$("#DvStyle-" + G).jqxComboBox({
                    //    selectedIndex: 0, source: sou, displayMember: "STYLENO", valueMember: "id", dropDownWidth: 270, width: 100, height: 25
                    //})

                    //var DDLCtrl = DVCtrl.id;
                    //var GG = "";
                    //var St = $("#" + DDLCtrl).jqxComboBox('getSelectedItem').label;
                    //var Sv = $("#" + DDLCtrl).jqxComboBox('getSelectedItem').value;
                    //$("#StyleProd").jqGrid("setCell", Roid, "STYLENO", St);
                    //$("#StyleProd").jqGrid("setCell", Roid, "StyleID", Sv);
                    //BindKeyNumber(GG, Roid);

                    $(document).delegate("#DvStyle-" + G, "igcomboselectionchanged", function (evt, ui) {

                        var ID = this.id;
                        var RID = this.id.split('-')[1];
                        var GG = "";
                        var St = GetSelectedValueLabel(ID);
                        var Sv = GetSelectedValue(ID);

                        $("#StyleProd").jqGrid("setCell", RID, "STYLENO", St);
                        $("#StyleProd").jqGrid("setCell", RID, "StyleID", Sv);
                        BindKeyNumber(GG, RID);

                    });

            

                    // var StyleID = $("#StyleProd").jqGrid('getCell', G, 'StyleID');
                    var HProcess = $("#StyleProd").jqGrid('getCell', G, 'HProcess');

                    //$("#DvStyle-" + G).jqxComboBox('val', StyleID);
                    //  $("#DvStyle-" + G).igCombo("value", StyleID);
                    BindState = 1;
                    BindProcess("DLLProcess-" + G, HProcess);
                }

            }
            else {

                //$("#DvStyle-" + RowID).jqxComboBox({
                //    selectedIndex: 0, source: sou, displayMember: "STYLENO", valueMember: "id", dropDownWidth: 270, width: 100, height: 25
                //})


                $(document).delegate("#DvStyle-" + RowID, "igcomboselectionchanged", function (evt, ui) {

                    var ID = this.id;
                    var RID = this.id.split('-')[1];
                    var GG = "";
                    var St = GetSelectedValueLabel(ID);
                    var Sv = GetSelectedValue(ID);

                    $("#StyleProd").jqGrid("setCell", RID, "STYLENO", St);
                    $("#StyleProd").jqGrid("setCell", RID, "StyleID", Sv);
                    BindKeyNumber(RowID, RID);

                });

                BindProcess("DLLProcess-" + RowID, '');
                BindState = 1;

            }

            //$(".Style").jqxComboBox({
            //    selectedIndex: 0, source: sou, displayMember: "STYLENO", valueMember: "id", dropDownWidth: 270, width: 100, height: 25
            //})

        });
    })//.done(function () {
    //var idDetails = $("#StyleProd").getDataIDs().length;

    //for (var i = 0; i < idDetails; i++) {
    //    var G = i + 1;
    //    var StyleID = $("#StyleProd").jqGrid('getCell', G, 'StyleID');
    //    var HProcess = $("#StyleProd").jqGrid('getCell', G, 'HProcess');
    //    //  BindStyle("DLLStyle-" + G, StyleID);        
    //    $("#DvStyle-" + G).jqxComboBox('val', StyleID);
    //    BindState = 1;
    //    //  $("#DvStyle-" + G).on('change', ChangeStyle("", G));      
    //    //$("#DvStyle-" + G).on('change', function (event) {

    //    //});

    //    //$("#DvStyle-" + G).on('change', function (event) {
    //    //    if (event.args) {
    //    //        var item = event.args.item;
    //    //        if (item) {
    //    //            ChangeStyle("", G);
    //    //        }
    //    //    }
    //    //});


    //    BindProcess("DLLProcess-" + G, HProcess);
    //}




    // });

    //$(".Style").on('change', function (event) {
    //    var CtrtlId = $(this).attr('id');
    //    OnChangeStyle(G, CtrtlId);
    //});


}

//function OnChangeStyle(Roid, DVCtrl) {
//    // if (BindState == 1) {

//    var DDLCtrl = DVCtrl.id;

//    var GG = "";
//    var St = $("#" + DDLCtrl).jqxComboBox('getSelectedItem').label;
//    var Sv = $("#" + DDLCtrl).jqxComboBox('getSelectedItem').value;

//    $("#StyleProd").jqGrid("setCell", Roid, "STYLENO", St);
//    $("#StyleProd").jqGrid("setCell", Roid, "StyleID", Sv);

//    BindKeyNumber(GG, Roid);
//    // }

//}

//function ChangeStyle(thisv, Roid) {
//    var GG = "";
//    var St = $("#DvStyle-" + Roid).jqxComboBox('getSelectedItem').label;
//    var Sv = $("#DvStyle-" + Roid).jqxComboBox('getSelectedItem').value;

//    $("#StyleProd").jqGrid("setCell", Roid, "STYLENO", St);
//    $("#StyleProd").jqGrid("setCell", Roid, "StyleID", Sv);


//    BindKeyNumber(GG, Roid);
//}

function BindProcess(ctrl, val) {
    var DDLDept = $("#DDLDept").find('option:selected').text();
    //$('.Process').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindProcess",
            contentType: "application/json; charset=utf-8",
            data: { Dept: JSON.stringify(DDLDept) },
            dataType: "json",
            success: function (response) {
                //$('.Process').append($("<option></option>").attr("value", 0).text(''));            
                //$.each(response.d, function () {
                //    $('.Process').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                //})

                if (ctrl != "") {
                    $('#' + ctrl).append($("<option></option>").attr("value", 0).text('-Select-'));
                    $.each(response.d, function () {
                        if (val.trim() == this.IDVAL.trim()) {
                            $('#' + ctrl).append("<option selected='selected' value='" + this.IDVAL + "'>" + this.VALUES + "</option>");
                        }
                        else
                            $('#' + ctrl).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                    })
                }
                else {
                    $('.Process').find('option').remove();
                    $.each(response.d, function () {
                        $('.Process').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                    })
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).done(function (p) {
            var idDetails = $("#StyleProd").getDataIDs();
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow1 = j + 1;
                var HProcess = $("#StyleProd").jqGrid('getCell', CurrRow1, 'HProcess');
                $('#DLLProcess-' + CurrRow1).val(HProcess.trim()).attr('selected', 'selected')

            }
        });
}

function GetSelectedValue(Dropdown) {

    var SelectedValue = '0';

    var items = $("#" + Dropdown).igCombo('selectedItems');

    if (items != null) {
        $.each(items, function (index) {
            SelectedValue = items[index].data.DataId;
        });
    }

    return SelectedValue;
}

function BindKeyNumber(LineNo, RowId) {

    var HCompcode = $("#HCompCode").val();
    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    //var Style = $("#DLLStyle-" + RowId).find('option:selected').val();
    //var Style = $("#DvStyle-" + RowId).jqxComboBox('getSelectedItem').value;

    var Style = GetSelectedValue("DvStyle-" + RowId);

    var Shift = $("#DDLSHifr").find('option:selected').text();

    $('#DLLKeyNumber-' + RowId).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/Bindkeynumber",
            contentType: "application/json; charset=utf-8",
            data: {
                CompCode: JSON.stringify(DDLUnit), LineNo: JSON.stringify(0), Date: JSON.stringify(Date), Dept: JSON.stringify(DDLDept)
                , Style: JSON.stringify(Style), Shift: JSON.stringify(Shift)
            },
            dataType: "json",
            success: function (response) {

                var keyNo = $("#StyleProd").jqGrid('getCell', RowId, 'keyNo');
                $('#DLLKeyNumber-' + RowId).find('option').remove();
                $('#DLLKeyNumber-' + RowId).append($("<option></option>").attr("value", 0).text('-Select-'));
                $.each(response.d, function () {
                    if (this.IDVAL == keyNo) {
                        $('#DLLKeyNumber-' + RowId).append($("<option value=" + this.IDVAL + " selected='selected' >" + this.VALUES + "</option>"));
                    }
                    else if (this.IDVAL == LineNo) {
                        $('#DLLKeyNumber-' + RowId).append($("<option value=" + this.IDVAL + " selected='selected' >" + this.VALUES + "</option>"));
                    }
                    else
                        $('#DLLKeyNumber-' + RowId).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).done(function (p) {
            BindItem(RowId);
        });

}

function BindLine(RowId, LineId) {

    var HCompcode = $("#HCompCode").val();
    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();
   
    var Shift = $("#DDLSHifr").find('option:selected').text();

    $('#dll_Line' + RowId).find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindLine",
            contentType: "application/json; charset=utf-8",
            data: {
                CompCode: JSON.stringify(DDLUnit), LineNo: JSON.stringify(0), Date: JSON.stringify(Date), Dept: JSON.stringify(DDLDept)
                , Style: JSON.stringify(0), KEY_NUMBER: JSON.stringify(''), Shift: JSON.stringify(Shift)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (this.IDVAL == LineId) {
                        $('#dll_Line-' + RowId).append($("<option value='" + this.IDVAL + "' selected='selected' >" + this.VALUES + "</option>"));
                    }
                    else
                        $('#dll_Line-' + RowId).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}


function BindItem(RowId) {

    var HCompcode = $("#HCompCode").val();
    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    //var Style = $("#DLLStyle-" + RowId).find('option:selected').val();
    //var Style = $("#DvStyle-" + RowId).jqxComboBox('getSelectedItem').value;
    var Style = GetSelectedValue("DvStyle-" + RowId);
    var KEY_NUMBER = $("#DLLKeyNumber-" + RowId).find('option:selected').val();

    var Shift = $("#DDLSHifr").find('option:selected').text();

    $('#DLLItem-' + RowId).find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDESCRIPTION",
            contentType: "application/json; charset=utf-8",
            data: {
                CompCode: JSON.stringify(DDLUnit), LineNo: JSON.stringify(0), Date: JSON.stringify(Date), Dept: JSON.stringify(DDLDept)
                , Style: JSON.stringify(Style), KEY_NUMBER: JSON.stringify(KEY_NUMBER), Shift: JSON.stringify(Shift)
            },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    var DESCRIPTION = $("#StyleProd").jqGrid('getCell', RowId, 'DESCRIPTION');
                    if (this.IDVAL == DESCRIPTION) {
                        $('#DLLItem-' + RowId).append($("<option value='" + this.IDVAL + "' selected='selected' >" + this.VALUES + "</option>"));
                    }
                    else
                        $('#DLLItem-' + RowId).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });



}

function GetTarGetMerchentCost(RowId) {

    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    //  var Style = $("#DLLStyle-" + RowId).find('option:selected').val();
    //var Style = $("#DvStyle-" + RowId).jqxComboBox('getSelectedItem').value;
    var Style = GetSelectedValue("DvStyle-" + RowId);

    var KEY_NUMBER = $("#DLLKeyNumber-" + RowId).find('option:selected').val();
    $('#txtTargetCost1-' + RowId).val('')
    $.ajax(
        {
            type: "GET",
            url: URL + "/GetTarGetMerchentCost",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(DDLUnit), Style: JSON.stringify(Style), KEY_NUMBER: JSON.stringify(KEY_NUMBER) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#txtTargetCost1-' + RowId).val(this.IDVAL)
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        })

}

function GetQtySmV(RowId) {


    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    //var Style = $("#DLLStyle-" + RowId).find('option:selected').val();
    //var Style = $("#DvStyle-" + RowId).jqxComboBox('getSelectedItem').value;
    var Style = GetSelectedValue("DvStyle-" + RowId);
    var KEY_NUMBER = $("#DLLKeyNumber-" + RowId).find('option:selected').val();
    $('#txtTargetCost1-' + RowId).val('')
    $.ajax(
        {
            type: "GET",
            url: URL + "/GetQtySmV",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(DDLUnit), Style: JSON.stringify(Style), KEY_NUMBER: JSON.stringify(KEY_NUMBER) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $("#txtQyt1-" + RowId).val(this.IDVAL)
                    $("#StyleProd").jqGrid("setCell", RowId, "SMV", this.ID);

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        })

    GetTarGetMerchentCost(RowId)
}

function ReBindStyle() {
    var idDetails = $("#StyleProd").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow1 = j + 1;
        var StyleID = $("#StyleProd").jqGrid('getCell', CurrRow1, 'StyleID');
        $('#DLLStyle-' + CurrRow1).find("option:selected").val(StyleID);//.attr('selected', 'selected');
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
////////
function restrictInputOnlyNumber(myfield, e) {

    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57) || $(myfield).val().indexOf('.') != -1) {
        //display error message
        $("#errmsg").html("Digits Only").show().fadeOut("slow");
        return false;
    }
    return true;
}

function restrictInput(myfield, e) {

    if ($(myfield).val() == "SAM") {
        if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57) || $(myfield).val().indexOf('.') != -1) {
            //display error message
            $("#errmsg").html("Digits Only").show().fadeOut("slow");
            return false;
        }
    } else {
        //if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57) || $(myfield).val().indexOf('.') != -1) {
        //    //display error message
        //    $("#errmsg").html("Digits Only").show().fadeOut("slow");
        //    return false;
        //}
        var charCode = (e.which) ? e.which : e.keyCode;
        if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57)) {
            return false;
        }
        else {
            var parts = e.srcElement.value.split('.');
            if (parts.length > 1 && charCode == 46) {
                return false;
            }
            return true;
        }
    }
}

function restrictInputsam(myfield, event) {
    var charCode = (event.which) ? event.which : event.keyCode;
    if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false;
    }
    else {
        var parts = event.srcElement.value.split('.');
        if (parts.length > 1 && charCode == 46) {
            return false;
        }
        return true;
    }
}

function IECalculation(thisval, Col, Id) {

    var rcol1 = 0, rcol2 = 0, rcol3 = 0, rcol4 = 0, rcol5 = 0, rcol6 = 0, rcol7 = 0, rcol8 = 0, rcol9 = 0, rcol10 = 0, rcol11 = 0, rcol12 = 0, rcol13 = 0, rcol14 = 0
        , rcol15 = 0, rcol16 = 0, rcol17 = 0, rcol18 = 0, rcol19 = 0, rcol20 = 0, rcol21 = 0, rcol22 = 0, rcol23 = 0, rcol24 = 0, rcol25 = 0, rcol26 = 0, rcol27 = 0
        , rcol28 = 0

    var FinalVal = 0; ZeroCal = 0;

    //  ChangeWorkingRowCOlor(Id);

    var idDetails = $("#IEManPower").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
        if (descrip2 != "TARGET EFF% GIVEN BY IE" && descrip2 != "SAM" && descrip2 != "WORKING HOURS" && descrip2 != "WORKING HOURS(OT)" && descrip2.trim() != "QTY PRODUCED"
            && descrip2.trim() != "CONSUMABLE COST" && descrip2.trim() != "STYLES" && descrip2.trim() != "TARGET QTY" && descrip2.trim() != "ACTUAL EFF%") {

            var Icol1 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol2 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol3 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol4 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol5 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol6 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol7 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol8 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol9 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol10 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol11 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol12 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol13 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol14 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol15 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol16 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol17 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol18 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol19 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol20 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol21 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol22 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol23 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol24 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol25 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol26 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol27 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
            var Icol28 = typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()


            rcol1 += parseFloat(Icol1)
            rcol2 += parseFloat(Icol2)
            rcol3 += parseFloat(Icol3)
            rcol4 += parseFloat(Icol4)
            rcol5 += parseFloat(Icol5)
            rcol6 += parseFloat(Icol6)
            rcol7 += parseFloat(Icol7)
            rcol8 += parseFloat(Icol8)
            rcol9 += parseFloat(Icol9)
            rcol10 += parseFloat(Icol10)
            rcol11 += parseFloat(Icol11)
            rcol12 += parseFloat(Icol12)
            rcol13 += parseFloat(Icol13)
            rcol14 += parseFloat(Icol14)
            rcol15 += parseFloat(Icol15)
            rcol16 += parseFloat(Icol16)
            rcol17 += parseFloat(Icol17)
            rcol18 += parseFloat(Icol18)
            rcol19 += parseFloat(Icol19)
            rcol20 += parseFloat(Icol20)
            rcol21 += parseFloat(Icol21)
            rcol22 += parseFloat(Icol22)
            rcol23 += parseFloat(Icol23)
            rcol24 += parseFloat(Icol24)
            rcol25 += parseFloat(Icol25)
            rcol26 += parseFloat(Icol26)
            rcol27 += parseFloat(Icol27)
            rcol28 += parseFloat(Icol28)


        }

        if (descrip2.trim() == "GRAND TOTAL") {

            $("#lblcol" + Col + "-" + CurrRow).text(rcol1)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol2)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol3)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol4)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol5)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol6)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol7)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol8)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol9)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol10)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol11)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol12)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol13)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol14)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol15)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol16)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol17)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol18)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol19)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol20)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol21)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol22)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol23)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol24)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol25)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol26)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol27)
            $("#lblcol" + Col + "-" + CurrRow).text(rcol28)


        }

    }

    ClaSecondGrid(thisval, Id, FinalVal, Col);

    AutoWorking();

    // CalTARGETPCS(0, 0, 0)
    //ACTUALEFF(0, 0, 0)

    TotalCost();
    ADDLFIXEDCOSTONLINE();
    AVGCOSTPERGERMENT();

}

function BindStyleGrid(thisval, cal, Id) {
    $("#HStyle").val(Id);
    $("#HStyleCol").val(cal);

    var IEManPower = $("#IEManPower").jqGrid('getCell', Id, 'descrip2');
    if (IEManPower == "STYLES") {

        StyleProdCnt = jQuery("#StyleProd").getDataIDs().length;
        if (StyleProdCnt == 0) {
            // StyleProd("", 0);
        }

        if ($("#btnApproved").val() != 'Un-Approved') {

            var LineNo = $("#Htxtcol" + cal + "-" + Id).val();
            var Style = $("#txtcol" + cal + "-" + Id).val();
            //            var HStyle = $("#HStyletxtcol" + cal + "-" + Id).val();

            var HStyle = $("#HStyletxtcol" + cal).val();

            if (HStyle == "") {


                IEDialog(LineNo)
                var SSplit = "";
                var S = "";

                SSplit = Style.split('(')
                S = SSplit[0];
                StyleProd(LineNo, S.trim())
                //  setTimeout(function () {                  
                //   BindStyleCall();
                //  }, 1000)

            } else {

                var idDetails = 0;
                IEDialog(LineNo);

                jQuery("#StyleProd").jqGrid('clearGridData');
                idDetails = jQuery("#StyleProd").getDataIDs().length;
                var Incren = idDetails + 1;
                var mydata = AgninCopy(HStyle);
                for (var i = 0; i <= mydata.length; i++) {
                    jQuery("#StyleProd").jqGrid('addRowData', i + Incren, mydata[i]);

                    if (mydata.length == i)
                        BindStyleCall();
                }

                // BindStyleCall();

                //idDetails = jQuery("#StyleProd").getDataIDs().length;
                //setTimeout(function () {
                //    //jQuery("#StyleProd").jqGrid('clearGridData');
                //    var Incren = idDetails + 1;
                //    var mydata = AgninCopy(HStyle);
                //    for (var i = 0; i <= mydata.length; i++) {
                //        jQuery("#StyleProd").jqGrid('addRowData', i + Incren, mydata[i]);

                //    }
                //    //for (var L = 0; L < mydata.length; L++) {
                //    //    var FF = L + 1;
                //    //    BindStyle(FF, 0)
                //    //}
                //}, 2000)

            }
        }
    }
}

function IELinkStyle(thisval, cal, Id) {

    var dfd = $.Deferred();
    // Add handlers to be called when dfd is resolved
    dfd

        //    .done(BindStyleGrid(thisval, cal, Id).done(BindStyleCall).done(function () {
        //    alert("asa");
        //    var idDetails = $("#StyleProd").getDataIDs();
        //    for (var i = 0; i < idDetails; i++) {
        //        var G = i + 1;
        //        SelectDropDown(G, "");
        //    }
        //}))

        .done(BindStyleGrid(thisval, cal, Id));//, BindStyleCall)
    // , function () {

    //    var idDetails = $("#StyleProd").getDataIDs();
    //    for (var i = 0; i < idDetails; i++) {
    //        var G = i + 1;

    //        SelectDropDown(G, "");
    //        //if (G == 1) {
    //        //    $("#txtPer1-" + G).val(ff);
    //        //}
    //    }
    //})



    // We can chain done methods, too


    dfd.resolve();

}

function BindStyleCall() {

    var ff = "100";
    // var idDetails = jQuery("#StyleProd").getDataIDs().length;

    // BindProcess();

    // var idDetails = jQuery("#StyleProd").getDataIDs().length;// $("#StyleProd").getDataIDs();

    BindStyle("DvStyle-", 0);



    //setTimeout(function () {
    //    for (var i = 0; i < idDetails; i++) {
    //        var G = i + 1;
    //        SelectDropDown(G, "");
    //        //if (G == 1) {
    //        //    $("#txtPer1-" + G).val(ff);
    //        //}
    //    }
    //}, 2000);
}

function AgninCopy(HStyle) {

    var GridJdata = new Array();
    var Arrindex = 0;
    var SDeails = HStyle.split('@');
    for (var j = 0; j < SDeails.length; j++) {
        var AllFields = SDeails[j].split('~');
        if (AllFields[0] != "" && AllFields[0] != "0") {
            GridJdata[Arrindex] = {
                "StyleDll": AllFields[0]
                , "KeyNumber": AllFields[1]
                , "Item": typeof AllFields[2] === "undefined" ? "" : AllFields[2]
                , "Process": AllFields[3]
                , "Qty": AllFields[4]
                , "Per": AllFields[5]
                , "mcno": AllFields[6]
                , "ConCost": AllFields[7]
                , "ConAbleCost": AllFields[8]
                , "SMV": AllFields[9]
                , "StyleID": AllFields[10]
                , "STYLENO": AllFields[11]
                , "keyNo": AllFields[12]
                , "DESCRIPTION": typeof AllFields[13] === "undefined" ? "" : AllFields[13]
                , "HProcess": AllFields[14]
                , "TarCostGivmerchent": AllFields[15]
                , "ContCostType": AllFields[16]
            }
        }
        Arrindex += 1;

    }
    return GridJdata;

}
//////// READY EVENT Button
function ButtonReadyEvent() {

    $("#btnRefresh").click(function () {
        //window.location.reload();
        if ($("#btnApproved").val() == "Approved") {
            BindHeader(1);
        }
    });

    $("#BtnAddnewrow").click(function () {
        Adnew = 1;
        var idDetails = jQuery("#StyleProd").getDataIDs().length;
        var Incren = idDetails + 1;
        var mydata = AddNewRowAddMode(Incren);

        var cal = $("#HStyleCol").val();
        var HStyle = $("#HStyletxtcol" + cal).val();
        BindState = 0;

        jQuery("#StyleProd").jqGrid('addRowData', Incren, mydata[0]);
        BindStyle("DvStyle-", Incren);
        $("#txtPer1-" + Incren).val(0);
        BindLine(Incren, 0);
        //for (var i = 0; i < mydata.length; i++) {
        //    jQuery("#StyleProd").jqGrid('addRowData', i + Incren, mydata[i]);
        //    BindStyle("DvStyle-", 0);
        //    $("#txtPer1-" + Incren).val(0);
        //}

    });

    //$("#BtnOk").click(function () {
    //    DontRefresh = 1;
    //    var HRowID = $("#HStyle").val()
    //    var Col = $("#HStyleCol").val()
    //    var Setprocess = "";
    //    var Style = "";
    //    var Process = "";
    //    var Qty = 0;
    //    var ccQty = 0;
    //    var targetCostmer = 0;
    //    var idDetails = $("#StyleProd").getDataIDs();
    //    var Length = idDetails.length;
    //    var Detil = "";
    //    for (var m = 0; m < idDetails.length; m++) {
    //        var RowID = m + 1;
    //        var StyleDll = $("#DLLStyle-" + RowID).find('option:selected').text()
    //        var KeyNumber = $("#DLLKeyNumber-" + RowID).find('option:selected').val()
    //        var Item = $("#DLLItem-" + RowID).find('option:selected').val()
    //        var Process = ($("#DLLProcess-" + RowID).find('option:selected').val() == "0" ? "" : $("#DLLProcess-" + RowID).find('option:selected').val())
    //        var Qty = $("#txtQyt1-" + RowID).val()
    //        var Per = $("#txtPer1-" + RowID).val()
    //        var mcno = $("#txtmcno1-" + RowID).val()
    //        var ConCost = $("#txtConCost1-" + RowID).val()
    //        var ConAbleCost = $("#txtConAbleCost1-" + RowID).val()
    //        var SMV = $('#StyleProd').jqGrid('getCell', RowID, 'SMV')
    //        var StyleID = $('#StyleProd').jqGrid('getCell', RowID, 'StyleID')
    //        var STYLENO = $('#StyleProd').jqGrid('getCell', RowID, 'STYLENO')
    //        var keyNo = $('#StyleProd').jqGrid('getCell', RowID, 'keyNo')
    //        var DESCRIPTION = $('#StyleProd').jqGrid('getCell', RowID, 'DESCRIPTION')
    //        var HProcess = $('#StyleProd').jqGrid('getCell', RowID, 'HProcess')
    //        var DDLDept = $("#DDLDept").find("option:selected").text();
    //        if (DDLDept == "SEWING") {
    //            targetCostmer = $("#txtTargetCost1-" + RowID).val()
    //        }

    //        Detil += StyleDll + '~' + KeyNumber + '~' + Item + '~' + Process + '~' + Qty + '~' + Per + '~' + mcno + '~' + ConCost + '~' + ConAbleCost + '~' + SMV + '~' + StyleID + '~' + STYLENO + '~' + keyNo + '~' + DESCRIPTION + '~' + HProcess + '~' + targetCostmer + '@';
    //    }

    //    //        $("#HStyletxtcol" + Col + "-" + HRowID).val(Detil);
    //    $("#HStyletxtcol" + Col).val(Detil);
    //    var DDLDept = $("#DDLDept").find('option:selected').text();
    //    for (var j = 0; j < idDetails.length; j++) {

    //        var CurrRow = j + 1;
    //       // var DLLStyle = $("#DLLStyle-" + CurrRow).find("option:selected").val();
    //        var DLLStyle = $("#DvStyle-" + CurrRow).jqxComboBox('getSelectedItem').value;
    //        if (DLLStyle == "" || DLLStyle == "0") {
    //            alert("Please Select Style!");
    //            return;
    //        }

    //        var TargetCost = $("#txtTargetCost1-" + CurrRow).val();
    //        var txtPer1 = $("#txtPer1-" + CurrRow).val();
    //        if (txtPer1 == "" || txtPer1 == "0") {
    //            alert("Please Eneter Percentage!")
    //            return false;
    //        }
    //        if (DDLDept == "SEWING") {
    //            if (TargetCost == "" || TargetCost == "0") {
    //                alert("Please Eneter Target Cost Given Merchant!")
    //                return
    //            }
    //        }

    //        if (CurrRow == 1) {
    //            var DLLProcess = $("#DLLProcess-" + CurrRow).val();
    //            var DQty = $("#txtQyt1-" + CurrRow).val()
    //            var txtConAbleCost = $("#txtConAbleCost1-" + CurrRow).val() == "" ? "0" : $("#txtConAbleCost1-" + CurrRow).val();
    //            ccQty = parseFloat(DQty) * parseFloat(txtConAbleCost)
    //            if (DLLProcess == "LINE SETTING") {
    //                Qty = "L/S"
    //            } else {
    //                Qty = DQty;
    //            }
    //        }

    //        var St = $("#DLLStyle-" + CurrRow).find('option:selected').text()
    //        var Pro = $("#DLLProcess-" + CurrRow).find('option:selected').text()
    //        if (Pro != "") {
    //            Process += Pro + ',';
    //        }
    //        if (St != "-Select-") {
    //            if (Length != 1) {
    //                Style += St + ',';
    //            } else {
    //                Style = St;
    //            }

    //        }
    //    }

    //    var idDetails = $("#IEManPower").getDataIDs();
    //    for (var k = 0; k < idDetails.length; k++) {
    //        var ID = k + 1;
    //        var descrip2 = $("#IEManPower").jqGrid('getCell', ID, 'descrip2');
    //        if (Process != "") {
    //            Setprocess = "(" + Process + ")";
    //        } else {
    //            Setprocess = "";
    //        }
    //        if (descrip2 == "STYLES") {
    //            $("#txtcol" + Col + "-" + ID).val(Style + Setprocess)
    //            $("#txtcol" + Col + "-" + ID).css('border', '1px solid red')
    //        }
    //        if (descrip2 == "CONSUMABLE COST") {
    //            // $("#txtcol" + Col + "-" + ID).val(ccQty)
    //        }
    //        if (descrip2 == "QTY PRODUCED") {
    //            if (Qty == "L/S") {
    //                $("#txtcol" + Col + "-" + ID).val(Qty)
    //            }
    //        }
    //    }
    //    $('#DivIEdetails').dialog("option", "show", { effect: "explode", pieces: 20, duration: 600 }).dialog("close");

    //})

    $("#btnAddSave").click(function () {
        var Type = 0;
        var btnAddSave = $("#btnAddSave").val();
        var btnApproved = $("#btnApproved").val();

        var DDLDept = $("#DDLDept").find('option:selected').text();
        if (DDLDept == "FINISHING") {
            var IE_Hour = $("#HIE_Hour").val();
            var Pads_Hour = $("#HPads_Hour").val();
            var MinPads_Hour = parseFloat(Pads_Hour) - (parseFloat(Pads_Hour) * 5 / 100);
            var MaxPads_Hour = parseFloat(Pads_Hour) + (parseFloat(Pads_Hour) * 5 / 100);
            if (IE_Hour > MaxPads_Hour || MinPads_Hour > IE_Hour) {
                alert("IE Hour : " + IE_Hour + "\n Pads Hour :" + Pads_Hour);
            }
        }

        if (btnApproved == "Approved") {
            if (btnAddSave == "Save") {
                Type = 1;
                if (DDLDept == "SEWING")
                    Insert_CST_TempStyle(Type);
                else
                    LineWiseManSave(Type);
            } else if (btnAddSave == "Update") {
                Type = 2;
                if (DDLDept == "SEWING")
                    Insert_CST_TempStyle(Type);
                else
                    LineWiseManSave(Type);
            }
            //            window.location.reload();
        }
    })
    $("#btnDelete").click(function () {
        DeleteAll();
    })
    $("#btnApproved").click(function () {
        var FindBtnVl = $(this).val();
        if (FindBtnVl == "Approved") {
            SaveApproveUnAProve(0)
        } else if (FindBtnVl == "Un-Approved") {
            SaveApproveUnAProve(1)
        }
    })
    $("#btnPrint").click(function () {
        var Dept = $("#DDLDept").find('option:selected').text();
        var Unit = $("#DDLUnit").find('option:selected').text();
        var SHifr = $("#DDLSHifr").find('option:selected').text();
        var Date = $("#txtdate").val();
        var url = "/Reports/IE_Men_Rpt.aspx?Date=" + Date + "&Shift=" + SHifr + "&Unit=" + Unit + "&Dept=" + Dept + "";
        window.open(url, 'popup_window322ippedDetai', 'width=1300,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
    })

}
////////
function AddNewRowAddMode(InCurrRow) {
    var GridJdata = new Array();
    var Arrindex = 0;
    GridJdata[Arrindex] = {
        "StyleDll": ""
        , "KeyNumber": ""
        , "Item": ""
        , "Process": ""
        , "Qty": ''
        , "Per": ""
        , "mcno": ''
        , "ConCost": ''
        , "ConAbleCost": ''
        , "SMV": ''
        , "Delete": ''
        , "StyleID": 0
        , "STYLENO": ''
        , "keyNo": ''
        , "DESCRIPTION": ''
        , "HProcess": ''
    }
    Arrindex += 1;

    return GridJdata;
}

function ChangeRowColor(gridName) {
    var idDetails = $("#" + gridName + "").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var descrip2 = $("#" + gridName + "").jqGrid('getCell', CurrRow, 'descrip2');
        if (descrip2 == "WORKING HOURS" || descrip2 == "WORKING HOURS(OT)") {
            $("#" + gridName + "").find("#" + CurrRow + "").css('background-color', 'rgb(86, 228, 239)');
        }
        else if (descrip2 == "RECOMMENDED") {
            $("#" + gridName + "").find("#" + CurrRow + "").css('background-color', 'rgb(223, 223, 248)');
            $("#" + gridName + "").find("#" + CurrRow + "").css('color', 'red');
        }
        else if (descrip2 == "STYLES" || descrip2 == "QTY PRODUCED") {
            $("#" + gridName + "").find("#" + CurrRow + "").css('background-color', 'rgb(223, 223, 248)');
            $("#" + gridName + "").find("#" + CurrRow + "").css('color', 'red');
            TOTALPROD(0, 0, 0, 0, 0, CurrRow)
        } else if (descrip2 == "OTHRES" || descrip2 == "GRAND TOTAL") {
            $("#" + gridName + "").find("#" + CurrRow + "").css('background-color', 'AliceBlue');
            $("#" + gridName + "").find("#" + CurrRow + "").css('color', 'DodgerBlue');
        }
        else {
            $("#" + gridName + "").find("#" + CurrRow + "").css('background-color', 'white');
            $("#" + gridName + "").find("#" + CurrRow + "").css('color', 'black');
        }
    }

}

function GetSelectedValueLabel(Dropdown) {

    var SelectedValue = '0';

    SelectedValue = $("#" + Dropdown).igCombo('text');
    return SelectedValue;
}

function IEDialog(LineNo) {

    jQuery("#StyleProd").jqGrid('hideCol', ["LineDll"]);

    $("#DivIEdetails").dialog({
        width: 1140,
        height: 400,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        title: "STYLE BREAKUP LINE NO:-<label id='lvllineno' style='font-weigth:bold'>" + LineNo + "</label>",
        beforeClose: function () {

            var idDetails = $("#StyleProd").getDataIDs();
            var TotalPer = 0;
            for (var i = 1; i <= idDetails.length; i++) {

                var RowID = i;
                // var StyleID = $("#DvStyle-" + RowID).jqxComboBox('getSelectedItem').value;
                var StyleID = GetSelectedValue("DvStyle-" + RowID);
                var KeyNumber = $("#DLLKeyNumber-" + RowID).find('option:selected').val();
                var DESCRIPTION = $("#DLLItem-" + RowID).find('option:selected').val();

                if (StyleID == "" || StyleID == "0") {
                    alert("Please Select Style!");
                    return false;
                }

                if (KeyNumber == "") {
                    alert("Please Select KeyNumber!");
                    return false;
                }

                if (DESCRIPTION == "") {
                    alert("Please Select Description!");
                    return false;
                }

                var Check = CheckValidKey_number(StyleID, KeyNumber);
                var number = Check.replace(/[^0-9]/g, '')

                if (number == 0)
                    return;


                if (parseFloat($("#txtPer1-" + i).val()) <= 0) {
                    alert("Invalid % !");
                    return false;
                }

                if (parseFloat($("#txtConCost1-" + i).val()) > 0 && $("#ddlContCostType-" + i).find("option:selected").val() == "") {
                    alert("Select Cont. Cost Type !");
                    return false;
                }

                if (parseFloat($("#txtConCost1-" + i).val()) <= 0 && $("#ddlContCostType-" + i).find("option:selected").val() != "") {
                    alert("Enter Cont. Cost!");
                    return false;
                }

                TotalPer += parseFloat($("#txtPer1-" + i).val());

                for (var j = 1; j <= idDetails.length; j++) {
                    if (i != j && 'FABRIC IN (MTRS)' != $("#DLLProcess-" + i).find('option:selected').val().trim()) {

                        if (StyleID == GetSelectedValue("DvStyle-" + j) &&  //StyleID == $("#DvStyle-" + j).jqxComboBox('getSelectedItem').value &&
                            KeyNumber == $("#DLLKeyNumber-" + j).find('option:selected').val() &&
                            DESCRIPTION == $("#DLLItem-" + j).find('option:selected').val() &&
                            'FABRIC IN (MTRS)' != $("#DLLProcess-" + j).find('option:selected').val().trim()
                        ) {

                            alert("Duplicate Record !");
                            return false;

                        }

                    }
                }

            }

            if (TotalPer < 100) {
                alert("total % can't be less than 100% ");
                return false;
            }

            if (TotalPer >= 101) {
                alert("total % can't be Greater than 100% ");
                return false;
            }

            DontRefresh = 1;
            var HRowID = $("#HStyle").val()
            var Col = $("#HStyleCol").val()
            var Setprocess = "";
            var Style = "";
            var Process = "";
            var Qty = 0;
            var ccQty = 0;
            var targetCostmer = 0;

            var Length = idDetails.length;
            var Detil = "";
            for (var m = 0; m < idDetails.length; m++) {
                var RowID = m + 1;
                //var StyleDll = $("#DLLStyle-" + RowID).find('option:selected').text()
                var StyleDll = GetSelectedValueLabel("DvStyle-" + RowID);// $("#DvStyle-" + RowID).jqxComboBox('getSelectedItem').label

                var KeyNumber = $("#DLLKeyNumber-" + RowID).find('option:selected').val()
                var Item = $("#DLLItem-" + RowID).find('option:selected').val()
                var Process = ($("#DLLProcess-" + RowID).find('option:selected').val() == "0" ? "" : $("#DLLProcess-" + RowID).find('option:selected').val())
                var Qty = $("#txtQyt1-" + RowID).val()
                var Per = $("#txtPer1-" + RowID).val()
                var mcno = $("#txtmcno1-" + RowID).val()
                var ConCost = $("#txtConCost1-" + RowID).val()
                var ConAbleCost = $("#txtConAbleCost1-" + RowID).val()
                var SMV = $('#StyleProd').jqGrid('getCell', RowID, 'SMV')
                //  var StyleID = $('#StyleProd').jqGrid('getCell', RowID, 'StyleID')
                //var STYLENO = $('#StyleProd').jqGrid('getCell', RowID, 'STYLENO')
                var StyleID = GetSelectedValue("DvStyle-" + RowID);//$("#DvStyle-" + RowID).jqxComboBox('getSelectedItem').value
                var STYLENO = GetSelectedValueLabel("DvStyle-" + RowID);//$("#DvStyle-" + RowID).jqxComboBox('getSelectedItem').label

                var keyNo = $('#StyleProd').jqGrid('getCell', RowID, 'keyNo')
                if (keyNo == "undefined")
                    keyNo = "";
                var DESCRIPTION = $('#StyleProd').jqGrid('getCell', RowID, 'DESCRIPTION')
                if (DESCRIPTION == "undefined")
                    DESCRIPTION = "";
                var HProcess = $('#StyleProd').jqGrid('getCell', RowID, 'HProcess')
                var DDLDept = $("#DDLDept").find("option:selected").text();
                if (DDLDept == "SEWING") {
                    targetCostmer = $("#txtTargetCost1-" + RowID).val()
                }

                var ContCostType = $("#ddlContCostType-" + RowID).find('option:selected').val()

                Detil += StyleDll + '~' + KeyNumber + '~' + Item + '~' + Process + '~' + Qty + '~' + Per + '~' + mcno + '~' + ConCost + '~' + ConAbleCost + '~' + SMV + '~' + StyleID + '~' + STYLENO + '~' + keyNo + '~' + DESCRIPTION + '~' + HProcess + '~' + targetCostmer + '~' + ContCostType + '@';

            }

            $("#HStyletxtcol" + Col).val(Detil);
            //$("#HStyletxtcol" + Col + "-" + HRowID).val(Detil);
            var DDLDept = $("#DDLDept").find('option:selected').text();
            Qty = 0;
            var LS = '';
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                // var DLLStyle = $("#DLLStyle-" + CurrRow).find("option:selected").val();

                var DLLStyle = GetSelectedValue("DvStyle-" + CurrRow);// $("#DvStyle-" + CurrRow).jqxComboBox('getSelectedItem').value
                if (DLLStyle == "" || DLLStyle == "0") {
                    alert("Please Select Style!");
                    return false;
                }
                var TargetCost = $("#txtTargetCost1-" + CurrRow).val();
                var txtPer1 = $("#txtPer1-" + CurrRow).val();
                if (txtPer1 == "" || txtPer1 == "0") {
                    alert("Please Enter Percentage!")
                    return false;
                }
                //if (DDLDept == "SEWING") {
                //    if (TargetCost == "" || TargetCost == "0") {
                //        alert("Please Eneter Target Cost Given Merchant!")
                //        return false;
                //    }
                //}

                //if (CurrRow == 1) {
                var Process = ($("#DLLProcess-" + CurrRow).find('option:selected').val() == "0" ? "" : $("#DLLProcess-" + CurrRow).find('option:selected').val())

                var DLLProcess = $("#DLLProcess-" + CurrRow).val();
                var DQty = $("#txtQyt1-" + CurrRow).val()
                var txtConAbleCost = $("#txtConAbleCost1-" + CurrRow).val() == "" ? "0" : $("#txtConAbleCost1-" + CurrRow).val();

                //&& parseInt(Qty) == 0
                if (DLLProcess == "LINE SETTING" && (DQty == "" || DQty == "0") && parseInt(Qty) == 0) {
                    LS = "L/S"
                } else {
                    if (Qty != "L/S")//&& Process != 'FABRIC IN (MTRS)'
                        Qty = parseFloat(Qty) + parseFloat((DQty == "" ? "0" : DQty));
                }
                //}
                ccQty = parseFloat(Qty) * parseFloat(txtConAbleCost);

                // var St = $("#DLLStyle-" + CurrRow).find('option:selected').text()
                var St = GetSelectedValueLabel("DvStyle-" + CurrRow);// $("#DvStyle-" + CurrRow).jqxComboBox('getSelectedItem').label
                // var Pro = $("#DLLProcess-" + CurrRow).find('option:selected').text()
                Process = '';
                if (DLLProcess != "" && DLLProcess != "0") {
                    Process = '(' + DLLProcess + ')';
                }
                if (St != "-Select-") {
                    if (Length != 1) {
                        Style += St + Process + ',';
                    } else {
                        Style = St + Process;
                    }

                    //if (Length != 1) {
                    //    Style += St + "(" + DLLProcess + ")" + ',';
                    //} else {
                    //    Style = St;
                    //}

                }
            }

            var idDetails = $("#IEManPower").getDataIDs();
            for (var k = 0; k < idDetails.length; k++) {
                var ID = k + 1;
                var descrip2 = $("#IEManPower").jqGrid('getCell', ID, 'descrip2');
                //if (Process != "") {
                //    Setprocess = "(" + Process + ")";
                //} else {
                //    Setprocess = "";
                //}
                if (descrip2 == "STYLES") {
                    $("#txtcol" + Col + "-" + ID).val(Style + Setprocess)
                    $("#txtcol" + Col + "-" + ID).css('border', '1px solid red')
                }
                if (descrip2 == "CONSUMABLE COST") {
                    //if (Qty != "L/S")
                    $("#txtcol" + Col + "-" + ID).val(ccQty);
                }
                if (descrip2 == "QTY PRODUCED") {
                    if (LS == "L/S" && parseInt(Qty) == 0) {
                        $("#txtcol" + Col + "-" + ID).val(LS);
                    }
                    else {
                        // if (Qty == "L/S") {
                        $("#txtcol" + Col + "-" + ID).val(Qty);
                        // }
                    }
                }
            }

            GetCalculatedData(Col);
            //   $('#DivIEdetails').dialog("option", "show", { effect: "explode", pieces: 20, duration: 600 }).dialog("close");

        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

    // $('#DivIEdetails').dialog("option", "show", { effect: "explode", pieces: 20, duration: 600 }).dialog("open");
}

function calcAllocated(Id) {
    var col1 = 0, col2 = 0, col3 = 0, col4 = 0, col5 = 0, col6 = 0, col7 = 0, col8 = 0, col9 = 0, col10 = 0, col11 = 0, col12 = 0, col13 = 0, col14 = 0, col15 = 0
        , col16 = 0, col17 = 0, col18 = 0, col19 = 0, col20 = 0, col21 = 0, col22 = 0, col23 = 0, col24 = 0, col25 = 0, col26 = 0, col27 = 0, col28 = 0, ZeroCal = 0, otval = 0;


    if ($("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "OTHRES"
        || $("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "GRAND TOTAL"
        || $("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "LINE COST"
        || $("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "ADDL. FIXED COST ON LINE"
    ) {
        col1 = $("#lblcol1-" + Id).text() == "" ? "0" : $("#lblcol1-" + Id).text();
        col2 = $("#lblcol2-" + Id).text() == "" ? "0" : $("#lblcol2-" + Id).text();
        col3 = $("#lblcol3-" + Id).text() == "" ? "0" : $("#lblcol3-" + Id).text();
        col4 = $("#lblcol4-" + Id).text() == "" ? "0" : $("#lblcol4-" + Id).text();
        col5 = $("#lblcol5-" + Id).text() == "" ? "0" : $("#lblcol5-" + Id).text();
        col6 = $("#lblcol6-" + Id).text() == "" ? "0" : $("#lblcol6-" + Id).text();
        col7 = $("#lblcol7-" + Id).text() == "" ? "0" : $("#lblcol7-" + Id).text();
        col8 = $("#lblcol8-" + Id).text() == "" ? "0" : $("#lblcol8-" + Id).text();
        col9 = $("#lblcol9-" + Id).text() == "" ? "0" : $("#lblcol9-" + Id).text();
        col10 = $("#lblcol10-" + Id).text() == "" ? "0" : $("#lblcol10-" + Id).text();
        col11 = $("#lblcol11-" + Id).text() == "" ? "0" : $("#lblcol11-" + Id).text();
        col12 = $("#lblcol12-" + Id).text() == "" ? "0" : $("#lblcol12-" + Id).text();
        col13 = $("#lblcol13-" + Id).text() == "" ? "0" : $("#lblcol13-" + Id).text();
        col14 = $("#lblcol14-" + Id).text() == "" ? "0" : $("#lblcol14-" + Id).text();
        col15 = $("#lblcol15-" + Id).text() == "" ? "0" : $("#lblcol15-" + Id).text();
        col16 = $("#lblcol16-" + Id).text() == "" ? "0" : $("#lblcol16-" + Id).text();
        col17 = $("#lblcol17-" + Id).text() == "" ? "0" : $("#lblcol17-" + Id).text();
        col18 = $("#lblcol18-" + Id).text() == "" ? "0" : $("#lblcol18-" + Id).text();
        col19 = $("#lblcol19-" + Id).text() == "" ? "0" : $("#lblcol19-" + Id).text();
        col20 = $("#lblcol20-" + Id).text() == "" ? "0" : $("#lblcol20-" + Id).text();
        col21 = $("#lblcol21-" + Id).text() == "" ? "0" : $("#lblcol21-" + Id).text();
        col22 = $("#lblcol22-" + Id).text() == "" ? "0" : $("#lblcol22-" + Id).text();
        col23 = $("#lblcol23-" + Id).text() == "" ? "0" : $("#lblcol23-" + Id).text();
        col24 = $("#lblcol24-" + Id).text() == "" ? "0" : $("#lblcol24-" + Id).text();
        col25 = $("#lblcol25-" + Id).text() == "" ? "0" : $("#lblcol25-" + Id).text();
        col26 = $("#lblcol26-" + Id).text() == "" ? "0" : $("#lblcol26-" + Id).text();
        col27 = $("#lblcol27-" + Id).text() == "" ? "0" : $("#lblcol27-" + Id).text();
        col28 = $("#lblcol28-" + Id).text() == "" ? "0" : $("#lblcol28-" + Id).text();
    }
    else {
        col1 = ($("#txtcol1-" + Id).val() == "" || $("#txtcol1-" + Id).val() == "L/S" || $("#txtcol1-" + Id).val() == "NaN") ? "0" : $("#txtcol1-" + Id).val();
        col2 = ($("#txtcol2-" + Id).val() == "" || $("#txtcol2-" + Id).val() == "L/S" || $("#txtcol2-" + Id).val() == "NaN") ? "0" : $("#txtcol2-" + Id).val();
        col3 = ($("#txtcol3-" + Id).val() == "" || $("#txtcol3-" + Id).val() == "L/S" || $("#txtcol3-" + Id).val() == "NaN") ? "0" : $("#txtcol3-" + Id).val();
        col4 = ($("#txtcol4-" + Id).val() == "" || $("#txtcol4-" + Id).val() == "L/S" || $("#txtcol4-" + Id).val() == "NaN") ? "0" : $("#txtcol4-" + Id).val();
        col5 = ($("#txtcol5-" + Id).val() == "" || $("#txtcol5-" + Id).val() == "L/S" || $("#txtcol5-" + Id).val() == "NaN") ? "0" : $("#txtcol5-" + Id).val();
        col6 = ($("#txtcol6-" + Id).val() == "" || $("#txtcol6-" + Id).val() == "L/S" || $("#txtcol6-" + Id).val() == "NaN") ? "0" : $("#txtcol6-" + Id).val();
        col7 = ($("#txtcol7-" + Id).val() == "" || $("#txtcol7-" + Id).val() == "L/S" || $("#txtcol7-" + Id).val() == "NaN") ? "0" : $("#txtcol7-" + Id).val();
        col8 = ($("#txtcol8-" + Id).val() == "" || $("#txtcol8-" + Id).val() == "L/S" || $("#txtcol8-" + Id).val() == "NaN") ? "0" : $("#txtcol8-" + Id).val();
        col9 = ($("#txtcol9-" + Id).val() == "" || $("#txtcol9-" + Id).val() == "L/S" || $("#txtcol9-" + Id).val() == "NaN") ? "0" : $("#txtcol9-" + Id).val();
        col10 = ($("#txtcol10-" + Id).val() == "" || $("#txtcol10-" + Id).val() == "L/S" || $("#txtcol10-" + Id).val() == "NaN") ? "0" : $("#txtcol10-" + Id).val();
        col11 = ($("#txtcol11-" + Id).val() == "" || $("#txtcol11-" + Id).val() == "L/S" || $("#txtcol11-" + Id).val() == "NaN") ? "0" : $("#txtcol11-" + Id).val();
        col12 = ($("#txtcol12-" + Id).val() == "" || $("#txtcol12-" + Id).val() == "L/S" || $("#txtcol12-" + Id).val() == "NaN") ? "0" : $("#txtcol12-" + Id).val();
        col13 = ($("#txtcol13-" + Id).val() == "" || $("#txtcol13-" + Id).val() == "L/S" || $("#txtcol13-" + Id).val() == "NaN") ? "0" : $("#txtcol13-" + Id).val();
        col14 = ($("#txtcol14-" + Id).val() == "" || $("#txtcol14-" + Id).val() == "L/S" || $("#txtcol14-" + Id).val() == "NaN") ? "0" : $("#txtcol14-" + Id).val();
        col15 = ($("#txtcol15-" + Id).val() == "" || $("#txtcol15-" + Id).val() == "L/S" || $("#txtcol15-" + Id).val() == "NaN") ? "0" : $("#txtcol15-" + Id).val();
        col16 = ($("#txtcol16-" + Id).val() == "" || $("#txtcol16-" + Id).val() == "L/S" || $("#txtcol16-" + Id).val() == "NaN") ? "0" : $("#txtcol16-" + Id).val();
        col17 = ($("#txtcol17-" + Id).val() == "" || $("#txtcol17-" + Id).val() == "L/S" || $("#txtcol17-" + Id).val() == "NaN") ? "0" : $("#txtcol17-" + Id).val();
        col18 = ($("#txtcol18-" + Id).val() == "" || $("#txtcol18-" + Id).val() == "L/S" || $("#txtcol18-" + Id).val() == "NaN") ? "0" : $("#txtcol18-" + Id).val();
        col19 = ($("#txtcol19-" + Id).val() == "" || $("#txtcol19-" + Id).val() == "L/S" || $("#txtcol19-" + Id).val() == "NaN") ? "0" : $("#txtcol19-" + Id).val();
        col20 = ($("#txtcol20-" + Id).val() == "" || $("#txtcol20-" + Id).val() == "L/S" || $("#txtcol20-" + Id).val() == "NaN") ? "0" : $("#txtcol20-" + Id).val();
        col21 = ($("#txtcol21-" + Id).val() == "" || $("#txtcol21-" + Id).val() == "L/S" || $("#txtcol21-" + Id).val() == "NaN") ? "0" : $("#txtcol21-" + Id).val();
        col22 = ($("#txtcol22-" + Id).val() == "" || $("#txtcol22-" + Id).val() == "L/S" || $("#txtcol22-" + Id).val() == "NaN") ? "0" : $("#txtcol22-" + Id).val();
        col23 = ($("#txtcol23-" + Id).val() == "" || $("#txtcol23-" + Id).val() == "L/S" || $("#txtcol23-" + Id).val() == "NaN") ? "0" : $("#txtcol23-" + Id).val();
        col24 = ($("#txtcol24-" + Id).val() == "" || $("#txtcol24-" + Id).val() == "L/S" || $("#txtcol24-" + Id).val() == "NaN") ? "0" : $("#txtcol24-" + Id).val();
        col25 = ($("#txtcol25-" + Id).val() == "" || $("#txtcol25-" + Id).val() == "L/S" || $("#txtcol25-" + Id).val() == "NaN") ? "0" : $("#txtcol25-" + Id).val();
        col26 = ($("#txtcol26-" + Id).val() == "" || $("#txtcol26-" + Id).val() == "L/S" || $("#txtcol26-" + Id).val() == "NaN") ? "0" : $("#txtcol26-" + Id).val();
        col27 = ($("#txtcol27-" + Id).val() == "" || $("#txtcol27-" + Id).val() == "L/S" || $("#txtcol27-" + Id).val() == "NaN") ? "0" : $("#txtcol27-" + Id).val();
        col28 = ($("#txtcol28-" + Id).val() == "" || $("#txtcol28-" + Id).val() == "L/S" || $("#txtcol28-" + Id).val() == "NaN") ? "0" : $("#txtcol28-" + Id).val();
    }

    var FinalVal = parseFloat(col1) + parseFloat(col2) + parseFloat(col3) + parseFloat(col4) + parseFloat(col5) + parseFloat(col6) + parseFloat(col7)
        + parseFloat(col8) + parseFloat(col9) + parseFloat(col10) + parseFloat(col11) + parseFloat(col12) + parseFloat(col13) + parseFloat(col14) + parseFloat(col15)
        + parseFloat(col16) + parseFloat(col17) + parseFloat(col18) + parseFloat(col19) + parseFloat(col20) + parseFloat(col21) + parseFloat(col22) + parseFloat(col23)
        + parseFloat(col24) + parseFloat(col25) + parseFloat(col26) + parseFloat(col27) + parseFloat(col28);

    var FPads = parseFloat($("#IEManPower2").jqGrid('getCell', Id, 'Pads') == "" ? 0 : $("#IEManPower2").jqGrid('getCell', Id, 'Pads'));

    if (typeof FinalVal === 'undefined'
        || $("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == 'STYLES'
        || $("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == 'AVG. COST PER GERMENT')
        FinalVal = "";

    $("#lblal-" + Id).text(FinalVal);

    if ($("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "OPERATOR(OT)") {
        $("#txtOtherOT-" + (Id - 1)).val(FinalVal);
    }

    validOTEmployee(Id, 1);

    if (FinalVal <= FPads) {
        var FixPads = parseFloat - parseFloat(FinalVal == "" ? 0 : FinalVal);
        if ($("#IEManPower2").jqGrid('getCell', Id, 'descrip2') != "OPERATOR(OT)") {
            $("#IEManPower2").jqGrid('setCell', Id, 'FixPads', FixPads);
            validOTEmployee(Id, 2);
        }
    }
    else {
        $("#IEManPower2").jqGrid('setCell', Id, 'FixPads', 0);
        validOTEmployee(Id, 2);
    }

}

function ClaSecondGrid(thisval, Id, RFinalVal, Col) {

    var col1 = 0, col2 = 0, col3 = 0, col4 = 0, col5 = 0, col6 = 0, col7 = 0, col8 = 0, col9 = 0, col10 = 0, col11 = 0, col12 = 0, col13 = 0, col14 = 0, col15 = 0
        , col16 = 0, col17 = 0, col18 = 0, col19 = 0, col20 = 0, col21 = 0, col22 = 0, col23 = 0, col24 = 0, col25 = 0, col26 = 0, col27 = 0, col28 = 0, ZeroCal = 0,
        WHour = 0, otval = 0;

    if ($("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "OTHRES"
        || $("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "GRAND TOTAL"
        || $("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "ADDL. FIXED COST ON LINE"
        || $("#IEManPower2").jqGrid('getCell', Id, 'descrip2') == "LINE COST"
    ) {
        col1 = $("#txtcol1-" + Id).text() == "" ? "0" : $("#txtcol1-" + Id).text();
        col2 = $("#txtcol2-" + Id).text() == "" ? "0" : $("#txtcol2-" + Id).text();
        col3 = $("#txtcol3-" + Id).text() == "" ? "0" : $("#txtcol3-" + Id).text();
        col4 = $("#txtcol4-" + Id).text() == "" ? "0" : $("#txtcol4-" + Id).text();
        col5 = $("#txtcol5-" + Id).text() == "" ? "0" : $("#txtcol5-" + Id).text();
        col6 = $("#txtcol6-" + Id).text() == "" ? "0" : $("#txtcol6-" + Id).text();
        col7 = $("#txtcol7-" + Id).text() == "" ? "0" : $("#txtcol7-" + Id).text();
        col8 = $("#txtcol8-" + Id).text() == "" ? "0" : $("#txtcol8-" + Id).text();
        col9 = $("#txtcol9-" + Id).text() == "" ? "0" : $("#txtcol9-" + Id).text();
        col10 = $("#txtcol10-" + Id).text() == "" ? "0" : $("#txtcol10-" + Id).text();
        col11 = $("#txtcol11-" + Id).text() == "" ? "0" : $("#txtcol11-" + Id).text();
        col12 = $("#txtcol12-" + Id).text() == "" ? "0" : $("#txtcol12-" + Id).text();
        col13 = $("#txtcol13-" + Id).text() == "" ? "0" : $("#txtcol13-" + Id).text();
        col14 = $("#txtcol14-" + Id).text() == "" ? "0" : $("#txtcol14-" + Id).text();
        col15 = $("#txtcol15-" + Id).text() == "" ? "0" : $("#txtcol15-" + Id).text();
        col16 = $("#txtcol16-" + Id).text() == "" ? "0" : $("#txtcol16-" + Id).text();
        col17 = $("#txtcol17-" + Id).text() == "" ? "0" : $("#txtcol17-" + Id).text();
        col18 = $("#txtcol18-" + Id).text() == "" ? "0" : $("#txtcol18-" + Id).text();
        col19 = $("#txtcol19-" + Id).text() == "" ? "0" : $("#txtcol19-" + Id).text();
        col20 = $("#txtcol20-" + Id).text() == "" ? "0" : $("#txtcol20-" + Id).text();
        col21 = $("#txtcol21-" + Id).text() == "" ? "0" : $("#txtcol21-" + Id).text();
        col22 = $("#txtcol22-" + Id).text() == "" ? "0" : $("#txtcol22-" + Id).text();
        col23 = $("#txtcol23-" + Id).text() == "" ? "0" : $("#txtcol23-" + Id).text();
        col24 = $("#txtcol24-" + Id).text() == "" ? "0" : $("#txtcol24-" + Id).text();
        col25 = $("#txtcol25-" + Id).text() == "" ? "0" : $("#txtcol25-" + Id).text();
        col26 = $("#txtcol26-" + Id).text() == "" ? "0" : $("#txtcol26-" + Id).text();
        col27 = $("#txtcol27-" + Id).text() == "" ? "0" : $("#txtcol27-" + Id).text();
        col28 = $("#txtcol28-" + Id).text() == "" ? "0" : $("#txtcol28-" + Id).text();
    }
    else {
        col1 = ($("#txtcol1-" + Id).val() == "" || $("#txtcol1-" + Id).val() == "L/S" || $("#txtcol1-" + Id).val() == "NaN") ? "0" : $("#txtcol1-" + Id).val();
        col2 = ($("#txtcol2-" + Id).val() == "" || $("#txtcol2-" + Id).val() == "L/S" || $("#txtcol2-" + Id).val() == "NaN") ? "0" : $("#txtcol2-" + Id).val();
        col3 = ($("#txtcol3-" + Id).val() == "" || $("#txtcol3-" + Id).val() == "L/S" || $("#txtcol3-" + Id).val() == "NaN") ? "0" : $("#txtcol3-" + Id).val();
        col4 = ($("#txtcol4-" + Id).val() == "" || $("#txtcol4-" + Id).val() == "L/S" || $("#txtcol4-" + Id).val() == "NaN") ? "0" : $("#txtcol4-" + Id).val();
        col5 = ($("#txtcol5-" + Id).val() == "" || $("#txtcol5-" + Id).val() == "L/S" || $("#txtcol5-" + Id).val() == "NaN") ? "0" : $("#txtcol5-" + Id).val();
        col6 = ($("#txtcol6-" + Id).val() == "" || $("#txtcol6-" + Id).val() == "L/S" || $("#txtcol6-" + Id).val() == "NaN") ? "0" : $("#txtcol6-" + Id).val();
        col7 = ($("#txtcol7-" + Id).val() == "" || $("#txtcol7-" + Id).val() == "L/S" || $("#txtcol7-" + Id).val() == "NaN") ? "0" : $("#txtcol7-" + Id).val();
        col8 = ($("#txtcol8-" + Id).val() == "" || $("#txtcol8-" + Id).val() == "L/S" || $("#txtcol8-" + Id).val() == "NaN") ? "0" : $("#txtcol8-" + Id).val();
        col9 = ($("#txtcol9-" + Id).val() == "" || $("#txtcol9-" + Id).val() == "L/S" || $("#txtcol9-" + Id).val() == "NaN") ? "0" : $("#txtcol9-" + Id).val();
        col10 = ($("#txtcol10-" + Id).val() == "" || $("#txtcol10-" + Id).val() == "L/S" || $("#txtcol10-" + Id).val() == "NaN") ? "0" : $("#txtcol10-" + Id).val();
        col11 = ($("#txtcol11-" + Id).val() == "" || $("#txtcol11-" + Id).val() == "L/S" || $("#txtcol11-" + Id).val() == "NaN") ? "0" : $("#txtcol11-" + Id).val();
        col12 = ($("#txtcol12-" + Id).val() == "" || $("#txtcol12-" + Id).val() == "L/S" || $("#txtcol12-" + Id).val() == "NaN") ? "0" : $("#txtcol12-" + Id).val();
        col13 = ($("#txtcol13-" + Id).val() == "" || $("#txtcol13-" + Id).val() == "L/S" || $("#txtcol13-" + Id).val() == "NaN") ? "0" : $("#txtcol13-" + Id).val();
        col14 = ($("#txtcol14-" + Id).val() == "" || $("#txtcol14-" + Id).val() == "L/S" || $("#txtcol14-" + Id).val() == "NaN") ? "0" : $("#txtcol14-" + Id).val();
        col15 = ($("#txtcol15-" + Id).val() == "" || $("#txtcol15-" + Id).val() == "L/S" || $("#txtcol15-" + Id).val() == "NaN") ? "0" : $("#txtcol15-" + Id).val();
        col16 = ($("#txtcol16-" + Id).val() == "" || $("#txtcol16-" + Id).val() == "L/S" || $("#txtcol16-" + Id).val() == "NaN") ? "0" : $("#txtcol16-" + Id).val();
        col17 = ($("#txtcol17-" + Id).val() == "" || $("#txtcol17-" + Id).val() == "L/S" || $("#txtcol17-" + Id).val() == "NaN") ? "0" : $("#txtcol17-" + Id).val();
        col18 = ($("#txtcol18-" + Id).val() == "" || $("#txtcol18-" + Id).val() == "L/S" || $("#txtcol18-" + Id).val() == "NaN") ? "0" : $("#txtcol18-" + Id).val();
        col19 = ($("#txtcol19-" + Id).val() == "" || $("#txtcol19-" + Id).val() == "L/S" || $("#txtcol19-" + Id).val() == "NaN") ? "0" : $("#txtcol19-" + Id).val();
        col20 = ($("#txtcol20-" + Id).val() == "" || $("#txtcol20-" + Id).val() == "L/S" || $("#txtcol20-" + Id).val() == "NaN") ? "0" : $("#txtcol20-" + Id).val();
        col21 = ($("#txtcol21-" + Id).val() == "" || $("#txtcol21-" + Id).val() == "L/S" || $("#txtcol21-" + Id).val() == "NaN") ? "0" : $("#txtcol21-" + Id).val();
        col22 = ($("#txtcol22-" + Id).val() == "" || $("#txtcol22-" + Id).val() == "L/S" || $("#txtcol22-" + Id).val() == "NaN") ? "0" : $("#txtcol22-" + Id).val();
        col23 = ($("#txtcol23-" + Id).val() == "" || $("#txtcol23-" + Id).val() == "L/S" || $("#txtcol23-" + Id).val() == "NaN") ? "0" : $("#txtcol23-" + Id).val();
        col24 = ($("#txtcol24-" + Id).val() == "" || $("#txtcol24-" + Id).val() == "L/S" || $("#txtcol24-" + Id).val() == "NaN") ? "0" : $("#txtcol24-" + Id).val();
        col25 = ($("#txtcol25-" + Id).val() == "" || $("#txtcol25-" + Id).val() == "L/S" || $("#txtcol25-" + Id).val() == "NaN") ? "0" : $("#txtcol25-" + Id).val();
        col26 = ($("#txtcol26-" + Id).val() == "" || $("#txtcol26-" + Id).val() == "L/S" || $("#txtcol26-" + Id).val() == "NaN") ? "0" : $("#txtcol26-" + Id).val();
        col27 = ($("#txtcol27-" + Id).val() == "" || $("#txtcol27-" + Id).val() == "L/S" || $("#txtcol27-" + Id).val() == "NaN") ? "0" : $("#txtcol27-" + Id).val();
        col28 = ($("#txtcol28-" + Id).val() == "" || $("#txtcol28-" + Id).val() == "L/S" || $("#txtcol28-" + Id).val() == "NaN") ? "0" : $("#txtcol28-" + Id).val();
    }

    var FinalVal = parseFloat(col1) + parseFloat(col2) + parseFloat(col3) + parseFloat(col4) + parseFloat(col5) + parseFloat(col6) + parseFloat(col7)
        + parseFloat(col8) + parseFloat(col9) + parseFloat(col10) + parseFloat(col11) + parseFloat(col12) + parseFloat(col13) + parseFloat(col14) + parseFloat(col15)
        + parseFloat(col16) + parseFloat(col17) + parseFloat(col18) + parseFloat(col19) + parseFloat(col20) + parseFloat(col21) + parseFloat(col22) + parseFloat(col23)
        + parseFloat(col24) + parseFloat(col25) + parseFloat(col26) + parseFloat(col27) + parseFloat(col28)

    var FPads = $("#IEManPower2").jqGrid('getCell', Id, 'Pads');
    var descrip22 = $("#IEManPower2").jqGrid('getCell', Id, 'descrip2');
    var descrip2 = $("#IEManPower").jqGrid('getCell', Id, 'descrip2');

    if (descrip2 != "TARGET EFF% GIVEN BY IE" && descrip2 != "SAM" && descrip2 != "WORKING HOURS" && descrip2 != "WORKING HOURS(OT)" && descrip2.trim() != "QTY PRODUCED"
        && descrip2.trim() != "CONSUMABLE COST" && descrip2.trim() != "STYLES" && descrip2.trim() != "TARGET QTY" && descrip2.trim() != "ACTUAL EFF%") {

        if (FinalVal > FPads && descrip2 != "OPERATOR(OT)" && descrip2 != "OPERATOR(CONT)") {
            alert("Allocate + Fixed Employee Can't be Greater then Total of Pads Employee");
            FinalVal = FinalVal - parseFloat($("#txtcol" + Col + "-" + Id).val());
            $("#txtcol" + Col + "-" + Id).val(0);
            // OnlyTextBoxForZero(thisval, FinalVal, descrip22)
        }
    }

    $("#lblal-" + Id).text(FinalVal);

    if (descrip2 == "OPERATOR(OT)") {

        var Unit = $("#DDLUnit").find('option:selected').val();
        if (Unit == "B-108" || Unit == "B34") {
            var idDetails = $("#IEManPower2").getDataIDs();
            var OpT = 0;
            for (var k = 0; k < idDetails.length; k++) {
                var L = k + 1;
                var descrip2 = $("#IEManPower2").jqGrid('getCell', L, 'descrip2');
                if (descrip2 == "MACHINE OPERATOR (GRADE (B)" || descrip2 == "MACHINE OPERATOR (GRADE (B))" || descrip2 == "MACHINE OPERATOR (GRADE (B) )"
                    || descrip2 == "MACHINE OPERATOR (GRADE (A)" || descrip2 == "MACHINE OPERATOR (GRADE (A))" || descrip2 == "MACHINE OPERATOR (GRADE (A) )") {
                    OpT += parseFloat($("#IEManPower2").jqGrid('getCell', L, 'Pads'));
                }

                if (descrip2 == "MACHINE OPERATOR (GRADE (B)" || descrip2 == "MACHINE OPERATOR (GRADE (B))" || descrip2 == "MACHINE OPERATOR (GRADE (B) )") {

                    if (FinalVal > OpT) {
                        alert("Total Operator(OT) Can't be Greater then Total Operator");
                        $("#txtcol" + Col + "-" + Id).val(0);
                    }
                    else {
                        $("#txtOtherOT-" + L).val(FinalVal);
                    }
                }
            }
        }
        else {
            var p = parseFloat($("#IEManPower2").jqGrid('getCell', (Id - 1), 'Pads'));
            if (FinalVal > p) {
                alert("Total Operator(OT) Can't be Greater then Total Operator");
                $("#txtcol" + Col + "-" + Id).val(0);
            }
            else {
                $("#txtOtherOT-" + (Id - 1)).val(FinalVal);
            }
        }

    }
    else {

        var DDLDept = $("#DDLDept").find('option:selected').text();

        if (((descrip2 != "OPERATOR" && DDLDept == "SEWING") || DDLDept != "SEWING") && descrip2 != "SAM"
            && descrip2 != "MACHINE OPERATOR (GRADE (A)" && descrip2 != "MACHINE OPERATOR (GRADE (A))" && descrip2 != "MACHINE OPERATOR (GRADE (A) )"
            && descrip2 != "MACHINE OPERATOR (GRADE (B)" && descrip2 != "MACHINE OPERATOR (GRADE (B))" && descrip2 != "MACHINE OPERATOR (GRADE (B) )"
            && $("#IEManPower2").jqGrid('getCell', Id, 'OT_R') != "0") {

            $("#txtOtherOT-" + Id).val(FinalVal);
            var TotalPads = parseFloat($("#IEManPower2").jqGrid('getCell', Id, 'Pads') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', Id, 'Pads'));
            var FixOT = parseFloat($("#txtOtherFixOT-" + Id).val());
            //   if ((TotalPads - FinalVal) < FixOT)
            if (TotalPads != "0")
                $("#txtOtherFixOT-" + Id).val(TotalPads - FinalVal);
        }
    }
    validOTEmployee(Id, 1);

    //if (FinalVal <= FPads) {
    //    $("#lblal-" + Id).text(FinalVal)
    //}
    //else {
    //    $("#lblal-" + Id).text(FPads)
    //}

    Subtractvalue(FinalVal, Id);

    var AFinalVal = 0;
    var idDetails = $("#IEManPower2").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var descrip2 = $("#IEManPower2").jqGrid('getCell', CurrRow, 'descrip2');
        if (descrip2.toString().trim() != "GRAND TOTAL") {
            var Allocated = 0;
            if (descrip2.toString().trim() == "LINE COST" || descrip2.trim() == "ADDL. FIXED COST ON LINE")
                Allocated = $("#lblal-" + CurrRow).text() == "" ? "0" : $("#lblal-" + CurrRow).text();
            else
                Allocated = $("#lblal-" + CurrRow).val() == "" ? "0" : $("#lblal-" + CurrRow).val();
            AFinalVal += parseFloat(Allocated);

        }
        if (descrip2.toString().trim() == "GRAND TOTAL") {
            $("#lblal-" + CurrRow).text(AFinalVal)
            if (AFinalVal == 0) {

            }
        }
        if (descrip2 != "TARGET EFF% GIVEN BY IE" && descrip2 != "SAM" && descrip2 != "WORKING HOURS" && descrip2 != "WORKING HOURS(OT)" && descrip2.toString().trim() != "QTY PRODUCED"
            && descrip2.toString().trim() != "CONSUMABLE COST" && descrip2.trim() != "STYLES" && descrip2.toString().trim() != "TARGET QTY" && descrip2.toString().trim() != "ACTUAL EFF%") {
            ZeroCal += parseFloat(typeof $("#txtcol" + Col + "-" + CurrRow).val() === "undefined" || $("#txtcol" + Col + "-" + CurrRow).val() == "" || isNaN($("#txtcol" + Col + "-" + CurrRow).val()) ? "0" : $("#txtcol" + Col + "-" + CurrRow).val())
        }
        if (descrip2.trim() == "WORKING HOURS") {
            otval = $("#txtcol" + Col + "-" + CurrRow).val();
            SetWorkingHRs(ZeroCal, CurrRow, Col, descrip2);
            WHour = $("#txtcol" + Col + "-" + CurrRow).val();
        }
        if (descrip2.trim() == "WORKING HOURS(OT)") {
            var btnAddSave = $("#btnAddSave").val();
            if (btnAddSave == "Update") {
                otval = $("#txtcol" + Col + "-" + CurrRow).val();
            } else {
                otval = 0;
                //if (ZeroCal == 0) {
                //    $("#txtcol" + Col + "-" + CurrRow).val('');
                //    otval = 0;
                //} else {
                //    $("#txtcol" + Col + "-" + CurrRow).val(5);
                //    otval = 5;
                //}
            }
        }
    }

    LineCost(thisval, Col, Id, otval, WHour);
}

function SetWorkingHRs(ZeroCal, CurrRow, Col, descrip2) {
    if (ZeroCal == 0) {
        $("#txtcol" + Col + "-" + CurrRow).val('');
    } else {
        if ($("#txtcol" + Col + "-" + CurrRow).val() == '' || $("#txtcol" + Col + "-" + CurrRow).val() == '0')
            $("#txtcol" + Col + "-" + CurrRow).val(8);
    }
    var idDetails = $("#IEManPower").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow1 = j + 1;
        var descrip22 = $("#IEManPower2").jqGrid('getCell', CurrRow1, 'descrip2');
        if (descrip22.trim() == "GRAND TOTAL") {
            $("#lblcol" + Col + "-" + CurrRow1).text(ZeroCal);
        }
    }


}

function Subtractvalue(FinalVal, Id) {
    var Fval = 0;
    var FPads = $("#IEManPower2").jqGrid('getCell', Id, 'Pads');
    Fval = parseInt(FPads == "" ? 0 : FPads) - parseInt(FinalVal == "" ? 0 : FinalVal);

    if (FinalVal <= FPads) {
        $("#IEManPower2").jqGrid("setCell", Id, "FixPads", Fval);
    }
    else {
        $("#IEManPower2").jqGrid("setCell", Id, "FixPads", 0);
    }
}

function OnlyTextBoxForZero(thisval, FinalVal, descrip22) {
    if (descrip22 != "SAM" && descrip22 != "TARGET EFF% GIVEN BY IE" && descrip22 != "WORKING HOURS" && descrip22 != "WORKING HOURS(OT)" && descrip22 != "OPERATOR(OT)") {
        $(thisval).val(0)
    }
}

//////// CALCLULATE AREA
function Padsgrid() {

    var Pads = 0, PadsF = 0;
    var idDetails = $("#IEManPower2").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var FPads = parseFloat($("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads') == "" ? 0 : $("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads'));

        var descrip1 = $("#IEManPower2").jqGrid('getCell', CurrRow, 'descrip1');
        var descrip2 = $("#IEManPower2").jqGrid('getCell', CurrRow, 'descrip2');

        var lblal = $("#lblal-" + CurrRow).text() == "" ? "0" : $("#lblal-" + CurrRow).text();

        //if (descrip1 != "" && descrip1.indexOf("IE Hrs") == -1 && descrip1.indexOf("Pads Hrs") == -1) {
        //    Pads += parseFloat($("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads'));
        //    PadsF += parseFloat($("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads'));
        //}

        FPads = (parseFloat(FPads) - parseFloat(lblal)) < 0 ? 0 : (parseFloat(FPads) - parseFloat(lblal));


        if (descrip2.trim() != "OPERATOR(OT)")
            $("#IEManPower2").jqGrid("setCell", CurrRow, "FixPads", FPads);

        if (descrip1.indexOf("IE Hrs") > -1)
            break;

        //if (descrip2.trim() == "GRAND TOTAL") {
        //    $("#IEManPower2").jqGrid("setCell", CurrRow, "Pads", Pads);

    }
    //  calcAllocated(CurrRow);
}

function PadsgridRowCal() {
    var Pads = 0, PadsF = 0;
    var idDetails = $("#IEManPower2").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var descrip1 = $("#IEManPower2").jqGrid('getCell', CurrRow, 'descrip1');
        var descrip2 = $("#IEManPower2").jqGrid('getCell', CurrRow, 'descrip2');

        if (descrip1 != "" && descrip1.indexOf("IE Hrs") == -1 && descrip1.indexOf("Pads Hrs") == -1) {
            Pads += parseFloat($("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads'));
            PadsF += parseFloat($("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', CurrRow, 'Pads'));
        }
        if (descrip2.trim() == "GRAND TOTAL" && descrip2.trim() != "OPERATOR(OT)") {
            $("#IEManPower2").jqGrid("setCell", CurrRow, "Pads", Pads);
            $("#IEManPower2").jqGrid("setCell", CurrRow, "FixPads", PadsF);
        }
    }
}

function GetCalculatedData(Col) {

    var Line = "", OP = 0, OPOT = 0, WH = 0, WHOT = 0, TARGETPCS = 0, Smv = 0, TOTALPROD = 0, TARGETEFF = 0;
    var idDetails = $("#IEManPower").getDataIDs();

    //  Key,Styid,ProdQty,Per
    Line = $("#col" + Col).text();
    var StyleData = $("#HStyletxtcol" + Col).val();

    var StyleStr = "";
    if (StyleData != "") {
        var FGetStyledeails = StyleData.split('@')
        for (var u = 0; u < FGetStyledeails.length; u++) {
            var AllFields = FGetStyledeails[u].split('~');
            if (AllFields != "") {
                StyleStr += AllFields[1] + '~' + AllFields[10] + '~' + (AllFields[4] == "" ? "0" : AllFields[4]) + '~' + (AllFields[5] == "" ? "0" : AllFields[5]) + '@'
            }
        }
    }

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
        var descrip1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip1');
        if (descrip1 == "TAILOR") {
            if (descrip2 == "OPERATOR") {
                OP = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()

            }
            if (descrip2 == "OPERATOR(OT)") {
                OPOT = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()
            }
        }
        if (descrip2 == "WORKING HOURS") {
            WH = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()
        }
        if (descrip2 == "WORKING HOURS(OT)") {
            WHOT = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()
        }
    }

    var HCompcode = $("#HCompCode").val();
    var Htxtdate = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var DDLDept = $("#DDLDept").find('option:selected').text();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetCalcData",
            contentType: "application/json; charset=utf-8",
            data: {
                DDLUnit: JSON.stringify(DDLUnit), deptId: JSON.stringify(DDLDept), Date: JSON.stringify(Htxtdate)
                , Line: JSON.stringify(Line), WH_hrs: JSON.stringify(WH), WH_hrs: JSON.stringify(WH), OT_hrs: JSON.stringify(WHOT)
                , OP: JSON.stringify(OP), OP_OT: JSON.stringify(OPOT), Style: JSON.stringify(StyleStr)
            },
            dataType: "json",
            success: function (response) {

                $.each(response.d, function () {
                    $(".Class_TargetEff_per-" + Col).val(this.Eff);
                    $(".Class_TargetPCS-" + Col).val(this.PlanQty);
                    $(".Class_Actual_Eff-" + Col).val(this.Act_Eff);

                    var Prod = $(".Qtytxtcol" + Col).val();
                    if (parseFloat(Prod) < parseFloat(this.PlanQty))
                        $(".Qtytxtcol" + Col).css({ "background-color": "red" });
                    else
                        $(".Qtytxtcol" + Col).css({ "background-color": "" });

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        })


}

function CalTARGETPCS(thisval, Coll, CurrRowh) {


    var OP = 0, OPOT = 0, WH = 0, WHOT = 0, TARGETPCS = 0, Smv = 0, TOTALPROD = 0, TARGETEFF = 0;
    var idDetails = $("#IEManPower").getDataIDs();
    var Desc1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
    var lbllength = $(".Hspan").length;
    for (var I = 0; I < lbllength; I++) {
        var Col = I + 1;
        var ActualTarget = 0;
        if ($("#col" + Col).text() != "") {
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
                var descrip1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip1');
                if (descrip1 == "TAILOR") {
                    if (descrip2 == "OPERATOR") {
                        OP = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' +
                            CurrRow).val()

                    }
                    if (descrip2 == "OPERATOR(OT)") {
                        OPOT = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()
                    }
                }

                if (descrip2 == "WORKING HOURS") {
                    WH = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()
                }
                if (descrip2 == "WORKING HOURS(OT)") {
                    WHOT = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()
                }
                if (descrip2 == "TARGET QTY") {
                    TARGETPCS = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()

                }
                if (descrip2 == "TARGET EFF% GIVEN BY IE") {
                    TARGETEFF = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()


                }
                if (descrip2 == "SAM") {
                    Smv = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()

                }
                if (descrip2 == "QTY PRODUCED") {
                    TOTALPROD = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()

                }



                if (descrip2 == "TARGET QTY") {

                    ActualTarget = (((parseFloat(OP) * 60 * parseFloat(WH)) + (parseFloat(OPOT) * 60 * parseFloat(WHOT))) / parseFloat(Smv));

                    var GG = ((ActualTarget * parseFloat(TARGETEFF)) / 100)
                    if (isNaN(GG)) {
                        GG = 0;
                    }


                    //var MvActualMinute = (parseFloat(TOTALPROD) * parseFloat(Smv)).toFixed(0);

                    //var GG = ((parseFloat(MvActualMinute) / (((parseFloat(OP) * 60 * parseFloat(WH)) + (parseFloat(OPOT) * 60 * parseFloat(WHOT))))) * 100)
                    ////if (isNaN(GG)) {
                    ////    GG = 0;
                    ////}
                    ////if (GG === Infinity || GG === "" || GG === NaN) {
                    ////    GG === 0;
                    ////}
                    //GG = isFinite(GG) || 0;

                    //GG = parseInt(GG) || 0;

                    $("#txtcol" + Col + "-" + CurrRow).val(GG.toFixed(0))
                }

                if (descrip2 == "ACTUAL EFF%") {

                    //final = (((((parseFloat(OP) * 60 * parseFloat(WH)) + (parseFloat(OPOT) * 60 * parseFloat(WHOT))) / parseFloat(Smv)) * parseFloat(TARGETEFF)) / 100)
                    //if (isNaN(final)) {
                    //    final = 0;
                    //}

                    //var MvActualMinute = (parseFloat(TOTALPROD) * parseFloat(Smv)).toFixed(0);

                    //var GG = ((parseFloat(MvActualMinute) / (((parseFloat(OP) * 60 * parseFloat(WH)) + (parseFloat(OPOT) * 60 * parseFloat(WHOT))))) * 100)

                    var GG = (parseFloat(TOTALPROD) * 100) / ActualTarget;
                    //  GG = isFinite(GG) || 0;

                    //if (isFinite(GG)) {
                    //    GG = 0;
                    //}

                    if (isNaN(GG)) {
                        GG = 0;
                    }
                    // GG = parseInt(GG) || 0;

                    $("#txtcol" + Col + "-" + CurrRow).val(GG.toFixed(2))
                }
            }
        }
    }


}

function ACTUALEFF(thisval, Coll, CurrRowk) {
    var OP = 0, OPOT = 0, WH = 0, WHOT = 0, TARGETEFF = 0, Smv = 0; Line = 0
    var idDetails = $("#IEManPower").getDataIDs();
    var lbllength = $(".Hspan").length;
    for (var I = 0; I < lbllength; I++) {
        var Col = I + 1;
        if ($("#col" + Col).text() != "") {

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
                var descrip1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip1');

                if (descrip1 == "TAILOR") {
                    if (descrip2 != "OPERATOR(OT)") {
                        OP = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' +
                            CurrRow).val()
                    }
                    if (descrip2 == "OPERATOR(OT)") {
                        OPOT = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()

                    }
                }
                if (descrip2 == "WORKING HOURS") {
                    WH = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()

                }
                if (descrip2 == "WORKING HOURS(OT)") {
                    WHOT = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()

                }
                if (descrip2 == "TARGET EFF% GIVEN BY IE") {
                    TARGETEFF = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()


                }
                if (descrip2 == "SAM") {
                    Smv = typeof $("#txtcol" + Col + '-' + CurrRow).val() === "undefined" || $("#txtcol" + Col + '-' + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + '-' + CurrRow).val()

                }
                if (descrip2 == "ACTUAL EFF%") {

                    //final = (((((parseFloat(OP) * 60 * parseFloat(WH)) + (parseFloat(OPOT) * 60 * parseFloat(WHOT))) / parseFloat(Smv)) * parseFloat(TARGETEFF)) / 100)
                    //if (isNaN(final)) {
                    //    final = 0;
                    //}

                    var MvActualMinute = (parseFloat(TOTALPROD) * parseFloat(Smv)).toFixed(0);

                    var GG = ((parseFloat(MvActualMinute) / (((parseFloat(OP) * 60 * parseFloat(WH)) + (parseFloat(OPOT) * 60 * parseFloat(WHOT))))) * 100)

                    GG = isFinite(GG) || 0;

                    GG = parseInt(GG) || 0;

                    ///$("#txtcol" + Col + "-" + CurrRow).val(GG.toFixed(2))
                }
            }

        }
    }

}

function LineCost(thisvall, Col, CurrRowl, OTVal, WHour) {

    var OP = 0, OPOT = 0, WH = 0, WHOT = 0, TARGETPCS = 0, SecCal = 0; GSs = 0, GSf = 0, OPf = 0, multiply = 0, multiplys = 0, OTGet = 0, FOT = 0, fnalOPot = 0, GSf2 = 0;
    var idDetails = $("#IEManPower").getDataIDs();
    var Desc1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
    var lbllength = $(".Hspan").length;
    OTVal = (OTVal == "" ? "0" : OTVal);
    WHour = (WHour == "" ? "0" : WHour);
    if (OTVal > 2) {
        FOT = parseFloat(OTVal) - 2 + parseFloat(4);
    } else {
        FOT = parseFloat(OTVal) * 2;
    }
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = j + 1;
        var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
        var descrip1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip1');
        if (descrip2 != "SAM" && descrip2 != "TARGET EFF% GIVEN BY IE" && descrip2 != "WORKING HOURS" && descrip2 != "OTHRES" && descrip2 != "GRAND TOTAL" && descrip2 != "QTY PRODUCED"
            && descrip2 != "STYLES" && descrip2 != "CONSUMABLE COST" && descrip2 != "TARGET QTY" && descrip2 != "ACTUAL EFF%" && descrip2 != "TOTAL COST"

            && descrip2 != "LINE COST" && descrip2 != "ADDL. FIXED COST ON LINE" && descrip2 != "AVG. COST PER GERMENT") {
            OT = $("#IEManPower").jqGrid('getCell', CurrRow, 'OT') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'OT');
            if (descrip2 == "OPERATOR(OT)") {
                GSf1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'GS') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'GS')
                var OGSf = parseFloat(GSf1) / parseFloat(8);
                var oneot = $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
                var fnalOPot = parseFloat(oneot) * parseFloat(FOT) * parseFloat(OGSf);

            } else {
                if (OT == "Y" && descrip1 != "TAILOR") {
                    GSf2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'GS') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'GS');
                    var one = $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val();
                    var fnal = (parseFloat(one) * parseFloat(GSf2)) + (parseFloat(one) * (parseFloat(GSf2) / 8) * parseFloat(FOT));
                    multiply += parseFloat(fnal);
                } else {
                    GSs = $("#IEManPower").jqGrid('getCell', CurrRow, 'GS') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'GS');
                    var other = $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val();
                    OPOT = parseFloat(other) * ((parseFloat(GSs) / 8) * parseFloat(WHour));
                    multiplys += parseFloat(OPOT);
                }
            }
        }
        if (descrip2 == "LINE COST") {
            var f = parseFloat(multiply) + parseFloat(multiplys) + parseFloat(fnalOPot)
            $("#lblcol" + Col + "-" + CurrRow).text(f.toFixed(0));
        }
    }

}

function LineCostEdit() {

    var OP = 0, OPOT = 0, WH = 0, WHOT = 0, TARGETPCS = 0, SecCal = 0; GSs = 0, GSf1 = 0, GSf2 = 0, OPf = 0, multiply = 0, multiplys = 0, OTGet = 0, FOT = 0, fnalOPot = 0;
    var Whrs = 0, OTWhrs = 0;
    var idDetails = $("#IEManPower").getDataIDs();
    var lbllength = $(".Hspan").length;

    var OTVal = 0;


    for (var h = 0; h < idDetails.length; h++) {
        var CurrRowf = h + 1;
        var descrip2f = $("#IEManPower").jqGrid('getCell', CurrRowf, 'descrip2');
        for (var m = 0; m < lbllength; m++) {
            var Colm = m + 1;
            if ($("#col" + Colm).text() != "") {

                if (descrip2f == "WORKING HOURS") {
                    Whrs += ($("#txtcol" + Colm + "-" + CurrRowf).val() == "" ? "0" : $("#txtcol" + Colm + "-" + CurrRowf).val()) + ",";
                }

                if (descrip2f == "WORKING HOURS(OT)") {
                    OTWhrs += ($("#txtcol" + Colm + "-" + CurrRowf).val() == "" ? "0" : $("#txtcol" + Colm + "-" + CurrRowf).val()) + ",";
                }
            }
        }
    }

    var OTWhrsSplit = OTWhrs.toString().split(",");

    var WhrsSplit = Whrs.toString().split(",");

    for (var KL = 0; KL < lbllength; KL++) {
        var Col = KL + 1;
        if ($("#col" + Col).text() != "") {

            if (OTWhrsSplit[KL] > 2) {
                FOT = parseFloat(OTWhrsSplit[KL]) - 2 + parseFloat(4);
            } else {
                FOT = parseFloat(OTWhrsSplit[KL]) * 2;
            }
            multiplys = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
                var descrip1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip1');
                if (descrip2 != "SAM" && descrip2 != "TARGET EFF% GIVEN BY IE" && descrip2 != "WORKING HOURS" && descrip2 != "OTHRES" && descrip2 != "GRAND TOTAL" && descrip2 != "QTY PRODUCED" && descrip2 != "STYLES" && descrip2 != "CONSUMABLE COST" && descrip2 != "TARGET QTY" && descrip2 != "ACTUAL EFF%" && descrip2 != "TOTAL COST" && descrip2 != "LINE COST" && descrip2 != "ADDL. FIXED COST ON LINE" && descrip2 != "AVG. COST PER GERMENT") {
                    OT = $("#IEManPower").jqGrid('getCell', CurrRow, 'OT') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'OT');
                    if (descrip2 == "OPERATOR(OT)") {
                        GSf1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'GS') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'GS')
                        var OGSf = parseFloat(GSf1) / parseFloat(8);
                        var oneot = $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
                        var fnalOPot = parseFloat(oneot) * parseFloat(FOT) * parseFloat(OGSf);

                    } else if (descrip1 == "TAILOR" && descrip2 != "OPERATOR(OT)") {
                        GSs = $("#IEManPower").jqGrid('getCell', CurrRow, 'GS') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'GS');
                        var other = $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
                        OPOT = parseFloat(other) * parseFloat(GSs) * (parseFloat(WhrsSplit[KL]) / 8);
                        multiplys += parseFloat(OPOT)
                    }
                    else {
                        if (descrip1 != "TAILOR" && OT == "Y") {
                            GSf2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'GS') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'GS');
                            var one = $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
                            var fnal = (parseFloat(one) * parseFloat(GSf2)) + (parseFloat(one) * (parseFloat(GSf2) / 8) * parseFloat(FOT));
                            multiply += parseFloat(fnal);
                        } else {
                            GSs = $("#IEManPower").jqGrid('getCell', CurrRow, 'GS') == "" ? "0" : $("#IEManPower").jqGrid('getCell', CurrRow, 'GS');
                            var other = $("#txtcol" + Col + "-" + CurrRow).val() == "" ? "0" : $("#txtcol" + Col + "-" + CurrRow).val()
                            OPOT = parseFloat(other) * parseFloat(GSs);
                            multiplys += parseFloat(OPOT)
                        }
                    }
                }
                if (descrip2 == "LINE COST") {
                    var f = parseFloat(multiply) + parseFloat(multiplys) + parseFloat(fnalOPot)
                    if ($(".WOH" + Col).val() != "") {
                        $("#lblcol" + Col + "-" + CurrRow).text(f.toFixed(0));
                    }
                }
            }
        }
    }
}

function workinghours(thisval, Col, CurrRow) {

    if ($(thisval).val() > 8) {
        $(thisval).val(8);
    }

    if ($(thisval).val() < 8) {
        $("#txtcol" + Col + "-" + (CurrRow + 1)).val(0);
    }

    AutoWorking()
    IECalculation(thisval, Col, CurrRow);
}

function AutoWorking() {

    var OPERATOR = 0, OPERATOR_OT = 0, FinahrsIE = 0, HRS = 0, HRS_OT = 0, Line = 0, finalCal = 0, FnlMultiply = 0, OPERATORVal = 0, OPERATOR_OTVal = 0;
    var lbllength = $(".Hspan").length;
    for (var KL = 0; KL < lbllength; KL++) {
        var KLl = KL + 1;
        if ($("#col" + KLl).text() != "") {
            Line += 1;
        }
    }
    var idDetails = $("#IEManPower").getDataIDs();
    var DDLDept = $("#DDLDept").find('option:selected').text();


    if (DDLDept == "SEWING") {

        for (var I = 0; I < lbllength; I++) {
            var Coll = I + 1;
            if ($("#col" + Coll).text() != "") {

                for (var j = 0; j < idDetails.length; j++) {
                    var ID = j + 1;
                    var descrip1 = $("#IEManPower").jqGrid('getCell', ID, 'descrip1');
                    var descrip2 = $("#IEManPower").jqGrid('getCell', ID, 'descrip2');

                    if (descrip1 == "TAILOR") {
                        if (descrip2 != "OPERATOR(OT)") {
                            OPERATORVal += parseFloat($("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val());
                        }
                        if (descrip2 == "OPERATOR(OT)") {
                            OPERATOR_OTVal += parseFloat($("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val());
                        }
                        //if (descrip2 == "OPERATOR") {
                        //    OPERATOR += $("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val() + ",";
                        //}
                    }

                    if (descrip2 == "WORKING HOURS") {
                        HRS += ($("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val()) + ",";
                    }

                    if (descrip2 == "WORKING HOURS(OT)") {
                        HRS_OT += ($("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val()) + ",";
                    }

                }

                OPERATOR += OPERATORVal + ",";
                OPERATOR_OT += OPERATOR_OTVal + ",";

                OPERATORVal = 0;
                OPERATOR_OTVal = 0;
            }
        }

        var OSplit = OPERATOR.toString().split(",");
        var OTSplit = OPERATOR_OT.toString().split(",");
        var HSplit = HRS.toString().split(",");
        var HOTSplit = HRS_OT.toString().split(",");

        for (var s = 0; s < OSplit.length; s++) {
            if (OSplit[s] != "") {
                FnlMultiply += ((parseFloat(OSplit[s]) * parseFloat(HSplit[s])) + (parseFloat(OTSplit[s]) * parseFloat(HOTSplit[s])))
            }
        }
        for (var k = 0; k < idDetails.length; k++) {
            var IDD = k + 1;
            var descrip1 = $("#IEManPower").jqGrid('getCell', IDD, 'descrip1');
            if (descrip1.indexOf("IE Hrs") != -1) {
                var agfinal = parseFloat(FnlMultiply)
                $("#IEManPower_frozen #descrip1" + IDD).html("IE Hrs.(" + agfinal.toFixed(0) + ")");
                $("#IEManPower_frozen #descrip1" + IDD).css("color", "red")
            }
        }
    }

    if (DDLDept == "FINISHING") {
        var Emp = 0;
        var EmpOT = 0;
        var Fix = 0;
        var FixOT = 0;
        var MaxOT = 0;

        FnlMultiply = 0;
        for (var I = 0; I < lbllength; I++) {
            var Coll = I + 1;
            Emp = 0;
            EmpOT = 0;
            if ($("#col" + Coll).text() != "") {

                for (var j = 0; j < idDetails.length; j++) {
                    var ID = j + 1;
                    var descrip1 = $("#IEManPower").jqGrid('getCell', ID, 'descrip1');
                    var descrip2 = $("#IEManPower").jqGrid('getCell', ID, 'descrip2');

                    var grdRoId = $("#IEManPower").jqGrid('getCell', ID, 'grdRoId');
                    var OT = $("#IEManPower").jqGrid('getCell', ID, 'OT');

                    var FixPads = $("#IEManPower2").jqGrid('getCell', ID, 'FixPads');

                    if (grdRoId.indexOf('B') != -1) {

                        Emp += parseFloat($("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val());

                        if (Coll == 1) {
                            Fix += parseFloat(FixPads);

                            EmpOT += parseFloat($("#txtOtherOT-" + ID).val() == "" ? "0" : $("#txtOtherOT-" + ID).val());
                            FixOT += parseFloat($("#txtOtherFixOT-" + ID).val() == "" ? "0" : $("#txtOtherFixOT-" + ID).val());
                        }

                        //if (OT == "Y") {
                        //    EmpOT += parseFloat($("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val());                            

                        //    if (Coll == 1) {
                        //        FixOT += parseFloat(FixPads);
                        //    }
                        //}

                    }

                    if (descrip2 == "WORKING HOURS") {
                        HRS = ($("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val());
                    }

                    if (descrip2 == "WORKING HOURS(OT)") {
                        HRS_OT = ($("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val());

                        if (MaxOT < HRS_OT)
                            MaxOT = HRS_OT;
                        FnlMultiply += ((Emp * HRS) + (EmpOT * HRS_OT));
                    }
                }

                //OPERATOR += OPERATORVal + ",";
                //OPERATOR_OT += OPERATOR_OTVal + ",";
                //OPERATORVal = 0;
                //OPERATOR_OTVal = 0;
            }
        }

        FnlMultiply += ((Fix * 8) + (FixOT * MaxOT));

        for (var k = 0; k < idDetails.length; k++) {
            var IDD = k + 1;
            var descrip1 = $("#IEManPower").jqGrid('getCell', IDD, 'descrip1');
            if (descrip1.indexOf("IE Hrs") != -1) {
                var agfinal = parseFloat(FnlMultiply)
                $("#IEManPower_frozen #descrip1" + IDD).html("IE Hrs.(" + agfinal.toFixed(0) + ")");
                $("#HIE_Hour").val(agfinal.toFixed(0));
                $("#IEManPower_frozen #descrip1" + IDD).css("color", "red")
            }
        }
    }

    AutoWorkingOT();
}

function AutoWorkingOT() {

    var OPERATOR = 0, FinahrsIE = 0, HRS = 0, Line = 0, finalCal = 0, FnlMultiply = 0
    var lbllength = $(".Hspan").length;
    for (var KL = 0; KL < lbllength; KL++) {
        var KLl = KL + 1;
        if ($("#col" + KLl).text() != "") {
            Line += 1;
        }
    }
    var idDetails = $("#IEManPower").getDataIDs();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    if (DDLDept == "FINISHING") {
        var HoursWorked = 0;

        for (var j = 0; j < idDetails.length; j++) {
            var ID = j + 1;
            var descrip1 = $("#IEManPower").jqGrid('getCell', ID, 'descrip1');
            var grdRoId = $("#IEManPower").jqGrid('getCell', ID, 'grdRoId');

            if (grdRoId.indexOf('B') != -1) {
                HoursWorked += parseFloat($("#IEManPower2").jqGrid('getCell', ID, 'HoursWorked') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', ID, 'HoursWorked'));
            }
        }


        for (var k = 0; k < idDetails.length; k++) {
            var IDD = k + 1;
            var descrip1 = $("#IEManPower").jqGrid('getCell', IDD, 'descrip1');
            if (descrip1.indexOf("Pads Hrs") != -1) {
                // var agfinal = parseFloat(FnlMultiply) * parseFloat(Line)
                var agfinal = parseFloat(HoursWorked / 60)
                $("#IEManPower_frozen #descrip1" + IDD).html("Pads Hrs.(" + agfinal.toFixed(0) + ")");
                $("#HPads_Hour").val(agfinal.toFixed(0));
                $("#IEManPower_frozen #descrip1" + IDD).css("color", "red")
            }
        }
    }

    if (DDLDept == "SEWING") {
        //for (var I = 0; I < lbllength; I++) {
        //    var Coll = I + 1;
        //    if ($("#col" + Coll).text() != "") {
        //        for (var j = 0; j < idDetails.length; j++) {
        //            var ID = j + 1;
        //            var descrip2 = $("#IEManPower").jqGrid('getCell', ID, 'descrip2');
        //            if (descrip2 == "OPERATOR(OT)") {
        //                OPERATOR += $("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val() + ",";
        //            }
        //            if (descrip2 == "WORKING HOURS(OT)") {
        //                HRS += $("#txtcol" + Coll + "-" + ID).val() == "" ? "0" : $("#txtcol" + Coll + "-" + ID).val() + ",";
        //            }
        //        }
        //    }

        //}
        //var OSplit = OPERATOR.split(",");
        //var HSplit = HRS.split(",")
        //for (var s = 0; s < OSplit.length; s++) {
        //    if (OSplit[s] != "") {
        //        FnlMultiply += parseFloat(OSplit[s]) * parseFloat(HSplit[s])
        //    }
        //}

        var HoursWorked = 0;

        for (var j = 0; j < idDetails.length; j++) {
            var ID = j + 1;
            var descrip1 = $("#IEManPower").jqGrid('getCell', ID, 'descrip1');
            if (descrip1 == "TAILOR") {
                HoursWorked += parseFloat($("#IEManPower2").jqGrid('getCell', ID, 'HoursWorked') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', ID, 'HoursWorked'));
            }
        }


        for (var k = 0; k < idDetails.length; k++) {
            var IDD = k + 1;
            var descrip1 = $("#IEManPower").jqGrid('getCell', IDD, 'descrip1');
            if (descrip1.indexOf("Pads Hrs") != -1) {
                // var agfinal = parseFloat(FnlMultiply) * parseFloat(Line)
                var agfinal = parseFloat(HoursWorked / 60)
                $("#IEManPower_frozen #descrip1" + IDD).html("Pads Hrs.(" + agfinal.toFixed(0) + ")");
                $("#IEManPower_frozen #descrip1" + IDD).css("color", "red")
            }
        }
    }


}

function workinghoursot(thisval, Col, CurrRow, Wcal) {

    if ($(thisval).val() >= 12) {
        $(thisval).val(12);
    }

    var otval = $(thisval).val() == "" ? "0" : $(thisval).val();
    var WHour = $("#txtcol" + Col + "-" + CurrRow).val();

    //LineCost(thisval, Col, CurrRow, otval, Wcal);
    //AutoWorkingOT();
    //CommonCalCulation(thisval, Col, CurrRow)
    IECalculation(thisval, Col, CurrRow);
}

function GrandTotal() {

    var rcol1 = 0, rcol2 = 0, rcol3 = 0, rcol4 = 0, rcol5 = 0, rcol6 = 0, rcol7 = 0, rcol8 = 0, rcol9 = 0, rcol10 = 0, rcol11 = 0, rcol12 = 0, rcol13 = 0, rcol14 = 0
        , rcol15 = 0, rcol16 = 0, rcol17 = 0, rcol18 = 0, rcol19 = 0, rcol20 = 0, rcol21 = 0, rcol22 = 0, rcol23 = 0, rcol24 = 0, rcol25 = 0, rcol26 = 0, rcol27 = 0
        , rcol28 = 0, FinalVal
    var idDetails = $("#IEManPower").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
        if (descrip2 != "TARGET EFF% GIVEN BY IE" && descrip2 != "SAM" && descrip2 != "WORKING HOURS" && descrip2 != "WORKING HOURS(OT)" && descrip2.trim() != "QTY PRODUCED"
            && descrip2.trim() != "CONSUMABLE COST") {

            var Icol1 = typeof $("#txtcol1-" + CurrRow).val() === "undefined" || $("#txtcol1-" + CurrRow).val() == "" ? "0" : $("#txtcol1-" + CurrRow).val()
            var Icol2 = typeof $("#txtcol2-" + CurrRow).val() === "undefined" || $("#txtcol2-" + CurrRow).val() == "" ? "0" : $("#txtcol2-" + CurrRow).val()
            var Icol3 = typeof $("#txtcol3-" + CurrRow).val() === "undefined" || $("#txtcol3-" + CurrRow).val() == "" ? "0" : $("#txtcol3-" + CurrRow).val()
            var Icol4 = typeof $("#txtcol4-" + CurrRow).val() === "undefined" || $("#txtcol4-" + CurrRow).val() == "" ? "0" : $("#txtcol4-" + CurrRow).val()
            var Icol5 = typeof $("#txtcol5-" + CurrRow).val() === "undefined" || $("#txtcol5-" + CurrRow).val() == "" ? "0" : $("#txtcol5-" + CurrRow).val()
            var Icol6 = typeof $("#txtcol6-" + CurrRow).val() === "undefined" || $("#txtcol6-" + CurrRow).val() == "" ? "0" : $("#txtcol6-" + CurrRow).val()
            var Icol7 = typeof $("#txtcol7-" + CurrRow).val() === "undefined" || $("#txtcol7-" + CurrRow).val() == "" ? "0" : $("#txtcol7-" + CurrRow).val()
            var Icol8 = typeof $("#txtcol8-" + CurrRow).val() === "undefined" || $("#txtcol8-" + CurrRow).val() == "" ? "0" : $("#txtcol8-" + CurrRow).val()
            var Icol9 = typeof $("#txtcol9-" + CurrRow).val() === "undefined" || $("#txtcol9-" + CurrRow).val() == "" ? "0" : $("#txtcol9-" + CurrRow).val()
            var Icol10 = typeof $("#txtcol10-" + CurrRow).val() === "undefined" || $("#txtcol10-" + CurrRow).val() == "" ? "0" : $("#txtcol10-" + CurrRow).val()
            var Icol11 = typeof $("#txtcol11-" + CurrRow).val() === "undefined" || $("#txtcol11-" + CurrRow).val() == "" ? "0" : $("#txtcol11-" + CurrRow).val()
            var Icol12 = typeof $("#txtcol12-" + CurrRow).val() === "undefined" || $("#txtcol12-" + CurrRow).val() == "" ? "0" : $("#txtcol12-" + CurrRow).val()
            var Icol13 = typeof $("#txtcol13-" + CurrRow).val() === "undefined" || $("#txtcol13-" + CurrRow).val() == "" ? "0" : $("#txtcol13-" + CurrRow).val()
            var Icol14 = typeof $("#txtcol14-" + CurrRow).val() === "undefined" || $("#txtcol14-" + CurrRow).val() == "" ? "0" : $("#txtcol14-" + CurrRow).val()
            var Icol15 = typeof $("#txtcol15-" + CurrRow).val() === "undefined" || $("#txtcol15-" + CurrRow).val() == "" ? "0" : $("#txtcol15-" + CurrRow).val()
            var Icol16 = typeof $("#txtcol16-" + CurrRow).val() === "undefined" || $("#txtcol16-" + CurrRow).val() == "" ? "0" : $("#txtcol16-" + CurrRow).val()
            var Icol17 = typeof $("#txtcol17-" + CurrRow).val() === "undefined" || $("#txtcol17-" + CurrRow).val() == "" ? "0" : $("#txtcol17-" + CurrRow).val()
            var Icol18 = typeof $("#txtcol18-" + CurrRow).val() === "undefined" || $("#txtcol18-" + CurrRow).val() == "" ? "0" : $("#txtcol18-" + CurrRow).val()
            var Icol19 = typeof $("#txtcol19-" + CurrRow).val() === "undefined" || $("#txtcol19-" + CurrRow).val() == "" ? "0" : $("#txtcol19-" + CurrRow).val()
            var Icol20 = typeof $("#txtcol20-" + CurrRow).val() === "undefined" || $("#txtcol20-" + CurrRow).val() == "" ? "0" : $("#txtcol20-" + CurrRow).val()
            var Icol21 = typeof $("#txtcol21-" + CurrRow).val() === "undefined" || $("#txtcol21-" + CurrRow).val() == "" ? "0" : $("#txtcol21-" + CurrRow).val()
            var Icol22 = typeof $("#txtcol22-" + CurrRow).val() === "undefined" || $("#txtcol22-" + CurrRow).val() == "" ? "0" : $("#txtcol22-" + CurrRow).val()
            var Icol23 = typeof $("#txtcol23-" + CurrRow).val() === "undefined" || $("#txtcol23-" + CurrRow).val() == "" ? "0" : $("#txtcol23-" + CurrRow).val()
            var Icol24 = typeof $("#txtcol24-" + CurrRow).val() === "undefined" || $("#txtcol24-" + CurrRow).val() == "" ? "0" : $("#txtcol24-" + CurrRow).val()
            var Icol25 = typeof $("#txtcol25-" + CurrRow).val() === "undefined" || $("#txtcol25-" + CurrRow).val() == "" ? "0" : $("#txtcol25-" + CurrRow).val()
            var Icol26 = typeof $("#txtcol26-" + CurrRow).val() === "undefined" || $("#txtcol26-" + CurrRow).val() == "" ? "0" : $("#txtcol26-" + CurrRow).val()
            var Icol27 = typeof $("#txtcol27-" + CurrRow).val() === "undefined" || $("#txtcol27-" + CurrRow).val() == "" ? "0" : $("#txtcol27-" + CurrRow).val()
            var Icol28 = typeof $("#txtcol28-" + CurrRow).val() === "undefined" || $("#txtcol28-" + CurrRow).val() == "" ? "0" : $("#txtcol28-" + CurrRow).val()


            rcol1 += parseFloat(Icol1)
            rcol2 += parseFloat(Icol2)
            rcol3 += parseFloat(Icol3)
            rcol4 += parseFloat(Icol4)
            rcol5 += parseFloat(Icol5)
            rcol6 += parseFloat(Icol6)
            rcol7 += parseFloat(Icol7)
            rcol8 += parseFloat(Icol8)
            rcol9 += parseFloat(Icol9)
            rcol10 += parseFloat(Icol10)
            rcol11 += parseFloat(Icol11)
            rcol12 += parseFloat(Icol12)
            rcol13 += parseFloat(Icol13)
            rcol14 += parseFloat(Icol14)
            rcol15 += parseFloat(Icol15)
            rcol16 += parseFloat(Icol16)
            rcol17 += parseFloat(Icol17)
            rcol18 += parseFloat(Icol18)
            rcol19 += parseFloat(Icol19)
            rcol20 += parseFloat(Icol20)
            rcol21 += parseFloat(Icol21)
            rcol22 += parseFloat(Icol22)
            rcol23 += parseFloat(Icol23)
            rcol24 += parseFloat(Icol24)
            rcol25 += parseFloat(Icol25)
            rcol26 += parseFloat(Icol26)
            rcol27 += parseFloat(Icol27)
            rcol28 += parseFloat(Icol28)

        }
        if (descrip2.trim() == "GRAND TOTAL") {

            $("#lblcol1-" + CurrRow).text(rcol1)
            $("#lblcol2-" + CurrRow).text(rcol2)
            $("#lblcol3-" + CurrRow).text(rcol3)
            $("#lblcol4-" + CurrRow).text(rcol4)
            $("#lblcol5-" + CurrRow).text(rcol5)
            $("#lblcol6-" + CurrRow).text(rcol6)
            $("#lblcol7-" + CurrRow).text(rcol7)
            $("#lblcol8-" + CurrRow).text(rcol8)
            $("#lblcol9-" + CurrRow).text(rcol9)
            $("#lblcol10-" + CurrRow).text(rcol10)
            $("#lblcol11-" + CurrRow).text(rcol11)
            $("#lblcol12-" + CurrRow).text(rcol12)
            $("#lblcol13-" + CurrRow).text(rcol13)
            $("#lblcol14-" + CurrRow).text(rcol14)
            $("#lblcol15-" + CurrRow).text(rcol15)
            $("#lblcol16-" + CurrRow).text(rcol16)
            $("#lblcol17-" + CurrRow).text(rcol17)
            $("#lblcol18-" + CurrRow).text(rcol18)
            $("#lblcol19-" + CurrRow).text(rcol19)
            $("#lblcol20-" + CurrRow).text(rcol20)
            $("#lblcol21-" + CurrRow).text(rcol21)
            $("#lblcol22-" + CurrRow).text(rcol22)
            $("#lblcol23-" + CurrRow).text(rcol23)
            $("#lblcol24-" + CurrRow).text(rcol24)
            $("#lblcol25-" + CurrRow).text(rcol25)
            $("#lblcol26-" + CurrRow).text(rcol26)
            $("#lblcol27-" + CurrRow).text(rcol27)
            $("#lblcol28-" + CurrRow).text(rcol28)
        }
    }
}

function ADDLFIXEDCOSTONLINE() {

    var FnlVal = 0, SecFnlVal = 0, Line = 0, ThirdVal = 0;
    var lbllength = $(".Hspan").length;
    var idDetails = $("#IEManPower").getDataIDs();
    var HWork = 0;

    for (var KL = 0; KL < lbllength; KL++) {
        var KLl = KL + 1;
        if ($("#col" + KLl).text() != "") {
            for (var u = 0; u < idDetails.length; u++) {
                var CurrId = u + 1;
                var CheckDesc = $("#IEManPower").jqGrid('getCell', CurrId, 'descrip2');
                if (CheckDesc == "STYLES")
                    if ($("#txtcol" + KLl + "-" + CurrId).val() != "") {
                        if ($(".WOH" + KLl).val() != "" && $(".WOH" + KLl).val() != "0")
                            Line += 1;
                    }
                if (CheckDesc == "WORKING HOURS") {
                    if (HWork < parseInt($("#txtcol" + KLl + "-" + CurrId).val()))
                        HWork = parseInt($("#txtcol" + KLl + "-" + CurrId).val());
                }
            }
        }
    }

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var PDS = $("#IEManPower2").jqGrid('getCell', CurrRow, 'FixPads') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', CurrRow, 'FixPads');
        var GS = $("#IEManPower2").jqGrid('getCell', CurrRow, 'GS') == "" ? "0" : $("#IEManPower2").jqGrid('getCell', CurrRow, 'GS');
        FnlVal = parseFloat(PDS) * ((parseFloat(GS) / 8) * HWork);
        SecFnlVal += parseFloat(FnlVal);
    }

    ThirdVal = (parseFloat(SecFnlVal) / parseFloat(Line));

    for (var T = 0; T < lbllength; T++) {
        var KT = T + 1;
        for (var u = 0; u < idDetails.length; u++) {
            var CurrRowe = u + 1;
            var descrip2h = $("#IEManPower").jqGrid('getCell', CurrRowe, 'descrip2');
            if (descrip2h.trim() == "ADDL. FIXED COST ON LINE".trim()) {
                ThirdVal = isFinite(ThirdVal) && ThirdVal || 0;
                if ($(".WOH" + KT).val() != "" && $(".WOH" + KT).val() != "0") {
                    $("#lblcol" + KT + "-" + CurrRowe).text(ThirdVal.toFixed(0));
                }
            }
        }
    }

}

function AVGCOSTPERGERMENT() {
    TotalCost();
    var FnlVal = 0, SecFnlVal = 0, Line = 0, totalprod = 0, totalcost = 0;
    var lbllength = $(".Hspan").length;
    var idDetails = $("#IEManPower").getDataIDs();
    for (var T = 0; T < lbllength; T++) {
        var KT = T + 1;
        if ($("#col" + KT).text() != "") {
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
                if (descrip2 == "QTY PRODUCED") {
                    totalprod += $("#txtcol" + KT + "-" + CurrRow).val() == "" ? "0," : $("#txtcol" + KT + "-" + CurrRow).val() + ",";
                }
                if (descrip2 == "TOTAL COST") {
                    totalcost += $("#txtcol" + KT + "-" + CurrRow).val() == "" ? "0," : $("#txtcol" + KT + "-" + CurrRow).val() + ",";
                }
            }
        }
    }

    var Sptotalprod = totalprod.toString().split(",")
    var Sptotalcost = totalcost.toString().split(",")
    for (var Q = 0; Q < Sptotalprod.length; Q++) {
        var ICol = Q + 1;
        if (Sptotalprod[Q] != "") {
            var SecFnlVal = parseFloat(Sptotalcost[Q]) / (Sptotalprod[Q] == 'L/S' ? 1 : parseFloat(Sptotalprod[Q]));
            for (var V = 0; V < idDetails.length; V++) {
                var IDSEC = V + 1;
                var descrip2 = $("#IEManPower").jqGrid('getCell', IDSEC, 'descrip2');
                if (descrip2 == "AVG. COST PER GERMENT") {
                    if (isNaN(SecFnlVal)) {
                        SecFnlVal = 0;
                    }
                    SecFnlVal = isFinite(SecFnlVal) && SecFnlVal || 0;

                    $("#lblcol" + ICol + "-" + IDSEC).text(SecFnlVal.toFixed(2));
                }
            }
        }
    }

}

function CONSUMABLECOST() {

}

function TotalCost() {

    var linec = 0, Addfixs = 0, WH = 0, WHOT = 0, TARGETPCS = 0, Smv = 0;
    var idDetails = $("#IEManPower").getDataIDs();
    var Desc1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
    var lbllength = $(".Hspan").length;
    for (var I = 0; I < lbllength; I++) {
        var Col = I + 1;
        if ($("#col" + Col).text() != "") {
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var descrip2 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip2');
                var descrip1 = $("#IEManPower").jqGrid('getCell', CurrRow, 'descrip1');

                if (descrip2 == "LINE COST") {
                    linec = typeof $("#lblcol" + Col + '-' + CurrRow).text() === "undefined" || $("#lblcol" + Col + '-' + CurrRow).text() == "" ? "0" : $("#lblcol" + Col + '-' + CurrRow).text()
                }
                if (descrip2 == "ADDL. FIXED COST ON LINE") {
                    Addfixs = typeof $("#lblcol" + Col + '-' + CurrRow).text() === "undefined" || $("#lblcol" + Col + '-' + CurrRow).text() == "" ? "0" : $("#lblcol" + Col + '-' + CurrRow).text()
                }
                if (descrip2 == "TOTAL COST") {
                    var Fal = parseFloat(linec) + parseFloat(Addfixs)
                    if (isNaN(Fal)) {
                        Fal = 0;
                    }
                    if ($("#col" + Col).text() != "") {
                        $("#txtcol" + Col + "-" + CurrRow).val(Fal.toFixed(0))
                    }
                }
            }
        }
    }
}

//////// SAVE AND UPDATE
function LineWiseManSave(Type) {

    var Edit = "", Add = "", FGetStyledeails = "";

    var idDetails = $("#IEManPower").getDataIDs();

    var Arrindex = 0;
    var lbllength = $(".Hspan").length;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var Style = $('#IEManPower').jqGrid('getCell', CurrRow, 'descrip2');
        if (Style == "STYLES") {
            for (var I = 0; I < lbllength; I++) {
                var ID = I + 1;
                if ($("#col" + ID).text() != "") {

                    Add = $("#HStyletxtcol" + ID).val();

                    if (Add != "") {
                        FGetStyledeails = Add.split('@')
                        for (var u = 0; u < FGetStyledeails.length; u++) {
                            var AllFields = FGetStyledeails[u].split('~');

                            if (AllFields != "") {
                                if (AllFields[0] != "")

                                    if (AllFields[5] == "" || AllFields[5] == "0" || AllFields[5] == "0.00") {
                                        alert('Enter % in Line ' + $("#col" + ID).text());
                                        return;
                                    }
                                //GridJdata[Arrindex] = {
                                //    "compCd": $("#DDLUnit").find('option:selected').text()
                                //       , "colnum": ID
                                //       , "prod_pcs": AllFields[4] == "" ? "0" : AllFields[4]
                                //       , "time_percent": AllFields[5] == "" ? "0" : AllFields[5]
                                //       , "style_id": AllFields[10]
                                //       , "style": AllFields[0]
                                //       , "Other": AllFields[3]
                                //       , "Key_no": AllFields[1]
                                //       , "mc_no": 0
                                //       , "ContCost": 0
                                //       , "Sam": AllFields[9] == "" ? "0" : AllFields[9]
                                //       , "dt": $("#txtdate").val()
                                //       , "Dept": $("#DDLDept").find('option:selected').text()
                                //       , "Shift": $("#DDLSHifr").find('option:selected').val()
                                //       , "ConsCost": 0
                                //       , "ExcludeCost": 0
                                //       , "Description": AllFields[2]
                                //       , "TargetCost_Merch": AllFields[15]
                                //}

                            }
                        }
                    }
                }
            }
        }
    }

    var date = $("#txtdate").val()
    var idDetails = $("#IEManPower").getDataIDs();
    var DDLSHifr = $("#DDLSHifr").find('option:selected').val();
    if (DDLSHifr == "") {
        alert("Please Select Shift")
        return;
    }
    var DDLUnit = $("#DDLUnit").find('option:selected').val();
    if (DDLUnit == "0") {
        alert("Please Select Unit")
        return;
    }
    var DDLDept = $("#DDLDept").find('option:selected').val();
    if (DDLDept == "0") {
        alert("Please Select Departamet")
        return;
    }
    var LinePlane = $("#TotalNoLine").val();
    if (LinePlane == "0" || LinePlane == "") {
        alert("Please Enter Total No. Of Line Including Ideal lines")
        return;
    }

    var dept = $("#DDLDept").find('option:selected').text()

    for (var l = 1; l < 28; l++) {
        var GrandTotal = $(".GrandTotal" + l).text();
        var HStyletxtcol = $("#HStyletxtcol" + l).val();

        if (GrandTotal != "" && GrandTotal != "0") {
            if (HStyletxtcol.toString().length <= 6) {
                var line = $("#col" + l).text();
                alert("Enter Style in line " + line);
                return;
            }

            if (HStyletxtcol.toString().indexOf("undefined") != -1) {
                var line = $("#col" + l).text();
                alert("Enter Style in line " + line);
                return;
            }
        }

        var OTOperator = ($(".OTOperator" + l).val() == "" ? "0" : $(".OTOperator" + l).val());
        var OTHour = ($(".OTHour" + l).val() == "" ? "0" : $(".OTHour" + l).val());

        if (OTOperator == "0" && OTHour != "0" && dept == "SEWING") {
            alert("Enter OT Operator");
            return;
        }

        if (OTOperator != "0" && OTHour == "0" && dept == "SEWING") {
            alert("Enter OT Hour");
            return;
        }
    }

    var Line = 0;
    var lbllength = $(".Hspan").length;
    for (var I = 0; I < lbllength; I++) {
        var ID = I + 1;
        if ($("#col" + ID).text() != "") {
            Line++;
        }

        if ($(".OTOperator" + ID).val() != "" && $(".OTOperator" + ID).val() != "0") {
            if (($(".OTHour" + ID).val() == "" || $(".OTHour" + ID).val() == "0") && dept == 'SEWING') {
                alert("Enter OT Hour");
                return;
            }

        }

        if ($(".GrandTotal" + ID).text().trim() != "" && $(".GrandTotal" + ID).text().trim() != "0") {
            if ($(".WOH" + ID).val().trim() == "" || $(".WOH" + ID).val().trim() == "0") {
                alert("Enter Hour");
                return;
            }

            if ($(".Styletxtcol" + ID).val().trim() == "" || $(".Styletxtcol" + ID).val().trim() == "0") {
                alert("Enter Style Details");
                return;
            }
        }

        var CtrlOther = $("#txtOtherOT-" + ID).length;

        if (typeof CtrlOther !== "undefined" && CtrlOther > 0) {

            var Descrip = $('#IEManPower').jqGrid('getCell', ID, 'descrip2');
            var OtDurationWithDouble = $('#IEManPower2').jqGrid('getCell', ID, 'OT_R');

            var OTEmp = $("#txtOtherOT-" + ID).val().trim() == "" ? "0" : $("#txtOtherOT-" + ID).val();
            var OTFixedEmp = $("#txtOtherFixOT-" + ID).val().trim() == "" ? "0" : $("#txtOtherFixOT-" + ID).val()

            if (Descrip != "MACHINE OPERATOR (GRADE (A)" && Descrip != "MACHINE OPERATOR (GRADE (A))"
                && Descrip != "MACHINE OPERATOR (GRADE (A) )" && Descrip != "OPERATOR(CONT)") {
                if (OtDurationWithDouble != '0' && OtDurationWithDouble != "")//&& date > '25-Sep-2018'
                {
                    if (OTEmp == "" && OTFixedEmp == "") {
                        alert("Other Employee or Allocated Employee can't be 0 in " + Descrip);
                        return;
                    }

                    if (parseFloat(OTEmp) + parseFloat(OTFixedEmp) <= 0) {
                        alert("Other Employee or Allocated Employee can't be 0 in " + Descrip);
                        return;
                    }
                }
            }

        }
    }


    var shift = $("#DDLSHifr").find('option:selected').val()
    var compCd = $("#DDLUnit").find('option:selected').text()
    var deptId = $("#DDLDept").find('option:selected').val()

    var tot_line = Line;
    var IE_Class = GetGridData();
    var IE_Header = GetHeaderData();
    var IelineStyle = GetStyleProd();

    $.ajax({
        type: 'POST',
        url: URL + "/LineWiseManSave",
        data: "{IE_Class:" + JSON.stringify(IE_Class) + ",section:" + JSON.stringify(Type) + ",IE_Header:" + JSON.stringify(IE_Header)
            + ",date:" + JSON.stringify(date) + ",shift:" + JSON.stringify(shift) + ",compCd:" + JSON.stringify(compCd) + ",deptId:" + JSON.stringify(deptId) + ",dept:" + JSON.stringify(dept) + ",tot_line:" + JSON.stringify(tot_line) + ",IelineStyle:" + JSON.stringify(IelineStyle) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert("Save Successfully!");
                window.location.reload();
                $("#btnApproved").show();
                $("#btnApproved").val("Approved");
            } else {
                alert("Error.......!")
            }
        }
    });
}

function Insert_CST_TempStyle(type) {

    var Check = CheckProductionEntry();
    var number = Check.replace(/[^0-9]/g, '')
    if (number != 0)
        return;

    var IE_Class = GetTempStyleforPlan();
    $("#BtnSavePlanEntry").show();
    var Date = $("#txtdate").val();
    var DDLUnit = $("#DDLUnit").find('option:selected').text();
    var shift = $("#DDLSHifr").find('option:selected').val()

    $('#gv_PlanEntry').jqGrid('GridUnload');

    $("#gv_PlanEntry").jqGrid({
        url: URL + "/Insert_CST_TempStyle",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { IE_Class: IE_Class, Date: Date, compcd: DDLUnit, Shift: shift },

        colNames: ['Style', 'Key Number', 'Description', 'Line No', 'Prod. Qty', 'OP', 'Hour', 'Running <br/>Days', 'SAM', 'Eff', 'Plan PCS', '', '', ''],
        colModel: [
            { name: 'StyleNo', index: 'StyleNo', align: 'Left', width: 100, },
            { name: 'Key_no', index: 'Key_no', align: 'Left', width: 100, },
            { name: 'Desc', index: 'Desc', align: 'Left', width: 80, },
            { name: 'Line_No', index: 'Line_No', align: 'Left', width: 60, },
            { name: 'ProdQty', index: 'ProdQty', align: 'right', width: 60, },
            { name: 'OP', index: 'OP', align: 'right', width: 40, },
            { name: 'hours', index: 'hours', align: 'right', width: 40, },
            { name: 'Days', index: 'Days', align: 'right', width: 50, },
            { name: 'RSAM', index: 'RSAM', align: 'right', width: 60, formatter: txtSAM },
            { name: 'Eff', index: 'Eff', align: 'right', width: 40, },
            { name: 'PlanPCS', index: 'PlanPCS', align: 'right', width: 60, formatter: txtPlanPCS },
            { name: 'style', index: 'style', hidden: true },
            { name: 'SAM', index: 'SAM', hidden: true },
            { name: 'ManualPlan', index: 'ManualPlan', hidden: true },
        ],
        height: 260,
        width: 740,
        rowNum: 400,
        rownumbers: true,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: false,
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            // BindManpowerGrid();

            var idDetails = $("#gv_PlanEntry").getDataIDs().length;


            if (idDetails > 0) {
                $("#DivPlanEntry").dialog({
                    width: 800,
                    height: 400,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    position: ['center', 'center'],
                    title: "Manual Planning",
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");
            }
            else {
                LineWiseManSave(type);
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
    })

}

function txtSAM(cellvalue, options, rowObject) {

    return '<input type="text" onkeypress="return restrictInput(this, event);"    style="text-align:right;width: 44px;"    class="txtPer"  value="' + rowObject.SAM + '" id="txtSAM-' + options.rowId + '" />';
}

function txtPlanPCS(cellvalue, options, rowObject) {
    if (typeof cellvalue === "undefined") {
        cellvalue = "0";
    }
    return '<input type="text" onkeypress="return restrictInput(this, event);"    style="text-align:right;width: 44px;"    class="txtPer"  value="' + cellvalue + '" id="txtPlanPCS-' + options.rowId + '" />';
}

function GetGridData() {

    var GridJdata = new Array();
    var idDetails = $("#IEManPower").getDataIDs();
    var Arrindex = 0;
    var Descrip = "";

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var descrip2 = $('#IEManPower').jqGrid('getCell', CurrRow, 'descrip2')

        if (descrip2 == "WORKING HOURS") {
            Descrip = $("#IEManPower_frozen #descrip1" + CurrRow).html();
        } else if (descrip2 == "WORKING HOURS(OT)") {
            Descrip = $("#IEManPower_frozen #descrip1" + CurrRow).html();
        } else {
            Descrip = $('#IEManPower').jqGrid('getCell', CurrRow, 'descrip1')
        }
        var Desc3 = $('#IEManPower').jqGrid('getCell', CurrRow, 'descrip3')
        var GSS = Desc3.split(".")

        GridJdata[Arrindex] = {
            "section": 2
            , "tblRoId": $('#IEManPower').jqGrid('getCell', CurrRow, 'tblRoId')
            , "dt": $("#txtdate").val()
            , "shift": $("#DDLSHifr").find('option:selected').val()
            , "compCd": $("#DDLUnit").find('option:selected').text()
            , "deptId": $("#DDLDept").find('option:selected').val()
            , "dept": $("#DDLDept").find('option:selected').text()
            , "grdRoId": $('#IEManPower').jqGrid('getCell', CurrRow, 'grdRoId')
            , "descrip1": Descrip
            , "descrip2": $('#IEManPower').jqGrid('getCell', CurrRow, 'descrip2')
            , "descrip3": GSS[0]
            , "ContCost": 0
            , "ForAllLines": 0
            , "FixSal": $('#IEManPower2').jqGrid('getCell', CurrRow, 'FixPads')
            , "per_Pcs": 0
            , "Lock": 0
            , "others_total": 0
            , "others_salary": 0
            , "others_ot": 0
            , "Type": 0
            , "P_type": "S"
            , "Remarks": $("#Remark").val()
            , "Pads": $('#IEManPower').jqGrid('getCell', CurrRow, 'Pads')
            , "tot_line": ($("#TotalNoLine").val() == "" ? "0" : $("#TotalNoLine").val())
            , "sncton_std": 0
            , "ID": $('#IEManPower').jqGrid('getCell', CurrRow, 'ID')
            , "col1": ($("#txtcol1-" + CurrRow).val() == "" ? "" : $("#txtcol1-" + CurrRow).val())
            , "col2": ($("#txtcol2-" + CurrRow).val() == "" ? "" : $("#txtcol2-" + CurrRow).val())
            , "col3": ($("#txtcol3-" + CurrRow).val() == "" ? "" : $("#txtcol3-" + CurrRow).val())
            , "col4": ($("#txtcol4-" + CurrRow).val() == "" ? "" : $("#txtcol4-" + CurrRow).val())
            , "col5": ($("#txtcol5-" + CurrRow).val() == "" ? "" : $("#txtcol5-" + CurrRow).val())
            , "col6": ($("#txtcol6-" + CurrRow).val() == "" ? "" : $("#txtcol6-" + CurrRow).val())
            , "col7": ($("#txtcol7-" + CurrRow).val() == "" ? "" : $("#txtcol7-" + CurrRow).val())
            , "col8": ($("#txtcol8-" + CurrRow).val() == "" ? "" : $("#txtcol8-" + CurrRow).val())
            , "col9": ($("#txtcol9-" + CurrRow).val() == "" ? "" : $("#txtcol9-" + CurrRow).val())
            , "col10": ($("#txtcol10-" + CurrRow).val() == "" ? "" : $("#txtcol10-" + CurrRow).val())
            , "col11": ($("#txtcol11-" + CurrRow).val() == "" ? "" : $("#txtcol11-" + CurrRow).val())
            , "col12": ($("#txtcol12-" + CurrRow).val() == "" ? "" : $("#txtcol12-" + CurrRow).val())
            , "col13": ($("#txtcol13-" + CurrRow).val() == "" ? "" : $("#txtcol13-" + CurrRow).val())
            , "col14": ($("#txtcol14-" + CurrRow).val() == "" ? "" : $("#txtcol14-" + CurrRow).val())
            , "col15": ($("#txtcol15-" + CurrRow).val() == "" ? "" : $("#txtcol15-" + CurrRow).val())
            , "col16": ($("#txtcol16-" + CurrRow).val() == "" ? "" : $("#txtcol16-" + CurrRow).val())
            , "col17": ($("#txtcol17-" + CurrRow).val() == "" ? "" : $("#txtcol17-" + CurrRow).val())
            , "col18": ($("#txtcol18-" + CurrRow).val() == "" ? "" : $("#txtcol18-" + CurrRow).val())
            , "col19": ($("#txtcol19-" + CurrRow).val() == "" ? "" : $("#txtcol19-" + CurrRow).val())
            , "col20": ($("#txtcol20-" + CurrRow).val() == "" ? "" : $("#txtcol20-" + CurrRow).val())
            , "col21": ($("#txtcol21-" + CurrRow).val() == "" ? "" : $("#txtcol21-" + CurrRow).val())
            , "col22": ($("#txtcol22-" + CurrRow).val() == "" ? "" : $("#txtcol22-" + CurrRow).val())
            , "col23": ($("#txtcol23-" + CurrRow).val() == "" ? "" : $("#txtcol23-" + CurrRow).val())
            , "col24": ($("#txtcol24-" + CurrRow).val() == "" ? "" : $("#txtcol24-" + CurrRow).val())
            , "col25": ($("#txtcol25-" + CurrRow).val() == "" ? "" : $("#txtcol25-" + CurrRow).val())
            , "col26": ($("#txtcol26-" + CurrRow).val() == "" ? "" : $("#txtcol26-" + CurrRow).val())
            , "col27": ($("#txtcol27-" + CurrRow).val() == "" ? "" : $("#txtcol27-" + CurrRow).val())
            , "col28": ($("#txtcol28-" + CurrRow).val() == "" ? "" : $("#txtcol28-" + CurrRow).val())
            , "OTEmp": ($("#txtOtherOT-" + CurrRow).val() == "" ? "" : $("#txtOtherOT-" + CurrRow).val())
            , "OTFixedEmp": ($("#txtOtherFixOT-" + CurrRow).val() == "" ? "" : $("#txtOtherFixOT-" + CurrRow).val())
            , "OT_R": $('#IEManPower2').jqGrid('getCell', CurrRow, 'OT_R')
            , "OtDurationWithDouble": $('#IEManPower2').jqGrid('getCell', CurrRow, 'OtDurationWithDouble')
            , "Basic": $('#IEManPower2').jqGrid('getCell', CurrRow, 'Basic')
            , "PF_COUNT": $('#IEManPower2').jqGrid('getCell', CurrRow, 'PF_COUNT')
            , "PF_Limit": $('#IEManPower2').jqGrid('getCell', CurrRow, 'PF_Limit')
            , "ESI_COUNT": $('#IEManPower2').jqGrid('getCell', CurrRow, 'ESI_COUNT')
            , "ESI_Limit": $('#IEManPower2').jqGrid('getCell', CurrRow, 'ESI_Limit')
            , "ESI_OT": $('#IEManPower2').jqGrid('getCell', CurrRow, 'ESI_OT')
            , "BONUS_COUNT": $('#IEManPower2').jqGrid('getCell', CurrRow, 'BONUS_COUNT')
            , "BONUS_Limit": $('#IEManPower2').jqGrid('getCell', CurrRow, 'BONUS_Limit')
            , "Gratuity_COUNT": $('#IEManPower2').jqGrid('getCell', CurrRow, 'Gratuity_COUNT')

        }
        GridJdata[Arrindex]
        Arrindex += 1;

    }
    return GridJdata;
}

function GetHeaderData() {
    var GridJdata = new Array();
    var Arrindex = 0;
    GridJdata[Arrindex] = {
        "col1": ($("#col1").text())
        , "col2": ($("#col2").text())
        , "col3": ($("#col3").text())
        , "col4": ($("#col4").text())
        , "col5": ($("#col5").text())
        , "col6": ($("#col6").text())
        , "col7": ($("#col7").text())
        , "col8": ($("#col8").text())
        , "col9": ($("#col9").text())
        , "col10": ($("#col10").text())
        , "col11": ($("#col11").text())
        , "col12": ($("#col12").text())
        , "col13": ($("#col13").text())
        , "col14": ($("#col14").text())
        , "col15": ($("#col15").text())
        , "col16": ($("#col16").text())
        , "col17": ($("#col17").text())
        , "col18": ($("#col18").text())
        , "col19": ($("#col19").text())
        , "col20": ($("#col20").text())
        , "col21": ($("#col21").text())
        , "col22": ($("#col22").text())
        , "col23": ($("#col23").text())
        , "col24": ($("#col24").text())
        , "col25": ($("#col25").text())
        , "col26": ($("#col26").text())
        , "col27": ($("#col27").text())
        , "col28": ($("#col28").text())
        , "ID": $("#HID").val()


    }
    GridJdata[Arrindex]
    Arrindex += 1;
    return GridJdata;
}

function GetTempStyleforPlan() {
    var Edit = "", Add = "", FGetStyledeails = "";
    var GridJdata = new Array();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    var idDetails = $("#IEManPower").getDataIDs();

    var Arrindex = 0;
    var lbllength = $(".Hspan").length;
    var LineNo = "";

    var OP_row = 0;
    var OP_OT_row = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var Style = $('#IEManPower').jqGrid('getCell', CurrRow, 'descrip2');
        if (Style == "OPERATOR")
            OP_row = CurrRow;
        if (Style == "OPERATOR(OT)")
            OP_OT_row = CurrRow;

        if (Style == "STYLES") {
            for (var I = 0; I < lbllength; I++) {
                var ID = I + 1;
                if ($("#col" + ID).text() != "") {

                    Add = $("#HStyletxtcol" + ID).val();
                    LineNo = $("#col" + ID).text();


                    if (Add != "") {
                        FGetStyledeails = Add.split('@')
                        for (var u = 0; u < FGetStyledeails.length; u++) {
                            var AllFields = FGetStyledeails[u].split('~');

                            if (AllFields != "") {
                                if (AllFields[0] != "")


                                    GridJdata[Arrindex] = {
                                        "dt": $("#txtdate").val()
                                        , "compcd": $("#DDLUnit").find('option:selected').text()
                                        , "Shift": $("#DDLSHifr").find('option:selected').val()
                                        , "Key_no": AllFields[1]
                                        , "Style": AllFields[10]
                                        , "Desc": AllFields[2]
                                        , "Line_No": LineNo
                                        , "OP": $("#txtcol" + ID + "-" + OP_row).val()
                                        , "OP_OT": $("#txtcol" + ID + "-" + OP_OT_row).val()
                                        , "Wrk_Hr": $(".WOH" + ID).val()
                                        , "Wrk_Hr_OT": $(".OTHour" + ID).val()
                                        , "time_per": AllFields[5] == "" ? "0" : AllFields[5]
                                        , "ProdQty": AllFields[4] == "" ? "0" : AllFields[4]
                                    }


                                GridJdata[Arrindex]
                                Arrindex += 1;
                            }
                        }
                    }
                }
            }
        }
    }
    return GridJdata;
}

function GetStyleProd() {
    var Edit = "", Add = "", FGetStyledeails = "";
    var GridJdata = new Array();
    var DDLDept = $("#DDLDept").find('option:selected').text();
    var idDetails = $("#IEManPower").getDataIDs();

    var Arrindex = 0;
    var lbllength = $(".Hspan").length;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var Style = $('#IEManPower').jqGrid('getCell', CurrRow, 'descrip2');
        if (Style == "STYLES") {
            for (var I = 0; I < lbllength; I++) {
                var ID = I + 1;
                if ($("#col" + ID).text() != "") {

                    Add = $("#HStyletxtcol" + ID).val();

                    //Edit = $("#HStyletxtcol" + ID + "-" + CurrRow).val();
                    //if (Edit != "") {
                    //Add = $("#HStyletxtcol" + ID + "-" + CurrRow).val()
                    //} else {
                    //    Add = $("#HStyleAddtxtcol" + ID + "-" + CurrRow).val()
                    //}

                    if (Add != "") {
                        FGetStyledeails = Add.split('@')
                        for (var u = 0; u < FGetStyledeails.length; u++) {
                            var AllFields = FGetStyledeails[u].split('~');

                            if (AllFields != "") {
                                if (AllFields[0] != "")
                                    //if (DDLDept.trim() == "SEWING") {
                                    //    if (AllFields[15] == "0" || AllFields[15] == "") {
                                    //        alert("Please Enter TargetCost Given By Merchant")
                                    //        return;
                                    //    }
                                    //}

                                    GridJdata[Arrindex] = {
                                        "compCd": $("#DDLUnit").find('option:selected').text()
                                        , "colnum": ID
                                        , "prod_pcs": AllFields[4] == "" ? "0" : AllFields[4]
                                        , "time_percent": AllFields[5] == "" ? "0" : AllFields[5]
                                        , "style_id": AllFields[10]
                                        , "style": AllFields[0]
                                        , "Other": AllFields[3]
                                        , "Key_no": AllFields[1]
                                        , "mc_no": AllFields[6]
                                        , "ContCost": AllFields[7]
                                        , "Sam": AllFields[9] == "" ? "0" : AllFields[9]
                                        , "dt": $("#txtdate").val()
                                        , "Dept": $("#DDLDept").find('option:selected').text()
                                        , "Shift": $("#DDLSHifr").find('option:selected').val()
                                        , "ConsCost": AllFields[8]
                                        , "ExcludeCost": 0
                                        , "Description": AllFields[2]
                                        , "TargetCost_Merch": AllFields[15]
                                        , "ContCostType": AllFields[16]
                                    }
                                GridJdata[Arrindex]
                                Arrindex += 1;
                            }
                        }
                    }
                }
            }
        }
    }
    return GridJdata;
}

//////// Aprove and Un-Approve
function SaveApproveUnAProve(App) {

    var IE_Class = GetID();
    var date = $("#txtdate").val()
    var shift = $("#DDLSHifr").find('option:selected').val()
    var compCd = $("#DDLUnit").find('option:selected').text()
    var dept = $("#DDLDept").find('option:selected').text()

    $.ajax({
        type: 'POST',
        url: URL + "/SaveApproveUnAProve",
        data: "{IE_Class:" + JSON.stringify(IE_Class) + ",date:" + JSON.stringify(date) + ",shift:" + JSON.stringify(shift) + ",compCd:" + JSON.stringify(compCd) + ",dept:" + JSON.stringify(dept) + ",App:" + JSON.stringify(App) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            var AlertType = "";

            if (ret != 0) {
                if (App == "0") {
                    AlertType = "Un-Approved";
                    $("#btnApproved").val('Un-Approved');
                    $(".IEtxt").attr('disabled', true);
                    $("#btnDelete").hide();
                    $("btnAddSave").hide();
                    $("btnDelete").hide();
                    $("btnQuit").hide();
                } else if (App == "1") {
                    AlertType = "Approved";
                    $("#btnApproved").val('Approved');
                    $(".IEtxt").attr('disabled', false);
                    $("#btnDelete").show();
                    $("btnAddSave").show();
                    $("btnDelete").show();
                    $("btnQuit").show();
                }

                alert("Successfully " + AlertType + " !");

            }
        }
    });
}

function GetID() {
    var GridJdata = new Array();
    var idDetails = $("#IEManPower").getDataIDs();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        if ($('#IEManPower').jqGrid('getCell', CurrRow, 'ID') != "") {
            GridJdata[Arrindex] = {
                "ID": $('#IEManPower').jqGrid('getCell', CurrRow, 'ID')
            }
            GridJdata[Arrindex]
            Arrindex += 1;
        }
    }
    return GridJdata;

}
/// Delete Method
function DeleteAll() {

    var DDLSHifr = $("#DDLSHifr").find('option:selected').val();
    if (DDLSHifr == "") {
        alert("Please Select Shift")
        return;
    }
    var DDLUnit = $("#DDLUnit").find('option:selected').val();
    if (DDLUnit == "0") {
        alert("Please Select Unit")
        return;
    }
    var DDLDept = $("#DDLDept").find('option:selected').val();
    if (DDLDept == "0") {
        alert("Please Select Departamet")
        return;
    }

    var date = $("#txtdate").val()
    var shift = $("#DDLSHifr").find('option:selected').val()
    var compCd = $("#DDLUnit").find('option:selected').text()
    var deptId = $("#DDLDept").find('option:selected').val()
    var dept = $("#DDLDept").find('option:selected').text()


    $.ajax({
        type: 'POST',
        url: URL + "/DeleteAll",
        data: "{date:" + JSON.stringify(date) + ",shift:" + JSON.stringify(shift) + ",compCd:" + JSON.stringify(compCd) + ",deptId:" + JSON.stringify(deptId) + ",dept:" + JSON.stringify(dept) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != 0) {
                alert("Delete Successfully!")
            } else {
                alert("Error.......!")
            }
        }
    });
}

function ChangeWorkingRowCOlor(Id) {
    $("#IEManPower2 .jqgrow").css('background', 'white');
    // $(".jqgrow").css('background', 'white');

    var gridName = "IEManPower";
    ChangeRowColor(gridName);

    $("#IEManPower").find("#" + Id + "").css('background', 'rgb(237, 191, 249)');
    $("#IEManPower2").find("#" + Id + "").css('background', 'rgb(237, 191, 249)');

    var scrollPosition = jQuery("#IEManPower").closest(".ui-jqgrid-bdiv").scrollTop()

    jQuery("#IEManPower2").closest(".ui-jqgrid-bdiv").scrollTop(scrollPosition);
    $("#IEManPower2").find("#" + Id + "").focus();

}

function SelectDropDown(AutoID, Type) {

    if (Type == "" || Type == "S") {
        var StyleID = $("#StyleProd").jqGrid('getCell', AutoID, 'StyleID');
        $("#DLLStyle-" + AutoID).val(StyleID).find('option:selected');
    }

    if (Type == "" || Type == "P") {
        var HProcess = $("#StyleProd").jqGrid('getCell', AutoID, 'HProcess');
        $('#DLLProcess-' + AutoID + ' option').filter(function () {
            return $(this).text() == HProcess;
        }).prop("selected", true);

        if (HProcess == "LINE SETTING")
            $("#txtQyt1-" + AutoID).prop('readonly', false);
    }
}


