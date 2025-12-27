
var URL = "Learning_Curve.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var chekVal = "0";
$(document).ready(function () {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $("#btnAdd").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;


        $('#HideShow').slideToggle("fast");
        $('#DDLBuyer').find('option').remove();
        $('#DDLGDescription').find('option').remove();
        $("#txtLearnCurveDec").val('');

        BindLCDescription();
    })
    $("#btnEdit").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        $('#HideShow').slideToggle("fast");
        var DDLLCDescription = $("#DDLLCDescription").find("option:selected").text();
        $("#txtLearnCurveDec").val(DDLLCDescription);


        chekVal = 1;
        BindBUYER_NAME(chekVal);
        BindGarmentDescription(chekVal);
        BindRemarks(chekVal);
        BindDayWiseEfficience();
    })
    $("#btnSave").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var txtLearnCurveDec = $("#txtLearnCurveDec").val();
        if (txtLearnCurveDec == "") {
            alert("Please Enter Learning Curve Description")
            return false;
        }
        var DDLBuyer = $("#DDLBuyer").find("option:selected").val();
        if (DDLBuyer == "0") {
            alert("Please Select Buyer")
            return false;
        }

        SaveLearningCurve();
    })
    $("#btnCLR").click(function () {
        location.reload();
    });
    $('.txtDays').keypress(function (event) {
        if (event.which != 8 && isNaN(String.fromCharCode(event.which))) {
            event.preventDefault();
            var GetHideValue = String.fromCharCode(event.which);
            if (GetHideValue.trim().toUpperCase() == "L") {
                $(this).val("LS");
            }
        }
    });


})
function OnLoadDataCS(compcode) {
    $("#HCompCode").val(compcode);
}
function BindLCDescription() {
    var compcode = $("#HCompCode").val();
    $('#DDLLCDescription').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/BindLCDescription",
      contentType: "application/json; charset=utf-8",
      data: {
          CompCode: JSON.stringify(compcode),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $.each(response.d, function () {
              $('#DDLLCDescription').append($("<option></option>").attr("value", this.LC_ID).text(this.LCDescription));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}
function BindBUYER_NAME(chekVal) {
    var DDLLCDescription = "";
    if (chekVal == 0) {
        DDLLCDescription = 0;
    } else {
        DDLLCDescription = $("#DDLLCDescription").find("option:selected").val();
    }
    var compcode = $("#HCompCode").val();

    $('#DDLBuyer').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/BindBUYER_NAME",
      contentType: "application/json; charset=utf-8",
      data: {
          CompCode: JSON.stringify(compcode), LC_ID: JSON.stringify(DDLLCDescription), JchekVal: JSON.stringify(chekVal),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          //  $('#DDLBuyer').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#DDLBuyer').append($("<option></option>").attr("value", this.ID).text(this.BUYER_NAME));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}
function BindGarmentDescription(chekVal) {

    var DDLLCDescription = "";
    if (chekVal == 0) {
        DDLLCDescription = 0;
    } else {
        DDLLCDescription = $("#DDLLCDescription").find("option:selected").val();
    }
    var DDLBuyer = $("#DDLBuyer").find("option:selected").val();
    var compcode = $("#HCompCode").val();

    $('#DDLGDescription').find('option').remove();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindGarmentDescription",
      contentType: "application/json; charset=utf-8",
      data: {
          CompCode: JSON.stringify(compcode), LC_ID: JSON.stringify(DDLLCDescription), BuyerID: JSON.stringify(DDLBuyer), JchekVal: JSON.stringify(chekVal),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          // $('#DDLGDescription').append($("<option></option>").attr("value",0).text('-Select-'));
          $.each(response.d, function () {
              $('#DDLGDescription').append($("<option></option>").attr("value", this.GarmentDescription).text(this.GarmentDescription));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}
function BindRemarks() {

    var DDLLCDescription = $("#DDLLCDescription").find("option:selected").val();
    var DDLBuyer = $("#DDLBuyer").find("option:selected").val();
    var DDLGDescription = $("#DDLGDescription").find("option:selected").val();
    var compcode = $("#HCompCode").val();
    $('#txtarea').val('');


    $.ajax(
  {
      type: "GET",
      url: URL + "/BindRemarks",
      contentType: "application/json; charset=utf-8",
      data: {
          CompCode: JSON.stringify(compcode), LC_ID: JSON.stringify(DDLLCDescription), BuyerID: JSON.stringify(DDLBuyer), GarmentDescription: JSON.stringify(DDLGDescription),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $("#txtarea").val(response.d);
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}
function BindDayWiseEfficience() {
    var DDLBuyer = "";
    var DDLGDescription = "";
    var DDLBuyer1q = $('#DDLBuyer').find('option').length;
    var DDLGDescription1 = $("#DDLGDescription").find('option').length;

    var DDLLCDescription = $("#DDLLCDescription").find("option:selected").val();

    if (DDLBuyer1q == 0) {
        DDLBuyer = 0;
    } else {

        DDLBuyer = $("#DDLBuyer").find("option:selected").val();
    }
    if (DDLGDescription1 == 0) {
        DDLGDescription = 0;
    } else {

        DDLGDescription = $("#DDLGDescription").find("option:selected").val();
    }
    var compcode = $("#HCompCode").val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindDayWiseEfficience",
      contentType: "application/json; charset=utf-8",
      data: {
          CompCode: JSON.stringify(compcode), LC_ID: JSON.stringify(DDLLCDescription), BuyerID: JSON.stringify(DDLBuyer), GarmentDescription: JSON.stringify(DDLGDescription),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          var ret = response.d;
          if (ret != "") {
              $('#DayWiseEfficience').empty();
          } else {
              EmptyTableText();
          }
          var id = 0;
          $.each(response.d, function () {
              var EFF = "";
              if (this.Eff == "-1") {
                  EFF = "LS";
              } else {
                  EFF = this.Eff;
              }
              id++;
              ApdStr = ""
              ApdStr += "<tr style='border-top:1px solid' ><td><label id='lblDAY-" + id + "'>" + this.DayName + "</label></td><td><input type='text' id='txtDay_" + id + "' class='txtrebind'  onkeypress='CheckValidateR(" + id + ",event);' value='" + EFF + "';/></td></tr>"
              $('#DayWiseEfficience').append(ApdStr);

          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });
}
function Onblur() {

    BindBUYER_NAME('0');
    BindGarmentDescription('0');

}
function SaveLearningCurve() {

    var GridJdata = gettableData();
    var JLCD_ID = "";
    if (chekVal == "0") {
        var JLCD_ID = 0;
    } else {
        JLCD_ID = $("#DDLLCDescription").find("option:selected").val();
    }
    $.ajax({
        type: 'POST',
        url: URL + "/InsertRecord",
        data: "{SaveData:" + JSON.stringify(GridJdata) + ",LCD_IDD:" + JSON.stringify(JLCD_ID) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {

            var ret = r.d;
            if (ret != 0) {
                alert("Save SuccessFully")

            } else {

                alert("Please Try Again");
            }

        }
    });

}
function gettableData() {

    var GridJdata = new Array();
    var rowCount = $('#DayWiseEfficience tr').length;
    var Arrindex = 0;
    for (var j = 1; j <= rowCount; j++) {
        var CurrRow = j + 0;
        GridJdata[Arrindex] = {
            "LCDescription": $("#txtLearnCurveDec").val()
           , "BuyerID": $("#DDLBuyer").find("option:selected").val()
           , "GarmentDescription": $("#DDLGDescription").find("option:selected").text()
           , "Remarks": $("#txtarea").val()
           , "DaysName": $("#lblDAY-" + CurrRow + "").text()
           , "Eff": $("#txtDay_" + CurrRow + "").val()
           , "CompCode": $("#HCompCode").val()

        }
        Arrindex += 1;
    }
    return GridJdata;
}
function CheckValidateR(id, event) {
    if (event.which != 8 && isNaN(String.fromCharCode(event.which))) {
        event.preventDefault();
        var GetHideValue = String.fromCharCode(event.which);
        if (GetHideValue.trim().toUpperCase() == "L") {
            $("#txtDay_" + id).val("LS");
        }
    }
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

function EmptyTableText() {
    $("#txtDay_1").val(0);
    $("#txtDay_2").val(0);
    $("#txtDay_3").val(0);
    $("#txtDay_4").val(0);
    $("#txtDay_5").val(0);
    $("#txtDay_6").val(0);
    $("#txtDay_7").val(0);
    $("#txtDay_8").val(0);
    $("#txtDay_9").val(0);
    $("#txtDay_10").val(0);

}
