
var URL = "CommonProductionReceive.aspx";

var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {

    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
    BindProcessCode();
    Holiday();
    checkholiday();

    var sunday = new Date(),
      dow = sunday.getDay(),
      toAdd = dow === 0 ? 0 : 7 - dow;
    var datesunday = toAdd
    function noSunday(date) {
        var day = date.getDay();
        return [(day > 0), ''];
    };

    var sunday = new Date(),
         dow = sunday.getDay(),
         toAdd = dow === 0 ? 0 : 7 - dow;
    var datesunday = toAdd

    function noSunday(date) {
        var day = date.getDay();
        return [(day > 0), ''];
    };
    var Holidaydate = $("#Holidaydate").val();
    var HiAdddays = $("#HiAdddays").val();
    var AddDays = 0;
    if (HiAdddays == 1) {
        AddDays = 0;
    } else if (HiAdddays > 15) {
        AddDays = -(HiAdddays);
    } else {
        AddDays = -(HiAdddays - 1);
    }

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
                    minDate: AddDays,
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
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;

        var DDLStyle = $(this).find("option:selected").text();
        $("#txtStyle").val(DDLStyle);
        BindJobber();
        BindGridProduction();
    });
    $('#DDLChallanNumberEdit').change(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").val();
        if (DDLChallanNumberEdit == "0")
            return;
        FindJobberChaNOWise();

    });
    $('#DDLStyleEdit').change(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        var DDLPremiss = $(this).find("option:selected").text();
        $("#txtStyleEdit").val(DDLPremiss);
        BindJobber();
        BinCh_Ord_No();
    });
    $('#btnEdit').click(function () {
        $('#HideShow').slideDown({ direction: "Left" }, "fast");
    });
    $("#btnview").click(function () {
        var Check = CheckSession();
        var number = Check.replace(/[^0-9]/g, '')
        if (number == 0)
            return;
        BindGridProduction();
    })

    BindStyle();

    Ch_BindStyle()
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

    $("#imageClose").click(function () {
        $('#HideShow').slideUp({ direction: "Left" }, "fast");
    })

})
function OnLoadData(Dep_id, Compcode, DepartName, CompName, Address, InOutHouse, Print) {


    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;

    $("#HDepID").val(Dep_id);
    $("#HInOutHouse").val(InOutHouse);
    $("#HCompCode").val(Compcode);
    $("#HPrint").val(Print);
    $("#lbldepartment").text(DepartName);
    $("#lblCompName").text(CompName);
    $("#lblAddress").text(Address);
    BindPrimises(Dep_id);
    $("#DDLPremiss").val(Compcode).attr("selected", "selected");
    $('.tdJobber').hide();
    if (InOutHouse == 1) {
        $('.tdJobber').show()

    } else {

        $('.tdJobber').hide()
    }

    AddDaysCheck();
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
    $('#DDLStyleEdit').find('option').remove();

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
          $('#DDLStyleEdit').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#DDLStyleEdit').append($("<option></option>").attr("value", this.styleid).text(this.stylename));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function Ch_BindStyle() {

    var JDep_id = $("#HDepID").val();
    var JDDLPremiss = $('#DDLPremiss').find("option:selected").val();
    var JtxtDate = $("#txtDate").val();
    var JDDLStyle = $('#txtStyle').val();
    var lblprocesscode = $("#Hlblprocesscode").val();
    var lblOrdercode = $("#HlblOrdercode").val();
    var lbl_RecCode = $("#Hlbl_RecCode").val();
    var lbldepartment = $("#lbldepartment").text();

    $('#DDLStyle').find('option').remove();

    $.ajax(
  {
      type: "GET",
      url: URL + "/Ch_Style",
      contentType: "application/json; charset=utf-8",
      data: {
          comcode: JSON.stringify(JDDLPremiss), Dep_id: JSON.stringify(JDep_id), txtDate: JSON.stringify(JtxtDate), ProcessCode: JSON.stringify(lblprocesscode),
          OrderCode: JSON.stringify(lblOrdercode), pr_recievecode: JSON.stringify(lbl_RecCode), Department: JSON.stringify(lbldepartment),
          StyleId: JSON.stringify(JDDLStyle)

      },
      dataType: "json",
      async: false,
      success: function (response) {

          $('#DDLStyle').append($("<option></option>").attr("value", 0).text('-Select-'));
          $.each(response.d, function () {
              $('#DDLStyle').append($("<option></option>").attr("value", this.styleid).text(this.stylename));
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
    //var JDDLJobber = "";
    //var HInOutHouse = $("#HInOutHouse").val();
    //if (HInOutHouse == 1) {
    //    JDDLJobber = $('#DDLJobber').find("option:selected").val();
    //    JDDLStyle = "0";
    //} else {
    //    JDDLJobber = "";
    //}

    var lblprocesscode = $("#Hlblprocesscode").val();
    var lblOrdercode = $("#HlblOrdercode").val();
    var lbl_RecCode = $("#Hlbl_RecCode").val();
    var lbldepartment = $("#lbldepartment").text();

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
        postData: {
            comcode: JDDLPremiss, Dep_id: JDep_id, txtDate: JtxtDate, ProcessCode: lblprocesscode, OrderCode: lblOrdercode
            , pr_recievecode: lbl_RecCode, Department: lbldepartment, StyleId: JDDLStyle
        },

        colNames: ['Buyer Name', 'Style', 'Key Number', '<label id="lbls2" class="header">Plan Qty</label>', '<label id="lbls2" class="header">Order Qty</label>',
            '<label id="lbls2" class="header">Pre </br> Rec Qty</label>', '<label id="lbls2" class="header">Current </br> Rec Qty</label>', '<label id="lbls2" class="header">Bal Qty</label>', '', '', '', ''],
        colModel: [
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 100, search: false },
                        //{ name: 'JobberName', index: 'JobberName', align: 'left', width: 100, search: false },
                        { name: 'StyleNo', index: 'StyleNo', align: 'left', width: 120, search: true },
                        { name: 'Key_Number', index: 'Key_Number', align: 'left', width: 100, search: false },
                        { name: 'PLAnQty', index: 'PLAnQty', align: 'right', width: 100, search: false },
                        { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 100, search: false },
                        { name: 'RecQty', index: 'RecQTy', align: 'right', width: 100, search: false, },
                        { name: 'cQty', index: 'CQty', align: 'right', width: 100, search: false, },
                        { name: 'balQty', index: 'balQty', align: 'right', width: 100, search: false, formatter: lblLink },
                        { name: 'BuyerId', index: 'BuyerId', align: 'left', hidden: true },
                        { name: 'StyleId', index: 'StyleId', align: 'left', width: 1, hidden: true },
                        { name: 'size_type', index: 'size_type', align: 'left', width: 1, hidden: true },
                        { name: 'buyerid', index: 'buyerid', align: 'left', width: 1, hidden: true },

        ],
        pager: '#Pagging',
        height: 350,
        width: '980',
        multiselect: false,
        rowNum: 2000,
        rowList: [50, 100, 200, 200, 500, 600, 800, 1000, 5000, 10000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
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
            var idDetails = jQuery("#CommProductionGrid").getDataIDs();
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var cQty = $('#CommProductionGrid').jqGrid('getCell', CurrRow, 'cQty')
                if (cQty != "" && cQty != "0") {
                    $("#" + CurrRow).find("td").css("color", "red");
                }
            }
        }
    });

    $("#CommProductionGrid").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
function lblLink(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0)" id="Link_' + options.rowId + '" onclick="Link(' + options.rowId + ')">' + cellvalue + '</a>';
}
function Link(id) {

    var JDep_id = $("#HDepID").val();
    var JPrint = $("#HPrint").val();
    var DepartName = $("#lbldepartment").text();
    var JDDLPremiss = $('#DDLPremiss').find("option:selected").val();
    var JtxtDate = $("#txtDate").val();
    var StyleID = $('#CommProductionGrid').jqGrid("getCell", id, 'StyleId');
    var KeyNo = $('#CommProductionGrid').jqGrid("getCell", id, 'Key_Number');
    var StyleName = $('#CommProductionGrid').jqGrid("getCell", id, 'StyleNo');
    var BuyerId = $('#CommProductionGrid').jqGrid("getCell", id, 'buyerid');
    var cQty = $('#Link_' + id).text();
    var lblprocesscode = $("#Hlblprocesscode").val();
    var lblOrdercode = $("#HlblOrdercode").val();
    var lbl_RecCode = $("#Hlbl_RecCode").val();

    var url = "";
    if (cQty != "0") {
        if (JDep_id == "3") {
            //
            url = "../../Entry/Received/CuttingEntry_SizeWise/DefaultPopup.aspx?Type=Size_entry&Styles=" + StyleID + "&Premises=" + JDDLPremiss + "&Department=" + DepartName
            + "&Date=" + JtxtDate + "&LineNO=0&Hour=0&Mode=ForSize&Check=1&dep_id=" + JDep_id + "&Process_code=" + lblprocesscode + "&pr_ordercode=" + lblOrdercode
            + "&pr_recieveall=" + lbl_RecCode + "&key_number=" + KeyNo + "&styleName=" + StyleName + "&buyerid=" + BuyerId + "";
            window.open(url, 'popup_window322ippedDetai', 'width=1050,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        } else {
            url = "../CommonProduction/ProductionEnteryReceiving.aspx?Type=Size_entry&Styles=" + StyleID + "&Premises=" + JDDLPremiss + "&Department=" + DepartName
            + "&Date=" + JtxtDate + "&LineNO=0&Hour=0&Mode=ForSize&Check=1&dep_id=" + JDep_id + "&Process_code=" + lblprocesscode + "&pr_ordercode=" + lblOrdercode
            + "&pr_recieveall=" + lbl_RecCode + "&key_number=" + KeyNo + "&styleName=" + StyleName + "&buyerid=" + BuyerId + "";
            window.open(url, 'popup_window322ippedDetai', 'width=1050,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }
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
          var HDepID = $("#HDepID").val();
          if (HDepID == "45") {

              var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").text();
              var JPrint = $("#HPrint").val();
              var JDep_id = $("#HDepID").val();
              var DepartName = $("#lbldepartment").text();
              var DDLJobberEdit = chno;
              var DDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
              var JCompcode = $("#HCompCode").val();

              var lblprocesscode = $("#Hlblprocesscode").val();
              var lblOrdercode = $("#HlblOrdercode").val();
              var lbl_RecCode = $("#Hlbl_RecCode").val();
              var url = "";
              url = "../CommonProduction/ProductionEnteryReceiving.aspx?Type=edit&dep_id=" + JDep_id + "&ProcessName=" + DepartName + "&Jobber=" + DDLJobberEdit + "&ChNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode
                  + "&Process_code=" + lblprocesscode + "&pr_ordercode=" + lblOrdercode + "&pr_recieveall=" + lbl_RecCode + "&style=" + DDLStyleEdit + "&ChallanType=Fabrication Return";
              window.open(url, 'popup_window322ippedDetai', 'width=1050,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
          } else {

              if (DDLJobberEdit == "0") {
                  var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").text();
                  var JPrint = $("#HPrint").val();
                  var JDep_id = $("#HDepID").val();
                  var DepartName = $("#lbldepartment").text();
                  var DDLJobberEdit = chno;
                  var DDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
                  var JCompcode = $("#HCompCode").val();

                  var lblprocesscode = $("#Hlblprocesscode").val();
                  var lblOrdercode = $("#HlblOrdercode").val();
                  var lbl_RecCode = $("#Hlbl_RecCode").val();

                  var url = "";
                  url = "../../../Reports/Default.aspx?Type=edit&dep_id=" + JDep_id + "&ProcessName=" + DepartName + "&Jobber=" + DDLJobberEdit + "&ChNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode
                      + "&Process_code=" + lblprocesscode + "&pr_ordercode=" + lblOrdercode + "&pr_recieveall=" + lbl_RecCode + "&style=" + DDLStyleEdit + "&ChallanType=Fabrication Return";
                  window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

              }
              else {

                  var JPrint = $("#HPrint").val();
                  var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").text();
                  var JDep_id = $("#HDepID").val();
                  var DepartName = $("#lbldepartment").text();
                  var DDLJobberEdit = $('#DDLJobberEdit').find("option:selected").val();
                  var DDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
                  var JCompcode = $("#HCompCode").val();
                  var lblprocesscode = $("#Hlblprocesscode").val();
                  var lblOrdercode = $("#HlblOrdercode").val();
                  var lbl_RecCode = $("#Hlbl_RecCode").val();

                  var url = "";
                  url = "../../../Reports/Default.aspx?Type=edit&dep_id=" + JDep_id + "&ProcessName=" + DepartName + "&Jobber=" + DDLJobberEdit + "&ChNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode
                   + "&Process_code=" + lblprocesscode + "&pr_ordercode=" + lblOrdercode + "&pr_recieveall=" + lbl_RecCode + "&style=" + DDLStyleEdit + "&ChallanType=Fabrication Return";
                  window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
              }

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
function BindProcessCode() {

    var Dep_id = $("#HDepID").val();

    return $.ajax(
  {
      type: "GET",
      url: URL + "/BindProcessCode",
      contentType: "application/json; charset=utf-8",
      data: { Dep_id: JSON.stringify(Dep_id), },
      dataType: "json",
      async: false,
      success: function (response) {
          $.each(response.d, function () {
              $("#Hlblprocesscode").val(this.lblprocesscode);
              $("#HlblOrdercode").val(this.lblOrdercode);
              $("#Hlbl_RecCode").val(this.lbl_RecCode);
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}
function Holiday() {

    var date = new Date();
    var currdate = $.datepicker.formatDate("dd-M-yy", date)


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


function AddDaysCheck() {
    var Dep_id = $("#HDepID").val();

    return $.ajax(
  {
      type: "GET",
      url: URL + "/AddDaysCheck",
      contentType: "application/json; charset=utf-8",
      data: { Dep_ID: JSON.stringify(Dep_id), },
      dataType: "json",
      async: false,
      success: function (response) {
          $("#HiAdddays").val(response.d);

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}

////////////////// Print

//if (DDLJobberEdit == "0") {
//    var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").text();
//    var JPrint = $("#HPrint").val();
//    var JDep_id = $("#HDepID").val();
//    var DepartName = $("#lbldepartment").text();
//    var DDLJobberEdit = chno;
//    var DDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
//    var JCompcode = $("#HCompCode").val();

//    var lblprocesscode = $("#Hlblprocesscode").val();
//    var lblOrdercode = $("#HlblOrdercode").val();
//    var lbl_RecCode = $("#Hlbl_RecCode").val();

//    var url = "";
//    url = "../../../Reports/Default.aspx?Type=edit&dep_id=" + JDep_id + "&ProcessName=" + DepartName + "&Jobber=" + DDLJobberEdit + "&ChNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode
//        + "&Process_code=" + lblprocesscode + "&pr_ordercode=" + lblOrdercode + "&pr_recieveall=" + lbl_RecCode + "&style=" + DDLStyleEdit + "&ChallanType=Fabrication Return";
//    window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

//}
//else {

//    var JPrint = $("#HPrint").val();
//    var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").text();
//    var JDep_id = $("#HDepID").val();
//    var DepartName = $("#lbldepartment").text();
//    var DDLJobberEdit = $('#DDLJobberEdit').find("option:selected").val();
//    var DDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
//    var JCompcode = $("#HCompCode").val();
//    var lblprocesscode = $("#Hlblprocesscode").val();
//    var lblOrdercode = $("#HlblOrdercode").val();
//    var lbl_RecCode = $("#Hlbl_RecCode").val();

//    var url = "";
//    url = "../../../Reports/Default.aspx?Type=edit&dep_id=" + JDep_id + "&ProcessName=" + DepartName + "&Jobber=" + DDLJobberEdit + "&ChNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode
//     + "&Process_code=" + lblprocesscode + "&pr_ordercode=" + lblOrdercode + "&pr_recieveall=" + lbl_RecCode + "&style=" + DDLStyleEdit + "&ChallanType=Fabrication Return";
//    window.open(url, 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
//}