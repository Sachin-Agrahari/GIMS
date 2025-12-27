var URL = "ProcessFlow.aspx";
var countdelItem = 0;
$(document).ready(function () {
    BindProcess();
    BindKeyNumber();
    BindGrid();

    BindDependent();
    // setTimeout(function () {
    SelectDependent();
    // }, 5000);
    $("#btnAdd").click(function () {
        if (ValidateShipment(0) == true) {
            alert('Can`t be enter another process after add shipment Order !')
            return;
        }
        AddRow();
    });

    $("#btnSave").click(function () {
        if (validateSave() == false)
            return;
        if (ValidateShipment(1) == false)
            return;

        SaveProcessFlow();
    });

    $('#btnRefresh').click(function () {
        location.reload();
    });
    $('#btnClose').click(function () {
        window.close();
    });
    $("#DDLKeyNo").change(function () {
        if ($("#DDLKeyNo option:selected").val() == "1") {
            $("#btnSave").attr('Disabled', 'Disabled');
            $("#btnSave").removeClass('Button');
            $("#btnSave").addClass('DisableButton');
        }
        else {
            $("#btnSave").attr('Disabled', false);
            $("#btnSave").removeClass('DisableButton');
            $("#btnSave").addClass('Button');
        }
        BindGrid();
        BindDependent();
        // setTimeout(function () {
        SelectDependent();s
    });

    $(document).on('click', 'img.removebutton', function () {

   
        //$(this).closest('tr').remove();
        //return false;

        var ctrlId = $(this).attr('id');
        $("#Confirmdialog").data('CurrentCTRL', ctrlId);
        $("#Confirmdialog").dialog("open").prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });

    $("#Confirmdialog").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        buttons: {
            "Confirm": function () {

                var CurrentCTRL = $("#Confirmdialog").data('CurrentCTRL');
                $("#" + CurrentCTRL).closest('tr').remove();
                countdelItem += 1;
                $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");
            },
            "Cancel": function () {
                $(this).dialog("option", "hide", { effect: "explode", duration: 500 }).dialog("close");

            }
        }
    });
});

