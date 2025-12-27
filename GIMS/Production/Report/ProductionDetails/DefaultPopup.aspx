<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_ProductionDetails_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
        <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/MultiheaderGrid2.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <%@ Register Src="../../../ReportHeader/ReportHeader_UC.ascx" TagName="ReportHeader_UC" TagPrefix="uc2" %>
    
      <style type="text/css">
        .ui-igcombo-list {
            position: relative;
            overflow-x: hidden;
            overflow-y: auto;
            max-height: 300px !important;
        }

        .ui-jqgrid tr.jqgrow {
            outline-style: none;
            height: 29px !important;
        }

        .ui-state-default ui-th-column-header ui-th-ltr,.ui-jqgrid-resize ui-jqgrid-resize-ltr
        {
            height: 29px !important;
        }
        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 42px !important;
            text-align: left;
        }

        /*.ui-widget-content {
            border: 1px solid black !important;
        }*/

        /*.ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default {
            border: 1px solid black;
           color: #1e1717;
        }*/

        .ui-state-highlight, .ui-widget-content .ui-state-highlight, .ui-state-highlight {
            border: 1px solid #4897AA;
            background-color: #a8d6e1;
            color: #171414;
        }

        #TblGrid_ordered_qty, #TblGrid_PO_UOM, #TblGrid_CalGreyIssue {
            text-align: right;
        }

        .ui-jqgrid tr.jqgrow td {
            white-space: pre-wrap;
        }

        .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default {
            border: 1px solid #808080;
            background: url('WebResource.axd?d=yL3n01S00_A89-u-s0qUY0W0wlUW7ueA81Rlrengt-oFBq1giDh8JDqk9ItPH_EG1St9ar103RzuhnJ2ZXP9tyEDvkkMhm45uNsVrED1JoYUdShq3_2EVxAglTPDQE450Rd-F2YkSJzvOlFUU_x0sQfNWMU1&t=635419005247459772') 0 -400px repeat-x #f1f2f4;
            font-weight: bold;
            color: #2e6e9e;
        }

        .ui-jqgrid tr.footrow td {
            background: #d5d5d5;
        }
          #jqgh_TblProdData_Rate,#jqgh_TblProdData_Cost,#jqgh_TblProdData_ActRateData,#jqgh_TblProdData_ActPer,#jqgh_TblProdData_WIPData{
            text-align:right;
        }
    </style>
    <script type="text/javascript">
        var URL = "DefaultPopup.aspx";
        $(document).ready(function () {
            $("#TxtglobalSearch").show();
            var Key = "";
            Key = getUrlParameter('Key');
            var Key1 = getUrlParameter('Key1');
            if (Key != "") {
                $('#TrReportHeader').hide();
                $('#TrReportHeader1').show();
                $('#TRData1').hide();
                $('#TRData2').hide();
            }

            $("#ImgExcel").on("click", function () {
                var tab_text = $('#DvPrint').html();
                // window.open('data:application/vnd.ms-excel,' + encodeURIComponent(tab_text));

                var Key_Number = '';
                Key_Number = $('#HKey_Number').val();

                var dt = new Date();
                var day = dt.getDate();
                var month = dt.getMonth() + 1;
                var year = dt.getFullYear();
                var hour = dt.getHours();
                var mins = dt.getMinutes();
                //  var postfix = day + "." + month + "." + year + "_" + hour + "." + mins;
                var postfix = "Production" + Key_Number + "";

                var a = document.createElement('a');
                var data_type = 'data:application/vnd.ms-excel';
                a.href = data_type + ', ' + encodeURIComponent(tab_text);
                a.download = postfix + '.xls';
                a.click();
                e.preventDefault();

            });

            BindBuyer(Key);
            GetDatA(Key, 0, '');
            var Ctrl = 'DDLStyle';

            $("#" + Ctrl).igCombo({
                dataSource: null,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "DataValue",
                valueKey: "DataId",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                autoSelectFirstMatch: false,
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                allowCustomValue: true,
            });

            $("#DDLKey_Number").igCombo({
                dataSource: null,
                width: 150,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "DataValue",
                valueKey: "DataId",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                autoSelectFirstMatch: false,
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                allowCustomValue: true
            });

            $(document).delegate("#DDLBuyer", "igcomboselectionchanged", function (evt, ui) {
                var BuyerId = $("#DDLBuyer").igCombo("value");
                BindStyle(BuyerId);
            });
            $(document).delegate("#DDLStyle", "igcomboselectionchanged", function (evt, ui) {
                var BuyerId = $("#DDLBuyer").igCombo("value");
                var StyleNo = $("#DDLStyle").igCombo("text");
                BindKey_Number(BuyerId, StyleNo);
            });
            $('#BtnShow').click(function () {
                var Type = $("#DDLType").find('option:selected').val();
                var BuyerId = $("#DDLBuyer").igCombo("value");
                if (BuyerId.length == 0) {
                    BuyerId = 0;
                }
                var StyleID = $("#DDLFrom_Style").igCombo("value");
                if (StyleID.length == 0) {
                    StyleID = 0;
                }
                var StyleIDTo = $("#DDLTo_Style").igCombo("value");
                if (StyleIDTo.length == 0) {
                    StyleIDTo = 0;
                }
                var Key_Number = $("#DDLKey_Number").igCombo("text");
                if (Key_Number.length == 0) {
                    Key_Number = '';
                }

                GetDatA(Key_Number, BuyerId, StyleID);
            });
            $('#BtnSave').click(function () {
                SaveMainGridData();
            });

        });
        function BindBuyer(DefaultKeyNo) {


            $.ajax(
          {
              type: "GET",
              url: URL + "/BindBuyer",
              contentType: "application/json; charset=utf-8",
              data: { DefaultKeyNo: JSON.stringify(DefaultKeyNo) },
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;
                  if (DefaultKeyNo != "") {
                      $.each(response.d, function () {
                          if (this.DataId == 0) {
                              $('#lbl_Style').text(this.StyleNo);
                              $('#lbl_Key_Number').text(this.Key_Number);
                              return false;
                          }

                      });
                  }

                  var Ctrl = 'DDLBuyer';

                  $("#" + Ctrl).igCombo({

                      dataSource: sou,
                      width: 180,
                      height: 28,
                      dropDownWidth: 350,
                      dropDownHeight: 600,
                      textKey: "DataValue",
                      valueKey: "DataId",
                      footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                      filteringType: "local",
                      filteringCondition: "contains",
                      highlightMatchesMode: "contains",
                      placeHolder: "Focus me...",
                      autoSelectFirstMatch: false,
                      dropDownOrientation: "bottom",
                      autoSelectFirstMatch: false,
                  });





              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function BindStyle(BuyerId) {


            $.ajax(
          {
              type: "GET",
              url: URL + "/BindStyle",
              contentType: "application/json; charset=utf-8",
              data: { BuyerId: JSON.stringify(BuyerId) },
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;
                  var Ctrl = 'DDLStyle';
                  $("#" + Ctrl).igCombo({

                      dataSource: sou,
                      width: 200,
                      height: 28,
                      dropDownWidth: 350,
                      dropDownHeight: 600,
                      textKey: "DataValue",
                      valueKey: "DataId",
                      footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                      filteringType: "local",
                      filteringCondition: "contains",
                      highlightMatchesMode: "contains",
                      placeHolder: "Focus me...",
                      autoSelectFirstMatch: false,
                      dropDownOrientation: "bottom",
                      autoSelectFirstMatch: false,
                      allowCustomValue: true,
                  });



              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function BindKey_Number(BuyerId, StyleNO) {


            $.ajax(
          {
              type: "GET",
              url: URL + "/BindKeyNumber",
              contentType: "application/json; charset=utf-8",
              data: { BuyerId: JSON.stringify(BuyerId), StyleNO: JSON.stringify(StyleNO) },
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;

                  var Ctrl = 'DDLKey_Number';

                  $("#" + Ctrl).igCombo({

                      dataSource: sou,
                      width: 150,
                      height: 28,
                      dropDownWidth: 350,
                      dropDownHeight: 600,
                      textKey: "DataValue",
                      valueKey: "DataId",
                      footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                      filteringType: "local",
                      filteringCondition: "contains",
                      highlightMatchesMode: "contains",
                      placeHolder: "Focus me...",
                      autoSelectFirstMatch: false,
                      dropDownOrientation: "bottom",
                      autoSelectFirstMatch: false,
                      allowCustomValue: true
                  });
              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function getUrlParameter(name) {
            name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
            var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
            var results = regex.exec(location.search);
            return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
        };
        function SaveMainGridData() {

            var GridMaindata = GetMainGridJsonData();
            var UserProfile = $('#HUserProfile').val();
            var Compcode = $('#HCompcode').val();
            var LoginName = $('#HLoginName').val();
            var UID = $('#HUID').val();

            var Type = $("#DDLType").find('option:selected').val();
            var BuyerId = $("#DDLBuyer").igCombo("value");
            if (BuyerId.length == 0) {
                BuyerId = 0;
            }
            var StyleID = $("#DDLFrom_Style").igCombo("value");
            if (StyleID.length == 0) {
                StyleID = 0;
            }
            var StyleIDTo = $("#DDLTo_Style").igCombo("value");
            if (StyleIDTo.length == 0) {
                StyleIDTo = 0;
            }
            if (StyleIDTo == 0 || StyleIDTo == "") {
                alert('Please select To Style !');
                return;
            }

            var Key_Number = $("#DDLKey_Number").igCombo("value");
            if (Key_Number.length == 0) {
                Key_Number = '';
            }

            var Mode = $('input[name="RdMode"]:checked').val();
            if (GridMaindata.length == 0) {
                alert('No record Selected to save !');
                return;
            }


            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
                        ",StyleID1:" + JSON.stringify(StyleID) +
                        ",StyleID2:" + JSON.stringify(StyleIDTo) +
                        ",BuyerId:" + JSON.stringify(BuyerId) +
                        ",Key_Number:" + JSON.stringify(Key_Number) +
                        ",MType:" + JSON.stringify(Type) +
                        ",checkType:" + JSON.stringify(Mode) +
                        ",MainCompcode:" + JSON.stringify(Compcode) +
                        ",LoginName:" + JSON.stringify(LoginName) +
                        ",UID:" + JSON.stringify(UID) +
                     "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    alert('Record Updated Successfully !');
                    return;
                },
                error: function (textStatus, errorThrown) {
                    alert('Something going wrong  !');
                }

            });
        }
        function GetDatA(Key_number, BuyerID, StyleID) {
            var JsonData = { Key_number: Key_number, BuyerID: BuyerID, StyleID: StyleID };
            $('#HKey_Number').val(Key_number);

            $.ajax({
                type: "POST",
                url: URL + "/BindGrid",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    CreateTable(GRdData);
                    BindGrid(GRdData);
                }
            });
        }
        function BindGrid(GRdData) {

            //$('#TblProdData').jqGrid('GridUnload');
            //$("#TblProdData").jqGrid({
            //    url: URL + "/BindGrid",
            //    mtype: 'POST',
            //    datatype: 'json',
            //    serializeGridData: function (getData) {
            //        return JSON.stringify(getData);
            //    },
            //    ajaxGridOptions: { contentType: "application/json" },
            //    postData: {
            //        Key_number: Key_number, BuyerID: BuyerID, StyleID: StyleID
            //    },

            $('#TblProdData').jqGrid('GridUnload');
            $("#TblProdData").jqGrid({
                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,

                colNames: ['Production', 'Value', '%', 'Value', '%', 'WIP<br/>As Per IE ', '', '', '', ''
                ],
                colModel: [

                            { name: 'FabAcc', index: 'FabAcc', align: 'left', width: 150 },
                            { name: 'Rate', index: 'Rate', align: 'right', width: 40 },
                            { name: 'Cost', index: 'Cost', align: 'right', width: 40 },
                            { name: 'ActRateData', index: 'ActRateData', align: 'right', width: 40, formatter: AnchorActRate },
                            { name: 'ActPer', index: 'ActPer', align: 'right', width: 40 },
                            { name: 'WIPData', index: 'WIPData', align: 'right', width: 40, formatter: AnchorWIP },
                            { name: 'Key_number', index: 'Key_number', align: 'Left', width: 0, hidden: true },
                            { name: 'BuyerId', index: 'BuyerId', align: 'Left', width: 0, hidden: true },
                            { name: 'ActRate', index: 'ActRate', align: 'Left', width: 0, hidden: true },
                            { name: 'WIP', index: 'WIP', align: 'Left', width: 0, hidden: true },

                ],

                height: 'auto',
                width: 600,
                rowNum: 20000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                //sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                footerrow: true,
                cmTemplate: { sortable: false },
                resizeStop: function () {

                },
                loadComplete: function () {
                    var $grid = $('#TblProdData');

                    var RateSum = $grid.jqGrid('getCol', 'Rate', false, 'sum');
                    var CostSum = parseFloat($grid.jqGrid('getCol', 'Cost', false, 'sum')).toFixed(2);

                    var ActRateSum = parseFloat($grid.jqGrid('getCol', 'ActRate', false, 'sum')).toFixed(2);
                    var ActPerSum = parseFloat($grid.jqGrid('getCol', 'ActPer', false, 'sum')).toFixed(2);
                    $grid.jqGrid('footerData', 'set', {
                        FabAcc: '<span style="padding-left: 130px;">Total:</span>', Rate: RateSum, Cost: CostSum,
                        ActRateData: ActRateSum, ActPer: ActPerSum
                    });
                    $('#AnchorActRate-').text(ActRateSum);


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
            $("#TblProdData").jqGrid("setGroupHeaders", {
                useColSpanStyle: true,
                groupHeaders: [
                    {
                        startColumnName: "Rate", numberOfColumns: 2, align: 'center', titleText: 'Allocated'
                    },
                    {
                        startColumnName: "ActRateData", numberOfColumns: 2, align: 'center', titleText: 'Actual'
                    },


                ]
            });


        }
        function AnchorActRate(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<a href="javascript:void(0);"  id="AnchorActRate-' + options.rowId + '" onclick="OpenActualValue(' + options.rowId + ');" >' + rowObject.ActRate + '</a>';
            return strRet;
        }
        function AnchorWIP(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<a href="javascript:void(0);"  id="AnchorWIP-' + options.rowId + '" onclick="OpenActualValue(' + options.rowId + ');" >' + rowObject.WIP + '</a>';
            return strRet;
        }
        function OpenActualValue(CurrRow) {
            var Key_number = $('#TblProdData').jqGrid('getCell', CurrRow, 'Key_number');
            var FabAcc = $('#TblProdData').jqGrid('getCell', CurrRow, 'FabAcc');
            var BuyerId = $('#TblProdData').jqGrid('getCell', CurrRow, 'BuyerId');
            var FabAcc = $('#TblProdData').jqGrid('getCell', CurrRow, 'FabAcc');
            var url = "";
            if (FabAcc.indexOf("J") > -1) {
                url = "../JobWork/DefaultPopup.aspx?UserControlID=2&Key_Number=" + Key_number + "&Department=" + FabAcc + "&Buyer=" + BuyerId + "&JOBPOP=1";
            }
            else {
                url = "../ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + Key_number + "&Department=" + FabAcc + "&IE=1&Buyer=" + BuyerId + "&ItemDesc=";
            }

            window.open(url, 'popup_MaterialCompleteDetail1', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }
        function GlobalMasterSearchByStyle(StyleIds, Key_NUmbers) {

            var idDetails = jQuery("#JqGridStyleWise_Master").getDataIDs();

            var Arrindex = 0;

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var ch = $('#checkboxFormatterStyleMaster-' + CurrRow).prop('checked');
                if (ch == true) {

                    var style = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'StyleID');
                    var Key_NUmber = $('#JqGridStyleWise_Master').jqGrid('getCell', CurrRow, 'Key_NUmber');

                    var KeyNo = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'Key_NUmber');
                    var StyleID = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'StyleID');
                    var BuyerID = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'BuyerID');
                    var BrandName = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'BrandName');
                    var Premises = $('#JqGridStyleWise_Master').jqGrid("getCell", CurrRow, 'Premises');
                    $('#DDLBuyer').igCombo('value', BuyerID);
                    var Type = $('#DDLType').find('option:selected').val();
                    BindStyle(BuyerID);
                    BindKey_Number(BuyerID, StyleID);

                    GetDatA(KeyNo, BuyerID, StyleID);

                    $('#DDLStyle').igCombo('value', StyleID);
                    $('#DDLKey_Number').igCombo('text', KeyNo);

                    break;
                }


            }
        }
        function CreateTable(GRdData) {
            var Key_Number = $('#HKey_Number').val();

            $('#TblHTML').html('');
            var trHTML = '';
            var MatType = getUrlParameter('Type');
            trHTML += '<tr>';
            trHTML += '<th colspan="6" style="border-left:none;border-right:none;border-top:none;border-bottom:none"><h2> Production Report</h2></th>';
            trHTML += '</tr>';
            trHTML += '<tr>';
            trHTML += '<th rowspan="2">Production</th>';
            trHTML += '<th colspan="2">Allocated</th>';
            trHTML += '<th colspan="2">	Actual</th>';
            trHTML += '<th rowspan="2">WIP<br/>As Per IE</th>';
            trHTML += '</tr>';

            trHTML += '<tr>';
            trHTML += '<th>Value</th>';
            trHTML += '<th>%</th>';
            trHTML += '<th>Value</th>';
            trHTML += '<th>%</th>';
            trHTML += '<tr>';

            var AllStyles = "";
            var AllKeyNos = "";
            var SrNo = 0;
            $.each(GRdData, function (i, item) {
                //if (AllStyles == "") {
                //    AllStyles = item.STYLENO;
                //    AllKeyNos = Key_Number;
                //    $('#DvDetail').append(item.secondtbl)
                //}                SrNo += 1;
                trHTML += '<tr>';
                trHTML += '<td style="text-align:Left">' + item.FabAcc + '</td>';
                trHTML += '<td style="text-align:right;">' + item.Rate + ' </td>';
                trHTML += '<td style="text-align:right;">' + item.Cost + ' </td>';
                trHTML += '<td style="text-align:right">' + item.ActRate + '</td>';
                trHTML += '<td style="text-align:right">' + item.ActPer + '</td>';
                trHTML += '<td style="text-align:right">' + item.WIP + '</td>';
                trHTML += '</tr>';
            });


            $('#LblStyleNo').text(AllStyles);
            $('#LblKey_Number').text(AllKeyNos);
            $('#TblHTML').append(trHTML);
        }
        function printpage(dvData) {
            var MatType = $('#HMattype').val();
            var contents = document.getElementById(dvData).innerHTML;

            var frame1 = document.createElement('iframe');
            frame1.name = "frame1";
            frame1.style.position = "absolute";
            frame1.style.top = "-1000000px";
            document.body.appendChild(frame1);

            var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
            frameDoc.document.open();
            frameDoc.document.write('<html><head>');
            frameDoc.document.write('<style type="text/css"> @page    {   size : landscape;      margin: 2mm;  };  ');
            frameDoc.document.write('</style>');
            frameDoc.document.write('</head><body>');
            frameDoc.document.write(contents);
            frameDoc.document.write('</body></html>');

            frameDoc.document.title = "Production_Report";

            frameDoc.document.close();
            setTimeout(function () {
                window.frames["frame1"].focus();
                window.frames["frame1"].print();
                document.body.removeChild(frame1);
            }, 500);
            return false;
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
     <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
    <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
    <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />
    <input type="hidden" id="HUID" value="<%=Session["UID"] %>" />
    <input type="hidden" id="HBuyerId" value="0" />
        <input type="hidden" id="HKey_Number" value="" />
    <div class="container" style="width: 1230px; padding-top: 27px;">
        <table class="table-responsive">
            <tr id="TrReportHeader">
                <td colspan="4">
                    <uc2:ReportHeader_UC ID="ReportHeader_UC1" runat="server" />
                </td>
            </tr>
            <tr id="TrReportHeader1" style="display: none">
                <td style="font-size: 13px; color: Gray; font-weight: bold;">Style:
                    <label id="lbl_Style"></label>
                </td>
                <td style="font-size: 13px; color: Gray; font-weight: bold;">Key_Number:
                    <label id="lbl_Key_Number"></label>
                </td>

                <td colspan="2" style="float: right">
                    <img src="../../../images/printerImage.jpg" id="ImgPrinter" style="height: 25px; width: 25px; border-width: 0px;" onclick="printpage('DvPrint');" />
                    <img src="../../../images/excel_icon.jpg" id="ImgExcel" style="height: 25px; width: 25px; border-width: 0px;" />
                </td>
            </tr>
            <tr id="TRData1">

                <td style="font-weight: bold">Buyer
                </td>
                <td style="font-weight: bold">Style
                </td>
                <td style="font-weight: bold">Key Number
                </td>
                <td></td>

            </tr>
            <tr id="TRData2">
                <td>
                    <div id="DDLBuyer">
                    </div>
                </td>

                <td>
                    <input type="text" id="DDLStyle" />
                    <%-- <div id="DDLStyle">
                    </div>--%>
                </td>
                <td>
                    <div id="DDLKey_Number">
                    </div>
                </td>
                <td>
                    <input type="button" id="BtnShow" class="btnNew" value="Show" />
                </td>


            </tr>


            <tr>
                <td colspan="4">
                    <table id="TblProdData">
                    </table>
                </td>

            </tr>

        </table>

    </div>
      <div id="DvPrint" style="display:none" >
            <table id="TblHTML" border="1" cellpadding="3" style='width: 100%; font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'></table>
        </div>
    </form>
</body>
</html>
