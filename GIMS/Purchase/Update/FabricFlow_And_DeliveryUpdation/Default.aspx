<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Purchase_Update_FabricFlow_And_DeliveryUpdation_OldDefault_New" CodeBehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <%--    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />--%>

    <%--    <link href="../../../JS/CommnUserControl/bootstrap.min.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/bootstrap.min.js"></script>--%>


    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
     <style type="text/css">
         .ui-jqgrid .ui-jqgrid-htable th div {
              overflow: hidden;
              position: relative;
              height: 40px !important;
            }
    </style>
    <%--  <style type="text/css">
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
    </style>--%>
    <script type="text/javascript">

        var URL = "Default.aspx";

        $(document).ready(function () {
            var RetId = getUrlParameter('id');
            if (RetId == 1) {
                $('#LblMainHeading').text('Shrinkage Updation');
                $('#HRetId').val(RetId);
            }

            $('#txtDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            GetDataForGrid();
            $('#BtnSearch').on('click', function () {
                GetDataForGrid();
            });
            $('#BtnSave').on('click', function () {
                SaveMainGridData();
            });
            $('#BtnUpdate_Popup').click(function () {
                SaveMainGridData_PopUp();
            });
        });

        function OnLoadCallEditMethod(RatePer, Segment) {
            $('#HRatePer').val(RatePer);
            $('#HSegment').val(Segment);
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
            var QID = 0;
            var Check = 1;

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
                        ",UserProfile:" + JSON.stringify(UserProfile) +
                        ",Compcode:" + JSON.stringify(Compcode) +
                        ",LoginName:" + JSON.stringify(LoginName) +
                        ",UID:" + JSON.stringify(UID) +
                        ",QID:" + JSON.stringify(QID) +
                        ",Check:" + JSON.stringify(Check) +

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
            var idDetails = jQuery("#TblFabricRate").getDataIDs();

            if (idDetails.length > 0) {
                var Countarr = 0;
                for (var j = 0; j < idDetails.length; j++) {

                    var CurRow = idDetails[j];

                    if ($('#ChkSelect-' + CurRow).prop('checked')) {

                        GridJdata[Countarr] = {

                            "CompCode": $('#TblFabricRate').jqGrid('getCell', CurRow, 'CompCode')
                            , "Key_Number": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Key_Number')
                            , "PO_nO": $('#TblFabricRate').jqGrid('getCell', CurRow, 'PO_nO')
                            , "Po_Date": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Po_Date')
                            , "processwf": $('#TblFabricRate').jqGrid('getCell', CurRow, 'processwf')
                            , "process": $('#TblFabricRate').jqGrid('getCell', CurRow, 'process')
                            , "Punitid": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Punitid')
                            , "StyleID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'StyleID')
                            , "BuyerID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Buyer')
                            , "QualityID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'QualityID')
                            , "ColorID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'ColorID')
                            , "PrintID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'PrintID')
                            , "ItemID": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Item1')
                            , "Remark2": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Remark2')
                            , "remarks": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Remark')
                            , "ItemRemark": $('#AItemRemark-' + CurRow).val()
                            , "PORemarks": $('#APORemark-' + CurRow).val()
                            , "ItemWiseComment": $('#TxtItemWiseComment-' + CurRow).val()
                            , "RevSup_EndDate": $('#TxtRevSup_EndDate-' + CurRow).val()
                            , "RevStartDt": $('#TxtRevStartDt-' + CurRow).val()
                            , "ClosePO": $('#dd_ClosePO-' + CurRow).find('option:selected').val()
                            , "RateCheck": $('#dd_RateCheck-' + CurRow).find('option:selected').val()
                            , "Rate": $('#TxtRate-' + CurRow).val()
                            , "LockFOCRate": ($('#ChkLockFOCRate-' + CurRow).prop('checked') == true ? 1 : 0)
                            , "Balance_Qty": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Balance_Qty')
                            , "Shrinkage": $('#TxtShrinkage-' + CurRow).val()
                            , "Shrink_remarks": $('#TxtShrink_remarks-' + CurRow).val()
                            , "Item1": $('#TblFabricRate').jqGrid('getCell', CurRow, 'ItemID')
                            , "OldRate": $('#TblFabricRate').jqGrid('getCell', CurRow, 'Rate')

                            , "OldSup_StartDate": $('#lblSup_StartDate-' + CurRow).text()
                            , "OldSup_EndDate": $('#lblSup_EndDate-' + CurRow).text()
                        }
                        Countarr += 1;
                    }
                }
            }
            return GridJdata;
        }
        function SaveMainGridData_PopUp() {

            var GridMaindata = GetMainGridJsonData_PopUp();
            var UserProfile = $('#HUserProfile').val();
            var Compcode = $('#HCompcode').val();
            var LoginName = $('#HLoginName').val();
            var UID = $('#HUID').val();
            var QID = 0;
            var Check = 1;

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord_Popup",
                data: "{GridMaindata_P:" + JSON.stringify(GridMaindata) +
                        ",UserProfile:" + JSON.stringify(UserProfile) +
                        ",Compcode:" + JSON.stringify(Compcode) +
                        ",LoginName:" + JSON.stringify(LoginName) +
                        ",UID:" + JSON.stringify(UID) +
                        ",QID:" + JSON.stringify(QID) +
                        ",Check:" + JSON.stringify(Check) +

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
        function GetMainGridJsonData_PopUp() {
            var GridJdata = new Array();
            var idDetails = jQuery("#TblFabricRatePopup").getDataIDs();

            if (idDetails.length > 0) {
                var Countarr = 0;
                for (var j = 0; j < idDetails.length; j++) {

                    var CurRow = idDetails[j];

                    if ($('#ChkSelect_P-' + CurRow).prop('checked')) {

                        GridJdata[Countarr] = {

                            "CompCode": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'CompCode')
                            , "Key_Number": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Key_Number')
                            , "PO_nO": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'PO_no')
                            , "Po_Date": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Po_date')
                            , "processwf": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'processwf')
                            , "process": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'process')
                            , "Punitid": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Punitid')
                            , "StyleID": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'StyleNO')
                            , "BuyerID": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'BuyerID')
                            , "QualityID": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'QualityID')
                            , "ColorID": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'ColorID')
                            , "PrintID": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'PrintID')
                            , "ItemID": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Item1')
                            , "Remark2": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Remark2')
                            , "remarks": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Remark')
                            , "ItemRemark": $('#AItemRemark_P-' + CurRow).val()
                            , "PORemarks": $('#APORemark_P-' + CurRow).val()
                            , "ItemWiseComment": $('#TxtItemWiseComment_P-' + CurRow).val()
                            , "RevSup_EndDate": $('#TxtRevSup_EndDate_P-' + CurRow).val()
                            , "RevStartDt": $('#TxtRevStartDt_P-' + CurRow).val()
                            , "ClosePO": $('#dd_ClosePO_P-' + CurRow).find('option:selected').val()
                            , "RateCheck": $('#dd_RateCheck_P-' + CurRow).find('option:selected').val()
                            , "Rate": $('#TxtRate_P-' + CurRow).val()
                            , "LockFOCRate": ($('#ChkLockFOCRate_P-' + CurRow).prop('checked') == true ? 1 : 0)
                            , "Balance_Qty": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Balance_Qty')
                            , "Item1": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Item1')
                            , "buyer": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'buyer')
                            , "width": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'width')
                            , "Shrinkage": $('#TxtShrinkage_P-' + CurRow).val()
                            , "Shrink_remarks": $('#TxtShrink_remarks_P-' + CurRow).val()
                            , "OldRate": $('#TblFabricRatePopup').jqGrid('getCell', CurRow, 'Rate')
                            , "OldSup_StartDate": $('#lblSup_StartDate-' + CurRow).text()
                            , "OldSup_EndDate": $('#lblSup_EndDate-' + CurRow).text()
                        }
                        Countarr += 1;
                    }
                }
            }
            return GridJdata;
        }
        function GetDataForPopGrid(CurrRow) {

            var CompCode = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'CompCode');
            var ItemID = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'ItemID');
            var PrintID = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'ColorID');
            var QualityID = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'QualityID');
            var BuyerID = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'BuyerID');
            var StyleID = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'StyleID');
            var Punitid = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'Punitid');
            var Key_Number = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'Key_Number');
            var process = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'process');
            var processwf = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'processwf');
            var Po_Date = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'Po_Date');
            var PoNo = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'PO_nO');

            var UserProfile = $('#HUserProfile').val();
            var Compcode = $('#HCompcode').val();
            var LoginName = $('#HLoginName').val();
            var UID = $('#HUID').val();
            var Import = getUrlParameter("import");
            var All = ($('#ChkAll').prop('checked') == true ? "Y" : "N");

            // var PoNo = $('#TxtPONo').val();
            var Merchant = $('#TxtMerchant').val();
            var Buyer = $('#TxtBuyer').val();
            var PINo = $('#TxtPINo').val();
            var Vendor = $('#TxtVendor').val();
            var Style = $('#TxtStyle').val();

            var JsonData = {
                compcode: CompCode, UID: UID, Buyer: BuyerID, PoNo: PoNo, Vendor: Vendor, Style: StyleID, Import: Import, All: All, Merchant: Merchant, PINo: PINo,
                Process: process, KeyNo: Key_Number, Po_Date: Po_Date
            };

            $.ajax({
                type: "POST",
                url: URL + "/BindGridPopup",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    BindFabGridBYJSONPopup(GRdData);
                }
            });
        }

        function GetDataForGrid() {

            var UserProfile = $('#HUserProfile').val();
            var Compcode = $('#HCompcode').val();
            var LoginName = $('#HLoginName').val();
            var UID = $('#HUID').val();
            var Import = getUrlParameter("import");

            //if (Compcode == "") {
            //    alert('Session Expired !');
            //    return;
            //}

            var All = ($('#ChkAll').prop('checked') == true ? "Y" : "N");
            var PoNo = $('#TxtPONo').val();
            var Merchant = $('#TxtMerchant').val();
            var Buyer = $('#TxtBuyer').val();
            var PINo = $('#TxtPINo').val();
            var Vendor = $('#TxtVendor').val();
            var Style = $('#TxtStyle').val();
            var AsDate = $('#txtDate').val();
            var Segment = $('#HSegment').val();

            var JsonData = {
                compcode: Compcode, UID: UID, Buyer: Buyer, PoNo: PoNo, Vendor: Vendor, Style: Style, Import: Import, All: All, Merchant: Merchant, PINo: PINo
                , Segment: Segment, DP_Date: AsDate
            };

            $.ajax({
                type: "POST",
                url: URL + "/BindGrid",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    BindFabGridBYJSON(GRdData);
                }
            });
        }

        function BindFabGridBYJSON(GRdData) {

            var WinWidth = $(window).width() - 50;
            WinWidth = 1200;
            var ColHide = true;
            var ColShow = false;

            var RetId = $('#HRetId').val();
            if (RetId == 1) {
                ColHide = false;
                ColShow = true;
            }

            $('#TblFabricRate').jqGrid('GridUnload');
            $("#TblFabricRate").jqGrid({
                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                colNames: ['', 'Buyer', 'PO No <br/>PI No', 'Po Date <br/> PI Date', 'Vendor', 'Item', 'Process', 'Style Detail', 'Lock<br/> FOC<br/> Rate'
                    , 'Approx<br/>Rate', 'Ordered Qty <br/> Recvd. Qty', 'Bal.Qty.<br/>UOM', 'Close<br/>PO', 'Sup. StartDt<br/> Rev. StartDt'
                    , 'Sup_EndDate<br/>Rev.EndDt', 'Del. Date Comment<br/>(Itemwise)', 'PO<br/>Remarks', 'Remarks<br/>(Itemwise)'
                    , 'Fabric- Flow.', 'Shrinkage', 'Shrinkage Remarks', '', ''
                    , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
                ],

                colModel: [
                            { name: 'Select', index: 'Select', align: 'Left', width: 30, formatter: ChkSelect },
                            { name: 'Buyer', index: 'Buyer', align: 'Left', width: 80 },
                            { name: 'PO_nOData', index: 'PO_nO', align: 'Left', width: 65, formatter: lblPONoPINO },
                            { name: 'Po_date', index: 'Po_date', align: 'Left', width: 80, formatter: lblPODatePIDate },
                            { name: 'Vendor', index: 'Vendor', align: 'Left', width: 80 },
                            { name: 'Item1Data', index: 'Item1Data', align: 'center', width: 30, formatter: ImgItem1 },
                            { name: 'Process2', index: 'Process2', align: 'Left', width: 80 },
                            { name: 'StyleNo', index: 'StyleNo', align: 'Left', width: 80 },
                            { name: 'LockFOCRate', index: 'LockFOCRate', align: 'center', width: 35, formatter: LockFOCRate, hidden: ColShow },
                            { name: 'Approx', index: 'Approx', align: 'Left', width: 60, formatter: LockApproxDet, hidden: ColShow },
                            { name: 'ordered_qty', index: 'ordered_qty', align: 'Left', width: 40, formatter: LblOrderQtyRec },
                            { name: 'Balance_QtyData', index: 'Balance_Qty', align: 'Left', width: 40, formatter: LblBalUOM },
                            { name: 'fpoclose', index: 'fpoclose', align: 'center', width: 40, formatter: ClosePO, hidden: ColShow },
                            { name: 'Sup_StartDate', index: 'Sup_StartDate', align: 'Left', width: 80, formatter: Sup_StartDateRev, hidden: ColShow },
                            { name: 'Sup_EndDate', index: 'Sup_EndDate', align: 'Left', width: 80, formatter: Sup_EndDateRev, hidden: ColShow },
                            { name: 'DelDateItemWiseComment', index: 'DelDateItemWiseComment', align: 'Left', width: 80, formatter: TxtDelDateItemWiseComment, hidden: ColShow },
                            { name: 'PORemarks', index: 'PORemarks', align: 'center', width: 30, formatter: LnkPORemarks, hidden: ColShow },
                            { name: 'ItemWiseRemark', index: 'ItemWiseRemark', align: 'center', width: 30, formatter: LnkItemWiseRemark, hidden: ColShow },
                            { name: 'FabFlow', index: 'FabFlow', align: 'Left', width: 80, formatter: ImgFabFlow, hidden: ColShow },
                            { name: 'Shrinkage', index: 'Shrinkage', align: 'Left', width: 80, formatter: TxtShrinkage, hidden: ColHide },
                            { name: 'Shrink_remarks', index: 'Shrink_remarks', align: 'Left', width: 80, formatter: TxtShrink_remarks, hidden: ColHide },
                            { name: 'Remark', index: 'Remark', align: 'Left', width: 80, hidden: true },
                            { name: 'Remark2', index: 'Remark2', align: 'Left', width: 80, hidden: true },
                            { name: 'CompCode', index: 'CompCode', align: 'Left', width: 80, hidden: true },
                            { name: 'ItemID', index: 'ItemID', align: 'Left', width: 80, hidden: true },
                            { name: 'PrintID', index: 'PrintID', align: 'Left', width: 80, hidden: true },
                            { name: 'ColorID', index: 'ColorID', align: 'Left', width: 80, hidden: true },
                            { name: 'QualityID', index: 'QualityID', align: 'Left', width: 80, hidden: true },
                            { name: 'BuyerID', index: 'BuyerID', align: 'Left', width: 80, hidden: true },
                            { name: 'StyleID', index: 'StyleID', align: 'Left', width: 80, hidden: true },
                            { name: 'Punitid', index: 'Punitid', align: 'Left', width: 80, hidden: true },
                            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 80, hidden: true },
                            { name: 'process', index: 'process', align: 'Left', width: 80, hidden: true },
                            { name: 'processwf', index: 'processwf', align: 'Left', width: 80, hidden: true },
                            { name: 'Po_Date', index: 'Po_Date', align: 'Left', width: 80, hidden: true },
                            { name: 'PO_nO', index: 'PO_nO', align: 'Left', width: 80, hidden: true },
                            { name: 'Balance_Qty', index: 'Balance_Qty', align: 'Left', width: 80, hidden: true },
                            { name: 'Item1', index: 'Item1', align: 'Left', width: 80, hidden: true },
                            { name: 'Rate', index: 'Rate', align: 'Left', width: 80, hidden: true },

                ],
                height: '500px',
                width: WinWidth,
                rowNum: 1000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                shrinkToFit: true,
                viewrecords: true,
                gridview: true,
                rownumbers: false,
                footerrow: false,
                cmTemplate: { sortable: false },
                loadComplete: function () {
                    $('.RevStartDt').datepicker({
                        dateFormat: 'dd-M-yy',
                    });

                    $('.RevSup_EndDate').datepicker({
                        dateFormat: 'dd-M-yy'
                    });
                },
                onSelectRow: function (ids, e) {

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
            var CtrlString = "";
            CtrlString = "<input type='checkbox' id='ChkSelect-" + options.rowId + "' />";
            return CtrlString;
        }
        function ChkSelect_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<input type='checkbox' id='ChkSelect_P-" + options.rowId + "' />";

            return CtrlString;
        }
        function lblPONoPINO(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString = "<label id='LblPO_No-" + options.rowId + "' >" + rowObject.PO_nO + "</label><br/>";
            CtrlString += "<label id='LblPI_NO-" + options.rowId + "' >" + rowObject.pino + "</label>";

            return CtrlString;
        }
        function lblPONoPINO_P(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString = "<label id='LblPO_No-" + options.rowId + "' >" + rowObject.PO_no + "</label> <br/>";
            CtrlString += "<label id='LblPO_Date-" + options.rowId + "' >" + rowObject.Po_date + "</label>";

            return CtrlString;
        }
        function lblPODatePIDate(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<label id='LblPO_Date-" + options.rowId + "' >" + rowObject.Po_date + "</label><br/>";
            CtrlString += "<label id='LblPI_Date-" + options.rowId + "' >" + rowObject.PIDate + "</label>";
            return CtrlString;
        }
        function lblPODatePIDate_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString = "<label id='LblPO_Date-" + options.rowId + "' >" + rowObject.Po_date + "</label>";
            CtrlString += "<label id='LblPI_Date-" + options.rowId + "' >" + rowObject.PIDate + "</label>";
            return CtrlString;
        }
        function ImgItem1(cellvalue, options, rowObject) {
            var CtrlString = "";

            var ItemArr = (rowObject.Item1).split(',');
            if (ItemArr.length > 1) {

                CtrlString = "<img id='ImgItem-" + options.rowId + "' src='../../images/join1.gif' onclick='OpenDetailPopup(" + options.rowId + ");' />";
            }
            return CtrlString;
        }
        function ImgItem1_P(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString = "<label id='LblItem1-" + options.rowId + "' >" + rowObject.Item1 + "</label>";
            return CtrlString;
        }
        function LockFOCRate(cellvalue, options, rowObject) {
            var chk = "";
            if (rowObject.FOC_Rate == 'Y')
                chk = "checked";

            var CtrlString = "";
            CtrlString = "<input type='checkbox' id='ChkLockFOCRate-" + options.rowId + "' " + chk + " onchange='CheckBoxCheckNew(" + options.rowId + ");' />";
            return CtrlString;
        }
        function LockFOCRate_P(cellvalue, options, rowObject) {
            var chk = "";
            if (rowObject.FOC_Rate == 'Y')
                chk = "checked";

            var CtrlString = "";
            CtrlString = "<input type='checkbox' id='ChkLockFOCRate_P-" + options.rowId + "' " + chk + " onchange='CheckBoxCheckNew_PC(" + options.rowId + ");' />";
            return CtrlString;
        }
        function LockApproxDet(cellvalue, options, rowObject) {
            var CtrlString = "";
            var _Disabled = "";
            var _Disabled1 = "";
            var RatePer = $('#HRatePer').val();

            if (rowObject.Approx.toString().trim() == "0") {
                _Disabled = "disabled=disabled";
            }


            var ItemArr = (rowObject.Item1).split(',');
            if (ItemArr.length > 1 || rowObject.Approx.toString().trim() == "0") {
                _Disabled1 = "disabled=disabled";
            }

            if (RatePer == '1') {
                _Disabled = "";
            }

            CtrlString = "<select id='dd_RateCheck-" + options.rowId + "' " + _Disabled + " onchange='CheckBoxCheckNew(" + options.rowId + ");'";
            CtrlString += "  style='font-size:10px;height:22px;width:99%;'>";

            if (rowObject.Approx.trim() == "1") {
                CtrlString += " <option value='1' selected='selected'>Yes</option>";
                CtrlString += " <option  value='0'>FIX</option>";
            }
            else {
                CtrlString += " <option value='1'>Yes</option>";
                CtrlString += " <option selected='selected' value='0'>FIX</option>";
            }


            CtrlString += " </select> <br/>";

            CtrlString += "<input type='text' id='TxtRate-" + options.rowId + "' value='" + rowObject.Rate + "' " + _Disabled1 + " ";
            CtrlString += " style='width:99%;height:22px;text-align:right' onchange='CheckBoxCheck(" + options.rowId + ");' />";
            CtrlString += "<br/>" + rowObject.Currency + "";

            return CtrlString;
        }
        function LockApproxDet_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            var _Disabled = "";
            var _Disabled1 = "disabled=disabled";
            var RatePer = $('#HRatePer').val();

            if (rowObject.Approx == "0") {
                _Disabled = "disabled=disabled";
            }

            if (rowObject.Approx == "1")
                _Disabled1 = "";

            if (RatePer == '1') {
                _Disabled = "";
            }


            //if (rowObject.Approx == "0" || RatePer == '0') {
            //    _Disabled1 = "";//disabled=disabled
            //}

            CtrlString = "<select id='dd_RateCheck_P-" + options.rowId + "' " + _Disabled + " onchange='CheckBoxCheckNew_P(" + options.rowId + ");'";
            CtrlString += "  style='font-size:10px;height:22px;width:99%;'>";

            if (rowObject.Approx.toString().trim() == "1") {
                CtrlString += " <option value='1' selected='selected'>Yes</option>";
                CtrlString += " <option  value='0'>FIX</option>";
            }
            else {
                CtrlString += " <option value='1'>Yes</option>";
                CtrlString += " <option selected='selected' value='0'>FIX</option>";
            }


            CtrlString += " </select> <br/>";
            CtrlString += "<input type='text' id='TxtRate_P-" + options.rowId + "' value='" + rowObject.Rate + "' " + _Disabled1 + "'";
            CtrlString += " style='width:99%;height:22px;text-align:right' onchange='CheckBoxCheck_P(" + options.rowId + ");' />";
            CtrlString += "<br/>" + rowObject.Currency + "";

            return CtrlString;
        }
        function LblOrderQtyRec(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<label id='lblOrdQty-" + options.rowId + "'>" + rowObject.ordered_qty + "</label>";
            CtrlString += "<br/><br/><label id='lblRecvd_qty-" + options.rowId + "'>" + rowObject.Totrecvd_qty + "</label>";
            return CtrlString;
        }
        function LblOrderQtyRec_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<label id='lblOrdQty-" + options.rowId + "'>" + rowObject.ordered_qty + "</label>";
            CtrlString += "<br/><label id='lblRecvd_qty-" + options.rowId + "'>" + rowObject.Totrecvd_qty + "</label>";

            return CtrlString;
        }
        function LblBalUOM(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<label id='lblBalQty-" + options.rowId + "'>" + rowObject.Balance_Qty + "</label>";
            CtrlString += "<br/><br/><label id='lblUOM-" + options.rowId + "'>" + rowObject.UOM + "</label>";
            return CtrlString;
        }
        function LblBalUOM_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<br/><label id='lblBalQty-" + options.rowId + "'>" + rowObject.Balance_Qty + "</label>";
            CtrlString += "<br/><br/><label id='lblUOM-" + options.rowId + "'>" + (rowObject.UOM === null ? '' : rowObject.UOM) + "</label>";
            return CtrlString;
        }
        function ClosePO(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString = "<select id='dd_ClosePO-" + options.rowId + "' onchange='CheckBoxCheck(" + options.rowId + ");'";
            CtrlString += "  style='font-size:10px;height:22px;width:99%;'>";

            if (rowObject.fpoclose.trim() == "Y") {
                CtrlString += " <option value='Y' selected='selected'>Yes</option>";
                CtrlString += " <option  value='N'>No</option>";
            }
            else {
                CtrlString += " <option value='Y'>Yes</option>";
                CtrlString += " <option selected='selected' value='N'>No</option>";
            }


            return CtrlString;
        }
        function ClosePO_P(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString = "<select id='dd_ClosePO_P-" + options.rowId + "' onchange='CheckBoxCheck_P(" + options.rowId + ");'";
            CtrlString += "  style='font-size:10px;height:22px;width:99%;'>";

            if (rowObject.fpoClose.trim() == "Y") {
                CtrlString += " <option value='Y' selected='selected'>Yes</option>";
                CtrlString += " <option  value='N'>No</option>";
            }
            else {
                CtrlString += " <option value='Y'>Yes</option>";
                CtrlString += " <option selected='selected' value='N'>No</option>";
            }


            return CtrlString;
        }
        function Sup_StartDateRev(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<label id='lblSup_StartDate-" + options.rowId + "'>" + rowObject.Sup_StartDate + "</label>";
            CtrlString += "<br/><input type='text' id='TxtRevStartDt-" + options.rowId + "' class='RevStartDt' onchange='CheckBoxCheck(" + options.rowId + ",2);'";
            CtrlString += " style=width:95% value='" + rowObject.Rev_StartDate + "'></input>";
            return CtrlString;
        }
        function Sup_StartDateRev_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<label id='lblSup_StartDate-" + options.rowId + "'>" + rowObject.delDateStr + "</label>";
            CtrlString += "<br/><input type='text' id='TxtRevStartDt_P-" + options.rowId + "' class='RevStartDt_P'  onchange='CheckBoxCheck_P(" + options.rowId + ",2);'";
            CtrlString += " style=width:95% value='" + (rowObject.Rev_Del_Date == null ? "" : rowObject.Rev_Del_Date) + "'></input>";
            return CtrlString;
        }
        function Sup_EndDateRev(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<label id='lblSup_EndDate-" + options.rowId + "'>" + rowObject.Sup_EndDate + "</label>";
            CtrlString += "<br/><input type='text' id='TxtRevSup_EndDate-" + options.rowId + "' class='RevSup_EndDate' onchange='CheckBoxCheck(" + options.rowId + ");'";
            CtrlString += " style=width:95% value='" + rowObject.Rev_EndDate + "'></input>";
            return CtrlString;
        }
        function Sup_EndDateRev_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<label id='lblSup_EndDate-" + options.rowId + "'>" + rowObject.Nu_delDateStr + "</label>";
            CtrlString += "<br/><input type='text' id='TxtRevSup_EndDate_P-" + options.rowId + "' class='RevSup_EndDate_P' onchange='CheckBoxCheck_P(" + options.rowId + ");'";
            CtrlString += " style=width:95% value='" + (rowObject.Rev_NuDel_Date == null ? "" : rowObject.Rev_NuDel_Date) + "'></input>";
            return CtrlString;
        }
        function TxtDelDateItemWiseComment(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString += "<textarea  id='TxtItemWiseComment-" + options.rowId + "' rows='3' cols='10' onchange='CheckBoxCheck(" + options.rowId + ");'";
            CtrlString += " style=width:99% value='" + rowObject.PoDateRevisionRemarks + "'></textarea>";
            return CtrlString;
        }
        function TxtDelDateItemWiseComment_P(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString += "<textarea  id='TxtItemWiseComment-" + options.rowId + "' rows='3' cols='10' onchange='CheckBoxCheck_P(" + options.rowId + ");'";
            CtrlString += " style=width:99% value='" + rowObject.PoDateRevisionRemarks + "'></textarea>";
            return CtrlString;
        }
        function LnkPORemarks(cellvalue, options, rowObject) {
            var CtrlString = "";
            var HeadingName = '';
            if (rowObject.Remark == "") {
                HeadingName = 'Add';
            }
            else {
                HeadingName = 'Edit';
            }
            CtrlString += "<a href='javascript:void(0);'  id='APORemark-" + options.rowId + "'";
            CtrlString += " title='" + rowObject.Remark + "' onclick='PORemarkPopup(" + options.rowId + ");'>" + HeadingName + "</a> ";

            return CtrlString;
        }
        function LnkPORemarks_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            var HeadingName = '';
            if (rowObject.Remark == "") {
                HeadingName = 'Add';
            }
            else {
                HeadingName = 'Edit';
            }
            CtrlString += "<a href='javascript:void(0);'  id='APORemarkPOP-" + options.rowId + "'";
            CtrlString += " title='" + rowObject.Remark + "' onclick='PORemarkPopup_P(" + options.rowId + ");'>" + HeadingName + "</a> ";

            return CtrlString;
        }
        function LnkItemWiseRemark(cellvalue, options, rowObject) {
            var CtrlString = "";
            var HeadingName = '';
            if (rowObject.Remark2 == "") {
                HeadingName = 'Add';
            }
            else {
                HeadingName = 'Edit';
            }
            CtrlString += "<a href='javascript:void(0);'  id='AItemRemark-" + options.rowId + "'  onclick='ItemWiseRemarkPopup(" + options.rowId + ");' ";
            CtrlString += " title='" + rowObject.Remark2 + "'>" + HeadingName + "</a> ";

            return CtrlString;
        }
        function LnkItemWiseRemark_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            var HeadingName = '';
            if (rowObject.Remark2 == "") {
                HeadingName = 'Add';
            }
            else {
                HeadingName = 'Edit';
            }
            CtrlString += "<a href='javascript:void(0);'  id='AItemRemarkPOP-" + options.rowId + "'  onclick='ItemWiseRemarkPopup_P(" + options.rowId + ");' ";
            CtrlString += " title='" + rowObject.Remark2 + "'>" + HeadingName + "</a> ";

            return CtrlString;
        }
        function TxtShrinkage(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<input type='text'  id='TxtShrinkage-" + options.rowId + "'";
            CtrlString += " style='width:99%;text-align:right' value='" + rowObject.Shrinkage + "'/>";
            return CtrlString;
        }
        function TxtShrink_remarks(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString += "<textarea  id='TxtShrink_remarks-" + options.rowId + "' rows='3' cols='10'";
            CtrlString += " style=width:99% value='" + rowObject.Shrink_remarks + "'></textarea>";
            return CtrlString;
        }
        function TxtShrinkage_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<input type='text'  id='TxtShrinkage_P-" + options.rowId + "'";
            CtrlString += " style='width:99%;text-align:right' value='" + rowObject.Shrinkage + "'/>";
            return CtrlString;
        }
        function TxtShrink_remarks_P(cellvalue, options, rowObject) {
            var CtrlString = "";

            CtrlString += "<textarea  id='TxtShrink_remarks_P-" + options.rowId + "' rows='3' cols='10'";
            CtrlString += " style=width:99% value='" + rowObject.Shrink_remarks + "'></textarea>";
            return CtrlString;
        }
        function ImgFabFlow_P(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<img src='../../images/arrow.png' id='IMGFabFlow-" + options.rowId + "' onclick='FabricFlow(" + options.rowId + ");'";
            CtrlString += "style='height:25px;width:26px;border-width:0px;'>";
            return CtrlString;
        }
        function ImgFabFlow(cellvalue, options, rowObject) {
            var CtrlString = "";

            var ItemArr = (rowObject.Item1).split(',');
            if (ItemArr.length > 1) {
            }
            else {
                CtrlString += "<img src='../../images/arrow.png' id='IMGFabFlow-" + options.rowId + "' onclick='FabricFlow(" + options.rowId + ");'";
                CtrlString += "style='height:25px;width:26px;border-width:0px;'>";
            }
            return CtrlString;
        }
        function getUrlParameter(name) {
            name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
            var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
            var results = regex.exec(location.search);
            return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
        };
        function PORemarkPopup(CurrRow) {
            var Remark = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'Remark');
            $('#TxtPORemarks').val(Remark);
            CheckBoxCheckNew(CurrRow);
            $("#DvPORemarks").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                width: 450,
                height: 300,
                position: ['center', 'center'],
                title: 'PO Remarks...',
                beforeClose: function (event, ui) {
                    var Remark = $('#TxtPORemarks').val();
                    $('#TblFabricRate').jqGrid('setCell', CurrRow, 'Remark', (Remark == '' ? ' ' : Remark));

                    if (Remark.trim() != '')
                        $('#APORemark-' + CurrRow).text('Edit');
                    else
                        $('#APORemark-' + CurrRow).text('Add');

                },
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
        function PORemarkPopup_P(CurrRow) {
            var Remark = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'Remark');
            $('#TxtPORemarks').val(Remark);
            CheckBoxCheckNew_P(CurrRow);

            $("#DvPORemarks").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                width: 450,
                height: 300,
                position: ['center', 'center'],
                title: 'PO Remarks...',
                beforeClose: function (event, ui) {
                    var Remark = $('#TxtPORemarks').val();
                    $('#TblFabricRatePopup').jqGrid('setCell', CurrRow, 'Remark', (Remark == '' ? ' ' : Remark));

                    if (Remark.trim() != '')
                        $('#APORemarkPOP-' + CurrRow).text('Edit');
                    else
                        $('#APORemarkPOP-' + CurrRow).text('Add');

                },
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
        function ItemWiseRemarkPopup(CurrRow) {
            var Remark = $('#TblFabricRate').jqGrid('getCell', CurrRow, 'Remark2');
            $('#TxtItemWise').val(Remark);
            CheckBoxCheckNew(CurrRow);
            $("#DvItemWiseRemark").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                width: 450,
                height: 300,
                position: ['center', 'center'],
                title: 'Remarks (Itemwise)',
                beforeClose: function (event, ui) {
                    var Remark = $('#TxtItemWise').val();
                    $('#TblFabricRate').jqGrid('setCell', CurrRow, 'Remark2', (Remark == '' ? ' ' : Remark));

                    if (Remark.trim() != '')
                        $('#AItemRemark-' + CurrRow).text('Edit');
                    else
                        $('#AItemRemark-' + CurrRow).text('Add');

                },
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
        function ItemWiseRemarkPopup_P(CurrRow) {
            var Remark = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'Remark2');
            $('#TxtItemWise').val(Remark);
            CheckBoxCheckNew_P(CurrRow);
            $("#DvItemWiseRemark").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                width: 450,
                height: 300,
                position: ['center', 'center'],
                title: 'Remarks (Itemwise)',
                beforeClose: function (event, ui) {
                    var Remark = $('#TxtItemWise').val();
                    $('#TblFabricRatePopup').jqGrid('setCell', CurrRow, 'Remark2', (Remark == '' ? ' ' : Remark));

                    if (Remark.trim() != '')
                        $('#AItemRemarkPOP-' + CurrRow).text('Edit');
                    else
                        $('#AItemRemarkPOP-' + CurrRow).text('Add');

                },
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
        function OpenDetailPopup(CurrRow) {
            GetDataForPopGrid(CurrRow);

            $("#dvDetailPopup").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                width: 1250,
                height: 500,
                position: ['center', 'center'],
                title: 'PO Rate Updation..',
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        }
        function BindFabGridBYJSONPopup(GRdData) {

            var WinWidth = $(window).width() - 50;
            WinWidth = 1200;

            var ColHide = true;
            var ColShow = false;

            var RetId = $('#HRetId').val();
            if (RetId == 1) {
                ColHide = false;
                ColShow = true;
            }


            $('#TblFabricRatePopup').jqGrid('GridUnload');
            $("#TblFabricRatePopup").jqGrid({
                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                colNames: ['', 'Buyer', 'PO No <br/>PI No', 'Vendor', 'Item', 'Width', 'Process', 'Style Detail', 'Lock<br/> FOC<br/> Rate'
                    , 'Approx<br/>Rate<br/> <input type="checkbox" id="ChkSelectAll" onclick="CopyRate(event,this)">'
                    , 'Ordered Qty <br/> Recvd. Qty', 'Bal.Qty.<br/>UOM', 'Close<br/>PO', 'Sup. StartDt<br/> Rev. StartDt'
                    , 'Sup_EndDate<br/>Rev.EndDt', 'Del. Date Comment<br/>(Itemwise)', 'PO<br/>Remarks', 'Remarks<br/>(Itemwise)', 'Fabric- Flow.', 'Shrinkage', 'Shrinkage Remark', '', ''
                    , '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
                    , '', ''
                ],

                colModel: [
                            { name: 'Select', index: 'Select', align: 'Left', width: 30, formatter: ChkSelect_P, search: false },
                            { name: 'buyer', index: 'buyer', align: 'Left', width: 80, search: true },
                            { name: 'PO_nOData', index: 'PO_nO', align: 'Left', width: 65, formatter: lblPONoPINO_P, search: false },
                            { name: 'Vendor', index: 'Vendor', align: 'Left', width: 80, search: true },
                            { name: 'Item1Data', index: 'Item1', align: 'Left', width: 120, formatter: ImgItem1_P, search: false },
                            { name: 'width', index: 'width', align: 'center', width: 30, search: false },
                            { name: 'Process2', index: 'Process2', align: 'Left', width: 80, search: true },
                            { name: 'StyleNO', index: 'StyleNO', align: 'Left', width: 80, search: false },
                            { name: 'LockFOCRate', index: 'LockFOCRate', align: 'center', width: 35, formatter: LockFOCRate_P, search: false, hidden: ColShow },
                            { name: 'Approx', index: 'Approx', align: 'Left', width: 60, formatter: LockApproxDet_P, search: false, hidden: ColShow },
                            { name: 'ordered_qtyData', index: 'ordered_qty', align: 'Left', width: 40, formatter: LblOrderQtyRec_P, search: false },
                            { name: 'Balance_QtyData', index: 'Balance_Qty', align: 'Left', width: 40, formatter: LblBalUOM_P, search: false },
                            { name: 'fpocloseData', index: 'fpoclose', align: 'center', width: 40, formatter: ClosePO_P, search: false, hidden: ColShow },
                            { name: 'Sup_StartDateData', index: 'Sup_StartDate', align: 'Left', width: 80, formatter: Sup_StartDateRev_P, search: false, hidden: ColShow },
                            { name: 'Sup_EndDateData', index: 'Sup_EndDate', align: 'Left', width: 80, formatter: Sup_EndDateRev_P, search: false, hidden: ColShow },
                            { name: 'DelDateItemWiseCommentData', index: 'DelDateItemWiseComment', align: 'Left', width: 80, formatter: TxtDelDateItemWiseComment_P, search: false, hidden: ColShow },
                            { name: 'PORemarksData', index: 'PORemarks', align: 'center', width: 30, formatter: LnkPORemarks_P, search: false, hidden: ColShow },
                            { name: 'ItemWiseRemarkData', index: 'ItemWiseRemark', align: 'center', width: 30, formatter: LnkItemWiseRemark_P, search: false, hidden: ColShow },
                            { name: 'ImgFabFlow_P', index: 'ImgFabFlow_P', align: 'Left', width: 80, formatter: ImgFabFlow_P, search: false, hidden: ColShow },
                            { name: 'Shrinkage', index: 'Shrinkage', align: 'Left', width: 80, formatter: TxtShrinkage_P, search: false, hidden: ColHide },
                            { name: 'Shrink_remarks', index: 'Shrink_remarks', align: 'Left', width: 80, formatter: TxtShrink_remarks_P, search: false, hidden: ColHide },

                            { name: 'Remark', index: 'Remark', align: 'Left', width: 80, hidden: true },
                            { name: 'Remark2', index: 'Remark2', align: 'Left', width: 80, hidden: true },

                            { name: 'Key_Number', index: 'Key_Number', align: 'Left', width: 80, hidden: true },
                            { name: 'ItemID', index: 'ItemID', align: 'Left', width: 80, hidden: true },
                            { name: 'PrintID', index: 'PrintID', align: 'Left', width: 80, hidden: true },
                            { name: 'ColorID', index: 'ColorID', align: 'Left', width: 80, hidden: true },
                            { name: 'QualityID', index: 'QualityID', align: 'Left', width: 80, hidden: true },
                            { name: 'BuyerID', index: 'BuyerID', align: 'Left', width: 80, hidden: true },
                            { name: 'StyleID', index: 'StyleID', align: 'Left', width: 80, hidden: true },
                            { name: 'Punitid', index: 'Punitid', align: 'Left', width: 80, hidden: true },
                            { name: 'CompCode', index: 'CompCode', align: 'Left', width: 80, hidden: true },
                            { name: 'process', index: 'process', align: 'Left', width: 80, hidden: true },
                            { name: 'processwf', index: 'processwf', align: 'Left', width: 80, hidden: true },
                            { name: 'Po_date', index: 'Po_date', align: 'Left', width: 80, hidden: true },
                            { name: 'ordered_qty', index: 'ordered_qty', align: 'Left', width: 80, hidden: true },
                            { name: 'Balance_Qty', index: 'Balance_Qty', align: 'Left', width: 80, hidden: true },
                            { name: 'Nu_delDateStr', index: 'Nu_delDateStr', align: 'Left', width: 80, hidden: true },
                            { name: 'Item1', index: 'Item1', align: 'Left', width: 80, hidden: true },
                            { name: 'PO_no', index: 'PO_no', align: 'Left', width: 80, hidden: true },
                            { name: 'ItemID', index: 'ItemID', align: 'Left', width: 80, hidden: true },
                            { name: 'Rate', index: 'Rate', align: 'Left', width: 80, hidden: true },

                ],
                height: 'auto',
                width: WinWidth,
                rowNum: 1000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                shrinkToFit: true,
                viewrecords: true,
                gridview: true,
                rownumbers: false,
                footerrow: false,
                ignoreCase: true,
                cmTemplate: { sortable: false },
                loadComplete: function () {
                    $('.RevStartDt_P').datepicker({
                        dateFormat: 'dd-M-yy',
                    });

                    $('.RevSup_EndDate_P').datepicker({
                        dateFormat: 'dd-M-yy',
                    });

                },
                onSelectRow: function (ids, e) {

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
            $("#TblFabricRatePopup").jqGrid('filterToolbar', { autosearch: true, searchOnEnter: false, defaultSearch: "cn" });

        }
        function CopyRate(e, ctrl) {
            e = e || event;
            e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;


            var idDetails = jQuery("#TblFabricRatePopup").getDataIDs();
            var FirstRate = $('#TxtRate_P-1').val();
            var RateCheck = $('#dd_RateCheck_P-1').find("option:selected").val();
            for (var j = 1; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                if ($('#dd_RateCheck_P-' + CurrRow).find("option:selected").val() != '0') {
                    $('#TxtRate_P-' + CurrRow).val(FirstRate);
                    $('#dd_RateCheck_P-' + CurrRow).val(RateCheck).find("option:selected");
                    $('#ChkSelect_P-' + CurrRow).prop('checked', true);
                }
            }

        }
        function FabricFlow(CurrRow) {


            var Key_Number = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'Key_Number');
            var ItemID = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'ItemID');
            var PrintID = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'ColorID');
            var QualityID = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'QualityID');
            var BuyerID = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'BuyerID');
            var StyleID = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'StyleID');
            var Punitid = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'Punitid');
            var CompCode = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'CompCode');
            var process = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'process');
            var processwf = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'processwf');
            var Po_Date = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'Po_date');
            var PO_nO = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'PO_no');
            var ordered_qty = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'ordered_qty');
            var Balance_Qty = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'Balance_Qty');
            var Nu_delDateStr = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'Nu_delDateStr');
            var Item1 = $('#TblFabricRatePopup').jqGrid('getCell', CurrRow, 'Item1');

            var page = "/Purchase/Update/BreakupPage_Fabric/BreakupPage.aspx?";
            page += "Key_Number=" + Key_Number + "&ItemID=" + ItemID + "&PrintID=" + PrintID + "&ColorID=" + ColorID + "";
            page += "&QualityID=" + QualityID + "&BuyerID=" + BuyerID + "&StyleID=" + StyleID + "&Punitid=" + Punitid + "&CompCode=" + CompCode + "";
            page += "&process=" + process + "&processwf=" + processwf + "&Po_Date=" + Po_Date + "&PO_nO=" + PO_nO + "&ordered_qty=" + ordered_qty + "";
            page += "&Balance_Qty=" + Balance_Qty + "&Nu_delDateStr=" + Nu_delDateStr + "&Item1=" + Item1 + "";

            var $dialog = $('<div></div>')
                           .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                           .dialog({
                               autoOpen: false,
                               modal: true,
                               show: 'blind',
                               hide: 'blind',
                               height: 500,
                               width: 600,
                               title: "Order Breakup"
                           });
            $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }

        function CheckBoxCheck(CurrRow, type) {
            $('#ChkSelect-' + CurrRow).prop('checked', true);

            var RevSup_StartDt = $('#TxtRevStartDt-' + CurrRow).val();
            if (RevSup_StartDt != "" && type == 2) {

                RevSup_StartDt = RevSup_StartDt.replace(" ", "-");

                $('#TxtRevSup_EndDate-' + CurrRow).datepicker("destroy");
                $('#TxtRevSup_EndDate-' + CurrRow).datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: RevSup_StartDt
                });

                $('#TxtRevSup_EndDate-' + CurrRow).val('');
            }
        }

        function CheckBoxCheck_P(CurrRow) {
            $('#ChkSelect_P-' + CurrRow).prop('checked', true);

            var RevSup_StartDt = $('#TxtRevStartDt_P-' + CurrRow).val();
            if (RevSup_StartDt != "" && type == 2) {

                RevSup_StartDt = RevSup_StartDt.replace(" ", "-");

                $('#TxtRevSup_EndDate_P-' + CurrRow).datepicker("destroy");
                $('#TxtRevSup_EndDate_P-' + CurrRow).datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: RevSup_StartDt
                });

                $('#TxtRevSup_EndDate_P-' + CurrRow).val('');
            }

        }
        function CheckBoxCheckNew(CurrRow) {
            var RateCheck = $('#dd_RateCheck-' + CurrRow).find('option:selected').val();

            var LockFOCRate = ($('#ChkLockFOCRate-' + CurrRow).prop('checked') == true ? "Y" : "N");

            $('#ChkSelect-' + CurrRow).prop('checked', true);
            if (LockFOCRate == "Y" && RateCheck == 1) {
                $('#TxtRate-' + CurrRow).prop('disabled', false);
            }
            else {
                $('#TxtRate-' + CurrRow).prop('disabled', true);
            }
        }
        function CheckBoxCheckNew_P(CurrRow) {
            var RateCheck = $('#dd_RateCheck_P-' + CurrRow).find('option:selected').val();

            var LockFOCRate = ($('#ChkLockFOCRate_P-' + CurrRow).prop('checked') == true ? "Y" : "N");
            $('#ChkSelect_P-' + CurrRow).prop('checked', true);

            if (RateCheck == 1) {
                $('#TxtRate_P-' + CurrRow).prop('disabled', false);
            }
            else {
                $('#TxtRate_P-' + CurrRow).prop('disabled', true);
            }
        }
        function CheckBoxCheckNew_PC(CurrRow) {
            var RateCheck = $('#dd_RateCheck_P-' + CurrRow).find('option:selected').val();

            var LockFOCRate = ($('#ChkLockFOCRate_P-' + CurrRow).prop('checked') == true ? "Y" : "N");
            $('#ChkSelect_P-' + CurrRow).prop('checked', true);

            if (LockFOCRate == "Y") {
                $('#TxtRate_P-' + CurrRow).prop('disabled', false);
            }
            else {
                $('#TxtRate_P-' + CurrRow).prop('disabled', true);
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
    <input type="hidden" id="HRatePer" value="0" />
    <input type="hidden" id="HSegment" value="" />
    <div class="container" style="width: 1230px">
        <table class="table-responsive">
            <tr>
                <td colspan="12">
                    <label id="LblMainHeading" style="font-size: 18px;">Fabric Rate & Delivery Updation </label>
                </td>
            </tr>
            <tr>
                <td style="padding-left: 5px; padding-right: 5px;" colspan="2">
                    <label>
                        All :
                        <input type="checkbox" id="ChkAll" /></label>
                </td>
                <td style="padding-left: 5px; padding-right: 5px;">
                    <label>PO Number : </label>
                </td>
                <td>
                    <input type="text" id="TxtPONo" class="text-capitalize" />
                </td>
                <td style="padding-left: 5px; padding-right: 5px;">
                    <label>Merchant :</label>
                </td>
                <td>
                    <input type="text" id="TxtMerchant" class="text-capitalize" />
                </td>
                <td style="padding-left: 5px; padding-right: 5px;">
                    <label>Buyer :</label>
                </td>
                <td>
                    <input type="text" id="TxtBuyer" class="text-capitalize" />
                </td>
                <td style="padding-left: 5px; padding-right: 5px;">
                    <label>PI Number :</label>
                </td>
                <td>
                    <input type="text" id="TxtPINo" class="text-capitalize" />
                </td>
                <td colspan="2">
                    <input type="button" id="BtnSearch" class="btnNew" value="Search" style="height: 28px; vertical-align: top" />
                    <input type="button" id="BtnSave" class="btnNew" value="Save" style="height: 28px; vertical-align: top" />
                </td>
            </tr>
            <tr>
                <td style="padding-left: 5px; padding-right: 5px;" colspan="3">
                    <label>Vendor :</label>
                </td>
                <td>
                    <input type="text" id="TxtVendor" class="text-capitalize" />
                </td>
                <td style="padding-left: 5px; padding-right: 5px;">
                    <label>Style :</label>
                </td>
                <td>
                    <input type="text" id="TxtStyle" class="text-capitalize" />
                </td>
                <td>As On</td>
                <td style="padding-left: 5px; padding-right: 5px;">
                    <input type="text" id="txtDate" class="text-capitalize" /></td>
                <td></td>
                <td style="padding-left: 5px; padding-right: 5px;"></td>
                <td></td>
                <td colspan="2"></td>
            </tr>
            <tr>
                <td colspan="12">
                    <%-- <div style="height: 500px; overflow-y: auto;">--%>
                    <table id="TblFabricRate">
                    </table>
                    <%--</div>--%>
                    <div id="dvDetailPopup" style="display: none">
                        <table>
                            <tr>
                                <td></td>
                                <td align="right">
                                    <input type="button" id="BtnUpdate_Popup" value="Save" class="btnNew" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <table id="TblFabricRatePopup"></table>

                                </td>
                            </tr>
                        </table>

                    </div>
                </td>

            </tr>

        </table>
        <div id="DvPORemarks" style="display: none">
            <textarea id="TxtPORemarks" cols="50" rows="12" style="border: 1px solid #0DA9D0;">
            </textarea>
        </div>
        <div id="DvItemWiseRemark" style="display: none">
            <textarea id="TxtItemWise" cols="50" rows="12" style="border: 1px solid #0DA9D0;">
            </textarea>
        </div>

    </div>

</asp:Content>

