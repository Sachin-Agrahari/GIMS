var URL = "Default.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
//async: false
$(document).ready(function () {

    // setTimeout($.unblockUI, 500);
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
        // $("form :input").attr("disabled", "disabled");
    });

    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
        // $("form :input").attr("disabled", false);txtOrderDate
    });
    $('#ddlBOMPremises').attr("disabled", true);
    hideBud();

    $("#SplitStyle1").hide();
    $("input:text").focus(function () { $(this).select(); });

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '');
    if (number == 0)
        return;

    $('#txtCurrencyConvRate').blur(function () {
        var ConvRate = $('#txtCurrencyConvRate').val();
        if (ConvRate != "")
            $('#txtCostingConvRate').val(ConvRate);
    });
    $('#txtCostingConvRate').blur(function () {
        var ConvRate = $('#txtCostingConvRate').val();
        if (ConvRate != "")
            $('#ConvRate').val(ConvRate);
    });

    $('input:radio[name=rdOrderType]').change(function () {
        if (this.value == '0') {
            $("#List3").attr('style', 'display: none');
            $("#List6").attr('style', 'display: none');
        }
        else if (this.value == '1') {
            $("#List3").attr('style', 'display: normal');
            $("#List6").attr('style', 'display: normal');
        }
    });

    $('input:radio[name=rblOrerPrice]').change(function () {
        if (this.value == '0') {
            $("#txtRateConfirm_date").hide();
            $("#spRConfirmDate").hide();
        }
        else if (this.value == '1') {
            $("#txtRateConfirm_date").show();
            $("#spRConfirmDate").show();
        }
    });

    $("#ddlManufacturingUnit").change(function () {
        var ddlManufacturingUnit = $("#ddlManufacturingUnit").find("option:selected").attr("title");
        $("#ddlPremises").val(ddlManufacturingUnit).attr("selected", "selected");
    })

    $("#ddlPremises").change(function () {
        var ProdCompCode = $("#ddlPremises").find("option:selected").val();

        $.ajax(
            {
                type: "GET",
                url: URL + "/GetPerMinCost",
                contentType: "application/json; charset=utf-8",
                data: { Compcode: JSON.stringify(ProdCompCode) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $("#HPerMinCost").val(response.d);
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

    })

    $("#ddlSamplingMerchandiser").change(function () {
        var SamplingMerchandiser = $("#ddlSamplingMerchandiser").find("option:selected").val();
        $("#ddlPDForTA").val(SamplingMerchandiser).attr("selected", "selected");
    })

    $("#ddlBuyer").change(function () {
        BindBrand($(this).val());
        BindDivision($(this).val());

        // BindStyle($(this).val());
        //  Bind_MaiStyleNoGroup("DDLMainstyle" + 1);

        BindStyleGroup('', '','');
        CheckMaxBuyerOrderPrice($(this).val());
        Bind_Fabric(0);
        Bind_ProductionMerchandiser(0, $(this).val());
        Bind_SamplingMerchandiser(0, $(this).val());

    });

    $("#ddlGarmentDes").change(function () {
        CheckMaxBuyerOrderPrice($("#ddlBuyer").find("option:selected").val());
    });

    //$("#ddlFabric").change(function () {
    //    Bind_Quality($(this).val());
    //});

    $("#dv_Fabric").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                Bind_Quality(item.value);
            }
        }
    });

    $("#btnChangeStyle").click(function () {

        var keyNumber = $("#lblkeyNumber").text();
        var pageURL = "/RequestForms/ChangeStyleInKeyNo.aspx?KeyNumber=" + keyNumber;
        var $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + pageURL + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: true,
                modal: true,
                height: 200,
                width: "500px",
                title: "Style change request"
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    });

    //$('#ddlPrint').change(function () {
    //    $("#TxtPrint").val($(this).find('option:selected').text());
    //});

    $("#txtStantSMV").change(function () {

        var PerMinCost = $("#HPerMinCost").val();
        var CSMV = $("#HSMV").val();

        if (CSMV == "0") {
            var CSMV = $("#txtStantSMV").val();
            $("#lblbudSMVHead").text(PerMinCost + '*' + CSMV);
        }

        Svalue = CSMV * PerMinCost;

        $("label[name='LblMinSewRate']").text(Svalue);
    })

    $("#txtDeliveryDate").change(function () {
        GetPCDDays();
    });

    $("#ddlQuality").change(function () {
        var Fabric = $("#dv_Fabric").jqxComboBox('getSelectedItem').value;
        Bind_Width(Fabric, $(this).val());
    });
    //  $("#DDLStyle").change(function () {
    // Bind_Width($("#ddlBuyer").val(), $(this).val());
    // Bind_MaiStyleNo($("#ddlBuyer").val(), $(this).val());
    // Bind_MaiKeyNo($(this).val());
    // });

    jQuery.extend(jQuery.expr[':'], {
        focusable: function (el, index, selector) {
            return $(el).is('a, button, :input, [tabindex]');
        }
    });

    $(document).on('keypress', 'input,select', function (e) {
        if (e.which == 13) {
            e.preventDefault();
            // Get all focusable elements on the page
            var $canfocus = $(':focusable');
            var index = $canfocus.index(document.activeElement) + 1;
            if (index >= $canfocus.length) index = 0;
            $canfocus.eq(index).focus();
        }
    });



    $("#btn_Save").click(function () {
        callSave(1);
    });

    $("#btn_Cancel").click(function () {

        var KeyNo = $('#lblkeyNumber').text();
        $.ajax(
            {
                type: "GET",
                url: URL + "/CancelStyle",
                contentType: "application/json; charset=utf-8",
                data: { Key_Number: JSON.stringify(KeyNo) },
                dataType: "json",
                async: false,
                success: function (response) {
                    if (response.d != "") {
                        alert(response.d);
                        $("#btn_Save").hide();
                    }
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

    });

    //for (var i = 1; i < 5; i++) {
    //    $('#TxtSetQty' + i).hide();
    //}

    $('#ddlConsumptionUOM').change(function () {
        Bind_PurchasesUnit($('#ddlConsumptionUOM').find("option:selected").val(), "");
    });
    $('#txtEmail_Payment').blur(function () {
        if ($(this).val() != '')
            emailValidator($(this), $(this).val());
    });
    $('#txtEmail_Merchant').blur(function () {
        if ($(this).val() != '')
            emailValidator($(this), $(this).val());
    });
    $('#txtPhone_Payment').blur(function () {
        if ($(this).val() != '')
            PhoneNoValidate($(this), $(this).val());
    });
    $('#txtPhone_Merchant').blur(function () {
        if ($(this).val() != '')
            PhoneNoValidate($(this), $(this).val());
    });

    $("#btn_Search").click(function () {

        url = "../../Search/BuyerOrder_ConsolidateManage.aspx";
        $(location).attr("href", url);
    });
    $("#btn_Reset").click(function () {
        var FinancialId = $("#LblFiId").text();

        url = "../../Entry/Main/Default.aspx?FinId=" + FinancialId + "";
        $(location).attr("href", url);
    });
    $("#AOrderBreakup").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '');
        if (number == 0)
            return;

        OpenOrderBreakupDialog();
    });
    $("#ASizeBreakup").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '');
        if (number == 0)
            return;

        OpenSizeBreakupDialog();

    });
    //$("#btn_Preview").click(function () {
    //    var Check = CheckSession();
    //    var number = Check.replace(/[^0-9]/g, '');
    //    if (number == 0)
    //        return;

    //    var KeyNo = $('#lblkeyNumber').text();
    //    window.open("../../Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + KeyNo + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    //    return false;
    //});


    $("#dialog").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        //  width: 400,
        open: function (event, ui) {
            $(".ui-dialog-titlebar-close", ui.dialog | ui).hide();
        },
        buttons: {
            "Confirm": function () {
                CreateNewStyle();
            },
            "Close": function () {
                var SelStyleTxt = $("#dialog").data('newstyle');
                SelStyleTxt.value = '';
                var CCId = $("#dialog").data('CurrentId');

                $("#dv_Style" + CCId).jqxComboBox('val', CCId);

                ////$("#txtStyle" + CCId).val('');
                ////ExpandDropdown("#DDLstyle" + CCId, "#txtStyle" + CCId, 'Style');

                //var $target = $("#DDLstyle" + CCId);
                //var $clone = $target.clone().removeAttr('id');
                //$clone.val($target.val()).css({
                //    overflow: "auto",
                //    position: 'absolute',
                //    'z-index': 999,
                //    left: $target.offset().left,
                //    top: $target.offset().top + $target.outerHeight(),
                //    width: $target.outerWidth()
                //}).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
                //    var Selvalue = $clone.find('option:selected').val();
                //    var SelText = $clone.find('option:selected').text();

                //    $("#DDLstyle" + CCId).find("option[value='" + Selvalue + "']").attr("selected", "selected");
                //    $("#txtStyle" + CCId).val(SelText);

                //}).on('click blur', function () {
                //    $(this).remove();
                //});
                //$('body').append($clone);
                //$clone.focus();
                $(this).dialog("close");
            }
        }
    });

    $("#TdProduction").hide();
    $("#TdAccessory").hide();
    $("#TdOther").hide();
    $("#txt_Production").focus(function () {
        $("#TdAccessory").hide();
        $("#TdOther").hide();
        $("#TdProduction").show();
    });
    $("#txt_Accessory").focus(function () {
        $("#TdProduction").hide();
        $("#TdOther").hide();
        $("#TdAccessory").show();

    });
    $("#txt_Others").focus(function () {
        $("#TdProduction").hide();
        $("#TdAccessory").hide();
        $("#TdOther").show();

    });
    $("#txt_Fabric").focus(function () {
        $("#TdProduction").hide();
        $("#TdAccessory").hide();
        $("#TdOther").hide();

    });

    $("#ddlPurchaseType").change(function () {
        if ($("#ddlPurchaseType").val() == 1) {
            $("#pnl_Imported").css("visibility", 'visible');
            $("#pnl_Imported2").css("visibility", 'visible');
        }
        else {

            $("#pnl_Imported").css("visibility", 'hidden');
            $("#pnl_Imported2").css("visibility", 'hidden');
        }
    });

    $("#LblBtn_total").click(function () {
        OpenBudgeting(5);
    });
    $("#List7").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '');
        if (number == 0)
            return;
        OpenPopup(1);
    });

    $("#List8").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '');
        if (number == 0)
            return;
        OpenPopup(2);
    });

    //var rowCount = $('#addedRows tr').length;
    //if ($("#lblkeyNumber").text() == "") {
    //    for (var row = 1; row < rowCount; row++) {
    //        $("#OrdBreakup" + row).hide();
    //        $("#SizePriceBreak" + row).hide();
    //        //StyleIds.push($("#txtStyle" + row));
    //    }
    //}

    $("#txtOrderProce").blur(function () {

        if ($(this).val() > 500) {
            alert("Can`t be enter more than 500");
            $(this).val(0);
        }

        if (parseFloat($("#LblMaxOrderPrice").text()) <= 0)
            return;

        if (parseFloat($(this).val()) > parseFloat($("#LblMaxOrderPrice").text())) {
            alert("Maximum Order Price of Existing Orders is " + parseFloat($("#LblMaxOrderPrice").text()));
        }

    });

    $("#ddlCurrency").change(function () {
        BindCurencyData($(this).val());
    });
    $("#TxtFabric").bind("click", function (e) {
        ExpandDropdown("#ddlFabric", "#TxtFabric", 'Fabric');
    });
    $("#TxtFabric").bind("keyup", function (e) {
        Bind_Fabric(0);
        ExpandDropdown("#ddlFabric", "#TxtFabric", 'Fabric');
    });
    $("#TxtPrint").bind("click", function (e) {
        ExpandDropdown("#ddlPrint", "#TxtPrint", '');
    });
    $("#TxtPrint").bind("keyup", function (e) {
        Bind_Print();
        ExpandDropdown("#ddlPrint", "#TxtPrint", '');
    });

    $("#TxtColour").bind("click", function (e) {
        ExpandDropdown("#ddlColour", "#TxtColour", '');
    });
    $("#TxtColour").bind("keyup", function (e) {
        Bind_Colour();
        ExpandDropdown("#ddlColour", "#TxtColour", '');
    });
    $('#ddlColour').change(function () {
        $("#TxtColour").val($(this).find('option:selected').text());
    });
    $("#BtnViewBudReport").click(function () {
        OpenBudgetingReport();
    });

    $("#ddlSegments").change(function () {
        if ($(this).find('option:selected').val() == 'Home Furnishing') {
            var Text = "Accessory";
            $("input[name='rblLadiesGirlsKidsMens']").filter("[value='" + Text + "']").attr("checked", "checked");

            $('.RbLadies').hide();

            $('.RbGirls').hide();
            $('.RbKids').hide();
            $('.RbMens').hide();
            $('.RbAccessory').show();
            $('.RbGarments').show();
            $('.RbHF').show();

        }
        else {
            var Text = "Ladies";
            $("input[name='rblLadiesGirlsKidsMens']").filter("[value='" + Text + "']").attr("checked", "checked");

            $('.RbLadies').show();
            $('.RbGirls').show();
            $('.RbKids').show();
            $('.RbMens').show();
            $('.RbAccessory').hide();
            $('.RbGarments').hide();
            $('.RbHF').hide();
        }
    });

    $("#ddlCatForPCDCal").change(function () {
        GetPCDDays();

        var CatForPCDCal = $("#ddlCatForPCDCal").find("option:selected").val();
        if (CatForPCDCal == "1") {
            $(".trApproxStitches").show();
        }
        else
            $(".trApproxStitches").hide();

    });

    //$(".TxtStyle").bind('click', function () {
    //    var TxtStyle = $(this).attr('id');
    //    var DDLStyle = $(this).next('select').attr('id');
    //    var Styletext = $("#" + TxtStyle).val();
    //    var Buyer = $("#ddlBuyer").find('option:selected').val();
    //    if (Buyer == 0)
    //        return;
    //    ExpandDropdown("#" + DDLStyle, "#" + TxtStyle, 'Style');

    //});
    //$(".TxtStyle").bind('keyup', function () {
    //    var TxtStyle = $(this).attr('id');
    //    var DDLStyle = $(this).next('select').attr('id');
    //    var Styletext = $("#" + TxtStyle).val();
    //    var Buyer = $("#ddlBuyer").find('option:selected').val();
    //    if (Buyer == 0)
    //        return;


    //    BindStyleGroup(Styletext, DDLStyle);
    //    ExpandDropdown("#" + DDLStyle, "#" + TxtStyle, 'Style');

    //});
    //$(".TxtStyle").bind('blur', function () {

    //    var TxtStyle = $(this).attr('id');
    //    var TxtNo = TxtStyle.toString().substring(8, TxtStyle.length);
    //    var Buyer = $("#ddlBuyer").find('option:selected').val();
    //    if (Buyer == 0)
    //        return;

    //    setTimeout(function () {
    //        //  ChecknewStyle($("#" + TxtStyle), TxtNo);

    //    }, 150);

    //});


});

