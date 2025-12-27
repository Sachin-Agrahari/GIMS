var URL = "SampleChallanRec.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var NumberWithMinus = /[0-9\._-]/g;

var m_names = new Array("Jan", "Feb", "Mar",
"Apr", "May", "Jun", "Jul", "Aug", "Sep",
"Oct", "Nov", "Dec");

$(document).ready(function () {

    $('#TxtFDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: new Date(2017, 6, 1),
    }).datepicker("setDate", "0");

    $('#TxtTDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: new Date(2017, 6, 1),
    }).datepicker("setDate", "0");

    BindGrid('');
    $("#BtnSaveNewChallan").click(function () {
        if (ValidateSave() == false)
            return;

        $("#LblConfirmMsg").text('Are you sure to Save this Challan ?');
        $("#DvConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            show: 'blind',
            hide: 'blind',
            title: 'Confirmation',
            buttons: {
                "Confirm": function () {
                    $(this).dialog("close");
                    SaveRecChallan();
                    $("#BtnGenerate").attr("disabled", "true");
                    $("#BtnGenerate").removeClass('Button');
                    $("#BtnGenerate").addClass('DisableButton');
                },
                "Cancel": function () {
                    $(this).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });
    $("#BtnViewSketch").click(function () {

        var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
        var AllrefNos = "";
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            var Ref_No = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Ref_No');
            AllrefNos += Ref_No + ",";
        }

        document.cookie = "AllrefNos=" + AllrefNos + "";

        url = "Sketch/Default.aspx";
        window.open(url, 'popup_window', 'width=800,height=600,left=200,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    });
    $('#TxtUniversalSearch').bind('input', function () {
        $("#HCountPageload").val(0);
        BindGrid($("#TxtUniversalSearch").val());
    });
    $("#TxtUniversalSearch").keypress(function (e) {
        if (e.which == 13) {
            $("#HCountPageload").val(0);
            BindGrid($("#TxtUniversalSearch").val());
            return false;
        }
    });

    //$("#DDLHead").change(function () {
    //    var Head = $("#DDLHead option:selected").val();
    //    if (Head == 0)
    //        window.location.href = '../BoughtSample/SampleBuyerOrder.aspx?BoughtOwn=0';
    //    else if (Head == 1)
    //        window.location.href = '../DesignSample/DesignSample.aspx?BoughtOwn=1';
    //    else if (Head == 2)
    //        window.location.href = '../ProductionSample/OrderDetail.aspx';
    //    else if (Head == 3)
    //        window.location.href = 'SampleChallanRec.aspx';
    //    else if (Head == 4)
    //        window.location.href = '../SampleChallanRec/SampleChallanRec.aspx?DesignType=1';
    //});

    $("#BtnChallanRec").click(function () {

        var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
        var CountChallan = 0, PartyId = 0;
        var ChallanNos = "";

        for (var j = 0; j < idDetails.length; j++) {
            var CheckedValue = $('#chk' + idDetails[j]).is(':checked');

            if (CheckedValue) {
                var ChallanNo = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'ChallanNo');
                PartyId = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PartyId');
                if (ChallanNos.indexOf(ChallanNo + ",") == -1) {
                    ChallanNos = ChallanNo;
                    CountChallan++;
                }
            }

        }
        var CompCode = $("#HCompcode").val();

        $.ajax({
            type: 'POST',
            url: URL + "/SaveDesignReceiving",
            data: "{Challan:" + JSON.stringify(ChallanNos) + ",CompCode:" + JSON.stringify(CompCode) + ",PartyId:" + JSON.stringify(PartyId) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                alert("Record saved successfully !");
                BindGrid('');
            }
        });

    })

    $("#BtnGenerate").click(function () {
        ResetControl();

        var d = new Date();
        var curr_date = d.getDate();
        var curr_month = d.getMonth();
        var curr_year = d.getFullYear();

        $('#LblChallanDate').removeAttr("style");
        $('#DDlChallanDate').removeAttr("style");

        if ($('#DDLStatus').find('option:selected').val() == 2) {
            $('#LblChallanDate').attr("style", "display:block;");
            $('#DDlChallanDate').attr("style", "display:none;");
            SelectAtEdit();
        }
        else {
            $('#LblChallanDate').attr("style", "display:none;");
            $('#DDlChallanDate').attr("style", "display:block;");
            GenerateRefNo();
            //$("#LblChallanDate").text(curr_date + "-" + m_names[curr_month]
            //+ "-" + curr_year);
        }

        if (Validate() == false)
            return;

        CalTotalAmt();

        $("#DialogChallanGen").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 590,
            width: 485,
            title: "Enter Receiving Detail"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    });

    $("#DDLStatus").change(function () {

        //$('#TxtFDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    minDate: new Date(2017, 6, 1),
        //}).datepicker("setDate", "0");

        //$('#TxtTDate').datepicker({
        //    dateFormat: 'dd-M-yy',
        //    minDate: new Date(2017, 6, 1),
        //}).datepicker("setDate", "0");

        if ($(this).find('option:selected').val() != 1) {

            if ($("#HDesignType").val() == 1) {
                $("#txtSearch").hide();
                $("#BtnChallanRec").hide();
                
            }
            else {
               // $("#SpnDate").show();
                $("#BtnGenerate").attr("disabled", "true");
                $("#BtnGenerate").removeClass('Button');
                $("#BtnGenerate").addClass('DisableButton');
                $("#BtnReport").show();
                $("#BTnCrystalReport").show();
            }
        }
        else {
          //  $("#SpnDate").hide();
            //$("#TxtFDate").val('');
            //$("#TxtTDate").val('');
            if ($("#HDesignType").val() == 1) {
                $("#BtnChallanRec").show();
            }
        }

        $("#BtnView").removeClass('Button');
        $("#BtnView").addClass('btnNewHighlighted');

    });
    $("#BtnView").click(function () {
        BindGrid('');

        //$("#BtnGenerate").attr("disabled", "true");
        //$("#BtnGenerate").removeClass('Button');
        //$("#BtnGenerate").addClass('DisableButton');

        //$("#BtnView").removeClass('btnNewHighlighted');
        //$("#BtnView").addClass('Button');
    });
    $('#TxtFDate').change(function () {
        $("#BtnView").removeClass('Button');
        $("#BtnView").addClass('btnNewHighlighted');
    });
    $('#TxtTDate').change(function () {
        $("#BtnView").removeClass('Button');
        $("#BtnView").addClass('btnNewHighlighted');
    });
    //$("#DDLGSTPer").change(function () {
    //    CalculateGST();

    //});
    $('#TxtRate').keyup(function () {
        CalculateGST();
    });
    $('#TxtRecQty').keyup(function () {

        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');
        var TotalQty = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'Qty');
        var CurrQty = parseFloat($('#TxtRecQty').val().trim() == '' ? '0' : $('#TxtRecQty').val().trim());
        if (CurrQty > parseFloat(TotalQty)) {
            alert('Current Qty can`t be more than total Bal. Qty.');
            $('#TxtRecQty').val(0);
            return;
        }
        CalculateGST();
    });
    BindGSTDetails();
    $("#BtnAddGSTDetail").click(function () {


        var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');

        var Rate = parseFloat($("#TxtRate").val().trim() == "" ? "0" : $("#TxtRate").val());
        var RecQty = parseFloat($("#TxtRecQty").val().trim() == "" ? "0" : $("#TxtRecQty").val());

        var GSTPer = $("#DDLGSTPer").find('option:selected').val();
        var TotalValue = parseFloat($("#TxtTotalValue").val());
        var HSNCode = $("#TxtHSNCode").val();
        var SACCode = $("#TxtSACCode").val();

        var Billable = $("#DDLTaxInvoice").find('option:selected').val();

        if (Rate == 0) {
            alert('Please enter Rate');
            return false;
        }


        if (Rate < 0.10) {
            alert('Rate can`t be less than 0.10 !');
            return false;
        }

        if (RecQty == 0) {
            alert('Please enter Rec. Qty');
            return false;
        }

        //if (GSTPer == 0) {
        //    alert('Please Selct GST%');
        //    return false;
        //}
        if (Billable == 'Y') {

            if (HSNCode == '' && SACCode == '') {
                alert('Please Enter HSN Code or SAC Code !');
                return false;
            }
        }

        $('#GrdSampleBuyerOrder').jqGrid('setCell', RowNo, 'RecRate', Rate);
        $('#GrdSampleBuyerOrder').jqGrid('setCell', RowNo, 'RecQty', RecQty);
        $('#GrdSampleBuyerOrder').jqGrid('setCell', RowNo, 'GSTPer', GSTPer);
        $('#GrdSampleBuyerOrder').jqGrid('setCell', RowNo, 'TotalValue', TotalValue);
        $('#GrdSampleBuyerOrder').jqGrid('setCell', RowNo, 'HSNCode', (HSNCode == '' ? ' ' : HSNCode));
        $('#GrdSampleBuyerOrder').jqGrid('setCell', RowNo, 'SACCode', (SACCode == '' ? ' ' : SACCode));
        $('#GrdSampleBuyerOrder').jqGrid('setCell', RowNo, 'Billable', Billable);

        $("#AGSTdet" + RowNo).text(GSTPer);

        var Status = $("#DDLStatus").find('option:selected').val();
        if (Status == "1")
            $("#chk" + RowNo).prop('checked', true);

        var PartyId = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'PartyId');
        $("#HSelPartyId").val(PartyId);

        $("#BtnGenerate").removeAttr("disabled")
        $("#BtnGenerate").removeClass('DisableButton');
        $("#BtnGenerate").addClass('Button');
        $("#DvDialogGST").dialog('close');

    });
    $("#TxtRoundOff").keyup(function () {
        CalTotalAmt();
    });
    $("#TxtDiscount").keyup(function () {
        CalTotalAmt();
    });
    $("#BtnReport").click(function () {
        BindReport(0);
    });
    $("#BtnPrint").click(function () {
        PrintReport();
    });
    $("#BtnReportPrint").click(function () {
        var ChallanNo = $("#LblChallanNo").text();
        PrintCrystalReport(ChallanNo);
    });
    $('#DDLTaxablePer').change(function () {
        BindTaxableTotal();
    });
    $('#TxtOthtaxAmt').keyup(function () {
        BindTaxableTotal();
    });
    $('#TxtOthNonTaxableAmt').keyup(function () {
        CalTotalAmt();
    });
    $("#BTnCrystalReport").click(function () {
        PrintCrystalReport("");
    });
    $('#TxtRate').keyup(function () {
        CalculateGST();
    });
    $('#TxtRecQty').keyup(function () {
        CalculateGST();
    });

});

