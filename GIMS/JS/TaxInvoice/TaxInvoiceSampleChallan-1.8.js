var URL = "TaxInvoiceSampleChallan.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var GCurrStyle = "";
var GRow = "";
$(document).ready(function () {

    BindGSTChallanHead();

    /// Bill To  *******************
    $("#_ddlBillTo").change(function () {
        $("#_txtBillTo").val('-Select-');
        $("#_txtBillTo").val($(this).find('option:selected').text());
    });

    $("#_txtBillTo").bind("keyup", function (e) {
        var searchValue = $(this).val();
        // setTimeout(function () {
        // if (searchValue != $('#_txtBillTo').val() || $("#_txtBillTo").val() == '') {
        BindBillToShippTo('_ddlBillTo', '_txtBillTo', 1, '', '');
        ExpandDropdown("#_ddlBillTo", "#_txtBillTo", '');
        //  }
        //}, 300);
    });

    $("#_txtBillTo").bind("click", function (e) {
        ExpandDropdown("#_ddlBillTo", "#_txtBillTo", '');
    });
    /// Ship To  *******************

    $("#_ddlShipTo").change(function () {
        $("#_txtShipTo").val('-Select-');
        $("#_txtShipTo").val($(this).find('option:selected').text());
    });

    $("#_txtShipTo").bind("keyup", function (e) {
        var searchValue = $(this).val();
        setTimeout(function () {
            //if (searchValue != $('#_txtShipTo').val() || $("#_txtShipTo").val() == '') {
            BindBillToShippTo('_ddlShipTo', '_txtShipTo', 1, '', '');
            ExpandDropdown("#_ddlShipTo", "#_txtShipTo", '');
            // }
        }, 300);
    });

    $("#_txtShipTo").bind("click", function (e) {
        ExpandDropdown("#_ddlShipTo", "#_txtShipTo", '');
    });

    /// Party *******************
    $("#_ddlParty").change(function () {
        $("#_txtParty").val('-Select-');
        $("#_txtParty").val($(this).find('option:selected').text());
    });

    $("#_txtParty").bind("keyup", function (e) {
        var searchValue = $(this).val();
        //  setTimeout(function () {
        // if (searchValue != $('#_txtBillTo').val() || $("#_txtBillTo").val() == '') {
        BindAccParty('_ddlParty', '_txtParty', 1, '', '');
        ExpandDropdown("#_ddlParty", "#_txtParty", '');
        //  }
        // }, 300);
    });

    $("#_txtParty").bind("click", function (e) {
        ExpandDropdown("#_ddlParty", "#_txtParty", '');
    });

    /// ExpenseHead *******************
    $("#_ddlExpenseHead").change(function () {
        //$("#_txtExpenseHead").val('-Select-');
        //$("#_txtExpenseHead").val($(this).find('option:selected').text());
    });

    $("#_txtExpenseHead").bind("keyup", function (e) {
        var searchValue = $(this).val();
        //  setTimeout(function () {
        // if (searchValue != $('#_txtBillTo').val() || $("#_txtBillTo").val() == '') {
        BindAccParty('_ddlExpenseHead', '_txtExpenseHead', 2, '', '');
        ExpandDropdown("#_ddlExpenseHead", "#_txtExpenseHead", '');
        //  }

        // }, 300);
    });

    $("#_txtExpenseHead").bind("click", function (e) {
        ExpandDropdown("#_ddlExpenseHead", "#_txtExpenseHead", '');
    });
    $('#txtTaxInvdt').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtTodate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtTaxInvoiceDt').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtDateOfSupply').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");


    $("#DDLChallanType").change(function () {
        if ($("#DDLChallanType").find("option:selected").val() == "1" || $("#DDLChallanType").find("option:selected").val() == "10"
             || $("#DDLChallanType").find("option:selected").val() == "12" || $("#DDLChallanType").find("option:selected").val() == "14"
            || $("#DDLChallanType").find("option:selected").val() == "16" || $("#DDLChallanType").find("option:selected").val() == "18")
            $('.DateClass').hide();
        else
            $('.DateClass').show();
        BindGrid('');
    });

    $("#ddlGSTPer").change(function () {
        var Amt = $("#txtValue").val();
        var GST = $("#ddlGSTPer").find("option:selected").val();
        var AmtGST = parseFloat(Amt) + (parseFloat(Amt) * parseFloat(GST) / 100)
        $("#txtGST_ApproxVal").val(AmtGST.toFixed(2));
    });

    $('#DDLHead').change(function () {
        var Head = $('#DDLHead').find("option:selected").val();
        BindHeadType(Head);
        BindGrid('');
    })
    $("#BtnView").click(function () {
        BindGrid('');
    });

    $("#BtnUpdateTaxInvoiceNo").click(function () {
        var TaxInvNo = $('#txtTaxInvNo').val();
        var TaxInvdt = $('#txtTaxInvdt').val();

        if (TaxInvdt == '') {
            alert("Invoice Date can't be Blank");
            return;
        }

        var HMatType = $('#HMatType').val();

        $.ajax({
            type: "GET",
            url: URL + "/UpdateTaxInvoicedt",
            contentType: "application/json; charset=utf-8",
            data: {
                TaxInvNo: JSON.stringify(TaxInvNo), TaxInvdt: JSON.stringify(TaxInvdt), MatType: JSON.stringify(HMatType)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                alert(response.d);
                BindGrid('');
                $('#DV_UpdateTaxInvoiceDate').dialog('close');
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    })

    $("#BtnEwayBill").click(function () {
        var GridJdata = GetEwayValue();
        if (GridJdata.length == 0) {
            return;
        }
        var Head = $('#DDLHead').find("option:selected").val();
        $.ajax({
            type: "GET",
            url: URL + "/Update_EwayBillNo",
            contentType: "application/json; charset=utf-8",
            data: {
                ChallanNos: JSON.stringify(GridJdata), Head: JSON.stringify(Head)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                BindGrid('');
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    });

    $("#BtnPostVoucher").click(function () {

        var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;
        ChallanNo = "";

        var GridJdata = new Array();
        var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
        if (countCheckedCheckboxes > 0) {
            var count = $("input[name='ChkB']").length;
            for (var i = 1; i <= count; i++) {
                if ($("#Chk" + i).is(':checked')) {
                    $("#txtTaxInvoiceNo").val($('#GrdOrderDetail').jqGrid('getCell', i, 'Tax_Invoice_No'));
                    $("#txtTaxInvoicedt").val($('#GrdOrderDetail').jqGrid('getCell', i, 'Tax_Invoice_dt'));
                    SetVoucherDate($('#GrdOrderDetail').jqGrid('getCell', i, 'Tax_Invoice_dt'));
                    // $("#_txtParty").val($('#GrdOrderDetail').jqGrid('getCell', i, 'CName'));
                }
            }
        }
        else {
            alert("Select Invoice");
            return;
        }
        $("#_txtParty").val('');
        $("#_txtExpenseHead").val("FABRIC");

        BindAccParty('_ddlParty', '_txtParty', 1, 'Select', '');
        BindAccParty('_ddlExpenseHead', '_txtExpenseHead', 2, 'Select', '');
        $("#BtnVoucher").show();
        $("#DV_PostInAccount").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            beforeClose: function () {
                BindGrid('');
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });

    $("#BtnGenerateGRN").click(function () {

        var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;
        ChallanNo = "";
        var GridJdata = new Array();
        var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
        var Arrindex = 0;

        if (countCheckedCheckboxes > 0) {
            var count = $("input[name='ChkB']").length;
            for (var i = 1; i <= count; i++) {
                if ($("#Chk" + i).is(':checked')) {
                    GridJdata[Arrindex] = {
                        ChallanNo: $('#GrdOrderDetail').jqGrid('getCell', i, 'Tax_Invoice_No')
                    }
                    Arrindex += 1;
                }
            }
        }
        else {
            alert("Select Invoice");
            return;
        }

        if (GridJdata.length == 0) {
            return;
        }

        $("#GRNdialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            show: 'blind',
            hide: 'blind',
            buttons: {
                "Confirm": function () {

                    $.ajax({
                        type: "GET",
                        url: URL + "/GenerateGRN",
                        contentType: "application/json; charset=utf-8",
                        data: {
                            ChallanNos: JSON.stringify(GridJdata)
                        },
                        dataType: "json",
                        async: false,
                        success: function (response) {

                            alert("GRNs Created :" + response.d);


                            BindGrid('');
                            $("#GRNdialog").dialog("close");
                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    });
                },
                "Close": function () {
                    $("#GRNdialog").dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });

    $("#BtnUpdate").click(function () {

        var challanType = $("#DDLChallanType").find("option:selected").val();
        if (challanType == "10") {

            var GridJdata = new Array();

            var Arrindex = 0;

            var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;
            var ChallanNo = "";
            if (countCheckedCheckboxes > 0) {
                var count = jQuery("#GrdOrderDetail").getDataIDs();
                for (var i = 0; i < count.length ; i++) {
                    if ($("#Chk" + count[i]).is(':checked')) {
                        GridJdata[Arrindex] = {
                            ChallanNo: $("#Chk" + count[i]).val()
                        }
                        Arrindex += 1;
                    }
                    //ChallanNo += $("#Chk" + count[i]).val() + ",";
                }
            }
            else {
                alert("Select Challan");
                return;
            }

            // alert(GridJdata);
            $("#dialog").empty();
            $("#dialog").append("Do you want to Approve this Challan for JOB work?");
            $("#dialog").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                buttons: {
                    "Confirm": function () {

                        $.ajax({
                            type: "GET",
                            url: URL + "/Unlock_Challan",
                            contentType: "application/json; charset=utf-8",
                            data: {
                                ChallanNos: JSON.stringify(GridJdata)
                            },
                            dataType: "json",
                            async: false,
                            success: function (response) {
                                BindGrid('');
                                $("#dialog").dialog("close");
                            },
                            failure: function (errMsg) {
                                $('#errorMessage').text(errMsg);
                            }
                        });

                    },
                    "Close": function () {
                        $("#dialog").dialog("close");
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        }
        else {
            var GridJdata = GetValue();
            if (GridJdata.length == 0) {
                return;
            }
            $("#dialog").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                buttons: {
                    "Confirm": function () {

                        $.ajax({
                            type: "GET",
                            url: URL + "/Update_ChallanStatus",
                            contentType: "application/json; charset=utf-8",
                            data: {
                                ChallanNos: JSON.stringify(GridJdata)
                            },
                            dataType: "json",
                            async: false,
                            success: function (response) {
                                BindGrid('');
                                $("#dialog").dialog("close");
                            },
                            failure: function (errMsg) {
                                $('#errorMessage').text(errMsg);
                            }
                        });
                    },
                    "Close": function () {
                        $("#dialog").dialog("close");
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        }
    });

    $("#BtnUpdateChallan").click(function () {

        var BillTo = $('#_ddlBillTo option:selected').val();
        var ShipTo = $('#_ddlShipTo option:selected').val();
        if (BillTo == 0) {
            alert("Please select Bill to !");
            return;
        }

        if (ShipTo == 0) {
            alert("Please select Ship to !");
            return;
        }


        var ChallanNo = $('#LblChallanNo').text();
        var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;

        // var ChallanNo = "";

        var GridJdata = new Array();

        var index = 0;

        if (countCheckedCheckboxes > 0) {
            var count = jQuery("#GrdOrderDetail").getDataIDs();
            //var count = $("input[name='ChkB']").length;
            for (var i = 0; i < count.length ; i++) {
                if ($("#Chk" + count[i]).is(':checked')) {
                    ChallanNo += $("#Chk" + count[i]).val() + ",";
                    GridJdata[index] = {
                        "ChallanNo": $("#Chk" + count[i]).val()
                    }
                    index++;
                }
            }
        }
        else {
            alert("Select Challan");
            return;
        }

        var ChallanDt = $('#LblChallanDt').text();

        var Tax_Invoice_No = $('#txtTaxInvoice').val();
        var txtTaxInvoiceDt = $('#txtTaxInvoiceDt').val();

        var ddlGST_Bill_Type = $('#ddlGST_Bill_Type option:selected').val();
        var GST_BillNo = $('#GST_BillNo').val();
        var ApproxValue = $('#txtGST_ApproxVal').val();

        if (GST_BillNo == "" && ddlGST_Bill_Type != 'EWAY BILL') {
            alert("Enter" + "  " + ddlGST_Bill_Type);
            return;
        }

        //if (ApproxValue == "" || ApproxValue == "0") {
        //    alert("Enter Approx");
        //    return;
        //}


        var Compcode = $('#HCompcode').val();

        var LoginName = $('#HLoginName').val();
        var HMatType = $('#HMatType').val();

        var Transportation_mode = $('#txtTransportation_mode').val();
        var Vehicle_No = $('#txtVehicle_No').val();
        var DateOfSupply = $('#txtDateOfSupply').val();
        var PlaceOfSupply = $('#txtPlaceOfSupply').val();

        var HSNCode = $('#txtHSN_Code').val();
        var GSTPER = $('#ddlGSTPer option:selected').val();
        var Rate = "0";// $('#txtRate').val();
        var DriverName = $('#TxtDrivername').val();

        $("#BtnUpdateChallan").hide();

        var chkJW
        if ($("#chkJW").prop("checked") == true)
            chkJW = "1";
        else
            chkJW = "0";

        $.ajax({
            type: "POST",
            url: URL + "/Update_TaxInvoiceNo",
            contentType: "application/json; charset=utf-8",
            data: "{ChallanNo:" + JSON.stringify(GridJdata) + ", ChallanDt:" + JSON.stringify(ChallanDt) + ", txtTaxInvoiceDt:" + JSON.stringify(txtTaxInvoiceDt)
                + ", GST_Bill_Type:" + JSON.stringify(ddlGST_Bill_Type) + ", GST_BillNo:" + JSON.stringify(GST_BillNo) + ", ApproxValue:" + JSON.stringify(ApproxValue)
                + ", Compcode:" + JSON.stringify(Compcode) + ", LoginName:" + JSON.stringify(LoginName) + ", MatType:" + JSON.stringify(HMatType)
                + ", Transportation_mode:" + JSON.stringify(Transportation_mode) + ", Vehicle_No:" + JSON.stringify(Vehicle_No)
                + ", DateOfSupply:" + JSON.stringify(DateOfSupply) + ", PlaceOfSupply:" + JSON.stringify(PlaceOfSupply)
                + ", BillTo:" + JSON.stringify(BillTo) + ", ShipTo:" + JSON.stringify(ShipTo) + ", HSNCode:" + JSON.stringify(HSNCode)
                + ", GSTPER:" + JSON.stringify(GSTPER) + ", Rate:" + JSON.stringify(Rate) + ", DriverName:" + JSON.stringify(DriverName) + ", JobWork:"
                + JSON.stringify(chkJW) + "}",
            dataType: "json",
            //  async: false,
            success: function (response) {

                if (response.d == 'Please Check GST Per/ HSN CODE')
                    alert(response.d);
                else {
                    BindGrid('');
                    print(response.d, Compcode, HMatType);
                    $('#DV_TaxInvoice').dialog('close');
                    $("#BtnUpdateChallan").hide();
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    });

    $("#BtnVoucher").click(function () {

        $("#BtnVoucher").hide();

        var _ddlParty = $('#_ddlParty option:selected').val();
        var _ddlExpenseHead = $('#_ddlExpenseHead option:selected').val();
        if (_ddlParty == 0) {
            alert("Please select Party !");
            return;
        }

        if (_ddlExpenseHead == 0) {
            alert("Please select Expense Head !");
            return;
        }
        var txtVoucherDate = $('#txtVoucherDate').val();

        if (txtVoucherDate == '') {
            alert("Enter Voucher Date");
            return;
        }

        var ddlVoucherType = $('#ddlVoucherType option:selected').val();
        var DDLChallanType = $('#DDLChallanType option:selected').val();
        var Tax_Invoice_No = $('#txtTaxInvoiceNo').val();
        var txtTaxInvoiceDt = $('#txtTaxInvoicedt').val();


        var LoginName = $('#HLoginName').val();

        $.ajax({
            type: "GET",
            url: URL + "/Voucher_Fabric_Purchase",
            contentType: "application/json; charset=utf-8",
            data: {
                VoucherType: JSON.stringify(ddlVoucherType), Tax_Invoice_No: JSON.stringify(Tax_Invoice_No), txtTaxInvoiceDt: JSON.stringify(txtTaxInvoiceDt)
                , txtVoucherDate: JSON.stringify(txtVoucherDate), LoginName: JSON.stringify(LoginName), Party: JSON.stringify(_ddlParty)
                , ExpenseHead: JSON.stringify(_ddlExpenseHead), ChallanType: JSON.stringify(DDLChallanType)
            },
            dataType: "json",
            async: false,
            success: function (response) {

                if (response.d == 'Please Check GST Per/ HSN CODE')
                    alert(response.d);
                else {
                    alert(response.d);
                    BindGrid('');
                    $('#DV_PostInAccount').dialog('close');
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    });

    $("#txtTaxInvoiceDt").change(function () {

        var Compcode = $("#HCompcode").val();

        var chkJW
        if ($("#chkJW").prop("checked") == true)
            chkJW = "1";
        else
            chkJW = "0";

        var Tax_Invoice_Dt = $('#txtTaxInvoiceDt').val();

        $.ajax({
            type: "GET",
            url: URL + "/GenerateTaxInvoice",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode), Jobwork: JSON.stringify(chkJW), taxInvoiceDate: JSON.stringify(Tax_Invoice_Dt) },
            dataType: "json",
            async: false,
            success: function (response) {
                var DD = response.d;
                $('#txtTaxInvoice').val(DD.split('*')[0]);
                //  $('#txtTaxInvoiceDt').val(DD.split('*')[1]);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

    });

});

function GetEwayValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = idDetails[j];
        alert(CurrRow);

        var Status = $("#ddlStatus-" + CurrRow + "").find("Option:selected").text();

        if ($("#Chk" + CurrRow).is(':checked')) {
            GridJdata[Arrindex] = {
                ChallanNo: $("#ddlStatus-" + CurrRow + "").find("Option:selected").val(),
                Status: Status,
                EwayBillNo: $("#txt_EwayBillNo-" + CurrRow).val()
            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}

function GetValue() {
    debugger;
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var Status = $("#ddlStatus-" + CurrRow + "").find("Option:selected").text();

        if (Status == "No") {
            GridJdata[Arrindex] = {
                ChallanNo: $("#ddlStatus-" + CurrRow + "").find("Option:selected").val(),
                Compcode: $('#GrdOrderDetail').jqGrid('getCell', CurrRow, 'Compcode'),
                MatType: $('#GrdOrderDetail').jqGrid('getCell', CurrRow, 'MatType')
            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}

function BindCommonDropDown(DDLCtr, TxtCtrl, Bindtype, Dependval, SelValue) {

    var FilterValue = ($("#" + TxtCtrl).val() == '-Select-' ? "" : $("#" + TxtCtrl).val());

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCommonDownControl",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(Bindtype), FilterValue: JSON.stringify(FilterValue), Dependval: JSON.stringify(Dependval) },
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {

            $('#' + DDLCtr).find('option').remove();
            if (SelValue == '')
                $('#' + DDLCtr).append($("<option selected='selected' ></option>").attr("value", "0").text("-Select-"));

            $.each(response.d, function () {
                if (SelValue == this.DataId)
                    $('#' + DDLCtr).append($("<option selected='selected' title='" + this.Title + "'></option>").attr("value", this.DataId).text(this.DataValue));
                else
                    $('#' + DDLCtr).append($("<option title='" + this.Title + "'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

$(document).click(function (e) {
    $("#Clone1").remove();
});

function ExpandDropdown(DDlCtrl, TxtCtrl, FunType) {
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
            width: "auto",
            'min-width': "200px",
            // width: $target.outerWidth() + 50,
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            // BindAtChange(FunType);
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

function BindAccParty(DDLCtr, TxtCtrl, Bindtype, Dependval) {

    var FilterText = ($("#" + TxtCtrl).val() == '-Select-' ? "" : $("#" + TxtCtrl).val());
    var DDate = $("#txtTaxInvoicedt").val();
    var TaxInvoiceNo = $("#txtTaxInvoiceNo").val();

    var PartyType = $('#DDLChallanType').find("option:selected").val();
    var cnt = 1;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindAccParty",
        contentType: "application/json; charset=utf-8",
        data: {
            FilterText: JSON.stringify(FilterText), DDate: JSON.stringify(DDate), Type: JSON.stringify(Bindtype),
            TaxInvoice_No: JSON.stringify(TaxInvoiceNo), PartyType: JSON.stringify(PartyType)
        },
        dataType: "json",
        async: false,
        success: function (response) {

            $('#' + DDLCtr).find('option').remove();

            //$('#' + DDLCtr).append($("<option selected='selected'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                if (Dependval != "" && cnt == 1) {
                    $('#' + DDLCtr).append($("<option title='" + this.PartyName + "' selected='selected'></option>></option>").attr("value", this.Id).text(this.PartyName));
                    $("#" + TxtCtrl).val(this.PartyName);
                    cnt = 2;
                }
                else
                    $('#' + DDLCtr).append($("<option title='" + this.PartyName + "'></option>").attr("value", this.Id).text(this.PartyName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindBillToShippTo(DDLCtr, TxtCtrl, Bindtype, Dependval) {

    // $('#ddlBillTo').find('option').remove();
    //  $('#ddlShipTo').find('option').remove();

    var FilterText = ($("#" + TxtCtrl).val() == '-Select-' ? "" : $("#" + TxtCtrl).val());

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBillToShippTo",
        contentType: "application/json; charset=utf-8",
        data: { FilterText: JSON.stringify(FilterText) },
        dataType: "json",
        async: false,
        success: function (response) {

            $('#' + DDLCtr).find('option').remove();
            $('#' + DDLCtr).append($("<option selected='selected'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#' + DDLCtr).append($("<option title='" + this.PartyName + "'></option>").attr("value", this.Id).text(this.PartyName));
            });

            //$.each(response.d, function () {
            //    $('#ddlBillTo').append($("<option></option>").attr("value", this.Id).text(this.PartyName));
            //    $('#ddlShipTo').append($("<option></option>").attr("value", this.Id).text(this.PartyName));
            //});
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function print(ChallanNo, Compcode, HMatType) {
    var page = "/Reports/TaxInvoicePrint.aspx?ChallanNo=" + ChallanNo + "&CompCode=" + Compcode + "&MatType=" + HMatType + "";
    window.open(page, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

}

function printChallan(ChallanNo, Compcode, HMatType) {
    var page = "";
    //if (HMatType == "F")
    //    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=F&Compcode=" + Compcode + "&ReportName=Fabric&Option=0";
    //    //page = "/Reports/IssueChallan.aspx?ChallanNo=" + ChallanNo + "&MatType=F&Compcode=" + Compcode + "";
    //else if (HMatType == "A")
    //    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=A&Compcode=" + Compcode + "&ReportName=Accessory&Option=0";
    //else if (HMatType == "P")
    //    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&MatType=P&Compcode=" + Compcode + "&ReportName=Production&Option=0";

    page = "/Reports/PrintReport.aspx?ChallanNo=" + ChallanNo + "&Compcode=" + Compcode + "&ReportName=SAMPLE";
    window.open(page, 'popup_windkow322ippedDetaiChallan', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')
}

function OnLoadCallEditMethod(compcode, LoginName, type, ViewRights) {

    $("#HViewRights").val(ViewRights);

    $('#DDLChallanType').find('option').remove();

    $("#DDLHead").hide();

    $("#lblHead").text("Tax Invoice");
    if (ViewRights == "1") {
        $("#DDLChallanType").append('<option value="20" >Pending Tax Invoice</option>');
        $("#DDLChallanType").append('<option value="21" selected="selected" >Generated Tax Invoice</option>');
    }
    else {
        $("#DDLChallanType").append('<option value="20" selected="selected" >Pending Tax Invoice</option>');
        $("#DDLChallanType").append('<option value="21" >Generated Tax Invoice</option>');
    }
    // $("#DDLChallanType").append('<option value="3">Cancelled Tax Invoice</option');


    // BindHeadType(6);
    //$("#lblHead").text("E-Way Bill Approval");



    if ($("#DDLChallanType").find("option:selected").val() == "20" || $("#DDLChallanType").find("option:selected").val() == "10"
        || $("#DDLChallanType").find("option:selected").val() == "12")
        $('.DateClass').hide();
    else
        $('.DateClass').show();


    $("#HLoginName").val(LoginName);
    BindCompany(LoginName);
    BindGrid('');
}

function BindCompany(LoginName) {

    var i = 0;
    $('#DDLCompany').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCompany",
        contentType: "application/json; charset=utf-8",
        data: { UserName: JSON.stringify(LoginName) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                if (i == 0)
                    $('#DDLCompany').append($("<option></option>").attr("value", this.Id).text(this.CompanyName)).attr("selected", "selected");
                else
                    $('#DDLCompany').append($("<option></option>").attr("value", this.Id).text(this.CompanyName));

                i = i + 1

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGSTChallanHead() {

    $('#ddlGST_Bill_Type').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGST_ChallanType",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#ddlGST_Bill_Type').append($("<option></option>").attr("value", this.Id).text(this.Challan_Type));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function checkBox(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;

    var challanType = $("#DDLChallanType").find("option:selected").val();

    if (challanType != 10) {
        //var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;
        var idDetails = jQuery("#GrdOrderDetail").getDataIDs();

        var count = 0, exchangeRate = 0;;
        for (var i = 0; i < idDetails.length; i++) {
            var rowid = idDetails[i];

            if ($("#Chk" + rowid).is(':checked') == true) {
                if (count == 0)
                    exchangeRate = $("#txt_ExchangeRate-" + rowid).val();
                count = 1;
                if ($("#txt_ExchangeRate-" + rowid).val() == "" || $("#txt_ExchangeRate-" + rowid).val() == "0") {
                    $("#txt_ExchangeRate-" + rowid).val(exchangeRate);
                    OnCalcRate(rowid);
                }
            }

        }
    }


    //var idDetails = jQuery("#BindGridPallaOrder").getDataIDs();
    //for (var j = 0; j < idDetails.length; j++) {

    //    var CurrRow = j + 1;
    //    if (ctrl.checked == true) {
    //        $('#ckb' + CurrRow).prop('checked', true);
    //    }
    //    else {
    //        $('#ckb' + CurrRow).prop('checked', false);
    //    }
    //    if (ctrl.checked == true)
    //        CheckValueCalclulate(CurrRow);
    //    else
    //        CheckValueCalclulate(CurrRow);
    //}
}

function BindGrid(Universalsearch) {

    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtTodate').val();
    var Selbuyer = $("#TxtUniversalSearch").val();
    var ChallanType = $("#DDLChallanType option:selected").val();
    var Company = $("#DDLCompany option:selected").val();

    TaxInv = "";
    Premises = "";
    Party = "";
    Rcount = 0;

    var chkJW
    if ($("#chkJW").prop("checked") == true)
        chkJW = "1";
    else
        chkJW = "0";

    $('#GrdOrderDetail').jqGrid('GridUnload')
    $("#GrdOrderDetail").jqGrid({
        url: URL + "/BindTaxInvoice",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Universalsearch: Universalsearch, FromDate: FromDate, ToDate: ToDate, Company: Company
            , ChallanType: ChallanType, JW: chkJW
        },

        colNames: ['', 'Premises', 'Challan Type', 'Buyer', 'Party', 'Process', '', 'Challan No', 'Challan Date', 'FOB'
            , '<input id="chkExchangeRate" type="checkbox" value="1" onclick="checkBox(event,this)" />ExchangeRate', 'Rate', 'Qty', 'GST per'
            , 'Creation DTTM', 'Approved Date', 'Approved By', '', 'Tax Invoice No', 'Tax Invoice dt'
            , 'GRN No', 'TC/Voucher', 'Prepared By', '', '', '', '', '', '', 'E-Way BillNo', '', '', ''],
        colModel: [
                    { name: 'Chk', index: 'Chk', align: 'left', width: 15, search: false, formatter: CheckBoxRow },
                    { name: 'Premises', index: 'Premises', align: 'left', width: 30, search: true },
                    { name: 'ChallanType', index: 'ChallanType', align: 'left', width: 45, search: true },
                    { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 60, search: true },
                    { name: 'Party', index: 'Party', align: 'left', width: 100, search: true },
                    { name: 'JobCaption', index: 'JobCaption', align: 'left', width: 70, search: true },
                    { name: 'jobberBtn', index: 'jobberBtn', align: 'center', width: 10, search: false, formatter: ChallanProcess, hidden: true },
                    { name: 'ChallanNo', index: 'ChallanNo', align: 'left', width: 70, search: false, formatter: ChallFrr },
                    { name: 'Challandt', index: 'Challandt', align: 'left', width: 40, search: false },

                    { name: 'FOB', index: 'FOB', align: 'right', width: 30, search: false, formatter: FOB },
                    { name: 'ExchangeRate', index: 'ExchangeRate', align: 'right', width: 30, search: false, formatter: ExchangeRate },

                    { name: 'Rate', index: 'Rate', align: 'right', width: 30, search: false, formatter: Rate },
                    { name: 'Qty', index: 'Qty', align: 'right', width: 30, search: false },
                    { name: 'GST_per', index: 'GST_per', align: 'right', width: 30, search: false, formatter: GST_per },

                    { name: 'Entry_dt', index: 'Entry_dt', align: 'left', width: 63, search: false, hidden: true },
                    { name: 'UnLockdate', index: 'UnLockdate', align: 'left', width: 43, search: false },
                    { name: 'UnLockUser', index: 'UnLockUser', align: 'left', width: 43, search: false },
                    { name: 'TaxStatus', index: 'TaxStatus', align: 'left', width: 40, search: false, formatter: TaxStatus, hidden: true },
                    { name: 'Tax_Invoice_No', index: 'Tax_Invoice_No', align: 'left', width: 50, search: true },
                    { name: 'Tax_Invoice_dt', index: 'Tax_Invoice_dt', align: 'left', width: 50, search: false },
                    { name: 'Grn_no', index: 'Grn_no', align: 'left', width: 50, search: false },
                    { name: 'TC', index: 'TC', align: 'left', width: 50, search: false },
                    { name: 'TaxInvoice_User', index: 'TaxInvoice_User', align: 'left', width: 60, search: false },
                    { name: 'GST_BillNo', index: 'GST_BillNo', align: 'left', width: 40, search: false, hidden: true },
                    { name: 'ImgID', index: 'ImgID', align: 'left', search: false, width: 30, formatter: image },
                    { name: 'Compcode', index: 'Compcode', align: 'left', search: false, hidden: true },
                    { name: 'MatType', index: 'MatType', align: 'left', search: false, hidden: true },
                    { name: 'CName', index: 'CName', align: 'left', search: false, hidden: true },
                    { name: 'MaterialRequireFor', index: 'MaterialRequireFor', align: 'left', search: false, hidden: true },
                    { name: 'EwayBillNo', index: 'EwayBillNo', align: 'left', width: 40, search: false, formatter: EwayBillNo },
                    { name: 'Require', index: 'Require', align: 'left', search: false, hidden: true },
                    { name: 'GroupID', index: 'GroupID', align: 'left', search: false, hidden: true },
                    { name: 'SampleID', index: 'SampleID', align: 'left', search: false, hidden: true }
        ],
        pager: '#GrdOrderDetailpaging',
        height: 380,
        width: 1000,
        rowNum: 2000,
        rowList: [2000, 4000, 6000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
        autowidtha: false,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            var challanType = $("#DDLChallanType").find("option:selected").val();
            $("#BtnUpdate").hide();
            $("#BtnGenerateGRN").hide();
            $("#BtnPostVoucher").hide();

            $("#GrdOrderDetail").jqGrid('hideCol', ["TaxStatus", "ImgID", "Grn_no", "TC", "GST_BillNo", "ChallanType"
                , "UnLockdate", "UnLockUser", "BuyerName", "JobCaption", "Entry_dt", "EwayBillNo", "jobberBtn"]);

            $("#tdHeader").attr('width', '200px');

            if (challanType == "20") {
                $("#GrdOrderDetail").jqGrid('showCol', ["ImgID"]);
                $("#GrdOrderDetail").jqGrid('hideCol', ["Tax_Invoice_No", "Tax_Invoice_dt"]);
                $("#BtnUpdate").show();
                $("#tdHeader").attr('width', '100px');
            }
            else if (challanType == "21") {
                $("#GrdOrderDetail").jqGrid('showCol', ["GST_BillNo", "ChallanType", "ImgID", "Tax_Invoice_No", "Tax_Invoice_dt"]);
                $("#GrdOrderDetail").jqGrid('hideCol', ["Chk", "Rate", "Qty", "GST_per"]);
                $("#tdHeader").attr('width', '100px');
            }
            else if (challanType == "3") {
                $("#GrdOrderDetail").jqGrid('showCol', ["GST_BillNo", "ChallanType"]);
                $("#GrdOrderDetail").jqGrid('hideCol', ["Chk"]);
                $("#tdHeader").attr('width', '100px');
            }
            else if (challanType == "7") {
                $("#BtnPostVoucher").show();
                $("#GrdOrderDetail").jqGrid('showCol', ["Grn_no"]);
            }
            else if (challanType == "8") {
                $("#BtnPostVoucher").show();
                $("#GrdOrderDetail").jqGrid('showCol', ["TC"]);
                $("#GrdOrderDetail").jqGrid('hideCol', ["Chk"]);
            }
            else if (challanType == "9") {
                $("#BtnPostVoucher").show();
                $("#GrdOrderDetail").jqGrid('showCol', ["TC"]);
            }
            else if (challanType == "6") {
                $("#GrdOrderDetail").jqGrid('showCol', ["Grn_no", "TC"]);
                $("#GrdOrderDetail").jqGrid('hideCol', ["Chk"]);
            }
            else if (challanType == "4") {
                $("#BtnGenerateGRN").show();
            }
            else if (challanType == "10") {
                $("#GrdOrderDetail").jqGrid('showCol', ["BuyerName", "JobCaption", "Entry_dt", "jobberBtn"]);
                $("#GrdOrderDetail").jqGrid('hideCol', ["Tax_Invoice_No", "Tax_Invoice_dt"]);
                $("#BtnUpdate").show();
            }
            else if (challanType == "11") {
                $("#GrdOrderDetail").jqGrid('hideCol', ["Tax_Invoice_No", "Tax_Invoice_dt", "TaxInvoice_User"]);
                $("#GrdOrderDetail").jqGrid('showCol', ["UnLockdate", "UnLockUser", "BuyerName", "JobCaption", "Entry_dt", "jobberBtn"]);
            }
            else if (challanType == "12" || challanType == "13"
                ) {
                $("#GrdOrderDetail").jqGrid('hideCol', ["Tax_Invoice_No", "Tax_Invoice_dt", "TaxInvoice_User"]);
                $("#GrdOrderDetail").jqGrid('showCol', ["BuyerName", "JobCaption", "Entry_dt", "EwayBillNo", "TaxStatus"]);
            }
            else if (challanType == "14" || challanType == "15" || challanType == "16"
                            || challanType == "17" || challanType == "18" || challanType == "19"
                            ) {
                $("#GrdOrderDetail").jqGrid('hideCol', ["Tax_Invoice_No", "Tax_Invoice_dt", "TaxInvoice_User", "BuyerName"]);
                $("#GrdOrderDetail").jqGrid('showCol', ["JobCaption", "Entry_dt", "EwayBillNo", "TaxStatus"]);
            }
            $("#GrdOrderDetail").jqGrid('setGridWidth', 1000);

            if ($("#HViewRights").val() == "1") {
                $("#BtnUpdate").hide();
                $("#BtnGenerateGRN").hide();
                $("#BtnPostVoucher").hide();
                $("#BtnEwayBill").hide();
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

        },

    });
    jQuery("#GrdOrderDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

}

function image(cellvalue, options, rowObject) {
    if (rowObject.Tax_Invoice_No == "") {
        if ($("#HViewRights").val() == "0")
            return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="GetChallanDetail(\'' + rowObject.Compcode + '\',\'' + rowObject.ChallanNo + '\',\'' + rowObject.MatType + '\')">Generate</a> ';
        else
            return '';
    }
    else {
        var str = '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="print(\'' + rowObject.Tax_Invoice_No + '\',\'' + rowObject.Compcode + '\',\'' + rowObject.MatType + '\')">Print</a>';
        str += '  <a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="Edit(\'' + rowObject.Tax_Invoice_No + '\',\'' + rowObject.Compcode + '\',\'' + rowObject.MatType + '\',\'' + rowObject.Tax_Invoice_dt + '\')">Edit</a>';

        return str;
    }
}

function Edit(ChallanNo, Compcode, HMatType, Tax_Invoice_dt) {

    $("#HMatType").val(HMatType);
    $("#txtTaxInvNo").val(ChallanNo);
    $("#txtTaxInvdt").val(Tax_Invoice_dt);

    $("#DV_UpdateTaxInvoiceDate").dialog({
        width: 300,
        height: 200,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        title: 'Tax Invoice edit'

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

    $('#DV_UpdateTaxInvoiceDate').dialog('open');

}


function ChallanProcess(cellvalue, options, rowObject) {

    var Ctrl = '';
    if (rowObject.MaterialRequireFor != '') {
        Ctrl = '<label id="lblToBePrint-' + options.rowId + '" style="display:none;" >' + rowObject.MaterialRequireFor + '</label> ';
        Ctrl += '<img src="/images/AddImange.jpg"  style="width:20px;height:20px" onClick="OpenJobberToBePrint(\'' + options.rowId + '\')" />  '
    }
    return Ctrl;

}

function OpenJobberToBePrint(Rowid) {

    $("#lbl_JobberToBePrint").text($("#lblToBePrint-" + Rowid).text());

    $("#DV_JobberToBePrint").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        width: 350,
        height: 80,
        show: 'blind',
        hide: 'blind',
        beforeClose: function () {
            // $("#" + Ctrl).val($("#txtRemark").val());
        }
    });

}
function ChallFrr(cellvalue, options, rowObject) {
    var Ctrl = '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="printChallan(\'' + rowObject.ChallanNo + '\',\'' + rowObject.Compcode + '\',\'' + rowObject.MatType + '\')">' + rowObject.ChallanNo + '</a>';
    return Ctrl;
}

var TaxInv = "";
var Premises = "";
var ChallanType = "";
var Party = "";
var Rcount = 0;

function CheckBoxRow(cellvalue, options, rowObject) {

    var ClassName = "ChkClass";

    var challanType = $("#DDLChallanType").find("option:selected").val();

    //if (challanType == "7" || challanType == "9") {
    //    if (TaxInv != rowObject.Tax_Invoice_No) {
    //        TaxInv = rowObject.Tax_Invoice_No;
    //        Rcount++;
    //    }
    //}
    //else {
    //    if (Premises != rowObject.Premises || ChallanType != rowObject.ChallanType || Party != rowObject.Party) {
    //        Premises = rowObject.Premises;
    //        ChallanType = rowObject.ChallanType;
    //        Party = rowObject.Party;
    //        Rcount++;
    //    }
    //}

    ClassName = "ChkClass" + rowObject.GroupID;
    var str = '<input id="Chk' + options.rowId + '"  type="checkbox" value="' + rowObject.ChallanNo + '" name="ChkB" class="' + ClassName
        + '" onChange="ChangeCheckBOX(\'' + ClassName + '\',\'' + options.rowId + '\')"  />';
    return str;
    //return '<a href="javascript:void(0);" id="lnkChallan' + options.rowId + '" onClick="printChallan(\'' + rowObject.ChallanNo + '\',\'' + rowObject.Compcode + '\',\'' + rowObject.MatType + '\')">' + rowObject.ChallanNo + '</a>';
}

function ChangeCheckBOX(Name, rowid) {

    var challanType = $("#DDLChallanType").find("option:selected").val();

    if (challanType != 10) {
        var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;

        //if ($("#Chk" + rowid).is(':checked') == true) {
        var count = $("input[name='ChkB']").length;
        for (var i = 1; i <= count; i++) {
            if (Name == ("ChkClass" + i) && $("#Chk" + rowid).is(':checked') == true) {
                $("." + "ChkClass" + i).prop('checked', true);
                $("." + "ChkClass" + i).prop('disabled', false);
            }
            else {
                $("." + "ChkClass" + i).prop('checked', false);

                if ($("#Chk" + rowid).is(':checked') == true)
                    $("." + "ChkClass" + i).prop('disabled', true);
                else
                    $("." + "ChkClass" + i).prop('disabled', false);

            }
        }
        //}
        //else {
        //    var count = $("input[name='ChkB']").length;
        //    for (var i = 1; (i <= count && countCheckedCheckboxes == 0) ; i++) {
        //        $("." + "ChkClass" + i).prop('disabled', false);
        //        $("." + "ChkClass" + i).prop('checked', false);
        //    }
        //}
    }

}

function EwayBillNo(cellvalue, options, rowObject) {
    var txt_EwayBillNo = '<input id="txt_EwayBillNo-' + options.rowId + '" Style="width:64px" onblur=OnStatusChange(' + options.rowId + ') type="text" value="' + rowObject.EwayBillNo + '" /> ';

    return txt_EwayBillNo;
}

function FOB(cellvalue, options, rowObject) {
    var str = '<input id="txt_FOB-' + options.rowId + '" Style="width:40px;text-align:right;" onblur=OnCalcRate(' + options.rowId + ') type="text" value="' + rowObject.FOB + '" /> ';
    return str;
}

function ExchangeRate(cellvalue, options, rowObject) {
    var str = '<input id="txt_ExchangeRate-' + options.rowId + '" Style="width:40px;text-align:right;" onblur=OnCalcRate(' + options.rowId + ') type="text" value="' + rowObject.ExchangeRate + '" /> ';
    return str;
}

function Rate(cellvalue, options, rowObject) {
    var str = '<input id="txt_Rate-' + options.rowId + '" Style="width:40px;text-align:right;" disabled="disabled" type="text" value="' + rowObject.Rate + '" /> ';
    return str;
}

function OnCalcRate(rowId) {
    var FOB = $("#txt_FOB-" + rowId).val() == "" ? "0" : $("#txt_FOB-" + rowId).val();
    var ExchangeRate = $("#txt_ExchangeRate-" + rowId).val() == "" ? "0" : $("#txt_ExchangeRate-" + rowId).val();

    var amt = (parseFloat(FOB) * parseFloat(ExchangeRate)).toFixed(2);
    $("#txt_Rate-" + rowId).val(amt);

    if (amt > 1000) {
        $("#ddlGST_per-" + rowId).val(12).find("option:selected");
    }

}

function GST_per(cellvalue, options, rowObject) {

    var TaxStatus = '<select id="ddlGST_per-' + options.rowId + '" style="width:50px;text-align:right;">';

    if (rowObject.GST_per == "0")
        TaxStatus += '<option value="0" selected="selected">0</option> ';
    else
        TaxStatus += '<option value="0">0</option> ';

    if (rowObject.GST_per == "5")
        TaxStatus += '<option value="5" selected="selected">5</option> ';
    else
        TaxStatus += '<option value="5">5</option> ';

    if (rowObject.GST_per == "12")
        TaxStatus += '<option value="12" selected="selected">12</option> ';
    else
        TaxStatus += '<option value="12">12</option> ';

    if (rowObject.GST_per == "18")
        TaxStatus += '<option value="18" selected="selected">18</option> ';
    else
        TaxStatus += '<option value="18">18</option> ';

    if (rowObject.GST_per == "28")
        TaxStatus += '<option value="28" selected="selected">28</option> ';
    else
        TaxStatus += '<option value="28">28</option> ';
    TaxStatus += '</select>';

    return TaxStatus;
}

function TaxStatus(cellvalue, options, rowObject) {
    var disable = "";
    var challanType = $("#DDLChallanType").find("option:selected").val();

    if ((rowObject.Tax_Invoice_No != "" && challanType != 12 && challanType != 14 && challanType != 16 && challanType != 18) || rowObject.Require == "1")
        disable = "disabled='disabled'";

    if (challanType == 12 || challanType == 14 && challanType == 16 && challanType == 18)
        disable = 'onchange=OnStatusChange(' + options.rowId + ')';

    var TaxStatus = '<select id="ddlStatus-' + options.rowId + '" ' + disable + ' style="width:65px">';
    TaxStatus += '<option value="' + rowObject.ChallanNo + '" selected="selected">Yes</option> ';
    TaxStatus += '<option value="' + rowObject.ChallanNo + '">No</option> ';
    TaxStatus += '</select>';

    return TaxStatus;
}

function OnStatusChange(rowID) {
    var status = $('#ddlStatus-' + rowID).find("option:selected").text();
    var EwayBillNo = $('#txt_EwayBillNo-' + rowID).val();
    if (EwayBillNo != "" || status == "No") {
        $("#Chk" + rowID).prop("checked", true);
    }
    else
        $("#Chk" + rowID).prop("checked", false);
}

function DeleteImag(CurrStyle, CurrRow) {
    var r = confirm("Do you want to delete image !");
    if (r == true) {
        $.ajax({
            type: "GET",
            url: URL + "/DeleteStyle",
            contentType: "application/json; charset=utf-8",
            data: { StyleID: JSON.stringify(CurrStyle) },
            dataType: "json",
            async: false,
            success: function (response) {
                alert(response.d);
                $("#lnk" + CurrRow).text('Prit');
                $("#lnk" + CurrRow).attr('onClick', 'UploadImag(' + CurrStyle + ',' + CurrRow + ')');
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    } else {

    }

}

function GetChallanDetail(Compcode, ChallanNo, MatType) {
    $('#txtGST_ApproxVal').val('');
    $('#txtValue').val('');

    var countCheckedCheckboxes = $("input[name='ChkB']").filter(':checked').length;

    ChallanNo = "";
    var rcd = 0;
    var GridJdata = new Array();
    var CountBlankFOB = 0, CountBlankExchangeRate = 0;
    if (countCheckedCheckboxes > 0) {
        var count = jQuery("#GrdOrderDetail").getDataIDs();
        //var count = $("input[name='ChkB']").length;
        for (var i = 0; i < count.length ; i++) {
            if ($("#Chk" + count[i]).is(':checked')) {
                ChallanNo += $("#Chk" + count[i]).val() + ",";

                var FOB = $("#txt_FOB-" + count[i]).val() == "" ? "0" : $("#txt_FOB-" + count[i]).val();
                var ExchangeRate = $("#txt_ExchangeRate-" + count[i]).val() == "" ? "0" : $("#txt_ExchangeRate-" + count[i]).val();
                if (FOB == 0) {
                    CountBlankFOB = 1;
                }
                if (ExchangeRate == 0) {
                    CountBlankExchangeRate = 1;
                }

                GridJdata[rcd] = {
                    "ChallanNo": $("#Chk" + count[i]).val(),
                    "FOB": FOB,
                    "ExchangeRate": ExchangeRate,
                    "GST_per": $("#ddlGST_per-" + count[i]).find("option:selected").val(),
                    "GST_per": $("#ddlGST_per-" + count[i]).find("option:selected").val(),
                    "SampleID": $('#GrdOrderDetail').jqGrid('getCell', count[i], 'SampleID')
                }
                rcd++;
            }
        }
    }
    else {
        alert("Select Challan");
        return;
    }

    if (CountBlankFOB == 1) {
        alert("Enter FOB");
        return;
    }
    if (CountBlankExchangeRate == 1) {
        alert("Enter Exchange Rate");
        return;
    }

    $("#HCompcode").val(Compcode);
    $("#BtnUpdateChallan").show();
    if (MatType != 'P' && MatType != 'S') {
        $("#TrAproxGST").hide();
        $("#TdAproxHSN1").hide();
        $("#TdAproxHSN2").hide();
        $("#TdAproxHSN3").hide();
    }
    else {
        $("#TrAproxGST").show();
        $("#TdAproxHSN1").show();
        $("#TdAproxHSN2").show();
        $("#TdAproxHSN3").show();
    }

    $("#_txtBillTo").val('-Select-');
    $("#_txtShipTo").val('-Select-');

    BindBillToShippTo('_ddlBillTo', '_txtBillTo', 1, '', '');
    BindBillToShippTo('_ddlShipTo', '_txtShipTo', 1, '', '');

    $("#DV_TaxInvoice").dialog({
        width: 700,
        height: 350,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        title: 'Tax Invoice'

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

    $('#DV_TaxInvoice').dialog('open');

    var chkJW
    if ($("#chkJW").prop("checked") == true)
        chkJW = "1";
    else
        chkJW = "0";

    $.ajax({
        type: "POST",
        url: URL + "/GetChallanDetail",
        contentType: "application/json; charset=utf-8",
        data: "{Compcode:" + JSON.stringify(Compcode) +
           ",ChallanNo:" + JSON.stringify(GridJdata) +
           ",MatType:" + JSON.stringify(MatType) +
           ",Jobwork:" + JSON.stringify(chkJW) +
           "}",
        dataType: "json",
        async: false,
        success: function (response) {

            $.each(response.d, function () {
                $('#LblChallanNo').text(ChallanNo);
                $('#LblChallanDt').text(this.ChallanDt);
                $('#LblParty').text(this.Party);
                $('#txtTaxInvoice').val(this.Tax_Invoice_No);
                $('#GST_BillNo').val(this.GST_BillNo);
                $('#txtValue').val(this.ApproxValue);
                $('#HMatType').val(this.MatType);

                TaxInvoiceDt(Compcode, ChallanNo, this.Tax_Invoice_No, this.MatType);

                $('#txtTaxInvoiceDt').val(this.Tax_Invoice_Dt);

                var required = this.GST_Bill_Type;
                $('#ddlGST_Bill_Type option').map(function () {
                    if ($(this).text() == required) return this;
                }).attr('selected', 'selected');

            });

            $("#lnk" + CurrRow).text('Print');
            $("#lnk" + CurrRow).attr('onClick', 'GetChallanDetail(' + Compcode + ',' + ChallanNo + ',' + MatType + ')');

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}

function TaxInvoiceDt(Compcode, ChallanNo, TaxInvoicNo, MatType) {

    $('#txtTaxInvoiceDt').datepicker('destroy');
    $.ajax({
        type: "POST",
        url: URL + "/CheckInvoiceDate",
        contentType: "application/json; charset=utf-8",
        data: "{Compcode:" + JSON.stringify(Compcode) + ",ChallanNo:" + JSON.stringify(ChallanNo) + ",TaxInvoicNo:"
            + JSON.stringify(TaxInvoicNo) + ",MatType:" + JSON.stringify(MatType) + "}",
        dataType: "json",
        async: false,
        success: function (response) {
            toDate(response.d);

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function toDate(selector) {

    var from;
    if (selector.indexOf('-') == -1)
        from = selector.split(" ");
    else
        from = selector.split("-");


    var mestexto = from[1];
    switch (mestexto) {
        case "Jan": mesnumero = "01";
            break;

        case "Feb": mesnumero = "02";
            break;

        case "Mar": mesnumero = "03";
            break;

        case "Apr": mesnumero = "04";
            break;

        case "May": mesnumero = "05";
            break;

        case "Jun": mesnumero = "06";
            break;

        case "Jul": mesnumero = "07";
            break;

        case "Aug": mesnumero = "08";
            break;

        case "Sep": mesnumero = "09";
            break;

        case "Oct": mesnumero = "10";
            break;

        case "Nov": mesnumero = "11";
            break;

        case "Dec": mesnumero = "12";
            break;

        default: break;

    }

    var Year = from[2];
    var Mnth = mesnumero - 1;
    var day = from[0];

    $('#txtTaxInvoiceDt').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: new Date(Year, Mnth, day),
        beforeShowDay: function (date) {
            var day = date.getDay();
            return [day != 0, ''];
        }
    });

}

function SetVoucherDate(selector) {
    $('#txtVoucherDate').datepicker('destroy');

    var from;
    if (selector.indexOf('-') == -1)
        from = selector.split(" ");
    else
        from = selector.split("-");

    var mestexto = from[1];
    switch (mestexto) {
        case "Jan": mesnumero = "01";
            break;

        case "Feb": mesnumero = "02";
            break;

        case "Mar": mesnumero = "03";
            break;

        case "Apr": mesnumero = "04";
            break;

        case "May": mesnumero = "05";
            break;

        case "Jun": mesnumero = "06";
            break;

        case "Jul": mesnumero = "07";
            break;

        case "Aug": mesnumero = "08";
            break;

        case "Sep": mesnumero = "09";
            break;

        case "Oct": mesnumero = "10";
            break;

        case "Nov": mesnumero = "11";
            break;

        case "Dic": mesnumero = "12";
            break;

        default: break;

    }

    var Year = from[2];
    var Mnth = mesnumero - 1;
    var day = from[0];

    $('#txtVoucherDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: new Date(Year, Mnth, day),
    });

}

function SaveImage(FileArr, CurrStyle) {

    $.ajax({
        url: "UploadDocument/Handler.ashx?Style=" + CurrStyle + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: FileArr,
        success: function (result) {
            //jQuery("#nanoGallery2").nanoGallery("destroy");
            //BindDatatable();
            // window.open("Sketch/OrderSketch.aspx", "_Self");
            $("#lnk" + GRow).text('Delete');
            $("#lnk" + GRow).attr('onClick', 'DeleteImag(' + CurrStyle + ',' + GRow + ')');
            GCurrStyle = "";
            GRow = "";
        },
        error: function (err) {
            alert(err.statusText);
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

