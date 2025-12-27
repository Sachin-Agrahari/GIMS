var URL = "Fabric_Default_New.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var test = new FormData();
var CountFileAppend = 0;

$(document).ready(function () {
    $(document).ajaxStart(function () {
        $("#wait").css("display", "block");
    });
    $(document).ajaxComplete(function () {
        $("#wait").css("display", "none");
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
        var Check = $(this).is(':checked');
        if (Check) {
            $("#SizebreakUp").show();
        } else {
            $("#SizebreakUp").hide();
        }
    })
    $("#ChkFabaccBreakup").change(function () {
        var Check = $(this).is(':checked');
        if (Check) {
            $("#GridBreakup").show();
        } else {
            $("#GridBreakup").hide();
        }
    });

    $("#txtSampleCuttAvg").blur(function () {
        var OldAvg = $("#HOldAvg").val();
        var HUpdateAvg = $("#HUpdateAvg").val();
        var CountReq = $("#HCountReq").val();

        //if (CountReq != "0" && CountReq != "") {
        //    if (parseFloat($("#txtSampleCuttAvg").val()) > parseFloat(OldAvg) && HUpdateAvg == "0") {
        //        alert("Avg Can't increase after Requisition");
        //        $("#txtSampleCuttAvg").val(OldAvg);
        //    }
        //}

    });

    $("#btnRequestRate").click(function () {
        SaveRateRequest();
    });

    $("#DDLFabric").change(function () {
        BindQuality();
    })

    $("#DDLQuality").change(function () {
        BindCuttWidth(0, 0, 0);
        BindGrayWidth(0, 0, 0);
        BindFinWidth(0, 0, 0);
    })

    $("#DDLCUOM").change(function () {
        var DDLCUOM = $(this).find("Option:selected").val();
        BindPUOM(DDLCUOM)
    })

    var Linkurl = "";
    $("#atotalReq").click(function () {
        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
        Linkurl = "/ExportOrder/Report/BOM/Default_MatReq.aspx?Style_Fab_id=" + Style_Fab_Acc_ID + "&MatType=F";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })

    $("#aReqRaised").click(function () {
        var JDDL_Fabric = $("#DDLFabric").find("Option:selected").val();
        var JDDL_Print = "0";//$("#DDLPrint").find("Option:selected").val();
        var JDDL_Color = "0"; //$("#DDLColour").find("Option:selected").val();
        var JDDL_Quality = "0"; //$("#DDLQuality").find("Option:selected").val();

        var DDLPurchaseType = "0";// $("#DDLPurchaseType").find("Option:selected").val();
        var DDLCUOM = "0";// $("#DDLCUOM").find("Option:selected").val();
        var JKeyNumber = $("#lblKeynumber").text();
        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();

        Linkurl = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + JKeyNumber + "&MatId=" + JDDL_Fabric + "&Colorid="
            + JDDL_Color + "&Print=" + JDDL_Print + "&Size=0&Type=F&AccType=0&Quality=" + JDDL_Quality + "&Process=&Import="
            + DDLPurchaseType + "&Units=" + DDLCUOM + "&Style_Fab_ID=" + Style_Fab_Acc_ID + "";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })

    $("#aPoRaised").click(function () {
        var JDDL_Fabric = $("#DDLFabric").find("Option:selected").val();
        var JDDL_Print = "0"; $("#DDLPrint").find("Option:selected").val();
        var JDDL_Color = "0"; $("#DDLColour").find("Option:selected").val();
        var JDDL_Quality = "0"; $("#DDLQuality").find("Option:selected").val();
        var DDLPurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
        var DDLCUOM = "0"; $("#DDLCUOM").find("Option:selected").val();
        var JKeyNumber = $("#lblKeynumber").text();
        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
        Linkurl = "/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + JKeyNumber + "&MatId=" + JDDL_Fabric + "&Colorid=" + JDDL_Color + "&Print="
            + JDDL_Print + "&Quality=" + JDDL_Quality + "&Type=F&Size=0&AccType=0&Process=&Import=" + DDLPurchaseType + "&Style_Fab_ID=" + Style_Fab_Acc_ID + "";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })

    $("#aMaterialRecieved").click(function () {
        var JDDL_Fabric = $("#DDLFabric").find("Option:selected").val();
        var JDDL_Print = $("#DDLPrint").find("Option:selected").val();
        var JDDL_Color = $("#DDLColour").find("Option:selected").val();
        var JDDL_Quality = $("#DDLQuality").find("Option:selected").val();
        var DDLPurchaseType = $("#DDLPurchaseType").find("Option:selected").val();
        var JKeyNumber = $("#lblKeynumber").text();
        var lblBuyer = $("#lblBuyer").text();
        var lblStyle = $("#lblStyle").text();
        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();

        Linkurl = "/ExportOrder/Report/MaterialReceived/Default.Aspx?Style=" + lblStyle + "&Buyer=" + lblBuyer + "&FabID=" + JDDL_Fabric + "&PrintID=" + JDDL_Print + "&ColorID=" + JDDL_Color + "&QualityID=" + JDDL_Quality + "&Process=Process&SF_ID=" + Style_Fab_Acc_ID + "&Key_Number=" + JKeyNumber + "";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })
    $("#LnkProdAvg").click(function () {
        PopupProductionAvg();
    })
    $("#LnkFAvg").click(function () {
        PopupFinalAvg()
    })
    $("#LnkCadMarker").click(function () {
        var JKeyNumber = $("#lblKeynumber").text();
        Linkurl = "/ExportOrder/Entry/CAD/CAD_Marker.aspx?Key_Number=" + JKeyNumber + "";
        window.open(Linkurl, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    })
    $("#AddNew").click(function () {
        $('#btnCopyRow').hide();

        $("#HStyle_Fab_Acc_ID").val(0);
        $("#BtnAdd").val('Add');
        $("#btnDelete").hide();
        $("#FabricDetailTable").show();
        $("#HCurrentRowId").val(0);
        $("#HCurrentFabricRowId").val(0);
        $("#HGridrowId").val(0);


        ResetControl();

        var MatType = $("#HMatType").val();
        GridSizeBreakup(0, MatType, 1);
        BreakUp();

        $("#SizebreakUp").hide();
        $("#GridBreakup").hide();
        DissableEnable(1);

    })
    $("#Aboth").click(function () {
        var JKeyNumber = $("#lblKeynumber").text();
        Linkurl = "/ExportOrder/Report/BOM/Default.aspx?Type=B&key_number=" + JKeyNumber + "";
        window.open(Linkurl, '_blank', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        $('.dropdown-content').hide();
    })
    $("#AFabric").click(function () {
        var JKeyNumber = $("#lblKeynumber").text();
        Linkurl = "/ExportOrder/Report/BOM/Default.aspx?Type=F&key_number=" + JKeyNumber + "";
        window.open(Linkurl, '_blank', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        $('.dropdown-content').hide();
    })
    $("#AAccessory").click(function () {
        var JKeyNumber = $("#lblKeynumber").text();
        Linkurl = "/ExportOrder/Report/BOM/Default.aspx?Type=A&key_number=" + JKeyNumber + "";
        window.open(Linkurl, '_blank', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        $('.dropdown-content').hide();
    })

    $("#BtnAdd").click(function () {

        if (Validatesave() == false)
            return;
        if (ValidateDuplicateRecord() == false)
            return;

        $("#BtnAdd").css('background', '#008CBA');

        if ($("#BtnAdd").val() == 'Add') {

            var AllGriddata = GetGridValue();
            var AllControldata = GetContrlJsonValue();
            AllGriddata = AllGriddata.concat(AllControldata);
        }

        if ($("#BtnAdd").val() == 'Update') {

            var CountReq = $("#HCountReq").val();
            var OldAvg = $("#HOldAvg").val();
            var ROWID = $("#HCurrentFabricRowId").val();
            var Avg = $("#txtSampleCuttAvg").val();

            if (CountReq > 0 && OldAvg < Avg) {
                let text = `Avg. Changed ${OldAvg} To ${Avg} , Merchant approval required for avg increase.`;
                var ret = confirm(text);
                if (ret == true) {
                    $("#txtSampleCuttAvg").val(OldAvg);
                    SaveAvgUpdateRequest(ROWID, OldAvg, Avg);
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
        jQuery("#GridFabric").jqGrid("clearGridData");
        for (var i = 0; i <= AllGriddata.length; i++) {
            jQuery("#GridFabric").jqGrid('addRowData', i + IdI, AllGriddata[i]);
            var idDetails = jQuery("#GridFabric").getDataIDs();
            var RowColor = $('#GridFabric').jqGrid('getCell', IdI, 'RowColor');
            if (RowColor == 2)
                $('#GridFabric').find('#' + IdI).css('text-decoration', 'line-through').css('color', 'red');
        }
        alert('Task has been completed successfully !');
        $("#HLoseFlag").val(1);


        $("#HCurrentRowId").val(0);
        $("#HCurrentFabricRowId").val(0);
        $("#HGridrowId").val(0);
        ResetControl();

    });

    $("#btnDelete").click(function () {
        var Gridrowids = $("#HGridrowId").val();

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
                    if (Deltext == 'Undo') {
                        $("#GridFabric").jqGrid('setCell', Gridrowids, 'RowColor', 1);
                        $('#GridFabric').find('#' + Gridrowids).css('text-decoration', 'none').css('color', 'black');
                        $("#btnDelete").val('Delete');
                        $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                    }
                    else {
                        $("#GridFabric").jqGrid('setCell', Gridrowids, 'RowColor', 2);
                        $('#GridFabric').find('#' + Gridrowids).css('text-decoration', 'line-through').css('color', 'red');
                        $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                        $("#HLoseFlag").val(1);
                        $("#btnDelete").val('Undo');
                    }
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

    $("#TxtColour").bind("keyup click", function (e) {
        BinColour($(this).val(), '');
        ExpandDropdown("#DDLColour", "#TxtColour");
    });
    $("#TxtPrint").bind("keyup click", function (e) {
        BinPrint($(this).val(), '');
        ExpandDropdown("#DDLPrint", "#TxtPrint");
    });
    $("#DDLPrint").change(function () {
        $("#TxtPrint").val($(this).find('option:selected').text());
    });
    $("#DDLColour").change(function () {
        $("#TxtColour").val($(this).find('option:selected').text());
    });
    $("#DDLSizeName").change(function () {
        var Style_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
        var MatType = $("#HMatType").val();
        GridSizeBreakup(Style_Fab_Acc_ID, MatType, $(this).find('option:selected').val())
    });
    $("#DDLProcessType").change(function () {
        var DDLProcessType = $(this).find("Option:selected").val();

        if (DDLProcessType == 2)
            $('#SpnProcess').show();
        else
            $('#SpnProcess').hide();
    });

    $('#_BtnExport').click(function () {
        $("#gbox_GrdImportableItem").hide();

        $("#HAllSelKey_Number").val('');
        $('#HAllSelStyle_refId').val('');
        $('#HAllSelStyle_FabAccId').val('');

        $("#BtnShowBom").hide();
        $("#BtnExport").val('Export');
        GetAllSelectedItem();

        var Style_refId = $('#HAllSelStyle_refId').val();
        var FabAccId = $('#HAllSelStyle_FabAccId').val();
        if (Style_refId == '' || FabAccId == '') {
            alert('Please Select Item to Export !')
            return;
        }

        $("#_txtStyle").val('-Select-');
        $("#ChkStyleSelAll").prop('checked', false);
        $("#_txtKey_Number").val('-Select-');
        $("#ChkKeyNumberSelAll").prop('checked', false);
        $("#_txtBuyer").val('-Select-');
        $("#ChkBuyerSelAll").prop('checked', false);
        jQuery("#GrdImportableItem").jqGrid("clearGridData");

        BindExportBuyer();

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
        var FabId = "";
        var PrintId = "";
        var ColourId = "";
        var QualityId = "";

        if ($(this).val() == 'Export') {
            GetAllSelectedItem();
            var Style_refId = $('#HAllSelStyle_refId').val();
            var FabAccId = $('#HAllSelStyle_FabAccId').val();
            if (Style_refId == '' || FabAccId == '') {
                alert('Please Select Item to Export !')
                return;
            }

            FabId = "0";
            PrintId = "0";
            ColourId = "0";
            QualityId = "0";

            ExportBOMData(1, FabId, PrintId, ColourId, QualityId);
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
                        if (AllControldata == false)
                            return;

                        AllGriddata = AllGriddata.concat(AllControldata);
                        var IdI = 1;
                        jQuery("#GridFabric").jqGrid("clearGridData");
                        for (var i = 0; i <= AllGriddata.length; i++) {
                            jQuery("#GridFabric").jqGrid('addRowData', i + IdI, AllGriddata[i]);
                            var idDetails = jQuery("#GridFabric").getDataIDs();
                            var RowColor = $('#GridFabric').jqGrid('getCell', IdI, 'RowColor');
                            if (RowColor == 2)
                                $('#GridFabric').find('#' + IdI).css('text-decoration', 'line-through').css('color', 'red');
                        }



                    },
                    "Cancel": function () {
                        $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");




            //ExportBOMData(0, FabId, PrintId, ColourId, QualityId);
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
        $("#DDL_Buyer").slideDown();
        $("#_txtStyle").val('-Select-');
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
        $("#_txtKey_Number").val('-Select-')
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
        // $("#DDL_Key_Number").slideToggle();
        setTimeout(function () {
            BindExportKeyNo();
        }, 500);
    });
    /////@@@@@@

    $("#_BtnImport").click(function () {

        $("#gbox_GrdImportableItem").show();
        jQuery("#GrdImportableItem").jqGrid("clearGridData");

        $("#BtnShowBom").show();

        $("#HAllSelKey_Number").val('');
        $('#HAllSelStyle_refId').val('');
        $('#HAllSelStyle_FabAccId').val('');
        $("#_txtStyle").val('-Select-');
        $("#ChkStyleSelAll").prop('checked', false);
        $("#_txtKey_Number").val('-Select-');
        $("#ChkKeyNumberSelAll").prop('checked', false);
        $("#_txtBuyer").val('-Select-');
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
    $('#btnCopyRow').click(function () {
        $("#HStyle_Fab_Acc_ID").val(0);
        $("#HCurrentRowId").val(0);
        $("#HCurrentFabricRowId").val(0);
        $("#HGridrowId").val(0);
        $("#BtnAdd").val('Add');
        $("#BtnAdd").css('background', 'red');
        $("#btnDelete").hide();
        DissableEnable(1);
    });

    $('#LnkProcessList').click(function () {
        var JStyle_Fab_Acc_ID = $("#HStyle_Fab_Acc_ID").val();
        OpenProcessList(JStyle_Fab_Acc_ID);
    });



});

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


function SaveRateRequest() {
    CheckSession();

    var Key_Number = $("#lblKeynumber").text();
    var CompCode = $("#HCompCode").val();
    var MatType = $("#HMatType").val();
    var CUserName = $("#HCUserName").val();
    var UserName = $("#HUserName").val();
    var CompName = $("#HCompName").val();
    var StyleId = $("#HStyleId").text();

    var MatID = $("#DDLFabric").find("Option:selected").val();
    var Quality = $("#DDLQuality").find("Option:selected").val();
    var Print = $("#DDLPrint").find("Option:selected").val();
    var Colour = $("#DDLColour").find("Option:selected").val();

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
                , MatID: JSON.stringify(MatID), Quality: JSON.stringify(Quality), Print: JSON.stringify(Print), Colour: JSON.stringify(Colour)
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

function OnLoadJquery(KeyNumber, FinId, CompCode, MatType, CUserName, UserName, CompName, BuyerId, StyleId, ImportPer, ExportPer, SamePremises, RepType, updateAvg) {
    $("#HUpdateAvg").val(updateAvg);
    $("#HImportPer").val(ImportPer);
    $("#HExportPer").val(ExportPer);

    $("#HSamePremises").val(SamePremises);
    $("#HReportType").val(RepType);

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

    CheckSession();

    //    var Check = CheckSession();
    // var number = Check.replace(/[^0-9]/g, '')
    // if (number == 0)
    //    return;

    BuyerOrderHeader();
    BindFabricBom();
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
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindFabricBom() {

    var JKeyNumber = $("#lblKeynumber").text();
    var JCompCode = $("#HCompCode").val();
    var JMat_type = $("#HMatType").val();
    var ExportPer = $("#HExportPer").val();
    var importCheckHide = true;

    if (ExportPer == 1) {
        importCheckHide = false;
    }

    $('#GridFabric').jqGrid('GridUnload')
    $("#GridFabric").jqGrid({
        url: URL + "/BindGRidBOM",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_number: JKeyNumber, Compcode: JCompCode, Mat_Type: JMat_type },
        colNames: ['<input type="checkbox" id="ChkSelectAll" onclick="checkBox(event,this)"> ', 'Fabric', 'Print', 'Colour', 'Quality', 'Cut', 'Grey', 'Fabric</br>Type', 'Sample</br>Avg'
            , 'Process</br>Type', 'Process'
            , 'Cons.', 'Purchase', '	Purchase</br>Type', 'Required For', 'RIHDaysType /Days', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', 'PI Attach', '', '', '', '', '', '', '', '', 'TexturedType', 'b_mrk_wst'],
        colModel: [

            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelect, hidden: importCheckHide },
            { name: 'fabric', index: 'fabric', align: 'Left', width: 70 },
            { name: 'print', index: 'print', align: 'Left', width: 70 },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 70 },
            { name: 'quality', index: 'quality', align: 'Left', width: 60 },
            { name: 'width', index: 'width', align: 'right', width: 20 },
            { name: 'greyWidth', index: 'greyWidth', align: 'right', width: 20 },
            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 30 },
            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 30 },
            { name: 'fabric_processed', index: 'fabric_processed', align: 'Left', width: 40 },
            { name: 'ProcessVal', index: 'ProcessVal', align: 'Left', width: 40 },
            { name: 'ConsumptionUnit', index: 'ConsumptionUnit', align: 'Left', width: 25 },
            { name: 'Punitval', index: 'Punitval', align: 'Left', width: 25 },
            { name: 'Purchase_Type', index: 'purchase_type', align: 'Left', width: 35 },
            { name: 'required_FOR', index: 'required_FOR', align: 'Left', width: 50 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, formatter: RIHDaysType, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'Style_Fab_Acc_ID', index: 'Style_Fab_Acc_ID', hidden: true },
            { name: 'Style_Ref_id', index: 'Style_Ref_id', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColorID', index: 'ColorID', hidden: true },
            { name: 'QualityID', index: 'QualityID', hidden: true },
            { name: 'Punit', index: 'Punit', hidden: true },
            { name: 'purchase_typeID', index: 'purchase_typeID', hidden: true },
            { name: 'Authorised_ByID', index: 'Authorised_ByID', hidden: true },
            { name: 'Fab_Remark', index: 'Fab_Remark', hidden: true },
            { name: 'approval_date', index: 'approval_date', hidden: true, formatter: 'date', },
            { name: 'PCD', index: 'PCD', hidden: true },
            { name: 'Value', index: 'Value', hidden: true },
            { name: 'Rate', index: 'Rate', hidden: true },
            { name: 'Final_Avg', index: 'Final_Avg', hidden: true },
            { name: 'approval_req', index: 'approval_req', hidden: true },
            { name: 'Iunit', index: 'Iunit', hidden: true },
            { name: 'RowColor', index: 'RowColor', hidden: true },
            { name: 'Row', index: 'Row', hidden: true },
            { name: 'ROWID', index: 'ROWID', hidden: true },
            { name: 'revised_cutting_avg', index: 'revised_cutting_avg', hidden: true },
            { name: 'consumption_on', index: 'consumption_on', hidden: true },
            { name: 'consumption', index: 'consumption', hidden: true },
            { name: 'ProcessSTYLENO', index: 'ProcessSTYLENO', hidden: true },
            { name: 'Fab_ProcessedSTYLENO', index: 'Fab_ProcessedSTYLENO', hidden: true },
            { name: 'process', index: 'process', hidden: true },
            { name: 'Fab_Processed', index: 'Fab_Processed', hidden: true },

            { name: 'FabricDays', index: 'FabricDays', hidden: true },
            { name: 'Size_Break', index: 'Size_Break', hidden: true },
            { name: 'sample_avg', index: 'sample_avg', hidden: true },
            { name: 'printreq', index: 'printreq', hidden: true },
            { name: 'colReq', index: 'colReq', hidden: true },
            { name: 'Edpbreakup1', index: 'Edpbreakup1', hidden: true },
            { name: 'required_FOR', index: 'required_FOR', hidden: true },
            { name: 'AllSizeData', index: 'AllSizeData', hidden: true },
            { name: 'AllColorBreakup', index: 'AllColorBreakup', hidden: true },
            { name: 'AllPrintBreakup', index: 'AllSizeData', hidden: true },
            { name: 'AllCountryBreakup', index: 'AllPrintBreakup', hidden: true },
            { name: 'AllPONOBreakup', index: 'AllPONOBreakup', hidden: true },
            { name: 'AllItemBreakup', index: 'AllItemBreakup', hidden: true },
            { name: 'AllEDPNOBreakup', index: 'AllEDPNOBreakup', hidden: true },
            { name: 'AllStyleBreakup', index: 'AllStyleBreakup', hidden: true },
            { name: 'CountReq', index: 'CountReq', hidden: true },
            { name: 'KeyStatus', index: 'KeyStatus', hidden: true },
            { name: 'SamePremises', index: 'SamePremises', hidden: true },
            { name: 'PIStyle_Fab_ID', index: 'PIStyle_Fab_ID', hidden: true },
            { name: 'PI', index: 'PI', align: 'center', width: 70, formatter: LinkToUploadPI },
            { name: 'CountPO', index: 'CountPO', hidden: true },
            { name: 'Rate', index: 'Rate', hidden: true },
            { name: 'Update', index: 'Update', hidden: true },
            { name: 'FFin_Width', index: 'FFin_Width', hidden: true },
            { name: 'GSM_Start', index: 'GSM_Start', hidden: true },
            { name: 'GSM_End', index: 'GSM_End', hidden: true },
            { name: 'FabricContent', index: 'FabricContent', hidden: true },
            { name: 'Lab_Test', index: 'Lab_Test', hidden: true },
            { name: 'TexturedType', index: 'TexturedType', hidden: true },
            { name: 'b_mrk_wst', index: 'b_mrk_wst', hidden: true },

        ],
        //pager: '#GridFabricPagging',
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
        beforeSelectRow: function (rowid, e) {
            var $self = $(this),
                iCol = $.jgrid.getCellIndex($(e.target).closest("td")[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            if (cm[iCol].name === "PI" || cm[iCol].name === "Select") {
                return false;
            }

            return true;
        },
        onSelectRow: function (ids, e) {
            CheckSession();

            //var Check = CheckSession();
            //var number = Check.replace(/[^0-9]/g, '')
            //if (number == 0)
            //  return;

            $('#btnCopyRow').show();

            $("#BtnAdd").val('Update');
            $("#btnDelete").show();
            $("#HGridrowId").val(ids);
            $("#HCurrentRowId").val($('#GridFabric').jqGrid('getCell', ids, 'Row'));

            $("#FabricDetailTable").show();
            $("#HStyle_Fab_Acc_ID").val('');
            var Style_Fab_Acc_ID = $('#GridFabric').jqGrid('getCell', ids, 'Style_Fab_Acc_ID');
            var CountReq = $('#GridFabric').jqGrid('getCell', ids, 'CountReq');
            var CountPO = $('#GridFabric').jqGrid('getCell', ids, 'CountPO');
            var KeyStatus = $('#GridFabric').jqGrid('getCell', ids, 'KeyStatus');
            var SamePremises = $('#GridFabric').jqGrid('getCell', ids, 'SamePremises');

            SamePremises = $("#HSamePremises").val();
            var RepType = $("#HReportType").val();

            $("#HStyle_Fab_Acc_ID").val(Style_Fab_Acc_ID);
            $("#HStyle_ref_ID").val('');
            var Style_Ref_id = $('#GridFabric').jqGrid('getCell', ids, 'Style_Ref_id');
            $("#HStyle_ref_ID").val(Style_Ref_id);

            var MatType = $("#HMatType").val();

            var Size_Break = $('#GridFabric').jqGrid('getCell', ids, 'Size_Break');

            if (Size_Break == "1" || Size_Break == 'true') {
                $("#SizebreakUp").show();
                $("#ChkSizeBreakup").prop("checked", 'true');
            }
            else {
                $("#SizebreakUp").hide();
                $("#ChkSizeBreakup").prop("checked", false);
            }
            var Edpbreakup1 = $('#GridFabric').jqGrid('getCell', ids, 'Edpbreakup1');
            if (Edpbreakup1 == "1" || Edpbreakup1 == 'true') {
                $("#GridBreakup").show();
                $("#ChkFabaccBreakup").prop("checked", true);
            }
            else {
                $("#GridBreakup").hide();
                $("#ChkFabaccBreakup").prop("checked", false);
            }

            SelectedDropdownList(ids);

            var disStatus = 0;
            if (CountReq > 0 || KeyStatus == 1 || SamePremises == 0 || RepType == "1") {
                DissableEnable(0);
                disStatus = 1;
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
                $("#txtSampleCuttAvg").removeAttr("disabled");

                $("#DDLFabricType").removeAttr("disabled");

                $("#DDLReqFor").removeAttr("disabled");

                $("#DDLRIHType").removeAttr("disabled");
                $("#txtRIHDays").removeAttr("disabled");

                if (CountPO <= 0) {
                    $("#DDLWidth").removeAttr("disabled");
                }
                $("#DDLFFin_Width").removeAttr("disabled");
                $("#txtGSM_Start").removeAttr("disabled");
                $("#txtGSM_End").removeAttr("disabled");
                $("#txtFabricContent").removeAttr("disabled");
                $("#DDLLab_Test").removeAttr("disabled");
                $("#DDLTexturedType").removeAttr("disabled");
                $("#txtb_mrk_wst").removeAttr("disabled");
            }

            BreakUp();
            //  BindSelectedBreakup(Style_Fab_Acc_ID);

            var AllColourBreak = $("#GridFabric").jqGrid('getCell', ids, 'AllColorBreakup');
            var AllPrintBreakup = $("#GridFabric").jqGrid('getCell', ids, 'AllPrintBreakup');
            var AllCountryBreakup = $("#GridFabric").jqGrid('getCell', ids, 'AllCountryBreakup');
            var AllPONOBreakup = $("#GridFabric").jqGrid('getCell', ids, 'AllPONOBreakup');
            var AllItemBreakup = $("#GridFabric").jqGrid('getCell', ids, 'AllItemBreakup');
            var AllEDPNOBreakup = $("#GridFabric").jqGrid('getCell', ids, 'AllEDPNOBreakup');
            var AllStyleBreakup = $("#GridFabric").jqGrid('getCell', ids, 'AllStyleBreakup');


            if (AllColourBreak != '' || AllPrintBreakup != '' || AllCountryBreakup != '' || AllPONOBreakup != '' || AllItemBreakup != ''
                || AllEDPNOBreakup != '' || AllStyleBreakup != '')
                EditAllBreakUp(ids, AllColourBreak, AllPrintBreakup, AllCountryBreakup, AllPONOBreakup, AllItemBreakup, AllEDPNOBreakup, AllStyleBreakup, disStatus);



        },
        gridComplete: function () {
            var rows = $("#GridFabric").getDataIDs();
            if (rows.length >= 1) {
                var Style_Fab_Acc_ID = $('#GridFabric').jqGrid('getCell', 1, 'Style_Fab_Acc_ID');
                var CountReq = $('#GridFabric').jqGrid('getCell', 1, 'CountReq');
                var KeyStatus = $('#GridFabric').jqGrid('getCell', 1, 'KeyStatus');
                var SamePremises = $('#GridFabric').jqGrid('getCell', 1, 'SamePremises');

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

            var rows = $("#GridFabric").getDataIDs();
            for (var i = 0; i < rows.length; i++) {

                var RowColor = $("#GridFabric").getCell(rows[i], "RowColor");
                if (RowColor == "2") {
                    $('#GridFabric').find('#' + rows[i]).css('text-decoration', 'line-through').css('color', 'red');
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

    $("#GridFabric").jqGrid("setGroupHeaders", {
        useColSpanStyle: true,
        groupHeaders: [
            {
                startColumnName: "width", numberOfColumns: 2, align: 'center', titleText: 'Width'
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
function GridSizeBreakup(Style_Fab_Acc_ID, JMat_type, SizeId) {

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
        colNames: ['',
            'Size<br>Avg.', 'Size<br>Avg.', 'Size<br>Avg.',
            'Size<br>Avg.', 'Size<br>Avg.', 'Size<br>Avg.',
            'Size<br>Avg.', 'Size<br>Avg.', 'Size<br>Avg.',
            'Size<br>Avg.', 'Size<br>Avg.', 'Size<br>Avg.',
            'Size<br>Avg.', 'Size<br>Avg.', 'Size<br>Avg.',
            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''

        ],
        colModel: [
            { name: 'TypeNAmeStyle', index: 'TypeNAmeStyle', align: 'Left', width: 95, formatter: TypeStyle },
            { name: 'OrderSize1', index: 'OrderSize1', align: 'Left', width: 42, formatter: ORderSize1 },
            { name: 'OrderSize2', index: 'OrderSize2', align: 'Left', width: 42, formatter: ORderSize2 },
            { name: 'OrderSize3', index: 'OrderSize3', align: 'Left', width: 42, formatter: ORderSize3 },
            { name: 'OrderSize4', index: 'OrderSize4', align: 'Left', width: 42, formatter: ORderSize4 },
            { name: 'OrderSize5', index: 'OrderSize5', align: 'Left', width: 42, formatter: ORderSize5 },
            { name: 'OrderSize6', index: 'OrderSize6', align: 'Left', width: 42, formatter: ORderSize6 },
            { name: 'OrderSize7', index: 'OrderSize7', align: 'Left', width: 42, formatter: ORderSize7 },
            { name: 'OrderSize8', index: 'OrderSize8', align: 'Left', width: 42, formatter: ORderSize8 },
            { name: 'OrderSize9', index: 'OrderSize9', align: 'Left', width: 42, formatter: ORderSize9 },
            { name: 'OrderSize10', index: 'OrderSize10', align: 'Left', width: 42, formatter: ORderSize10 },
            { name: 'OrderSize11', index: 'OrderSize11', align: 'Left', width: 42, formatter: ORderSize11 },
            { name: 'OrderSize12', index: 'OrderSize12', align: 'Left', width: 42, formatter: ORderSize12 },
            { name: 'OrderSize13', index: 'OrderSize13', align: 'Left', width: 42, formatter: ORderSize13 },
            { name: 'OrderSize14', index: 'OrderSize14', align: 'Left', width: 42, formatter: ORderSize14 },
            { name: 'OrderSize15', index: 'OrderSize15', align: 'Left', width: 42, formatter: ORderSize15 },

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

            { name: 'Row', index: 'Row', hidden: true },
            { name: 'Size_Type', index: 'Size_Type', hidden: true },
            { name: 'Style_Fab_Acc_ID', index: 'Style_Fab_Acc_ID', hidden: true },
            { name: 'CompCode', index: 'CompCode', hidden: true },
            { name: 'Type', index: 'Type', hidden: true },
            { name: 'StyleId', index: 'StyleId', hidden: true },
            { name: 'TypeNAme', index: 'TypeNAme', align: 'Left', width: 95, hidden: true },
            { name: 'StyleNo', index: 'StyleNo', align: 'Left', width: 95, hidden: true },

        ],
        //pager: '#GridSizeBreakupPagging',
        height: 'auto',
        width: 'auto',
        // rowNum: 20,
        //  rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        cmTemplate: { sortable: false },
        gridComplete: function () {
            HideSizeBreakup();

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
function TypeStyle(cellvalue, options, rowObject) {
    return '<label id="lblStyle-' + options.rowId + '" class="Style">' + rowObject.StyleNo + '</label><br/> <label id="lblType-' + options.rowId + '" class="TypeName">' + rowObject.TypeNAme + '</label> ';
}
function ORderSize1(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-1-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg1
        + '" class="GFabtxt" id="txtORderSize-1-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize2(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-2-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg2
        + '" class="GFabtxt" id="txtORderSize-2-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize3(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-3-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg3
        + '" class="GFabtxt" id="txtORderSize-3-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize4(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-4-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg4
        + '" class="GFabtxt" id="txtORderSize-4-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize5(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-5-' + options.rowId + '" class="SizeName">' + cellvalue + '</label><br/>  <input type="text" value="' + rowObject.MatAvg5
        + '"class="GFabtxt" id="txtORderSize-5-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize6(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-6-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg6
        + '" class="GFabtxt" id="txtORderSize-6-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize7(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-7-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg7
        + '" class="GFabtxt" id="txtORderSize-7-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize8(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-8-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg8
        + '" class="GFabtxt" id="txtORderSize-8-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize9(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-9-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg9
        + '" class="GFabtxt" id="txtORderSize-9-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize10(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-10-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg10
        + '" class="GFabtxt" id="txtORderSize-10-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize11(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-11-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg11
        + '" class="GFabtxt" id="txtORderSize-11-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize12(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-12-' + options.rowId + '" class="SizeName">' + cellvalue + '</label><br/>  <input type="text" value="' + rowObject.MatAvg12
        + '" class="GFabtxt" id="txtORderSize-12-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize13(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-13-' + options.rowId + '" class="SizeName">' + cellvalue + '</label> <br/> <input type="text" value="' + rowObject.MatAvg13
        + '" class="GFabtxt" id="txtORderSize-13-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize14(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-14-' + options.rowId + '" class="SizeName">' + cellvalue + '</label><br/>  <input type="text" value="' + rowObject.MatAvg14
        + '" class="GFabtxt" id="txtORderSize-14-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function ORderSize15(cellvalue, options, rowObject) {

    return '<label id="lblORderSize-15-' + options.rowId + '" class="SizeName">' + cellvalue + '</label><br/>  <input type="text" value="' + rowObject.MatAvg15
        + '" class="GFabtxt" id="txtORderSize-15-' + options.rowId + '"  onkeypress="return restrictInput(this, event, integerOnly);"/>';
}
function HideSizeBreakup() {

    var idDetails = jQuery("#GrdSizeBreakup").getDataIDs();

    var col = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var rowId = j + 1;
        var OrderSize1 = $('#lblORderSize-1-' + rowId + '').text();
        if (OrderSize1 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize1")
        }
        else {
            if (col < 1)
                col = 1;
            if ($('#txtORderSize-1-' + rowId).val() == '0')
                $('#txtORderSize-1-' + rowId).val('1');
        }

        var OrderSize2 = $('#lblORderSize-2-' + rowId + '').text();
        if (OrderSize2 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize2")
        }
        else {
            if (col < 2)
                col = 2;
            if ($('#txtORderSize-2-' + rowId).val() == '0')
                $('#txtORderSize-2-' + rowId).val('1');
        }

        var OrderSize3 = $('#lblORderSize-3-' + rowId + '').text();
        if (OrderSize3 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize3")
        }
        else {
            if (col < 3)
                col = 3;
            if ($('#txtORderSize-3-' + rowId).val() == '0')
                $('#txtORderSize-3-' + rowId).val('1');
        }

        var OrderSize4 = $('#lblORderSize-4-' + rowId + '').text();
        if (OrderSize4 == "") {
            //$("#GrdSizeBreakup").hideCol("OrderSize4")
        }
        else {
            if (col < 4)
                col = 4;
            if ($('#txtORderSize-4-' + rowId).val() == '0')
                $('#txtORderSize-4-' + rowId).val('1');
        }

        var OrderSize5 = $('#lblORderSize-5-' + rowId + '').text();
        if (OrderSize5 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize5")
        }
        else {
            if (col < 5)
                col = 5;
            if ($('#txtORderSize-5-' + rowId).val() == '0')
                $('#txtORderSize-5-' + rowId).val('1');
        }

        var OrderSize6 = $('#lblORderSize-6-' + rowId + '').text();
        if (OrderSize6 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize6")
        }
        else {
            if (col < 6)
                col = 6;
            if ($('#txtORderSize-6-' + rowId).val() == '0')
                $('#txtORderSize-6-' + rowId).val('1');
        }

        var OrderSize7 = $('#lblORderSize-7-' + rowId + '').text();
        if (OrderSize7 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize7")
        }
        else {
            if (col < 7)
                col = 7;
            if ($('#txtORderSize-7-' + rowId).val() == '0')
                $('#txtORderSize-7-' + rowId).val('1');
        }

        var OrderSize8 = $('#lblORderSize-8-' + rowId + '').text();
        if (OrderSize8 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize8")
        }
        else {
            if (col < 8)
                col = 8;
            if ($('#txtORderSize-8-' + rowId).val() == '0')
                $('#txtORderSize-8-' + rowId).val('1');
        }

        var OrderSize9 = $('#lblORderSize-9-' + rowId + '').text();
        if (OrderSize9 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize9")
        }
        else {
            if (col < 9)
                col = 9;
            if ($('#txtORderSize-9-' + rowId).val() == '0')
                $('#txtORderSize-9-' + rowId).val('1');
        }

        var OrderSize10 = $('#lblORderSize-10-' + rowId + '').text();
        if (OrderSize10 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize10")
        }
        else {
            if (col < 10)
                col = 10;
            if ($('#txtORderSize-10-' + rowId).val() == '0')
                $('#txtORderSize-10-' + rowId).val('1');
        }

        var OrderSize11 = $('#lblORderSize-11-' + rowId + '').text();
        if (OrderSize11 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize11")
        }
        else {
            if (col < 11)
                col = 11;
            if ($('#txtORderSize-11-' + rowId).val() == '0')
                $('#txtORderSize-11-' + rowId).val('1');
        }

        var OrderSize12 = $('#lblORderSize-12-' + rowId + '').text();
        if (OrderSize12 == "") {
            //$("#GrdSizeBreakup").hideCol("OrderSize12")
        }
        else {
            if (col < 12)
                col = 12;
            if ($('#txtORderSize-12-' + rowId).val() == '0')
                $('#txtORderSize-12-' + rowId).val('1');
        }

        var OrderSize13 = $('#lblORderSize-13-' + rowId + '').text();
        if (OrderSize13 == "") {
            //   $("#GrdSizeBreakup").hideCol("OrderSize13")
        }
        else {
            if (col < 13)
                col = 13;
            if ($('#txtORderSize-13-' + rowId).val() == '0')
                $('#txtORderSize-13-' + rowId).val('1');
        }

        var OrderSize14 = $('#lblORderSize-14-' + rowId + '').text();
        if (OrderSize14 == "") {
            // $("#GrdSizeBreakup").hideCol("OrderSize14")
        }
        else {
            if (col < 14)
                col = 14;
            if ($('#txtORderSize-14-' + rowId).val() == '0')
                $('#txtORderSize-14-' + rowId).val('1');
        }

        var OrderSize15 = $('#lblORderSize-15-' + rowId + '').text();
        if (OrderSize15 == "") {
            //  $("#GrdSizeBreakup").hideCol("OrderSize15")
        }
        else {
            if (col < 15)
                col = 15;
            if ($('#txtORderSize-15-' + rowId).val() == '0')
                $('#txtORderSize-15-' + rowId).val('1');
        }
    }

    for (var j = ++col; j <= 15; j++) {
        $("#GrdSizeBreakup").hideCol("OrderSize" + j);
    }
}
//Fabric Detail 
function SelectedDropdownList(rowId) {

    var FabricID = $('#GridFabric').jqGrid('getCell', rowId, 'FabricID');
    $("#DDLFabric").val(FabricID).attr('selected', 'selected');
    BindQuality()
    var QualityID = $('#GridFabric').jqGrid('getCell', rowId, 'QualityID');
    $("#DDLQuality").val(QualityID).attr('selected', 'selected');

    var width = $('#GridFabric').jqGrid('getCell', rowId, 'width');
    var greyWidth = $('#GridFabric').jqGrid('getCell', rowId, 'greyWidth');
    var FFin_Width = $('#GridFabric').jqGrid('getCell', rowId, 'FFin_Width');

    BindCuttWidth(width, FabricID, QualityID);
    BindGrayWidth(greyWidth, FabricID, QualityID);
    BindFinWidth(FFin_Width, FabricID, QualityID);

    var ColorID = $('#GridFabric').jqGrid('getCell', rowId, 'ColorID');

    var Colour = $('#GridFabric').jqGrid('getCell', rowId, 'Colour');
    BinColour(Colour, ColorID);
    //  $("#DDLColour").val(ColorID).attr('selected', 'selected');
    if (Colour != '')
        $("#TxtColour").val(Colour);
    else
        $("#TxtColour").val('-Select-');

    var PrintID = $('#GridFabric').jqGrid('getCell', rowId, 'PrintID');
    var print = $('#GridFabric').jqGrid('getCell', rowId, 'print');
    BinPrint(print, PrintID);

    if (print != '')
        $("#TxtPrint").val(print);
    else
        $("#TxtPrint").val('-Select-');
    var Iunit = $('#GridFabric').jqGrid('getCell', rowId, 'Iunit');
    $("#DDLCUOM").val(Iunit).attr('selected', 'selected');
    var DDLCUOM = $("#DDLCUOM").find("Option:selected").val();
    BindPUOM(DDLCUOM)
    var Punit = $('#GridFabric').jqGrid('getCell', rowId, 'Punit');
    $("#DDLPUOM").val(Punit).attr('selected', 'selected');
    var Punitval = $('#GridFabric').jqGrid('getCell', rowId, 'fabric_type');

    $('#DDLFabricType option').map(function () {
        if ($(this).text() == Punitval) return this;
    }).attr('selected', 'selected');

    var purchase_typeID = $('#GridFabric').jqGrid('getCell', rowId, 'purchase_typeID');
    $("#DDLPurchaseType").val(purchase_typeID).attr('selected', 'selected');
    var process = ($('#GridFabric').jqGrid('getCell', rowId, 'ProcessVal') == '' ? '-Select-' : $('#GridFabric').jqGrid('getCell', rowId, 'ProcessVal'));

    $('#DDLProcess option').map(function () {
        if ($(this).text() == process) return this;
    }).attr('selected', 'selected');

    //$("#DDLProcess").val(process).attr('selected', 'selected');

    var sample_avg = $('#GridFabric').jqGrid('getCell', rowId, 'sample_avg');
    $("#txt_SampleAvg").val(sample_avg);

    var FabricDays = $('#GridFabric').jqGrid('getCell', rowId, 'FabricDays');
    $("#txtRIHDays").val(FabricDays);

    var Final_Avg = $('#GridFabric').jqGrid('getCell', rowId, 'Final_Avg');
    $("#FinalAvg").val(Final_Avg);

    var Fab_Remark = $('#GridFabric').jqGrid('getCell', rowId, 'Fab_Remark');
    $("#txtremark").val(Fab_Remark);

    var cutting_avg = $('#GridFabric').jqGrid('getCell', rowId, 'cutting_avg');
    $("#txtSampleCuttAvg").val(cutting_avg);

    var CountReq = $('#GridFabric').jqGrid('getCell', rowId, 'CountReq');
    $("#HCountReq").val(CountReq);

    var HPIStyle_Fab_ID = $('#GridFabric').jqGrid('getCell', rowId, 'PIStyle_Fab_ID');
    $("#HPIStyle_Fab_ID").val(HPIStyle_Fab_ID);

    $("#HOldAvg").val(cutting_avg);


    //  $("#txtProdAvgAfterPP").val(cutting_avg);
    var Rate = $('#GridFabric').jqGrid('getCell', rowId, 'Rate');
    $("#TxtRate").val(Rate);

    var GSM_Start = $('#GridFabric').jqGrid('getCell', rowId, 'GSM_Start');
    $("#txtGSM_Start").val(GSM_Start);

    var GSM_End = $('#GridFabric').jqGrid('getCell', rowId, 'GSM_End');
    $("#txtGSM_End").val(GSM_End);

    var FabricContent = $('#GridFabric').jqGrid('getCell', rowId, 'FabricContent');
    $("#txtFabricContent").val(FabricContent);

    var Lab_Test = $('#GridFabric').jqGrid('getCell', rowId, 'Lab_Test');
    $('#DDLLab_Test option').map(function () {
        if ($(this).text() == Lab_Test) return this;
    }).attr('selected', 'selected');

    var TexturedType = $('#GridFabric').jqGrid('getCell', rowId, 'TexturedType');
    $('#DDLTexturedType option').map(function () {
        if ($(this).text() == TexturedType) return this;
    }).attr('selected', 'selected');

    var b_mrk_wst = $('#GridFabric').jqGrid('getCell', rowId, 'b_mrk_wst');
    $("#txtb_mrk_wst").val(b_mrk_wst);


    var revised_cutting_avg = $('#GridFabric').jqGrid('getCell', rowId, 'revised_cutting_avg');
    $("#txtProdAvgAfterPP").val(revised_cutting_avg);

    //$("#txtSampleCuttAvg").val(revised_cutting_avg);

    var Fab_Processed = $('#GridFabric').jqGrid('getCell', rowId, 'Fab_Processed');
    var ProcessVal = $('#GridFabric').jqGrid('getCell', rowId, 'ProcessVal');
    var fabric_processed = $('#GridFabric').jqGrid('getCell', rowId, 'fabric_processed');

    $('#DDLProcessType option').map(function () {
        if ($(this).text().trim().toUpperCase() == fabric_processed.trim().toUpperCase()) return this;
    }).attr('selected', 'selected');



    if (fabric_processed.trim().toUpperCase() == "Process With Fab".trim().toUpperCase() || fabric_processed.trim().toUpperCase() == 'Process'.trim().toUpperCase())
        $('#SpnProcess').show();
    else
        $('#SpnProcess').hide();

    //if (Fab_Processed != "" || Fab_Processed == "True") {

    //    if (Fab_Processed != "" && ProcessVal != "") {
    //        $("#DDLProcessType").val(3).attr('selected', 'selected');
    //    } else {
    //        $("#DDLProcessType").val(2).attr('selected', 'selected');
    //    }
    //}

    var required_FOR = $('#GridFabric').jqGrid('getCell', rowId, 'required_FOR');
    $('#DDLReqFor option').map(function () {
        if ($(this).text() == required_FOR) return this;
    }).attr('selected', 'selected');
    var Style_Fab_Acc_ID = $('#GridFabric').jqGrid('getCell', rowId, 'Style_Fab_Acc_ID');

    var colReq = $('#GridFabric').jqGrid('getCell', rowId, 'colReq');
    var printreq = $('#GridFabric').jqGrid('getCell', rowId, 'printreq');
    var ROWID = $('#GridFabric').jqGrid('getCell', rowId, 'ROWID');
    GetAvgUpdateRequest(Style_Fab_Acc_ID);
    $("#HCurrentFabricRowId").val(ROWID);
    if (printreq == "1")
        $("#ChkPrint").prop("checked", true);
    else
        $("#ChkPrint").prop("checked", false);

    if (colReq == "1")
        $("#ChkColor").prop("checked", true);
    else
        $("#ChkColor").prop("checked", false);

    var MatType = $("#HMatType").val();

    var AllSizeData = $('#GridFabric').jqGrid('getCell', rowId, 'AllSizeData');
    if (AllSizeData != '')
        GridSizeBreakup(Style_Fab_Acc_ID, MatType, 0);
    else
        GridSizeBreakup(Style_Fab_Acc_ID, MatType, 1);

    setTimeout(function () {
        //if (AllSizeData != '')
        //    BindEditSizeBreak(rowId);
        //else {
        //  SelectSizebreakup();
        //}
    }, 1000);

    //BreakUp();
    //BindSelectedBreakup(Style_Fab_Acc_ID);

    //var AllColourBreak = $("#GridFabric").jqGrid('getCell', rowId, 'AllColorBreakup');
    //var AllPrintBreakup = $("#GridFabric").jqGrid('getCell', rowId, 'AllPrintBreakup');
    //var AllCountryBreakup = $("#GridFabric").jqGrid('getCell', rowId, 'AllCountryBreakup');
    //var AllPONOBreakup = $("#GridFabric").jqGrid('getCell', rowId, 'AllPONOBreakup');
    //var AllItemBreakup = $("#GridFabric").jqGrid('getCell', rowId, 'AllItemBreakup');
    //var AllEDPNOBreakup = $("#GridFabric").jqGrid('getCell', rowId, 'AllEDPNOBreakup');
    //var AllStyleBreakup = $("#GridFabric").jqGrid('getCell', rowId, 'AllStyleBreakup');

    //if (AllColourBreak != '' || AllPrintBreakup != '' || AllCountryBreakup != '' || AllPONOBreakup != '' || AllItemBreakup != ''
    //    || AllEDPNOBreakup != '' || AllStyleBreakup != '')
    //    EditAllBreakUp(rowId, AllColourBreak, AllPrintBreakup, AllCountryBreakup, AllPONOBreakup, AllItemBreakup, AllEDPNOBreakup, AllStyleBreakup);


    GetStyleDetail(Style_Fab_Acc_ID, FabricID, PrintID, ColorID, QualityID, 'F');

    var RowColor = $('#GridFabric').jqGrid('getCell', rowId, 'RowColor');
    if (RowColor == 2) {
        $("#btnDelete").val('Undo');
    }
    else {
        $("#btnDelete").val('Delete');
    }

    //  BindPO_Req_Rec(Style_Fab_Acc_ID)
}
///BrerakUp
function BreakUp() {
    BindBreakupColour();
    BindBreakupPrint()
    BindBreakupCountry()
    BindBreakupPonumber()
    BindBreakupDESCRIPTION()
    BindBreakupEDP_NUMBER()
    BindBreakupStyle()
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
    var JKey_Number = $("#lblKeynumber").text()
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
                    $('#DivEDPNo').append($("<label  style='padding-left:15px'><input type='checkbox' id='ChkEDPNo' class='cEDPNo' name='EDPNo' value=" + this.Id + " onchange='CheckSelect();' />&nbsp;&nbsp;" + this.Value + "</label><br id='RBS'</br>"));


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

function BindFabric() {

    $('#DDLFabric').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindFabric",

            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLFabric').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLFabric').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BinUom() {

    $('#DDLCUOM').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BinUom",

            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLCUOM').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLCUOM').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPUOM(JUOMID) {

    $('#DDLPUOM').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPUOM",

            contentType: "application/json; charset=utf-8",
            data: { UOMID: JSON.stringify(JUOMID) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLPUOM').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLPUOM').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BinPrint(FilterVal, SelVal) {

    $('#DDLPrint').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BinPrint",
            contentType: "application/json; charset=utf-8",
            data: { FilterVal: JSON.stringify(FilterVal) },
            dataType: "json",
            async: false,
            success: function (response) {
                if (FilterVal == "")
                    $('#DDLPrint').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (SelVal == this.Id && FilterVal == "")
                        $('#DDLPrint').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
                    else
                        $('#DDLPrint').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BinColour(FilterVal, SelVal) {
    $('#DDLColour').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BinColour",

            contentType: "application/json; charset=utf-8",
            data: { FilterVal: JSON.stringify(FilterVal) },
            dataType: "json",
            async: false,
            success: function (response) {
                if (FilterVal == "")
                    $('#DDLColour').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (SelVal == this.Id)
                        $('#DDLColour').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
                    else
                        $('#DDLColour').append($("<option></option>").attr("value", this.Id).text(this.Value));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindQuality() {

    $('#DDLQuality').find('option').remove();
    var DDLFabric = $("#DDLFabric").find("Option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindQuality",

            contentType: "application/json; charset=utf-8",
            data: { FID: JSON.stringify(DDLFabric) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLQuality').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLQuality').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });

                if ($('#DDLQuality option').length > 1)
                    $("#SpnQuality").show();
                else
                    $("#SpnQuality").hide();
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindCuttWidth(SelVal, FabricID, QualityID) {

    $('#DDLWidth').find('option').remove();
    var DDLFabric = 0;
    var DDLQuality = 0;

    if (FabricID == 0) {
        DDLFabric = $("#DDLFabric").find("Option:selected").val();
        DDLQuality = $("#DDLQuality").find("Option:selected").val();
    }
    else {
        DDLFabric = FabricID;
        DDLQuality = QualityID;
    }

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCuttWidth",

            contentType: "application/json; charset=utf-8",
            data: { FID: JSON.stringify(DDLFabric), QID: JSON.stringify(DDLQuality) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLWidth').append($("<option ></option>").attr("value", "0").text("-Select-"));

                $.each(response.d, function () {

                    if (SelVal == this.Value) {
                        $('#DDLWidth').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
                    }
                    else {
                        $('#DDLWidth').append($("<option></option>").attr("value", this.Id).text(this.Value));
                    }
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindFinWidth(SelVal, FabricID, QualityID) {

    $('#DDLFFin_Width').find('option').remove();
    var DDLFabric = 0;
    var DDLQuality = 0;

    if (FabricID == 0) {
        DDLFabric = $("#DDLFabric").find("Option:selected").val();
        DDLQuality = $("#DDLQuality").find("Option:selected").val();
    }
    else {
        DDLFabric = FabricID;
        DDLQuality = QualityID;
    }

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindCuttWidth",

            contentType: "application/json; charset=utf-8",
            data: { FID: JSON.stringify(DDLFabric), QID: JSON.stringify(DDLQuality) },
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLFFin_Width').append($("<option ></option>").attr("value", "0").text("-Select-"));

                $.each(response.d, function () {

                    if (SelVal == this.Value) {
                        $('#DDLFFin_Width').append($("<option selected='true'></option>").attr("value", this.Id).text(this.Value));
                    }
                    else {
                        $('#DDLFFin_Width').append($("<option></option>").attr("value", this.Id).text(this.Value));
                    }
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindGrayWidth(SelVal, FabricID, QualityID) {

    $('#DDLGreyWidth').find('option').remove();
    var DDLFabric = 0;
    var DDLQuality = 0;

    if (FabricID == 0) {
        DDLFabric = $("#DDLFabric").find("Option:selected").val();
        DDLQuality = $("#DDLQuality").find("Option:selected").val();
    }
    else {
        DDLFabric = FabricID;
        DDLQuality = QualityID;
    }

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindGrayWidth",

            contentType: "application/json; charset=utf-8",
            data: { FID: JSON.stringify(DDLFabric), QID: JSON.stringify(DDLQuality) },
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

    $('#DDLReqFor').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BinRequiredFor",

            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLReqFor').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    if (this.Id == "2")
                        $('#DDLReqFor').append($("<option></option>").attr("value", this.Id).attr("selected", "selected").text(this.Value));
                    else
                        $('#DDLReqFor').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindMainProcess() {

    $('#DDLProcess').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindMainProcess",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $('#DDLProcess').append($("<option ></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLProcess').append($("<option></option>").attr("value", this.Id).text(this.Value));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPO_Req_Rec(Style_Fab_Acc_ID) {
    var Jddl_Process = $("#DDLProcessType").find("Option:selected").text();
    var JStylefabAccID = Style_Fab_Acc_ID;
    var JDDL_Fabric = $("#DDLFabric").find("Option:selected").val();
    var JDDL_Print = $("#DDLPrint").find("Option:selected").val();
    var JDDL_Color = $("#DDLColour").find("Option:selected").val();
    var JDDL_Quality = $("#DDLQuality").find("Option:selected").val();
    var JKeyNumber = $("#lblKeynumber").text();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPO_Req_Rec",
            contentType: "application/json; charset=utf-8",
            data: { ddl_Process: JSON.stringify(Jddl_Process), StylefabAccID: JSON.stringify(JStylefabAccID), DDL_Fabric: JSON.stringify(JDDL_Fabric), DDL_Print: JSON.stringify(JDDL_Print), DDL_Color: JSON.stringify(JDDL_Color), DDL_Quality: JSON.stringify(JDDL_Quality), KeyNumber: JSON.stringify(JKeyNumber) },
            dataType: "json",
            async: false,
            success: function (response) {
                $.each(response.d, function () {
                    $("#atotalReq").text(this.LnkTotalReq);
                    $("#aReqRaised").text(this.LnkReq_Raised);
                    $("#aPoRaised").text(this.LnkPoQty);
                    $("#aMaterialRecieved").text(this.LnkRecQty);
                });

                //var LnkReq_Bal = ((parseFloat($("#atotalReq").text()) - parseFloat($("#aReqRaised").text())) < 0 ? 0 : (parseFloat($("#atotalReq").text()) - parseFloat($("#aReqRaised").text())));
                //$("#aReqBal").text(LnkReq_Bal);
                //var LnkPoBalance = ((parseFloat$("#aReqRaised").text()) - parseFloat($("#aPoRaised").text())) < 0 ? 0 : (parseFloat($("#aReqRaised").text()) - parseFloat($("#aPoRaised").text()));
                //var LnkMatBal = ((parseFloat($("#aPoRaised").text()) - parseFloat($("#aMaterialRecieved").text())) < 0 ? 0 : (parseFloat($("#aPoRaised").text()) - parseFloat($("#aMaterialRecieved").text())));
                //$("#aPotobemade").text(LnkPoBalance);
                //$("#aMaterialBalance").text(LnkMatBal);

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
    var JDDL_Fabric = $("#DDLFabric").find("Option:selected").val();
    var JDDL_Print = $("#DDLPrint").find("Option:selected").val();
    var JDDL_Color = $("#DDLColour").find("Option:selected").val();
    var JDDL_Quality = $("#DDLQuality").find("Option:selected").val();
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
            { name: 'Color', index: 'Color', align: 'left', width: 80 },
            { name: 'Print', index: 'Print', align: 'left', width: 80 },
            { name: 'Qty', index: 'Qty', align: 'right', width: 40 },
            { name: 'Prod_Avg', index: 'Prod_Avg', align: 'right', width: 50 },
            { name: 'QtyAvg', index: 'QtyAvg', align: 'right', width: 50 },
            { name: 'CPl_Wastage', index: 'CPl_Wastage', align: 'right', width: 40 },
            { name: 'uname', index: 'uname', align: 'Left', width: 100 },
            { name: 'entry_dt', index: 'entry_dt', align: 'Left', width: 80 },

        ],
        pager: '#ProductionAvgPagging',
        height: 300,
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
    ProductionAvg();

    $("#ProAvg").dialog({
        // title: "Search Requisition Number",
        width: 950,
        height: 'auto',
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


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
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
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

    var JDDL_Fabric = $("#DDLFabric").find("Option:selected").val();
    if (JDDL_Fabric == "0") {
        alert("Please Select Fabric");
        $("#DDLFabric").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLFabric").css("boxShadow", "");

    var DDLCUOM = $("#DDLCUOM").find("Option:selected").val();
    if (DDLCUOM == "0") {
        alert("Please Select Fabric UOM");
        $("#DDLCUOM").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLCUOM").css("boxShadow", "");

    var DDLQuality = $("#DDLQuality").find("Option:selected").val();
    var Qualitylength = $('#DDLQuality option').length;
    if (DDLQuality == "0" && Qualitylength > 1) {
        alert("Please Select Quality");
        $("#DDLQuality").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLQuality").css("boxShadow", "");

    var DDLWidth = $("#DDLWidth").find("Option:selected").val();
    var Widthlength = $('#DDLWidth option').length;
    if (DDLWidth == "0" && Widthlength > 1) {
        alert("Please Select Cuttable width");
        $("#DDLWidth").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLWidth").css("boxShadow", "");

    ////var DDLFFin_Width = $("#DDLFFin_Width").find("Option:selected").val();
    ////var FFWidthlength = $('#DDLFFin_Width option').length;
    ////if (DDLFFin_Width == "0" && FFWidthlength > 1) {
    ////    alert("Please Select Finish width");
    ////    $("#DDLFFin_Width").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
    ////    return false;
    ////}
    ////else
    ////    $("#DDLFFin_Width").css("boxShadow", "");

    //var DDLFabricType = $("#DDLFabricType").find("Option:selected").val();
    //if (DDLFabricType == "0") {
    //    alert("Please Select Fabric Type");
    //    $("#DDLFabricType").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
    //    return false;
    //}
    //else
    //    $("#DDLFabricType").css("boxShadow", "");


    var DDLPUOM = $("#DDLPUOM").find("Option:selected").val();
    if (DDLPUOM == "0") {
        alert("Please Select Purchase UOM");
        $("#DDLPUOM").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLPUOM").css("boxShadow", "");

    var txtSampleCuttAvg = $("#txtSampleCuttAvg").val()
    if (txtSampleCuttAvg == "0" || txtSampleCuttAvg == "") {
        alert("Please enter Sample Avg.");
        $("#txtSampleCuttAvg").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#txtSampleCuttAvg").css("boxShadow", "");

    $("#txtProdAvgAfterPP").val(0);

    //var txtProdAvgAfterPP = $("#txtProdAvgAfterPP").val()
    //if (txtProdAvgAfterPP == "0" || txtProdAvgAfterPP == "") {
    //    alert("Please enter Production Avg.");
    //    $("#txtProdAvgAfterPP").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
    //    return false;
    //}
    //else
    //    $("#txtProdAvgAfterPP").css("boxShadow", "");

    var DDLProcessType = $("#DDLProcessType").find("Option:selected").val();
    //if (DDLProcessType == "0") {
    //    alert("Please Select Process Type");
    //    $("#DDLProcessType").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
    //    return false;
    //}
    //else
    //    $("#DDLProcessType").css("boxShadow", "");

    var DDLProcessType = $("#DDLProcessType").find("Option:selected").val();
    var Process = $("#DDLProcess").find("Option:selected").val();

    //   if ((DDLProcessType == 1 || DDLProcessType == 3) && Process == 0) {

    var KeyNumber = $("#lblKeynumber").text();
    var FabricType = $("#DDLFabricType").find("Option:selected").val();

    if (FabricType == "Main") {
        var Check = CheckMainQuality(KeyNumber, JDDL_Fabric, DDLQuality);
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0) {
            return false;
        }
    }


    if (DDLProcessType == 2 && Process == 0) {
        $('#SpnProcess').show();
        alert("Please Select Process !");
        $("#DDLProcess").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else {
        $('#SpnProcess').hide();
        $("#DDLProcess").css("boxShadow", "");
    }


    var DDLReqFor = $("#DDLReqFor").find("Option:selected").val();
    if (DDLReqFor == "0") {
        alert("Please Select Required for");
        $("#DDLReqFor").css("boxShadow", "inset 0 0 1em gold, 0 0 1em red");
        return false;
    }
    else
        $("#DDLReqFor").css("boxShadow", "");
}

function CheckMainQuality(KeyNumber, JDDL_Fabric, DDLQuality) {
    return $.ajax({
        type: "GET",
        url: URL + "/CheckMainFabric",
        contentType: "application/json; charset=utf-8",
        data: { KeyNumber: JSON.stringify(KeyNumber), fabric: JSON.stringify(JDDL_Fabric), QUANTITY: JSON.stringify(DDLQuality) },
        dataType: "json",
        async: false,
        success: function (response) {
            if (response.d == "0") {
                alert("Consumtion Fabric/Quality Not Matching With Buyer Order Fabric/Quality.");
                // return false;
            }
            //return false;
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    }).responseText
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
    BindFabric();
    BinUom();
    BindPUOM("");
    BinPrint('', '');
    BinColour('', '');
    BinRequiredFor();
    BindMainProcess();

}
function GetGridValue() {

    var SelRowId = $("#HCurrentRowId").val();
    var idDetails = jQuery("#GridFabric").getDataIDs();
    var Fab_Processed = ($("#DDLProcess").find("Option:selected").text() == "Grey" ? "1" : 0);
    var GridJdata = new Array();
    var Arrindex = 0;
    var j = 0;
    var CurrRow = j + 1;
    for (var j = 0; j < idDetails.length; j++) {

        var ids = idDetails[j];

        if ($('#GridFabric').jqGrid('getCell', ids, 'Row') == SelRowId && SelRowId != "0")
            continue;

        GridJdata[Arrindex] = {

            "fabric": $('#GridFabric').jqGrid('getCell', ids, 'fabric')
            , "print": $('#GridFabric').jqGrid('getCell', ids, 'print')
            , "Colour": $('#GridFabric').jqGrid('getCell', ids, 'Colour')
            , "quality": $('#GridFabric').jqGrid('getCell', ids, 'quality')
            , "width": $('#GridFabric').jqGrid('getCell', ids, 'width')
            , "greyWidth": $('#GridFabric').jqGrid('getCell', ids, 'greyWidth')
            , "fabric_type": $('#GridFabric').jqGrid('getCell', ids, 'fabric_type')
            , "cutting_avg": $('#GridFabric').jqGrid('getCell', ids, 'cutting_avg')
            , "fabric_processed": $('#GridFabric').jqGrid('getCell', ids, 'fabric_processed')
            , "ProcessVal": $('#GridFabric').jqGrid('getCell', ids, 'ProcessVal')
            , "ConsumptionUnit": $('#GridFabric').jqGrid('getCell', ids, 'ConsumptionUnit')
            , "Punitval": $('#GridFabric').jqGrid('getCell', ids, 'Punitval')
            , "Purchase_Type": $('#GridFabric').jqGrid('getCell', ids, 'Purchase_Type')
            , "required_FOR": $('#GridFabric').jqGrid('getCell', ids, 'required_FOR')
            , "DaysType": $('#lblDaysType-' + ids).text()
            , "FabricID": $('#GridFabric').jqGrid('getCell', ids, 'FabricID')
            , "Style_Fab_Acc_ID": $('#GridFabric').jqGrid('getCell', ids, 'Style_Fab_Acc_ID')
            , "Style_Ref_id": $('#GridFabric').jqGrid('getCell', ids, 'Style_Ref_id')
            , "PrintID": $('#GridFabric').jqGrid('getCell', ids, 'PrintID')
            , "ColorID": $('#GridFabric').jqGrid('getCell', ids, 'ColorID')
            , "QualityID": $('#GridFabric').jqGrid('getCell', ids, 'QualityID')
            , "Punit": $('#GridFabric').jqGrid('getCell', ids, 'Punit')
            , "purchase_typeID": $('#GridFabric').jqGrid('getCell', ids, 'purchase_typeID')
            , "Authorised_ByID": $('#GridFabric').jqGrid('getCell', ids, 'Authorised_ByID')
            , "Fab_Remark": $('#GridFabric').jqGrid('getCell', ids, 'Fab_Remark')
            , "approval_date": $('#GridFabric').jqGrid('getCell', ids, 'approval_date')
            , "PCD": $('#GridFabric').jqGrid('getCell', ids, 'PCD')
            , "Value": $('#GridFabric').jqGrid('getCell', ids, 'Value')
            , "Rate": $('#GridFabric').jqGrid('getCell', ids, 'Rate')
            , "Final_Avg": $('#GridFabric').jqGrid('getCell', ids, 'Final_Avg')
            , "approval_req": $('#GridFabric').jqGrid('getCell', ids, 'approval_req')
            , "Iunit": $('#GridFabric').jqGrid('getCell', ids, 'Iunit')
            , "RowColor": $('#GridFabric').jqGrid('getCell', ids, 'RowColor')
            , "Row": $('#GridFabric').jqGrid('getCell', ids, 'Row')
            , "ROWID": $('#GridFabric').jqGrid('getCell', ids, 'ROWID')
            , "revised_cutting_avg": $('#GridFabric').jqGrid('getCell', ids, 'revised_cutting_avg')
            , "consumption_on": $('#GridFabric').jqGrid('getCell', ids, 'consumption_on')
            , "consumption": $('#GridFabric').jqGrid('getCell', ids, 'consumption')
            , "ProcessSTYLENO": $('#GridFabric').jqGrid('getCell', ids, 'ProcessSTYLENO')
            , "Fab_ProcessedSTYLENO": $('#GridFabric').jqGrid('getCell', ids, 'Fab_ProcessedSTYLENO')
            , "process": $('#GridFabric').jqGrid('getCell', ids, 'process')
            , "Fab_Processed": $('#GridFabric').jqGrid('getCell', ids, 'Fab_Processed')
            , "FabricDays": $('#lblFabricDays-' + ids).text()
            , "Size_Break": $('#GridFabric').jqGrid('getCell', ids, 'Size_Break')
            , "sample_avg": $('#GridFabric').jqGrid('getCell', ids, 'sample_avg')
            , "colReq": $('#GridFabric').jqGrid('getCell', ids, 'colReq')
            , "printreq": $('#GridFabric').jqGrid('getCell', ids, 'printreq')
            , "Edpbreakup1": $('#GridFabric').jqGrid('getCell', ids, 'Edpbreakup1')
            , "required_FOR": $('#GridFabric').jqGrid('getCell', ids, 'required_FOR')
            , "AllSizeData": $('#GridFabric').jqGrid('getCell', ids, 'AllSizeData')
            , "AllColorBreakup": $('#GridFabric').jqGrid('getCell', ids, 'AllColorBreakup')
            , "AllPrintBreakup": $('#GridFabric').jqGrid('getCell', ids, 'AllPrintBreakup')
            , "AllCountryBreakup": $('#GridFabric').jqGrid('getCell', ids, 'AllCountryBreakup')
            , "AllPONOBreakup": $('#GridFabric').jqGrid('getCell', ids, 'AllPONOBreakup')
            , "AllItemBreakup": $('#GridFabric').jqGrid('getCell', ids, 'AllItemBreakup')
            , "AllEDPNOBreakup": $('#GridFabric').jqGrid('getCell', ids, 'AllEDPNOBreakup')
            , "AllStyleBreakup": $('#GridFabric').jqGrid('getCell', ids, 'AllStyleBreakup')
            , "CountReq": $('#GridFabric').jqGrid('getCell', ids, 'CountReq')
            , "KeyStatus": $('#GridFabric').jqGrid('getCell', ids, 'KeyStatus')
            , "SamePremises": $('#GridFabric').jqGrid('getCell', ids, 'SamePremises')
            , "PIStyle_Fab_ID": $('#GridFabric').jqGrid('getCell', ids, 'PIStyle_Fab_ID')
            , "CountPO": $('#GridFabric').jqGrid('getCell', ids, 'CountPO')
            , "Update": $('#GridFabric').jqGrid('getCell', ids, 'Update')
            , "FFin_Width": $('#GridFabric').jqGrid('getCell', ids, 'FFin_Width')
            , "GSM_Start": $('#GridFabric').jqGrid('getCell', ids, 'GSM_Start')
            , "GSM_End": $('#GridFabric').jqGrid('getCell', ids, 'GSM_End')
            , "FabricContent": $('#GridFabric').jqGrid('getCell', ids, 'FabricContent')
            , "Lab_Test": $('#GridFabric').jqGrid('getCell', ids, 'Lab_Test')
            , "TexturedType": $('#GridFabric').jqGrid('getCell', ids, 'TexturedType')
            , "b_mrk_wst": $('#GridFabric').jqGrid('getCell', ids, 'b_mrk_wst')

        }
        Arrindex += 1;
    }


    return GridJdata;
}
function GetContrlJsonValue() {
    var SelRowId = $("#HCurrentRowId").val();
    var NextRowID = SelRowId;
    var idDetails = jQuery("#GridFabric").getDataIDs();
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
    var StyleBreak = GetStyleBreakUpData();
    // var RiHdaysType = $("#DDLRIHType").find("Option:selected").val() + ' ' + $("#txtRIHDays").val();

    GridJdata[Arrindex] = {

        "fabric": $("#DDLFabric").find("Option:selected").text()
        , "print": ($("#DDLPrint").find("Option:selected").text() == '-Select-' ? '' : $("#DDLPrint").find("Option:selected").text())
        , "Colour": ($("#DDLColour").find("Option:selected").text() == '-Select-' ? '' : $("#DDLColour").find("Option:selected").text())
        , "quality": ($("#DDLQuality").find("Option:selected").text() == '-Select-' ? '' : $("#DDLQuality").find("Option:selected").text())
        , "width": ($("#DDLWidth").find("Option:selected").text() == '-Select-' ? '' : $("#DDLWidth").find("Option:selected").text())
        , "greyWidth": ($("#DDLGreyWidth").find("Option:selected").text() == '-Select-' ? '' : $("#DDLGreyWidth").find("Option:selected").text())
        , "fabric_type": ($("#DDLFabricType").find("Option:selected").text() == '-Select-' ? '' : $("#DDLFabricType").find("Option:selected").text())
        , "cutting_avg": $('#txtSampleCuttAvg').val()
        , "fabric_processed": ($("#DDLProcessType").find("Option:selected").text() == '-Select-' ? '' : $("#DDLProcessType").find("Option:selected").text())
        , "ProcessVal": ($("#DDLProcess").find("Option:selected").text() == '-Select-' ? '' : $("#DDLProcess").find("Option:selected").text())
        , "ConsumptionUnit": ($("#DDLCUOM").find("Option:selected").text() == '-Select-' ? '' : $("#DDLCUOM").find("Option:selected").text())
        , "Punitval": ($("#DDLPUOM").find("Option:selected").text() == '-Select-' ? '' : $("#DDLPUOM").find("Option:selected").text())
        , "Purchase_Type": ($("#DDLPurchaseType").find("Option:selected").text() == '-Select-' ? '' : $("#DDLPurchaseType").find("Option:selected").text()).toUpperCase()
        , "required_FOR": ($("#DDLReqFor").find("Option:selected").text() == '-Select-' ? '' : $("#DDLReqFor").find("Option:selected").text())
        , "DaysType": $("#DDLRIHType").find("Option:selected").val()
        , "FabricID": $("#DDLFabric").find("Option:selected").val()
        , "Style_Fab_Acc_ID": $("#HStyle_Fab_Acc_ID").val()
        , "Style_Ref_id": $("#HStyle_ref_ID").val()
        , "PrintID": $("#DDLPrint").find("Option:selected").val()
        , "ColorID": $("#DDLColour").find("Option:selected").val()
        , "QualityID": $("#DDLQuality").find("Option:selected").val()
        , "Punit": $("#DDLPUOM").find("Option:selected").val()
        , "purchase_typeID": $("#DDLPurchaseType").find("Option:selected").val()
        , "Authorised_ByID": "0"
        , "Fab_Remark": $("#txtremark").val()
        , "approval_date": ""
        , "PCD": ""
        , "Value": 0
        , "Final_Avg": $("#FinalAvg").val()
        , "approval_req": 0
        , "Iunit": $("#DDLCUOM").find("Option:selected").val()
        , "RowColor": "1"
        , "Row": NextRowID
        , "ROWID": $("#HCurrentFabricRowId").val()
        , "revised_cutting_avg": $("#txtProdAvgAfterPP").val()
        , "consumption_on": 0
        , "consumption": 0
        , "ProcessSTYLENO": 0
        , "Fab_ProcessedSTYLENO": 0
        , "process": $("#DDLProcess").find("Option:selected").val()
        , "Fab_Processed": Fab_Processed
        , "FabricDays": $("#txtRIHDays").val()
        , "Size_Break": CheckSizeBreakup
        , "sample_avg": $("#txtSampleCuttAvg").val()
        , "colReq": ChkColor
        , "printreq": ChkPrint
        , "Edpbreakup1": ChkFabaccBreakup
        , "required_FOR": ($("#DDLReqFor").find("Option:selected").text() == '-Select-' ? '' : $("#DDLReqFor").find("Option:selected").text())
        , "AllSizeData": sizeData
        , "AllColorBreakup": ColourBreak
        , "AllPrintBreakup": PrintBreak
        , "AllCountryBreakup": CountryBreak
        , "AllPONOBreakup": PoBreak
        , "AllItemBreakup": ItemBreak
        , "AllEDPNOBreakup": EDPNOBreak
        , "AllStyleBreakup": StyleBreak
        , "CountReq": $("#HCountReq").val()
        , "KeyStatus": 0
        , "SamePremises": 1
        , "PIStyle_Fab_ID": $("#HPIStyle_Fab_ID").val()
        , "CountPO": $('#GridFabric').jqGrid('getCell', SelRowId, 'CountPO')//$("#HPIStyle_Fab_ID").val()
        , "Rate": $("#TxtRate").val()
        , "Update": 1
        , "FFin_Width": ($("#DDLFFin_Width").find("Option:selected").text() == '-Select-' ? '' : $("#DDLFFin_Width").find("Option:selected").text())
        , "GSM_Start": $("#txtGSM_Start").val()
        , "GSM_End": $("#txtGSM_End").val()
        , "FabricContent": $("#txtFabricContent").val()
        , "Lab_Test": $("#DDLLab_Test").find("Option:selected").val()
        , "TexturedType": $("#DDLTexturedType").find("Option:selected").val()
        , "b_mrk_wst": $("#txtb_mrk_wst").val()
    }

    return GridJdata;
}

function ResetControl() {

    $("#DDLFabric").val(0).attr('selected', 'selected');
    $("#DDLCUOM").val(0).attr('selected', 'selected');
    $("#DDLFabricType").val(0).attr('selected', 'selected');
    $("#DDLPUOM").val(0).attr('selected', 'selected');
    $("#DDLColour").val(0).attr('selected', 'selected');
    $("#TxtColour").val("-Select-");
    $("#txtSampleCuttAvg").val("0");
    $("#txtProdAvgAfterPP").val("0");
    $("#txtremark").val("");
    $("#FinalAvg").val("0");
    $("#txtRIHDays").val("0");
    $("#DDLProcessType").val(2).attr('selected', 'selected');
    $("#DDLProcess").val(0).attr('selected', 'selected');
    $("#DDLReqFor").val(2).attr('selected', 'selected');
    $("#DDLPrint").val(0).attr('selected', 'selected');
    $("#TxtPrint").val("-Select-");
    $('#DDLQuality').find('option').remove();
    $('#DDLWidth').find('option').remove();
    $('#DDLGreyWidth').find('option').remove();
    $('#ChkFabaccBreakup').prop('checked', false);
    $('#ChkSizeBreakup').prop('checked', false);
    $('#ChkPrint').prop('checked', false);
    $('#ChkColor').prop('checked', false);
    $('.CBreakColour').prop('checked', false);
    $('.cPrint').prop('checked', false);
    $('.cCountry').prop('checked', false);
    $('.cPoNo').prop('checked', false);
    $('.cItemDescription').prop('checked', false);
    $('.cEDPNo').prop('checked', false);
    $('.cStyleNo').prop('checked', false);
    $("#lbltotReq").text("0");
    $("#lblReqRaised").text("0");
    $("#lblReqBal").text("0");
    $("#lblPOraised").text("0");
    $("#lblPOtobemade").text("0");
    $("#lblMatRec").text("0");
    $("#lblMatBal").text("0");
    $('#DDLFFin_Width').find('option').remove();
    $("#txtGSM_Start").val("0");
    $("#txtGSM_End").val("0");
    $("#txtFabricContent").val("");
    $("#DDLLab_Test").val("YES").attr('selected', 'selected');
    $("#DDLTexturedType").val("NON-TEXTURED").attr('selected', 'selected');
    $("#txtb_mrk_wst").val("0");
}
function GetAllSizeBreakupData() {
    var idSizeBreakup = jQuery("#GrdSizeBreakup").getDataIDs();
    var AllSize = "";
    for (var j = 0; j < idSizeBreakup.length; j++) {
        var RowNo = j + 1;
        var TypeNAme = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'Size_Type');
        var StyleId = $('#GrdSizeBreakup').jqGrid('getCell', RowNo, 'StyleId');

        var Size1 = $("#lblORderSize-1-" + RowNo).text();
        var Size2 = $("#lblORderSize-2-" + RowNo).text();
        var Size3 = $("#lblORderSize-3-" + RowNo).text();
        var Size4 = $("#lblORderSize-4-" + RowNo).text();
        var Size5 = $("#lblORderSize-5-" + RowNo).text();
        var Size6 = $("#lblORderSize-6-" + RowNo).text();
        var Size7 = $("#lblORderSize-7-" + RowNo).text();
        var Size8 = $("#lblORderSize-8-" + RowNo).text();
        var Size9 = $("#lblORderSize-9-" + RowNo).text();
        var Size10 = $("#lblORderSize-10-" + RowNo).text();
        var Size11 = $("#lblORderSize-11-" + RowNo).text();
        var Size12 = $("#lblORderSize-12-" + RowNo).text();
        var Size13 = $("#lblORderSize-13-" + RowNo).text();
        var Size14 = $("#lblORderSize-14-" + RowNo).text();
        var Size15 = $("#lblORderSize-15-" + RowNo).text();

        var Avg1 = $("#txtORderSize-1-" + RowNo).val();
        var Avg2 = $("#txtORderSize-2-" + RowNo).val();
        var Avg3 = $("#txtORderSize-3-" + RowNo).val();
        var Avg4 = $("#txtORderSize-4-" + RowNo).val();
        var Avg5 = $("#txtORderSize-5-" + RowNo).val();
        var Avg6 = $("#txtORderSize-6-" + RowNo).val();
        var Avg7 = $("#txtORderSize-7-" + RowNo).val();
        var Avg8 = $("#txtORderSize-8-" + RowNo).val();
        var Avg9 = $("#txtORderSize-9-" + RowNo).val();
        var Avg10 = $("#txtORderSize-10-" + RowNo).val();
        var Avg11 = $("#txtORderSize-11-" + RowNo).val();
        var Avg12 = $("#txtORderSize-12-" + RowNo).val();
        var Avg13 = $("#txtORderSize-13-" + RowNo).val();
        var Avg14 = $("#txtORderSize-14-" + RowNo).val();
        var Avg15 = $("#txtORderSize-15-" + RowNo).val();


        if (Avg1 != '0' || Avg2 != '0' || Avg3 != '0' || Avg4 != '0' || Avg5 != '0' || Avg6 != '0' || Avg7 != '0' || Avg8 != '0' || Avg9 != '0' || Avg9 != '0' || Avg10 != '0' || Avg11 != '0' || Avg12 != '0' || Avg13 != '0' || Avg14 != '0' || Avg15 != '0') {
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

    AllSizeData = $("#GridFabric").jqGrid('getCell', rowId, 'AllSizeData');
    var AllRowSize = AllSizeData.split('@');
    for (var j = 1; j < AllRowSize.length; j++) {

        var AllFields = AllRowSize[0].split('~');
        var TypeName = AllFields[0];
        var AllSizeAvg = AllFields[1].split(',');
        // $("#GridFabric").jqGrid('setCell', j, 'TypeNAme', TypeName);

        $("#lblORderSize-1-" + j).text(AllSizeAvg[0]);
        $("#txtORderSize-1-" + j).val(AllSizeAvg[1]);

        $("#lblORderSize-2-" + j).text(AllSizeAvg[2]);
        $("#txtORderSize-2-" + j).val(AllSizeAvg[3]);

        $("#lblORderSize-3-" + j).text(AllSizeAvg[4]);
        $("#txtORderSize-3-" + j).val(AllSizeAvg[5]);

        $("#lblORderSize-4-" + j).text(AllSizeAvg[6]);
        $("#txtORderSize-4-" + j).val(AllSizeAvg[7]);

        $("#lblORderSize-5-" + j).text(AllSizeAvg[8]);
        $("#txtORderSize-5-" + j).val(AllSizeAvg[9]);

        $("#lblORderSize-6-" + j).text(AllSizeAvg[10]);
        $("#txtORderSize-6-" + j).val(AllSizeAvg[11]);

        $("#lblORderSize-7-" + j).text(AllSizeAvg[12]);
        $("#txtORderSize-7-" + j).val(AllSizeAvg[13]);

        $("#lblORderSize-8-" + j).text(AllSizeAvg[14]);
        $("#txtORderSize-8-" + j).val(AllSizeAvg[15]);

        $("#lblORderSize-9-" + j).text(AllSizeAvg[16]);
        $("#txtORderSize-9-" + j).val(AllSizeAvg[17]);

        $("#lblORderSize-10-" + j).text(AllSizeAvg[18]);
        $("#txtORderSize-10-" + j).val(AllSizeAvg[19]);

        $("#lblORderSize-11-" + j).text(AllSizeAvg[20]);
        $("#txtORderSize-11-" + j).val(AllSizeAvg[21]);

        $("#lblORderSize-12-" + j).text(AllSizeAvg[22]);
        $("#txtORderSize-12-" + j).val(AllSizeAvg[23]);

        $("#lblORderSize-13-" + j).text(AllSizeAvg[24]);
        $("#txtORderSize-13-" + j).val(AllSizeAvg[25]);

        $("#lblORderSize-14-" + j).text(AllSizeAvg[26]);
        $("#txtORderSize-14-" + j).val(AllSizeAvg[27]);

        $("#lblORderSize-15-" + j).text(AllSizeAvg[28]);
        $("#txtORderSize-15-" + j).val(AllSizeAvg[29]);

    }
}
function EditAllBreakUp(rowId, AllColourBreak, AllPrintBreakup, AllCountryBreakup, AllPONOBreakup, AllItemBreakup, AllEDPNOBreakup, AllStyleBreakup, disStatus) {


    var AllSelColour = AllColourBreak.split(',');
    $('.CBreakColour').each(function () {
        Values = $(this).val();
        if (jQuery.inArray(Values, AllSelColour) !== -1) {
            $(":checkbox[value='" + Values + "']").attr("checked", true);
            if (disStatus == 1)
                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
        }
        else {
            $(":checkbox[value='" + Values + "']").removeAttr("checked");
            $(":checkbox[value='" + Values + "']").removeAttr("disabled");
        }
    });

    //for (var j = 0; j <= AllSelColour.length; j++) {
    //    var Values = "";
    //    var MainItem = AllSelColour[j];
    //    $('.CBreakColour').each(function () {
    //        Values = $(this).val();
    //        if (Values = MainItem) {
    //            $(":checkbox[value='" + Values + "']").attr("checked", true);
    //            if (disStatus == 1)
    //                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
    //        }
    //    });
    //}



    var AllSelPrint = AllPrintBreakup.split(',');
    //for (var j = 0; j <= AllSelPrint.length; j++) {
    //    var Values = "";
    //    var MainItem = AllSelPrint[j];
    //    $('.cPrint').each(function () {
    //        Values = $(this).val();
    //        if (Values = MainItem) {
    //            $(":checkbox[value='" + Values + "']").attr("checked", true);
    //            if (disStatus == 1)
    //                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
    //        }
    //    });
    //}

    $('.cPrint').each(function () {
        Values = $(this).val();
        if (jQuery.inArray(Values, AllSelPrint) !== -1) {
            $(":checkbox[value='" + Values + "']").attr("checked", true);
            if (disStatus == 1)
                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
        }
        else {
            $(":checkbox[value='" + Values + "']").removeAttr("checked");
            $(":checkbox[value='" + Values + "']").removeAttr("disabled");
        }
    });


    var AllSelCountry = AllCountryBreakup.split(',');
    $('.cCountry').each(function () {
        Values = $(this).val();
        if (jQuery.inArray(Values, AllSelCountry) !== -1) {
            $(":checkbox[value='" + Values + "']").attr("checked", true);
            if (disStatus == 1)
                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
        } else {
            $(":checkbox[value='" + Values + "']").removeAttr("checked");
            $(":checkbox[value='" + Values + "']").removeAttr("disabled");
        }
    });

    //for (var j = 0; j <= AllSelCountry.length; j++) {
    //    var Values = "";
    //    var MainItem = AllSelCountry[j];
    //    $('.cCountry').each(function () {
    //        Values = $(this).val();
    //        if (Values = MainItem) {
    //            $(":checkbox[value='" + Values + "']").attr("checked", true);
    //            if (disStatus == 1)
    //                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
    //        }
    //    });
    //}


    var AllSelpoNO = AllPONOBreakup.split(',');
    $('.cPoNo').each(function () {
        Values = $(this).val();
        if (jQuery.inArray(Values, AllSelpoNO) !== -1) {
            $(":checkbox[value='" + Values + "']").attr("checked", true);
            if (disStatus == 1)
                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
        } else {
            $(":checkbox[value='" + Values + "']").removeAttr("checked");
            $(":checkbox[value='" + Values + "']").removeAttr("disabled");
        }
    });

    //for (var j = 0; j <= AllSelpoNO.length; j++) {
    //    var Values = "";
    //    var MainItem = AllSelpoNO[j];
    //    $('.cPoNo').each(function () {
    //        Values = $(this).val();
    //        if (Values = MainItem) {
    //            $(":checkbox[value='" + Values + "']").attr("checked", true);
    //            if (disStatus == 1)
    //                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
    //        }
    //    });
    //}


    var AllSelItem = AllItemBreakup.split(',');
    $('.cItemDescription').each(function () {
        Values = $(this).val();
        if (jQuery.inArray(Values, AllSelItem) !== -1) {
            $(":checkbox[value='" + Values + "']").attr("checked", true);
            if (disStatus == 1)
                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
        } else {
            $(":checkbox[value='" + Values + "']").removeAttr("checked");
            $(":checkbox[value='" + Values + "']").removeAttr("disabled");
        }
    });

    //for (var j = 0; j <= AllSelItem.length; j++) {
    //    var Values = "";
    //    var MainItem = AllSelItem[j];
    //    $('.cItemDescription').each(function () {
    //        Values = $(this).val();
    //        if (Values = MainItem) {
    //            $(":checkbox[value='" + Values + "']").attr("checked", true);
    //            if (disStatus == 1)
    //                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
    //        }
    //    });
    //}


    var AllSelEDPNo = AllEDPNOBreakup.split(',');
    //for (var j = 0; j <= AllSelEDPNo.length; j++) {
    //    var Values = "";
    //    var MainItem = AllSelEDPNo[j];
    //    $('.cEDPNo').each(function () {
    //        Values = $(this).val();
    //        if (Values = MainItem) {
    //            $(":checkbox[value='" + Values + "']").attr("checked", true);
    //            if (disStatus == 1)
    //                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
    //        }
    //    });
    //}


    $('.cEDPNo').each(function () {
        Values = $(this).val();
        if (jQuery.inArray(Values, AllSelEDPNo) !== -1) {
            $(":checkbox[value='" + Values + "']").attr("checked", true);
            if (disStatus == 1)
                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
        }
        else {
            $(":checkbox[value='" + Values + "']").removeAttr("checked");
            $(":checkbox[value='" + Values + "']").removeAttr("disabled");
        }
    });




    var AllStyle = AllStyleBreakup.split(',');
    $('.cStyleNo').each(function () {
        Values = $(this).val();
        if (jQuery.inArray(Values, AllStyle) !== -1) {
            $(":checkbox[value='" + Values + "']").attr("checked", true);
            if (disStatus == 1)
                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
        }
        else {
            $(":checkbox[value='" + Values + "']").removeAttr("checked");
            $(":checkbox[value='" + Values + "']").removeAttr("disabled");
        }
    });

    //for (var j = 0; j <= AllStyle.length; j++) {
    //    var Values = "";
    //    var MainItem = AllStyle[j];
    //    $('.cStyleNo').each(function () {
    //        Values = $(this).val();
    //        if (Values = MainItem) {
    //            $(":checkbox[value='" + Values + "']").attr("checked", true);
    //            if (disStatus == 1)
    //                $(":checkbox[value='" + Values + "']").attr("disabled", "disabled");
    //        }
    //    });
    //}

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

        enctype: 'multipart/form-data',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {



            if (CountFileAppend > 0) {

                $.ajax({
                    url: "PIUploader_Handler.ashx",
                    type: "POST",
                    contentType: false,
                    processData: false,
                    data: test,
                    success: function (result) {

                        if (result == '0')
                            alert('Some error occur to file attachment please try again !');
                        else {
                            alert('Record Saved successfully ! ');
                            BindFabricBom();
                            return;
                        }
                    },
                    error: function (err) {
                        alert(err.statusText);
                    }
                });

            }
            else {
                alert('Record Saved successfully ! ');
                BindFabricBom();
                return;
            }

            test = new FormData();
            CountFileAppend = 0;



        }
    });
}
function GetMainGridData() {
    var GridJdata = new Array();

    var idDetails = jQuery("#GridFabric").getDataIDs();
    if (idDetails.length > 0) {
        for (var j = 0; j < idDetails.length; j++) {

            var Days = $('#lblFabricDays-' + idDetails[j]).text();

            GridJdata[j] = {
                "FabricID": $('#GridFabric').jqGrid('getCell', idDetails[j], 'FabricID')
                , "PrintID": $('#GridFabric').jqGrid('getCell', idDetails[j], 'PrintID')
                , "ColorID": $('#GridFabric').jqGrid('getCell', idDetails[j], 'ColorID')
                , "Quality": $('#GridFabric').jqGrid('getCell', idDetails[j], 'QualityID')
                , "WIDTH": $('#GridFabric').jqGrid('getCell', idDetails[j], 'width')
                , "GreyWIDTH": $('#GridFabric').jqGrid('getCell', idDetails[j], 'greyWidth')
                , "Iunit": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Iunit')
                , "PUnit": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Punit')
                , "DaysType": $('#lblDaysType-' + idDetails[j]).text()
                , "fabric_type": $('#GridFabric').jqGrid('getCell', idDetails[j], 'fabric_type')
                , "purchase_type": $('#GridFabric').jqGrid('getCell', idDetails[j], 'purchase_typeID')
                , "required_for": $('#GridFabric').jqGrid('getCell', idDetails[j], 'required_FOR')
                , "Sample_avg": $('#GridFabric').jqGrid('getCell', idDetails[j], 'sample_avg')
                , "revised_cutting_avg": $('#GridFabric').jqGrid('getCell', idDetails[j], 'revised_cutting_avg')
                , "Final_Avg": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Final_Avg')
                , "Authorised_By": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Authorised_ByID')
                , "Cutting_avg": $('#GridFabric').jqGrid('getCell', idDetails[j], 'cutting_avg')
                , "Rate": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Rate')
                , "Value": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Value')
                , "PCD": $('#GridFabric').jqGrid('getCell', idDetails[j], 'PCD')
                , "FabricDays": Days
                , "RIH": $('#lblDaysType-' + idDetails[j]).text()
                , "fabric_processed": $('#GridFabric').jqGrid('getCell', idDetails[j], 'fabric_processed')
                , "Remark": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Fab_Remark')
                , "ApprovalDate": $('#GridFabric').jqGrid('getCell', idDetails[j], 'approval_date')
                , "ApprovalReQuirement": $('#GridFabric').jqGrid('getCell', idDetails[j], 'approval_req')
                , "Style_Ref_id": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Style_Ref_id')
                , "Style": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Style')
                , "Style_Fab_Acc_ID": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Style_Fab_Acc_ID')
                , "RowID": $('#GridFabric').jqGrid('getCell', idDetails[j], 'ROWID')
                , "RowColor": $('#GridFabric').jqGrid('getCell', idDetails[j], 'RowColor')
                , "PrintReq": $('#GridFabric').jqGrid('getCell', idDetails[j], 'printreq')
                , "ColorReq": $('#GridFabric').jqGrid('getCell', idDetails[j], 'colReq')
                , "SizeBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Size_Break')
                , "FabaccBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Edpbreakup1')
                , "Consumption": $('#GridFabric').jqGrid('getCell', idDetails[j], 'consumption')
                , "ConsumptionOn": $('#GridFabric').jqGrid('getCell', idDetails[j], 'consumption_on')
                , "Process": $('#GridFabric').jqGrid('getCell', idDetails[j], 'process')
                , "AllSizeData": $('#GridFabric').jqGrid('getCell', idDetails[j], 'AllSizeData')
                , "AllColorBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'AllColorBreakup')
                , "AllPrintBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'AllPrintBreakup')
                , "AllCountryBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'AllCountryBreakup')
                , "AllPONOBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'AllPONOBreakup')
                , "AllItemBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'AllItemBreakup')
                , "AllEDPNOBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'AllEDPNOBreakup')
                , "AllStyleBreakup": $('#GridFabric').jqGrid('getCell', idDetails[j], 'AllStyleBreakup')
                , "Update": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Update')
                , "FFin_Width": $('#GridFabric').jqGrid('getCell', idDetails[j], 'FFin_Width')
                , "GSM_Start": $('#GridFabric').jqGrid('getCell', idDetails[j], 'GSM_Start')
                , "GSM_End": $('#GridFabric').jqGrid('getCell', idDetails[j], 'GSM_End')
                , "FabricContent": $('#GridFabric').jqGrid('getCell', idDetails[j], 'FabricContent')
                , "Lab_Test": $('#GridFabric').jqGrid('getCell', idDetails[j], 'Lab_Test')
                , "TexturedType": $('#GridFabric').jqGrid('getCell', idDetails[j], 'TexturedType')
                , "b_mrk_wst": $('#GridFabric').jqGrid('getCell', idDetails[j], 'b_mrk_wst')
            }
        }

    }
    return GridJdata;

}
$(document).click(function (e) {
    $("#Clone1").remove();
    $('.dropdown-content').hide();
});
function ExpandDropdown(DDlCtrl, TxtCtrl) {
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
        // $("#_BtnImport").hide();
        // $("#_BtnExport").hide();
        $('#btnCopyRow').hide();
        $(":input").attr("disabled", "disabled");

        $(".CBreakColour").removeAttr("disabled");
        $(".cPrint").removeAttr("disabled");
        $(".cCountry").removeAttr("disabled");
        $(".cPoNo").removeAttr("disabled");
        $(".cItemDescription").removeAttr("disabled");
        $(".cEDPNo").removeAttr("disabled");
        $(".cStyleNo").removeAttr("disabled");
        $(".cRate").removeAttr("disabled");
    }
    else {
        $("#AddNew").show();
        $("#BtnFinalSave").show();
        $("#btnReset").show();
        $("#btnDelete").show();
        $("#BtnAdd").show();
        // $("#_BtnImport").show();
        // // $("#_BtnExport").show();
        $('#btnCopyRow').show();
        $(":input").removeAttr("disabled");
    }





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
    var idDetails = jQuery("#GridFabric").getDataIDs();
    var Check = 0;
    var SelRowId = $("#HGridrowId").val();

    for (var j = 0; j < idDetails.length; j++) {

        if (SelRowId == 0 || idDetails[j] != SelRowId) {

            var FabricID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'FabricID');
            var PrintID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'PrintID');
            var ColorID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'ColorID');
            var QualityID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'QualityID');
            var purchase_typeID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'purchase_typeID');
            var ReqFor = $('#GridFabric').jqGrid('getCell', idDetails[j], 'required_FOR');
            var ProcessVal = $('#GridFabric').jqGrid('getCell', idDetails[j], 'ProcessVal');
            var cutting_avg = parseFloat($('#GridFabric').jqGrid('getCell', idDetails[j], 'cutting_avg'));
            var fabric_processed = parseFloat($('#GridFabric').jqGrid('getCell', idDetails[j], 'fabric_processed'));

            var CFabricID = $('#DDLFabric').find('option:selected').val();
            var CPrintID = $('#DDLPrint').find('option:selected').val();
            var CColorID = $('#DDLColour').find('option:selected').val();
            var CQualityID = $('#DDLQuality').find('option:selected').val();
            var Cpurchase_typeID = $('#DDLPurchaseType').find('option:selected').val();
            var CReqFor = $('#DDLReqFor').find('option:selected').text();
            var CProcess = $('#DDLProcess').find('option:selected').text();
            var Ccutting_avg = parseFloat($("#txtSampleCuttAvg").val());
            var CDDLProcessType = $('#DDLProcessType').find('option:selected').text();

            if (CFabricID == FabricID && PrintID == CPrintID && ColorID == CColorID && QualityID == CQualityID
                && purchase_typeID == Cpurchase_typeID && ReqFor == CReqFor && ProcessVal == CProcess
                && cutting_avg == Ccutting_avg && fabric_processed == CDDLProcessType) {
                Check = 1;
                break;
            }
        }
    }
    if (Check != 0) {
        alert('Record already exists ! Please try another !');
        return false;
    }

}
function ValidateFinalSave() {
    var idDetails = jQuery("#GridFabric").getDataIDs();
    if (idDetails.length <= 0) {
        alert('No Record to save !');
        return false;
    }

    var Check = 0;


    for (var j = 0; j < idDetails.length; j++) {


        var FabricID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'FabricID');
        var PrintID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'PrintID');
        var ColorID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'ColorID');
        var QualityID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'QualityID');
        var purchase_typeID = $('#GridFabric').jqGrid('getCell', idDetails[j], 'purchase_typeID');
        var ReqFor = $('#GridFabric').jqGrid('getCell', idDetails[j], 'required_FOR');
        var ProcessVal = $('#GridFabric').jqGrid('getCell', idDetails[j], 'ProcessVal');
        var cutting_avg = parseFloat($('#GridFabric').jqGrid('getCell', idDetails[j], 'cutting_avg'));
        var fabric_processed = parseFloat($('#GridFabric').jqGrid('getCell', idDetails[j], 'fabric_processed'));

        for (var K = 0; K < idDetails.length; K++) {
            if (j == K)
                continue;

            var CFabricID = $('#GridFabric').jqGrid('getCell', idDetails[K], 'FabricID');
            var CPrintID = $('#GridFabric').jqGrid('getCell', idDetails[K], 'PrintID');
            var CColorID = $('#GridFabric').jqGrid('getCell', idDetails[K], 'ColorID');
            var CQualityID = $('#GridFabric').jqGrid('getCell', idDetails[K], 'QualityID');
            var Cpurchase_typeID = $('#GridFabric').jqGrid('getCell', idDetails[K], 'purchase_typeID');
            var CReqFor = $('#GridFabric').jqGrid('getCell', idDetails[K], 'required_FOR');
            var CProcess = $('#GridFabric').jqGrid('getCell', idDetails[K], 'ProcessVal');
            var Ccutting_avg = parseFloat($('#GridFabric').jqGrid('getCell', idDetails[K], 'cutting_avg'));
            var Cfabric_processed = parseFloat($('#GridFabric').jqGrid('getCell', idDetails[K], 'fabric_processed'));

            if (CFabricID == FabricID && PrintID == CPrintID && ColorID == CColorID && QualityID == CQualityID && purchase_typeID == Cpurchase_typeID
                && ReqFor == CReqFor && ProcessVal == CProcess && cutting_avg == Ccutting_avg && fabric_processed == Cfabric_processed) {
                Check = 1;
                break;
            }
        }

        if (Check == 1) {
            alert('Duplicate Record Found ! Please Check');
            return false;
        }



    }
}
function BindExportBuyer() {
    var FilterText = ($("#_txtBuyer").val() == "-Select-" ? "" : $("#_txtBuyer").val());
    var JKeyNumber = $("#lblKeynumber").text();
    var Jtype = $("#BtnExport").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindExportBuyer",

            contentType: "application/json; charset=utf-8",
            data: { FilterText: JSON.stringify(FilterText), JKeyNumber: JSON.stringify(JKeyNumber), type: JSON.stringify(Jtype) },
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
    var JKeyNumber = $("#lblKeynumber").text();
    var Jtype = $("#BtnExport").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindExportStyle",

            contentType: "application/json; charset=utf-8",
            data: { AllBuyer: JSON.stringify(AllBuyer), FilterText: JSON.stringify(FilterText), JKeyNumber: JSON.stringify(JKeyNumber), type: JSON.stringify(Jtype) },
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
    var JKeyNumber = $("#lblKeynumber").text();
    var Jtype = $("#BtnExport").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindExportKeyNo",
            contentType: "application/json; charset=utf-8",
            data: {
                AllBuyer: JSON.stringify(AllBuyer), AllStyle: JSON.stringify(AllStyle), FilterText: JSON.stringify(FilterText),
                JKeyNumber: JSON.stringify(JKeyNumber), type: JSON.stringify(Jtype)
            },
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
function ExportBOMData(ImportExport, FabId, PrintId, ColourId, QualityId) {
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
                StyleFabAccId: JSON.stringify(StyleFabAccId), StyleRefId: JSON.stringify(StyleRefId), KeyNos: JSON.stringify(AllKeyNumber),
                ImportExport: JSON.stringify(ImportExport), CurrKeyNo: JSON.stringify(CurrKeyNo), CompCode: JSON.stringify(CompCode),
                FabId: JSON.stringify(FabId), PrintId: JSON.stringify(PrintId), ColourId: JSON.stringify(ColourId), QualityId: JSON.stringify(QualityId)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                if (parseInt(response.d) > 0) {
                    if (ImportExport == '0') {
                        alert('Record Imported successfully !');
                        BindFabricBom();
                    }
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
    var idDetails = jQuery("#GridFabric").getDataIDs();
    var CurrRow = j + 1;
    var AllStyle_Ref_id = "";
    var AllStyle_Fab_Acc_ID = "";
    for (var j = 0; j < idDetails.length; j++) {

        var ids = idDetails[j];
        var Checked = $("#ChkSelect-" + ids).is(':checked');
        if (Checked) {
            AllStyle_Ref_id += $('#GridFabric').jqGrid('getCell', ids, 'Style_Ref_id') + ',';
            AllStyle_Fab_Acc_ID += $('#GridFabric').jqGrid('getCell', ids, 'Style_Fab_Acc_ID') + ',';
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
        colNames: ['', 'Fabric', 'Print', 'Colour', 'Quality', 'Cut', 'Grey', 'Fabric</br>Type', 'Sample</br>Avg'
            , 'Process</br>Type', 'Process'
            , 'Cons.', 'Purchase', '	Purchase</br>Type', 'Required For', 'RIHDaysType /Days', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', ''
            , '', '', '', '', '', '', '', '', '', '', '', '', '',
            '', '', '', ''],
        colModel: [

            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkImportItem },
            { name: 'fabric', index: 'fabric', align: 'Left', width: 70 },
            { name: 'print', index: 'print', align: 'Left', width: 70 },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 70 },
            { name: 'quality', index: 'quality', align: 'Left', width: 60 },
            { name: 'width', index: 'width', align: 'right', width: 20 },
            { name: 'greyWidth', index: 'greyWidth', align: 'right', width: 20, hidden: true },
            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 30, hidden: true },
            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 30 },
            { name: 'fabric_processed', index: 'fabric_processed', align: 'Left', width: 40, hidden: true },
            { name: 'ProcessVal', index: 'ProcessVal', align: 'Left', width: 40, hidden: true },
            { name: 'ConsumptionUnit', index: 'ConsumptionUnit', align: 'Left', width: 25 },
            { name: 'Punitval', index: 'Punitval', align: 'Left', width: 40, hidden: true },
            { name: 'Purchase_Type', index: 'purchase_type', align: 'Left', width: 40 },
            { name: 'required_FOR', index: 'required_FOR', align: 'Left', width: 60 },
            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, hidden: true },
            { name: 'FabricID', index: 'FabricID', hidden: true },
            { name: 'Style_Fab_Acc_ID', index: 'Style_Fab_Acc_ID', hidden: true },
            { name: 'Style_Ref_id', index: 'Style_Ref_id', hidden: true },
            { name: 'PrintID', index: 'PrintID', hidden: true },
            { name: 'ColorID', index: 'ColorID', hidden: true },
            { name: 'QualityID', index: 'QualityID', hidden: true },
            { name: 'Punit', index: 'Punit', hidden: true },
            { name: 'purchase_typeID', index: 'purchase_typeID', hidden: true },
            { name: 'Authorised_ByID', index: 'Authorised_ByID', hidden: true },
            { name: 'Fab_Remark', index: 'Fab_Remark', hidden: true },
            { name: 'approval_date', index: 'approval_date', hidden: true, formatter: 'date', },
            { name: 'PCD', index: 'PCD', hidden: true },
            { name: 'Value', index: 'Value', hidden: true },
            { name: 'Rate', index: 'Rate', hidden: true },
            { name: 'Final_Avg', index: 'Final_Avg', hidden: true },
            { name: 'approval_req', index: 'approval_req', hidden: true },
            { name: 'Iunit', index: 'Iunit', hidden: true },
            { name: 'RowColor', index: 'RowColor', hidden: true },
            { name: 'Row', index: 'Row', hidden: true },
            { name: 'ROWID', index: 'ROWID', hidden: true },
            { name: 'revised_cutting_avg', index: 'revised_cutting_avg', hidden: true },
            { name: 'consumption_on', index: 'consumption_on', hidden: true },
            { name: 'consumption', index: 'consumption', hidden: true },
            { name: 'process', index: 'process', hidden: true },
            { name: 'Fab_Processed', index: 'Fab_Processed', hidden: true },
            { name: 'FabricDays', index: 'FabricDays', hidden: true },
            { name: 'Size_Break', index: 'Size_Break', hidden: true },
            { name: 'sample_avg', index: 'sample_avg', hidden: true },
            { name: 'printreq', index: 'printreq', hidden: true },
            { name: 'colReq', index: 'colReq', hidden: true },
            { name: 'Edpbreakup1', index: 'Edpbreakup1', hidden: true },
            { name: 'required_FOR', index: 'required_FOR', hidden: true },

        ],
        height: 180,
        width: 650,
        rowNum: 20,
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

    var IdGridMain = jQuery("#GridFabric").getDataIDs();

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

            //  if (j == k)
            //      return;

            var MainFabricID = $('#GridFabric').jqGrid('getCell', MainId, 'FabricID');
            var MainPrintID = $('#GridFabric').jqGrid('getCell', MainId, 'PrintID');
            var MainColorID = $('#GridFabric').jqGrid('getCell', MainId, 'ColorID');
            var MainQualityID = $('#GridFabric').jqGrid('getCell', MainId, 'QualityID');

            var Mainfabric = $('#GridFabric').jqGrid('getCell', MainId, 'fabric');
            var Mainprint = $('#GridFabric').jqGrid('getCell', MainId, 'print');
            var MainColour = $('#GridFabric').jqGrid('getCell', MainId, 'Colour');
            var Mainquality = $('#GridFabric').jqGrid('getCell', MainId, 'quality');

            var ShowItem = Mainfabric + ' ' + Mainprint + ' ' + MainColour + ' ' + Mainquality;


            if (IFabricID == MainFabricID && IPrintID == MainPrintID && IColorID == MainColorID && IQualityID == MainQualityID) {
                alert('Item  ' + ShowItem + ' ' + 'is Duplicate it can`t be import !');
                return false;
            }
        }

        var NoOfTime = parseInt($("#TxtNoOfTimerepeat").val());

        var IdGridMain = jQuery("#GridFabric").getDataIDs();

        var CurrRow = parseInt(IdGridMain.length) + 1;

        for (var M = 0; M < NoOfTime; M++) {

            GridJdata[Arrindex] = {

                "fabric": $('#GrdImportableItem').jqGrid('getCell', ids, 'fabric')
                , "print": $('#GrdImportableItem').jqGrid('getCell', ids, 'print')
                , "Colour": $('#GrdImportableItem').jqGrid('getCell', ids, 'Colour')
                , "quality": $('#GrdImportableItem').jqGrid('getCell', ids, 'quality')
                , "width": $('#GrdImportableItem').jqGrid('getCell', ids, 'width')
                , "greyWidth": $('#GrdImportableItem').jqGrid('getCell', ids, 'greyWidth')
                , "fabric_type": $('#GrdImportableItem').jqGrid('getCell', ids, 'fabric_type')
                , "cutting_avg": $('#GrdImportableItem').jqGrid('getCell', ids, 'cutting_avg')
                , "fabric_processed": $('#GrdImportableItem').jqGrid('getCell', ids, 'fabric_processed')
                , "ProcessVal": $('#GrdImportableItem').jqGrid('getCell', ids, 'ProcessVal')
                , "ConsumptionUnit": $('#GrdImportableItem').jqGrid('getCell', ids, 'ConsumptionUnit')
                , "Punitval": $('#GrdImportableItem').jqGrid('getCell', ids, 'Punitval')
                , "Purchase_Type": $('#GrdImportableItem').jqGrid('getCell', ids, 'Purchase_Type')
                , "required_FOR": $('#GrdImportableItem').jqGrid('getCell', ids, 'required_FOR')
                , "DaysType": $('#GrdImportableItem').jqGrid('getCell', ids, 'DaysType')
                , "FabricID": $('#GrdImportableItem').jqGrid('getCell', ids, 'FabricID')
                , "Style_Fab_Acc_ID": 0// $('#GrdImportableItem').jqGrid('getCell', ids, 'Style_Fab_Acc_ID')
                , "Style_Ref_id": 0//$('#GrdImportableItem').jqGrid('getCell', ids, 'Style_Ref_id')
                , "PrintID": $('#GrdImportableItem').jqGrid('getCell', ids, 'PrintID')
                , "ColorID": $('#GrdImportableItem').jqGrid('getCell', ids, 'ColorID')
                , "QualityID": $('#GrdImportableItem').jqGrid('getCell', ids, 'QualityID')
                , "Punit": $('#GrdImportableItem').jqGrid('getCell', ids, 'Punit')
                , "purchase_typeID": $('#GrdImportableItem').jqGrid('getCell', ids, 'purchase_typeID')
                , "Authorised_ByID": $('#GrdImportableItem').jqGrid('getCell', ids, 'Authorised_ByID')
                , "Fab_Remark": $('#GrdImportableItem').jqGrid('getCell', ids, 'Fab_Remark')
                , "approval_date": $('#GrdImportableItem').jqGrid('getCell', ids, 'approval_date')
                , "PCD": $('#GrdImportableItem').jqGrid('getCell', ids, 'PCD')
                , "Value": $('#GrdImportableItem').jqGrid('getCell', ids, 'Value')
                , "Rate": $('#GrdImportableItem').jqGrid('getCell', ids, 'Rate')
                , "Final_Avg": $('#GrdImportableItem').jqGrid('getCell', ids, 'Final_Avg')
                , "approval_req": $('#GrdImportableItem').jqGrid('getCell', ids, 'approval_req')
                , "Iunit": $('#GrdImportableItem').jqGrid('getCell', ids, 'Iunit')
                , "RowColor": $('#GrdImportableItem').jqGrid('getCell', ids, 'RowColor')
                , "Row": CurrRow
                , "ROWID": 0//$('#GrdImportableItem').jqGrid('getCell', ids, 'ROWID')
                , "revised_cutting_avg": $('#GrdImportableItem').jqGrid('getCell', ids, 'revised_cutting_avg')
                , "consumption_on": $('#GrdImportableItem').jqGrid('getCell', ids, 'consumption_on')
                , "consumption": $('#GrdImportableItem').jqGrid('getCell', ids, 'consumption')
                , "ProcessSTYLENO": ""
                , "Fab_ProcessedSTYLENO": ""
                , "process": $('#GrdImportableItem').jqGrid('getCell', ids, 'process')
                , "Fab_Processed": $('#GrdImportableItem').jqGrid('getCell', ids, 'Fab_Processed')
                , "FabricDays": $('#GrdImportableItem').jqGrid('getCell', ids, 'FabricDays')
                , "Size_Break": false //$('#GrdImportableItem').jqGrid('getCell', ids, 'Size_Break')
                , "sample_avg": $('#GrdImportableItem').jqGrid('getCell', ids, 'sample_avg')
                , "colReq": 0
                , "printreq": 0
                , "Edpbreakup1": $('#GrdImportableItem').jqGrid('getCell', ids, 'Edpbreakup1')
                , "required_FOR": $('#GrdImportableItem').jqGrid('getCell', ids, 'required_FOR')
                , "AllSizeData": ""
                , "AllColorBreakup": ""
                , "AllPrintBreakup": ""
                , "AllCountryBreakup": ""
                , "AllPONOBreakup": ""
                , "AllItemBreakup": ""
                , "AllEDPNOBreakup": ""
                , "AllStyleBreakup": ""
                , "CountReq": 0
                , "KeyStatus": 0
                , "SamePremises": 1
                , "PIStyle_Fab_ID": 0
                , "CountPO": 0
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

function LinkToUploadPI(cellvalue, options, rowObject) {
    // if (rowObject.Style_Fab_Acc_ID == '') {
    //     return '';
    // }
    var strData = "";
    var SamePremises = $("#HSamePremises").val();

    if (rowObject.Purchase_Type.toUpperCase() == 'LOCAL')
        return 'N/A';

    if (rowObject.PIStyle_Fab_ID != '0') {

        strData = '<div id="divUploadPI-' + options.rowId + '"><a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" onclick="OpenImage(' + options.rowId + ')"><font color="green">Download</font></a>';

        if (SamePremises == "1") {
            strData += ' <a href="javascript:void(0)" id="ArecImage1-' + options.rowId + '" onclick="RemoveImageConfirm(' + options.rowId + ')"><font color="red">Remove</font></a>';
        }
        strData += '</div > ';
        return strData;

    } else {
        return '<div id="divUploadPI-' + options.rowId + '"><label class="myLabel"><input type="file" id="Img' + options.rowId + '" class="ImgeC" onchange="UploadPI(' + options.rowId + ')"/><span id="Spn' + options.rowId + '">Upload</span></label></div>';
    }
}
function UploadPI(id) {

    var fileUpload = $("#Img" + id).get(0);
    var files = fileUpload.files;

    var extension = files[0].name.replace(/^.*\./, '');
    if (extension === 'pdf' || extension === 'jpg' || extension === 'jpeg' || extension === 'png' || extension === 'doc' || extension === 'docx') {

    }
    else {
        alert('File is not compatible ! select (pdf/jpg/jpeg/png/doc) type of file.');
        return;
    }

    $("#Spn" + id).text('Attached');
    $("#Spn" + id).attr('title', 'File has been Attached !');

    $("#Spn" + id).css("color", "green");

    var KeyNo = $('#lblKeynumber').text()
    var fabric = $('#GridFabric').jqGrid('getCell', id, 'FabricID');
    var print = $('#GridFabric').jqGrid('getCell', id, 'PrintID');
    var Colour = $('#GridFabric').jqGrid('getCell', id, 'ColorID');
    var quality = $('#GridFabric').jqGrid('getCell', id, 'QualityID');
    var width = $('#GridFabric').jqGrid('getCell', id, 'width');
    var fabric_type = $('#GridFabric').jqGrid('getCell', id, 'fabric_type');
    var cutting_avg = $('#GridFabric').jqGrid('getCell', id, 'cutting_avg');
    var fabric_processed = $('#GridFabric').jqGrid('getCell', id, 'Fab_Processed');
    var ProcessVal = $('#GridFabric').jqGrid('getCell', id, 'ProcessVal');
    var ConsumptionUnit = $('#GridFabric').jqGrid('getCell', id, 'ConsumptionUnit');
    var Punitval = $('#GridFabric').jqGrid('getCell', id, 'Punit');
    var Purchase_Type = $('#GridFabric').jqGrid('getCell', id, 'purchase_typeID');
    var required_FOR = $('#GridFabric').jqGrid('getCell', id, 'required_FOR');
    var Iunit = $('#GridFabric').jqGrid('getCell', id, 'Iunit');
    var process = $('#GridFabric').jqGrid('getCell', id, 'process');
    fabric_processed = (fabric_processed == true ? 1 : 0);

    var Style_Fab_Acc_ID = $('#GridFabric').jqGrid('getCell', id, 'Style_Fab_Acc_ID');


    var item = KeyNo + '$' + fabric + '$' + print + '$' + Colour + '$' + quality + '$' + width + '$' + fabric_type + '$'
        + cutting_avg + '$' + fabric_processed + '$' + ProcessVal + '$' + ConsumptionUnit + '$' + Punitval + '$' + Iunit +
        '$' + Purchase_Type + '$' + required_FOR + '$' + process + '$' + Style_Fab_Acc_ID + '$' + extension + '$';

    test.append(files[0].name, files[0], item);

    CountFileAppend += 1;

    //$.ajax({
    //    url: "PIUploader_Handler.ashx?Style_Fab_Acc_ID=" + Style_Fab_Acc_ID + "&extension=" + extension + "",
    //    type: "POST",
    //    contentType: false,
    //    processData: false,
    //    data: test,
    //    success: function (result) {
    //        alert('PI attached Successfully !');
    //    },
    //    error: function (err) {
    //        alert(err.statusText);
    //    }
    //});

}
function OpenImage(RowId) {

    var idDetails = jQuery("#GridFabric").getDataIDs();
    var PIStyle_Fab_ID = $('#GridFabric').jqGrid('getCell', RowId, 'PIStyle_Fab_ID');
    //var FileExtension = $('#GridFabric').jqGrid('getCell', RowId, 'FileExtension');
    window.open("ShowPI.ashx?ImgID=" + PIStyle_Fab_ID);
}
function RemoveImageConfirm(RowId) {
    if (confirm("Are You Sure To Remove!") == true) {
        RemoveImage(RowId);
    }
}
function RemoveImage(RowId) {
    var PIStyle_Fab_ID = $('#GridFabric').jqGrid('getCell', RowId, 'PIStyle_Fab_ID');

    var strData = '<label class="myLabel"><input type="file" id="Img' + RowId + '" class="ImgeC" onchange="UploadPI(' + RowId + ')"/><span id="Spn' + RowId + '">Upload</span></label>';

    $.ajax(
        {
            type: "GET",
            url: URL + "/RemoveImage",
            contentType: "application/json; charset=utf-8",
            data: {
                PIStyle_Fab_ID: JSON.stringify(PIStyle_Fab_ID)
            },
            dataType: "json",
            async: false,
            success: function (response) {
                if (parseFloat(response.d) > 0) {
                    $("#divUploadPI-" + RowId).html(strData)
                    alert("PI Removed Successfully...");
                }
                else
                    alert("Something Went Wrong...");
            },
            failure: function (errMsg) {
                alert("Something Went Wrong...");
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

    //var Ctrl = parent.document.getElementById('MasterLoginName');
    //if (Ctrl === null) {
    //    var Check = CheckSession();
    //    var number = Check.replace(/[^0-9]/g, '')
    //    return;
    //}

    //var JQLoginName = parent.document.getElementById('MasterLoginName').value;
    //var JUID = parent.document.getElementById('MasterUID').value;
    //var JUserProfile = parent.document.getElementById('MasterUserProfile').value;
    //var JmFlag = parent.document.getElementById('MastermFlag').value;
    //var JPremisesR = parent.document.getElementById('MasterPremisesR').value;
    //var JCookieConnection = parent.document.getElementById('MasterCookieConnection').value;
    //var JCompanyName = parent.document.getElementById('MasterCompanyName').value;
    //var JCompanyID = parent.document.getElementById('MasterCompanyID').value;
    //var JCompanyUnit = parent.document.getElementById('MasterCompanyUnit').value;
    //var JPrmisesID = parent.document.getElementById('MasterPrmisesID').value;
    //var UserGroupPremises = parent.document.getElementById('MasterGroupPremises').value;

    //return $.ajax(
    // {
    //      type: "GET",
    //      url: "/MainMasterPageJS.aspx/CountSession",
    //      contentType: "application/json; charset=utf-8",
    //      data: {
    //          UID: JSON.stringify(JUID), MS_LoginName: JSON.stringify(JQLoginName), UserProfile: JSON.stringify(JUserProfile), mFlag: JSON.stringify(JmFlag)
    //          , PremisesR: JSON.stringify(JPremisesR), CookieConnection: JSON.stringify(JCookieConnection), CompanyName: JSON.stringify(JCompanyName)
    //          , CompanyID: JSON.stringify(JCompanyID), CompanyUnit: JSON.stringify(JCompanyUnit), PrmisesID: JSON.stringify(JPrmisesID)
    //          , UserGroupPremises: JSON.stringify(UserGroupPremises)
    //      },
    //      dataType: "json",
    //      async: false,
    //      success: function (response) {

    //          if (response.d == 0) {
    //              alert("Session Expired.Please Re-Login ...");
    //              //   logOut();
    //          }
    //      },
    //      failure: function (errMsg) {
    //          $('#errorMessage').text(errMsg);
    //      }
    // }).responseText;

}
function OpenProcessList(JStyle_Fab_Acc_ID) {

    $('#GrdProcessList').jqGrid('GridUnload');
    $("#GrdProcessList").jqGrid({
        url: URL + "/BindProcessList",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { JStyle_Fab_Acc_ID: JStyle_Fab_Acc_ID },

        colNames: ['Process', 'Print', 'Colour', 'Width'],
        colModel: [

            { name: 'PROCESS_TYPE', index: 'PROCESS_TYPE', width: 350, align: 'left', editable: false, search: false },
            { name: 'Print', index: 'Print', width: 80, align: 'left', editable: false, search: false, hidden: true },
            { name: 'Colour', index: 'Colour', width: 90, align: 'left', editable: false, search: false, hidden: true },
            { name: 'Width', index: 'Width', width: 40, align: 'right', search: false, hidden: true },


        ],
        viewrecords: true,
        height: 100,
        width: 350,
        rowNum: 200,
        rowList: [200, 400],
        sortorder: 'desc',
        multiSearch: false,
        gridview: true,
        ignoreCase: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
    });

    $("#DvProcessList").dialog({
        autoOpen: true,
        modal: true,
        width: 400,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        title: 'Process List',
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}