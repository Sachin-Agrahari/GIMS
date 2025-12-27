var URL = "Default.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    $('#txtEntryDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
});

function OnloadJsOparationBreak(Compcode, UName, CompanyName, softUserName, CompID, Buyer, Style, Key_Number, OB_Stage, Garment) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
    $("#HUName").val(UName);


    //var source = {
    //    datatype: "jsonp",
    //    datafields: [{
    //        ColourNAME: 'ColourNAME'
    //    }],
    //    url: "http://localhost:50229/Api/colour/BindColourSearch",       
    //    data: {
    //        featureClass: "P",
    //        style: "full",
    //        maxRows: 12,
    //        username: "jqwidgets"
    //    }
    //};
    //var dataAdapter = new $.jqx.dataAdapter(source, {
    //    formatData: function (data) {
    //        if ($("#jqxComboBox").jqxComboBox('searchString') != undefined) {
    //            data.Search = $("#jqxComboBox").jqxComboBox('searchString');
    //            return data;
    //        }
    //    }
    //});
    //$("#jqxComboBox").jqxComboBox({
    //    width: 250,
    //    height: 25,
    //    source: dataAdapter,
    //    remoteAutoComplete: true,
    //    autoDropDownHeight: true,
    //    selectedIndex: 0,
    //    displayMember: "ColourNAME",
    //    valueMember: "ColourNAME",
    //    renderer: function (index, label, value) {
    //        var item = dataAdapter.records[index];
    //        if (item != null) {
    //            var label = item.ColourNAME;
    //            return label;
    //        }
    //        return "";
    //    },
    //    renderSelectedItem: function (index, item) {
    //        var item = dataAdapter.records[index];
    //        if (item != null) {
    //            var label = item.ColourNAME;
    //            return label;
    //        }
    //        return "";
    //    },
    //    search: function (searchString) {
    //        dataAdapter.dataBind();
    //    }
    //});

    $("#HCompcode").val(Compcode);
    $("#txtPreparedBy").val(UName);

    ButtonReadyEvent( );


}

