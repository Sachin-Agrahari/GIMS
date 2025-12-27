var URL = "MultiStyleReceiving.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {

    $("#DDLJobberEdit").change(function () {

        var JDDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();

        if (JDDLStyleEdit != 0) {
            JobbWiseCh_Ord_No();
        }
        else {
            BinCh_Ord_No();
        }
    })
    $("#imageClose").click(function () {
        $('#HideShow').hide();
    })
    BindPartyApi("DvBuyer", 1, {
        dropDownWidth: 250, dropDownHeight: 200, width: 200, height: 25, placeHolder: 'Buyer ...'
       , searchMode: 'containsignorecase', autoComplete: true
    });

    //$("#ddlStyle").multiselect({
    //    columns: 1,
    //    placeholder: 'Select Style',
    //    search: true,
    //    searchOptions: {
    //        'default': 'Search Style'
    //    },
    //    selectAll: true,
    //    maxWidth: 200
    //});
    //$("#ddlKeyNo").multiselect({
    //    columns: 1,
    //    placeholder: 'Select Key No',
    //    search: true,
    //    searchOptions: {
    //        'default': 'Search Key No'
    //    },
    //    selectAll: true,
    //    maxWidth: 200
    //});


    $("#btnAdd").click(function () {

        $("#DvSearch").dialog({
            autoOpen: false,
            modal: true,
            height: 310,
            width: 300,
            title: '',
            id: "ifrmaAddMode",
        });

        $("#DvSearch").dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px")
            .css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

        $("#DvChallanNo").jqxComboBox({ width: 200, dropDownWidth: 200, placeHolder: 'Challan No ...' });



    })

    $("#DvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindApiMultiStyle("ddlStyle", "DvStyle", item.value, 0, 0, {
                    dropDownWidth: 250, dropDownHeight: 200, width: 200, height: 25, placeHolder: 'Buyer ...'
                     , searchMode: 'containsignorecase', autoComplete: true
                });
            }
        }
    });

    //$("#ddlStyle").igCombo({
    //    selectionChanged: function (evt, ui) {
    //        alert('dsfdsg');
    //    }
    //});


    $("#DvBuyer").on('select', function (event) {
        if (event.args) {
            var item = event.args.item;
            if (item) {
                BindApiMultiStyle("ddlStyle", "DvStyle", item.value, 0, 0, {
                    dropDownWidth: 250, dropDownHeight: 200, width: 200, height: 25, placeHolder: 'Buyer ...'
                     , searchMode: 'containsignorecase', autoComplete: true
                });
            }
        }
    });
    $(document).delegate("#ddlStyle", "igcomboselectionchanged", function (evt, ui) {
        var AllItems = GetSelectedItemfromDropDown(evt.currentTarget.id);
        if (AllItems == "")
            AllItems = "0";

        BindMultiKeyNoApi("ddlKeyNo", AllItems, 0, 0, {
                    dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Key Number ...'
                    , searchMode: 'containsignorecase', autoComplete: true
                });
    });

    $(document).delegate("#ddlKeyNo", "igcomboselectionchanged", function (evt, ui) {
        var AllItems = GetSelectedItemfromDropDown(evt.currentTarget.id);
        alert(AllItems)

        //BindMultiKeyNoApi("ddlKeyNo", AllItems, 0, 0, {
        //    dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Key Number ...'
        //            , searchMode: 'containsignorecase', autoComplete: true
        //});

    });

    //$("#ddlStyle").change(function () {

    //    var StyleID = $("#ddlStyle").val();

    //    BindMultiKeyNoApi("ddlKeyNo", StyleID, 0, 0, {
    //        dropDownWidth: 200, width: 120, height: 25, placeHolder: 'Key Number ...'
    //        , searchMode: 'containsignorecase', autoComplete: true
    //    });

    //});

});