function OnLoadMethod(CompCode, LoginName, IPAddress, BoughtOwn, WindowUsername, Company, MaxInvDt, EditRight, DesignType) {

    $("#HDesignType").val(DesignType);
    $("#HCompcode").val(CompCode);
    $("#HLoginName").val(LoginName);
    $("#HIPAddress").val(IPAddress);
    $("#HBoughtOwn").val(BoughtOwn);
    $("#HCompanyId").val(Company);
    $("#HWindowUserName").val(WindowUsername);
    $("#HEditRight").val(EditRight);

    if (DesignType == 0) {
        $('#DDLStatus').append($("<option></option>").attr("value", "2").text("Returned"));
        $('#DDLStatus').append($("<option></option>").attr("value", "3").text("Posted In Account"));
    }
    else
        $('#DDLStatus').append($("<option></option>").attr("value", "2").text("Recevied"));

    OnLoadCallEditMethod(CompCode, LoginName, IPAddress, BoughtOwn);

    var ArrDate = MaxInvDt.split('.');
    var NYear = ArrDate[0];
    var NMonth = ArrDate[1] - 2;
    var NDate = ArrDate[2];

    $('#TxtInvDate').datepicker({
        dateFormat: 'dd-M-yy',
        //minDate: new Date(NYear, NMonth, NDate),
        maxDate: '0'
    }).datepicker("setDate", "0");

    $('#TxtGateEntryDate').datepicker({
        dateFormat: 'dd-M-yy',
        // minDate: new Date(NYear, NMonth, NDate),
        maxDate: '0'
    }).datepicker("setDate", "0");

    $('#TxtPartyChallanDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: '0'
    }).datepicker("setDate", "0");

    BindDate();
    $("#DDlChallanDate").change(function () {
        GenerateRefNo();
    })

}

function BindTaxableTotal() {
    var GSTPer = 0, TaxableAmt = 0;

    GSTPer = $('#DDLTaxablePer').find('option:selected').val();
    TaxableAmt = ($('#TxtOthtaxAmt').val() == '' ? '0' : $('#TxtOthtaxAmt').val());

    var TotalAmt = parseFloat(TaxableAmt) + parseFloat((TaxableAmt * GSTPer) / 100);

    $('#TxttotalTaxableAmt').val(RoundNumber(TotalAmt, 2));

    CalTotalAmt();
}
function BindMaterial(Ctrl, CtrlIndex, FilterValue, Dependval) {
    //$("#" + Ctrl).find('option').remove();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindDropDownControl",
    //    contentType: "application/json; charset=utf-8",
    //    data: { BindType: JSON.stringify(CtrlIndex), FilterValue: JSON.stringify(FilterValue), Dependval: JSON.stringify(Dependval) },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {

    //        $("#" + Ctrl).append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
    //        $.each(response.d, function () {
    //            $("#" + Ctrl).append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue));
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}

function BindDropDowns() {

    $("#DDLBuyer").change(function () {
        $("#TxtBuyer").val($(this).find("option:selected").text());
    });
    $("#DDLBrand").change(function () {
        $("#TxtBrand").val($(this).find("option:selected").text());
    });
    $("#DDLFabric").change(function () {
        $("#TxtFabric").val($(this).find("option:selected").text());
        $("#TxtQuality").val('');
        BindMaterial("DDLQuality", 3, '', $(this).find("option:selected").val());

    });
    $("#DDLPrint").change(function () {
        $("#TxtPrint").val($(this).find("option:selected").text());
    });
    $("#DDLColour").change(function () {
        $("#TxtColour").val($(this).find("option:selected").text());
    });
    $("#DDLQuality").change(function () {
        $("#TxtQuality").val($(this).find("option:selected").text());
    });
    $("#DDLDesc").change(function () {
        $("#TxtDesc").val($(this).find("option:selected").text());
    });
    $("#DDLPurchasedBy").change(function () {
        $("#TxtPurchasedBy").val($(this).find("option:selected").text());
    });
    BindMaterial("DDLBuyer", 4, '', '');
    BindMaterial("DDLBrand", 5, '', '');
    BindMaterial("DDLFabric", 0, '', '');
    BindMaterial("DDLPrint", 1, '', '');
    BindMaterial("DDLColour", 2, '', '');
    BindMaterial("DDLDesc", 7, '', '');
    BindMaterial("DDLPurchasedBy", 8, '', '');
    BindMaterial("DDLCurrency", 9, '', '');

}
function TextBoxKeyUp() {
    $("#TxtBuyer").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLBuyer", 4, $("#TxtBuyer").val(), '');
            AutoExpandDropDown(DDLBuyer);
        }, 1000);

    });
    $("#TxtBrand").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLBrand", 5, $("#TxtBrand").val(), '');
            AutoExpandDropDown(DDLBrand);
        }, 1000);
    });
    $("#TxtFabric").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLFabric", 0, $("#TxtFabric").val(), '');
            AutoExpandDropDown(DDLFabric);
        }, 1000);
    });
    $("#TxtPrint").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLPrint", 1, $("#TxtPrint").val(), '');
            AutoExpandDropDown(DDLPrint);
        }, 1000);
    });
    $("#TxtColour").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLColour", 2, $("#TxtColour").val(), '');
            AutoExpandDropDown(DDLColour);
        }, 1000);
    });
    $("#TxtQuality").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLQuality", 3, $(this).val(), $("#TxtQuality").val());
            AutoExpandDropDown(DDLQuality);
        }, 1000);
    });
    $("#TxtDesc").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLDesc", 7, $("#TxtDesc").val(), '');
            AutoExpandDropDown(DDLDesc);
        }, 1000);
    });
    $("#TxtPurchasedBy").keyup(function () {
        setTimeout(function () {
            BindMaterial("DDLPurchasedBy", 8, $("#TxtPurchasedBy").val(), '');
            AutoExpandDropDown(DDLPurchasedBy);
        }, 1000);
    });
}
function GenerateRefNo() {
    var PartyId = $("#HSelPartyId").val();
    var CompCode = $("#HCompcode").val();
    var DDate = $("#DDlChallanDate").find("option:selected").val();
    $("#LblChallanDate").text(DDate);

    $.ajax({
        type: 'GET',
        url: URL + "/GenerateRefNo",
        data: { CompCode: JSON.stringify(CompCode), PartyId: JSON.stringify(PartyId), Date: JSON.stringify(DDate) },
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#LblChallanNo").text(response.d);

        }
    });

}
function SaveRecChallan() {
    var GridJdata = GetGridValue();
    var CompCode = $("#HCompcode").val();
    var LoginName = $("#HLoginName").val();
    var IPAddress = $("#HIPAddress").val();
    var remarks = $("#TxtRemark").val();
    var Status = $("#DDLStatus").find('option:selected').val();
    var ChallanNo = $("#LblChallanNo").text();
    var ChallanDate = $("#LblChallanDate").text();

    var Company = $("#HCompanyId").val();
    var WindowUsername = $("#HWindowUserName").val();

    var InvNo = $("#TxtInvNO").val();
    var InvDate = $("#TxtInvDate").val();
    var RoundOff = $("#TxtRoundOff").val();

    var GateEntryNO = $("#TxtGateEntryNo").val();
    var GateEntryDate = $("#TxtGateEntryDate").val();
    var PartyChallanNo = $("#TxtPartyChallanNo").val();
    var PartyChallanDate = $("#TxtPartyChallanDate").val();
    var Discount = $("#TxtDiscount").val();
    var Billable = $("#DDLTaxInvoice").find('option:selected').val();
    var AllSelIds = $('#HSelIDs').val();

    var Other_GSTPer = $("#DDLTaxablePer").find('option:selected').val();
    var OthtaxAmt = $('#TxtOthtaxAmt').val();
    var OthNonTaxableAmt = $('#TxtOthNonTaxableAmt').val();
    var InvAmt = $('#TxtInvAmt').val();


    $.ajax({
        type: 'POST',
        url: URL + "/SaveSampleReceiving",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",CompCode:" + JSON.stringify(CompCode) + ",LoginName:" + JSON.stringify(LoginName) +
            ",IPAddress:" + JSON.stringify(IPAddress) + ",remarks:" + JSON.stringify(remarks) + ",Status:" + JSON.stringify(Status) +
            ",ChallanNo:" + JSON.stringify(ChallanNo) + ",ChallanDate:" + JSON.stringify(ChallanDate) + ",Company:" + JSON.stringify(Company) +
            ",WindowUsername:" + JSON.stringify(WindowUsername) + ",InvNo:" + JSON.stringify(InvNo) + ",InvDate:" + JSON.stringify(InvDate) +
            ",RoundOff:" + JSON.stringify(RoundOff) + ",GateEntryNO:" + JSON.stringify(GateEntryNO) + ",GateEntryDate:" + JSON.stringify(GateEntryDate) +
            ",PartyChallanNo:" + JSON.stringify(PartyChallanNo) + ",PartyChallanDate:" + JSON.stringify(PartyChallanDate) +
            ",Discount:" + JSON.stringify(Discount) + ",Billable:" + JSON.stringify(Billable) + ",AllSelIds:" + JSON.stringify(AllSelIds) +
            ",Other_GSTPer:" + JSON.stringify(Other_GSTPer) + ",OthtaxAmt:" + JSON.stringify(OthtaxAmt) + ",OthNonTaxableAmt:" + JSON.stringify(OthNonTaxableAmt) +
           ",InvAmt:" + JSON.stringify(InvAmt) +

            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d == "01") {
                alert('Duplicate invoice found  of this party please check !');
                return;
            }
            else {
                alert("Record saved successfully !");
                PrintCrystalReport(ChallanNo);
                BindGrid('');
                GenerateRefNo();
                //$("#BtnGenerate").removeAttr("disabled")
                //  $("#BtnGenerate").removeClass('DisableButton');
                // $("#BtnGenerate").addClass('Button');

                $("#DialogChallanGen").dialog('close');
                return;
            }


        }
    });
}
function GetGridValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var Arrindex = 0;
    var AllSelIds = "";

    for (var j = 0; j < idDetails.length; j++) {

        var PartyId = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PartyId');
        var Order_ID = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'OrderId');
        var CheckedValue = $('#chk' + idDetails[j]).is(':checked');
        var RecQty = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'RecQty');  //$('#txtRecQty' + idDetails[j]).val();
        var Rate = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'RecRate'); //$('#txtRate' + idDetails[j]).val();
        var CloseChallan = ($('#CloseChallan' + idDetails[j]).is(':checked') == true ? 'Y' : 'N');
        var GSTPer = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'GSTPer');
        var TotalValue = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'TotalValue');
        var HSNCode = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'HSNCode');
        var SACCode = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'SACCode');
        var RecId = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'RecId');
        var Billable = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Billable');

        if (CheckedValue) {

            AllSelIds += RecId + ",";

            GridJdata[Arrindex] = {
                "PartyId": PartyId
                , "Order_ID": Order_ID
                , "RecQty": RecQty
                , "CloseChallan": CloseChallan
                , "Rate": Rate
                , "GSTPer": GSTPer
                , "TotalValue": TotalValue
                , "HSNCode": HSNCode
                , "SACCode": SACCode
                , "RecId": RecId
                , "Billable": Billable
            }

            Arrindex += 1;
        }
    }

    $('#HSelIDs').val(AllSelIds);
    return GridJdata;
}