function Afterload() {

    var SR_SampleStage = [
        { DataID: "INITIAL SAMPLE", DataValue: "INITIAL SAMPLE" },
        { DataID: "1st Fit", DataValue: "1st Fit" },
        { DataID: "2nd Fit", DataValue: "2nd Fit" },
        { DataID: "P.P. Sample", DataValue: "P.P. Sample" },
        { DataID: "Geen Tag", DataValue: "Geen Tag" },
    ];
    $("#DDLKeyNo").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select KeyNumber" } });
    $("#DDLStyle").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Style" } });
    $("#DDLForStyle").igCombo({
        width: 150, height: 28, locale: { placeHolder: "Select Style" }, multiSelection: {
            enabled: true,
            showCheckboxes: true,
        }
    });

    $("#DDLSampleStage").igCombo({ dataSource: SR_SampleStage, textKey: "DataValue", valueKey: "DataID", width: 150, height: 28, dropDownWidth: 200, locale: { placeHolder: "Select Sample Stage" } });
    $("#DDLSampleSize").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Size" } });

    var ThreadType = [
        { DataID: "STITCHING ", DataValue: "STITCHING" },
        { DataID: "EMBROIDERY", DataValue: "EMBROIDERY" },
    ];
    $("#DDLThreadType").igCombo({ dataSource: ThreadType, textKey: "DataValue", valueKey: "DataID", width: 150, height: 28, dropDownWidth: 200, locale: { placeHolder: "Select Thread Type" } });
    $("#DDLCopyThreadType").igCombo({ dataSource: ThreadType, textKey: "DataValue", valueKey: "DataID", width: 150, height: 28, dropDownWidth: 200, locale: { placeHolder: "Select Thread Type" } });

    $(document).delegate("#DDLForStyle", "igcomboselectionchanging", function (evt, ui) {
        var Style = $("#HSelectedStyle").val();
        var ArrReqNo = Style.split(',');

        //var Result = false;
        //for (var i = 0; i < ArrReqNo.length; i++) {
        //    Result = true;
        //    for (var i = 0; i < ui.items.length; i++) {
        //        if (ui.items[0].data.DataID == ArrReqNo[i]) {
        //            Result = false;

        //        }
        //    }
        //   // if (Result == false)
        //        return Result;
        //}

    });


    $(document).delegate("#DDLBuyer", "igcombodropdownclosed", function (evt, ui) {
        var Buyer = "0";
        Buyer = GetSelectedValue("DDLBuyer");
        console.log(Buyer);
        BindApiMultiStyle("DDLStyle", '', Buyer, 0, 3, { StyleType: 0, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: false });
    });

    $(document).delegate("#DDLStyle", "igcomboselectionchanged", function (evt, ui) {
        var Style = GetSelectedValue("DDLStyle");
        BindMultiKeyNoApi('DDLKeyNo', Style, 0, 0, { OrderType: 1, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: false });
    });

    $(document).delegate("#DDLKeyNo", "igcomboselectionchanged", function (evt, ui) {
        var KeyNo = GetSelectedValue("DDLKeyNo");
        var Style = GetSelectedValue("DDLStyle");
        BindSampleSize(KeyNo, Style, "DDLSampleSize");
        BindForStyle(KeyNo, Style, "DDLForStyle");

        $("#HSelectedStyle").val(Style);

    });

    $(document).delegate("#DDLThreadType", "igcomboselectionchanged", function (evt, ui) {
        BindData(0);
    });





    $("#DivCopyStyle").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Style" } });
    $("#DDLCopyKeyNo").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select KeyNumber" } });
    $("#DDLCopySampleStage").igCombo({ dataSource: SR_SampleStage, textKey: "DataValue", valueKey: "DataID", width: 150, height: 28, dropDownWidth: 200, locale: { placeHolder: "Select Sample Stage" } });
    $("#DDLCopySize").igCombo({ width: 150, height: 28, locale: { placeHolder: "Select Size" } });

    $(document).delegate("#DDLCopyBuyer", "igcombodropdownclosed", function (evt, ui) {
        var Buyer = "0";
        Buyer = GetSelectedValue("DDLCopyBuyer");
        BindApiMultiStyle("DivCopyStyle", '', Buyer, 0, 3, { StyleType: 0, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Style", checkboxes: false });
    });

    $(document).delegate("#DivCopyStyle", "igcomboselectionchanged", function (evt, ui) {
        var Style = GetSelectedValue("DivCopyStyle");
        BindMultiKeyNoApi('DDLCopyKeyNo', Style, 0, 0, { OrderType: 1, width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select KeyNumber", checkboxes: false });
    });

    $(document).delegate("#DDLCopyKeyNo", "igcomboselectionchanged", function (evt, ui) {
        var KeyNo = GetSelectedValue("DDLCopyKeyNo");
        var Style = GetSelectedValue("DivCopyStyle");
        BindSampleSize(KeyNo, Style, "DDLCopySize");
    });

    $(document).delegate("#DDLCopyThreadType", "igcomboselectionchanged", function (evt, ui) {
        BindData(1);
    });

}

function GetSelectedItemfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataID + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;

}


function BindSampleSize(KeyNo, StyleID, Ctrl) {


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSampleSize",
            contentType: "application/json; charset=utf-8",
            data: {
                KeyNo: JSON.stringify(KeyNo), StyleID: JSON.stringify(StyleID)
            },
            dataType: "json",
            success: function (response) {
                var sou = response.d;
                ComboBind(sou, "#" + Ctrl, 150);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}


function BindForStyle(KeyNo, StyleID, Ctrl) {


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindForStyle",
            contentType: "application/json; charset=utf-8",
            data: {
                KeyNo: JSON.stringify(KeyNo), StyleID: JSON.stringify(StyleID)
            },
            dataType: "json",
            success: function (response) {
                var sou = response.d;

                $("#" + Ctrl).igCombo({

                    dataSource: sou,
                    //width: "270px",
                    width: 180,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 150,
                    textKey: "DataValue",
                    valueKey: "DataID",
                    // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Focus me...",
                    autocomplete: true,
                    multiSelection: {
                        enabled: true,
                        showCheckboxes: true,
                        itemSeparator: ", "
                    },
                    // display: true,
                    initialSelectedItems: [
                        { value: '122763' },
                        { value: '122764' }
                    ],
                    dropDownOrientation: "bottom",
                });

                //var Are = "122763,122764".split(',');

                //$("#" + Ctrl).igCombo("value", Are);

                $("#" + Ctrl).igCombo("selectAll");

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function CheckedAllItems(Ctrl, CtrlDDL) {

    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}

function ComboBind(sou, Name, width) {
    var options = {
        dataSource: sou,
        width: width,
        height: 24,
        dropDownWidth: 400,
        dropDownHeight: 150,
        textKey: "DataValue",
        valueKey: "DataID",
        filteringType: "local",
        filteringCondition: "contains",
        highlightMatchesMode: "contains",
        locale: { placeHolder: "" },
        dropDownOrientation: "bottom",
        headerTemplate: " ",
        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}"
    };



    $(Name).igCombo(options);
}

function ComboBindType(sou, Name, width) {
    var options = {
        dataSource: sou,
        width: width,
        height: 24,
        dropDownWidth: 400,
        dropDownHeight: 150,
        textKey: "DataValue",
        valueKey: "DataID",
        filteringType: "local",
        filteringCondition: "contains",
        highlightMatchesMode: "contains",
        locale: { placeHolder: "" },
        dropDownOrientation: "bottom",
        headerTemplate: " ",
        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
        allowCustomValue: true
    };

    $(Name).igCombo(options);
}

function GetSelectedValue(Dropdown) {

    var SelectedValue = '0';

    var items = $("#" + Dropdown).igCombo('selectedItems');

    if (items != null) {
        $.each(items, function (index) {
            SelectedValue = items[index].data.DataID;
        });
    }

    // if ($("#" + Dropdown).hasClass('ui-igcombo-wrapper')) {
    // if ($("#" + Dropdown).igCombo('value').length > 0)
    //    SelectedValue = $("#" + Dropdown).igCombo('value');
    //  }
    return SelectedValue;
}

function GetSelectedValueType(Dropdown) {

    var SelectedValue = '0';

    //var items = $("#" + Dropdown).igCombo('selectedItems');

    //if (items != null) {
    //    $.each(items, function (index) {
    //        SelectedValue = items[index].data.DataValue;
    //    });
    //}

    // if ($("#" + Dropdown).hasClass('ui-igcombo-wrapper')) {
    // if ($("#" + Dropdown).igCombo('value').length > 0)
    //    SelectedValue = $("#" + Dropdown).igCombo('value');
    //  }
    SelectedValue = $("#" + Dropdown).igCombo('text');
    return SelectedValue;
}

//function GetSelectedItemfromDropDown(Dropdown) {

//    var items = $("#" + Dropdown).igCombo('selectedItems');

//    var checkedItems = "";
//    var checkedText = "0";
//    if (items != null) {
//        $.each(items, function (index) {
//            //if (Dropdown == "Dv_Reference" || Dropdown == "Dv_Accessory" || Dropdown == "Dv_AccType" || Dropdown == "Dv_AccSize" || Dropdown == "Dv_Colour")
//            //    checkedItems += items[index].data.DataId + ",";
//            //else
//            checkedItems += items[index].data.DataID + ",";
//            checkedText += items[index].data.DataValue.trim() + ",";
//        });
//        $("#" + Dropdown).attr('title', checkedText);
//    }
//    if (checkedItems == "")
//        checkedItems = "0";

//    return checkedItems;
//}

function BindBuyer(Type, CopyType) {

    BindMultiPartyApi("DDLBuyer", 0, { width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });
    BindMultiPartyApi("DDLCopyBuyer", 0, { width: 150, height: 28, dropDownHeight: 500, placeHolder: "Select Buyer" });


    //var HCompcode = $("#HCompcode").val();
    //var Buyer = $("#HBuyer").val();

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/BindBuyer",
    //    contentType: "application/json; charset=utf-8",
    //    data: { Type: JSON.stringify(Type), CompCode: JSON.stringify(HCompcode) },
    //    dataType: "json",
    //    success: function (response) {

    //        var sou = response.d;
    //        $('#DDLBuyer').jqxComboBox({
    //            selectedIndex: -1, source: sou, dropDownHeight: 300, dropDownWidth: 250, displayMember: "VALUES"
    //             , valueMember: "IDVAL", width: 150, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true
    //        });

    //        //if (CopyType == 1) {
    //        //    var sou = response.d;
    //        //    $('#DivBuyer').jqxComboBox({
    //        //        selectedIndex: -1, source: sou, dropDownHeight: 300, dropDownWidth: 250, displayMember: "VALUES"
    //        //        , valueMember: "IDVAL", width: 235, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true
    //        //    });
    //        //}
    //        //else {

    //        //    $('#DDLBuyer').find('option').remove();
    //        //    $('#DDLBuyer').append($("<option></option>").attr("value", 0).text('-Select-'));

    //        //    $.each(response.d, function () {
    //        //        if (Buyer == this.IDVAL)
    //        //            $('#DDLBuyer').append($("<option selected='selected'></option>").attr("value", this.IDVAL).text(this.VALUES));
    //        //        else
    //        //            $('#DDLBuyer').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    //        //    });
    //        //}

    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});
}

function BindStyle() {
    var BuyreID = 0;
    BuyreID = $("#HBuyer").val();

    if (BuyreID == 0)
        BuyreID = $("#DDLBuyer").find('option:selected').val();

    var Type = $("#HType").val();
    var HCompcode = $("#HCompcode").val();
    var Style = $("#HStyle").val();



    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: { Type: JSON.stringify(Type), BuyerID: JSON.stringify(BuyreID), CompCode: JSON.stringify(HCompcode) },
            dataType: "json",
            success: function (response) {
                $('#DDLStyle').find('option').remove();
                $('#DDLStyle').append($("<option></option>").attr("value", 0).text('-Select-'));
                $.each(response.d, function () {
                    if (Style == this.IDVAL)
                        $('#DDLStyle').append($("<option selected='selected'></option>").attr("value", this.IDVAL).text(this.VALUES));
                    else
                        $('#DDLStyle').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindDDlAdd(InCurrRow) {

    var Type = "0";
    var CompCode = $("#HCompcode").val()
    $('#DDLParts-' + InCurrRow).find('option').remove();
    // $('#DDLOperation-' + InCurrRow).find('option').remove();
    $('#DDLMacType-' + InCurrRow).find('option').remove();
    $('#DDLSPLAttach-' + InCurrRow).find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSECTION",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(CompCode) },
            dataType: "json",
            success: function (response) {
                $('#DDLParts-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));

                $.each(response.d, function () {
                    $('#DDLParts-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).done(function () {

            Bindoperation("", InCurrRow);

            //$.ajax(
            //{
            //    type: "GET",
            //    url: URL + "/Bindoperation",
            //    contentType: "application/json; charset=utf-8",
            //    data: { SearchText: JSON.stringify(""), CompCode: JSON.stringify(CompCode), Type: JSON.stringify(Type), Tasrno: JSON.stringify(0) },
            //    dataType: "json",
            //    success: function (response) {
            //        $('#DDLOperation-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));

            //        $.each(response.d, function () {
            //            $('#DDLOperation-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

            //        });

            //    },
            //    failure: function (errMsg) {
            //        $('#errorMessage').text(errMsg);
            //    }
            //}).done(function () {
            $.ajax({
                type: "GET",
                url: URL + "/BindMacType",
                contentType: "application/json; charset=utf-8",
                data: { CompCode: JSON.stringify(CompCode) },
                dataType: "json",
                success: function (response) {
                    $('#DDLMacType-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));

                    $.each(response.d, function () {
                        $('#DDLMacType-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            }).done(function () {
                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindAttach",
                        contentType: "application/json; charset=utf-8",
                        data: { CompCode: JSON.stringify(CompCode) },
                        dataType: "json",
                        success: function (response) {
                            $('#DDLSPLAttach-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));
                            $.each(response.d, function () {
                                $('#DDLSPLAttach-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                            });

                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    })
            }).done(function () { CalculationFooter(); });
        });
    //});



}

function BindDDlEdit(ID, CopyType) {

    var Tasrno = $("#HTASrno").val() == "" ? "0" : $("#HTASrno").val();
    var Type = $("#HType").val();
    if (Type == "1") {
        Type = 0;
    } else {
        Type = 1;
    }
    if (CopyType == 1)
        Type = 1;

    var CompCode = $("#HCompcode").val()
    $('.DDLParts').find('option').remove();
    // $('.DDLOperation').find('option').remove();
    $('.DDLMacType').find('option').remove();
    $('.DDLSPLAttach').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindSECTION",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(CompCode) },
            dataType: "json",
            success: function (response) {
                $('.DDLParts').append($("<option></option>").attr("value", 0).text('-Select-'));
                $.each(response.d, function () {
                    $('.DDLParts').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).done(function () {
            //$.ajax(
            //{
            //    type: "GET",
            //    url: URL + "/Bindoperation",
            //    contentType: "application/json; charset=utf-8",
            //    data: { SearchText: JSON.stringify(""), CompCode: JSON.stringify(CompCode), Tasrno: JSON.stringify(Tasrno), Type: JSON.stringify(Type) },
            //    dataType: "json",
            //    success: function (response) {
            //        $('.DDLOperation').append($("<option></option>").attr("value", 0).text('-Select-'));

            //        $.each(response.d, function () {
            //            $('.DDLOperation').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

            //        });
            //    },
            //    failure: function (errMsg) {
            //        $('#errorMessage').text(errMsg);
            //    }

            //}).done(function () {
            $.ajax({
                type: "GET",
                url: URL + "/BindMacType",
                contentType: "application/json; charset=utf-8",
                data: { CompCode: JSON.stringify(CompCode) },
                dataType: "json",
                success: function (response) {
                    $('.DDLMacType').append($("<option></option>").attr("value", 0).text('-Select-'));

                    $.each(response.d, function () {
                        $('.DDLMacType').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            }).done(function () {
                $.ajax(
                    {
                        type: "GET",
                        url: URL + "/BindAttach",
                        contentType: "application/json; charset=utf-8",
                        data: { CompCode: JSON.stringify(CompCode) },
                        dataType: "json",
                        success: function (response) {
                            $('.DDLSPLAttach').append($("<option></option>").attr("value", 0).text('-Select-'));
                            $.each(response.d, function () {
                                $('.DDLSPLAttach').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                            });


                        },
                        failure: function (errMsg) {
                            $('#errorMessage').text(errMsg);
                        }
                    }).done(function (p) {

                        var idDetails = jQuery("#OparationBreak").getDataIDs();
                        for (var j = 0; j < idDetails.length; j++) {
                            var CurrRow = idDetails[j];
                            var Parts = $('#OparationBreak').jqGrid('getCell', CurrRow, 'Parts');
                            var Operation = $('#OparationBreak').jqGrid('getCell', CurrRow, 'Operation');
                            var MacType = $('#OparationBreak').jqGrid('getCell', CurrRow, 'MacType');
                            var SPLAttach = $('#OparationBreak').jqGrid('getCell', CurrRow, 'SPLAttach');

                            //Operation = "4 PCS PANEL ATTACH & NORMAL STITCH  ";

                            $("#DDLParts-" + CurrRow).val(Parts.toUpperCase().trim()).attr('selected', 'selected');
                            //$("#DDLOperation-" + CurrRow).val(Operation.trim()).find('option:selected');

                            $('#DDLOperation-' + CurrRow).jqxComboBox('val', Operation.trim());

                            $("#TxtOp-" + CurrRow).val(Operation == "0" ? "" : Operation);
                            $("#DDLMacType-" + CurrRow).val(MacType.toUpperCase().trim()).attr('selected', 'selected');
                            $("#DDLSPLAttach-" + CurrRow).val(SPLAttach.toUpperCase().trim()).attr('selected', 'selected');

                        }


                    }).done(function () {
                        if (ID != "" && typeof ID !== "undefined") {
                            SingleSelectDDL(ID)
                        }
                    }).done(function () { CalculationFooter(); });
            });
        });
    //  });

}

function BindData(CopyType) {

    var BuyerID = "0";
    var KeyNo = "0";
    var Style = "";
    var SampleStage = "0";
    var Size = "0";
    var ThreadType = "";

    if (CopyType == 0) {
        BuyerID = GetSelectedValue("DDLBuyer");
        KeyNo = GetSelectedValue("DDLKeyNo");
        Style = GetSelectedValue("DDLStyle");
        SampleStage = GetSelectedValue("DDLSampleStage");
        Size = GetSelectedValue("DDLSampleSize");
        ThreadType = GetSelectedValue("DDLThreadType");
    }
    else {
        BuyerID = GetSelectedValue("DDLCopyBuyer");
        KeyNo = GetSelectedValue("DDLCopyKeyNo");
        Style = GetSelectedValue("DivCopyStyle");
        SampleStage = GetSelectedValue("DDLCopySampleStage");
        Size = GetSelectedValue("DDLCopySize");
        ThreadType = GetSelectedValue("DDLCopyThreadType");
    }



    $('#GThreadCal').jqGrid('GridUnload');

    $("#GThreadCal").jqGrid({
        url: URL + "/Thread_Cal",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { BuyerID: BuyerID, StyleID: Style, KeyNumber: KeyNo, SampleStage: SampleStage, Size: Size, ThreadType: ThreadType, CopyType: CopyType },
        colNames: ['S.</Br>No.', 'Machine', 'Type', 'Thread Type', 'Colour', (ThreadType == "EMBROIDERY" ? 'STITCHES' : 'Seam<br/> Length')
            , 'Conversion factor', 'Thread used', ' Thread avg.<br/> in mtrs', 'Remark'
            , '', '', '', '', '', '', '', '','',''],
        colModel: [
            { name: 'Sno', index: 'Sno', align: 'Left', width: 30, },
            { name: 'DDLMachine', index: 'DDLMachine', align: 'Left', width: 110, formatter: DDLMacType },
            { name: 'DDLType', index: 'DDLType', align: 'Left', width: 100, formatter: DDLType },
            { name: 'DDLThreadType', index: 'DDLThreadType', align: 'Left', width: 350, formatter: DDLThreadType },
            { name: 'DDLColour', index: 'DDLColour', align: 'Left', width: 250, formatter: DDLColour },
            { name: 'SeamLength', index: 'SeamLength', align: 'right', width: 40, formatter: TextSeamLength },
            { name: 'Conversionfactor', index: 'Conversionfactor', align: 'right', width: 40, formatter: TextConversionfactor },
            { name: 'Threadused', index: 'Threadused', align: 'right', width: 60, formatter: TextThreadused },
            { name: 'ThreadAvg', index: 'ThreadAvg', align: 'right', width: 60, formatter: TextThreadAvg },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 90, formatter: TextBoxRemarks },

            { name: 'MacType', index: 'MacType', align: 'Left', hidden: true },
            { name: 'TType', index: 'TType', align: 'Left', hidden: true },
            { name: 'ThreadType', index: 'ThreadType', align: 'Left', hidden: true },
            { name: 'Colour', index: 'Colour', align: 'Left', hidden: true },
            { name: 'Style', index: 'Style', align: 'Left', hidden: true },
            { name: 'BomTag', index: 'BomTag', align: 'Left', hidden: true },
            { name: 'BTag', index: 'BTag', align: 'Left', hidden: true },
            { name: 'D_id', index: 'D_id', align: 'Left', hidden: true },
            { name: 'MarkDelete', index: 'MarkDelete', align: 'Left', hidden: true },
            { name: 'Delete', index: 'Delete', align: 'center', width: 20, formatter: Delete },
        ],
        pager: '#Pagging',
        height: 250,
        width: '100%',
        rowNum: 400,
        rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        footerrow: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            BindMachineType();
            BindAccType();
            BindColour();
            var SR_Type = [
                { DataID: "SHELL", DataValue: "SHELL" },
                { DataID: "LINING", DataValue: "LINING" },
                { DataID: "LABEL ATTACHMENT", DataValue: "LABEL ATTACHMENT" }
            ];
            $(".DDLType").igCombo({ dataSource: SR_Type, textKey: "DataValue", valueKey: "DataID", width: 100, height: 28, locale: { placeHolder: "" } });

            var ThreadType = GetSelectedValue("DDLThreadType");
            if (ThreadType == "EMBROIDERY")
                $("#GThreadCal").jqGrid('hideCol', ["Conversionfactor", "Threadused"]);
            else
                $("#GThreadCal").jqGrid('showCol', ["Conversionfactor", "Threadused"]);

            var idDetails = jQuery("#GThreadCal").getDataIDs();
            var BomTag = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var MacType = $('#GThreadCal').jqGrid('getCell', CurrRow, 'MacType');
                var Colour = $('#GThreadCal').jqGrid('getCell', CurrRow, 'Colour');
                var Type = $('#GThreadCal').jqGrid('getCell', CurrRow, 'TType');
                var ThreadType = $('#GThreadCal').jqGrid('getCell', CurrRow, 'ThreadType');
                var Style = $('#GThreadCal').jqGrid('getCell', CurrRow, 'Style');
                var BTag = $('#GThreadCal').jqGrid('getCell', CurrRow, 'BTag');
                BomTag = $('#GThreadCal').jqGrid('getCell', CurrRow, 'BomTag');
                $("#DDLMacType-" + CurrRow).igCombo('value', MacType);
                $("#DDLType-" + CurrRow).igCombo('value', Type);
                $("#DDLThreadType-" + CurrRow).igCombo('value', ThreadType);
                $("#DDLColour-" + CurrRow).igCombo('value', Colour);

                if (BTag > 0) {
                    $("#DDLThreadType-" + CurrRow).igCombo({ disabled: true, enabled: false });
                    $("#DDLMacType-" + CurrRow).igCombo({ disabled: true, enabled: false });
                    $("#DDLType-" + CurrRow).igCombo({ disabled: true, enabled: false });
                    $("#DDLColour-" + CurrRow).igCombo({ disabled: true, enabled: false });
                }

                if (Style != "" && CopyType == 0) {
                    $("#HSelectedStyle").val(Style);
                    var Are = Style.split(',');
                    $("#DDLForStyle").igCombo("value", Are);

                    //  $("#DDLForStyle").igCombo({ disabled: true, enabled: false });
                }
                // else
                //   $("#DDLForStyle").igCombo({ disabled: false, enabled: true });

            }
            if (BomTag > 0) {
                alert("BOM Already Tagged. Can't edit");
                $("#btnSave").hide();
            }
            else {
                $("#btnSave").show();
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

function Delete(cellvalue, options, rowObject) {
    var dis = "";
    if (rowObject.BTag == 0)
        return '<img src="/images/del.png" title="DELETE"  ' + dis + ' onclick="DeleteRow(this,' + options.rowId + ')" />';
    else
        return '';
}

function DeleteRow(thisEl, Id) {
    $("#HDelete").val(Id);
    DeletePoppup();
    $("#btnPerYES").hide();
    $("#btnYES").show();
}

///Ready Event
function DeletePoppup() {

    $("#DivDite").dialog({
        width: 200,
        height: 110,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

    $('#DivDite').dialog("option", "show", { effect: "explode", pieces: 20, duration: 600 }).dialog("open");
}


function BindMachineType() {
    $.ajax({
        type: "GET",
        url: URL + "/BindMacType",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            ComboBind(sou, ".DDLMacType", 110);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    })
}

function BindAccType() {

    var BuyerID = GetSelectedValue("DDLBuyer");
    var KeyNo = GetSelectedValue("DDLKeyNo");
    var Style = GetSelectedValue("DDLStyle");
    var SampleStage = "";
    var Size = "";

    var ThreadType = GetSelectedValue("DDLThreadType");

    $.ajax({
        type: "GET",
        url: URL + "/BindAccType",
        contentType: "application/json; charset=utf-8",
        data: {
            BuyerID: JSON.stringify(BuyerID), StyleID: JSON.stringify(Style), KeyNumber: JSON.stringify(KeyNo)
            , SampleStage: JSON.stringify(SampleStage), Size: JSON.stringify(Size), ThreadType: JSON.stringify(ThreadType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            ComboBindType(sou, ".DDLThreadType", 350);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}

function BindColour() {

    var BuyerID = GetSelectedValue("DDLBuyer");
    var KeyNo = GetSelectedValue("DDLKeyNo");
    var Style = GetSelectedValue("DDLStyle");
    var SampleStage = "";
    var Size = "";
    var ThreadType = GetSelectedValue("DDLThreadType");

    $.ajax({
        type: "GET",
        url: URL + "/BindColour",
        contentType: "application/json; charset=utf-8",
        data: {
            BuyerID: JSON.stringify(BuyerID), StyleID: JSON.stringify(Style), KeyNumber: JSON.stringify(KeyNo)
            , SampleStage: JSON.stringify(SampleStage), Size: JSON.stringify(Size), ThreadType: JSON.stringify(ThreadType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;
            ComboBindType(sou, ".DDLColour", 250);


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });





}

function DDLMacType(cellvalue, options, rowObject) {
    return '<div id="DDLMacType-' + options.rowId + '"  class="DDLMacType"></div>';
    //return '<label class="custom-select"><select id="DDLMacType-' + options.rowId + '" style="width: 80px;border: 1px solid Grey;" class="DDLMacType"></select></label>';
}

function DDLType(cellvalue, options, rowObject) {
    return '<div id="DDLType-' + options.rowId + '"  class="DDLType"></div>';
    //return '<div class="select-editable" style="width: 218px; border-radius: 3px;"><label class="custom-select"><select onchange="ChangeOparation(this,' + options.rowId + ')" id="DDLType-' + options.rowId + '" style="width: 117px;border: 1px solid Grey;" class="DDLOperation"><option value="SHELL">SHELL</option><option value="LINING">LINING</option> </select>  </label></div>'
}

function DDLThreadType(cellvalue, options, rowObject) {
    //return '<div class="select-editable" style="width: 218px; border-radius: 3px;"><label class="custom-select"><select onchange="ChangeOparation(this,' + options.rowId + ')" id="DDLOperation-' + options.rowId + '" style="width: 117px;border: 1px solid Grey;" class="DDLOperation"></select><input id="TxtOp-' + options.rowId + '" type="text" value="-Select-" onfocus="if(this.value.trim()=="-Select-") this.value=""" onblur="if(this.value.trim()=="") this.value="-Select-"" onclick="this.select();" onkeyup="SearchText(this,' + options.rowId + ')" /></label></div>'
    return '<div id="DDLThreadType-' + options.rowId + '" class="DDLThreadType" ></div'
}

function DDLColour(cellvalue, options, rowObject) {
    //return '<div class="select-editable" style="width: 218px; border-radius: 3px;"><label class="custom-select"><select onchange="ChangeOparation(this,' + options.rowId + ')" id="DDLOperation-' + options.rowId + '" style="width: 117px;border: 1px solid Grey;" class="DDLOperation"></select><input id="TxtOp-' + options.rowId + '" type="text" value="-Select-" onfocus="if(this.value.trim()=="-Select-") this.value=""" onblur="if(this.value.trim()=="") this.value="-Select-"" onclick="this.select();" onkeyup="SearchText(this,' + options.rowId + ')" /></label></div>'
    return '<div id="DDLColour-' + options.rowId + '"  class="DDLColour" ></div'
}

function CalC(RowID) {
    var SeamLength = $("#TextSeamLength-" + RowID).val();
    var Conversionfactor = $("#TextConversionfactor-" + RowID).val();

    if (SeamLength != "" && Conversionfactor != "") {
        var Threadused = parseFloat(SeamLength) * parseFloat(Conversionfactor);
        $("#TextThreadused-" + RowID).val(Threadused.toFixed(2));

        //var ThreadAvg = ((Threadused / 100) + (Threadused / 100 * 0.05));
        var ThreadAvg = (Threadused / 100);
        $("#TextThreadAvg-" + RowID).val(ThreadAvg.toFixed(2));
    }
}

function TextSeamLength(cellvalue, options, rowObject) {
    var dis = "";
    if (rowObject.BTag > 0)
        dis = "disabled";

    return '<input type="text" id="TextSeamLength-' + options.rowId + '" ' + dis+' value="' + cellvalue
        + '" onkeypress="return restrictInput(this, event, integerOnly);" onchange="CalC(' + options.rowId + ')" onBlur="CalC(' + options.rowId + ')" maxlength="10" style="width: 35px;border: 1px solid Grey;text-align:right" />';
}

function TextConversionfactor(cellvalue, options, rowObject) {
    var dis = "";
    if (rowObject.BTag > 0)
        dis = "disabled";

    return '<input type="text" id="TextConversionfactor-' + options.rowId + '" ' + dis +' value="' + cellvalue
        + '" onkeypress="return restrictInput(this, event, integerOnly);" onchange="CalC(' + options.rowId + ')" onBlur="CalC(' + options.rowId + ')" m maxlength="10" style="width: 35px;border: 1px solid Grey;text-align:right" />';
}

function TextThreadused(cellvalue, options, rowObject) {
    var dis = "";
    if (rowObject.BTag > 0)
        dis = "disabled";

    return '<input type="text" id="TextThreadused-' + options.rowId + '" ' + dis +' value="' + cellvalue
        + '" onkeypress="return restrictInput(this, event, integerOnly);" disabled maxlength="10" style="width: 50px;border: 1px solid Grey;text-align:right" />';
}

function TextThreadAvg(cellvalue, options, rowObject) {
    var dis = "";
    if (rowObject.BTag > 0)
        dis = "disabled";

    var ThreadType = GetSelectedValue("DDLThreadType");
    var css = "";
    if (ThreadType != "EMBROIDERY")
        css = "disabled";
    return '<input type="text" id="TextThreadAvg-' + options.rowId + '" ' + dis +' value="' + cellvalue
        + '" onkeypress="return restrictInput(this, event, integerOnly);" ' + css + '  maxlength="10" style="width: 50px;border: 1px solid Grey;text-align:right" />';
}

function TextBoxRemarks(cellvalue, options, rowObject) {

    return '<input type="text" id="TextBoxRemarks-' + options.rowId + '" value="' + cellvalue + '" style="width: 84px;border: 1px solid Grey;;text-align:left" />';
}


function ChangeDDLMacType(thisVal, ID) {
    $("#DDLMacType-" + ID).css('border', '1px solid Grey')

    if ($("#DDLMacType-" + (parseFloat(ID) + 1)).find("option:selected").val() == "0") {
        $("#DDLMacType-" + (parseFloat(ID) + 1)).val($("#DDLMacType-" + ID).find("option:selected").val());
    }

}
function TextBoxSPLAttach_Code(cellvalue, options, rowObject) {
    return '<input type="text" id="TextBoxSPLAttach_Code-' + options.rowId + '" value="' + cellvalue + '" maxlength="5" onkeypress="return restrictInput(this, event, integerOnly);" style="width: 50px;border: 1px solid Grey;text-align:right" />';
}
function DDLSPLAttach(cellvalue, options, rowObject) {
    return '<label class="custom-select"><select id="DDLSPLAttach-' + options.rowId + '" onchange="ChangeDDLSPLAttach(this,' + options.rowId + ')" style="width: 86px;border: 1px solid Grey;" class="DDLSPLAttach"></select></label>';
}
function ChangeDDLSPLAttach(thisVal, ID) {
    $("#DDLSPLAttach-" + ID).css('border', '1px solid Grey')
}

////////

function CreateDuplicatteCopy() {

    var GridJdata = new Array();
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        GridJdata[Arrindex] = {
            "Sno": parseFloat(Arrindex) + parseFloat(1)
            , "SMV": $("#TextBoxSMV-" + CurrRow).val()
            , "Req_Machine": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine')
            , "Act_Machine": $("#TextAct_Machine-" + CurrRow).val()
            , "Manual_SMV": $("#TextBoxManual_SMV-" + CurrRow).val()
            , "Req_Man": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man')
            , "Act_Man": $("#TextBoxAct_Man-" + CurrRow).val()
            , "Pot_Cap": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Pot_Cap')
            , "SPLAttach_Code": $("#TextBoxSPLAttach_Code-" + CurrRow).val()
            , "Remarks": $("#TextBoxRemarks-" + CurrRow).val()
            , "Parts": $("#DDLParts-" + CurrRow).find('option:selected').val()
            , "Operation": $("#DDLOperation-" + CurrRow).jqxComboBox('val') //.find('option:selected').val()
            , "MacType": $("#DDLMacType-" + CurrRow).find('option:selected').val()
            , "SPLAttach": $("#DDLSPLAttach-" + CurrRow).find('option:selected').val()
            , "GroupSno": $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno')
        }

        Arrindex += 1;

    }

    return GridJdata;
}
//// Create new Row
function Create(cellvalue, options, rowObject) {
    return '<img src="/images/Crt.png" title="CREATE" Class="imgCreate" onclick="CopyNewRow(' + options.rowId + ',this)" />';
}

function CopyNewRow(ID, thisEl) {
    $(".imgCreate").hide();

    var CopyFlag = $('#HCopyFlag').val();
    var mydata = CreateDuplicate(ID);
    $("#OparationBreak").jqGrid("clearGridData");
    for (var i = 1; i <= mydata.length; i++) {
        jQuery("#OparationBreak").jqGrid('addRowData', i, mydata[i - 1]);
    }
    BindDDlEdit(ID, CopyFlag);
    // BindDDlEdit(ID, CopyFlag);
    CalculationMCSMV("", ID);

    $(".imgCreate").show();
    //var Type = $("#HType").val();
    //if (Type == "0") {
    //    BindDDlEdit(ID);
    //    CalculationMCSMV("", ID)
    //} else {
    //    BindDDlAdd(ID)
    //    CalculationMCSMV("", ID)
    //}
}
function CreateDuplicate(row) {

    var GridJdata = new Array();
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        GridJdata[Arrindex] = {

            "Sno": parseFloat(Arrindex) + parseFloat(1)
            , "SMV": $("#TextBoxSMV-" + CurrRow).val()
            , "Req_Machine": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine')
            , "Act_Machine": $("#TextAct_Machine-" + CurrRow).val()
            , "Manual_SMV": $("#TextBoxManual_SMV-" + CurrRow).val()
            , "Req_Man": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man')
            , "Act_Man": $("#TextBoxAct_Man-" + CurrRow).val()
            , "Pot_Cap": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Pot_Cap')
            , "SPLAttach_Code": $("#TextBoxSPLAttach_Code-" + CurrRow).val()
            , "Remarks": $("#TextBoxRemarks-" + CurrRow).val()
            , "Parts": $("#DDLParts-" + CurrRow).find('option:selected').val()
            , "Operation": $("#DDLOperation-" + CurrRow).jqxComboBox('val') //.find('option:selected').val()
            , "MacType": $("#DDLMacType-" + CurrRow).find('option:selected').val()
            , "SPLAttach": $("#DDLSPLAttach-" + CurrRow).find('option:selected').val()
            , "GroupSno": $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno')

        }

        if (row == CurrRow && RCount == 0) {
            j -= 1;
            RCount = 1;
        }

        Arrindex += 1;

    }
    return GridJdata;
}

/// Up and Down
function Down(cellvalue, options, rowObject) {
    var RowID = parseInt(options.rowId)
    return '<img src="/images/dwn.png" title="DOWN" onclick="ClickDown(' + RowID + ')" />';
}

function Up(cellvalue, options, rowObject) {
    var RowID = parseInt(options.rowId - 1)
    return '<img src="/images/upp.png" title="UP" onclick="ClickUp(' + RowID + ')" />';
}
function ClickDown(ID) {

    var mydata = CreateDuplicateUP(ID);
    if (mydata.length == ID) {
        alert('This is last row so can not move to Down too more.. !');
        return;
    }

    //$("#OparationBreak").jqGrid("clearGridData");
    //for (var i = 1; i <= mydata.length; i++) {
    //    jQuery("#OparationBreak").jqGrid('addRowData', i, mydata[i - 1]);
    //}
    //BindDDlEdit("");

    var CurrRow = ID;
    var SMV = $("#TextBoxSMV-" + (CurrRow + 1)).val()
    var Req_Machine = $('#OparationBreak').jqGrid('getCell', (CurrRow + 1), 'Req_Machine');
    var Act_Machine = $("#TextAct_Machine-" + (CurrRow + 1)).val();
    var Manual_SMV = $("#TextBoxManual_SMV-" + (CurrRow + 1)).val();
    var Req_Man = $('#OparationBreak').jqGrid('getCell', (CurrRow + 1), 'Req_Man');
    var Act_Man = $("#TextBoxAct_Man-" + (CurrRow + 1)).val();
    var Pot_Cap = $('#OparationBreak').jqGrid('getCell', (CurrRow + 1), 'Pot_Cap');
    var SPLAttach_Code = $("#TextBoxSPLAttach_Code-" + (CurrRow + 1)).val();
    var Remarks = $("#TextBoxRemarks-" + (CurrRow + 1)).val();
    var Parts = $("#DDLParts-" + (CurrRow + 1)).find('option:selected').val();

    var Operation = $("#DDLOperation-" + (CurrRow + 1)).jqxComboBox('val'); //.find('option:selected').val();

    var MacType = $("#DDLMacType-" + (CurrRow + 1)).find('option:selected').val();
    var SPLAttach = $("#DDLSPLAttach-" + (CurrRow + 1)).find('option:selected').val();
    var GroupSno = $('#OparationBreak').jqGrid('getCell', (CurrRow + 1), 'GroupSno');
    var OP = $('#TxtOp-' + (CurrRow + 1)).val();

    $("#TextBoxSMV-" + (CurrRow + 1)).val($("#TextBoxSMV-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow + 1), 'Req_Machine', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine'));
    $("#TextAct_Machine-" + (CurrRow + 1)).val($("#TextAct_Machine-" + CurrRow).val());
    $("#TextBoxManual_SMV-" + (CurrRow + 1)).val($("#TextBoxManual_SMV-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow + 1), 'Req_Man', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man'));
    $("#TextBoxAct_Man-" + (CurrRow + 1)).val($("#TextBoxAct_Man-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow + 1), 'Pot_Cap', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Pot_Cap'));
    $("#TextBoxSPLAttach_Code-" + (CurrRow + 1)).val($("#TextBoxSPLAttach_Code-" + CurrRow).val());
    $("#TextBoxRemarks-" + (CurrRow + 1)).val($("#TextBoxRemarks-" + CurrRow).val());
    $("#TxtOp-" + (CurrRow + 1)).val($("#TxtOp-" + CurrRow).val());
    $("#DDLParts-" + (CurrRow + 1)).val($("#DDLParts-" + CurrRow).find('option:selected').val()).find('option:selected');

    $("#DDLOperation-" + (CurrRow + 1)).jqxComboBox('val', $("#DDLOperation-" + CurrRow).jqxComboBox('val'));
    //$("#DDLOperation-" + (CurrRow + 1)).val($("#DDLOperation-" + CurrRow).find('option:selected').val()).find('option:selected');


    $("#DDLMacType-" + (CurrRow + 1)).val($("#DDLMacType-" + CurrRow).find('option:selected').val()).find('option:selected');
    $("#DDLSPLAttach-" + (CurrRow + 1)).val($("#DDLSPLAttach-" + CurrRow).find('option:selected').val()).find('option:selected');
    $('#OparationBreak').jqGrid('setCell', (CurrRow + 1), 'GroupSno', $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno'));

    $("#TextBoxSMV-" + CurrRow).val(SMV);
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'Req_Machine', Req_Machine);
    $("#TextAct_Machine-" + CurrRow).val(Act_Machine);
    $("#TextBoxManual_SMV-" + CurrRow).val(Manual_SMV);
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'Req_Man', Req_Man);
    $("#TextBoxAct_Man-" + CurrRow).val(Act_Man);
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'Pot_Cap', Pot_Cap);
    $("#TextBoxSPLAttach_Code-" + CurrRow).val(SPLAttach_Code);
    $("#TextBoxRemarks-" + CurrRow).val(Remarks);
    $("#DDLParts-" + CurrRow).val(Parts).find('option:selected');

    //$("#DDLOperation-" + CurrRow).val(Operation).find('option:selected');
    $("#DDLOperation-" + CurrRow).jqxComboBox('val', Operation);

    $("#DDLMacType-" + CurrRow).val(MacType).find('option:selected');
    $("#DDLSPLAttach-" + CurrRow).val(SPLAttach).find('option:selected');
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'GroupSno', GroupSno);
    $("#TxtOp-" + CurrRow).val(OP);



}
function ClickUp(ID) {

    // var mydata = CreateDuplicateUP(ID);
    if (ID == 0) {
        alert('This is First row so can not Move too up... !');
        return;
    }
    var CurrRow = ID + 1;
    var SMV = $("#TextBoxSMV-" + (CurrRow - 1)).val()
    var Req_Machine = $('#OparationBreak').jqGrid('getCell', (CurrRow - 1), 'Req_Machine');
    var Act_Machine = $("#TextAct_Machine-" + (CurrRow - 1)).val();
    var Manual_SMV = $("#TextBoxManual_SMV-" + (CurrRow - 1)).val();
    var Req_Man = $('#OparationBreak').jqGrid('getCell', (CurrRow - 1), 'Req_Man');
    var Act_Man = $("#TextBoxAct_Man-" + (CurrRow - 1)).val();
    var Pot_Cap = $('#OparationBreak').jqGrid('getCell', (CurrRow - 1), 'Pot_Cap');
    var SPLAttach_Code = $("#TextBoxSPLAttach_Code-" + (CurrRow - 1)).val();
    var Remarks = $("#TextBoxRemarks-" + (CurrRow - 1)).val();
    var Parts = $("#DDLParts-" + (CurrRow - 1)).find('option:selected').val();
    var Operation = $("#DDLOperation-" + (CurrRow - 1)).jqxComboBox('val'); //.find('option:selected').val();
    var MacType = $("#DDLMacType-" + (CurrRow - 1)).find('option:selected').val();
    var SPLAttach = $("#DDLSPLAttach-" + (CurrRow - 1)).find('option:selected').val();
    var GroupSno = $('#OparationBreak').jqGrid('getCell', (CurrRow - 1), 'GroupSno');
    var OP = $('#TxtOp-' + (CurrRow - 1)).val();

    $("#TextBoxSMV-" + (CurrRow - 1)).val($("#TextBoxSMV-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow - 1), 'Req_Machine', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine'));
    $("#TextAct_Machine-" + (CurrRow - 1)).val($("#TextAct_Machine-" + CurrRow).val());
    $("#TextBoxManual_SMV-" + (CurrRow - 1)).val($("#TextBoxManual_SMV-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow - 1), 'Req_Man', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man'));
    $("#TextBoxAct_Man-" + (CurrRow - 1)).val($("#TextBoxAct_Man-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow - 1), 'Pot_Cap', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Pot_Cap'));
    $("#TextBoxSPLAttach_Code-" + (CurrRow - 1)).val($("#TextBoxSPLAttach_Code-" + CurrRow).val());
    $("#TextBoxRemarks-" + (CurrRow - 1)).val($("#TextBoxRemarks-" + CurrRow).val());
    $("#TxtOp-" + (CurrRow - 1)).val($("#TxtOp-" + CurrRow).val());
    $("#DDLParts-" + (CurrRow - 1)).val($("#DDLParts-" + CurrRow).find('option:selected').val()).find('option:selected');

    //    $("#DDLOperation-" + (CurrRow - 1)).val($("#DDLOperation-" + CurrRow).find('option:selected').val()).find('option:selected');

    $("#DDLOperation-" + (CurrRow - 1)).jqxComboBox('val', $("#DDLOperation-" + CurrRow).jqxComboBox('val'));

    $("#DDLMacType-" + (CurrRow - 1)).val($("#DDLMacType-" + CurrRow).find('option:selected').val()).find('option:selected');
    $("#DDLSPLAttach-" + (CurrRow - 1)).val($("#DDLSPLAttach-" + CurrRow).find('option:selected').val()).find('option:selected');
    $('#OparationBreak').jqGrid('setCell', (CurrRow - 1), 'GroupSno', $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno'));


    $("#TextBoxSMV-" + CurrRow).val(SMV);
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'Req_Machine', Req_Machine);
    $("#TextAct_Machine-" + CurrRow).val(Act_Machine);
    $("#TextBoxManual_SMV-" + CurrRow).val(Manual_SMV);
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'Req_Man', Req_Man);
    $("#TextBoxAct_Man-" + CurrRow).val(Act_Man);
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'Pot_Cap', Pot_Cap);
    $("#TextBoxSPLAttach_Code-" + CurrRow).val(SPLAttach_Code);
    $("#TextBoxRemarks-" + CurrRow).val(Remarks);
    $("#DDLParts-" + CurrRow).val(Parts).find('option:selected');
    //$("#DDLOperation-" + CurrRow).val(Operation).find('option:selected');

    $('#DDLOperation-' + CurrRow).jqxComboBox('val', Operation);

    $("#DDLMacType-" + CurrRow).val(MacType).find('option:selected');
    $("#DDLSPLAttach-" + CurrRow).val(SPLAttach).find('option:selected');
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'GroupSno', GroupSno);
    $("#TxtOp-" + CurrRow).val(OP);


    //$("#OparationBreak").jqGrid("clearGridData");
    //for (var i = 1; i <= mydata.length; i++) {
    //    jQuery("#OparationBreak").jqGrid('addRowData', i, mydata[i - 1]);
    //}
    //BindDDlEdit("");
}
function CreateDuplicateUP(row) {
    var GridJdata = new Array();
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    var Arrindex = 0;
    var RCount = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var Sno = $('#OparationBreak').jqGrid('getCell', CurrRow, 'Sno')
        if (row == Sno)
            CurrRow = row + 1;
        if ((row + 1) == Sno)
            CurrRow = row;

        GridJdata[Arrindex] = {
            "Sno": parseFloat(Arrindex) + parseFloat(1)
            , "SMV": $("#TextBoxSMV-" + CurrRow).val()
            , "Req_Machine": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine')
            , "Act_Machine": $("#TextAct_Machine-" + CurrRow).val()
            , "Manual_SMV": $("#TextBoxManual_SMV-" + CurrRow).val()
            , "Req_Man": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man')
            , "Act_Man": $("#TextBoxAct_Man-" + CurrRow).val()
            , "Pot_Cap": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Pot_Cap')
            , "SPLAttach_Code": $("#TextBoxSPLAttach_Code-" + CurrRow).val()
            , "Remarks": $("#TextBoxRemarks-" + CurrRow).val()
            , "Parts": $("#DDLParts-" + CurrRow).find('option:selected').val()
            , "Operation": $("#DDLOperation-" + CurrRow).jqxComboBox('val') //.find('option:selected').val()
            , "MacType": $("#DDLMacType-" + CurrRow).find('option:selected').val()
            , "SPLAttach": $("#DDLSPLAttach-" + CurrRow).find('option:selected').val()
            , "GroupSno": $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno')
        }

        Arrindex += 1;

    }

    return GridJdata;
}
//// Sesssion Function
function CheckSession() {

    return $.ajax(
        {
            type: "GET",
            url: URL + "/Session_Expired",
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
// Searching Functionw
function SearchText(thisva, ID) {
    var Search = $("#TxtOp-" + ID).val();
    ExpandDropdown("#DDLOperation-" + ID + "", "#TxtOp-" + ID + "")
    Bindoperation(Search, ID);
}
/// Claclulation Part
function CalculationFooter() {
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    var SMVSum = 0; Req_Machine = 0; Act_Machine = 0; Manual_SMV = 0; Req_Man = 0; Act_Man = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        SMVSum += parseFloat($("#TextBoxSMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxSMV-" + CurrRow).val())
        Req_Machine += parseFloat($('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine') == "" ? "0" : $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine'))
        Act_Machine += parseFloat($("#TextAct_Machine-" + CurrRow).val() == "" ? "0" : $("#TextAct_Machine-" + CurrRow).val())
        Manual_SMV += parseFloat($("#TextBoxManual_SMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxManual_SMV-" + CurrRow).val())
        Req_Man += parseFloat($('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man') == "" ? "0" : $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man'))
        Act_Man += parseFloat($("#TextBoxAct_Man-" + CurrRow).val() == "" ? "0" : $("#TextBoxAct_Man-" + CurrRow).val())

    }
    jQuery("#OparationBreak").jqGrid("footerData", "set", {
        SMV: "" + SMVSum.toFixed(2) + "", Req_Machine: "" + Req_Machine.toFixed(2) + "", Act_Machine: "" + Act_Machine.toFixed(2) + ""
        , Manual_SMV: "" + Manual_SMV.toFixed(2) + "", Req_Man: "" + Req_Man.toFixed(2) + "", Act_Man: "" + Act_Man.toFixed(2) + ""
    });
    $("#txtNOHelper").val(Act_Man.toFixed(0));
    $("#txtsmv").val(SMVSum.toFixed(2));
    $("#TextBoxSMV-").attr('disabled', 'disabled')
    $("#TextAct_Machine-").attr('disabled', 'disabled')
    $("#TextBoxManual_SMV-").attr('disabled', 'disabled')
    $("#TextBoxSMV-").attr('disabled', 'disabled')
    $("#TextBoxAct_Man-").attr('disabled', 'disabled')
}
function CalMC_SMV(thival, Roid) {
    DailyTargetCal();
    CalculationMCSMV(thival, Roid)
    calculationPotCap(Roid)

}
function CalculationMCSMV(thival, Roid) {
    var MCSMV = 0; ManualSMV = 0
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        MCSMV += parseFloat($("#TextBoxSMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxSMV-" + CurrRow).val());
        ManualSMV += parseFloat($("#TextBoxManual_SMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxManual_SMV-" + CurrRow).val());
    }

    $("#TextBoxSMV-").val(MCSMV.toFixed(2));
    $("#txtsmv").val(MCSMV.toFixed(2));
    $("#TextBoxManual_SMV-").val(ManualSMV.toFixed(2));
    PlanningReqmachineCal(Roid)
    DailyTargetCal();
    Effiance()
    CalPerMinCost();
}
function DailyTargetCal() {


    var NoOfMC = $("#txtNoOfMC").val() == "" ? "0" : $("#txtNoOfMC").val();
    var PlannedMinutes = $("#txtPlannedMinutes").val() == "" ? "0" : $("#txtPlannedMinutes").val()
    var SMV = $("#txtsmv").val() == "" ? "0" : $("#txtsmv").val()
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val()
    var DailyTraget = ((parseFloat(NoOfMC) * parseFloat(PlannedMinutes) * parseFloat(Eff)) / 100) / parseFloat(SMV)
    if (isNaN(DailyTraget)) {
        DailyTraget = 0;
    }
    $("#txtDailyTarget").val(DailyTraget.toFixed(0));




}
function PlanningReqmachineCal(Roid) {
    var DailyTarget = $("#txtDailyTarget").val() == "" ? "0" : $("#txtDailyTarget").val()
    var PlannedMinutes = $("#txtPlannedMinutes").val() == "" ? "0" : $("#txtPlannedMinutes").val()
    var GSMV = $("#TextBoxSMV-" + Roid).val() == "" ? "0" : $("#TextBoxSMV-" + Roid).val();
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val()
    var Req_Machine = ((parseFloat(DailyTarget) / (parseFloat(PlannedMinutes) / parseFloat(GSMV))) / parseFloat(Eff)) * 100;
    if (isNaN(Req_Machine)) {
        Req_Machine = 0;
    }
    //$("#OparationBreak").jqGrid("setCell", Roid, "Req_Machine", Req_Machine.toFixed(2));
    //$("#TextAct_Machine-" + Roid).val(RoundMenthod(Req_Machine)); By Pawan Sir

    $("#OparationBreak").jqGrid("setCell", Roid, "Req_Machine", $("#TextAct_Machine-" + Roid).val());
}

function Effiance() {
    var DailyTarget = $("#txtDailyTarget").val() == "" ? "0" : $("#txtDailyTarget").val()
    var PlannedMinutes = $("#txtPlannedMinutes").val() == "" ? "0" : $("#txtPlannedMinutes").val()
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val()
    var calCal = 0;
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var GSMV = $("#TextBoxSMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxSMV-" + CurrRow).val();
        var Req_Machine = 0;
        Req_Machine = ((parseFloat(DailyTarget) / (parseFloat(PlannedMinutes) / parseFloat(GSMV))) / parseFloat(Eff)) * 100;
        if (isNaN(Req_Machine) || Eff == "" || Eff == "0") {
            Req_Machine = 0;
        }
        // $("#OparationBreak").jqGrid("setCell", CurrRow, "Req_Machine", Req_Machine.toFixed(2));
        //  $("#TextAct_Machine-" + CurrRow).val(RoundMenthod(Req_Machine)); by pawan sir

        $("#OparationBreak").jqGrid("setCell", CurrRow, "Req_Machine", $("#TextAct_Machine-" + CurrRow).val());

        //Sanjay
        // ManualSmvCal('', CurrRow);
    }

    var NOofhrs = $("#txtNOofhrs").val() == "" ? "0" : $("#txtNOofhrs").val()
    var TargetHR = parseFloat(DailyTarget) / parseFloat(NOofhrs);
    if (isNaN(TargetHR)) {
        TargetHR = 0;
    }
    $("#txtTargethr").val(TargetHR.toFixed(0));
    calculationPotCapAll();
    CalculationFooter();
}
function GridAct_Machine(thival) {
    var calCal = 0;
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        calCal += parseFloat($("#TextAct_Machine-" + CurrRow).val() == "" ? "0" : $("#TextAct_Machine-" + CurrRow).val());
    }
    //  $("#TextAct_Machine-").val(calCal.toFixed(2));
}
function Manual_Smv(thival, rowId) {
    var calCal = 0;
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        calCal += parseFloat($("#TextBoxManual_SMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxManual_SMV-" + CurrRow).val());
    }
    $("#TextBoxManual_SMV-").val(calCal.toFixed(2));
    ManualSmvCal(thival, rowId)
    CalculationFooter()
}
function ManualSmvCal(thival, Roid) {
    var DailyTarget = $("#txtDailyTarget").val() == "" ? "0" : $("#txtDailyTarget").val()
    var PlannedMinutes = $("#txtPlannedMinutes").val() == "" ? "0" : $("#txtPlannedMinutes").val()
    var GSMV = $("#TextBoxManual_SMV-" + Roid).val() == "" ? "0" : $("#TextBoxManual_SMV-" + Roid).val();
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val()
    // var Reqmac = (((parseFloat(DailyTarget) / (parseFloat(PlannedMinutes) / parseFloat(GSMV))) / parseFloat(Eff)) * 100);
    var Reqmac = (((parseFloat(DailyTarget) / (parseFloat(PlannedMinutes) / parseFloat(GSMV))) / parseFloat(Eff)) * 100);
    if (isNaN(Reqmac)) {
        Reqmac = 0;
    }
    //  $("#OparationBreak").jqGrid("setCell", Roid, "Req_Man", Reqmac.toFixed(2));
    //    $("#TextBoxAct_Man-" + Roid).val(RoundMenthod(Reqmac))
    $("#OparationBreak").jqGrid("setCell", Roid, "Req_Man", Reqmac.toFixed(2));
    calculationPotCap(Roid)

}
function RoundMenthod(ActVal) {

    var Act_Machine = 0;
    if (ActVal == 0) {
        ActVal = ''
    } else if (ActVal <= 0.5) {
        ActVal = 0.5;
    } else if (ActVal > 0.5 && ActVal <= 1) {
        ActVal = 1;
    } else if (ActVal > 1 && ActVal <= 1.5) {
        ActVal = 1.5;
    } else if (ActVal > 1.5 && ActVal <= 2) {
        ActVal = 2;
    } else if (ActVal > 2) {
        ActVal = ActVal.toFixed(0);
    }
    return ActVal;

}
function Actman(thival) {

    var calCal = 0;
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        calCal += parseFloat($("#TextBoxAct_Man-" + CurrRow).val() == "" ? "0" : $("#TextBoxAct_Man-" + CurrRow).val());
    }
    //$("#TextBoxAct_Man-").val(calCal.toFixed(2));
}
function PlanningMinutes() {
    var thisval = $("#txtNOofhrs").val() == "" ? "0" : $("#txtNOofhrs").val();
    var PlanningMinuts = (parseFloat(thisval) * 60)
    $("#txtPlannedMinutes").val(PlanningMinuts)

}
function calculationPotCap(Roid) {
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val()
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    // //for (var j = 0; j < idDetails.length; j++) {
    var CurrRow = Roid;
    var MCSMV = $("#TextBoxSMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxSMV-" + CurrRow).val();
    var Manual_SMV = $("#TextBoxManual_SMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxManual_SMV-" + CurrRow).val();
    //var PotCapval = (parseFloat(Eff) / 100) * ((60 / (parseFloat(MCSMV) + parseFloat(Manual_SMV));
    var PotCapval = ((parseFloat(Eff) / 100) * (60 / (parseFloat(MCSMV) + parseFloat(Manual_SMV))));
    if (isNaN(PotCapval) || (MCSMV == "" && Manual_SMV == "") || (Manual_SMV == "0" && MCSMV == "0")) {
        PotCapval = 0;
    }
    var PotCap = PotCapval.toFixed(0);
    $("#OparationBreak").jqGrid("setCell", CurrRow, "Pot_Cap", PotCap);
    // }
}
function calculationPotCapAll() {
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val()
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var MCSMV = $("#TextBoxSMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxSMV-" + CurrRow).val();
        var Manual_SMV = $("#TextBoxManual_SMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxManual_SMV-" + CurrRow).val();
        var PotCapval = ((parseFloat(Eff) / 100) * (60 / (parseFloat(MCSMV) + parseFloat(Manual_SMV))));
        if (isNaN(PotCapval) || (MCSMV == "" && Manual_SMV == "") || (Manual_SMV == "0" && MCSMV == "0")) {
            PotCapval = 0;
        }
        var PotCap = PotCapval.toFixed(0);
        $("#OparationBreak").jqGrid("setCell", CurrRow, "Pot_Cap", PotCap);
    }

}
function CalPerMinCost() {
    var PerMinCost = $("#txtPerMinCost").val() == "" ? "0" : $("#txtPerMinCost").val();
    var TargetEff = $("#txtTargetEff").val() == "" ? "0" : $("#txtTargetEff").val()
    var Smv = $("#txtsmv").val() == "" ? "0" : $("#txtsmv").val()
    var FinalVal = (((parseFloat(PerMinCost) / parseFloat(TargetEff)) * 100) * parseFloat(Smv))
    if (isNaN(FinalVal)) {
        FinalVal = 0;
    }
    $("#txtTargetCost").val(FinalVal.toFixed(2));
}

// ValiVation
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    // if (character == ".") { this.blur(); return false; }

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

function FieldDisableandEnable() {
    $("#DDLBuyer").attr('disabled', false);
    $("#DDLStyle").attr('disabled', false);
    $("#DDLOBStage").attr('disabled', false);
    $("#DDLSampleSize").attr('disabled', false);
}

function HtmlEmpty() {

}

//// Save And Edit Process
function SaveMasterTaLine(type) {

    var UserName = $("#HUName").val()
    var TASrno = 0;
    if (type == "2") {
        TASrno = $("#HTASrno").val()
    } else {
        TASrno = $("#HTASrno").val() == "" ? "0" : $("#HTASrno").val();
    }

    var Compcode = $("#HCompcode").val();

    //var BuyerID = GetSelectedValue("DDLBuyer");
    //var KeyNo = GetSelectedValue("DDLKeyNo");
    //var Style = GetSelectedValue("DDLStyle");
    //var SampleStage = GetSelectedValue("DDLSampleStage");
    //var Size = GetSelectedValue("DDLSampleSize");

    var ThreadCal_Cl = GetGridData();

    var Style = GetSelectedItemfromDropDown("DDLForStyle")

    if (Style == "") {
        alert("Select Style");
        return;
    }

    if (ThreadCal_Cl.length == "0") {
        alert("Record Not Found");
        return;
    }

    $.ajax({
        type: 'POST',
        url: URL + "/ThreadCalSave",
        data: "{ThreadCal_Cl:" + JSON.stringify(ThreadCal_Cl) + ",UserName:" + JSON.stringify(UserName) + ",Compcode:" + JSON.stringify(Compcode) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret == "88") {
                alert("Duplicate Records!")
                $("#btnSave").show();
            } else {
                if (ret != "0") {
                    alert("Record Saved Successfully !")
                    $("#btnSave").hide();

                    var KeyNumber = GetSelectedValue("DDLKeyNo");
                    var SampleStage = GetSelectedValue("DDLSampleStage");
                    var SampleSize = GetSelectedValue("DDLSampleSize");
                    var ThreadType = GetSelectedValue("DDLThreadType");

                    var url = "Report.aspx?BuyerID=" + BuyreID + "&StyleID=" + DDLStyle + "&KeyNumber=" + KeyNumber + "&SampleStage=" + SampleStage + "&Size=" + SampleSize + "&ThreadType=" + ThreadType;
                    window.open(url, 'popup_window322ippedDetai', 'width=710,height=500,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');


                    window.location.reload();
                    return;
                } else {
                    //$("#btnSave").show();
                    alert("Error...")
                }
            }
        }
    });
}
function GetGridData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#GThreadCal").getDataIDs();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;

        var MacType = GetSelectedValue("DDLMacType-" + CurrRow);
        var Colour = GetSelectedValue("DDLColour-" + CurrRow);
        var Type = GetSelectedValue("DDLType-" + CurrRow);
        var ThreadType = GetSelectedValue("DDLThreadType-" + CurrRow);
        var D_id =  $('#GThreadCal').jqGrid('getCell', CurrRow, 'D_id')
        if ((MacType != "" && MacType != "0") || (Colour != "" && Colour != "0") || (Type != "" && Type != "0") || (ThreadType != "" && ThreadType != "0")|| (D_id != "" && D_id != "0")) {

            GridJdata[Arrindex] = {
                "Srno": $('#GThreadCal').jqGrid('getCell', CurrRow, 'Sno')
                , "BuyerID": GetSelectedValue("DDLBuyer")
                , "StyleId": GetSelectedItemfromDropDown("DDLForStyle")
                , "KeyNumber": GetSelectedValue("DDLKeyNo")
                , "SampleStage": GetSelectedValue("DDLSampleStage")
                , "SampleSize": GetSelectedValue("DDLSampleSize")
                , "TType": GetSelectedValue("DDLThreadType")
                , "Machine": GetSelectedValue("DDLMacType-" + CurrRow)
                , "Type": GetSelectedValue("DDLType-" + CurrRow)
                , "ThreadType": GetSelectedValueType("DDLThreadType-" + CurrRow)
                , "Colour": GetSelectedValueType("DDLColour-" + CurrRow)
                , "SeamLength": ($("#TextSeamLength-" + CurrRow).val() == "" ? "0" : $("#TextSeamLength-" + CurrRow).val())
                , "Conversion": ($("#TextConversionfactor-" + CurrRow).val() == "" ? "0" : $("#TextConversionfactor-" + CurrRow).val())
                , "ThreadUsed": ($("#TextThreadused-" + CurrRow).val() == "" ? "0" : $("#TextThreadused-" + CurrRow).val())
                , "ThreadAvg": ($("#TextThreadAvg-" + CurrRow).val() == "" ? "0" : $("#TextThreadAvg-" + CurrRow).val())
                , "Remark": ($("#TextBoxRemarks-" + CurrRow).val() == "" ? "" : $("#TextBoxRemarks-" + CurrRow).val())
                , "MarkDelete": $('#GThreadCal').jqGrid('getCell', CurrRow, 'MarkDelete')
                , "D_id": $('#GThreadCal').jqGrid('getCell', CurrRow, 'D_id')
            }
            Arrindex += 1;

        }
    }
    return GridJdata;
}


function DeleteMasterAnddetails() {


    var TASrno = $("#HTASrno").val()
    var compcode = $("#HCompcode").val()
    $.ajax({
        type: 'POST',
        url: URL + "/DeleteMasterAnddetails",
        data: "{TASrno:" + JSON.stringify(TASrno) + ",compcode:" + JSON.stringify(compcode) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d
            if (ret != "0") {
                alert("Record Deleted Successfully!")
                $('#DivDite').dialog("option", "hide", { effect: "drop", pieces: 20, duration: 600 }).dialog("close");
                window.location.reload();
                return;
            } else {
                alert("Error...")
            }
        }
    });
}
/// Add New Row and Copy
function AddNewRowAddMode(InCurrRow) {
    var GridJdata = new Array();
    var Arrindex = 0;
    GridJdata[Arrindex] = {
        "Sno": InCurrRow
        , "DDLParts": ''
        , "DDLOperation": ''
        , "SMV": 0
        , "Req_Machine": 0
        , "Act_Machine": 0
        , "Manual_SMV": 0
        , "Req_Man": 0
        , "Act_Man": 0
        , "Pot_Cap": 0
        , "DDLMacType": ''
        , "SPLAttach_Code": 0
        , "DDLSPLAttach": ''
        , "Remarks": ''
        , "Create": ''
        , "Delete": ''
        , "Up": ''
        , "Down": ''
        , "Parts": 0
        , "Operation": 0
        , "MacType": 0
        , "GroupSno": InCurrRow
    }
    Arrindex += 1;

    return GridJdata;
}
function AddNewRowAddModeProcess(ProcessNo) {
    var GridJdata = new Array();
    var Arrindex = 0;
    GridJdata[Arrindex] = {
        "Sno": ProcessNo
        , "Process": ''
        , "Cost": ''
        , "JobCode": 0
        , "TargetCost": 0
        , "CompCode": 0
    }
    Arrindex += 1;

    return GridJdata;
}
// Grouping
function Grouping() {
    var GroupSno = 0;
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    var DDLParts = $(".DDLParts").find('option:selected').val()
    var AllselParts = "";
    for (var j = 0; j < idDetails.length; j++) {

        var CurrRow = idDetails[j];
        var Operation1 = $("#DDLParts-" + CurrRow).find('option:selected').val()
        var GroupSno = j + 1;
        if (AllselParts.indexOf(Operation1) == -1) {

            for (var K = 0; K < idDetails.length; K++) {
                var Currmatch = K + 1;
                var Operationmatch = $("#DDLParts-" + Currmatch).find('option:selected').val()

                if (Operationmatch == Operation1) {
                    AllselParts = AllselParts + Operation1 + ",";

                    $("#OparationBreak").jqGrid("setCell", Currmatch, "GroupSno", GroupSno);
                }
            }

        }
    }

}


var InCurrRow = 0;
function ButtonReadyEvent() {

    $("#HType").val(1);
    HtmlEmpty()
    // FieldDisableandEnable();
    BindBuyer(1, 0);
    //$("#btnAddnewRow").show();
    $("#btnUpdate").hide();
    $("#btnSave").show();
    $("#btnDel").hide();
    var Compcode = $("#HCompcode").val()
    $("#txtFactory").val(Compcode)
    var UName = $("#HUName").val()
    $("#txtPreparedBy").val(UName)

    $("#btnCopy").click(function () {
        $("#DailogCopy").dialog({
            title: "From Style !",
            width: 300,
            height: 280,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center']
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    })

    $("#btnAddnewRow").click(function () {

        var BuyreID = $("#DDLBuyer").find('option:selected').val();
        if (BuyreID == "" || BuyreID == "0") {
            alert("PLEASE SELECT BUYER")
            return;
        }
        var DDLStyle = $("#DDLStyle").find('option:selected').val();
        if (DDLStyle == "" || DDLStyle == "0") {
            alert("PLEASE SELECT STYLE")
            return;
        }
        var DDLGarment = $("#DDLGarment").find('option:selected').val();
        if (DDLGarment == "" || DDLGarment == "0") {
            alert("PLEASE SELECT GARMENT")
            return;
        }

        var idDetails = jQuery("#OparationBreak").getDataIDs().length;
        var Incren = idDetails + 1;
        var mydata = AddNewRowAddMode(Incren);
        for (var i = 0; i <= mydata.length; i++)
            jQuery("#OparationBreak").jqGrid('addRowData', i + Incren, mydata[i]);

        BindDDlAdd(Incren);
        DailyTargetCal();
        Effiance()
    });

    $("#btnADD").click(function () {
        $('#HCopyFlag').val(0);
        BtnClicked(this);
        $("#btnEDIT").show();
        // window.location.reload();
        $("#HType").val(1);
        HtmlEmpty()
        FieldDisableandEnable();
        BindBuyer(1, 0);
        $("#btnAddnewRow").show();
        $("#btnUpdate").hide();
        $("#btnSave").show();
        $("#btnPrint").hide();
        $("#btnDel").hide();

        var Compcode = $("#HCompcode").val()
        $("#txtFactory").val(Compcode)
        var UName = $("#HUName").val()
        $("#txtPreparedBy").val(UName)
        BindData(0);
        ProcessFlow();
        $('#DDLBuyer').find('option').remove();
        $('#DDLStyle').find('option').remove();
        $('#DDLGarment').find('option').remove();
        $("#DDLOBStage").val(0).attr('selected', 'selected');


    })

    $("#btnEDIT").click(function () {
        $('#HCopyFlag').val(0);

        $("#HBuyer").val(0);
        $("#HStyle").val(0);
        $("#HKey_Number").val('');

        editMode();
    })

    $("#btnSave").click(function () {
        BtnClicked(this);
        Validation(1);
    })
    $("#btnUpdate").click(function () {
        BtnClicked(this);
        Validation(2);
    });

    $("#btnRefresh").click(function () {
        BtnClicked(this);
        window.location.reload();
    })
    $("#btnPrint").click(function () {
        BtnClicked(this);

        var BuyreID = GetSelectedValue("DDLBuyer");
        if (BuyreID == "" || BuyreID == "0") {
            alert("PLEASE SELECT BUYER")
            return;
        }
        var DDLStyle = GetSelectedValue("DDLStyle");
        if (DDLStyle == "" || DDLStyle == "0") {
            alert("PLEASE SELECT STYLE")
            return;
        }

        var KeyNumber = GetSelectedValue("DDLKeyNo");
        var SampleStage = GetSelectedValue("DDLSampleStage");
        var SampleSize = GetSelectedValue("DDLSampleSize");
        var ThreadType = GetSelectedValue("DDLThreadType");

        var url = "Report.aspx?BuyerID=" + BuyreID + "&StyleID=" + DDLStyle + "&KeyNumber=" + KeyNumber + "&SampleStage=" + SampleStage + "&Size=" + SampleSize + "&ThreadType=" + ThreadType;
        window.open(url, 'popup_window322ippedDetai', 'width=710,height=500,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

    });

    $("#btnNo").click(function () {
        $('#DivDite').dialog("option", "hide", { effect: "drop", pieces: 20, duration: 600 }).dialog("close");
    })
    $("#btnYES").click(function () {
        //var CopyFlag = $('#HCopyFlag').val();

        var HDelete = $("#HDelete").val();

        $("#DDLMacType-" + HDelete).igCombo("value", "");
        $("#DDLType-" + HDelete).igCombo("value", "");
        $("#DDLThreadType-" + HDelete).igCombo("value", "");
        $("#DDLColour-" + HDelete).igCombo("value", "");
        $("#TextSeamLength-" + HDelete).val("");
        $("#TextConversionfactor-" + HDelete).val("");
        $("#TextThreadused-" + HDelete).val("");
        $("#TextThreadAvg-" + HDelete).val("");
        $("#TextBoxRemarks-" + HDelete).val("");
        $('#GThreadCal').jqGrid('setCell', HDelete, 'MarkDelete', 1);

        //$('#OparationBreak').jqGrid('delRowData', HDelete);
        $('#DivDite').dialog("option", "hide", { effect: "drop", pieces: 20, duration: 600 }).dialog("close");
        //var mydata = CreateDuplicatteCopy();
        //$("#OparationBreak").jqGrid("clearGridData");
        //for (var i = 1; i <= mydata.length; i++) {
        //    jQuery("#OparationBreak").jqGrid('addRowData', i, mydata[i - 1]);

        //}


       

        //BindDDlEdit("", CopyFlag);
        //DailyTargetCal();
        //Effiance()
    })
    $("#btnDel").click(function () {
        $("#btnPerYES").show();
        $("#btnYES").hide();
        DeletePoppup();
        //
    })
    $("#btnPerYES").click(function () {
        DeleteMasterAnddetails();
    })
    var ProcessNo = 0;
    $("#btnprocddnew").click(function () {
        ProcessNo++;
        var idDetails = jQuery("#ProcessFlow").getDataIDs();
        if (idDetails.length > 0) {
            var mydata = AddNewRowAddModeProcess(idDetails.length + 1);
            for (var i = 0; i <= mydata.length; i++)
                jQuery("#ProcessFlow").jqGrid('addRowData', idDetails.length + 1, mydata[i]);
            BindProcess(idDetails.length + 1);
        } else {
            var mydata = AddNewRowAddModeProcess(ProcessNo);
            for (var i = 0; i <= mydata.length; i++)
                jQuery("#ProcessFlow").jqGrid('addRowData', i + ProcessNo, mydata[i]);
            BindProcess(ProcessNo);
        }
    });
    Afterload();
}

function editMode() {
    $("#btnEDIT").hide();
    $("#HType").val(0);
    FieldDisableandEnable();
    BindBuyer(0, 0);
    HtmlEmpty()
    $("#btnUpdate").show();
    $("#btnSave").hide();
    $("#txtPreparedBy").val('')
    $("#txtFactory").val('');
    $("#btnAddnewRow").hide();
    $("#btnPrint").show();
    $("#btnDel").show();
    var Compcode = $("#HCompcode").val()
    $("#txtFactory").val(Compcode)
    var UName = $("#HUName").val()
    //$("#txtPreparedBy").val(UName)
    BindData();
    $("#HTASrno").val('')
    ProcessFlow();
    $('#DDLBuyer').find('option').remove();
    $('#DDLStyle').find('option').remove();
    $('#DDLGarment').find('option').remove();
}


function Validation(Type) {


    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var Buyer = GetSelectedValue("DDLBuyer");
    if (Buyer == "0" || Buyer == "") {
        alert("Please Select Buyer")
        $("#DDLBuyer").css('border', '1px solid red')
        return;
    }

    var Style = GetSelectedValue("DDLStyle");
    if (Style == "0" || Style == "") {
        alert("Please Select Style")
        $("#DDLStyle").css('border', '1px solid red')
        return;
    }

    var KeyNo = GetSelectedValue("DDLKeyNo");
    if (KeyNo == "0" || KeyNo == "") {
        alert("Please Select KeyNo")
        $("#DDLKeyNo").css('border', '1px solid red')
        return;
    }

    var SampleStage = $("#DDLSampleStage").find('option:selected').val();
    if (SampleStage == "0" || SampleStage == "") {
        alert("Please Select Sample Stage")
        $("#DDLSampleStage").css('border', '1px solid red')
        return;
    }

    var SampleSize = $("#DDLSampleSize").find('option:selected').val();
    if (SampleSize == "0" || SampleSize == "") {
        alert("Please Select Size")
        $("#DDLSampleSize").css('border', '1px solid red')
        return;
    }


    var idDetails = jQuery("#GThreadCal").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var MacType = GetSelectedValue("DDLMacType-" + CurrRow);
        var Colour = GetSelectedValue("DDLColour-" + CurrRow);
        var Type = GetSelectedValue("DDLType-" + CurrRow);
        var ThreadType = GetSelectedValueType("DDLThreadType-" + CurrRow);

        if ((MacType != "" && MacType != "0") || (Colour != "" && Colour != "0") || (Type != "" && Type != "0") || (ThreadType != "" && ThreadType != "0")) {

            if (MacType == "0" || MacType == "") {
                alert("Select Machine")
                $("#DDLMacType-" + CurrRow).css('border', '1px solid red')
                return;
            }

            if (Type == "0" || Type == "") {
                alert("Select Type")
                $("#DDLType-" + CurrRow).css('border', '1px solid red')
                return;
            }


            if (ThreadType == "0" || ThreadType == "") {
                alert("Select ThreadType")
                $("#DDLThreadType-" + CurrRow).css('border', '1px solid red')
                return;
            }

            //if (Colour == "0" || Colour == "") {
            //    alert("Select Colour")
            //    $("#DDLColour-" + CurrRow).css('border', '1px solid red')
            //    return;
            //}

        }
    }


    $('#Lblmsg').text('Are you sure to Save Record !');

    $("#Dvconfirmdialog").dialog({
        title: "Warning !",
        width: 260,
        height: 140,
        resizable: false,
        modal: true,
        autoOpen: true,
        buttons: {
            "Confirm": function () {
                $("#btnSave").hide();
                $("#btnUpdate").hide();

                SaveMasterTaLine(Type);
                $('#Dvconfirmdialog').dialog("close");

            },
            "Cancel": function () {
                $('#Dvconfirmdialog').dialog("close");
                return false;
            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


}

function CostKeyPress(Ctrl, e, id) {
    if (e.which == 13) {

        var idDetails = jQuery("#ProcessFlow").getDataIDs();

        if (idDetails.length == id) {
            var mydata = AddNewRowAddModeProcess(idDetails.length + 1);
            for (var i = 0; i <= mydata.length; i++)
                jQuery("#ProcessFlow").jqGrid('addRowData', idDetails.length + 1, mydata[i]);
            BindProcess(idDetails.length + 1);
        }
    }
}

function ChangeDDLProcess(thisval, rowId) {
    var thisval = $(thisval).find('option:selected').val();
    var idDetails = jQuery("#ProcessFlow").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var DDLProcess = $("#DDLProcess-" + CurrRow).find('option:selected').val();
        if (rowId != CurrRow) {
            if (DDLProcess == thisval) {
                alert('Duplicate!')
                $("#DDLProcess-" + rowId).val(0).attr('selected', 'selected');
            }
        }
    }

}

function BtnClicked(Ctrl) {
    $('.btnNewHighlighted').removeClass('btnNewHighlighted').addClass('ButtonNormal');
    $(Ctrl).removeClass('ButtonNormal').addClass('btnNewHighlighted');
}
