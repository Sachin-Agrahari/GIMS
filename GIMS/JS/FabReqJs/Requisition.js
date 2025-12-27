jQuery.fn.multiselect = function () {
    $(this).each(function () {
        var checkboxes = $(this).find("input:checkbox");
        checkboxes.each(function () {
            var checkbox = $(this);
            // Highlight pre-selected checkboxes
            if (checkbox.prop("checked"))
                checkbox.parent().addClass("multiselect-on");
            // Highlight checkboxes that the user selects
            checkbox.click(function () {
                if (checkbox.prop("checked"))
                    checkbox.parent().addClass("multiselect-on");
                else
                    checkbox.parent().removeClass("multiselect-on");
            });
        });
    });
};
$(document).ready(function () {
    $("input:text").focus(function () { $(this).select(); });
    CheckSession();
    BindBuyer();
    BindFabsupply();
    BindPofrom("");
    BindReNo();
    Bindfabric();
    BindReqNumber();
    BindAuthorizeBy();
    BindApprovRemark();
    var FirstGrid = 0;
    $("#btn_Search").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        SearchPupopRequisition();
        BindSearchBoxGrid();
    })
    $("#btnclosesearch").click(function () {
        $('#SearchDiv').dialog('close');
    })
    //$("#BtnchangeData").click(function () {
    /////    StyleWiseBreakup();
    //});
    //search text in style
    $("#txtstylesearch").keyup(function () {
        // Retrieve the input field text and reset the count to zero
        var filter = $(this).val(), count = 0;
        // Loop through the comment list
        $("label").each(function () {

            // If the list item does not contain the text phrase fade it out
            if ($(this).text().search(new RegExp(filter, "i")) < 0) {
                $(this).fadeOut();
                // Show the list item if the phrase matches and increase the count by 1
            } else {
                $(this).show();
                count++;
            }
        });
        // Update the count
        //  var numberItems = count;
        // $("#filter-count").text("Number of Comments = " + count);
    });
    //search Keynumber 
    $("#txtsearchkeynum").keyup(function () {
        var filter = $(this).val(), count = 0;
        $("label").each(function () {
            if ($(this).text().search(new RegExp(filter, "i")) < 0) {
                $(this).fadeOut();
            } else {
                $(this).show();
                count++;
            }
        });
    });
    $('#txtextra').bind('keyup change', function () {
        // alert("")
        if (this.value.length > 0) {
            $('.tblExpand').slideDown();
        }
        else {
            $('.tblExpand').slideUp();
        }
    });
    //Style Change Event    
    var allselvalue = "";
    $("#SelStyle").change(function () {
        $("input[name='Stylen']:checked").each(function () {
            var selectedval = $(this).val();
            var selectedTxt = $(this).parent().text();
            $('#SelectCheckValue').append('<label><input type="checkbox" name="SelectedStyle"  value=' + selectedval + ' Checked=true  />' + selectedTxt + '<br/></label> ');
            $(this).parent().remove();
            allselvalue = allselvalue + selectedval + ",";
        })
        $('#txtStyle').val('' + GetSelectedStyle() + '');


        FirstGrid = 1;
    })
    $("#SelectCheckValue").change(function () {
        var allselStyle = "";
        var allselvalue = "";
        $("input[name='SelectedStyle']").each(function () {
            var selectedval = $(this).val();
            var selectedTxt = $(this).parent().text();
            if (!this.checked) {
                $('#SelStyle').append($("<label><input type='checkbox' id='ck' name='Stylen'  value=" + selectedval + "  />" + selectedTxt + " <br/></label>"));
                $(this).parent().remove();
            }
            else {
                allselStyle = allselStyle + selectedTxt + ",";
                allselvalue = allselvalue + selectedval + ",";
            }
        })
        $('#txtStyle').val('' + allselStyle + '');

        //  $('#DDl_Fabric').find('option').remove();
        $('#DDl_Print').find('option').remove();
        $('#DDL_Colour').find('option').remove();
        $('#DDL_Quality').find('option').remove();
        $('#DDl_Process').find('option').remove();
        $("#dataGrid").jqGrid("clearGridData");
        $("#dataGridDetail").jqGrid("clearGridData");
        $("#GridSearchPO").jqGrid("clearGridData");
        FirstGrid = 1;

    })
    //Keynum Change Event 
    $("#selkeynum").change(function () {
        $("input[name='Key']:checked").each(function () {
            var selectedvalkey = $(this).val();
            var selectedTxtkey = $(this).parent().text();
            $('#selectchekkeyvalue').append('<label><input type="checkbox" name="Selectedkey"  value=' + selectedvalkey + ' Checked=true  />' + selectedTxtkey + '<br/></label> ');

            $(this).parent().remove();
        })
        $('#txtkeynumber').val('' + GetSelectedKEy() + '');
        BindstylefromKeyNumber();
    })
    $("#selectchekkeyvalue").change(function () {
        var allselkey = "";
        var allselkeyvalue = "";

        $("input[name='Selectedkey']").each(function () {
            var selectedvalkey = $(this).val();
            var selectedTxtkey = $(this).parent().text();
            if (!this.checked) {
                $('#selkeynum').append($("<label><input type='checkbox' id='ck' name='Key'  value=" + selectedvalkey + "  />" + selectedTxtkey + " <br/></label>"));
                $(this).parent().remove();
            }
            else {
                allselkey = allselkey + selectedTxtkey + ",";
                allselkeyvalue = allselkeyvalue + selectedvalkey + ",";
            }
        })
        $('#txtkeynumber').val('' + allselkey + '');
        $('#SelectCheckValue').find('label').remove();
        $("#txtStyle").val('');
        $('#DDl_Fabric').find('option').remove();
        $('#DDl_Print').find('option').remove();
        $('#DDL_Colour').find('option').remove();
        $('#DDL_Quality').find('option').remove();
        $('#DDl_Process').find('option').remove();
        $("#dataGrid").jqGrid("clearGridData");
        $("#dataGridDetail").jqGrid("clearGridData");
        $("#GridSearchPO").jqGrid("clearGridData");
    })
    //style Slide Hide Show
    $("#Dll_Style").hide();
    $('#updownstyl').hover(function () {
        $('#Dll_Style').slideDown(5);
    },
    function () {
        $('#Dll_Style').slideUp("fast");
        if (FirstGrid == 1) {
            StyleWiseBindGrid();
            FirstGrid = 0;
        }
        else
            return 0;
    });
    $("#BtnRest").click(function () {
        location.reload();
    });
    // Key Number Slide Hide and Show
    $("#Dll_Keynumber").hide();
    $('#updownkey').hover(function () {
        $('#Dll_Keynumber').slideDown(5);
    },
    function () {
        $('#Dll_Keynumber').slideUp("fast");
    });
    //Hide And Show Supplier
    $('.Supplier').hide();
    $('#popop').hide();
    //Purcha Change Event
    $("#Dll_purchasetype").change(function () {
        if ($(this).val() == 1) {
            $(".Supplier").show();
        }
        else {
            $(this).val() == 2
            $(".Supplier").hide();
        }
    });
    //Hide and Show AutherizedBy 
    $(".AuthorizeBy").hide();
    $("#Dll_status").change(function () {
        if ($(this).val() == 2) {
            $(".AuthorizeBy").show();
        }
        else {
            $(this).val() == 1
            $(".AuthorizeBy").hide();
        }
    });
    //Close Div Popup
    $("#BtnClose").click(function () {

        $('#NewBatch_dialog').dialog('close');
    })
    $("#btnclose").click(function () {
        var CurrRow = $("#divprepopup").data('RowId')
        var OldExtraPer = $('#dataGrid').jqGrid('getCell', CurrRow, 'ExtraPerHidden');
        $("#dataGrid").jqGrid('setCell', CurrRow, 'ExtraPer', OldExtraPer);
        $('#divprepopup').dialog('close');
    })
    //Next and Prev Button in Popup
    $("#ImgPre").click(function () {
        SelectGridRows(-1, 0, 1);
    });
    $("#ImgNext").click(function () {
        SelectGridRows(1, 1, 0);
    });
    // Change Event Fabric Type
    $('#Dll_fabricType').change(function () {
        $("#txtStyle").val('');
        $("#txtkeynumber").val('');
        $('#SelStyle').find('label').remove();
        $('#SelectCheckValue').find('label').remove();
        $('#selkeynum').find('label').remove();
        $('#selectchekkeyvalue').find('label').remove();

        $('#DDl_Fabric').find('option').remove();
        $('#DDl_Print').find('option').remove();
        $('#DDL_Colour').find('option').remove();
        $('#DDL_Quality').find('option').remove();
        $('#DDl_Process').find('option').remove();

        $("#dataGrid").jqGrid("clearGridData");
        $("#dataGridDetail").jqGrid("clearGridData");
        $("#GridSearchPO").jqGrid("clearGridData");
        BindBuyer();
    });
    // Change Puchase Type
    $('#Dll_purchasetype').change(function () {
        $("#txtStyle").val('');
        $("#txtkeynumber").val('');
        $('#SelStyle').find('label').remove();
        $('#SelectCheckValue').find('label').remove();
        $('#selkeynum').find('label').remove();
        $('#selectchekkeyvalue').find('label').remove();

        $('#DDl_Fabric').find('option').remove();
        $('#DDl_Print').find('option').remove();
        $('#DDL_Colour').find('option').remove();
        $('#DDL_Quality').find('option').remove();
        $('#DDl_Process').find('option').remove();



        $("#dataGrid").jqGrid("clearGridData");
        $("#dataGridDetail").jqGrid("clearGridData");
        $("#GridSearchPO").jqGrid("clearGridData");

        BindBuyer();
    });
    //Status Change Events
    $('#Dll_status').change(function () {
        $("#txtStyle").val('');
        $("#txtkeynumber").val('');
        $('#SelStyle').find('label').remove();
        $('#SelectCheckValue').find('label').remove();
        $('#selkeynum').find('label').remove();
        $('#selectchekkeyvalue').find('label').remove();

        $('#DDl_Fabric').find('option').remove();
        $('#DDl_Print').find('option').remove();
        $('#DDL_Colour').find('option').remove();
        $('#DDL_Quality').find('option').remove();
        $('#DDl_Process').find('option').remove();



        $("#dataGrid").jqGrid("clearGridData");
        $("#dataGridDetail").jqGrid("clearGridData");
        $("#GridSearchPO").jqGrid("clearGridData");


        // BindBuyer();     
    });
    //Change Evet Buyer
    $('#Dll_Buyer').change(function () {

        $("#txtStyle").val('');
        $("#txtkeynumber").val('');
        $('#SelectCheckValue').find('label').remove();
        $('#selectchekkeyvalue').find('label').remove();
        $('#SelStyle').find('label').remove();
        // SelStyle
        $('#selkeynum').find('label').remove();
        $('#DDl_Fabric').find('option').remove();
        $('#DDl_Print').find('option').remove();
        $('#DDL_Colour').find('option').remove();
        $('#DDL_Quality').find('option').remove();
        $('#DDl_Process').find('option').remove();

        $("#dataGrid").jqGrid("clearGridData");
        $("#dataGridDetail").jqGrid("clearGridData");
        $("#GridSearchPO").jqGrid("clearGridData");

        var optionSelected = $(this).find("option:selected");
        var BuyerSelected = optionSelected.val();
        var DDLFabric = $('#Dll_fabricType').find("option:selected");
        var FabricTypeSelected = DDLFabric.val();
        var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
        var SelPurchaseType = DDLPurchaseType.val();
        BindKeynumber(FabricTypeSelected, SelPurchaseType, BuyerSelected, "0");
    });
    // Fabric Change Events
    $('#DDl_Fabric').change(function () {
        ChangeEventFabric();
    });
    //Print Change Events
    $('#DDl_Print').change(function () {
        ChangeEventPrint();
    });
    //Clolour Chane Events   
    $('#DDL_Colour').change(function () {

        ChangeEventsColour();
    });
    //Quality Change Event
    $('#DDL_Quality').change(function () {
        $('#DDl_Process').find('option').remove();
        var KeyNo = GetSelectedKEy();
        var Style = GetStyleId();
        var optionSelected = $("#DDL_Colour").find("option:selected");
        var ColourSelected = optionSelected.val();
        var DDLFabric = $('#Dll_fabricType').find("option:selected");
        var FabricTypeSelected = DDLFabric.val();
        var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
        var SelPurchaseType = DDLPurchaseType.val();
        var optionSelected = $("#DDl_Print").find("option:selected");
        var PrintSelected = optionSelected.val();
        var foptionSelected = $("#DDl_Fabric").find("option:selected");
        var FabricSelected = foptionSelected.val();
        var QualitySelected = ($(this).find("option:selected")).val();
        var DDLStatus = $('#Dll_status').find("option:selected");
        var StatusSelelcted = DDLStatus.val();
        BindProcess(FabricTypeSelected, SelPurchaseType, ColourSelected, PrintSelected, FabricSelected, KeyNo, StatusSelelcted, Style);
        //  BindGrid(KeyNo, FabricTypeSelected, SelPurchaseType, ColourSelected, PrintSelected, FabricSelected, '', Style);
    });
    // change Event Key Number   
    function BindstylefromKeyNumber() {
        var KeyNo = GetSelectedKEy();
        var DDLFabric = $('#Dll_fabricType').find("option:selected");
        var FabrictypeSelected = DDLFabric.val();
        var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
        var SelPurchaseType = DDLPurchaseType.val();
        BindStyle(FabrictypeSelected, SelPurchaseType, KeyNo);
    }
    function StyleWiseBindGrid() {
        $('#DDl_Fabric').find('option').remove();
        $('#DDl_Print').find('option').remove();
        $('#DDL_Colour').find('option').remove();
        $('#DDL_Quality').find('option').remove();
        $('#DDl_Process').find('option').remove();
        var KeyNo = GetSelectedKEy();
        var Style = GetStyleId();
        var optionSelected = $("#DDL_ReqNo").find("option:selected");
        var ReqnoSelected = optionSelected.val();
        var DDLFabric = $('#Dll_fabricType').find("option:selected");
        var FabrictypeSelected = DDLFabric.val();
        var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
        var SelPurchaseType = DDLPurchaseType.val();
        var DDLStatus = $('#Dll_status').find("option:selected");
        var StatusSelected = DDLStatus.val();
        Bindfabric(FabrictypeSelected, SelPurchaseType, KeyNo, StatusSelected, Style);
        BindSearchPO(ReqnoSelected, KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, Style)
        BindPo(FabrictypeSelected, SelPurchaseType, SelDll_Buyer, KeyNo);
        var Dll_Buyer = $('#Dll_Buyer').find("option:selected");
        var SelDll_Buyer = $('#Dll_Buyer').val();
        BindGrid(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, '', Style, 0, 0, 0);
        BindGridDetail(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, '', Style, 0, 0, 0);
    }
    $(".HideTr").hide();
    // TxtSampleQty
    $(".csstxtExpnd").keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which != 46 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
            //display error message
            $("#errmsg").html("only numeric allowed ").show().fadeOut("slow");
            return false;
        }
    });
    $(".text_valNumeric").keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which != 46 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
            //display error message
            $("#FabdetError").html("only numeric allowed ").show().fadeOut("slow");
            return false;
        }
    });
    $(".text_valNew").keypress(function (e) {
        //if the letter is not digit then display error and don't type anything
        if (e.which != 46 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
            //display error message
            $("#FabdetError").html("only numeric allowed ").show().fadeOut("slow");
            return false;
        }
    });
    //Calcl Percentage Extra%
    $('#txtTextraCuttng').bind('keyup change', function () {
        // alert("")
        if (this.value.length > 0) {
            $('.HideTr').show();
        }
        else {
            $('.HideTr').hide();
        }
        //row = $('#dataGrid').getGridParam("selrow");
        //var ids = jQuery("#dataGrid").getDataIDs();
        //var totalRequired = $('#dataGrid').jqGrid("getCell", ids[row], 'totalRequired');
        var selectedRowId = $('#dataGrid').jqGrid('getGridParam', 'selrow');
        var totalRequired = $('#dataGrid').jqGrid('getCell', selectedRowId, 'Require_Qty');

        var CalExtraCut = ((totalRequired * parseFloat($(this).val())) / 100).toFixed(2);

        if (isNaN(CalExtraCut))
            CalExtraCut = 0;
        $('#LblExtraCut').text(CalExtraCut);

        var Totextra1 = parseFloat($('#LblTowardsFabLayer').text()) + parseFloat($('#LblTowardsCPLCal').text()) + parseFloat($('#LblExtraCut').text());

        $('#LblTotCalExtra').text(parseFloat(Totextra1.toFixed(2)));
    });
    $('#TxtTowardsCPL').keyup(function () {
        //row = $('#dataGrid').getGridParam("selrow");
        //var ids = jQuery("#dataGrid").getDataIDs();
        //var totalRequired = $('#dataGrid').jqGrid("getCell", ids[row], 'totalRequired');
        var selectedRowId = $('#dataGrid').jqGrid('getGridParam', 'selrow');
        var totalRequired = $('#dataGrid').jqGrid('getCell', selectedRowId, 'Require_Qty');
        //  alert($(this).val())
        var CalCplPer = ((totalRequired * parseFloat($(this).val())) / 100).toFixed(2);
        if (isNaN(CalCplPer))
            CalCplPer = 0;
        $('#LblTowardsCPLCal').text(CalCplPer);
        var Totextra1 = parseFloat($('#LblTowardsFabLayer').text()) + parseFloat($('#LblTowardsCPLCal').text()) + parseFloat($('#LblExtraCut').text());
        //     alert(Totextra1)
        $('#LblTotCalExtra').text(parseFloat(Totextra1.toFixed(2)));
    });
    $('#TxtTowardsFabLayer').keyup(function () {
        if (parseFloat($(this).val()) > 2) {
            alert("Layer wastage can not be more than 2%");
            $('#LblTowardsFabLayer').text(0);
            $(this).val(0);
            return;
        }
        //row = $('#dataGrid').getGridParam("selrow");
        //var ids = jQuery("#dataGrid").getDataIDs();
        //var totalRequired = $('#dataGrid').jqGrid("getCell", ids[row], 'totalRequired');
        var selectedRowId = $('#dataGrid').jqGrid('getGridParam', 'selrow');
        var totalRequired = $('#dataGrid').jqGrid('getCell', selectedRowId, 'Require_Qty');

        var CalfabLayerlPer = ((totalRequired * parseFloat($(this).val())) / 100).toFixed(2);
        // alert(CalfabLayerlPer)
        if (isNaN(CalfabLayerlPer))
            CalfabLayerlPer = 0;

        $('#LblTowardsFabLayer').text(CalfabLayerlPer);
        var Totextra1 = parseFloat($('#LblTowardsFabLayer').text()) + parseFloat($('#LblTowardsCPLCal').text()) + parseFloat($('#LblExtraCut').text());

        $('#LblTotCalExtra').text(parseFloat(Totextra1.toFixed(2)));

    });
    $('#btnposave').click(function () {
        var CurrRow = $("#divprepopup").data('RowId')
        var OldExtraPer = $('#dataGrid').jqGrid('getCell', CurrRow, 'ExtraPerHidden');
        $("#dataGrid").jqGrid('setCell', CurrRow, 'ExtraPer', OldExtraPer);

        $('#divprepopup').dialog('close');

        var Dll_fabricType = $("#Dll_fabricType").find("option:selected");
        var SelDll_fabricType = Dll_fabricType.val();

        var remark = $('#TxtRemarks').val();
        var SmlQtyFit = $('#TxtSampleQty').val();
        var CplRequired = $('#cplrequired').val();
        var ApporexRate = $('#txtappoxrate').val();
        var Approval = $('#ddl_ApprovRemark').val();
        var cplshrinkage = $('#TxtTowardsCPL').val();
        var TwrdExtraCttng = $('#txtTextraCuttng').val();
        var row = $('#dataGrid').getGridParam("selrow");

        if (SelDll_fabricType == 1) {

            var checkvalue = 1;

            var TotExtra = $('#LblTotCalExtra').text();
            if (TotExtra == '0' || TotExtra == '')
                return;
            var ExtraPerchk = $('#dataGrid').jqGrid('getCell', row, 'ExtraPerchk');
            var totalRequired = $('#dataGrid').jqGrid('getCell', row, 'Require_Qty');
            var Round_Factor = $('#dataGrid').jqGrid('getCell', row, 'Round_Factor');
            var RoundedTotReqValue = 0;
            var TotalRoundValue = 0;
            if (Round_Factor == '' || '0') {

                Round_Factor = 1;
                RoundedTotReqValue = parseFloat(totalRequired) + parseFloat(TotExtra);
                TotalRoundValue = RoundedTotReqValue + (Round_Factor - (RoundedTotReqValue % Round_Factor))
            }
            else {
                RoundedTotReqValue = parseFloat(totalRequired) + parseFloat(TotExtra);
                TotalRoundValue = RoundedTotReqValue + (Round_Factor - (RoundedTotReqValue % Round_Factor))
            }




            $("#dataGrid").jqGrid('setCell', row, 'totalRequired_cal', TotalRoundValue);
            $("#dataGridDetail").jqGrid('setCell', row, 'totalRequired_cal', TotalRoundValue);


            var SampleQty = $('#TxtSampleQty').val();
            var CurrrentTotRequired = $('#dataGrid').jqGrid("getCell", row, 'Require_Qty');
            $('#dataGrid').jqGrid("setCell", row, 'Require_Qty', (parseFloat((SampleQty == "" ? "0" : SampleQty)) + parseFloat(CurrrentTotRequired)).toFixed(2));
            $('#dataGridDetail').jqGrid("setCell", row, 'Require_Qty', (parseFloat((SampleQty == "" ? "0" : SampleQty)) + parseFloat(CurrrentTotRequired)).toFixed(2));
            //Total Required - Already tobe Made
            var totalRequired_cal = $('#dataGrid').jqGrid('getCell', row, 'totalRequired_cal');
            var aleadytomade = $('#dataGrid').jqGrid('getCell', row, 'alreadymade');
            $("#dataGrid").jqGrid('setCell', row, 'reqtobemade', (parseFloat(totalRequired_cal) - parseFloat(aleadytomade)).toFixed(2));
            $("#dataGridDetail").jqGrid('setCell', row, 'reqtobemade', (parseFloat(totalRequired_cal) - parseFloat(aleadytomade)).toFixed(2));
            // Extra Percentage

            var TowardsFabLayer = $('#TxtTowardsFabLayer').val();
            if (TowardsFabLayer == '') {
                TowardsFabLayer = 0;
            }
            var TowardsCPL = $('#TxtTowardsCPL').val();
            if (TowardsCPL == '') {
                TowardsCPL = 0;
            }
            var TextraCuttng = $('#txtTextraCuttng').val();
            if (TextraCuttng == '') {
                TextraCuttng = 0;
            }
            var ExtPercal = parseFloat(TowardsFabLayer) + parseFloat(TowardsCPL) + parseFloat(TextraCuttng);
            $("#dataGrid").jqGrid('setCell', row, 'ExtraPer', ExtPercal);
            //  $("#dataGrid").jqGrid('setCell', row, 'ExtraPerHidden', ExtPercal);

            $("#dataGridDetail").jqGrid('setCell', row, 'ExtraPer', ExtPercal);
            $("#dataGridDetail").jqGrid('setCell', row, 'Extra_Remarks', remark);
            $("#dataGridDetail").jqGrid('setCell', row, 'SmlQtyFit', SmlQtyFit);
            $("#dataGridDetail").jqGrid('setCell', row, 'CplRequired', CplRequired);
            $("#dataGridDetail").jqGrid('setCell', row, 'ApporexRate', ApporexRate);
            $("#dataGridDetail").jqGrid('setCell', row, 'Approval', Approval);
            $("#dataGridDetail").jqGrid('setCell', row, 'cplshrinkage', cplshrinkage);
            $("#dataGridDetail").jqGrid('setCell', row, 'TwrdExtraCttng', TwrdExtraCttng);

        }
        else if (SelDll_fabricType == 2) {
            $("#dataGridDetail").jqGrid('setCell', row, 'ApporexRate', ApporexRate);
            $("#dataGridDetail").jqGrid('setCell', row, 'Approval', Approval);
            $("#dataGridDetail").jqGrid('setCell', row, 'Extra_Remarks', remark);
        }

    });
    $('#TxtExtraPer').keypress(function () {
        edValueKeyPress($(this).val());
    });
    //UpdateButton
    $('#btn_Save').click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        var type = 1;
        $("#btn_print").show();
        Saverequisition(type);
    });
    $("#btn_update").hide();
    $("#btn_print").hide();
    $("#btn_update").click(function () {
        var type = 2;
        Saverequisition(type);
    })
    //Hind Requisition Number 
    $('#DDL_ReqNo').hide();
    $('#DDL_ReqNo').change(function () {
        // var optionSelected = $("#DDL_ReqNo").find("option:selected");
        //  var ReqnoSelected = optionSelected.val();

        BindOneFieds($(this).val());
        BindtWoFieds($(this).val());
        BindthreeFieds($(this).val())
        BindFourFields($(this).val())
        BindFiveFields();
        // ReBindKeynumber(valueSelected);
    });
    //DatePicker
    $('#TxtPODate').datepicker({ dateFormat: 'dd-M-yy' });
    $('#TxtPODate').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");
    $("#btn_print").click(function () {
      window.open("/Reports/RequisitionReport.aspx?Req_No=" + $("#lblReNo").text() + "", "popUpWindow", "height=700,width=1250,left=10,top=10,,scrollbars=yes,menubar=no");
        return false;
        // window.location.href("Reports/CuttingStatusReport/RequisitionReport.aspx")
    })
    // hidegray
});
//hinden File Function
$("#NewBatch_dialog").dialog({
    closeOnEscape: true
});
//Find Check Value KeyNumber
function GetSelectedKEy() {
    var allselkey = "";
    $("input[name='Selectedkey']:checked").each(function () {
        var selectedTxtkey = $(this).val();
        allselkey = allselkey + selectedTxtkey + ",";
    })
    return allselkey.slice(0, -1);
}
//Find Check Value Style
function GetSelectedStyle() {
    var allselStyle = "";
    $("input[name='SelectedStyle']:checked").each(function () {
        var selectedTxtStyle = $(this).parent().text();
        allselStyle = allselStyle + selectedTxtStyle + ",";
    })
    return allselStyle.slice(0, -1);
}
//Find Check Value StyleID
function GetStyleId() {
    var allselStyleID = "";
    $("input[name='SelectedStyle']").each(function () {
        var selectedStyleId = $(this).val();
        allselStyleID = allselStyleID + selectedStyleId + ",";
    })
    return allselStyleID.slice(0, -1);
}
//Change Event Fabric
function ChangeEventFabric() {
    $('#DDl_Print').find('option').remove();
    $('#DDL_Colour').find('option').remove();
    $('#DDL_Quality').find('option').remove();
    $('#DDl_Process').find('option').remove();

    var KeyNo = GetSelectedKEy();
    var Style = GetStyleId();

    var optionSelected = $("#DDL_ReqNo").find("option:selected");
    var ReqnoSelected = optionSelected.val();

    var DDLFabric = $('#Dll_fabricType').find("option:selected");
    var FabrictypeSelected = DDLFabric.val();

    var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
    var SelPurchaseType = DDLPurchaseType.val();

    var DDLStatus = $('#Dll_status').find("option:selected");
    var StatusSelected = DDLStatus.val();

    var Dll_Buyer = $('#Dll_Buyer').find("option:selected");
    var SelDll_Buyer = Dll_Buyer.val();

    var optionSelected = $("#DDl_Fabric").find("option:selected");
    var Selectedfabric = optionSelected.val();

    BindPrint(FabrictypeSelected, SelPurchaseType, Selectedfabric, KeyNo, StatusSelected, Style);

    BindGrid(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, '', Style, Selectedfabric, 0, 0);
    BindGridDetail(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, '', Style, Selectedfabric, 0, 0);

}
function ChangeEventPrint() {
    $('#DDL_Colour').find('option').remove();
    $('#DDL_Quality').find('option').remove();
    $('#DDl_Process').find('option').remove();

    var KeyNo = GetSelectedKEy();
    var Style = GetStyleId();
    var optionSelected = $("#DDL_ReqNo").find("option:selected");
    var DDLFabric = $('#Dll_fabricType').find("option:selected");
    var FabrictypeSelected = DDLFabric.val();
    var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
    var SelPurchaseType = DDLPurchaseType.val();
    var DDLStatus = $('#Dll_status').find("option:selected");
    var StatusSelected = DDLStatus.val();
    var Dll_Buyer = $('#Dll_Buyer').find("option:selected");
    var SelDll_Buyer = Dll_Buyer.val();
    var optionSelected = $("#DDl_Fabric").find("option:selected");
    var Selectedfabric = optionSelected.val();

    var optionSelected = $("#DDl_Print").find("option:selected");
    var SelectedPrint = optionSelected.val();
    Bindcolor(FabrictypeSelected, SelPurchaseType, Selectedfabric, KeyNo, StatusSelected, Style, SelectedPrint);
    BindGrid(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, '', Style, Selectedfabric, SelectedPrint, 0);
    BindGridDetail(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, '', Style, Selectedfabric, SelectedPrint, 0);

}
function ChangeEventsColour() {

    $('#DDL_Quality').find('option').remove();
    $('#DDl_Process').find('option').remove();

    var KeyNo = GetSelectedKEy();
    var Style = GetStyleId();

    var optionSelected = $("#DDL_ReqNo").find("option:selected");

    var DDLFabric = $('#Dll_fabricType').find("option:selected");
    var FabrictypeSelected = DDLFabric.val();
    var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
    var SelPurchaseType = DDLPurchaseType.val();
    var DDLStatus = $('#Dll_status').find("option:selected");
    var StatusSelected = DDLStatus.val();
    var Dll_Buyer = $('#Dll_Buyer').find("option:selected");
    var SelDll_Buyer = Dll_Buyer.val();

    var optionSelected = $("#DDl_Fabric").find("option:selected");
    var Selectedfabric = optionSelected.val();
    var optionSelected = $("#DDl_Print").find("option:selected");
    var SelectedPrint = optionSelected.val();

    var optionSelected = $("#DDL_Colour").find("option:selected");
    var selectedcolour = optionSelected.val();

    BindQuality(FabrictypeSelected, SelPurchaseType, selectedcolour, SelectedPrint, Selectedfabric, KeyNo, StatusSelected, Style);

    BindGrid(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, '', Style, Selectedfabric, SelectedPrint, selectedcolour);
    BindGridDetail(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, '', Style, Selectedfabric, SelectedPrint, selectedcolour);
}
//ReqNoSelectedStyle
function ReBindStyle(ReqnoSelected) {

    $('#Dll_Style').find('label').remove();
    ReqnoSelected = "'" + ReqnoSelected + "'";
    var multistyle = "";
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindStyles",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: ReqnoSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#SelectCheckValue').append($("<label><input type='checkbox' id='ck' name='Stylen'  Checked=true  value=" + this.Id + " title=" + this.Style + " />" + this.Style + " <br/></label>"));

                multistyle += this.Style + ",";
            });
            $('#txtStyle').val(multistyle.slice(0, -1));
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//RebindKeyNumber
function ReBindKeynumber(ReqnoSelected) {
    ReqnoSelected = "'" + ReqnoSelected + "'";
    var mulkeyNo = "";
    $('#selectchekkeyvalue').find('label').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/REBindKeynumber",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: ReqnoSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                //  $('#selectchekkeyvalue').append($("<label><input type='checkbox' checked='checked' id='ckKey' name='Selectedkey'  value=" + this.Keynumber + " />" + this.Keynumber + " <br/></label>"));
                $('#selectchekkeyvalue').append('<label><input type="checkbox" name="Selectedkey"  value=' + this.Keynumber + ' Checked=true  />' + this.Keynumber + '<br/></label> ');
                mulkeyNo += this.Keynumber + ",";
                // $('#txtStyle').append($("<input type='text' value=" + this.Keynumber + "/>" + "  " + this.Keynumber + ""));
            });
            $('#txtkeynumber').val(mulkeyNo.slice(0, -1));

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg); //errorMessage is id of the div
        }
    });
}
//Bind Buyer
function BindBuyer() {

    var DDLFabric = $('#Dll_fabricType').find("option:selected");
    var FabrictypeSelected = DDLFabric.val();


    var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
    var SelPurchaseType = DDLPurchaseType.val();

    $('#Dll_Buyer').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindBuyer",
        contentType: "application/json; charset=utf-8",
        data: { process: FabrictypeSelected, purtype: SelPurchaseType, Buyer: 0, Style: 0 },//Process,purtype
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#Dll_Buyer').append($("<option></option>").attr("value", this.Id).text(this.Buyer_Name));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//BIND AuthorizedBy
function BindAuthorizeBy() {

    $('#ddl_AuthorizeBy').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindAuthorizeBy",
        contentType: "application/json; charset=utf-8",
        data: {},//Process,purtype
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#ddl_AuthorizeBy').append($("<option></option>").attr("value", this.Id).text(this.AuthorizeBy_Name));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//Bind Style
function BindStyle(FabrictypeSelected, SelPurchaseType, KeyNo) {
    KeyNo = "'" + KeyNo + "'";
    // SelPurchaseType = "'" + SelPurchaseType + "'";
    $('#Dll_Style').find('label').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindStyle",
        contentType: "application/json; charset=utf-8",
        data: { process: FabrictypeSelected, purtype: SelPurchaseType, KeyNumber: KeyNo },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#SelStyle').append($("<label><input type='checkbox' id='ck' name='Stylen'  value=" + this.Id + " title=" + this.Style + " />" + this.Style + " <br/></label>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//Bind KeyNumber
function BindKeynumber(FabricTypeSelected, SelPurchaseType, BuyerSelected) {

    $('#selkeynum').find('label').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindKeynumber",
        contentType: "application/json; charset=utf-8",
        data: { process: FabricTypeSelected, purtype: SelPurchaseType, Buyer: BuyerSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#selkeynum').append($("<label><input type='checkbox' id='ckKey' name='Key'  value='" + this.Keynumber + "' />" + this.Keynumber + "<br/></label>"));
                //  $('#txtStyle').append($("<p><input type='checkbox' name='Key' value=" + this.Id + " />" + "  " + this.Keynumber + "</p>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg); //errorMessage is id of the div
        }
    });
}
//Bind Po
function BindPo(SelProcessvalues, SelPurchaseType, SelDll_Buyer, valueSelected) {
    valueSelected = "'" + valueSelected + "'";
    $('#Dll_Po').find('p').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/Bindponumber",
        contentType: "application/json; charset=utf-8",
        data: { process: SelProcessvalues, purtype: SelPurchaseType, Buyer: 0, Style: 0, Keynumber: valueSelected, },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#Dll_Po').append($("<p><input type='checkbox' name='option[]' value=" + this.Id + " />" + "  " + this.Ponumber + "</p>"));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg); //errorMessage is id of the div
        }
    });
}
//Bind Requisition No
function BindReNo() {

    var DDLFabric = $('#Dll_fabricType').find("option:selected");
    var SelProcess = DDLFabric.text();

    var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
    var SelPurchaseType = DDLPurchaseType.val();
    SelProcess = "'" + SelProcess + "'";
    SelPurchaseType = "'" + SelPurchaseType + "'";

    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindReNo",
        contentType: "application/json; charset=utf-8",
        data: { PurchaseType: SelPurchaseType, process: SelProcess },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#lblReNo').text(this.reqno);
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg); //errorMessage is id of the div
        }
    });
}
//Bind Supplier
function BindFabsupply() {
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindSupplier",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#FabSupp').append($("<option></option>").attr("value", this.id).text(this.name));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//Bind Po From 
function BindPofrom(reqNo) {
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindPoFrom",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: reqNo },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#pofrom').append($("<option></option>").attr("value", this.CompCode).text(this.Premises));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//bind Fabric
function Bindfabric(FabrictypeSelected, SelPurchaseType, Keyvalues, StatusSelected, Style) {
    $('#DDl_Fabric').find('option').remove();

    Keyvalues = "'" + Keyvalues + "'";
    Style = "'" + Style + "'";
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/Fabric",
        contentType: "application/json; charset=utf-8",
        data: { keynum: Keyvalues, purtype: SelPurchaseType, process: FabrictypeSelected, fabric: 0, print: 0, colour: 0, status: StatusSelected, StyleID: Style },
        dataType: "json",
        success: function (response) {

            $('#DDl_Fabric').find('option').remove();
            var i = 0;
            $.each(response.d, function () {
                if (i = 0)
                    $('#DDl_Fabric').append($("<option selected ='selected' ></option>").attr("value", this.id).text(this.fabric));
                else
                    $('#DDl_Fabric').append($("<option></option>").attr("value", this.id).text(this.fabric));
                i = 1;
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//Bind Print 
function BindPrint(FabrictypeSelected, SelPurchaseType, Selectedfabric, KeyNo, StatusSelected, Style) {
    $('#DDl_Print').find('option').remove();
    KeyNo = "'" + KeyNo + "'";
    Style = "'" + Style + "'";
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/Print",
        contentType: "application/json; charset=utf-8",
        data: { keynu: KeyNo, purtype: SelPurchaseType, process: FabrictypeSelected, fabric: Selectedfabric, status: StatusSelected, StyleID: Style },
        dataType: "json",
        success: function (response) {
            var i = 0;
            $.each(response.d, function () {
                if (i = 0)
                    $('#DDl_Print').append($("<option selected ='selected' ></option>").attr("value", this.id).text(this.print));
                else
                    $('#DDl_Print').append($("<option></option>").attr("value", this.id).text(this.print));
                i = 1;
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//Bind Colour
function Bindcolor(FabrictypeSelected, SelPurchaseType, Selectedfabric, KeyNo, StatusSelected, Style, SelectedPrint) {
    $('#DDL_Colour').find('option').remove();
    KeyNo = "'" + KeyNo + "'";
    Style = "'" + Style + "'";
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/Colour",
        contentType: "application/json; charset=utf-8",
        data: { keyyn: KeyNo, purtype: SelPurchaseType, process: FabrictypeSelected, print: SelectedPrint, fabric: Selectedfabric, status: StatusSelected, StyleID: Style },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDL_Colour').append($("<option></option>").attr("value", this.id).text(this.colour));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//Bind Quality
function BindQuality(FabrictypeSelected, SelPurchaseType, selectedcolour, SelectedPrint, Selectedfabric, KeyNo, StatusSelected, Style) {
    // alert(KeyNo)
    $('#DDL_Quality').find('option').remove();
    Style = "'" + Style + "'";
    KeyNo = "'" + KeyNo + "'";
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/Quality",
        contentType: "application/json; charset=utf-8",
        data: { keynno: KeyNo, purtype: SelPurchaseType, process: FabrictypeSelected, fabric: Selectedfabric, print: SelectedPrint, colour: selectedcolour, status: StatusSelected, StyleID: Style },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDL_Quality').append($("<option></option>").attr("value", this.id).text(this.Quality));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//Bind Process 
function BindProcess(FabrictypeSelected, SelPurchaseType, ColourSelected, PrintSelected, FabricSelected, values, StatusSelelcted, Style) {
    // $('#DDl_Process').find('option').remove();

    values = "'" + values + "'";
    Style = "'" + Style + "'";

    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/ProcessBind",
        contentType: "application/json; charset=utf-8",
        data: { keynno: values, purtype: SelPurchaseType, process: FabrictypeSelected, fabric: FabricSelected, print: PrintSelected, colour: ColourSelected, status: StatusSelelcted, StyleID: Style },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDl_Process').append($("<option></option>").attr("value", this.Process).text(this.Process));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
//Bind Requisition No
function BindReqNumber() {
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindReqNo",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDL_ReqNo').append($("<option></option>").attr("value", this.ReqNo).text(this.ReqNo));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg); //errorMessage is id of the div
        }
    });
}
//Model Popup Outside JqGrid
function OpenNewBatchDialog(sbatchid, scourse, scenter) {
    $("#NewBatch_dialog").dialog({
        //   title: "Requisition Edit Form",
        width: 'auto',
        height: 'auto',
        resizable: false,
        modal: false,
        autoOpen: false,
        align: 'scenter',
        modal: true,

    });
    $('#NewBatch_dialog').dialog('open');
    $('#NewBatch_dialog').parent().appendTo($("form:first"))
    return false;
}
function AddRegisterButton(cellvalue, options, rowObject) {
    // debugger;

    var rowId = options.rowId - 1;// record.HeadId;
    var row = rowId;
    var renderEditBtn = "<span class='myLink' id='btn_" + rowId + "' onclick='OpenNewBatchDialog(" + "\"" + rowId + "\"" + "," + "\"" + rowId + "\"" + "," + "\"" + rowId + "\"" + ");' name='gridEditButton'  align='center'><img src='../../../images/EditRecord.png' id='imgEdit' style='width:20px;height:20px' onclick='SelectGridRows( " + "\"" + row + "\",0,0 );' /></span>";
    return renderEditBtn;
}
//Bind Ruisition Summary
function BindGrid(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, ReqnoSelected, Style, Selectedfabric, SelectedPrint, selectedcolour) {
    $('#dataGrid').jqGrid('GridUnload')
    KeyNo = "'" + KeyNo + "'";
    // $("#dataGrid").clearGridData(true).trigger("reloadGrid");
    $("#dataGrid").jqGrid({
        url: 'FabricRequition.aspx/GetGridData',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Key_Number: KeyNo, fabric: FabrictypeSelected, purchaseType: SelPurchaseType, status: StatusSelected, ReqNo: ReqnoSelected, StyleNo: Style, Fab: Selectedfabric, Print: SelectedPrint, Colour: selectedcolour },
        colNames: ['', 'FABRIC', 'Print', 'Colour', 'QUALITY', 'Process', 'Unit', 'Required<br/>Qty', 'Extra %', 'Total Required', 'Already to<br/>be made', 'Requisition <br/>to be made', 'Current<br/>Requisition', '', '', '', '', ''],
        colModel: [
                        { name: 'Headindex', index: 'Headindex', hidden: true, align: 'left', },
                        { name: 'FABRIC', index: 'FABRIC', width: 80, align: 'left', editable: false },
                        { name: 'Print', index: 'Print', width: 60, align: 'left', editable: false },
                        { name: 'Colour', index: 'Colour', width: 60, align: 'left', editable: false },
                        { name: 'QUALITY', index: 'QUALITY', width: 100, align: 'left', editable: false },
                        { name: 'Process', index: 'Process', width: 50, align: 'left', editable: false },
                        { name: 'UOM', index: 'UOM', width: 30, align: 'left', editable: false },
                        { name: 'Require_Qty', index: 'Require_Qty', width: 60, align: 'right', editable: false },
                         {
                             name: 'ExtraPer', index: 'ExtraPer', width: 40, align: 'right', editable: true,
                             editrules: { number: true }, formatter: 'integer', search: false,
                             editoptions: {
                                 size: 14, maxlength: 14,
                                 dataEvents: [
                                 {
                                     type: 'keyup',
                                     fn: function (e) {
                                         $("#dataGrid").jqGrid("saveCell", saverow, savecol);
                                         edValueKeyPress(saverow);
                                         // StyleWiseBreakup();
                                     }
                                 }
                                 ]
                             }
                         },
                        { name: 'totalRequired_cal', index: 'totalRequired_cal', width: 70, align: 'right', editable: false },
                        { name: 'alreadymade', index: 'alreadymade', width: 60, align: 'right', editable: false },
                        { name: 'reqtobemade', index: 'reqtobemade', width: 60, align: 'right', editable: false },
                        {
                            name: 'CurrReq', index: 'CurrReq', width: 60, align: 'right', editable: true,
                            editrules: { number: true }, search: false,
                            editoptions: {
                                size: 14,
                                maxlength: 10,
                                minlength: 1,
                                dataEvents: [
                                {
                                    type: 'blur',
                                    fn: function (e) {

                                        $("#dataGrid").jqGrid("saveCell", saverow, savecol);
                                        StyleWiseBreakup(saverow, savecol);
                                    }
                                }
                                ]
                            }
                        },
                        { name: 'ExtaraQty', index: 'ExtaraQty', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'ExtraPerHidden', jsonmap: "ExtraPer", index: 'ExtraPerHidden', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'ExtraPerchk', index: 'ExtraPerchk', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'Round_Factor', index: 'Round_Factor', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'Extra_Remarks', index: 'Extra_Remarks', hidden: true, align: 'right', editable: false },

        ],
        pager: '#pagingGrid',
        viewrecords: true,
        height: 210,
        width: 1100,
        rowNum: 1000,
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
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
            //  $("#dataGrid").jqGrid("saveCell", saverow, savecol);
        }
    });
}
function myValidate1(value, colname) {
    var SelectCell = $('#dataGrid').jqGrid('getGridParam', 'selrow');
    var selectreqtobemade = $('#dataGrid').jqGrid('getCell', SelectCell, 'reqtobemade');
    var limit = parseFloat(selectreqtobemade)
    if (parseFloat(value) <= parseFloat(limit)) {
        //  return [true];
        //   alert("Please Enter less than ")
    }
    else {


        return true + (alert("Please Enter Less Than Requisition Value"));
        //return [false, "Please Enter Less Than Requisition Value"];
    }
}
function myValidate2(value, colname) {

    var SelectCell = $('#dataGridDetail').jqGrid('getGridParam', 'selrow');
    var selectreqtobemade = $('#dataGridDetail').jqGrid('getCell', SelectCell, 'reqtobemade');
    var limit = parseFloat(selectreqtobemade)

    if (parseFloat(value) <= parseFloat(limit)) {
        return [true];
    }
    else {
        return [false];
    }
}
//Bind BindGridDetail
function BindGridDetail(KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, ReqnoSelected, Style, Selectedfabric, SelectedPrint, selectedcolour) {
    $('#dataGridDetail').jqGrid('GridUnload')
    KeyNo = "'" + KeyNo + "'";
    $("#dataGridDetail").jqGrid({
        url: 'FabricRequition.aspx/GetGridDataDetail',
        mtype: 'POST',
        datatype: 'json',
        loadonce: false,
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { fabrictype: FabrictypeSelected, purchaseType: SelPurchaseType, status: StatusSelected, Key_Number: KeyNo, ReqNo: ReqnoSelected, StyleNo: Style, Fab: Selectedfabric, Print: SelectedPrint, Colour: selectedcolour },
        colNames: ['', '', 'STYLENO', 'FABRIC', 'Print', 'Colour', 'QUALITY', 'Process', 'Unit', 'Required <br/> For', 'Required <br/> Qty', 'Extra%', 'Total <br/> Required', 'Already to <br/>be made', 'Requisition<br/>to be made', 'Current<br/>Requisition', '', 'Edit',
                    '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
        colModel: [
                        { name: 'Detailindex', index: 'Detailindex', hidden: true, align: 'left', },
                        { name: 'HeadId', index: 'HeadId', hidden: true, align: 'left', },
                        { name: 'STYLENO', index: 'STYLENO', width: 60, align: 'left', editable: false },
                        { name: 'FABRIC', index: 'FABRIC', width: 80, align: 'left', editable: false },
                        { name: 'Print', index: 'Print', width: 60, align: 'left', editable: false },
                        { name: 'Colour', index: 'Colour', width: 60, align: 'left', editable: false },
                        { name: 'QUALITY', index: 'QUALITY', width: 100, align: 'left', editable: false },
                        { name: 'Process', index: 'Process', width: 60, align: 'left', editable: false },
                        { name: 'UOM', index: 'UOM', width: 40, align: 'left', editable: false },
                        { name: 'required_for', index: 'required_for', width: 100, align: 'left', editable: false },
                        { name: 'Require_Qty', index: 'required_for', width: 70, align: 'right', editable: false },
                        { name: 'ExtraPer', index: 'ExtraPer', width: 40, align: 'right', editable: false },
                        { name: 'totalRequired_cal', index: 'totalRequired_cal', width: 60, align: 'right', editable: false },
                        { name: 'alreadymade', index: 'alreadymade', width: 60, align: 'right', editable: false },
                        { name: 'reqtobemade', index: 'reqtobemade', width: 60, align: 'right', editable: false },
                        {
                            name: 'CurrReq', index: 'CurrReq', width: 60, align: 'right', editable: true,
                            editrules: { number: true, custom: true, custom_func: myValidate2 }, search: false,
                            editoptions: {
                                size: 14,
                                maxlength: 10,
                                minlength: 1,
                                dataEvents: [
                                {
                                    type: 'blur',
                                    fn: function (e) {
                                        $("#dataGridDetail").jqGrid("saveCell", saverow, savecol);
                                        StyleWiseBreakup2Grid(saverow, savecol);
                                    }
                                }
                                ]
                            }
                        },
                        { name: 'BalQty', index: 'BalQty', hidden: true, editable: false, align: 'right', },
                       {
                           name: 'link', align: "center", width: 40, editable: false, formatter: AddRegisterButton
                       },
                        { name: 'width', index: 'width', hidden: true, align: 'left', edittype: 'text', editable: true, editrules: { edithidden: true } },
                        { name: 'fabric_type', index: 'fabric_type', hidden: true, align: 'left', edittype: 'text', editable: true, editrules: { edithidden: true } },
                        { name: 'purchase_type', index: 'purchase_type', hidden: true, align: 'left', },
                        { name: 'UOMid', index: 'UOMid', hidden: true, },
                        { name: 'cutting_avg', index: 'cutting_avg', hidden: true, },
                        { name: 'Prod_Avg', index: 'Prod_Avg', hidden: true, },
                        { name: 'required_for', index: 'required_for', hidden: true, },
                        { name: 'DaysType', index: 'DaysType', hidden: true, },
                        { name: 'FabricDays', index: 'FabricDays', hidden: true, },
                        { name: 'Extra_Remarks', index: 'Extra_Remarks', hidden: true, align: 'right', editable: false },
                        { name: 'TotOrdered_Qty', index: 'TotOrdered_Qty', hidden: true, },
                        { name: 'Totrecvd_qty', index: 'Totrecvd_qty', hidden: true, },
                        { name: 'Recvd_qty', index: 'Recvd_qty', hidden: true, },
                        { name: 'TotConsumption', index: 'TotConsumption', hidden: true, },
                        { name: 'FabricID', index: 'FabricID', hidden: true, align: 'left', editable: false },
                        { name: 'PrintID', index: 'PrintID', hidden: true, align: 'left', editable: false },
                        { name: 'ColourId', index: 'ColourId', hidden: true, align: 'left', editable: false },
                        { name: 'QualityId', index: 'QualityId', hidden: true, align: 'left', editable: false },
                        { name: 'UnitId', index: 'UnitId', hidden: true, align: 'left', editable: false },
                        { name: 'Key_Number', index: 'Key_Number', hidden: true, align: 'left', editable: false },
                        { name: 'STYLE', index: 'STYLE', hidden: true, align: 'left', editable: false },
                        { name: 'BuyerId', index: 'BuyerId', hidden: true, align: 'left', editable: false },
                        { name: 'Style_Fab_id', index: 'Style_Fab_id', hidden: true, align: 'left', editable: false },
                        { name: 'Vendor', index: 'Vendor', hidden: true, align: 'left', editable: false },
                        { name: 'Buyer', index: 'Buyer', hidden: true, align: 'left', editable: false },
                        { name: 'Premises', index: 'Premises', hidden: true, align: 'left', editable: false },
                        { name: 'PoNo', index: 'PoNo', hidden: true, align: 'left', editable: false },
                        { name: 'SmlQtyFit', index: 'SmlQtyFit', hidden: true, align: 'left', editable: false },
                        { name: 'CplRequired', index: 'CplRequired', hidden: true, align: 'left', editable: false },
                        { name: 'ApporexRate', index: 'ApporexRate', hidden: true, align: 'left', editable: false },
                        { name: 'Approval', index: 'Approval', hidden: true, align: 'left', editable: false },
                        { name: 'preparedby', index: 'preparedby', hidden: true, align: 'left', editable: false },
                        { name: 'status', index: 'status', hidden: true, align: 'left', editable: false },
                        { name: 'Delv_At', index: 'Delv_At', hidden: true, align: 'left', editable: false },
                        { name: 'PORemarks', index: 'PORemarks', hidden: true, align: 'left', editable: false },
                        { name: 'Total_Qty', index: 'Total_Qty', hidden: true, align: 'left', editable: false },
                        { name: 'ExtraPerchk', index: 'ExtraPerchk', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'Round_Factor', index: 'Round_Factor', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'cplshrinkage', index: 'cplshrinkage', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'TwrdExtraCttng', index: 'TwrdExtraCttng', width: 40, align: 'right', editable: false, hidden: true },
                        { name: 'UniqueId', index: 'UniqueId', width: 40, align: 'right', editable: false, hidden: true },

        ],
        pager: '#pagingGridDetail',
        rowNum: 50,
        height: 210,
        width: 1100,
        sortorder: 'desc',
        viewrecords: true,
        gridview: true,
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        cellEdit: true,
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
    //  $("#GridSearchPO").jqGrid('filterToolbar', { autosearch: false, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
//Bind Search Po
function BindSearchPO(ReqnoSelected, KeyNo, FabrictypeSelected, SelPurchaseType, StatusSelected, Style) {
    $('#GridSearchPO').jqGrid('GridUnload')
    $("#GridSearchPO").jqGrid({
        url: 'FabricRequition.aspx/GetPOSearchData',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { ReqNo: ReqnoSelected, Keynumber: KeyNo, PurchaseType: SelPurchaseType, process: FabrictypeSelected, Status: StatusSelected, styleid: Style },
        colNames: [' ', 'Buyer', 'Style#', 'Key#', 'BuyerPO#', 'PO Date', 'Qty', ],
        colModel: [
              {
                  name: 'select', label: 'select', width: 70, search: false, editable: false, align: 'center',
                  formatter: function radio(cellValue, option) {

                      return '<input type="radio" id="RDGrid' + option.rowId + '" name="radio_' + option.gid + '" onclick=SearchPO(' + option.rowId + ');  />';
                  }
              },
                        { name: 'Buyer', index: 'Buyer', hidden: true, align: 'left', search: true },
                        { name: 'StyleNo', index: 'StyleNo', width: 100, align: 'left', editable: false, search: true },
                        { name: 'Key_number', index: 'Key_number', width: 80, align: 'left', editable: false, search: true },
                        { name: 'PoNumber', index: 'PoNumber', width: 80, align: 'left', editable: false, search: true },
                        { name: 'PO_Date', index: 'PO_Date', width: 130, align: 'left', editable: false, search: true },
                        { name: 'Qty', index: 'Qty', width: 60, align: 'left', editable: false, search: true },
        ],
        viewrecords: true,
        add: true,
        height: 118,
        pager: '#GridSearchPOpaging',
        width: 500,
        rowNum: 20,
        rowList: [50, 150, 200],
        ignoreCase: true,
        edit: true,
        addtext: 'Add',
        cellEdit: true,
        cellsubmit: 'clientArray',
        editurl: 'clientArray',
        edittext: 'Edit',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        cmTemplate: { editable: true },
        prmNames: { npage: 'npage' },
        searchoptions: {
            attr: {
                maxlength: 6,
                size: 6,
                style: "width:auto;padding:0;max-width:20px;float:left;text-align:left"
            }
        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
            id: "0",
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;
        }
    });
    $("#GridSearchPO").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
//Bind SearchBoxGrid
function BindSearchBoxGrid() {
    $('#SearchBoxGrid').jqGrid('GridUnload')
    $("#SearchBoxGrid").jqGrid({
        url: 'FabricRequition.aspx/BindSearchRequisition',
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {},
        colNames: ['Buyer', 'Style', 'KeyNumber', 'Requisition No', ''],
        colModel: [
                        { name: 'Buyer', index: 'Buyer', width: 150, align: 'left', search: true },
                        { name: 'STYLENO', index: 'STYLENO', width: 150, align: 'left', editable: false, search: true },
                        { name: 'Key_Number', index: 'Key_Number', width: 120, align: 'left', editable: false, search: true },
                        { name: 'Req_no', index: 'Req_no', width: 100, align: 'left', editable: false, search: true },

                          {
                              name: 'Edit', index: 'Edit', width: 80, align: 'center', editable: false, search: false, fixed: true,
                              formatter: EditSearcBox
                          },
        ],
        viewrecords: true,
        height: 180,
        pager: '#SearchGridBoxPagging',
        width: 600,
        rowNum: 100,
        rowList: [100, 200],
        // sortname: 'Key_Number',
        sortorder: 'desc',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        //onSelectRow: function (rowid, icol, cellcontent, e) {           
        //}     
    });
    // $("#SearchBoxGrid").setGridParam({ sortname: 'Req_no', sortorder: 'desc' }).trigger('reloadGrid');
    jQuery("#SearchBoxGrid").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
function EditSearcBox(cellvalue, options, rowObject) {
    var link = '<div id="addbutton"><img src="../../../images/EditRecord.png" id="imgEdit" style="width:20px;height:20px" onclick="addReqNO(' + options.rowId + ');" title="Click to edit"/></div>';
    return link;
}
function addReqNO(id, rowId) {

    var grid = $('#SearchBoxGrid');
    var myCellData = grid.jqGrid('getCell', id, 'Req_no');
    // alert(myCellData)
    $('#lblReNo').text('');
    $('#lblReNo').text(myCellData);
    $('#DDL_ReqNo').find('option').remove();
    $("#DDL_ReqNo").append('<option>' + myCellData + '</option>');
    $('#SearchDiv').dialog('close');

    BindOneFieds(myCellData);
    BindtWoFieds(myCellData);
    BindthreeFieds();
    BindFourFields(myCellData);
    BindFiveFields();

    $("#btn_Save").hide();
    $("#btn_update").show();
    $("#btn_print").show();
    $("#Dll_fabricType").attr("disabled", "disabled");
    $("#Dll_purchasetype").attr("disabled", "disabled");
    $("#Dll_status").attr("disabled", "disabled");
    $("#pofrom").attr("disabled", "disabled");
    $("#FabSupp").attr("disabled", "disabled");
    $("#ddl_AuthorizeBy").attr("disabled", "disabled");
    $("#Dll_Buyer").attr("disabled", "disabled");
    $("#txtkeynumber").attr("disabled", "disabled");
    $("#txtStyle").attr("disabled", "disabled");
    $("#DDl_Fabric").attr("disabled", "disabled");
    $("#DDL_Colour").attr("disabled", "disabled");
    $("#DDl_Print").attr("disabled", "disabled");
    $("#DDL_Quality").attr("disabled", "disabled");
    $("#DDl_Process").attr("disabled", "disabled");

}
function BindOneFieds(ReqnoSelected) {
    var DDLFabric = $('#Dll_fabricType').find("option:selected");
    var FabrictypeSelected = DDLFabric.text();

    var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
    var SelPurchaseType = DDLPurchaseType.val();

    var DDLStatus = $('#Dll_status').find("option:selected");
    var StatusSelected = DDLStatus.val();

    var Dll_Buyer = $('#Dll_Buyer').find("option:selected");
    var SelDll_Buyer = Dll_Buyer.val();

    var DDLSyle = $('#txtStyle').val();


    var DLL_Pofrom = $('#pofrom').find("option:selected");
    var SelDLL_Pofrom = DLL_Pofrom.text();

    var DLL_Supplier = $('#FabSupp').find("option:selected");
    var SelDLL_Supplier = DLL_Supplier.val();


    var DLLFabricc = $('#DDl_Fabric').find("option:selected");
    var SelDLLFabricc = DLLFabricc.val();

    var DLLPrint = $('#DDl_Print').find("option:selected");
    var SelDLLPrint = DLLPrint.val();

    var DLLColour = $('#DDL_Colour').find("option:selected");
    var SelDLLColour = DLLColour.val();

    var DLLQuality = $('#DDL_Quality').find("option:selected");
    var SelDLLQuality = DLLQuality.val();

    var DLLProcess = $('#DDl_Process').find("option:selected");
    var SelDLLProcess = DLLProcess.val();

    if (ReqnoSelected.toUpperCase() != "-SELECT-")
        $('#lblReNo').text(ReqnoSelected);
    else
        $('#lblReNo').text('');
    ReBindStyle(ReqnoSelected);
    RBindfabric(ReqnoSelected);
    RBindPrint(ReqnoSelected);
    REBindColour(ReqnoSelected);
    REBindQuality(ReqnoSelected);
    REBindProcess(ReqnoSelected);
    BindPofrom(ReqnoSelected);
    ReBindKeynumber(ReqnoSelected);
    REBindBuyer(ReqnoSelected)
    var KeyNo = GetSelectedKEy();

    BindGrid(KeyNo, 0, 0, 0, ReqnoSelected, 0, 0, 0, 0);
}
function BindtWoFieds(ReqnoSelected) {
    var DDLFabric = $('#Dll_fabricType').find("option:selected");
    var FabrictypeSelected = DDLFabric.text();
    var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
    var SelPurchaseType = DDLPurchaseType.val();
    var DDLStatus = $('#Dll_status').find("option:selected");
    var StatusSelected = DDLStatus.val();
    var Dll_Buyer = $('#Dll_Buyer').find("option:selected");
    var SelDll_Buyer = Dll_Buyer.val();
    var DDLSyle = $('#txtStyle').val();
    var DLL_Pofrom = $('#pofrom').find("option:selected");
    var SelDLL_Pofrom = DLL_Pofrom.text();
    var DLL_Supplier = $('#FabSupp').find("option:selected");
    var SelDLL_Supplier = DLL_Supplier.val();

    var DLLFabricc = $('#DDl_Fabric').find("option:selected");
    var SelDLLFabricc = DLLFabricc.val();

    var DLLPrint = $('#DDl_Print').find("option:selected");
    var SelDLLPrint = DLLPrint.val();
    var DLLColour = $('#DDL_Colour').find("option:selected");
    var SelDLLColour = DLLColour.val();
    var DLLQuality = $('#DDL_Quality').find("option:selected");
    var SelDLLQuality = DLLQuality.val();
    var DLLProcess = $('#DDl_Process').find("option:selected");
    var SelDLLProcess = DLLProcess.val();
    setTimeout(function () {
        var KeyNo = GetSelectedKEy();
        BindGridDetail(KeyNo, 0, 0, 0, ReqnoSelected, 0, 0, 0, 0);
    }, 3000);
}
function BindthreeFieds() {
    setTimeout(function () {
        var ids = jQuery("#dataGridDetail").getDataIDs();
        var GSelProcess = $('#dataGridDetail').jqGrid("getCell", 1, 'Process');
        $("#Dll_fabricType").val($("#Dll_fabricType" + " option").filter(function () { return this.text.toUpperCase() == GSelProcess.toUpperCase() }).val());

        var GSelpurchase_type = $('#dataGridDetail').jqGrid("getCell", 1, 'purchase_type');
        $("#Dll_purchasetype").val(GSelpurchase_type).attr("selected", "selected");

        if (GSelpurchase_type == 1) {
            $(".Supplier").show();
        }
        else if (GSelpurchase_type == 2) {
            $(".Supplier").hide();
        }
        var GSelBuyer = $('#dataGridDetail').jqGrid("getCell", 1, 'Buyer');
        $("#Dll_Buyer").val($("#Dll_Buyer" + " option").filter(function () { return this.text.toUpperCase() == GSelBuyer.toUpperCase() }).val());
        var GSelFABRIC = $('#dataGridDetail').jqGrid("getCell", 1, 'FABRIC');
        $("#DDlFab").val($("#DDl_Fabric" + " option").filter(function () { return this.text.toUpperCase() == GSelFABRIC.toUpperCase() }).val());

        var GSelPrint = $('#dataGridDetail').jqGrid("getCell", 1, 'Print');
        $("#DDlPrint").val($("#DDl_Print" + " option").filter(function () { return this.text.toUpperCase() == GSelPrint.toUpperCase() }).val());

        var GSelColour = $('#dataGridDetail').jqGrid("getCell", 1, 'Colour');
        $("#DDLColour").val($("#DDL_Colour" + " option").filter(function () { return this.text.toUpperCase() == GSelColour.toUpperCase() }).val());

        var GSelQUALITY = $('#dataGridDetail').jqGrid("getCell", 1, 'QUALITY');
        $("#DDLQuality").val($("#DDL_Quality" + " option").filter(function () { return this.text.toUpperCase() == GSelQUALITY.toUpperCase() }).val());

        var GSelProcess = $('#dataGridDetail').jqGrid("getCell", 1, 'Process');
        $("#DDlProcess").val($("#DDl_Process" + " option").filter(function () { return this.text.toUpperCase() == GSelProcess.toUpperCase() }).val());

        var GSelVendor = $('#dataGridDetail').jqGrid("getCell", 1, 'Vendor');
        $("#FabSupp").val(GSelVendor).attr("selected", "selected");

        var Gstatus = $('#dataGridDetail').jqGrid("getCell", 1, 'status');
        $("#Dll_status").val(Gstatus).attr("selected", "selected");
        if (Gstatus == 2) {
            $(".AuthorizeBy").show();
        }
        else if (Gstatus == 1) {
            $(".AuthorizeBy").hide();
        }
        var Gddl_AuthorizeBy = $('#dataGridDetail').jqGrid("getCell", 1, 'preparedby');
        $("#ddl_AuthorizeBy").val($("#ddl_AuthorizeBy" + " option").filter(function () { return this.text.toUpperCase() == Gddl_AuthorizeBy.toUpperCase() }).val());
        //  $("#ddl_AuthorizeBy").val(Gstatus).attr("selected", "selected");
        //  preparedby
        var GSelPremises = $('#dataGridDetail').jqGrid("getCell", 1, 'Delv_At');
        $("#pofrom").val(GSelPremises).attr("selected", "selected");
        var PORemarks = $('#dataGridDetail').jqGrid("getCell", 1, 'PORemarks');
        $("#TxtReqRemarks").val(PORemarks);

    }, 5000);
}
function BindFourFields(ReqnoSelected) {
    setTimeout(function () {
        var deferred = $.Deferred();

        var DDLFabric = $('#Dll_fabricType').find("option:selected");
        var FabrictypeSelected = DDLFabric.text();

        var DDLPurchaseType = $('#Dll_purchasetype').find("option:selected");
        var SelPurchaseType = DDLPurchaseType.val();

        var DDLStatus = $('#Dll_status').find("option:selected");
        var StatusSelected = DDLStatus.val();
        var KeyNo = GetSelectedKEy();

        BindSearchPO(ReqnoSelected, KeyNo, 0, 0, 0, 0);

        deferred.resolve();
        return deferred.promise();
    }, 2000);
}
function BindFiveFields() {
    setTimeout(function () {
        //   var deferred = $.Deferred();
        //alert("HI")
        var idDetails = jQuery("#GridSearchPO").getDataIDs();
        var idGridDetail = jQuery("#dataGridDetail").getDataIDs();
        var MainPoNo = $('#dataGridDetail').jqGrid("getCell", idGridDetail[0], 'PoNo');
        for (var i = 0 ; i < idDetails.length; i++) {
            var GetPoNumber = $('#GridSearchPO').jqGrid("getCell", idDetails[i], 'PoNumber');
            if (GetPoNumber == MainPoNo) {
                var noId = i + 1;
                var ControlId = "RDGrid" + noId + " ";

                $("input[id=" + ControlId + "]").attr('checked', 'checked');
            }
        }
        //  deferred.resolve();
        //  return deferred.promise();
    }, 7000);
}
//Bind ReqNoSearch
var currIndex = 0;
function SelectGridRows(CurrValue, next, prev) {
    var row = 0;
    var MaxRow = $("#dataGridDetail").getRowData().length

    if (next == 0 && prev == 0) {
        // row = $('#dataGridDetail').getGridParam("selrow");
        currIndex = CurrValue;
    }
    else {
        if (next == 1 && currIndex < MaxRow - 1)
            currIndex = parseInt(currIndex) + 1;
        else if (prev == 1 && (currIndex > 0 && currIndex < MaxRow))
            currIndex = parseInt(currIndex) - 1;
        else
            currIndex = 0;
    }
    var ids = jQuery("#dataGridDetail").getDataIDs();
    var MovIndex = parseInt(currIndex);
    // alert(MovIndex);
    //    var idDetails = jQuery("#dataGridDetail").getDataIDs();
    var GFabric = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'FABRIC');
    var GPrint = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Print');
    var GColour = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Colour');
    var GQUALITY = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'QUALITY');
    var GOrdered_Qty = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Ordered_Qty');
    var GCurrReq = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'CurrReq');
    var GRowindex = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Headindex');
    var GProcess = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Process');
    var GUOM = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'UOM');
    var GtotalRequired = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Require_Qty');
    var Galreadymade = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'alreadymade');
    var GCurrReq = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'CurrReq');
    var GExtraPer = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'ExtraPer');
    var Gconsumption = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'consumption');
    var Gwidth = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'width');
    var Gfabric_type = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'fabric_type');
    var Gpurchase_type = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'purchase_type');
    var GUNITS = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'UNITS');
    var Gcutting_avg = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'cutting_avg');
    var GProd_Avg = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Prod_Avg');
    var Grequired_for = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'required_for');
    var GDaysType = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'DaysType');
    var GFabricDays = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'FabricDays');
    var GRemark = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Remark');
    var GTotOrdered_Qty = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'TotOrdered_Qty');
    var GTotrecvd_qty = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Totrecvd_qty');
    var GRecvd_qty = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Recvd_qty');
    var GTotConsumption = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'TotConsumption');
    var GtotalRequired_cal = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'totalRequired_cal');
    var GExtra_Remarks = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Extra_Remarks');
    var GTotal_Qty = $('#dataGridDetail').jqGrid("getCell", ids[MovIndex], 'Total_Qty');


    $("[id$=txtFabric]").val(GFabric);
    $("[id$=TxtCUOM]").val(GUOM);
    $("[id$=txtPrint]").val(GPrint);
    $("[id$=txtColor]").val(GColour);
    $("[id$=txtQuality]").val(GQUALITY);
    $("[id$=txtWidth]").val(Gwidth);
    $("[id$=txt_FabricType]").val(Gfabric_type);
    $("[id$=txt_PurchaseType]").val(Gpurchase_type);
    $("[id$=txt_PUOM]").val(GUOM);
    $("[id$=txt_Remark]").val(GExtra_Remarks);
    $("[id$=txtsamCutAvg]").val(Gcutting_avg);
    $("[id$=txt_ProdAvg]").val(GProd_Avg);
    $("[id$=txtFinalAvg]").val(Gcutting_avg);
    $("[id$=txtProcess]").val(GProcess);
    $("[id$=txt_ProcessMain]").val(GProcess);
    $("[id$=txt_ReqFor]").val(Grequired_for);
    $("[id$=txt_RIHType]").val(GDaysType);
    $("[id$=txt_RIHDays]").val(GFabricDays);
    $("[id$=aTotal]").val(GtotalRequired);
    $("[id$=aReq_Raised]").val(GTotrecvd_qty);
    $("[id$=TxtCurrReq]").val(GCurrReq);
    $("[id$=TxtExtraPer]").val(GExtraPer);
    $("[id$=LblPoBalance]").val(GTotConsumption);
    $("[id$=aPomade]").val(GTotConsumption);
    $("[id$=lbltotalQty]").text(Math.round(GTotal_Qty));
}
//Model Popup outside Jqgrid
function edValueKeyPress(id) {
    $("#divprepopup").dialog({
        //    title: "Requisition Edit Form",
        width: 435,
        height: 'auto',
        resizable: false,
        modal: true,
        autoOpen: false,
        align: 'scenter'
    });
    var Dll_fabricType = $("#Dll_fabricType").find("option:selected");
    var SelDll_fabricType = Dll_fabricType.val();
    if (SelDll_fabricType == 1) {
        $("#hidegray").show();
        $(".HideTr").hide();
    }
    else if (SelDll_fabricType == 2) {
        $("#hidegray").hide();
        $(".HideTr").show();
    }
    $("#TxtSampleQty").keyup(function (e) {
        var row = $('#dataGrid').getGridParam("selrow");
        var UOM = $('#dataGrid').jqGrid('getCell', row, 'UOM');

        if (UOM == 'KG') {
            if ($(this).val() > 20)
                alert("Please Enter Less than 20")
            $(this).val(0)
        }
        else {
            if ($(this).val() > 100) {
                alert("Please Enter Less than 100")
                $(this).val(0)
            }
        }
    });
    var selectedRowId = $('#dataGrid').jqGrid('getGridParam', 'selrow');
    var Remarks = $('#dataGrid').jqGrid('getCell', selectedRowId, 'Extra_Remarks');
    $("#TxtRemarks").val(Remarks);
    $("#TxtTowardsCPL").val(0);
    $("#TxtSampleQty").val(0);
    $("#TxtTowardsFabLayer").val(0);
    $("#txtTextraCuttng").val(0);
    $("#txtappoxrate").val(0);

    $("#LblTowardsCPLCal").text('0');
    $("#LblTowardsFabLayer").text('0');
    $("#LblExtraCut").text('0');
    $("#LblTotCalExtra").text('0');

    $('#divprepopup').data('RowId', id)
    $('#divprepopup').dialog('open');
    $('#divprepopup').parent().appendTo($("form:first"))
    return false;
};
function SearchPupopRequisition() {
    $("#SearchDiv").dialog({
        // title: "Search Requisition Number",
        width: 630,
        height: 305,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center']
        //   show: 'blind',
        //  hide: 'blind',
    });
    $('#SearchDiv').dialog('open');
    $('#SearchDiv').parent().appendTo($("form:first"))
    return false;


};
function popRegisterButton(value, att, record) {
    // debugger;
    var Extraperr = record.ExtraPer;
    var renderEditBtn = '<input id="edValue" type="text"  onKeyUp="edValueKeyPress(' + Extraperr + ')" value=' + Extraperr + '>';
    return renderEditBtn;
}
function BindApprovRemark() {
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/BindApprovRemark",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $("select[name='NM_ApprovRemark']").append($("<option></option>").attr("value", this.Extra_Remarks).text(this.Extra_Remarks));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function StyleWiseBreakup2Grid(saverow, savecol) {
    saverow = saverow - 1;
    var ids = jQuery("#dataGrid").getDataIDs();
    var idDetails = jQuery("#dataGridDetail").getDataIDs();

    var DuniqueId = $('#dataGridDetail').jqGrid("getCell", idDetails[saverow], 'HeadId');
    var TotOFDet = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var DCurrID = $('#dataGridDetail').jqGrid("getCell", idDetails[saverow], 'HeadId');
        var DCurrReqQty = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'CurrReq');
        if (DuniqueId == DCurrID) {
            TotOFDet += parseFloat(DCurrReqQty);
        }
    }

    for (var i = 0; i < ids.length; i++) {
        var DCurrMainID = $('#dataGrid').jqGrid("getCell", ids[i], 'Headindex');
        if (DuniqueId == DCurrMainID)
            $("#dataGrid").jqGrid('setCell', ids[i], 'CurrReq', TotOFDet);

    }


    //var ids = jQuery("#dataGrid").getDataIDs();
    //var idDetails = jQuery("#dataGridDetail").getDataIDs();
    //var summarycal = 0;
    //for (var i = 0; i < ids.length; i++) {
    //    var GRowindex = $('#dataGrid').jqGrid("getCell", ids[i], 'Headindex');
    //    for (var j = 0; j < idDetails.length; j++) {
    //        var DuniqueId = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'HeadId');
    //        var DCurrReq = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'CurrReq');
    //        var ActValue = parseFloat(DCurrReq);
    //        if (DuniqueId == GRowindex) {
    //            ActValue = ActValue + summarycal;
    //            $("#dataGrid").jqGrid('setCell', idDetails[j], 'CurrReq', ActValue);
    //        }
    //        else {
    //            $("#dataGrid").jqGrid('setCell', idDetails[j], 'CurrReq', ActValue);

    //            ActValue = 0;
    //        }
    //    }
    //}
}
function StyleWiseBreakup(saverow, savecol) {
    saverow = saverow - 1;


    var ids = jQuery("#dataGrid").getDataIDs();
    var idDetails = jQuery("#dataGridDetail").getDataIDs();


    var selectreqtobemade = $('#dataGrid').jqGrid('getCell', ids[saverow], 'reqtobemade');
    var CurrReq = $('#dataGrid').jqGrid('getCell', ids[saverow], 'CurrReq');

    var limit = parseFloat(selectreqtobemade)
    if (parseFloat(CurrReq) > parseFloat(limit)) {
        $("#dataGrid").jqGrid('setCell', ids[saverow], 'CurrReq', 0);
        alert("Please Enter Less Than Requisition Qty")
    }

    for (var i = 0; i < ids.length; i++) {
        var GFabric = $('#dataGrid').jqGrid("getCell", ids[i], 'FABRIC');
        var GPrint = $('#dataGrid').jqGrid("getCell", ids[i], 'Print');
        var GColour = $('#dataGrid').jqGrid("getCell", ids[i], 'Colour');
        var GQUALITY = $('#dataGrid').jqGrid("getCell", ids[i], 'QUALITY');
        var GOrdered_Qty = $('#dataGrid').jqGrid("getCell", ids[i], 'Ordered_Qty');
        var GCurrReq = $('#dataGrid').jqGrid("getCell", ids[i], 'CurrReq');
        var GRowindex = $('#dataGrid').jqGrid("getCell", ids[i], 'Headindex');
        //  alert(GRowindex)
        var ActValue = parseFloat(GCurrReq);
        for (var j = 0; j < idDetails.length; j++) {

            var DFabric = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'FABRIC');
            var DPrint = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'Print');
            var DColour = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'Colour');
            var DQUALITY = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'QUALITY');
            var DOrdered_Qty = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'Ordered_Qty');
            var DCurrReq = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'CurrReq');
            var DRowindex = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'Detailindex');
            var DuniqueId = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'HeadId');
            var DExtraPer = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'ExtraPer');
            var DBalQty = $('#dataGridDetail').jqGrid("getCell", idDetails[j], 'BalQty');

            var selectreqtobemade = $('#dataGridDetail').jqGrid('getCell', idDetails[j], 'reqtobemade');

            var CalQty = DBalQty;
            if (GRowindex == DuniqueId) {
                if (ActValue >= CalQty) {
                    // ActValue = '';
                    ActValue = ActValue - CalQty;

                    $("#dataGridDetail").jqGrid('setCell', idDetails[j], 'CurrReq', ActValue);
                }
                else {
                    $("#dataGridDetail").jqGrid('setCell', idDetails[j], 'CurrReq', ActValue);

                    ActValue = 0;
                }
            }
        }
    }
}
function SearchPO(id, rowId) {
    var grid = $('#GridSearchPO');
    var SPONO = grid.jqGrid('getCell', id, 'PoNumber');
    var SPODate = grid.jqGrid('getCell', id, 'PO_Date');

    $('#LblSelPONo').text(SPONO);
    $('#LblSelPOdate').text(SPODate);

}
//Update Requisition All Data
function jsonObject() { };
var reqListObject = new jsonObject();
//SaveAll2GridData
function Saverequisition(type) {
    var LblReqno = $('#lblReNo').text();
    var DLLFabSupp = $('#FabSupp').find("option:selected");
    var SelFabSupp = DLLFabSupp.val();
    var Dll_status = $('#Dll_status').find("option:selected");
    var Selstatus = Dll_status.val();
    var DLLAuthorizeBy = 0;
    var SelAuthorizeBy = 0;
    if (Selstatus == 1) {
        DLLAuthorizeBy = $('#ddl_AuthorizeBy').find("option:selected");
        SelAuthorizeBy = '';
    } else if (Selstatus == 2) {
        DLLAuthorizeBy = $('#ddl_AuthorizeBy').find("option:selected");
        SelAuthorizeBy = DLLAuthorizeBy.text();
    }
    var Dll_pofrom = $('#pofrom').find("option:selected");
    var selpofrom = Dll_pofrom.val();
    var UserRemrks = $('#TxtReqRemarks').val();
    var MstPONo = $('#LblSelPONo').text();
    var MstPODate = $('#LblSelPOdate').text();
    var GridJdata = $("#dataGridDetail").getRowData();
    $.ajax({
        type: 'POST',
        url: 'FabricRequition.aspx/BindDataJQ',
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",Req_No:" + JSON.stringify(LblReqno) + ",vendor:" + JSON.stringify(SelFabSupp) + ",AuthorizeBy:" + JSON.stringify(SelAuthorizeBy) + ",Status:" + JSON.stringify(Selstatus) + ",DelvAt:" + JSON.stringify(selpofrom) + ",Remarks:" + JSON.stringify(UserRemrks) + ",MstPONo:" + JSON.stringify(MstPONo) + ",MstPODate:" + JSON.stringify(MstPODate) + ",type:" + JSON.stringify(type) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {
            alert("Record saved Sucessfully !");
        }
    });
}
function mulitpledatasend() {
    //  var gridData = $("#dataGridDetail").getRowData();
    //  var postData = JSON.stringify(gridData);
    //    alert(postData)
    //   alert("JSON serialized jqGrid data:\n" + postData);
    //var arr = { ko: 'Moscow' };
    // var yu = 'A';
    //$.ajax({

    //    type: "POST",
    //    url: "FabricRequition.aspx/BindDataJQ",
    //    contentType: "application/json; charset=utf-8",
    //    data: JSON.stringify(arr),
    //    dataType: "json",
    //    success: function (response) {

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }    
    //   var row = 0;
    //     var headid = $("#dataGridDetail").jqGrid('getGridParam', 'Detailindex');
    //    var headid = $('#dataGridDetail').jqGrid("getCell", row, 'data')
    // var selectedRowId = $('#dataGridDetail').jqGrid('getGridParam', 'selrow');
    //   var columnName = $('#dataGridDetail').jqGrid('getCell', selectedRowId, 'Detailindex');

    var gridData = jQuery("#dataGridDetail").getRowData();
    var postData = JSON.stringify(gridData);
    //   postData = "'"+ postData +"'"
    //alert("JSON serialized jqGrid data:\n" + postData);
    // Saverequisition()
    //  var jsontext = JSON.stringify('{"Griddata":'(JSON.stringify(reqListObject)) + '}')
    var jsontext = JSON.stringify("[{'HeadId':'1','Keynumber':'RAYON','Style':'1P3590'}]");

    $.ajax(
    {
        type: "GET",
        async: false,
        url: "FabricRequition.aspx/BindDataJQ",
        // data: JSON.stringify({ Buyer: 0, Style: 0 }),

        data: { Griddata: jsontext },//Process,purtype
        dataType: "json",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            //$.each(response.d, function () {
            //    $('#DLL_SBuyer').append($("<option></option>").attr("value", this.Id).text(this.Buyer_Name));
            //});
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }


        //type: "POST",
        //url: "FabricRequition.aspx/BindDataJQ",
        //contentType: "application/json; charset=utf-8",
        //data: { jgGridData: "Hello" },
        //data: postData,
        //dataType: "json",
        //success: function () {
        //    alert("Sucess");
        //    check = check + 1;
        //},
        //error: function () {
        //    alret("Faild")
        //}

    });
}
function RBindfabric(ReqnoSelected) {

    $('#DDl_Fabric').find('option').remove();
    ReqnoSelected = "'" + ReqnoSelected + "'";
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/REFabric",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: ReqnoSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDl_Fabric').append($("<option></option>").attr("value", this.id).text(this.fabric));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function RBindPrint(ReqnoSelected) {

    ReqnoSelected = "'" + ReqnoSelected + "'";

    $('#DDl_Print').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/RePrint",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: ReqnoSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDl_Print').append($("<option></option>").attr("value", this.id).text(this.print));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function REBindColour(ReqnoSelected) {

    ReqnoSelected = "'" + ReqnoSelected + "'";
    $('#DDL_Colour').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/ReBindColour",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: ReqnoSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDL_Colour').append($("<option></option>").attr("value", this.id).text(this.colour));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function REBindQuality(ReqnoSelected) {
    ReqnoSelected = "'" + ReqnoSelected + "'";
    $('#DDL_Quality').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/REBindQuality",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: ReqnoSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDL_Quality').append($("<option></option>").attr("value", this.id).text(this.Quality));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function REBindProcess(ReqnoSelected) {
    ReqnoSelected = "'" + ReqnoSelected + "'";
    $('#DDl_Process').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/ReBindProcess",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: ReqnoSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#DDl_Process').append($("<option></option>").attr("value", this.Process).text(this.Process));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function REBindBuyer(ReqnoSelected) {
    ReqnoSelected = "'" + ReqnoSelected + "'";
    $('#Dll_Buyer').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: "FabricRequition.aspx/RBindBuyer",
        contentType: "application/json; charset=utf-8",
        data: { ReqNo: ReqnoSelected },
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $('#Dll_Buyer').append($("<option></option>").attr("value", this.Id).text(this.Buyer_Name));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function CheckSession() {


    return $.ajax(
      {
          type: "GET",
          url: "FabricRequition.aspx/CountSession",
          contentType: "application/json; charset=utf-8",
          data: {},
          dataType: "json",
          async: false,
          success: function (response) {

              if (response.d == 0) {
                  alert("Session Expired.Please Re-Login To do current  process...");
              }

          },
          failure: function (errMsg) {
              $('#errorMessage').text(errMsg);
          }
      }).responseText;
}