function BindGrid(Universalsearch) {

    var Status = $("#DDLStatus").find('option:selected').val();
    var FromDate = $("#TxtFDate").val();
    var ToDate = $("#TxtTDate").val();
    var CompCode = $("#HCompcode").val();
    var HideType2 = true;
    var HideType = false;
    var EditHideType = false;
    var EditRight = $("#HEditRight").val();
    var DesignType = $("#HDesignType").val();
    if (EditRight == "0") {
        EditHideType = true;
    }

    if (Status == 2) {
        HideType = true;
        HideType2 = false;
    }

    //var DesignHideType = false;
    //if (DesignType == 1) {
    //    HideType = true;
    //    HideType2 = true;
    //}

    var ColumnHead1 = 'Challan No';
    var ColumnHead2 = 'Challan Dt';

    if (Status != "1") {
        ColumnHead1 = 'Grn No';
        ColumnHead2 = 'Grn Dt';
    }

    $('#GrdSampleBuyerOrder').jqGrid('GridUnload')
    $("#GrdSampleBuyerOrder").jqGrid({
        url: URL + "/BindSampleOrder",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,

        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Status: Status, FromDate: FromDate, ToDate: ToDate, CompCode: CompCode, DesignType: DesignType },
        colNames: ['', 'Party', ColumnHead1, ColumnHead2, 'Challan No', 'Buyer', 'Style', 'Key Number', 'SamplingType', 'Merchant', 'Type', 'Item', 'Colour'
                   , 'Close', 'Qty', 'Rate', 'RecQty', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', 'Inv#', 'Inv. Amt.'
                   , 'Inv. Date', 'GST', '', '', '', ''],
        colModel: [
                    { name: 'Check', index: 'Check', align: 'center', width: 20, search: false, formatter: ChkRow, hidden: EditHideType },
                    { name: 'Party', index: 'Party', align: 'left', width: 150 },
                    { name: 'ChallanNo', index: 'ChallanNo', align: 'left', width: 80, search: true },
                    { name: 'ChallanDt', index: 'ChallanDt', align: 'left', width: 60, search: false },
                    { name: 'Iss_Chl_No', index: 'Iss_Chl_No', align: 'left', width: 80, search: true },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 80, search: true },
                    { name: 'Style', index: 'Style', align: 'left', width: 80, search: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 55, search: true },
                    { name: 'SamplingType', index: 'SamplingType', align: 'left', width: 40, hidden: true },

                    { name: 'Merchant', index: 'Merchant', align: 'left', width: 80, search: true, },
                    { name: 'Type', index: 'Type', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'Item', index: 'Item', align: 'left', width: 80, search: true, },
                    { name: 'Colour', index: 'Colour', align: 'left', width: 80, search: false, hidden: true },
                    { name: 'CloseChallan', index: 'CloseChallan', align: 'center', width: 20, search: false, formatter: CloseChallan, hidden: HideType },
                    { name: 'Qty', index: 'Qty', align: 'right', search: false, width: 30, hidden: HideType },

                    { name: 'RecRate', index: 'RecRate', align: 'left', width: 30, search: false, hidden: true },
                    { name: 'RecQty', index: 'RecQty', align: 'left', width: 30, search: false, hidden: HideType2 },

                    { name: 'OrderId', index: 'OrderId', align: 'left', width: 80, hidden: true },
                    { name: 'PartyId', index: 'PartyId', align: 'left', width: 80, hidden: true },

                    { name: 'GSTPer', index: 'GSTPer', align: 'left', width: 80, hidden: true },
                    { name: 'TotalValue', index: 'TotalValue', align: 'left', width: 80, hidden: true },
                    { name: 'HSNCode', index: 'HSNCode', align: 'left', width: 80, hidden: true },
                    { name: 'SACCode', index: 'SACCode', align: 'left', width: 80, hidden: true },
                    { name: 'CheckGSTType', index: 'CheckGSTType', align: 'left', width: 80, hidden: true },

                    { name: 'GateEntryNo', index: 'GateEntryNo', align: 'left', width: 80, hidden: true },
                    { name: 'GateEntryDt', index: 'GateEntryDt', align: 'left', width: 80, hidden: true },
                    { name: 'PartyChallanNO', index: 'PartyChallanNO', align: 'left', width: 80, hidden: true },
                    { name: 'PartyChallanDate', index: 'PartyChallanDate', align: 'left', width: 80, hidden: true },
                    { name: 'Billable', index: 'Billable', align: 'left', width: 80, hidden: true },
                    { name: 'Remarks', index: 'Remarks', align: 'left', width: 80, hidden: true },
                    { name: 'RecId', index: 'RecId', align: 'left', width: 80, hidden: true },
                    { name: 'Discount', index: 'Discount', align: 'left', width: 80, hidden: true },
                    { name: 'Round_Off', index: 'Round_Off', align: 'left', width: 80, hidden: true },

                    { name: 'Inv_No', index: 'Inv_No', align: 'left', width: 60, search: true, hidden: HideType2 },
                    { name: 'Inv_Amt', index: 'Inv_Amt', align: 'right', width: 40, search: false, hidden: HideType2 },
                    { name: 'Inv_Dt', index: 'Inv_Dt', align: 'left', width: 60, search: false, hidden: HideType2 },

                    { name: 'GSTDet', index: 'GSTDet', align: 'center', width: 25, search: false, formatter: AGSTDet, hidden: EditHideType },  //, hidden: HideType
                    { name: 'Report', index: 'Report', align: 'center', width: 25, search: false, formatter: AReport, hidden: HideType2 },


                    { name: 'Other_Gst_Per', index: 'Other_Gst_Per', align: 'left', width: 80, hidden: true },
                    { name: 'OTHERS', index: 'OTHERS', align: 'left', width: 80, hidden: true },
                    { name: 'Others_NT', index: 'Others_NT', align: 'left', width: 80, hidden: true },


        ],
        pager: '#GrdSampleBuyerOrderpaging',
        height: 380,
        width: 1100,
        rowNum: 2000,
        rowList: [2000, 4000, 6000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            // $("#BtnGenerate").show();

            if (DesignType == 0) {
                if (Status == "1") {
                    $("#GrdSampleBuyerOrder").jqGrid('hideCol', ["Iss_Chl_No"]);
                    $("#GrdSampleBuyerOrder").jqGrid('showCol', ["GSTDet", "CloseChallan"]);
                }
                else if (Status == "3") {
                    $("#BtnGenerate").hide();
                    $("#GrdSampleBuyerOrder").jqGrid('showCol', ["Iss_Chl_No"]);
                    $("#GrdSampleBuyerOrder").jqGrid('hideCol', ["GSTDet", "CloseChallan"]);
                }
                else {
                    $("#GrdSampleBuyerOrder").jqGrid('showCol', ["Iss_Chl_No", "GSTDet", "CloseChallan"]);
                }
                $("#BtnChallanRec").hide();
                $("#BtnGenerate").show();
                $("#txtSearch").hide();
            }
            else if (DesignType == 1) {
                $("#GrdSampleBuyerOrder").jqGrid('hideCol', ["GSTDet", "CloseChallan", "Iss_Chl_No"]);
                $("#BtnChallanRec").show();
                $("#BtnGenerate").hide();
                $("#BTnCrystalReport").hide();

                if (Status == 1)
                    $("#txtSearch").show();
                else
                    $("#txtSearch").hide();
            }
            //var CountPageload = $("#HCountPageload").val();
            //if (CountPageload == 1)
            //    return;
            //CreateTreeView();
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
        //ondblClickRow: function (rowid) {
        //    if (Status == 2) {
        //        var ChallanNo = $('#GrdSampleBuyerOrder').jqGrid('getCell', rowid, 'ChallanNo');
        //        PrintCrystalReport(ChallanNo);
        //    }
        //}

    });
    jQuery("#GrdSampleBuyerOrder").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}
