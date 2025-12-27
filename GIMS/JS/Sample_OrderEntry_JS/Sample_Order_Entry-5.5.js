var URL = "Sample_Order.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    GeneraterefNumber();
    BindSearchColour();

    $('#TxtOrderDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: 0,
        maxDate: 0,
    }).datepicker("setDate", "0");

    $('#TxtOrderDate').attr("disabled", "disabled");

    $('#txtSampleDelDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 9,
        minDate: 0,
    }).datepicker("setDate", "0");

    $('#txtPattRecvDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 30,
        minDate: -30,
    }).datepicker("setDate", "0");

    $('#txtGSSDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 30,
        minDate: -30,
    }).datepicker("setDate", "0");


    $('#btnRepresh').click(function () {
        location.reload();
    });
    $("#btnADD").removeClass();
    $("#btnADD").addClass('BtnActive');
    $("#btnADD").click(function () {
        ResetControl();
        $("#btnEDIT").removeClass('BtnActive');
        $("#btnEDIT").addClass('ButtonNormal');

        $(this).removeClass('ButtonNormal');
        $(this).addClass('BtnActive');
        $("#btnPrint").hide();
        $("#btnSave").val("Save");
        $("#btnSave").show();
        $("#Dv_Buyer").jqxComboBox({ disabled: false });

        $("#TxtStyle").hide();
        $("#DV_Style").show();
        $("#btnAddTag").show();

        $("#TxtStyle").val('');
    });

    $("#TxtNoOfDays").blur(function () {
        var Day = $("#TxtNoOfDays").val();
        if (parseInt(Day) > 0) {
            $('#txtSampleDelDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 9,
                minDate: 0,
            }).datepicker("setDate", Day);
        }
    })

    $("#DDLTypesOfGarments").change(function () {
        if ($("#btnSave").val() != 'Update')
            ChangeSamplingType();
    })

    $("#btnAddTag").click(function () {
        $("#DvTagPattern").dialog({
            autoOpen: true,
            modal: true,
            resizable: false,
            position: ['center', 'center'],
            //show: 'blind',
            //hide: 'blind',
            height: 200,
            width: 300,
            title: "Select Pattern",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");;

        BindTagStyle();
    });

    $("#btnTagPattern").click(function () {
        var KeyNumber = $("#txtTagRefNo").val();
        BindAllfields(KeyNumber, 0);

        $("#DvTagPattern").dialog('close');
    });


    $("#btnEDIT").click(function () {
        $("#btnADD").removeClass('BtnActive');
        $("#btnADD").addClass('ButtonNormal');
        $(this).removeClass('ButtonNormal');
        $(this).addClass('BtnActive');

        $("#DvEditDialog").dialog({
            autoOpen: true,
            modal: true,
            resizable: false,
            position: ['center', 'center'],
            //show: 'blind',
            //hide: 'blind',
            height: 500,
            width: 800,
            title: "Edit Sample Order",
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");;

        BindSearchChallanNo();
        BindSearchBuyer();
        // BindSearchColour();
        BindSearchSamplingType();
    });
    BindBuyer(0);
    //$("#DV_Style").on('select', function (event) {
    //    if (event.args) {
    //        var item = event.args.item;
    //        if (item) {
    //            if ($("#btnSave").val() != 'Update') {
    //                Bind_SamplingType('', '');
    //            }
    //        }
    //    }
    //});



    $(document).on("select", "#DV_Style", function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                var item = event.args.item;
                if (item) {
                    if ($("#btnSave").val() != 'Update') {
                        Bind_SamplingType('', '');

                        BindActivityGrid();
                    }
                }
            }
        }
    });

    Bind_Fabric(0);
    $("#TxtFabric").bind("keyup", function (e) {
        Bind_Fabric(0);
        ExpandDropdown("#DDLFabric", "#TxtFabric", "Fabric");
    });
    $("#TxtFabric").bind("click", function (e) {
        ExpandDropdown("#DDLFabric", "#TxtFabric", "Fabric");
    });
    $('#DDLFabric').change(function () {
        $("#TxtFabric").val($(this).find('option:selected').text());
    });
    BindGarmentDes('');
    $('#ChkReDo').change(function () {
        Bind_SamplingType('', '');
    });
    BindSizeType(0);
    $("#TxtSizeType").bind("keyup", function (e) {
        BindSizeType(0);
        ExpandDropdown("#DDLSizeType", "#TxtSizeType", "SizeType");
    });
    $("#TxtSizeType").bind("click", function (e) {
        //   $("#TxtQuantity").val(0);
        ExpandDropdown("#DDLSizeType", "#TxtSizeType", "SizeType");
    });
    $('#DDLSizeType').change(function () {
        //   $("#TxtQuantity").val(0);
        $("#TxtSizeType").val($(this).find('option:selected').text());
        BindAllsize();
    });

    $("#TxtQuantity").bind("focusout", function (e) {
        // var Size = $('#DDLSizeType').find('option:selected').val();
        var Size = GetValue("Dv_SizeType");;
        if (Size == 0)
            return;
        var TotalQty = $(this).val();
        if (TotalQty == '' || TotalQty == '0')
            return;

        $("#DvSIzeTypePopup").dialog({
            autoOpen: true,
            modal: true,
            resizable: false,
            position: ['center', 'center'],
            show: 'blind',
            hide: 'blind',
            height: 100,
            width: 'auto',
            title: "Size Breakup",
            "Close": function () {
                $("#DvSIzeTypePopup").dialog('close');
            },
            beforeClose: function () {
                var NewBQty = 0;

                for (var i = 1; i <= 15; i++) {
                    var Label = "LblS" + i
                    var textBox = "TxtS" + i;
                    if ($('#' + Label).text() != '') {
                        NewBQty += parseInt(($('#' + textBox).val() == '' ? '0' : $('#' + textBox).val()));
                    }
                }
                if (parseInt(TotalQty) != NewBQty) {
                    alert('Qty  not match  !');
                    return false;
                }


            }

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");;


    });
    // Bind_SampleMerchandiser(0);
    //$("#TxtSampleMerchandiser").bind("keyup", function (e) {
    //    Bind_SampleMerchandiser(0);
    //    ExpandDropdown("#DDLSampleMerchandiser", "#TxtSampleMerchandiser", "SamplingMerchandiser");
    //});
    //$("#TxtSampleMerchandiser").bind("click", function (e) {
    //    ExpandDropdown("#DDLSampleMerchandiser", "#TxtSampleMerchandiser", "SamplingMerchandiser");
    //});
    //$('#DDLSampleMerchandiser').change(function () {
    //    $("#TxtSampleMerchandiser").val($(this).find('option:selected').text());

    //});
    Bind_Colour(0);
    BindActivityGrid();
    BindTrimsGrid();
    BindFabricGrid();
    AddMoreTrims();
    $("#BtnAddTrims").click(function () {
        AddMoreTrims();
    });
    $("#BtnAddFabric").click(function () {
        AddMoreFabricGrid();
    });
    AddMoreFabricGrid();
    $("#btnSave").click(function () {
        if (ValidateData() == false)
            return;

        $("#LblConfirmMsg").text('Are you sure to Save Order ?');
        $("#DvConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: false,
            resizable: false,
            position: ['center', 'center'],
            show: 'blind',
            hide: 'blind',
            title: 'Confirmation',
            //open: function (event, ui) {
            //    $(".ui-dialog-titlebar-close", ui.dialog | ui).hide();
            //},
            buttons: {
                "Confirm": function () {
                    $("#btnSave").hide();
                    SaveSampleRecord();
                    $(this).dialog("close");
                },
                "Close": function () {
                    $(this).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });
    $("#_txtSearchBuyer").bind("keyup", function (e) {
        BindSearchBuyer();
        ExpandDropdown("#_DDLSearchBuyer", "#_txtSearchBuyer", "SearchBuyer");
    });
    $("#_txtSearchBuyer").bind("click", function (e) {
        ExpandDropdown("#_DDLSearchBuyer", "#_txtSearchBuyer", "SearchBuyer");
    });
    $('#_DDLSearchBuyer').change(function () {
        $("#_txtSearchBuyer").val($(this).find('option:selected').text());
        $("#_txtEditChallanNo").val('-Select-');
        BindSearchChallanNo();
    });
    $("#_txtSearchStyle").bind("keyup", function (e) {
        BindSearchStyle();
        ExpandDropdown("#_DDLSearchStyle", "#_txtSearchStyle", "SearchStyle");
    });
    $("#_txtSearchStyle").bind("click", function (e) {
        ExpandDropdown("#_DDLSearchStyle", "#_txtSearchStyle", "SearchStyle");
    });
    $('#_DDLSearchStyle').change(function () {
        $("#_txtSearchStyle").val($(this).find('option:selected').text());
        $("#_txtEditChallanNo").val('-Select-');
        BindSearchChallanNo();
    });
    $("#_txtSearchColour").bind("keyup", function (e) {
        BindSearchColour();
        ExpandDropdown("#_DDLSearchColour", "#_txtSearchColour", "SearchColour");
    });
    $("#_txtSearchColour").bind("click", function (e) {
        ExpandDropdown("#_DDLSearchColour", "#_txtSearchColour", "SearchColour");
    });
    $('#_DDLSearchColour').change(function () {
        $("#_txtSearchColour").val($(this).find('option:selected').text());
        $("#_txtEditChallanNo").val('-Select-');
        BindSearchChallanNo();
    });
    $("#_DDLSearchSamplingType").change(function () {
        $("#_txtEditChallanNo").val('-Select-');
        BindSearchChallanNo();
    });
    $("#_txtEditChallanNo").bind("keyup", function (e) {
        $("#Clone1").remove();
        var CurrFilter = $(this).val();
        if (CurrFilter == 'SO' || CurrFilter == 'SO-') {
            return;
        }
        else if (CurrFilter.indexOf('SO') > -1) {
            if (CurrFilter.length < 5) {
                return;
            }
            else {
                ExpandDropdown("#_DDLEditChallanNo", "#_txtEditChallanNo", "SearchChallan");
                BindSearchChallanNo();
            }
        }
        else if (CurrFilter.length > 1) {
            ExpandDropdown("#_DDLEditChallanNo", "#_txtEditChallanNo", "SearchChallan");
            BindSearchChallanNo();
        }
    });
    //$("#_txtEditChallanNo").bind("click", function (e) {
    //    ExpandDropdown("#_DDLEditChallanNo", "#_txtEditChallanNo", "SearchChallan");
    //});
    //$('#_DDLEditChallanNo').change(function () {
    //    $("#_txtEditChallanNo").val($(this).find('option:selected').text());
    //    BindOrderEditGrid();
    //});
    $("#BtnShow").click(function () {

        $("#btnSave").val('Update');
        $("#btnSave").show();
        $("#btnPrint").show();
        BindEditableFields();
        $("#Dv_Buyer").jqxComboBox({ disabled: true });
        $("#btnAddTag").hide();
    });
    $("#btnPrint").click(function () {
        PrintReport('');
        return false;
    });

});

function OnLoadCallEditMethod(LoginCompCode, LoginCompname, LoginUserName, Company, Factory, SoftUserName, series, UID, Template_User_ID, PType) {
    if (series == "0") {
        alert("Order series not define in login Unit.");
        return;
    }
    $("#HDefaultPatternMaster").val(Template_User_ID);
    $("#HCompcode").val(LoginCompCode);
    $("#HCompName").val(LoginCompname);
    $("#HUserName").val(LoginUserName);
    $("#HCompany").val(Company);
    $("#HFactory").val(Factory);
    $("#HSoftUser").val(SoftUserName);
    $("#HPType").val(PType);

    $('#Dv_Brand').jqxComboBox({ source: null, placeHolder: 'Brand', width: 300 });
    $('#DV_Style').jqxComboBox({ source: null, placeHolder: 'Style', width: 300 });

    $('#DV_SearchStyle').jqxComboBox({ source: null, placeHolder: 'Style', width: 150 });
    $('#DV_EditChallanNo').jqxComboBox({ source: null, placeHolder: 'Reference #', width: 150 });

    //  $("#Dv_SampleMerchandiser").jqxComboBox('val', UID);
    Bind_SampleMerchandiser(UID);
    Bind_SamplingType();
    BindPatternMaster(Template_User_ID);
    BindPatternSamplingType("");
    $("#lnkFile").hide();
    if (PType == "E") {
        $("#LblMerchant").text("Designer");
        $("#lblMainHeading").text("Designer Sample Request");

        $('#mvtr01').hide();
        $('#mvtr02').hide();
        $('#mvtr03').hide();
        $('#mvtr04').hide();
        $('#mvtr05').hide();

        $('#mvtr06').hide();
        $('#mvtr07').hide();
        $('#mvtr08').hide();
        $('#mvtr09').hide();
    }
    else {
        $("#LblMerchant").text("Sample Merchant");
        $("#lblMainHeading").text("Sample Request");

        //$('#trstyle_DP').hide();
    }
}


function UploadFile(Keynumber) {
    var fileUpload = $("#txtfileupload").get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);
    //var ID_ = $("#Htxtid").val();

    $.ajax({
        url: "SampleHandler.ashx?KeyNumber=" + Keynumber,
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


function GetValue(Ctrl) {
    var Ret = 0;
    if ($("#" + Ctrl).jqxComboBox('getSelectedItem') != null) {
        Ret = $("#" + Ctrl).jqxComboBox('getSelectedItem').value;
    }
    return Ret;
}
function GetText(Ctrl) {
    var Ret = 0;
    if ($("#" + Ctrl).jqxComboBox('getSelectedItem') != null) {
        Ret = $("#" + Ctrl).jqxComboBox('getSelectedItem').label;
    }
    return Ret;
}
function restrictInput(myfield, e, restrictionType, checkdot) {

    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    if (e.keyCode == 37 || e.keyCode == 38 || e.keyCode == 39 || e.keyCode == 40 || e.keyCode == 46)
        return true;

    // if user pressed esc... remove focus from field...
    if (code == 27 || code == 36 || character == '%' || character == '&' || character == '(' || character == ')') { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {

        if ($(myfield).val().indexOf('.') !== -1 && character == '.')
            return false;

        //New check No of floating Values allowed
        if (typeof checkdot != 'undefined') {
            if (checkdot == 0 && character == '.') {
                return false;
            }

            if (checkdot > 0) {
                if ($(myfield).val().substring($(myfield).val().indexOf('.')).length > checkdot) {
                    return false;
                }
            }
        }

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

function BindActivityGrid() {

    var SampleTA = $("#DDLSampleTA").find('option:selected').text();
    var Buyer = GetValue("Dv_Buyer");
    var SampleMerchant = GetValue("Dv_SampleMerchandiser");
    var LoginCompCode = $("#HCompcode").val();

    $('#GrdActivity').jqGrid('GridUnload');


    $("#GrdActivity").jqGrid({
        url: URL + "/BindActivity",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { SampleTA: SampleTA, Buyer: Buyer, Merchandiser: SampleMerchant, CompCode: LoginCompCode },
        colNames: ['Select', 'SRNo', 'Target Date', 'Responsible', 'Premises', '', '', '', '', 'Premises', '', '', ''],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 20, formatter: ChkSelect },
            { name: 'Act_Name', index: 'Act_Name', align: 'Left', width: 100 },
            { name: 'TargetDate', index: 'TargetDate', align: 'center', width: 80, formatter: TxttargetDate },
            { name: 'Update', index: 'Update', align: 'center', width: 60, formatter: UpdateResp },
            { name: 'PremisesO', index: 'PremisesO', align: 'center', width: 120, formatter: PremisesO },
            { name: 'Approvable', index: 'Approvable', align: 'left', width: 60, hidden: true },
            { name: 'ACT_NM', index: 'ACT_NM', align: 'left', hidden: true },
            { name: 'Days', index: 'Days', align: 'left', hidden: true },
            { name: 'ActMust', index: 'ActMust', align: 'left', hidden: true },
            { name: 'USER_NM', index: 'USER_NM', align: 'left', hidden: true },
            { name: 'LOGIN', index: 'LOGIN', align: 'left', hidden: true },
            { name: 'OrderWiseID', index: 'OrderWiseID', align: 'left', hidden: true },
            { name: 'O_CompCode', index: 'O_CompCode', width: 100, align: 'left', hidden: true },
        ],
        height: 220,
        width: 350,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        cmTemplate: { sortable: false },
        loadComplete: function () {
            $('.TxtTargetDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 15
            });
            BindActPremises();
            var Orderdate = $('#TxtOrderDate').val().replace('-', ' ').replace('-', ' ');
            var AddDays = $('#GrdActivity').jqGrid('getCell', 1, 'Days');

            if (Orderdate != "") {
                var dateNew = new Date(Orderdate);
                dateNew.AddDays(AddDays);

                dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
                $("#TxtTargetDate-1").val(dateNew);
            }

            var idDetails = jQuery("#GrdActivity").getDataIDs();

            var O_CompCode = $('#GrdActivity').jqGrid('getCell', idDetails[0], 'O_CompCode');

            $("#ddlOPremises-1").val(O_CompCode).find("option:selected");

            for (var j = 1; j <= idDetails.length; j++) {
                var AddDays = $('#GrdActivity').jqGrid('getCell', idDetails[j], 'Days');


                Orderdate = $("#TxtTargetDate-" + j).val();

                Orderdate = Orderdate.replace('-', ' ').replace('-', ' ');

                O_CompCode = $('#GrdActivity').jqGrid('getCell', idDetails[j], 'O_CompCode');
                $("#ddlOPremises-" + idDetails[j]).val(O_CompCode).find("option:selected");

                if (Orderdate != "") {
                    var dateNew = new Date(Orderdate);
                    dateNew.AddDays(AddDays);
                    dateNew = $.datepicker.formatDate("dd-M-yy", dateNew);
                    $("#TxtTargetDate-" + idDetails[j]).val(dateNew);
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

}
function ChkSelect(cellvalue, options, rowObject) {

    if (rowObject.ActMust == "1")
        return '<input type="checkbox" class="ChkSelect" id="ChkSelect-' + options.rowId + '" value="1" checked disabled="disabled"  onchange="CheckedActivity(' + options.rowId + ',this.value);" />';
    else {
        var Chk = '';// rowObject.ACT_NM == "392" ? "" : "checked";
        return '<input type="checkbox" class="ChkSelect" id="ChkSelect-' + options.rowId + '" ' + Chk + ' value="1"  onchange="CheckedActivity(' + options.rowId + ',this.value);" />';
    }
}
function TxttargetDate(cellvalue, options, rowObject) {
    return '<input type="text" class="TxtTargetDate" id="TxtTargetDate-' + options.rowId + '" value="' + cellvalue + '"  onkeyup="ChangetargetDate(this,' + options.rowId + ');" style="width: 80px;border: 1px solid Grey;text-align:left;font-size: 11px;" />';
}

function PremisesO(cellvalue, options, rowObject) {
    var str = ' <select  id="ddlOPremises-' + options.rowId + '" class="O_Premises"></select>';
    return str;
}


function BindActPremises() {

    $('.O_Premises').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: "/Premises/Premises",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.aaData, function () {
                    $('.O_Premises').append($("<option></option>").attr("value", this.CompCode).text(this.N_CompCode));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function UpdateResp(cellvalue, options, rowObject) {

    var update = '';
    if (rowObject.OrderWiseID != '0')
        update = '<u><label onclick=OpenUpdateResp(\"' + rowObject.OrderWiseID + '\",\"' + rowObject.ACT_NM + '\",' + options.rowId + ') id="lblRes-' + options.rowId + '" >' + rowObject.LOGIN + '</label></u>';

    return update;
}

function OpenUpdateResp(OrderWiseID, Activity, rowid) {

    var CompCode = $("#HCompcode").val();

    var pageURL = "/TNA/UpdateResposibleTNA.aspx?CompCode=" + CompCode + "&Activity=" + Activity + "&OrderWiseID=" + OrderWiseID + "";
    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + pageURL + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: true,
            modal: true,
            //show: 'blind',
            //hide: 'blind',
            height: 200,
            width: "500px",
            title: "Update Resposible Person",
            beforeClose: function () {
                var CloaseFlg = $(this).children('iframe').contents().find('body');
                var hdUserID = CloaseFlg.find("#hdUserID").val();
                var hdUserName = CloaseFlg.find("#hdUserName").val();
                if (hdUserName != "") {
                    $('#GrdActivity').jqGrid('setCell', rowid, 'USER_NM', hdUserID);
                    $('#GrdActivity').jqGrid('setCell', rowid, 'LOGIN', hdUserName);
                    $("#lblRes-" + rowid).text(hdUserName);
                }

            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

}

function BindTrimsGrid() {

    $('#GrdTrims').jqGrid('GridUnload')
    $("#GrdTrims").jqGrid({
        datatype: "local",
        colNames: ['Trims', 'Act/Dummy', 'Type', 'ColourID', 'Colour', 'YY', 'Width', 'QTY', 'UOMID', 'UOM', 'Marker', 'PreShrink', 'Remarks', '', '', '', ''],
        colModel: [

            { name: 'Accessory', index: 'Accessory', align: 'Left', width: 150, formatter: DDLAccessory },
            { name: 'DummyAct', index: 'DummyAct', align: 'Left', width: 150, formatter: DDlActDummy },
            { name: 'Type', index: 'Type', align: 'Left', width: 150, formatter: DDLType },
            { name: 'ColourID', index: 'ColourID', align: 'Left', hidden: true },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 150, formatter: DDLTrimColour },
            { name: 'YY', index: 'YY', align: 'right', width: 70, formatter: txtTrimYY },
            { name: 'Width', index: 'Width', align: 'left', width: 70, formatter: txtTrimWidth },
            { name: 'Qty', index: 'Qty', align: 'right', width: 70, formatter: txtTrimQty },
            { name: 'UOMID', index: 'UOMID', align: 'Left', hidden: true },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 100, formatter: DDLTrimUOM },
            { name: 'Marker', index: 'Marker', align: 'left', width: 70, formatter: txtTrimMarker },
            { name: 'PreShrink', index: 'PreShrink', align: 'left', width: 70, formatter: txtTrimPreShrink },
            { name: 'RemarksCtrl', index: 'RemarksCtrl', align: 'Left', width: 150, formatter: TxtRemarks },
            { name: 'AccId', index: 'AccId', align: 'Left', hidden: true },
            { name: 'TypeID', index: 'TypeID', align: 'Left', hidden: true },
            { name: 'DummyActid', index: 'DummyActid', align: 'Left', hidden: true },
            { name: 'Remarks', index: 'Remarks', align: 'Left', hidden: true },

        ],
        autowidth: false,
        shrinkToFit: false,
        height: 220,
        width: 400,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        //cmTemplate: { sortable: false },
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

function ChkTrimSelect(cellvalue, options, rowObject) {
    return '<input type="checkbox" class="ChktrimSelect" id="ChktrimSelect-' + options.rowId + '" />';
}
function DDLTrimColour(cellvalue, options, rowObject) {
    return '<div id="DDLTrimColour-' + options.rowId + '" class="ClassTrimColour" ></div>';
}
function txtTrimYY(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtTrimYY-' + options.rowId + '" value="' + cellvalue + '" style="width:95%;text-align:right;" onkeypress="return restrictInput(this, event,  integerOnly);"/>';
}
function txtTrimWidth(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtTrimWidth-' + options.rowId + '" value="' + cellvalue + '" style="width:100%" />';
}
function txtTrimQty(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtTrimQty-' + options.rowId + '" value="' + cellvalue + '" style="width:95%;text-align:right;" onkeypress="return restrictInput(this, event,  integerOnly);"/>';
}
function DDLTrimUOM(cellvalue, options, rowObject) {
    var StrOption = "<option value='0'>-Select-</option>";
    return '<select id="DDLTrimUOM-' + options.rowId + '" class="CssTrimUOM" style="width:100%;">' + StrOption + '</select>';
}
function txtTrimMarker(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtTrimMarker-' + options.rowId + '" value="' + cellvalue + '" style="width:100%" />';
}
function txtTrimPreShrink(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtTrimPreShrink-' + options.rowId + '" value="' + cellvalue + '" style="width:100%" />';
}

function DDLAccessory(cellvalue, options, rowObject) {
    var StrOption = "<option value='0'>-Select-</option>";
    return '<select id="DDLAccessory-' + options.rowId + '" class="CssAccessory" style="width:100%;" onchange="BindtrimType(' + options.rowId + ',this.value)">' + StrOption + '</select>';
}
function DDlActDummy(cellvalue, options, rowObject) {
    var StrOption = "<option value='0'>Dummy</option>";
    StrOption += "<option value='1'>Actual</option>";
    return '<select id="DDLTrimAct-' + options.rowId + '" style="width:100%;" onchange="ChangeActualDummy(' + options.rowId + ',this.value)">' + StrOption + '</select>';
}
function ChangeActualDummy(RowId, Value) {
    $("#DDLTrimAct-" + RowId).attr('title', $("#DDLTrimAct-" + RowId).find('option:selected').text());
}
function DDLType(cellvalue, options, rowObject) {
    var StrOption = "<option value='0'>-Select-</option>";
    return '<select id="DDLType-' + options.rowId + '" style="width:100%;" onchange="ChangeTrimtype(' + options.rowId + ',this.value)">' + StrOption + '</select>';
}
function ChangeTrimtype(RowId, Value) {
    $("#DDLType-" + RowId).attr('title', $("#DDLType-" + RowId).find('option:selected').text());
}
function TxtRemarks(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txttrimRemarks-' + options.rowId + '" style="width:100%" />';
}
function BindFabricGrid() {

    $('#GrdFabric').jqGrid('GridUnload')
    $("#GrdFabric").jqGrid({
        datatype: "local",

        colNames: ['Fabric', 'Quality', 'ColourID', 'Colour', 'YY', 'Width', 'QTY', 'UOMID', 'UOM', 'Marker', 'PreShrink', 'Remarks', '', '', ''],
        colModel: [
            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 150, formatter: DDLFabric },
            { name: 'Quality', index: 'Quality', align: 'left', width: 150, formatter: DDLQuality },
            { name: 'ColourID', index: 'ColourID', align: 'Left', hidden: true },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 150, formatter: DDLFabricColour },
            { name: 'YY', index: 'YY', align: 'right', width: 70, formatter: txtFabricYY },
            { name: 'Width', index: 'Width', align: 'left', width: 70, formatter: txtFabricWidth },
            { name: 'Qty', index: 'Qty', align: 'right', width: 70, formatter: txtFabricQty },
            { name: 'UOMID', index: 'UOMID', align: 'Left', hidden: true },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 100, formatter: DDLFabricUOM },
            { name: 'Marker', index: 'Marker', align: 'left', width: 70, formatter: txtFabricMarker },
            { name: 'PreShrink', index: 'PreShrink', align: 'left', width: 70, formatter: txtFabricPreShrink },
            { name: 'txtRemarks', index: 'txtRemarks', align: 'left', width: 150, formatter: txtRemarks },
            { name: 'FabricId', index: 'FabricId', align: 'left', hidden: true },
            { name: 'QualityId', index: 'QualityId', align: 'left', hidden: true },
            { name: 'Remarks', index: 'Remarks', align: 'left', hidden: true },
        ],
        autowidth: false,
        shrinkToFit: false,
        height: 220,
        width: 440,
        rowNum: 10000,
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
function DDLFabric(cellvalue, options, rowObject) {
    var StrOption = "<option value='0'>-Select-</option>";
    return '<select id="DDLFabric-' + options.rowId + '" style="width:100%;" onchange="BindGQuality(' + options.rowId + ',this.value)">' + StrOption + '</select>';
}
function DDLQuality(cellvalue, options, rowObject) {
    var StrOption = "<option value='0'>-Select-</option>";
    return '<select id="DDLQuality-' + options.rowId + '" style="width:100%;" onchange="ChangeQuality(' + options.rowId + ',this.value)">' + StrOption + '</select>';
}
function ChangeQuality(RowId, CelVal) {
    $("#DDLQuality-" + RowId).attr('title', $("#DDLQuality-" + RowId).find('option:selected').text());
}

function DDLFabricColour(cellvalue, options, rowObject) {
    return '<div id="DDLFabricColour-' + options.rowId + '" class="ClassFabricColour" ></div>';
}
function txtFabricYY(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtFabricYY-' + options.rowId + '" value="' + cellvalue + '" style="width:95%;text-align:right;" onkeypress="return restrictInput(this, event,  integerOnly);"/>';
}
function txtFabricWidth(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtFabricWidth-' + options.rowId + '" value="' + cellvalue + '" style="width:100%" />';
}
function txtFabricQty(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtFabricQty-' + options.rowId + '" value="' + cellvalue + '" style="width:95%;text-align:right;" onkeypress="return restrictInput(this, event,  integerOnly);"/>';
}
function DDLFabricUOM(cellvalue, options, rowObject) {
    var StrOption = "<option value='0'>-Select-</option>";
    return '<select id="DDLFabricUOM-' + options.rowId + '" class="CssFabricUOM" style="width:100%;">' + StrOption + '</select>';
}
function txtFabricMarker(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtFabricMarker-' + options.rowId + '" value="' + cellvalue + '" style="width:100%" />';
}
function txtFabricPreShrink(cellvalue, options, rowObject) {
    return '<input type="text" class="CRemarks" id="txtFabricPreShrink-' + options.rowId + '" value="' + cellvalue + '" style="width:100%" />';
}
function txtRemarks(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtFabRemarks-' + options.rowId + '" style="width:100%;" ></select>';
}
function BindBuyer(SelValue) {
    var PType = $("#HPType").val();
    if (PType == "E") {
        BindPartyApi("Dv_Buyer", 8, {
            dropDownWidth: 330, dropDownHeight: 200, width: 300, height: 25
            , placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true
        });
    }
    else {
        BindPartyApi("Dv_Buyer", 1, {
            dropDownWidth: 330, dropDownHeight: 200, width: 300, height: 25
            , placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true
        });
    }
  

    $("#Dv_Buyer").jqxComboBox('val', SelValue);
    var ty = 0;
    setTimeout(function () {
        $("#Dv_Buyer input").blur(function () {
         
            console.log(ty++);
            //BindBrand(0);
            //BindStyle(0, 0);

            //if ($("#btnSave").val() != 'Update')
            //    BindActivityGrid();
        });
    }, 1000);

    $('#Dv_Buyer').on('close', function (event) {
        if ($("#btnSave").val() != 'Update') {
            BindBrand(0);
            BindStyle(0, 0);
        }
    });
    //$('#Dv_Buyer').on('select', function (event) {
    //    var args = event.args;
    //    if (args != undefined) {
    //        var item = event.args.item;
    //        if (item != null) {
    //            if ($("#btnSave").val() != 'Update') {
    //                BindBrand(0);
    //                BindStyle(0, 0);
    //            }

    //        }
    //    }
    //});

    //$("#Dv_Buyer input").blur(function () {
    //    alert("fdf");
    //    BindBrand(0);
    //    BindStyle(0, 0);
    //})
}


function BindBrand(SelValue) {

    var BuyerId = GetValue("Dv_Buyer");
    BindBrandApi("Dv_Brand", BuyerId, {
        dropDownWidth: 330, width: 300, height: 25, placeHolder: 'Brand ...'
        , searchMode: 'containsignorecase', autoComplete: true, SelectedValue: SelValue
    });
    //    $("#Dv_Brand").jqxComboBox('val', SelValue);
}

function BindStyle(SelValue, SelBuyer) {

    var BuyerId = GetValue("Dv_Buyer");
    if (SelBuyer != 0)
        BuyerId = SelBuyer;

    if (BuyerId != 0) {

        //  $("#DV_Style input").unbind('keyup');
        //if (typeof $("#DV_Style").jqxComboBox() !== "undefined") {
        //    alert($("#DV_Style").jqxComboBox());
        //    $("#DV_Style").jqxComboBox('destroy');
        //}
        //   setTimeout(function () {

        BindApiStyle("DV_Style", BuyerId, 0, 0, {
            dropDownWidth: 330, width: 300, height: 25, SelectedValue: SelValue
            , placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true, CreateStyle: true
            , StyleType: 1
        });

        //  }, 1000);
    }

    // $("#DV_Style").jqxComboBox('val', SelValue);
}

$(document).click(function (e) {
    $("#Clone1").remove();
    //  $("select[name*='Clone1']").remove();

});
function ExpandDropdown(DDlCtrl, TxtCtrl, Eventtype) {
    setTimeout(function () {
        $("#Clone1").remove();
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
            CallingFunction(Eventtype);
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
function CallingFunction(EventType) {
    if (EventType == "Buyer") {
        $("#TxtBrand").val('-Select-');
        $("#TxtStyle").val('-Select-');

        BindBrand(0);
        BindStyle(0, 0);
    }

    if (EventType == "SizeType") {
        // $("#TxtQuantity").val('0');
        BindAllsize();

    }

    if (EventType == "SearchBuyer") {
        $("#_txtSearchStyle").val('-Select-');
        $("#_txtEditChallanNo").val('-Select-');
        BindSearchStyle();
        BindSearchChallanNo();

    }

    if (EventType == "SearchStyle") {
        $("#_txtEditChallanNo").val('-Select-');
        BindSearchChallanNo();
    }
    if (EventType == "SearchColour") {
        $("#_txtEditChallanNo").val('-Select-');
        BindSearchChallanNo();
    }
    if (EventType == "SearchChallan") {
        BindOrderEditGrid();
    }


}
function Bind_Fabric(SelValue) {

    BindFabricApi("Dv_Fabric", { dropDownWidth: 330, dropDownHeight: 200, width: 300, height: 25, placeHolder: 'Fabric ...', searchMode: 'containsignorecase', autoComplete: true });
    $("#Dv_Fabric").jqxComboBox('val', SelValue);
}


function BindTagStyle() {
    var PType = $("#HPType").val();
    var Compcode = $("#HCompcode").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindTagStyle",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { PType: JSON.stringify(PType), CompCode: JSON.stringify(Compcode) },
            dataType: "json",
            success: function (response) {

                var sou = response.d;
                $("#DV_TagStyle").jqxComboBox({
                    dropDownWidth: 200, dropDownHeight: 150, selectedIndex: -1, displayMember: "Buyer", valueMember: "Id", source: sou, width: 150, height: 22
                });

                $('#DV_TagStyle').on('change', function (event) {
                    var args = event.args;
                    if (args) {
                        // index represents the item's index.                          
                        var index = args.index;
                        var item = args.item;
                        // get item's label and value.
                        var label = item.label;
                        var value = item.value;
                        var type = args.type; // keyboard, mouse or null depending on how the item was selected.

                        $("#txtTagRefNo").val(value);

                    }
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindGarmentDes(SelValue) {

    //$('#DDLGDesc').find('option').remove();
    //var SelGDesc = ($("#TxtGDesc").val() == "-Select-" ? "" : $("#TxtGDesc").val());
    var PType = $("#HPType").val();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindGarmetsDescription",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { SelGDesc: JSON.stringify(''), PType: JSON.stringify(PType) },
            dataType: "json",
            success: function (response) {
                //$.each(response.d, function () {
                //    if (SelValue == this.Desc_1)
                //        $('#DDLGDesc').append($("<option selected='selected'></option>").attr("value", this.Id).text(this.Desc_1));
                //    else
                //        $('#DDLGDesc').append($("<option></option>").attr("value", this.Id).text(this.Desc_1));
                //});

                var sou = response.d;
                $("#DV_GDesc").jqxComboBox({
                    dropDownWidth: 500, dropDownHeight: 150, selectedIndex: -1, displayMember: "Desc_1", valueMember: "Id", source: sou, width: 300, height: 22
                });
                if (SelValue == '0')
                    SelValue = '';

                $("#DV_GDesc").jqxComboBox('val', SelValue);

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindSizeType(SelValue) {

    //$('#DDLSizeType').find('option').remove();
    var SelSizeType = '';//($("#TxtSizeType").val() == "-Select-" ? "" : $("#TxtSizeType").val());
    var PType = $("#HPType").val();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindSizeType",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { SelSizeType: JSON.stringify(''), PType: JSON.stringify(PType)  },
            dataType: "json",
            success: function (response) {
                //$('#DDLSizeType').append($("<option></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    if (SelValue == this.Id)
                //        $('#DDLSizeType').append($("<option selected='selected'></option>").attr("value", this.Id).text(this.Size_type));
                //    else
                //        $('#DDLSizeType').append($("<option></option>").attr("value", this.Id).text(this.Size_type));
                //});
                var sou = response.d;
                $("#Dv_SizeType").jqxComboBox({
                    dropDownWidth: 500, dropDownHeight: 150, selectedIndex: -1, displayMember: "title", valueMember: "ID", source: sou, width: 100, height: 22
                });
                if (SelValue == '0')
                    SelValue = '';

                $("#Dv_SizeType").jqxComboBox('val', SelValue);

                $('#Dv_SizeType').on('select', function (event) {
                    var args = event.args;
                    if (args != undefined) {
                        var item = event.args.item;
                        if (item != null) {
                            BindAllsize();
                        }
                    }
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindAllsize() {

    var SizeId = GetValue("Dv_SizeType");;
    //var SizeId = $('#DDLSizeType').find('option:selected').val();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindAllSizeType",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { SizeId: JSON.stringify(SizeId) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {

                    $("#LblS1").text(this.S1);
                    $("#LblS2").text(this.S2);
                    $("#LblS3").text(this.S3);
                    $("#LblS4").text(this.S4);
                    $("#LblS5").text(this.S5);
                    $("#LblS6").text(this.S6);
                    $("#LblS7").text(this.S7);
                    $("#LblS8").text(this.S8);
                    $("#LblS9").text(this.S9);
                    $("#LblS10").text(this.S10);
                    $("#LblS11").text(this.S11);
                    $("#LblS12").text(this.S12);
                    $("#LblS13").text(this.S13);
                    $("#LblS14").text(this.S14);
                    $("#LblS15").text(this.S15);

                    for (var i = 1; i <= 15; i++) {
                        var Label = "LblS" + i
                        var textBox = "TxtS" + i;
                        if ($('#' + Label).text() == '') {
                            $('#' + Label).hide();
                            $('#' + textBox).hide();
                        }
                        else {
                            $('#' + Label).show();
                            $('#' + textBox).show();
                        }
                    }
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPatternMaster(SelValue) {

    //$('#DDLPatternMaster').find('option').remove();
    //var SelPattern = ($("#TxtPatternMaster").val() == "-Select-" ? "" : $("#TxtPatternMaster").val());

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindPatternMaster",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { FilterText: JSON.stringify('') },
            dataType: "json",
            success: function (response) {
                //$('#DDLPatternMaster').append($("<option></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    if (SelValue == this.Id)
                //        $('#DDLPatternMaster').append($("<option selected='selected'></option>").attr("value", this.Id).text(this.PatternName));
                //    else
                //        $('#DDLPatternMaster').append($("<option></option>").attr("value", this.Id).text(this.PatternName));
                //});

                var sou = response.d;
                $("#Dv_PatternMaster").jqxComboBox({
                    dropDownWidth: 500, dropDownHeight: 150, selectedIndex: 0, displayMember: "PatternName", valueMember: "Id", source: sou, width: 300, height: 22
                });
                if (SelValue == '0')
                    SelValue = '';

                $("#Dv_PatternMaster").jqxComboBox('val', SelValue);


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindTypeOfGaremnts() {
    $('#DDLTypesOfGarments').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindGarmentType",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $('#DDLTypesOfGarments').append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLTypesOfGarments').append($("<option></option>").attr("value", this.Id).text(this.GarmentTypeName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_SampleMerchandiser(SelValue) {
    // var SelMerchandiser = ($("#TxtSampleMerchandiser").val() == "-Select-" ? "" : $("#TxtSampleMerchandiser").val());

    //  $('#DDLSampleMerchandiser').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindPDForTnA",
            contentType: "application/json; charset=utf-8",
            data: { SelMerchandiser: JSON.stringify(''), SelVal: JSON.stringify(SelValue) },
            dataType: "json",
            success: function (response) {
                //$.each(response.d, function () {
                //    if (SelValue == this.Id)
                //        $('#DDLSampleMerchandiser').append($("<option selected='selected'></option>").attr("value", this.Id).text(this.User));
                //    else
                //        $('#DDLSampleMerchandiser').append($("<option></option>").attr("value", this.Id).text(this.User));
                //});

                var sou = response.d;
                $("#Dv_SampleMerchandiser").jqxComboBox({
                    dropDownWidth: 500, dropDownHeight: 150, selectedIndex: -1, displayMember: "User", valueMember: "Id", source: sou, width: 330, height: 22
                });
                // if (SelValue == '0')
                //     SelValue = '';

                $("#Dv_SampleMerchandiser").jqxComboBox('val', SelValue);

                $('#Dv_SampleMerchandiser').on('change', function (event) {
                    var args = event.args;
                    if (args) {
                        // index represents the item's index.                          
                        var index = args.index;
                        var item = args.item;
                        // get item's label and value.
                        var label = item.label;
                        var value = item.value;
                        var type = args.type; // keyboard, mouse or null depending on how the item was selected.

                        if ($("#btnSave").val() != 'Update')
                            BindActivityGrid();

                    }
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_SampleTA() {
    var SelMerchandiser = "";

    $('#DDLSampleTA').find('option').remove();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindPDForTnA",
            contentType: "application/json; charset=utf-8",

            data: { SelMerchandiser: JSON.stringify(SelMerchandiser), SelVal: JSON.stringify(0) },
            dataType: "json",
            success: function (response) {
                $('#DDLSampleTA').append($("<option></option>").attr("value", "0").text("-Select"));

                $.each(response.d, function () {
                    $('#DDLSampleTA').append($("<option></option>").attr("value", this.Id).text(this.User));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Bind_Colour(SelValue) {


    BindColourApi("DV_Colour", { dropDownWidth: 330, dropDownHeight: 200, width: 330, height: 22, placeHolder: 'Color ...', SelectedValue: SelValue });

    //$('#DDLColour').find('option').remove();
    //var FilterText = ($("#TxtColour").val() == '-Select-' ? "" : $("#TxtColour").val());

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BinColour",
    //    contentType: "application/json; charset=utf-8",
    //    data: { FilterText: JSON.stringify('') },
    //    dataType: "json",
    //    async: true, // Back Space problem load error page when false it
    //    success: function (response) {
    //        var Count = 1;
    //        //$('#DDLColour').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
    //        //$.each(response.d, function () {
    //        //    if (SelValue == this.Id)
    //        //        $('#DDLColour').append($("<option selected='selected'></option>").attr("value", this.Id).text(this.ColourName));
    //        //    else
    //        //        $('#DDLColour').append($("<option></option>").attr("value", this.Id).text(this.ColourName));
    //        //});

    //        var sou = response.d;
    //        $("#DV_Colour").jqxComboBox({
    //            dropDownWidth: 500, dropDownHeight: 150, selectedIndex: -1, displayMember: "ColourName", valueMember: "Id", source: sou, width: 330, height: 22
    //        });
    //        if (SelValue == '0')
    //            SelValue = '';

    //        $("#DV_Colour").jqxComboBox('val', SelValue);
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}
function GeneraterefNumber() {
    var Compcode = $("#HCompcode").val();
    var PType = $("#HPType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/GetRefNumber",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(Compcode), PType: JSON.stringify(PType) },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {
                $("#LblreferenceNO").text(response.d);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function Validate() {
    var OrderDate = $('#TxtOrderDate').val();
    var Buyer = GetValue("Dv_Buyer");
    var Brand = GetValue("Dv_Brand");
    var Style = GetValue("DV_Style");// $('#DDLStyle').find('option:selected').val();
    var Fabric = GetValue("Dv_Fabric");
    var GarmentDesc = GetValue("DV_GDesc");
    //var Sizetype = $('#DDLSizeType').find('option:selected').val();
    var Sizetype = GetValue("Dv_SizeType");
    var Quantity = $('#TxtQuantity').val();
    var PatternMaster = GetValue("Dv_PatternMaster");
    var typeOfGarments = $('#DDLTypesOfGarments').find('option:selected').val();
    var FreeCost = $('#DDLFreeCostChargeable').find('option:selected').val();
    var SampleDelDate = $('#txtSampleDelDate').val();
    var SampleMerchandiser = GetValue("Dv_SampleMerchandiser");;
    var SampleTA = $('#DDLSampleTA').find('option:selected').val();
    var SamplingType = GetValue("DV_SamplingType");
    var Colour = GetValue("DV_Colour");

    if (typeOfGarments == "0") {
        alert('Please select type of garments !');
        return false;
    }

    if (OrderDate == '') {
        alert('Please select Order Date !');
        return false;
    }
    if (Buyer == 0) {
        alert('Please select Buyer !');
        return false;
    }
    if (Brand == 0) {
        alert('Please select Brand !');
        return false;
    }
    if (Style == 0) {
        alert('Please select Style !');
        return false;
    }
    if (Fabric == 0) {
        alert('Please select Fabric !');
        return false;
    }
    if (GarmentDesc == 0) {
        alert('Please select Garments Description !');
        return false;
    }
    if (Sizetype == 0) {
        alert('Please select Size Type !');
        return false;
    }
    if (Quantity == 0 || Quantity == '') {
        alert('Please select Quantity !');
        return false;
    }
    if (PatternMaster == 0) {
        alert('Please select Pattern Master !');
        return false;
    }
    if (PatternMaster == 0) {
        alert('Please select Pattern Master !');
        return false;
    }
    if (typeOfGarments == 0) {
        alert('Please select Type of Garments !');
        return false;
    }
    if (FreeCost == 0) {
        alert('Please select Type of Free of Cost !');
        return false;
    }
    if (SampleDelDate == '') {
        alert('Please Enter Sample Date !');
        return false;
    }

    if (SampleMerchandiser == 0) {
        alert('Please select Sample Merchandiser !');
        return false;
    }
    if (SampleTA == '0') {
        alert('Please select Sample T & A !');
        return false;
    }
    if (SamplingType == '0') {
        alert('Please select Sampling  Type !');
        return false;
    }
    if (Colour == '0') {
        alert('Please select Colour !');
        return false;
    }
}

function Bind_SamplingType(Sampling_Type, StyleID) {

    var AddEdit = ($("#btnSave").val() == 'Save' ? 0 : 1);
    var Redo = $("#ChkReDo").prop('checked') == true ? 1 : 0;


    var Style = "0";

    if (StyleID == "")
        Style = GetValue("DV_Style");
    else
        Style = StyleID;

    var PType = $("#HPType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSamplingType",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { style: JSON.stringify(Style), EditMode: JSON.stringify(AddEdit), Redo: JSON.stringify(Redo), Sampling_Type: JSON.stringify(Sampling_Type), PType: JSON.stringify(PType) },
            dataType: "json",
            success: function (response) {
                //$('#DDLSamplingType').append($("<option></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    if (Sampling_Type == this.Sampling_type)
                //        $('#DDLSamplingType').append($("<option selected='selected' ></option>").attr("value", this.Id).text(this.Sampling_type));
                //    else
                //        $('#DDLSamplingType').append($("<option></option>").attr("value", this.Id).text(this.Sampling_type));
                //});

                var sou = response.d;
                $("#DV_SamplingType").jqxComboBox({
                    dropDownWidth: 500, dropDownHeight: 150, selectedIndex: -1, displayMember: "Sampling_type", valueMember: "Sampling_type", source: sou, width: 200, height: 22
                });

                if (Sampling_Type == '0')
                    Sampling_Type = '';

                setTimeout(function () {
                    $("#DV_SamplingType").jqxComboBox('val', Sampling_Type);
                }, 20)

                $('#DV_SamplingType').on('change', function (event) {
                    var args = event.args;
                    if (args) {
                        // index represents the item's index.                          
                        var index = args.index;
                        var item = args.item;
                        // get item's label and value.
                        var label = item.label;
                        var value = item.value;
                        var type = args.type; // keyboard, mouse or null depending on how the item was selected.

                        if ($("#btnSave").val() != 'Update')
                            ChangeSamplingType();

                    }
                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function ChangeSamplingType() {
    var SamplingType = GetText("DV_SamplingType");

    var TypeGarments = $("#DDLTypesOfGarments").find('option:selected').val();

    var idDetails = jQuery("#GrdActivity").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var ACT_NM = $('#GrdActivity').jqGrid('getCell', idDetails[j], 'ACT_NM');
        var ActMust = $('#GrdActivity').jqGrid('getCell', idDetails[j], 'ActMust');
        if (SamplingType == 'COST PURPOSE') {
            if (ACT_NM == 390)
                $("#ChkSelect-" + idDetails[j]).prop('checked', true);
            else {
                $("#ChkSelect-" + idDetails[j]).removeAttr("disabled");
                $("#ChkSelect-" + idDetails[j]).prop('checked', false);
            }
        }
        else {


            if (ActMust == 1 && TypeGarments != 1) {
                $("#ChkSelect-" + idDetails[j]).prop('checked', true);
                $("#ChkSelect-" + idDetails[j]).attr("disabled", "disabled");
            }
            if (TypeGarments == 1) {
                $("#ChkSelect-" + idDetails[j]).prop('checked', false);
                if (ACT_NM == 392)
                    $("#ChkSelect-" + idDetails[j]).prop('checked', true);
                $("#ChkSelect-" + idDetails[j]).removeAttr("disabled");
            }
        }
    }

}

function AddMoreTrims() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdTrims").getDataIDs();

    var CountRow = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        GridJdata[CountRow] = {
            "Accessory": $('#DDLAccessory-' + CurrRow).find('option:selected').text()
            , "DummyAct": $('#DDLTrimAct-' + CurrRow).find('option:selected').text()
            , "Type": $('#DDLType-' + CurrRow).find('option:selected').text()
            , "ColourID": GetValue('DDLTrimColour-' + CurrRow)
            , "Colour": ""
            , "YY": $('#txtTrimYY-' + CurrRow).val()
            , "Width": $('#txtTrimWidth-' + CurrRow).val()
            , "Qty": $('#txtTrimQty-' + CurrRow).val()
            , "UOMID": $('#DDLTrimUOM-' + CurrRow).find('option:selected').val()
            , "UOM": $('#DDLTrimUOM-' + CurrRow).find('option:selected').text()
            , "Marker": $('#txtTrimMarker-' + CurrRow).val()
            , "PreShrink": $('#txtTrimPreShrink-' + CurrRow).val()
            , "Remarks": $('#txttrimRemarks-' + CurrRow).val()
            , "AccId": $('#DDLAccessory-' + CurrRow).find('option:selected').val()
            , "TypeID": $('#DDLType-' + CurrRow).find('option:selected').val()
            , "DummyActid": $('#DDLTrimAct-' + CurrRow).find('option:selected').val()
        }
        CountRow += 1;
    }

    var Arrmaxlen = j;
    GridJdata[Arrmaxlen] = {
        "Accessory": ""
        , "DummyAct": ""
        , "Type": ""
        , "ColourID": 0
        , "Colour": ""
        , "YY": 0
        , "Width": ""
        , "Qty": 0
        , "UOMID": 0
        , "UOM": ""
        , "Marker": ""
        , "PreShrink": ""
        , "Remarks": ""
        , "AccId": 0
        , "TypeID": 0
        , "DummyActid": 0
    }

    var Reccount = 0;
    jQuery("#GrdTrims").jqGrid("clearGridData");
    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#GrdTrims").jqGrid('addRowData', Reccount, GridJdata[i]);
    }

    BindtrimsAccessory('CssAccessory');
    BindGridUOM('CssTrimUOM');

    Bind_Colour_IG('ClassTrimColour', loadAccessoryGrid);
}

var loadAccessoryGrid = function () {
    var idDetails = jQuery("#GrdTrims").getDataIDs();
    var CountRow = 0;

    for (var j = 0; j < idDetails.length; j++) {
        CountRow = idDetails[j];
        var AccId = $('#GrdTrims').jqGrid('getCell', CountRow, 'AccId');
        var DummyActid = $('#GrdTrims').jqGrid('getCell', CountRow, 'DummyActid');
        var TypeID = $('#GrdTrims').jqGrid('getCell', CountRow, 'TypeID');
        var Remarks = $('#GrdTrims').jqGrid('getCell', CountRow, 'Remarks');
        var ColourID = $('#GrdTrims').jqGrid('getCell', CountRow, 'ColourID');
        var UOMID = $('#GrdTrims').jqGrid('getCell', CountRow, 'UOMID');

        BindtrimType(CountRow, AccId);

        $('#DDLAccessory-' + CountRow).val(AccId).find('option:selected');
        $('#DDLTrimAct-' + CountRow).val(DummyActid).find('option:selected');
        $('#DDLType-' + CountRow).val(TypeID).find('option:selected');
        $('#txttrimRemarks-' + CountRow).val(Remarks);

        if (ColourID != "0") {
            $('#DDLTrimColour-' + CountRow).jqxComboBox('val', ColourID);
        }
        $('#DDLTrimUOM-' + CountRow).val(UOMID).find('option:selected');
    }
}
function BindGridColour(DDLCtrl) {
    $('#' + DDLCtrl).find('option').remove();
    var FilterText = ''

    $.ajax(
        {
            type: "GET",
            url: URL + "/BinColour",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { FilterText: JSON.stringify(FilterText) },
            dataType: "json",
            success: function (response) {
                $('#' + DDLCtrl).append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#' + DDLCtrl).append($("<option></option>").attr("value", this.Id).text(this.ColourName));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindGridUOM(DDLCtrl) {
    $('.' + DDLCtrl).find('option').remove();
    var FilterText = ''

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindUOM",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $('.' + DDLCtrl).append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('.' + DDLCtrl).append($("<option></option>").attr("value", this.id).text(this.Units));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindtrimsAccessory(DDLCtrl) {
    $('.' + DDLCtrl).find('option').remove();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BintrimsAccessory",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $('.' + DDLCtrl).append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('.' + DDLCtrl).append($("<option></option>").attr("value", this.Id).text(this.ACCESSORY));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindtrimType(Rowid, Accid) {

    $('#DDLAccessory-' + Rowid).attr('title', $('#DDLAccessory-' + Rowid).find('option:selected').text());

    $('#DDLType-' + Rowid).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BintrimsType",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { AccId: JSON.stringify(Accid) },
            dataType: "json",
            success: function (response) {
                $('#DDLType-' + Rowid).append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLType-' + Rowid).append($("<option></option>").attr("value", this.Id).text(this.TYPE));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
//Add Fabric add More

function AddMoreFabricGrid() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdFabric").getDataIDs();

    var CountRow = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        GridJdata[CountRow] = {
            "Fabric": $('#DDLFabric-' + CurrRow).find('option:selected').text()
            , "Quality": $('#DDLQuality-' + CurrRow).find('option:selected').text()
            , "ColourID": GetValue('DDLFabricColour-' + CurrRow)
            , "Colour": ""
            , "YY": $('#txtFabricYY-' + CurrRow).val()
            , "Width": $('#txtFabricWidth-' + CurrRow).val()
            , "Qty": $('#txtFabricQty-' + CurrRow).val()
            , "UOMID": $('#DDLFabricUOM-' + CurrRow).find('option:selected').val()
            , "UOM": $('#DDLFabricUOM-' + CurrRow).find('option:selected').text()
            , "Marker": $('#txtFabricMarker-' + CurrRow).val()
            , "PreShrink": $('#txtFabricPreShrink-' + CurrRow).val()
            , "Remarks": $('#TxtFabRemarks-' + CurrRow).val()
            , "FabricId": $('#DDLFabric-' + CurrRow).find('option:selected').val()
            , "QualityId": $('#DDLQuality-' + CurrRow).find('option:selected').val()

        }
        CountRow += 1;
    }

    var Arrmaxlen = j;
    GridJdata[Arrmaxlen] = {
        "Fabric": ""
        , "Quality": ""
        , "ColourID": 0
        , "Colour": ""
        , "YY": 0
        , "Width": ""
        , "Qty": 0
        , "UOMID": 0
        , "UOM": ""
        , "Marker": ""
        , "PreShrink": ""
        , "Remarks": ""
        , "FabricId": 0
        , "QualityId": 0
    }



    var Reccount = 0;
    jQuery("#GrdFabric").jqGrid("clearGridData");
    for (var i = 0; i < GridJdata.length; i++) {
        Reccount += 1;
        jQuery("#GrdFabric").jqGrid('addRowData', Reccount, GridJdata[i]);
        //BindGFabric('DDLFabric-' + Reccount);
    }
    BindGridUOM('CssFabricUOM');

    Bind_Colour_IG('ClassFabricColour', loadFabricGrid);
}

var loadFabricGrid = function () {
    var idDetails = jQuery("#GrdFabric").getDataIDs();

    var CountRow = 0;

    for (var j = 0; j < idDetails.length; j++) {
        CountRow = idDetails[j];

        var FabricId = $('#GrdFabric').jqGrid('getCell', CountRow, 'FabricId');
        var QualityId = $('#GrdFabric').jqGrid('getCell', CountRow, 'QualityId');
        var Remarks = $('#GrdFabric').jqGrid('getCell', CountRow, 'Remarks');

        var ColourID = $('#GrdFabric').jqGrid('getCell', CountRow, 'ColourID');
        var UOMID = $('#GrdFabric').jqGrid('getCell', CountRow, 'UOMID');

        BindGFabric('DDLFabric-' + CountRow);

        BindGQuality(CountRow, FabricId);

        $('#DDLFabric-' + CountRow).val(FabricId).find('option:selected');
        $('#DDLQuality-' + CountRow).val(QualityId).find('option:selected');
        $('#TxtFabRemarks-' + CountRow).val(Remarks);
        if (ColourID != "0") {
            $('#DDLFabricColour-' + CountRow).jqxComboBox('val', ColourID);
        }
        $('#DDLFabricUOM-' + CountRow).val(UOMID).find('option:selected');
    }
}

function BindGFabric(DDLCtrl) {
    $('#' + DDLCtrl).find('option').remove();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindGFabric",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $('#' + DDLCtrl).append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#' + DDLCtrl).append($("<option></option>").attr("value", this.Id).text(this.FABRIC));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindGQuality(Rowid, FabId) {

    $('#DDLFabric-' + Rowid).attr('title', $('#DDLFabric-' + Rowid).find('option:selected').text());

    $('#DDLQuality-' + Rowid).find('option').remove();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindGQuality",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { FabId: JSON.stringify(FabId) },
            dataType: "json",
            success: function (response) {
                $('#DDLQuality-' + Rowid).append($("<option></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLQuality-' + Rowid).append($("<option></option>").attr("value", this.Id).text(this.Quality));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function SaveSampleRecord() {

    var CGActivity = GetActivityData();
    var CGTrims = GetTrimsData();
    var CFabric = GetFabricData();

    var Compcode = $("#HCompcode").val();
    var LoginCompname = $("#HCompName").val();
    var LoginUserName = $("#HUserName").val();
    var Company = $("#HCompany").val();
    var Factory = $("#HFactory").val();
    var SoftUser = $("#HSoftUser").val();

    var RefNo = $("#LblreferenceNO").text();
    var OrderDate = $("#TxtOrderDate").val();
    var Buyer = GetValue("Dv_Buyer");
    var Brand = GetValue("Dv_Brand");
    var Style = GetValue("DV_Style");  //$("#DDLStyle").find('option:selected').val();
    var Fabric = GetValue("Dv_Fabric");
    var GarDesc = GetValue("DV_GDesc");
    //var SizeType = $("#DDLSizeType").find('option:selected').val();
    var SizeType = GetValue("Dv_SizeType");;
    var S1 = $("#TxtS1").val();
    var S2 = $("#TxtS2").val();
    var S3 = $("#TxtS3").val();
    var S4 = $("#TxtS4").val();
    var S5 = $("#TxtS5").val();
    var S6 = $("#TxtS6").val();
    var S7 = $("#TxtS7").val();
    var S8 = $("#TxtS8").val();
    var S9 = $("#TxtS9").val();
    var S10 = $("#TxtS10").val();
    var S11 = $("#TxtS11").val();
    var S12 = $("#TxtS12").val();
    var S13 = $("#TxtS3").val();
    var S14 = $("#TxtS14").val();
    var S15 = $("#TxtS5").val();

    var Quantity = $("#TxtQuantity").val();
    var PatternMaster = GetValue("Dv_PatternMaster");
    var TypeGarments = $("#DDLTypesOfGarments").find('option:selected').val();
    var NoOfDays = $("#TxtNoOfDays").val();
    var FreeOfCost = $("#DDLFreeCostChargeable").find('option:selected').text();
    var SampleDeldate = $("#txtSampleDelDate").val();
    var SampleMerchant = GetValue("Dv_SampleMerchandiser");
    var SampleTA = $("#DDLSampleTA").find('option:selected').val();
    var SamplingType = GetText("DV_SamplingType");// $("#DDLSamplingType").find('option:selected').text();
    var Redo = $("#ChkReDo").prop('checked');
    var Colour = GetValue("DV_Colour");
    var Remark = $("#TxtRemark").val();
    var AddEdit = ($("#btnSave").val() == 'Save' ? 0 : 1);
    var Segments = $("#DDLSegment").find('option:selected').val();
    var sPriority = $("#DDLPriority").find('option:selected').val();
    var sPattRecvDate = $("#txtPattRecvDate").val();
    var sPatternStage = $("#DDLPatternStage").find('option:selected').val();
    var sGSSDate = $("#txtGSSDate").val();
    var sLastCounter = $("#DDLLastCounter").find('option:selected').val();
    if (sLastCounter == "YES") {
        sLastCounter = "1";
    }
    else {
        sLastCounter = "0";
    }
    var sWashing = $("#DDLWashing").find('option:selected').val();
    var sFabricRemarks = $("#TxtFabricRemarks").val();
    var sTrimRemarks = $("#TxtTrimRemarks").val();

    if (Segments == "0") {
        alert("Select Segment");
        return;
    }
    var PType = $("#HPType").val();

    var D_Styleno = $("#TxtStyle").val();
     
    var SO_Key_number =  $("#txtTagRefNo").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{CGActivity:" + JSON.stringify(CGActivity) +
            ",CGTrims:" + JSON.stringify(CGTrims) +
            ",CFabric:" + JSON.stringify(CFabric) +
            ",RefNo:" + JSON.stringify(RefNo) +
            ",OrderDate:" + JSON.stringify(OrderDate) +
            ",Buyer:" + JSON.stringify(Buyer) +
            ",Brand:" + JSON.stringify(Brand) +
            ",Style:" + JSON.stringify(Style) +
            ",Fabric:" + JSON.stringify(Fabric) +
            ",GarDesc:" + JSON.stringify(GarDesc) +
            ",SizeType:" + JSON.stringify(SizeType) +
            ",S1:" + JSON.stringify(S1) +
            ",S2:" + JSON.stringify(S2) +
            ",S3:" + JSON.stringify(S3) +
            ",S4:" + JSON.stringify(S4) +
            ",S5:" + JSON.stringify(S5) +
            ",S6:" + JSON.stringify(S6) +
            ",S7:" + JSON.stringify(S7) +
            ",S8:" + JSON.stringify(S8) +
            ",S9:" + JSON.stringify(S9) +
            ",S10:" + JSON.stringify(S10) +
            ",S11:" + JSON.stringify(S11) +
            ",S12:" + JSON.stringify(S12) +
            ",S13:" + JSON.stringify(S13) +
            ",S14:" + JSON.stringify(S14) +
            ",S15:" + JSON.stringify(S15) +
            ",Quantity:" + JSON.stringify(Quantity) +
            ",PatternMaster:" + JSON.stringify(PatternMaster) +
            ",TypeGarments:" + JSON.stringify(TypeGarments) +
            ",NoOfDays:" + JSON.stringify(NoOfDays) +
            ",FreeOfCost:" + JSON.stringify(FreeOfCost) +
            ",SampleDeldate:" + JSON.stringify(SampleDeldate) +
            ",SampleMerchant:" + JSON.stringify(SampleMerchant) +
            ",SampleTA:" + JSON.stringify(SampleTA) +
            ",SamplingType:" + JSON.stringify(SamplingType) +
            ",Redo:" + JSON.stringify(Redo) +
            ",Colour:" + JSON.stringify(Colour) +
            ",Remark:" + JSON.stringify(Remark) +
            ",Compcode:" + JSON.stringify(Compcode) +
            ",LoginCompname:" + JSON.stringify(LoginCompname) +
            ",LoginUserName:" + JSON.stringify(LoginUserName) +
            ",Company:" + JSON.stringify(Company) +
            ",Factory:" + JSON.stringify(Factory) +
            ",SoftUser:" + JSON.stringify(SoftUser) +
            ",AddEdit:" + JSON.stringify(AddEdit) +
            ",Segments:" + JSON.stringify(Segments) +
            ",sPriority:" + JSON.stringify(sPriority) +
            ",sPattRecvDate:" + JSON.stringify(sPattRecvDate) +
            ",sPatternStage:" + JSON.stringify(sPatternStage) +
            ",sGSSDate:" + JSON.stringify(sGSSDate) +
            ",sLastCounter:" + JSON.stringify(sLastCounter) +
            ",sWashing:" + JSON.stringify(sWashing) +
            ",sFabricRemarks:" + JSON.stringify(sFabricRemarks) +
            ",sTrimRemarks:" + JSON.stringify(sTrimRemarks) +
            ",PType:" + JSON.stringify(PType) +
            ",D_Styleno:" + JSON.stringify(D_Styleno) +
            ",SO_Key_number:" + JSON.stringify(SO_Key_number) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var ret = response.d.toString().split('*');
            if (ret.length == 3) {
                alert(ret[2]);
                $("#btnSave").show();
            }
            else if (parseInt(ret[0]) > 0) {
                alert('Record saved successfully !');
                PrintReport(ret[1]);
                UploadFile(RefNo);
                
            }
            else {
                if (ret[1] == "") {
                    alert('Style  can not be blank Please check !')
                    $("#btnSave").show();
                    return;
                }
                else {
                    alert('Something going wrong  !');
                    $("#btnSave").show();
                }
            }

        },
        error: function (textStatus, errorThrown) {
            alert('Something Error !');
        }

    });
}

function GetActivityData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdActivity").getDataIDs();
    var Countarr = 0;

    for (var j = 0; j < idDetails.length; j++) {

        var check = $("#ChkSelect-" + idDetails[j]).prop('checked') == true;
        var Selected = 0;

        if (check == true) {
            Selected = 1;
        }
        var ActType = "";
        if ($('#GrdActivity').jqGrid('getCell', idDetails[j], 'ACT_NM') == 392) {

            ActType = $('input[name="Emb"]:checked').map(function () {
                return this.value;
            }).get().join(",");

        }
        if ($('#GrdActivity').jqGrid('getCell', idDetails[j], 'ACT_NM') == 396) {
            ActType = $("input[name='Wash']:checked").val();
        }

        GridJdata[Countarr] = {

            "TargetDate": $('#TxtTargetDate-' + idDetails[j]).val()
            , "ACT_NM": $('#GrdActivity').jqGrid('getCell', idDetails[j], 'ACT_NM')
            , "SrNo": idDetails[j]
            , "Selected": Selected
            , "ActType": ActType
            , "Type": ""
            , "USER_NM": $('#GrdActivity').jqGrid('getCell', idDetails[j], 'USER_NM')
            , "O_CompCode": $('#ddlOPremises-' + idDetails[j]).find('option:selected').val()
        }

        Countarr += 1;
    }
    return GridJdata;
}
function GetTrimsData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdTrims").getDataIDs();
    var Countarr = 0;

    for (var j = 0; j < idDetails.length; j++) {
        if ($('#DDLAccessory-' + idDetails[j]).find('option:selected').val() != '0') {

            GridJdata[Countarr] = {

                "Accessory": $('#DDLAccessory-' + idDetails[j]).find('option:selected').val()
                , "Act_Dummy": $('#DDLTrimAct-' + idDetails[j]).find('option:selected').text()
                , "Type": $('#DDLType-' + idDetails[j]).find('option:selected').val()
                , "ColourID": GetValue('DDLTrimColour-' + idDetails[j])
                , "YY": $("#txtTrimYY-" + idDetails[j]).val()
                , "Width": $("#txtTrimWidth-" + idDetails[j]).val()
                , "Qty": $("#txtTrimQty-" + idDetails[j]).val()
                , "UOMID": $('#DDLTrimUOM-' + idDetails[j]).find('option:selected').val()
                , "Marker": $("#txtTrimMarker-" + idDetails[j]).val()
                , "PreShrink": $("#txtTrimPreShrink-" + idDetails[j]).val()
                , "Remarks": $("#txttrimRemarks-" + idDetails[j]).val()
                , "SrNo": idDetails[j]
                , "Selected": 1
            }
            Countarr += 1;

        }
    }
    return GridJdata;
}
function GetFabricData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GrdFabric").getDataIDs();
    var Countarr = 0;

    for (var j = 0; j < idDetails.length; j++) {
        if ($('#DDLFabric-' + idDetails[j]).find('option:selected').val() != '0') {

            GridJdata[Countarr] = {

                "Fabric": $('#DDLFabric-' + idDetails[j]).find('option:selected').val()
                , "Quality": $('#DDLQuality-' + idDetails[j]).find('option:selected').val()
                , "ColourID": GetValue('DDLFabricColour-' + idDetails[j])
                , "YY": $("#txtFabricYY-" + idDetails[j]).val()
                , "Width": $("#txtFabricWidth-" + idDetails[j]).val()
                , "Qty": $("#txtFabricQty-" + idDetails[j]).val()
                , "UOMID": $('#DDLFabricUOM-' + idDetails[j]).find('option:selected').val()
                , "Marker": $("#txtFabricMarker-" + idDetails[j]).val()
                , "PreShrink": $("#txtFabricPreShrink-" + idDetails[j]).val()
                , "Remarks": $("#TxtFabRemarks-" + idDetails[j]).val()
                , "SrNo": idDetails[j]
                , "Selected": 1
            }

            Countarr += 1;
        }


    }
    return GridJdata;
}
function BindSearchBuyer() {
    // $('#_DDLSearchBuyer').find('option').remove();
    // var SelBuyer = ($("#_txtSearchBuyer").val() == "-Select-" ? "" : $("#_txtSearchBuyer").val());
    var PType = $("#HPType").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSearchBuyer",
            contentType: "application/json; charset=utf-8",
            data: { SelBuyer: JSON.stringify(''), PType: JSON.stringify(PType) },
            dataType: "json",
            async: false,
            success: function (response) {

                var sou = response.d;
                $("#DV_SearchBuyer").jqxComboBox({
                    dropDownWidth: 200, dropDownHeight: 150, source: sou, selectedIndex: -1, displayMember: "Buyer"
                    , valueMember: "Id", source: sou, width: 200, height: 22, autoComplete: true

                });


                $('#DV_SearchBuyer').on('select', function (event) {
                    var args = event.args;
                    if (args != undefined) {
                        var item = event.args.item;
                        if (item != null) {
                            BindSearchStyle();
                            BindSearchChallanNo();
                        }
                    }
                });

                //$('#_DDLSearchBuyer').append($("<option></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    $('#_DDLSearchBuyer').append($("<option></option>").attr("value", this.Id).text(this.Buyer));
                //});

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindSearchStyle() {
    //var BuyerId = $('#_DDLSearchBuyer').find('option:selected').val();
    //var SelStyle = ($("#_txtSearchStyle").val() == "-Select-" ? "" : $("#_txtSearchStyle").val());
    //$('#_DDLSearchStyle').find('option').remove();

    var BuyerId = GetValue("DV_SearchBuyer");
    var SelStyle = '';
    var PType = $("#HPType").val();

    $.ajax(
        {
            async: false,
            type: "GET",
            url: URL + "/BindSearchStyle",
            contentType: "application/json; charset=utf-8",

            data: { BuyerID: JSON.stringify(BuyerId), SelStyle: JSON.stringify(SelStyle), PType: JSON.stringify(PType) },
            dataType: "json",
            success: function (response) {

                var sou = response.d;
                $("#DV_SearchStyle").jqxComboBox({
                    dropDownWidth: 200, dropDownHeight: 150, source: sou, selectedIndex: -1, displayMember: "StyleNo"
                    , valueMember: "Id", source: sou, width: 150, height: 22, autoComplete: true

                });

                $('#DV_SearchStyle').on('select', function (event) {
                    var args = event.args;
                    if (args != undefined) {
                        var item = event.args.item;
                        if (item != null) {
                            BindSearchChallanNo();
                            BindOrderEditGrid();
                        }
                    }
                });

                //$('#_DDLSearchStyle').append($("<option></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    $('#_DDLSearchStyle').append($("<option></option>").attr("value", this.Id).text(this.StyleNo));
                //});
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindSearchColour() {
    //  $('#_DDLSearchColour').find('option').remove();
    var FilterText = '';// ($("#_txtSearchColour").val() == '-Select-' ? "" : $("#_txtSearchColour").val());

    $.ajax(
        {
            type: "GET",
            url: URL + "/BinColour",
            contentType: "application/json; charset=utf-8",
            data: { FilterText: JSON.stringify(FilterText) },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {

                var sou = response.d;
                $("#DV_SearchColour").jqxComboBox({
                    dropDownWidth: 200, dropDownHeight: 150, source: sou, selectedIndex: -1, displayMember: "ColourName"
                    , valueMember: "Id", source: sou, width: 150, height: 22, autoComplete: true
                });

                $('#DV_SearchColour').on('select', function (event) {
                    var args = event.args;
                    if (args != undefined) {
                        var item = event.args.item;
                        if (item != null) {
                            BindSearchChallanNo();
                        }
                    }
                });


                //var Count = 1;
                //$('#_DDLSearchColour').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    $('#_DDLSearchColour').append($("<option></option>").attr("value", this.Id).text(this.ColourName));
                //});

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindPatternSamplingType(Sampling_type) {
    $('#DDLPatternStage').find('option').remove();

    var PType = $("#HPType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSamplingType",
            contentType: "application/json; charset=utf-8",
            data: { style: JSON.stringify(0), EditMode: JSON.stringify(1), Redo: JSON.stringify(1), Sampling_Type: '', PType: JSON.stringify(PType) },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {
                var Count = 1;
                $('#DDLPatternStage').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#DDLPatternStage').append($("<option></option>").attr("value", this.Sampling_type).text(this.Sampling_type));
                });

                $("#DDLPatternStage").val(Sampling_type).find('option:selected');
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindSearchSamplingType() {
    $('#_DDLSearchSamplingType').find('option').remove();

    var PType = $("#HPType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSamplingType",
            contentType: "application/json; charset=utf-8",
            data: { style: JSON.stringify(0), EditMode: JSON.stringify(1), Redo: JSON.stringify(1), Sampling_Type: '', PType: JSON.stringify(PType) },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {
                var Count = 1;
                $('#_DDLSearchSamplingType').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                $.each(response.d, function () {
                    $('#_DDLSearchSamplingType').append($("<option></option>").attr("value", this.Id).text(this.Sampling_type));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindSearchChallanNo() {

    var SelKeyNos = '';//($("#_txtEditChallanNo").val() == "-Select-" ? "" : $("#_txtEditChallanNo").val());
    var Buyer = GetValue("DV_SearchBuyer"); //$('#_DDLSearchBuyer').find('option:selected').val();
    var Style = GetValue("DV_SearchStyle"); // $('#_DDLSearchStyle').find('option:selected').val();
    var Colour = GetValue("DV_SearchColour");// $('#_DDLSearchColour').find('option:selected').val();
    var SamplingType = ($('#_DDLSearchSamplingType').find('option:selected').text() == '-Select-' ? '' : $('#_DDLSearchSamplingType').find('option:selected').text());

    var LoginCompCode = $("#HCompcode").val();
    var PType = $("#HPType").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSearchKey_Numbers",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(LoginCompCode), SelBuyer: JSON.stringify(Buyer), SelStyle: JSON.stringify(Style),
                Colour: JSON.stringify(Colour), SamlingType: JSON.stringify(SamplingType), SelKeyNos: JSON.stringify(SelKeyNos), PType: JSON.stringify(PType)
            },
            dataType: "json",
            async: true, // Back Space problem load error page when false it
            success: function (response) {

                var sou = response.d;
                $("#DV_EditChallanNo").jqxComboBox({
                    dropDownWidth: 200, dropDownHeight: 150, source: sou, selectedIndex: -1, displayMember: "Key_Number"
                    , valueMember: "Key_Number", source: sou, width: 150, height: 22, autoComplete: true
                });

                $('#DV_EditChallanNo').on('select', function (event) {
                    var args = event.args;
                    if (args != undefined) {
                        var item = event.args.item;
                        if (item != null) {
                            BindOrderEditGrid();
                        }
                    }
                });

                // var Count = 1;
                //$('#_DDLEditChallanNo').find('option').remove();
                //$('#_DDLEditChallanNo').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
                //$.each(response.d, function () {
                //    $('#_DDLEditChallanNo').append($("<option></option>").attr("value", this.Key_Number).text(this.Key_Number));
                //});

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}
function BindOrderEditGrid() {

    var ChallanNo = GetValue("DV_EditChallanNo");//$("#_txtEditChallanNo").val();
    var LoginCompCode = $("#HCompcode").val();
    var Style = GetValue("DV_SearchStyle");
    var PType = $("#HPType").val();

    $('#GrdEditOrder').jqGrid('GridUnload')
    $("#GrdEditOrder").jqGrid({

        url: URL + "/BindEditOrder",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { ChallanNo: ChallanNo, LoginCompCode: LoginCompCode, Style: Style, PType: PType },
        colNames: ['Select', 'Key Number', 'Order Date', 'Buyer', 'Brand', 'Style', 'Fabric', 'Colour'],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 20, formatter: ChkEditSelect },
            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 100 },
            { name: 'Order_Date', index: 'Order_Date', align: 'center', width: 80 },
            { name: 'Buyer', index: 'Buyer', align: 'left', width: 100 },
            { name: 'Brand', index: 'Brand', align: 'left', width: 100 },
            { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100 },
            { name: 'Fabric', index: 'Fabric', align: 'left', width: 100 },
            { name: 'Colour', index: 'Colour', align: 'left', width: 100 },

        ],

        height: 320,
        width: 740,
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

function ChkEditSelect(cellvalue, options, rowObject) {
    return '<input type="checkbox" class="ChkEditSelect" id="ChkEditSelect-' + options.rowId + '" />';
}

function BindEditableFields() {

    var idDetails = jQuery("#GrdEditOrder").getDataIDs();
    var SelKey_Number = "";
    for (var j = 0; j < idDetails.length; j++) {
        var check = $("#ChkEditSelect-" + idDetails[j]).prop('checked') == true;
        if (check == true) {
            SelKey_Number = $('#GrdEditOrder').jqGrid('getCell', idDetails[j], 'Key_Number');
            break;
        }
    }

    if (SelKey_Number == '') {
        alert('Plase select at least one record !');
        return;
    }
    $("#DvEditDialog").dialog('close');
    $("#TxtStyle").val('');
    BindAllfields(SelKey_Number, 1);
}

function BindAllfields(KeyNumber, Mode) {
    var LoginCompCode = $("#HCompcode").val();

    $.ajax(
        {

            type: "GET",
            url: URL + "/BindEditableFields",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { KeyNumber: JSON.stringify(KeyNumber), Compcode: JSON.stringify(LoginCompCode) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $('#LblreferenceNO').text(this.Key_Number);
                    if (Mode != 0) {
                        $('#TxtOrderDate').val(this.Order_Date);
                        $("#LbllastDateUpdate").text(this.LstUpDatedDate);
                        $("#txtSampleDelDate").val(this.FIRST_DELIVERY_DATE);
                        $("#txtPattRecvDate").val(this.sPattRecvDate);
                        $("#txtSampleDelDate").val(this.FIRST_DELIVERY_DATE);
                        $("#txtGSSDate").val(this.sGSSDate);
                    }
                    //  $("#TxtBuyer").val(this.Buyer.substr(0, 1));
                    //BindBuyer(this.BuyerId);
                    $("#Dv_Buyer").jqxComboBox('val', this.BuyerId);
                    // $("#TxtBuyer").val(this.Buyer);

                    //   $("#Dv_Brand").jqxComboBox('val', this.BrandId);

                    BindBrand(this.BrandId)
                    //$("#TxtBrand").val(this.Brand.substr(0, 1));
                    var Style = this.StyleId;
                    BindStyle(Style, this.BuyerId)



                    //$("#TxtBrand").val(this.Brand);

                    //$("#TxtStyle").val(this.StyleNo.substr(0, 1));

                    // $("#TxtStyle").val(this.StyleNo);

                    // $("#TxtFabric").val(this.Fabric.substr(0, 1));
                    // Bind_Fabric(this.FabricId)
                    $("#Dv_Fabric").jqxComboBox('val', this.FabricId);
                    // $("#TxtFabric").val(this.Fabric);

                    //  $("#TxtGDesc").val(this.long_description.substr(0, 1));
                    //   BindGarmentDes(this.long_description)
                    $("#DV_GDesc").jqxComboBox('val', this.long_description);
                    //  $("#TxtGDesc").val(this.long_description);

                    // $("#TxtSizeType").val(this.SizeName.substr(0, 1));
                    //BindSizeType(this.SIZE_TYPE)
                    $("#Dv_SizeType").jqxComboBox('val', this.SIZE_TYPE);

                    //setTimeout(function () {
                    BindAllsize();
                    //}, 200);

                    $("#TxtSizeType").val(this.SizeName);
                    $("#TxtQuantity").val(this.Total_Quantity);
                    $("#TxtS1").val(this.S1);
                    $("#TxtS2").val(this.S2);
                    $("#TxtS3").val(this.S3);
                    $("#TxtS4").val(this.S4);
                    $("#TxtS5").val(this.S5);
                    $("#TxtS6").val(this.S6);
                    $("#TxtS7").val(this.S7);
                    $("#TxtS8").val(this.S8);
                    $("#TxtS9").val(this.S9);
                    $("#TxtS10").val(this.S10);
                    $("#TxtS11").val(this.S11);
                    $("#TxtS12").val(this.S12);
                    $("#TxtS13").val(this.S13);
                    $("#TxtS14").val(this.S14);
                    $("#TxtS15").val(this.S15);

                    $("#TxtPatternMaster").val(this.PatternmasterName.substr(0, 1));
                    var Pattern_Master = this.Pattern_Master;
                    var PatternmasterName = this.PatternmasterName;

                    //setTimeout(function () {
                    BindPatternMaster(Pattern_Master)
                    $("#TxtPatternMaster").val(PatternmasterName);

                    //}, 100);
                    $("#DDLSegment").val(this.SEGMENTS).find('option:selected');

                    if (this.DocumentName != "") {
                        $("#lnkFile").attr("OnClick", "window.open('/GIMS_DOCUMENTS/SamplePattern/" + this.DocumentName + "', 'POPDocumentName', 'width=1000,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');");
                        $("#lnkFile").show();
                    }

                    $("#TxtNoOfDays").val(this.NoOfDays);
                    $("#DDLTypesOfGarments").val(this.GarmentType).find('option:selected');

                    var Chargeble = this.FOC_Chargeable;
                    $('#DDLFreeCostChargeable option').map(function () {
                        if ($(this).text() == Chargeble) return this;
                    }).attr('selected', 'selected');

         


                    // $("#TxtSampleMerchandiser").val(this.MerchantName.substr(0, 1));
                    // Bind_SampleMerchandiser(this.MERCHANDISER)
                    Bind_SampleMerchandiser(this.MERCHANDISER);
                    //$("#Dv_SampleMerchandiser").jqxComboBox('val', this.MERCHANDISER);
                    // $("#TxtSampleMerchandiser").val(this.MerchantName);

                    var Sampling_Type = this.Sampling_Type;
                    //$("#DV_SamplingType").jqxComboBox('val', Sampling_Type);

                    // setTimeout(function () {
                    Bind_SamplingType(Sampling_Type, Style);
                    // }, 2000);

                    //   Bind_SamplingType(Sampling_Type);

                    //$('#DDLSamplingType option').map(function () {
                    //    if ($(this).text() == Sampling_Type) return this;
                    //}).attr('selected', 'selected');

                    //   $("#TxtColour").val(this.Colour.substr(0, 1));
                    Bind_Colour(this.ColourId)

                    //  $("#DV_Colour").jqxComboBox('val', this.ColourId);

                    // $("#TxtColour").val(this.Colour);

                    $("#TxtRemark").val(this.Remark);

                    if (this.REDO == 'Y') {
                        $("#ChkReDo").prop('checked', true);
                    }
                    else {
                        $("#ChkReDo").prop('checked', false);
                    }

                    $("#DDLPriority").val(this.sPriority).find('option:selected');
      
                    BindPatternSamplingType(this.sPatternStage)
                 

                    var sLastCounter = "";
                    sLastCounter = this.sLastCounter;
                    if (sLastCounter == "1") {
                        sLastCounter = "YES";
                    }
                    else {
                        sLastCounter = "NO";
                    }
                    $("#DDLLastCounter").val(sLastCounter).find('option:selected');

                    $("#DDLWashing").val(this.sWashing).find('option:selected');

                    $("#TxtFabricRemarks").val(this.sFabricRemarks);
                    $("#TxtTrimRemarks").val(this.sTrimRemarks);


                    $("#TxtStyle").val(this.D_Styleno);
                    if (Mode == 1)
                        $("#txtTagRefNo").val(this.SO_Key_number);

                    if (this.D_Styleno != "") {
                        $("#TxtStyle").show();
                        $("#DV_Style").hide();
                    }
                    else {
                        $("#TxtStyle").hide();
                        $("#DV_Style").show();
                    }
                    BindEditActivityGrid();
                    BindEditTrimsGrid();
                    BindEditFabricGrid();

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindEditActivityGrid() {

    var Compcode = $("#HCompcode").val();
    var KeyNumber = $("#LblreferenceNO").text();       
    $('#GrdActivity').jqGrid('GridUnload')
    $("#GrdActivity").jqGrid({

        url: URL + "/BindEditActivity",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: KeyNumber, Compcode: Compcode, Bind: 1 },
        colNames: ['Select', 'SRNo', 'Target Date', 'Pending', '', '', '', '', 'Premises', '', '', ''],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 20, formatter: ChkSelect },
            { name: 'Act_Name', index: 'Act_Name', align: 'Left', width: 100 },
            { name: 'TargetDate', index: 'TargetDate', align: 'center', width: 80, formatter: TxttargetDate },
            { name: 'Approvable', index: 'Approvable', align: 'left', width: 60, hidden: true },
            { name: 'ACT_NM', index: 'ACT_NM', align: 'left', hidden: true },
            { name: 'ActType', index: 'ActType', align: 'left', hidden: true },
            { name: 'ActMust', index: 'ActMust', align: 'left', hidden: true },
            { name: 'Update', index: 'Update', align: 'center', width: 60, formatter: UpdateResp },
            { name: 'PremisesO', index: 'PremisesO', align: 'center', width: 120, formatter: PremisesO },
            { name: 'OrderWiseID', index: 'OrderWiseID', align: 'left', hidden: true },
            { name: 'USER_NM', index: 'USER_NM', align: 'left', hidden: true },
            { name: 'O_CompCode', index: 'O_CompCode', width: 100, align: 'left', hidden: true }
        ],
        height: 220,
        width: 350,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        cmTemplate: { sortable: false },
        loadComplete: function () {
            $('.TxtTargetDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 15
            });
            BindActPremises();
            var idDetails = jQuery("#GrdActivity").getDataIDs();

            for (var j = 0; j < idDetails.length; j++) {
                var Approvable = $('#GrdActivity').jqGrid('getCell', idDetails[j], 'Approvable');
                var ActType = $('#GrdActivity').jqGrid('getCell', idDetails[j], 'ActType');
                var ACT_NM = $('#GrdActivity').jqGrid('getCell', idDetails[j], 'ACT_NM');


                if (ACT_NM == 392) {
                    $("input[name=Emb]").each(function () {
                        if ($(this).val().toUpperCase() == ActType.toUpperCase())
                            $(this).attr('checked', true);
                    });
                }

                if (ACT_NM == 396) {
                    $("input[name=Wash]").each(function () {
                        if ($(this).val().toUpperCase() == ActType.toUpperCase())
                            $(this).attr('checked', true);
                    });
                }

                if (Approvable == 1) {
                    $("#ChkSelect-" + idDetails[j]).prop('checked', true);
                    $("#ChkSelect-" + idDetails[j]).prop('disabled', true);
                }
                var O_CompCode = $('#GrdActivity').jqGrid('getCell', idDetails[j], 'O_CompCode');
                $("#ddlOPremises-" + idDetails[j]).val(O_CompCode).find("option:selected");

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



function BindEditTrimsGrid() {

    var Compcode = $("#HCompcode").val();
    var KeyNumber = $("#LblreferenceNO").text();

    $('#GrdTrims').jqGrid('GridUnload');
    $("#GrdTrims").jqGrid({

        url: URL + "/BindEditActivity",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: KeyNumber, Compcode: Compcode, Bind: 2 },

        colNames: ['Trims', 'Act/Dummy', 'Type', 'ColourID', 'Colour', 'YY', 'Width', 'QTY', 'UOMID', 'UOM', 'Marker', 'PreShrink', 'Remarks', '', '', '', ''],
        colModel: [

            { name: 'Accessory', index: 'Accessory', align: 'Left', width: 150, formatter: DDLAccessory },
            { name: 'DummyAct', index: 'DummyAct', align: 'Left', width: 150, formatter: DDlActDummy },
            { name: 'Type', index: 'Type', align: 'Left', width: 150, formatter: DDLType },
            { name: 'ColourID', index: 'ColourID', align: 'Left', hidden: true },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 150, formatter: DDLTrimColour },
            { name: 'YY', index: 'YY', align: 'right', width: 70, formatter: txtTrimYY },
            { name: 'Width', index: 'Width', align: 'left', width: 70, formatter: txtTrimWidth },
            { name: 'Qty', index: 'Qty', align: 'right', width: 70, formatter: txtTrimQty },
            { name: 'UOMID', index: 'UOMID', align: 'Left', hidden: true },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 100, formatter: DDLTrimUOM },
            { name: 'Marker', index: 'Marker', align: 'left', width: 70, formatter: txtTrimMarker },
            { name: 'PreShrink', index: 'PreShrink', align: 'left', width: 70, formatter: txtTrimPreShrink },
            { name: 'RemarksCtrl', index: 'RemarksCtrl', align: 'Left', width: 150, formatter: TxtRemarks },
            { name: 'AccId', index: 'AccId', align: 'Left', hidden: true },
            { name: 'TypeID', index: 'TypeID', align: 'Left', hidden: true },
            { name: 'DummyActid', index: 'DummyActid', align: 'Left', hidden: true },
            { name: 'Remarks', index: 'Remarks', align: 'Left', hidden: true },
        ],

        height: 220,
        width: 400,
        autowidth: false,
        shrinkToFit: false,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        cmTemplate: { sortable: false },
        loadComplete: function () {

            var idDetails = jQuery("#GrdTrims").getDataIDs();
            BindtrimsAccessory('CssAccessory');
            BindGridUOM('CssTrimUOM');
            Bind_Colour_IG('ClassTrimColour', loadAccessoryGrid);

            //for (var j = 0; j < idDetails.length; j++) {
            //    var AccId = $('#GrdTrims').jqGrid('getCell', idDetails[j], 'AccId');
            //    var DummyActid = $('#GrdTrims').jqGrid('getCell', idDetails[j], 'DummyActid');
            //    var TypeID = $('#GrdTrims').jqGrid('getCell', idDetails[j], 'TypeID');
            //    var Remarks = $('#GrdTrims').jqGrid('getCell', idDetails[j], 'Remarks');

            //    var ColourID = $('#GrdTrims').jqGrid('getCell', idDetails[j], 'ColourID');
            //    var UOMID = $('#GrdTrims').jqGrid('getCell', idDetails[j], 'UOMID');

            //    $("#DDLAccessory-" + idDetails[j]).val(AccId).find('option:selected');

            //    $("#DDLTrimAct-" + idDetails[j]).val(DummyActid).find('option:selected');


            //    BindtrimType(idDetails[j], AccId);

            //    $('#DDLType-' + idDetails[j]).val(TypeID).find('option:selected');

            //    $("#txttrimRemarks-" + idDetails[j]).val(Remarks);
            //    if (ColourID != "0") {
            //        $('#DDLTrimColour-' + idDetails[j]).jqxComboBox('val', ColourID);
            //    }

            //    $('#DDLTrimUOM-' + idDetails[j]).val(UOMID).find('option:selected');

            //}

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
function BindEditFabricGrid() {

    var Compcode = $("#HCompcode").val();
    var KeyNumber = $("#LblreferenceNO").text();

    $('#GrdFabric').jqGrid('GridUnload');
    $("#GrdFabric").jqGrid({

        url: URL + "/BindEditActivity",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { KeyNumber: KeyNumber, Compcode: Compcode, Bind: 3 },

        colNames: ['Fabric', 'Quality', 'ColourID', 'Colour', 'YY', 'Width', 'QTY', 'UOMID', 'UOM', 'Marker', 'PreShrink', 'Remarks', '', '', ''],
        colModel: [

            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 150, formatter: DDLFabric },
            { name: 'Quality', index: 'Quality', align: 'left', width: 150, formatter: DDLQuality },
            { name: 'ColourID', index: 'ColourID', align: 'Left', hidden: true },
            { name: 'Colour', index: 'Colour', align: 'Left', width: 150, formatter: DDLFabricColour },
            { name: 'YY', index: 'YY', align: 'right', width: 70, formatter: txtFabricYY },
            { name: 'Width', index: 'Width', align: 'left', width: 70, formatter: txtFabricWidth },
            { name: 'Qty', index: 'Qty', align: 'right', width: 70, formatter: txtFabricQty },
            { name: 'UOMID', index: 'UOMID', align: 'Left', hidden: true },
            { name: 'UOM', index: 'UOM', align: 'Left', width: 100, formatter: DDLFabricUOM },
            { name: 'Marker', index: 'Marker', align: 'left', width: 70, formatter: txtFabricMarker },
            { name: 'PreShrink', index: 'PreShrink', align: 'left', width: 70, formatter: txtFabricPreShrink },
            { name: 'txtRemarks', index: 'txtRemarks', align: 'left', width: 150, formatter: txtRemarks },
            { name: 'FabricId', index: 'FabricId', align: 'left', hidden: true },
            { name: 'QualityId', index: 'QualityId', align: 'left', hidden: true },
            { name: 'Remarks', index: 'Remarks', align: 'left', hidden: true },
        ],
        autowidth: false,
        shrinkToFit: false,
        height: 220,
        width: 440,
        rowNum: 10000,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        cmTemplate: { sortable: false },
        loadComplete: function () {
            BindGridUOM('CssFabricUOM');
            Bind_Colour_IG('ClassFabricColour', loadFabricGrid);

            //var idDetails = jQuery("#GrdFabric").getDataIDs();
            //for (var j = 0; j < idDetails.length; j++) {
            //    var FabricId = $('#GrdFabric').jqGrid('getCell', idDetails[j], 'FabricId');
            //    var QualityId = $('#GrdFabric').jqGrid('getCell', idDetails[j], 'QualityId');

            //    var ColourID = $('#GrdFabric').jqGrid('getCell', idDetails[j], 'ColourID');
            //    var UOMID = $('#GrdFabric').jqGrid('getCell', idDetails[j], 'UOMID');

            //    var Remarks = $('#GrdFabric').jqGrid('getCell', idDetails[j], 'Remarks');
            //    BindGFabric('DDLFabric-' + idDetails[j]);
            //    $("#DDLFabric-" + idDetails[j]).val(FabricId).find('option:selected');
            //    BindGQuality(idDetails[j], FabricId);
            //    $('#DDLQuality-' + idDetails[j]).val(QualityId).find('option:selected');

            //    $("#TxtFabRemarks-" + idDetails[j]).val(Remarks);
            //    if (ColourID != "0") {
            //        $('#DDLFabricColour-' + idDetails[j]).jqxComboBox('val', ColourID);
            //    }
            //    $('#DDLFabricUOM-' + idDetails[j]).val(UOMID).find('option:selected');
            //}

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
function ValidateData() {
    var PType = $("#HPType").val();

    var OrderDate = $("#TxtOrderDate").val();
    var BuyerId = GetValue("Dv_Buyer");
    var BrandId = GetValue("Dv_Brand");
    var StyleId = GetValue("DV_Style"); //$("#DDLStyle").find('option:selected').val();
    var FabricId = GetValue("Dv_Fabric");
    var DescId = GetValue("DV_GDesc");
    //var SizeType = $("#DDLSizeType").find('option:selected').val();
    var SizeType = GetValue("Dv_SizeType");;
    var Qty = $("#TxtQuantity").val();
    var TypeOfGarmets = $("#DDLTypesOfGarments").find('option:selected').val();
    var NoOfDays = $("#TxtNoOfDays").val();
    var FreeOfCost = $("#DDLFreeCostChargeable").find('option:selected').val();
    var DelDate = $("#txtSampleDelDate").val();
    var SampleMerchandiser = GetValue("Dv_SampleMerchandiser");
    var SamplingType = GetText("DV_SamplingType");// $("#DDLSamplingType").find('option:selected').text();
    var Colour = GetValue("DV_Colour");
    var BrandLen = $("#DDLBrand").find('option').length;
    var PatternMaster = GetValue("Dv_PatternMaster");

    var S1 = $("#TxtS1").val();
    var S2 = $("#TxtS2").val();
    var S3 = $("#TxtS3").val();
    var S4 = $("#TxtS4").val();
    var S5 = $("#TxtS5").val();
    var S6 = $("#TxtS6").val();
    var S7 = $("#TxtS7").val();
    var S8 = $("#TxtS8").val();
    var S9 = $("#TxtS9").val();
    var S10 = $("#TxtS10").val();
    var S11 = $("#TxtS11").val();
    var S12 = $("#TxtS12").val();
    var S13 = $("#TxtS13").val();
    var S14 = $("#TxtS14").val();
    var S15 = $("#TxtS15").val();

    if (PType != "E") {
        if (SamplingType == '' || SamplingType == '0') {
            alert('Select Sampling Type !');
            return false;
        }
    }

    if (SampleMerchandiser == '' || SampleMerchandiser == '0') {
        alert('Select Merchant !');
        return false;
    }

    if (OrderDate == '') {
        alert('Please select Order Date !');
        return false;
    }

    if (PatternMaster == '0') {
        alert('Please select PatternMaster !');
        return false;
    }
    if (BuyerId == '0') {
        alert('Please select Buyer !');
        return false;
    }

    if (BrandLen > 1) {
        if (BrandId == '0') {
            alert('Please select Brand !');
            return false;
        }
    }


    if (StyleId == '0') {
        alert('Please select Style !');
        return false;
    }

    if (FabricId == '0') {
        alert('Please select Fabric !');
        return false;
    }
    if (SizeType == '0') {
        alert('Please select Size Type !');
        return false;
    }

    if (Qty == '0' || Qty == '') {
        alert('Please enter Quantity !');
        return false;
    }

    if ((S1 == '' || S1 == '0') && (S2 == '' || S2 == '0') && (S3 == '' || S3 == '0') && (S4 == '' || S4 == '0') && (S5 == '' || S5 == '0')
        && (S6 == '' || S6 == '0') && (S7 == '' || S7 == '0') && (S8 == '' || S8 == '0') && (S9 == '' || S9 == '0') && (S10 == '' || S10 == '0')
        && (S11 == '' || S11 == '0') && (S12 == '' || S12 == '0') && (S13 == '' || S13 == '0') && (S14 == '' || S14 == '0') && (S15 == '' || S15 == '0')
    ) {
        alert('Please enter Qty Breakup !');
        return false;
    }

    if (PType != "E") {
        if (NoOfDays == '0' || NoOfDays == '') {
            alert('Please enter No of Days !');
            return false;
        }
    }
    else {
        NoOfDays = "0";
    }

    var NewBQty = 0;
    var TotalQty = $("#TxtQuantity").val();

    for (var i = 1; i <= 15; i++) {
        var Label = "LblS" + i
        var textBox = "TxtS" + i;
        if ($('#' + Label).text() != '') {
            NewBQty += parseInt(($('#' + textBox).val() == '' ? '0' : $('#' + textBox).val()));
        }
    }
    if (parseInt(TotalQty) != NewBQty) {
        alert('Qty  not match  !');
        return false;
    }


}
function ResetControl() {
    GeneraterefNumber();
    $('#TxtOrderDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    $('#txtSampleDelDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: 0,
    }).datepicker("setDate", "0");


    // $('#TxtBuyer').val('-Select-');
    //$("#DDLBuyer").val('0').find('option:selected');
    //$('#TxtBrand').val('-Select-');
    //$("#DDLBrand").val('0').find('option:selected');
    $('#TxtStyle').val('-Select-');
    $("#DDLStyle").val('0').find('option:selected');
    //$('#TxtFabric').val('-Select-');
    //$("#DDLFabric").val('0').find('option:selected');
    //$('#TxtGDesc').val('-Select-');
    //$("#DDLGDesc").val('0').find('option:selected');
    //$('#TxtSizeType').val('-Select-');
    //$("#DDLSizeType").val('0').find('option:selected');
    $("#TxtQuantity").val('0');
    //$('#TxtPatternMaster').val('-Select-');
    //$("#DDLPatternMaster").val('0').find('option:selected');
    $("#DDLTypesOfGarments").val('0').find('option:selected');
    $("#TxtNoOfDays").val('');
    $("#DDLFreeCostChargeable").val('0').find('option:selected');
    //$("#TxtSampleMerchandiser").val('-Select-');
    //$("#DDLSampleMerchandiser").val('0').find('option:selected');
    //$("#DDLSamplingType").val('0').find('option:selected');

    $("#ChkReDo").prop('checked', false);
    //$('#TxtColour').val('-Select-');
    //$("#DDLColour").val('0').find('option:selected');
    $("#TxtRemark").val('');

    //    Bind_SamplingType();
    BindBuyer(0);
    Bind_Fabric(0);
    BindGarmentDes('');
    BindSizeType(0);

    var UID = $("#HDefaultPatternMaster").val();
    BindPatternMaster(UID);

    Bind_SampleMerchandiser(0);
    Bind_Colour(0);

    BindActivityGrid();
    BindTrimsGrid();
    BindFabricGrid();
    AddMoreTrims();
    AddMoreFabricGrid();
    BindPatternSamplingType("");
    $('#txtPattRecvDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: 0,
    }).datepicker("setDate", "0");
    $('#txtGSSDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: 0,
    }).datepicker("setDate", "0");
    $("#DDLPriority").val('TOP').find('option:selected');
    $("#DDLLastCounter").val('NO').find('option:selected');
    $('#TxtFabricRemarks').val('');
    $('#TxtTrimRemarks').val('');
    $("#DDLWashing").val('NO').find('option:selected');
}
function CreateNewStyle() {

    var Style = $("#TxtStyle").val();

    if (Style == '-Select-' || Style == '')
        return;

    $("#dialog").dialog("close");
    if ($("#DDLBuyer").find("option:selected").val() == 0) {
        alert("Please select Buyer");
        return;
    }

    $.ajax({
        type: 'POST',
        url: URL + '/CreateNewStyle',
        data: "{Style:" + JSON.stringify(Style) + ",BuyerId:" + JSON.stringify($("#DDLBuyer").val()) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            if (parseInt(r.d) > 1) {
                alert("New style Created successfully");
                BindStyle(r.d, 0);
            }
            else {
                alert("Style Already Exists ! Please try another ");
            }
            $("#DvConfirm").dialog('close');
        }


    });


}
function PrintReport(KeyNO) {
    var Compcode = $("#HCompcode").val();
    var Key_Number = $("#LblreferenceNO").text();

    if (KeyNO != "")
        Key_Number = KeyNO;
    //var LoginUserName = $("#HUserName").val();

    var SoftUserName = $("#HSoftUser").val();
    var PType = $("#HPType").val();
    var pageURL = "";

    if(PType == "E")
        pageURL = "/Reports/CommonReport.aspx?Key_Number=" + Key_Number + "&Compcode=" + Compcode + "&PrintBy=" + SoftUserName + "&Type=" + PType + "&Location=OnlineGims&RepType=1";
    else
        pageURL = "/Reports/CommonReport.aspx?Key_Number=" + Key_Number + "&Compcode=" + Compcode + "&PrintBy=" + SoftUserName + "&Location=OnlineGims&RepType=1";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + pageURL + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: true,
            modal: true,
            //show: 'blind',
            //hide: 'blind',
            height: 900,
            width: "95%",
            title: "Print Sample Order"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
}

function CheckedActivity(RowId, CheckedValue) {
    var check = $("#ChkSelect-" + RowId).prop('checked') == true;
    var Activity = $('#GrdActivity').jqGrid('getCell', RowId, 'ACT_NM')

    if (check == true && Activity == 392) {
        OpenEmbroideryPopUp();
    }
    else if (check == true && Activity == 396) {
        OpenWashingPopUp();
    }

}
function OpenEmbroideryPopUp() {
    $("#DvEmbroiderPopup").dialog({
        autoOpen: true,
        modal: true,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        height: 150,
        width: 150,
        title: "Embroidery Type",
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");;

}
function OpenWashingPopUp() {
    $("#DvWashingPopup").dialog({
        autoOpen: true,
        modal: true,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        height: 150,
        width: 240,
        title: "Washing Type",
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");;

}
Date.prototype.AddDays = function (noOfDays) {
    this.setTime(this.getTime() + (noOfDays * (1000 * 60 * 60 * 24)));
    return this;
}
function Bind_Colour_IG(Ctrl, CallBack) {


    BindColourApi_Class(Ctrl, {
        dropDownWidth: 400, dropDownHeight: 400, width: 150, height: 25,
        placeHolder: 'Colour ...', searchMode: 'containsignorecase', autoComplete: true, CallBack: CallBack
    });

}