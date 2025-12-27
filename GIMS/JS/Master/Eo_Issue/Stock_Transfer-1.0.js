var URL = "Stock_Transfer.aspx";
$(document).ready(function () {
    FBindBuyer();
    TBindBuyer();

    $("#FDDLBuyer").change(function () {
        $("#FlblKeynu").text('');
        $("#Key1").css('display', 'block')
        FDDLStyle();
    })
    $("#TDDLBuyer").change(function () {
        $("#TlblKeynu").text('');
        $("#Key2").css('display', 'block')
        TDDLStyle();
    })
    $("#FDDLStyle").change(function () {

        var FStyle = $(this).find("Option:selected").val();
        var TStyle = $("#TDDLStyle").find("Option:selected").val();
        if (FStyle == TStyle) {
            alert("Please select another  Style")
            $('#FDDLStyle option:eq(0)').attr('selected', 'selected');
            $("#FlblKeynu").text('');
            $("#Key1").css('display', 'block')
        }
        FDDLKeyNumber();
        BindMGrid(FStyle,'');


    })
    $("#TDDLStyle").change(function () {

        var TStyle = $(this).find("Option:selected").val();
        var FStyle = $("#FDDLStyle").find("Option:selected").val();
        if (FStyle == TStyle) {
            alert("Please select anthor  Style")
            $('#TDDLStyle option:eq(0)').attr('selected', 'selected');
            $("#TlblKeynu").text('');
            $("#Key2").css('display', 'block')
        }
        TDDLKeyNumber();
    })

    $("#FDDLKeyNumber").change(function () {
        var FStyle = $("#FDDLStyle").find("Option:selected").val();
        var FDDLKeyNumber = $("#FDDLKeyNumber").find("Option:selected").val();
        BindMGrid(FStyle, FDDLKeyNumber)
    })

    $("#btnSave").click(function () {
        var FStyle = $("#FDDLStyle").find("Option:selected").val();
        if (FStyle == 0) {
            alert("Please Select from Style")
            return;
        }
        var TStyle = $("#TDDLStyle").find("Option:selected").val();
        if (TStyle == 0) {

            alert("Please Select To Style")
            return;
        }
        var FKey = $("#FDDLKeyNumber").find("Option:selected").val();
        if (FKey == 0) {
            alert("Please Select from Key number")
            return;
        }
        var TKey = $("#TDDLKeyNumber").find("Option:selected").val();
        if (TKey == 0) {
            alert("Please Select To Key number")
            return;
        }
        Validate();
    })

    $("#dialog").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        show: 'blind',
        hide: 'blind',
        //  width: 400,

        buttons: {
            "Confirm": function () {
                var id = $("#dialog").data('CurrentId');
                var RowNo = $("#dialog").data('RowNo');
                Delete(id, RowNo);
            },
            "Cancel": function () {
                $(this).dialog("close");
            }
        }
    });
})

