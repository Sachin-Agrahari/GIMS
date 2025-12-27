var URL = "ProdBillPassing.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    $("#DDLBuyer").change(function () {
        $("#txtBuyer").val($(this).find("option:selected").text());
        BindStyle('DDLStyle', 2, "");
    });
    $("#DDLJobber").change(function () {
        $("#txtJobber").val($(this).find("option:selected").text());
        BindCommondDropDown('DDLProcess', 5, 'Process', '');
        BindCommondDropDown('DDLUnit', 6, 'Unit', '');
        //BindProcess('DDLProcess', 5, 0);
        TaxType();
    });

    $("#DDLProcess").change(function () {
        $("#HSelKeyNumber").val('');
        $("#HSelPoProcess").val('');

        $("#txtProcess").val($(this).find("option:selected").text());
        $("#HPoProcesstype").val($(this).find("option:selected").val());
    });

    $("#DDLUnit").change(function () {

        $("#txtUnit").val($(this).find("option:selected").val());

        $("#HTabType1").val(0);
        $("#HTabType2").val(0);
        $("#HTabType3").val(0);

        SetGridLegend();
        setTimeout(function () {
            BindSummaryGrid(0);
            BindFabOrder(1);
            BindFabReceiving(2);
            BindFabAltOrder(3);
            BindFabAltReceiving(4);

        }, 500);

    });

    $("#BtnSave").click(function () {
        if (ValidateSave() == false)
            return;
        ValidateDuplicateBill();

        //var Check =        
        //var number = Check.replace(/[^0-9]/g, '')
        //if (number == 0)
        //    return;
    });

    MultipleSelect();
    $('#tab-wrapper li:first').addClass('active');
    $('#tab-body > div').hide();
    $('#tab-body > div:first').show();
    $('#tab-wrapper a').click(function () {
        $('#tab-wrapper li').removeClass('active');
        $(this).parent().addClass('active');
        var activeTab = $(this).attr('href');
        $('#tab-body > div:visible').hide();
        $(activeTab).show();
        return false;
    });
    $("#ExpandAlteration").click(function () {
        var src = $("#IdExpandAlteration").attr('src');
        var tarr = src.split('/');
        var file = tarr[tarr.length - 1];
        var data = file.split('.')[0];

        if (data == 'plus1') {
            $("#IdExpandAlteration").attr("src", "../../../images/minus.gif");
            $("#TRAlteration").show();
            $("#IdExpandAlterationText").hide();
        }
        else {
            $("#IdExpandAlteration").attr("src", "../../../images/plus1.png");
            $("#TRAlteration").hide();
            $("#IdExpandAlterationText").show();
        }
    });
    $("#ExpandProdSummary").click(function () {
        var src = $("#ImgSummary").attr('src');
        var tarr = src.split('/');
        var file = tarr[tarr.length - 1];
        var data = file.split('.')[0];

        if (data == 'plus1') {
            $("#ImgSummary").attr("src", "../../../images/minus.gif");
            $("#TRProductionSummary").show();
            $("#LblProdSummary").hide();
        }
        else {
            $("#ImgSummary").attr("src", "../../../images/plus1.png");
            $("#TRProductionSummary").hide();
            $("#LblProdSummary").show();
        }
    });
    $("#ExpandOther").click(function () {
        var src = $('#IdExpandOther').attr('src');
        var tarr = src.split('/');
        var file = tarr[tarr.length - 1];
        var data = file.split('.')[0];

        if (data == 'plus1') {
            $("#IdExpandOther").attr("src", "../../../images/minus.gif");
            $("#TRReturnReject").show();
            $("#IdExpandText").hide();
            BindFabAltReturn(5);
            BindFabAltReject(6);
        }
        else {
            $("#IdExpandOther").attr("src", "../../../images/plus1.png");
            $("#TRReturnReject").hide();
            $("#IdExpandText").show();
        }
    });
    $("#BtnAdd").click(function () {
        location.href = "/ExportOrder/UpDation/Invoice_Detail/ProdBillPassing.aspx?Mode=0";
    });
    $("#BtnModify").click(function () {
        location.href = "/ExportOrder/UpDation/Invoice_Detail/ProdBillPassing.aspx?Mode=1";
    });
    $("#BtnSearch").click(function () {
        BindChallanNo();
        BindEditGrid();
        $("#DialogOpen").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 350,
            width: 780,
            title: "Edit Record"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");
    });
    $(function () {
        var content = $('#myContent').val();
        $('#txtProdChallanNo').keyup(function () {
            if ($('#txtProdChallanNo').val() != content) {
                content = $('#txtProdChallanNo').val();
                BindChallanNo();
                BindEditGrid();
            }
        });

        var content1 = "";
        $('#txtSBuyer').keyup(function () {
            if ($('#txtSBuyer').val() != content1) {
                content1 = $('#txtSBuyer').val();
                BindAlleditDropDown('DDLSBuyer', 1, 0);
            }
        });

        $("#DDLSBuyer").change(function () {
            BindAlleditDropDown('DDLSStyle', 2, 0);
        })

        var content2 = "";
        $('#txtSStyle').keyup(function () {
            if ($('#txtSStyle').val() != content2) {
                content2 = $('#txtSStyle').val();
                BindAlleditDropDown('DDLSStyle', 2, 0);
            }
        });
        $("#DDLSStyle").change(function () {
            BindAlleditDropDown('DDLSKeyNO', 3, 0);
        })

        var content3 = "";
        $('#txtSKeyNO').keyup(function () {
            if ($('#txtSKeyNO').val() != content3) {
                content3 = $('#txtSKeyNO').val();
                BindAlleditDropDown('DDLSKeyNO', 3, 0);
            }

        });

        $("#DDLSKeyNO").change(function () {
            BindAlleditDropDown('DDLSProcess', 4, 0);
            BindEditGrid()
        })


        var content4 = "";
        $('#txtSProcess').keyup(function () {
            if ($('#txtSProcess').val() != content4) {
                content4 = $('#txtSProcess').val();
                BindAlleditDropDown('DDLSProcess', 4, 0);
            }
        });

        $("#DDLSProcess").change(function () {
            BindAlleditDropDown('DDLProdChallanNo', 5, 0);
            BindEditGrid()
        })


    });
    $("#btnShow").click(function () {
        $("#HTabType1").val(0);
        $("#HTabType2").val(0);
        $("#HTabType3").val(0);
        $("#HSelKeyNumber").val('');
        $("#HSelPoProcess").val('');

        $("#DialogOpen").dialog('close');
        BindEditableFileds();
    });
    $("#txtBiilQty").keyup(function () {
        CalTotalVal();
    });
    $("#txtOther").keyup(function () {
        CalTotalVal();
    });
    $("#txtTotalDisc").keyup(function () {
        CalTotalVal();
    });
    $("#DDLProdChallanNo").change(function () {
        if ($(this).find('option:selected').val() != 0) {
            $("#txtProdChallanNo").val($(this).find('option:selected').val());
        }
        else
            $("#txtProdChallanNo").val($(this).find('option:selected').text());
        BindEditGrid();
    });
    $("#BtnDelete").click(function () {
        if (ValidateEdit() == false)
            return;

        $("#LblMsg").text('Are you sure to delete ?');

        $("#DialogConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 150,
            width: 200,
            title: "Confirmation",
            buttons: {
                "Confirm": function () {
                    $("#DialogConfirm").dialog('close');
                    var Mode = $("#HMode").val();
                    if (Mode == 1) {
                        DeleteChallan(0);
                    }

                },
                "Cancel": function () {
                    $("#DialogConfirm").dialog('close');

                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");



    });

    $("#txtStyleNO").keyup(function () {
        var filter = $(this).val(), count = 0;
        $("#DVStyle label").each(function () {
            if ($(this).text().search(new RegExp(filter, "i")) < 0) {
                $(this).hide();
            } else {
                $(this).show();
            }
        });
    });

    $("#txtKeyNumber").keyup(function () {
        var filter = $(this).val(), count = 0;
        $("#DVKeyNumber label").each(function () {
            if ($(this).text().search(new RegExp(filter, "i")) < 0) {
                $(this).hide();
            } else {
                $(this).show();
            }
        });
    });

    $("#txtBuyer").bind("keyup", function (e) {
        ExpandDropdown("#DDLBuyer", "#txtBuyer");
        var filter = $(this).val();
        $('#DDLBuyer option').each(function () {
            if ($(this).text().trim().toString().toUpperCase().indexOf(filter.trim().toString().toUpperCase()) > -1) {
                $(this).show();
            } else {
                $(this).hide();
            }
        });

    });

    $("#LProd").click(function () {
        $("#HTabType1").val(1);
        $("#TblDetail").show();
    });
    $("#Linv").click(function () {
        if ($("#HTabType2").val() != 1) {
            $("#HTabType2").val(1);
            BindInventoryIssued1(0);
            BindInventoryIssued2(1);
        }
        $("#TblDetail").hide();
    });
    $("#LInvSummary").click(function () {
        if ($("#HTabType3").val() != 1) {
            $("#HTabType3").val(1);
            BindInventorySummary(2);

        }
        $("#TblDetail").show();
    });
    $("#BtnPrint").click(function () {
        if (ValidateEdit() == false)
            return;
        PrintReport();
    });
    $("#DDLSBuyer").change(function () {
        $("#txtSBuyer").val($(this).find('option:selected').text());
        BindEditGrid();
    });
    $("#DDLSStyle").change(function () {
        $("#txtSStyle").val($(this).find('option:selected').text());
        BindEditGrid();
    });
    $("#DDLSKeyNO").change(function () {
        $("#txtSKeyNO").val($(this).find('option:selected').text());
        BindEditGrid();
    });
    $("#DDLSProcess").change(function () {
        $("#txtSProcess").val($(this).find('option:selected').text());
        BindEditGrid();
    });

    $("#TxtFreightPer").keyup(function () {
        CalTotalVal();
    });
    $("#TxtOther_NT").keyup(function () {
        CalTotalVal();
    });
    $("#TxtRoudOff").keyup(function () {

        var RoundOff = $("#TxtRoudOff").val() == "" ? "0" : $("#TxtRoudOff").val();

        if (parseFloat(RoundOff) > 1 || parseFloat(RoundOff) < -1) {
            alert("Round value not be less than -1 and greater than 1");
            $("#TxtRoudOff").val(0);
        }
        else
            CalTotalVal();
    });
    $("#DDLTaxType").change(function () {
        CalTotalVal();
    });
    $('#TxtProdledgdate').change(function () {
        GenerateChallan();
    });

});

function OnLoadCallEditMethod(CompCode, Company, Factory, Username, Compname, Mode, DeletePer) {
    $("#HPermission").val(DeletePer);

    $('#TxtProdledgdate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
    }).datepicker("setDate", "0");

    $('#txtBillDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
    }).datepicker("setDate", "0");

    $('#TxtDebitDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
    }).datepicker("setDate", "0");

    $("#HCompcode").val(CompCode);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HUsername").val(Username);
    $("#HCompname").val(Compname);
    $("#HMode").val(Mode);
    if (Mode == 0) {
        $("#BtnAdd").css('background', 'red');
    }
    else if (Mode == 1) {
        $("#BtnModify").css('background', 'red');
        $("#BtnSearch").show();
        $("#BtnPrint").show();
        DisableControl();
        if (DeletePer == 1)
            $("#BtnDelete").show();
    }
    GenerateChallan();
    BindCommondDropDown("DDLBuyer", 1, "Buyer", 0);
    BindTax();
}
function GenerateChallan() {
    var CompCode = $("#HCompcode").val();
    var Prodledgdate=  $('#TxtProdledgdate').val();

    $.ajax({
        type: 'POST',
        url: URL + "/GenerateChallanNo",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",Prodledgdate:" + JSON.stringify(Prodledgdate) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblProdLedgNo").text(response.d);
        }
    });

}
function BindCommondDropDown(Ctrl, BindType, FieldName, SelValue) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();
    if (typeof Jobber === "undefined") {
        Jobber = 0;
    }

    $('#' + Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(CompCode), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), KeyNumber: JSON.stringify(KeyNumber)
            , Jobber: JSON.stringify(Jobber), BindType: JSON.stringify(BindType)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var Count = 1;
            if (SelValue == '')
                $('#' + Ctrl).append($("<option selected='true'></option>").attr("value", 0).text('-Select-'));

            $.each(response.d, function () {
                if (SelValue == this.DataId)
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

function BindStyle(Ctrl, BindType, Selvalue) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();

    $('#DVStyle').find('label').remove();
    $('#DVStyle').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(CompCode), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), KeyNumber: JSON.stringify(KeyNumber), Jobber: JSON.stringify(Jobber)
            , BindType: JSON.stringify(BindType)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVStyle').append("<br/>");
            $.each(response.d, function () {
                if (Selvalue == this.DataId)
                    $('#DVStyle').append($("<label><input type='checkbox' checked='checked'  id='ChkStyleNo' class='cStyleNo' name='StyleNo' value=" + this.DataId + " onchange='CheckStyle();' />&nbsp;&nbsp;" + this.DataValue + " </br id='RBS'></label>"));
                else
                    $('#DVStyle').append($("<label><input type='checkbox' id='ChkStyleNo' class='cStyleNo' name='StyleNo' value=" + this.DataId + " onchange='CheckStyle();' />&nbsp;&nbsp;" + this.DataValue + " </br id='RBS'></label>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindKeyNO(Ctrl, BindType, Selval) {

    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();

    $('#DVKeyNumber').find('label').remove();
    $('#DVKeyNumber').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(CompCode), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), KeyNumber: JSON.stringify(KeyNumber), Jobber: JSON.stringify(Jobber)
            , BindType: JSON.stringify(BindType)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVKeyNumber').append("<br/>");
            $.each(response.d, function () {
                if (Selval == this.DataId)
                    $('#DVKeyNumber').append($("<label><input type='checkbox' checked='checked' id='ChkKeyNumber' class='cKeyNumber' name='KeyNumber' value=" + this.DataId + " onchange='ChecKeyNumber();' />&nbsp;&nbsp;" + this.DataValue + "</br></label>"));
                else
                    $('#DVKeyNumber').append($("<label><input type='checkbox' id='ChkKeyNumber' class='cKeyNumber' name='KeyNumber' value=" + this.DataId + " onchange='ChecKeyNumber();' />&nbsp;&nbsp;" + this.DataValue + "</br></label>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindProcess(Ctrl, BindType, Selval) {

    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();

    $('#DVProcess').find('label').remove();
    $('#DVProcess').find('br').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(CompCode), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), KeyNumber: JSON.stringify(KeyNumber), Jobber: JSON.stringify(Jobber)
            , BindType: JSON.stringify(BindType)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#DVProcess').append("<br/>");
            $.each(response.d, function () {
                if (Selval == this.DataId)
                    $('#DVProcess').append($("<label><input type='checkbox' checked='checked' id='ChkProcess' class='cProcess' name='Process' value=" + this.DataId + " onchange='CheckProcess();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
                else
                    $('#DVProcess').append($("<label><input type='checkbox' id='ChkProcess' class='cProcess' name='Process' value=" + this.DataId + " onchange='CheckProcess();' />&nbsp;&nbsp;" + this.DataValue + "</label><br id='RBS'</br>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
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
function MultipleSelect() {
    $("#DDLStyle").click(function () {
        $("#DDL_Style").slideToggle();

    });
    $("#DVStyle").mouseout(function (event) {

        //  var DVStyle = $("#DVStyle");

        var list = traverseChildren(DVStyle);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }

        $("#DDL_Style").slideToggle();

        if ($("#txtStyleNO").val() != $('#DDLStyle').attr('title')) {

            $("#KeyNumberSelAll").prop("checked", false);
            //   $("#txtStyleNO").val('-Style-');
            BindKeyNO('DDLKeyNumber', 3, 0);

            $('#DDLStyle').attr('title', $("#txtStyleNO").val());
        }


    });
    $("#txtStyleNO").click(function () {
        $("#DDL_Style").slideToggle();
    });

    $("#DDLKeyNumber").click(function () {
        $("#DDL_KeyNumber").slideToggle();
    });
    $("#DVKeyNumber").mouseout(function (event) {

        var list = traverseChildren(DVKeyNumber);
        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }

        $("#DDL_KeyNumber").slideToggle();
        if ($("#txtKeyNumber").val() != $('#DDLKeyNumber').attr('title')) {
            $('#DDLKeyNumber').attr('title', $("#txtKeyNumber").val());

            //  $("#KeyReferenceSelAll").prop("checked", false);
            //  $("#txtReference").val('-Reference No-');
            BindCommondDropDown("DDLJobber", 4, "Jobber", "");

            //BindReference('DDLReference', 4, 0);
            //  BindCommondDropDown('DDLProcess', 10, 'Process', 0);


        }

    });
    $("#txtKeyNumber").click(function () {
        $("#DDL_KeyNumber").slideToggle();
    });



    //
    //$("#DDLProcess").click(function () {
    //    $("#DDL_Process").slideToggle();
    //});
    //$("#DVProcess").mouseout(function (event) {

    //    var list = traverseChildren(DVProcess);
    //    var e = event.toElement || event.relatedTarget;
    //    if (!!~list.indexOf(e)) {
    //        return;
    //    }

    //    $("#DDL_Process").slideToggle();
    //    if ($("#txtProcess").val() != $('#DDLProcess').attr('title')) {
    //        $('#DDLProcess').attr('title', $("#txtProcess").val());
    //        SetGridLegend();
    //        BindSummaryGrid(0);
    //        BindFabOrder(1);
    //        BindFabReceiving(2);
    //        BindFabAltOrder(3);
    //        BindFabAltReceiving(4);

    //    }

    //});
    //$("#txtProcess").click(function () {
    //    $("#DDL_Process").slideToggle();
    //});
}
function CheckStyle() {

    var CheckedData = $(".cStyleNo:checked").length;
    var AllData = $(".cStyleNo").length;

    if (CheckedData == AllData) {
        $("#StyleNoSelAll").prop("checked", true);
    }
    else {
        $("#StyleNoSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cStyleNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HStyleId").val(Values);
    //  $('#DDLStyle').attr('title', text);
    $('#txtStyleNO').attr('title', text);

    if (text != '') {
        $("#txtStyleNO").val(text);
    }
    else {
        $("#txtStyleNO").val('-Style-');

    }


}
function CheckedStyleAll() {

    $(".cStyleNo").prop('checked', $("#StyleNoSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cStyleNo:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });
    $("#HStyleId").val(Values);
    ///$('#DDLStyle').attr('title', text);
    $('#txtStyleNO').attr('title', text);
    if (text != '') {
        $("#txtStyleNO").val(text);
        $('#txtStyleNO').attr('title', text);
    }
    else {
        $("#txtStyleNO").val('-Style-');
    }
}
function ChecKeyNumber() {

    var CheckedData = $(".cKeyNumber:checked").length;
    var AllData = $(".cKeyNumber").length;

    if (CheckedData == AllData) {
        $("#KeyNumberSelAll").prop("checked", true);
    }
    else {
        $("#KeyNumberSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cKeyNumber:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $('#txtKeyNumber').attr('title', text);

    if (text != '') {
        $("#txtKeyNumber").val(text);

    }
    else {
        $("#txtKeyNumber").val('-Key Number-');
    }
    //$('#DDLKeyNumber').attr('title', text);

}
function CheckedKeyNumberAll() {

    $(".cKeyNumber").prop('checked', $("#KeyNumberSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cKeyNumber:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });



    $('#txtKeyNumber').attr('title', text);

    if (text != '') {
        $("#txtKeyNumber").val(text);
    }
    else {
        $("#txtKeyNumber").val('-Key Number-');
    }
    // $('#DDLKeyNumber').attr('title', text);
}
function CheckProcess() {

    var CheckedData = $(".cProcess:checked").length;
    var AllData = $(".cProcess").length;

    if (CheckedData == AllData) {
        $("#ProcessSelAll").prop("checked", true);
    }
    else {
        $("#ProcessSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cProcess:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });
    $("#HPoProcesstype").val(Values);
    $('#txtProcess').attr('title', text);

    if (text != '') {
        $("#txtProcess").val(text);

    }
    else {
        $("#txtProcess").val('-Process-');
    }


}
function CheckedProcessAll() {

    $(".cProcess").prop('checked', $("#ProcessSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cProcess:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });
    $("#HPoProcesstype").val(Values);
    $('#txtProcess').attr('title', text);

    if (text != '') {
        $("#txtProcess").val(text);
    }
    else {
        $("#txtProcess").val('-Process-');
    }
    // $('#DDLKeyNumber').attr('title', text);
}
function traverseChildren(elem) {
    var children = [];
    var q = [];
    q.push(elem);
    while (q.length > 0) {
        var elem = q.pop();
        children.push(elem);
        pushAll(elem.children);
    }
    function pushAll(elemArray) {
        for (var i = 0; i < elemArray.length; i++) {
            q.push(elemArray[i]);
        }
    }
    return children;
}

function BindSummaryGrid(BindType) {

    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();

    var Unit = $("#txtUnit").val();//$("#DDLUnit").find("option:selected").val();//


    $('#GrdSummary').jqGrid('GridUnload')
    $("#GrdSummary").jqGrid({
        url: URL + "/BindSummaryGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo
            , Unit: Unit
        },
        colNames: ['Style#', 'Key No', 'Process', '', '', '', '', ],
        colModel: [
                    { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
                    { name: 'KeyNo', index: 'KeyNo', align: 'left', width: 100 },
                    { name: 'Job', index: 'Job', align: 'left', width: 130 },
                    { name: 'Code', index: 'Code', align: 'left', hidden: true },

                    { name: 'Buyer', index: 'Buyer', align: 'left', hidden: true },
                    { name: 'party', index: 'party', align: 'left', hidden: true },
                    { name: 'Style', index: 'Style', align: 'left', hidden: true },

        ],

        height: 180,
        width: 310,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        ondblClickRow: function (rowId) {
            StyleWiseDetail(rowId);
        },
        loadComplete: function () {
            var idDetails = jQuery("#GrdSummary").getDataIDs();
            if (idDetails.length > 0) {
                $("#ExpandProdSummary").show();
                $("#ExpandOther").show();
                $("#ExpandAlteration").show();
            }
            else {
                $("#ExpandProdSummary").hide();
                $("#ExpandOther").hide();
                $("#ExpandAlteration").hide();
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
function BindFabOrder(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();
    var Unit = $("#DDLUnit").find("option:selected").val();

    $('#GrdOrder').jqGrid('GridUnload')
    $("#GrdOrder").jqGrid({
        url: URL + "/BindSummaryGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo
            , Unit: Unit
        },
        colNames: ['Challan No', 'Iss. Date', 'Iss. Qty', 'TAG'],
        colModel: [
                    { name: 'ch_ord_no', index: 'ch_ord_no', align: 'left', width: 150 },
                    { name: 'ch_ord_dt', index: 'ch_ord_dt', align: 'left', width: 80 },
                    { name: 'totqt', index: 'totqt', align: 'right', width: 50 },
                    { name: 'TagBillNo', index: 'TagBillNo', align: 'left', width: 70 },
        ],

        height: 100,
        width: 350,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            var idDetails = jQuery("#GrdOrder").getDataIDs();
            var Arrindex = 0;
            var Sum = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var totqt = $('#GrdOrder').jqGrid('getCell', CurrRow, 'totqt');
                Sum += parseInt(totqt);
            }
            $("#LblFabOrder").text(Sum);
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
function BindFabReceiving(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();
    var HeaderCheck = "";
    if (Mode == 1) {
        HeaderCheck = "checked=true";
    }
    var Unit = $("#DDLUnit").find("option:selected").val();

    $('#GrdReceiving').jqGrid('GridUnload')
    $("#GrdReceiving").jqGrid({
        url: URL + "/BindSummaryGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo,
            Unit: Unit
        },
        colNames: ['Style No', 'Challan No', 'Rec. Date', 'Pty.Challan', 'Qty', 'Already Pass Qty', 'Bal. Qty',
                '<span>Curr. Qty</span> <br/><input type="checkbox" id="ChkCurCheck" onclick="CheckedCurQty(event)" ' + HeaderCheck + ' />'
                  , '<span>Rate</span> <br/><input type="checkbox" id="ChkRateCheck" onclick="CheckedRate(event)"  ' + HeaderCheck + ' />',


                 '', '', '', '', ''],
        colModel: [
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', width: 80 },
                    { name: 'ch_ord_no', index: 'ch_ord_no', align: 'left', width: 150 },
                    { name: 'ch_ord_dt', index: 'ch_ord_dt', align: 'left', width: 80 },
                    { name: 'pty_ch_no', index: 'pty_ch_no', align: 'left', width: 70 },
                    { name: 'RecQty', index: 'RecQty', align: 'right', width: 50 },
                    { name: 'PsdQty', index: 'PsdQty', align: 'right', width: 50 },
                    { name: 'BalQty', index: 'BalQty', align: 'right', width: 50 },
                    { name: 'CurrQty', index: 'CurrQty', align: 'right', width: 60, formatter: ProdBillQty },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 50, formatter: ProdBillRate },
                    { name: 'poProcessType', index: 'poProcessType', align: 'left', hidden: true },
                    { name: 'Party', index: 'Party', align: 'left', hidden: true },
                    { name: 'Buyer_Name', index: 'Buyer_Name', align: 'left', hidden: true },
                    { name: 'style', index: 'style', align: 'left', hidden: true },
                    { name: 'KeyNo', index: 'KeyNo', align: 'left', hidden: true },

        ],

        height: 100,
        width: 550,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var idDetails = jQuery("#GrdReceiving").getDataIDs();
            var Arrindex = 0;
            var Sum = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var RecQty = $('#GrdReceiving').jqGrid('getCell', CurrRow, 'RecQty');
                Sum += parseInt(RecQty);
            }
            $("#LblFabReceived").text(Sum);
            CalBillQty();
            CalTotalVal();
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
function CheckedCurQty(e) {
    e = e || event;/* get IE event ( not passed ) */
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = true;

    var Rate = $('#TxtProdRate-1').val();



    var idDetails = jQuery("#GrdReceiving").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var BalQty = $('#GrdReceiving').jqGrid('getCell', CurrRow, 'BalQty');
        if (e.currentTarget.checked == true)
            $('#TxtProdQty-' + CurrRow).val(BalQty);
        else
            $('#TxtProdQty-' + CurrRow).val(0);

    }
}
function CheckedRate(e) {
    e = e || event;/* get IE event ( not passed ) */
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = true;

    var Rate = $('#TxtProdRate-1').val();

    var idDetails = jQuery("#GrdReceiving").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        if (e.currentTarget.checked == true)
            $('#TxtProdRate-' + CurrRow).val(Rate);
        else
            $('#TxtProdRate-' + CurrRow).val(0);

    }

}
function ProdBillQty(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();
    if (Mode == 0)
        return '<input type="text" id="TxtProdQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CheckCurrQty(' + options.rowId + ');" value="0"> </input> ';
    else
        return '<input type="text" id="TxtProdQty-' + options.rowId + '" class="SmalltextBox" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CheckCurrQty(' + options.rowId + ');" value="' + rowObject.CurrQty + '"> </input> ';
}
function ProdBillRate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtProdRate-' + options.rowId + '"  maxlength="6" class="SmalltextBox" style="width:30px" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CheckCurrRate(' + options.rowId + ');" value="' + rowObject.Rate + '"> </input> ';
}
function BindFabAltOrder(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();
    var Unit = $("#DDLUnit").find("option:selected").val();

    $('#GrdAlterationOrder').jqGrid('GridUnload')
    $("#GrdAlterationOrder").jqGrid({
        url: URL + "/BindSummaryGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo,
            Unit: Unit
        },
        colNames: ['S.No', 'Challan No', 'Iss. Date', 'Iss. Qty'],
        colModel: [
                    { name: 'SrNo', index: 'SrNo', align: 'left', width: 40 },
                    { name: 'ch_ord_no', index: 'ch_ord_no', align: 'left', width: 150 },
                    { name: 'ch_ord_dt', index: 'ch_ord_dt', align: 'left', width: 100 },
                    { name: 'totqt', index: 'totqt', align: 'right', width: 60 },

        ],

        height: 80,
        width: 350,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            var idDetails = jQuery("#GrdAlterationOrder").getDataIDs();
            var Arrindex = 0;
            var Sum = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var totqt = $('#GrdAlterationOrder').jqGrid('getCell', CurrRow, 'totqt');
                Sum += parseInt(totqt);
            }
            $("#LblFabAltOrder").text(Sum);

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
function BindFabAltReceiving(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();
    var Unit = $("#DDLUnit").find("option:selected").val();

    $('#GrdAlterationReceiving').jqGrid('GridUnload')
    $("#GrdAlterationReceiving").jqGrid({
        url: URL + "/BindSummaryGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo,
            Unit: Unit
        },
        colNames: ['S.No', 'Challan No', 'Rec. Date', 'Pty. Challan', 'Rec. Qty'],
        colModel: [
                    { name: 'SrNo', index: 'SrNo', align: 'left', width: 40 },
                    { name: 'ch_ord_no', index: 'ch_ord_no', align: 'left', width: 200 },
                    { name: 'ch_ord_dt', index: 'ch_ord_dt', align: 'left', width: 120 },
                    { name: 'pty_ch_no', index: 'pty_ch_no', align: 'left', width: 130 },
                    { name: 'RecQty', index: 'RecQty', align: 'right', width: 50 },

        ],

        height: 80,
        width: 550,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            var idDetails = jQuery("#GrdAlterationReceiving").getDataIDs();
            var Arrindex = 0;
            var Sum = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var RecQty = $('#GrdAlterationReceiving').jqGrid('getCell', CurrRow, 'RecQty');
                Sum += parseInt(RecQty);
            }
            $("#LblFabAltReceived").text(Sum);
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
function BindFabAltReturn(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();

    $('#GrdAlterationreturn').jqGrid('GridUnload')
    $("#GrdAlterationreturn").jqGrid({
        url: URL + "/BindSummaryGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo
        },
        colNames: ['Challan No', 'Challan  Date', 'Qty'],
        colModel: [
                    { name: 'ch_ord_no', index: 'ch_ord_no', align: 'left', width: 150 },
                    { name: 'ch_ord_dt', index: 'ch_ord_dt', align: 'left', width: 80 },
                    { name: 'RecQty', index: 'RecQty', align: 'right', width: 50 },

        ],

        height: 80,
        width: 350,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            var idDetails = jQuery("#GrdAlterationreturn").getDataIDs();
            var Arrindex = 0;
            var Sum = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var RecQty = $('#GrdAlterationreturn').jqGrid('getCell', CurrRow, 'RecQty');
                Sum += parseInt(RecQty);
            }
            $("#LblFabAltReturn").text(Sum);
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
function BindFabAltReject(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = $("#txtKeyNumber").val();
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();

    $('#GrdAlterationReject').jqGrid('GridUnload')
    $("#GrdAlterationReject").jqGrid({
        url: URL + "/BindSummaryGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo
        },
        colNames: ['S.No', 'Challan No', 'Challan Date', 'Pty. Challan', 'Qty'],
        colModel: [
                    { name: 'SrNo', index: 'SrNo', align: 'left', width: 40 },
                    { name: 'ch_ord_no', index: 'ch_ord_no', align: 'left', width: 200 },
                    { name: 'ch_ord_dt', index: 'ch_ord_dt', align: 'left', width: 120 },
                    { name: 'pty_ch_no', index: 'pty_ch_no', align: 'left', width: 130 },
                    { name: 'RecQty', index: 'RecQty', align: 'right', width: 50 },

        ],

        height: 80,
        width: 550,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            var idDetails = jQuery("#GrdAlterationReject").getDataIDs();
            var Arrindex = 0;
            var Sum = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var RecQty = $('#GrdAlterationReject').jqGrid('getCell', CurrRow, 'RecQty');
                Sum += parseInt(RecQty);
            }
            $("#LblFabAltReject").text(Sum);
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
function StyleWiseDetail(RowNo) {
    var KeyNo = $('#GrdSummary').jqGrid('getCell', RowNo, 'KeyNo');
    var Code = $('#GrdSummary').jqGrid('getCell', RowNo, 'Code');
    $("#HSelKeyNumber").val(KeyNo);
    $("#HSelPoProcess").val(Code);

    var Mode = $("#HMode").val();
    if (Mode == 0) {

        BindFabOrder(1);
        BindFabReceiving(2);
        BindFabAltOrder(3);
        BindFabAltReceiving(4);
        BindFabAltReturn(5);
        BindFabAltReject(6);

        //var src = $('#IdExpandOther').attr('src');
        //var tarr = src.split('/');
        //var file = tarr[tarr.length - 1];
        //var data = file.split('.')[0];
        //if (data == 'minus') {

        //  }
    }
    else {

        SetGridLegend();
        BindSummaryGrid(2);
        BindFabOrder(3);
        BindFabReceiving(4);
        BindFabAltOrder(5);
        BindFabAltReceiving(6);
        BindFabAltReturn(7);
        BindFabAltReject(8);


    }
}
function SaveRecord() {

    var GridJdata = GetGridValue();
    var GridSummary = GetGridSummary();
    var GridInv1 = GetGridInventory1();
    var GridInv2 = GetGridInventory2();
    var GridInvSum3 = GetGridInventory3();

    var ProdLedgerNo = $("#LblProdLedgNo").text();
    var ProdLedgerDate = $("#TxtProdledgdate").val();
    var CompCode = $("#HCompcode").val();
    var BillNo = ($("#txtBillNo").val() == '-Bill No-' ? '' : $("#txtBillNo").val());
    var BillDate = $("#txtBillDate").val();
    var EXBillQty = $("#txtBiilQty").val();
    //var EXOther = $("#txtOther").val();
    var EXTotDisc = $("#txtTotalDisc").val();
    var EXTotValue = $("#txtTotalVal").val();
    var EXRemarks = ($("#TxtRemarks").val() == '-Remarks-' ? '' : $("#TxtRemarks").val());
    var MainProcessCode = $("#HPoProcesstype").val();
    var MainProcessName = $("#txtProcess").val();

    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var Username = $("#HUsername").val();
    var Compname = $("#HCompname").val();
    var BillAmt = $("#TxtCalQty").val();

    var HSN_CODE = $("#txtHSN_CODE").val();
    var SAC_CODE = $("#txtSAC_CODE").val();

    var CGSTper = 0;
    var SGSTper = 0;
    var IGSTper = 0;

    var GstType = $("#HTaxtType").val();
    var EXOther = ($("#TxtFreightPer").val() == '' ? '0' : $("#TxtFreightPer").val());


    var GSTPer = $("#DDLTaxType").find('option:selected').val();
    if (GstType == 0) {
        IGSTper = GSTPer;
    }
    else {
        CGSTper = GSTPer / 2;
        SGSTper = GSTPer / 2;
    }

    var CGSTValue = ($("#TXTCGSTvalue").val() == '' ? '0' : $("#TXTCGSTvalue").val());
    var SGSTValue = ($("#TxtSGSTvalue").val() == '' ? '0' : $("#TxtSGSTvalue").val());
    var IGSTValue = ($("#TXtIGSTValue").val() == '' ? '0' : $("#TXtIGSTValue").val());


    var Other_NT = ($("#TxtOther_NT").val() == '' ? '0' : $("#TxtOther_NT").val());
    var RoundOff = ($("#TxtRoudOff").val() == '' ? '0' : $("#TxtRoudOff").val());



    $.ajax({
        type: 'POST',
        url: URL + "/SaveProdReceiving",
        data: "{GridJdata:" + JSON.stringify(GridJdata) +
            ",GrdSummary:" + JSON.stringify(GridSummary) +
            ",GridInv1:" + JSON.stringify(GridInv1) +
            ",GridInv2:" + JSON.stringify(GridInv2) +
            ",GridInvSum3:" + JSON.stringify(GridInvSum3) +
            ",ProdLedgerNo:" + JSON.stringify(ProdLedgerNo) +
            ",ProdLedgerDate:" + JSON.stringify(ProdLedgerDate) +
            ",CompCode:" + JSON.stringify(CompCode) +
            ",BillNo:" + JSON.stringify(BillNo) +
            ",BillDate:" + JSON.stringify(BillDate) +
            ",EXBillQty:" + JSON.stringify(EXBillQty) +
            ",EXOther:" + JSON.stringify(EXOther) +
            ",EXTotDisc:" + JSON.stringify(EXTotDisc) +
            ",EXTotValue:" + JSON.stringify(EXTotValue) +
            ",EXRemarks:" + JSON.stringify(EXRemarks) +
            ",Company:" + JSON.stringify(Company) +
            ",Factory:" + JSON.stringify(Factory) +
            ",Username:" + JSON.stringify(Username) +
            ",Compname:" + JSON.stringify(Compname) +
            ",MainProcessCode:" + JSON.stringify(MainProcessCode) +
            ",MainProcessName:" + JSON.stringify(MainProcessName) +
             ",BillAmt:" + JSON.stringify(BillAmt) +
             ",HSN_CODE:" + JSON.stringify(HSN_CODE) +
             ",SAC_CODE:" + JSON.stringify(SAC_CODE) +
            ",GST_Per:" + JSON.stringify(GSTPer) +
            ",SGST_VAlue:" + JSON.stringify(SGSTValue) +
            ",CGST_VAlue:" + JSON.stringify(CGSTValue) +
            ",IGST_VAlue:" + JSON.stringify(IGSTValue) +
            ",SGST_Per:" + JSON.stringify(SGSTper) +
            ",CGST_Per:" + JSON.stringify(CGSTper) +
            ",IGST_Per:" + JSON.stringify(IGSTper) +
            ",Others_NT:" + JSON.stringify(Other_NT) +
            ",Round_Off:" + JSON.stringify(RoundOff) +


            "}",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record Saved Successfully !');
                PrintReport();
                return;
            }
            else {
                alert("Some Error occur !");
                $("#BtnSave").show();
            }
        }

    });
}
function GetGridValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdReceiving").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var ProdQty = $("#TxtProdQty-" + CurrRow).val();
        var ProdRate = $("#TxtProdRate-" + CurrRow).val();

        if (ProdQty != "0") {

            GridJdata[Arrindex] = {
                "ChallanNo": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'ch_ord_no')
                , "ChallanDate": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'ch_ord_dt')
                , "PartChallan": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'pty_ch_no')
                , "ProdBillQty": ProdQty
                , "RecQty": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'RecQty')
                , "TagBill": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'TagBillNo')
                , "poProcessType": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'poProcessType')
                , "Party": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'Party')
                , "Buyer": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'Buyer_Name')
                , "Style": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'style')
                , "Key_Number": $('#GrdReceiving').jqGrid('getCell', CurrRow, 'KeyNo')
                , "Rate": ProdRate

            }
            Arrindex += 1;
        }

    }
    return GridJdata;
}
function GetGridSummary() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSummary").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        GridJdata[Arrindex] = {
            "Style": $('#GrdSummary').jqGrid('getCell', CurrRow, 'Style')
            , "KeyNo": $('#GrdSummary').jqGrid('getCell', CurrRow, 'KeyNo')
            , "Code": $('#GrdSummary').jqGrid('getCell', CurrRow, 'Code')
            , "Buyer": $('#GrdSummary').jqGrid('getCell', CurrRow, 'Buyer')
            , "party": $('#GrdSummary').jqGrid('getCell', CurrRow, 'party')
            , "Job": $('#GrdSummary').jqGrid('getCell', CurrRow, 'Job')

        }
        Arrindex += 1;
    }

    return GridJdata;
}
function GetGridInventory1() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdInventoryIssued").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var ch = $('#ChkIssueTag-' + CurrRow).prop('checked');
        var Prod_no = $('#GrdInventoryIssued').jqGrid('getCell', CurrRow, 'Prod_no');

        if (ch == true || Prod_no != '') {

            GridJdata[Arrindex] = {
                "ChallanNo": $('#GrdInventoryIssued').jqGrid('getCell', CurrRow, 'ChallanNo')
                , "AccId": $('#GrdInventoryIssued').jqGrid('getCell', CurrRow, 'AccId')
                , "TypeId": $('#GrdInventoryIssued').jqGrid('getCell', CurrRow, 'TypeId')
                , "SizeId": $('#GrdInventoryIssued').jqGrid('getCell', CurrRow, 'SizeId')
                , "ColourId": $('#GrdInventoryIssued').jqGrid('getCell', CurrRow, 'ColourId')
                 , "Tag": ch

            }
            Arrindex += 1;
        }
    }

    return GridJdata;
}
function GetGridInventory2() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdInventoryIssued2").getDataIDs();

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var ch = $('#ChkSelReturned-' + CurrRow).prop('checked');
        var Prod_no = $('#GrdInventoryIssued2').jqGrid('getCell', CurrRow, 'Prod_no');

        if (ch == true || Prod_no != '') {

            GridJdata[Arrindex] = {
                "Grn_no": $('#GrdInventoryIssued2').jqGrid('getCell', CurrRow, 'Grn_no')
                , "AccId": $('#GrdInventoryIssued2').jqGrid('getCell', CurrRow, 'AccId')
                , "TypeId": $('#GrdInventoryIssued2').jqGrid('getCell', CurrRow, 'TypeId')
                , "SizeId": $('#GrdInventoryIssued2').jqGrid('getCell', CurrRow, 'SizeId')
                , "ColourId": $('#GrdInventoryIssued2').jqGrid('getCell', CurrRow, 'ColourId')
                , "Tag": ch

            }
            Arrindex += 1;
        }
    }

    return GridJdata;
}
function GetGridInventory3() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdinventorySummary").getDataIDs();
    var MainProcessCode = $("#HPoProcesstype").val();
    var MainProcessName = $("#txtProcess").val();

    var DrAmount = $("#TxtDebitAmt").val();
    //  if (DrAmount != '' && DrAmount != 0) {

    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];


        GridJdata[Arrindex] = {
            "AccId": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'AccID')
                    , "TypeId": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'TypeId')
                    , "SizeId": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'SizeId')
                    , "ColourId": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'ColourId')
                    , "UOMId": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'UOMId')
                    , "PUOMID": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'PUOMID')
                    , "consumption": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'consumption')
                    , "ReqQty": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'ReqQty')
                    , "IssuedQty": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'IssuedQty')
                    , "RetQty": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'RetQty')
                    , "Wastage": $('#TxtWastage-' + CurrRow).val()
                    , "Balance": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Balance')
                    , "Rate": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Rate')
                    , "Amount": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Amount')
                    , "DrBal": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'DrBal')
                    , "DrRate": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'DrRate')
                    , "DrAmountRate": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'DrAmount')
                    , "Party": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Party')
                    , "Buyer": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Buyer')
                    , "Style": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Style')
                    , "Key_number": $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Key_number')
                    , "MainProcessCode": MainProcessCode
                    , "MainProcessName": MainProcessName
                    , "DrNo": $("#TxtDebitNote").val()
                    , "DrDt": $("#TxtDebitDate").val()
                    , "DrTAmt": $("#TxtDebitAmt").val()

        }
        Arrindex += 1;
        // }
    }

    return GridJdata;
}
function SetGridLegend() {
    var ProcessCode = $("#HPoProcesstype").val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindProcessName",
        contentType: "application/json; charset=utf-8",
        data: {
            ProcessCode: JSON.stringify(ProcessCode)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            $.each(response.d, function () {
                $("#Legend1").text(this.Process1);
                $("#Legend2").text(this.Process2);

                $("#IdExpandAlterationText").text(this.Process3);
                $("#Legend3").text(this.Process3);
                $("#Legend4").text(this.Process4);

                $("#IdExpandText").text(this.Process5);
                $("#Legend5").text(this.Process5);
                $("#Legend6").text(this.Process6);

                $("#Summary1").text(this.Process1);
                $("#Summary2").text(this.Process2);
                $("#Summary3").text(this.Process3);
                $("#Summary4").text(this.Process4);
                $("#Summary5").text(this.Process5);
                $("#Summary6").text(this.Process6);
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function DisableControl() {
    $("#txtBuyer").attr('disabled', true);
    $("#DDLBuyer").attr('disabled', true);
    $("#txtStyleNO").attr('disabled', true);
    $("#txtUnit").attr('disabled', true);
    $("#DDLStyle").attr('disabled', true);
    $("#txtKeyNumber").attr('disabled', true);
    $("#DDLKeyNumber").attr('disabled', true);
    $("#txtJobber").attr('disabled', true);
    $("#DDLJobber").attr('disabled', true);
    $("#txtProcess").attr('disabled', true);
    $("#DDLProcess").attr('disabled', true);
    $("#txtBillNo").attr('disabled', true);
    $("#txtBillDate").attr('disabled', true);
    $("#TxtProdledgdate").attr('disabled', true);
    //  $("#txtBiilQty").attr('disabled', true);
    //  $("#TxtCalQty").attr('disabled', true);
    //  $("#txtRate").attr('disabled', true);
    //  $("#txtOther").attr('disabled', true);
    //   $("#txtRecQty").attr('disabled', true);
    // $("#txtTotalDisc").attr('disabled', true);
    //  $("#txtTotalVal").attr('disabled', true);
    // $("#TxtRemarks").attr('disabled', true);

}
function BindChallanNo() {
    var CompCode = $("#HCompcode").val();
    var ChallanNo = ($("#txtProdChallanNo").val() == '-Ledger No-' ? '' : $("#txtProdChallanNo").val());

    $('#DDLProdChallanNo').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindEditChallan",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(CompCode), ChallanNo: JSON.stringify(ChallanNo)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var Count = 1;


            $('#DDLProdChallanNo').append($("<option selected='true'></option>").attr("value", 0).text('-Select-'));
            $.each(response.d, function () {
                $('#DDLProdChallanNo').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindEditGrid() {
    var CompCode = $("#HCompcode").val();
    var ChallanNo = ($("#txtProdChallanNo").val() == '-Ledger No-' ? '' : $("#txtProdChallanNo").val());
    var Buyer = $("#DDLSBuyer").find('option:selected').val();
    var Style = $("#DDLSStyle").find('option:selected').val();
    var KeyNo = $("#DDLSKeyNO").find('option:selected').val();
    var PoProcessCode = $("#DDLSProcess").find('option:selected').val();


    $('#GrdChallanEdit').jqGrid('GridUnload')
    $("#GrdChallanEdit").jqGrid({
        url: URL + "/BindEditGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Compcode: CompCode, ChallanNo: ChallanNo, Buyer: Buyer, style: Style, KeyNo: KeyNo, PoProcessCode: PoProcessCode
        },
        colNames: ['', 'Challan No', 'Buyer', 'Style', 'Key Number', 'Qty'],
        colModel: [
                    { name: 'CheckSelect', index: 'CheckSelect', align: 'left', width: 20, formatter: CheckSelOpen },
                    { name: 'Prod_no', index: 'Prod_no', align: 'left', width: 150 },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 80 },
                    { name: 'Style', index: 'Style', align: 'right', width: 50 },
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 70 },
                    { name: 'Qty', index: 'Qty', align: 'right', width: 70 },

        ],

        height: 200,
        width: 750,
        rowNum: 1000,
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
function CheckSelOpen(cellvalue, options, rowObject) {
    return '<input type="radio" id="RdCheckSel-' + options.rowId + '" name="CheckSelect" onclick="GetChallanNo(' + options.rowId + ')"> </input> ';
}
function GetChallanNo(RowNo) {
    var Prod_no = $('#GrdChallanEdit').jqGrid('getCell', RowNo, 'Prod_no');
    $("#txtProdChallanNo").val(Prod_no.trim());
}
function CheckCurrQty(CurrRow) {
    var BalQty = $('#GrdReceiving').jqGrid('getCell', CurrRow, 'BalQty');
    var CurrQty = $("#TxtProdQty-" + CurrRow).val() == '' ? '0' : $("#TxtProdQty-" + CurrRow).val();
    if (parseFloat(CurrQty) - parseFloat(BalQty) > 0) {
        alert('Current Qty Can`t be more than Bal Qty !');
        $("#TxtProdQty-" + CurrRow).val(0);
        return;
    }

    CalBillQty();

    CalTotalVal();
}
function CheckCurrRate() {
    CalBillQty();
    CalTotalVal();
}
function CalBillQty() {
    var idDetails = jQuery("#GrdReceiving").getDataIDs();
    var Arrindex = 0;
    var Sum = 0;
    var CalSum = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var ProdQty = ($("#TxtProdQty-" + CurrRow).val() == '' ? '0' : $("#TxtProdQty-" + CurrRow).val());
        var ProdRate = ($("#TxtProdRate-" + CurrRow).val() == '' ? '0' : $("#TxtProdRate-" + CurrRow).val());

        Sum += parseFloat(ProdQty);
        CalSum += parseFloat(ProdQty) * parseFloat(ProdRate);
    }

    $("#txtBiilQty").val(Sum);
    $("#TxtCalQty").val(CalSum);

}
function CalTotalVal() {
    var BillQty = ($("#TxtCalQty").val() == '' ? '0' : $("#TxtCalQty").val());
    var Disc = ($("#txtTotalDisc").val() == '' ? '0' : $("#txtTotalDisc").val());

    //  var OtherCharge = ($("#txtOther").val() == '' ? '0' : $("#txtOther").val());

    var TaxPer = $("#DDLTaxType").find('option:selected').val();

    var FreightPer = ($("#TxtFreightPer").val() == '' ? '0' : $("#TxtFreightPer").val());

    var FreightOther = ((parseFloat(FreightPer) * parseFloat(TaxPer)) / 100);

    //  $("#TxtFreightOthers").val(FreightOther);

    var Other_NT = ($("#TxtOther_NT").val() == '' ? '0' : $("#TxtOther_NT").val());


    var TaxtType = $("#HTaxtType").val();
    var IGSTval = 0;
    var CGSTval = 0;
    var SGSTval = 0;

    $("#TXtIGSTValue").val(0);
    $("#TXTCGSTvalue").val(0);
    $("#TxtSGSTvalue").val(0);

    if (TaxtType == 0) {
        IGSTval = (parseFloat(BillQty) * parseFloat(TaxPer)) / 100;
        $("#TXtIGSTValue").val(IGSTval);
    }
    else {
        CGSTval = (parseFloat(BillQty) * parseFloat((TaxPer / 2))) / 100;
        $("#TXTCGSTvalue").val(CGSTval);

        SGSTval = (parseFloat(BillQty) * parseFloat((TaxPer / 2))) / 100;
        $("#TxtSGSTvalue").val(SGSTval);
    }

    //var CGSTval = ($("#TXTCGSTvalue").val() == '' ? '0' : $("#TXTCGSTvalue").val());
    //var SGSTval = ($("#TxtSGSTvalue").val() == '' ? '0' : $("#TxtSGSTvalue").val());
    //var IGSTval = ($("#TXtIGSTValue").val() == '' ? '0' : $("#TXtIGSTValue").val());
    var TotalGST = parseFloat(CGSTval) + parseFloat(SGSTval) + parseFloat(IGSTval) + parseFloat(FreightOther);

    $("#TxtTotalGST").val(TotalGST);
    var RoundOff = ($("#TxtRoudOff").val() == '' ? '0' : $("#TxtRoudOff").val());
    RoundOff = (RoundOff == '-' ? '0' : RoundOff)
    var Tot = (parseFloat(BillQty) + parseFloat(Other_NT) + parseFloat(TotalGST) + parseFloat(FreightPer) + parseFloat(RoundOff)) - parseFloat(Disc);

    $("#txtTotalVal").val(Tot.toFixed(3));


}
function BindEditableFileds() {
    var CompCode = $("#HCompcode").val();
    var ChallanNo = ($("#txtProdChallanNo").val() == '-Ledger No-' ? '' : $("#txtProdChallanNo").val());

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindEditableFields",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(CompCode), ChallanNo: JSON.stringify(ChallanNo)
        },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            $.each(response.d, function () {
                if (this.TC_Flag == 1) {
                    $("#BtnSave").hide();
                    $("#BtnDelete").hide();
                    $("#LblBillmessage").show();
                }
                else {
                    $("#BtnSave").show();
                    $("#LblBillmessage").hide();
                    var DeletePer = $("#HPermission").val();
                    if (DeletePer == 1)
                        $("#BtnDelete").show();
                }
                $("#DDLBuyer").find('option[value="' + this.Buyer + '"]').attr("selected", "selected");
                $("#txtBuyer").val(this.BuyerName);
                $("#HStyleId").val(this.StyleIds);
                $("#txtStyleNO").val(this.Styles);
                $("#txtKeyNumber").val(this.Keys);
                $("#txtJobber").val(this.JobberName);
                BindCommondDropDown("DDLJobber", 4, "Jobber", this.Jobber);
                //setTimeout(function () {
                //    $("#DDLJobber").find('option[value="' + this.Jobber + '"]').attr("selected", "selected");
                //}, 2000);

                $("#txtProcess").val(this.Process);
                $("#HPoProcesstype").val(this.PoprocessCode);
                $("#txtBillNo").val(this.BillNO);
                $("#txtBillDate").val(this.BillDate);

                $("#LblProdLedgNo").text(this.LedgerNo);
                $("#TxtProdledgdate").val(this.LedgerDate);

                $("#txtBiilQty").val(this.BillQty);
                //  $("#txtOther").val(this.OtherCharges);
                $("#txtTotalDisc").val(this.TotDisc);
                $("#txtTotalVal").val(this.TotValue);
                $("#TxtRemarks").val(this.Remarks);

                $("#txtHSN_CODE").val(this.HSN_CODE);
                $("#txtSAC_CODE").val(this.SAC_CODE);


                ///
                $("#txtSAC_CODE").val(this.SAC_CODE);

                $("#DDLTaxType").val(this.GST_Per).find('option:selected');
                $("#TXTCGSTvalue").val(this.CGST_VAlue);
                $("#TxtSGSTvalue").val(this.SGST_VAlue);
                $("#TXtIGSTValue").val(this.IGST_VAlue);

                var TotalGST = parseFloat(this.CGST_VAlue) + parseFloat(this.SGST_VAlue) + parseFloat(this.IGST_VAlue);
                $("#TxtTotalGST").val(TotalGST);

                $("#TxtFreightPer").val(this.OtherCharges);

                //   var FreightOther = parseFloat(this.OtherCharges) + (parseFloat(this.OtherCharges) * parseFloat(this.GST_Per)) / 100;
                // $("#TxtFreightOthers").val(FreightOther);

                $("#TxtOther_NT").val(this.Others_NT);

                $("#TxtRoudOff").val(this.Round_Off);
                //$("#DDLUnit").find('option[value="' + this.ChallanCompcode + '"]').attr("selected", "selected");

                $("#txtUnit").val(this.ChallanCompcode);
                ///

                setTimeout(function () {
                    TaxType();
                    SetGridLegend();
                    BindSummaryGrid(2);
                    BindFabOrder(3);
                    BindFabReceiving(4);
                    BindFabAltOrder(5);
                    BindFabAltReceiving(6);
                    var src = $('#IdExpandOther').attr('src');
                    var tarr = src.split('/');
                    var file = tarr[tarr.length - 1];
                    var data = file.split('.')[0];
                    if (data == 'minus') {
                        BindFabAltReturn(7);
                        BindFabAltReject(8);
                    }

                }, 1500);

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function ValidateSave() {
    var BillNo = ($("#txtBillNo").val() == '-Bill No-' ? '' : $("#txtBillNo").val());
    if (BillNo == '') {
        alert('Please Enter Bill No !');
        return false;
    }

    if (BillNo.indexOf("{") != -1 || BillNo.indexOf("}") != -1 || BillNo.indexOf("(") != -1 ||
        BillNo.indexOf(")") != -1 || BillNo.indexOf("[") != -1 || BillNo.indexOf("]") != -1 ||
        BillNo.indexOf(" ") != -1 || BillNo.indexOf(".") != -1
        ) {
        alert("{ } ( ) [ ] . and Space not allow in Bill No.")
        return false;
    }

    var CheckQty = 0;
    var CheckRate = 1;
    var idDetails = jQuery("#GrdReceiving").getDataIDs();
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = i + 1;
        var Qty = $("#TxtProdQty-" + CurrRow).val();
        var Rate = $("#TxtProdRate-" + CurrRow).val();
        if ((Qty != '' && Qty != '0')) {
            CheckQty = 1;
            if (Rate == '' || Rate == '0') {
                CheckRate = 0;
                break;
            }

        }
    }
    if (CheckQty == 0) {
        alert('Please enter Qty !');
        return false;
    }

    if (CheckRate == 0) {
        alert('Please enter Rate !');
        return false;
    }

    var idDetails = jQuery("#GrdReceiving").getDataIDs();
    if (idDetails.length <= 0) {
        alert('No Record to save !');
        return false;
    }

    var DrAmount = $("#TxtDebitAmt").val();
    var DrNo = $("#TxtDebitNote").val();
    var DrDate = $("#TxtDebitDate").val();

    if (DrAmount != '' && DrAmount != 0) {
        if (DrNo == '') {
            alert('Enter Debit No!')
            return false;
        }
        if (DrDate == '') {
            alert('Enter Debit Date!')
            return false;
        }
    }
}

function restrictBillNo(myfield, e, restrictionType, checkdot) {

    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 32 && code != 39 && code != 40 && code != 41 && code != 91 && code != 93 && code != 123 && code != 125 && code != 46) {
        if (checkdot == "checkdot") {
            return !isNaN(myfield.value.toString() + character);
        } else {
            return true;
        }
    }
    else
        return false;
}

function DeleteChallan(DeleteType) {
    var CompCode = $("#HCompcode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();
    var Mode = $("#HMode").val();

    $.ajax({
        type: 'POST',
        url: URL + "/DeleteChallan",
        data: "{CompCode:" + JSON.stringify(CompCode) + ",ProdChallanNo:" + JSON.stringify(ProdChallanNo) + ",Mode:" + JSON.stringify(Mode) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            if (DeleteType == '0') {
                alert('Record Deleted Successfully !');
                location.href = "ProdBillPassing.aspx?Mode=1";
                return;
            }

        }
    });

}
$(document).click(function (e) {
    $("#Clone1").remove();
});
function ExpandDropdown(DDlCtrl, TxtCtrl) {
    setTimeout(function () {
        $("#Clone1").remove();

        var $target = $(DDlCtrl);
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
            BindStyle('DDLStyle', 2, "");
            return false;

        }).on('click blur', function () {
            $(this).remove();
        }).on('click keypress', function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            BindStyle('DDLStyle', 2, "");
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
// Inventory 1
function BindInventoryIssued1(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();

    $('#GrdInventoryIssued').jqGrid('GridUnload')
    $("#GrdInventoryIssued").jqGrid({
        url: URL + "/BindInvGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo
        },
        colNames: ['', 'Challan Date', 'Challan No.', 'Accessory Description', 'Issue Qty.', 'UOM.', 'Prod Challan No.', 'TAG', '', '', '', ''],
        colModel: [
                    { name: 'ChkSelIssue', index: 'ChkSelIssue', align: 'left', width: 20, formatter: ChkSelIssue },
                    { name: 'ChallanDate', index: 'ChallanDate', align: 'left', width: 80 },
                    { name: 'ChallanNo', index: 'ChallanNo', align: 'left', width: 80 },
                    { name: 'Item', index: 'Item', align: 'left', width: 200 },
                    { name: 'Qty_issue', index: 'Qty_issue', align: 'right', width: 60 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 70 },
                    { name: 'Prod_no', index: 'Prod_no', align: 'left', width: 80 },
                    { name: 'TagBillNo', index: 'TagBillNo', align: 'left', width: 70, hidden: true },
                    { name: 'AccId', index: 'AccId', align: 'left', hidden: true },
                    { name: 'TypeId', index: 'TypeId', align: 'left', hidden: true },
                    { name: 'SizeId', index: 'SizeId', align: 'left', hidden: true },
                    { name: 'ColourId', index: 'ColourId', align: 'left', hidden: true },
        ],

        height: 100,
        width: 900,
        rowNum: 1000,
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
function ChkSelIssue(cellvalue, options, rowObject) {
    var Mode = $("#HMode").val();

    if (Mode == 1) {
        if (rowObject.Prod_no == '')
            return '<input type="checkbox" id="ChkIssueTag-' + options.rowId + '"> </input> ';
        else
            return '<input type="checkbox" id="ChkIssueTag-' + options.rowId + '" checked="checked"> </input> ';
    }
    else {
        return '<input type="checkbox" id="ChkIssueTag-' + options.rowId + '" checked="checked"> </input> ';
    }
}
// Inventory 2
function BindInventoryIssued2(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();

    $('#GrdInventoryIssued2').jqGrid('GridUnload')
    $("#GrdInventoryIssued2").jqGrid({
        url: URL + "/BindInvGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo
        },
        colNames: ['', 'GRN Date', 'GRN No.', 'Accessory Description', 'Pty Challan', 'Recv Qty.', 'UOM', 'Prod Challan No', '', '', '', ''],
        colModel: [
                    { name: 'ChkSelReturned', index: 'ChkSelReturned', align: 'left', width: 20, formatter: ChkSelReturned },
                    { name: 'Grn_dt', index: 'Grn_dt', align: 'left', width: 60 },
                    { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 60 },
                    { name: 'Item', index: 'Item', align: 'left', width: 200 },
                    { name: 'Challan_No', index: 'Challan_No', align: 'left', width: 70 },
                    { name: 'Recvd_qty', index: 'Recvd_qty', align: 'right', width: 100 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 70 },
                    { name: 'Prod_no', index: 'Prod_no', align: 'left', width: 80 },
                    { name: 'AccId', index: 'AccId', align: 'left', hidden: true },
                    { name: 'TypeId', index: 'TypeId', align: 'left', hidden: true },
                    { name: 'SizeId', index: 'SizeId', align: 'left', hidden: true },
                    { name: 'ColourId', index: 'ColourId', align: 'left', hidden: true },
        ],
        height: 100,
        width: 900,
        rowNum: 1000,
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

function ChkSelReturned(cellvalue, options, rowObject) {
    if (rowObject.Prod_no == '')
        return '<input type="checkbox" id="ChkSelReturned-' + options.rowId + '"> </input> ';
    else
        return '<input type="checkbox" id="ChkSelReturned-' + options.rowId + '" checked="checked"> </input> ';

}
// Inventory Summary
function BindInventorySummary(BindType) {
    var CompCode = $("#HCompcode").val();
    var Buyer = $("#DDLBuyer").find("option:selected").val();
    var Style = $("#HStyleId").val();
    var KeyNumber = ($("#txtKeyNumber").val() == '-Key Number-' ? '' : $("#txtKeyNumber").val());
    var Jobber = $("#DDLJobber").find("option:selected").val();
    var PoProcessType = $("#HPoProcesstype").val();
    var SelKeyNo = $("#HSelKeyNumber").val();
    var SelProcessCode = $("#HSelPoProcess").val();
    var Mode = $("#HMode").val();
    var ProdChallanNo = $("#LblProdLedgNo").text();

    $('#GrdinventorySummary').jqGrid('GridUnload')
    $("#GrdinventorySummary").jqGrid({
        url: URL + "/BindInvGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            CompCode: CompCode, Buyer: Buyer, Style: Style, KeyNumber: KeyNumber, Jobber: Jobber, PoProcessType: PoProcessType,
            BindType: BindType, SelKeyNo: SelKeyNo, SelProcessCode: SelProcessCode, Mode: Mode, ProdChallanNo: ProdChallanNo
        },
        colNames: ['Accessory Details', 'Cons.', 'UOM', 'Reqd.Qty', 'Pur.UOM', 'Issued', 'Return', 'Wastage Allowed', 'Balance'
                , 'Rate', 'Amount', 'DrBal.', 'DrRate', 'DrAmount', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Item', index: 'Item', align: 'left', width: 150 },
                    { name: 'consumption', index: 'consumption', align: 'right', width: 40 },
                    { name: 'UOM', index: 'UOM', align: 'left', width: 30 },
                    { name: 'ReqQty', index: 'ReqQty', align: 'right', width: 40 },
                    { name: 'PurUnit', index: 'PurUnit', align: 'left', width: 30 },
                    { name: 'IssuedQty', index: 'IssuedQty', align: 'right', width: 40 },
                    { name: 'RetQty', index: 'RetQty', align: 'right', width: 40 },
                    { name: 'WastageAll', index: 'WastageAll', align: 'right', width: 40, formatter: TxtWastage },
                    { name: 'Balance', index: 'Balance', align: 'right', width: 40 },
                    { name: 'Rate', index: 'Rate', align: 'right', width: 40 },
                    { name: 'Amount', index: 'Amount', align: 'right', width: 40 },
                    { name: 'DrBal', index: 'DrBal', align: 'right', width: 40 },
                    { name: 'DrRate', index: 'DrRate', align: 'right', width: 40 },
                    { name: 'DrAmount', index: 'DrAmount', align: 'right', width: 40 },

                    { name: 'AccID', index: 'AccID', align: 'right', width: 40, hidden: true },
                    { name: 'TypeId', index: 'TypeId', align: 'right', width: 40, hidden: true },
                    { name: 'SizeId', index: 'SizeId', align: 'right', width: 40, hidden: true },
                    { name: 'ColourId', index: 'ColourId', align: 'right', width: 40, hidden: true },
                    { name: 'UOMId', index: 'UOMId', align: 'right', width: 40, hidden: true },
                    { name: 'PUOMID', index: 'PUOMID', align: 'right', width: 40, hidden: true },

                    { name: 'Party', index: 'Party', align: 'right', width: 40, hidden: true },
                    { name: 'Buyer', index: 'Buyer', align: 'right', width: 40, hidden: true },
                    { name: 'Style', index: 'Style', align: 'right', width: 40, hidden: true },
                    { name: 'Key_number', index: 'Key_number', align: 'right', width: 40, hidden: true },
                    { name: 'DrNo', index: 'DrNo', align: 'right', width: 40, hidden: true },
                    { name: 'DrDt', index: 'DrDt', align: 'right', width: 40, hidden: true },
                    { name: 'DrAmt', index: 'DrAmt', align: 'right', width: 40, hidden: true },

        ],

        height: 150,
        width: 900,
        rowNum: 1000,
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            CalculateInvSummary(0);
            var Mode = $("#HMode").val();
            if (Mode == 1) {
                var DrNo = $('#GrdinventorySummary').jqGrid('getCell', 1, 'DrNo');
                var DrDt = $('#GrdinventorySummary').jqGrid('getCell', 1, 'DrDt');
                var DrAmt = $('#GrdinventorySummary').jqGrid('getCell', 1, 'DrAmt');

                $("#TxtDebitNote").val(DrNo);
                $("#TxtDebitDate").val(DrDt);
                $("#TxtDebitAmt").val(0);
            }
            else {
                $("#TxtDebitNote").val('');
                $("#TxtDebitAmt").val(0);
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
function TxtWastage(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtWastage-' + options.rowId + '"  maxlength="4" class="SmalltextBox" style="width:30px" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CheckWastage(' + options.rowId + ');" value="' + rowObject.WastageAll + '"> </input> ';
}
function TxtDrRate(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtDrRate-' + options.rowId + '"  maxlength="4" class="SmalltextBox" style="width:30px" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="CheckDrRate(' + options.rowId + ');" value="' + rowObject.DrRate + '"> </input> ';
}
function CheckWastage(CurrRow) {
    CalculateInvSummary(CurrRow);
}
function CheckDrRate() {
    alert('DrRate Changed');
}
function PrintReport() {

    var BuyerName = $("#txtBuyer").val();
    var Styles = $("#txtStyleNO").val();
    var Jobber = $("#txtJobber").val();
    var BillNo = $("#txtBillNo").val();
    var BillDate = $("#txtBillDate").val();
    var Prodno = $("#LblProdLedgNo").text();
    var ProcessTypes = $("#HPoProcesstype").val();
    var LedgerDt = $("#TxtProdledgdate").val();

    var CompCode = $("#HCompcode").val();
    if (BuyerName == '') {
        alert('Buyer Not Found !');
        return;
    }
    if (BillNo == '') {
        alert('Bill No Not Found !');
        return;
    }
    if (CompCode == '') {
        alert('Session expired !');
        return;
    }

    BuyerName = BuyerName.replace("&", "*");

    var URl = "../../../Reports/ProdBillReport.aspx?Jobber=" + Jobber + "&Buyer=" + BuyerName + "&Styles=" + Styles + "&BillNo=" + BillNo + "&BillDate=" + BillDate + "&LedgerDt=" + LedgerDt + "";
    URl += "&Prodno=" + Prodno + "&ProcessTypes=" + ProcessTypes + "&CompCode=" + CompCode + "";



    var $dialog = $('<div></div>')
                   .html('<iframe style="border: 0px; " src="' + URl + '" width="100%" height="100%"></iframe>')
                   .dialog({
                       autoOpen: false,
                       modal: true,
                       resizable: false,
                       position: ['center', 'center'],
                       //show: 'blind',
                       //hide: 'blind',
                       height: 690,
                       width: "95%",
                       title: "Production Bill Passing"

                   });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}
function ValidateEdit() {
    var KeyNo = ($("#txtKeyNumber").val() == "-Key Number-" ? "" : $("#txtKeyNumber").val());
    if (KeyNo == '') {
        alert('Key No. Not Found !')
        return false;
    }

    var BillNo = ($("#txtBillNo").val() == "-Bill No-" ? "" : $("#txtBillNo").val());
    if (BillNo == '') {
        alert('Bill No. Not Found !')
        return false;
    }



}
function CalculateInvSummary(CurrRow1) {

    var idDetails = jQuery("#GrdinventorySummary").getDataIDs();
    var TotDeb = 0;
    for (var i = 0; i < idDetails.length; i++) {
        var CurrRow = idDetails[i];

        var ReqQty = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'ReqQty');
        var IssuedQty = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'IssuedQty');
        var RetQty = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'RetQty');
        var Wastage = $('#TxtWastage-' + CurrRow).val();
        var Balance = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Balance');
        var Rate = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Rate');
        var Amount = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'Amount');
        var DrBal = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'DrBal');
        var DrRate = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'DrRate');
        var DrAmount = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'DrAmount');
        var CalBal = parseFloat(ReqQty) - (parseFloat(IssuedQty) - parseFloat(RetQty));

        if (CalBal > 0) {
            $('#TxtWastage-' + CurrRow).prop("disabled", "disabled");
            $('#GrdinventorySummary').jqGrid('setCell', CurrRow, 'Balance', 0);
            $('#GrdinventorySummary').jqGrid('setCell', CurrRow, 'DrAmount', 0);
        }
        else {
            CalBal = (parseFloat(Wastage) + CalBal) * (-1);
            if (CurrRow1 == CurrRow) {
                if (CalBal < 0) {
                    $('#TxtWastage-' + CurrRow).val(0);
                    CalculateInvSummary(0)
                    alert('Can`t enter more than Balance !');
                    return;
                }
            }

            $('#GrdinventorySummary').jqGrid('setCell', CurrRow, 'Balance', CalBal.toFixed(2));
            $('#GrdinventorySummary').jqGrid('setCell', CurrRow, 'DrBal', CalBal.toFixed(2));

            var Amount = parseFloat(CalBal) * parseFloat(Rate);
            $('#GrdinventorySummary').jqGrid('setCell', CurrRow, 'Amount', Amount.toFixed(2));
            $('#GrdinventorySummary').jqGrid('setCell', CurrRow, 'DrAmount', Amount.toFixed(2));

            $('#GrdinventorySummary').jqGrid('setCell', CurrRow, 'DrRate', Rate);
        }

        var DrAmount = $('#GrdinventorySummary').jqGrid('getCell', CurrRow, 'DrAmount');
        TotDeb += parseFloat(DrAmount);
        $("#TxtDebitAmt").val(TotDeb.toFixed(2));
    }
}

function BindAlleditDropDown(Ctrl, BindType, Selval) {

    var CompCode = $("#HCompcode").val();
    var Buyer = ($("#txtSBuyer").val() == '-Buyer-' ? '' : $("#txtSBuyer").val());
    var Style = ($("#txtSStyle").val() == '-Style-' ? '' : $("#txtSStyle").val());
    var KeyNumber = ($("#txtSKeyNO").val() == '-Key Number-' ? '' : $("#txtSKeyNO").val());
    var Process = ($("#txtSProcess").val() == '-Process-' ? '' : $("#txtSProcess").val());

    $('#' + Ctrl).find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindAllCommanEditCtrl",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(CompCode), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), KeyNumber: JSON.stringify(KeyNumber), Process: JSON.stringify(Process)
            , BindType: JSON.stringify(BindType)
        },
        dataType: "json",
        async: true,
        success: function (response) {
            var Count = 1;
            $('#' + Ctrl).append($("<option></option>").attr("value", '0').text('-Select-'));
            $.each(response.d, function () {
                $('#' + Ctrl).append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function ValidateDuplicateBill() {
    var CompCode = $("#HCompcode").val();
    var ChallanNo = ($("#txtProdChallanNo").val() == '-Ledger No-' ? '' : $("#txtProdChallanNo").val());
    var Vendor = $("#DDLJobber").find('option:selected').val();
    var BillNo = $("#txtBillNo").val();
    var BillDt = $("#txtBillDate").val();

    return $.ajax(
    {
        type: "GET",
        url: URL + "/CheckDuplicateBill",
        contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(CompCode), ChallanNo: JSON.stringify(ChallanNo), Vendor: JSON.stringify(Vendor), BillNo: JSON.stringify(BillNo), BillDt: JSON.stringify(BillDt) },
        dataType: "json",
        async: false,
        success: function (response) {

            if (response.d != '') {
                alert("Bill No. Already Exists Against " + response.d);
                //  alert("Duplicate Bill No Found !");
            }
            else {
                $("#LblMsg").text('Are you sure to save ?');

                $("#DialogConfirm").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: true,
                    resizable: false,
                    position: ['center', 'center'],
                    height: 150,
                    width: 200,
                    title: "Confirmation",
                    buttons: {
                        "Confirm": function () {
                            $("#BtnSave").hide();
                            $("#DialogConfirm").dialog('close');
                            var Mode = $("#HMode").val();
                            if (Mode == 1) {
                                DeleteChallan(1);
                            }
                            SaveRecord();
                            $("#BtnPrint").show();
                        },
                        "Cancel": function () {
                            $("#DialogConfirm").dialog('close');

                        }
                    }
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");

            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindTax() {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindTaxSlab",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: true,
        success: function (response) {
            $('#DDLTaxType').find('option').remove();
            $.each(response.d, function () {
                $('#DDLTaxType').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function TaxType() {
    var Jobber = $("#DDLJobber").find('option:selected').val();
    var CompCode = $("#HCompcode").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/CheckTaxType",
        contentType: "application/json; charset=utf-8",
        data: { Jobber: JSON.stringify(Jobber), CompCode: JSON.stringify(CompCode) },
        dataType: "json",
        async: true,
        success: function (response) {
            $("#HTaxtType").val(response.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function restrictInputWithNegative(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    if (character == '-') {
        return true;
    }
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