function BindPremises(LoginName) {
    $('#DDLPremiss').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/Premises",
      contentType: "application/json; charset=utf-8",
      data: {
          LoginName: JSON.stringify(LoginName),
      },
      dataType: "json",
      async: false,
      success: function (response) {
          $.each(response.d, function () {
              $('#DDLPremiss').append($("<option></option>").attr("value", this.CompCode).text(this.PREMISES));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function BindDate() {

    var Dep_id = $("#HDepID").val();
    var Compcode = $("#HCompCode").val();
    $('#DDLDate').find('option').remove();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindDate",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(Dep_id), CompCode: JSON.stringify(Compcode)
      },
      dataType: "json",
      async: false,
      success: function (response) {

          $.each(response.d, function () {
              $('#DDLDate').append($("<option></option>").attr("value", this.SDate).text(this.SDate));
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });

}
function BindEmbType(ActProType) {

    if (ActProType.trim() != "Palla") {
        $('#DDLType').append($("<option></option>").attr("value", "").text(""));
    }
    else {
        var k = 0;
        $.ajax(
      {
          type: "GET",
          url: URL + "/BindEmbType",
          contentType: "application/json; charset=utf-8",
          data: {

          },
          dataType: "json",
          async: false,
          success: function (response) {

              $.each(response.d, function () {
                  if (k == 0)
                      $('#DDLType').append($("<option selected='selected'></option>").attr("value", this.EmbValue).text(this.EmbType));
                  else
                      $('#DDLType').append($("<option></option>").attr("value", this.EmbValue).text(this.EmbType));
                  k += 1;
              });
          },
          failure: function (errMsg) {
              $('#errorMessage').text(errMsg);
          }
      });
    }

}

function BindGridProduction() {

    var JDep_id = $("#HDepID").val();
    var JDDLPremiss = $('#DDLPremiss').find("option:selected").val();
    var JDDLEmbType = "";

    JDDLEmbType = $('#DDLType').find("option:selected").text();

    var JtxtDate = $('#DDLDate').find("option:selected").val();

    var JDDLStyle = 0;
    var JProcessType = $("#HProcessType").val();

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
        postData: { Dep_id: JDep_id, Premises: JDDLPremiss, Styleid: JDDLStyle, DDLType: JDDLEmbType, ProcessType: JProcessType, DDate: JtxtDate },
        colNames: ['Buyer Name', 'Style', 'Key Number', '<label id="lbls2" class="header">Order Quantity</label>', '<label id="lbls2" class="header">Received Qty</label>',
            '<label id="lbls2" class="header">Bal Qty</label>', '', '', '', '', ''],
        colModel: [
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', search: false },
                        { name: 'StyleNo', index: 'StyleNo', align: 'left', search: true, formatter: lblStyleNO },
                        { name: 'KeyNo', index: 'KeyNo', align: 'left', search: false },
                        { name: 'OrderQty', index: 'OrderQty', align: 'right', search: false },
                        { name: 'RecQty', index: 'RecQty', align: 'right', search: false },
                        { name: 'BalQty', index: 'BalQty', align: 'right', search: false, formatter: lblLink },
                        { name: 'BuyerId', index: 'BuyerId', align: 'left', hidden: true },
                        { name: 'JobberName', index: 'JobberName', align: 'left', hidden: true },
                        { name: 'StyleName', index: 'StyleName', align: 'left', hidden: true },
                        { name: 'JobberId', index: 'JobberId', align: 'left', hidden: true },
                        { name: 'STYLENO', index: 'STYLENO', align: 'left', hidden: true },

        ],
        pager: '#Pagging',
        height: 350,
        width: "1150",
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
function lblStyleNO(cellvalue, options, rowObject) {
    return '<label style="" id="StyleNO_' + options.rowId + '">' + cellvalue + '</label>';
}
function lblC_Qty(cellvalue, options, rowObject) {
    return '<label style="display:none">' + cellvalue + '</label>';
}
function lblLink(cellvalue, options, rowObject) {
    return '<a href="javascript:void(0)" id="Link_' + options.rowId + '" onclick="Link(' + options.rowId + ')">' + cellvalue + '</a>';
}
function Link(id) {
    var Check = CheckSession();
    var number = Check.replace(/[^0-9]/g, '')
    if (number == 0)
        return;
    var EmbType = "";


    EmbType = $('#DDLType').find("option:selected").text();



    var JDep_id = $("#HDepID").val();
    var ProcessType = $("#HProcessType").val();
    var ActProType = $("#HActProType").val();
    var DepartName = $("#lbldepartment").text();
    var JDDLPremiss = $('#DDLPremiss').find("option:selected").val();
    var JtxtDate = $('#DDLDate').find("option:selected").val();
    var StyleNo = $("#StyleNO_" + id).text();;
    var KeyNo = $('#CommProductionGrid').jqGrid("getCell", id, 'KeyNo');
    var StyleID = $('#CommProductionGrid').jqGrid("getCell", id, 'StyleName');
    var BuyerId = $('#CommProductionGrid').jqGrid("getCell", id, 'BuyerId');
    var size_type = $('#CommProductionGrid').jqGrid("getCell", id, 'size_type');
    var url = "";


    if (ProcessType.trim().toUpperCase() == "ORDER") {
        url = "/Production_New/View/Palla/ProductionPallaEntryOrder.aspx?edit=add&StyleID=" + StyleID + "&Date=" + JtxtDate
            + "&dept_id=" + JDep_id + "&KeyNo=" + KeyNo + "&Buyer=" + BuyerId
            + "&Premises=" + JDDLPremiss + "&ProcessName=" + DepartName + "&EmbType=" + EmbType + "&ProcessType=" + ProcessType + "&ActProType=" + ActProType + "";
    } else if (ProcessType.trim().toUpperCase() == "RECEIVED") {
        url = "/Production_New/View/Palla/ProductionPallaEntryReceived.aspx?edit=add&StyleID=" + StyleID + "&Date=" + JtxtDate
            + "&dept_id=" + JDep_id + "&KeyNo=" + KeyNo + "&Buyer=" + BuyerId
            + "&Premises=" + JDDLPremiss + "&ProcessName=" + DepartName + "&EmbType=" + EmbType + "&ProcessType=" + ProcessType + "&ActProType=" + ActProType + "";
    } else if (ProcessType.trim().toUpperCase() == "RETURN") {
        url = "/Production_New/View/Palla/ProductionPallaEntryReturn.aspx?edit=add&StyleID=" + StyleID + "&Date=" + JtxtDate
            + "&dept_id=" + JDep_id + "&KeyNo=" + KeyNo + "&Buyer=" + BuyerId
            + "&Premises=" + JDDLPremiss + "&ProcessName=" + DepartName + "&EmbType=" + EmbType + "&ProcessType=" + ProcessType + "&ActProType=" + ActProType + "";
    } else if (ProcessType.trim().toUpperCase() == "REJECT") {
        url = "/Production_New/View/Palla/ProductionPallaEntryReject.aspx?edit=add&StyleID=" + StyleID + "&Date=" + JtxtDate
            + "&dept_id=" + JDep_id + "&KeyNo=" + KeyNo + "&Buyer=" + BuyerId
            + "&Premises=" + JDDLPremiss + "&ProcessName=" + DepartName + "&EmbType=" + EmbType + "&ProcessType=" + ProcessType + "&ActProType=" + ActProType + "";
    }
    else if (ProcessType.trim().toUpperCase() == "DISPATCH") {
        url = "/Production_New/View/Palla/ProductionPallaEntryDispatch.aspx?edit=add&StyleID=" + StyleID + "&Date=" + JtxtDate
            + "&dept_id=" + JDep_id + "&KeyNo=" + KeyNo + "&Buyer=" + BuyerId
            + "&Premises=" + JDDLPremiss + "&ProcessName=" + DepartName + "&EmbType=" + EmbType + "&ProcessType=" + ProcessType + "&ActProType=" + ActProType + "";

    }
    var DiaWidth = "100%";

    if ($(window).width() < 1024)
        DiaWidth = "99%";
    else if ($(window).width() > 1024 && $(window).width() <= 1280)
        DiaWidth = "80%";
    else
        DiaWidth = "74%";

    var $dialog = $('<div id="ifrmaAddMode" ></div>')
                .html('<iframe id="ifrmaAddMode" style="border: 0px; " src="' + url + '" width="100%" height="100%"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: true,
                    height: 610,
                    width: DiaWidth,
                    title: DepartName + "" + '<label id="LblAddEdit" style="Padding-left:150px">Add Mode</label>',
                    id: "ifrmaAddMode",
                });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");



}


function FindJobberChaNOWise() {

    var JDep_id = $("#HDepID").val();
    var DDLChallanNumberEdit = $('#DDLChallanNumberEdit').find("option:selected").val();
    var DDLJobberEdit = $('#DDLJobberEdit').find("option:selected").val();

    var DDEmbType = "";

    DDEmbType = $('#DDLType').find("option:selected").text();

    if ($("#HProcessType").val().trim().toUpperCase() == "RETURN") {

    }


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

          var Chnagewidth = "";
          if ($(window).width() < 1024) {
              Chnagewidth = "100%";
          } else {
              Chnagewidth = "76%";
          }
          var Dep_id = $("#HDepID").val();
          var DDLChallanNumberEdit = $("#DDLChallanNumberEdit").find("option:selected").text();
          if (DDLChallanNumberEdit == "-Select-")
              return;
          var JDep_id = $("#HDepID").val();
          var ActProType = $("#HActProType").val();
          var DepartName = $("#lbldepartment").text();
          var DDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
          var JCompcode = $("#HCompCode").val();
          var ProcessType = $("#HProcessType").val();
          var url = "";
          if (ProcessType.trim().toUpperCase() == "ORDER") {
              url = "/Production_New/View/Palla/ProductionPallaEntryOrder.aspx?edit=edit&dept_id=" + JDep_id + "&ProcessName=" + DepartName
                  + "&Jobber=" + response.d + "&challanNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode + "&EmbType=" + DDEmbType + "&ActProType=" + ActProType + "";
          } else if (ProcessType.trim().toUpperCase() == "RECEIVED") {
              url = "/Production_New/View/Palla/ProductionPallaEntryReceived.aspx?edit=edit&dept_id=" + JDep_id + "&ProcessName=" + DepartName
                  + "&Jobber=" + response.d + "&challanNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode + "&EmbType=" + DDEmbType + "&ActProType=" + ActProType + "";
          }
          else if (ProcessType.trim().toUpperCase() == "RETURN") {
              //url = "/Production_New/View/Palla/ProductionPallaEntryReturn.aspx?edit=edit&dept_id=" + JDep_id + "&ProcessName=" + DepartName
              //    + "&Jobber=" + response.d + "&challanNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode + "&EmbType=" + DDEmbType + "&ActProType=" + ActProType + "";

              url = "/Reports/PrintReport.aspx?ChallanNo=" + DDLChallanNumberEdit + "&MatType=P&Compcode=" + JCompcode + "&ReportName=Production&Option=1&Landscape=1";

          } else if (ProcessType.trim().toUpperCase() == "REJECT") {
              url = "/Production_New/View/Palla/ProductionPallaEntryReject.aspx?edit=edit&dept_id=" + JDep_id + "&ProcessName=" + DepartName
                  + "&Jobber=" + response.d + "&challanNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode + "&EmbType=" + DDEmbType + "&ActProType=" + ActProType + "";

          } else if (ProcessType.trim().toUpperCase() == "DISPATCH") {
              url = "/Production_New/View/Palla/ProductionPallaEntryDispatch.aspx?edit=edit&dept_id=" + JDep_id + "&ProcessName=" + DepartName
                  + "&Jobber=" + response.d + "&challanNo=" + DDLChallanNumberEdit + "&Premises=" + JCompcode + "&EmbType=" + DDEmbType + "&ActProType=" + ActProType + "";

          }
          var $dialog = $('<div id="ifrmaAddMode" ></div>')
                .html('<iframe id="ifrmaAddMode" style="border: 0px; " src="' + url + '" width="100%" height="100%"></iframe>')
                .dialog({
                    autoOpen: false,
                    modal: true,
                    height: 610,
                    width: Chnagewidth,
                    title: DepartName,// + "" + '<label id="LblAddEdit" style="Padding-left:150px">Edit Mode</label>',
                    id: "ifrmaAddMode",
                });
          $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");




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
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>   <link href="/css/CommonProduction/ComProdutionEntry.css" rel="stylesheet" />    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>     <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" /><title></title></head>');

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
        //printWindow.close();
    }, 500);
    return false;
}
function CheckSession() {

    var dept_id = $("#HDepID").val();
    var JCompcode = $("#HCompCode").val();
    var LoginName = $("#HLoginName").val();
    return $.ajax(
  {
      type: "GET",
      url: URL + "/CountSession",
      contentType: "application/json; charset=utf-8",
      data: { Compcode: JSON.stringify(JCompcode), LoginName: JSON.stringify(LoginName), dept_id: JSON.stringify(dept_id) },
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
// Edit case ***************************
function CBindStyle() {

    var JDep_id = $("#HDepID").val();
    var JDDLPremiss = $('#DDLPremiss').find("option:selected").val();
    var JDate = $('#DDLDate').find("option:selected").text();
    var DDLType = "";

    DDLType = $('#DDLType').find("option:selected").text();



    $('#DDLStyleEdit').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/ChStyle",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(JDep_id), CompCode: JSON.stringify(JDDLPremiss), Date: JSON.stringify(JDate), EmdType: JSON.stringify(DDLType)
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
function BindJobber() {

    var JDep_id = $("#HDepID").val();
    var JDDLStyleEdit = $('#DDLStyleEdit').find("option:selected").val();
    var JCompcode = $("#HCompCode").val();
    var JDate = $('#DDLDate').find("option:selected").text();

    var JEmbType = "";

    JEmbType = $('#DDLType').find("option:selected").text();


    $('#DDLJobber').find('option').remove();
    $('#DDLJobberEdit').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/Jobber",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(JDep_id), Style: JSON.stringify(JDDLStyleEdit), Compcode: JSON.stringify(JCompcode)
          , Date: JSON.stringify(JDate), EmbType: JSON.stringify(JEmbType)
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
    var JDate = $('#DDLDate').find("option:selected").text();

    var DDLType = "";

    DDLType = $('#DDLType').find("option:selected").text();
    $('#DDLChallanNumberEdit').find('option').remove();
    $.ajax(
  {
      type: "GET",
      url: URL + "/Ch_Ord_No",
      contentType: "application/json; charset=utf-8",
      data: {
          Dep_id: JSON.stringify(JDep_id), CompCode: JSON.stringify(JCompcode), Style: JSON.stringify(JDDLStyleEdit), Date: JSON.stringify(JDate)
          , EmdType: JSON.stringify(DDLType)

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
// End Edit ***************************
function BindMisProcess(Processtype) {

    $('#DDLMiscProcess').find('option').remove();
    var k = 0;

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindMiscProcess",
      contentType: "application/json; charset=utf-8",
      data: { Processtype: JSON.stringify(Processtype) },
      dataType: "json",
      async: false,
      success: function (response) {

          $.each(response.d, function () {
              if (k == 0) {
                  $('#DDLMiscProcess').append($("<option selected='selected'></option>").attr("value", this.EmbValue).text(this.EmbType));
                  $("#HDepID").val(this.EmbValue);
              }
              else
                  $('#DDLMiscProcess').append($("<option></option>").attr("value", this.EmbValue).text(this.EmbType));
              k += 1;
          });
      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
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