function AGSTDet(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0);"  id="AGSTdet' + options.rowId + '" onclick="OpenGSTDet(' + options.rowId + ')">GST</a>';

}
function AReport(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0);"  id="AReport' + options.rowId + '" onclick="BindReport(' + options.rowId + ')">Detail</a>';

}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if (character == '.')
    //  return false;

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //var count = (myfield.value.toString().match(/./g) || []).length;
    //if (count > 1 && character == '.')
    //    return false;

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
function restrictInputDig(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    //var count = (myfield.value.toString().match(/./g) || []).length;
    //if (count > 1 && character == '.')
    //    return false;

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
function ClearAllPopupFields() {
    $("#TxtBuyer").val('');
    $("#TxtBrand").val('');
    $("#TxtSize").val('');
    $("#TxtNewStyle").val('');
    $("#TxtFabric").val('');
    $("#TxtPrint").val('');
    $("#TxtColour").val('');
    $("#TxtQuality").val('');
    $("#TxtDesc").val('');
    $("#TxtPurchasedBy").val('');
    $("#TxtPrice").val('');
    $("#TxtQty").val('');
    $("#TxtRemarks").val('');

    $("#DivPic1").find('img').remove();
    $("#DivPic2").find('img').remove();
    $("#DivPic3").find('img').remove();
    $("#txtfileupload1").val('');
    $("#txtfileupload2").val('');
    $("#txtfileupload3").val('');
    $("#txtfileupload1").show();
    $("#txtfileupload2").show();
    $("#txtfileupload3").show();
    $("#DivPic1").css('display', 'none');
    $("#DivPic2").css('display', 'none');
    $("#DivPic3").css('display', 'none');

    $("#MainDiv1").show();
    $("#MainDiv2").show();
    $("#MainDiv3").show();

    $('#TxtpurchaseDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
}
function txtRate(cellvalue, options, rowObject) {
    return '<input id="txtRate' + options.rowId + '" type="text" style="text-align:right;width:90%;" maxlength="5" onkeypress="return restrictInputDig(this, event, integerOnly);" onchange="ChangeRate(' + options.rowId + ',this.value);"/>';
}
function txtQty(cellvalue, options, rowObject) {
    return '<input id="txtRecQty' + options.rowId + '" type="text" style="text-align:right;width:90%;" maxlength="5" onkeypress="return restrictInput(this, event, integerOnly);" onchange="ChangeRecQty(' + options.rowId + ',this.value);"/>';
}
function txtHSNCODE(cellvalue, options, rowObject) {
    return '<input id="txtHSNCODE' + options.rowId + '" type="text" style="text-align:left;width:90%;"/>';
}
function ChkRow(cellvalue, options, rowObject) {
    return '<input type="checkbox"  id="chk' + options.rowId + '" onchange="CheckBoxChange(' + options.rowId + ')" />';
}
function CloseChallan(cellvalue, options, rowObject) {
    return '<input type="checkbox"  id="CloseChallan' + options.rowId + '" onchange="CheckBoxCloseChallanChange(this,' + options.rowId + ')" title="Close Challan " />';
}
function LnkLaststatus(cellvalue, options, rowObject) {
    return '<a href=javascript:void(0); onclick="OpenIssueChallanPopUp(' + options.rowId + ');" title="' + rowObject.LaststatusToolTip + '" >' + rowObject.LastStatus + '</a>';
}
function LnkEdit(cellvalue, options, rowObject) {
    return '<img  src="/images/Edit1.png" id="AEdit' + options.rowId + '" onclick="openEditablepopup(' + options.rowId + ');" alt="Edit" title="Click to Edit" style="width:20px;height:20px"></img>';
}
function openEditablepopup(CurrRowId) {
    ClearAllPopupFields();
    $("#BtnSave").val('Update');

    var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Ref_No');

    BindDatatable(Ref_No);

    var BuyerId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'BuyerId');
    var Buyer = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Buyer');
    BindMaterial("DDLBuyer", 4, '', BuyerId);

    var BrandId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'BrandId');
    BindMaterial("DDLBrand", 5, '', BrandId);
    var Brand = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Brand');


    var FabId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'FabId');
    var Fabric = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Fabric');
    BindMaterial("DDLFabric", 0, '', FabId);

    var PrintId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'PrintId');
    var Print = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Print');
    BindMaterial("DDLPrint", 1, '', PrintId);

    var ColourId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'ColourId');
    var Colour = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Colour');
    BindMaterial("DDLColour", 2, '', ColourId);

    var QualityId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'QualityId');
    var Quality = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Quality');
    BindMaterial("DDLQuality", 3, '', QualityId);

    var PurchaseById = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'PurchaseById');
    var PurchaseBy = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'PurchaseBy');
    BindMaterial("DDLPurchasedBy", 8, '', PurchaseBy);

    var DescId = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'DescId');
    var Desc = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Desc');
    BindMaterial("DDLDesc", 7, '', DescId);

    var Size = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Size');
    var Style = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Style');
    var Price = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Price');
    var DOP = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'DOP');

    var Qty = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Qty');
    var Remarks = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Remarks');
    var Currency = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Currency');
    var Season = $('#GrdSampleBuyerOrder').jqGrid('getCell', CurrRowId, 'Season');

    $("#TxtSeason").val(Season);

    $("#TxtQty").val(Qty);
    $("#TxtRemarks").val(Remarks);

    $("#LblRefNo").text(Ref_No);

    $("#DDLBuyer option").filter(function (index) { return $(this).text() === BuyerId }).attr('selected', 'selected');

    //$('#DDLBuyer option[text=' + BuyerId + ']').attr("selected", "selected");
    $("#TxtBuyer").val(Buyer);

    $("#DDLBrand option").filter(function (index) { return $(this).text() === BrandId }).attr('selected', 'selected');
    // $('#DDLBrand option[text=' + BrandId + ']').attr("selected", "selected");
    $("#TxtBrand").val(Brand);

    $("#DDLFabric option").filter(function (index) { return $(this).text() === FabId }).attr('selected', 'selected');
    //$('#DDLFabric option[text=' + FabId + ']').attr("selected", "selected");
    $("#TxtFabric").val(Fabric);

    $("#DDLPrint option").filter(function (index) { return $(this).text() === PrintId }).attr('selected', 'selected');

    // $('#DDLPrint option[text=' + PrintId + ']').attr("selected", "selected");
    $("#TxtPrint").val(Print);

    $("#DDLColour option").filter(function (index) { return $(this).text() === ColourId }).attr('selected', 'selected');

    // $('#DDLColour option[text=' + ColourId + ']').attr("selected", "selected");
    $("#TxtColour").val(Colour);

    $("#DDLQuality option").filter(function (index) { return $(this).text() === QualityId }).attr('selected', 'selected');

    //$('#DDLQuality option[text=' + QualityId + ']').attr("selected", "selected");
    $("#TxtQuality").val(Quality);

    $("#DDLDesc option").filter(function (index) { return $(this).text() === DescId }).attr('selected', 'selected');
    //$('#DDLDesc option[text=' + DescId + ']').attr("selected", "selected");
    $("#TxtDesc").val(Desc);


    $("#DDLPurchasedBy option").filter(function (index) { return $(this).text() === PurchaseBy }).attr('selected', 'selected');

    //  $('#DDLPurchasedBy option[value=' + PurchaseById + ']').attr("selected", "selected");
    $("#TxtPurchasedBy").val(PurchaseBy);


    $("#DDLCurrency option").filter(function (index) { return $(this).text() === Currency }).attr('selected', 'selected');

    $("#TxtSize").val(Size);
    $("#TxtNewStyle").val(Style);
    $("#TxtPrice").val(Price);
    $("#TxtpurchaseDate").val(DOP);

    $("#DivaddSampleBuyer").dialog('open');
}
function UploadFile() {
    var fileUpload1 = $("#txtfileupload1").get(0);
    var files1 = fileUpload1.files;

    var fileUpload2 = $("#txtfileupload2").get(0);
    var files2 = fileUpload2.files;

    var fileUpload3 = $("#txtfileupload3").get(0);
    var files3 = fileUpload3.files;
    var test = new FormData();
    if (files1.length != 0) {
        test.append(files1[0].name, files1[0]);
        SaveImage(test, 1);
    }

    if (files2.length != 0) {
        test.append(files2[0].name, files2[0]);
        SaveImage(test, 2);
    }

    if (files3.length != 0) {
        test.append(files3[0].name, files3[0]);
        SaveImage(test, 3);
    }
}

