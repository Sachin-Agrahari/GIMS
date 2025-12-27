var URL = "Acc_Default_New.aspx";
//var ApiURL = "http://192.168.41.19:93/api/";
//var ApiURL = "http://localhost:50229/api/";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var BreakupSizeStyle = 0;
var Segments = "";

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
        //      $("form :input").attr("disabled", "disabled");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
        //     $("form :input").attr("disabled", false);
    });
    $('#tab2').hide();
    $('#tab1').show();

    $('#nav #liAccessory').click(function () {
        $('#nav #liFabric a').removeClass("active");
        $('#nav #liAccessory a').addClass("active");

        $('#tab2').show();
        $('#tab1').hide();

        var KeyNumber = $("#lblKeynumber").text();
        var BuyerId = $("#HBuyerId").val();
        var StyleId = $("#HStyleId").val();
        var RepType = $("#HReportType").val();

        location.href = "../../Accessory/Default/Acc_Default_New.aspx?Key_Number=" + KeyNumber + "&BuyerId=" + BuyerId + "&RepType=" + RepType + "&StyleId=" + StyleId + ""
    });

    $("#TxtConsumptionOn").blur(function () {
        var OldAvg = $("#HOldConsumptionOn").val();
        var HUpdateAvg = $("#HUpdateAvg").val();
        var CountReq = $("#HCountReq").val();

        if (CountReq != "0" && CountReq != "") {
            if (parseFloat($("#TxtConsumptionOn").val()) < parseFloat(OldAvg) && HUpdateAvg == "0") {
                alert("Consumption On Can't decrease after Requisition");
                $("#TxtConsumptionOn").val(OldAvg);
            }
        }
    });

    $("#TxtConsumption").blur(function () {
        var OldAvg = $("#HOldConsumptionOn").val();
        var HUpdateAvg = $("#HUpdateAvg").val();
        var CountReq = $("#HCountReq").val();

        if (CountReq != "0" && CountReq != "") {
            if (parseFloat($("#TxtConsumption").val()) < parseFloat(OldAvg) && HUpdateAvg == "0") {
                alert("Consumption Can't decrease after Requisition");
                $("#TxtConsumption").val(OldAvg);
            }
        }

        var CheckSizeBreakup = ($("#ChkSizeBreakup").is(':checked') == true ? 1 : 0);
        if (CheckSizeBreakup == 1) {
            $(".Ginputtxt").each(function () {
                if ($(this).val() != "0" && $(this).val() != "" && $(this).prop('disabled') == true)
                    $(this).val($("#TxtConsumption").val());
            });
        }

        var FabricID = $('#DDLAccessory').find('option:selected').val();


        if (FabricID == 19 || FabricID == 20 || FabricID == 21 || FabricID == 9) {  //|| FabricID == 46
            var ThreadAvg = parseFloat($("#hdTagAvg").val());
            var Consumption = parseFloat($("#TxtConsumption").val());
            if (Consumption > ThreadAvg && Segments != "Sweater") {
                alert(` Consumption Avg. can't be greater than Tagged Avg.(${ThreadAvg})`);
                $("#TxtConsumption").val(0)
            }
        }
    });

    $("#btnTagCal").click(function () {
        var ThreadType = "";
        var ThreadAvg = 0;
        $('[name="checkThreadCal"]:checked').each(function (e) {
            //  ThreadType += $('#Grd_ThreadCalculation').jqGrid('getCell', $(this).val(), 'ThreadType') + ",";
            ThreadType += $(this).val() + ",";
            console.log($(this))
            ThreadAvg += parseFloat($(this).attr("avg"));
        });
        $("#lblThreadCalType").text(ThreadType);
        $("#hdTagAvg").val(ThreadAvg);
        var Consumption = parseFloat($("#TxtConsumption").val());
        if (Consumption > ThreadAvg) {
            alert("Consumption Avg. can't be greater than Tagged Avg.");
            $("#TxtConsumption").val(ThreadAvg)
        }
        $('#DVThreadCalc').dialog('close');
    });

    $('#nav #liFabric').click(function () {
        $('#nav #liAccessory a').removeClass("active");
        $('#nav #liFabric a').addClass("active");
        $('#tab2').hide();
        $('#tab1').show();
        var KeyNumber = $("#lblKeynumber").text();
        var BuyerId = $("#HBuyerId").val();

        var StyleId = $("#HStyleId").val();

        var RepType = $("#HReportType").val();
        location.href = "../../Fabric/Default/Fabric_Default_new.aspx?Key_Number=" + KeyNumber + "&BuyerId=" + BuyerId + "&RepType=" + RepType + "&StyleId=" + StyleId + ""
    });

    $("#btnPreview").hover(function () {
        $('.dropdown-content').show();
    });

    $("#ChkSizeBreakup").change(function () {
        //var NoofSize = $('#DDLSize > option').length;
        var NoofSize = $("#dv_Size").jqxComboBox('getItems').length;
        var Check = $(this).is(':checked');
        if (Check) {
            if (NoofSize <= 1) {
                alert('Size not found against this accessory !');
                $("#ChkSizeBreakup").prop("checked", false);
                return;
            }
            $("#SizebreakUp").show();
        } else {
            $("#SizebreakUp").hide();
        }
    });

    $("#ChkFabaccBreakup").change(function () {
        var Check = $(this).is(':checked');
        if (Check) {
            $("#GridBreakup").show();
        } else {
            $("#GridBreakup").hide();
        }
    });

    $("#DDLPurchaseType").change(function () {
        GetFixRate();
    });

    $("#DDLPUOM").change(function () {
        GetFixRate();
    });

    $("#btnTagCalculation").click(function () {
        ThreadCalculationGrid();
    });

    $("#btnShrinkage").click(function () {
        var KeyNumber = $("#lblKeynumber").text();
        var Cad_MasterId = $("#hdCad_MasterId").val();
        var CadUrl = "/CadMarker/Create?key_number=" + KeyNumber + "&id=" + Cad_MasterId;
        window.open(CadUrl, 'popup_CadUrl', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    });

    $("#DDLAccessory").change(function () {

        var FabricID = $('#DDLAccessory').find('option:selected').val();
        if (FabricID == 19 || FabricID == 20 || FabricID == 21) {
            $('#TDThreadHead').show();
            $('#TDThreadType').show();
            $('#DDLThreadType').val(0).find('option:selected');

        }
        else {
            $('#DDLThreadType').val(0).find('option:selected');
            $('#TDThreadHead').hide();
            $('#TDThreadType').hide();
        }

        if (FabricID == 19 || FabricID == 20 || FabricID == 21 || FabricID == 9) {  //|| FabricID == 46
            $('.Tagging').show();
        }
        else {
            $('.Tagging').hide();
        }

        $('#btnShrinkage').hide();

        BindSize('0', '');
        BinType('0', '0');

        $("#ChkSizeBreakup").prop("checked", false);
        $("#SizebreakUp").hide();
        $(".TxtSizename").val('-Select-');
        BindSizeofSizegrid(0, '', '');
        BinUom();
        //$("#TxtSize").val('-Select-');
        BinRequiredFor();
        GetFixRate();
        GetMaxRate();

    });

    //$("#TxtSize").bind("keyup click", function (e) {
    //    BindSize(0, $(this).val());
    //    ExpandDropdown("#DDLSize", "#TxtSize");
    //});
    //$("#DDLSize").change(function () {
    //    $("#TxtSize").val($(this).find('option:selected').text())
    //    BindCuttWidth(0);
    //    BindGrayWidth(0);
    //})

    $("#dv_Size").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindCuttWidth(0);
                BindGrayWidth(0);
            }
        }
    });
    var Linkurl = "";
    $("#atotalReq").click(function () {
        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
        Linkurl = "/ExportOrder/Report/BOM/Default_MatReq.aspx?Style_Fab_id=" + Style_Fab_Acc_ID + "&MatType=A";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })



    $("#aReqRaised").click(function () {

        var JDDL_Fabric = $("#DDLAccessory").find("Option:selected").val();

        var JDDL_Print = "0";
        //if ($("#dv_Type").jqxComboBox('getSelectedItem') == null)
        //    JDDL_Print = '0';
        //else
        //    JDDL_Print = $("#dv_Type").jqxComboBox('getSelectedItem').value;

        var JDDL_Color = "0";
        //if ($("#dv_Colour").jqxComboBox('getSelectedItem') == null)
        //    JDDL_Color = '0';
        //else
        //    JDDL_Color = $("#dv_Colour").jqxComboBox('getSelectedItem').value;

        //var JDDL_Quality = GetValue("dv_Size");;
        //var DDLPurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
        //var DDLCUOM = $("#DDLCUOM").find("Option:selected").val();

        var JDDL_Quality = '0';
        var DDLPurchaseType = '0';
        var DDLCUOM = '0';

        var JKeyNumber = $("#lblKeynumber").text();

        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();

        Linkurl = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + JKeyNumber + "&MatId=" + JDDL_Fabric + "&Colorid=" + JDDL_Color
            + "&Print=0&Size=0&Type=A&AccType=" + JDDL_Print + "&Quality=" + JDDL_Quality
            + "&Process=Process&Import=" + DDLPurchaseType + "&Units=" + DDLCUOM + "&Style_Fab_ID=" + Style_Fab_Acc_ID + "";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');

    });

    $("#aPoRaised").click(function () {
        var JDDL_Fabric = $("#DDLAccessory").find("Option:selected").val();

        var JDDL_Print = "0";
        if ($("#dv_Type").jqxComboBox('getSelectedItem') == null)
            JDDL_Print = '0';
        //else
        //    JDDL_Print = $("#dv_Type").jqxComboBox('getSelectedItem').value;

        var JDDL_Color = "0";
        if ($("#dv_Colour").jqxComboBox('getSelectedItem') == null)
            JDDL_Color = '0';
        //else
        //    JDDL_Color = $("#dv_Colour").jqxComboBox('getSelectedItem').value;


        //var JDDL_Quality = GetValue("dv_Size");; //$("#DDLSize").find("Option:selected").val();
        //var DDLPurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
        //var DDLCUOM = $("#DDLCUOM").find("Option:selected").val();

        var JDDL_Quality = '0';
        var DDLPurchaseType = '0';
        var DDLCUOM = '0';

        var JKeyNumber = $("#lblKeynumber").text();

        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();

        Linkurl = "/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + JKeyNumber + "&MatId=" + JDDL_Fabric + "&Colorid=" + JDDL_Color + "&Print=" + JDDL_Print
            + "&Quality=" + JDDL_Quality + "&Type=A&Size=0&AccType=0&Process=Process&Import=" + DDLPurchaseType + "&Style_Fab_ID=" + Style_Fab_Acc_ID + "";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })

    $("#aMaterialRecieved").click(function () {
        var JDDL_Fabric = $("#DDLAccessory").find("Option:selected").val();

        var JDDL_Print = "0";
        if ($("#dv_Type").jqxComboBox('getSelectedItem') == null)
            JDDL_Print = '0';
        //else
        //    JDDL_Print = $("#dv_Type").jqxComboBox('getSelectedItem').value;

        var JDDL_Color = "0";
        if ($("#dv_Colour").jqxComboBox('getSelectedItem') == null)
            JDDL_Color = '0';
        //else
        //    JDDL_Color = $("#dv_Colour").jqxComboBox('getSelectedItem').value;

        //var JDDL_Quality = GetValue("dv_Size");;
        //var DDLPurchaseType = $("#DDLPurchaseType").find("Option:selected").val();

        var JDDL_Quality = "0";
        var DDLPurchaseType = "0";

        var JKeyNumber = $("#lblKeynumber").text();
        var lblBuyer = $("#lblBuyer").text();
        var lblStyle = $("#lblStyle").text();
        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();

        Linkurl = "/ExportOrder/Report/MaterialReceived/Accessory/Default.Aspx?StyleID=0&BuyerID=0&AccID=" + JDDL_Fabric + "&TypeID="
            + JDDL_Print + "&ColorID=" + JDDL_Color + "&SizeId=" + JDDL_Quality + "&Process=Process&SF_ID=" + Style_Fab_Acc_ID + "&Key_Number=" + JKeyNumber + "";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    });

    $("#LnkProdAvg").click(function () {
        PopupProductionAvg();
    })
    $("#LnkFAvg").click(function () {
        PopupFinalAvg()
    })
    $("#AddNew").click(function () {
        $('#btnCopyRow').hide();

        $("#BtnAdd").val('Add');
        $("#HCurrentRowId").val(0);
        $("#HCurrentFabricRowId").val(0)
        $("#HGridrowId").val(0);
        $("#HStyle_Fab_Acc_ID").val(0)
        $("#HStyle_ref_ID").val(0)
        $("#FabricDetailTable").show();

        ResetControl();
        var MatType = $("#HMatType").val();
        GridSizeBreakup(0, MatType, 0, 0);
        BreakUp();

        $("#DDLProcessType").prop('disabled', true);

        $("#HMaxAvg").val("10000");
    });

    $("#Aboth").click(function () {
        var JKeyNumber = $("#lblKeynumber").text();
        Linkurl = "/ExportOrder/Report/BOM/Default.aspx?Type=B&key_number=" + JKeyNumber + "";
        window.open(Linkurl, '_blank', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        $('.dropdown-content').hide();
    });

    $("#AFabric").click(function () {
        var JKeyNumber = $("#lblKeynumber").text();
        Linkurl = "/ExportOrder/Report/BOM/Default.aspx?Type=F&key_number=" + JKeyNumber + "";
        window.open(Linkurl, '_blank', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        $('.dropdown-content').hide();
    });

    $("#AAccessory").click(function () {
        var JKeyNumber = $("#lblKeynumber").text();
        Linkurl = "/ExportOrder/Report/BOM/Default.aspx?Type=A&key_number=" + JKeyNumber + "";
        window.open(Linkurl, '_blank', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        $('.dropdown-content').hide();
    })

    $("#BtnAdd").click(function () {

        var DDLCUOMtitle = $("#DDLCUOM").find("option:selected").attr("title");
        var DDLCUOM = $("#DDLCUOM").find("option:selected").text();
        var txtCons = $("#TxtConsumption").val().toString().indexOf(".")
        if (DDLCUOMtitle == "False" && txtCons > -1) {
            alert("Decimal not allowed in " + DDLCUOM + " Avg. ");
            return;
        }

        if (Validatesave() == false)
            return;

        if (ValidateDuplicateRecord() == false)
            return;

        $("#BtnAdd").css('background', '#008CBA');

        BreakupSizeStyle = 0;
        var idSizeBreakup = jQuery("#GrdSizeBreakup").getDataIDs();
        var AllSize = "";
        var CheckSizeBreakup = ($("#ChkSizeBreakup").is(':checked') == true ? 1 : 0);

        if (CheckSizeBreakup == 1) {
            for (var j = 0; j < idSizeBreakup.length; j++) {
                var RowNo = j + 1;
                var TypeNAme = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'Size_Type');
                var StyleId = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'StyleId');

                var Avg1 = $("#txt_QAvg1-" + RowNo).val();
                var Avg2 = $("#txt_QAvg2-" + RowNo).val();
                var Avg3 = $("#txt_QAvg3-" + RowNo).val();
                var Avg4 = $("#txt_QAvg4-" + RowNo).val();
                var Avg5 = $("#txt_QAvg5-" + RowNo).val();
                var Avg6 = $("#txt_QAvg6-" + RowNo).val();
                var Avg7 = $("#txt_QAvg7-" + RowNo).val();
                var Avg8 = $("#txt_QAvg8-" + RowNo).val();
                var Avg9 = $("#txt_QAvg9-" + RowNo).val();
                var Avg10 = $("#txt_QAvg10-" + RowNo).val();
                var Avg11 = $("#txt_QAvg11-" + RowNo).val();
                var Avg12 = $("#txt_QAvg12-" + RowNo).val();
                var Avg13 = $("#txt_QAvg13-" + RowNo).val();
                var Avg14 = $("#txt_QAvg14-" + RowNo).val();
                var Avg15 = $("#txt_QAvg15-" + RowNo).val();

                if (Avg1 != '0' || Avg2 != '0' || Avg3 != '0' || Avg4 != '0' || Avg5 != '0' || Avg6 != '0' || Avg7 != '0' || Avg8 != '0'
                    || Avg9 != '0' || Avg10 != '0' || Avg11 != '0' || Avg12 != '0' || Avg13 != '0' || Avg14 != '0' || Avg15 != '0') {

                    BreakupSizeStyle = StyleId;
                }


                if ($('#RdEnableDisable-' + RowNo).prop('checked')) {
                    var Size1 = ($("#drp_Q1-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q1-" + RowNo).val());
                    var Size2 = ($("#drp_Q2-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q2-" + RowNo).val());
                    var Size3 = ($("#drp_Q3-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q3-" + RowNo).val());
                    var Size4 = ($("#drp_Q4-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q4-" + RowNo).val());
                    var Size5 = ($("#drp_Q5-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q5-" + RowNo).val());
                    var Size6 = ($("#drp_Q6-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q6-" + RowNo).val());
                    var Size7 = ($("#drp_Q7-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q7-" + RowNo).val());
                    var Size8 = ($("#drp_Q8-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q8-" + RowNo).val());
                    var Size9 = ($("#drp_Q9-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q9-" + RowNo).val());
                    var Size10 = ($("#drp_Q10-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q10-" + RowNo).val());
                    var Size11 = ($("#drp_Q11-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q11-" + RowNo).val());
                    var Size12 = ($("#drp_Q12-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q12-" + RowNo).val());
                    var Size13 = ($("#drp_Q13-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q13-" + RowNo).val());
                    var Size14 = ($("#drp_Q14-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q14-" + RowNo).val());
                    var Size15 = ($("#drp_Q15-" + RowNo).val().trim() == '' ? '0' : $("#drp_Q15-" + RowNo).val());

                    if (Size1 == '0' && Size2 == '0' && Size3 == '0' && Size4 == '0' && Size5 == '0' && Size6 == '0' && Size7 == '0' && Size8 == '0'
                        && Size9 == '0' && Size10 == '0' && Size11 == '0' && Size12 == '0' && Size13 == '0' && Size14 == '0' && Size15 == '0') {

                        alert('Please Select Size !');
                        return false;
                    }

                    if (DDLCUOMtitle == "False" && (Avg1.indexOf(".") > -1 || Avg2.indexOf(".") > -1 || Avg3.indexOf(".") > -1 || Avg4.indexOf(".") > -1 || Avg5.indexOf(".") > -1 || Avg6.indexOf(".") > -1
                        || Avg7.indexOf(".") > -1 || Avg8.indexOf(".") > -1 || Avg9.indexOf(".") > -1 || Avg10.indexOf(".") > -1 || Avg11.indexOf(".") > -1
                        || Avg12.indexOf(".") > -1 || Avg13.indexOf(".") > -1 || Avg14.indexOf(".") > -1 || Avg15.indexOf(".") > -1)) {

                        alert("Decimal not allowed in " + DDLCUOM + " Size Avg. ");
                        return;
                    }

                }
            }
        }

        if ($("#BtnAdd").val() == 'Add') {

            var AllGriddata = GetGridValue();
            var AllControldata = GetContrlJsonValue();
            AllGriddata = AllGriddata.concat(AllControldata);
        }



        if ($("#BtnAdd").val() == 'Update') {

            var CountReq = $("#HCountReq").val();
            var Oldconsumption = $("#HOldConsumption").val();
            var consumption = $("#TxtConsumption").val();
            var ROWID = $("#HCurrentFabricRowId").val();

            if (CountReq > 0 && Oldconsumption < consumption) {
                let text = `Avg. Changed ${Oldconsumption} To ${consumption} , Merchant approval required for avg increase.`;
                var ret = confirm(text);
                if (ret == true) {
                    $("#TxtConsumption").val(Oldconsumption);
                    SaveAvgUpdateRequest(ROWID, Oldconsumption, consumption);
                }
                else {
                    return;
                }
            }

            var AllGriddata = GetGridValue();
            var AllControldata = GetContrlJsonValue();
            AllGriddata = AllGriddata.concat(AllControldata);
        }

        var IdI = 1;
        jQuery("#GridAccessory").jqGrid("clearGridData");
        for (var i = 0; i <= AllGriddata.length; i++) {
            jQuery("#GridAccessory").jqGrid('addRowData', i + IdI, AllGriddata[i]);
            var idDetails = jQuery("#GridAccessory").getDataIDs();
            var RowColor = $('#GridAccessory').jqGrid('getCell', IdI, 'RowColor');
            if (RowColor == 2)
                $('#GridAccessory').find('#' + IdI).css('text-decoration', 'line-through').css('color', 'red');
        }
        alert('Task has been completed successfully !');
        $("#HLoseFlag").val(1);

        $("#HCurrentRowId").val(0);
        $("#HCurrentFabricRowId").val(0)
        $("#HGridrowId").val(0);
        $("#HStyle_Fab_Acc_ID").val(0)
        $("#HStyle_ref_ID").val(0)

        ResetControl();

    });

    $("#btnDelete").click(function () {
        var Deltext = $("#btnDelete").val();
        if (Deltext == 'Undo')
            $("#LblConfirm").text('Are you sure to Undo ?');
        else
            $("#LblConfirm").text('Are you sure to Delete ?');

        $("#ConfirmDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            title: 'Confirmation',

            buttons: {
                "Confirm": function () {
                    var Gridrowids = $("#HGridrowId").val();
                    if (Deltext == 'Undo') {
                        $("#GridAccessory").jqGrid('setCell', Gridrowids, 'RowColor', '1');
                        $('#GridAccessory').find('#' + Gridrowids).css('text-decoration', 'none').css('color', 'black');
                        $("#btnDelete").val('Delete');
                    }
                    else {
                        $("#GridAccessory").jqGrid('setCell', Gridrowids, 'RowColor', 2);
                        $('#GridAccessory').find('#' + Gridrowids).css('text-decoration', 'line-through').css('color', 'red');
                        $("#btnDelete").val('Undo');
                    }
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                    $("#HLoseFlag").val(1);
                },
                "Cancel": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });

    $("#btnReset").click(function () {
        $("#LblConfirm").text('Are you sure to reset ?');

        $("#ConfirmDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            title: 'Confirmation',
            buttons: {
                "Confirm": function () {
                    var Gridrowids = $("#HGridrowId").val();
                    ResetControl();
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                },
                "Cancel": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });

    $("#BtnFinalSave").click(function () {
        FunCheckSession();

        //var Check = CheckSession();
        //var number = Check.replace(/[^0-9]/g, '')
        //if (number == 0)
        //    return;
        if (ValidateFinalSave() == false)
            return;

        $("#LblConfirm").text('Are you sure to save record ?');

        $("#ConfirmDialog").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            title: 'Confirmation',
            buttons: {
                "Confirm": function () {
                    var Gridrowids = $("#HGridrowId").val();
                    SaveRecord();
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                    $("#HLoseFlag").val(0);
                },
                "Cancel": function () {
                    $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });

    $("#btnRequestRate").click(function () {
        SaveRateRequest();
    });

    //$("#TxtColour").bind("keyup click", function (e) {
    //    BinColour($(this).val(), '');
    //    ExpandDropdown("#DDLColour", "#TxtColour");
    //});
    //$('#DDLColour').change(function () {
    //    $("#TxtColour").val($(this).find('option:selected').text());
    //});
    //$("#TxtType").bind("keyup click", function (e) {
    //    BinType($(this).val(), '');
    //    ExpandDropdown("#DDLType", "#TxtType");
    //});
    //$('#DDLType').change(function () {
    //    $("#TxtType").val($(this).find('option:selected').text());
    //});

    $("#DDLSizeName").change(function () {
        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
        var MatType = $("#HMatType").val();
        GridSizeBreakup(Style_Fab_Acc_ID, MatType, $(this).find('option:selected').val(), 0);
        BindBreakupEDP_NUMBER();
    });

    $("#DDLCUOM").change(function () {
        BindPUOM('', 0);
    });

    $('#_BtnExport').click(function () {

        $("#HAllSelKey_Number").val('');
        $('#HAllSelStyle_refId').val('');
        $('#HAllSelStyle_FabAccId').val('');
        $("#BtnExport").val('Export');

        GetAllSelectedItem();

        var Style_refId = $('#HAllSelStyle_refId').val();
        var FabAccId = $('#HAllSelStyle_FabAccId').val();
        if (Style_refId == '' || FabAccId == '') {
            alert('Please Select Item to Export !')
            return;
        }

        $("#_txtBuyer").val('-Select-');
        BindExportBuyer();
        $("#_txtStyle").val('-Select-');
        $("#ChkStyleSelAll").prop('checked', false);
        $("#_txtKey_Number").val('-Select-');
        $("#ChkKeyNumberSelAll").prop('checked', false);
        $("#ChkBuyerSelAll").prop('checked', false);
        $("#BtnShowBom").hide();
        $("#gbox_GrdImportableItem").hide();

        // jQuery("#GrdImportableItem").jqGrid("clearGridData");


        $("#DVExportData").dialog({
            title: "Export Data to another style",
            width: 700,
            height: 300,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    });

    $("#BtnExport").click(function () {
        if ($(this).val() == 'Export') {
            GetAllSelectedItem();
            var Style_refId = $('#HAllSelStyle_refId').val();
            var FabAccId = $('#HAllSelStyle_FabAccId').val();
            if (Style_refId == '' || FabAccId == '') {
                alert('Please Select Item to Export !')
                return;
            }

            ExportBOMData(1);
        }
        else {
            var idDetails = jQuery("#GrdImportableItem").getDataIDs();
            var ChekedVal = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var ids = idDetails[j];
                var Check = $("#ChkImportedItem-" + ids).is(':checked');
                if (Check == true) {
                    ChekedVal = 1;
                    break;
                }

            }

            if (ChekedVal == 0) {
                alert('Nothing to import ! Please select item (s)');
                return;
            }

            $("#ImportRecordAccepatble").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                title: 'Confirmation',
                buttons: {
                    "Ok": function () {
                        $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");

                        var AllGriddata = GetGridValue();
                        var AllControldata = "";
                        AllControldata = ImportIntoGrid();

                        AllGriddata = AllGriddata.concat(AllControldata);
                        var IdI = 1;
                        jQuery("#GridAccessory").jqGrid("clearGridData");
                        for (var i = 0; i <= AllGriddata.length; i++) {
                            jQuery("#GridAccessory").jqGrid('addRowData', i + IdI, AllGriddata[i]);
                            var idDetails = jQuery("#GridAccessory").getDataIDs();
                            var RowColor = $('#GridAccessory').jqGrid('getCell', IdI, 'RowColor');
                            if (RowColor == 2)
                                $('#GridAccessory').find('#' + IdI).css('text-decoration', 'line-through').css('color', 'red');
                        }
                    },
                    "Cancel": function () {
                        $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        }


    });
    //// Buyer Events
    $("#_DDLBuyer").click(function () {
        $("#DDL_Buyer").slideToggle();
    });

    $("#DVBuyer").mouseout(function (event) {

        var list = traverseChildren(DDL_Buyer);

        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }
        $("#DDL_Buyer").slideUp();

    });

    $("#_txtBuyer").click(function () {
        $("#DDL_Buyer").slideToggle();
    });
    $("#_txtBuyer").bind("keyup", function (e) {
        // $("#DDL_Buyer").slideToggle();
        setTimeout(function () {
            BindExportBuyer();
        }, 1000);

    });
    /////@@@@@@

    //// Style Events
    $("#_DDLStyle").click(function () {
        $("#DDL_Style").slideToggle();
    });
    $("#DVStyle").mouseout(function (event) {

        var list = traverseChildren(DDL_Style);

        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }
        $("#DDL_Style").slideUp();

    });
    $("#_txtStyle").click(function () {
        $("#DDL_Style").slideToggle();
    });
    $("#_txtStyle").bind("keyup", function (e) {
        // $("#DDL_Style").slideToggle();
        setTimeout(function () {
            BindExportStyle();
        }, 1000);

    });
    /////@@@@@@

    //// Key Number  Events
    $("#_DDLKey_Number").click(function () {
        $("#DDL_Key_Number").slideToggle();
    });
    $("#DVKey_Number").mouseout(function (event) {

        var list = traverseChildren(DDL_Key_Number);

        var e = event.toElement || event.relatedTarget;
        if (!!~list.indexOf(e)) {
            return;
        }
        $("#DDL_Key_Number").slideUp();

    });
    $("#_txtKey_Number").click(function () {
        $("#DDL_Key_Number").slideToggle();
    });
    $("#_txtKey_Number").bind("keyup", function (e) {
        //  $("#DDL_Key_Number").slideToggle();
        setTimeout(function () {
            BindExportKeyNo();
        }, 1000);
    });
    /////@@@@@@
    $("#_BtnImport").click(function () {
        $("#BtnShowBom").show();
        $("#gbox_GrdImportableItem").show();
        $("#HAllSelKey_Number").val('');
        $('#HAllSelStyle_refId').val('');
        $('#HAllSelStyle_FabAccId').val('');
        $("#_txtStyle").val('-Select-');
        $("#_txtBuyer").val('-Select-');
        $("#_txtKey_Number").val('-Select-');
        $("#ChkStyleSelAll").prop('checked', false);
        $("#ChkKeyNumberSelAll").prop('checked', false);
        $("#ChkBuyerSelAll").prop('checked', false);
        $("#BtnExport").val('Import');
        jQuery("#GrdImportableItem").jqGrid("clearGridData");

        BindExportBuyer();

        $("#DVExportData").dialog({
            title: "Import Data from  another style",
            width: 700,
            height: 300,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });
    $("#BtnShowBom").click(function () {
        var SelKeyNos = ($("#_txtKey_Number").val() == '-Select-' ? '' : $("#_txtKey_Number").val());
        if (SelKeyNos != '') {
            BindImportableItems();
        }
    });
    $("#DDLProcess").change(function () {
        if ($(this).find('option:selected').val() == 'Yes') {
            $("#DDLProcessType").prop('disabled', false);
        }
        else {
            $("#DDLProcessType").prop('disabled', true);
            $("#DDLProcessType").val(0).find('option:selected');
        }
    });
    $('#btnCopyRow').click(function () {

        $("#BtnAdd").css('background', 'red');
        $("#HCurrentRowId").val(0);
        $("#HGridrowId").val(0);
        $("#HLoseFlag").val(0);
        $("#HCurrentFabricRowId").val(0);
        $("#BtnAdd").val('Add');
        DissableEnable(1);

    });
});

function OnLoadJquery(KeyNumber, FinId, CompCode, MatType, CUserName, UserName, CompName, BuyerId, StyleId, ImportPer, ExportPer
    , SamePremises, RepType, updateAvg, HApiURL, Segment) {
    Segments = Segment;
    $("#HApiURL").val(HApiURL);
    $("#HUpdateAvg").val(updateAvg);
    $("#HSamePremises").val(SamePremises);
    $("#HReportType").val(RepType);

    $("#HImportPer").val(ImportPer);
    $("#HExportPer").val(ExportPer);

    if (ImportPer == 1) {
        $("#_BtnImport").show();
    }
    if (ExportPer == 1) {
        // $("#_BtnExport").show();
    }

    $("#lblKeynumber").text(KeyNumber);
    $("#HFinId").val(FinId);
    $("#HCompCode").val(CompCode);
    $("#HMatType").val(MatType);
    $("#HCUserName").val(CUserName);
    $("#HUserName").val(UserName);
    $("#HCompName").val(CompName);
    $("#HBuyerId").val(BuyerId);
    $("#HStyleId").val(StyleId);
    $("#dv_Size").jqxComboBox('disabled', true);



    FunCheckSession();
    //var Check = CheckSession();
    //var number = Check.replace(/[^0-9]/g, '')
    //if (number == 0)
    //    return;
    BinColour('', '0');
    BindAccessoryBom();
    BuyerOrderHeader();
    BindControl();
    BreakUp();
    BindSizeType(0);

    if (SamePremises == 0 || RepType == 1) {
        DissableEnable(0);
    }

}

function BuyerOrderHeader() {
    var JKeyNumber = $("#lblKeynumber").text();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BuyerOrderHeader",

            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKeyNumber), },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {

                    $("#lblBuyer").text(this.Buyer);
                    $("#lblStyle").text(this.Style);
                    $("#lblOrderQty").text(this.Qty);
                    $("#lblCurrence").text(this.Currency);
                    $("#HStyleId").text(this.StyleID);

                    $("#BtnEmbCal").click(function () {
                        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
                        Linkurl = "/UploadDocument/UploadDocNew.aspx?DocumentType=7&KeyNo=" + JKeyNumber + "&StyleNo=" + $("#HStyleId").text() + "&StyleName=" + $("#lblStyle").text();
                        window.open(Linkurl, 'popup_window', 'width=800,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
                    })

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function ThreadCalculationGrid() {

    var JKeyNumber = $("#lblKeynumber").text();
    var ReqFor = $("#DDLReqFor").find("Option:selected").val();
    if (ReqFor == "0" || ReqFor == "") {
        alert("Select Required For");
        return;
    }
    var AccId = $('#DDLAccessory').find('option:selected').val();

    $('#Grd_ThreadCalculation').jqGrid('GridUnload');
    $("#Grd_ThreadCalculation").jqGrid({
        url: URL + "/GetThreadList",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        //loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: JKeyNumber, ReqFor: ReqFor, AccId: AccId },
        colNames: ['', 'Thread Type', 'Thread Avg.'],
        colModel: [
            {
                name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false
                , edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }
                , formatter: checkboxFormatter, sortable: false, search: false
            },
            { name: 'ThreadType', index: 'ThreadType', align: 'Left', width: 90, },
            { name: 'ThreadAvg', index: 'ThreadAvg', align: 'right', width: 90, }
        ],
        height: 200,
        width: 400,
        //height: '90%',
        //rowNum: 10,
        //pager: $('#pager'),
        rowList: [10, 20, 30, 40],
        viewrecords: true,
        caption: '',
        emptyrecords: 'No records found.',
        autowidth: false,
        gridComplete: function () {

            //for (var i = 0; i < valNew.length; i++) {
            //    alert(valNew[i]);
            //}
            //for (var i = 0; i < valNew.length; i++) {
            //    alert(valNew[i]);
            //}

            //ThreadTypeTag +=
            $("#DVThreadCalc").dialog({
                width: 500,
                height: 350,
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 'center'],
                title: 'Thread Calculation'
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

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
    var idDetails = jQuery("#GridAccessory").getDataIDs();
    var ThreadTypeTag = "";
    var Checked = "";
    var Disabled = "";
    for (var j = 0; j < idDetails.length; j++) {
        var TypeTag = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ThreadTypeTag')
        if (TypeTag != "")
            ThreadTypeTag += TypeTag + ","
    }

    var valNew = ThreadTypeTag.split(',');
    var TType = rowObject.ThreadType.toString();
    //if (valNew.find(ele => ele == TType)) {
    //    Checked = "";
    //    Disabled = "Disabled";
    //}

    if (Disabled == "") {
        var CurrentBal = $("#lblThreadCalType").text().split(',');
        if (CurrentBal.find(ele => ele == TType)) {
            Checked = "Checked";
        }
    }

    return '<input type="checkbox" id="ckb-' + options.rowId + '" value="' + TType + '"  ' + Checked + ' ' + Disabled + ' avg="' + rowObject.ThreadAvg + '" class="check" style="margin-left: 2px;" name="checkThreadCal" >';
}


function BindAccessoryBom() {

    var JKeyNumber = $("#lblKeynumber").text();
    var JCompCode = $("#HCompCode").val();
    var JMat_type = $("#HMatType").val();
    var ExportPer = $("#HExportPer").val();
    var importCheckHide = true;
    var FinId = $("#HFinId").val();

    if (ExportPer == 1) {
        importCheckHide = false;
    }

    $('#GridAccessory').jqGrid('GridUnload')
    $("#GridAccessory").jqGrid({
        url: URL + "/BindGRidBOM",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        //loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_number: JKeyNumber, Compcode: JCompCode, Mat_Type: JMat_type, MatID: FinId },
        colNames: ['<input type="checkbox" id="ChkSelectAll" onclick="checkBox(event,this)"> ', 'Accessory', 'Type', 'Size', 'Colour', 'Process', 'Avg.', 'on PCS'
            , 'Cons.', 'Purchase', '	Purchase</br>Type', 'Required</br>For', 'RIHDaysType /Days',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

            { name: 'Select', index: 'Select', align: 'center', width: 10, formatter: ChkSelect, hidden: importCheckHide },
            { name: 'fabric', index: 'fabric', align: 'Left', width: 70 },
            { name: 'print', index: 'print', align: 'Left', width: 70 },
            { name: 'quality', index: 'quality', align: 'Left', width: 70 },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 70 },
            { name: 'ProcessType', index: 'ProcessType', align: 'Left', width: 70 },
            { name: 'consumption', index: 'consumption', width: 30, align: 'right' },
            { name: 'consumption_on', index: 'consumption_on', width: 30, align: 'right' },
            { name: 'ConsumptionUnit', index: 'ConsumptionUnit', align: 'left', width: 30 },
            { name: 'Punitval', index: 'Punitval', align: 'Left', width: 30 },
            { name: 'Purchase_Type', index: 'purchase_type', align: 'Left', width: 43 },
            { name: 'required_FOR', index: 'required_FOR', align: 'Left', width: 60 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, formatter: RIHDaysType, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'Style_Fab_Acc_ID', index: 'Style_Fab_Acc_ID', hidden: true },
            { name: 'Style_Ref_id', index: 'Style_Ref_id', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColorID', index: 'ColorID', hidden: true },
            { name: 'QualityID', index: 'QualityID', hidden: true },
            { name: 'Punit', index: 'Punit', hidden: true },
            { name: 'purchase_typeID', index: 'purchase_typeID', hidden: true },
            { name: 'Acc_Remark', index: 'Acc_Remark', hidden: true },
            { name: 'Rate', index: 'Rate', hidden: true },
            { name: 'Final_Avg', index: 'Final_Avg', hidden: true },
            { name: 'approval_req', index: 'approval_req', hidden: true },
            { name: 'Iunit', index: 'Iunit', hidden: true },
            { name: 'RowColor', index: 'RowColor', hidden: true },
            { name: 'Row', index: 'Row', hidden: true },
            { name: 'ROWID', index: 'ROWID', hidden: true },
            { name: 'process', index: 'process', hidden: true },
            { name: 'Size_Break', index: 'Size_Break', hidden: true },
            { name: 'sample_avg', index: 'sample_avg', hidden: true },
            { name: 'colReq', index: 'colReq', hidden: true },
            { name: 'fabric_processed', index: 'fabric_processed', hidden: true },
            { name: 'Edpbreakup1', index: 'Edpbreakup1', hidden: true },
            { name: 'AllSizeData', index: 'AllSizeData', hidden: true },
            { name: 'AllPrintBreakup', index: 'AllPrintBreakup', hidden: true },
            { name: 'AllColorBreakup', index: 'AllColorBreakup', hidden: true },
            { name: 'AllCountryBreakup', index: 'AllCountryBreakup', hidden: true },
            { name: 'AllPONOBreakup', index: 'AllPONOBreakup', hidden: true },
            { name: 'AllItemBreakup', index: 'AllItemBreakup', hidden: true },
            { name: 'AllEDPNOBreakup', index: 'AllEDPNOBreakup', hidden: true },
            { name: 'AllStyleBreakup', index: 'AllStyleBreakup', hidden: true },
            { name: 'AllStoreBreakup', index: 'AllStoreBreakup', hidden: true },
            { name: 'CountReq', index: 'CountReq', hidden: true },
            { name: 'KeyStatus', index: 'KeyStatus', hidden: true },
            { name: 'SamePremises', index: 'SamePremises', hidden: true },
            { name: 'BreakupSizeStyleID', index: 'BreakupSizeStyleID', hidden: true },
            { name: 'ThreadType', index: 'ThreadType', hidden: true },
            { name: 'Update', index: 'Update', hidden: true },
            { name: 'ThreadTypeTag', index: 'ThreadTypeTag', hidden: true },
            { name: 'Cad_MasterId', index: 'Cad_MasterId', hidden: true },
            { name: 'ShrinkWindow', index: 'ShrinkWindow', hidden: true },
            { name: 'TaggedAvg', index: 'TaggedAvg', hidden: true },
        ],
        //pager: '#GridAccessoryPagging',
        height: 180,
        width: 983,
        rowNum: 1000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        onSelectRow: function (ids) {

            FunCheckSession();
            SelectedDropdownList(ids);

            //var Check = CheckSession();
            //var number = Check.replace(/[^0-9]/g, '')
            //if (number == 0)
            //    return;

            $('#btnCopyRow').show();

            $("#BtnAdd").val('Update');
            $("#HGridrowId").val(ids);
            $("#HCurrentRowId").val($('#GridAccessory').jqGrid('getCell', ids, 'Row'));
            $("#FabricDetailTable").show();
            $("#HStyle_Fab_Acc_ID").val('');
            var Style_Fab_Acc_ID = $('#GridAccessory').jqGrid('getCell', ids, 'Style_Fab_Acc_ID');
            $("#HStyle_Fab_Acc_ID").val(Style_Fab_Acc_ID);



            var Cad_MasterId = $('#GridAccessory').jqGrid('getCell', ids, 'Cad_MasterId');
            $("#hdCad_MasterId").val(Cad_MasterId);


            var CountReq = $('#GridAccessory').jqGrid('getCell', ids, 'CountReq');
            var KeyStatus = $('#GridAccessory').jqGrid('getCell', ids, 'KeyStatus');
            var FabricID = $('#GridAccessory').jqGrid('getCell', ids, 'FabricID');
            var ShrinkWindow = $('#GridAccessory').jqGrid('getCell', ids, 'ShrinkWindow');
            var required_FOR = $('#GridAccessory').jqGrid('getCell', ids, 'required_FOR');
            if (ShrinkWindow == 1)
                $("#btnShrinkage").show();
            else
                $("#btnShrinkage").hide();

            SamePremises = $("#HSamePremises").val();

            var RepType = $("#HReportType").val();
            var ThreadType = $('#GridAccessory').jqGrid('getCell', ids, 'ThreadType');
            if ((FabricID == 19 || FabricID == 20 || FabricID == 21)) {
                $('#TDThreadHead').show();
                $('#TDThreadType').show();
                $('#DDLThreadType').val(ThreadType).find('option:selected');

            }
            else {
                $('#DDLThreadType').val(0).find('option:selected');
                $('#TDThreadHead').hide();
                $('#TDThreadType').hide();
            }

            if ((FabricID == 19 || FabricID == 20 || FabricID == 21 || FabricID == 9) && required_FOR != 'Beading Order') {//|| FabricID == 46 
                $('.Tagging').show();
            }
            else {
                $('.Tagging').hide();
            }

            $("#HStyle_ref_ID").val('');
            var Style_Ref_id = $('#GridAccessory').jqGrid('getCell', ids, 'Style_Ref_id');
            $("#HStyle_ref_ID").val(Style_Ref_id);

            var MatType = $("#HMatType").val();

            var Size_Break = $('#GridAccessory').jqGrid('getCell', ids, 'Size_Break');

            if (Size_Break == "1" || Size_Break == 'true') {
                $("#SizebreakUp").show();
                $("#ChkSizeBreakup").prop("checked", true);
            }
            else {
                $("#SizebreakUp").hide();
                $("#ChkSizeBreakup").prop("checked", false);
            }

            var Edpbreakup1 = $('#GridAccessory').jqGrid('getCell', ids, 'Edpbreakup1');
            if (Edpbreakup1 == "1" || Edpbreakup1 == 'true' || Edpbreakup1 == 'Y') {
                $("#GridBreakup").show();
                $("#ChkFabaccBreakup").prop("checked", true);
            }
            else {
                $("#GridBreakup").hide();
                $("#ChkFabaccBreakup").prop("checked", false);
            }

            var disStatus = 0;
            if (CountReq > 0 || KeyStatus == 1 || SamePremises == 0 || RepType == "1") {
                DissableEnable(0);
                disStatus = 1;
                if (KeyStatus == 1) {
                    $("#_BtnImport").hide();
                    //   $("#_BtnExport").hide();
                }
            }
            else {
                DissableEnable(1);

                if (KeyStatus == 0) {
                    $("#_BtnImport").show();
                    //$("#_BtnExport").show();
                }
            }

            var HUpdateAvg = $("#HUpdateAvg").val();

            if (CountReq > 0 && KeyStatus == 0 && SamePremises == 1 && RepType == "0") {

                $("#AddNew").show();
                $("#BtnFinalSave").show();
                $("#btnReset").show();
                $("#BtnAdd").show();
                $("#_BtnImport").show();
                // $("#_BtnExport").show();
                $('#btnCopyRow').show();

                $("#AddNew").removeAttr("disabled");
                $("#BtnFinalSave").removeAttr("disabled");
                $("#btnReset").removeAttr("disabled");
                $("#BtnAdd").removeAttr("disabled");
                $("#_BtnImport").removeAttr("disabled");
                $("#_BtnExport").removeAttr("disabled");
                $('#btnCopyRow').removeAttr("disabled");
                $("#TxtConsumptionOn").removeAttr("disabled");
                $("#TxtConsumption").removeAttr("disabled");
                $("#DDLReqFor").removeAttr("disabled");
                $("#DDLRIHType").removeAttr("disabled");
                $("#txtRIHDays").removeAttr("disabled");
                $("#DDLThreadType").removeAttr("disabled");
                $("#btnTagCalculation").removeAttr("disabled");

                $("#btnTagCal").removeAttr("disabled");
            }

            BreakUp();

            EditAllBreakUp(ids, disStatus);

        },
        gridComplete: function () {
            var rows = $("#GridAccessory").getDataIDs();
            if (rows.length >= 1) {

                var Style_Fab_Acc_ID = $('#GridAccessory').jqGrid('getCell', 1, 'Style_Fab_Acc_ID');
                var CountReq = $('#GridAccessory').jqGrid('getCell', 1, 'CountReq');
                var KeyStatus = $('#GridAccessory').jqGrid('getCell', 1, 'KeyStatus');
                var SamePremises = $('#GridAccessory').jqGrid('getCell', 1, 'SamePremises');

                //if (CountReq > 0 || KeyStatus == 1 || SamePremises == 0)
                if (KeyStatus == 1 || SamePremises == 0) {
                    DissableEnable(0);
                    if (KeyStatus == 1) {
                        $("#_BtnImport").hide();
                    }
                }
                else {
                    DissableEnable(1);
                    if (KeyStatus == 0) {
                        $("#_BtnImport").show();
                        // $("#_BtnExport").show();
                    }
                }
            }

            var rows = $("#GridAccessory").getDataIDs();
            for (var i = 0; i < rows.length; i++) {

                var RowColor = $("#GridAccessory").getCell(rows[i], "RowColor");
                if (RowColor == "2") {
                    $('#GridAccessory').find('#' + rows[i]).css('text-decoration', 'line-through').css('color', 'red');
                }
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

    $("#GridAccessory").jqGrid("setGroupHeaders", {
        useColSpanStyle: true,
        groupHeaders: [
            {
                startColumnName: "consumption", numberOfColumns: 2, align: 'center', titleText: 'Consumption'
            },
            {
                startColumnName: "ConsumptionUnit", numberOfColumns: 2, align: 'center', titleText: 'Unit'
            }
        ]
    });


}

function ChkSelect(cellvalue, options, rowObject) {
    return '<input type="checkbox" class="CChildBox" id="ChkSelect-' + options.rowId + '" onchange="CheckChildBox();" >';
}
function RIHDaysType(cellvalue, options, rowObject) {
    return '<label id="lblDaysType-' + options.rowId + '">' + rowObject.DaysType + '</label> <label id="lblFabricDays-' + options.rowId + '">' + rowObject.FabricDays + '</label>';
}
function GridSizeBreakup(Style_Fab_Acc_ID, JMat_type, SizeId, rowid) {

    var JKeyNumber = $("#lblKeynumber").text();

    $('#GrdSizeBreakup').jqGrid('GridUnload')
    $("#GrdSizeBreakup").jqGrid({
        url: URL + "/BindGridSizeBreakup",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_number: JKeyNumber, StyleFabAccID: Style_Fab_Acc_ID, Mat_type: JMat_type, SizeId: SizeId },
        colNames: ['Order Size',
            'Avg.', 'Avg.', 'Avg.',
            'Avg.', 'Avg.', 'Avg.',
            'Avg.', 'Avg.', 'Avg.',
            'Avg.', 'Avg.', 'Avg.',
            'Avg.', 'Avg.', 'Avg.',
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'TypeNAme', index: 'TypeNAme', align: 'Left', width: 140, formatter: BtnAutoSelect },
            { name: 'OrderSize1', index: 'OrderSize1', align: 'Left', width: 60, formatter: ORderSize1 },
            { name: 'OrderSize2', index: 'OrderSize2', align: 'Left', width: 60, formatter: ORderSize2 },
            { name: 'OrderSize3', index: 'OrderSize3', align: 'Left', width: 60, formatter: ORderSize3 },
            { name: 'OrderSize4', index: 'OrderSize4', align: 'Left', width: 60, formatter: ORderSize4 },
            { name: 'OrderSize5', index: 'OrderSize5', align: 'right', width: 60, formatter: ORderSize5 },
            { name: 'OrderSize6', index: 'OrderSize6', align: 'right', width: 60, formatter: ORderSize6 },
            { name: 'OrderSize7', index: 'OrderSize7', align: 'Left', width: 60, formatter: ORderSize7 },
            { name: 'OrderSize8', index: 'OrderSize8', align: 'Left', width: 60, formatter: ORderSize8 },
            { name: 'OrderSize9', index: 'OrderSize9', align: 'Left', width: 60, formatter: ORderSize9 },
            { name: 'OrderSize10', index: 'OrderSize10', align: 'Left', width: 60, formatter: ORderSize10 },
            { name: 'OrderSize11', index: 'OrderSize11', align: 'Left', width: 60, formatter: ORderSize11 },
            { name: 'OrderSize12', index: 'OrderSize12', align: 'Left', width: 60, formatter: ORderSize12 },
            { name: 'OrderSize13', index: 'OrderSize13', align: 'Left', width: 60, formatter: ORderSize13 },
            { name: 'OrderSize14', index: 'OrderSize14', align: 'Left', width: 60, formatter: ORderSize14 },
            { name: 'OrderSize15', index: 'OrderSize15', align: 'Left', width: 60, formatter: ORderSize15 },
            { name: 'MatAvg1', index: 'MatAvg1', hidden: true },
            { name: 'MatAvg2', index: 'MatAvg2', hidden: true },
            { name: 'MatAvg3', index: 'MatAvg3', hidden: true },
            { name: 'MatAvg4', index: 'MatAvg4', hidden: true },
            { name: 'MatAvg5', index: 'MatAvg5', hidden: true },
            { name: 'MatAvg6', index: 'MatAvg6', hidden: true },
            { name: 'MatAvg7', index: 'MatAvg7', hidden: true },
            { name: 'MatAvg8', index: 'MatAvg8', hidden: true },
            { name: 'MatAvg9', index: 'MatAvg9', hidden: true },
            { name: 'MatAvg10', index: 'MatAvg10', hidden: true },
            { name: 'MatAvg11', index: 'MatAvg11', hidden: true },
            { name: 'MatAvg12', index: 'MatAvg12', hidden: true },
            { name: 'MatAvg13', index: 'MatAvg13', hidden: true },
            { name: 'MatAvg14', index: 'MatAvg14', hidden: true },
            { name: 'MatAvg15', index: 'MatAvg15', hidden: true },
            { name: 'MatSize1', index: 'MatSize1', hidden: true },
            { name: 'MatSize2', index: 'MatSize2', hidden: true },
            { name: 'MatSize3', index: 'MatSize3', hidden: true },
            { name: 'MatSize4', index: 'MatSize4', hidden: true },
            { name: 'MatSize5', index: 'MatSize5', hidden: true },
            { name: 'MatSize6', index: 'MatSize6', hidden: true },
            { name: 'MatSize7', index: 'MatSize7', hidden: true },
            { name: 'MatSize8', index: 'MatSize8', hidden: true },
            { name: 'MatSize9', index: 'MatSize9', hidden: true },
            { name: 'MatSize10', index: 'MatSize10', hidden: true },
            { name: 'MatSize11', index: 'MatSize11', hidden: true },
            { name: 'MatSize12', index: 'MatSize12', hidden: true },
            { name: 'MatSize13', index: 'MatSize13', hidden: true },
            { name: 'MatSize14', index: 'MatSize14', hidden: true },
            { name: 'MatSize15', index: 'MatSize15', hidden: true },
            { name: 'Row', index: 'Row', hidden: true },
            { name: 'Size_Type', index: 'Size_Type', hidden: true },
            { name: 'Style_Fab_Acc_ID', index: 'Style_Fab_Acc_ID', hidden: true },
            { name: 'CompCode', index: 'CompCode', hidden: true },
            { name: 'Type', index: 'Type', hidden: true },

            { name: 'Text1', index: 'Text1', hidden: true },
            { name: 'Text2', index: 'Text2', hidden: true },
            { name: 'Text3', index: 'Text3', hidden: true },
            { name: 'Text4', index: 'Text4', hidden: true },
            { name: 'Text5', index: 'Text5', hidden: true },
            { name: 'Text6', index: 'Text6', hidden: true },
            { name: 'Text7', index: 'Text7', hidden: true },
            { name: 'Text8', index: 'Text8', hidden: true },
            { name: 'Text9', index: 'Text9', hidden: true },
            { name: 'Text10', index: 'Text10', hidden: true },
            { name: 'Text11', index: 'Text11', hidden: true },
            { name: 'Text12', index: 'Text12', hidden: true },
            { name: 'Text13', index: 'Text13', hidden: true },
            { name: 'Text14', index: 'Text14', hidden: true },
            { name: 'Text15', index: 'Text15', hidden: true },
            { name: 'StyleId', index: 'StyleId', hidden: true },
            { name: 'SelectSizeType', index: 'SelectSizeType', hidden: true },
        ],
        height: 'auto',
        width: 'auto',
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        gridComplete: function () {
            HideSizeBreakup();
            BindSizeofSizegrid(0, '', '');
            if (rowid != "0")
                BindEditSizeBreak(rowid);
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

function BtnAutoSelect(cellvalue, options, rowObject) {
    var CtrlString = "<label id='LblStyleNo-" + options.rowId + "'>" + rowObject.StyleNo + "</label> ";
    CtrlString += "<input type='radio' id='RdEnableDisable-" + options.rowId + "' name='RdSize' onchange='ChangeSizeEable(" + options.rowId + ",0)' /><br/>";

    CtrlString += "<label id='LblTypeName-" + options.rowId + "'>" + rowObject.TypeNAme + "</label>";
    CtrlString += "<input type='button' id='BtnAutoselect-" + options.rowId + "' value='Same Size'  title='Auto Select Order Size' onclick='AutoSelectSize(" + options.rowId + ");' /> ";
    return CtrlString;
}

function ORderSize1(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q1-" + options.rowId + "'  value='" + rowObject.OrderSize1 + "' class='Ginputtxt1' disabled='disabled' /> <br/>";
    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q1-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",1);' disabled='disabled'> </select> <br/>"

    CtrlString += "<input type='text' id='TxtSize_Q1-" + options.rowId + "' placeholder='-Select-'";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",1,event);' class='TxtSizename'";
    //  CtrlString += "   disabled='disabled'></div>";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",1)' disabled='disabled'></div>";

    CtrlString += "<input type='text' id='txt_QAvg1-" + options.rowId + "' value='" + rowObject.MatAvg1 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);' disabled='disabled' />";
    return CtrlString;
}

function ORderSize2(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q2-" + options.rowId + "' value='" + rowObject.OrderSize2 + "' class='Ginputtxt1' disabled='disabled'/> <br/>";


    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q2-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",2);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q2-" + options.rowId + "' placeholder='-Select-'";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",2,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",2)' disabled='disabled'></div>";
    // CtrlString += "   disabled='disabled'></div>";
    CtrlString += "<input type='text' id='txt_QAvg2-" + options.rowId + "' value='" + rowObject.MatAvg2 + "' class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);'  disabled='disabled'/>";
    return CtrlString;

}
function ORderSize3(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q3-" + options.rowId + "' value='" + rowObject.OrderSize3 + "' class='Ginputtxt1' disabled='disabled'/> <br/>";

    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q3-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",3);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q3-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",3,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",3)' disabled='disabled'></div>";
    //  CtrlString += "   disabled='disabled'></div>";
    CtrlString += "<input type='text' id='txt_QAvg3-" + options.rowId + "' value='" + rowObject.MatAvg3 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);'  disabled='disabled'/>";
    return CtrlString;

}
function ORderSize4(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q4-" + options.rowId + "' value='" + rowObject.OrderSize4 + "'  class='Ginputtxt1' disabled='disabled' /> <br/>";

    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q4-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",4);' disabled='disabled'> </select> <br/>";
    CtrlString += "<input type='text' id='TxtSize_Q4-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",4,event);' class='TxtSizename'";
    CtrlString += " onclick='GridSizeTextClick(" + options.rowId + ",4)' disabled='disabled'></div>";
    //  CtrlString += "   disabled='disabled'></div>";
    CtrlString += "<input type='text' id='txt_QAvg4-" + options.rowId + "' value='" + rowObject.MatAvg4 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);' disabled='disabled' />";
    return CtrlString;
}
function ORderSize5(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q5-" + options.rowId + "' value='" + rowObject.OrderSize5 + "'  class='Ginputtxt1' disabled='disabled'/> <br/>";


    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q5-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",5);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q5-" + options.rowId + "' placeholder='-Select-'";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",5,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",5)' disabled='disabled'></div>";
    // CtrlString += "   disabled='disabled'></div>";
    CtrlString += "<input type='text' id='txt_QAvg5-" + options.rowId + "' value='" + rowObject.MatAvg5 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);' disabled='disabled' />";
    return CtrlString;
}
function ORderSize6(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q6-" + options.rowId + "' value='" + rowObject.OrderSize6 + "'  class='Ginputtxt1' disabled='disabled'/> <br/>";



    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q6-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",6);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q6-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",6,event);' class='TxtSizename'";
    CtrlString += " onclick='GridSizeTextClick(" + options.rowId + ",6)' disabled='disabled'></div>";
    //CtrlString += "   disabled='disabled'></div>";


    CtrlString += "<input type='text' id='txt_QAvg6-" + options.rowId + "' value='" + rowObject.MatAvg6 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);'  disabled='disabled'/>";
    return CtrlString;
}
function ORderSize7(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q7-" + options.rowId + "' value='" + rowObject.OrderSize7 + "'  class='Ginputtxt1' disabled='disabled' /> <br/>";


    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q7-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",7);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q7-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",7,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",7)' disabled='disabled'></div>";
    // CtrlString += "   disabled='disabled'></div>";

    CtrlString += "<input type='text' id='txt_QAvg7-" + options.rowId + "' value='" + rowObject.MatAvg7 + "'  class='Ginputtxt'onkeypress='return restrictInput(this, event, integerOnly);'  disabled='disabled'/>";
    return CtrlString;

}
function ORderSize8(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q8-" + options.rowId + "' value='" + rowObject.OrderSize8 + "'  class='Ginputtxt1' disabled='disabled'/> <br/>";

    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q8-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",8);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q8-" + options.rowId + "' placeholder='-Select-'";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",8,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",8)' disabled='disabled'></div>";
    //CtrlString += "   disabled='disabled'></div>";
    CtrlString += "<input type='text' id='txt_QAvg8-" + options.rowId + "' value='" + rowObject.MatAvg8 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);'  disabled='disabled'/>";
    return CtrlString;

}
function ORderSize9(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q9-" + options.rowId + "' value='" + rowObject.OrderSize9 + "'  class='Ginputtxt1' disabled='disabled' /> <br/>";


    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q9-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",9);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q9-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",9,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",9)' disabled='disabled'></div>";
    //  CtrlString += "   disabled='disabled'></div>";

    CtrlString += "<input type='text' id='txt_QAvg9-" + options.rowId + "' value='" + rowObject.MatAvg9 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);' disabled='disabled' />";
    return CtrlString;
}
function ORderSize10(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q10-" + options.rowId + "' value='" + rowObject.OrderSize10 + "'  class='Ginputtxt1' disabled='disabled'/> <br/>";


    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q10-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",10);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q10-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",10,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",10)' disabled='disabled'></div>";
    // CtrlString += "   disabled='disabled'></div>";


    CtrlString += "<input type='text' id='txt_QAvg10-" + options.rowId + "' value='" + rowObject.MatAvg10 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);'  disabled='disabled'/>";
    return CtrlString;
}
function ORderSize11(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q11-" + options.rowId + "' value='" + rowObject.OrderSize11 + "' class='Ginputtxt1' disabled='disabled'  /> <br/>";


    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q11-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",11);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q11-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",11,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",11)' disabled='disabled'></div>";
    // CtrlString += "   disabled='disabled'></div>";

    CtrlString += "<input type='text' id='txt_QAvg11-" + options.rowId + "' value='" + rowObject.MatAvg11 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);' disabled='disabled' />";
    return CtrlString;
}
function ORderSize12(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q12-" + options.rowId + "' value='" + rowObject.OrderSize12 + "'  class='Ginputtxt1' disabled='disabled' /> <br/>";


    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q12-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",12);' disabled='disabled'> </select> <br/>"

    CtrlString += "<input type='text' id='TxtSize_Q12-" + options.rowId + "' placeholder='-Select-'";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",12,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",12)' disabled='disabled'></div>";
    //CtrlString += "   disabled='disabled'></div>";

    CtrlString += "<input type='text' id='txt_QAvg12-" + options.rowId + "' value='" + rowObject.MatAvg12 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);' disabled='disabled' />";
    return CtrlString;
}
function ORderSize13(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q13-" + options.rowId + "' value='" + rowObject.OrderSize13 + "' class='Ginputtxt1' disabled='disabled' /> <br/>";



    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q13-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",13);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q13-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",13,event);' class='TxtSizename'";
    CtrlString += " onclick='GridSizeTextClick(" + options.rowId + ",13)' disabled='disabled'></div>";
    // CtrlString += "   disabled='disabled'></div>";
    CtrlString += "<input type='text' id='txt_QAvg13-" + options.rowId + "' value='" + rowObject.MatAvg13 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);'  disabled='disabled'/>";
    return CtrlString;
}
function ORderSize14(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q14-" + options.rowId + "' value='" + rowObject.OrderSize14 + "'  class='Ginputtxt1' disabled='disabled'/> <br/>";


    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q14-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",14);' disabled='disabled'> </select> <br/>"
    CtrlString += "<input type='text' id='TxtSize_Q14-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",14,event);' class='TxtSizename'";
    CtrlString += "  onclick='GridSizeTextClick(" + options.rowId + ",14)'></div>";
    //   CtrlString += "   disabled='disabled'></div>";

    CtrlString += "<input type='text' id='txt_QAvg14-" + options.rowId + "' value='" + rowObject.MatAvg14 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);' disabled='disabled' />";
    return CtrlString;
}
function ORderSize15(cellvalue, options, rowObject) {
    var CtrlString = "<input type='text' id='txt_Q15-" + options.rowId + "' value='" + rowObject.OrderSize15 + "'  class='Ginputtxt1' disabled='disabled' /> <br/>";
    CtrlString += "<div class='select-editableG'>";
    CtrlString += " <select  id='drp_Q15-" + options.rowId + "' class='Drp_Q' onchange='GridSizeDDlChange(" + options.rowId + ",15);' disabled='disabled'> </select> <br/>"

    CtrlString += "<input type='text' id='TxtSize_Q15-" + options.rowId + "' placeholder='-Select-' ";
    CtrlString += " onkeyup='GridSizeTextChange(" + options.rowId + ",15,event);' class='TxtSizename'";
    CtrlString += " onclick='GridSizeTextClick(" + options.rowId + ",15)' disabled='disabled'></div>";
    //CtrlString += "   disabled='disabled'></div>";
    CtrlString += "<input type='text' id='txt_QAvg15-" + options.rowId + "' value='" + rowObject.MatAvg15 + "'  class='Ginputtxt' onkeypress='return restrictInput(this, event, integerOnly);'  disabled='disabled'/>";
    return CtrlString;
}
function HideSizeBreakup() {

    var idDetails = jQuery("#GrdSizeBreakup").getDataIDs();

    var col = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var rowId = j + 1;

        var OrderSize1 = $('#txt_Q1-' + rowId).val();
        if (OrderSize1 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize1")
        }
        else {
            if (col < 1)
                col = 1;
            if ($('#txt_QAvg1-' + rowId).val() == '0')
                $('#txt_QAvg1-' + rowId).val('0');
        }

        var OrderSize2 = $('#txt_Q2-' + rowId).val();
        if (OrderSize2 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize2")
        }
        else {
            if (col < 2)
                col = 2;
            if ($('#txt_QAvg2-' + rowId).val() == '0')
                $('#txt_QAvg2-' + rowId).val('0');
        }

        var OrderSize3 = $('#txt_Q3-' + rowId).val();
        if (OrderSize3 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize3")
        }
        else {
            if (col < 3)
                col = 3;
            if ($('#txt_QAvg3-' + rowId).val() == '0')
                $('#txt_QAvg3-' + rowId).val('0');
        }

        var OrderSize4 = $('#txt_Q4-' + rowId).val();
        if (OrderSize4 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize4")
        }
        else {
            if (col < 4)
                col = 4;
            if ($('#txt_QAvg4-' + rowId).val() == '0')
                $('#txt_QAvg4-' + rowId).val('0');
        }

        var OrderSize5 = $('#txt_Q5-' + rowId).val();
        if (OrderSize5 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize5")
        }
        else {
            if (col < 5)
                col = 5;
            if ($('#txt_QAvg5-' + rowId).val() == '0')
                $('#txt_QAvg5-' + rowId).val('0');
        }

        var OrderSize6 = $('#txt_Q6-' + rowId).val();
        if (OrderSize6 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize6")
        }
        else {
            if (col < 6)
                col = 6;
            if ($('#txt_QAvg6-' + rowId).val() == '0')
                $('#txt_QAvg6-' + rowId).val('0');
        }

        var OrderSize7 = $('#txt_Q7-' + rowId).val();
        if (OrderSize7 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize7")
        }
        else {
            if (col < 7)
                col = 7;
            if ($('#txt_QAvg7-' + rowId).val() == '0')
                $('#txt_QAvg7-' + rowId).val('0');
        }

        var OrderSize8 = $('#txt_Q8-' + rowId).val();
        if (OrderSize8 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize8")
        }
        else {
            if (col < 8)
                col = 8;
            if ($('#txt_QAvg8-' + rowId).val() == '0')
                $('#txt_QAvg8-' + rowId).val('0');
        }

        var OrderSize9 = $('#txt_Q9-' + rowId).val();
        if (OrderSize9 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize9")
        }
        else {
            if (col < 9)
                col = 9;
            if ($('#txt_QAvg9-' + rowId).val() == '0')
                $('#txt_QAvg9-' + rowId).val('0');
        }

        var OrderSize10 = $('#txt_Q10-' + rowId).val();
        if (OrderSize10 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize10")
        }
        else {
            if (col < 10)
                col = 10;
            if ($('#txt_QAvg10-' + rowId).val() == '0')
                $('#txt_QAvg10-' + rowId).val('0');
        }

        var OrderSize11 = $('#txt_Q11-' + rowId).val();
        if (OrderSize11 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize11")
        }
        else {
            if (col < 11)
                col = 11;
            if ($('#txt_QAvg11-' + rowId).val() == '0')
                $('#txt_QAvg11-' + rowId).val('0');
        }

        var OrderSize12 = $('#txt_Q12-' + rowId).val();
        if (OrderSize12 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize12")
        }
        else {
            if (col < 12)
                col = 12;
            if ($('#txt_QAvg12-' + rowId).val() == '0')
                $('#txt_QAvg12-' + rowId).val('0');
        }

        var OrderSize13 = $('#txt_Q13-' + rowId).val();
        if (OrderSize13 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize13")
        }
        else {
            if (col < 13)
                col = 13;
            if ($('#txt_QAvg13-' + rowId).val() == '0')
                $('#txt_QAvg13-' + rowId).val('0');
        }

        var OrderSize14 = $('#txt_Q14-' + rowId).val();
        if (OrderSize14 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize14")
        }
        else {
            if (col < 14)
                col = 14;
            if ($('#txt_QAvg14-' + rowId).val() == '0')
                $('#txt_QAvg14-' + rowId).val('0');
        }

        var OrderSize15 = $('#txt_Q15-' + rowId).val();
        if (OrderSize15 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize15")
        }
        else {
            if (col < 15)
                col = 15;
            if ($('#txt_QAvg15-' + rowId).val() == '0')
                $('#txt_QAvg15-' + rowId).val('0');
        }
    }

    for (var j = ++col; j <= 15; j++) {
        $("#GrdSizeBreakup").hideCol("OrderSize" + j);
    }

}
//Fabric Detail 
function SelectedDropdownList(rowId) {

    var AccID = $('#GridAccessory').jqGrid('getCell', rowId, 'FabricID');
    $("#DDLAccessory").val(AccID).attr('selected', 'selected');
    BinUom();
    BinRequiredFor();
    GetMaxRate();
    var TypeID = $('#GridAccessory').jqGrid('getCell', rowId, 'PrintID');
    var Type = $('#GridAccessory').jqGrid('getCell', rowId, 'print');
    BinType(Type, TypeID);

    if (Type != '')
        $("#TxtType").val(Type);
    else
        $("#TxtType").val('-Select-');

    var ColorID = $('#GridAccessory').jqGrid('getCell', rowId, 'ColorID');
    var Colour = $('#GridAccessory').jqGrid('getCell', rowId, 'Colour');

    $("#dv_Colour").jqxComboBox('val', ColorID);

    //BinColour(Colour, ColorID);

    //if (Colour != '')
    //    $("#TxtColour").val(Colour);
    //else
    //    $("#TxtColour").val('-Select-');


    var consumption = $('#GridAccessory').jqGrid('getCell', rowId, 'consumption');
    var consumption_on = $('#GridAccessory').jqGrid('getCell', rowId, 'consumption_on');

    $("#TxtConsumptionOn").val(consumption_on);
    $("#TxtConsumption").val(consumption);

    $("#HOldConsumptionOn").val(consumption_on);
    $("#HOldConsumption").val(consumption);

    var ThreadTypeTag = $('#GridAccessory').jqGrid('getCell', rowId, 'ThreadTypeTag');
    $("#lblThreadCalType").text(ThreadTypeTag);

    var TaggedAvg = $('#GridAccessory').jqGrid('getCell', rowId, 'TaggedAvg');
    $("#hdTagAvg").val(TaggedAvg);

    var CountReq = $('#GridAccessory').jqGrid('getCell', rowId, 'CountReq');
    $("#HCountReq").val(CountReq);

    var Acc_Remark = $('#GridAccessory').jqGrid('getCell', rowId, 'Acc_Remark');
    $("#txtremark").val(Acc_Remark);

    var Final_Avg = $('#GridAccessory').jqGrid('getCell', rowId, 'Final_Avg');
    $("#FinalAvg").val(Final_Avg);

    var Rate = $('#GridAccessory').jqGrid('getCell', rowId, 'Rate');
    $("#TxtRate").val(Rate);
    var fabric_processed = $('#GridAccessory').jqGrid('getCell', rowId, 'fabric_processed');

    var ProcessType = $('#GridAccessory').jqGrid('getCell', rowId, 'ProcessType');

    if (fabric_processed == 1) {
        $('#DDLProcess option').map(function () {
            if ($(this).text() == 'Yes') return this;
        }).attr('selected', 'selected');

        $('#DDLProcessType option').map(function () {
            if ($(this).text() == ProcessType) return this;
        }).attr('selected', 'selected');

        $("#DDLProcessType").prop('disabled', false);

        // $("#DDLProcessType").val(ProcessType).find('option:selected');
    }

    if (fabric_processed == 0) {
        $('#DDLProcess option').map(function () {
            if ($(this).text() == 'No') return this;
        }).attr('selected', 'selected');

        $("#DDLProcessType").val(0).find('option:selected');
        $("#DDLProcessType").prop('disabled', true);
    }

    var required_FOR = $('#GridAccessory').jqGrid('getCell', rowId, 'required_FOR');
    $('#DDLReqFor option').map(function () {
        if ($(this).text() == required_FOR) return this;
    }).attr('selected', 'selected');

    var DaysType = $('#lblDaysType-' + rowId).text();

    $('#DDLRIHType option').map(function () {
        if ($(this).text() == DaysType) return this;
    }).attr('selected', 'selected');

    var FabricDays = $('#lblFabricDays-' + rowId).text();
    $("#txtRIHDays").val(FabricDays);

    var purchase_typeID = $('#GridAccessory').jqGrid('getCell', rowId, 'purchase_typeID');
    $("#DDLPurchaseType").val(purchase_typeID).attr('selected', 'selected');
    var Iunit = $('#GridAccessory').jqGrid('getCell', rowId, 'Iunit');
    $("#DDLCUOM").val(Iunit).attr('selected', 'selected');

    var Punit = $('#GridAccessory').jqGrid('getCell', rowId, 'Punit');
    BindPUOM(Iunit, Punit);

    //$("#DDLPUOM").val(Punit).attr('selected', 'selected');


    var Style_Fab_Acc_ID = $('#GridAccessory').jqGrid('getCell', rowId, 'Style_Fab_Acc_ID');
    var colReq = $('#GridAccessory').jqGrid('getCell', rowId, 'colReq');
    var ROWID = $('#GridAccessory').jqGrid('getCell', rowId, 'ROWID');
    $("#HCurrentFabricRowId").val(ROWID);

    if (colReq == "1")
        $("#ChkColor").prop("checked", true);
    else
        $("#ChkColor").prop("checked", false);

    //Slow 

    var MatType = $("#HMatType").val();

    GetAvgUpdateRequest(Style_Fab_Acc_ID);
    GridSizeBreakup(Style_Fab_Acc_ID, MatType, 0, rowId);

    var SizeID = $('#GridAccessory').jqGrid('getCell', rowId, 'QualityID');
    var Size = $('#GridAccessory').jqGrid('getCell', rowId, 'quality');

    var AllSizeData = $('#GridAccessory').jqGrid('getCell', rowId, 'AllSizeData');


    //if (AllSizeData != '')
    //    BindEditSizeBreak(rowId);
    //else
    //    SelectSizebreakup();

    if (AllSizeData == '')
        SelectSizebreakup();

    BindSize(SizeID, Size);

    if (Size != '')
        $("#TxtSize").val(Size);
    else
        $("#TxtSize").val('-Select-');


    GetStyleDetail(Style_Fab_Acc_ID, AccID, TypeID, SizeID, ColorID, 'A');

    //BreakUp();
    ////BindSelectedBreakup(Style_Fab_Acc_ID);

    //EditAllBreakUp(rowId);

    var RowColor = $('#GridAccessory').jqGrid('getCell', rowId, 'RowColor');
    if (RowColor == 2) {
        $("#btnDelete").val('Undo');
    }
    else {
        $("#btnDelete").val('Delete');
    }

}
///BrerakUp
function BreakUp() {
    BindBreakupColour();
    BindBreakupPrint();
    BindBreakupCountry();
    BindBreakupPonumber();
    BindBreakupDESCRIPTION();
    BindBreakupEDP_NUMBER();
    BindBreakupStyle();
    BindBreakupStore()
}
function BindBreakupColour() {

    $('#DivColour').find('label').remove();
    $('#DivColour').find('br').remove();
    var JKey_Number = $("#lblKeynumber").text()
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupColour",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number) },
            dataType: "json",
            async: false,
            success: function (response) {
                var CtrlId = 1;
                $('#DivColour').append("<br/>");
                $.each(response.d, function () {
                    $('#DivColour').append($("<label><input type='checkbox' id='ChkColour-" + CtrlId + "' class='CBreakColour' name='color' value=" + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));
                    CtrlId += 1;
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBreakupPrint() {

    $('#DivPrint').find('label').remove();
    $('#DivPrint').find('br').remove();
    var JKey_Number = $("#lblKeynumber").text()
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupPrint",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DivPrint').append("<br/>");
                $.each(response.d, function () {
                    $('#DivPrint').append($("<label><input type='checkbox' id='ChkPrint' class='cPrint' name='Print' value=" + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBreakupCountry() {

    $('#DivCountry').find('label').remove();
    $('#DivCountry').find('br').remove();
    var JKey_Number = $("#lblKeynumber").text()
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupCountry",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DivCountry').append("<br/>");
                $.each(response.d, function () {
                    $('#DivCountry').append($("<label><input type='checkbox' id='ChkCountry' class='cCountry' name='Country' value=" + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBreakupPonumber() {

    $('#DivPoNo').find('label').remove();
    $('#DivPoNo').find('br').remove();
    var JKey_Number = $("#lblKeynumber").text()
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupPonumber",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DivPoNo').append("<br/>");
                $.each(response.d, function () {
                    $('#DivPoNo').append($("<label><input type='checkbox' id='ChkPoNo' class='cPoNo' name='PoNo' value=" + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}


function BindBreakupStore() {

    $('#DivStore').find('label').remove();
    $('#DivStore').find('br').remove();
    var JKey_Number = $("#lblKeynumber").text()
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupStore",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DivStore').append("<br/>");
                $.each(response.d, function () {
                    $('#DivStore').append($("<label><input type='checkbox' id='ChkStore' class='cStore' name='Store' value='" + this.Id + "' onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}


function BindBreakupDESCRIPTION() {

    $('#DivItemDescription').find('label').remove();
    $('#DivItemDescription').find('br').remove();
    var JKey_Number = $("#lblKeynumber").text()
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupDESCRIPTION",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DivItemDescription').append("<br/>");
                $.each(response.d, function () {
                    $('#DivItemDescription').append($("<label><input type='checkbox' id='ChkItemDescription' class='cItemDescription' name='ItemDescription' value='" + this.Id + "' onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindBreakupEDP_NUMBER() {

    $('#DivEDPNo').find('label').remove();
    $('#DivEDPNo').find('br').remove();
    var JKey_Number = $("#lblKeynumber").text();
    var SizeType = $("#DDLSizeName").find('option:selected').val();

    var Style = "";
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupEDP_NUMBER",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number), SizeType: JSON.stringify(SizeType) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DivEDPNo').append("<br/>");
                $.each(response.d, function () {
                    if (Style != this.Style) {
                        Style = this.Style;
                        $('#DivEDPNo').append($("<label> <b>" + Style + " </b> </label> <br/>"));
                    }
                    $('#DivEDPNo').append($("<label style='padding-left:15px'><input type='checkbox' id='ChkEDPNo' class='cEDPNo' name='EDPNo' value=" + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));


                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindBreakupStyle() {
    $('#DivStyle').find('label').remove();
    $('#DivStyle').find('br').remove();
    var JKey_Number = $("#lblKeynumber").text()
    var SizeType = $("#DDLSizeName").find('option:selected').val();
    var Style = "";
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBreakupStyle",
            contentType: "application/json; charset=utf-8",
            data: { Key_Number: JSON.stringify(JKey_Number), SizeType: JSON.stringify(SizeType) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DivStyle').append("<br/>");
                $.each(response.d, function () {
                    $('#DivStyle').append($("<label ><input type='checkbox' id='ChkStyleNo' class='cStyleNo' name='Style' value="
                        + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindAccessory() {

    var MatID = $("#HFinId").val() == "" ? "0" : $("#HFinId").val();
    BindAccessoryBasicApi("#DDLAccessory", { MatID: MatID });

    //$('#DDLAccessory').find('option').remove();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindAccessory",

    //    contentType: "application/json; charset=utf-8",
    //    data: {},
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        $('#DDLAccessory').append($("<option ></option>").attr("value", "0").text("-Select-"));
    //        $.each(response.d, function () {
    //            $('#DDLAccessory').append($("<option></option>").attr("value", this.Id).text(this.Value));

    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function BinUom() {

    $('#DDLCUOM').find('option').remove();
    var AccId = $('#DDLAccessory').find('option:selected').val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BinUom",

            contentType: "application/json; charset=utf-8",
            data: { AccId: JSON.stringify(AccId) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLCUOM').append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLCUOM').append($("<option title=" + this.Deci_Allow + " ></option>").attr("value", this.Id).text(this.Value));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPUOM(Cunit, Punit) {
    if (Cunit == '')
        Cunit = $('#DDLCUOM').find('option:selected').val();

    var AccId = $('#DDLAccessory').find('option:selected').val();

    $('#DDLPUOM').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPUOM",

            contentType: "application/json; charset=utf-8",
            data: { POunit: JSON.stringify(Cunit), AccId: JSON.stringify(AccId) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLPUOM').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (this.Id == Punit)
                        $('#DDLPUOM').append($("<option></option>").attr("selected", "selected").attr("value", this.Id).text(this.Value));
                    else
                        $('#DDLPUOM').append($("<option></option>").attr("value", this.Id).text(this.Value));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BinType(FilterVal, SelVal) {

    var AccId = $("#DDLAccessory").find("Option:selected").val();

    BindAccTypeApi("dv_Type", AccId, {
        SelectedValue: SelVal, dropDownWidth: 500, dropDownHeight: 130, width: 280
        , height: 25, placeHolder: 'Type ...', autoComplete: true
    });
    //, searchMode: 'startswithignorecase'
    // $('#DDLType').find('option').remove();

    $("#dv_Type input").blur(function () {
        if ($(this).val().trim() != '') {
            GetFixRate();
        }
    });


    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindType",
    //    contentType: "application/json; charset=utf-8",
    //    data: { AccId: JSON.stringify(AccId), FilterVal: JSON.stringify(FilterVal) },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        var sou = response.d;
    //        $("#dv_Type").jqxComboBox({
    //            dropDownWidth: 500, dropDownHeight: 130, selectedIndex: 0, source: sou, displayMember: "Value", valueMember: "Id",
    //            selectionMode: "dropDownList", width: 185, height: 25

    //        });
    //        if (SelVal != "")
    //            $("#dv_Type").jqxComboBox('val', SelVal);
    //        else
    //            $("#dv_Type").jqxComboBox('val', '0');

    //        $("#dv_Type input").click(function () {
    //            var Currtype = $(this).val();
    //            //var dv_Type = $("#dv_Type").jqxComboBox('getSelectedItem').value;
    //            if (Currtype == "-Select-")
    //                $("#dv_Type input").val("");

    //        });

    //        //$('#DDLType').append($("<option ></option>").attr("value", "0").text("-Select-"));  autoComplete: true,
    //        //$.each(response.d, function () {, searchMode: 'starts with'  , searchMode: 'startswithignorecase'
    //        //    if (SelVal == this.Id)
    //        //        $('#DDLType').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
    //        //    else
    //        //        $('#DDLType').append($("<option></option>").attr("value", this.Id).text(this.Value));


    //        //});
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}

function BinColour(FilterVal, SelVal) {
    //$('#DDLColour').find('option').remove();

    BindColourApi("dv_Colour", {
        dropDownWidth: 500, dropDownHeight: 130, selectedIndex: 0, width: 280, height: 25
        , placeHolder: 'Colour ...', searchMode: 'startswithignorecase', autoComplete: true
        , SelectedValue: SelVal

    });

    $("#dv_Colour input").blur(function () {
        if ($(this).val().trim() != '') {
            GetFixRate();
        }
    });

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BinColour",

    //    contentType: "application/json; charset=utf-8",
    //    data: { FilterVal: JSON.stringify(FilterVal) },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {

    //        var sou = response.d;
    //        $("#dv_Colour").jqxComboBox({
    //            dropDownWidth: 500, dropDownHeight: 130, selectedIndex: 0, source: sou, displayMember: "Value", valueMember: "Id"
    //            , width: 185, height: 25, selectionMode: "dropDownList"
    //        });
    //        $("#dv_Colour").jqxComboBox('val', SelVal);


    //        $("#dv_Colour input").focus(function () {
    //            var dvcolor = $("#dv_Colour").jqxComboBox('getSelectedItem').value;
    //            if (dvcolor == "0")
    //                $("#dv_Colour input").val("");

    //        });

    //        ////$('#DDLColour').append($("<option ></option>").attr("value", "0").text("-Select-"));
    //        ////$.each(response.d, function () {
    //        ////    if (SelVal == this.Id)
    //        ////        $('#DDLColour').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
    //        ////    else
    //        ////        $('#DDLColour').append($("<option></option>").attr("value", this.Id).text(this.Value));
    //        ////});
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}

function BindSize(SelVal, Filtertext) {

    var DDLAccessory = $("#DDLAccessory").find("Option:selected").val();

    BindAccSizeApi("dv_Size", DDLAccessory, {
        SelectedValue: SelVal, dropDownWidth: 500, dropDownHeight: 130, width: 280
        , height: 25, placeHolder: 'Size ...', autoComplete: true
    });

    $("#dv_Size input").blur(function () {
        if ($(this).val().trim() != '') {
            GetFixRate();
        }
    });


    ////$.ajax(
    ////{
    ////    type: "GET",
    ////    url: URL + "/BindSize",

    ////    contentType: "application/json; charset=utf-8",
    ////    data: { AccID: JSON.stringify(DDLAccessory), Filtertext: JSON.stringify(Filtertext), Filtervalue: SelVal },
    ////    dataType: "json",
    ////    async: false,
    ////    success: function (response) {
    ////        var sou = response.d;
    ////        $("#dv_Size").jqxComboBox({
    ////            dropDownWidth: 500, dropDownHeight: 130, selectedIndex: 0, source: sou, displayMember: "Value", valueMember: "Id", selectionMode: "dropDownList", width: 185, height: 25
    ////        });

    ////        $("#dv_Size input").keyup(function (event) {
    ////            var Size = $(this).val();
    ////            if (event.which == 13  && Size != '') {
    ////        //$("#dropdownlistContentdv_Size input").keypress(function (e) {

    ////            //if (e.keyCode == 13 && Size != '') {
    ////                BindSize(0, Size);

    ////                $("#dv_Size").jqxComboBox('selectItem', Filtertext);
    ////                $("#dropdownlistWrapperdv_Colour input").focus();
    ////            }
    ////        });

    ////        if (SelVal != '0') {
    ////            $("#dv_Size").jqxComboBox('val', SelVal);
    ////        }

    ////        //$("#dv_Size input").focus(function () {
    ////        //    var dv_Size = GetValue("dv_Size");;
    ////        //    if (dv_Size == "0")
    ////        //        $("#dv_Size input").val("");

    ////        //});



    ////        //$('#DDLSize').append($("<option ></option>").attr("value", "0").text("-Select-"));
    ////        //$.each(response.d, function () {
    ////        //    if (SelVal == this.Id) {
    ////        //        $('#DDLSize').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
    ////        //    }
    ////        //    else {
    ////        //        $('#DDLSize').append($("<option></option>").attr("value", this.Id).text(this.Value));
    ////        //    }
    ////        //});

    ////        //if ($('#DDLSize option').length > 1)
    ////        //    $("#SpnSize").show();
    ////        //else
    ////        //    $("#SpnSize").hide();

    ////    },
    ////    failure: function (errMsg) {
    ////        $('#errorMessage').text(errMsg);
    ////    }
    ////});
}

function BindSizeofSizegrid(SelVal, Filtertext, Ctrl) {

    if (SelVal == "")
        SelVal = "0";

    if (Filtertext == "-Select-")
        Filtertext = "";

    if (Filtertext == '')
        //  document.getElementsByClassName('Drp_Q').innerHTML = "";
        $(".Drp_Q").find('option').remove();
    else {
        $(Ctrl).find('option').remove();
        $("#Clone1").remove();
    }

    var DDLAccessory = $("#DDLAccessory").find("Option:selected").val();

    var ApiURL = $("#HApiURL").val();

    var URL = ApiURL + "AccSize/?id=" + DDLAccessory + "&SizeID=" + SelVal + "&SizeText=" + Filtertext;
    $.get(URL, function (data) {
        var sou = data;

        $.each(sou, function () {
            if (Filtertext == '') {
                if (SelVal == this.DataID) {
                    $('.Drp_Q').append("<option value=" + this.DataID + " selected=selected>" + this.DataValue + "</option>");
                    //$('.Drp_Q').append($("<option selected='true'></option>").attr("value", this.DataID).text(this.DataValue));
                }
                else {
                    // $('.Drp_Q').append($("<option></option>").attr("value", this.DataID).text(this.DataValue));
                    $('.Drp_Q').append("<option value=" + this.DataID + ">" + this.DataValue + "</option>");
                }
            } else {

                if (SelVal == this.DataID) {
                    $(Ctrl).append("<option value=" + this.DataID + " selected=selected>" + this.DataValue + "</option>");
                    //$(Ctrl).append($("<option selected='true'></option>").attr("value", this.DataID).text(this.DataValue));
                }
                else {
                    $(Ctrl).append("<option value=" + this.DataID + ">" + this.DataValue + "</option>");
                    //$(Ctrl).append($("<option></option>").attr("value", this.DataID).text(this.DataValue));
                }
            }
        });

        if (Filtertext != '') {
            var Ctr = (Ctrl.replace("#drp_Q", "")).split("-");

            GridSizeTextClick(Ctr[1], Ctr[0]);
        }

    });

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindSize",        
    //    contentType: "application/json; charset=utf-8",
    //    data: { AccID: JSON.stringify(DDLAccessory), Filtertext: JSON.stringify(Filtertext), Filtervalue: 0 },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {
    //        // if (Filtertext == '')
    //        //      $('.Drp_Q').append($("<option ></option>").attr("value", "0").text("-Select-"));
    //        //  else
    //        //    $(Ctrl).append($("<option ></option>").attr("value", "0").text("-Select-"));

    //        //Slow Position

    //        $.each(response.d, function () {
    //            if (Filtertext == '') {
    //                if (SelVal == this.Id) {
    //                    $('.Drp_Q').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
    //                }
    //                else {
    //                    $('.Drp_Q').append($("<option></option>").attr("value", this.Id).text(this.Value));
    //                }
    //            } else {
    //                if (SelVal == this.Id) {
    //                    $(Ctrl).append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
    //                }
    //                else {
    //                    $(Ctrl).append($("<option></option>").attr("value", this.Id).text(this.Value));
    //                }
    //            }
    //        });

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }

    //});
}
function BindCuttWidth(SelVal) {

    $('#DDLWidth').find('option').remove();
    var DDLAccessory = $("#DDLAccessory").find("Option:selected").val();
    var DDLSize = GetValue("dv_Size");//GetValue("dv_Size");; //$("#DDLSize").find("Option:selected").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCuttWidth",

            contentType: "application/json; charset=utf-8",
            data: { FID: JSON.stringify(DDLAccessory), QID: JSON.stringify(DDLSize) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLWidth').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (SelVal == this.Value)
                        $('#DDLWidth').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
                    else
                        $('#DDLWidth').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindGrayWidth(SelVal) {

    $('#DDLGreyWidth').find('option').remove();
    var DDLAccessory = $("#DDLAccessory").find("Option:selected").val();
    var DDLSize = GetValue("dv_Size"); //GetValue("dv_Size");; //$("#DDLSize").find("Option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindGrayWidth",

            contentType: "application/json; charset=utf-8",
            data: { FID: JSON.stringify(DDLAccessory), QID: JSON.stringify(DDLSize) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLGreyWidth').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (SelVal == this.Value)
                        $('#DDLGreyWidth').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
                    else
                        $('#DDLGreyWidth').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BinRequiredFor() {

    var DDLAccessory = $("#DDLAccessory").find("Option:selected").val();
    $('#DDLReqFor').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BinRequiredFor",
            contentType: "application/json; charset=utf-8",
            data: { AccID: JSON.stringify(DDLAccessory) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLReqFor').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (this.Style == this.Value)
                        $('#DDLReqFor').append($("<option selected='selected' style='color: red;' ></option>").attr("value", this.Id).text(this.Value));
                    else
                        $('#DDLReqFor').append($("<option></option>").attr("value", this.Id).text(this.Value));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
//Production Avg
function ProductionAvg() {

    var JStyle_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
    var JAvgType = "F";
    var JDDL_Fabric = $("#DDLAccessory").find("Option:selected").val();
    var JDDL_Print = $("#dv_Type").jqxComboBox('getSelectedItem').value; // $("#DDLType").find("Option:selected").val();
    var JDDL_Color = $("#dv_Colour").jqxComboBox('getSelectedItem').value; // $("#DDLColour").find("Option:selected").val();
    var JDDL_Quality = GetValue("dv_Size");; // $("#DDLSize").find("Option:selected").val();
    var Jddl_Process = $("#DDLProcess").find("Option:selected").text();
    $('#ProductionAvg').jqGrid('GridUnload')
    $("#ProductionAvg").jqGrid({
        url: URL + "/BindGridProductionAvg",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { StyleFabId: JStyle_Fab_Acc_ID, Avg_type: JAvgType, fabric: JDDL_Fabric, print: JDDL_Print, color: JDDL_Color, quality: JDDL_Quality, process: Jddl_Process },
        colNames: ['Premises', 'Challan No', 'Challan Date', 'Color', 'Print', 'Qty', 'Prod. Avg', 'CPL %', 'Wastage %', 'User Name', 'Entry Date',],
        colModel: [
            { name: 'CompCode', index: 'CompCode', align: 'Left', width: 50 },
            { name: 'Ch_Ord_No', index: 'Ch_Ord_No', align: 'Left', width: 100 },
            { name: 'Ch_Ord_Dt', index: 'Ch_Ord_Dt', align: 'Left', width: 70 },
            { name: 'Color', index: 'Color', align: 'right', width: 80 },
            { name: 'Print', index: 'Print', align: 'right', width: 80 },
            { name: 'Qty', index: 'Qty', align: 'Left', width: 40 },
            { name: 'Prod_Avg', index: 'Prod_Avg', align: 'Left', width: 50 },
            { name: 'QtyAvg', index: 'QtyAvg', align: 'Left', width: 50 },
            { name: 'CPl_Wastage', index: 'CPl_Wastage', align: 'Left', width: 40 },
            { name: 'uname', index: 'uname', align: 'Left', width: 100 },
            { name: 'entry_dt', index: 'entry_dt', align: 'Left', width: 80 },

        ],
        pager: '#ProductionAvgPagging',
        height: 'auto',
        width: 900,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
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
///FinalAvg
function FinalAvg() {
    var JStyle_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
    var JAvg_type = "F";
    $('#GridFinalAvg').jqGrid('GridUnload')
    $("#GridFinalAvg").jqGrid({
        url: URL + "/BindGridFinalAvg",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { StyleFabId: JStyle_Fab_Acc_ID, Avg_type: JAvg_type },
        colNames: ['Premises', 'Challan No', 'Challan Date', 'Color', 'Print', 'Qty', 'Final Avg', 'Fabric Qty', 'CPL Wastage %', 'CPL Qty', 'Layer Wastage %', 'Wastage Qty', 'Fabric with wastage Qty'],
        colModel: [

            { name: 'CompCode', index: 'CompCode', align: 'Left', width: 40 },
            { name: 'Ch_Ord_No', index: 'Ch_ord_no', align: 'Left', width: 100 },
            { name: 'Ch_Ord_Dt', index: 'Ch_Ord_Dt', align: 'Left', width: 50 },
            { name: 'Color', index: 'Color', align: 'Left', width: 70 },
            { name: 'Print', index: 'Print', align: 'Left', width: 40 },
            { name: 'Qty', index: 'Qty', align: 'right', width: 60 },
            { name: 'Final_Avg', index: 'Final_Avg', align: 'right', width: 40 },
            { name: 'QtyAvg', index: 'QtyAvg', align: 'right', width: 40 },
            { name: 'CPl_Wastage', index: 'CPl_Wastage', align: 'right', width: 40 },
            { name: 'CPLQty', index: 'CPLQty', align: 'right', width: 50 },
            { name: 'Cut_Wastage', index: 'Cut_Wastage', align: 'right', width: 30 },
            { name: 'WastageQty', index: 'WastageQty', align: 'right', width: 43 },
            { name: 'FabricQtyWithWastage', index: 'FabricQtyWithWastage', align: 'right', width: 43 },

        ],
        pager: '#GridFinalAvgPagging',
        height: 250,
        width: 900,
        rowNum: 20,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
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
function PopupProductionAvg() {
    $("#ProAvg").dialog({
        // title: "Search Requisition Number",
        width: 950,
        height: 'auto',
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
    });
    $('#ProAvg').dialog('open');
    ProductionAvg();
    return false;

};
function PopupFinalAvg() {
    $("#DivFinalAvg").dialog({
        // title: "Search Requisition Number",
        width: 950,
        height: 'auto',
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
    });
    $('#DivFinalAvg').dialog('open');
    FinalAvg();
    return false;


};
function MoseOutMenubar(event) {
    var list = traverseChildren(DvMenu);
    var e = event.toElement || event.relatedTarget;
    if (!!~list.indexOf(e)) {
        return;
    }

    $(".dropdown-content").hide();
}////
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

function Validatesave() {

    var JDDL_Fabric = $("#DDLAccessory").find("Option:selected").val();
    if (JDDL_Fabric == "0") {
        alert("Please Select Accessory !");
        $("#DDLAccessory").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLAccessory").css("boxShadow", "");



    var DDLCUOM = $("#DDLCUOM").find("Option:selected").val();
    if (DDLCUOM == "0") {
        alert("Please Select Accessory UOM");
        $("#DDLCUOM").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLCUOM").css("boxShadow", "");

    //var DDLSize = $("#DDLSize").find("Option:selected").val();
    //var Qualitylength = $('#DDLSize option').length;
    //if (DDLSize == "0" && Qualitylength > 1) {
    //    alert("Please Select Size !");
    //    $("#DDLSize").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
    //    return false;
    //}
    //else
    //    $("#DDLSize").css("boxShadow", "");

    var TxtConsumptionOn = $("#TxtConsumptionOn").val()
    if (TxtConsumptionOn == "0" || TxtConsumptionOn == "") {
        alert("Please enter consumption on !");
        $("#TxtConsumptionOn").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#TxtConsumptionOn").css("boxShadow", "");


    var TxtConsumption = $("#TxtConsumption").val()
    if (TxtConsumption == "0" || TxtConsumption == "") {
        alert("Please enter consumption !");
        $("#TxtConsumption").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#TxtConsumption").css("boxShadow", "");

    var HMaxAvg = $("#HMaxAvg").val();

    //if (parseFloat(TxtConsumption) > parseFloat(HMaxAvg)) {
    //    alert($("#DDLAccessory").find("Option:selected").text() + " Avg. can`t be greater than " + HMaxAvg + "");
    //    $("#TxtConsumption").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
    //    return false;
    //}


    var DDLReqFor = $("#DDLReqFor").find("Option:selected").val();
    if (DDLReqFor == "0") {
        alert("Please Select Required for");
        $("#DDLReqFor").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLReqFor").css("boxShadow", "");

    var DDLPUOM = $("#DDLPUOM").find("Option:selected").val();
    if (DDLPUOM == "0") {
        alert("Please Select Purchase UOM");
        $("#DDLPUOM").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLPUOM").css("boxShadow", "");

    var ThreadType = $("#DDLThreadType").find("Option:selected").val();

    if ((JDDL_Fabric == 19 || JDDL_Fabric == 20 || JDDL_Fabric == 21)) {

        if (ThreadType == "0" || ThreadType == "") {
            alert("Please Select Thread Type !");
            $("#DDLThreadType").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
            return false;
        }
        else
            $("#DDLThreadType").css("boxShadow", "");



    }

    if ((JDDL_Fabric == 19 || JDDL_Fabric == 20 || JDDL_Fabric == 21 || JDDL_Fabric == 9) && DDLReqFor != "259" && Segments != "Sweater") {//|| JDDL_Fabric == 46

        var ThreadCalType = $("#lblThreadCalType").text();
        if (ThreadCalType == "") {
            alert("Please Tag Consumption ");
            $("#btnTagCalculation").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
            return false;
        }
        else
            $("#btnTagCalculation").css("boxShadow", "");

    }


}

function BindSelectedBreakup(StyleFabId) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSelectedBreakup",
            contentType: "application/json; charset=utf-8",
            data: { StyleFabId: JSON.stringify(StyleFabId) },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {

                    if (this.BreakType.indexOf("COLOUR") > -1) {
                        var Values = "";
                        var MainItem = this.BreakValue;

                        $('.CBreakColour').each(function () {
                            Values = $(this).val();
                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);
                            }
                        });
                    }
                    if (this.BreakType.indexOf("PRINT") > -1) {
                        var MainItem = this.BreakValue;
                        var Values = "";
                        $('.cPrint').each(function () {
                            Values = $(this).val();
                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);
                            }
                        });
                    }

                    if (this.BreakType.indexOf("PO NO." > -1)) {
                        var MainItem = this.BreakValue;
                        var Values = "";
                        $('.cCountry').each(function () {
                            Values = $(this).val();
                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);
                            }
                        });
                    }

                    if (this.BreakType.indexOf("EDP NO.") > -1) {
                        var MainItem = this.BreakValue;

                        var Values = "";
                        $('.cEDPNo').each(function () {
                            Values = $(this).val();
                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);
                            }
                        });
                    }

                    if (this.BreakType.indexOf("STORE") > -1) {
                        var MainItem = this.BreakValue;
                        var Values = "";
                        $('.cStore').each(function () {
                            Values = $(this).val();
                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);
                            }
                        });
                    }

                    if (this.BreakType.indexOf("STYLE") > -1) {
                        var MainItem = this.BreakValue;

                        var Values = "";
                        $('.cStyleNo').each(function () {
                            Values = $(this).val();
                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);
                            }
                        });
                    }

                    if (this.BreakType.indexOf("ITEM") > -1) {
                        var MainItem = this.BreakValue;
                        var Values = "";
                        $('.cItemDescription').each(function () {
                            Values = $(this).val();

                            if (Values = MainItem) {
                                $(":checkbox[value='" + Values + "']").attr("checked", true);

                            }
                        });
                    }


                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindControl() {
    BindAccessory();

    BinType('', '0');
    //BinColour('', '0');
    BinRequiredFor();
    BindProcessType();

}
function GetGridValue() {

    var SelRowId = $("#HCurrentRowId").val();
    var idDetails = jQuery("#GridAccessory").getDataIDs();
    var Fab_Processed = ($("#DDLProcess").find("Option:selected").text() == "Grey" ? "1" : 0);
    var GridJdata = new Array();
    var Arrindex = 0;
    var j = 0;
    var CurrRow = j + 1;


    for (var j = 0; j < idDetails.length; j++) {

        var ids = idDetails[j];

        if ($('#GridAccessory').jqGrid('getCell', ids, 'Row') == SelRowId && SelRowId != "0")
            continue;

        GridJdata[Arrindex] = {

            "fabric": $('#GridAccessory').jqGrid('getCell', ids, 'fabric')
            , "print": $('#GridAccessory').jqGrid('getCell', ids, 'print')
            , "quality": $('#GridAccessory').jqGrid('getCell', ids, 'quality')
            , "Colour": $('#GridAccessory').jqGrid('getCell', ids, 'Colour')
            , "ProcessType": $('#GridAccessory').jqGrid('getCell', ids, 'ProcessType')
            , "consumption": $('#GridAccessory').jqGrid('getCell', ids, 'consumption')
            , "consumption_on": $('#GridAccessory').jqGrid('getCell', ids, 'consumption_on')
            , "ConsumptionUnit": $('#GridAccessory').jqGrid('getCell', ids, 'ConsumptionUnit')
            , "Punitval": $('#GridAccessory').jqGrid('getCell', ids, 'Punitval')
            , "Purchase_Type": $('#GridAccessory').jqGrid('getCell', ids, 'Purchase_Type')
            , "required_FOR": $('#GridAccessory').jqGrid('getCell', ids, 'required_FOR')
            , "DaysType": $('#lblDaysType-' + ids).text()
            , "FabricDays": $('#lblFabricDays-' + ids).text()
            , "FabricID": $('#GridAccessory').jqGrid('getCell', ids, 'FabricID')
            , "Style_Fab_Acc_ID": $('#GridAccessory').jqGrid('getCell', ids, 'Style_Fab_Acc_ID')
            , "Style_Ref_id": $('#GridAccessory').jqGrid('getCell', ids, 'Style_Ref_id')
            , "PrintID": $('#GridAccessory').jqGrid('getCell', ids, 'PrintID')
            , "ColorID": $('#GridAccessory').jqGrid('getCell', ids, 'ColorID')
            , "QualityID": $('#GridAccessory').jqGrid('getCell', ids, 'QualityID')
            , "Punit": $('#GridAccessory').jqGrid('getCell', ids, 'Punit')
            , "purchase_typeID": $('#GridAccessory').jqGrid('getCell', ids, 'purchase_typeID')
            , "Acc_Remark": $('#GridAccessory').jqGrid('getCell', ids, 'Acc_Remark')
            , "Rate": $('#GridAccessory').jqGrid('getCell', ids, 'Rate')
            , "Final_Avg": $('#GridAccessory').jqGrid('getCell', ids, 'Final_Avg')
            , "approval_req": $('#GridAccessory').jqGrid('getCell', ids, 'approval_req')
            , "Iunit": $('#GridAccessory').jqGrid('getCell', ids, 'Iunit')
            , "RowColor": $('#GridAccessory').jqGrid('getCell', ids, 'RowColor')
            , "Row": $('#GridAccessory').jqGrid('getCell', ids, 'Row')
            , "ROWID": $('#GridAccessory').jqGrid('getCell', ids, 'ROWID')
            , "process": $('#GridAccessory').jqGrid('getCell', ids, 'process')
            , "Size_Break": $('#GridAccessory').jqGrid('getCell', ids, 'Size_Break')
            , "sample_avg": $('#GridAccessory').jqGrid('getCell', ids, 'sample_avg')
            , "colReq": $('#GridAccessory').jqGrid('getCell', ids, 'colReq')
            , "fabric_processed": $('#GridAccessory').jqGrid('getCell', ids, 'fabric_processed')
            , "Edpbreakup1": $('#GridAccessory').jqGrid('getCell', ids, 'Edpbreakup1')
            , "AllSizeData": $('#GridAccessory').jqGrid('getCell', ids, 'AllSizeData')
            , "AllColorBreakup": $('#GridAccessory').jqGrid('getCell', ids, 'AllColorBreakup')
            , "AllPrintBreakup": $('#GridAccessory').jqGrid('getCell', ids, 'AllPrintBreakup')
            , "AllCountryBreakup": $('#GridAccessory').jqGrid('getCell', ids, 'AllCountryBreakup')
            , "AllPONOBreakup": $('#GridAccessory').jqGrid('getCell', ids, 'AllPONOBreakup')
            , "AllItemBreakup": $('#GridAccessory').jqGrid('getCell', ids, 'AllItemBreakup')
            , "AllEDPNOBreakup": $('#GridAccessory').jqGrid('getCell', ids, 'AllEDPNOBreakup')
            , "AllStoreBreakup": $('#GridAccessory').jqGrid('getCell', ids, 'AllStoreBreakup')
            , "AllStyleBreakup": $('#GridAccessory').jqGrid('getCell', ids, 'AllStyleBreakup')

            , "CountReq": $('#GridAccessory').jqGrid('getCell', ids, 'CountReq')
            , "KeyStatus": $('#GridAccessory').jqGrid('getCell', ids, 'KeyStatus')
            , "SamePremises": $('#GridAccessory').jqGrid('getCell', ids, 'SamePremises')
            , "BreakupSizeStyleID": $('#GridAccessory').jqGrid('getCell', ids, 'BreakupSizeStyleID')
            , "Update": $('#GridAccessory').jqGrid('getCell', ids, 'Update')
            , "ThreadTypeTag": $('#GridAccessory').jqGrid('getCell', ids, 'ThreadTypeTag')
            , "TaggedAvg": $('#GridAccessory').jqGrid('getCell', ids, 'TaggedAvg')
            , "Cad_MasterId": $('#GridAccessory').jqGrid('getCell', ids, 'Cad_MasterId')
        }
        Arrindex += 1;
    }
    return GridJdata;
}

function GetContrlJsonValue() {

    var SelRowId = $("#HCurrentRowId").val();
    var NextRowID = SelRowId;
    var idDetails = jQuery("#GridAccessory").getDataIDs();
    if (SelRowId == '0')
        NextRowID = idDetails.length + 1;

    var Fab_Processed = ($("#DDLProcessType").find("Option:selected").text() == "Grey" ? "1" : 0);
    var GridJdata = new Array();
    var Arrindex = 0;
    var CheckSizeBreakup = ($("#ChkSizeBreakup").is(':checked') == true ? 1 : 0);
    var ChkFabaccBreakup = ($("#ChkFabaccBreakup").is(':checked') == true ? 1 : 0);
    var ChkPrint = ($("#ChkPrint").is(':checked') == true ? 1 : 0);
    var ChkColor = ($("#ChkColor").is(':checked') == true ? 1 : 0);

    var sizeData = GetAllSizeBreakupData();
    var ColourBreak = GetColourBreakUpData();
    var PrintBreak = GetPrintBreakUpData();
    var CountryBreak = GetCountryBreakUpData();
    var PoBreak = GetPoNoBreakUpData();
    var ItemBreak = GetItemBreakUpData();
    var EDPNOBreak = GetEDPNOBreakUpData();
    var StoreBreak = GetStoreBreakUpData();
    var StyleBreak = GetStyleBreakUpData();

    var Print = '';
    var PrintId = '0';
    if ($("#dv_Type").jqxComboBox('getSelectedItem') == null) {
        Print = '';
        PrintId = '0';
    }
    else {
        if ($("#dv_Type").jqxComboBox('getSelectedItem').label != '-Select-') {
            Print = $("#dv_Type").jqxComboBox('getSelectedItem').label;
            PrintId = $("#dv_Type").jqxComboBox('getSelectedItem').value;
        }


    }


    //if ($("#dv_Type").jqxComboBox('getSelectedItem').label == '' || $("#dv_Type").jqxComboBox('getSelectedItem').label == '-Select-')
    //    Print = '';
    //else
    //    Print = $("#dv_Type").jqxComboBox('getSelectedItem').label;

    // var Colour = '';
    //if ($("#dv_Colour").jqxComboBox('getSelectedItem').label == '' || $("#dv_Colour").jqxComboBox('getSelectedItem').label == '-Select-')
    //    Colour = '';
    //else
    //    Colour = $("#dv_Colour").jqxComboBox('getSelectedItem').label;

    var Colour = '';
    var ColourId = '0';
    if ($("#dv_Colour").jqxComboBox('getSelectedItem') == null) {
        Colour = '';
        ColourId = '0';
    }
    else {
        if ($("#dv_Colour").jqxComboBox('getSelectedItem').label != '-Select-') {
            Colour = $("#dv_Colour").jqxComboBox('getSelectedItem').label;
            ColourId = $("#dv_Colour").jqxComboBox('getSelectedItem').value;
        }
    }



    //var Size = '';
    //if ($("#dv_Size").jqxComboBox('getSelectedItem').label == '' || $("#dv_Size").jqxComboBox('getSelectedItem').label == '-Select-' || $("#dv_Size").jqxComboBox('getSelectedItem').label == ' ')
    //    Size = '';
    //else
    //    Size = $("#dv_Size").jqxComboBox('getSelectedItem').label;


    var Size = '';
    var SizeId = '0';
    if ($("#dv_Size").jqxComboBox('getSelectedItem') == null) {
        Size = '';
        SizeId = '0';
    }
    else {
        if ($("#dv_Size").jqxComboBox('getSelectedItem').label != '-Select-') {
            Size = $("#dv_Size").jqxComboBox('getSelectedItem').label;
            SizeId = GetValue("dv_Size");;
        }


    }
    var SelReq = "0";
    if ($("#BtnAdd").val() != 'Add')
        SelReq = $("#HCountReq").val();

    GridJdata[Arrindex] = {

        "fabric": $("#DDLAccessory").find("Option:selected").text()
        // , "print": ($("#DDLType").find("Option:selected").text() == '-Select-' ? '' : $("#DDLType").find("Option:selected").text())
        , "print": Print
        , "quality": Size
        , "Colour": Colour
        , "ProcessType": ($("#DDLProcessType").find("Option:selected").text() == '-Select-' ? '' : $("#DDLProcessType").find("Option:selected").text())
        , "consumption": $('#TxtConsumption').val()
        , "consumption_on": $('#TxtConsumptionOn').val()
        , "ConsumptionUnit": ($("#DDLCUOM").find("Option:selected").text() == '-Select-' ? '' : $("#DDLCUOM").find("Option:selected").text())
        , "Punitval": ($("#DDLPUOM").find("Option:selected").text() == '-Select-' ? '' : $("#DDLPUOM").find("Option:selected").text())
        , "Purchase_Type": ($("#DDLPurchaseType").find("Option:selected").text() == '-Select-' ? '' : $("#DDLPurchaseType").find("Option:selected").text())
        , "required_FOR": ($("#DDLReqFor").find("Option:selected").text() == '-Select-' ? '' : $("#DDLReqFor").find("Option:selected").text())
        , "DaysType": $("#DDLRIHType").find("Option:selected").val()
        , "FabricDays": $("#txtRIHDays").val()
        , "FabricID": $("#DDLAccessory").find("Option:selected").val()
        , "Style_Fab_Acc_ID": $("#HStyle_Fab_Acc_ID").val()
        , "Style_Ref_id": $("#HStyle_ref_ID").val()
        , "PrintID": PrintId
        , "QualityID": SizeId
        , "ColorID": ColourId
        , "Punit": $("#DDLPUOM").find("Option:selected").val()
        , "purchase_typeID": $("#DDLPurchaseType").find("Option:selected").val()
        , "Acc_Remark": $("#txtremark").val()
        , "Rate": $("#TxtRate").val()
        , "Final_Avg": $("#FinalAvg").val()
        , "approval_req": 0
        , "Iunit": $("#DDLCUOM").find("Option:selected").val()
        , "RowColor": "1"
        , "Row": NextRowID
        , "ROWID": $("#HCurrentFabricRowId").val()
        , "process": $("#DDLProcess").find("Option:selected").val()
        , "fabric_processed": ($("#DDLProcess").find('option:selected').val() == 'Yes' ? 1 : 0)
        , "Size_Break": CheckSizeBreakup
        , "sample_avg": $("#txtSampleCuttAvg").val()
        , "colReq": ChkColor
        , "Edpbreakup1": ChkFabaccBreakup
        , "AllSizeData": sizeData
        , "AllColorBreakup": ColourBreak
        , "AllPrintBreakup": PrintBreak
        , "AllCountryBreakup": CountryBreak
        , "AllPONOBreakup": PoBreak
        , "AllItemBreakup": ItemBreak
        , "AllEDPNOBreakup": EDPNOBreak
        , "AllStyleBreakup": StyleBreak
        , "AllStoreBreakup": StoreBreak
        , "CountReq": SelReq//$("#HCountReq").val()
        , "KeyStatus": 0
        , "SamePremises": 1
        , "BreakupSizeStyleID": BreakupSizeStyle
        , "ThreadType": ($("#DDLThreadType").find("Option:selected").val() == '' ? '0' : $("#DDLThreadType").find("Option:selected").val())
        , "Update": 1
        , "ThreadTypeTag": $("#lblThreadCalType").text()
        , "TaggedAvg": $("#hdTagAvg").val()
    }
    return GridJdata;
}

function ResetControl() {

    $("#DDLAccessory").val(0).attr('selected', 'selected');
    $("#DDLCUOM").val(0).attr('selected', 'selected');
    $("#DDLAccessoryType").val(0).attr('selected', 'selected');
    $("#DDLPUOM").val(0).attr('selected', 'selected');
    //$("#DDLColour").val(0).attr('selected', 'selected');
    //$("#TxtColour").val('-Select-');
    $("#dv_Colour").jqxComboBox({ selectedIndex: 0 });
    $("#txtSampleCuttAvg").val("0");
    $("#txtProdAvgAfterPP").val("0");
    $("#txtremark").val("");
    $("#FinalAvg").val("0");
    $("#txtRIHDays").val("0");
    $("#DDLProcessType").val(0).attr('selected', 'selected');
    $("#DDLProcess").val(0).attr('selected', 'selected');
    $("#DDLReqFor").val(0).attr('selected', 'selected');
    //$("#DDLType").val(0).attr('selected', 'selected');
    //$("#TxtType").val('-Select-');
    $("#dv_Type").jqxComboBox({ selectedIndex: 0 });
    //$('#DDLSize').find('option').remove();
    //$("#TxtSize").val('-Select-');
    $("#dv_Size").jqxComboBox({ selectedIndex: 0 });

    $('#DDLWidth').find('option').remove();
    $('#DDLGreyWidth').find('option').remove();
    $("#TxtConsumptionOn").val('0');
    $("#TxtConsumption").val('0');

    $("#ChkSizeBreakup").prop("checked", false);
    $("#ChkFabaccBreakup").prop("checked", false);
    $("#ChkColor").prop("checked", false);
    $("#GridBreakup").hide();
    $("#SizebreakUp").hide();

    //BinUom();
    //BindPUOM("");
    //BinType();
    //BinColour();
    $("#lbltotReq").text("0");
    $("#lblReqRaised").text("0");
    $("#lblReqBal").text("0");
    $("#lblPOraised").text("0");
    $("#lblPOtobemade").text("0");
    $("#lblMatRec").text("0");
    $("#lblMatBal").text("0");
    $("#lblThreadCalType").text("");
    DissableEnable(1);

}

function GetAllSizeBreakupData() {

    var idSizeBreakup = jQuery("#GrdSizeBreakup").getDataIDs();
    var AllSize = "";
    for (var j = 0; j < idSizeBreakup.length; j++) {
        var RowNo = j + 1;
        var TypeNAme = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'Size_Type');
        var StyleId = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'StyleId');

        //  var TypeNAme = $("#LblTypeName-" + RowNo).text();

        var Size1 = ($("#TxtSize_Q1-" + RowNo).val() == "" || $("#TxtSize_Q1-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q1-" + RowNo).find('option:selected').val();
        var Size2 = ($("#TxtSize_Q2-" + RowNo).val() == "" || $("#TxtSize_Q2-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q2-" + RowNo).find('option:selected').val();
        var Size3 = ($("#TxtSize_Q3-" + RowNo).val() == "" || $("#TxtSize_Q3-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q3-" + RowNo).find('option:selected').val();
        var Size4 = ($("#TxtSize_Q4-" + RowNo).val() == "" || $("#TxtSize_Q4-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q4-" + RowNo).find('option:selected').val();
        var Size5 = ($("#TxtSize_Q5-" + RowNo).val() == "" || $("#TxtSize_Q5-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q5-" + RowNo).find('option:selected').val();
        var Size6 = ($("#TxtSize_Q6-" + RowNo).val() == "" || $("#TxtSize_Q6-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q6-" + RowNo).find('option:selected').val();
        var Size7 = ($("#TxtSize_Q7-" + RowNo).val() == "" || $("#TxtSize_Q7-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q7-" + RowNo).find('option:selected').val();
        var Size8 = ($("#TxtSize_Q8-" + RowNo).val() == "" || $("#TxtSize_Q8-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q8-" + RowNo).find('option:selected').val();
        var Size9 = ($("#TxtSize_Q9-" + RowNo).val() == "" || $("#TxtSize_Q9-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q9-" + RowNo).find('option:selected').val();
        var Size10 = ($("#TxtSize_Q10-" + RowNo).val() == "" || $("#TxtSize_Q10-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q10-" + RowNo).find('option:selected').val();
        var Size11 = ($("#TxtSize_Q11-" + RowNo).val() == "" || $("#TxtSize_Q11-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q11-" + RowNo).find('option:selected').val();
        var Size12 = ($("#TxtSize_Q12-" + RowNo).val() == "" || $("#TxtSize_Q12-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q12-" + RowNo).find('option:selected').val();
        var Size13 = ($("#TxtSize_Q13-" + RowNo).val() == "" || $("#TxtSize_Q13-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q13-" + RowNo).find('option:selected').val();
        var Size14 = ($("#TxtSize_Q14-" + RowNo).val() == "" || $("#TxtSize_Q14-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q14-" + RowNo).find('option:selected').val();
        var Size15 = ($("#TxtSize_Q15-" + RowNo).val() == "" || $("#TxtSize_Q15-" + RowNo).val() == "-Select-") ? "0" : $("#drp_Q15-" + RowNo).find('option:selected').val();

        var Avg1 = $("#txt_QAvg1-" + RowNo).val() == "" ? "0" : $("#txt_QAvg1-" + RowNo).val();
        var Avg2 = $("#txt_QAvg2-" + RowNo).val() == "" ? "0" : $("#txt_QAvg2-" + RowNo).val();
        var Avg3 = $("#txt_QAvg3-" + RowNo).val() == "" ? "0" : $("#txt_QAvg3-" + RowNo).val();
        var Avg4 = $("#txt_QAvg4-" + RowNo).val() == "" ? "0" : $("#txt_QAvg4-" + RowNo).val();
        var Avg5 = $("#txt_QAvg5-" + RowNo).val() == "" ? "0" : $("#txt_QAvg5-" + RowNo).val();
        var Avg6 = $("#txt_QAvg6-" + RowNo).val() == "" ? "0" : $("#txt_QAvg6-" + RowNo).val();
        var Avg7 = $("#txt_QAvg7-" + RowNo).val() == "" ? "0" : $("#txt_QAvg7-" + RowNo).val();
        var Avg8 = $("#txt_QAvg8-" + RowNo).val() == "" ? "0" : $("#txt_QAvg8-" + RowNo).val();
        var Avg9 = $("#txt_QAvg9-" + RowNo).val() == "" ? "0" : $("#txt_QAvg9-" + RowNo).val();
        var Avg10 = $("#txt_QAvg10-" + RowNo).val() == "" ? "0" : $("#txt_QAvg10-" + RowNo).val();
        var Avg11 = $("#txt_QAvg11-" + RowNo).val() == "" ? "0" : $("#txt_QAvg11-" + RowNo).val();
        var Avg12 = $("#txt_QAvg12-" + RowNo).val() == "" ? "0" : $("#txt_QAvg12-" + RowNo).val();
        var Avg13 = $("#txt_QAvg13-" + RowNo).val() == "" ? "0" : $("#txt_QAvg13-" + RowNo).val();
        var Avg14 = $("#txt_QAvg14-" + RowNo).val() == "" ? "0" : $("#txt_QAvg14-" + RowNo).val();
        var Avg15 = $("#txt_QAvg15-" + RowNo).val() == "" ? "0" : $("#txt_QAvg15-" + RowNo).val();

        if (Avg1 != '0' || Avg2 != '0' || Avg3 != '0' || Avg4 != '0' || Avg5 != '0' || Avg6 != '0' || Avg7 != '0' || Avg8 != '0' || Avg9 != '0' || Avg10 != '0' || Avg11 != '0' || Avg12 != '0' || Avg13 != '0' || Avg14 != '0' || Avg15 != '0') {

            AllSize += StyleId + '~' + TypeNAme + '~' + Size1 + ',' + Avg1 + ',' + Size2 + ',' + Avg2 + ',' + Size3 + ',' + Avg3 + ',' + Size4 + ',' + Avg4 + ',' + Size5 + ',' + Avg5 + ',' + Size6 + ',' + Avg6 + ',';
            AllSize += Size7 + ',' + Avg7 + ',' + Size8 + ',' + Avg8 + ',' + Size9 + ',' + Avg9 + ',' + Size10 + ',' + Avg10 + ',' + Size11 + ',' + Avg11 + ',' + Size12 + ',' + Avg12 + ',';
            AllSize += Size13 + ',' + Avg13 + ',' + Size14 + ',' + Avg14 + ',' + Size15 + ',' + Avg15 + '@';
        }
    }
    return AllSize;
}

function GetColourBreakUpData() {

    var ValuesColour = "";
    $('.CBreakColour:checked').each(function () {
        ValuesColour += $(this).val() + ',';
    });
    return ValuesColour;

}
function GetPrintBreakUpData() {
    var ValuesPrint = "";
    $('.cPrint:checked').each(function () {
        ValuesPrint += $(this).val() + ',';
    });
    return ValuesPrint;
}
function GetCountryBreakUpData() {
    var ValuesCountry = "";
    $('.cCountry:checked').each(function () {
        ValuesCountry += $(this).val() + ',';

    });
    return ValuesCountry;
}
function GetPoNoBreakUpData() {
    var ValuesPoNo = "";
    $('.cPoNo:checked').each(function () {
        ValuesPoNo += $(this).val() + ',';

    });
    return ValuesPoNo;
}
function GetItemBreakUpData() {
    var ValuesItem = "";
    $('.cItemDescription:checked').each(function () {
        ValuesItem += $(this).val() + ',';
    });

    return ValuesItem;
}

function GetStoreBreakUpData() {
    var ValuesStore = "";
    $('.cStore:checked').each(function () {
        ValuesStore += $(this).val() + ',';
    });
    return ValuesStore;
}

function GetEDPNOBreakUpData() {
    var ValuesEDPNo = "";
    $('.cEDPNo:checked').each(function () {
        ValuesEDPNo += $(this).val() + ',';
    });
    return ValuesEDPNo;
}

function GetStyleBreakUpData() {
    var ValuesStyle = "";
    $('.cStyleNo:checked').each(function () {
        ValuesStyle += $(this).val() + ',';
    });
    return ValuesStyle;
}
function BindEditSizeBreak(rowId) {

    var AllSizeData = $("#GridAccessory").jqGrid('getCell', rowId, 'AllSizeData');
    var AllRowSize = AllSizeData.split('@');



    var idDetails = jQuery("#GrdSizeBreakup").getDataIDs();

    // if (AllRowSize.length > 1) {

    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];
        var StyleID = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'StyleId');

        var AllFields = AllRowSize[0].split('~');
        var Style = AllFields[0];
        var TypeName = AllFields[1];

        var AllSizeAvg = AllFields[2].split(',');
        var k = 0;
        if (Style == StyleID) {
            for (var C = 1; C <= 15; C++) {
                var TExt = "#TxtSize_Q" + C + "-" + RowNo;
                BindSelectSize("", "", "#drp_Q" + C + "-" + RowNo, TExt, AllSizeAvg[k]);
                k++;
                $("#txt_QAvg" + C + "-" + RowNo).val(AllSizeAvg[k]);
                k++;
            }

            ChangeSizeEable(RowNo, 1);
        }
    }


    //  }


    //for (var j = 1; j < AllRowSize.length; j++) {

    //    var AllFields = AllRowSize[0].split('~');
    //    var Style = AllFields[0];
    //    var TypeName = AllFields[1];
    //    var AllSizeAvg = AllFields[2].split(',');

    //    if (AllBreakupSizeStyleID == Style) {
    //        // setTimeout(function () {
    //        //$("#drp_Q1-" + j + " option").each(function (i) {
    //        //    if (AllSizeAvg[0] == this.value); {
    //        //        $("#drp_Q1-" + j).val(AllSizeAvg[0]).attr('selected', 'selected');
    //        //    }
    //        //});

    //        // }, 1000)

    //        // $("#drp_Q1-" + j).val(AllSizeAvg[0]).attr('selected', 'selected');
    //        //var DPText = $("#drp_Q1-" + j).val(AllSizeAvg[0]).attr('selected', 'selected').text();
    //        //alert(DPText)

    //        $("#txt_QAvg1-" + j).val(AllSizeAvg[1]);
    //    }

    //}
}

function EditAllBreakUp(rowId, disStatus) {

    var AllColourBreak = $("#GridAccessory").jqGrid('getCell', rowId, 'AllColorBreakup');
    var AllSelColour = AllColourBreak.split(',');
    for (var j = 0; j <= AllSelColour.length; j++) {
        var Values = "";
        var MainItem = AllSelColour[j];
        $('.CBreakColour').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }

    var AllPrintBreakup = $("#GridAccessory").jqGrid('getCell', rowId, 'AllPrintBreakup');
    var AllSelPrint = AllPrintBreakup.split(',');
    for (var j = 0; j <= AllSelPrint.length; j++) {
        var Values = "";
        var MainItem = AllSelPrint[j];
        $('.cPrint').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }

    var AllCountryBreakup = $("#GridAccessory").jqGrid('getCell', rowId, 'AllCountryBreakup');
    var AllSelCountry = AllCountryBreakup.split(',');
    for (var j = 0; j <= AllSelCountry.length; j++) {
        var Values = "";
        var MainItem = AllSelCountry[j];
        $('.cCountry').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }

    var AllPONOBreakup = $("#GridAccessory").jqGrid('getCell', rowId, 'AllPONOBreakup');
    var AllSelpoNO = AllPONOBreakup.split(',');
    for (var j = 0; j <= AllSelpoNO.length; j++) {
        var Values = "";
        var MainItem = AllSelpoNO[j];
        $('.cPoNo').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }

    var AllItemBreakup = $("#GridAccessory").jqGrid('getCell', rowId, 'AllItemBreakup');
    var AllSelItem = AllItemBreakup.split(',');
    for (var j = 0; j <= AllSelItem.length; j++) {
        var Values = "";
        var MainItem = AllSelItem[j];
        $('.cItemDescription').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }

    var AllEDPNOBreakup = $("#GridAccessory").jqGrid('getCell', rowId, 'AllEDPNOBreakup');
    var AllSelEDPNo = AllEDPNOBreakup.split(',');
    for (var j = 0; j <= AllSelEDPNo.length; j++) {
        var Values = "";
        var MainItem = AllSelEDPNo[j];
        $('.cEDPNo').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }

    var AllStoreBreakup = $("#GridAccessory").jqGrid('getCell', rowId, 'AllStoreBreakup');
    var AllSelStore = AllStoreBreakup.split(',');
    for (var j = 0; j <= AllSelStore.length; j++) {
        var Values = "";
        var MainItem = AllSelStore[j];
        $('.cStore').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }

    var AllStyleBreakup = $("#GridAccessory").jqGrid('getCell', rowId, 'AllStyleBreakup');
    var AllStyle = AllStyleBreakup.split(',');
    for (var j = 0; j <= AllStyle.length; j++) {
        var Values = "";
        var MainItem = AllStyle[j];
        $('.cStyleNo').each(function () {
            Values = $(this).val();
            if (Values == MainItem) {
                $(":checkbox[value='" + Values + "']").attr("checked", true);
                if (disStatus == 1)
                    $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
            }
        });
    }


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
function SaveRecord() {
    FunCheckSession();

    var Grdmaindata = GetMainGridData();
    var KeyNumber = $("#lblKeynumber").text();
    var CompCode = $("#HCompCode").val();
    var MatType = $("#HMatType").val();
    var CUserName = $("#HCUserName").val();
    var UserName = $("#HUserName").val();
    var CompName = $("#HCompName").val();
    var StyleId = $("#HStyleId").text();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{Grddata:" + JSON.stringify(Grdmaindata) + ",KeyNumber:" + JSON.stringify(KeyNumber) + ",CompCode:" + JSON.stringify(CompCode) +
            ",MatType:" + JSON.stringify(MatType) + ",CUserName:" + JSON.stringify(CUserName) + ",UserName:" + JSON.stringify(UserName) +
            ",CompName:" + JSON.stringify(CompName) + ",StyleId:" + JSON.stringify(StyleId) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            alert('Record Saved successfully ! ');
            BindAccessoryBom();
            return;
        }
    });
}

function SaveAvgUpdateRequest(Fab_Acc_ID, Consumption, Consumption_New) {
    FunCheckSession();

    var KeyNumber = $("#lblKeynumber").text();

    $.ajax({
        type: 'POST',
        url: URL + "/AvgUpdateRequest",
        data: "{KeyNumber:" + JSON.stringify(KeyNumber) + ",Fab_Acc_ID:" + JSON.stringify(Fab_Acc_ID) +
            ",Consumption:" + JSON.stringify(Consumption) + ",Consumption_New:" + JSON.stringify(Consumption_New) + " }",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

        }
    });
}

function GetAvgUpdateRequest(Fab_Acc_ID) {

    $.ajax({
        type: 'GET',
        url: URL + "/GetAvgUpdateRequest",
        data: { Fab_Acc_ID: JSON.stringify(Fab_Acc_ID) },
        dataType: "json",

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#lblConsumptionRequest").text(response.d);
        }
    });
}

$(document).click(function (e) {
    $("#Clone1").remove();
    $('.dropdown-content').hide();
});
function ExpandDropdown(DDlCtrl, TxtCtrl, rowNo, colNo) {

    colNo += 1;
    setTimeout(function () {
        $("#Clone1").remove();

        var $target = $(DDlCtrl);// $("#DDLParty");
        var $clone = $target.clone().removeAttr('id');
        $clone.prop({ id: "Clone1", name: "Clone1" });
        $target.prop({ id: $(DDlCtrl).attr('id'), name: $(DDlCtrl).attr('id') });

        var TopPos = ($target.offset().top - $target.outerHeight()) - 287;

        $clone.val($target.val()).css({
            overflow: "auto",
            position: 'absolute',
            'z-index': 9999,
            left: $target.offset().left,
            top: TopPos,
            // top: $target.offset().top + $target.outerHeight(),
            width: $target.outerWidth() + 50,
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            return false;

        }).on('click blur', function () {
            $(this).remove();
        }).on('click keypress', function () {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            $('#TxtSize_Q' + colNo + '-' + rowNo).focus();
            $(this).remove();
            return false;
        });
        $('body').append($clone);

        $(TxtCtrl).keypress(function (e) {
            if (e.keyCode == 13 || e.keyCode == 9) {
                $('#TxtSize_Q' + colNo + '-' + rowNo).focus();

                $target.val($clone.val());
                $(TxtCtrl).val($clone.find('option:selected').text());
                $clone.remove();

            }
            if (e.which == 0) {
                $clone.focus();
                //  $('#TxtSize_Q' + colNo + '-' + rowNo).focus();
            }
        });

        $clone.keypress(function (e) {
            if (e.which == 8) {
                $(TxtCtrl).focus();
            }
        });


    }, 100);

}

function GetMainGridData() {
    var GridJdata = new Array();

    var idDetails = jQuery("#GridAccessory").getDataIDs();
    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {

            var Days = $('#lblFabricDays-' + idDetails[j]).text();

            GridJdata[j] = {
                "FabricID": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'FabricID')
                , "PrintID": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'PrintID')
                , "ColorID": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ColorID')
                , "ProcessType": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ProcessType')
                , "Quality": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'QualityID')
                , "Iunit": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Iunit')
                , "PUnit": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Punit')
                , "DaysType": $('#lblDaysType-' + idDetails[j]).text()
                , "fabric_type": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'fabric_type')
                , "purchase_type": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'purchase_typeID')
                , "required_for": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'required_FOR')
                , "revised_cutting_avg": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'revised_cutting_avg')
                , "Final_Avg": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Final_Avg')
                , "Rate": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Rate')
                , "FabricDays": Days
                , "RIH": $('#lblDaysType-' + idDetails[j]).text()
                , "fabric_processed": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'fabric_processed')
                , "Remark": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Acc_Remark')
                , "Style_Ref_id": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Style_Ref_id')
                , "Style_Fab_Acc_ID": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Style_Fab_Acc_ID')
                , "RowID": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ROWID')
                , "RowColor": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'RowColor')
                , "ColorReq": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'colReq')
                , "SizeBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Size_Break')
                , "FabaccBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Edpbreakup1')
                , "Consumption": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'consumption')
                , "ConsumptionOn": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'consumption_on')
                , "Process": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'process')
                , "AllSizeData": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllSizeData')
                , "AllColorBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllColorBreakup')
                , "AllPrintBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllPrintBreakup')
                , "AllCountryBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllCountryBreakup')
                , "AllPONOBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllPONOBreakup')
                , "AllItemBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllItemBreakup')
                , "AllEDPNOBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllEDPNOBreakup')
                , "AllStyleBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllStyleBreakup')
                , "AllStoreBreakup": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'AllStoreBreakup')
                , "ThreadType": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ThreadType')
                , "Update": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Update')
                , "ThreadTypeTag": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ThreadTypeTag')
                , "TaggedAvg": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'TaggedAvg')
                , "Cad_MasterId": $('#GridAccessory').jqGrid('getCell', idDetails[j], 'Cad_MasterId')
            }
        }

    }
    return GridJdata;
}

function SelectSizebreakup() {
    var idDetails = jQuery("#GrdSizeBreakup").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];
        for (var col = 1; col <= 15; col++) {
            var MatSize = $('#GrdSizeBreakup').jqGrid('getCell', idDetails[j], 'MatSize' + col);
            var TExt = $('#GrdSizeBreakup').jqGrid('getCell', idDetails[j], 'Text' + col);
            var DDL = "#drp_Q" + col + "-" + RowNo;
            if (TExt != '') {
                BindSizeofSizegrid(MatSize, TExt, DDL);
                $("#TxtSize_Q" + col + "-" + RowNo).val(TExt);
            }
        }
    }
}
function GetStyleDetail(StyleFabId, AccId, TypeId, SizeId, ColourId, MatType) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetLinksQty",
            contentType: "application/json; charset=utf-8",
            data: { StyleFabId: JSON.stringify(StyleFabId), AccId: JSON.stringify(AccId), TypeId: JSON.stringify(TypeId), SizeId: JSON.stringify(SizeId), ColourId: JSON.stringify(ColourId), MatType: JSON.stringify(MatType) },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {

                    $("#lbltotReq").text(this.ReqQty);
                    $("#lblReqRaised").text(this.RaisedQty);
                    $("#lblReqBal").text(this.ReqBalance);
                    $("#lblPOraised").text(this.PoQty);
                    $("#lblPOtobemade").text(this.POBalance);
                    $("#lblMatRec").text(this.RecQty);
                    $("#lblMatBal").text(this.MatBalance);

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function DissableEnable(Type) {
    if (Type == 0) {
        $("#AddNew").hide();
        $("#BtnFinalSave").hide();
        $("#btnReset").hide();
        $("#btnDelete").hide();
        $("#BtnAdd").hide();
        //$("#_BtnImport").hide();
        //$("#_BtnExport").hide();
        $('#btnCopyRow').hide();
        $(":input").attr("disabled", "disabled");

        //$(":text").prop("disabled", true);
        $("#dv_Type").jqxComboBox('disabled', true);
        //  $("#dv_Size").jqxComboBox('disabled', true);
        $("#dv_Colour").jqxComboBox('disabled', true);

        $(".CBreakColour").removeAttr("disabled");
        $(".cPrint").removeAttr("disabled");
        $(".cCountry").removeAttr("disabled");
        $(".cPoNo").removeAttr("disabled");
        $(".cItemDescription").removeAttr("disabled");
        $(".cEDPNo").removeAttr("disabled");
        $(".cStore").removeAttr("disabled");
        $(".cStyleNo").removeAttr("disabled");
        $(".cRate").removeAttr("disabled");
    }
    else {

        $("#AddNew").show();
        $("#BtnFinalSave").show();
        $("#btnReset").show();
        $("#btnDelete").show();
        $("#BtnAdd").show();
        //$("#_BtnImport").show();
        //$("#_BtnExport").show();
        $('#btnCopyRow').show();
        $(":input").removeAttr("disabled");

        $("#dv_Type").jqxComboBox('disabled', false);
        $("#dv_Size").jqxComboBox('disabled', false);
        $("#dv_Colour").jqxComboBox('disabled', false);

        //$(":text").prop("disabled", false);
    }
    $("#btnShrinkage").removeAttr("disabled");
}
function GridSizeTextClick(rowNo, colNo) {
    var DDl = "#drp_Q" + colNo + "-" + rowNo;
    var Txt = "#TxtSize_Q" + colNo + "-" + rowNo;
    if ($(Txt).val() == "-Select-")
        $(Txt).val("");

    ExpandDropdown(DDl, Txt, rowNo, colNo);
}
function GridSizeTextChange(rowNo, colNo, e) {

    if (e.keyCode != 67 && e.keyCode != 17 && e.keyCode != 86) {

        var DDl = "#drp_Q" + colNo + "-" + rowNo;
        var Txt = "#TxtSize_Q" + colNo + "-" + rowNo;
        if ($(Txt).val() != '') {
            BindSizeofSizegrid('', $(Txt).val(), DDl);
            ExpandDropdown(DDl, Txt, rowNo, colNo);
        }
    }
    //else {
    //    $(Txt).val('-Select-')
    //}
}
function GridSizeDDlChange(rowNo, colNo) {
    var DDl = "#drp_Q" + colNo + "-" + rowNo;
    var Txt = "#TxtSize_Q" + colNo + "-" + rowNo;
    var DDLText = $(DDl).find('option:selected').text();
    $(Txt).val(DDLText);
}
function BindSizeType(SelVal) {
    $('#DDLSizeName').find('option').remove();
    var KeyNumber = $("#lblKeynumber").text();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSizename",
            contentType: "application/json; charset=utf-8",
            data: { Key_No: JSON.stringify(KeyNumber) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLSizeName').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (SelVal == this.Id)
                        $('#DDLSizeName').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
                    else
                        $('#DDLSizeName').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
                var LenghtSize = $('#DDLSizeName').find('option').length
                if (LenghtSize > 2) {
                    $('#HeadSizename').show();
                    $('#ChkSizeBreakup').prop('disabled', false);
                }
                else {
                    $('#HeadSizename').hide();
                    if ($('#DDLSizeName option').eq(1).text() == 'GEN') {
                        $('#SizebreakUp').hide();
                        //$('#ChkSizeBreakup').prop('disabled', 'disabled');
                        $('#spn_SizeBreakup').hide();
                    }

                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function ValidateDuplicateRecord() {
    var idDetails = jQuery("#GridAccessory").getDataIDs();
    var Check = 0;

    var CurrentStyleBreak = ',' + GetStyleBreakUpData();

    var CurrentPrintBreakup = ',' + GetPrintBreakUpData();
    var CurrentColorBreakup = ',' + GetColourBreakUpData();
    var CurrentStoreBreakup = ',' + GetStoreBreakUpData();

    BreakupSizeStyle = 0;
    var idSizeBreakup = jQuery("#GrdSizeBreakup").getDataIDs();
    var AllSize = "", SizeCnt = 0;;
    for (var j = 0; j < idSizeBreakup.length; j++) {
        var RowNo = j + 1;
        var TypeNAme = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'Size_Type');
        var StyleId = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'StyleId');

        var Avg1 = $("#txt_QAvg1-" + RowNo).val();
        var Avg2 = $("#txt_QAvg2-" + RowNo).val();
        var Avg3 = $("#txt_QAvg3-" + RowNo).val();
        var Avg4 = $("#txt_QAvg4-" + RowNo).val();
        var Avg5 = $("#txt_QAvg5-" + RowNo).val();
        var Avg6 = $("#txt_QAvg6-" + RowNo).val();
        var Avg7 = $("#txt_QAvg7-" + RowNo).val();
        var Avg8 = $("#txt_QAvg8-" + RowNo).val();
        var Avg9 = $("#txt_QAvg9-" + RowNo).val();
        var Avg10 = $("#txt_QAvg10-" + RowNo).val();
        var Avg11 = $("#txt_QAvg11-" + RowNo).val();
        var Avg12 = $("#txt_QAvg12-" + RowNo).val();
        var Avg13 = $("#txt_QAvg13-" + RowNo).val();
        var Avg14 = $("#txt_QAvg14-" + RowNo).val();
        var Avg15 = $("#txt_QAvg15-" + RowNo).val();

        var Size1 = $("#drp_Q1-" + RowNo).find('option:selected').val();
        var Size2 = $("#drp_Q2-" + RowNo).find('option:selected').val();
        var Size3 = $("#drp_Q3-" + RowNo).find('option:selected').val();
        var Size4 = $("#drp_Q4-" + RowNo).find('option:selected').val();
        var Size5 = $("#drp_Q5-" + RowNo).find('option:selected').val();
        var Size6 = $("#drp_Q6-" + RowNo).find('option:selected').val();
        var Size7 = $("#drp_Q7-" + RowNo).find('option:selected').val();
        var Size8 = $("#drp_Q8-" + RowNo).find('option:selected').val();
        var Size9 = $("#drp_Q9-" + RowNo).find('option:selected').val();
        var Size10 = $("#drp_Q10-" + RowNo).find('option:selected').val();
        var Size11 = $("#drp_Q11-" + RowNo).find('option:selected').val();
        var Size12 = $("#drp_Q12-" + RowNo).find('option:selected').val();
        var Size13 = $("#drp_Q13-" + RowNo).find('option:selected').val();
        var Size14 = $("#drp_Q14-" + RowNo).find('option:selected').val();
        var Size15 = $("#drp_Q15-" + RowNo).find('option:selected').val();

        if (Avg1 != '0' || Avg2 != '0' || Avg3 != '0' || Avg4 != '0' || Avg5 != '0' || Avg6 != '0' || Avg7 != '0' || Avg8 != '0' || Avg9 != '0' || Avg10 != '0' || Avg11 != '0' || Avg12 != '0' || Avg13 != '0' || Avg14 != '0' || Avg15 != '0') {
            BreakupSizeStyle = StyleId;
            SizeCnt = SizeCnt + 1;
            if ($('#RdEnableDisable-' + RowNo).prop('checked')) {

                if (Size1 == '0' && Size2 == '0' && Size3 == '0' && Size4 == '0' && Size5 == '0' && Size6 == '0' && Size7 == '0' && Size8 == '0' && Size9 == '0' && Size10 == '0'
                    && Size11 == '0' && Size12 == '0' && Size13 == '0' && Size14 == '0' && Size15 == '0') {

                    alert('Please select  Size  !');
                    return false;
                    break;
                }

            }
        }
        else if ($('#RdEnableDisable-' + RowNo).prop('checked')) {

            if (Size1 != '0' || Size2 != '0' || Size3 != '0' || Size4 != '0' || Size5 != '0' || Size6 != '0' || Size7 != '0' || Size8 != '0' || Size9 != '0' || Size10 != '0'
                || Size11 != '0' || Size12 != '0' || Size13 != '0' || Size14 != '0' || Size15 != '0') {
                alert('Please enter Size Wise Avg. !');
                return false;
                break;
            }
        }
    }

    if (SizeCnt > 1) {
        alert("Multiple SizeType not allow in Size Breakup");
        return false;
    }

    for (var j = 0; j < idDetails.length; j++) {
        var SelRowId = $("#HGridrowId").val();

        if (SelRowId == 0 || idDetails[j] != SelRowId) {
            var AccID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'FabricID');
            var TypeID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'PrintID');
            var SizeID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'QualityID');
            var ColorID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ColorID');
            var purchase_typeID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'purchase_typeID');
            var ReqFor = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'required_FOR');
            //  var BreakupSizeStyleID = 0; $('#GridAccessory').jqGrid('getCell', idDetails[j], 'BreakupSizeStyleID');

            var AllStyleBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllStyleBreakup');

            var AllPrintBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllPrintBreakup');
            var AllColorBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllColorBreakup');

            var AllStoreBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllStoreBreakup');

            var AllSizeData = $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllSizeData');
            var BreakupSizeStyleID = 0;
            if (AllSizeData != '') {
                var AllRowSize = AllSizeData.split('@');
                var AllFields = AllRowSize[0].split('~');
                BreakupSizeStyleID = AllFields[0];
            }

            var CAccID = $('#DDLAccessory').find('option:selected').val();


            var CTypeID = '0';
            if ($("#dv_Type").jqxComboBox('getSelectedItem') == null) {
                CTypeID = '0';
            }
            else
                CTypeID = $("#dv_Type").jqxComboBox('getSelectedItem').value;

            var CSizeID = '0';
            if ($("#dv_Size").jqxComboBox('getSelectedItem') == null) {
                CSizeID = '0';
            }
            else
                CSizeID = GetValue("dv_Size");;

            var CColorID = '0';
            if ($("#dv_Colour").jqxComboBox('getSelectedItem') == null) {
                CColorID = '0';
            }
            else
                CColorID = $("#dv_Colour").jqxComboBox('getSelectedItem').value;


            //  var CTypeID = $("#dv_Type").jqxComboBox('getSelectedItem').value;// $('#DDLType').find('option:selected').val();
            // var CSizeID = GetValue("dv_Size");;//$('#DDLSize').find('option:selected').val();

            // var CColorID = $("#dv_Colour").jqxComboBox('getSelectedItem').value;//$('#DDLColour').find('option:selected').val();

            var Cpurchase_typeID = $('#DDLPurchaseType').find('option:selected').val();
            var CReqFor = $('#DDLReqFor').find('option:selected').text();

            if (BreakupSizeStyleID == "")
                BreakupSizeStyleID = 0;

            if (CAccID == AccID) {

                var StyleS = ArrayCheck(AllStyleBreakup, CurrentStyleBreak);
                var PrintS = ArrayCheck(AllPrintBreakup, CurrentPrintBreakup);
                var ColorS = ArrayCheck(AllColorBreakup, CurrentColorBreakup);

                if (CAccID == AccID && TypeID == CTypeID && SizeID == CSizeID && ColorID == CColorID && Cpurchase_typeID == purchase_typeID
                    && ReqFor == CReqFor && parseInt(BreakupSizeStyle) == parseInt(BreakupSizeStyleID) && StyleS &&
                    (
                        PrintS || ColorS
                    )
                    //&& (AllStyleBreakup.search(CurrentStyleBreak) >= 0 || CurrentStyleBreak.search(AllStyleBreakup) >= 0)
                    //&& (AllPrintBreakup.search(CurrentPrintBreakup) >= 0 || CurrentPrintBreakup.search(AllPrintBreakup) >= 0)
                    //&& (AllColorBreakup.search(CurrentColorBreakup) >= 0 || CurrentColorBreakup.search(AllColorBreakup) >= 0)

                ) {
                    Check = 1;
                    break;
                }

            }
        }
    }

    if (Check != 0) {
        alert('Record already exists ! Please try another !');
        return false;
    }
}

function SaveRateRequest() {
    CheckSession();

    var Key_Number = $("#lblKeynumber").text();
    var CompCode = $("#HCompCode").val();
    var MatType = $("#HMatType").val();
    var CUserName = $("#HCUserName").val();
    var UserName = $("#HUserName").val();
    var CompName = $("#HCompName").val();
    var StyleId = $("#HStyleId").text();

    var MatID = $("#DDLAccessory").find("Option:selected").val();

    var TypeId = '0';
    if ($("#dv_Type").jqxComboBox('getSelectedItem') == null) {
        TypeId = '0';
    }
    else {
        if ($("#dv_Type").jqxComboBox('getSelectedItem').label != '-Select-') {
            TypeId = $("#dv_Type").jqxComboBox('getSelectedItem').value;
        }
    }

    var ColourId = '0';
    if ($("#dv_Colour").jqxComboBox('getSelectedItem') == null) {
        ColourId = '0';
    }
    else {
        if ($("#dv_Colour").jqxComboBox('getSelectedItem').label != '-Select-') {
            ColourId = $("#dv_Colour").jqxComboBox('getSelectedItem').value;
        }
    }

    var SizeId = '0';
    if ($("#dv_Size").jqxComboBox('getSelectedItem') == null) {
        SizeId = '0';
    }
    else {
        if ($("#dv_Size").jqxComboBox('getSelectedItem').label != '-Select-') {
            SizeId = GetValue("dv_Size");;
        }
    }
    var required_for = $("#DDLReqFor").find("Option:selected").text();
    var PurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
    var Style_Ref_id = $("#HStyle_ref_ID").val();
    var FabAccID = $("#HStyle_Fab_Acc_ID").val()
    var PUOM = $("#DDLPUOM").find("Option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/SaveRateRequest",
            contentType: "application/json; charset=utf-8",
            data: {
                CompCode: JSON.stringify(CompCode), Key_Number: JSON.stringify(Key_Number), StyleID: JSON.stringify(StyleId), MatType: JSON.stringify(MatType)
                , Style_Ref_id: JSON.stringify(Style_Ref_id)
                , MatID: JSON.stringify(MatID), Type: JSON.stringify(TypeId), Size: JSON.stringify(SizeId), Colour: JSON.stringify(ColourId)
                , required_for: JSON.stringify(required_for), purchase_type: JSON.stringify(PurchaseType), UserName: JSON.stringify(UserName)
                , FabAccID: JSON.stringify(FabAccID), PUOM: JSON.stringify(PUOM)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                alert("Rate request sent to purchase department.");
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function ArrayCheck(Arr1, Arr2) {


    if (Arr1 == Arr2) {
        return true;
    }

    var a1 = Arr1.split(',');
    var a2 = Arr2.split(',');

    for (var i = 0; i < a1.length; i++) {
        if (a1[i] != "") {
            for (var j = 0; j < a2.length; j++) {
                if (a2[j] != "") {
                    if (a1[i] == a2[j]) {
                        return true;
                    }
                }
            }
        }
    }
    return false;

}

function ValidateFinalSave() {
    var idDetails = jQuery("#GridAccessory").getDataIDs();
    if (idDetails.length <= 0) {
        alert('No Record to save !');
        return false;
    }

    var Check = 0;
    var Material = "";
    var MaterialType = "";


    for (var j = 0; j < idDetails.length; j++) {


        var FabricID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'FabricID');
        var PrintID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'PrintID');
        var ColorID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ColorID');
        var QualityID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'QualityID');
        var purchase_typeID = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'purchase_typeID');
        var ReqFor = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'required_FOR');
        var ProcessVal = $('#GridAccessory').jqGrid('getCell', idDetails[j], 'ProcessVal');

        var CurrentStyleBreak = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllStyleBreakup');

        var CurrentPrintBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllPrintBreakup');
        var CurrentColorBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllColorBreakup');

        var CurrentStoreBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllStoreBreakup');

        var MainAllSizeData = $("#GridAccessory").jqGrid('getCell', idDetails[j], 'AllSizeData');

        var MainBreakupSizeStyleID = 0;
        if (MainAllSizeData != '') {
            var MainAllRowSize = MainAllSizeData.split('@');
            var MainAllFields = MainAllRowSize[0].split('~');
            MainBreakupSizeStyleID = MainAllFields[0];
        }

        for (var K = 0; K < idDetails.length; K++) {
            if (j == K)
                continue;

            var CFabricID = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'FabricID');
            var CPrintID = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'PrintID');
            var CColorID = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'ColorID');
            var CQualityID = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'QualityID');
            var Cpurchase_typeID = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'purchase_typeID');
            var CReqFor = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'required_FOR');
            var CProcess = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'ProcessVal');

            var AllStyleBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[K], 'AllStyleBreakup');
            var AllPrintBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[K], 'AllPrintBreakup');
            var AllColorBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[K], 'AllColorBreakup');

            var AllStoreBreakup = ',' + $("#GridAccessory").jqGrid('getCell', idDetails[K], 'AllStoreBreakup');

            var SubAllSizeData = $("#GridAccessory").jqGrid('getCell', idDetails[K], 'AllSizeData');
            var SubBreakupSizeStyleID = 0;
            if (SubAllSizeData != '') {
                var SubAllRowSize = SubAllSizeData.split('@');
                var SubAllFields = SubAllRowSize[0].split('~');
                SubBreakupSizeStyleID = SubAllFields[0];
            }


            //if (CFabricID == FabricID && PrintID == CPrintID && ColorID == CColorID && QualityID == CQualityID
            //    && purchase_typeID == Cpurchase_typeID && ReqFor == CReqFor && ProcessVal == CProcess && parseInt(MainBreakupSizeStyleID) == parseInt(SubBreakupSizeStyleID)
            //    && (AllStyleBreakup.search(CurrentStyleBreak) >= 0 || CurrentStyleBreak.search(AllStyleBreakup) >= 0)
            //    && (AllPrintBreakup.search(CurrentPrintBreakup) >= 0 || CurrentPrintBreakup.search(AllPrintBreakup) >= 0)
            //    && (AllColorBreakup.search(CurrentColorBreakup) >= 0 || CurrentColorBreakup.search(AllColorBreakup) >= 0)
            //) {
            //    Check = 1;
            //    Material = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'fabric');
            //    MaterialType = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'print');
            //    break;
            //}

            if (CFabricID == FabricID) {

                var StyleS = ArrayCheck(AllStyleBreakup, CurrentStyleBreak);
                var PrintS = ArrayCheck(AllPrintBreakup, CurrentPrintBreakup);
                var ColorS = ArrayCheck(AllColorBreakup, CurrentColorBreakup);

                var StoreS = ArrayCheck(AllStoreBreakup, CurrentStoreBreakup);

                if (CFabricID == FabricID && PrintID == CPrintID && ColorID == CColorID && QualityID == CQualityID
                    && purchase_typeID == Cpurchase_typeID && ReqFor == CReqFor && ProcessVal == CProcess
                    && parseInt(MainBreakupSizeStyleID) == parseInt(SubBreakupSizeStyleID) && StyleS &&
                    (
                        PrintS || ColorS || StoreS
                    )
                ) {
                    Check = 1;
                    Material = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'fabric');
                    MaterialType = $('#GridAccessory').jqGrid('getCell', idDetails[K], 'print');
                    break;
                }

            }
        }

        if (Check == 1) {
            alert('Duplicate Record Found ! Please Check - ' + Material + '-' + MaterialType);
            return false;
        }
    }
}

function BindExportBuyer() {

    var FilterText = ($("#_txtBuyer").val() == "-Select-" ? "" : $("#_txtBuyer").val());

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindExportBuyer",

            contentType: "application/json; charset=utf-8",
            data: { FilterText: JSON.stringify(FilterText) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DVBuyer').find('label').remove();
                $('#DVBuyer').find('br').remove();

                $('#DVBuyer').append("<br/>");
                $.each(response.d, function () {
                    $('#DVBuyer').append($("<label><input type='checkbox' id='ChkBuyer' class='cBuyer' name='Buyer' value=" + this.Id + " onchange='BuyerSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBuyer'</br>"));
                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindExportStyle() {

    // $("#_txtStyle").val('-Select-');
    $("#ChkStyleSelAll").prop('checked', false);

    var FilterText = ($("#_txtStyle").val() == "-Select-" ? "" : $("#_txtStyle").val());

    var AllBuyer = $("#HAllSelBuyerId").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindExportStyle",

            contentType: "application/json; charset=utf-8",
            data: { AllBuyer: JSON.stringify(AllBuyer), FilterText: JSON.stringify(FilterText) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DVStyle').find('label').remove();
                $('#DVStyle').find('br').remove();

                $('#DVStyle').append("<br/>");
                $.each(response.d, function () {
                    $('#DVStyle').append($("<label><input type='checkbox' id='ChkStyle' class='cStyle' name='Style' value=" + this.Id + " onchange='StyleSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RStyle'</br>"));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindExportKeyNo() {
    // $("#_txtKey_Number").val('-Select-');
    $("#ChkKeyNumberSelAll").prop('checked', false);

    var AllBuyer = $("#HAllSelBuyerId").val();
    var AllStyle = $("#HAllSelStyleId").val();
    var FilterText = ($("#_txtKey_Number").val() == "-Select-" ? "" : $("#_txtKey_Number").val());


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindExportKeyNo",
            contentType: "application/json; charset=utf-8",
            data: { AllBuyer: JSON.stringify(AllBuyer), AllStyle: JSON.stringify(AllStyle), FilterText: JSON.stringify(FilterText) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DVKey_Number').find('label').remove();
                $('#DVKey_Number').find('br').remove();

                $('#DVKey_Number').append("<br/>");
                $.each(response.d, function () {
                    $('#DVKey_Number').append($("<label><input type='checkbox' id='ChkKey_Number' class='cKey_Number' name='Key_Number' value=" + this.Id + " onchange='Key_NumberSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RKey_Number'</br>"));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function ConvertmultiDropDown(Ctrl, PlaceString) {

    $('#' + Ctrl).attr('multiple', 'multiple');
    $('#' + Ctrl).multiselect({
        columns: 1,
        placeholder: PlaceString,
        selectAll: false,
        search: false,
    });
}
function GetAllValueOfDropDown(Ctrl) {
    var RetVal = "";
    $('#' + Ctrl + ' :selected').each(function (i, selected) {
        RetVal += $(selected).val() + ",";
    });
    return RetVal;

}
function ExportBOMData(ImportExport) {
    var AllKeyNumber = $("#HAllSelKey_Number").val();
    var StyleRefId = $('#HAllSelStyle_refId').val();
    var StyleFabAccId = $('#HAllSelStyle_FabAccId').val();

    if (AllKeyNumber == '' && ImportExport == 1) {
        alert('Please select Key Number in which Export !');
        return;
    }
    else if (AllKeyNumber == '' && ImportExport == 0) {
        alert('Please select Key Number from where Import!');
        return;
    }
    var CurrKeyNo = $("#lblKeynumber").text();
    var CompCode = $("#HCompCode").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/ExportBOMOtherStyle",
            contentType: "application/json; charset=utf-8",
            data: {
                StyleFabAccId: JSON.stringify(StyleFabAccId), StyleRefId: JSON.stringify(StyleRefId), KeyNos: JSON.stringify(AllKeyNumber)
                , ImportExport: JSON.stringify(ImportExport), CurrKeyNo: JSON.stringify(CurrKeyNo), CompCode: JSON.stringify(CompCode)
            },
            dataType: "json",
            async: false,
            success: function (response) {

                if (parseInt(response.d) > 0) {
                    if (ImportExport == '0')
                        alert('Record Imported successfully !');
                    else
                        alert('Record Exported successfully !');

                    $('#HAllSelStyle_refId').val('');
                    $('#HAllSelStyle_FabAccId').val('');
                    $("#DVExportData").dialog('close');
                }
                else {
                    alert('Some Problem occur Please try latter !');
                    return;
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function GetAllSelectedItem() {
    var idDetails = jQuery("#GridAccessory").getDataIDs();
    var CurrRow = j + 1;
    var AllStyle_Ref_id = "";
    var AllStyle_Fab_Acc_ID = "";
    for (var j = 0; j < idDetails.length; j++) {

        var ids = idDetails[j];
        var Checked = $("#ChkSelect-" + ids).is(':checked');
        if (Checked) {
            AllStyle_Ref_id += $('#GridAccessory').jqGrid('getCell', ids, 'Style_Ref_id') + ',';
            AllStyle_Fab_Acc_ID += $('#GridAccessory').jqGrid('getCell', ids, 'Style_Fab_Acc_ID') + ',';
        }
    }
    $('#HAllSelStyle_refId').val(AllStyle_Ref_id);
    $('#HAllSelStyle_FabAccId').val(AllStyle_Fab_Acc_ID);
}
/// @@@@@@@  BUyer
function BuyerSelect() {
    $("#_txtStyle").val('-Select-');
    $("#_txtKey_Number").val('-Select-');

    var CheckedReqNo = $(".cBuyer:checked").length;
    var AllReqNo = $(".cBuyer").length;

    if (CheckedReqNo == AllReqNo) {
        $("#ChkBuyerSelAll").prop("checked", true);
    }
    else {
        $("#ChkBuyerSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cBuyer:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HAllSelBuyerId").val(Values);

    $("#_txtBuyer").val(text);
    $('#_txtBuyer').attr('title', text);
    $('#_DDLBuyer').attr('title', text);
    BindExportStyle();

}

function CheckedBuyerAll() {

    $("#_txtStyle").val('-Select-');
    $("#_txtKey_Number").val('-Select-');

    $(".cBuyer").prop('checked', $("#ChkBuyerSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cBuyer:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HAllSelBuyerId").val(Values);
    $("#_txtBuyer").val(text);
    $('#_txtBuyer').attr('title', text);
    $('#_DDLBuyer').attr('title', text);

    BindExportStyle();
}
///@@@@@@@@@@@@ Style
function StyleSelect() {


    $("#_txtKey_Number").val('-Select-');

    var CheckedReqNo = $(".cStyle:checked").length;
    var AllReqNo = $(".cStyle").length;

    if (CheckedReqNo == AllReqNo) {
        $("#ChkStyleSelAll").prop("checked", true);
    }
    else {
        $("#ChkStyleSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HAllSelStyleId").val(Values);

    $("#_txtStyle").val(text);
    $('#_txtStyle').attr('title', text);
    $('#_DDLStyle').attr('title', text);

    BindExportKeyNo();
}
function CheckedStyleAll() {
    $("#_txtKey_Number").val('-Select-');

    $(".cStyle").prop('checked', $("#ChkStyleSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HAllSelStyleId").val(Values);
    $("#_txtStyle").val(text);
    $('#_txtStyle').attr('title', text);
    $('#_DDLStyle').attr('title', text);
    BindExportKeyNo();
}
///@@@@@@@@@@@@ Key_Number
function Key_NumberSelect() {

    var CheckedReqNo = $(".cKey_Number:checked").length;
    var AllReqNo = $(".cKey_Number").length;

    if (CheckedReqNo == AllReqNo) {
        $("#ChkKeyNumberSelAll").prop("checked", true);
    }
    else {
        $("#ChkKeyNumberSelAll").prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.cKey_Number:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HAllSelKey_Number").val(Values);

    $("#_txtKey_Number").val(text);
    $('#_txtKey_Number').attr('title', text);
    $('#_DDLKey_Number').attr('title', text);


}
function ChkKey_numberSelAll() {

    $(".cKey_Number").prop('checked', $("#ChkKeyNumberSelAll").prop('checked'));
    var text = "";
    var Values = "";
    $('.cKey_Number:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    $("#HAllSelKey_Number").val(Values);
    $("#_txtKey_Number").val(text);
    $('#_txtKey_Number').attr('title', text);
    $('#_DDKey_Number').attr('title', text);

}
function checkBox(e, ctrl) {
    e = e || event;
    e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;


    if (ctrl.checked == true) {
        $('.CChildBox').prop('checked', true);
    }
    else {
        $('.CChildBox').prop('checked', false);
    }

}
function CheckChildBox() {
    var TotalLen = $('.CChildBox').length;
    var CheckedLen = $('.CChildBox:checked').length;

    if (TotalLen == CheckedLen) {
        $('#ChkSelectAll').prop('checked', true);
    }
    else {
        $('#ChkSelectAll').prop('checked', false);
    }

}
function AutoSelectSize(RowNo) {

    for (var col = 1; col <= 15; col++) {

        var TExt = $("#txt_Q" + col + "-" + RowNo).val();
        var DDL = "#drp_Q" + col + "-" + RowNo;
        var TxtSize = "#TxtSize_Q" + col + "-" + RowNo;

        if (TExt != '') {
            BindSelectSize(TExt, TExt, DDL, TxtSize, 0);
        }
    }

}

function GetFixRate() {

    var MatID = $("#DDLAccessory").find("Option:selected").val();

    var TypeId = '0';
    if ($("#dv_Type").jqxComboBox('getSelectedItem') == null) {
        TypeId = '0';
    }
    else {
        if ($("#dv_Type").jqxComboBox('getSelectedItem').label != '-Select-') {
            TypeId = $("#dv_Type").jqxComboBox('getSelectedItem').value;
        }
    }

    var ColourId = '0';
    if ($("#dv_Colour").jqxComboBox('getSelectedItem') == null) {
        ColourId = '0';
    }
    else {
        if ($("#dv_Colour").jqxComboBox('getSelectedItem').label != '-Select-') {
            ColourId = $("#dv_Colour").jqxComboBox('getSelectedItem').value;
        }
    }

    var SizeId = '0';
    if ($("#dv_Size").jqxComboBox('getSelectedItem') == null) {
        SizeId = '0';
    }
    else {
        if ($("#dv_Size").jqxComboBox('getSelectedItem').label != '-Select-') {
            SizeId = GetValue("dv_Size");;
        }
    }

    var PurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
    var UOM = $("#DDLPUOM").find("Option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetFIXRate",
            contentType: "application/json; charset=utf-8",
            data: {
                Accessory: JSON.stringify(MatID), Type: JSON.stringify(TypeId), Size: JSON.stringify(SizeId)
                , Colour: JSON.stringify(ColourId), UOM: JSON.stringify(UOM), PurchaseType: JSON.stringify(PurchaseType)
            },
            dataType: "json",
            async: false,
            success: function (response) {

                if (parseFloat(response.d) > 0) {
                    $("#TxtRate").val(response.d);
                    $("#btnRequestRate").hide();
                }
                else
                    $("#btnRequestRate").show();

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function GetMaxRate() {

    var MatID = $("#DDLAccessory").find("Option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetMaxAvg",
            contentType: "application/json; charset=utf-8",
            data: {
                Accessory: JSON.stringify(MatID)
            },
            dataType: "json",
            async: false,
            success: function (response) {

                if (parseFloat(response.d) > 0) {
                    $("#HMaxAvg").val(response.d);
                }
                else
                    $("#HMaxAvg").val("10000");
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindSelectSize(SelVal, Filtertext, Ctrl, TxtSize, Filtervalue) {

    var DDLAccessory = $("#DDLAccessory").find("Option:selected").val();
    $(Ctrl).find('option').remove();
    var SizeID = 0;
    if (Filtervalue != "" && Filtervalue != "0")
        SizeID = Filtervalue;
    else
        SizeID = SelVal;

    if (Filtertext != "")
        SizeID = 0;

    var ApiURL = $("#HApiURL").val();
    var URL = ApiURL + "AccSize/?id=" + DDLAccessory + "&SizeID=" + SizeID + "&SizeText=" + Filtertext;

    $.get(URL, function (data) {
        var sou = data;

        $.each(sou, function () {

            if (Filtertext != "") {//&& Filtertext != "0"

                if (Filtertext == this.DataValue) {
                    $(Ctrl).append($("<option selected='true'></option>").attr("value", this.DataID).text(this.DataValue));
                    $(TxtSize).val(this.DataValue);
                }
                else {
                    $(Ctrl).append($("<option></option>").attr("value", this.DataID).text(this.DataValue));
                }
            }
            else if (Filtervalue != "" && Filtervalue != "0") {

                if (Filtervalue == this.DataID) {
                    $(Ctrl).append($("<option selected='true'></option>").attr("value", this.DataID).text(this.DataValue));
                    $(TxtSize).val(this.DataValue);
                }
                else {
                    $(Ctrl).append($("<option></option>").attr("value", this.DataID).text(this.DataValue));
                }
            }
            else {
                if (SelVal == this.Value) {
                    $(Ctrl).append($("<option selected='true'></option>").attr("value", this.DataID).text(this.DataValue));
                    $(TxtSize).val(this.DataValue);
                }
                else {
                    $(Ctrl).append($("<option></option>").attr("value", this.DataID).text(this.DataValue));
                }
            }

        });

    });

    //var DDLAccessory = $("#DDLAccessory").find("Option:selected").val();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindSize",
    //    contentType: "application/json; charset=utf-8",
    //    data: { AccID: JSON.stringify(DDLAccessory), Filtertext: JSON.stringify(Filtertext), Filtervalue: JSON.stringify(Filtervalue) },
    //    dataType: "json",
    //    async: false,
    //    success: function (response) {

    //        if (response.d.length >= 1) {

    //            $(Ctrl).find('option').remove();

    //            //  $(Ctrl).append($("<option ></option>").attr("value", "0").text("-Select-"));

    //            $.each(response.d, function () {

    //                if (Filtervalue != "" && Filtervalue != "0") {
    //                    if (Filtervalue == this.Id) {
    //                        $(Ctrl).append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
    //                        $(TxtSize).val(this.Value);
    //                    }
    //                    else {
    //                        $(Ctrl).append($("<option></option>").attr("value", this.Id).text(this.Value));
    //                    }
    //                }
    //                else {
    //                    if (SelVal == this.Value) {
    //                        $(Ctrl).append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
    //                        $(TxtSize).val(this.Value);
    //                    }
    //                    else {
    //                        $(Ctrl).append($("<option></option>").attr("value", this.Id).text(this.Value));
    //                    }
    //                }

    //            });
    //        }

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }

    //});
}

function BindImportableItems() {
    var JKeyNumber = $("#_txtKey_Number").val();

    $('#GrdImportableItem').jqGrid('GridUnload');
    $("#GrdImportableItem").jqGrid({
        url: URL + "/BindImportedGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_number: JKeyNumber },
        colNames: ['', 'Accessory', 'Type', 'Size', 'Colour', 'Avg.', 'on PCS'
            , 'Cons.', 'Purchase', '	Purchase</br>Type', 'Required</br>For', 'RIHDaysType /Days', '',
            '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '',
            '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [

            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkImportItem },
            { name: 'fabric', index: 'fabric', align: 'Left', width: 70 },
            { name: 'print', index: 'print', align: 'Left', width: 70 },
            { name: 'quality', index: 'quality', align: 'Left', width: 70 },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 70 },
            { name: 'ProcessType', index: 'ProcessType', align: 'Left', width: 70 },
            { name: 'consumption', index: 'consumption', width: 30, align: 'right' },
            { name: 'consumption_on', index: 'consumption_on', width: 30, align: 'right' },
            { name: 'ConsumptionUnit', index: 'ConsumptionUnit', align: 'left', width: 30 },
            { name: 'Punitval', index: 'Punitval', align: 'Left', width: 30 },
            { name: 'Purchase_Type', index: 'purchase_type', align: 'Left', width: 43 },
            { name: 'required_FOR', index: 'required_FOR', align: 'Left', width: 60 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, hidden: true },
            { name: 'FabricDays', index: 'FabricDays', align: 'Left', width: 60, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'Style_Fab_Acc_ID', index: 'Style_Fab_Acc_ID', hidden: true },
            { name: 'Style_Ref_id', index: 'Style_Ref_id', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColorID', index: 'ColorID', hidden: true },
            { name: 'QualityID', index: 'QualityID', hidden: true },
            { name: 'Punit', index: 'Punit', hidden: true },
            { name: 'purchase_typeID', index: 'purchase_typeID', hidden: true },
            { name: 'Acc_Remark', index: 'Acc_Remark', hidden: true },
            { name: 'Rate', index: 'Rate', hidden: true },
            { name: 'Final_Avg', index: 'Final_Avg', hidden: true },
            { name: 'approval_req', index: 'approval_req', hidden: true },
            { name: 'Iunit', index: 'Iunit', hidden: true },
            { name: 'RowColor', index: 'RowColor', hidden: true },
            { name: 'Row', index: 'Row', hidden: true },
            { name: 'ROWID', index: 'ROWID', hidden: true },
            { name: 'process', index: 'process', hidden: true },
            { name: 'Size_Break', index: 'Size_Break', hidden: true },
            { name: 'sample_avg', index: 'sample_avg', hidden: true },
            { name: 'colReq', index: 'colReq', hidden: true },
            { name: 'fabric_processed', index: 'fabric_processed', hidden: true },
            { name: 'Edpbreakup1', index: 'Edpbreakup1', hidden: true },
            { name: 'AllSizeData', index: 'AllSizeData', hidden: true },
            { name: 'AllColorBreakup', index: 'AllColorBreakup', hidden: true },
            { name: 'AllPrintBreakup', index: 'AllPrintBreakup', hidden: true },
            { name: 'AllCountryBreakup', index: 'AllCountryBreakup', hidden: true },
            { name: 'AllPONOBreakup', index: 'AllPONOBreakup', hidden: true },
            { name: 'AllItemBreakup', index: 'AllItemBreakup', hidden: true },
            { name: 'AllEDPNOBreakup', index: 'AllEDPNOBreakup', hidden: true },
            { name: 'AllStyleBreakup', index: 'AllStyleBreakup', hidden: true },
            { name: 'AllStoreBreakup', index: 'AllStoreBreakup', hidden: true },
            { name: 'CountReq', index: 'CountReq', hidden: true },
            { name: 'KeyStatus', index: 'KeyStatus', hidden: true },
            { name: 'SamePremises', index: 'SamePremises', hidden: true },

        ],
        height: 180,
        width: 650,
        rowNum: 100,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        shrinkToFit: true,
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        gridComplete: function () {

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
function ChkImportItem(cellvalue, options, rowObject) {
    return '<input type="checkbox" class="CChildBox" id="ChkImportedItem-' + options.rowId + '" >';
}
function ImportIntoGrid() {

    var idDetails = jQuery("#GrdImportableItem").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;

    var IdGridMain = jQuery("#GridAccessory").getDataIDs();

    for (var j = 0; j < idDetails.length; j++) {
        var ids = idDetails[j];

        var Check = $("#ChkImportedItem-" + ids).is(':checked');
        if (Check == false)
            continue;

        var IFabricID = $('#GrdImportableItem').jqGrid('getCell', ids, 'FabricID');
        var IPrintID = $('#GrdImportableItem').jqGrid('getCell', ids, 'PrintID');
        var IColorID = $('#GrdImportableItem').jqGrid('getCell', ids, 'ColorID');
        var IQualityID = $('#GrdImportableItem').jqGrid('getCell', ids, 'QualityID');

        for (var k = 0; k < IdGridMain.length; k++) {
            var MainId = IdGridMain[k];

            var MainFabricID = $('#GridAccessory').jqGrid('getCell', MainId, 'FabricID');
            var MainPrintID = $('#GridAccessory').jqGrid('getCell', MainId, 'PrintID');
            var MainColorID = $('#GridAccessory').jqGrid('getCell', MainId, 'ColorID');
            var MainQualityID = $('#GridAccessory').jqGrid('getCell', MainId, 'QualityID');

            var Mainfabric = $('#GridAccessory').jqGrid('getCell', MainId, 'fabric');
            var Mainprint = $('#GridAccessory').jqGrid('getCell', MainId, 'print');
            var MainColour = $('#GridAccessory').jqGrid('getCell', MainId, 'Colour');
            var Mainquality = $('#GridAccessory').jqGrid('getCell', MainId, 'quality');

            var ShowItem = Mainfabric + ' ' + Mainprint + ' ' + MainColour + ' ' + Mainquality;

            if (IFabricID == MainFabricID && IPrintID == MainPrintID && IColorID == MainColorID && IQualityID == MainQualityID) {
                alert('Item  ' + ShowItem + ' ' + 'is Duplicate it can`t be import !');
                return;
            }
        }

        var NoOfTime = parseInt($("#TxtNoOfTimerepeat").val());

        var CurrRow = parseInt(IdGridMain.length) + 1;

        for (var M = 0; M < NoOfTime; M++) {

            GridJdata[Arrindex] = {

                "fabric": $('#GrdImportableItem').jqGrid('getCell', ids, 'fabric')
                , "print": $('#GrdImportableItem').jqGrid('getCell', ids, 'print')
                , "quality": $('#GrdImportableItem').jqGrid('getCell', ids, 'quality')
                , "Colour": $('#GrdImportableItem').jqGrid('getCell', ids, 'Colour')
                , "ProcessType": $('#GrdImportableItem').jqGrid('getCell', ids, 'ProcessType')
                , "consumption": $('#GrdImportableItem').jqGrid('getCell', ids, 'consumption')
                , "consumption_on": $('#GrdImportableItem').jqGrid('getCell', ids, 'consumption_on')
                , "ConsumptionUnit": $('#GrdImportableItem').jqGrid('getCell', ids, 'ConsumptionUnit')
                , "Punitval": $('#GrdImportableItem').jqGrid('getCell', ids, 'Punitval')
                , "Purchase_Type": $('#GrdImportableItem').jqGrid('getCell', ids, 'Purchase_Type')
                , "required_FOR": $('#GrdImportableItem').jqGrid('getCell', ids, 'required_FOR')
                , "DaysType": $('#GrdImportableItem').jqGrid('getCell', ids, 'DaysType')
                , "FabricDays": $('#GrdImportableItem').jqGrid('getCell', ids, 'FabricDays')
                , "FabricID": $('#GrdImportableItem').jqGrid('getCell', ids, 'FabricID')
                , "Style_Fab_Acc_ID": 0 //$('#GrdImportableItem').jqGrid('getCell', ids, 'Style_Fab_Acc_ID')
                , "Style_Ref_id": $('#GrdImportableItem').jqGrid('getCell', ids, 'Style_Ref_id')
                , "PrintID": $('#GrdImportableItem').jqGrid('getCell', ids, 'PrintID')
                , "ColorID": $('#GrdImportableItem').jqGrid('getCell', ids, 'ColorID')
                , "QualityID": $('#GrdImportableItem').jqGrid('getCell', ids, 'QualityID')
                , "Punit": $('#GrdImportableItem').jqGrid('getCell', ids, 'Punit')
                , "purchase_typeID": $('#GrdImportableItem').jqGrid('getCell', ids, 'purchase_typeID')
                , "Acc_Remark": $('#GrdImportableItem').jqGrid('getCell', ids, 'Acc_Remark')
                , "Rate": $('#GrdImportableItem').jqGrid('getCell', ids, 'Rate')
                , "Final_Avg": $('#GrdImportableItem').jqGrid('getCell', ids, 'Final_Avg')
                , "approval_req": $('#GrdImportableItem').jqGrid('getCell', ids, 'approval_req')
                , "Iunit": $('#GrdImportableItem').jqGrid('getCell', ids, 'Iunit')
                , "RowColor": $('#GrdImportableItem').jqGrid('getCell', ids, 'RowColor')
                , "Row": CurrRow
                , "ROWID": 0
                , "process": $('#GrdImportableItem').jqGrid('getCell', ids, 'process')
                , "Size_Break": false// $('#GrdImportableItem').jqGrid('getCell', ids, 'Size_Break')
                , "sample_avg": $('#GrdImportableItem').jqGrid('getCell', ids, 'sample_avg')
                , "colReq": 0
                , "fabric_processed": $('#GrdImportableItem').jqGrid('getCell', ids, 'fabric_processed')
                , "Edpbreakup1": $('#GrdImportableItem').jqGrid('getCell', ids, 'Edpbreakup1')
                , "AllSizeData": ""
                , "AllColorBreakup": ""
                , "AllPrintBreakup": ""
                , "AllCountryBreakup": ""
                , "AllPONOBreakup": ""
                , "AllItemBreakup": ""
                , "AllEDPNOBreakup": ""
                , "AllStyleBreakup": ""
                , "AllStoreBreakup": ""
                , "CountReq": 0
                , "KeyStatus": 0
                , "SamePremises": 1
            }
            CurrRow += 1;
            Arrindex += 1;
        }
    }


    return GridJdata;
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
function BindProcessType() {

    $('#DDLProcessType').find('option').remove();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BinProcessType",

            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLProcessType').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLProcessType').append($("<option></option>").attr("value", this.Id).text(this.Value));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function FunCheckSession() {

    var Ctrl = parent.document.getElementById('MasterLoginName');
    if (Ctrl === null) {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        return;
    }

    var JQLoginName = parent.document.getElementById('MasterLoginName').value;
    var JUID = parent.document.getElementById('MasterUID').value;
    var JUserProfile = parent.document.getElementById('MasterUserProfile').value;
    var JmFlag = parent.document.getElementById('MastermFlag').value;
    var JPremisesR = parent.document.getElementById('MasterPremisesR').value;
    var JCookieConnection = parent.document.getElementById('MasterCookieConnection').value;
    var JCompanyName = parent.document.getElementById('MasterCompanyName').value;
    var JCompanyID = parent.document.getElementById('MasterCompanyID').value;
    var JCompanyUnit = parent.document.getElementById('MasterCompanyUnit').value;
    var JPrmisesID = parent.document.getElementById('MasterPrmisesID').value;
    var UserGroupPremises = parent.document.getElementById('MasterGroupPremises').value;


    return $.ajax(
        {
            type: "GET",
            url: "/MainMasterPageJS.aspx/CountSession",
            contentType: "application/json; charset=utf-8",
            data: {
                UID: JSON.stringify(JUID), MS_LoginName: JSON.stringify(JQLoginName), UserProfile: JSON.stringify(JUserProfile), mFlag: JSON.stringify(JmFlag)
                , PremisesR: JSON.stringify(JPremisesR), CookieConnection: JSON.stringify(JCookieConnection), CompanyName: JSON.stringify(JCompanyName)
                , CompanyID: JSON.stringify(JCompanyID), CompanyUnit: JSON.stringify(JCompanyUnit), PrmisesID: JSON.stringify(JPrmisesID), UserGroupPremises: JSON.stringify(UserGroupPremises)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                if (response.d == 0) {
                    alert("Session Expired.Please Re-Login ...");
                    //   logOut();
                }
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).responseText;

}

function ChangeSizeEable(CurrRowId, CallPos) {

    var idDetails = jQuery("#GrdSizeBreakup").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];

        var SelectSizeType = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'SelectSizeType');

        if (SelectSizeType == 0) {
            for (var col = 1; col <= 15; col++) {
                if (CurrRowId == RowNo) {
                    $("#TxtSize_Q" + col + "-" + RowNo).attr("disabled", false);
                    $("#drp_Q" + col + "-" + RowNo).attr("disabled", false);
                    $("#txt_QAvg" + col + "-" + RowNo).attr("disabled", false);
                    if (CallPos == 0)
                        $("#txt_QAvg" + col + "-" + RowNo).val('1');
                    $('#RdEnableDisable-' + RowNo).prop('checked', true);
                }
                else {
                    $("#TxtSize_Q" + col + "-" + RowNo).attr("disabled", "disabled");
                    $("#drp_Q" + col + "-" + RowNo).attr("disabled", "disabled");
                    $("#txt_QAvg" + col + "-" + RowNo).attr("disabled", "disabled");
                    if (CallPos == 0)
                        $("#txt_QAvg" + col + "-" + RowNo).val('0');
                    $('#RdEnableDisable-' + RowNo).prop('checked', false);
                }
            }
        }
        else {
            for (var col = 1; col <= 15; col++) {
                $("#TxtSize_Q" + col + "-" + RowNo).attr("disabled", false);
                $("#drp_Q" + col + "-" + RowNo).attr("disabled", false);
                $("#txt_QAvg" + col + "-" + RowNo).attr("disabled", false);
                if (CallPos == 0)
                    $("#txt_QAvg" + col + "-" + RowNo).val('1');
                $('#RdEnableDisable-' + RowNo).prop('checked', true);
            }
            j = idDetails.length;
        }

    }

}