function OnLoadEvent(Buyer, style, BuyerName, StyleNo) {
    $("#HBuyer").val(Buyer);
    $("#HStyle").val(style);
    $("#HBuyerName").val(BuyerName);
    $("#HStyleNO").val(StyleNo);
    $("#Lblbuyer").text(BuyerName);
    $("#LblStyle").text(StyleNo);

}
function BindGrid() {
    $("#TblProcessFlow").find("tr:gt(0)").remove();

    var style = $("#HStyle").val();
    var KeyNo = $("#DDLKeyNo option:selected").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMainTable",
        contentType: "application/json; charset=utf-8",
        data: { style: JSON.stringify(style), Key_Number: JSON.stringify(KeyNo) },
        dataType: "json",
        async: false,
        success: function (response) {
            var StrTable = '';
            var RowNo = 1;

            if (response.d.length == "0")
                AddRow();

            $.each(response.d, function () {

                StrTable += '<tr>';
                StrTable += '<td style="text-align:right"><label id="LblRowNo-' + RowNo + '">' + this.RowNo + ' </label><input type="hidden" id="HProcessId-' + RowNo + '" value=' + this.ProcessId + '> </td>';
                StrTable += '<td><label id="LblProcess-' + RowNo + '">' + this.Process + ' </label> </td>';
                StrTable += '<td style="text-align:right"><label id="LblTargetCost-' + RowNo + '">' + this.TargetCost + ' </label> </td>';
                if (this.ProcessId == "2")
                    StrTable += '<td> </td>';
                else
                    StrTable += '<td><select id="DDLDependentProcess-' + RowNo + '" class="CDependDDL MDropDown"> </select> <input type="hidden" id="HDependent-' + RowNo + '" value=' + this.Dependent + '> </td>';
                if (this.ProcessId == "2")
                    StrTable += '<td> </td>';
                else
                    StrTable += '<td><img src="../../../images/Delete.png" alt="Del" height=20px width=20px id="DelRow-' + RowNo + '" class="removebutton" title="Delete current Row" /> </td>';

                StrTable += '</tr>';

                RowNo += 1;
            });

            $("#TblProcessFlow").append(StrTable);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindDependent() {

    $('.CDependDDL').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDependantDropdown",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {

            $('.CDependDDL').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('.CDependDDL').append($("<option></option>").attr("value", this.Id).text(this.Process));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindProcess() {

    $('#DDLProcess').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindProcessDropdown",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {

            $('#DDLProcess').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                if (this.Id == 2)
                    $('#DDLProcess').append($("<option selected=selected></option>").attr("value", this.Id).text(this.Process));
                else
                    $('#DDLProcess').append($("<option></option>").attr("value", this.Id).text(this.Process));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function AddRow() {
    var StrTable = "";
    var CurrentRow = $('#TblProcessFlow tr').length;

    var Process = $("#DDLProcess option:selected").val();
    if (Process == 0) {
        alert('Please select Process !');
        return;
    }
    if (ValidateDuplicate() == false) {
        alert('Record already exists !');
        return;
    }

    StrTable += '<tr>';
    StrTable += '<td style="text-align:right"><label id="LblRowNo-' + CurrentRow + '">' + CurrentRow + ' </label><input type="hidden" id="HProcessId-' + CurrentRow + '" value=' + $("#DDLProcess option:selected").val() + '> </td>';
    StrTable += '<td><label id="LblProcess-' + CurrentRow + '">' + $("#DDLProcess option:selected").text() + ' </label> </td>';
    StrTable += '<td style="text-align:right"><label id="LblTargetCost-' + CurrentRow + '">' + $("#TxtTargetCost").val() + ' </label> </td>';
    if ($("#DDLProcess option:selected").val() == "2")
        StrTable += '<td> </td>';
    else
        StrTable += '<td><select id="DDLDependentProcess-' + CurrentRow + '" class="CDependDDL MDropDown"> </select> </td>';

    if ($("#DDLProcess option:selected").val() == "2")
        StrTable += '<td> </td>';
    else
        StrTable += '<td><img src="../../../images/Delete.png" alt="Del" height=20px width=20px id="DelRow-' + CurrentRow + '" class="removebutton" title="Delete current Row" /> </td>';


    StrTable += '</tr>';

    $("#TblProcessFlow").append(StrTable);

    $('#DDLDependentProcess-' + CurrentRow).append($('#DDLDepProcessBind').html());

}
function ValidateDuplicate() {
    var CountRow = $('#TblProcessFlow tr').length;
    for (var j = 1; j <= CountRow; j++) {
        var gridProcessId = $("#HProcessId-" + j).val();
        var NewProcessId = $("#DDLProcess option:selected").val();

        if (gridProcessId == NewProcessId) {
            return false;
        }
    }
}
function SaveProcessFlow() {
    var GridJdata = GetGridValue();
    $.ajax({
        type: 'POST',
        url: URL + "/SaveProcessFlow",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + ",KeyNo:" + JSON.stringify($("#DDLKeyNo option:selected").text()) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function () {
            alert('Record Saved successfully !');
        }
    });
}
function GetGridValue() {
    var Arrindex = 0;
    var GridJdata = new Array();

    var CountRow = $('#TblProcessFlow tr').length + countdelItem;

    var depenprocess = "";
    for (var j = 1; j < CountRow; j++) {
        if (j > 1)
            depenprocess = $("#DDLDependentProcess-" + j + " option:selected").val();

        if ($('#LblRowNo-' + j).text() == "") {
            continue;
        }

        GridJdata[Arrindex] = {
            "RowNo": $('#LblRowNo-' + j).text()
           , "ProcessId": $('#HProcessId-' + j).val()
           , "Process": $('#LblProcess-' + j).text()
           , "TargetCost": $('#LblTargetCost-' + j).text()
           , "DependantProcess": depenprocess
           , "Style": $("#HStyle").val()
           , "Key_Number": $("#DDLKeyNo option:selected").text()

        }
        Arrindex += 1;
    }

    return GridJdata;

}
function BindKeyNumber() {

    $('#DDLKeyNo').find('option').remove();
    var style = $("#HStyle").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindKeyNoDropdown",
        contentType: "application/json; charset=utf-8",
        data: { Style: JSON.stringify(style) },
        dataType: "json",
        async: false,
        success: function (response) {

            if (response.d.length > 1)
                $('#DDLKeyNo').append($("<option selected='true'></option>").attr("value", "").text("-Select-"));

            $.each(response.d, function () {
                $('#DDLKeyNo').append($("<option></option>").attr("value", this.ShippedStatus).text(this.KeyNO));
            });

            if (response.d.length <= 1) {
              
                if ($("#DDLKeyNo option:selected").val() == "1" || typeof $("#DDLKeyNo option:selected").val() === "undefined") {
                    $("#btnSave").attr('Disabled', 'Disabled');
                    $("#btnSave").removeClass('Button');
                    $("#btnSave").addClass('DisableButton');
                }     
            }
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function validateSave() {
    var KeyNo = $("#DDLKeyNo option:selected").val();
    if (KeyNo == "") {
        alert('Please select Key Number !');
        return false;
    }
    var CountRow = $('#TblProcessFlow tr').length + countdelItem;
    for (var j = 2; j < CountRow; j++) {
        if ($('#LblRowNo-' + j).text() == "") {
            continue;
        }

        var depenprocess = $("#DDLDependentProcess-" + j + " option:selected").val();
        if (depenprocess == "0") {
            alert('Please Select All Dependent Process!');
            return false;
        }

    }


}
function ValidateShipment(save) {
    var CountRow = $('#TblProcessFlow tr').length + countdelItem;
    var CheckShipment = 0;
    for (var j = 1; j < CountRow; j++) {
        if ($('#LblRowNo-' + j).text() == "") {
            continue;
        }
        var ProcessId = $("#HProcessId-" + j).val();
        if (ProcessId == "31")
            CheckShipment = 1;
    }
    if (save == 1) {
        if (CheckShipment == 0) {
            alert('Please select Shipment Order !');
            return false;
        }
    }
    if (save == 0) {
        if (CheckShipment == 1) {
            return true;
        }
    }
}
function SelectDependent() {
    var CountRow = $('#TblProcessFlow tr').length;
    for (var j = 2; j < CountRow; j++) {
        var Depvalue = $("#HDependent-" + j).val();
        $("#DDLDependentProcess-" + j).val(Depvalue).attr("selected", "selected");
    }
}