function FBindBuyer() {

    $('#FDDLBuyer').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMBuyer",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#FDDLBuyer').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#FDDLBuyer').append($("<option></option>").attr("value", this.BuyerID).text(this.BuyerName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function TBindBuyer() {

    $('#TDDLBuyer').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMBuyer",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#TDDLBuyer').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#TDDLBuyer').append($("<option></option>").attr("value", this.BuyerID).text(this.BuyerName));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function FDDLStyle() {

    $('#FDDLStyle').find('option').remove();
    var JTDDLBuyer = $("#FDDLBuyer").find("Option:selected").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMStyle",

        contentType: "application/json; charset=utf-8",
        data: { Buyerid: JSON.stringify(JTDDLBuyer) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#FDDLStyle').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#FDDLStyle').append($("<option></option>").attr("value", this.StyleId).text(this.STYLENO));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function TDDLStyle() {

    $('#TDDLStyle').find('option').remove();
    var JTDDLBuyer = $("#TDDLBuyer").find("Option:selected").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMStyle",

        contentType: "application/json; charset=utf-8",
        data: { Buyerid: JSON.stringify(JTDDLBuyer) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#TDDLStyle').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#TDDLStyle').append($("<option></option>").attr("value", this.StyleId).text(this.STYLENO));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function FDDLKeyNumber() {

    $('#FDDLKeyNumber').find('option').remove();
    var JTDDLStyle = $("#FDDLStyle").find("Option:selected").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMKeyNumber",
        contentType: "application/json; charset=utf-8",
        data: { StyleID: JSON.stringify(JTDDLStyle) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#FDDLKeyNumber').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                //if (response.d.length > 1) {
                // $('#FlblKeynu').css('display', 'none')
                //  $('#Key1').css('display', 'block')
                $('#FDDLKeyNumber').append($("<option></option>").attr("value", this.Keynumber).text(this.Keynumber));
                // } else {
                // $('#Key1').css('display', 'none')
                //$('#FlblKeynu').css('display', 'block')
                // $("#TlblKeynu").text(this.Keynumber)
                // $("#FlblKeynu").text(this.Keynumber)
                // }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function TDDLKeyNumber() {

    $('#TDDLKeyNumber').find('option').remove();
    var JTDDLStyle = $("#TDDLStyle").find("Option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMKeyNumber",

        contentType: "application/json; charset=utf-8",
        data: { StyleID: JSON.stringify(JTDDLStyle) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#TDDLKeyNumber').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                // if (response.d.length > 1) {
                // $('#TlblKeynu').css('display', 'none')
                //$('#Key1').css('display', 'block')
                $('#TDDLKeyNumber').append($("<option></option>").attr("value", this.Keynumber).text(this.Keynumber));
                //  } else {
                //   $('#Key2').css('display', 'none')
                //  $('#TlblKeynu').css('display', 'block')
                //  $("#TlblKeynu").text(this.Keynumber)
                //  }
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Save() {

    var FDDLKeyNumber = $("#FDDLKeyNumber").length;
    var TDDLKeyNumber = $("#TDDLKeyNumber").length;
    var JFkeynumabr = $("#FDDLKeyNumber").find("Option:selected").val();
    var JTkeynumber = $("#TDDLKeyNumber").find("Option:selected").val();
    var JFStyle = $("#FDDLStyle").find("Option:selected").val();
    var JTStyle = $("#TDDLStyle").find("Option:selected").val();
    //if (FDDLKeyNumber > 1) {
    //    JFkeynumabr = $("#FDDLKeyNumber").find("Option:selected").val();
    //} else {
    //    JFkeynumabr = $("#FlblKeynu").text();
    //}
    //var JTStyle = $("#TDDLStyle").find("Option:selected").val();
    //if (TDDLKeyNumber > 1) {
    //    JTkeynumber = $("#TDDLKeyNumber").find("Option:selected").val();
    //} else {
    //    JTkeynumber = $("#TlblKeynu").text();
    //}

    $.ajax({
        type: 'POST',
        url: URL + "/SavedStackTransFer",
        data: "{FStyle:" + JSON.stringify(JFStyle) + ",FKeynumber:" + JSON.stringify(JFkeynumabr)
            + ",TStyle:" + JSON.stringify(JTStyle) + ",TKeynumber:" + JSON.stringify(JTkeynumber) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert("Record saved Sucessfully !");
                //$("#FDDLBuyer").val(0).attr('selected', 'selected');
                $("#TDDLBuyer").val(0).attr('selected', 'selected');
                $("#TDDLStyle").val(0).attr('selected', 'selected');
                $("#TDDLKeyNumber").val(0).attr('selected', 'selected');
                BindMGrid(JFStyle, JFkeynumabr);
                //$("#FDDLStyle").val(0).attr('selected', 'selected');              
                //$("#FDDLKeyNumber").val(0).attr('selected', 'selected');
               

                //$("#Key1").css('display', 'block')
                //$("#Key2").css('display', 'block')
                //$("#FlblKeynu").css('display', 'none')
                //$("#TlblKeynu").css('display', 'none')
                //$("#FDDLKeyNumber").css('display', 'block')
                //$("#TDDLKeyNumber").css('display', 'block')

            }
            else {
                alert("Some Error occur !");
            }
        }

    });
}

function BindMGrid(FStyle, FDDLKeyNumber) {
    $("#BindGrid").find("tr:gt(0)").remove();
    var StrTable = "";
    var RowNo = 0;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMGrid",
        contentType: "application/json; charset=utf-8",
        data: {
            FTStyle: JSON.stringify(FStyle), FKeynumber: JSON.stringify(FDDLKeyNumber),
        },
        dataType: "json",
        async: false,
        success: function (response) {

            var id = 0;
            $("#BindGrid").css('display', 'block')
            $.each(response.d, function () {
                id++;
                StrTable += '<tr id="tr-' + id + '"><td><label id="lblFStyle-' + id + '">' + this.FStyle + '</label></td><td><label id="lblFKeynum' + id + '">' + this.FKeynumber + '</label></td><td><label id="lblTStyle' + id + '">' + this.TStyle + '</label></td><td><label id="lblTKeynum' + id + '">' + this.TKeynumber + '</label></td><td><img src="../../../../images/Delete.png" style="width:14px;height:14px" id="Del' + id + '" onClick="DeleteRow(' + this.ID + ',' + id + ')"/><input type="hidden" id="DelID-' + id + '" value="' + this.ID + '" /></td></tr>';
            });
            $("#BindGrid").append(StrTable);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function DeleteRow(id, RowNo) {
    $("#dialog").data('CurrentId', id);
    $("#dialog").data('RowNo', RowNo);
    $("#dialog").dialog("open");
}

function Delete(id, RowNo) {

    $.ajax({
        type: 'POST',
        url: URL + "/Delete",
        data: "{RowId:" + JSON.stringify(id) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert("Record Delete Sucessfully !");
                $('#tr-' + RowNo).remove();
                $("#dialog").dialog("close");
            }
            else {
                alert("Some Error occur !");
            }
        }

    });
}

function Validate() {

    var JFkeynumabr = $("#FDDLKeyNumber").find("Option:selected").val();
    var JTkeynumber = $("#TDDLKeyNumber").find("Option:selected").val();
    var JFStyle = $("#FDDLStyle").find("Option:selected").val();
    var JTStyle = $("#TDDLStyle").find("Option:selected").val();

    $.ajax({
        type: 'POST',
        url: URL + "/ValidateRecord",
        data: "{FStyle:" + JSON.stringify(JFStyle) + ",FKeynumber:" + JSON.stringify(JFkeynumabr)
            + ",TStyle:" + JSON.stringify(JTStyle) + ",TKeynumber:" + JSON.stringify(JTkeynumber) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != 0) {
                alert("Record Already exists!");
            }
            else {
                Save();
            }
        }

    });
}