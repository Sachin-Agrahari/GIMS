<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_GRNBreakup" Codebehind="GRNBreakup.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>


    <style type="text/css">
        .ui-igcombo-list {
            position: relative;
            overflow-x: hidden;
            overflow-y: auto;
            max-height: 300px !important;
        }

        .ui-jqgrid tr.jqgrow {
            outline-style: none;
            height: 50px !important;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 52px !important;
            text-align: left;
        }

        .ui-widget-content {
            border: 1px solid black !important;
        }

            .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default {
                border: 1px solid black;
                color: black;
            }

        #TblGrid_ordered_qty, #TblGrid_PO_UOM, #TblGrid_CalGreyIssue {
            text-align: right;
        }

        .ui-jqgrid tr.jqgrow td {
            white-space: pre-wrap;
        }
    </style>
    <script type="text/javascript">
        var URL = "GRNBreakup.aspx";
        $(document).ready(function () {
            $("#TxtglobalSearch").show();

            BindBuyer();

            var Ctrl = 'DDLFrom_Style';
            var Ctrl1 = 'DDLTo_Style';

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
            });

            $("#" + Ctrl1).igCombo({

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
            });

            $("#DDLKey_Number").igCombo({
                dataSource: null,
                width: 100,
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

            $(document).delegate("#DDLBuyer", "igcomboselectionchanged", function (evt, ui) {
                var BuyerId = $("#DDLBuyer").igCombo("value");
                BindStyle(BuyerId);
            });
            $(document).delegate("#DDLFrom_Style", "igcomboselectionchanged", function (evt, ui) {
                var BuyerId = $("#DDLBuyer").igCombo("value");
                var StyleNo = $("#DDLFrom_Style").igCombo("text");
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
                var Key_Number = $("#DDLKey_Number").igCombo("value");
                if (Key_Number.length == 0) {
                    Key_Number = '';
                }

                BindGrid(Key_Number, Type, BuyerId, StyleID);
            });
            $('#BtnSave').click(function () {
                SaveMainGridData();
            });


        });
        function BindBuyer() {


            $.ajax(
          {
              type: "GET",
              url: URL + "/BindBuyer",
              contentType: "application/json; charset=utf-8",
              data: {},
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;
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
                  var Ctrl = 'DDLFrom_Style';
                  var Ctrl1 = 'DDLTo_Style';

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
                  });

                  $("#" + Ctrl1).igCombo({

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
                  });

                  //$('#DDLFrom_Style').append($("<option ></option>").attr("value", "0").text("-Select-"));
                  //$.each(response.d, function () {
                  //    $('#DDLFrom_Style').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                  //});



              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function BindKey_Number(BuyerId, StyleId) {


            $.ajax(
          {
              type: "GET",
              url: URL + "/BindKeyNumber",
              contentType: "application/json; charset=utf-8",
              data: { BuyerId: JSON.stringify(BuyerId), StyleId: JSON.stringify(StyleId) },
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
        function GetMainGridJsonData() {
            var GridJdata = new Array();
            var idDetails = jQuery("#TblGrnBreakup").getDataIDs();

            if (idDetails.length > 0) {
                var Countarr = 0;
                for (var j = 0; j < idDetails.length; j++) {

                    var CurRow = idDetails[j];

                    if ($('#ChkSelect-' + CurRow).prop('checked')) {

                        if ($('#txtStyleQty1-' + CurRow).val() == '0' || $('#txtStyleQty1-' + CurRow).val().trim() == '')
                        {
                            continue;
                        }
                        if ($('#txtStyleQty2-' + CurRow).val() == '0' || $('#txtStyleQty2-' + CurRow).val().trim() == '') {
                            continue;
                        }
                            
                        GridJdata[Countarr] = {

                            "UNITS": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'uom')
                            , "vendor": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'vendor')
                            , "Fabric": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Fabric')
                            , "Print": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Print')
                            , "Colour": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Colour')
                            , "quality": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'quality')
                            , "StyleQty1": $('#txtStyleQty1-' + CurRow).val()
                            , "StyleQty2": $('#txtStyleQty2-' + CurRow).val()
                            , "StyleID1": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'StyleID')
                            , "Accessory": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Accessory')
                            , "Type": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Type')
                            , "Size": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Size')
                            , "BillIn": $('#DDLBillIN-' + CurRow).igCombo('value')
                            , "Grn_no": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Grn_no')
                            , "Invoice_no": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Invoice_no')
                            , "CompCode": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'CompCode')
                            , "Key_Number": $('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Key_Number')

                        }
                        Countarr += 1;
                    }
                }
            }
            return GridJdata;
        }
        function BindBillIn() {


            $.ajax(
          {
              type: "GET",
              url: URL + "/BindBillIn",
              contentType: "application/json; charset=utf-8",
              data: {},
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;
                  var Ctrl = 'CBillIn';

                  $("." + Ctrl).igCombo({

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
                  });





              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function BindGrid(Key_number, Type, BuyerID, StyleID) {

            $('#TblGrnBreakup').jqGrid('GridUnload');
            $("#TblGrnBreakup").jqGrid({
                url: URL + "/BindGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: {
                    Key_number: Key_number, Type: Type, BuyerID: BuyerID, StyleID: StyleID
                },
                colNames: ['', 'GrnNo', 'Invoice_no', 'Party', 'Desc', 'Qty/UOM', '	Bill In', 'From Style Qty', 'To Style Qty', '',
                    '', '', '', '', '', '', '', '', '', '', '', '',''
                ],
                colModel: [
                            { name: 'Select', index: 'Select', align: 'center', width: 20, formatter: ChkSelect },
                            { name: 'Grn_no', index: 'Grn_no', align: 'Left', width: 60 },
                            { name: 'Invoice_no', index: 'Invoice_no', align: 'Left', width: 100 },
                            { name: 'Party', index: 'Party', align: 'Left', width: 100 },
                            { name: 'Desc1', index: 'Desc1', align: 'Left', width: 100 },
                            { name: 'QtyUOM', index: 'QtyUOM', align: 'Left', width: 40, formatter: LblQtyUOM },
                            { name: 'BillIN', index: 'BillIN', align: 'Left', width: 85, formatter: DDLBillIN },
                            { name: 'StyleQty1', index: 'Style1', align: 'Left', width: 40, formatter: txtStyleQty1 },
                            { name: 'StyleQty2', index: 'Style1', align: 'Left', width: 40, formatter: txtStyleQty2 },
                            { name: 'Qty', index: 'Qty', align: 'Left', width: 40, hidden: true },

                            { name: 'vendor', index: 'vendor', align: 'Left', width: 40, hidden: true },
                            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 40, hidden: true },
                            { name: 'Print', index: 'Print', align: 'Left', width: 40, hidden: true },
                            { name: 'Colour', index: 'Colour', align: 'Left', width: 40, hidden: true },
                            { name: 'quality', index: 'quality', align: 'Left', width: 40, hidden: true },
                            { name: 'uom', index: 'uom', align: 'Left', width: 40, hidden: true },
                            { name: 'Accessory', index: 'Accessory', align: 'Left', width: 40, hidden: true },
                            { name: 'Type', index: 'Type', align: 'Left', width: 40, hidden: true },
                            { name: 'Size', index: 'Size', align: 'Left', width: 40, hidden: true },
                            { name: 'CompCode', index: 'CompCode', align: 'Left', width: 40, hidden: true },
                            { name: 'StyleID', index: 'StyleID', align: 'Left', width: 40, hidden: true },
                            { name: 'BuyerID', index: 'BuyerID', align: 'Left', width: 40, hidden: true },
                            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 40, hidden: true },

                ],

                height: 350,
                width: 1100,
                rowNum: 20000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                cmTemplate: { sortable: false },
                resizeStop: function () {

                },
                loadComplete: function () {
                    BindBillIn();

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
        function ChkSelect(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="checkbox" id="ChkSelect-' + options.rowId + '" />';
            return strRet;
        }
        function LblQtyUOM(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<label id="LblQty-' + options.rowId + '"> ' + rowObject.Qty + '</label>';
            strRet += '<label id="LblUOM-' + options.rowId + '"> ' + rowObject.UNITS + '</label>';
            return strRet;
        }
        function DDLBillIN(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<select id="DDLBillIN-' + options.rowId + '" class="CBillIn" style="width:95%"></select>';
            return strRet;
        }
        function txtStyleQty1(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="txtStyleQty1-' + options.rowId + '" style="width:95%;text-align:right" onkeyup="ChangeFrmStleQty(' + options.rowId + ',this);" />';
            return strRet;
        }
        function txtStyleQty2(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="txtStyleQty2-' + options.rowId + '" style="width:95%;text-align:right" onkeyup="ChangeToStleQty(' + options.rowId + ',this);"  />';
            return strRet;
        }
        function ChangeFrmStleQty(CurRow, Ctrl) {
            var CurrQty = parseFloat($(Ctrl).val().trim() == '' ? '0' : $(Ctrl).val());
            var Qty = parseFloat($('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Qty'));
            if (CurrQty > Qty) {
                alert('Qty can`t more than total Qty !');
                $(Ctrl).val(Qty);
                return;
            }

        }
        function ChangeToStleQty(CurRow, Ctrl) {
            var CurrQty = parseFloat($(Ctrl).val().trim() == '' ? '0' : $(Ctrl).val());
            var Qty = parseFloat($('#TblGrnBreakup').jqGrid('getCell', CurRow, 'Qty'));
            if (CurrQty > Qty) {
                alert('Qty can`t more than total Qty !');
                $(Ctrl).val(Qty);
                return;
            }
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
                    var Type=   $('#DDLType').find('option:selected').val();
                    BindStyle(BuyerID);
                    BindKey_Number(BuyerID, StyleID);
                    BindGrid(KeyNo, Type, BuyerID, StyleID);
                    $('#DDLFrom_Style').igCombo('value', StyleID);
                    $('#DDLKey_Number').igCombo('text', KeyNo);

                    break;
                }


            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
    <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
    <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />
    <input type="hidden" id="HUID" value="<%=Session["UID"] %>" />
    <input type="hidden" id="HRetId" value="0" />

    <div class="container" style="width: 1230px">
        <table class="table-responsive">
            <tr>
                <td colspan="7">
                    <label id="LblMainHeading" style="font-size: 18px;">GRN Breakup</label>
                </td>
            </tr>
            <tr>
                <td style="font-weight: bold">Type
                </td>
                <td style="font-weight: bold">Mode
                </td>
                <td style="font-weight: bold">Buyer
                </td>
                <td style="font-weight: bold">From Style
                </td>
                <td style="font-weight: bold">To Style
                </td>
                <td style="font-weight: bold">Key Number
                </td>
                <td></td>


            </tr>
            <tr>
                <td>
                    <select id="DDLType" style="height: 26px;">
                        <option value="Fabric"  selected="selected">Fabric</option>
                        <option value="Accessory">Accessory</option>
                        
                    </select>
                </td>
                <td>
                    <label style="font-weight: bold">
                        <input type="radio" name="RdMode" value="0" checked="checked" />Transfer Qty</label>
                    <label style="font-weight: bold">
                        <input type="radio" name="RdMode" value="1" />Bill In</label>
                </td>
                <td>
                    <div id="DDLBuyer">
                    </div>
                </td>

                <td>
                    <div id="DDLFrom_Style">
                    </div>
                </td>
                <td>
                    <div id="DDLTo_Style">
                    </div>
                </td>
                <td>
                    <div id="DDLKey_Number">
                    </div>
                </td>
                <td>
                    <input type="button" id="BtnShow" class="btnNew" value="Show" />
                    <input type="button" id="BtnSave" class="btnNew" value="Save" />
                </td>


            </tr>


            <tr>
                <td colspan="7">
                    <table id="TblGrnBreakup">
                    </table>
                </td>

            </tr>

        </table>



    </div>

</asp:Content>

