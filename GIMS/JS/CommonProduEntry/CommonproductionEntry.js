
var URL = "CommonProductionOrder.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;


$(document).ready(function () {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
    Holiday();
    checkholiday();
    //Get Only Sunday
    var sunday = new Date(),
      dow = sunday.getDay(),
      toAdd = dow === 0 ? 0 : 7 - dow;
    var datesunday = toAdd
    function noSunday(date) {
        var day = date.getDay();
        return [(day > 0), ''];
    };
    var Holidaydate = $("#Holidaydate").val();
    //se
    var Holidayd = $("#Holiday").val();
    if (Holidaydate != "") {
        $('#txtDate').datepicker({
            dateFormat: 'dd-M-yy',
            maxDate: 0,
            minDate: -2,
            onSelect: function (dateText, inst) {
                var date = new Date();
                var currdate = $.datepicker.formatDate("dd-M-yy", date)
                if (Holidaydate.trim() == dateText.trim()) {
                    alert('Selected Date Is Holiday Date.Please Choose Another Date')
                    $("#txtDate").val(currdate);
                }
                $("#txtStyle").val('');
                BindGridProduction();
            },
        }).datepicker("setDate", "0");

    } else if (Holidaydate == "") {
        if (datesunday != "0") {
            if (Holidayd == "") {
                $('#txtDate').datepicker({
                    dateFormat: 'dd-M-yy',
                    maxDate: 0,
                    minDate: -1,
                    beforeShowDay: noSunday,
                    onSelect: function (dateText, inst) {
                        var Holiday = $("#Holiday").val();
                        var dateMin = $('#txtDate').datepicker("getDate");
                        var rMin = new Date(dateMin.getFullYear(), dateMin.getMonth(), dateMin.getDate() - 1);
                        if (Holiday.trim() == dateText) {
                            alert('Selected Date Is Holiday Date.Please Choose Another Date')
                            $("#txtDate").val($.datepicker.formatDate('dd-M-yy', new Date(rMin)));
                        }
                        $("#txtStyle").val('');
                        BindGridProduction();
                    },
                }).datepicker("setDate", "0");
            } else {

                $('#txtDate').datepicker({
                    dateFormat: 'dd-M-yy',
                    maxDate: 0,
                    minDate: -1,
                    beforeShowDay: noSunday,
                    onSelect: function (dateText, inst) {
                        var Holiday = $("#Holiday").val();
                        var dateMin = $('#txtDate').datepicker("getDate");
                        var rMin = new Date(dateMin.getFullYear(), dateMin.getMonth(), dateMin.getDate() - 1);
                        if (Holiday.trim() == dateText) {
                            alert('Selected Date Is Holiday Date.Please Choose Another Date')
                            $("#txtDate").val($.datepicker.formatDate('dd-M-yy', new Date(rMin)));
                        }
                        $("#txtStyle").val('');
                        BindGridProduction();
                    },
                }).datepicker("setDate", -1);

            }
        } else {
            $('#txtDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
                minDate: -1,
                beforeShowDay: noSunday,
                onSelect: function (dateText, inst) {
                    $("#txtStyle").val('');
                    BindGridProduction();
                    var dateMin = $('#txtDate').datepicker("getDate");
                    var rMin = new Date(dateMin.getFullYear(), dateMin.getMonth(), dateMin.getDate() + 1);
                    var rMax = new Date(dateMin.getFullYear(), dateMin.getMonth(), dateMin.getDate() + 3);
                    if (dateText == Holidaydate.trim()) {
                        alert('Selected Date Is Holiday Date.Please Choose Another Date')
                        $('#txtDate').val($.datepicker.formatDate('dd-M-yy', new Date(rMax)));
                    }
                },
            }).datepicker("setDate", -1);
        }
    } else {

        $('#txtDate').datepicker({
            dateFormat: 'dd-M-yy',
            maxDate: 0,
            minDate: -1,
            beforeShowDay: function (date) {
                var day = date.getDay();
                return [(day > 0), ''];
            },
            onSelect: function (dateText, inst) {

                $("#txtStyle").val('');
                BindGridProduction();
            },
        }).datepicker("setDate", "0");
    }
    $('#DDLPremiss').change(function () {
        //  var DDLPremiss = $(this).find("option:selected").text();

    });
    $('#DDLStyle').change(function () {
        var DDLStyle = $(this).find("option:selected").text();
        $("#txtStyle").val(DDLStyle);
        BindJobber();
        BindGridProduction();
    });
    $('#DDLChallanNumberEdit').change(function () {

        FindJobberChaNOWise();

    });
    $('#DDLStyleEdit').change(function () {
        var DDLPremiss = $(this).find("option:selected").text();
        $("#txtStyleEdit").val(DDLPremiss);
        BindJobber();
        BinCh_Ord_No();
    });
    $('#btnEdit').toggle(function () {
        $("#HideShow").slideDown('fast');
        //  $("#HideShow").slideDown({ direction: "Left" }, 50);
    }, function () {
        $('#HideShow').slideUp({ direction: "Left" }, "fast");
    });
    $("#btnview").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        BindGridProduction();
    })

    BindStyle();
    BindJobber();
    BinCh_Ord_No();
    BindGridProduction();
    $("#DDLPremiss").attr("disabled", "disabled");
    $("#DDLJobberEdit").change(function () {

        var JDDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();

        if (JDDLStyleEdit != 0) {
            JobbWiseCh_Ord_No();
        }
        else {

            BinCh_Ord_No();
        }
    })
    $('#txtStyle').keypress(function (event) {

        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        if (event.which == 13) {
            BindGridProduction();
            return false;
        }
    });
    $("#DDLJobber").change(function () {
        BindGridProduction();
    })
  

})
function OnLoadData(Dep_id, Compcode, DepartName, CompName, Address, InOutHouse) {


    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $("#HDepID").val(Dep_id);
    $("#HInOutHouse").val(InOutHouse);
    $("#HCompCode").val(Compcode);
    $("#lbldepartment").text(DepartName);
    $("#lblCompName").text(CompName);
    $("#lblAddress").text(Address);
    BindPrimises(Dep_id);
    $("#DDLPremiss").val(Compcode).attr("selected", "selected");
    $('.tdJobber').hide();
    if (InOutHouse == 1) {
        $('.tdJobber').hide()

    } else {

        $('.tdJobber').hide()
    }
}
function BindPrimises(Dep_id) {
    $('#DDLPremiss').find('option').remove();

    $.ajax(
  {
      type: "GET",
      url: URL + "/Premises",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(Dep_id),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#DDLPremiss').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#DDLPremiss').append($("<option></option>").attr("value", this.CompCode).text(this.PREMISES));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function BindStyle() {

    var JDep_id = $("#HDepID").val();
    var JDDLPremiss = $('#DDLPremiss').find("option:selected").val();
    $('#DDLStyle').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/Style",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(JDep_id), CompCode: JSON.stringify(JDDLPremiss),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#DDLStyle').append($("<option></option>").attr("value", 0).text('-Select-'));
          $('#DDLStyleEdit').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#DDLStyle').append($("<option></option>").attr("value", this.styleid).text(this.stylename));
              $('#DDLStyleEdit').append($("<option></option>").attr("value", this.styleid).text(this.stylename));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function BindJobber() {

    var JDep_id = $("#HDepID").val();
    var JDDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
    var JCompcode = $("#HCompCode").val();

    $('#DDLJobber').find('option').remove();
    $('#DDLJobberEdit').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/Jobber",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(JDep_id), Style: JSON.stringify(JDDLStyleEdit), Compcode: JSON.stringify(JCompcode),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $.each(response.d, function () {
              $('#DDLJobber').append($("<option></option>").attr("value", this.ptyName).text(this.NAME));
              $('#DDLJobberEdit').append($("<option></option>").attr("value", this.ptyName).text(this.NAME));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function BinCh_Ord_No() {

    var JDep_id = $("#HDepID").val();
    var JCompcode = $("#HCompCode").val();
    var JDDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();

    $('#DDLChallanNumberEdit').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/Ch_Ord_No",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(JDep_id), CompCode: JSON.stringify(JCompcode), Style: JSON.stringify(JDDLStyleEdit),

      },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#DDLChallanNumberEdit').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#DDLChallanNumberEdit').append($("<option></option>").attr("value", this.Ch_Ord_No).text(this.Ch_Ord_No));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function JobbWiseCh_Ord_No() {

    var JDep_id = $("#HDepID").val();
    var JCompcode = $("#HCompCode").val();
    var JDDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();

    var JDDLJobberEdit = $('#DDLJobberEdit').find("option:selected").val();

    $('#DDLChallanNumberEdit').find('option').remove();

    $.ajax(
  {
      type: "GET",
      url: URL + "/JobbWiseCh_Ord_No",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(JDep_id), Compcode: JSON.stringify(JCompcode), Style: JSON.stringify(JDDLStyleEdit), DDLJobbr: JSON.stringify(JDDLJobberEdit)
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $('#DDLChallanNumberEdit').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#DDLChallanNumberEdit').append($("<option></option>").attr("value", this.Ch_Ord_No).text(this.Ch_Ord_No));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function BindGridProduction() {

    var JDep_id = $("#HDepID").val();
    var JDDLPremiss = $('#DDLPremiss').find("option:selected").val();
    var JtxtDate = $("#txtDate").val();
    var JDDLStyle = $('#txtStyle').val();

    $('#CommProductionGrid').jqGrid('GridUnload')
    $("#CommProductionGrid").jqGrid({
        url: URL + "/CommProductionGrd",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Dep_id: JDep_id, Premises: JDDLPremiss, txtDate: JtxtDate, Styleid: JDDLStyle, },
        colNames: ['Buyer Name', 'Style', 'Key Number', '<label id="lbls2" class="header">RECEIVED</label>', '<label id="lbls2" class="header">ORDER QUANTITY</label>',
            '<label id="lbls2" class="header">Current Qty</label>', '<label id="lbls2" class="header">Bal Qty</label>', '', '', '', '', ''],
        colModel: [
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 100, search: false },

                        { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 100, search: true },
                        { name: 'KeyNo', index: 'KeyNo', align: 'left', width: 100, search: false },
                        { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 100, search: false },
                        { name: 'RecQty', index: 'RecQty', align: 'right', width: 100, search: false },
                        { name: 'BalQty', index: 'BalQty', align: 'right', width: 100, search: false, formatter: lblC_Qty },
                        { name: 'BalQty', index: 'BalQty', align: 'right', width: 100, search: false, formatter: lblLink },
                        //HiddenField
                        { name: 'BuyerId', index: 'BuyerId', align: 'left', hidden: true },
                          { name: 'JobberName', index: 'JobberName', align: 'left', width: 1, hidden: true },
                        { name: 'StyleName', index: 'StyleName', align: 'left', width: 1, hidden: true },
                        { name: 'size_type', index: 'size_type', align: 'left', width: 1, hidden: true },
                        { name: 'JobberId', index: 'JobberId', align: 'left', width: 1, hidden: true },

        ],
        pager: '#Pagging',
        height: 350,
        width: '1030',
        multiselect: false,
        rowNum: 2000,
        rowList: [50, 100, 200, 200, 500, 600, 800, 1000, 5000, 10000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        sortname: 'BuyerName',
        gridview: true,
        footerrow: false,
        ignoreCase: true,
        multiSearch: true,
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        gridComplete: function () {
        }
    });

    $("#CommProductionGrid").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
function lblC_Qty(cellvalue, options, rowObject) {
    return '<label style="display:none">' + cellvalue + '</label>';
}
function lblLink(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0)" id="Link_' + options.rowId + '" onclick="Link(' + options.rowId + ')">' + cellvalue + '</a>';
}
function Link(id) {

    var JDep_id = $("#HDepID").val();
    var DepartName = $("#lbldepartment").text();
    var JDDLPremiss = $('#DDLPremiss').find("option:selected").val();
    var JtxtDate = $("#txtDate").val();
    var StyleNo = $('#CommProductionGrid').jqGrid("getCell", id, 'StyleNo');
    var KeyNo = $('#CommProductionGrid').jqGrid("getCell", id, 'KeyNo');
    var StyleName = $('#CommProductionGrid').jqGrid("getCell", id, 'StyleName');
    var BuyerId = $('#CommProductionGrid').jqGrid("getCell", id, 'BuyerId');
    var size_type = $('#CommProductionGrid').jqGrid("getCell", id, 'size_type');
    var url = "";
    if (JDep_id != "27") {

        url = "../CommonProduction/CommonPopup.aspx?edit=add&StyleID=" + StyleName + "&Date=" + JtxtDate + "&dep_id=" + JDep_id + "&Dept=" + JDep_id + "&KeyNo=" + KeyNo + "&StyleName=" + StyleNo + "&PrintId=0&PrintName=0&Buyer=" + BuyerId + "&Premises=" + JDDLPremiss + "&SizeType=" + size_type + "&colour=0&ColorId=0&ProcessName=" + DepartName + "";
        window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

    } else {


        url = "../CommonProduction/CommonPopup.aspx?edit=add&StyleID=" + StyleName + "&Date=" + JtxtDate + "&dep_id=" + JDep_id + "&Dept=" + JDep_id + "&KeyNo=" + KeyNo + "&StyleName=" + StyleNo + "&PrintId=0&PrintName=0&Buyer=" + BuyerId + "&Premises=" + JDDLPremiss + "&SizeType=" + size_type + "&colour=0&ColorId=0&ProcessName=" + DepartName + "";
        window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
    }
}
function FindJobberChaNOWise() {

    var JDep_id = $("#HDepID").val();
    var DDLChallanNumberEdit = $('#DDLChallanNumberEdit').find("option:selected").val();
    var DDLJobberEdit = $('#DDLJobberEdit').find("option:selected").val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/FindJobberChaNOWise",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(JDep_id), ddl_Jobber: JSON.stringify(DDLJobberEdit), ddl_ChallanNo: JSON.stringify(DDLChallanNumberEdit),

      },
      dataType: "json",
      async: false,
      success: function (response) {
          var chno = response.d
          var DDLJobberEdit = $('#DDLJobberEdit').find("option:selected").val();
          if (DDLJobberEdit == "0") {

              var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").text();

              var JDep_id = $("#HDepID").val();
              var DepartName = $("#lbldepartment").text();
              var DDLJobberEdit = chno;
              var DDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
              var JCompcode = $("#HCompCode").val();
              var url = "";
              url = "../CommonProduction/CommonPopup.aspx?edit=edit&Dept=" + JDep_id + "&ProcessName=" + DepartName + "&Jobber=" + DDLJobberEdit + "&challanNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode + "&style=" + DDLStyleEdit + "";
              window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

          }
          else {

              var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").text();
              var JDep_id = $("#HDepID").val();
              var DepartName = $("#lbldepartment").text();
              var DDLJobberEdit = $('#DDLJobberEdit').find("option:selected").val();
              var DDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
              var JCompcode = $("#HCompCode").val();
              var url = "";
              url = "../CommonProduction/CommonPopup.aspx?edit=edit&Dept=" + JDep_id + "&ProcessName=" + DepartName + "&Jobber=" + DDLJobberEdit + "&challanNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode + "&style=" + DDLStyleEdit + "";
              window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');


          }

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });


}
function PrintPanel() {
    var panel = document.getElementById("MainGrid");
    var lblComName = document.getElementById("lblCompName");
    var lblcomadd = document.getElementById("lblAddress");
    var LblRepName = document.getElementById("lbldepartment");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html><head><title>DIV Contents</title></head>');

    printWindow.document.write('<body>');
    printWindow.document.write('<center>');
    printWindow.document.write('<span style="font-size:15px; font-weight:bold; font-family:verdana">' + lblComName.innerHTML + '</span>');
    printWindow.document.write('</br>');
    printWindow.document.write('<span style="font-size:14px;font-family:verdana">' + lblcomadd.innerHTML + '</span>');
    printWindow.document.write('</br>');
    printWindow.document.write('Production :<span style="font-size:14px;font-family:verdana;font-weight:bold" >' + LblRepName.innerHTML + " Order" + '</span>');
    printWindow.document.write('</center>');
    printWindow.document.write('</body></html>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    return false;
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
function checkholiday() {

    var Dep_id = $("#HDepID").val();
    var Compcode = $("#HCompCode").val();

    return $.ajax(
  {
      type: "GET",
      url: URL + "/TimeCheck",
      contentType: "application/json; charset=utf-8",
      data: { Dept: JSON.stringify(Dep_id), Premises: JSON.stringify(Compcode), },
      dataType: "json",
      async: false,
      success: function (response) {
          // alert(response.d)
          $("#Holidaydate").val(response.d);
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}

function Holiday() {

    var date = new Date();
    var currdate = $.datepicker.formatDate("dd-M-yy", date)

   // var txtDate = $("#txtDate").val();

    return $.ajax(
  {
      type: "GET",
      url: URL + "/Holiday",
      contentType: "application/json; charset=utf-8",
      data: { CDate: JSON.stringify(currdate), },
      dataType: "json",
      async: false,
      success: function (response) {
          //   alert(response.d)
          $("#Holiday").val(response.d);

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}

