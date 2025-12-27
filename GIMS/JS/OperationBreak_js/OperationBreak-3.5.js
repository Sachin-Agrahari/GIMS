var URL = "OperationBreak.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

var DllPartsData = null;
var DllMachineTypeData = null;
var DllAttachmentData = null;


let index = 0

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

    GetData();

    ButtonReadyEvent();
    KeyupReadyEvent();
    DDLChangeEvent();

    $("#HCompcode").val(Compcode);
    $("#HUName").val(UName);
    $("#HBuyer").val(Buyer);
    $("#HStyle").val(Style);
    $("#HKey_Number").val(Key_Number);
    $("#HOBStage").val(OB_Stage);
    $("#HGarment").val(Garment);

    if (Buyer != "0" && Style != "0") {
        //   setTimeout(function () {

        if (OB_Stage == "") {
            $('#btnADD').trigger('click');
            $('#DDLBuyer').trigger('change');
            $('#DDLStyle').trigger('change');
            setTimeout(function () {
                
                $('#DDLGarment').trigger('change');
                $('#DDLOBStage').prop('selectedIndex', 1);
            }, 0);
        }
        else {
            editMode();
            $("#HType").val("0");
            //  $('#btnEDIT').trigger('click');
            $('#DDLBuyer').trigger('change');
            $('#DDLStyle').trigger('change');
            // $('#DDLGarment').trigger('change');

            // setTimeout(function () {
            $("#DDLOBStage").val(OB_Stage).find('option:selected');
            $('#DDLOBStage').trigger('change');
            //   }, 200);
        }

        $("#DDLBuyer").find('option:selected').val(Buyer);
        $("#DDLStyle").find('option:selected').val(Style);
        // }, 100);
    }
    else {

        BindOparationBreak();
        GridPrintColor(0);
    }

    //var source = {
    //    datatype: "jsonp",      
    //    url: "http://localhost:50229/Api/Operation/GetOperation?OperationName=D&DeptID=5"      
    //};




    //$("#jqxComboBox").jqxComboBox("searchString", 'CUT & CLOSE SLEEVE BUTTON PLACKET');

    // $("#HOPID").val('89907');

    //  dataAdapter.dataBind();
    // $("#HOPID").val('0');
    // $("#jqxComboBox").jqxComboBox('selectItem', 'CUT & CLOSE SLEEVE BUTTON PLACKET');

    // $("#jqxComboBox").jqxComboBox('val', '89907');

    //$("#jqxComboBox").jqxComboBox('val', 'CUT & CLOSE SLEEVE BUTTON PLACKET');
    //  $("#jqxComboBox").jqxComboBox('val', '89907');
}

