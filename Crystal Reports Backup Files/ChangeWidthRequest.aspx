<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangeWidthRequest.aspx.cs" Inherits="RequestForms_ChangeWidthRequest" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <script src="/JS/API/Style_Js.js"></script>


    <script>
        var URL = "ChangeStyleInKeyNo.aspx";

        $(document).ready(function () {

            $("#btnUpdate").click(function () {

                var UserName = $("#hdUserName").val();
                var KeyNumber = $("#hdKeyNumber").val();
                var BuyerId = $("#hdBuyerID").text();

                var OldStyle = GetSelectedItemValuefromDropDown("DvOldStyle");
                if (OldStyle == "") {
                    alert("Select From Old Style");
                    return;
                }

                var NewStyle = GetSelectedItemValuefromDropDown("DvNewStyle");
                if (NewStyle == "") {
                    alert("Select From New Style");
                    return;
                }

                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRequest",
                    data: "{KeyNumber:" + JSON.stringify(KeyNumber) + ",Buyer:" + JSON.stringify(BuyerId) + ",OldStyle:" + JSON.stringify(OldStyle)
                        + ",NewStyle:" + JSON.stringify(NewStyle) + ",UserName:" + JSON.stringify(UserName) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert('Record Saved successfully ! ');
                        BindReport()
                    }
                });
            });

        });


        function OnLoadCallMethod(KeyNumber, UserName, BuyerId) {

            $("#hdKeyNumber").val(KeyNumber);
            $("#hdBuyerID").text(BuyerId);
            $("#hdUserName").val(UserName);
            //  $("#hdPDMerchant").val(PDMerchant);

            BindStyle(BuyerId);

            BindOldStyle(KeyNumber);
            //BindStyle(BuyerID, ToStyleID, ToStyleID);
        }

        function GetSelectedItemValuefromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems = items[index].data.DataID
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        function BindOldStyle(KeyNumber) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindActStyle",
                contentType: "application/json; charset=utf-8",
                data: { KeyNumber: JSON.stringify(KeyNumber) },
                dataType: "json",
                success: function (response) {
                    var DataSource = response.d;

                    $("#DvOldStyle").igCombo({
                        dataSource: DataSource,
                        width: 200,
                        height: 28,
                        dropDownWidth: 250,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataID",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        locale: {
                            placeHolder: "From Style",
                        },
                        dropDownOrientation: "bottom",
                        enableClearButton: false,
                        // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                        multiSelection: {
                            enabled: false,
                            showCheckboxes: false,
                        },
                    });

                    $(document).delegate("#DvOldStyle", "igcomboselectionchanged", function (evt, ui) {
                        var ctl = GetSelectedItemfromDropDownSingle('DvOldStyle');
                        // alert(ctl);
                        var KeyNumber = $("#hdKeyNumber").val();
                        GetDataStyle(KeyNumber, ctl);
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function GetDataStyle(KeyNumber, styleid) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/GetDataStyle",
                contentType: "application/json; charset=utf-8",
                data: { KeyNumber: JSON.stringify(KeyNumber), StyleID: JSON.stringify(styleid) },
                dataType: "json",
                success: function (response) {
                    var DataSource = response.d;
                    $.each(DataSource, function () {
                        //alert(this.STYLE);
                        $("#DvNewStyle").igCombo("value", this.STYLE);
                        $("#hdPDMerchant").igCombo("value", this.PDMerchant);
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindStyle(BuyerId) {

            BindApiMultiStyle("DvNewStyle", '', BuyerId, 0, 0, {
                dropDownWidth: 250, width: 200, height: 28, StyleType: 1, placeHolder: 'New Style ...'
                , searchMode: 'containsignorecase', autoComplete: true
            });

            // $("#DvNewStyle").igCombo("value", SelValue); , SelectedValue: SelValue

        }


        function GetSelectedItemfromDropDownSingle(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID;
                    checkedText += items[index].data.DataValue.trim();
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }


        function BinLiabilityGrid() {
            var Compcode = $("#HCompcode").val();
            var UserId = $("#HUserId").val();
            var ReqNo = $("#TxtReq_No").val(); //$("#TxtSearchReqEdit").val();
            var MatType = $("#HMatType").val();

            var FabHideItem = true;
            var AccHideItem = true;
            var FabShowItem = false;
            var AccShowItem = false;

            if (MatType == 'F') {
                FabHideItem = true;
            }
            else {
                AccHideItem = true;
            }

            $('#TblReqLiability').jqGrid('GridUnload');
            $("#TblReqLiability").jqGrid({
                url: URL + "/BindSearchRequisition",
                mtype: 'POST',
                datatype: 'json',
                loadonce: false,
                serializeGridData: function (getData) {

                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Compcode: Compcode, UserId: UserId, ReqNo: ReqNo, Bind: 1, MatType: MatType, StyleNo: "" },

                colNames: ['Style', 'Item', '', 'BO <br/>Size', 'BO <br/> Qty', 'Fabric', 'Print', 'Colour', 'Quality', 'Width', 'Fabric</br>Type', 'Sample</br>Avg', 'Required<br/> Qty', 'Already Made'
                              , 'Bal. Qty', 'Extra<br/>%', 'Total<br/> Bal.Qty', 'Curr.Qty', 'Lib. Qty'
                              , 'Lib. Date </br><input type="checkbox" id="ChkExtraper" onclick="CheckLibDate(event,this)" />'
                              , 'Lib. Type </br><input type="checkbox" id="ChkExtraper" onclick="CheckLibType(event,this)" />'
                              , 'Lib. Merchant </br><input type="checkbox" id="ChkExtraper" onclick="CheckLibMerchant(event,this)" />', 'RIH', 'Process'
                              , 'UOM', '	Purchase</br>Type', 'Required<br/> For', 'RIHDaysType /Days', '', '', '', '', '', '', '', '', '', ''
                              , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],

                colModel: [

                            { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 60 },
                            { name: 'ShowItem', index: 'ShowItem', align: 'Left', width: 120 },
                            { name: 'Item', index: 'Item', align: 'Left', hidden: true },
                            { name: 'OrderSize', index: 'OrderSize', width: 40 },
                            { name: 'BOQty', index: 'BOQty', align: 'right', width: 60, hidden: false },
                            { name: 'FABRIC', index: 'FABRIC', align: 'Left', width: 70, hidden: true },
                            { name: 'Print', index: 'Print', align: 'Left', width: 70, hidden: true },
                            { name: 'COLOUR', index: 'COLOUR', align: 'Left', width: 70, hidden: true },
                            { name: 'QUALITY', index: 'QUALITY', align: 'Left', width: 60, hidden: true },
                            { name: 'width', index: 'width', align: 'right', width: 20, hidden: AccHideItem },
                            { name: 'fabric_type', index: 'fabric_type', align: 'Left', width: 30, hidden: AccHideItem },
                            { name: 'cutting_avg', index: 'cutting_avg', align: 'right', width: 30 },
                            { name: 'Require_Qty', index: 'Require_Qty', align: 'right', width: 30, hidden: false },
                            { name: 'Alreadymade', index: 'Alreadymade', align: 'right', width: 30, hidden: true },
                            { name: 'BalQty', index: 'BalQty', align: 'right', width: 30, hidden: true },
                            { name: 'CurExtraPer', index: 'CurExtraPer', align: 'Left', width: 35 },
                            { name: 'BalQtyWithExtra', index: 'BalQtyWithExtra', align: 'right', width: 40, },
                            { name: 'CurrQty', index: 'CurrQty', align: 'right', width: 40 },
                            { name: 'Lib_Qty', index: 'Lib_Qty', align: 'center', width: 50, formatter: TxtLib_Qty },
                            { name: 'Lib_date', index: 'Lib_date', align: 'Left', width: 50, formatter: TxtLib_date },
                            { name: 'Lib_Type', index: 'Lib_Type', align: 'Left', width: 50, formatter: DDLLib_Type },
                            { name: 'Lib_Merchant', index: 'Lib_Merchant', align: 'Left', width: 100, formatter: DDLLib_Merchant },

                            { name: 'RIHDate', index: 'RIHDate', align: 'center', width: 50, hidden: true },
                            { name: 'Process', index: 'Process', align: 'Left', width: 40 },
                            { name: 'UOM', index: 'UOM', align: 'Left', width: 25 },
                            { name: 'purchase_type', index: 'purchase_type', align: 'Left', width: 40, hidden: true },
                            { name: 'required_for', index: 'required_for', align: 'Left', width: 60 },
                            { name: 'DaysType', index: 'DaysType', align: 'Left', width: 60, formatter: RIHDaysType, hidden: true },
                            { name: 'FabricID', index: 'FabricID', hidden: true },
                            { name: 'PrintID', index: 'PrintID', hidden: true },
                            { name: 'ColourId', index: 'ColourId', hidden: true },
                            { name: 'QualityId', index: 'QualityId', hidden: true },
                            { name: 'GroupUniqueId', index: 'GroupUniqueId', hidden: true },
                            { name: 'Round_Factor', index: 'Round_Factor', hidden: true },
                            { name: 'PORaised', index: 'PORaised', hidden: true },
                            { name: 'MatRecQty', index: 'MatRecQty', hidden: true },
                            { name: 'POBalance', index: 'POBalance', hidden: true },
                            { name: 'MatBalance', index: 'MatBalance', hidden: true },
                            { name: 'PUOM', index: 'PUOM', hidden: true },
                            { name: 'Greywidth', index: 'Greywidth', hidden: true },
                            { name: 'Key_Number', index: 'Key_Number', hidden: true },
                            { name: 'STYLE', index: 'STYLE', hidden: true },
                            { name: 'UnitId', index: 'UnitId', hidden: true },
                            { name: 'BuyerId', index: 'BuyerId', hidden: true },
                            { name: 'ExtraPerchk', index: 'ExtraPerchk', hidden: true },
                            { name: 'SampFIT', index: 'SampFIT', hidden: true },
                            { name: 'CPLShrinkage', index: 'CPLShrinkage', hidden: true },
                            { name: 'LayerWastage', index: 'LayerWastage', hidden: true },
                            { name: 'ExtraCutting', index: 'ExtraCutting', hidden: true },
                            { name: 'CPLrequired', index: 'CPLrequired', hidden: true },
                            { name: 'ApprovalRemarks', index: 'ApprovalRemarks', hidden: true },
                            { name: 'ExtraRemarks', index: 'ExtraRemarks', hidden: true },
                            { name: 'ApproxRate', index: 'ApproxRate', hidden: true },
                            { name: 'DebitParty', index: 'DebitParty', hidden: true },
                            { name: 'Require_QtyWithExtra', index: 'Require_QtyWithExtra', align: 'right', width: 30, hidden: true },

                            { name: 'CPL_PER', index: 'CPL_PER', hidden: true },
                            { name: 'Shrinkage', index: 'Shrinkage', hidden: true },
                            { name: 'Style_Fab_id', index: 'Style_Fab_id', hidden: true },
                            { name: 'EDP_number', index: 'EDP_number', hidden: true },
                            { name: 'Processtype', index: 'Processtype', hidden: true },
                            { name: 'ReqID', index: 'ReqID', hidden: true },
                            { name: 'DECIMALS', index: 'DECIMALS', hidden: true },
                            { name: 'DelDate', index: 'DECIMALS', hidden: true },
                            { name: 'CurrRowRound_FactorMod', index: 'CurrRowRound_FactorMod', hidden: true },

                            { name: 'Po_Coordinator', index: 'Po_Coordinator', hidden: true },
                            { name: 'Del_At', index: 'Del_At', hidden: true },
                            { name: 'PO_From', index: 'PO_From', hidden: true },
                            { name: 'Remark', index: 'Remark', hidden: true },

                             { name: 'Mst_PO_No', index: 'Mst_PO_No', hidden: true },
                             { name: 'Mst_PO_Dt', index: 'Mst_PO_Dt', hidden: true },
                             { name: 'pcd', index: 'pcd', hidden: true },
                             { name: 'Fabric_Content', index: 'Fabric_Content', hidden: true },
                             { name: 'RePOQty', index: 'OrderSize', hidden: true },
                             { name: 'Lib_Qty', index: 'Lib_Qty', hidden: true },
                             { name: 'LibType', index: 'LibType', jsonmap: 'Lib_Type', hidden: true },
                             { name: 'LibMerchant', index: 'LibMerchant', jsonmap: 'Lib_Merchant', hidden: true },
                ],

                rowNum: 5000,
                height: 210,
                width: 1060,
                sortorder: 'desc',
                viewrecords: true,
                gridview: true,
                sortable: false,
                cmTemplate: { sortable: false },
                gridComplete: function () {
                    $('.CLib_date').datepicker({
                        dateFormat: 'dd-M-yy',
                    });//.datepicker("setDate", "0");
                    BindMerchant();
                    setTimeout(function () {
                        var idDetails = jQuery("#TblReqLiability").getDataIDs();
                        for (var i = 0; i < idDetails.length; i++) {
                            var Row_No = idDetails[i];
                            var Lib_Merchant = $('#TblReqLiability').jqGrid('getCell', Row_No, 'LibMerchant');
                            $('#DDLLibMerchant-' + Row_No).val(Lib_Merchant).find('option:selected');
                        }

                    }, 1000);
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
                },
            });

        }


    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input id="hdUserName" type="hidden" />
            <input id="hdKeyNumber" type="hidden" />
            <input id="hdStyleID" type="hidden" />
            <input id="hdBuyerID" type="hidden" />
            <input id="hdTaskID" type="hidden" />
            <input id="hdPDMerchant" type="hidden" />

            <table style="width: 400px; font-family: Arial; font-size: 12px; font-weight: bold;">
                <tr>
                    <td>Req No</td>
                    <td>
                        <div id="DvReqNo"></div>
                    </td>
                </tr>
                <tr>
                    <td>Buyer</td>
                    <td>
                        <div id="DvBuyer"></div>
                    </td>
                </tr>
                <tr>
                    <td>Style</td>
                    <td>
                        <div id="DvStyle"></div>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <input id="btnUpdate" type="button" value="Update" class="btnNew" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
