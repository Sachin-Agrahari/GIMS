var URL = "RackBinMaster.aspx";
$(document).ready(function () {
    $("#txtRackNO").val('');
    $("#txtBinno").val('');
    BindCompCode();
    $("#DDLCompCode").change(function () {
        $("#txtRackNO").val('');
        $("#txtBinno").val('');
        $("#txtCapacity").val('');
        BindRackNO();
        var DDLCompCode = $(this).find("option:selected").val();
        if (DDLCompCode == "") {
            $("#MasterStock").find("tr:gt(0)").remove();
        } else {
            BindReport('');
        }

    });
    $("#DDLRackNO").change(function () {
        var DDLRackNO = $(this).find("option:selected").text();
        $("#txtRackNO").val(DDLRackNO);
        $("#txtCapacity").val('');
      //  BindBinNo();
        BindReport(DDLRackNO);
    });
    $('#txtRackNO').keypress(function (event) {

        if (event.which == 13) {
            var JCompCode = $("#DDLCompCode").find("option:selected").val();
            if (JCompCode == "") {
                alert("Please Select CompCode")
                return false;
            }
            var txtRackNO1 = $(this).val();
            if (txtRackNO1 == "") {
                alert("Please Enete Bin No.!")
                return false;
            }
            Insertdata();
            var txtRackNO = $(this).val();
            setTimeout(function () {
                BindReport(txtRackNO);
            }, 900)
            return false;
        }
        // $("#brnBin").hide();
        // $("#btnRack").show();
    });

    //$('#txtBinno').keypress(function (event) {

    //    if (event.which == 13) {
    //        var JCompCode = $("#DDLCompCode").find("option:selected").val();
    //        if (JCompCode == "") {
    //            alert("Please Select CompCode")
    //            return;
    //        }
    //        var txtRackNO = $("#txtRackNO").val();
    //        if (txtRackNO == "") {
    //            alert("Do You Want To Create New Bin No. ")
    //            return false;
    //        }
    //        var txtCapacity = $("#txtCapacity").val();
    //        if (txtCapacity == "") {
    //            alert("Please Enter Capacity ")
    //            return false;
    //        }

    //        GetRackID()
    //        setTimeout(function () {
    //            InsertBinName();
    //        }, 800)
    //        setTimeout(function () {
    //            BindReport('');
    //        }, 900)
    //        return false;
    //    }

    //    // $("#brnBin").show();
    //    //  $("#btnRack").hide();

    //});
    //$('#txtCapacity').keypress(function (event) {
    //    if (event.which == 13) {
    //        var JCompCode = $("#DDLCompCode").find("option:selected").val();
    //        if (JCompCode == "") {
    //            alert("Please Select CompCode")
    //            return;
    //        }
    //        var txtRackNO = $("#txtRackNO").val();
    //        if (txtRackNO == "") {
    //            alert("Please Enete Bin No.!")
    //            return false;
    //        }
    //        var txtCapacity = $("#txtCapacity").val();
    //        if (txtCapacity == "") {
    //            alert("Please Enter Capacity ")
    //            return false;
    //        }

    //        GetRackID()
    //        setTimeout(function () {
    //            InsertBinName();
    //        }, 800)
    //        setTimeout(function () {
    //            BindReport('');
    //        }, 900)
    //        return false;
    //    }

    //    // $("#brnBin").show();
    //    //  $("#btnRack").hide();

    //});
    //$("#btnRack").click(function () {
    //    var JCompCode = $("#DDLCompCode").find("option:selected").val();
    //    if (JCompCode == "") {
    //        alert("Do You Want To Create New Rack No.")
    //        return;
    //    }
    //    var txtRackNO1 = $("#txtRackNO").val();
    //    if (txtRackNO1 == "" || txtRackNO1.trim() == "-Select-" || txtRackNO1 == "0") {
    //        alert("Please Enter Rack NO")
    //        return;
    //    }
    //    Insertdata();
    //    var txtRackNO = $("#txtRackNO").val();
    //    BindReport(txtRackNO);
    //})
    //$("#brnBin").click(function () {
    //    var JCompCode = $("#DDLCompCode").find("option:selected").val();
    //    if (JCompCode == "") {
    //        alert("Please Select CompCode")
    //        return;
    //    }
    //    var txtRackNO = $("#txtRackNO").val();
    //    if (txtRackNO == "") {
    //        alert("Do You Want To Create New Bin No. ")
    //        return false;
    //    }

    //    var txtCapacity = $("#txtCapacity").val();
    //    if (txtCapacity == "" || txtCapacity == "0") {
    //        alert("Please Enter Capacity! ")
    //        return false;
    //    }


    //    GetRackID()
    //    setTimeout(function () {
    //        InsertBinName();
    //    }, 800)
    //    setTimeout(function () {
    //        BindReport('');
    //    }, 900)

    //})

    $("#txtCapacity").keypress(function (event) {
        if (event.which != 8 && isNaN(String.fromCharCode(event.which))) {
            event.preventDefault();
        }
    });

    $("#btnSave").click(function () {

        var JCompCode = $("#DDLCompCode").find("option:selected").val();
        if (JCompCode == "") {
            alert("Please Select CompCode")
            return;
        }
        var txtRackNO1 = $("#txtRackNO").val();
        if (txtRackNO1 == "" || txtRackNO1.trim() == "-Select-" || txtRackNO1 == "0") {
            alert("Please Enter Rack NO!")
            return;
        }
        var txtRackNO = $("#txtBinno").val();
        if (txtRackNO == "") {
            alert("Please Enete Bin No.!")
            return false;
        }
        var txtCapacity = $("#txtCapacity").val();
        if (txtCapacity == "" || txtCapacity == "0") {
            alert("Please Enter Capacity! ")
            return false;
        }
        var DDLRackNO = $("#DDLRackNO").find("option:selected").text();
        if (DDLRackNO.trim() == txtRackNO1.trim()) {
            GetRackID()
            setTimeout(function () {
                InsertBinName();
            }, 800)
            setTimeout(function () {
                BindReport('');
                BindRackNO();
            }, 900)

        } else {

            Insertdata();
            GetRackID()
            setTimeout(function () {
                InsertBinName();
            }, 800)
            setTimeout(function () {
                BindReport('');
                BindRackNO();
            }, 900)
        }
    })
   
  //  $("#txtBinno").val('');
   // $("#txtCapacity").val('');
});
function BindCompCode() {
    $('#DDLCompCode').find('option').remove();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",

        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLCompCode').append($("<option selected='true'></option>").attr("value", "").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLCompCode').append($("<option></option>").attr("value", this.PREMISESID).text(this.PREMISES));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindRackNO() {

    $('#DDLRackNO').find('option').remove();
    var JCompCode = $("#DDLCompCode").find("option:selected").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/RackNO",

        contentType: "application/json; charset=utf-8",
        data: { CompCode: JSON.stringify(JCompCode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('#DDLRackNO').append($("<option></option>").attr("value", "").text("-Select-"));
            $.each(response.d, function () {
                $('#DDLRackNO').append($("<option></option>").attr("value", this.RackID).text(this.Rack));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Insertdata() {

    var JRackno = $("#txtRackNO").val()
    var JCompCode = $("#DDLCompCode").find("option:selected").val();

    $.ajax({

        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        url: URL + "/InesrtRackNo",
        data: "{'CompCode':'" + JCompCode + "','Rackno':'" + JRackno + "'}",
        async: false,
        success: function (response) {
            var ret = response.d;
            if (ret != 0) {
                //alert("Record saved successfully");
                GetRackID();
               
            } else {
                alert("This Rack no Already Exit");
            }
        },
        error: function () {
            alert("some problem in saving data");
        }
    });
}
function GetRackID() {

    var JRackno = $("#txtRackNO").val()
    var JCompCode = $("#DDLCompCode").find("option:selected").val();

    $.ajax({

        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        url: URL + "/GetBinID",
        data: "{'CompCode':'" + JCompCode + "','Rackno':'" + JRackno + "'}",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#HRackID').val(this.ID);
            })
        },
        error: function () {
            alert("some problem in saving data");
        }
    });
}
function InsertBinName() {

    var JRackid = $("#HRackID").val()
    var JBinNo = $("#txtBinno").val()
    var JtxtCapacity = $("#txtCapacity").val()
    $.ajax({

        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        url: URL + "/InesrtBinNo",
        data: "{'RackID':'" + JRackid + "','BinNO':'" + JBinNo + "','Capacity':'" + JtxtCapacity + "'}",
        async: false,
        success: function (response) {
            var ret = response.d;
            if (ret != 0) {
                alert("Record saved successfully");
                $("#txtRackNO").val('');
                $("#txtBinno").val('');
              //  $('#DDLRackNO').find('option').remove();
                $("#txtCapacity").val('');
            } else {
                alert("This Bin Name Already Exits");
                return;
            }
        },
        error: function () {
            alert("some problem in saving data");
        }
    });
}
function BindBinNo() {

    $('#txtBinno').val('');
    var JRackNO = $("#DDLRackNO").find("option:selected").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BinNO",
        contentType: "application/json; charset=utf-8",
        data: { RackID: JSON.stringify(JRackNO) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#txtBinno').val(this.BinName);
                $('#txtCapacity').val(this.Capacity);
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindReport(DDLRackNO) {

    $("#MasterStock").find("tr:gt(0)").remove();
    var DDLCompCode = $("#DDLCompCode").find("option:selected").val();
    var txtBinno = $("#txtBinno").val();

    var StrTable = "";
    var RowNo = 0;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStock",
        contentType: "application/json; charset=utf-8",
        data: {
            Compcode: JSON.stringify(DDLCompCode), Rack: JSON.stringify(DDLRackNO), BinName: JSON.stringify(txtBinno),
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var id = 0;
            var lenghtt = response.d.length
            var CHkDuP = "";
            var loop = 0;
            var id = 0;
            $.each(response.d, function () {
                id++;
                StrTable = '<tr><td rowspan="' + lenghtt + '" style="vertical-align: top;">' + this.Compcode + '</td><td>' + this.Rack + '</td><td>' + this.BinName + '</td><td style="text-align:right">' + this.Capacity + '</td></tr>';
                CHkDuP += '<tr id="TR' + id + '"><td>' + this.Rack + '</td><td>' + this.BinName + '</td><td style="text-align:right">' + this.Capacity + '</td></tr>';
            });
            $("#MasterStock").append(StrTable + CHkDuP);
            $("#TR" + lenghtt).hide();
        },
        failure: function (errMsg) {

            $('#errorMessage').text(errMsg);
        }
    });
}