/// All DDL Method 
function BindProcess(ProcessNo) {
    if (ProcessNo != 0) {
        $('#DDLProcess-' + ProcessNo).find('option').remove();
        $.ajax(
            {
                type: "GET",
                url: URL + "/BindProcess",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                success: function (response) {
                    $('#DDLProcess-' + ProcessNo).append($("<option></option>").attr("value", 0).text('-Select-'));
                    $.each(response.d, function () {
                        $('#DDLProcess-' + ProcessNo).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
    } else {
        $('.DDLProcess').find('option').remove();

        $.ajax(
            {
                type: "GET",
                url: URL + "/BindProcess",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                success: function (response) {
                    $('.DDLProcess').append($("<option></option>").attr("value", 0).text('-Select-'));
                    $.each(response.d, function () {
                        $('.DDLProcess').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            }).done(function (p) {
                var idDetails = jQuery("#ProcessFlow").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = j + 1;
                    var JobCode = $('#ProcessFlow').jqGrid('getCell', CurrRow, 'JobCode');
                    var TargetCost = $('#ProcessFlow').jqGrid('getCell', CurrRow, 'TargetCost');
                    var Process_Final = $('#ProcessFlow').jqGrid('getCell', CurrRow, 'Process_Final');
                    $("#DDLProcess-" + CurrRow).val(JobCode).attr('selected', 'selected');
                    $("#TextCost-" + CurrRow).val(TargetCost);
                    if (Process_Final == "Y") {
                        $("#ProcessFinal").prop('checked', true)
                    }
                }
            });;
    }
}

function Bindoperation(SearchText, RowNo) {



    var CompCode = $("#HCompcode").val()

    //$.ajax(
    //{
    //    type: "GET",
    //    url: URL + "/Bindoperation",
    //    contentType: "application/json; charset=utf-8",
    //    data: { SearchText: JSON.stringify(SearchText), CompCode: JSON.stringify(CompCode), Tasrno: JSON.stringify(1), Type: JSON.stringify(1) },
    //    dataType: "json",
    //    success: function (response) {
    //        $('#DDLOperation-' + RowNo).find('option').remove();

    //        $('#DDLOperation-' + RowNo).append($("<option></option>").attr("value", 0).text('-Select-'));
    //        $.each(response.d, function () {
    //            $('#DDLOperation-' + RowNo).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    //        });
    //    },
    //    failure: function (errMsg) {
    //        $('#errorMessage').text(errMsg);
    //    }
    //});


    // prepare the data



    //    var source =
    //    {
    //        datatype: "json",
    //        datafields: [
    //            { name: 'DataValue', type: 'string' },
    //            { DataID: 'DataID', type: 'string' },
    //        ],
    //        id: 'DataID',
    //        //url: 'http://192.168.41.19:93/Api/Operation/GetOperation',
    //        url: 'http://192.168.41.148/Vgems_WebApi//Api/Operation/GetOperation',
    //        data: {
    //            OperationName: SearchText,
    //            DeptID: 5,
    //            opid: $("#HOPID").val()
    //        }
    //    };


    //    var dataAdapter = new $.jqx.dataAdapter(source, {
    //        formatData: function (data) {
    //            if (RowNo !== undefined &&  $('#DDLOperation-' + RowNo).jqxComboBox('searchString') != undefined) {
    //                data.OperationName = $('#DDLOperation-' + RowNo).jqxComboBox('searchString');
    //                return data;
    //            }
    //        }
    //});



    //RowNo != undefined && $('#DDLOperation-' + RowNo).jqxComboBox({
    //        width: 200,
    //        height: 25,
    //        dropDownWidth: 250,
    //        source: dataAdapter,
    //        remoteAutoComplete: true,
    //        autoDropDownHeight: true,
    //        autoComplete: true,
    //        selectedIndex: 0,
    //        displayMember: "name",
    //        remoteAutoCompleteDelay: 200,
    //        valueMember: "DataID",
    //        renderer: function (index, label, value) {
    //            var item = dataAdapter.records[index];
    //            if (item != null) {
    //                var label = item.DataValue;
    //                return label;
    //            }
    //            return "";
    //        },
    //        renderSelectedItem: function (index, item) {
    //            var item = dataAdapter.records[index];
    //            if (item != null) {
    //                var label = item.DataValue;
    //                return label;
    //            }
    //            return "";
    //        },
    //        search: function (searchString) {
    //            dataAdapter.dataBind();
    //        }
    //    });




    //    // $(".jqxOperation").jqxComboBox("searchString", 'CUT & CLOSE SLEEVE BUTTON PLACKET');
    ////dataAdapter.dataBind();
    //   $('#DDLOperation-' + RowNo).jqxComboBox('val', SearchText);
    //    //$("#jqxComboBox").jqxComboBox('Close');

    //    $('#DDLOperation-' + RowNo).on('change', function (event) {
    //        var args = event.args;
    //        if (args) {
    //            if ($("#DDLParts-" + (parseFloat(RowNo) + 1)).find("option:selected").val() == "0") {
    //                $("#DDLParts-" + (parseFloat(RowNo) + 1)).val($("#DDLParts-" + RowNo).find("option:selected").val());
    //            }
    //        }
    //    });

    //    $('#dropdownlistContentDDLOperation-' + RowNo + ' .jqx-combobox-input').on("keypress", function (e) {
    //        if (e.key === "Enter") {
    //            var Operation = this.value;
    //            $('#Lblmsg').text('Do want to add new operation : ' + Operation);

    //            $("#Dvconfirmdialog").dialog({
    //                title: "Warning !",
    //                width: 260,
    //                height: 140,
    //                resizable: false,
    //                modal: true,
    //                autoOpen: true,
    //                buttons: {
    //                    "Confirm": function () {
    //                        IE_Operation(RowNo, Operation);
    //                        $('#Dvconfirmdialog').dialog("close");
    //                    },
    //                    "Cancel": function () {
    //                        $('#Dvconfirmdialog').dialog("close");
    //                        return false;
    //                    }
    //                }, position: ['center', 'center']

    //            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


    //        }
    //    })





}

function IE_Operation(RowNo, Operation) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/IE_Operation",
            contentType: "application/json; charset=utf-8",
            data: { Operation: JSON.stringify(Operation) },
            dataType: "json",
            success: function (response) {
                $('#DDLOperation-' + RowNo).jqxComboBox('val', Operation);
                let newString = `<span style="color:#12A1D1; font-weight: 600">${Operation.toUpperCase()}</span>`
                let st = `<li  class="hoveredLi"  onclick="handleSelectedOperation('${RowNo}', '${response.d}', '${Operation}')" style="list-style:none; cursor: pointer" data-id="${response.d}" data-value="${Operation}">${newString}</li>`
                $('#DDLOperation-' + RowNo).append(st);
                $('#operationResltDDL-' + RowNo).append(st);

                $('#DDLOperation-' + RowNo).val(Operation);

                handleSelectedOperation(RowNo, response.d, Operation)

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindBuyer(Type, CopyType) {

    var HCompcode = $("#HCompcode").val();
    var Buyer = $("#HBuyer").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindBuyer",
            contentType: "application/json; charset=utf-8",
            data: { Type: JSON.stringify(Type), CompCode: JSON.stringify(HCompcode) },
            dataType: "json",
            success: function (response) {
                if (CopyType == 1) {
                    var sou = response.d;
                    $('#DivBuyer').jqxComboBox({ selectedIndex: -1, source: sou, dropDownHeight: 300, dropDownWidth: 250, displayMember: "VALUES", valueMember: "IDVAL", width: 235, height: 25, placeHolder: 'Buyer ...', searchMode: 'containsignorecase', autoComplete: true });
                }
                else {

                    $('#DDLBuyer').find('option').remove();
                    $('#DDLBuyer').append($("<option></option>").attr("value", 0).text('-Select-'));

                    $.each(response.d, function () {
                        if (Buyer == this.IDVAL)
                            $('#DDLBuyer').append($("<option selected='selected'></option>").attr("value", this.IDVAL).text(this.VALUES));
                        else
                            $('#DDLBuyer').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
                    });
                }

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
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

function BindDESCRIPTION() {
    var BuyreID = 0, DDLStyle = 0;
    BuyreID = $("#HBuyer").val();
    DDLStyle = $("#HStyle").val();

    if (BuyreID == 0)
        BuyreID = $("#DDLBuyer").find('option:selected').val();
    if (DDLStyle == 0)
        DDLStyle = $("#DDLStyle").find('option:selected').val();

    var Type = $("#HType").val();
    var HCompcode = $("#HCompcode").val();
    var Buyer = $("#HBuyer").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDESCRIPTION",
            contentType: "application/json; charset=utf-8",
            data: { Type: JSON.stringify(Type), BuyerID: JSON.stringify(BuyreID), StyleID: JSON.stringify(DDLStyle), CompCode: JSON.stringify(HCompcode) },
            dataType: "json",
            success: function (response) {
                $('#DDLGarment').find('option').remove();
                $('#DDLGarment').append($("<option></option>").attr("value", 0).text('-Select-'));

                var Count = 0;
                $.each(response.d, function () {

                    if (Buyer != 0 && Count == 0) {
                        $('#DDLGarment').append($("<option selected='selected'></option>").attr("value", this.IDVAL).text(this.VALUES));
                    }
                    else
                        $('#DDLGarment').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                    Count++;
                });

                $("#HBuyer").val('0');
                $("#HStyle").val('0');
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function BindOBStage(CopyType) {
    debugger
    var BuyreID = 0, DDLStyle = 0, DESC = "", Type = 1;
    //BuyreID = $("#HBuyer").val();
    DDLStyle = $("#HStyle").val();
    if (DDLStyle == 0) {
        BuyreID = $("#DDLBuyer").find('option:selected').val();
        DDLStyle = $("#DDLStyle").find('option:selected').val();
        DESC = $("#DDLGarment").find('option:selected').val();
    }
    else {
        BuyreID = $("#HBuyer").val();
        DDLStyle = $("#HStyle").val();
        DESC = $("#HGarment").val();
    }
    Type = $("#HType").val();
    var HCompcode = $("#HCompcode").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindOBStage",
            contentType: "application/json; charset=utf-8",
            data: {
                Type: JSON.stringify(Type), BuyerID: JSON.stringify(BuyreID), StyleID: JSON.stringify(DDLStyle), CompCode: JSON.stringify(HCompcode)
                , DESC: JSON.stringify(DESC)
            },
            dataType: "json",
            success: function (response) {
                $('#DDLOBStage').find('option').remove();

                $('#DDLOBStage').append($("<option></option>").attr("value", 0).text('-Select-'));
                // var Count = 0;
                $.each(response.d, function () {
                    //if (BuyreID != 0 && Count == 0)
                    //    $('#DDLOBStage').append($("<option selected='selected'></option>").attr("value", this.IDVAL).text(this.VALUES));
                    //else

                    $('#DDLOBStage').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

                    //Count++;
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function GetData() {
    var CompCode = $("#HCompcode").val()
        $.ajax(
        {
            type: "GET",
            url: URL + "/BindSECTION",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(CompCode) },
            dataType: "json",
            success: function (response) {
                DllPartsData = response.d;
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        })

    $.ajax({
        type: "GET",
        url: URL + "/BindMacType",
        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(CompCode) },
        dataType: "json",
        success: function (response) {
            DllMachineTypeData = response.d


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    })

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindAttach",
            contentType: "application/json; charset=utf-8",
            data: { CompCode: JSON.stringify(CompCode) },
            dataType: "json",
            success: function (response) {
                DllAttachmentData = response.d;

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        })

}

function BindDDlAdd(InCurrRow) {
    
    var CompCode = $("#HCompcode").val()

    var Type = "0";

    $('#DDLParts-' + InCurrRow).find('option').remove();
    // $('#DDLOperation-' + InCurrRow).find('option').remove();
    $('#DDLMacType-' + InCurrRow).find('option').remove();
    $('#DDLSPLAttach-' + InCurrRow).find('option').remove();

    $('#DDLParts-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllPartsData, function () {
        $('#DDLParts-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    });

    $('#DDLMacType-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllMachineTypeData, function () {
        $('#DDLMacType-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    });

    Bindoperation("", InCurrRow);

    $('#DDLSPLAttach-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllAttachmentData, function () {

        $('#DDLSPLAttach-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    });

    CalculationFooter();

    //$.ajax(
    //    {
    //        type: "GET",
    //        url: URL + "/BindSECTION",
    //        contentType: "application/json; charset=utf-8",
    //        data: { CompCode: JSON.stringify(CompCode) },
    //        dataType: "json",
    //        success: function (response) {

    //            $('#DDLParts-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));

    //            $.each(DllPartsData, function () {
    //                $('#DDLParts-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

    //            });

    //        },
    //        failure: function (errMsg) {
    //            $('#errorMessage').text(errMsg);
    //        }
    //    }).done(function () {

    //        Bindoperation("", InCurrRow);

    //        //$.ajax(
    //        //{
    //        //    type: "GET",
    //        //    url: URL + "/Bindoperation",
    //        //    contentType: "application/json; charset=utf-8",
    //        //    data: { SearchText: JSON.stringify(""), CompCode: JSON.stringify(CompCode), Type: JSON.stringify(Type), Tasrno: JSON.stringify(0) },
    //        //    dataType: "json",
    //        //    success: function (response) {
    //        //        $('#DDLOperation-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));

    //        //        $.each(response.d, function () {
    //        //            $('#DDLOperation-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

    //        //        });

    //        //    },
    //        //    failure: function (errMsg) {
    //        //        $('#errorMessage').text(errMsg);
    //        //    }
    //        //}).done(function () {
    //        $.ajax({
    //            type: "GET",
    //            url: URL + "/BindMacType",
    //            contentType: "application/json; charset=utf-8",
    //            data: { CompCode: JSON.stringify(CompCode) },
    //            dataType: "json",
    //            success: function (response) {
    //                $('#DDLMacType-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));

    //                $.each(response.d, function () {
    //                    $('#DDLMacType-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

    //                });

    //            },
    //            failure: function (errMsg) {
    //                $('#errorMessage').text(errMsg);
    //            }
    //        }).done(function () {
    //            $.ajax(
    //                {
    //                    type: "GET",
    //                    url: URL + "/BindAttach",
    //                    contentType: "application/json; charset=utf-8",
    //                    data: { CompCode: JSON.stringify(CompCode) },
    //                    dataType: "json",
    //                    success: function (response) {
    //                        $('#DDLSPLAttach-' + InCurrRow).append($("<option></option>").attr("value", 0).text('-Select-'));
    //                        $.each(response.d, function () {
    //                            $('#DDLSPLAttach-' + InCurrRow).append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    //                        });

    //                    },
    //                    failure: function (errMsg) {
    //                        $('#errorMessage').text(errMsg);
    //                    }
    //                })
    //        }).done(function () { CalculationFooter(); });
    //    });
    ////});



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

    $('.DDLParts').append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllPartsData, function () {
        $('.DDLParts').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    });

    $('.DDLMacType').append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllMachineTypeData, function () {
        $('.DDLMacType').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    });



    $('.DDLSPLAttach').append($("<option></option>").attr("value", 0).text('-Select-'));
    $.each(DllAttachmentData, function () {
        $('.DDLSPLAttach').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    });

    SetOPERATOR();

    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        var Parts = $('#OparationBreak').jqGrid('getCell', CurrRow, 'Parts');
        var Operation = $('#OparationBreak').jqGrid('getCell', CurrRow, 'Operation');
        var MacType = $('#OparationBreak').jqGrid('getCell', CurrRow, 'MacType');
        var SPLAttach = $('#OparationBreak').jqGrid('getCell', CurrRow, 'SPLAttach');
        var OP_Type = $('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type');

        //Operation = "4 PCS PANEL ATTACH & NORMAL STITCH  ";
        $("#DDLOP_Type-" + CurrRow).val(OP_Type.toUpperCase().trim()).attr('selected', 'selected');

        $("#DDLParts-" + CurrRow).val(Parts.toUpperCase().trim()).attr('selected', 'selected');
        //$("#DDLOperation-" + CurrRow).val(Operation.trim()).find('option:selected');

        //let ddlOpInp = document.getElementById(`DDLOperation-${rowId}`)
        //ddlOpInp.value = dataValue

        $(`#DDLOperation-${CurrRow}`).val(Operation.trim())
        //$('#DDLOperation-' + CurrRow).jqxComboBox('val', Operation.trim());

        $("#TxtOp-" + CurrRow).val(Operation == "0" ? "" : Operation);
        $("#DDLMacType-" + CurrRow).val(MacType.toUpperCase().trim()).attr('selected', 'selected');
        $("#DDLSPLAttach-" + CurrRow).val(SPLAttach.toUpperCase().trim()).attr('selected', 'selected');

    }


    if (ID != "" && typeof ID !== "undefined") {
        SingleSelectDDL(ID)
    }

    CalculationFooter();

    //$.ajax(
    //    {
    //        type: "GET",
    //        url: URL + "/BindSECTION",
    //        contentType: "application/json; charset=utf-8",
    //        data: { CompCode: JSON.stringify(CompCode) },
    //        dataType: "json",
    //        success: function (response) {
    //            DllPartsData = response.d
    //            $('.DDLParts').append($("<option></option>").attr("value", 0).text('-Select-'));
    //            $.each(DllPartsData, function () {
    //                $('.DDLParts').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

    //            });

    //        },
    //        failure: function (errMsg) {
    //            $('#errorMessage').text(errMsg);
    //        }
    //    }).done(function () {
    //        //$.ajax(
    //        //{
    //        //    type: "GET",
    //        //    url: URL + "/Bindoperation",
    //        //    contentType: "application/json; charset=utf-8",
    //        //    data: { SearchText: JSON.stringify(""), CompCode: JSON.stringify(CompCode), Tasrno: JSON.stringify(Tasrno), Type: JSON.stringify(Type) },
    //        //    dataType: "json",
    //        //    success: function (response) {
    //        //        $('.DDLOperation').append($("<option></option>").attr("value", 0).text('-Select-'));

    //        //        $.each(response.d, function () {
    //        //            $('.DDLOperation').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

    //        //        });
    //        //    },
    //        //    failure: function (errMsg) {
    //        //        $('#errorMessage').text(errMsg);
    //        //    }

    //        //}).done(function () {
    //        $.ajax({
    //            type: "GET",
    //            url: URL + "/BindMacType",
    //            contentType: "application/json; charset=utf-8",
    //            data: { CompCode: JSON.stringify(CompCode) },
    //            dataType: "json",
    //            success: function (response) {
    //                $('.DDLMacType').append($("<option></option>").attr("value", 0).text('-Select-'));

    //                $.each(response.d, function () {
    //                    $('.DDLMacType').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));

    //                });

    //            },
    //            failure: function (errMsg) {
    //                $('#errorMessage').text(errMsg);
    //            }
    //        }).done(function () {
    //            $.ajax(
    //                {
    //                    type: "GET",
    //                    url: URL + "/BindAttach",
    //                    contentType: "application/json; charset=utf-8",
    //                    data: { CompCode: JSON.stringify(CompCode) },
    //                    dataType: "json",
    //                    success: function (response) {
    //                        $('.DDLSPLAttach').append($("<option></option>").attr("value", 0).text('-Select-'));
    //                        $.each(response.d, function () {
    //                            $('.DDLSPLAttach').append($("<option></option>").attr("value", this.IDVAL).text(this.VALUES));
    //                        });


    //                    },
    //                    failure: function (errMsg) {
    //                        $('#errorMessage').text(errMsg);
    //                    }
    //                }).done(function (p) {

    //                    var idDetails = jQuery("#OparationBreak").getDataIDs();
    //                    for (var j = 0; j < idDetails.length; j++) {
    //                        var CurrRow = idDetails[j];
    //                        var Parts = $('#OparationBreak').jqGrid('getCell', CurrRow, 'Parts');
    //                        var Operation = $('#OparationBreak').jqGrid('getCell', CurrRow, 'Operation');
    //                        var MacType = $('#OparationBreak').jqGrid('getCell', CurrRow, 'MacType');
    //                        var SPLAttach = $('#OparationBreak').jqGrid('getCell', CurrRow, 'SPLAttach');
    //                        var OP_Type = $('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type');

    //                        //Operation = "4 PCS PANEL ATTACH & NORMAL STITCH  ";
    //                        $("#DDLOP_Type-" + CurrRow).val(OP_Type.toUpperCase().trim()).attr('selected', 'selected');

    //                        $("#DDLParts-" + CurrRow).val(Parts.toUpperCase().trim()).attr('selected', 'selected');
    //                        //$("#DDLOperation-" + CurrRow).val(Operation.trim()).find('option:selected');

    //                        $('#DDLOperation-' + CurrRow).jqxComboBox('val', Operation.trim());

    //                        $("#TxtOp-" + CurrRow).val(Operation == "0" ? "" : Operation);
    //                        $("#DDLMacType-" + CurrRow).val(MacType.toUpperCase().trim()).attr('selected', 'selected');
    //                        $("#DDLSPLAttach-" + CurrRow).val(SPLAttach.toUpperCase().trim()).attr('selected', 'selected');

    //                    }


    //                }).done(function () {
    //                    if (ID != "" && typeof ID !== "undefined") {
    //                        SingleSelectDDL(ID)
    //                    }
    //                }).done(function () { CalculationFooter(); });
    //        });
    //    });
    ////  });

}

function SingleSelectDDL(CurrRow1) {

    var CurrRow = CurrRow1 + 1;
    // $("#DDLParts-" + CurrRow).val(0).attr('selected', 'selected');
    // $("#DDLOperation-" + CurrRow).val(0).attr('selected', 'selected');


    $('#DDLOperation-' + CurrRow).val('');//jqxComboBox('val', '');

    $("#TxtOp-" + CurrRow).val("")
    $('#TextBoxSMV-' + CurrRow).val(0)
    //$("#DDLMacType-" + CurrRow).val(0).attr('selected', 'selected');
    //$("#DDLSPLAttach-" + CurrRow).val(0).attr('selected', 'selected');
    $("#TextBoxSPLAttach_Code-" + CurrRow).val(0)
    $("#TextBoxManual_SMV-" + CurrRow).val(0)
    $("#TextAct_Machine-" + CurrRow).val(0)
    $("#OparationBreak").jqGrid("setCell", CurrRow, "Req_Machine", 0);
    $("#OparationBreak").jqGrid("setCell", CurrRow, "Pot_Cap", 0);
    $("#OparationBreak").jqGrid("setCell", CurrRow, "Req_Man", 0);

}
//// JqGrid
function BindOparationBreak(CopyType) {
    
    var BuyreID = 0, DDLStyle = 0, DDLGarment = "", ObStage = "", Type = 1;
    ObStage = $("#DDLOBStage").find('option:selected').text();
    if (CopyType == 1) {
        Type = 0;
        if ($("#DivBuyer").jqxComboBox('getSelectedItem') != null) {
            BuyreID = $("#DivBuyer").jqxComboBox('val');
            if (typeof BuyreID === "undefined") {
                BuyreID = 0;
            }
        }
        if ($("#DivStyle").jqxComboBox('getSelectedItem') != null) {
            DDLStyle = $("#DivStyle").jqxComboBox('val');
            if (typeof DDLStyle === "undefined") {
                DDLStyle = 0;
            }
        }

        if ($("#DivGarment").jqxComboBox('getSelectedItem') != null) {
            DDLGarment = $("#DivGarment").jqxComboBox('val');
            if (typeof DDLGarment === "undefined") {
                DDLGarment = 0;
            }
        }
    }
    else {

        if (BuyreID == 0)
            BuyreID = $("#DDLBuyer").find('option:selected').val();
        if (DDLStyle == 0)
            DDLStyle = $("#DDLStyle").find('option:selected').val();

        DDLGarment = $("#DDLGarment").find('option:selected').text();
        ObStage = $("#DDLOBStage").find('option:selected').text();

        if ($("#HBuyer").val() != "0") {
            BuyreID = $("#HBuyer").val();
            DDLStyle = $("#HStyle").val();
            DDLGarment = $("#HGarment").val();
            ObStage = $("#HOBStage").val();

        }

        Type = $("#HType").val();
    }


    var HCompcode = $("#HCompcode").val();

    $('#OparationBreak').jqGrid('GridUnload');

    $("#OparationBreak").jqGrid({

        url: URL + "/OparationBreak",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Type: Type, CompCode: HCompcode, BuyerID: BuyreID, StyleID: DDLStyle, DESC: DDLGarment, ObStage: ObStage },

        colNames: ['S.</Br>No.', 'Parts', `Operation`, 'Type', 'MC/SMV', 'Req.Mc', 'Act.Mc', 'Manual</br>SMV', 'Req.Man', 'Act.man', 'Pot.</br>Cap', 'Mac Type', 'Attach</br>Code'
            , 'Attachment', 'Notes', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'Sno', index: 'Sno', align: 'Left', width: 20, },
            { name: 'DDLParts', index: 'DDLParts', align: 'Left', width: 120, formatter: DDLParts },
            { name: 'DDLOperation', index: 'DDLOperation', align: 'Left', width: 200, formatter: DDLOperation },
            { name: 'DDLOP_Type', index: 'DDLOP_Type', align: 'Left', width: 80, formatter: DDLOP_Type },
            { name: 'SMV', index: 'SMV', align: 'left', width: 55, formatter: TextBoxSMV },
            { name: 'Req_Machine', index: 'Req_Machine', align: 'right', width: 55 },
            { name: 'Act_Machine', index: 'Act_Machine', align: 'right', width: 60, formatter: TextAct_Machine },
            { name: 'Manual_SMV', index: 'Manual_SMV', align: 'right', width: 60, formatter: TextBoxManual_SMV },
            { name: 'Req_Man', index: 'Req_Man', align: 'right', width: 55 },
            { name: 'Act_Man', index: 'Act_Man', align: 'right', width: 60, formatter: TextBoxAct_Man },
            { name: 'Pot_Cap', index: 'Pot_Cap', align: 'right', width: 50 },
            { name: 'DDLMacType', index: 'DDLMacType', align: 'left', width: 80, formatter: DDLMacType },
            { name: 'SPLAttach_Code', index: 'SPLAttach_Code', align: 'right', width: 60, formatter: TextBoxSPLAttach_Code },
            { name: 'DDLSPLAttach', index: 'DDLSPLAttach', align: 'left', width: 90, formatter: DDLSPLAttach },
            { name: 'Remarks', index: 'Remarks', align: 'left', width: 90, formatter: TextBoxRemarks },
            { name: 'Create', index: 'Create', align: 'center', width: 20, formatter: Create },
            { name: 'Delete', index: 'Delete', align: 'center', width: 20, formatter: Delete },
            { name: 'Up', index: 'Up', align: 'center', width: 20, formatter: Up },
            { name: 'Down', index: 'Down', align: 'center', width: 20, formatter: Down },
            { name: 'Parts', index: 'Parts', align: 'Left', hidden: true },
            { name: 'Operation', index: 'Operation', align: 'Left', hidden: true },
            { name: 'MacType', index: 'MacType', align: 'left', hidden: true },
            { name: 'SPLAttach', index: 'SPLAttach', align: 'left', hidden: true },
            { name: 'GroupSno', index: 'GroupSno', align: 'left', hidden: true, },
            { name: 'OP_Type', index: 'OP_Type', align: 'left', hidden: true, },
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

            var SearchText = "";
            BindDDlEdit(0, CopyType);
            SetOPERATOR();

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

function SetOPERATOR() {

    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        Bindoperation(SearchText, CurrRow);
    }

}

function GridPrintColor(CopyType) {

    var BuyreID = 0, DDLStyle = 0, DDLGarment = "";

    if (CopyType == 1) {

        if ($("#DivBuyer").jqxComboBox('getSelectedItem') != null) {
            BuyreID = $("#DivBuyer").jqxComboBox('val');
            if (typeof BuyreID === "undefined") {
                BuyreID = 0;
            }
        }
        if ($("#DivStyle").jqxComboBox('getSelectedItem') != null) {
            DDLStyle = $("#DivStyle").jqxComboBox('val');
            if (typeof DDLStyle === "undefined") {
                DDLStyle = 0;
            }
        }

        if ($("#DivGarment").jqxComboBox('getSelectedItem') != null) {
            DDLGarment = $("#DivGarment").jqxComboBox('val');
            if (typeof DDLGarment === "undefined") {
                DDLGarment = 0;
            }
        }

    }
    else {

        if (BuyreID == 0)
            BuyreID = $("#DDLBuyer").find('option:selected').val();
        if (DDLStyle == 0)
            DDLStyle = $("#DDLStyle").find('option:selected').val();

        DDLGarment = $("#DDLGarment").find('option:selected').text();
    }


    var Compcode = $("#HCompcode").val();


    $('#GridPrintColor').jqGrid('GridUnload');
    $("#GridPrintColor").jqGrid({
        url: URL + "/GridPrintColor",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { BuyreID: BuyreID, DDLStyle: DDLStyle, DDLGarment: DDLGarment, Compcode: Compcode },
        colNames: ['Print/Colour', 'Qty.',],
        colModel: [
            { name: 'COLOUR', index: 'COLOUR', align: 'Left', width: 180, },
            { name: 'qty', index: 'qty', align: 'right', width: 50, },
        ],
        height: 100,
        width: '100%',
        rowNum: 400,
        emptyrecords: 'Record Not Found',
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            var idDetails = jQuery("#GridPrintColor").getDataIDs();
            var qty = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                qty += parseFloat($('#GridPrintColor').jqGrid('getCell', CurrRow, 'qty'))
            }
            $("#txtTotal").val(qty)
            var Type = $("#HType").val();
            if (Type == "1") {
                IE_TargetCost();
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

function TALinePlanMasterEdit(CopyType) {
    
    var BuyreID = 0; DDLStyle = 0, DDLGarment = '', ObStage = "", Type = 1,
        HtmlEmpty();
    ObStage = $("#DDLOBStage").find('option:selected').text();

    if (CopyType == 1) {
        Type = 0;
        if ($("#DivBuyer").jqxComboBox('getSelectedItem') != null) {
            BuyreID = $("#DivBuyer").jqxComboBox('val');

            if (typeof BuyreID === "undefined") {
                BuyreID = 0;
            }
        }
        if ($("#DivStyle").jqxComboBox('getSelectedItem') != null) {
            DDLStyle = $("#DivStyle").jqxComboBox('val');
            if (typeof DDLStyle === "undefined") {
                DDLStyle = 0;
            }
        }

        if ($("#DivGarment").jqxComboBox('getSelectedItem') != null) {
            DDLGarment = $("#DivGarment").jqxComboBox('val');
            if (typeof DDLGarment === "undefined") {
                DDLGarment = 0;
            }
        }

    }
    else {
        BuyreID = $("#DDLBuyer").find('option:selected').val();
        DDLStyle = $("#DDLStyle").find('option:selected').val();
        DDLGarment = $("#DDLGarment").find('option:selected').text();

        Type = $("#HType").val();

        if ($("#HBuyer").val() != "0") {
            BuyreID = $("#HBuyer").val();
            DDLStyle = $("#HStyle").val();
            DDLGarment = $("#HGarment").val();
            ObStage = $("#HOBStage").val();
        }
    }

    var HCompcode = $("#HCompcode").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/TALinePlanMasterEdit",
            contentType: "application/json; charset=utf-8",
            data: {
                Type: JSON.stringify(0), CompCode: JSON.stringify(HCompcode), BuyerID: JSON.stringify(BuyreID), StyleID: JSON.stringify(DDLStyle)
                , DESC: JSON.stringify(DDLGarment), ObStage: JSON.stringify(ObStage)
            },
            dataType: "json",
            success: function (response) {

                if (response.d != "") {
                    $("#DDLBuyer").attr('disabled', true)
                    $("#DDLStyle").attr('disabled', true)
                    $("#DDLGarment").attr('disabled', true)
                }

                $.each(response.d, function () {
                    $("#txtsmv").val(this.SMV);
                    $("#txtEff").val(this.Eff);
                    $("#txtNOofhrs").val(this.Hours);
                    $("#txtDailyTarget").val(this.DailyTarget);
                    $("#txtNoOfMC").val(this.MachineCount);
                    $("#txtTargethr").val(this.TargetHR);
                    $("#txtNOHelper").val(this.Helper);
                    $("#txtPlannedMinutes").val(this.PlannedMinute);
                    $("#txtPerMinCost").val(this.Per_Min_Cost);
                    $("#txtTargetEff").val(this.TargetEff);
                    $("#txtTargetCost").val(this.TargetCost);
                    $("#HTASrno").val(this.TASrno);
                    $("#txtEntryDate").val(this.Entry_dt);
                    $("#txtTargetCostToMer").val(this.Mer_TargetCost);
                    $("#txtPreparedBy").val(this.UserName)

                    if (this.OB_Final == "Y") {
                        $("#chkobcompleted").prop('checked', true)
                    } else {
                        $("#chkobcompleted").prop('checked', false)
                    }
                })

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        }).done(function () {
            BindOparationBreak(CopyType);
        })
}
////
function DDLParts(cellvalue, options, rowObject) {
    return '<label class="custom-select"><select id="DDLParts-' + options.rowId + '" onchange="ChangeDDLParts(this,' + options.rowId + ')"  style="width: 116px;border: 1px solid Grey;" class="DDLParts"></select></label>';

}
function ChangeDDLParts(thisval, RoID) {
    Grouping();
    $("#DDLParts-" + RoID).css('border', '1px solid Grey');
}

function DDLOperation(cellvalue, options, rowObject) {

    //return '<div class="select-editable" style="width: 218px; border-radius: 3px;"><label class="custom-select"><select onchange="ChangeOparation(this,' + options.rowId + ')" id="DDLOperation-' + options.rowId + '" style="width: 117px;border: 1px solid Grey;" class="DDLOperation"></select><input id="TxtOp-' + options.rowId + '" type="text" value="-Select-" onfocus="if(this.value.trim()=="-Select-") this.value=""" onblur="if(this.value.trim()=="") this.value="-Select-"" onclick="this.select();" onkeyup="SearchText(this,' + options.rowId + ')" /></label></div>'
    return `<input type="text"  onkeydown="handleToggleOperationRslt(event, ${options.rowId})"  style='width:100%;'  oninput="handleDDLOperation(event, ${options.rowId})" id="DDLOperation-${options.rowId}">`
    //return '<div id="DDLOperation-' + options.rowId + '" ></div>'
}
function DDLOP_Type(cellvalue, options, rowObject) {
    var str = '<label class="custom-select">'
    str += ' <select id = "DDLOP_Type-' + options.rowId + '"  onchange="ChangeDDLOP_Type(this,' + options.rowId + ')"  style = "width: 80px;border: 1px solid Grey;" > '
    str += '    <option value=""></option> '
    if (rowObject.OP_Type == "MID LINE")
        str += '    <option value="MID LINE" selected="selected" >MID LINE</option> '
    else
        str += '    <option value="MID LINE">MID LINE</option> '

    if (rowObject.OP_Type == "END LINE")
        str += '    <option value="END LINE" selected="selected" >END LINE</option> '
    else
        str += '    <option value="END LINE">END LINE</option> '

    str += '    </select></label> ';
    return str;

}
function ChangeDDLOP_Type(thisval, RoID) {
    var OP_Type = $("#DDLOP_Type-" + RoID).find("option:selected").val();

    $('#OparationBreak').jqGrid('setCell', RoID, 'OP_Type', OP_Type)

    handleNextRowAutoFill(RoID)

}

function handleNextRowAutoFill(RoID) {
    let allRecordsOfOpGrid = jQuery("#OparationBreak").jqGrid('getGridParam', 'records');

    if ($('#DDLOperation-' + (RoID + 1)).val() == "") {
        $("#DDLParts-" + (RoID + 1)).val($("#DDLParts-" + RoID).find('option:selected').val())
        $("#DDLOP_Type-" + (RoID + 1)).val($("#DDLOP_Type-" + RoID).find('option:selected').val())
        $("#DDLMacType-" + (RoID + 1)).val($("#DDLMacType-" + RoID).find("option:selected").val());
        $("#DDLSPLAttach-" + (RoID + 1)).val($("#DDLSPLAttach-" + RoID).find("option:selected").val());
    }


    if (allRecordsOfOpGrid == RoID) {
        CopyNewRow(RoID)
        $(`#DDLOperation-${RoID + 1}`).val("")
    }


}

function ChangeOparation(thisVal, ID) {
    $("#TxtOp-" + ID).val($(thisVal).find('option:selected').val())
    $("#DDLOperation-" + ID).css('border', '1px solid Grey');

    if ($("#DDLParts-" + (parseFloat(ID) + 1)).find("option:selected").val() == "0") {
        $("#DDLParts-" + (parseFloat(ID) + 1)).val($("#DDLParts-" + ID).find("option:selected").val());
    }


}

function TextBoxSMV(cellvalue, options, rowObject) {

    return '<input type="text" id="TextBoxSMV-' + options.rowId + '" value="' + cellvalue + '" onkeyup="CalMC_SMV(this,' + options.rowId + ')" onkeypress="return restrictInput(this, event, integerOnly);" maxlength="5" style="width: 50px;border: 1px solid Grey;text-align:right" />';
}
function TextAct_Machine(cellvalue, options, rowObject) {
    //alert(rowObject.Act_Machine, cellvalue)
    return '<input type="text" id="TextAct_Machine-' + options.rowId + '" value="' + rowObject.Act_Machine + '" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="GridAct_Machine(this)" maxlength="5" style="width: 50px;border: 1px solid Grey;;text-align:right" />';
    //return '<input type="text" id="TextAct_Machine-' + options.rowId + '" value="' + cellvalue + '"  onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="Manual_Smv(this,' + options.rowId + ')" maxlength="5" style="width: 50px;border: 1px solid Grey;;text-align:right" />';
}
function TextBoxManual_SMV(cellvalue, options, rowObject) {
    return '<input type="text" id="TextBoxManual_SMV-' + options.rowId + '" value="' + cellvalue + '"  onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="Manual_Smv(this,' + options.rowId + ')" maxlength="5" style="width: 50px;border: 1px solid Grey;;text-align:right" />';
}
function TextBoxAct_Man(cellvalue, options, rowObject) {
    return '<input type="text" id="TextBoxAct_Man-' + options.rowId + '" value="' + cellvalue + '" onkeypress="return restrictInput(this, event, integerOnly);" onkeyup="Actman(this)" maxlength="5" style="width: 50px;border: 1px solid Grey;text-align:right" />';
}
function DDLMacType(cellvalue, options, rowObject) {
    return '<label class="custom-select"><select id="DDLMacType-' + options.rowId + '" onchange="ChangeDDLMacType(this,' + options.rowId + ')" style="width: 80px;border: 1px solid Grey;" class="DDLMacType" onblur="handleNextRowAutoFill(' + options.rowId + ')" ></select></label>';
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

    var SPLAttach = $("#DDLSPLAttach-" + (parseFloat(ID) + 1)).find("option:selected").val()

    if (SPLAttach == "" || SPLAttach == "0")
        $("#DDLSPLAttach-" + (parseFloat(ID) + 1)).val($("#DDLSPLAttach-" + ID).find("option:selected").val());
    handleNextRowAutoFill(ID)

}
function TextBoxRemarks(cellvalue, options, rowObject) {

    return '<input type="text" id="TextBoxRemarks-' + options.rowId + '" value="' + cellvalue + '" style="width: 84px;border: 1px solid Grey;;text-align:left" />';
}
////////
function Delete(cellvalue, options, rowObject) {
    return '<img src="/images/del.png" title="DELETE" onclick="DeleteRow(this,' + options.rowId + ')" />';
}
function DeleteRow(thisEl, Id) {
    $("#HDelete").val(Id);
    DeletePoppup();
    $("#btnPerYES").hide();
    $("#btnYES").show();
}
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
            , "Operation": $("#DDLOperation-" + CurrRow).val()//.jqxComboBox('val') //.find('option:selected').val()
            , "MacType": $("#DDLMacType-" + CurrRow).find('option:selected').val()
            , "SPLAttach": $("#DDLSPLAttach-" + CurrRow).find('option:selected').val()
            , "GroupSno": $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno')
            , "OP_Type": $('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type')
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
            , "Operation": $("#DDLOperation-" + CurrRow).val() //.find('option:selected').val()
            , "MacType": $("#DDLMacType-" + CurrRow).find('option:selected').val()
            , "SPLAttach": $("#DDLSPLAttach-" + CurrRow).find('option:selected').val()
            , "GroupSno": $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno')
            , "OP_Type": $('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type')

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

    var Operation = $("#DDLOperation-" + (CurrRow + 1)).val(); //.find('option:selected').val();

    var MacType = $("#DDLMacType-" + (CurrRow + 1)).find('option:selected').val();
    var SPLAttach = $("#DDLSPLAttach-" + (CurrRow + 1)).find('option:selected').val();
    var GroupSno = $('#OparationBreak').jqGrid('getCell', (CurrRow + 1), 'GroupSno');
    var OP = $('#TxtOp-' + (CurrRow + 1)).val();

    var OP_Type = $("#DDLOP_Type-" + (CurrRow + 1)).find('option:selected').val();

    $("#DDLOP_Type-" + (CurrRow + 1)).val($('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type')).find('option:selected');
    $('#OparationBreak').jqGrid('setCell', (CurrRow + 1), 'OP_Type', $('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type'));

    //$("#DDLOP_Type-" + (CurrRow + 1)).val($('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type')).find('option:selected');

    $("#TextBoxSMV-" + (CurrRow + 1)).val($("#TextBoxSMV-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow + 1), 'Req_Machine', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine'));



    $("#DDLOP_Type-" + CurrRow).val(OP_Type).find('option:selected');
    $('#OparationBreak').jqGrid('setCell', CurrRow, 'OP_Type', OP_Type);


    $("#TextAct_Machine-" + (CurrRow + 1)).val($("#TextAct_Machine-" + CurrRow).val());
    $("#TextBoxManual_SMV-" + (CurrRow + 1)).val($("#TextBoxManual_SMV-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow + 1), 'Req_Man', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man'));
    $("#TextBoxAct_Man-" + (CurrRow + 1)).val($("#TextBoxAct_Man-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow + 1), 'Pot_Cap', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Pot_Cap'));
    $("#TextBoxSPLAttach_Code-" + (CurrRow + 1)).val($("#TextBoxSPLAttach_Code-" + CurrRow).val());
    $("#TextBoxRemarks-" + (CurrRow + 1)).val($("#TextBoxRemarks-" + CurrRow).val());
    $("#TxtOp-" + (CurrRow + 1)).val($("#TxtOp-" + CurrRow).val());

    //  $("#DDLOperation-" + (CurrRow + 1)).val($("#DDLOperation-" + CurrRow).val());
    //$("#DDLOperation-" + (CurrRow + 1)).jqxComboBox('val', $("#DDLOperation-" + CurrRow).jqxComboBox('val'));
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
    let prevPartsValue = $("#DDLParts-" + (CurrRow)).find('option:selected').val();

    setTimeout(() => {
        $("#DDLParts-" + (CurrRow + 1)).val(prevPartsValue);
    }, 10)
    setTimeout(() => {

        $("#DDLParts-" + CurrRow).val(Parts);
    }, 10)

    //$("#DDLOperation-" + CurrRow).val(Operation).find('option:selected');
    if ($('#DDLOperation-' + (CurrRow + 1)).val() == "") {
        $('#DDLOperation-' + (CurrRow + 1)).val(Operation)
        $("#DDLOperation-" + (CurrRow)).val("")

        //    $("#DDLOP_Type-" + (CurrRow + 1)).val($("#DDLOP_Type-" + CurrRow).find('option:selected').val())

        //  $("#DDLOP_Type-" + (CurrRow)).val(0)

    }
    else if ($('#DDLOperation-' + (CurrRow + 1)).val() != "") {
        let currRowOpVal = $('#DDLOperation-' + (CurrRow)).val()
        let prevRowOpVal = $('#DDLOperation-' + (CurrRow + 1)).val()
        setTimeout(() => {
            $('#DDLOperation-' + (CurrRow + 1)).val(currRowOpVal)
        }, 10)
        setTimeout(() => {
            $("#DDLOperation-" + (CurrRow)).val(prevRowOpVal)
        }, 10)
        //  $("#DDLOP_Type-" + (CurrRow)).val(0)

    }
    //$("#DDLOperation-" + (CurrRow + 1)).val(Operation);
    //$("#DDLOperation-" + (CurrRow)).val("");




    $("#DDLMacType-" + CurrRow).val(MacType).find('option:selected');
    $("#DDLSPLAttach-" + CurrRow).val(SPLAttach).find('option:selected');

    //$("#DDLOP_Type-" + CurrRow).val(OP_Type).find('option:selected');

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
    //var Operation = $("#DDLOperation-" + (CurrRow - 1)).jqxComboBox('val'); //.find('option:selected').val();
    var Operation = $("#DDLOperation-" + (CurrRow)).val(); //.find('option:selected').val();

    var MacType = $("#DDLMacType-" + (CurrRow - 1)).find('option:selected').val();
    var SPLAttach = $("#DDLSPLAttach-" + (CurrRow - 1)).find('option:selected').val();
    var GroupSno = $('#OparationBreak').jqGrid('getCell', (CurrRow - 1), 'GroupSno');
    var OP = $('#TxtOp-' + (CurrRow - 1)).val();
    var OP_Type = $("#DDLOP_Type-" + (CurrRow - 1)).find('option:selected').val();

    $("#TextBoxSMV-" + (CurrRow - 1)).val($("#TextBoxSMV-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow - 1), 'Req_Machine', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine'));
    $('#OparationBreak').jqGrid('setCell', (CurrRow - 1), 'OP_Type', $('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type'));

    $("#TextAct_Machine-" + (CurrRow - 1)).val($("#TextAct_Machine-" + CurrRow).val());
    $("#TextBoxManual_SMV-" + (CurrRow - 1)).val($("#TextBoxManual_SMV-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow - 1), 'Req_Man', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man'));
    $("#TextBoxAct_Man-" + (CurrRow - 1)).val($("#TextBoxAct_Man-" + CurrRow).val());
    $('#OparationBreak').jqGrid('setCell', (CurrRow - 1), 'Pot_Cap', $('#OparationBreak').jqGrid('getCell', CurrRow, 'Pot_Cap'));
    $("#TextBoxSPLAttach_Code-" + (CurrRow - 1)).val($("#TextBoxSPLAttach_Code-" + CurrRow).val());
    $("#TextBoxRemarks-" + (CurrRow - 1)).val($("#TextBoxRemarks-" + CurrRow).val());
    $("#TxtOp-" + (CurrRow - 1)).val($("#TxtOp-" + CurrRow).val());



    //$("#DDLOP_Type-" + (CurrRow - 1)).val("").find('option:selected').val()).find('option:selected');
    $("#DDLOP_Type-" + (CurrRow - 1)).val($("#DDLOP_Type-" + CurrRow).find('option:selected').val()).find('option:selected');

    //    $("#DDLOperation-" + (CurrRow - 1)).val($("#DDLOperation-" + CurrRow).find('option:selected').val()).find('option:selected');
    $("#DDLOperation-" + (CurrRow - 1)).jqxComboBox('val', $("#DDLOperation-" + CurrRow).jqxComboBox('val'));
    $('#OparationBreak').jqGrid('setCell', (CurrRow), 'OP_Type', OP_Type);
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
    $("#DDLOP_Type-" + (CurrRow)).val(OP_Type).find('option:selected');

    let prevPartsValue = $("#DDLParts-" + CurrRow).find('option:selected').val();

    setTimeout(() => {
        $("#DDLParts-" + (CurrRow - 1)).val(prevPartsValue);
    }, 10)
    setTimeout(() => {

        $("#DDLParts-" + CurrRow).val(Parts).find('option:selected');
    }, 10)
    //$("#DDLOperation-" + CurrRow).val(Operation).find('option:selected');




    if ($('#DDLOperation-' + (CurrRow - 1)).val() == "") {
        $('#DDLOperation-' + (CurrRow - 1)).val(Operation)
        $("#DDLOperation-" + (CurrRow)).val("")

    }
    else if ($('#DDLOperation-' + (CurrRow - 1)).val() != "") {
        let currRowOpVal = $('#DDLOperation-' + (CurrRow)).val()
        let prevRowOpVal = $('#DDLOperation-' + (CurrRow - 1)).val()
        setTimeout(() => {
            $('#DDLOperation-' + (CurrRow - 1)).val(currRowOpVal)
        }, 10)
        setTimeout(() => {
            $("#DDLOperation-" + (CurrRow)).val(prevRowOpVal)
        }, 10)

    }


    //$('#DDLOperation-' + CurrRow - 1).val(Operation);
    //$('#DDLOperation-' + CurrRow).val("");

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
            , "Operation": $("#DDLOperation-" + CurrRow).val()//.jqxComboBox('val') //.find('option:selected').val()
            , "MacType": $("#DDLMacType-" + CurrRow).find('option:selected').val()
            , "SPLAttach": $("#DDLSPLAttach-" + CurrRow).find('option:selected').val()
            , "GroupSno": $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno')
            , "OP_Type": $('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type')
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
    //  ExpandDropdown("#DDLOperation-" + ID + "", "#TxtOp-" + ID + "")
    console.log(ID)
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
    $("#DDLGarment").attr('disabled', false);
    $("#txtEntryDate").attr('disabled', false);
    $("#txtsmv").attr('disabled', false);
    $("#txtEff").attr('disabled', false);
    $("#txtFactory").attr('disabled', false);
    $("#txtPreparedBy").attr('disabled', false);
    $("#txtNOofhrs").attr('disabled', false);
    $("#txtDailyTarget").attr('disabled', false);
    $("#txtTargethr").attr('disabled', false);
    $("#txtNoOfMC").attr('disabled', false);
    $("#txtNOHelper").attr('disabled', false);
    $("#txtPlannedMinutes").attr('disabled', false);
    $("#DDLOBStage").attr('disabled', false);
    $("#txtPerMinCost").attr('disabled', false);
    $("#txtTargetEff").attr('disabled', false);
    $("#txtTargetCost").attr('disabled', false);
    $("#txtTotal").attr('disabled', false);
    $("#txtTargetCostToMer").attr('disabled', false);


}
function HtmlEmpty() {
    $("#txtsmv").val('');
    $("#txtEff").val('100');
    //  $("#txtFactory").val('');
    //  $("#txtPreparedBy").val('');
    $("#txtNOofhrs").val('');
    $("#txtDailyTarget").val('');
    $("#txtNoOfMC").val('');
    $("#txtTargethr").val('');
    $("#txtNOHelper").val('');
    $("#txtPlannedMinutes").val('');
    $("#txtPerMinCost").val('1.2');
    $("#txtTargetEff").val('');
    $("#txtTargetCost").val('');

}
//// Save And Edit Process
function SaveMasterTaLine(type) {

    var UserName = $("#HUName").val()
    var Garment = $("#DDLGarment").find('option:selected').text();
    var TASrno = 0;
    if (type == "2") {
        TASrno = $("#HTASrno").val()
    } else {
        TASrno = $("#HTASrno").val() == "" ? "0" : $("#HTASrno").val();
    }
    var buyer = $("#DDLBuyer").find('option:selected').val();
    var style = $("#DDLStyle").find('option:selected').val();
    var compcode = $("#HCompcode").val()
    var SMV = $("#txtsmv").val() == "" ? "0" : $("#txtsmv").val()
    var Eff = $("#txtEff").val() == "" ? "0" : $("#txtEff").val()
    var DailyTarget = $("#txtDailyTarget").val() == "" ? "0" : $("#txtDailyTarget").val()
    var TargetHR = $("#txtTargethr").val() == "" ? "0" : $("#txtTargethr").val()
    var MachineCount = $("#txtNoOfMC").val() == "" ? "0" : $("#txtNoOfMC").val()
    var PlannedMinute = $("#txtPlannedMinutes").val() == "" ? "0" : $("#txtPlannedMinutes").val()
    var Helper = $("#txtNOHelper").val() == "" ? "0" : $("#txtNOHelper").val()
    var Entry_dt = $("#txtEntryDate").val() == "" ? "0" : $("#txtEntryDate").val()
    var Hours = $("#txtNOofhrs").val() == "" ? "0" : $("#txtNOofhrs").val()
    var Update_Dt = $("#txtEntryDate").val() == "" ? "" : $("#txtEntryDate").val()
    var OB_Stage = $("#DDLOBStage").find('option:selected').val();
    var Per_Min_Cost = $("#txtPerMinCost").val() == "" ? "0" : $("#txtPerMinCost").val()
    var TargetEff = $("#txtTargetEff").val() == "" ? "0" : $("#txtTargetEff").val()
    var TargetCost = $("#txtTargetCost").val() == "" ? "0" : $("#txtTargetCost").val()
    var Mer_TargetCost = $("#txtTargetCostToMer").val() == "" ? "0" : $("#txtTargetCostToMer").val()
    var OB_Final = $("#chkobcompleted").is(":checked") ? "Y" : "N"
    var OparationBreak_Cl = GetGridData();
    var ProcessFlow = GetGridProcessFlow();
    var ProcFlow = "";
    if (ProcessFlow.length == "0") {
        ProcFlow = "0";
    }
    //if (parseFloat(TargetEff) <= 20) {
    //    alert("Target Eff Can't less than 20");
    //    return;
    //}

    $.ajax({
        type: 'POST',
        url: URL + "/TALinePlanMaster",
        data: "{OparationBreak_Cl:" + JSON.stringify(OparationBreak_Cl) + ",ProcessFlow_cl:" + JSON.stringify(ProcessFlow) + ",Type:" + JSON.stringify(type) + ",TASrno:" + JSON.stringify(TASrno) + ",Garment:" + JSON.stringify(Garment) + ",UserName:" + JSON.stringify(UserName) + ",buyer:" + JSON.stringify(buyer) + ",style:" + JSON.stringify(style) + ",compcode:" + JSON.stringify(compcode) + ",SMV:" + JSON.stringify(SMV) + ",Eff:" + JSON.stringify(Eff) + ",DailyTarget:" + JSON.stringify(DailyTarget) + ",TargetHR:" + JSON.stringify(TargetHR) + ",MachineCount:" + JSON.stringify(MachineCount) + ",PlannedMinute:" + JSON.stringify(PlannedMinute) + ",Helper:" + JSON.stringify(Helper) + ",Entry_dt:" + JSON.stringify(Entry_dt) + ",Hours:" + JSON.stringify(Hours) + ",Update_Dt:" + JSON.stringify(Update_Dt) + ",OB_Stage:" + JSON.stringify(OB_Stage) + ",Per_Min_Cost:" + JSON.stringify(Per_Min_Cost) + ",TargetEff:" + JSON.stringify(TargetEff) + ",TargetCost:" + JSON.stringify(TargetCost) + ",OB_Final:" + JSON.stringify(OB_Final) + ",ProcFlow:" + JSON.stringify(ProcFlow)
            + ",Mer_TargetCost:" + JSON.stringify(Mer_TargetCost) + "}",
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
    var idDetails = jQuery("#OparationBreak").getDataIDs();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        GridJdata[Arrindex] = {
            "Sno": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Sno')
            , "Operation": $("#DDLOperation-" + CurrRow).val() //.find('option:selected').val()
            , "MacType": $("#DDLMacType-" + CurrRow).find('option:selected').val()
            , "Remarks": ($('#TextBoxRemarks-' + CurrRow).val() == "" ? "" : $('#TextBoxRemarks-' + CurrRow).val())
            , "SMV": ($('#TextBoxSMV-' + CurrRow).val() == "" ? "0" : $('#TextBoxSMV-' + CurrRow).val())
            , "Section": $("#DDLParts-" + CurrRow).find('option:selected').val()
            , "SPLAttach": $("#DDLSPLAttach-" + CurrRow).find('option:selected').val() == "0" ? "0" : $("#DDLSPLAttach-" + CurrRow).find('option:selected').val()
            , "Req_Machine": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Machine')
            , "Act_Machine": ($("#TextAct_Machine-" + CurrRow).val() == "" ? "0" : $("#TextAct_Machine-" + CurrRow).val())
            , "Manual_SMV": ($("#TextBoxManual_SMV-" + CurrRow).val() == "" ? "0" : $("#TextBoxManual_SMV-" + CurrRow).val())
            , "Req_Man": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Req_Man')
            , "Act_Man": ($("#TextBoxAct_Man-" + CurrRow).val() == "" ? "0" : $("#TextBoxAct_Man-" + CurrRow).val())
            , "Pot_Cap": $('#OparationBreak').jqGrid('getCell', CurrRow, 'Pot_Cap')
            , "SPLAttach_Code": ($("#TextBoxSPLAttach_Code-" + CurrRow).val() == "" ? "0" : $("#TextBoxSPLAttach_Code-" + CurrRow).val())
            , "GroupSno": $('#OparationBreak').jqGrid('getCell', CurrRow, 'GroupSno')
            , "OP_Type": $('#OparationBreak').jqGrid('getCell', CurrRow, 'OP_Type')

        }
        Arrindex += 1;
    }
    return GridJdata;

}
function GetGridProcessFlow() {

    var GridJdata = new Array();
    var idDetails = jQuery("#ProcessFlow").getDataIDs();
    var Arrindex = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        GridJdata[Arrindex] = {
            "Sno": $('#ProcessFlow').jqGrid('getCell', CurrRow, 'Sno')
            , "TASrno": ""
            , "JobCode": $("#DDLProcess-" + CurrRow).find('option:selected').val()
            , "TargetCost": ($('#TextCost-' + CurrRow).val() == "" ? "0" : $('#TextCost-' + CurrRow).val())
            , "Process_Final": $("#ProcessFinal").is(":checked") ? "Y" : "N"
        }
        Arrindex += 1;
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
var InCurrRow = 0;
function ButtonReadyEvent() {

    $("#HType").val(1);
    HtmlEmpty()
    // FieldDisableandEnable();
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
    BindOparationBreak();
    $('#DDLBuyer').find('option').remove();
    $('#DDLStyle').find('option').remove();
    $('#DDLGarment').find('option').remove();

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
    })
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
        BindOparationBreak();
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
    $("#btnProcesflow").click(function () {
        BtnClicked(this);
        var BuyreID = $("#DDLBuyer").find('option:selected').val();
        var BuyreIDT = $("#DDLBuyer").find('option:selected').text();
        if (BuyreID == "" || BuyreID == "0" || typeof BuyreID === "undefined") {
            alert("PLEASE SELECT BUYER")
            return;
        }
        var DDLStyle = $("#DDLStyle").find('option:selected').val();
        var DDLStyleT = $("#DDLStyle").find('option:selected').text();
        if (DDLStyle == "" || DDLStyle == "0") {
            alert("PLEASE SELECT STYLE")
            return;
        }
        $("#DivProcessflow").dialog({
            width: 500,
            height: 400,
            resizable: false,
            modal: true,
            autoOpen: false,
            position: ['center', 'center'],
            title: '<span style="padding-left: 27px;font-weight:bold">Process Flow<span>'
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        //blind,bounce,clip,drop,explode,fade,fold,,highlight,puff,pulsate,scale,shake,size,slide,transfer
        $('#DivProcessflow').dialog("option", "show", { effect: "puff", duration: 600 }).dialog("open");
        $("#lblBuyer").text(BuyreIDT);
        $("#lblStyleno").text(DDLStyleT);
        var idDetails = jQuery("#ProcessFlow").getDataIDs();
        if (idDetails.length == 0) {
            ProcessFlow();
        }

    })
    $("#btnRepresh").click(function () {
        BtnClicked(this);
        window.location.reload();
    })
    $("#btnPrint").click(function () {
        BtnClicked(this);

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


        var BuyreID = $("#DDLBuyer").find('option:selected').text();
        var DDLStyle = $("#DDLStyle").find('option:selected').text();
        var DDLGarment = $("#DDLGarment").find('option:selected').text();
        var Compcode = $("#HCompcode").val();
        var url = "/Production/Report/OperationBreakDownReport/DefaultPopup.aspx?Key_number=0&Compcode=" + Compcode + "&QBuyre=" + BuyreID + "&QStyle=" + DDLStyle + "&QGarment=" + DDLGarment + "";
        window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

    })
    $("#btnNo").click(function () {
        $('#DivDite').dialog("option", "hide", { effect: "drop", pieces: 20, duration: 600 }).dialog("close");
    })
    $("#btnYES").click(function () {
        var CopyFlag = $('#HCopyFlag').val();

        var HDelete = $("#HDelete").val();
        $('#OparationBreak').jqGrid('delRowData', HDelete);
        $('#DivDite').dialog("option", "hide", { effect: "drop", pieces: 20, duration: 600 }).dialog("close");
        var mydata = CreateDuplicatteCopy();
        $("#OparationBreak").jqGrid("clearGridData");
        for (var i = 1; i <= mydata.length; i++) {
            jQuery("#OparationBreak").jqGrid('addRowData', i, mydata[i - 1]);

        }

        BindDDlEdit(0, CopyFlag);
        // BindDDlEdit(ID, CopyFlag);
        CalculationMCSMV("", 0);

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
    })
    $("#btnViewSktch").click(function () {
        BtnClicked(this);
        
        var DDLBuyer = $("#DDLBuyer").find('option:selected').val();
        if (DDLBuyer == "0" || DDLBuyer == "-Select-") {
            alert("Please Select Buyer")
            return;
        }
        var DDLStyle = $("#DDLStyle").find('option:selected').val();
        if (DDLStyle == "0" || DDLStyle == "-Select-") {
            alert("Please Select Style")
            return;
        }

        var url = "/ExportOrder/UpDation/IEStyleSMVUpdation/StyleSMVPopup.aspx?Buyer=" + DDLBuyer + "&Style=" + DDLStyle + "&OBGarments=1";
        var $dialog = $('<div id="ifrmaAddMode" ></div>')
            .html('<iframe id="ifrmaAddMode" style="border: 0px; " src="' + url + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                height: 500,
                width: 560,
                title: '<label id="LblAddEdit" style="Padding-left:10px">View Sktch / Garments Pic</label>',
                id: "ifrmaAddMode",
            });
        $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

    })
    $("#BtnCopy").click(function () {
        var DDLBuyer = $("#DDLBuyer").find('option:selected').val();
        if (DDLBuyer == "0" || DDLBuyer == "-Select-") {
            alert("Please Select Buyer")
            return;
        }
        var DDLStyle = $("#DDLStyle").find('option:selected').val();
        if (DDLStyle == "0" || DDLStyle == "-Select-") {
            alert("Please Select Style")
            return;
        }
        BindBuyer(0, 1);

        $('#DivStyle').jqxComboBox({ source: null, placeHolder: 'Style', width: 235 });
        $('#DivGarment').jqxComboBox({ source: null, placeHolder: 'Garment', width: 235 });

        $('#DailogCopy').dialog({
            autoOpen: true,
            modal: true,
            height: 200,
            width: 330,
            title: 'Copy From ...',
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");


    });
    $('#DivBuyer').on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindCopyStyle();
            }
        }
    });
    $('#DivStyle').on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindCopyDESCRIPTION();
            }
        }
    });
    $('#btnCopyItems').click(function () {
        $('#HCopyFlag').val(1);
        GridPrintColor(1);
        TALinePlanMasterEdit(1);
        $('#DailogCopy').dialog('close');

    });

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
    BindOparationBreak();
    $("#HTASrno").val('')
    ProcessFlow();
    $('#DDLBuyer').find('option').remove();
    $('#DDLStyle').find('option').remove();
    $('#DDLGarment').find('option').remove();
}

function KeyupReadyEvent() {
    $("#txtPerMinCost").keyup(function () {
        $("#txtPerMinCost").css('border', '1px solid Grey')
        CalPerMinCost()
    })
    $("#txtTargetEff").keyup(function () {
        $("#txtTargetEff").css('border', '1px solid Grey')
        CalPerMinCost()
    })
    $("#txtNOofhrs").keyup(function () {
        $("#txtNOofhrs").css('border', '1px solid Grey')
        PlanningMinutes();
        DailyTargetCal();
        Effiance();
    })
    $("#txtNoOfMC").keyup(function () {
        $("#txtNoOfMC").css('border', '1px solid Grey')
        DailyTargetCal();
        Effiance();
    })
    $("#txtEff").keyup(function () {
        $("#txtEff").css('border', '1px solid Grey')
        DailyTargetCal();
        Effiance();
    })
    $("#txtTargetCostToMer").keyup(function () {
        $("#txtTargetCostToMer").css('border', '1px solid Grey')
    })
}
var Garment = 0;
function DDLChangeEvent() {
    
    $("#DDLBuyer").change(function () {
        BindStyle()
        $("#DDLBuyer").css('border', '1px solid Grey')
    })
    $("#DDLStyle").change(function () {
        $("#DDLStyle").css('border', '1px solid Grey')
        BindDESCRIPTION();
        Garment = 0;
    });
    $("#DDLGarment").change(function () {
        
        $("#DDLGarment").css('border', '1px solid Grey')
        Garment++;
        GridPrintColor(0);
        var Type = $("#HType").val();
        if (Type == "0") {
            BindOBStage(0);
        } else {

            if (Garment == "1") {
                InCurrRow = 12;
                jQuery("#OparationBreak").jqGrid('clearGridData');
                for (var J = 1; J <= InCurrRow; J++) {
                    var mydata = AddNewRowAddMode(J);
                    for (var i = 0; i <= mydata.length; i++)
                        jQuery("#OparationBreak").jqGrid('addRowData', i + J, mydata[i]);
                    BindDDlAdd(J);
                    DailyTargetCal();
                    Effiance()
                }
            }

        }


    })
    $("#DDLOBStage").change(function () {
        $("#DDLOBStage").css('border', '1px solid Grey')
        var Type = $("#HType").val();
        if (Type == "0") {
            TALinePlanMasterEdit();
        }
    })
}
function Validation(Type) {


    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    var DDLBuyer = $("#DDLBuyer").find('option:selected').val();
    if (DDLBuyer == "0" || DDLBuyer == "-Select-") {
        alert("Please Select Buyer")
        $("#DDLBuyer").css('border', '1px solid red')
        return;
    }
    var DDLStyle = $("#DDLStyle").find('option:selected').val();
    if (DDLStyle == "0" || DDLStyle == "-Select-") {
        alert("Please Select Style")
        $("#DDLStyle").css('border', '1px solid red')
        return;
    }
    var DDLGarment = $("#DDLGarment").find('option:selected').val();
    if (DDLGarment == "0" || DDLGarment == "-Select-") {
        alert("Please Select Garment")
        $("#DDLGarment").css('border', '1px solid red')
        return;
    }


    var txtsmv = $("#txtsmv").val();
    if (txtsmv == "" || parseFloat(txtsmv) == 0) {
        alert("Please Enter  SMV !");
        $('#txtsmv').focus();
        $("#txtsmv").css('border', '1px solid red')
        return;
    }
    else {
        $("#txtsmv").css('border', '1px solid gray')
    }



    var txtEff = $("#txtEff").val();
    if (txtEff == "" || parseFloat(txtEff) == 0) {
        alert("Please Enter  Efficiency !");
        $('#txtEff').focus();
        $("#txtEff").css('border', '1px solid red')
        return;
    }

    var txtNOofhrs = $("#txtNOofhrs").val();
    if (txtNOofhrs == "" || txtNOofhrs == "0") {
        alert("Please Enter  Hours");
        $('#txtNOofhrs').focus();
        $("#txtNOofhrs").css('border', '1px solid red')
        return;
    }

    var txtNoOfMC = $("#txtNoOfMC").val();
    if (txtNoOfMC == "" || txtNoOfMC == "0") {
        alert("Please Enter  Machine");
        $('#txtNoOfMC').focus();
        $("#txtNoOfMC").css('border', '1px solid red')
        return;
    }

    if (Type != "2") {
        var DDLOBStage = $("#DDLOBStage").find('option:selected').val();
        if (DDLOBStage == "0" || DDLOBStage == "") {
            alert("Please Select OB Stage")
            $("#DDLOBStage").css('border', '1px solid red')
            return;
        }
    }
    var txtPerMinCost = $("#txtPerMinCost").val();
    if (txtPerMinCost == "" || txtPerMinCost == "0") {
        alert("Please Enter  Per Min Cost");
        $('#txtPerMinCost').focus();
        $("#txtPerMinCost").css('border', '1px solid red')
        return;
    }
    //var txtTargetEff = $("#txtTargetEff").val();
    //if (txtTargetEff == "" || txtTargetEff == "0") {
    //    alert("Please Enter  Target Efficiency");
    //    $('#txtTargetEff').focus();
    //    $("#txtTargetEff").css('border', '1px solid red')
    //   // return;
    //}

    var TargetCost = $("#txtTargetCost").val();
    if (parseFloat(TargetCost) >= 500) {
        alert("Please Check Target Cost !");
        $('#txtTargetCost').focus();
        $("#txtTargetCost").css('border', '1px solid red')
        return;
    }


    //var txtTargetCostToMer = $("#txtTargetCostToMer").val();
    //if (txtTargetCostToMer == "" || txtTargetCostToMer == "0") {
    //    alert("Please Enter  Target Cost Given To Merchant");
    //    $('#txtTargetCostToMer').focus();
    //    $("#txtTargetCostToMer").css('border', '1px solid red')
    //    return;
    //}

    var idDetails = jQuery("#OparationBreak").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];
        var DDLParts = $("#DDLParts-" + CurrRow).find('option:selected').val();
        if (DDLParts == "0" || DDLParts == "-Select-") {
            alert("Please Select Parts")
            $("#DDLParts-" + CurrRow).css('border', '1px solid red')
            return;
        }
        var DDLOperation = $("#DDLOperation-" + CurrRow).find('option:selected').val();
        if (DDLOperation == "0" || DDLOperation == "-Select-") {
            $("#DDLOperation-" + CurrRow).css('border', '1px solid red')
            alert("Please Select Oparation")
            return;
        }
        var DDLMacType = $("#DDLMacType-" + CurrRow).find('option:selected').val();
        if (DDLMacType == "0" || DDLMacType == "-Select-") {
            $("#DDLMacType-" + CurrRow).css('border', '1px solid red')
            alert("Please Select Mac Type")
            return;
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

///Process Flow
function ProcessFlow() {
    var TASrno = "";
    if ($("#HType").val() == "0") {
        TASrno = $("#HTASrno").val();
    } else {
        TASrno = "";
    }
    var HCompcode = $("#HCompcode").val();

    $('#ProcessFlow').jqGrid('GridUnload')
    $("#ProcessFlow").jqGrid({
        url: URL + "/ProcessFlow",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { TASrno: TASrno, CompCode: HCompcode },
        colNames: ['Sr.No', 'Process', 'Target Cost', '', '', '', ''],
        colModel: [
            { name: 'Sno', index: 'Sno', align: 'Left', width: 50, },
            { name: 'Process', index: 'Process', align: 'Left', width: 220, formatter: DDLProcess },
            { name: 'Cost', index: 'Cost', align: 'Left', width: 100, formatter: TextCost },
            { name: 'JobCode', index: 'JobCode', align: 'Left', hidden: true, },
            { name: 'TargetCost', index: 'TargetCost', align: 'Left', hidden: true, },
            { name: 'CompCode', index: 'CompCode', align: 'Left', hidden: true, },
            { name: 'Process_Final', index: 'Process_Final', align: 'Left', hidden: true, },
        ],
        height: 200,
        width: 440,
        rowNum: 400,
        emptyrecords: 'Record Not Found',
        shrinkToFit: false,
        cmTemplate: { sortable: false },
        loadComplete: function () {
            BindProcess(0)

            $(".Cost").keydown(function (e) {

                if (e.which == 13) {
                    alert("dsd");
                }
            });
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
function DDLProcess(cellvalue, options, rowObject) {
    return '<select id="DDLProcess-' + options.rowId + '"  onchange="ChangeDDLProcess(this,' + options.rowId
        + ')"  style="width: 215px;border: 1px solid Grey;" class="DDLProcess"></select>';
}
function TextCost(cellvalue, options, rowObject) {
    return '<input type="text" onkeydown="return CostKeyPress(this, event,' + options.rowId + ')" id="TextCost-' + options.rowId + '" value="' + cellvalue
        + '" maxlength="5" style="width: 84px; border: 1px solid Grey; text-align:right;" onkeypress="return restrictInput(this, event, integerOnly);" />';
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
function ExpandDropdown(DDlCtrl, TxtCtrl) {
    $(document).click(function (e) {
        $("#Clone1").remove();
    });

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
            width: $target.outerWidth() + 200,
            height: "300px"
        }).attr('size', $clone.find('option').length > 10 ? 10 : $clone.find('option').length).change(function (e) {
            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            $clone.remove();
            $(TxtCtrl).focus();
            return false;

        }).on('click blur', function () {
            $clone.remove();
        }).on('click', function () {
            $clone.remove();
        }).on('click keypress', function (e) {

            $target.val($clone.val());
            $(TxtCtrl).val($clone.find('option:selected').text());
            $clone.remove();
            $(TxtCtrl).focus();
            return false;
        });
        $('body').append($clone);

        // $clone.focus();

        if ($(TxtCtrl).val() == '') {
            $("#Clone1").remove();
        }

    }, 100);
}


function IE_TargetCost() {
    var Total = $("#txtTotal").val();
    $.ajax(
        {
            type: "GET",
            url: URL + "/IE_TargetCost",
            contentType: "application/json; charset=utf-8",
            data: { Total: JSON.stringify(Total) },
            dataType: "json",
            success: function (response) {
                $.each(response.d, function () {
                    $("#txtTargetCostToMer").val(response.d);
                });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function BtnClicked(Ctrl) {
    $('.btnNewHighlighted').removeClass('btnNewHighlighted').addClass('ButtonNormal');
    $(Ctrl).removeClass('ButtonNormal').addClass('btnNewHighlighted');
}
function BindCopyStyle() {

    var BuyreID = 0;
    if ($("#DivBuyer").jqxComboBox('getSelectedItem') != null) {
        BuyreID = $("#DivBuyer").jqxComboBox('val');
        if (typeof BuyreID === "undefined") {
            BuyreID = 0;
        }
    }

    var Type = 0;
    var HCompcode = $("#HCompcode").val();



    $.ajax(
        {
            type: "GET",
            url: URL + "/BindStyle",
            contentType: "application/json; charset=utf-8",
            data: { Type: JSON.stringify(Type), BuyerID: JSON.stringify(BuyreID), CompCode: JSON.stringify(HCompcode) },
            dataType: "json",
            success: function (response) {
                var sou = response.d;
                $('#DivStyle').jqxComboBox({ selectedIndex: -1, source: sou, dropDownHeight: 300, dropDownWidth: 250, displayMember: "VALUES", valueMember: "IDVAL", width: 235, height: 25, placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function BindCopyDESCRIPTION() {
    var BuyreID = 0;
    if ($("#DivBuyer").jqxComboBox('getSelectedItem') != null) {
        BuyreID = $("#DivBuyer").jqxComboBox('val');
        if (typeof BuyreID === "undefined") {
            BuyreID = 0;
        }
    }

    var DDLStyle = 0;
    if ($("#DivStyle").jqxComboBox('getSelectedItem') != null) {
        DDLStyle = $("#DivStyle").jqxComboBox('val');
        if (typeof DDLStyle === "undefined") {
            DDLStyle = 0;
        }
    }

    var Type = 0;
    var HCompcode = $("#HCompcode").val();


    $.ajax(
        {
            type: "GET",
            url: URL + "/BindDESCRIPTION",
            contentType: "application/json; charset=utf-8",
            data: { Type: JSON.stringify(Type), BuyerID: JSON.stringify(BuyreID), StyleID: JSON.stringify(DDLStyle), CompCode: JSON.stringify(HCompcode) },
            dataType: "json",
            success: function (response) {
                var sou = response.d;
                $('#DivGarment').jqxComboBox({ selectedIndex: -1, source: sou, dropDownHeight: 300, dropDownWidth: 250, displayMember: "VALUES", valueMember: "IDVAL", width: 235, height: 25, placeHolder: 'Style ...', searchMode: 'containsignorecase', autoComplete: true });

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}


function handleDDLOperation(event, rowId) {
    //let ddlOpInp = document.getElementById(`DDLOperationInp-${rowId}`)  

    //console.log(event, rowId)
    //OperationName: SearchText,
    //    DeptID: 5,
    //    opid: $("#HOPID").val()
    //Bindoperation(event.target.value, rowId)

    fetch(`http://192.168.41.19:93/Api/Operation/GetOperation?OperationName=${event.target.value}&DeptID=5&opid=${$("#HOPID").val()}`)
        .then(res => res.json())
        .then(data => {

            let newDataArr = [...data]
            let newResltDDL = document.createElement("ul")
            newResltDDL.style.height = "150px";
            newResltDDL.style.overflowY = "scroll";
            newResltDDL.style.zIndex = 200;
            newResltDDL.style.padding = "0 4px";
            newResltDDL.style.boxShadow = "0px 0px 10px 0px #b3b3b3";
            newResltDDL.style.borderRadius = "4px";
            newResltDDL.style.margin = 0;
            newResltDDL.setAttribute("id", `operationResltDDL-${rowId}`)
            newResltDDL.setAttribute("class", `operationDataList`)
            newResltDDL.style.position = "absolute";
            newResltDDL.style.backgroundColor = "white";
            newResltDDL.innerHTML = newDataArr.map((el) => {
                let matchedString = new RegExp(event.target.value.toUpperCase(), "gi")
                let newString = el.DataValue.toUpperCase().replace(matchedString, `<span style="color:#12A1D1; font-weight: 600">${event.target.value.toUpperCase()}</span>`)
                return `<li  class="hoveredLi"  onclick="handleSelectedOperation('${rowId}', '${el.DataID}', '${el.DataValue}')" style="list-style:none; cursor: pointer" data-id="${el.DataID}" data-value="${el.DataValue}">${newString}</li>`
            }).join("")

            let ddlOpInp = document.getElementById(`DDLOperation-${rowId}`)
            let ddlOpRslt = document.getElementById(`operationResltDDL-${rowId}`)


            if (ddlOpRslt != null) {

                ddlOpInp.parentElement.replaceChild(newResltDDL, ddlOpInp.parentElement.lastChild)
            }
            if (ddlOpRslt == null) {
                ddlOpInp.parentElement.appendChild(newResltDDL)
            }
            if (event.target.value == "") {
                newResltDDL.style.display = "none"
            } else {
                newResltDDL.style.display = "block"

            }

        })

    setTimeout(() => {
        let resltListContainer = document.getElementById(`operationResltDDL-${rowId}`)
        let allLis = resltListContainer.querySelectorAll("li")

        allLis[index] ?.classList ?.add("active")

       
    }, 400)

    index = 0





}


function handleSelectedOperation(rowId, dataId, dataValue) {
    let ddlOpInp = document.getElementById(`DDLOperation-${rowId}`)
    ddlOpInp.value = dataValue
    $('#OparationBreak').jqGrid('setCell', rowId, 'Operation', dataValue)
    $(`#operationResltDDL-${rowId}`).hide()
    index = 0
}


function handleToggleOperationRslt(event, rowId) {
    let resltListContainer = document.getElementById(`operationResltDDL-${rowId}`)
    let allLis = resltListContainer.querySelectorAll("li")

    allLis[index] ?.classList ?.add("active")
        if (event.key == "ArrowUp") {
        resltListContainer.scroll({
            top: resltListContainer.scrollTop - 21,
        })
        if (index <= 0) {
            index = 0
        } else {
            index = index - 1
        }

        allLis[index] ?.classList ?.add("active")
            allLis[index + 1] ?.classList ?.remove("active")
            
        }
    else if (event.key == "ArrowDown") {
        resltListContainer.scroll({
            top: resltListContainer.scrollTop + 21
        })

        if (index >= allLis.length - 1) {
            index = allLis.length - 1
        } else {

            index = index + 1
        }
        allLis[index] ?.classList ?.add("active")
            allLis[index - 1] ?.classList ?.remove("active")

    }
    if (event.key == "Enter") {
        if (allLis.length > 0) {
            let selectedEl = allLis[index]
            event.target.value = selectedEl.getAttribute("data-value")
            ChangeDDLOP_Type("", rowId)
            $('#OparationBreak').jqGrid('setCell', rowId, 'Operation', selectedEl.getAttribute("data-value"))
            event.target.setAttribute("data-id", selectedEl.getAttribute("data-id"))
            event.target.setAttribute("data-text", selectedEl.getAttribute("data-value"))
            $(`#operationResltDDL-${rowId}`).hide()
            index = 0
        }
        else {
            event.preventDefault()
            confirmDialog(rowId)

        }


    }
}

function confirmDialog(rowId) {
    var Operation = $(`#DDLOperation-${rowId}`).val();// this.value; 
    $('#Lblmsg').text('Do want to add new operation : ' + Operation);

    $("#Dvconfirmdialog").dialog({
        title: "Warning !",
        width: 260,
        height: 140,
        resizable: false,
        modal: true,
        autoOpen: false,
        buttons: {
            "Confirm": function (e) {


                IE_Operation(rowId, Operation);
                $('#Dvconfirmdialog').dialog("close");
            },
            "Cancel": function () {
                $('#Dvconfirmdialog').dialog("close");
                return false;
            }
        }, position: ['center', 'center']
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    $('#Dvconfirmdialog').dialog("open");
}

window.handleDDLOperation = handleDDLOperation
//window.handleNextRowAutoFill = handleNextRowAutoFill
window.handleSelectedOperation = handleSelectedOperation

window.handleToggleOperationRslt = handleToggleOperationRslt