function PreviewReport(Type) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '');
    if (number == 0)
        return;

    var KeyNo = $('#lblkeyNumber').text();
    if (Type == 0)
        window.open("../../Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + KeyNo + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    else
        window.open("/Reports/PrintReport.aspx?KeyNo=" + KeyNo + "&ReportName=BuyerOrder&Option=0&PrintCopy=0", "SummaryWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    return false;
}

function callSave(saveType) {
    FunCheckSession();

   
    var ddlWashProcess = $("#ddlWashProcess").find("option:selected").val();
    if (ddlWashProcess == "" || ddlWashProcess == "0") {
        alert("Select wash Process");
        return false;
    }

    var rblOrerPrice = $("input[name='rblOrerPrice']:checked").val();
    if (rblOrerPrice == "1" && $("#txtRateConfirm_date").val() == "") {
        alert("Enter Rate To Be Confirm Date");
        return false;
    }

    if (CheckDuplicatestyle() == false)
        return;

    if ($("#txtOrderProce").val() == "" || $("#txtOrderProce").val() == "0") {
        alert("Order Price must be greater than 0.");
        $("#txtOrderProce").focus();
        return false;
    }

    var ddlDivision = $("#ddlDivision").find("option:selected").val();
    if (ddlDivision == "" || ddlDivision == "0") {
        alert("Select Divison");
        return false;
    }

    var cnt = 7;
    if ($("#lblkeyNumber").text() == "")
        cnt = 5;

    //var PackingType = $("#ddlPackingType").find("option:selected").val();
    //if (PackingType == "" ) {
    //    alert("Select Packing Type");
    //    return false;
    //}


    var rdOrderType = $("input[name='rdOrderType']:checked").val();
    for (var j = 2; j <= cnt; j++) {
        var CheckValid = validate(j, rdOrderType);
        if (CheckValid == false)
            return;
    }

    if ($("#lblkeyNumber").text() != "") {

        var FabricCost = $("#txt_Fabric").val() == "" ? "0" : $("#txt_Fabric").val();
        var AccessoryCost = $("#txt_Accessory").val() == "" ? "0" : $("#txt_Accessory").val();
        var ProductionCost = $("#txt_Production").val() == "" ? "0" : $("#txt_Production").val();
        var OthersCost = $("#txt_Others").val() == "" ? "0" : $("#txt_Others").val();

        var txtCurrencyConvRate = $("#txtCurrencyConvRate").val();
        var txtOrderProce = $("#txtOrderProce").val();

        var MinRate = $("label[name='LblMinSewRate']").text();
        var txtSewRate = $("input[name='txtSewRate']").val();

        if (parseFloat(MinRate) > parseFloat(txtSewRate) && rdOrderType == 1) {
            alert("Sewing Rate Can't be less than " + MinRate);
            return;
        }

        var FOB = parseFloat((parseFloat(txtOrderProce) * parseFloat(txtCurrencyConvRate)).toFixed(3))
        var BUD = parseFloat((parseFloat(FabricCost) + parseFloat(AccessoryCost) + parseFloat(ProductionCost) + parseFloat(OthersCost)).toFixed(3))
        //&& $("#ddlSegments").find("option:selected").val() == "Knitted"

        if (FOB < BUD) {
            alert("Total Budgeting Cost Exceeding FOB " + (parseFloat(txtOrderProce).toFixed(3) * parseFloat(txtCurrencyConvRate).toFixed(3)));
            //   return;
        }

        var txtEmbCost = $("#txtEmbCost").val();

        if (((parseFloat(txtOrderProce) * parseFloat(txtCurrencyConvRate)) * 50 / 100) < parseFloat(txtEmbCost)) {
            alert("Embroidery Cost not be Exceeding 50% of FOB. ");
            return;
        }
    }


    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var txtOrderDate = $("#txtOrderDate").val();
    var txtPCd = $("#txtPCd").val();
    var txtDeliveryDate = $("#txtDeliveryDate").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckDeliveryDate",
            contentType: "application/json; charset=utf-8",
            data: { OrderDt: JSON.stringify(txtOrderDate), PCDDt: JSON.stringify(txtPCd), DeliveryDt: JSON.stringify(txtDeliveryDate) },
            dataType: "json",
            async: false,
            success: function (response) {
                if (response.d != "") {
                    alert(response.d);
                    return;
                }
                else {
                    if ($("#lblkeyNumber").text() != '')
                        $('#LblMessage').text('Are you sure to Update ?');
                    else
                        $('#LblMessage').text('Are you sure to save ?');

                    $("#DVConfirmation").dialog({
                        autoOpen: true,
                        modal: true,
                        draggable: false,
                        resizable: false,
                        position: ['center', 'center'],
                        show: 'blind',
                        hide: 'blind',
                        buttons: {
                            "Confirm": function () {
                                SaveRecord();
                                $(this).dialog("close");
                            },
                            "Close": function () {
                                $(this).dialog("close");
                            }
                        }
                    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function OnLoadCallEditMethod(keyNumber, FinId, Qty, LoginUserName, LoginCompname, LoginCompCode, BOMPer, OrderPer, SizePer, ShippedStatusPer
    , AutoOpenStyleID, AutoOpenStyle_Type, Fabric_Cordinator, Acc_Cordinator, PerMinCost, CSMV, ProjectFlag) {

    $("#btn_Cancel").hide();

    $("#jqxBudReport").jqxMenu({ width: '70', height: '30px' });
    $("#btn_Preview").jqxMenu({ width: '70', height: '30px' });

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
    hideBud();
    BindSeason(FinId);

    $("#HPerMinCost").val(PerMinCost);
    $("#HSMV").val(CSMV);

    $("#HFabric_Cordinator").val(Fabric_Cordinator);
    $("#HAcc_Cordinator").val(Acc_Cordinator);

    $("#AutoOpenStyleID").val(AutoOpenStyleID);
    $("#AutoOpenStyle_Type").val(AutoOpenStyle_Type);

    $("#HBOMPer").val(BOMPer);
    $("#HOrderBreakupPer").val(OrderPer);
    $("#HSizeBreakupPer").val(SizePer);
    $("#HShippedStatusPer").val(ShippedStatusPer);

    $("#HLoginUserName").val(LoginUserName);
    $("#HLoginCompname").val(LoginCompname);
    $("#HLoginCompCode").val(LoginCompCode);
    $("#HAddEdit").val(keyNumber);

    if (keyNumber != '') {
        $("#LblKeyNoHead").css({ visibility: 'visible' });
        $("#BuyerOrderdet").css({ visibility: 'visible' });
        $("#lblkeyNumber").text(keyNumber);
        $("#HQty").val(Qty);
    }

    BindAllDropDown();
    $("#LblFiId").text(FinId);

    if (ProjectFlag == "0")
        $("#btn_Cancel").show();

    //var duration = 1000;
    //var myIntervalGrid = setInterval(function () {
    //    duration = 100000;
    //    GetBudgeting();
    //    clearInterval(myIntervalGrid);
    //}, duration);

    var duration = 10;
    var myIntervalGrid = setInterval(function () {
        duration = 10;
        GetBudgeting();
        clearInterval(myIntervalGrid);
    }, duration);

    if ($("#lblkeyNumber").text() != '') {

        $('#btn_GroupStyle').val('Group Style');
        $('#trStyle').show();
        $('#UHeader').text("Set Group Style");
        $('#tdStyle').text("Main Style No");
        $('#tdKeyNo').text("Main Key Number");
        $('#btnUpdateMainStyle').val('Update');
        // ShowUpdatePanel();

        BindEditableFields($("#lblkeyNumber").text());

        var ControlstyleAtr = true;
        var rowCount = $('#addedRows tr').length;
        for (var i = 1; i < rowCount; i++) {

            $('#RbtnMainstyle' + i).attr("disabled", ControlstyleAtr);
            // $('#txtStyle' + i).attr("disabled", ControlstyleAtr);
            //$('#DDLstyle' + i).attr("disabled", ControlstyleAtr);
            $("#dv_Style" + i).jqxComboBox({ disabled: ControlstyleAtr });

            $('#DDLstyleType' + i).attr("disabled", ControlstyleAtr);
            $('#TxtQty' + i).attr("disabled", ControlstyleAtr);
            $('#DDLSetType' + i).attr("disabled", ControlstyleAtr);
            $('#TxtSetQty' + i).attr("disabled", ControlstyleAtr);
            $('#OrdBreakup' + i).attr("disabled", ControlstyleAtr);
            //  $('#AddMore' + i).attr("visibility", hidden);
            $("#AddMore").css("visibility", 'hidden');
        }

    }
    else {
        // Bind_Fabric('');
        // Bind_SamplingMerchandiser(0, 0);
        Bind_PDForTA('0');

        Bind_FabricCoordinatorForTA('0');
        // Bind_ProductionMerchandiser('0',0);
        Bind_AccCoordinatorForTA('0');

        $('#btn_GroupStyle').val('Import');
        $('#trStyle').hide();
        $('#UHeader').text("Select Style");
        $('#tdStyle').text("Style");
        $('#tdKeyNo').text("Key Number");
        $('#btnUpdateMainStyle').val('Import');
        //    ShowHide(0); source: sou, selectionMode: "dropDownList"
        $(".selectstyle").jqxComboBox({
            selectedIndex: 0, source: '', displayMember: "StyleNo"
            , valueMember: "Id", dropDownWidth: 270, width: 160, height: 30,
        });

    }

    // $("#HQty").val(Qty);

}

function GetBudgeting() {
    BindGridProd($("#lblkeyNumber").text());
    BindGridAcc($("#lblkeyNumber").text());
    BindGridOther($("#lblkeyNumber").text());
}

function GetStyleBud(MatType) {
    var Key_Number = $("#lblkeyNumber").text();

    // $("#dv_BudStyle").empty();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetBudgetingStylewise",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(Key_Number), MatType: JSON.stringify(MatType) },
            dataType: "json",
            async: false,
            success: function (response) {
                //$("#dv_BudStyle").append(response.d);  

                $.each(response.d, function () {

                    if (this.Style1 != "") {
                        var Style = this.Style1.toString().split('?');
                        $("#lblStyleWise1").attr("title", Style[0]);
                        $("#lblStyleWise1").text(Style[1]);

                        $(".tdStyleWise1").show();
                        if (MatType == "F")
                            $(".tdStyleWiseFabric1").show();
                        else
                            $(".tdStyleWiseAcc1").show();

                        $("#lblStyleWiseFabricBud1").val(Style[2]);
                        $("#lblStyleWiseAccBud1").val(Style[3]);
                        $("#lblStyleWiseProdBud1").val(Style[4]);
                        $("#lblStyleWiseOtherBud1").val(Style[5]);
                        $("#lblStyleWiseTotalBud1").val(parseInt(Style[2]) + parseInt(Style[3]) + parseInt(Style[4]) + parseInt(Style[5]));
                    }
                    if (this.Style2 != "") {
                        var Style = this.Style2.toString().split('?');
                        $("#lblStyleWise2").attr("title", Style[0]);
                        $("#lblStyleWise2").text(Style[1]);
                        $(".tdStyleWise2").show();
                        if (MatType == "F")
                            $(".tdStyleWiseFabric2").show();
                        else
                            $(".tdStyleWiseAcc2").show();
                        $("#lblStyleWiseFabricBud2").val(Style[2]);
                        $("#lblStyleWiseAccBud2").val(Style[3]);
                        $("#lblStyleWiseProdBud2").val(Style[4]);
                        $("#lblStyleWiseOtherBud2").val(Style[5]);
                        $("#lblStyleWiseTotalBud2").val(parseInt(Style[2]) + parseInt(Style[3]) + parseInt(Style[4]) + parseInt(Style[5]));
                    }
                    if (this.Style3 != "") {
                        var Style = this.Style3.toString().split('?');
                        $("#lblStyleWise3").attr("title", Style[0]);
                        $("#lblStyleWise3").text(Style[1]);
                        $(".tdStyleWise3").show();
                        if (MatType == "F")
                            $(".tdStyleWiseFabric3").show();
                        else
                            $(".tdStyleWiseAcc3").show();
                        $("#lblStyleWiseFabricBud3").val(Style[2]);
                        $("#lblStyleWiseAccBud3").val(Style[3]);
                        $("#lblStyleWiseProdBud3").val(Style[4]);
                        $("#lblStyleWiseOtherBud3").val(Style[5]);
                        $("#lblStyleWiseTotalBud3").val(parseInt(Style[2]) + parseInt(Style[3]) + parseInt(Style[4]) + parseInt(Style[5]));
                    }
                    if (this.Style4 != "") {
                        var Style = this.Style4.toString().split('?');
                        $("#lblStyleWise4").attr("title", Style[0]);
                        $("#lblStyleWise4").text(Style[1]);
                        $(".tdStyleWise4").show();
                        if (MatType == "F")
                            $(".tdStyleWiseFabric4").show();
                        else
                            $(".tdStyleWiseAcc4").show();
                        $("#lblStyleWiseFabricBud4").val(Style[2]);
                        $("#lblStyleWiseAccBud4").val(Style[3]);
                        $("#lblStyleWiseProdBud4").val(Style[4]);
                        $("#lblStyleWiseOtherBud4").val(Style[5]);
                        $("#lblStyleWiseTotalBud4").val(parseInt(Style[2]) + parseInt(Style[3]) + parseInt(Style[4]) + parseInt(Style[5]));
                    }
                    if (this.Style5 != "") {
                        var Style = this.Style5.toString().split('?');
                        $("#lblStyleWise5").attr("title", Style[0]);
                        $("#lblStyleWise5").text(Style[1]);
                        $(".tdStyleWise5").show();
                        if (MatType == "F")
                            $(".tdStyleWiseFabric5").show();
                        else
                            $(".tdStyleWiseAcc5").show();
                        $("#lblStyleWiseFabricBud5").val(Style[2]);
                        $("#lblStyleWiseAccBud5").val(Style[3]);
                        $("#lblStyleWiseProdBud5").val(Style[4]);
                        $("#lblStyleWiseOtherBud5").val(Style[5]);
                        $("#lblStyleWiseTotalBud5").val(parseInt(Style[2]) + parseInt(Style[3]) + parseInt(Style[4]) + parseInt(Style[5]));
                    }
                    //  td_id1$('#ddlBuyer').append($("<option></option>").attr("value", this.Id).text(this.Buyer));
                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function hideBud() {
    $(".tdStyleWise1").hide();
    $(".tdStyleWise2").hide();
    $(".tdStyleWise3").hide();
    $(".tdStyleWise4").hide();
    $(".tdStyleWise5").hide();

    $(".tdStyleWiseFabric1").hide();
    $(".tdStyleWiseFabric2").hide();
    $(".tdStyleWiseFabric3").hide();
    $(".tdStyleWiseFabric4").hide();
    $(".tdStyleWiseFabric5").hide();

    $(".tdStyleWiseAcc1").hide();
    $(".tdStyleWiseAcc2").hide();
    $(".tdStyleWiseAcc3").hide();
    $(".tdStyleWiseAcc4").hide();
    $(".tdStyleWiseAcc5").hide();
}
function BindBuyer() {
    $('#ddlBuyer').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBuyer",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlBuyer').append($("<option></option>").attr("value", this.Id).text(this.Buyer));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBrand(BuyerId) {
    $('#ddlBrand').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBrand",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { BuyerId: BuyerId },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {

                    $('#ddlBrand').append($("<option></option>").attr("value", this.Id).text(this.BrandName));
                    if ($("#ddlBrand option").length > 1)
                        $("#SpnBrand").show();
                    else
                        $("#SpnBrand").hide();
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindDivision(Buyer) {
    $('#ddlDivision').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindDivision",
            async: false,
            contentType: "application/json; charset=utf-8",

            data: { BuyerID: Buyer },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlDivision').append($("<option></option>").attr("value", this.Id).text(this.DivisionName));
                });

                if ($("#ddlDivision option").length > 1)
                    $("#SpnDivision").show();
                else
                    $("#SpnDivision").hide();

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindSeason(FinID) {

    $('#ddlSeason').find('option').remove();

    $.ajax({
        type: "GET",
        url: URL + "/BindSeason",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: { FID: FinID },
        dataType: "json",
        success: function (response) {
            $('#ddlSeason').append($("<option></option>").attr("value", 0).text('-Select-'));

            $.each(response.d, function () {
                $('#ddlSeason').append($("<option></option>").attr("value", this.Id).text(this.season));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}

function BindGarmentDes() {

    $('#ddlGarmentDes').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindGarmetsDescription",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlGarmentDes').append($("<option></option>").attr("value", this.Id).text(this.Desc_1));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBOMPremises() {

    $('#ddlBOMPremises').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindBomPremises",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    var keyNumber = $("#lblkeyNumber").text();
                    var LoginCompCode = $("#HLoginCompCode").val();
                    if (keyNumber == "" && LoginCompCode == this.CompCode) {
                        $('#ddlBOMPremises').append($("<option selected='selected'></option>").attr("value", this.CompCode).text(this.PREMISES));
                    }
                    else {

                        $('#ddlBOMPremises').append($("<option></option>").attr("value", this.CompCode).text(this.PREMISES));
                    }
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindStyle(BuyerId) {
    $('#DDLStyle').find('option').remove();
    $.ajax(
        {
            async: false,
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",

            data: { BuyerID: BuyerId },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#DDLStyle').append($("<option></option>").attr("value", this.Id).text(this.StyleNo));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindAGDesc() {


    $('#ddlAgeGroup').find('option').remove();

    $.ajax(
        {
            async: false,
            type: "GET",
            url: URL + "/BindAGDesc",
            contentType: "application/json; charset=utf-8",

            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlAgeGroup').append($("<option></option>").attr("value", this.Id).text(this.AGDescName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindTypeOfGaremnts() {


    $('#ddlTypeOfGaremnts').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindGarmentType",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlTypeOfGaremnts').append($("<option></option>").attr("value", this.Id).text(this.GarmentTypeName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindCatForPCDCal() {


    $('#ddlCatForPCDCal').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindCatForPCDCal",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlCatForPCDCal').append($("<option></option>").attr("value", this.Id).text(this.descriptionName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_Fabric(SelVal) {

    //BindFabricApi("dv_Fabric", {
    //    dropDownWidth: 450, dropDownHeight: 400, width: 218, height: 30
    //     , placeHolder: 'Fabric...', searchMode: 'containsignorecase', autoComplete: true
    //});
    var BuyerID = $("#ddlBuyer").find("option:selected").val();

    ////var FilterText = "";// ($("#TxtFabric").val() == '-Select-' ? "" : $("#TxtFabric").val());
    ////var Key_Number = $("#lblkeyNumber").text();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindFabricDet",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { Buyer: JSON.stringify(BuyerID) },
            dataType: "json",
            success: function (response) {

                //$('#ddlFabric').find('option').remove();
                //$.each(response.d, function () {
                //    if (SelVal == this.Id)
                //        $('#ddlFabric').append($("<option  selected='selected'></option>").attr("value", this.Id).text(this.FabricName));
                //    else
                //        $('#ddlFabric').append($("<option></option>").attr("value", this.Id).text(this.FabricName));
                //});

                var sou = response.d;
                $("#dv_Fabric").jqxComboBox({
                    selectedIndex: 0, source: sou, selectionMode: "dropDownList", displayMember: "FabricName", autoComplete: true
                    , valueMember: "Id", dropDownVerticalAlignment: 'top', dropDownWidth: 450, dropDownHeight: 400, width: 218, height: 30, searchMode: "containsignorecase"
                });

                $("#dv_Fabric input").focus(function () {
                    var dv_Fabric = $("#dv_Fabric").jqxComboBox('getSelectedItem').value;
                    if (dv_Fabric == "0")
                        $("#dv_Fabric input").val("");
                });

                $("#dv_Fabric input").blur(function () {
                    if ($(this).val().trim() == '') {
                        $("#" + Ctrl).jqxComboBox('clearSelection');
                    }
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
function ExpandDropdown(DDlCtrl, TxtCtrl, CurrEventName) {
    //setTimeout(function () {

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

        if (CurrEventName != '') {
            BindOnExpandChange(CurrEventName);
        }
        return false;

    }).on('click blur', function () {
        $target.val($clone.val());
        if (CurrEventName != '') {
            BindOnExpandChange(CurrEventName);
        }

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

    //}, 100);


}
function BindOnExpandChange(CurrEventName) {
    if (CurrEventName == 'Style') {
        setTimeout(function () {
            CheckDuplicatestyle();
        }, 200);

    }
    else if (CurrEventName == "Fabric") {
        var Fabric = $("#dv_Fabric").jqxComboBox('getSelectedItem').value;
        Bind_Quality(Fabric);
    }
}
function Bind_Print(ActiveSearch, IDVal) {

    BindPrintApi("dv_Print", {
        dropDownWidth: 400, SelectedValue: IDVal, dropDownHeight: 400, width: 218, height: 30
        , placeHolder: 'Print ...', searchMode: 'containsignorecase', autoComplete: true
    });

    //var FilterText = "";// ($("#TxtPrint").val() == '-Select-' ? "" : $("#TxtPrint").val());

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindPrint",
    //    contentType: "application/json; charset=utf-8",
    //    data: { FilterText: JSON.stringify(FilterText), ActiveSearch: JSON.stringify(ActiveSearch) },
    //    dataType: "json",
    //    async: true, // Back Space problem load error page when false it
    //    success: function (response) {
    //        var Count = 1;

    //        //$('#ddlPrint').find('option').remove();
    //        //$('#ddlPrint').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
    //        //$.each(response.d, function () {
    //        //    $('#ddlPrint').append($("<option></option>").attr("value", this.Id).text(this.PrintName));
    //        //    //  $('#DVParty').append($("<label><input type='checkbox' id='ChkParty" + Count + "' class='CParty' name='NParty' value=" + this.id + " onchange='ChangeParty()' />&nbsp;&nbsp;" + this.Party + "</label><br id='RBParty'/>"));
    //        //}); , selectionMode: "dropDownList"

    //        var sou = response.d;
    //        $("#dv_Print").jqxComboBox({
    //            selectedIndex: 0, source: sou, displayMember: "PrintName", dropDownVerticalAlignment: 'top', selectionMode: "dropDownList"
    //                , valueMember: "Id", dropDownWidth: 400, dropDownHeight: 400, width: 218, height: 30,
    //        });

    //        $("#dv_Print input").focus(function () {
    //            var dvPrint = $("#dv_Print").jqxComboBox('getSelectedItem').value;
    //            if (dvPrint == "0")
    //                $("#dv_Print input").val("");
    //        });

    //        $("#dv_Print input").keyup(function (event) {
    //            if (event.which == 13) {
    //                var dv_Print = $("#dv_Print input").val();

    //                var items = $("#dv_Print").jqxComboBox('getItems');
    //                var chkPrint = 1;
    //                $.each(items, function () {
    //                    if (this.label.toUpperCase() == dv_Print.toUpperCase()) {
    //                        chkPrint = 0;
    //                    }
    //                })

    //                if (chkPrint) {

    //                    $.ajax({
    //                        type: "GET",
    //                        url: URL + "/BindPrint",
    //                        contentType: "application/json; charset=utf-8",
    //                        data: { FilterText: JSON.stringify(dv_Print), ActiveSearch: JSON.stringify('') },
    //                        dataType: "json",
    //                        async: true,
    //                        success: function (response) {
    //                            if (response.d.length == 0)
    //                                alert("Print Name Not Exist");
    //                            else {
    //                                $.each(response.d, function () {
    //                                    $("#dv_Print").jqxComboBox('addItem', { value: this.Id, label: this.PrintName });
    //                                    $("#dv_Print").jqxComboBox('val', this.Id);
    //                                    $("#dv_Print").jqxComboBox('Close');
    //                                });
    //                            }
    //                        },
    //                        failure: function (errMsg) {
    //                            $('#errorMessage').text(errMsg);
    //                        }
    //                    });
    //                }

    //            }
    //        })

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});

}
function Bind_Colour(ActiveSearch, IDVal) {

    BindColourApi("dv_Colour", {
        dropDownWidth: 400, SelectedValue: IDVal, dropDownHeight: 400, width: 218, height: 30,
        placeHolder: 'Colour ...', searchMode: 'containsignorecase', autoComplete: true
    });

    //////BindColour("#dv_Colour",'','');

    //////$("#dv_Colour input").keypress(function (event) {

    //////    if (event.which == 13 || event.keyCode == 9) {
    //////        $("#dv_Colour").jqxComboBox('selectedIndex', 0);
    //////        $("#dv_Colour").jqxComboBox('close');
    //////    }
    //////})

    ////var FilterText = "";// ($("#TxtColour").val() == '-Select-' ? "" : $("#TxtColour").val());

    ////$.ajax(
    ////{
    ////    type: "GET",
    ////    url: URL + "/BinColour",
    ////    contentType: "application/json; charset=utf-8",
    ////    data: { Search: JSON.stringify(FilterText), ActiveSearch: JSON.stringify(ActiveSearch) },
    ////    dataType: "json",
    ////    async: true, // Back Space problem load error page when false it
    ////    success: function (response) {

    ////        //$('#ddlColour').find('option').remove();
    ////        //var Count = 1;
    ////        //$('#ddlColour').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
    ////        //$.each(response.d, function () {
    ////        //    $('#ddlColour').append($("<option></option>").attr("value", this.Id).text(this.ColourName));
    ////        //    //  $('#DVParty').append($("<label><input type='checkbox' id='ChkParty" + Count + "' class='CParty' name='NParty' value=" + this.id + " onchange='ChangeParty()' />&nbsp;&nbsp;" + this.Party + "</label><br id='RBParty'/>"));
    ////        //});

    ////        var sou = response.d;
    ////        $("#dv_Colour").jqxComboBox({
    ////            selectedIndex: 0, source: sou, selectionMode: "dropDownList", displayMember: "ColourName", dropDownVerticalAlignment: 'top', autoComplete: true
    ////                , valueMember: "Id", dropDownWidth: 400, dropDownHeight: 400, width: 218, height: 30,
    ////        });

    ////        $("#dv_Colour input").focus(function () {
    ////            var dvcolor = $("#dv_Colour").jqxComboBox('getSelectedItem').value;
    ////            if (dvcolor == "0")
    ////                $("#dv_Colour input").val("");
    ////        });

    ////        $("#dv_Colour input").keyup(function (event) {
    ////            if (event.which == 13) {

    ////                var dv_Colour = $("#dv_Colour input").val();
    ////                var items = $("#dv_Colour").jqxComboBox('getItems');
    ////                var chkcolour = 1;
    ////                $.each(items, function () {
    ////                    if (this.label.toUpperCase() == dv_Colour.toUpperCase()) {
    ////                        chkcolour = 0;
    ////                    }
    ////                })

    ////                if (chkcolour) {
    ////                    $.ajax({
    ////                        type: "GET",
    ////                        url: URL + "/BinColour",
    ////                        contentType: "application/json; charset=utf-8",
    ////                        data: { Search: JSON.stringify(dv_Colour), ActiveSearch: JSON.stringify('') },
    ////                        dataType: "json",
    ////                        async: true,
    ////                        success: function (response) {
    ////                            if (response.d.length == 0)
    ////                                alert("Colour Name Not Exist");
    ////                            else {
    ////                                $.each(response.d, function () {
    ////                                    $("#dv_Colour").jqxComboBox('addItem', { value: this.Id, label: this.ColourName });
    ////                                    $("#dv_Colour").jqxComboBox('val', this.Id);
    ////                                    $("#dv_Colour").jqxComboBox('Close');
    ////                                });
    ////                            }
    ////                        },
    ////                        failure: function (errMsg) {
    ////                            $('#errorMessage').text(errMsg);
    ////                        }
    ////                    });
    ////                }
    ////            }
    ////        })

    ////    },
    ////    failure: function (errMsg) {
    ////        $('#errorMessage').text(errMsg);
    ////    }
    ////});

}
function BindColour(ObjectName, ids, IDVal) {

    var Search = "";
    jQuery(ObjectName).jqxComboBox('searchString', '');
    var source = {
        datatype: 'json',
        cache: true,
        datafields: [
            { name: 'ColourName' },
            { name: 'Id' }
        ],
        data: {
            Search: JSON.stringify(Search)
        },
        url: URL + '/BinColour'
    };

    // data adapter
    var dataAdapter = new jQuery.jqx.dataAdapter(source, {
        loadServerData: function (serverdata, source, callback) {

            if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
                Search = jQuery(ObjectName).jqxComboBox('searchString');
            }

            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BinColour",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        Search: JSON.stringify(Search)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        callback({
                            records: response.d
                        });
                    }
                });
        },
        formatData: function (data) {
            if (jQuery(ObjectName).jqxComboBox('searchString') != undefined) {
                str = jQuery(ObjectName).jqxComboBox('searchString');
                return jQuery(ObjectName).jqxComboBox('searchString');
            }
        }
    });

    // comboBox
    jQuery(ObjectName).jqxComboBox({
        width: 218,
        height: 30,
        dropDownWidth: 400,
        source: dataAdapter,
        remoteAutoComplete: true,
        dropDownVerticalAlignment: 'top',
        selectedIndex: 0,
        placeHolder: 'Colour ...',
        displayMember: 'ColourName',
        valueMember: 'Id',
        selectionMode: 'dropDownList',
        renderer: function (index, label, value) {
            var item = dataAdapter.records[index];
            if (item != null) {
                var label = item.ColourName;
                return label;
            }
            return '';
        },
        renderSelectedItem: function (index, item) {
            var item = dataAdapter.records[index];
            if (item != null) {
                var label = item.ColourName;
                return label;
            }
            return '';
        },
        search: function (searchString) {
            dataAdapter.dataBind();
        }
    });
    dataAdapter.dataBind();

    $(ObjectName).jqxComboBox('selectItem', IDVal);
}
function Bind_Quality(FabricId) {

    $('#ddlQuality').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindQuality",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { Fabric: FabricId },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlQuality').append($("<option></option>").attr("value", this.Id).text(this.QUALITYName));
                });

                if ($("#ddlQuality option").length > 1)
                    $('#span_quality').show();
                else
                    $('#span_quality').hide();

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_ColourType() {

    $('#ddlColourType').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BinColour_Type",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlColourType').append($("<option></option>").attr("value", this.Id).text(this.Colour_TypeName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_Width(FabricId, QualityId) {

    $('#ddlWidth').find('option').remove();
    $('#ddlFinWidth').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BinWidth",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { Fabric: FabricId, Quality: QualityId },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlWidth').append($("<option></option>").attr("value", this.Id).text(this.Widthname));
                    $('#ddlFinWidth').append($("<option></option>").attr("value", this.Id).text(this.Widthname));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_ConsuptionUnit() {

    $('#ddlConsumptionUOM').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindConsuptionUnit",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlConsumptionUOM').append($("<option></option>").attr("value", this.Id).text(this.UNITS));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_PurchasesUnit(CUnit, Punit) {

    $('#ddlPurchaseUOM').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPurchaseUnit",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { CUnitID: CUnit },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (Punit == this.Id)
                        $('#ddlPurchaseUOM').append($("<option></option>").attr("value", this.Id).attr("Selected", "Selected").text(this.PUNIT));
                    else
                        $('#ddlPurchaseUOM').append($("<option></option>").attr("value", this.Id).text(this.PUNIT));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function Bind_WashProcess() {

    $('#ddlWashProcess').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindWash_Process",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlWashProcess').append($("<option></option>").attr("value", this.Id).text(this.Process_TypeName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindStyle_Cordinator() {

    $('#ddlStyleCoOrdinator').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle_Cordinator",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlStyleCoOrdinator').append($("<option></option>").attr("value", this.Id).text(this.Process_TypeName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function Bind_Process() {
    $('#ddlProcess').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindProcess_Type",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlProcess').append($("<option></option>").attr("value", this.Id).text(this.Process_TypeName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_PreferredSupplier() {

    $('#ddlPreferredSupplier').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindPrefferedSupplier",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlPreferredSupplier').append($("<option></option>").attr("value", this.Id).text(this.Alias));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_Country() {

    $('#ddlCountry').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindCOUNTRY",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (this.COUNTRYName == "USA")
                        $('#ddlCountry').append($("<option Selected='Selected'></option>").attr("value", this.Id).text(this.COUNTRYName));
                    else
                        $('#ddlCountry').append($("<option></option>").attr("value", this.Id).text(this.COUNTRYName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_Premises() {

    $('#ddlPremises').find('option').remove();

    var HLoginCompCode = $("#HLoginCompCode").val();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindPREMISES",
            contentType: "application/json; charset=utf-8",

            data: {},
            dataType: "json",
            success: function (response) {
               // debugger;
                $.each(response.d, function () {
                    if (HLoginCompCode == this.CompCode)
                        $('#ddlPremises').append($("<option Selected='Selected' ></option>").attr("value", this.CompCode).text(this.PREMISESName));
                    else
                        $('#ddlPremises').append($("<option></option>").attr("value", this.CompCode).text(this.PREMISESName));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_SamplingMerchandiser(PreValue, buyerID) {

    $('#ddlSamplingMerchandiser').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSamplingMerchant",
            contentType: "application/json; charset=utf-8",
            data: { BuyerID: buyerID },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (PreValue == this.Id)
                        $('#ddlSamplingMerchandiser').append($("<option selected='selected' ></option>").attr("value", this.Id).text(this.User));
                    else
                        $('#ddlSamplingMerchandiser').append($("<option></option>").attr("value", this.Id).text(this.User));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_FabricCoordinatorForTA(PreValue) {

    $('#ddlFabricCoordinatorForTA').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindFabricCoordinationForTnA",
            contentType: "application/json; charset=utf-8",

            data: { PreValue: PreValue },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (PreValue == this.Id)
                        $('#ddlFabricCoordinatorForTA').append($("<option selected='selected' ></option>").attr("value", this.Id).text(this.User));
                    else
                        $('#ddlFabricCoordinatorForTA').append($("<option></option>").attr("value", this.Id).text(this.User));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_AccCoordinatorForTA(PreValue) {

    $('#ddlAccessoryCoordinatorForTA').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindAccCoordinationForTnA",
            contentType: "application/json; charset=utf-8",

            data: { PreValue: PreValue },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (PreValue == this.Id)
                        $('#ddlAccessoryCoordinatorForTA').append($("<option selected='selected' ></option>").attr("value", this.Id).text(this.User));
                    else
                        $('#ddlAccessoryCoordinatorForTA').append($("<option></option>").attr("value", this.Id).text(this.User));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_ProductionMerchandiser(PreValue, buyerID) {

    $('#ddlProductionMerchandiser').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindProductionMerchandiser",
            contentType: "application/json; charset=utf-8",

            data: { BuyerID: buyerID },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (PreValue == this.Id)
                        $('#ddlProductionMerchandiser').append($("<option selected='selected' ></option>").attr("value", this.Id).text(this.User));
                    else
                        $('#ddlProductionMerchandiser').append($("<option></option>").attr("value", this.Id).text(this.User));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_PDForTA(PreValue) {

    $('#ddlPDForTA').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindPDForTnA",
            contentType: "application/json; charset=utf-8",

            data: { PreValue: PreValue },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (PreValue == this.Id)
                        $('#ddlPDForTA').append($("<option selected='selected' ></option>").attr("value", this.Id).text(this.User));
                    else
                        $('#ddlPDForTA').append($("<option></option>").attr("value", this.Id).text(this.User));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_ManufacturingUnit(PreValue) {

    $('#ddlManufacturingUnit').find('option').remove();
    var LoginCompname = $("#HLoginCompname").val();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindManuPremises",
            contentType: "application/json; charset=utf-8",

            data: { PreValue: PreValue },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (LoginCompname == this.CompCode || PreValue == this.Id)
                        $('#ddlManufacturingUnit').append($("<option selected='selected'></option>").attr("value", this.Id).text(this.PREMISES).attr("title", this.CompCode));
                    else
                        $('#ddlManufacturingUnit').append($("<option></option>").attr("value", this.Id).text(this.PREMISES).attr("title", this.CompCode));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_MaiStyleNo(Buyer, StyleNo) {
    $('#ddlMaiStyleNo').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindMainStyleNo",
            contentType: "application/json; charset=utf-8",

            data: { BuyerID: Buyer, StyleNo: StyleNo },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlMaiStyleNo').append($("<option></option>").attr("value", this.Id).text(this.StyleNo));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_MaiKeyNo(StyleNo) {
    $('#ddlMainKeyNo').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindMaiKeyNumber",
            contentType: "application/json; charset=utf-8",

            data: { StyleNo: StyleNo },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlMainKeyNo').append($("<option></option>").attr("value", this.Id).text(this.KEY_NUMBER));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_TemplateName() {
    $('#ddlTemplateName').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindTemplateName",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#ddlTemplateName').append($("<option></option>").attr("value", this.TEM_NM).text(this.TEM_NM));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_Currency() {
    $('#ddlCurrency').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindCurrency",
            contentType: "application/json; charset=utf-8",

            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if ('US$' == this.CurrencyName) {
                        $('#ddlCurrency').append($("<option Selected='Selected'></option>").attr("value", this.CurrencyName).text(this.CurrencyName));
                        BindCurencyData(this.CurrencyName);
                    }
                    else
                        $('#ddlCurrency').append($("<option></option>").attr("value", this.CurrencyName).text(this.CurrencyName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
var rowCount = 5;
function addMoreRows(frm) {
    if (rowCount == 8)
        return;

    rowCount++;

    var recRow = '  <tr id="rowCount' + rowCount + '">';

    recRow = recRow + ' <td style="vertical-align: top; width: 21px">';
    recRow = recRow + ' <input type="radio" id="RbtnMainstyle' + rowCount + '" name="RbtnMainstyle" style="margin-top: 9px;" title="Defined Main style" />';
    recRow = recRow + ' </td>';
    recRow = recRow + ' <td>';
    recRow = recRow + ' <input type="text" id="txtStyle' + rowCount + '" class="TxtStyle" style="position: absolute; width: 128px" title="Enter or select  Style" />';
    recRow = recRow + ' <select id="DDLstyle' + rowCount + '" class="selectstyle" style="width: 160px" onchange="StyleDisplayText(this,' + rowCount + ')" name="DDLstyle"></select>';
    recRow = recRow + ' </td>';
    recRow = recRow + ' <td style="width: 90px; padding-left: 15px">';
    recRow = recRow + ' <select id="DDLstyleType' + rowCount + '" style="width: 80px" title="Select  Style type" onchange="CheckDuplicatestyleType();">';
    recRow = recRow + ' <option value=""></option>';
    recRow = recRow + '   <option value="MISSY">MISSY</option>';
    recRow = recRow + '   <option value="MAMA">MAMA</option>';
    recRow = recRow + '   <option value="PETITE">PETITE</option>';
    recRow = recRow + '   <option value="TALL">TALL</option>';
    recRow = recRow + '  </select>';
    recRow = recRow + ' </td>';
    recRow = recRow + ' <td style="width: 70px;">';
    recRow = recRow + ' <input type="text" id="TxtQty' + rowCount + '" style="width: 50px; text-align: right" value="0" onkeyup="return CheckStyle(this,' + rowCount + ');"  onkeypress="return restrictInput(this, event, integerOnly);" title="Enter  Style Qty"/>';
    recRow = recRow + ' </td>';
    recRow = recRow + ' <td style="width: 80px;">';
    recRow = recRow + ' <select id="DDLSetType' + rowCount + '" style="width: 70px" disabled="disabled" title="Select  PCS or Set">';
    recRow = recRow + '   <option value="PCS">PCS</option>';
    recRow = recRow + '   <option value="SET">SET</option>';
    recRow = recRow + '  </select>';
    recRow = recRow + '  </td>';
    recRow = recRow + '  <td>';
    recRow = recRow + '  <input type="text" id="TxtSetQty' + rowCount + '" style="width: 20px; text-align: right" value="2" onkeypress="return restrictInput(this, event, integerOnly);" title="Select  Set Qty" onblur="ValidateSetType(' + this.value + ',' + rowCount + ');"/></td>';
    recRow = recRow + '  <td style="vertical-align: top">';
    recRow = recRow + '  <img src="../../../images/Order-Breakup.png" width="20" height="20" id="OrdBreakup' + rowCount + '"  class="OrdBreakup" style="cursor: pointer" alt="Order Breakup" title="Order Breakup" onclick="OpenBreakUp(' + rowCount + ',1);" />';
    recRow = recRow + '  <img src="../../../images/SizePriceBreakUp.png" width="20" height="20" id="SizePriceBreak' + rowCount + '" class="SizePriceBreak" style="cursor: pointer" alt="Size price Breakup" title="Size price Breakup" onclick="OpenBreakUp(' + rowCount + ',2)" />';
    recRow = recRow + '  <img src="../../../images/OrderClosing.png" width="20" height="20" id="OrderClose' + rowCount + '" class="OrderClosing" style="cursor: pointer" alt="Shipped Status updation" title="Shipped Status updation" onclick="OpenOrderClosingBreakUp(' + rowCount + ',2);" />';

    recRow = recRow + '  </td>';
    recRow = recRow + ' </tr>';

    jQuery('#addedRows').append(recRow);

    ShowHide(0);
    //  Bind_MaiStyleNoGroup("DDLMainstyle" + rowCount);
    BindStyleGroup('#', 'DDLstyle' + rowCount,'');

    SetSetType("PCS", rowCount);

    $(".TxtStyle").bind('keyup', function () {
        var TxtStyle = $(this).attr('id');
        var DDLStyle = $(this).next('select').attr('id');
        var Styletext = $("#" + TxtStyle).val();

        BindStyleGroup(Styletext, DDLStyle,'');
        ExpandDropdown("#" + DDLStyle, "#" + TxtStyle, 'Style');

    });

    $(".TxtStyle").bind('blur', function () {

        var TxtStyle = $(this).attr('id');
        var TxtNo = TxtStyle.toString().substring(8, TxtStyle.length);

        setTimeout(function () {
            //  ChecknewStyle($("#" + TxtStyle), TxtNo);

        }, 150);

    });

}
function removeRow(removeNum) {
    jQuery('#rowCount' + removeNum).remove();
}
function Bind_MaiStyleNoGroup(control) {

    $('#' + control).find('option').remove();

    var Buyer = $("#ddlBuyer").val();
    var StyleNo = $("#DDLStyle").val();
    $.ajax(
        {

            type: "GET",
            url: URL + "/BindMainStyleNo",
            contentType: "application/json; charset=utf-8",

            data: { BuyerID: Buyer, StyleNo: StyleNo },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#' + control).append($("<option></option>").attr("value", this.Id).text(this.StyleNo));

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindStyleGroup(FilterText, DDLCtrl, OrderType) {

    var BuyerId = $("#ddlBuyer").val();
    var KeyNO = $("#lblkeyNumber").text();
 
    debugger;
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",

            data: { BuyerID: JSON.stringify(BuyerId), FilterText: JSON.stringify(FilterText), KeyNO: JSON.stringify(KeyNO) },
            dataType: "json",
            success: function (response) {

                //if (FilterText == '')
                //    $('.selectstyle').find('option').remove();
                //else
                //    $('#' + DDLCtrl).find('option').remove();

                var sou = response.d;

                //  $("#dv_Style1").jqxComboBox("destroy");

                $(".selectstyle").jqxComboBox({
                    selectedIndex: 0, source: sou, displayMember: "StyleNo", selectionMode: "dropDownList"
                    , valueMember: "Id", dropDownWidth: 270, width: 160, height: 30,
                });

                $(".selectstyle").jqxComboBox({ selectedIndex: 0 });

                $("#dv_Style1 input").focus(function () {
                    var dv_Style1 = $("#dv_Style1").jqxComboBox('getSelectedItem').value;
                    if (dv_Style1 == "0")
                        $("#dv_Style1 input").val("");
                });

                $("#dv_Style2 input").focus(function () {
                    var dv_Style2 = $("#dv_Style2").jqxComboBox('getSelectedItem').value;
                    if (dv_Style2 == "0")
                        $("#dv_Style2 input").val("");
                });

                $("#dv_Style3 input").focus(function () {
                    var dv_Style3 = $("#dv_Style3").jqxComboBox('getSelectedItem').value;
                    if (dv_Style3 == "0")
                        $("#dv_Style3 input").val("");
                });

                $("#dv_Style4 input").focus(function () {
                    var dv_Style4 = $("#dv_Style4").jqxComboBox('getSelectedItem').value;
                    if (dv_Style4 == "0")
                        $("#dv_Style4 input").val("");
                });

                $("#dv_Style5 input").focus(function () {
                    var dv_Style5 = $("#dv_Style5").jqxComboBox('getSelectedItem').value;
                    if (dv_Style5 == "0")
                        $("#dv_Style5 input").val("");
                });

                $("#dv_Style1 input").keyup(function (event) {
                    var valueB = this.value;
                    if (event.which == 13) {
                        ChecknewStyle(valueB, 1);
                    }
                });

                $("#dv_Style1 input").attr("maxlength", "18");
                $("#dv_Style2 input").attr("maxlength", "18");
                $("#dv_Style3 input").attr("maxlength", "18");
                $("#dv_Style4 input").attr("maxlength", "18");
                $("#dv_Style5 input").attr("maxlength", "18");

                $("#dv_Style2 input").keyup(function (event) {
                    var valueB = this.value;
                    if (event.which == 13) {
                        ChecknewStyle(valueB, 2);
                    }
                });

                $("#dv_Style3 input").keyup(function (event) {
                    var valueB = this.value;
                    if (event.which == 13) {
                        ChecknewStyle(valueB, 3);
                    }
                });

                $("#dv_Style4 input").keyup(function (event) {
                    var valueB = this.value;
                    if (event.which == 13) {
                        ChecknewStyle(valueB, 4);
                    }
                });

                $("#dv_Style5 input").keyup(function (event) {
                    var valueB = this.value;
                    if (event.which == 13) {
                        ChecknewStyle(valueB, 5);
                    }
                });

                BindeditableStyleDetail(KeyNO, OrderType);

                //$.each(response.d, function () {
                //    if (FilterText == '')                  
                //        $('.selectstyle').append($("<option></option>").attr("value", this.Id).text(this.StyleNo));
                //    else
                //        $('#' + DDLCtrl).append($("<option></option>").attr("value", this.Id).text(this.StyleNo));
                //});

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function SetSetType(SetType, CtrlNo) {

    if (SetType == 'PCS')
        $('#TxtSetQty' + CtrlNo).hide();
    else
        $('#TxtSetQty' + CtrlNo).show();

    //var ratings = document.getElementsByName("RbtnMainstyle");

    var rowCount = $('#addedRows tr').length;


    if (SetType.trim().toUpperCase() == 'SET') {
        for (var i = 0; i < rowCount; i++) {
            $('#DDLSetType' + i).val(SetType).attr("selected", "selected");
            $('#TxtSetQty' + i).val('2');
            $('#TxtSetQty' + i).show();
        }
    }


    if (SetType == 'PCS') {
        //for (var i = 2; i < 5; i++) {
        for (var i = 0; i < rowCount; i++) {
            $('#DDLSetType' + i).val(SetType).attr("selected", "selected");
            $('#TxtSetQty' + i).val('1');
            $('#TxtSetQty' + i).hide();
        }
    }

}
function CheckStyle(Control, CtrlNo) {
    if (Control.value != '') {
        if ($("#txtStyle" + CtrlNo).val() == "") {
            Control.value = '';
            alert("Please select style first !");
        }
        else
            GetTotalQtyByStylewise();
    }
}
function GetTotalQtyByStylewise() {

    var rowCount = $('#addedRows tr').length;
    var total = 0;
    for (var row = 1; row < rowCount; row++) {
        total += parseFloat($("#TxtQty" + row).val());
    }

    $("#TxtTotalStyleQty").val(total);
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
function emailValidator(Control, email) {
    //var email = $("#txtEmail_Payment");
    var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    if (!filter.test(email)) {
        Control.focus;
        Control.val('');
        alert('Please provide a valid email address');

        return false;
    }
    return true;
}

function PhoneNoValidate(Control, PhoNo) {
    //var email = $("#txtEmail_Payment");

    if (PhoNo.length < 5 || PhoNo.length > 12) {
        Control.focus;
        Control.val('');
        alert('Please provide a valid Phone No');


        return false;
    }
    return true;
}

function SaveRecord() {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var SaveType = 2;
    if ($("#lblkeyNumber").text() == '') {
        SaveType = 1;
    }
    // else {

    //   }

    var StyleId = "";
    var DDLstyleType = "";
    var TxtQty = 0;
    var DDLSetType = "";
    var TxtSetQty = 0;
    var ratings = document.getElementsByName("RbtnMainstyle");
    for (var i = 0; i < ratings.length; i++) {

        if (ratings[i].checked) {
            rating = ratings[i];
            var controlId = i + 1;

            var CtrtlDDLStyle = "#DDLstyle" + controlId;
            var CtrtlTxtStyle = "#txtStyle" + controlId;
            //StyleId = $(CtrtlDDLStyle + " option:contains('" + $(CtrtlTxtStyle).val().toString().trim() + "')").attr('value');

            var StyleId = "0";
            if ($("#dv_Style" + controlId).jqxComboBox('getSelectedItem') != null)
                StyleId = $("#dv_Style" + controlId).jqxComboBox('getSelectedItem').value;
            // StyleId = $("#dv_Style" + controlId).jqxComboBox('getSelectedItem').value;

            DDLstyleType = $("#DDLstyleType" + controlId).val();
            TxtQty = $("#TxtQty" + controlId).val();
            DDLSetType = $("#DDLSetType" + controlId).val();
            TxtSetQty = $("#TxtSetQty" + controlId).val();

        }

    }


    if (typeof StyleId === 'undefined' || StyleId === null || StyleId == 0 || StyleId == -1) {
        alert('Please check Style Detail !');
        return;
    }

    var ddlCatForPCDCal = $("#ddlCatForPCDCal").find("option:selected").val();
    //var PackingType = $("#ddlPackingType").find("option:selected").val();

    var Approxstitches = $("#txtApproxstitches").val()
    var ddlEmbroideryType = $("#ddlEmbroideryType").find("option:selected").val();

    //if (ddlCatForPCDCal == "1" && (Approxstitches == '' || Approxstitches =='0' )) {
    //    alert("Enter Approx stitches");
    //    $('#txtApproxstitches').focus();
    //    return false;
    //}

    var rdOrderType = $("input[name='rdOrderType']:checked").val();

    var txtOrderDate = $("#txtOrderDate").val();
    var ddlBuyer = $("#ddlBuyer").val();

    var BuyerName = $("#ddlBuyer option:selected").text();
    var ddlBrand = $("#ddlBrand").find("option:selected").val();
    var ddlDivision = $("#ddlDivision").find("option:selected").val();
    var ddlSeason = $("#ddlSeason").find("option:selected").val();
    var ddlGarmentDes = $("#ddlGarmentDes").find("option:selected").val();
    var txtStantSMV = $("#txtStantSMV").val();
    var ddlBOMPremises = $("#ddlBOMPremises").find("option:selected").val();
    var RbtnMainstyle1 = $("#RbtnMainstyle1").val();
    var DDLstyle1 = $("#dv_Style1").jqxComboBox('getSelectedItem').value;// $("#DDLstyle1").val();

    // var DDLstyleType1 = $("#DDLstyleType1").val();
    // var TxtQty1 = $("#TxtQty1").val();
    //  var DDLSetType1 = $("#DDLSetType1").val();
    //   var TxtSetQty1 = $("#TxtSetQty1").val();
    var ddlAgeGroup = $("#ddlAgeGroup").find("option:selected").val();
    var ddlTypeOfGaremnts = $("#ddlTypeOfGaremnts").find("option:selected").val();
    var ddlSegments = $("#ddlSegments").find("option:selected").val();
    var ddlActSegments = $("#ddlActSegments").find("option:selected").val();

    var rblLadiesGirlsKidsMens = $("input[name='rblLadiesGirlsKidsMens']:checked").val();

    var ddlFabric = GetValue("dv_Fabric");// $("#dv_Fabric").jqxComboBox('getSelectedItem').value; // $("#ddlFabric").find("option:selected").val();
    var ddlPrint = GetValue("dv_Print"); //$("#dv_Print").jqxComboBox('getSelectedItem').value;// $("#ddlPrint").find("option:selected").val();
    var ddlColour = GetValue("dv_Colour"); //$("#dv_Colour").jqxComboBox('getSelectedItem').value; //$("#ddlColour").find("option:selected").val();
    var ddlQuality = $("#ddlQuality").find("option:selected").val();
    var ddlColourType = $("#ddlColourType").find("option:selected").val();
    var TxtWidth = $("#TxtWidth").val();
    var txt_CuttingAvg = $("#txt_CuttingAvg").val();
    var ddlPurchaseType = $("#ddlPurchaseType").find("option:selected").val();

    var ddlConsumptionUOM = $("#ddlConsumptionUOM").find("option:selected").val();
    var ddlPurchaseUOM = $("#ddlPurchaseUOM").find("option:selected").val();

    if (typeof ddlPurchaseUOM === 'undefined' || ddlPurchaseUOM === null) {
        ddlPurchaseUOM = 0;
    }


    var txtGarmentDesc = $("#txtGarmentDesc").val();
    var ddlProcess = $("#ddlProcess").find("option:selected").val();
    var txt_GSM = $("#txt_GSM").val();
    var txt_GSM_to = $("#txt_GSM_to").val();

    var txtReqQty = $("#txtReqQty").val();
    var txtWastageClaimed = $("#txtWastageClaimed").val();
    if (typeof txtWastageClaimed === 'undefined' || txtWastageClaimed === null) {
        txtWastageClaimed = 0;
    }

    var txtMarkerWastage = $("#txtMarkerWastage").val();
    var txtTotalQty = $("#txtTotalQty").val();
    var ddDlvTerms = $("#ddDlvTerms").find("option:selected").val();
    var ddlPaymentTerms = $("#ddlPaymentTerms").find("option:selected").val();
    var ddlShippedMode = $("#ddlShippedMode").find("option:selected").val();
    var txtHouseDate = $("#txtHouseDate").val();
    var ddlPreferredSupplier = $("#ddlPreferredSupplier").find("option:selected").val();
    var txtFabricRemarks = $("#txtFabricRemarks").val();
    // var BudgtingType = $("#BudgtingType").val();

    var BudgtingType = $("input[name='BudgtingType']:checked").val();

    var txt_Fabric = $("#txt_Fabric").val();
    var txt_Accessory = $("#txt_Accessory").val();
    var txt_Production = $("#txt_Production").val();
    var txt_Others = $("#txt_Others").val();
    var txt_Total = $("#txt_Total").val();
    var ddlCountry = $("#ddlCountry").find("option:selected").val();
    var txtQuantity_DeliveryPlan = $("#txtQuantity_DeliveryPlan").val();

    if (typeof txtQuantity_DeliveryPlan === 'undefined' || txtQuantity_DeliveryPlan === null) {
        txtQuantity_DeliveryPlan = 0;
    }
    var ddlMode = $("#ddlMode").find("option:selected").val();
    var ddlPremises = $("#ddlPremises").find("option:selected").val();
    var txtDeliveryDate = $("#txtDeliveryDate").val();
    var txtPCd = $("#txtPCd").val();
    var ddlSamplingMerchandiser = $("#ddlSamplingMerchandiser").find("option:selected").val();
    var ddlProductionMerchandiser = $("#ddlProductionMerchandiser").find("option:selected").val();
    var ddlManufacturingUnit = $("#ddlManufacturingUnit").find("option:selected").val();
    var ddlFabricCoordinatorForTA = $("#ddlFabricCoordinatorForTA").find("option:selected").val();
    var ddlAccessoryCoordinatorForTA = $("#ddlAccessoryCoordinatorForTA").find("option:selected").val();
    var ddlPDForTA = $("#ddlPDForTA").find("option:selected").val();
    var txtOrderProce = $("#txtOrderProce").val();

    var ddlCurrency = $("#ddlCurrency").find("option:selected").val();
    var txtCurrencyConvRate = $("#txtCurrencyConvRate").val();
    var txtCostingConvRate = $("#txtCostingConvRate").val();
    var ddlDlvTermsPriceDetail = $("#ddlDlvTermsPriceDetail").find("option:selected").val();
    var txtPaymentCordinato = $("#txtPaymentCordinato").val();
    var txtPhone_Payment = $("#txtPhone_Payment").val();
    var txtEmail_Payment = $("#txtEmail_Payment").val();
    var txtMerchantCoordinator = $("#txtMerchantCoordinator").val();
    var txtPhone_Merchant = $("#txtPhone_Merchant").val();
    var txtEmail_Merchant = $("#txtEmail_Merchant").val();
    var TxtTotalStyleQty = $("#TxtTotalStyleQty").val();

    var LoginUserName = $("#HLoginUserName").val();
    var LoginCompname = $("#HLoginCompname").val();
    var LoginCompCode = $("#HLoginCompCode").val();

    var ddlWashProcess = $("#ddlWashProcess").find("option:selected").val();
    var ddlStyleCoOrdinator = $("#ddlStyleCoOrdinator").find("option:selected").val();

    var TxtFinWidth = $("#TxtFinWidth").val();
    var ddlLab_Test = $("#ddlLab_Test").find("option:selected").val();
    var ddlJapan_PO = $("#ddlJapan_PO").find("option:selected").val();
    var ddlLining_Used = $("#ddlLining_Used").find("option:selected").val();

    var rblOrerPrice = 0;
    var StyleBud1_ID = "0";
    var StyleBud1_Fabric = "0";
    var StyleBud1_Acc = "0";
    var StyleBud1_Prod = "0";
    var StyleBud1_Other = "0";

    var StyleBud2_ID = "0";
    var StyleBud2_Fabric = "0";
    var StyleBud2_Acc = "0";
    var StyleBud2_Prod = "0";
    var StyleBud2_Other = "0";

    var StyleBud3_ID = "0";
    var StyleBud3_Fabric = "0";
    var StyleBud3_Acc = "0";
    var StyleBud3_Prod = "0";
    var StyleBud3_Other = "0";

    var StyleBud4_ID = "0";
    var StyleBud4_Fabric = "0";
    var StyleBud4_Acc = "0";
    var StyleBud4_Prod = "0";
    var StyleBud4_Other = "0";

    var StyleBud5_ID = "0";
    var StyleBud5_Fabric = "0";
    var StyleBud5_Acc = "0";
    var StyleBud5_Prod = "0";
    var StyleBud5_Other = "0";

    rblOrerPrice = $("input[name='rblOrerPrice']:checked").val();

    if ($("#lblkeyNumber").text() != '') {

        StyleBud1_ID = $("#lblStyleWise1").attr("title");
        StyleBud1_Fabric = $("#lblStyleWiseFabricBud1").val();
        StyleBud1_Acc = $("#lblStyleWiseAccBud1").val();
        StyleBud1_Prod = $("#lblStyleWiseProdBud1").val();
        StyleBud1_Other = $("#lblStyleWiseOtherBud1").val();

        StyleBud2_ID = $("#lblStyleWise2").attr("title");
        StyleBud2_Fabric = $("#lblStyleWiseFabricBud2").val();
        StyleBud2_Acc = $("#lblStyleWiseAccBud2").val();
        StyleBud2_Prod = $("#lblStyleWiseProdBud2").val();
        StyleBud2_Other = $("#lblStyleWiseOtherBud2").val();

        StyleBud3_ID = $("#lblStyleWise3").attr("title");
        StyleBud3_Fabric = $("#lblStyleWiseFabricBud3").val();
        StyleBud3_Acc = $("#lblStyleWiseAccBud3").val();
        StyleBud3_Prod = $("#lblStyleWiseProdBud3").val();
        StyleBud3_Other = $("#lblStyleWiseOtherBud3").val();

        StyleBud4_ID = $("#lblStyleWise4").attr("title");
        StyleBud4_Fabric = $("#lblStyleWiseFabricBud4").val();
        StyleBud4_Acc = $("#lblStyleWiseAccBud4").val();
        StyleBud4_Prod = $("#lblStyleWiseProdBud4").val();
        StyleBud4_Other = $("#lblStyleWiseOtherBud4").val();

        StyleBud5_ID = $("#lblStyleWise5").attr("title");
        StyleBud5_Fabric = $("#lblStyleWiseFabricBud5").val();
        StyleBud5_Acc = $("#lblStyleWiseAccBud5").val();
        StyleBud5_Prod = $("#lblStyleWiseProdBud5").val();
        StyleBud5_Other = $("#lblStyleWiseOtherBud5").val();

    }
    var RateConfirm_date = $("#txtRateConfirm_date").val();
    var BulkFabricExpected = $("#txtBulkFabricExpected").val();
    var DocketHO = $("#txtDocketHO").val();

    var txtEmbCost = $("#txtEmbCost").val();
    var KI_Number = $("#txtKI_Number").val();

    $.ajax({
        type: 'POST',
        // url: 'BuyerOrder_consolidate.aspx/Insert',
        url: URL + "/Insert",
        data: "{OrderType:" + JSON.stringify(rdOrderType) + ",OrderRecDate:" + JSON.stringify(txtOrderDate) + ",GarmentDesc:"
            + JSON.stringify(ddlGarmentDes) + ",Quantity:"
            + JSON.stringify(TxtTotalStyleQty) + ",QuantityUnit:"
            + JSON.stringify(DDLSetType) + ",QuantitySet:"
            + JSON.stringify(TxtSetQty) + ",GarmentDress:"
            + JSON.stringify(txtGarmentDesc) + ",Buyer:"
            + JSON.stringify(ddlBuyer) + ",Brand:"
            + JSON.stringify(ddlBrand) + ",Division:"
            + JSON.stringify(ddlDivision) + ",Season:"
            + JSON.stringify(ddlSeason) + ",Style:"
            + JSON.stringify(StyleId) + ",Segment:"
            + JSON.stringify(ddlSegments) + ",ActSegments:"
            + JSON.stringify(ddlActSegments) + ",WashProcess:"
            + JSON.stringify(ddlWashProcess) + ",SegmentType:"
            + JSON.stringify(rblLadiesGirlsKidsMens) + ",AgeGroup:"
            + JSON.stringify(ddlAgeGroup) + ",TypeOfGarment:"
            + JSON.stringify(ddlTypeOfGaremnts) + ",CatForPCDCal:"
            + JSON.stringify(ddlCatForPCDCal) + ",Fabric:"
            + JSON.stringify(ddlFabric) + ",Print:"
            + JSON.stringify(ddlPrint) + ",Colour:"
            + JSON.stringify(ddlColour) + ",Quality:"
            + JSON.stringify(ddlQuality) + ",ColourType:"
            + JSON.stringify(ddlColourType) + ",CostingSMV:"
            + JSON.stringify(txtStantSMV) + ",BOMPremises:"
            + JSON.stringify(ddlBOMPremises) + ",Width:"
            + JSON.stringify(TxtWidth) + ",CuttingAvg:"
            + JSON.stringify(txt_CuttingAvg) + ",PurchaseType:"
            + JSON.stringify(ddlPurchaseType) + ",ConUOM:"
            + JSON.stringify(ddlConsumptionUOM) + ",PurUOM:"
            + JSON.stringify(ddlPurchaseUOM) + ",GarmentDesc_Text:"
            + JSON.stringify(txtGarmentDesc) + ",Process:"
            + JSON.stringify(ddlProcess) + ",GSM:"
            + JSON.stringify(txt_GSM) + ",ReqQty:"
            + JSON.stringify(txtReqQty) + ",WastageClaimed:"
            + JSON.stringify('0') + ",MarkerWastage:"
            + JSON.stringify(txtMarkerWastage) + ",TotalQty:"
            + JSON.stringify(txtTotalQty) + ",DlvTerms:"
            + JSON.stringify(ddDlvTerms) + ",PaymentTerms:"
            + JSON.stringify(ddlPaymentTerms) + ",ShippedMode:"
            + JSON.stringify(ddlShippedMode) + ",InHouseDate:"
            + JSON.stringify(txtHouseDate) + ",PreferredSupplier:"
            + JSON.stringify(ddlPreferredSupplier) + ",FabriRemarks:"
            + JSON.stringify(txtFabricRemarks) + ",Country:"
            + JSON.stringify(ddlCountry) + ",Quantity_DeliveryPlan:"
            + JSON.stringify(0) + ",Mode:"
            + JSON.stringify(ddlMode) + ",Premises:"
            + JSON.stringify(ddlPremises) + ",DeliveryDate:"
            + JSON.stringify(txtDeliveryDate) + ",PCD:"
            + JSON.stringify(txtPCd) + ",OrderPrice:"
            + JSON.stringify(txtOrderProce) + ",OrderPriceType:"
            + JSON.stringify(rblOrerPrice) + ",Currency:"
            + JSON.stringify(ddlCurrency) + ",CurrencyConvRate:"
            + JSON.stringify(txtCurrencyConvRate) + ",CostingConvRate:"
            + JSON.stringify(txtCostingConvRate) + ",DlvTermsPriceDetail:"
            + JSON.stringify(ddlDlvTermsPriceDetail) + ",SampMerch:"
            + JSON.stringify(ddlSamplingMerchandiser) + ",ProdMerch:"
            + JSON.stringify(ddlProductionMerchandiser) + ",PDForTA:"
            + JSON.stringify(ddlPDForTA) + ",FabCoordinatror:"
            + JSON.stringify(ddlFabricCoordinatorForTA) + ",AccCoordinator:"
            + JSON.stringify(ddlAccessoryCoordinatorForTA) + ",ManufacturingUnit:"
            + JSON.stringify(ddlManufacturingUnit) + ",MainStyleNo:"
            + JSON.stringify(0) + ",StyleType:"
            + JSON.stringify(DDLstyleType) + ",MainStyleNo:"
            + JSON.stringify(StyleId) + ",MainKeyNo:"
            + JSON.stringify('') + ",TemplateName:"
            + JSON.stringify('') + ",PaymentCoordinator:"
            + JSON.stringify(txtPaymentCordinato) + ",PaymentPhone:"
            + JSON.stringify(txtPhone_Payment) + ",PaymnetEmail:"
            + JSON.stringify(txtEmail_Payment) + ",MerchCoordinator:"
            + JSON.stringify(txtMerchantCoordinator) + ",MerchPhone:"
            + JSON.stringify(txtPhone_Merchant) + ",MerchEmail:"
            + JSON.stringify(txtEmail_Merchant) + ",FabricCost:"
            + JSON.stringify(txt_Fabric) + ",AccCost:"
            + JSON.stringify(txt_Accessory) + ",ProdCost:"
            + JSON.stringify(txt_Production) + ",OtherCost:"
            + JSON.stringify(txt_Others) + ",Total:"
            + JSON.stringify(txt_Total) + ",Prod_IDs:"
            + JSON.stringify('') + ",Prod_Types:"
            + JSON.stringify('') + ",Prod_Cost:"
            + JSON.stringify('') + ",Other_IDs:"
            + JSON.stringify('') + ",Other_Types:"
            + JSON.stringify('') + ",Other_Cost:"
            + JSON.stringify(ddlPurchaseUOM) + ",savetype:"
            + JSON.stringify(SaveType) + ",OldKeyNumber:"
            + JSON.stringify($("#lblkeyNumber").text()) + ",BuyerName:"
            + JSON.stringify(BuyerName) + ",StyleQty:"
            + JSON.stringify(TxtQty) + ",LoginUserName:"
            + JSON.stringify(LoginUserName) + ",LoginCompname:"
            + JSON.stringify(LoginCompname) + ",LoginCompCode:"
            + JSON.stringify(LoginCompCode) + ",StyleBud1_ID:"
            + JSON.stringify(StyleBud1_ID) + ",StyleBud1_Fabric:"
            + JSON.stringify(StyleBud1_Fabric) + ",StyleBud1_Acc:"
            + JSON.stringify(StyleBud1_Acc) + ",StyleBud1_Prod:"
            + JSON.stringify(StyleBud1_Prod) + ",StyleBud1_Other:"
            + JSON.stringify(StyleBud1_Other) + ",StyleBud2_ID:"

            + JSON.stringify(StyleBud2_ID) + ",StyleBud2_Fabric:"
            + JSON.stringify(StyleBud2_Fabric) + ",StyleBud2_Acc:"
            + JSON.stringify(StyleBud2_Acc) + ",StyleBud2_Prod:"
            + JSON.stringify(StyleBud2_Prod) + ",StyleBud2_Other:"
            + JSON.stringify(StyleBud2_Other) + ",StyleBud3_ID:"

            + JSON.stringify(StyleBud3_ID) + ",StyleBud3_Fabric:"
            + JSON.stringify(StyleBud3_Fabric) + ",StyleBud3_Acc:"
            + JSON.stringify(StyleBud3_Acc) + ",StyleBud3_Prod:"
            + JSON.stringify(StyleBud3_Prod) + ",StyleBud3_Other:"
            + JSON.stringify(StyleBud3_Other) + ",StyleBud4_ID:"

            + JSON.stringify(StyleBud4_ID) + ",StyleBud4_Fabric:"
            + JSON.stringify(StyleBud4_Fabric) + ",StyleBud4_Acc:"
            + JSON.stringify(StyleBud4_Acc) + ",StyleBud4_Prod:"
            + JSON.stringify(StyleBud4_Prod) + ",StyleBud4_Other:"
            + JSON.stringify(StyleBud4_Other) + ",StyleBud5_ID:"

            + JSON.stringify(StyleBud5_ID) + ",StyleBud5_Fabric:"
            + JSON.stringify(StyleBud5_Fabric) + ",StyleBud5_Acc:"
            + JSON.stringify(StyleBud5_Acc) + ",StyleBud5_Prod:"
            + JSON.stringify(StyleBud5_Prod) + ",StyleBud5_Other:"
            + JSON.stringify(StyleBud5_Other) + ",EmbCost:"
            + JSON.stringify(txtEmbCost) + ",BulkFabricExpected:"
            + JSON.stringify(BulkFabricExpected) + ",DocketHO:"
            + JSON.stringify(DocketHO) + ",RateConfirm_date:"
            + JSON.stringify(RateConfirm_date) + ",Approxstitches:"
            + JSON.stringify(Approxstitches) + ",TxtFinWidth:"
            + JSON.stringify(TxtFinWidth) + ",ddlLab_Test:"
            + JSON.stringify(ddlLab_Test) + ",ddlJapan_PO:"
            + JSON.stringify(ddlJapan_PO) + ",ddlLining_Used:"
            + JSON.stringify(ddlLining_Used) + ",GSM_to:"
            + JSON.stringify(txt_GSM_to) + ",EmbroideryType:"
            + JSON.stringify(ddlEmbroideryType) + ",KI_Number:"
            + JSON.stringify(KI_Number) + ",StyleCoOrdinator:"
            + JSON.stringify(ddlStyleCoOrdinator) + " }",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            $("#lblkeyNumber").text(r.d);

            keyno = r.d
            var KeyNo = $("#lblkeyNumber").text();
            //   setTimeout(function () {

            SaveBudgetingAcc(keyno);
            SaveBudgetingProd(keyno);
            SaveBudgetingOther(keyno);

            BuyerOrderStyleSaving(keyno, SaveType);

            //if (SaveType == 1) {
            //    window.open("/TNA/TnaGeneration/Tna_generation.aspx?ChangeMasterPage=true&KeyNo=" + KeyNo + "&StyleID=" + DDLstyle1 +"&AutoSave=1", "popUpTnageneration"
            //        , "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
            //}


            //}, 5000)

        }
    });





}
function BuyerOrderStyleSaving(KeyNo, SaveType) {
    var TableData;
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
    var LoginUserName = $("#HLoginUserName").val();
    var LoginCompname = $("#HLoginCompname").val();
    var LoginCompCode = $("#HLoginCompCode").val();

    TableData = storeTblValues(KeyNo, SaveType)
    $.ajax({
        type: 'POST',
        url: URL + "/SaveBuyerStyledetail",
        data: '{StyleTableJdata: ' + JSON.stringify(TableData) + ',LoginUserName: ' + JSON.stringify(LoginUserName) + ',LoginCompname: ' + JSON.stringify(LoginCompname) + ',LoginCompCode: ' + JSON.stringify(LoginCompCode) + '}',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            alert("Record saved Successfully ! Generated keyNo is  :" + KeyNo);
            var rdOrderType = $("input[name='rdOrderType']:checked").val();
            if (rdOrderType == 1)
                ShowHide(1);

            $("#HAddEdit").val(KeyNo);
            $("#lblkeyNumber").text(KeyNo);

            //$('#LblMessage').text('Are you want Add Budgeting Detail ?');
            //$("#DVConfirmation").dialog({
            //    autoOpen: true,
            //    modal: true,
            //    draggable: false,
            //    resizable: false,
            //    position: ['center', 'center'],
            //    show: 'blind',
            //    hide: 'blind',
            //    buttons: {
            //        "Yes": function () {
            //            OpenBudgeting(1, 0);
            //            $(this).dialog("close");
            //        },
            //        "No": function () {
            //            $(this).dialog("close");
            //        }
            //    }
            //}).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        }
    });
}
function BindEditableFields(key) {
    key = "'" + key + "'";

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindDataOnEdit",

            contentType: "application/json; charset=utf-8",
            async: false,
            data: { Key: key },
            dataType: "json",
            success: function (response) {



                $.each(response.d, function () {

                    var data = this;
                   // debugger;
                    var LoginCompCode = $("#HLoginCompCode").val();
                    if (this.Compcode != LoginCompCode) {
                        $("#btn_Save").hide();
                        $("#btn_Cancel").hide();
                    }

                    //if (this.StyleBreak == 1)
                    //    $("#SplitStyle1").show();
                    //else
                    $("#SplitStyle1").hide();

                    /* First Tab*/
                    $('input[name="rdOrderType"][value="' + this.OrderType.trim() + '"]').prop('checked', true);

                    if (this.OrderType == 1) {
                        $("#List3").attr('style', 'display: normal');
                        $("#List6").attr('style', 'display: normal');

                        //$("#TxtFabric").prop('disabled', true);
                        //$("#ddlFabric").prop('disabled', true);

                        $("#dv_Fabric").jqxComboBox({ disabled: true });
                        $("#dv_Print").jqxComboBox({ disabled: true });
                        $("#dv_Colour").jqxComboBox({ disabled: true });

                        $("#ddlQuality").prop('disabled', true);

                        //$("#ddlPrint").prop('disabled', true);
                        //$("#TxtPrint").prop('disabled', true);
                        $("#ddlColourType").prop('disabled', true);
                        //$("#ddlColour").prop('disabled', true);
                        //$("#TxtColour").prop('disabled', true);
                        $("#txtDeliveryDate").prop('disabled', true);
                        ShowHide(1);

                        $('#ddlPremises').attr("disabled", true);
                    }
                    else {

                        ShowHide(0);
                    }

                    BindStyleGroup('', '', this.OrderType);

                    $("#btn_Preview").show();

                    $("#txtOrderDate").val(this.ORDER_DATE);
                    $('#ddlBuyer').val(this.BUYER_NAME).attr("selected", "selected");

                    $('#ddlWashProcess').val(this.Wash_Process).attr("selected", "selected");
                    $('#ddlStyleCoOrdinator').val(this.StyleCoOrdinator).attr("selected", "selected");

                    //$('#ddlBuyer').val(this.BUYER_NAME).attr("selected", "selected");
                    $("#HMain_Key_Number").val(this.Main_Key_Number);
                    $("#HMainStyleNo").val(this.MainStyleNo);
                    $("#HFRStyleNo").val(this.FRStyleNo);

                    $("#txtBulkFabricExpected").val(this.BulkFabricExpected);
                    $("#txtDocketHO").val(this.DocketHO);

                    $("#txtEmbCost").val(this.EmbCost);

                    $("#txtKI_Number").val(this.KI_Number);

                    CheckMaxBuyerOrderPrice(this.BUYER_NAME);
                    BindBrand(this.BUYER_NAME);
                    BindDivision(this.BUYER_NAME);
                    Bind_Quality(this.Fabric);

                    BindBuyerOrderSummary(key);

                    //setTimeout(function () { BindeditableStyleDetail(key, this.OrderType); }, 500);



                    $('#ddlBrand').val(this.brand).attr("selected", "selected");
                    $('#ddlDivision').val(this.Division).attr("selected", "selected");


                    // BindStyleGroup();
                    $('#ddlSeason').val(this.season).attr("selected", "selected");
                    $('#ddlGarmentDes').val(this.DESCRIPTION).attr("selected", "selected");
                    $('#txtStantSMV').val(this.Costing_Sam);
                    $('#ddlBOMPremises').val(this.P_CompCode.toString().trim()).attr("selected", "selected");

                    /*End */

                    /* Second Tab*/
                    $("#ddlAgeGroup").val(this.ageGroup).attr("selected", "selected");
                    $("#ddlTypeOfGaremnts").val(this.GarmentType).attr("selected", "selected");
                    $("#ddlSegments").val(this.SEGMENTS).attr("selected", "selected");
                    $("#ddlActSegments").val(this.ACTSEGMENTS).attr("selected", "selected");
                    //var RdSgMentVal = 0;
                    //if (this.AGType == 'Ladies')
                    //    RdSgMentVal = 1
                    //else if (this.AGType == 'Girls')
                    //    RdSgMentVal = 2
                    //else if (this.AGType == 'Kids')
                    //    RdSgMentVal = 3
                    //else if (this.AGType == 'Mens')
                    //    RdSgMentVal = 4

                    if (this.HandOver == 0) {
                        $("#List7").hide();
                    }

                    Bind_Fabric(0);

                    var duration = 1000;
                    var myInterval = setInterval(function () {
                        duration = 100000;
                        GetTotalQtyByStylewise();

                        $('input[name="rblLadiesGirlsKidsMens"][value="' + data.AGType + '"]').prop('checked', true);
                        $("#ddlCatForPCDCal").val(data.Style_Category).attr("selected", "selected");
                        //$("#ddlPackingType").val(data.PackingType).attr("selected", "selected");

                        if (data.Style_Category == "1") {
                            $(".trApproxStitches").show();
                        }
                        else
                            $(".trApproxStitches").hide();

                        // success: $("#ddlFabric").val(data.Fabric).attr("selected", "selected");

                        //success: $("#ddlPrint").val(data.PRINT).attr("selected", "selected");
                        //success: $("#TxtPrint").val(data.PrintName);

                        // $("#dv_Print").jqxComboBox('val', data.PRINT);
                        Bind_Print('', data.PRINT);
                        //success: $("#TxtFabric").val(data.FabricName.slice(1, 3));


                        //success: $("#TxtFabric").val(data.FabricName);

                        //Bind_Fabric(data.FabricName);
                        $("#dv_Fabric").jqxComboBox('val', data.Fabric);

                        // $("#dv_Colour").jqxComboBox('val', data.COLOUR);
                        Bind_Colour('', data.COLOUR);
                        //success: $("#ddlColour").val(data.COLOUR).attr("selected", "selected");
                        //success: $("#TxtColour").val(data.ColourName);

                        $("#ddlColourType").val(data.Colour_Type).attr("selected", "selected");

                        /* End */

                        /* Third Tab*/

                        $("#TxtWidth").val(data.width);
                        $("#txt_CuttingAvg").val(data.cutting_avg);
                        $("#txtApproxstitches").val(data.Approxstitches);
                        $("#ddlEmbroideryType").val(data.EmbroideryType).attr("selected", "selected");;

                        $("#ddlPurchaseType").val(data.purchase_type).attr("selected", "selected");


                        if (data.purchase_type == 1) {
                            $("#pnl_Imported").css("visibility", 'visible');
                            $("#pnl_Imported2").css("visibility", 'visible');
                        }
                        else if (data.purchase_type == 2) {

                            $("#pnl_Imported").css("visibility", 'hidden');
                            $("#pnl_Imported2").css("visibility", 'hidden');
                        }

                        $("#ddlConsumptionUOM").val(data.Iunit).attr("selected", "selected");

                        $("#txtGarmentDesc").val(data.DESCRIPTION);
                        $("#ddlProcess").val(data.process).attr("selected", "selected");
                        $("#txt_GSM").val(data.GSM);
                        $("#txt_GSM_to").val(data.GSM_to);
                        $("#txtReqQty").val(data.Consumption);

                        $("#txtMarkerWastage").val(data.b_mrk_wst);
                        $("#txtTotalQty").val(data.Total_Qty);
                        $("#ddDlvTerms").val(data.del_term).attr("selected", "selected");
                        $("#ddlPaymentTerms").val(data.b_pmt_trm).attr("selected", "selected");
                        $("#ddlShippedMode").val(data.FIRST_MODE).attr("selected", "selected");
                        $("#txtHouseDate").val(data.IHDate);
                        $("#ddlPreferredSupplier").val(data.Supplier).attr("selected", "selected");
                        $("#txtFabricRemarks").val(data.Fab_Remark);
                        /* End */
                        /* Fourth Tab*/
                        /* End */
                        /* Fifth Tab*/
                        $("#ddlCountry").val(data.COUNTRY).attr("selected", "selected");
                        $("#txtQuantity_DeliveryPlan").val(data.TOTAL_QUANTITY);
                        $("#ddlMode").val(data.FIRST_MODE).attr("selected", "selected");

                        $("#txtDeliveryDate").val(data.BUYER_DELIVERY_DATE);
                        $("#txtPCd").val(data.pcd);
                        $("#TxtEndPCD").val(data.ENDPCD);

                        /* End */

                        /* Sixth Tab*/
                        $("#txtOrderProce").val(data.Avg_Rate);

                        // $('input[name="rblOrerPrice"][value="' + data.Approx + '"]').prop('checked', true);


                        if (data.Approx == "1") {
                            $("#txtRateConfirm_date").show();
                            $("#spRConfirmDate").show();
                            $('#rblOrerPrice2').prop('checked', true);
                        }
                        if (data.Approx == "0") {
                            $("#txtRateConfirm_date").hide();
                            $("#spRConfirmDate").hide();
                            $('#rblOrerPrice1').prop('checked', true);
                        }

                        $("#txtRateConfirm_date").val(data.RateConfirm_date);

                        $("input[name='rblOrerPrice']:checked").val();
                        $("#ddlCurrency").val(data.Currency_Type).attr("selected", "selected");
                        $("#txtCurrencyConvRate").val(data.CurrncyConv);
                        $("#txtCostingConvRate").val(data.CCurr_Conv);
                        $("#ddlDlvTermsPriceDetail").val(data.DELVERY_TERM).attr("selected", "selected");
                        $("#txtPaymentCordinato").val(data.pay_cord);
                        $("#txtPhone_Payment").val(data.pay_phone);
                        $("#txtEmail_Payment").val(data.pay_email);
                        $("#txtMerchantCoordinator").val(data.mer_cord);
                        $("#txtPhone_Merchant").val(data.mer_phone);
                        $("#txtEmail_Merchant").val(data.mer_email);
                        $("#txt_Fabric").val(data.Fabric_Cost);
                        $("#txt_Accessory").val(data.Accessory_Cost);
                        $("#txt_Production").val(data.Production_Cost);
                        $("#txt_Others").val(data.Other_Cost);

                        var TotalCost = parseFloat(data.Fabric_Cost) + parseFloat(data.Accessory_Cost) + parseFloat(data.Production_Cost) + parseFloat(data.Other_Cost)
                        $("#txt_Total").val(TotalCost.toFixed(0));
                        $("#ddlQuality").val(data.QUALTITY).attr("selected", "selected");

                        $("#HMailKeyNumber").val(key);
                        // $("#HMailStyle").val();
                        //  $("#HMailCompcode").val();
                        $("#HMailOld_BUYER").val(data.BUYER_NAME);
                        $("#HMailOld_Brand").val(data.brand);
                        $("#HMailOld_Style").val();
                        $("#HMailOld_DelvTerms").val(data.del_term);
                        $("#HMailOld_CurrencyType").val(data.Currency_Type);
                        $("#HMailOld_AvgRate").val(data.Avg_Rate);
                        $("#HMailOld_QtyUnit").val(data.Punit);
                        $("#HMailOld_TotalQuantity").val(data.Total_Qty);
                        //  $("#HMailOld_MsgSubject").val();
                        $("#HMailOld_Season").val(data.season);
                        $("#HMailOld_Merchandiser").val(data.MERCHANDISER);
                        $("#HMailOld_ProdMerchandiser").val(data.prodMerchandiser);
                        $("#HMailOld_OrderType").val(data.OrderType);
                        $("#HMailOld_premises").val(data.P_CompCode);
                        $("#HMailOld_Description").val(data.DESCRIPTION);
                        $("#HMailOld_Colour").val(data.COLOUR);
                        $("#HMailOld_FABRIC").val(data.Fabric);
                        $("#HMailOld_Quality").val(data.QUALTITY);
                        // $("#HMailOld_MvQry").val();
                        $("#HMailOld_approx").val(data.Approx);
                        $("#HMailOld_PPRint").val(data.PRINT);

                        $("#TxtFinWidth").val(data.FFin_Width);
                        $("#ddlLab_Test").val(data.Lab_test).find("option:selected");
                        $("#ddlJapan_PO").val(data.Japan_PO).find("option:selected");


                        $("#ddlLining_Used").val((data.b_lin_usd ? 1 : 0)).find("option:selected");

                        $("#txtReqQty").val(data.B_ReqQty);
                        $("#txtTotalQty").val(data.B_TotalQty);

                        //$("#ddlLab_Test").val(data.Lab_test).attr("selected", "selected");
                        //$("#ddlJapan_PO").val(data.Japan_PO).attr("selected", "selected");
                        //$("#ddlLining_Used").val(data.b_lin_usd).attr("selected", "selected");



                        //Bind_PurchasesUnit(data[0]['Iunit'], data[0]['Punit']);
                        //Bind_FabricCoordinatorForTA(data[0]['Fab_Cor']);
                        //Bind_ProductionMerchandiser(data[0]['prodMerchandiser']);
                        //Bind_PDForTA(data[0]['PD_TNA']);
                        //Bind_ManufacturingUnit(data[0]['Manu_From']);
                        //Bind_AccCoordinatorForTA(data[0]['Acc_Cor']);


                        Bind_SamplingMerchandiser(data.MERCHANDISER, data.BUYER_NAME);
                        Bind_AccCoordinatorForTA(data.Acc_Cor);
                        Bind_FabricCoordinatorForTA(data.Fab_Cor);
                        Bind_ProductionMerchandiser(data.prodMerchandiser, data.BUYER_NAME);
                        Bind_PurchasesUnit(data.Iunit, data.Punit);
                        Bind_PDForTA(data.PD_TNA);
                        Bind_ManufacturingUnit(data.Manu_From);


                        //setTimeout(function () {
                        SelectedBind_ProductionMerchandiser(data);
                        // }, 400);

                        GetReqQty();

                        ////************************************

                        clearInterval(myInterval);
                    }, duration);

                    ////**********************************************
                });
                // BindStyleGroup();
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function BindeditableStyleDetail(key, OrderType) {

    var CtrlNo = 0;
    $.ajax(
        {

            type: "GET",
            url: URL + "/BindStyleDetail",

            contentType: "application/json; charset=utf-8",
            async: false,
            data: { Key: JSON.stringify(key) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    CtrlNo += 1;
                    // SelectedStyle(this.STYLE);
                    var rowCount = $('#addedRows tr').length;

                    //if (CtrlNo == rowCount) {
                    //    //addMoreRows(this.form);
                    //    ShowHide(0);
                    //    BindStyleGroup('#', 'DDLstyle' + rowCount);
                    //    SetSetType("PCS", rowCount);
                    //}


                    $("#HMailStyle").val(this.MainStyle);

                    if (this.MainStyle != 0) {
                        $("#RbtnMainstyle" + CtrlNo).prop("checked", true);
                        $("#HMailStyle").val(this.STYLE);
                    }

                    BindMultipleStyle(CtrlNo, this, OrderType);

                    //functionIHadToChange('#DDLstyle' + CtrlNo, this.STYLE, '#txtStyle' + CtrlNo);

                    //$("#DDLstyleType" + CtrlNo).val(this.Style_Type).attr("selected", "selected");
                    //$("#DDLSetType" + CtrlNo).val(this.TYPE).attr("selected", "selected");
                    //$("#TxtQty" + CtrlNo).val(this.QUANTITY);


                });
                // setTimeout(function () {
                var Qty = $("#HQty").val();
                if (Qty == 1 && OrderType == 1) {
                    AutoOpen();
                }
                //  }, 100);



            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindMultipleStyle(CtrlNo, Data, OrderType) {

    functionIHadToChange('#dv_Style' + CtrlNo, Data.STYLE, '#txtStyle' + CtrlNo);

    $("#DDLstyleType" + CtrlNo).val(Data.Style_Type).attr("selected", "selected");
    $("#DDLSetType" + CtrlNo).val(Data.TYPE.trim().toUpperCase()).attr("selected", "selected");
    $("#TxtQty" + CtrlNo).val(Data.QUANTITY);

    $("#txtSplitQty1").val(Data.QUANTITY);

    $('#txtSplitQty1').attr("title", Data.QUANTITY);

    $('#uHeader').text("Split Style - " + Data.QUANTITY);

    $("#TxtSetQty" + CtrlNo).val(Data.NoOfSet);

    if (Data.TYPE.trim().toUpperCase() == "SET")
        $("#TxtSetQty" + CtrlNo).show();

}
function SelectedBind_FabricCoordinatorForTA(FabricCoordinatorForTA) {

    // setTimeout(function () {
    $("#ddlFabricCoordinatorForTA").val(FabricCoordinatorForTA).attr("selected", "selected");
    //}, 1000);
}
function SelectedBind_ProductionMerchandiser(ER) {

    // GetTotalQtyByStylewise();

    //setTimeout(function () {


    //   $("#ddlProductionMerchandiser").val(ER.prodMerchandiser).attr("selected", "selected");
    // $("#ddlPDForTA").val(ER.PD_TNA).attr("selected", "selected");
    // $("#ddlManufacturingUnit").val(ER.Manu_From).attr("selected", "selected");
    //    $("#ddlFabricCoordinatorForTA").val(ER.Fab_Cor).attr("selected", "selected");
    //   $("#ddlAccessoryCoordinatorForTA").val(ER.Acc_Cor).attr("selected", "selected");
    //   $("#ddlSamplingMerchandiser").val(ER.MERCHANDISER).attr("selected", "selected");
    $("#ddlPremises").val(ER.ProdCompCode.toString().trim()).attr("selected", "selected");//ER.CompCode
    // }, 100);

}
function SelectedBind_PDForTA(PDForTA) {

    //setTimeout(function () {
    $("#ddlPDForTA").val(PDForTA).attr("selected", "selected");
    // }, 100);
}
function SelectedBind_ManufacturingUnit(ManufacturingUnit) {

    //setTimeout(function () {
    $("#ddlManufacturingUnit").val(ManufacturingUnit).attr("selected", "selected");
    // }, 100);
}
function SelectedBind_AccCoordinatorForTA(AccessoryCoordinatorForTA) {

    // setTimeout(function () {
    $("#ddlAccessoryCoordinatorForTA").val(AccessoryCoordinatorForTA).attr("selected", "selected");
    //}, 100);
}
function BindBuyerOrderSummary(Key_No) {

    $.ajax(
        {

            type: "GET",
            url: URL + "/FillBuyerOrderStyleSummary",
            contentType: "application/json; charset=utf-8",

            data: { Key_Number: Key_No },
            dataType: "json",
            success: function (response) {

                $.each(response.d, function () {
                    $("#LblShippedQty").text(this.ShippedQty);
                    $("#lblUnShippedQty").text(this.UnShippedQty);
                    $("#lblCancelQty").text(this.CancelQty);
                    $("#lblstatus").text(this.Status);
                    $("#lblHoldQty").text(this.Hold);


                    if ($('#lblstatus').text().toString().trim().toUpperCase() == 'SHIPPED'
                        || $('#lblstatus').text().toString().trim().toUpperCase() == 'CANCELLED' || $('#lblstatus').text().toString().trim().toUpperCase() == 'HOLD')
                        ControlEnableDisable(true);
                    //  else
                    // ControlEnableDisable(false);


                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Sum_BudgetCosts(val) {
    var txt_Fabric = $("#txt_Fabric");
    var txt_Accessory = $("#txt_Accessory");
    var txt_Production = $("#txt_Production");
    var txt_Others = $("#txt_Others");
    var txt_Total = $("#txt_Total");

    // txt_Fabric.val("0");
    if (txt_Fabric.val() == "") { txt_Fabric.val("0"); }
    if (txt_Accessory.val() == "") { txt_Accessory.val("0"); }
    if (txt_Production.val() == "") { txt_Production.val("0"); }
    if (txt_Others.val() == "") { txt_Others.val("0"); }


    var total = parseFloat(txt_Fabric.val()) + parseFloat(txt_Accessory.val()) + parseFloat(txt_Production.val()) + parseFloat(txt_Others.val());
    txt_Total.val(total);

}
function Sum_StyleBudgetCosts(id) {
    var txt_Fabric = $("#lblStyleWiseFabricBud" + id);
    var txt_Accessory = $("#lblStyleWiseAccBud" + id);
    var txt_Production = $("#lblStyleWiseProdBud" + id);
    var txt_Others = $("#lblStyleWiseOtherBud" + id);
    var txt_Total = $("#lblStyleWiseTotalBud" + id);

    // txt_Fabric.val("0");
    if (txt_Fabric.val() == "") { txt_Fabric.val("0"); }
    if (txt_Accessory.val() == "") { txt_Accessory.val("0"); }
    if (txt_Production.val() == "") { txt_Production.val("0"); }
    if (txt_Others.val() == "") { txt_Others.val("0"); }


    var total = parseFloat(txt_Fabric.val()) + parseFloat(txt_Accessory.val()) + parseFloat(txt_Production.val()) + parseFloat(txt_Others.val());
    txt_Total.val(total);

}
function DisplayText3(control) {
    var Txt_Width = $("#TxtWidth");
    var ddlWidth = $("#ddlWidth option:selected").text();

    Txt_Width.val(ddlWidth);
}
function DisplayText4(control) {
    var TxtFinWidth = $("#TxtFinWidth");
    var ddlFinWidth = $("#ddlFinWidth option:selected").text();

    TxtFinWidth.val(ddlFinWidth);
}

function OpenOrderBreakupDialog() {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var DDLstyleType = $("#DDLstyleType" + CtrlNo).val();

    var StyleId = $("#DDLstyle1 option:contains('" + $("#txtStyle" + CtrlNo).val().toString().trim() + "')").attr('value');

    if (StyleId == "0" || StyleId == "") {
        alert("Please select Style first !")
        return;
    }

    var Delterm = $("#ddlDlvTermsPriceDetail").find('option:selected').text();

    //alert("HI")
    var page = "../Order_Breakup/OrderBreakup.aspx?KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBrand").val() + "";
    page = "../Order_Breakup/OrderBreakup.aspx?&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&StyleId=" + StyleId + "&StyleType=" + DDLstyleType + "&Del_term=" + Delterm + "";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            show: 'blind',
            hide: 'blind',
            height: 900,
            width: "1150px",
            title: "Order Breakup"
        });
    $dialog.dialog('open');

}
function OpenSizeBreakupDialog() {

    var page = "../Size_Breakup/Order_Size_Breakup.aspx?Key_Number=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBrand").val() + "";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 800,
            show: 'blind',
            hide: 'blind',
            width: "100%",
            title: "Size Breakup"
        });
    $dialog.dialog('open');

}
function OpenDHTMLDIalog() {

    var DDLstyleType = $("#DDLstyleType" + CtrlNo).val();

    var StyleId = $("#DDLstyle1 option:contains('" + $("#txtStyle" + CtrlNo).val().toString().trim() + "')").attr('value');

    if (StyleId == "0" || StyleId == "") {
        alert("Please select Style first !")
        return;
    }

    var Delterm = $("#ddlDlvTermsPriceDetail").find('option:selected').text();



    ajaxwin = dhtmlwindow.open("ajaxbox", "ajax", "ExportOrder/Entry/Order_Breakup/OrderBreakup.aspx?KeyNo=" + $("#lblkeyNumber").text()
        + "&BuyerId=" + $("#ddlBrand").val() + "&StyleId=" + StyleId + "&StyleType=" + DDLstyleType + "&Del_term=" + Delterm + "", "Order BreakUp", "width=100%,height=660px,left=40px,top=40px,resize=1,scrolling=1")
    ajaxwin.onclose = function () {
        return window.confirm("Close this window?")
    }
}
function StyleDisplayText(control, ControlNo) {


    //var txtStyle = $("#txtStyle" + ControlNo);
    //txtStyle.val($("#DDLstyle" + ControlNo + " option:selected").text());

    var ShowId = ControlNo + 1;
    $('#RbtnMainstyle' + ShowId).attr("disabled", false);
    //$('#txtStyle' + ShowId).attr("disabled", false);
    //$('#DDLstyle' + ShowId).attr("disabled", false);
    $("#dv_Style" + ShowId).jqxComboBox({ disabled: ControlstyleAtr });
    $('#DDLstyleType' + ShowId).attr("disabled", false);
    $('#TxtQty' + ShowId).attr("disabled", false);
    //$('#DDLSetType' + ShowId).attr("disabled", false);
    $('#TxtSetQty' + ShowId).attr("disabled", false);

    var CheckStyle = CheckDuplicatestyle();
    if (CheckStyle == false) {
        return;
    }


    if (ShowId == 5) {
        $("#AddMore").css("visibility", 'visible');
    }

}
function ChecknewStyle(insertStyle, CurrntId) {

    if (insertStyle == '' || insertStyle == '- Select -')
        return;
    var BuyerID = $("#ddlBuyer").val();
    var NewStyle = "'" + insertStyle + "'";

    var cnt = 0;
    var items = $("#dv_Style" + CurrntId).jqxComboBox('getItems');
    $.each(items, function () {
        if (this.label == insertStyle) {
            cnt = 1;
        }
    })

    if (cnt == 1)
        return;


    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckNewStyle",
            contentType: "application/json; charset=utf-8",
            //timeout: 5000,
            data: { Buyer: BuyerID, Stylenew: NewStyle },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    if (this.RecordCount == 0) {
                        $("#dv_Style" + CurrntId).jqxComboBox('close');
                        $("#dialog").data('newstyle', insertStyle);
                        $("#dialog").data('CurrentId', CurrntId);
                        $("#dialog").dialog("open").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
                    }
                    else {


                        $(".selectstyle").jqxComboBox('addItem', { value: this.RecordCount, label: insertStyle });
                        $("#dv_Style" + CurrntId).jqxComboBox('val', this.RecordCount);
                    }
                })
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


}
function CreateNewStyle() {

    //var Allcontrol = [];
    //var alldata = [];
    //Allcontrol = GetStyleTableIds();
    //alldata = GetStyleTableData();

    var Style = $("#dialog").data('newstyle');
    var CurrentId = $("#dialog").data('CurrentId');

    $("#dialog").dialog("close");

    if ($("#ddlBuyer").find("option:selected").val() == 0) {
        alert("Please select Buyer");
        return;
    }

    $.ajax({
        type: 'POST',
        url: URL + '/CreateNewStyle',

        data: "{Style:" + JSON.stringify(Style) + ",BuyerId:" + JSON.stringify($("#ddlBuyer").val()) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            //$('.selectstyle').append($("<option></option>").attr("value", r.d).text($("#txtStyle" + CurrentId).val()));
            //alert("New style Created successfully");

            $(".selectstyle").jqxComboBox('addItem', { value: r.d, label: Style });
            $("#dv_Style" + CurrentId).jqxComboBox('val', r.d);
            alert("New style Created successfully");

        }

    });


    //$("#txtStyle1").val('');
    //for (var i = 0; i < Allcontrol.length; i++) {
    //    $(Allcontrol[i]).val(alldata[i]);
    //    //  alert($(Allcontrol[1]).val());

    //}
}
function GetStyleTableIds() {
    var StyleIds = [];
    var rowCount = $('#addedRows tr').length;

    for (var row = 1; row < rowCount; row++) {
        StyleIds.push($("#txtStyle" + row));
    }
    return StyleIds;
}
function GetStyleTableData() {
    var StyleData = [];
    var rowCount = $('#addedRows tr').length;

    for (var row = 1; row < rowCount; row++) {

        StyleData.push($("#txtStyle" + row).val());
    }

    return StyleData;
}
function BindGridProd(KeyNo) {
    KeyNo = "'" + KeyNo + "'";

    $('#dataGridProd').jqGrid('GridUnload')
    $("#dataGridProd").jqGrid({

        url: URL + "/GetProdGridData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_Number: KeyNo },

        colNames: ['SRNo', 'TYPE', 'VALUE', '', '', ''],
        colModel: [
            { name: 'SRNO', index: 'SRNO', width: 20, align: 'right', editable: false },
            { name: 'Accessory', index: 'Accessory', width: 120, align: 'left', formatter: TxtProdAcc },
            { name: 'Rate', index: 'Rate', align: 'right', width: 40, formatter: TxtProdRate },
            { name: 'ID', index: 'ID', align: 'left', editable: false, hidden: true },
            { name: 'MinRate', index: 'MinRate', align: 'left', editable: false, hidden: true, formatter: TxtMinRate },
            { name: 'Budget_Lock', index: 'Budget_Lock', align: 'left', editable: false, hidden: true },
        ],
        height: 330,
        width: 360,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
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
    })
}
function TxtMinRate(cellvalue, options, rowObject) {
    if (rowObject.Accessory == 'SEWING') {
        return '<label id="lblMinRate-' + options.rowId + '" Name="LblMinSewRate" Style="font-size: 10px;display: contents;">' + cellvalue + '</label>';
    }
    else
        return '<label id="lblMinRate-' + options.rowId + '" Style="font-size: 10px;display: contents;">' + cellvalue + '</label>';
}
function TxtProdRate(cellvalue, options, rowObject) {
    var _Disabled = "";
    if (rowObject.Budget_Lock == 1)
        _Disabled = "disabled=disabled";

    if (rowObject.Accessory == 'SEWING') {

        return '<input type="text" class="TxtProdRate"  Name="txtSewRate" ' + _Disabled + ' id="TxtProdRate-' + options.rowId + '" value="' + cellvalue
            + '"  onkeyup="ChangeRate(this,' + options.rowId + ');" onBlur="validRate(this,' + options.rowId + ');" style="width: 40px;border: 1px solid Grey;text-align:right;font-size: 11px;" onkeypress="return restrictInput(this, event, integerOnly);"/>';
    }
    else
        return '<input type="text" class="TxtProdRate" ' + _Disabled + ' id="TxtProdRate-' + options.rowId + '" value="' + cellvalue + '"  onkeyup="ChangeRate(this,' + options.rowId + ');" style="width: 40px;border: 1px solid Grey;text-align:right;font-size: 11px;" onkeypress="return restrictInput(this, event, integerOnly);"/>';

}
function TxtProdAcc(cellvalue, options, rowObject) {

    if (cellvalue == 'SEWING') {
        var PerMinCost = $("#HPerMinCost").val();
        var CSMV = $("#HSMV").val();
        if (CSMV == "0")
            CSMV = $("#txtStantSMV").val();
        return '<label id="lblProdAcc-' + options.rowId + '" Style="font-size: 10px;display: contents;">' + cellvalue + '</label> (PerMinCost*SMV) <label id="lblbudSMVHead" style="font-size: 10px;display: contents;Color:red;">' + PerMinCost + '*' + CSMV + ' </label>  ';
    }
    else
        return '<label id="lblProdAcc-' + options.rowId + '" Style="font-size: 10px;display: contents;">' + cellvalue + '</label>';

}
function validRate(Ctrl, ROwnO) {
    var MinRate = $("#lblMinRate-" + ROwnO).text();
    var ProdRate = $("#TxtProdRate-" + ROwnO).val();

    //if (parseFloat(MinRate) > parseFloat(ProdRate)) {
    //    alert("Rate Can't be less than " + MinRate);
    //    $("#TxtProdRate-" + ROwnO).val(MinRate);
    //    ChangeRate(Ctrl, ROwnO);
    //}
}
function ChangeRate(Ctrl, ROwnO) {
    var ids = jQuery("#dataGridProd").getDataIDs();

    var totQty = 0;
    for (var i = 0; i < ids.length; i++) {
        var CuurNo = ids[i];
        var RateQty = $("#TxtProdRate-" + CuurNo).val();
        if (typeof RateQty === "undefined" || isNaN(RateQty) || RateQty.trim() == '') {
            RateQty = 0;
        }
        totQty += parseFloat(RateQty);

    }
    $("#txt_Production").val(totQty.toFixed(0));
    Sum_BudgetCosts(0);
}
function BindGridAcc(KeyNo) {

    KeyNo = "'" + KeyNo + "'";


    $('#dataGridAcc').jqGrid('GridUnload')
    $("#dataGridAcc").jqGrid({

        url: URL + "/GetAccGridData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_Number: KeyNo },

        colNames: ['SRNo', 'TYPE', 'VALUE', '', 'To Be Confirm', ''],
        colModel: [
            { name: 'SRNO', index: 'SRNO', width: 30, align: 'right', editable: false },
            { name: 'Accessory', index: 'Accessory', width: 100, align: 'left', editable: false },
            { name: 'Rate', index: 'Rate', align: 'right', width: 55, formatter: TxtAccRate },
            { name: 'Approx', index: 'Approx', align: 'right', width: 110, formatter: TxtAccApprox },
            { name: 'ConfirmDt', index: 'ConfirmDt', align: 'right', width: 110, formatter: TxtAccConfirmDt },
            { name: 'ID', index: 'ID', align: 'left', editable: false, hidden: true },
        ],
        height: 330,
        width: 360,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        cmTemplate: { sortable: false },
        loadComplete: function () {
            $('.C_Acc_Approx').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $("input:text").focus(function () { $(this).select(); });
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

function TxtAccApprox(cellvalue, options, rowObject) {

    var ddl = '<select id="ddlAcc_Approx-' + options.rowId + '" style="width: 85px;margin-bottom: 0px;" onchange="AccApprox_Change(' + options.rowId + ')"  > '

    if (rowObject.Approx == 1)
        ddl += '<option value="1" selected="selected" > Approx </option> '
    else
        ddl += '<option value="1" > Approx </option> '

    if (rowObject.Approx == 0)
        ddl += '<option value="0" selected="selected" > Confirm </option> '
    else
        ddl += '<option value="0" > Confirm </option> '

    ddl += '</select> '
    return ddl;
}

function AccApprox_Change(rowId) {
    var ddlAcc_Approx = $("#ddlAcc_Approx-" + rowId).find("option:selected").val();
    if (ddlAcc_Approx == "1")
        $("#txtAcc_ConfirmDt-" + rowId).show();
    else
        $("#txtAcc_ConfirmDt-" + rowId).hide();
}

function TxtAccConfirmDt(cellvalue, options, rowObject) {
    var css = "";
    if (rowObject.Approx == 0)
        css = "display:none;";

    var status = "";
    if (rowObject.Rate != 0)
        status = "disabled";

    var ddl = '<input type="text" id="txtAcc_ConfirmDt-' + options.rowId + '" style="width: 75px;' + css + '"  ' + status + '  title="To Be Confirm" class="C_Acc_Approx"   /> '
    return ddl;
}

function TxtAccRate(cellvalue, options, rowObject) {
    var status = "";
    //if (cellvalue != 0)
    //    status = "disabled";

    return '<input type="text" class="TxtAccRate" id="TxtAccRate-' + options.rowId + '" value="' + cellvalue + '"  ' + status + ' onkeyup="ChangeAccRate(this,'
        + options.rowId + ');" style="width: 30px;border: 1px solid Grey;text-align:right;font-size: 11px;" onkeypress="return restrictInput(this, event, integerOnly);" />';
}

function ChangeAccRate(Ctrl, ROwnO) {
    var ids = jQuery("#dataGridProd").getDataIDs();

    var totQty = 0;
    for (var i = 0; i < ids.length; i++) {
        var CuurNo = ids[i];
        var RateQty = $("#TxtAccRate-" + CuurNo).val();

        if (typeof RateQty === "undefined" || isNaN(RateQty) || RateQty.trim() == '') {
            RateQty = 0;
        }
        totQty += parseFloat(RateQty);

    }
    $("#txt_Accessory").val(totQty.toFixed(0));
    Sum_BudgetCosts(0);
}
function BindGridOther(KeyNo) {

    KeyNo = "'" + KeyNo + "'";

    $('#dataGridOther').jqGrid('GridUnload')
    $("#dataGridOther").jqGrid({

        url: URL + "/GetOtherGridData",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_Number: KeyNo },

        colNames: ['SRNo', 'TYPE', 'VALUE', '', ''],
        colModel: [
            { name: 'SRNO', index: 'SRNO', width: 40, align: 'right', editable: false },
            { name: 'Accessory', index: 'Accessory', width: 120, align: 'left', editable: false },
            { name: 'Rate', index: 'Rate', align: 'right', width: 70, formatter: TxtOtherRate },
            { name: 'ID', index: 'ID', align: 'left', editable: false, hidden: true },
            { name: 'Budget_Lock', index: 'Budget_Lock', align: 'left', editable: false, hidden: true },

        ],

        height: 330,
        width: 360,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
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
function TxtOtherRate(cellvalue, options, rowObject) {
    var _Disabled = "";
    if (rowObject.Budget_Lock == 1)
        _Disabled = "disabled=disabled";

    return '<input type="text" class="TxtOtherRate" ' + _Disabled + ' id="TxtOtherRate-' + options.rowId + '" value="' + cellvalue + '"  onkeyup="ChangeOtherRate(this,' + options.rowId + ');" style="width: 40px;border: 1px solid Grey;text-align:right;font-size: 11px;" onkeypress="return restrictInput(this, event, integerOnly);"/>';

}
function ChangeOtherRate(Ctrl, ROwnO) {
    var ids = jQuery("#dataGridProd").getDataIDs();

    var totQty = 0;
    for (var i = 0; i < ids.length; i++) {
        var CuurNo = ids[i];
        var RateQty = $("#TxtOtherRate-" + CuurNo).val();
        if (typeof RateQty === "undefined" || isNaN(RateQty) || RateQty.trim() == '') {
            RateQty = 0;
        }
        totQty += parseFloat(RateQty);

    }
    $("#txt_Others").val(totQty.toFixed(0));
    Sum_BudgetCosts(0);
}
function BindAllDropDown() {

    // if ($("#lblkeyNumber").text() == '') {
    //  }

    // Bind_Fabric(0);

    //var duration = 1000;
    //var myIntervalFabric = setInterval(function () {
    //    duration = 100000;
    //    Bind_Fabric(0);
    //    clearInterval(myIntervalFabric);
    //}, duration);

    //duration = 1000;
    //var myIntervalPrint = setInterval(function () {
    //    duration = 100000;
    //    Bind_Print('', 0);
    //    clearInterval(myIntervalPrint);
    //}, duration);

    //duration = 1000;
    //var myIntervalColour = setInterval(function () {
    //    Bind_Colour('', 0);
    //    duration = 100000;
    //    clearInterval(myIntervalColour);
    //}, duration);

    var duration = 100;
    var myIntervalFabric = setInterval(function () {
        duration = 100;
        Bind_Fabric(0);
        clearInterval(myIntervalFabric);
    }, duration);

    duration = 100;
    var myIntervalPrint = setInterval(function () {
        duration = 100;
        Bind_Print('', 0);
        clearInterval(myIntervalPrint);
    }, duration);

    duration = 100;
    var myIntervalColour = setInterval(function () {
        Bind_Colour('', 0);
        duration = 100;
        clearInterval(myIntervalColour);
    }, duration);


    BindBuyer();
    BindBOMPremises();
    ////  BindSeason(1); Off
    BindGarmentDes();
    BindAGDesc();
    BindTypeOfGaremnts();

    Bind_ColourType();

    Bind_ConsuptionUnit();
    //////Bind_PurchasesUnit(); Off

    Bind_Process();
    Bind_WashProcess();

    Bind_Country();
    Bind_PreferredSupplier();

    Bind_Premises();
    BindStyle_Cordinator();

    //Bind_SamplingMerchandiser();
    //Bind_PDForTA('0');

    //Bind_FabricCoordinatorForTA('0');
    //Bind_ProductionMerchandiser('0');
    //Bind_AccCoordinatorForTA('0');

    Bind_ManufacturingUnit('0');

    BindCatForPCDCal();

    ////////  Bind_TemplateName(); Off
    Bind_Currency();


    $('#txtPCd').datepicker({ dateFormat: 'dd-M-yy' });
    //  $('#txtPCd').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");  Off

    $('#TxtEndPCD').datepicker({ dateFormat: 'dd-M-yy' });
    // $('#TxtEndPCD').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0"); Off

    $('#span_quality').hide();

    $('#rdConfirmed').click(function () {
        $('#txtOrderDate').datepicker("show");
    });

    $('#txtRateConfirm_date').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#txtOrderDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: -10,
        maxDate: 0,
    }).datepicker("setDate", "0");

    $('#txtDeliveryDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: 2,
        //   maxDate: 0,
    }).datepicker("setDate", "0");

    //var Fdate = $.datepicker.formatDate('d-M-yy', $("#txtOrderDate").val() );
    //var Tdate = $.datepicker.formatDate('d-M-yy', $("#txtDeliveryDate").val() );

    //alert(Fdate);

    //$('#txtBulkFabricExpected').datepicker({ dateFormat: 'dd-M-yy', minDate: Fdate, maxDate: Tdate });
    //$('#txtDocketHO').datepicker({ dateFormat: 'dd-M-yy', minDate: Fdate, maxDate: Tdate });   

    $('#txtBulkFabricExpected').datepicker({
        dateFormat: 'dd-M-yy', startDate: new Date('2019-1-5'),
        endDate: new Date('2019-1-12')
    });
    $('#txtDocketHO').datepicker({
        dateFormat: 'dd-M-yy', startDate: new Date('2019-1-5'),
        endDate: new Date('2019-1-12')
    });

    $('#txtHouseDate').datepicker({ dateFormat: 'dd-M-yy' });
    $('#txtHouseDate').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");
}

function OpenBudgeting(index, styleindex) {

    var keyNumber = $("#HAddEdit").val();
    if (keyNumber == '')
        return;

    var Style = 0;

    if (styleindex != 0)
        Style = $("#lblStyleWise" + styleindex).attr("title");

    var page = "";
    if (index == 1)
        page = "../Budgeting/BudgetingJS.aspx?Type=A&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&Style=" + Style + "";
    if (index == 2)
        page = "../Budgeting/BudgetingJS.aspx?Type=F&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&Style=" + Style + "";
    if (index == 3)
        page = "../Budgeting/BudgetingJS.aspx?Type=P&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&Style=" + Style + "";
    if (index == 4)
        page = "../Budgeting/BudgetingJS.aspx?Type=O&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&Style=" + Style + "";
    if (index == 5)
        page = "../Budgeting/BudgetingJS.aspx?&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBrand").val() + "&Style=" + Style + "";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 550,
            width: 1030,
            position: ['center', 'center'],
            title: "Budgeting",
            id: "DialogBudgeting",
            beforeClose: function () {
                GetBudgeting();
                //    var CloaseFlg = $(this).children('iframe').contents().find('body');

                //    var CheckBud = CheckBudgeting();
                //    var Bnumber = CheckBud.replace(/[^0-9]/g, '')
                //    if (Bnumber== 0) {
                //        alert('You can`t leave page without saving all Material(Fabric,Accessory,Production,Other) !');

                //        return false;


                //    }
            }

        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function OpenAddProcess() {

    var keyNumber = $("#HAddEdit").val();

    if (keyNumber == '')
        return;

    var page = "";
    page = "../BOM/Fabric/Default/ImportDetails.aspx?ChangeMasterPage=true&Key_Number=" + $("#lblkeyNumber").text() + "";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 550,
            width: 1100,
            position: ['center', 'center'],
            title: "Add Process",
            id: "DialogAddProcess",
        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function OpenBreakUp(CtrlNo, index) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;


    var page = "";


    var DDLstyleType = $("#DDLstyleType" + CtrlNo).val();

    var StyleId = $("#dv_Style" + CtrlNo).jqxComboBox('getSelectedItem').value;// $("#DDLstyle" + CtrlNo).find("option:selected").val();

    //var StyleId = $("#DDLstyle1 option:contains('" + $("#txtStyle" + CtrlNo).val().toString().trim() + "')").attr('value');

    if (StyleId == "0" || StyleId == "") {
        alert("Please select Style first !")
        return;
    }

    var Delterm = $("#ddlDlvTermsPriceDetail").find('option:selected').text();
    var $dialog
    if (index == 1) { //Order  Breakup
        page = "../Order_Breakup/OrderBreakup.aspx?&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&StyleId=" + StyleId + "&StyleType=" + DDLstyleType + "&Del_term=" + Delterm + "";
        $dialog = $('<div id="DialogOrderBreakup"></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                resizable: false,
                position: ['center', 'center'],
                height: 590,
                width: "1150px",
                title: (index == 1 ? "Order Breakup" : "Size Breakup"),
                id: "DialogOrderBreakup",
                beforeClose: function () {
                    var CloaseFlg = $(this).children('iframe').contents().find('body');
                    var HLoseFlag = CloaseFlg.find("#HLoseFlag");
                    if ($(HLoseFlag).val() == 1) {
                        $("#Lblmsg").text('Are you sure leave page without saving data  ?');

                        $("#DVConfirm").dialog({
                            title: "Warning !",
                            width: 235,
                            height: 140,
                            resizable: false,
                            modal: true,
                            autoOpen: true,
                            buttons: {
                                "Confirm": function () {
                                    $(HLoseFlag).val(0);
                                    $dialog.dialog('close');
                                    $('#DVConfirm').dialog("close");

                                },
                                "Cancel": function () {
                                    $('#DVConfirm').dialog("close");
                                    return false;


                                }
                            }, position: ['center', 'center']

                        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                        return false;

                    }
                }
            });


    }
    if (index == 2) { //Size Breakup
        page = "../Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&StyleId=" + StyleId + "&StyleType=" + DDLstyleType + "";
        $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                resizable: false,
                position: ['center', 'center'],
                //show: 'blind',
                //hide: 'blind',
                height: 500,
                width: "87%",
                title: (index == 1 ? "Order Breakup" : "Size Breakup"),

            });
    }

    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function BindStyle(Type) {
    var BuyerID = $("#ddlBuyer").find("option:selected").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: {
                BuyerID: JSON.stringify(BuyerID), FilterText: JSON.stringify(''), KeyNO: JSON.stringify('')
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                if (Type == 1)
                    $(".splitStyle").jqxComboBox({ selectedIndex: 0, source: sou, displayMember: "StyleNo", valueMember: "Id", width: 170, height: 25 });
                if (Type == 2) {
                    $("#dv_MainStyle").jqxComboBox({ selectedIndex: 0, source: sou, displayMember: "StyleNo", valueMember: "Id", width: 220, height: 30 });

                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function OpenGroupStyle() {

    if ($("#ddlBuyer").find("option:selected").val() == "0") {
        alert("Select Buyer");
        return;
    }

    $("#txtBuyer").val($("#ddlBuyer").find("option:selected").text());

    BindMainStyle(1, 0);

    $("#DVGroupStyle").dialog({
        autoOpen: true,
        modal: true,
        resizable: false,
        position: ['center', 'center'],
        //show: 'blind',
        //hide: 'blind',
        height: 300,
        width: 380,
        title: "",
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");



    if ($("#HFRStyleNo").val() != "") {
        BindMainStyle(2, $("#HMain_Key_Number").val());
        $("#dv_KeyNo").jqxComboBox('val', $("#HMain_Key_Number").val());
    }

    $("#btnUpdateMainStyle").click(function () {

        if ($('#btnUpdateMainStyle').val() != "Import") {

            var KeyNo = $("#lblkeyNumber").text();
            var MainKeyNo = $("#dv_KeyNo").jqxComboBox('getSelectedItem').value;

            if (MainKeyNo == "")
                return;

            $("#Lblmsg").text('Do you want update Main Style ?');
            $("#DVConfirm").dialog({
                title: "Confirm !",
                width: 235,
                height: 140,
                resizable: false,
                modal: true,
                autoOpen: true,
                buttons: {
                    "Confirm": function () {
                        $.ajax({
                            type: "GET",
                            url: URL + "/UpdateMainStyle",
                            contentType: "application/json; charset=utf-8",
                            data: {
                                KeyNo: JSON.stringify(KeyNo), MainKeyNo: JSON.stringify(MainKeyNo)
                            },
                            dataType: "json",
                            async: false,
                            success: function (response) {
                                var sou = response.d;
                                if (sou != "") {
                                    $("#HFRStyleNo").val($("#dv_MainStyle").jqxComboBox('getSelectedItem').value);
                                    alert(sou);
                                }
                                else
                                    alert("Check Key No");
                            },
                            failure: function (errMsg) {
                                $('#errorMessage').text(errMsg);
                            }
                        });
                        $('#DVConfirm').dialog("close");
                    },
                    "Cancel": function () {
                        $('#DVConfirm').dialog("close");
                    }
                }, position: ['center', 'center']

            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

        }
        else {
            $('#DVGroupStyle').dialog("close");
            var KeyNo = $("#dv_KeyNo").jqxComboBox('getSelectedItem').value;
            // ShowUpdatePanel();
            BindEditableFields(KeyNo);
            BindBOMPremises();
            ShowHide(0);
            ControlEnableDisable(false);

            $("#btn_Save").show();

            $(".selectstyle").jqxComboBox('val', 0);

            var rowCount = $('#addedRows tr').length;

            for (var i = 2; i < rowCount; i++) {

                $('#RbtnMainstyle' + i).attr("disabled", false);
                $("#dv_Style" + i).jqxComboBox({ disabled: false });
                $('#DDLstyleType' + i).attr("disabled", false);
                $('#TxtQty' + i).attr("disabled", false);
                $('#TxtSetQty' + i).attr("disabled", false);
                $('#OrdBreakup' + i).attr("disabled", false);
                $("#AddMore").css("visibility", 'hidden');
            }


            $('#txtOrderDate').datepicker({
                dateFormat: 'dd-M-yy',
                minDate: -10,
                maxDate: 0,
            }).datepicker("setDate", "0");

        }
    });

    $("#dv_MainStyle").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindMainStyle(2, item.value);
            }
        }
    })

    var ratings = document.getElementsByName("RbtnMainstyle");
    for (var i = 0; i < ratings.length; i++) {
        if (ratings[i].checked) {
            rating = ratings[i];
            var controlId = i + 1;

            $("#txtStyle").val($("#dv_Style" + controlId).jqxComboBox('getSelectedItem').label);
        }
    }
}
function BindMainStyle(Type, Style) {
    var BuyerID = $("#ddlBuyer").find("option:selected").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindMainStyleAndKey",
            contentType: "application/json; charset=utf-8",
            data: {
                BuyerID: JSON.stringify(BuyerID), FilterText: JSON.stringify(''), KeyNO: JSON.stringify('')
                , MainStyle: JSON.stringify(1), StyleID: JSON.stringify(Style)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                var sou = response.d;
                if (Type == 1) {
                    $("#dv_MainStyle").jqxComboBox({ selectedIndex: 0, source: sou, displayMember: "StyleNo", valueMember: "Id", width: 220, height: 30 });
                    $("#dv_KeyNo").jqxComboBox({ disabled: false, width: 220, height: 30 });

                    $("#dv_MainStyle").jqxComboBox('val', $("#HFRStyleNo").val());
                }
                if (Type == 2) {
                    $("#dv_KeyNo").jqxComboBox({ selectedIndex: 0, source: sou, displayMember: "StyleNo", valueMember: "Id", width: 220, height: 30 });
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function OpenSplit() {
    $("#DVStyleSplit").dialog({
        autoOpen: true,
        modal: true,
        resizable: false,
        position: ['center', 'center'],
        //show: 'blind',
        //hide: 'blind',
        height: 300,
        width: 380,
        title: "",
    });

    //$('#txtSplitStyle1').val($("#txtStyle1").val());
    $('#txtSplitStyle1').val($("#dv_Style1").jqxComboBox('getSelectedItem').label);

    $('#DDLSplitStyleType1').find("option:selected").val($('#DDLstyleType1').find("option:selected").val());

    BindStyle(1);

    $("#btnSplit").click(function () {
        var SplitStyleType1 = $('#DDLSplitStyleType1').find("option:selected").val();
        var SplitStyleType2 = $('#DDLSplitStyleType2').find("option:selected").val();
        var SplitStyleType3 = $('#DDLSplitStyleType3').find("option:selected").val();
        var SplitStyleType4 = $('#DDLSplitStyleType4').find("option:selected").val();
        var SplitStyleType5 = $('#DDLSplitStyleType5').find("option:selected").val();

        if (SplitStyleType1 != "" && (SplitStyleType1 == SplitStyleType2 || SplitStyleType1 == SplitStyleType3
            || SplitStyleType1 == SplitStyleType4 || SplitStyleType1 == SplitStyleType5)) {
            alert("Size Type Can'not be same");
            return;
        }
        else if (SplitStyleType2 != "" && (SplitStyleType2 == SplitStyleType1 || SplitStyleType2 == SplitStyleType3
            || SplitStyleType2 == SplitStyleType4 || SplitStyleType2 == SplitStyleType5)) {
            alert("Size Type Can'not be same");
            return;
        }
        else if (SplitStyleType3 != "" && (SplitStyleType3 == SplitStyleType1 || SplitStyleType3 == SplitStyleType2
            || SplitStyleType3 == SplitStyleType4 || SplitStyleType3 == SplitStyleType5)) {
            alert("Size Type Can'not be same");
            return;
        }
        else if (SplitStyleType4 != "" && (SplitStyleType4 == SplitStyleType1 || SplitStyleType4 == SplitStyleType2
            || SplitStyleType4 == SplitStyleType3 || SplitStyleType4 == SplitStyleType5)) {
            alert("Size Type Can'not be same");
            return;
        }
        else if (SplitStyleType5 != "" && (SplitStyleType5 == SplitStyleType1 || SplitStyleType5 == SplitStyleType2
            || SplitStyleType5 == SplitStyleType3 || SplitStyleType5 == SplitStyleType4)) {
            alert("Size Type Can'not be same");
            return;
        }

        var SplitQty1 = $("#txtSplitQty1").val();
        var SplitQty2 = $("#txtSplitQty2").val();
        var SplitQty3 = $("#txtSplitQty3").val();
        var SplitQty4 = $("#txtSplitQty4").val();
        var SplitQty5 = $("#txtSplitQty5").val();

        var Style1 = $("#DDLstyle1").find("option:selected").val();
        var Style2 = $("#dv_SplitStyle2").jqxComboBox('val');
        var Style3 = $("#dv_SplitStyle3").jqxComboBox('val');
        var Style4 = $("#dv_SplitStyle4").jqxComboBox('val');
        var Style5 = $("#dv_SplitStyle5").jqxComboBox('val');

        if (Style2 != 0 && (SplitQty2 == "" || SplitQty2 == "0")) {
            alert("Enter Style Qty");
            return;
        }

        if (Style3 != 0 && (SplitQty3 == "" || SplitQty3 == "0")) {
            alert("Enter Style Qty");
            return;
        }

        if (Style4 != 0 && (SplitQty4 == "" || SplitQty4 == "0")) {
            alert("Enter Style Qty");
            return;
        }

        if (Style5 != 0 && (SplitQty5 == "" || SplitQty5 == "0")) {
            alert("Enter Style Qty");
            return;
        }


        if (Style2 == 0 && (SplitQty2 != "" && SplitQty2 != "0")) {
            alert("Select Style ");
            return;
        }

        if (Style3 == 0 && (SplitQty3 != "" && SplitQty3 != "0")) {
            alert("Select Style ");
            return;
        }

        if (Style4 == 0 && (SplitQty4 != "" && SplitQty4 != "0")) {
            alert("Select Style ");
            return;
        }

        if (Style5 == 0 && (SplitQty5 != "" && SplitQty5 != "0")) {
            alert("Select Style ");
            return;
        }

        var KeyNo = $("#lblkeyNumber").text();

        $("#btnSplit").hide();
        $.ajax({
            type: "GET",
            url: URL + "/SplitStyle",
            contentType: "application/json; charset=utf-8",
            timeout: 5000,
            data: {
                KeyNo: JSON.stringify(KeyNo),
                StyleID_1: JSON.stringify(Style1), Qty_1: JSON.stringify(SplitQty1), StyleType_1: JSON.stringify(SplitStyleType1),
                StyleID_2: JSON.stringify(Style2), Qty_2: JSON.stringify(SplitQty2), StyleType_2: JSON.stringify(SplitStyleType2),
                StyleID_3: JSON.stringify(Style3), Qty_3: JSON.stringify(SplitQty3), StyleType_3: JSON.stringify(SplitStyleType3),
                StyleID_4: JSON.stringify(Style4), Qty_4: JSON.stringify(SplitQty4), StyleType_4: JSON.stringify(SplitStyleType4)
            },
            dataType: "json",
            success: function (response) {
                alert(response.d);
                //$.each(response.d, function () {
                //    $("#LblMaxOrderPrice").text(this.Ord_rate);
                //});
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


    })

    //var dataAdapter = new $.jqx.dataAdapter(sou);


    //$("#dv_SplitStyle2").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {

    //           // $("#selectionlog").empty();
    //            var items = $("#dv_SplitStyle2").jqxComboBox('getCheckedItems');
    //            var checkedItems = "";
    //            $.each(items, function (index) {
    //                checkedItems += this.value + ", ";
    //            });
    //            alert(checkedItems);
    //           // $("#selectionlog").append(checkedItems);

    //        }
    //    }
    //});
}
function QtyChange(id) {

    var Qty1 = $("#txtSplitQty1").attr("title");
    var Qty2 = $("#txtSplitQty2").val();
    var Qty3 = $("#txtSplitQty3").val();
    var Qty4 = $("#txtSplitQty4").val();

    var Qty = (parseInt(Qty2 == "" ? "0" : Qty2) + parseInt(Qty3 == "" ? "0" : Qty3) + parseInt(Qty4 == "" ? "0" : Qty4))

    if (parseInt(Qty1) < Qty) {
        alert("Qty can't be exceed Order Qty");
        $("#txtSplitQty" + id).val(0);
        return;
    }
    else {
        $("#txtSplitQty1").val(parseInt(Qty1) - Qty);
    }

}
function OpenPopup(OpenType) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var page = "";
    var StyleId = "";
    var StyleName = "";
    var title = "";

    var ratings = document.getElementsByName("RbtnMainstyle");
    for (var i = 0; i < ratings.length; i++) {
        if (ratings[i].checked) {

            rating = ratings[i];
            var controlId = i + 1;
            //var CtrtlDDLStyle = "#DDLstyle" + controlId;
            //var CtrtlTxtStyle = "#txtStyle" + controlId;
            //StyleId = $(CtrtlDDLStyle + " option:contains('" + $(CtrtlTxtStyle).val().toString().trim() + "')").attr('value');
            StyleId = $("#dv_Style" + controlId).jqxComboBox('getSelectedItem').value
            StyleName = $("#dv_Style" + controlId).jqxComboBox('getSelectedItem').label
        }
    }
    //  var StyleId = $("#DDLstyle1 option:contains('" + $("#txtStyle" + CtrlNo).val().toString().trim() + "')").attr('value');
    if (OpenType == 1) {
        title = "BOM";
        page = "../BOM/Fabric/Default/Fabric_Default_New.aspx?Key_Number=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&RepType=0&StyleId=" + StyleId + "";
    }
    if (OpenType == 2) {
        title = "Import Attachment";
        page = "/UploadDocument/UploadDocNew.aspx?KeyNo=" + $("#lblkeyNumber").text() + "&StyleNo=" + StyleId + "&StyleName=" + StyleName + "&GroupName=Import";
    }

    var $dialog = $('<div Style="padding:0px !important "></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            resizable: false,
            position: ['center', 'center'],
            //show: 'blind',
            //hide: 'blind',
            height: 690,
            width: "100%",
            minWidth: "1000",
            maxWidth: "1100",
            title: "<span Style='padding-left:10px  !important;'>" + title + "</span>",
            beforeClose: function () {
                if (OpenType == 1) {
                    var CloaseFlg = $(this).children('iframe').contents().find('body');
                    var HLoseFlag = CloaseFlg.find("#HLoseFlag");
                    if ($(HLoseFlag).val() == 1) {
                        $("#Lblmsg").text('Are you sure leave page without saving data  ?');

                        $("#DVConfirm").dialog({
                            title: "Warning !",
                            width: 260,
                            height: 140,
                            resizable: false,
                            modal: true,
                            autoOpen: true,
                            buttons: {
                                "Confirm": function () {
                                    $(HLoseFlag).val(0);
                                    $dialog.dialog('close');
                                    $('#DVConfirm').dialog("close");

                                },
                                "Cancel": function () {
                                    $('#DVConfirm').dialog("close");
                                    return false;


                                }
                            }, position: ['center', 'center']

                        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

                        return false;

                    }
                }
            }
        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "7px !important").css("font-family", "Calibri");
}
function functionIHadToChange(element, value, OutPutCtrl) {
    $(element).jqxComboBox('val', value);
    //setTimeout(function () {
    //    $(element).val(value).attr("selected", "selected");
    //    $(element).find("option").filter(function () {
    //        if ($(this).val() == value)
    //            $(OutPutCtrl).val($(this).text());
    //    });
    //}, 2000);
}
function SelectedStyle(Style) {
    //setTimeout(function () {
    //    $("#DDLstyle1").val(Style).attr("selected", "selected");

    //    $("#DDLstyle1").find("option").filter(function () {
    //        if ($(this).val() == Style)
    //            $('#txtStyle1').val($(this).text());

    //    })
    //}, 2000);
}
function CheckDuplicatestyleType() {
    var rowCount = $('#addedRows tr').length;
    var total = 0;
    for (var row = 1; row < rowCount; row++) {
        var StyleType = $("#DDLstyleType" + row).val();

        for (var i = row + 1; i < rowCount; i++) {
            var CheckStyle = $("#DDLstyleType" + i).val();
            if (StyleType == CheckStyle && StyleType != "") {
                $("#DDLstyleType" + i).val('');
                alert("Duplicate Style Type not allowed !");
                return;
            }
        }
    }
}

function CheckDuplicatestyle() {

    var rowCount = $('#addedRows tr').length;
    var total = 0;
    for (var row = 1; row <= 5; row++) {

        var StyleID = "0";
        if ($("#dv_Style" + row).jqxComboBox('getSelectedItem') != null)
            StyleID = $("#dv_Style" + row).jqxComboBox('getSelectedItem').value;

        //  var StyleID = $("#dv_Style" + row).jqxComboBox('getSelectedItem').value;
        for (var i = row + 1; i <= 5; i++) {

            var CheckStyle = '0';
            if ($("#dv_Style" + i).jqxComboBox('getSelectedItem') != null)
                CheckStyle = $("#dv_Style" + i).jqxComboBox('getSelectedItem').value;

            // var CheckStyle = $("#dv_Style" + i).jqxComboBox('getSelectedItem').value;

            if (StyleID == CheckStyle && StyleID != 0) {
                alert("Duplicate Style Type not allowed !");
                return false;
            }
        }
    }
    return true;

    //var rowCount = $('#addedRows tr').length;
    //var total = 0;

    //for (var row = 1; row < rowCount; row++) {
    //    //var StyleType = $("#DDLstyle" + row).val();
    //    var MainCtrtlDDLStyle = "#DDLstyle" + row;
    //    var MainCtrtlTxtStyle = "#txtStyle" + row;
    //    var MainStyleId = $(MainCtrtlDDLStyle + " option:contains('" + $(MainCtrtlTxtStyle).val().toString().trim() + "')").attr('value');
    //    var MainStyleType = $("#DDLstyleType" + row).val();

    //    for (var i = 1 ; i < rowCount; i++) {
    //        if (row == i)
    //            continue;

    //        var CtrtlDDLStyle = "#DDLstyle" + i;
    //        var CtrtlTxtStyle = "#txtStyle" + i;
    //        var CheckStyleId = $(CtrtlDDLStyle + " option:contains('" + $(CtrtlTxtStyle).val().toString().trim() + "')").attr('value');

    //        var CheckedStyleType = $("#DDLstyleType" + i).val();
    //        var QtyVal = $("#TxtQty" + i).val();
    //        if ($(CtrtlTxtStyle).val().toString().trim() != '' && (QtyVal != '' || QtyVal != '0')) {


    //            // if ((MainStyleId == CheckStyleId) && (CheckedStyleType.trim().toUpperCase() == MainStyleType.trim().toUpperCase()) && (MainStyleId != "" && MainStyleId != "0")) {
    //            if ((MainStyleId == CheckStyleId) && (MainStyleId != "" && MainStyleId != "0")) {

    //                $(CtrtlTxtStyle).val('');
    //                $(CtrtlDDLStyle).val(0).find('option:selected');

    //                alert("Duplicate Style  not allowed !");
    //                return false;
    //            }
    //        }
    //    }
    //}
}

function storeTblValues(KeyNo, SaveType) {

    var TableData = new Array();
    var rowCount = $('#addedRows tr').length;
    var MainStyle = document.getElementsByName("RbtnMainstyle");
    var rdOrderType = $("input[name='rdOrderType']:checked").val();
    var txtOrderDate = $("#txtOrderDate").val();
    var ddlBuyer = $("#ddlBuyer").find("option:selected").val();
    var BuyerName = $("#ddlBuyer option:selected").text();
    var ddlBrand = $("#ddlBrand").find("option:selected").val();
    var ddlDivision = $("#ddlDivision").find("option:selected").val();
    var ddlSeason = $("#ddlSeason").find("option:selected").val();
    var ddlGarmentDes = $("#ddlGarmentDes").find("option:selected").val();
    var txtStantSMV = $("#txtStantSMV").val();
    var ddlBOMPremises = $("#ddlBOMPremises").find("option:selected").val();
    var RbtnMainstyle1 = $("#RbtnMainstyle1").val();


    var DDLstyle1 = "0";
    if ($("#dv_Style1").jqxComboBox('getSelectedItem') != null) {
        DDLstyle1 = $("#dv_Style1").jqxComboBox('val');
    }


    //    var DDLstyle1 = $("#dv_Style1").jqxComboBox('getSelectedItem').value;// $("#DDLstyle1").val();

    var TxtQty1 = $("#TxtQty1").val();
    var ddlAgeGroup = $("#ddlAgeGroup").find("option:selected").val();
    var ddlTypeOfGaremnts = $("#ddlTypeOfGaremnts").val();
    var ddlSegments = $("#ddlSegments").find("option:selected").val();
    var rblLadiesGirlsKidsMens = $("input[name='rblLadiesGirlsKidsMens']:checked").val();
    var ddlCatForPCDCal = $("#ddlCatForPCDCal").find("option:selected").val();

    var ddlFabric = "0";
    if ($("#dv_Fabric").jqxComboBox('getSelectedItem') != null) {
        ddlFabric = $("#dv_Fabric").jqxComboBox('val');
    }

    var ddlPrint = "0";
    if ($("#dv_Print").jqxComboBox('getSelectedItem') != null) {
        ddlPrint = $("#dv_Print").jqxComboBox('val');
    }

    var ddlColour = "0";
    if ($("#dv_Colour").jqxComboBox('getSelectedItem') != null) {
        ddlColour = $("#dv_Colour").jqxComboBox('val');
    }




    //  var ddlFabric = $("#dv_Fabric").jqxComboBox('getSelectedItem').value; // $("#ddlFabric").find("option:selected").val();
    //  var ddlPrint = $("#dv_Print").jqxComboBox('getSelectedItem').value; // $("#ddlPrint").find("option:selected").val();
    // var ddlColour = $("#dv_Colour").jqxComboBox('getSelectedItem').value; // $("#ddlColour").find("option:selected").val();

    var ddlQuality = $("#ddlQuality").find("option:selected").val();
    var ddlColourType = $("#ddlColourType").find("option:selected").val();
    var TxtWidth = $("#TxtWidth").val();
    var txt_CuttingAvg = $("#txt_CuttingAvg").val();
    var ddlPurchaseType = $("#ddlPurchaseType").find("option:selected").val();
    var ddlConsumptionUOM = $("#ddlConsumptionUOM").find("option:selected").val();
    var ddlPurchaseUOM = $("#ddlPurchaseUOM").find("option:selected").val();
    var txtGarmentDesc = $("#txtGarmentDesc").val();
    var ddlProcess = $("#ddlProcess").find("option:selected").val();
    var txt_GSM = $("#txt_GSM").val();
    var txtReqQty = $("#txtReqQty").val();
    var txtWastageClaimed = $("#txtWastageClaimed").val();
    if (typeof txtWastageClaimed === 'undefined' || txtWastageClaimed === null) {
        txtWastageClaimed = 0;
    }


    var txtMarkerWastage = $("#txtMarkerWastage").val();
    var txtTotalQty = $("#txtTotalQty").val();
    var ddDlvTerms = $("#ddDlvTerms").find("option:selected").val();
    var ddlPaymentTerms = $("#ddlPaymentTerms").find("option:selected").val();
    var ddlShippedMode = $("#ddlShippedMode").find("option:selected").val();
    var txtHouseDate = $("#txtHouseDate").val();
    var ddlPreferredSupplier = $("#ddlPreferredSupplier").find("option:selected").val();
    var txtFabricRemarks = $("#txtFabricRemarks").val();
    var BudgtingType = $("input[name='BudgtingType']:checked").val();
    var txt_Fabric = $("#txt_Fabric").val();
    var txt_Accessory = $("#txt_Accessory").val();
    var txt_Production = $("#txt_Production").val();
    var txt_Others = $("#txt_Others").val();
    var txt_Total = $("#txt_Total").val();
    var ddlCountry = $("#ddlCountry").find("option:selected").val();
    var txtQuantity_DeliveryPlan = $("#txtQuantity_DeliveryPlan").val();
    if (typeof txtQuantity_DeliveryPlan === 'undefined' || txtQuantity_DeliveryPlan === null) {
        txtQuantity_DeliveryPlan = 0;
    }


    var ddlMode = $("#ddlMode").find("option:selected").val();
    var ddlPremises = $("#ddlPremises").find("option:selected").val();
    var txtDeliveryDate = $("#txtDeliveryDate").val();
    var txtPCd = $("#txtPCd").val();
    var ddlSamplingMerchandiser = $("#ddlSamplingMerchandiser").find("option:selected").val();
    var ddlProductionMerchandiser = $("#ddlProductionMerchandiser").find("option:selected").val();
    var ddlManufacturingUnit = $("#ddlManufacturingUnit").find("option:selected").val();
    var ddlFabricCoordinatorForTA = $("#ddlFabricCoordinatorForTA").find("option:selected").val();
    var ddlAccessoryCoordinatorForTA = $("#ddlAccessoryCoordinatorForTA").find("option:selected").val();
    var ddlPDForTA = $("#ddlPDForTA").find("option:selected").val();
    var txtOrderProce = $("#txtOrderProce").val();
    var rblOrerPrice = $("input[name='rblOrerPrice']:checked").val();
    var RateConfirm_date = $("#txtRateConfirm_date").val();
    var ddlCurrency = $("#ddlCurrency").find("option:selected").val();
    var txtCurrencyConvRate = $("#txtCurrencyConvRate").val();
    var txtCostingConvRate = $("#txtCostingConvRate").val();
    var ddlDlvTermsPriceDetail = $("#ddlDlvTermsPriceDetail").find("option:selected").val();
    var txtPaymentCordinato = $("#txtPaymentCordinato").val();
    var txtPhone_Payment = $("#txtPhone_Payment").val();
    var txtEmail_Payment = $("#txtEmail_Payment").val();
    var txtMerchantCoordinator = $("#txtMerchantCoordinator").val();
    var txtPhone_Merchant = $("#txtPhone_Merchant").val();
    var txtEmail_Merchant = $("#txtEmail_Merchant").val();
    var TxtTotalStyleQty = $("#TxtTotalStyleQty").val();
    var StyleId = '';

    var RdId = 0;
    var Arrindex = 0;
    for (var row = 1; row < rowCount; row++) {
        var CtrtlDDLStyle = "#DDLstyle" + row;
        // var CurrStyleId = $(CtrtlDDLStyle + " option:contains('" + $("#txtStyle" + row).val().toString().trim() + "')").attr('value');


        var CurrStyleId = "0";
        if ($("#dv_Style" + row).jqxComboBox('getSelectedItem') != null)
            CurrStyleId = $("#dv_Style" + row).jqxComboBox('getSelectedItem').value;

        // var CurrStyleId = $("#dv_Style" + row).jqxComboBox('getSelectedItem').value;

        if (!MainStyle[RdId].checked && (CurrStyleId != 0 && TxtTotalStyleQty !== 0) && CurrStyleId != -1) {

            TableData[Arrindex] = {

                "OrderType": rdOrderType
                , "OrderRecDate": txtOrderDate
                , "GarmentDesc": ddlGarmentDes
                , "Quantity": TxtTotalStyleQty
                , "QuantityUnit": $("#DDLSetType" + row).val()
                , "QuantitySet": $("#TxtSetQty" + row).val()
                , "GarmentDress": txtGarmentDesc
                , "Buyer": ddlBuyer
                , "Brand": ddlBrand
                , "Division": ddlDivision
                , "Season": ddlSeason
                , "Style": CurrStyleId
                , "Segment": ddlSegments
                , "SegmentType": rblLadiesGirlsKidsMens
                , "AgeGroup": ddlAgeGroup
                , "TypeOfGarment": ddlTypeOfGaremnts
                , "CatForPCDCal": ddlCatForPCDCal
                , "Fabric": ddlFabric
                , "Print": ddlPrint
                , "Colour": ddlColour
                , "Quality": ddlQuality
                , "ColourType": ddlColourType
                , "CostingSMV": txtStantSMV
                , "BOMPremises": ddlBOMPremises
                , "Width": TxtWidth
                , "CuttingAvg": txt_CuttingAvg
                , "PurchaseType": ddlPurchaseType
                , "ConUOM": ddlConsumptionUOM
                , "PurUOM": ddlPurchaseUOM
                , "GarmentDesc_Text": txtGarmentDesc
                , "Process": ddlProcess
                , "GSM": txt_GSM
                , "ReqQty": txtReqQty
                , "WastageClaimed": '0'
                , "MarkerWastage": txtMarkerWastage
                , "TotalQty": $("#TxtQty" + row).val()
                , "DlvTerms": ddDlvTerms
                , "PaymentTerms": ddlPaymentTerms
                , "ShippedMode": ddlShippedMode
                , "InHouseDate": txtHouseDate
                , "PreferredSupplier": ddlPreferredSupplier
                , "FabriRemarks": txtFabricRemarks
                , "Country": ddlCountry
                , "Quantity_DeliveryPlan": 0
                , "Mode": ddlMode
                , "Premises": ddlPremises
                , "DeliveryDate": txtDeliveryDate
                , "PCD": txtPCd
                , "OrderPrice": txtOrderProce
                , "OrderPriceType": rblOrerPrice
                , "Currency": ddlCurrency
                , "CurrencyConvRate": txtCurrencyConvRate
                , "CostingConvRate": txtCostingConvRate
                , "DlvTermsPriceDetail": ddlDlvTermsPriceDetail
                , "SampMerch": ddlSamplingMerchandiser
                , "ProdMerch": ddlProductionMerchandiser
                , "PDForTA": ddlPDForTA
                , "FabCoordinatror": ddlFabricCoordinatorForTA
                , "AccCoordinator": ddlAccessoryCoordinatorForTA
                , "ManufacturingUnit": ddlManufacturingUnit
                , "MainStyleNo": StyleId
                , "StyleType": $("#DDLstyleType" + row).val()
                , "MainKeyNo": ''
                , "TemplateName": ''
                , "PaymentCoordinator": txtPaymentCordinato
                , "PaymentPhone": txtPhone_Payment
                , "PaymnetEmail": txtEmail_Payment
                , "MerchCoordinator": txtMerchantCoordinator
                , "MerchPhone": txtPhone_Merchant
                , "MerchEmail": txtEmail_Merchant
                , "FabricCost": txt_Fabric
                , "AccCost": txt_Accessory
                , "ProdCost": txt_Production
                , "OtherCost": txt_Others
                , "Total": txt_Total
                , "Prod_IDs": ''
                , "Prod_Types": ''
                , "Prod_Cost": ''
                , "Other_IDs": ''
                , "Other_Types": ''
                , "Other_Cost": ''
                , "savetype": SaveType
                , "OldKeyNumber": KeyNo
                , "BuyerName": BuyerName
                , "RateConfirm_date": RateConfirm_date

            }
            Arrindex += 1;
        }
        RdId += 1;
    }
    return TableData;
}

function ControlEnableDisable(ControlAtr) {
    //var ControlAtr = "disabled";
    var ControlstyleAtr = false;
    // if (ControlAtr == false)
    //  var ControlstyleAtr = true;

    var rowCount = $('#addedRows tr').length;

    for (var i = 2; i < rowCount; i++) {

        $('#RbtnMainstyle' + i).attr("disabled", true);
        //$('#txtStyle' + i).attr("disabled", true);
        //$('#DDLstyle' + i).attr("disabled", true);
        $("#dv_Style" + i).jqxComboBox({ disabled: true });
        $('#DDLstyleType' + i).attr("disabled", true);
        $('#TxtQty' + i).attr("disabled", true);
        //$('#DDLSetType' + i).attr("disabled", ControlstyleAtr);
        $('#TxtSetQty' + i).attr("disabled", true);
        $('#OrdBreakup' + i).attr("disabled", true);
        //  $('#AddMore' + i).attr("visibility", hidden);
        $("#AddMore").css("visibility", 'hidden');
    }

    $('#rdProjected').attr("disabled", ControlAtr);
    $('#rdConfirmed').attr("disabled", ControlAtr);

    $('#txtOrderDate').attr("disabled", ControlAtr);

    $('#ddlBuyer').attr("disabled", ControlAtr);
    $('#ddlBrand').attr("disabled", ControlAtr);
    $('#ddlDivision').attr("disabled", ControlAtr);
    $('#ddlSeason').attr("disabled", ControlAtr);
    $('#ddlGarmentDes').attr("disabled", ControlAtr);
    $('#txtStantSMV').attr("disabled", ControlAtr);
    //$('#ddlBOMPremises').attr("disabled", ControlAtr);
    $('#ddlBOMPremises').attr("disabled", true);
    $('#RbtnMainstyle1').attr("disabled", ControlAtr);
    // $('#txtStyle1').attr("disabled", ControlAtr);
    //$('#DDLstyle1').attr("disabled", ControlAtr);
    $('#DDLstyleType1').attr("disabled", ControlAtr);
    $('#TxtQty1').attr("disabled", ControlAtr);
    $('#DDLSetType1').attr("disabled", ControlAtr);
    $('#TxtSetQty1').attr("disabled", ControlAtr);
    $('#ddlAgeGroup').attr("disabled", ControlAtr);
    $('#ddlTypeOfGaremnts').attr("disabled", ControlAtr);
    $('#ddlSegments').attr("disabled", ControlAtr);
    $('#ddlActSegments').attr("disabled", ControlAtr);
    $('#rblLadiesGirlsKidsMens').attr("disabled", ControlAtr);
    $('#ddlCatForPCDCal').attr("disabled", ControlAtr);

    //$('#ddlFabric').attr("disabled", ControlAtr);
    //$('#ddlPrint').attr("disabled", ControlAtr);
    //$('#ddlColour').attr("disabled", ControlAtr);

    $("#dv_Fabric").jqxComboBox({ disabled: ControlAtr });
    $("#dv_Print").jqxComboBox({ disabled: ControlAtr });
    $("#dv_Colour").jqxComboBox({ disabled: ControlAtr });

    $('#ddlQuality').attr("disabled", ControlAtr);
    $('#ddlColourType').attr("disabled", ControlAtr);
    $('#TxtWidth').attr("disabled", ControlAtr);
    $('#txt_CuttingAvg').attr("disabled", ControlAtr);
    $('#ddlPurchaseType').attr("disabled", ControlAtr);
    $('#ddlConsumptionUOM').attr("disabled", ControlAtr);
    $('#ddlPurchaseUOM').attr("disabled", ControlAtr);
    $('#txtGarmentDesc').attr("disabled", ControlAtr);
    $('#ddlProcess').attr("disabled", ControlAtr);
    $('#txt_GSM').attr("disabled", ControlAtr);
    $('#txtReqQty').attr("disabled", ControlAtr);
    $('#txtWastageClaimed').attr("disabled", ControlAtr);
    $('#txtMarkerWastage').attr("disabled", ControlAtr);
    $('#txtTotalQty').attr("disabled", ControlAtr);
    $('#ddDlvTerms').attr("disabled", ControlAtr);
    $('#ddlPaymentTerms').attr("disabled", ControlAtr);
    $('#ddlShippedMode').attr("disabled", ControlAtr);
    $('#txtHouseDate').attr("disabled", ControlAtr);
    $('#ddlPreferredSupplier').attr("disabled", ControlAtr);
    $('#txtFabricRemarks').attr("disabled", ControlAtr);
    $('#BudgtingType').attr("disabled", ControlAtr);
    $('#txt_Fabric').attr("disabled", ControlAtr);
    $('#txt_Accessory').attr("disabled", ControlAtr);
    $('#txt_Production').attr("disabled", ControlAtr);
    $('#txt_Others').attr("disabled", ControlAtr);
    //  $('#txt_Total').attr("disabled", ControlAtr);
    $('#ddlCountry').attr("disabled", ControlAtr);
    $('#txtQuantity_DeliveryPlan').attr("disabled", ControlAtr);
    $('#ddlMode').attr("disabled", ControlAtr);
    $('#ddlPremises').attr("disabled", ControlAtr);
    $('#txtDeliveryDate').attr("disabled", ControlAtr);
    $('#TxtEndPCD').attr("disabled", ControlAtr);
    $('#ddlSamplingMerchandiser').attr("disabled", ControlAtr);
    $('#ddlProductionMerchandiser').attr("disabled", ControlAtr);
    $('#ddlManufacturingUnit').attr("disabled", ControlAtr);
    $('#ddlFabricCoordinatorForTA').attr("disabled", ControlAtr);
    $('#ddlAccessoryCoordinatorForTA').attr("disabled", ControlAtr);
    $('#ddlPDForTA').attr("disabled", ControlAtr);
    $('#txtOrderProce').attr("disabled", ControlAtr);
    $('#rblOrerPrice').attr("disabled", ControlAtr);
    $('#ddlCurrency').attr("disabled", ControlAtr);
    $('#txtCurrencyConvRate').attr("disabled", ControlAtr);
    $('#txtCostingConvRate').attr("disabled", ControlAtr);
    $('#ddlDlvTermsPriceDetail').attr("disabled", ControlAtr);
    $('#txtPaymentCordinato').attr("disabled", ControlAtr);
    $('#txtPhone_Payment').attr("disabled", ControlAtr);
    $('#txtEmail_Payment').attr("disabled", ControlAtr);
    $('#txtMerchantCoordinator').attr("disabled", ControlAtr);
    $('#txtPhone_Merchant').attr("disabled", ControlAtr);
    $('#txtEmail_Merchant').attr("disabled", ControlAtr);
    $('#txtPCd').attr("disabled", ControlAtr);

    $('#TxtFinWidth').attr("disabled", ControlAtr);
    $('#ddlLab_Test').attr("disabled", ControlAtr);
    $('#ddlJapan_PO').attr("disabled", ControlAtr);
    $('#ddlLining_Used').attr("disabled", ControlAtr);
}
function ShowUpdatePanel() {
    //$.blockUI({
    //    //  message: '<img src="../../../images/332.GIF" alt="gif"/>',  
    //    message: 'Please wait...',
    //    css: {
    //        border: 'none',
    //        padding: '15px',
    //        backgroundColor: '#000',
    //        '-webkit-border-radius': '10px',
    //        '-moz-border-radius': '10px',
    //        opacity: .5,
    //        color: '#fff'

    //    }
    //});
    // setTimeout($.unblockUI, 500);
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
                    FunCheckSession();
                    // alert("Session Expired.Please Re-Login ...");
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;

}
function CheckMaxBuyerOrderPrice(BuyerID) {
    var Desc = $("#ddlGarmentDes").find("option:selected").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/CheckOldBuyerPrice",
            contentType: "application/json; charset=utf-8",
            timeout: 5000,
            data: { Buyer: JSON.stringify(BuyerID), Desc: JSON.stringify(Desc) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $("#LblMaxOrderPrice").text(this.Ord_rate);

                    if ($("#lblkeyNumber").text() == "")
                        $("#txtStantSMV").val(this.Stand_SMV);
                    //if ($("#txtStantSMV").val() == "0" || $("#txtStantSMV").val() == "")

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });


}

function BindCurencyData(Currency) {

    Currency = "'" + Currency + "'";
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCurencyDetail",
            contentType: "application/json; charset=utf-8",
            timeout: 5000,
            data: { CurrencyName: Currency },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $("#txtCurrencyConvRate").val(this.Rate);
                    $("#txtCostingConvRate").val(this.CostingRate);

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function GetBudgetingData(Grid, Txt) {
    var GridJdata = new Array();
    var idDetails = jQuery("#" + Grid).getDataIDs();
    var i = 0;

    for (var j = 0; j < idDetails.length; j++) {
        //  if ($("#" + Txt + "-" + idDetails[j]).val() != "0" && $("#" + Txt + "-" + idDetails[j]).val() != "") {
        if (Grid == "dataGridProd") {
            GridJdata[i] = {
                "Accessory": $("#" + Grid).jqGrid('getCell', idDetails[j], 'SRNO')
                , "Id": $("#" + Grid).jqGrid('getCell', idDetails[j], 'ID')
                , "Rate": $("#" + Txt + "-" + idDetails[j]).val()
            }
        }
        else {
            GridJdata[i] = {
                "Accessory": $("#lblProdAcc-" + idDetails[j]).text()
                , "Id": $("#" + Grid).jqGrid('getCell', idDetails[j], 'ID')
                , "Rate": $("#" + Txt + "-" + idDetails[j]).val()
            }
        }
        i += 1;
        //}
    }
    return GridJdata;
}

function SaveBudgetingAcc(Key_number) {

    // Key_number = "'" + Key_number + "'";
    var GridJdata = GetBudgetingData("dataGridAcc", "TxtAccRate");//$("#dataGridAcc").getRowData();
    $.ajax({
        type: 'POST',
        url: URL + "/GetAccData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",Key_number:" + JSON.stringify(Key_number) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {

        }
    });
}

function SaveBudgetingProd(Key_number) {
    var LoginUserName = $("#HLoginUserName").val();
    var LoginCompname = $("#HLoginCompname").val();
    var LoginCompCode = $("#HLoginCompCode").val();


    var GridJdata = GetBudgetingData("dataGridProd", "TxtProdRate");//$("#dataGridProd").getRowData();
    $.ajax({
        type: 'POST',
        url: URL + "/GetprodData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",Key_number:" + JSON.stringify(Key_number) + ",LoginUserName:" + JSON.stringify(LoginUserName) + ",LoginCompname:" + JSON.stringify(LoginCompname) + ",LoginCompCode:" + JSON.stringify(LoginCompCode) + " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {

        }
    });
}
function SaveBudgetingOther(Key_number) {
    var LoginUserName = $("#HLoginUserName").val();
    var LoginCompname = $("#HLoginCompname").val();
    var LoginCompCode = $("#HLoginCompCode").val();


    var GridJdata = GetBudgetingData("dataGridOther", "TxtOtherRate"); //$("#dataGridOther").getRowData();
    $.ajax({
        type: 'POST',
        url: URL + "/GetOtherData",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",Key_number:" + JSON.stringify(Key_number) + ",LoginUserName:"
            + JSON.stringify(LoginUserName) + ",LoginCompname:" + JSON.stringify(LoginCompname) + ",LoginCompCode:" + JSON.stringify(LoginCompCode) + " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {

        }
    });
}
function ValidateSetType(SetValue, CtrlId) {

    var SetType = $("#DDLSetType" + CtrlId).val();

    if (SetType == 'SET') {
        if (SetValue < 2) {
            $("#TxtSetQty" + CtrlId).val('2')
            alert("Set can not be less than 2");
        }
    }
}
function AutoOpen() {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var index = 1;
    var page = "";

    var DDLstyleType = $("#DDLstyleType1").val();

    //var StyleId = $("#DDLstyle1 option:contains('" + $("#txtStyle1").val().toString().trim() + "')").attr('value');

    var StyleId = $("#dv_Style1").jqxComboBox('getSelectedItem').value;

    if (StyleId == "0" || StyleId == "") {
        alert("Please select Style first !")
        return;
    }
    var Delterm = $("#ddlDlvTermsPriceDetail").find('option:selected').text();


    var $dialog
    if (index == 1) {

        StyleId = $("#AutoOpenStyleID").val();
        DDLstyleType = $("#AutoOpenStyle_Type").val();

        page = "../Order_Breakup/OrderBreakUp.aspx?&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val()
            + "&StyleId=" + StyleId + "&StyleType=" + DDLstyleType + "&Del_term=" + Delterm + "";
        // alert($('#' + CtrlstyleType).val())
        $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                resizable: false,
                position: ['center', 'center'],
                //show: 'blind',
                //hide: 'blind',
                height: 630,
                width: "82%",
                title: (index == 1 ? "Order Breakup" : "Size Breakup")

            });

    }
    if (index == 2) {
        page = "../Size_Breakup/Order_Size_Breakup.aspx?&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&StyleId=" + StyleId + "&StyleType=" + DDLstyleType + "";
        $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                resizable: false,
                position: ['center', 'center'],
                //show: 'blind',
                //hide: 'blind',
                height: 500,
                width: "85%",
                title: (index == 1 ? "Order Breakup" : "Size Breakup")

            });
    }

    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
function OpenBudgetingReport(Type) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var page = "";

    //page = "/Reports/BudgetingReport.aspx?KeyNo=" + $("#lblkeyNumber").text() + "";
    if (Type == 0)
        page = "/ExportOrder/Report/Export_Order_Report/SummaryPopup.aspx?KeyNo=" + $("#lblkeyNumber").text() + "";
    else
        page = "/ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + $("#lblkeyNumber").text() + "";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            resizable: false,
            position: ['center', 'center'],
            //show: 'blind',
            //hide: 'blind',
            height: 550,
            width: "92%",
            title: "Budgeting Report"

        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}
Date.prototype.AddDays = function (noOfDays) {
    this.setTime(this.getTime() + (noOfDays * (1000 * 60 * 60 * 24)));
    return this;
}
function GetPCDDays() {

    var CompCode = $("#HLoginCompCode").val();
    var PCDType = $("#ddlCatForPCDCal").find('option:selected').val()
    var OrderQty = $("#TxtTotalStyleQty").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetPCDDays",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(CompCode), PCDType: JSON.stringify(PCDType), OrderQty: JSON.stringify(OrderQty) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#HPCDDays').val(response.d);
                var PCDDays = response.d;

                var DeliveryDate = $('#txtDeliveryDate').val().replace('-', ' ').replace('-', ' ');
                var OrderDate = $('#txtOrderDate').val().replace('-', ' ').replace('-', ' ');
                //  var DeliveryDateN = new Date(DeliveryDate);

                if (DeliveryDate != "") {
                    var dateNew = new Date(DeliveryDate);
                    var OrderDateN = new Date(OrderDate);
                    dateNew.AddDays((PCDDays));//-7

                    //  OrderDateN = $.datepicker.formatDate("dd-M-yy", OrderDateN);
                    // DeliveryDateN = $.datepicker.formatDate("dd-M-yy", DeliveryDateN);
                    dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
                    var NPCD = new Date(dateNew.replace('-', ' ').replace('-', ' '));

                    if (OrderDateN < NPCD) {

                        $("#txtPCd").val(dateNew);
                        $("#TxtEndPCD").val(dateNew);
                    }
                    else {
                        $("#txtPCd").val(DeliveryDate);
                        $("#TxtEndPCD").val(DeliveryDate);
                    }

                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function ShowHide(Type) {
    var BOMPer = $("#HBOMPer").val();
    var OrderPer = $("#HOrderBreakupPer").val();
    var SizePer = $("#HSizeBreakupPer").val();
    var ShippedStatusPer = $("#HShippedStatusPer").val();

    var rowCount = $('#addedRows tr').length;
    if (Type == 0) {
        $(".OrdBreakup").hide();
        $(".SizePriceBreak").hide();
        $(".OrderClosing").hide();
        $("#List7").hide();
    }
    else {
        if (OrderPer == 1)
            $(".OrdBreakup").show();
        else
            $(".OrdBreakup").hide();


        if (SizePer == 1)
            $(".SizePriceBreak").show();
        else
            $(".SizePriceBreak").hide();

        if (ShippedStatusPer == 1)
            $(".OrderClosing").show();
        else
            $(".OrderClosing").hide();

        if (BOMPer == '1') {
            $("#List7").show();
        }
        else {
            $("#List7").hide();
        }

        $("input[name='rdOrderType']").attr('disabled', 'disabled');
        $("#ddlBuyer").attr('disabled', 'disabled');
        $(".selectstyle").attr('disabled', 'disabled');

    }
}
function CheckBudgeting() {

    var Key_Number = $("#lblkeyNumber").text();

    return $.ajax(
        {
            type: "GET",
            url: URL + "/CheckBudgeting",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(Key_Number) },
            dataType: "json",
            async: false,
            success: function (response) {

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;
}
function OpenOrderClosingBreakUp(CtrlNo, index) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var page = "";

    var DDLstyleType = $("#DDLstyleType" + CtrlNo).val();
    //var StyleId = $("#DDLstyle1 option:contains('" + $("#txtStyle" + CtrlNo).val().toString().trim() + "')").attr('value');

    var StyleId = $("#dv_Style" + CtrlNo).jqxComboBox('getSelectedItem').value;//$("#DDLstyle" + CtrlNo).find("option:selected").val();
    if (StyleId == "0" || StyleId == "") {
        alert("Please select Style first !")
        return;
    }

    var Delterm = $("#ddlDlvTermsPriceDetail").find('option:selected').text();
    var $dialog

    page = "../Order_Breakup/Order_ClosingEntry.aspx?&KeyNo=" + $("#lblkeyNumber").text() + "&BuyerId=" + $("#ddlBuyer").val() + "&StyleId=" + StyleId + "&StyleType=" + DDLstyleType + "&Del_term=" + Delterm + "";
    $dialog = $('<div id="DialogOrderClosing"></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%" align="center"></iframe>')
        .dialog({
            autoOpen: true,
            modal: true,
            resizable: false,
            position: ['center', 'center'],
            height: 500,
            width: 1160,
            title: "Shipped Status Updation",
            id: "DialogOrderBreakup",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function SaveMail() {
    var LoginUserName = $("#HLoginUserName").val();
    var LoginCompname = $("#HLoginCompname").val();

    var Compcode = $("#HLoginCompCode").val();

    var KeyNumber = $("#HMailKeyNumber").val();
    var Style = $("#HMailStyle").val();
    //  $("#HMailCompcode").val();
    var Old_BUYER = $("#HMailOld_BUYER").val();
    var Old_Brand = $("#HMailOld_Brand").val();
    var Old_Style = $("#HMailOld_Style").val();
    var Old_DelvTerms = $("#HMailOld_DelvTerms").val();
    var Old_CurrencyType = $("#HMailOld_CurrencyType").val();
    var Old_AvgRate = $("#HMailOld_AvgRate").val();
    var Old_QtyUnit = $("#HMailOld_QtyUnit").val();
    var Old_TotalQuantity = $("#HMailOld_TotalQuantity").val();
    //  $("#HMailOld_MsgSubject").val();
    var Old_Season = $("#HMailOld_Season").val();
    var Old_Merchandiser = $("#HMailOld_Merchandiser").val();
    var Old_ProdMerchandiser = $("#HMailOld_ProdMerchandiser").val();
    var Old_OrderType = $("#HMailOld_OrderType").val();
    var Old_premises = $("#HMailOld_premises").val();
    var Old_Description = $("#HMailOld_Description").val();
    var MailOld_Colour = $("#HMailOld_Colour").val();
    var Old_FABRIC = $("#HMailOld_FABRIC").val();
    var Old_Quality = $("#HMailOld_Quality").val();
    // $("#HMailOld_MvQry").val();
    var Old_approx = $("#HMailOld_approx").val();
    var Old_PPRint = $("#HMailOld_PPRint").val();



    $.ajax({
        type: 'POST',
        url: URL + "/GetOtherData",
        data: "{KeyNumber:" + JSON.stringify(KeyNumber) + ",Style:" + JSON.stringify(Style) + ",Compcode:" + JSON.stringify(Compcode) + ",Old_BUYER:" + JSON.stringify(Old_BUYER) +
            ",Old_Brand:" + JSON.stringify(Old_Brand) + ",Old_Style:" + JSON.stringify(Old_Style) + ",Old_DelvTerms:" + JSON.stringify(Old_DelvTerms) +
            ",Old_CurrencyType:" + JSON.stringify(Old_CurrencyType) + ",Old_AvgRate:" + JSON.stringify(Old_AvgRate) + ",Old_QtyUnit:" + JSON.stringify(Old_QtyUnit) +
            ",Old_TotalQuantity:" + JSON.stringify(Old_TotalQuantity) + ",Old_Season:" + JSON.stringify(Old_Season) + ",Old_Merchandiser:" + JSON.stringify(Old_Merchandiser) +
            ",Old_ProdMerchandiser:" + JSON.stringify(Old_ProdMerchandiser) + ",Old_OrderType:" + JSON.stringify(Old_OrderType) + ",Old_premises:" + JSON.stringify(Old_premises) +
            ",Old_Description:" + JSON.stringify(Old_Description) + ",MailOld_Colour:" + JSON.stringify(MailOld_Colour) + ",Old_FABRIC:" + JSON.stringify(Old_FABRIC) +
            ",Old_Quality:" + JSON.stringify(Old_Quality) + ",Old_approx:" + JSON.stringify(Old_approx) + ",Old_PPRint:" + JSON.stringify(Old_PPRint) +
            " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {

        }
    });
}


function GetReqQty() {

    var rowCount = $('#addedRows tr').length;
    var total = 0;
    for (var row = 1; row < rowCount; row++) {
        total += parseFloat($("#TxtQty" + row).val());
    }
    var txt_CuttingAvg = $("#txt_CuttingAvg").val();
    var txtMarkerWastage = $("#txtMarkerWastage").val();

    var ddlConsumptionUOM = $("#ddlConsumptionUOM").find("option:selected").text();
    var ddlPurchaseUOM = $("#ddlPurchaseUOM").find("option:selected").text();

    if (ddlConsumptionUOM == "MTR" && ddlPurchaseUOM == "YRD") {
        $("#txtReqQty").val((total * txt_CuttingAvg) / 0.9144);
        $("#txtTotalQty").val(((total * txt_CuttingAvg) + ((total * txt_CuttingAvg) * txtMarkerWastage / 100)) / 0.9144);
    }
    else {
        $("#txtReqQty").val(total * txt_CuttingAvg);
        $("#txtTotalQty").val((total * txt_CuttingAvg) + ((total * txt_CuttingAvg) * txtMarkerWastage / 100));

    }
}