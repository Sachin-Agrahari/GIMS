var URL = "Schiffli_Calculation.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {

    var Id = 0;
    BindMainTable();
    BindBleachedProcess();
    $("#BtnSave").click(function () {

        $("#BtnSave").hide();

        var rowCount = $('#SchiffliCalculation tbody tr').length;
        for (var j = 1; j <= rowCount; j++) {
            var CurrRow = j + 0;
            var recvd = $("#txtRecvd" + CurrRow).val()
            if (recvd == "0" || recvd == "") {
                $("#txtRecvd" + CurrRow).css('border', '1px solid red');
                alert("Complete entry first");
                return;
            } else {
                $("#txtRecvd" + CurrRow).css('border', '1px solid #D1C7AC');
            }
            var txtRoundOff = $("#txtRoundOff" + CurrRow).val()
            if (txtRoundOff == "0" || txtRoundOff == "") {
                alert("Complete entry first");
                $("#txtRoundOff" + CurrRow).css('border', '1px solid red');
                return;
            } else {
                $("#txtRoundOff" + CurrRow).css('border', '1px solid #D1C7AC');
            }
            var txtaddWastage1 = $("#txtaddWastage" + CurrRow).val()
            if (txtaddWastage1 == "") {
                alert("Complete entry first");
                $("#txtaddWastage" + CurrRow).css('border', '1px solid red');
                return;
            } else {
                $("#txtaddWastage" + CurrRow).css('border', '1px solid #D1C7AC');
            }

        }
        SaveSchiffli();
        window.parent.jQuery('#Dailogclose').dialog('close');
    })
    setTimeout(function () {

        DropDownList();

    }, 300)
    $("#BtnPrint").click(function () {

        Preport();
        var divToPrint = document.getElementById('SchiffliCalculationPrint');
        var divToPrintH = document.getElementById('Header');
        // var pageTitle = 'Schiffli Calculation',
        Css = "../../../css/SchiffliCalculation/SchiffliCalculation.css",
          win = window.open('', 'Print', 'width=1000,height=300');
        win.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>'
          + '<title></title>' +
          '<link rel="stylesheet" href="' + Css + '"><style>@media print{table {border-collapse:collapse;}table td, table th{ border: 1px solid black; text-align:left;font-size: 11px}}</style>' +
          '</head><body><div style="width: 100%;text-align:center;font-weight:bold">SCHIFFLI CALCULATION</div>'
          + '' + divToPrintH.outerHTML + divToPrint.outerHTML + '</body></html>');
        $("#SchiffliCalculationPrint").css("display", "none");
        $("#Header").css("display", "none");
        win.print();
        win.close();
        return false;

    })

})
function OnLoadJsMethod(Type, KeyNumber, Style) {
    $("#HType").val(Type);
    $("#HKeyNumber").val(KeyNumber);
    $("#HStyle").val(Style);

}
function BindBleachedProcess() {

    $('.DDLClBealeched').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindBleachedProcess",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('.DDLClBealeched').append($("<option ></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('.DDLClBealeched').append($("<option></option>").attr("value", this.Id).text(this.Value));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    })
}
function BindMainTable() {
    var JKeyNumber = $("#HKeyNumber").val(); //"16-0635";
    var JEdit = $("#HType").val(); //"EDIT";
    var JStyle = $("#HStyle").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMainTable",
        contentType: "application/json; charset=utf-8",
        data: { KeyNumber: JSON.stringify(JKeyNumber), Edit: JSON.stringify(JEdit), Style: JSON.stringify(JStyle) },
        dataType: "json",
        async: false,
        success: function (response) {
            var id = 0;
            var ApdStr = "";
            $.each(response.d, function () {
                id++;

                if (this.ShippedStatus == "1")
                    $("#BtnSave").hide();

                ApdStr = "<tr>"
                   + "<td style=width: 40px'><label id='lStyle" + id + "'>" + this.STYLENO + "</label><input type='hidden' id='HS" + id + "' value=" + this.StyleID + " /></td>"
                   + "<td style='width: 40px;'><label id='lFabric" + id + "'>" + this.Fabric + "</label><input type='hidden' id='HF" + id + "' value=" + this.FabricId + " /><input type='hidden' id='HP" + id + "' value=" + this.PrintID + " /><input type='hidden' id='HU" + id + "' value=" + this.Unit + " />"
                   + "<input type='hidden' id='HFA" + id + "' value=" + this.Fab_Acc_ID + " /><input type='hidden' id='HKey" + id + "' value=" + this.Key_Number + " /><input type='hidden' id='HQ" + id + "' value=" + this.QualityID + " /><input type='hidden' id='HID" + id + "' value=" + this.ID + " /></td>"
                   + "<td style='width: 40px'><label id='lColor" + id + "'>" + this.ColourName + "</label><input type='hidden' id='HC" + id + "' value=" + this.ColourID + " /><input type='hidden' id='HBuyer" + id + "' value=" + this.Buyer + " /></td>"
                   + "<td><input id='txtRecvd" + id + "' type='text' class='Commontxt' style='width: 29px;' onkeyup='ThanSizeRcvd(event," + id + ")' value='" + this.ThanRcvd + "' onkeypress='return restrictInput(this, event, integerOnly);'  /></td>"
                   + "<td style='text-align: right'><label id='lBoQty" + id + "'>" + this.BOQty + "</label></td>"
                   + "<td style='text-align: right'><label id='lAVG" + id + "'>" + this.CuttAvg + "</label></td>"
                   + "<td style='text-align: right'><label id='lTHANAVg" + id + "'>" + this.ThanAvg + "</label></td>"
                   + "<td style='text-align: right'><input id='txtRoundOff" + id + "' type='text' class='Commontxt' style='width: 32px' onkeyup='RoundOff(event," + id + ")' value='" + this.ThanRoundOff + "' onkeypress='return restrictInput(this, event, integerOnly);' /></td>"
                   + "<td style='text-align: right'><label id='lmtrageReqThan" + id + "'>" + this.TotalMeterAg + "</label></td>"
                   + "<td style='text-align: right'><label id='lTtlThanReq" + id + "'>" + this.TotalThans + "</label></td>"

                   + "<td style='text-align: right'>"
                    + "<input type='text' id='txtaddWastage" + id + "' style='width: 27px' class='Commontxt' onkeyup='AdaWst(event," + id + ")' onkeypress='return restrictInput(this, event, integerOnly);' />%<br/><hr><label id='lAddedWstage" + id + "'>" + this.AddedWastage + "</label></td>"
                  + "<td style='text-align: right'><label id='lProcess" + id + "' style='font-size: 8px;float: left;'>" + this.ProcessEb + "</label>  <input type='text' class='Commontxt' id='txtBleachedQtyWidth" + id + "' style='width: 27px' onkeypress='return restrictInput(this, event, integerOnly);' onkeyup='AdaBEQtyWst(event," + id + ")' />%<br/><hr><label id='lEBlchdQty" + id + "'>" + this.EBQty + "</label></td>"
                  + "<td style='text-align: right'>"
                    + "<select id='DLLBealeched" + id + "' style='' class='DDLClBealeched' onchange='Process(" + id + ")'></select>  "
                    + "<input type='text' class='Commontxt' id='txtBleachedDUEToDTm" + id + "' style='width: 26px'  onkeypress='return restrictInput(this, event, integerOnly);' onkeyup='BleachedSame(event," + id + ")' />%"
                    + "<br/><hr><label id='lBleachedDueToDtm" + id + "'>" + this.BleachedQty + "</label></td>"
                   + "<td id='td1" + id + "' class='ctd1' style='text-align: right'>"
                    + "<select id='DLLBealeched1" + id + "' style='' class='DDLClBealeched' onchange='Process1(" + id + ")'> </select>"
                    + "  <input type='text' class='Commontxt' id='txtBleachedDUEToDTm1" + id + "' style='width: 26px' onkeypress='return restrictInput(this, event, integerOnly);' onkeyup='BleachedSame1(event," + id + ")'  />%"
                    + " <br/><hr><label id='BleachedDueToDtm1" + id + "'>" + this.BleachedQty1 + "</label></td>"
                   + "<td id='td2" + id + "' class='ctd2' style='text-align: right'>"
                    + "<select id='DLLBealeched2" + id + "' style='' class='DDLClBealeched' onchange='Process2(" + id + ")'> </select>"
                    + "  <input type='text' class='Commontxt' id='txtBleachedDUEToDTm2" + id + "' style='width: 26px' onkeyup='BleachedSame2(event," + id + ")' onkeypress='return restrictInput(this, event, integerOnly);' />%"
                    + " <br/><hr><label id='BleachedDueToDtm2" + id + "'>" + this.BleachedQty2 + "</label></td>"
                     + "<td id='td3" + id + "' class='ctd3' style='text-align: right' >"
                    + "<select id='DLLBealeched3" + id + "' style='' class='DDLClBealeched' onchange='Process3(" + id + ")'> </select>"
                    + "  <input type='text' class='Commontxt' id='txtBleachedDUEToDTm3" + id + "' style='width: 26px' onkeypress='return restrictInput(this, event, integerOnly);' onkeyup='BleachedSame3(event," + id + ")' />%"
                    + " <br/><hr><label id='BleachedDueToDtm3" + id + "'>" + this.BleachedQty3 + "</label></td>"
                  + "<td id='td4" + id + "' class='ctd4' style='text-align: right'>"
                    + "<select id='DLLBealeched4" + id + "' style='' class='DDLClBealeched' onchange='Process4(" + id + ")'> </select>"
                    + "  <input type='text' class='Commontxt' id='txtBleachedDUEToDTm4" + id + "' style='width: 26px' onkeyup='BleachedSame4(event," + id + ")' onkeypress='return restrictInput(this, event, integerOnly);' />%"
                    + "<br/><hr><label id='BleachedDueToDtm4" + id + "'>" + this.BleachedQty4 + "</label></td>"
                   + "</tr>"


                $('#SchiffliCalculation').append(ApdStr);
                $("#txtaddWastage" + id).val(this.AddedWastagePer)
                $("#txtBleachedQtyWidth" + id).val(this.EBQtyPer)
                $("#txtBleachedDUEToDTm" + id).val(this.BleachedQtyPer)
                $("#txtBleachedDUEToDTm1" + id).val(this.BleachedQtyPer1)
                $("#txtBleachedDUEToDTm2" + id).val(this.BleachedQtyPer2)
                $("#txtBleachedDUEToDTm3" + id).val(this.BleachedQtyPer3)
                $("#txtBleachedDUEToDTm4" + id).val(this.BleachedQtyPer4)

                var Process1 = this.Process1;
                if (Process1 != "") {
                    $("#th1").show();
                    $(".ctd1").show();
                }
                var Process2 = this.Process2;
                if (Process2 != "") {
                    $("#th2").show();
                    $(".ctd2").show();
                    $("#Shiffile").css("width", "125%");
                }
                var Process3 = this.Process3;
                if (Process3 != "") {
                    $("#th3").show();
                    $(".ctd3").show();

                }

                var Process4 = this.Process4;
                if (Process4 != "") {
                    $("#th4").show();
                    $(".ctd4").show();
                }

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function DropDownList() {
    var JKeyNumber = $("#HKeyNumber").val();
    var JStyle = $("#HStyle").val();
    var JEdit = $("#HType").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMainTable",
        contentType: "application/json; charset=utf-8",
        data: { KeyNumber: JSON.stringify(JKeyNumber), Edit: JSON.stringify(JEdit), Style: JSON.stringify(JStyle) },
        dataType: "json",
        async: false,
        success: function (response) {

            var id = 0;
            $.each(response.d, function () {
                id++;
                var Process = this.Process;
                $('#DLLBealeched' + id + ' option').map(function () {
                    if ($(this).text() == Process) return this;
                }).attr('selected', 'selected');
                var Process1 = this.Process1;
                if (Process1 != "") {
                    $('#DLLBealeched1' + id + ' option').map(function () {
                        if ($(this).text() == Process1) return this;
                    }).attr('selected', 'selected');
                }
                var Process2 = this.Process2;
                if (Process2 != "") {
                    $('#DLLBealeched2' + id + ' option').map(function () {
                        if ($(this).text() == Process2) return this;
                    }).attr('selected', 'selected');
                }
                var Process3 = this.Process3;
                if (Process3 != "") {
                    $('#DLLBealeched3' + id + ' option').map(function () {
                        if ($(this).text() == Process3) return this;
                    }).attr('selected', 'selected');
                }
                var Process4 = this.Process4;
                if (Process4 != "") {
                    $('#DLLBealeched4' + id + ' option').map(function () {
                        if ($(this).text() == Process4) return this;
                    }).attr('selected', 'selected');
                }
            });
        },

        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function AdaWst(e, id) {
    var txtaddWastage = $("#txtaddWastage" + id).val();
    if (txtaddWastage == "") {
        $("#lAddedWstage" + id + "").text('0');
        $("#txtBleachedQtyWidth" + id).val('')
        $("#txtBleachedDUEToDTm" + id).val('')
        $("#txtBleachedDUEToDTm1" + id).val('')
        $("#txtBleachedDUEToDTm2" + id).val('')
        $("#txtBleachedDUEToDTm3" + id).val('')
        $("#txtBleachedDUEToDTm4" + id).val('')
        $("#lEBlchdQty" + id + "").text(0)
        $("#lBleachedDueToDtm" + id + "").text(0)
        $("#BleachedDueToDtm1" + id + "").text(0);
        $("#BleachedDueToDtm2" + id + "").text(0);
        $("#BleachedDueToDtm3" + id + "").text(0);
        $("#BleachedDueToDtm4" + id + "").text(0);
        $("#txtaddWastage" + id).css('border', '1px solid red');

    } else {
        var lmtrageReqThan = $("#lmtrageReqThan" + id).text();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#lAddedWstage" + id + "").text(AddValue.toFixed(1));
        $("#txtaddWastage" + id).css('border', '1px solid green');
        MultiCalculation(id)
    }
}
function AdaBEQtyWst(e, id) {
    var txtaddWastage = $("#txtBleachedQtyWidth" + id).val();
    if (txtaddWastage == "") {
        $("#lEBlchdQty" + id + "").text('0');
        $("#txtBleachedDUEToDTm" + id).val('')
        $("#txtBleachedDUEToDTm1" + id).val('')
        $("#txtBleachedDUEToDTm2" + id).val('')
        $("#txtBleachedDUEToDTm3" + id).val('')
        $("#txtBleachedDUEToDTm4" + id).val('')
        $("#lBleachedDueToDtm" + id + "").text(0);
        $("#BleachedDueToDtm1" + id + "").text(0);
        $("#BleachedDueToDtm2" + id + "").text(0);
        $("#BleachedDueToDtm3" + id + "").text(0);
        $("#BleachedDueToDtm4" + id + "").text(0);
    } else {
        var lmtrageReqThan = $("#lAddedWstage" + id + "").text();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#lEBlchdQty" + id + "").text(AddValue.toFixed(0));
        MultiCalculation(id)


    }

}
function BleachedSame(e, id) {

    var txtaddWastage = $("#txtBleachedDUEToDTm" + id).val();
    if (txtaddWastage == "") {
        $("#lBleachedDueToDtm" + id + "").text('0');
        $("#txtBleachedDUEToDTm1" + id).val('')
        $("#txtBleachedDUEToDTm2" + id).val('')
        $("#txtBleachedDUEToDTm3" + id).val('')
        $("#txtBleachedDUEToDTm4" + id).val('')
        $("#BleachedDueToDtm1" + id + "").text(0);
        $("#BleachedDueToDtm2" + id + "").text(0);
        $("#BleachedDueToDtm3" + id + "").text(0);
        $("#BleachedDueToDtm4" + id + "").text(0);
    } else {

        var lmtrageReqThan = $("#lEBlchdQty" + id + "").text();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#lBleachedDueToDtm" + id + "").text(AddValue.toFixed(0));
        $("#th1").show();
        $(".ctd1").show();
        MultiCalculation(id)
    }
}
function BleachedSame1(e, id) {
    var txtaddWastage = $("#txtBleachedDUEToDTm1" + id).val();
    if (txtaddWastage == "") {
        $("#BleachedDueToDtm1" + id + "").text('0');
        $("#txtBleachedDUEToDTm2" + id).val('')
        $("#txtBleachedDUEToDTm3" + id).val('')
        $("#txtBleachedDUEToDTm4" + id).val('')
        $("#BleachedDueToDtm2" + id + "").text(0);
        $("#BleachedDueToDtm3" + id + "").text(0);
        $("#BleachedDueToDtm4" + id + "").text(0);
    } else {
        var lmtrageReqThan = $("#lBleachedDueToDtm" + id + "").text();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#BleachedDueToDtm1" + id + "").text(AddValue.toFixed(0));
        $("#th2").show();
        $(".ctd2").show();
        $("#Shiffile").css("width", "125%");
        MultiCalculation(id)

    }
}
function BleachedSame2(e, id) {
    var txtaddWastage = $("#txtBleachedDUEToDTm2" + id).val();
    if (txtaddWastage == "") {
        $("#txtBleachedDUEToDTm3" + id).val('')
        $("#txtBleachedDUEToDTm4" + id).val('')
        $("#BleachedDueToDtm3" + id + "").text(0);
        $("#BleachedDueToDtm4" + id + "").text(0);
        $("#BleachedDueToDtm2" + id + "").text('0');
    } else {
        var lmtrageReqThan = $("#BleachedDueToDtm1" + id + "").text();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#BleachedDueToDtm2" + id + "").text(AddValue.toFixed(0));
        $("#th3").show();
        $(".ctd3").show();

        MultiCalculation(id)
    }

}
function BleachedSame3(e, id) {
    var txtaddWastage = $("#txtBleachedDUEToDTm3" + id).val();

    if (txtaddWastage == "") {
        $("#BleachedDueToDtm3" + id + "").text('0');
        $("#txtBleachedDUEToDTm4" + id).val('')
        $("#BleachedDueToDtm4" + id + "").text(0);
    } else {

        var lmtrageReqThan = $("#BleachedDueToDtm2" + id + "").text();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#BleachedDueToDtm3" + id + "").text(AddValue.toFixed(0));
        $("#th4").show();
        $(".ctd4").show();
        MultiCalculation(id)
    }
}
function BleachedSame4(e, id) {
    var txtaddWastage = $("#txtBleachedDUEToDTm4" + id).val();
    if (txtaddWastage == "") {
        $("#BleachedDueToDtm4" + id + "").text('0');
    } else {
        var lmtrageReqThan = $("#BleachedDueToDtm3" + id + "").text();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#BleachedDueToDtm4" + id + "").text(AddValue.toFixed(0));
        MultiCalculation(id)
    }
}
function Process(id) {


    var DLLBealeched10 = $("#DLLBealeched" + id).find('Option:selected').val();
    var DLLBealeched11 = $("#DLLBealeched1" + id).find('Option:selected').val();
    var DLLBealeched22 = $("#DLLBealeched2" + id).find('Option:selected').val();
    var DLLBealeched33 = $("#DLLBealeched3" + id).find('Option:selected').val();
    var DLLBealeched44 = $("#DLLBealeched4" + id).find('Option:selected').val();
    if (DLLBealeched10 == DLLBealeched11 || DLLBealeched10 == DLLBealeched22 || DLLBealeched10 == DLLBealeched33 || DLLBealeched10 == DLLBealeched33 || DLLBealeched10 == DLLBealeched44) {
        alert("Please Select Anthor Process")
        $("#DLLBealeched" + id).val(0).attr('selected', 'selected')
        return;
    }

    var DLLBealeched = $("#DLLBealeched" + id).find('Option:selected').val();
    var txtBleachedDUEToDTm = $("#txtBleachedDUEToDTm" + id).val();

    if (DLLBealeched != 0) {
        if (txtBleachedDUEToDTm != "" && txtBleachedDUEToDTm != "0") {
            $("#th1").show();
            $(".ctd1").show();

        }
    }
}
function Process1(id) {


    var DLLBealeched10 = $("#DLLBealeched" + id).find('Option:selected').val();
    var DLLBealeched11 = $("#DLLBealeched1" + id).find('Option:selected').val();
    var DLLBealeched22 = $("#DLLBealeched2" + id).find('Option:selected').val();
    var DLLBealeched33 = $("#DLLBealeched3" + id).find('Option:selected').val();
    var DLLBealeched44 = $("#DLLBealeched4" + id).find('Option:selected').val();
    if (DLLBealeched11 == DLLBealeched10 || DLLBealeched11 == DLLBealeched44 || DLLBealeched11 == DLLBealeched33 || DLLBealeched11 == DLLBealeched22) {
        alert("Please Select Anthor Process")
        $("#DLLBealeched1" + id).val(0).attr('selected', 'selected')
        return;
    }

    var DLLBealeched = $("#DLLBealeched1" + id).find('Option:selected').val();
    var txtBleachedDUEToDTm = $("#txtBleachedDUEToDTm1" + id).val();
    if (DLLBealeched != 0) {
        if (txtBleachedDUEToDTm != "" && txtBleachedDUEToDTm != "0") {
            $("#Shiffile").css("width", "125%");
            $("#th2").show();
            $(".ctd2").show();

        }
    }
}
function Process2(id) {

    var DLLBealeched10 = $("#DLLBealeched" + id).find('Option:selected').val();
    var DLLBealeched11 = $("#DLLBealeched1" + id).find('Option:selected').val();
    var DLLBealeched22 = $("#DLLBealeched2" + id).find('Option:selected').val();
    var DLLBealeched33 = $("#DLLBealeched3" + id).find('Option:selected').val();
    var DLLBealeched44 = $("#DLLBealeched4" + id).find('Option:selected').val();
    if (DLLBealeched22 == DLLBealeched10 || DLLBealeched22 == DLLBealeched11 || DLLBealeched22 == DLLBealeched44 || DLLBealeched22 == DLLBealeched33) {
        alert("Please Select Anthor Process")
        $("#DLLBealeched2" + id).val(0).attr('selected', 'selected')
        return;
    }

    var DLLBealeched = $("#DLLBealeched2" + id).find('Option:selected').val();
    var txtBleachedDUEToDTm = $("#txtBleachedDUEToDTm2" + id).val();
    if (DLLBealeched != 0) {
        if (txtBleachedDUEToDTm != "" && txtBleachedDUEToDTm != "0") {
            $("#th3").show();
            $(".ctd3").show();

        }
    }
}
function Process3(id) {

    var DLLBealeched10 = $("#DLLBealeched" + id).find('Option:selected').val();
    var DLLBealeched11 = $("#DLLBealeched1" + id).find('Option:selected').val();
    var DLLBealeched22 = $("#DLLBealeched2" + id).find('Option:selected').val();
    var DLLBealeched33 = $("#DLLBealeched3" + id).find('Option:selected').val();
    var DLLBealeched44 = $("#DLLBealeched4" + id).find('Option:selected').val();
    if (DLLBealeched33 == DLLBealeched10 || DLLBealeched33 == DLLBealeched11 || DLLBealeched33 == DLLBealeched22 || DLLBealeched33 == DLLBealeched44) {
        alert("Please Select Anthor Process")
        $("#DLLBealeched3" + id).val(0).attr('selected', 'selected')
        return;
    }

    var DLLBealeched = $("#DLLBealeched3" + id).find('Option:selected').val();
    var txtBleachedDUEToDTm = $("#txtBleachedDUEToDTm3" + id).val();
    if (DLLBealeched != 0) {
        if (txtBleachedDUEToDTm != "" && txtBleachedDUEToDTm != "0") {
            $("#th4").show();
            $(".ctd4").show();
        }
    }
}
function Process4(id) {
    var DLLBealeched10 = $("#DLLBealeched" + id).find('Option:selected').val();
    var DLLBealeched11 = $("#DLLBealeched1" + id).find('Option:selected').val();
    var DLLBealeched22 = $("#DLLBealeched2" + id).find('Option:selected').val();
    var DLLBealeched33 = $("#DLLBealeched3" + id).find('Option:selected').val();
    var DLLBealeched44 = $("#DLLBealeched4" + id).find('Option:selected').val();
    if (DLLBealeched44 == DLLBealeched10 || DLLBealeched44 == DLLBealeched11 || DLLBealeched44 == DLLBealeched22 || DLLBealeched44 == DLLBealeched33) {
        alert("Please Select Anthor Process")
        $("#DLLBealeched4" + id).val(0).attr('selected', 'selected')
        return;
    }

}
function ThanSizeRcvd(ee, id) {
    var ThaRcvd = 0;
    var lAVG = 0;
    var FinalThanAAvg = 0;
    if (ee.which == 13) {
        ThaRcvd = $("#txtRecvd" + id + "").val();
        lAVG = $("#lAVG" + id + "").text();
        FinalThanAAvg = parseFloat(ThaRcvd) / parseFloat(lAVG);
        $("#lTHANAVg" + id + "").text(FinalThanAAvg.toFixed(2))

    } else {
        ThaRcvd = $("#txtRecvd" + id + "").val();
        lAVG = $("#lAVG" + id + "").text();
        FinalThanAAvg = parseFloat(ThaRcvd) / parseFloat(lAVG);
        $("#lTHANAVg" + id + "").text(FinalThanAAvg.toFixed(2))
        if (ThaRcvd != "0" && ThaRcvd != "") {
            $("#txtRecvd" + id).css('border', '1px solid green');
        } else {
            $("#txtRecvd" + id).css('border', '1px solid red');
        }
    }
    RoundOff(ee, id);
}
function RoundOff(ee, id) {

    BalanceQty = $("#lBoQty" + id + "").text();
    RoundOFf = $("#txtRoundOff" + id + "").val();
    if (RoundOFf == "" || RoundOFf == "0") {
        $("#lTtlThanReq" + id).text('0');
        $("#lmtrageReqThan" + id).text('0');
        $("#txtaddWastage" + id).val('0');
        $("#lAddedWstage" + id).text('0');
        $("#txtBleachedQtyWidth" + id).val('0');
        $("#lEBlchdQty" + id).text('0');
        $("#txtBleachedDUEToDTm" + id).val('0');
        $("#lBleachedDueToDtm" + id).text('0');
        $("#txtBleachedDUEToDTm1" + id).val('0');
        $("#BleachedDueToDtm1" + id).text('0');
        $("#txtBleachedDUEToDTm2" + id).val('0');
        $("#BleachedDueToDtm2" + id).text('0');
        $("#txtBleachedDUEToDTm3" + id).val('0');
        $("#BleachedDueToDtm3" + id).text('0');
        $("#txtBleachedDUEToDTm4" + id).val('0');
        $("#BleachedDueToDtm4" + id).text('0');
        $("#txtRoundOff" + id).css('border', '1px solid red');

    } else {
        FinalValue = parseFloat(BalanceQty) / parseFloat(RoundOFf);
        $("#lTtlThanReq" + id + "").text(FinalValue.toFixed(1));
        TTLThanReq = $("#lTtlThanReq" + id + "").text();
        var txtRecvd = $("#txtRecvd" + id).val();
        FinalMTRAge = parseFloat(txtRecvd) * parseFloat(TTLThanReq);
        $("#lmtrageReqThan" + id + "").text(FinalMTRAge.toFixed(0));
        $("#txtRoundOff" + id).css('border', '1px solid green');

        var txtaddWastage1 = $("#txtaddWastage" + id).val();
        if (txtaddWastage1 != "0" && txtaddWastage1 != "") {
            var lmtrageReqThan = $("#lmtrageReqThan" + id).text();
            var txtaddWastage = $("#txtaddWastage" + id).val();
            var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
            var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
            $("#lAddedWstage" + id + "").text(AddValue.toFixed(1));
        }
        var txtBleachedQtyWidth1 = $("#txtBleachedQtyWidth" + id).val();
        if (txtBleachedQtyWidth1 != "0" && txtBleachedQtyWidth1 != "") {
            var lmtrageReqThan = $("#lAddedWstage" + id + "").text();
            var txtaddWastage = $("#txtBleachedQtyWidth" + id).val();
            var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
            var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
            $("#lEBlchdQty" + id + "").text(AddValue.toFixed(0));
        }

        var txtBleachedDUEToDTm = $("#txtBleachedDUEToDTm" + id).val();
        if (txtBleachedDUEToDTm != "0" && txtBleachedDUEToDTm != "") {

            var lmtrageReqThan = $("#lEBlchdQty" + id + "").text();
            var txtaddWastage = $("#txtBleachedDUEToDTm" + id).val();
            var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
            var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
            $("#lBleachedDueToDtm" + id + "").text(AddValue.toFixed(0));

        }
        var txtBleachedDUEToDTm1 = $("#txtBleachedDUEToDTm1" + id).val();
        if (txtBleachedDUEToDTm1 != "0" && txtBleachedDUEToDTm1 != "") {

            var lmtrageReqThan = $("#lBleachedDueToDtm" + id + "").text();
            var txtaddWastage = $("#txtBleachedDUEToDTm1" + id).val();
            var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
            var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
            $("#BleachedDueToDtm1" + id + "").text(AddValue.toFixed(0));

        }

        var txtBleachedDUEToDTm2 = $("#txtBleachedDUEToDTm2" + id).val();
        if (txtBleachedDUEToDTm2 != "0" && txtBleachedDUEToDTm2 != "") {

            var lmtrageReqThan = $("#BleachedDueToDtm1" + id + "").text();
            var txtaddWastage = $("#txtBleachedDUEToDTm2" + id).val();
            var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
            var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
            $("#BleachedDueToDtm2" + id + "").text(AddValue.toFixed(0));

        }

        var txtBleachedDUEToDTm3 = $("#txtBleachedDUEToDTm3" + id).val();
        if (txtBleachedDUEToDTm3 != "0" && txtBleachedDUEToDTm3 != "") {

            var lmtrageReqThan = $("#BleachedDueToDtm2" + id + "").text();
            var txtaddWastage = $("#txtBleachedDUEToDTm3" + id).val();
            var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
            var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
            $("#BleachedDueToDtm3" + id + "").text(AddValue.toFixed(0));

        }
        var txtBleachedDUEToDTm4 = $("#txtBleachedDUEToDTm4" + id).val();
        if (txtBleachedDUEToDTm4 != "0" && txtBleachedDUEToDTm4 != "") {

            var lmtrageReqThan = $("#BleachedDueToDtm3" + id + "").text();
            var txtaddWastage = $("#txtBleachedDUEToDTm4" + id).val();
            var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
            var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
            $("#BleachedDueToDtm4" + id + "").text(AddValue.toFixed(0));

        }

    }

}
function MultiCalculation(id) {


    var txtBleachedQtyWidth1 = $("#txtBleachedQtyWidth" + id).val();
    if (txtBleachedQtyWidth1 != "0" && txtBleachedQtyWidth1 != "") {
        var lmtrageReqThan = $("#lAddedWstage" + id + "").text();
        var txtaddWastage = $("#txtBleachedQtyWidth" + id).val();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#lEBlchdQty" + id + "").text(AddValue.toFixed(0));
    } else {
        //  $("#txtBleachedQtyWidth" + id).val('')
        //  $("#lEBlchdQty" + id + "").text(0)
    }

    var txtBleachedDUEToDTm = $("#txtBleachedDUEToDTm" + id).val();
    if (txtBleachedDUEToDTm != "0" && txtBleachedDUEToDTm != "") {

        var lmtrageReqThan = $("#lEBlchdQty" + id + "").text();
        var txtaddWastage = $("#txtBleachedDUEToDTm" + id).val();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#lBleachedDueToDtm" + id + "").text(AddValue.toFixed(0));

    } else {
        //  $("#txtBleachedDUEToDTm" + id).val('')
        //  $("#lBleachedDueToDtm" + id + "").text(0)
    }


    var txtBleachedDUEToDTm1 = $("#txtBleachedDUEToDTm1" + id).val();
    if (txtBleachedDUEToDTm1 != "0" && txtBleachedDUEToDTm1 != "") {

        var lmtrageReqThan = $("#lBleachedDueToDtm" + id + "").text();
        var txtaddWastage = $("#txtBleachedDUEToDTm1" + id).val();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#BleachedDueToDtm1" + id + "").text(AddValue.toFixed(0));

    } else {
        //   $("#txtBleachedDUEToDTm1" + id).val('')
        //   $("#BleachedDueToDtm1" + id + "").text(0);
    }

    var txtBleachedDUEToDTm2 = $("#txtBleachedDUEToDTm2" + id).val();
    if (txtBleachedDUEToDTm2 != "0" && txtBleachedDUEToDTm2 != "") {

        var lmtrageReqThan = $("#BleachedDueToDtm1" + id + "").text();
        var txtaddWastage = $("#txtBleachedDUEToDTm2" + id).val();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#BleachedDueToDtm2" + id + "").text(AddValue.toFixed(0));

    } else {
        //  $("#txtBleachedDUEToDTm2" + id).val('')
        //$("#BleachedDueToDtm2" + id + "").text(0);
    }

    var txtBleachedDUEToDTm3 = $("#txtBleachedDUEToDTm3" + id).val();
    if (txtBleachedDUEToDTm3 != "0" && txtBleachedDUEToDTm3 != "") {

        var lmtrageReqThan = $("#BleachedDueToDtm2" + id + "").text();
        var txtaddWastage = $("#txtBleachedDUEToDTm3" + id).val();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#BleachedDueToDtm3" + id + "").text(AddValue.toFixed(0));

    } else {
        // $("#txtBleachedDUEToDTm3" + id).val('')
        // $("#BleachedDueToDtm3" + id + "").text(0);
    }

    var txtBleachedDUEToDTm4 = $("#txtBleachedDUEToDTm4" + id).val();
    if (txtBleachedDUEToDTm4 != "0" && txtBleachedDUEToDTm4 != "") {

        var lmtrageReqThan = $("#BleachedDueToDtm3" + id + "").text();
        var txtaddWastage = $("#txtBleachedDUEToDTm4" + id).val();
        var FianPer = parseFloat(lmtrageReqThan) * parseFloat(txtaddWastage) / 100;
        var AddValue = parseFloat(FianPer) + parseFloat(lmtrageReqThan);
        $("#BleachedDueToDtm4" + id + "").text(AddValue.toFixed(0));

    } else {
        // $("#txtBleachedDUEToDTm4" + id).val('')
        // $("#BleachedDueToDtm4" + id + "").text(0);
    }
}
function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    if (code == 27) { this.blur(); return false; }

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
/////Save
function SaveSchiffli() {
    var GridJdata = GetTabelValue();
    $.ajax({
        type: 'POST',
        url: URL + "/Saved",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert("Record saved Sucessfully !");

            }
            else {
                alert("Some Error occur !");

            }
        }

    });
}
function GetTabelValue() {
    var GridJdata = new Array();
    var rowCount = $('#SchiffliCalculation tbody tr').length;
    var Arrindex = 0;

    var Process = "";
    var Process1 = "";
    var Process2 = "";
    var Process3 = "";
    var Process4 = "";
    var txtBleachedDUEToDTm = "0";
    var PerBealeched1 = "0";
    var PerBealeched2 = "0";
    var PerBealeched3 = "0";
    var PerBealeched4 = "0";
    var lBleachedDueToDtm = "0";
    var BleachedDueToDtm1 = "0";
    var BleachedDueToDtm2 = "0";
    var BleachedDueToDtm3 = "0";
    var BleachedDueToDtm4 = "0";


    for (var j = 1; j <= rowCount; j++) {
        var CurrRow = j + 0;

        Process = $("#DLLBealeched" + CurrRow).find("option:selected").text()
        if (Process.trim() == "-Select-") {
            Process = "";
            lBleachedDueToDtm = "0";
            txtBleachedDUEToDTm = "0";
        } else {
            lBleachedDueToDtm = $("#lBleachedDueToDtm" + CurrRow).text()
            txtBleachedDUEToDTm = $("#txtBleachedDUEToDTm" + CurrRow).val()
            Process = $("#DLLBealeched" + CurrRow).find("option:selected").text()
        }


        var th1 = $('#th1:visible').length
        var ctd1 = $('.ctd1:visible').length
        if (th1 == "0" && ctd1 == "0") {
            Process1 = "";
            PerBealeched1 = "0";
            BleachedDueToDtm1 = "0";
        } else {


            Process1 = $("#DLLBealeched1" + CurrRow).find("option:selected").text()
            if (Process1.trim() == "-Select-") {
                Process1 = ""
                BleachedDueToDtm1 = "0";
                PerBealeched1 = "0";
            } else {
                BleachedDueToDtm1 = $("#BleachedDueToDtm1" + CurrRow).text();
                Process1 = $("#DLLBealeched1" + CurrRow).find("option:selected").text()
                PerBealeched1 = $("#txtBleachedDUEToDTm1" + CurrRow).val();
            }
        }

        var th2 = $('#th2:visible').length
        var ctd2 = $('.ctd2:visible').length
        if (th2 == "0" && ctd2 == "0") {
            Process2 = "";
            PerBealeched2 = "0";
            BleachedDueToDtm2 = "0";
        } else {
            Process2 = $("#DLLBealeched2" + CurrRow).find("option:selected").text()
            if (Process2.trim() == "-Select-") {
                Process2 = "";
                PerBealeched2 = "0";
                BleachedDueToDtm2 = "0";
            } else {
                Process2 = $("#DLLBealeched2" + CurrRow).find("option:selected").text()
                PerBealeched2 = $("#txtBleachedDUEToDTm2" + CurrRow).val();
                BleachedDueToDtm2 = $("#BleachedDueToDtm2" + CurrRow).text();
            }
        }

        var th3 = $('#th3:visible').length
        var ctd3 = $('.ctd3:visible').length
        if (th3 == "0" && ctd3 == "0") {
            Process3 = "";
            PerBealeched3 = "0";
            BleachedDueToDtm3 = "0";
        } else {


            Process3 = $("#DLLBealeched3" + CurrRow).find("option:selected").text()
            if (Process3.trim() == "-Select-") {
                Process3 = "";
                PerBealeched3 = "0";
                BleachedDueToDtm3 = "0";
            } else {
                Process3 = $("#DLLBealeched3" + CurrRow).find("option:selected").text()
                PerBealeched3 = $("#txtBleachedDUEToDTm3" + CurrRow).val();
                BleachedDueToDtm3 = $("#BleachedDueToDtm3" + CurrRow).text();
            }
        }

        var th4 = $('#th4:visible').length
        var ctd4 = $('.ctd4:visible').length
        if (th4 == "0" && ctd4 == "0") {
            Process4 = "";
            PerBealeched4 = "";
            BleachedDueToDtm4 = "0";
        } else {


            Process4 = $("#DLLBealeched4" + CurrRow).find("option:selected").text()
            if (Process4.trim() == "-Select-") {
                Process4 = "";
                PerBealeched4 = "0";
                BleachedDueToDtm4 = "0";
            } else {
                PerBealeched4 = $("#txtBleachedDUEToDTm4" + CurrRow).val();
                BleachedDueToDtm4 = $("#BleachedDueToDtm4" + CurrRow).text();
                Process4 = $("#DLLBealeched4" + CurrRow).find("option:selected").text()
            }
        }
        var lEBlchdQty = "0";
        var txtBleachedQtyWidth1 = $("#txtBleachedQtyWidth" + CurrRow).val()
        if (txtBleachedQtyWidth1 == "0") {
            lEBlchdQty = "0";
        } else {
            var lEBlchdQty = $("#lEBlchdQty" + CurrRow).text();
        }

        var recvd = $("#txtRecvd" + CurrRow).val()
        var txtRoundOff = $("#txtRoundOff" + CurrRow).val()

        if (recvd != "" && recvd != "0" && txtRoundOff != "" && txtRoundOff != "0") {

            GridJdata[Arrindex] = {
                "Key_Number": $("#HKey" + CurrRow).val()
                    , "Fab_Acc_ID": $("#HFA" + CurrRow).val()
                    , "Style": $("#HS" + CurrRow).val()
                    , "Fabric": $("#HF" + CurrRow).val()
                    , "Print": $("#HP" + CurrRow).val()
                    , "Colour": $("#HC" + CurrRow).val()
                    , "Quality": $("#HQ" + CurrRow).val()
                    , "Unit": $("#HU" + CurrRow).val()
                    , "ThanRcvd": $("#txtRecvd" + CurrRow).val()
                    , "BOQty": $("#lBoQty" + CurrRow).text()
                    , "CuttAvg": $("#lAVG" + CurrRow).text()
                    , "ThanAvg": $("#lTHANAVg" + CurrRow).text()
                    , "ThanRoundOff": $("#txtRoundOff" + CurrRow).val()
                    , "TotalThans": $("#lTtlThanReq" + CurrRow).text()
                    , "TotalMeterAg": $("#lmtrageReqThan" + CurrRow).text()
                    , "AddedWastage": $("#lAddedWstage" + CurrRow).text()
                    , "AddedWastagePer": $("#txtaddWastage" + CurrRow).val()
                    , "EBQtyPer": $("#txtBleachedQtyWidth" + CurrRow).val()
                    , "EBQty": lEBlchdQty
                    , "BleachedQty": lBleachedDueToDtm
                    , "BleachedQty1": BleachedDueToDtm1
                    , "BleachedQty2": BleachedDueToDtm2
                    , "BleachedQty3": BleachedDueToDtm3
                    , "BleachedQty4": BleachedDueToDtm4
                    , "BleachedQtyPer": txtBleachedDUEToDTm
                    , "BleachedQtyPer1": PerBealeched1
                    , "BleachedQtyPer2": PerBealeched2
                    , "BleachedQtyPer3": PerBealeched3
                    , "BleachedQtyPer4": PerBealeched4
                    , "Process": Process
                    , "Process1": Process1
                    , "Process2": Process2
                    , "Process3": Process3
                    , "Process4": Process4
                    , "ID": $("#HID" + CurrRow).val()
                    , "MainProcess": $("#lProcess" + CurrRow).text()
            }
            Arrindex += 1;
        }
    }
    return GridJdata;
}
function Preport() {

    $("#SchiffliCalculationPrint").css("display", "");
    $("#Header").css("display", "");

    var rowCount = $('#SchiffliCalculation tbody tr').length;

    var Process = "";
    var Process1 = "";
    var Process2 = "";
    var Process3 = "";
    var Process4 = "";
    var txtBleachedDUEToDTm = "0";
    var PerBealeched1 = "0";
    var PerBealeched2 = "0";
    var PerBealeched3 = "0";
    var PerBealeched4 = "0";
    var lBleachedDueToDtm = "0";
    var BleachedDueToDtm1 = "0";
    var BleachedDueToDtm2 = "0";
    var BleachedDueToDtm3 = "0";
    var BleachedDueToDtm4 = "0";

    $("#SchiffliCalculationPrint").find("tr:gt(0)").remove();
    var ApdStr = "";
    var Header = "";

    var b1 = 0, b2 = 0, b3 = 0, b4 = 0;
    for (var k = 1; k <= rowCount; k++) {
        var CurrRow = k + 0;
        if ($("#DLLBealeched1" + CurrRow).find("option:selected").text() != "-Select-")
            b1++;

        if ($("#DLLBealeched2" + CurrRow).find("option:selected").text() != "-Select-")
            b2++;

        if ($("#DLLBealeched3" + CurrRow).find("option:selected").text() != "-Select-")
            b3++;

        if ($("#DLLBealeched4" + CurrRow).find("option:selected").text() != "-Select-")
            b4++;
    }

    for (var j = 1; j <= rowCount; j++) {
        var CurrRow = j + 0;

        Process = $("#DLLBealeched" + CurrRow).find("option:selected").text()
        if (Process.trim() == "-Select-") {
            Process = "";
            lBleachedDueToDtm = "0";
            txtBleachedDUEToDTm = "0";
        } else {
            lBleachedDueToDtm = $("#lBleachedDueToDtm" + CurrRow).text()
            txtBleachedDUEToDTm = $("#txtBleachedDUEToDTm" + CurrRow).val()
            Process = $("#DLLBealeched" + CurrRow).find("option:selected").text()
        }


        var th1 = $('#th1:visible').length
        var ctd1 = $('.ctd1:visible').length
        if (th1 == "0" && ctd1 == "0") {
            Process1 = "";
            PerBealeched1 = "0";
            BleachedDueToDtm1 = "0";
        } else {
            Process1 = $("#DLLBealeched1" + CurrRow).find("option:selected").text()
            if (Process1.trim() == "-Select-") {
                Process1 = ""
                BleachedDueToDtm1 = "0";
                PerBealeched1 = "0";
            } else {
                BleachedDueToDtm1 = $("#BleachedDueToDtm1" + CurrRow).text();
                Process1 = $("#DLLBealeched1" + CurrRow).find("option:selected").text()
                PerBealeched1 = $("#txtBleachedDUEToDTm1" + CurrRow).val();
                $("#Pth1").show();
                $("#Ptd1").show();
            }
        }

        var th2 = $('#th2:visible').length
        var ctd2 = $('.ctd2:visible').length
        if (th2 == "0" && ctd2 == "0") {
            Process2 = "";
            PerBealeched2 = "0";
            BleachedDueToDtm2 = "0";
        } else {
            Process2 = $("#DLLBealeched2" + CurrRow).find("option:selected").text()
            if (Process2.trim() == "-Select-") {
                Process2 = "";
                PerBealeched2 = "0";
                BleachedDueToDtm2 = "0";
            } else {
                Process2 = $("#DLLBealeched2" + CurrRow).find("option:selected").text()
                PerBealeched2 = $("#txtBleachedDUEToDTm2" + CurrRow).val();
                BleachedDueToDtm2 = $("#BleachedDueToDtm2" + CurrRow).text();
                $("#Pth2").show();
                $("#Ptd2").show();
            }
        }

        var th3 = $('#th3:visible').length
        var ctd3 = $('.ctd3:visible').length
        if (th3 == "0" && ctd3 == "0") {
            Process3 = "";
            PerBealeched3 = "0";
            BleachedDueToDtm3 = "0";
        } else {
            Process3 = $("#DLLBealeched3" + CurrRow).find("option:selected").text()
            if (Process3.trim() == "-Select-") {
                Process3 = "";
                PerBealeched3 = "0";
                BleachedDueToDtm3 = "0";
            } else {
                Process3 = $("#DLLBealeched3" + CurrRow).find("option:selected").text()
                PerBealeched3 = $("#txtBleachedDUEToDTm3" + CurrRow).val();
                BleachedDueToDtm3 = $("#BleachedDueToDtm3" + CurrRow).text();
                $("#Pth3").show();
                $("#Ptd3").show();
            }
        }

        var th4 = $('#th4:visible').length
        var ctd4 = $('.ctd4:visible').length
        if (th4 == "0" && ctd4 == "0") {
            Process4 = "";
            PerBealeched4 = "";
            BleachedDueToDtm4 = "0";
        } else {
            Process4 = $("#DLLBealeched4" + CurrRow).find("option:selected").text()
            if (Process4.trim() == "-Select-") {
                Process4 = "";
                PerBealeched4 = "0";
                BleachedDueToDtm4 = "0";
            } else {
                PerBealeched4 = $("#txtBleachedDUEToDTm4" + CurrRow).val();
                BleachedDueToDtm4 = $("#BleachedDueToDtm4" + CurrRow).text();
                Process4 = $("#DLLBealeched4" + CurrRow).find("option:selected").text()
                $("#Pth4").show();
                $("#Ptd4").show();
            }
        }

        var lEBlchdQty = "0";
        var txtBleachedQtyWidth1 = $("#txtBleachedQtyWidth" + CurrRow).val()
        if (txtBleachedQtyWidth1 == "0") {
            lEBlchdQty = "0";
        } else {
            var lEBlchdQty = $("#lEBlchdQty" + CurrRow).text();
        }
        var recvd = $("#txtRecvd" + CurrRow).val()
        var txtRoundOff = $("#txtRoundOff" + CurrRow).val()

        var RowNO = 1;
        if (CurrRow == 1) {
            var Style = $("#lStyle" + CurrRow).text()
            var Buyer = $("#HBuyer" + CurrRow).val();
            $("#lblStyle").text(Style);
            $("#lblBuyer").text(Buyer);
        }
        ApdStr += "<tr>"
        // + "<td style=width: 40px'>" + $("#lStyle" + CurrRow).text() + "</td>"
         + "<td style='width: 40px;'>" + $("#lFabric" + CurrRow).text() + "</td>"
         + "<td style='width: 40px'>" + $("#lColor" + CurrRow).text() + "</td>"
         + "<td style='text-align: right;padding-right:4px'>" + $("#txtRecvd" + CurrRow).val() + "</td>"
         + "<td style='text-align: right;padding-right:4px'>" + $("#lBoQty" + CurrRow).text() + "</td>"
         + "<td style='text-align: right;padding-right:4px'>" + $("#lAVG" + CurrRow).text() + "</td>"
         + "<td style='text-align: right;padding-right:4px'>" + $("#lTHANAVg" + CurrRow).text() + "</td>"
         + "<td style='text-align: right;padding-right:4px'>" + $("#txtRoundOff" + CurrRow).val() + "</td>"
         + "<td style='text-align: right;padding-right:4px'>" + $("#lmtrageReqThan" + CurrRow).text() + "</td>"
         + "<td style='text-align: right;padding-right:4px'>" + $("#lTtlThanReq" + CurrRow).text() + "</td>"

         + "<td style='text-align: right;padding-right:4px'><label style='float:right;padding-left:3px'>" + $("#txtaddWastage" + CurrRow).val() + "%</label><br/><br/>" + $("#lAddedWstage" + CurrRow).text() + "</td>"

         + "<td style='text-align: right;width: 30px'><label style='font-weight:bold'>" + $("#lProcess" + CurrRow).text() + "</label><br/><br/><label style='float: right;padding-left:4px'>" + $("#txtBleachedQtyWidth" + CurrRow).val() + "%</label>" + $("#lEBlchdQty" + CurrRow).text() + "</td>"

         + "<td style='text-align: right'><label style='font-weight:bold'>" + Process + "</label><br/><br/><label style='float: right;padding-left:4px'>"
         + $("#txtBleachedDUEToDTm" + CurrRow).val() + "%</label>" + $("#lBleachedDueToDtm" + CurrRow).text() + "</td>";

        if (b1 > 0) {
            if (Process1 == "")
                ApdStr += "<td id='Ptd1'> </td>";
            else
                ApdStr += "<td id='Ptd1' style='text-align: right;'><label style='font-weight:bold'>" + Process1 + "</label><br/><br/><label style='float: right;'>" + $("#txtBleachedDUEToDTm1" + CurrRow).val() + "%</label><br/>" + $("#BleachedDueToDtm1" + CurrRow).text() + "</td>"
        }

        if (b2 > 0) {
            if (Process2 == "")
                ApdStr += "<td id='Ptd2'> </td>";
            else
                ApdStr += "<td id='Ptd2' style='text-align: right;'><label style='font-weight:bold'>" + Process2 + "</label><br/><br/><label style='float: right;padding-left:4px'>" + $("#txtBleachedDUEToDTm2" + CurrRow).val() + "%</label><br/>" + $("#BleachedDueToDtm2" + CurrRow).text() + "</td>"
        }

        if (b3 > 0) {
            if (Process3 == "")
                ApdStr += "<td id='Ptd1'> </td>";
            else
                ApdStr += "<td id='Ptd3' style='text-align: right;'><label style='font-weight:bold'>" + Process3 + "</label><br/><br/><label style='float: right;padding-left:4px'>" + $("#txtBleachedDUEToDTm3" + CurrRow).val() + "%</label><br/>" + $("#BleachedDueToDtm3" + CurrRow).text() + "</td>"
        }

        if (b4 > 0) {
            if (Process4 == "")
                ApdStr += "<td id='Ptd1'> </td>";
            else
                ApdStr += "<td id='Ptd4' style='text-align: right;'><label style='font-weight:bold'>" + Process4 + "</label><br/><br/><label style='float: right;padding-left:4px'>" + $("#txtBleachedDUEToDTm4" + CurrRow).val() + "%</label><br/>" + $("#BleachedDueToDtm4" + CurrRow).text() + "</td>"
        }
        ApdStr += "</tr>"

    }

    $("#SchiffliCalculationPrint").append(ApdStr)


}
//display: none

//display: none

//display: none

//display: none