function SaveImage(test, ImgeNo) {
    var RefNo = $("#LblRefNo").text();
    $.ajax({
        url: "UploadDocument/Handler.ashx?RefNo=" + RefNo + "&ImgeNo=" + ImgeNo + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {

        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
function BindDatatable(RefNo) {
    $("#txtfileupload1").val('');
    $("#txtfileupload2").val('');
    $("#txtfileupload3").val('');
    $("#DivPic1").find('img').remove();
    $("#DivPic2").find('img').remove();
    $("#DivPic3").find('img').remove();

    $("#DivPic1").css('display', 'none');
    $("#DivPic2").css('display', 'none');
    $("#DivPic3").css('display', 'none');
    $("#txtfileupload1").hide();
    $("#txtfileupload2").hide();
    $("#txtfileupload3").hide();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDatatable",
        contentType: "application/json; charset=utf-8",
        data: { Refno: JSON.stringify(RefNo) },
        dataType: "json",
        async: false,

        success: function (response) {
            var src1 = "";
            var src2 = "";
            var RowId = 1;
            $.each(response.d, function () {

                if (this.Pic1 == '') {
                    $("#MainDiv1").show();
                    $("#txtfileupload1").show();
                    src1 = '<img id="GetImge1' + RowId + '" src="/images/NoImageAvailable.jpg"  style="width:200px;height:200px;display:none"  ondblclick="return UploadImag(1,this);"  />';
                }
                else {
                    $("#DivPic1").css('display', '');
                    $("#MainDiv1").hide();
                    $("#txtfileupload1").hide();
                    src1 = '<img id="GetImge1' + RowId + '" src="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=1&t=' + new Date().getTime() + '"  style="width:200px;height:200px" ondblclick="return UploadImag(1,this);" />';
                }


                $("#DivPic1").append(src1);

                if (this.Pic2 == '') {
                    $("#MainDiv2").show();
                    $("#txtfileupload2").show();
                    src2 = '<img id="GetImge2' + RowId + '" src="/images/NoImageAvailable.jpg"  style="width:200px;height:200px;display:none"  ondblclick="return UploadImag(2,this);"  />';
                }
                else {
                    $("#DivPic2").css('display', '');
                    $("#MainDiv2").hide();
                    $("#txtfileupload2").hide();
                    src2 = '<img id="GetImge2' + RowId + '" src="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=2&t=' + new Date().getTime() + '"  style="width:200px;height:200px"  ondblclick="return UploadImag(2,this);" />';
                }
                $("#DivPic2").append(src2);

                if (this.Pic3 == '') {
                    $("#MainDiv3").show();
                    $("#txtfileupload3").show();
                    src3 = '<img id="GetImg3' + RowId + '" src="/images/NoImageAvailable.jpg"  style="width:200px;height:200px;display:none"   ondblclick="return UploadImag(3,this);"  />';
                }
                else {
                    $("#DivPic3").css('display', '');
                    $("#MainDiv3").hide();
                    $("#txtfileupload3").hide();
                    src3 = '<img id="GetImg3' + RowId + '" src="UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=3&t=' + new Date().getTime() + '"  style="width:200px;height:200px"   ondblclick="return UploadImag(3,this);"/>';
                }
                $("#DivPic3").append(src3);



            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function UploadImag(PicNo, Ctrl) {
    if (PicNo == 1) {
        $('#txtfileupload1').trigger('click');
    }
    if (PicNo == 2) {
        $('#txtfileupload2').trigger('click');
    }
    if (PicNo == 3) {
        $('#txtfileupload3').trigger('click');
    }

}
function UploadImag1(PicNo, Ctrl) {

    var UpdateSave = $("#BtnSave").val();
    if (UpdateSave == 'Update') {

        if (PicNo == 1) {
            $("#txtfileupload1").hide();
            $("#GetImge11").css('display', '');
            $("#GetImge11").attr("src", "/images/Active.png");
            $("#DivPic1").css('display', '');
            $("#MainDiv1").hide();
        }
        if (PicNo == 2) {

            $("#txtfileupload2").hide();
            $("#GetImge21").css('display', '');
            $("#GetImge21").attr("src", "/images/Active.png");
            $("#DivPic2").css('display', '');
            $("#MainDiv2").hide();

        }
        if (PicNo == 3) {
            $("#txtfileupload3").hide();
            $("#GetImg31").css('display', '');
            $("#GetImg31").attr("src", "/images/Active.png");
            $("#DivPic3").css('display', '');
            $("#MainDiv3").hide();

        }
    }
    else {



        if (PicNo == 1) {
            var src1 = '<img id="GetImge11" src="/images/Active.png"  style="width:200px;height:200px"  ondblclick="return UploadImag(1,this);"  />';
            $("#txtfileupload1").hide();
            $("#DivPic1").append(src1);
            $("#DivPic1").css('display', '');
            $("#MainDiv1").hide();
        }
        if (PicNo == 2) {
            var src1 = '<img id="GetImge21" src="/images/Active.png"  style="width:200px;height:200px"  ondblclick="return UploadImag(1,this);"  />';
            $("#txtfileupload2").hide();
            $("#DivPic2").append(src1);
            $("#DivPic2").css('display', '');
            $("#MainDiv2").hide();
        }
        if (PicNo == 3) {
            var src1 = '<img id="GetImge31" src="/images/Active.png"  style="width:200px;height:200px"  ondblclick="return UploadImag(1,this);"  />';
            $("#txtfileupload3").hide();
            $("#DivPic3").append(src1);
            $("#DivPic3").css('display', '');
            $("#MainDiv3").hide();

        }
    }
}

function ValidateFields() {
    var Buyer = $("#TxtBuyer").val();
    var BuyerId = $("#DDLBuyer").find("option:selected").val();
    var DescId = $("#DDLDesc").find("option:selected").val();
    var PurchasedByID = $("#DDLPurchasedBy").find("option:selected").val();
    var FabricId = $("#DDLFabric").find("option:selected").val();
    var Style = $("#TxtNewStyle").val();
    var Desc = $("#TxtDesc").val();
    var Qty = $("#TxtQty").val();
    var Price = $("#TxtPrice").val();
    var PurchaseDate = $("#TxtpurchaseDate").val();
    var PurchasedBy = $("#TxtPurchasedBy").val();
    var Fabric = $("#TxtFabric").val();

    var Currency = $("#DDLCurrency").find("option:selected").val();

    if (Buyer == '') {
        alert('Please Enter Buyer !');
        return false;
    }

    if (Style == '') {
        alert('Please enter Style !');
        return false;
    }

    if (Desc == '') {
        alert('Please Enter description !');
        return false;
    }

    if (Qty == '') {
        alert('Please enter Qty !');
        return false;
    }

    if (Price == '') {
        alert('Please enter Price !');
        return false;
    }

    if (Currency == 0) {
        alert('Please Enter Currency !');
        return false;
    }

    if (PurchaseDate == '') {
        alert('Please Enter Puchase Date !');
        return false;
    }

    if (PurchasedBy == '') {
        alert('Please Enter Puchase By !');
        return false;
    }

    if (Fabric == '') {
        alert('Please Enter Fabric !');
        return false;
    }


    return true;
}
function AutoExpandDropDown(Ctrl) {

    var size = $(Ctrl).find("option").size();
    if (size != $(Ctrl).prop('size')) {
        $(Ctrl).prop('size', size);
    }
    else {
        $(Ctrl).prop('size', 1);
    }

}
function DrpDownSelect(Ctrl) {
    var PareCtrlName = $(Ctrl).parent();
    $(PareCtrlName).prop('size', 1);

    if (PareCtrlName == 'DDLFabric')
        BindMaterial("DDLQuality", 3, '', $(PareCtrlName).find("option:selected").val());
}
function OpenIssueChallanPopUp(RowId) {

    var Ref_No = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'Ref_No');
    var Buyer = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'Buyer').replace("&", "@");
    var Style = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowId, 'Style');

    url = "IssueSample/IssueSample.aspx?RefNo=" + Ref_No + "&Buyer=" + Buyer + "&Style=" + Style + "";
    window.open(url, 'popup_window', 'width=520,height=600,left=350,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
}
function FilterCatalogue() {
    $("#DivFilterCatalogue").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 300,
        width: 300,
        title: "Search Catalogue"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

}
function SelTreeChange() {
    $("#HCountPageload").val(1);
    var Selbuyer = "";
    var Selbrand = "";
    var SelStyle = "";
    var SelMerchant = "";


    var CTBuyer = $(".CTBuyer:checked").length;
    var AllBuyer = $(".CTBuyer").length;

    if (CTBuyer == AllBuyer) {
        $(".CAllBuyer").prop("checked", true);
    }
    else {
        $(".CAllBuyer").prop("checked", false);
    }

    var CTBrand = $(".CTBrand:checked").length;
    var AllBrand = $(".CTBrand").length;

    if (CTBrand == AllBrand) {
        $(".CAllBrand").prop("checked", true);
    }
    else {
        $(".CAllBrand").prop("checked", false);
    }

    var CTStyle = $(".CTStyle:checked").length;
    var AllStyle = $(".CTStyle").length;

    if (CTStyle == AllStyle) {
        $(".CAllStyle").prop("checked", true);
    }
    else {
        $(".CAllStyle").prop("checked", false);
    }

    var CTMerchant = $(".CTMerchant:checked").length;
    var AllMerchant = $(".CTMerchant").length;

    if (CTMerchant == AllMerchant) {
        $(".CAllMerchant").prop("checked", true);
    }
    else {
        $(".CAllMerchant").prop("checked", false);
    }

    if ($(".CAllBuyer").prop("checked") == false) {
        $('.CTBuyer:checked').each(function () {
            Selbuyer += $(this)[0].nextSibling.nodeValue.trim() + ',';
        });
        var Selbuyer = Selbuyer.substring(0, Selbuyer.length - 1);
        $("#HSelBuyer").val(Selbuyer);
    }

    if ($(".CAllBrand").prop("checked") == false) {
        $('.CTBrand:checked').each(function () {
            Selbrand += $(this)[0].nextSibling.nodeValue.trim() + ',';
        });
        var Selbrand = Selbrand.substring(0, Selbrand.length - 1);
        $("#HSelBrand").val(Selbrand);
    }

    if ($(".CAllStyle").prop("checked") == false) {

        $('.CTStyle:checked').each(function () {
            SelStyle += $(this)[0].nextSibling.nodeValue.trim() + ',';
        });
        var SelStyle = SelStyle.substring(0, SelStyle.length - 1);
        $("#HSelStyle").val(SelStyle);
    }

    if ($(".CAllMerchant").prop("checked") == false) {

        $('.CTMerchant:checked').each(function () {
            SelMerchant += $(this)[0].nextSibling.nodeValue.trim() + ',';
        });
        var SelStyle = SelMerchant.substring(0, SelMerchant.length - 1);
        $("#HSelMerchant").val(SelMerchant);
    }

    BindGrid('');


}
function CreateTreeView() {

    CountPageload = 1;

    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var oldBuyer = "";
    var oldBrand = "";
    var oldStyle = "";
    var oldprodMerchandiser = "";
    $("#ULBuyer").empty();
    $("#ULBrand").empty();
    $("#ULStyle").empty();
    $("#ULMerchant").empty();

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBuyerAll"><input type="checkbox" onchange="SelAllBuyer();" class="CAllBuyer" value="All" checked="Checked">ALL</div></li>'
    $("#ULBuyer").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBrandAll"><input type="checkbox" onchange="SelAllBrand();" class="CAllBrand" value="All" checked="Checked">ALL</div></li>'
    $("#ULBrand").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvStyleAll"><input type="checkbox" onchange="SelAllStyle();" class="CAllStyle" value="All" checked="Checked">ALL</div></li>'
    $("#ULStyle").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvMerchantAll"><input type="checkbox" onchange="SelAllMerchant();" class="CAllMerchant" value="All" checked="Checked">ALL</div></li>'
    $("#ULMerchant").append(str);

    for (var j = 0; j < idDetails.length; j++) {
        var Buyer = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Buyer');
        var divContent = $('#ULBuyer').text();

        if (Buyer != "" && oldBuyer != Buyer && divContent.indexOf(Buyer) == -1) {
            var str = '<li data-position=' + Buyer + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBuyer"><input type="checkbox" onchange="SelTreeChange();" class="CTBuyer" value=' + Buyer + ' checked="Checked">' + Buyer + '</div></li>'
            $("#ULBuyer").append(str);
            oldBuyer = Buyer;
        }
        var Brand = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Brand');
        var divContent = $('#ULBrand').text();
        if (Brand != "" && oldBuyer != Brand && divContent.indexOf(Brand) == -1) {
            var str = '<li data-position=' + Brand + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBrand"><input type="checkbox" onchange="SelTreeChange();" class="CTBrand" checked="Checked">' + Brand + '</div></li>'
            $("#ULBrand").append(str);
            oldBrand = Brand;
        }

        var Style = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Style');
        var divContent = $('#ULStyle').text();
        if (Style != "" && oldStyle != Style && divContent.indexOf(Style) == -1) {
            var str = '<li data-position=' + Style + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvStyle"><input type="checkbox" onchange="SelTreeChange();" class="CTStyle" checked="Checked">' + Style + '</div></li>'
            $("#ULStyle").append(str);
            oldStyle = Style;
        }

        var prodMerchandiser = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PurchaseBy');
        var divContent = $('#ULMerchant').text();

        if (prodMerchandiser != "" && oldprodMerchandiser.trim().toUpperCase() != prodMerchandiser.trim().toUpperCase() && divContent.indexOf(prodMerchandiser) == -1) {
            var str = '<li data-position=' + prodMerchandiser + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvMerchant"><input type="checkbox" onchange="SelTreeChange();" class="CTMerchant" checked="Checked">' + prodMerchandiser + '</div></li>'
            $("#ULMerchant").append(str);
            oldprodMerchandiser = prodMerchandiser;
        }

    }

    $(".Buyerlist li").sort(sort_li).appendTo('.Buyerlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }

    $(".Brandlist li").sort(sort_li).appendTo('.Brandlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }


    $(".Stylelist li").sort(sort_li).appendTo('.Stylelist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }
    $(".Merchantlist li").sort(sort_li).appendTo('.Merchantlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }
}
function SelAllBuyer() {
    $(".CTBuyer").prop('checked', $(".CAllBuyer").prop('checked'));
    SelTreeChange();
}
function SelAllBrand() {
    $(".CTBrand").prop('checked', $(".CAllBrand").prop('checked'));
    SelTreeChange();
}
function SelAllStyle() {
    $(".CTStyle").prop('checked', $(".CAllStyle").prop('checked'));
    SelTreeChange();
}
function SelAllMerchant() {
    $(".CTMerchant").prop('checked', $(".CAllMerchant").prop('checked'));
    SelTreeChange();
}
function ChangeRecQty(RowId, RecQty) {
    ROwHighLighted(RowId);

    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var OldQty = $("#GrdSampleBuyerOrder").jqGrid('getCell', RowId, 'Qty');
    if (parseFloat(OldQty) < parseFloat(RecQty)) {
        alert('Rec. Qty can`t be more than Qty !');
        $("#chk" + RowId).prop('checked', false);
        $("#txtRecQty" + RowId).val('');
        return false;
    }

    if (RecQty == 0 || RecQty == '')
        $("#chk" + RowId).prop('checked', false);
    else {
        $("#chk" + RowId).prop('checked', true);
    }

    if (ValidateParty() == false) {
        $("#chk" + RowId).prop('checked', false);
        $("#txtRecQty" + RowId).val('');
    }

}
function CheckBoxChange(RowId) {

    var DesignType = $("#HDesignType").val();
    var Status = $("#DDLStatus").find('option:selected').val();

    if (DesignType == 0) {

        var RecQty = $("#GrdSampleBuyerOrder").jqGrid('getCell', RowId, 'RecQty');

        // var RecQty = $("#txtRecQty" + RowId).val();
        var CheckedValue = $('#chk' + RowId).is(':checked');
        if (RecQty == '' || RecQty == 0) {
            alert('Please enter Rec Qty. !');
            $("#chk" + RowId).prop('checked', false);
            return false;
        }
        if (CheckedValue == false) {
            $("#txtRecQty" + RowId).val('');
        }



        if (Status == 2) {
            var Inv_No = $("#GrdSampleBuyerOrder").jqGrid('getCell', RowId, 'Inv_No');
            var Party = $("#GrdSampleBuyerOrder").jqGrid('getCell', RowId, 'Party');

            $('#gs_Inv_No').val(Inv_No);
            $('#gs_Party').val(Party);

            var Fillter_Inv_No = Inv_No;
            var Fillter_Party = Party;

            setTimeout(function () {

                var grid = $("#GrdSampleBuyerOrder");
                var postdata = grid.jqGrid('getGridParam', 'postData');

                var filterArray = new Array();
                var filterConidtion;

                filterConidtion = new Object();
                filterConidtion.field = "Inv_No";
                filterConidtion.op = "cn";
                filterConidtion.data = Fillter_Inv_No;
                filterArray.push(filterConidtion);

                filterConidtion = new Object();
                filterConidtion.field = "Party";
                filterConidtion.op = "cn";
                filterConidtion.data = Fillter_Party;
                filterArray.push(filterConidtion);

                jQuery.extend(postdata, {
                    filters: {
                        "groupOp": "and",
                        "rules": filterArray
                    }
                });

                grid.jqGrid('setGridParam', {
                    search: true,
                    postData: postdata
                });

                grid.trigger("reloadGrid", [{
                    page: 1
                }]);


                var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();

                $("#BtnGenerate").removeAttr("disabled")
                $("#BtnGenerate").removeClass('DisableButton');
                $("#BtnGenerate").addClass('Button');

                for (var j = 0; j < idDetails.length; j++) {
                    $('#chk' + idDetails[j]).prop('checked', true);
                }

            }, 50);

        }

        $("#DvDialogGST").data('CurrGSTRowNo', RowId);
        if (ValidateParty() == false)
            $("#chk" + RowId).prop('checked', false);
    }
    else {

        if (Status == 1)
            $("#BtnChallanRec").hide();

        ValidateChallan();
    }

}

function ValidateChallan() {

    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var CurrRowNo = $("#DvDialogGST").data('CurrGSTRowNo');

    //var UniQuePaty = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowNo, 'PartyId');
    var CountChallan = 0;
    var ChallanNos = "";

    for (var j = 0; j < idDetails.length; j++) {
        var ChallanNo = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'ChallanNo');
        var CheckedValue = $('#chk' + idDetails[j]).is(':checked');
        if (CheckedValue) {
            if (ChallanNos.indexOf(ChallanNo + ",") == -1) {
                ChallanNos = ChallanNo + ",";
                CountChallan++;
            }
        }
    }

    if (CountChallan == 1) {
        $("#BtnChallanRec").removeAttr("disabled")
        $("#BtnChallanRec").removeClass('DisableButton');
        $("#BtnChallanRec").addClass('Button');
    }
    else {
        $("#BtnChallanRec").attr("disabled", "true");
        $("#BtnChallanRec").removeClass('Button');
        $("#BtnChallanRec").addClass('DisableButton');
        alert('Can`t select more than one Party !');
        return false;
    }

    //if (CountParty > 1) {

    //    return false;
    //}
}
function ValidateParty() {
    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var CurrRowNo = $("#DvDialogGST").data('CurrGSTRowNo');

    var UniQuePaty = $("#GrdSampleBuyerOrder").jqGrid('getCell', CurrRowNo, 'PartyId');
    var CountParty = 1;
    for (var j = 0; j < idDetails.length; j++) {
        var PartyId = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PartyId');
        var CheckedValue = $('#chk' + idDetails[j]).is(':checked');

        if (CheckedValue) {
            //$("#HSelPartyId").val(PartyId);
            if (parseInt(UniQuePaty) != parseInt(PartyId)) {
                UniQuePaty = PartyId;
                CountParty += 1;
                $("#BtnGenerate").removeAttr("disabled")
                $("#BtnGenerate").removeClass('DisableButton');
                $("#BtnGenerate").addClass('Button');
            }
        }
    }

    if (CountParty == 0) {
        $("#BtnGenerate").attr("disabled", "true");
        $("#BtnGenerate").removeClass('Button');
        $("#BtnGenerate").addClass('DisableButton');
    }

    if (CountParty > 1) {
        alert('Can`t select more than one Party !');
        return false;
    }
}
function CheckBoxCloseChallanChange(Ctrl, RowId) {
    ROwHighLighted(RowId);

    if ($(Ctrl).prop('checked') == false) {
        $("#chk" + RowId).prop('checked', false);
        ValidateParty();
        return;
    }

    $("#LblConfirmMsg").text('Are you sure to Close this Challan ?');
    $("#DvConfirm").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        title: 'Confirmation',
        beforeClose: function (event, ui) {
            $("#CloseChallan" + RowId).prop('checked', false);
        },
        buttons: {
            "Confirm": function () {
                $(this).dialog("close");
                CloseChallanOrder(RowId);
            },
            "Cancel": function () {
                $("#CloseChallan" + RowId).prop('checked', false);
                $(this).dialog("close");

            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function ChangeRate(RowId) {
    ROwHighLighted(RowId);
}
function BindGSTDetails() {
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindGSTPer",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: true,
            success: function (response) {
                $('#DDLGSTPer').find('option').remove();
                $('#DDLTaxablePer').find('option').remove();
                $.each(response.d, function () {
                    $('#DDLGSTPer').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    $('#DDLTaxablePer').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function OpenGSTDet(RowNo) {
    $("#DvDialogGST").data('CurrGSTRowNo', RowNo);

    ROwHighLighted(RowNo);
    if (ValidateParty() == false)
        return;

    OpenGSTDetail(RowNo);



    $("#DvDialogGST").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 300,
        width: 220,
        title: "GST Details"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function CalTotalAmt() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var Arrindex = 0;

    var NoOfcheck = 0;
    var TotalRate = 0;
    var TotalGSTPer = 0;
    var TotalRecQty = 0;
    var TotalIGST_VAlue = 0;
    var TotalCGST_VAlue = 0;
    var TotalSGST_VAlue = 0;
    var GSTType = "C";
    //  var TotalInvAmt = 0;
    var TotalAmt = 0;

    var RoudOff = (($("#TxtRoundOff").val().trim() == "" || $("#TxtRoundOff").val().trim() == "-") ? "0" : $("#TxtRoundOff").val());
    var Discount = parseFloat($('#TxtDiscount').val().trim() == '' ? '0' : $('#TxtDiscount').val());


    var totalTaxableAmt = parseFloat($('#TxttotalTaxableAmt').val().trim() == '' ? '0' : $('#TxttotalTaxableAmt').val());
    if (isNaN(totalTaxableAmt))
        totalTaxableAmt = 0;
    var OthNonTaxableAmt = parseFloat($('#TxtOthNonTaxableAmt').val().trim() == '' ? '0' : $('#TxtOthNonTaxableAmt').val());
    if (isNaN(OthNonTaxableAmt))
        OthNonTaxableAmt = 0;

    var Amt = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var PartyId = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PartyId');
        var Order_ID = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'ID');
        var CheckedValue = $('#chk' + idDetails[j]).is(':checked');

        var Rate = ($("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'RecRate') == '' ? '0' : $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'RecRate'));
        var RecQty = ($("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'RecQty') == '' ? '0' : $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'RecQty'));

        // var RecQty = parseFloat($('#txtRecQty' + idDetails[j]).val() == '' ? '0' : $('#txtRecQty' + idDetails[j]).val());
        //  var Rate = parseFloat($('#txtRate' + idDetails[j]).val() == '' ? '0' : $('#txtRate' + idDetails[j]).val());





        var CloseChallan = ($('#CloseChallan' + idDetails[j]).is(':checked') == true ? 'Y' : 'N');

        var GSTPer = ($("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'GSTPer') == '' ? '0' : $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'GSTPer'));
        var TotalValue = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'TotalValue');
        var HSNCode = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'HSNCode');
        var SACCode = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'SACCode');
        var CheckGSTType = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'CheckGSTType');

        var Billable = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Billable');
        if (Billable == 'N')
            continue;

        if (CheckedValue) {
            if (NoOfcheck == 0)
                GSTType = CheckGSTType;

            NoOfcheck += 1;

            TotalRate = parseFloat(Rate);
            TotalGSTPer = parseFloat(GSTPer);
            TotalRecQty = parseFloat(RecQty);
            Amt = TotalRecQty * TotalRate;
            TotalAmt += Amt;

            if (CheckGSTType == 'I') {
                TotalIGST_VAlue += parseFloat((Amt * TotalGSTPer) / 100);

                //  TotalInvAmt += TotalIGST_VAlue;
            }
            else if (CheckGSTType == 'C') {
                var CGST = parseFloat(GSTPer) / 2;
                var SGST = parseFloat(GSTPer) / 2;

                TotalCGST_VAlue += parseFloat((Amt * CGST) / 100);
                TotalSGST_VAlue += parseFloat((Amt * SGST) / 100);

                //  TotalInvAmt += TotalCGST_VAlue + TotalSGST_VAlue;

            }


        }
    }


    var TotalInvAmt = RoundNumber(TotalCGST_VAlue, 2) + RoundNumber(TotalSGST_VAlue, 2) + RoundNumber(TotalIGST_VAlue, 2);


    // var TotalInvAmt = RoundNumber(TotalCGST_VAlue, 2) + RoundNumber(TotalSGST_VAlue, 2) + RoundNumber(TotalIGST_VAlue, 2);

    $('#TxtSGST').val(0);
    $('#TxtCGST').val(0);
    $('#TxtIGST').val(0);

    if (GSTType == "C") {
        $('#TxtSGST').val(TotalSGST_VAlue.toFixed(2));
        $('#TxtCGST').val(TotalCGST_VAlue.toFixed(2));

    }

    if (GSTType == "I") {
        $('#TxtIGST').val(TotalIGST_VAlue.toFixed(2));
    }

    TotalInvAmt += parseFloat(TotalAmt) + parseFloat(totalTaxableAmt) + parseFloat(OthNonTaxableAmt) + parseFloat(RoudOff) - parseFloat(Discount);



    $("#TxtTotal").val(RoundNumber(TotalAmt, 2));
    $("#TxtInvAmt").val(RoundNumber(TotalInvAmt, 2));

}
function ValidateSave() {

    var ChallanNo = $("#LblChallanNo").text();

    var InvNo = $("#TxtInvNO").val();
    var InvDate = $("#TxtInvDate").val();
    var GateEntryNO = $("#TxtGateEntryNo").val();
    var GateEntryDate = $("#TxtGateEntryDate").val();
    var PartyChallanNo = $("#TxtPartyChallanNo").val();
    var PartyChallanDate = $("#TxtPartyChallanDate").val();

    if (ChallanNo == '') {
        alert('Please check Challan  No !');
        return false;
    }

    if (InvNo.trim() == '') {
        alert('Please Enter Invoice No. !');
        return false;
    }

    if (InvDate.trim() == '') {
        alert('Please Enter Invoice Date !');
        return false;
    }

    if (GateEntryNO.trim() == '') {
        alert('Please Enter Gate entry number !');
        return false;
    }

    if (GateEntryDate.trim() == '') {
        alert('Please Enter Gate entry Date !');
        return false;
    }

    //if (PartyChallanDate.trim() == '') {
    //    alert('Please Enter Party Challan Date !');
    //    return false;
    //}


    //if (PartyChallanNo.trim() == '') {
    //    alert('Please Enter Party Challan No !');
    //    return false;
    //}

    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {

        var CheckedValue = $('#chk' + idDetails[j]).is(':checked');
        var RecQty = $('#txtRecQty' + idDetails[j]).val();
        var Rate = $('#txtRate' + idDetails[j]).val();
        var GSTPer = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'GSTPer');

        if (CheckedValue) {
            if (Rate == 0 || Rate == '') {
                alert('Please Enter Rate !');
                return false;
            }

            if (RecQty == 0 || RecQty == '') {
                alert('Please Enter Rec. Qty !');
                return false;
            }

            //if (GSTPer == 0 || GSTPer == '') {
            //    alert('Please Enter GST Detail !');
            //    return false;
            //}
        }

    }

}
function ROwHighLighted(RowId) {
    $('#GrdSampleBuyerOrder .ui-state-highlight').css('background', 'none');
    $('#GrdSampleBuyerOrder .ui-widget-content').css('background', 'white');
    $('#GrdSampleBuyerOrder .jqgrow ui-row-ltr').css('background', 'none');
    $('#GrdSampleBuyerOrder .ui-state-highlight').css('background', 'none');
    $('#GrdSampleBuyerOrder tr:#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');
}
function Validate() {
    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {

        var CheckedValue = $('#chk' + idDetails[j]).is(':checked');
        var RecQty = $('#txtRecQty' + idDetails[j]).val();
        var Rate = $('#txtRate' + idDetails[j]).val();
        var GSTPer = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'GSTPer');

        if (CheckedValue) {
            if (Rate == 0 || Rate == '') {
                alert('Please Enter Rate !');
                return false;
            }

            if (RecQty == 0 || RecQty == '') {
                alert('Please Enter Rec. Qty !');
                return false;
            }

            //if (GSTPer == 0 || GSTPer == '') {
            //    alert('Please Enter GST Detail !');
            //    return false;
            //}
        }

    }
}
function ResetControl() {
    $("#TxtInvNO").val('');
    $("#TxtGateEntryNo").val('');
    $("#TxtPartyChallanNo").val('');
    $("#TxtRoundOff").val('0');
    $("#TxtDiscount").val('0');
    $("#TxtRemark").val('');
}
function OpenGSTDetail(RowNo) {

    // var RowNo = $("#DvDialogGST").data('CurrGSTRowNo');

    var Rate = 0;
    var CurrentQty = 0;
    var TotalBalQty = 0;

    TotalBalQty = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'Qty');


    $('#TxtTotalBalQty').val(TotalBalQty);

    var Billable = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'Billable');
    $('#DDLTaxInvoice').val(Billable).find('option:selected');

    var Rate = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'RecRate');
    var CurrentQty = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'RecQty');
    if (Rate == false)
        Rate = 0;

    if (CurrentQty == false)
        CurrentQty = 0;

    var GSTPer = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'GSTPer');
    if (GSTPer == false)
        GSTPer = 0;

    var TotalValue = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'TotalValue');

    if (TotalValue == false)
        TotalValue = 0;

    var HSNCode = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'HSNCode');
    if (HSNCode == false)
        HSNCode = '';
    var SACCode = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'SACCode');
    if (SACCode == false)
        SACCode = '';

    var totalVal = 0;

    //  if (GSTPer != 0) {
    //    totalVal = parseFloat(CurrentQty) + parseFloat(((CurrentQty * Rate) / GSTPer).toFixed(3));
    // }

    totalVal = parseFloat(CurrentQty * Rate).toFixed(3);

    var Other_Gst_Per = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'Other_Gst_Per');
    var OTHERS = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'OTHERS');
    var Others_NT = 0;
    Others_NT = $('#GrdSampleBuyerOrder').jqGrid('getCell', RowNo, 'Others_NT');


    $('#DDLTaxablePer').val(Other_Gst_Per).find('option:selected');
    $('#TxtOthtaxAmt').val(OTHERS);
    var TotalTaxAmt = 0;
    TotalTaxAmt = parseFloat(OTHERS) + (parseFloat(OTHERS) * parseFloat(Other_Gst_Per)) / 100;

    $('#TxttotalTaxableAmt').val(RoundNumber(TotalTaxAmt, 2));
    //$('#TxttotalTaxableAmt').val(roundFloat(TotalTaxAmt,2));

    $('#TxtOthNonTaxableAmt').val(Others_NT);

    $('#TxtRate').val(Rate);
    $('#TxtRecQty').val(CurrentQty);
    $("#DDLGSTPer").val(GSTPer).find('option:selected');
    $("#TxtTotalValue").val(totalVal);
    $("#TxtHSNCode").val(HSNCode);
    $("#TxtSACCode").val(SACCode);
}
function CalculateGST() {
    var Rate = 0;
    var CurrentQty = 0;
    Rate = parseFloat($('#TxtRate').val() == '' ? '0' : $('#TxtRate').val());
    CurrentQty = parseFloat($('#TxtRecQty').val() == '' ? '0' : $('#TxtRecQty').val());

    //var TaxPer = $('#DDLGSTPer').find('option:selected').val();
    var totalVal = 0;
    // if (TaxPer != 0) {
    // totalVal = (parseFloat(CurrentQty) + parseFloat((CurrentQty * Rate) / TaxPer)).toFixed(3);
    totalVal = parseFloat(CurrentQty * Rate).toFixed(3);
    // }

    $("#TxtTotalValue").val(totalVal);
}
function CloseChallanOrder(RowNo) {
    var Order_ID = $('#GrdSampleBuyerOrder').jqGrid('getCell', 1, 'OrderId');

    $.ajax({
        type: 'POST',
        url: URL + "/CloseChallan",
        data: "{Order_ID:" + JSON.stringify(Order_ID) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            alert("Challan Closed successfully !");
            BindGrid(0);
            return;
        }
    });
}
function BindReport(CurrRowId) {
    ROwHighLighted(CurrRowId);

    var FromDate = $('#TxtFDate').val();
    var ToDate = $('#TxtTDate').val();
    var CompCode = $("#HCompcode").val();
    var Status = $("#DDLStatus").find('option:selected').val();

    var ChallanNo = '';
    if (CurrRowId != 0) {
        var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
        for (var j = 0; j < idDetails.length; j++) {
            var CheckedValue = $('#chk' + idDetails[j]).is(':checked');
            if (Status == 1) {
                if (CheckedValue || CurrRowId == idDetails[j])
                    ChallanNo += $('#GrdSampleBuyerOrder').jqGrid('getCell', idDetails[j], 'ChallanNo') + ',';
            }
            else {
                //if (CurrRowId == idDetails[j])
                if (CheckedValue)
                    ChallanNo += $('#GrdSampleBuyerOrder').jqGrid('getCell', idDetails[j], 'ChallanNo') + ',';
            }
        }
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), CompCode: JSON.stringify(CompCode), ChallanNo: JSON.stringify(ChallanNo)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            if (sou == "0") {
                alert('Record Not found  !');
                return;
            }
            $("#DvReport").html('');
            $("#DvReport").append(sou);

            $("#DvReport").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                position: ['center', 'center'],
                height: 500,
                width: 'auto',
                title: "Report<span style='padding-left:500px'> <input type='button' id='BtnPrint' value='Print' class='Button' onclick='PrintReport();'></span>"
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function PrintReport() {

    var panel = document.getElementById("DvReport");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;} #TblReport ');
    printWindow.document.write(' td {padding-left: 3px;padding-right: 3px;} #TblReport th {padding-left: 3px;padding-right: 3px;}');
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
    printWindow.document.write('</style><title>Sample Receiving</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write('<br/>' + panel.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    return false;
}
function SelectAtEdit() {

    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {

        var CheckedValue = $('#chk' + idDetails[j]).is(':checked');

        if (CheckedValue) {

            var PartyId = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PartyId');
            var ChallanNo = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'ChallanNo');
            var ChallanDt = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'ChallanDt');
            var Inv_No = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Inv_No');
            var Inv_Amt = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Inv_Amt');
            var Inv_Dt = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Inv_Dt');
            var GateEntryNo = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'GateEntryNo');
            var GateEntryDt = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'GateEntryDt');
            var PartyChallanNO = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PartyChallanNO');

            var PartyChallanDate = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'PartyChallanDate');
            var Billable = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Billable');
            var Remarks = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Remarks');

            var Discount = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Discount');
            var Round_Off = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Round_Off');

            $('#LblChallanNo').text(ChallanNo);
            $('#LblChallanDate').text(ChallanDt);
            $('#TxtInvNO').val(Inv_No);
            $('#TxtInvDate').val(Inv_Dt);

            $('#TxtGateEntryNo').val(GateEntryNo);
            $('#TxtGateEntryDate').val(GateEntryDt);
            $('#TxtPartyChallanNo').val(PartyChallanNO);
            $('#TxtPartyChallanDate').val(PartyChallanDate);
            //     $('#DDLTaxInvoice').val(Billable).find('option:selected');
            $('#TxtRoundOff').val(Round_Off);
            $('#TxtDiscount').val(Discount);
            $('#TxtRemark').val(Remarks);

            break;

        }
    }


}
function PrintCrystalReport(ChallanNo) {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdSampleBuyerOrder").getDataIDs();
    var Arrindex = 0;
    var AllSelIds = "";

    for (var j = 0; j < idDetails.length; j++) {
        var Inv_No = $("#GrdSampleBuyerOrder").jqGrid('getCell', idDetails[j], 'Inv_No');
        var CheckedValue = $('#chk' + idDetails[j]).is(':checked');

        if (CheckedValue) {
            if (AllSelIds.indexOf(Inv_No) <= -1)
                AllSelIds += Inv_No + ",";
        }
    }
    if (ChallanNo == "") {
        if (AllSelIds == "") {
            alert('Please select at least one Record to Print !');
            return;
        }
    }

    var url = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&InvNo=" + AllSelIds + "&MatType=F&Compcode=" + $("#HCompcode").val() + "&ReportName=SAMPLE_RECEIVE&RepType=1";
    window.open(url, 'popup_windkowissueippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}
function RoundNumber(number, precision) {

    // return Math.round(parseFloat((number * Math.pow(10, precision)).toFixed(2))) / Math.pow(10, precision);

    var RetVal = 0;
    $.ajax(
    {
        type: "GET",
        url: URL + "/RoundNumber",
        contentType: "application/json; charset=utf-8",
        data: { number: JSON.stringify(number), precision: JSON.stringify(precision) },
        dataType: "json",
        async: false,
        success: function (response) {
            RetVal = response.d;
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }

    });

    return parseFloat(RetVal);
}

function BindDate() {
    $("#DDlChallanDate").find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindChallanDate",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $("#DDlChallanDate").append($("<option></option>").attr("value", this.DDate).text(this.DDate));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}