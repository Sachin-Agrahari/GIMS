<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_FabricDetails_JS" CodeBehind="FabricDetails.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Fabric_Accessory_Report</title>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <%--<link href="/JS/CommnUserControl/MultiheaderGrid1.css" rel="stylesheet" />--%>
    <link href="/JS/CommnUserControl/MultiheaderGrid2.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = "FabricDetails.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;

        var test = new FormData();
        var CLIPBOARD;
        var MainJsonData;
        $(document).ready(function () {

            $(function () {
                $(document).contextmenu({
                    delegate: ".hasmenu",
                    autoFocus: true,
                    preventContextMenuForPopup: true,
                    preventSelect: true,
                    width: 500,
                    taphold: true,
                    menu: [//, uiIcon: "ui-icon-scissors", uiIcon: "ui-icon-copy" uiIcon: "ui-icon-clipboard", 
                        { title: "Cut <kbd>Ctrl+X</kbd>", cmd: "cut" },
                        { title: "----" },
                        { title: "Copy <kbd>Ctrl+C</kbd>", cmd: "copy" },
                        { title: "----" },
                        { title: "Paste <kbd>Ctrl+V</kbd>", cmd: "paste", disabled: true },
                        { title: "----" },
                        {
                            title: "More", children: [
                                { title: "Sub 1 (callback)", action: function (event, ui) { alert("action callback sub1"); } },
                                { title: "----" },
                                { title: "Edit <kbd>[F2]</kbd>", cmd: "sub2", tooltip: "Edit the title" },
                            ]
                        }
                    ],
                    // Handle menu selection to implement a fake-clipboard
                    select: function (event, ui) {
                        var $target = ui.target;
                        switch (ui.cmd) {
                            case "copy":
                                CLIPBOARD = $target.text();
                                break;
                            case "paste":
                                CLIPBOARD = "";
                                break;
                        }
                        alert("select " + ui.cmd + " on " + $target.text());
                        // Optionally return false, to prevent closing the menu now
                    },
                    // Implement the beforeOpen callback to dynamically change the entries
                    beforeOpen: function (event, ui) {
                        var $menu = ui.menu,
                            $target = ui.target,
                            extraData = ui.extraData; // passed when menu was opened by call to open()

                        // console.log("beforeOpen", event, ui, event.originalEvent.type);

                        $(document)
                            //				.contextmenu("replaceMenu", [{title: "aaa"}, {title: "bbb"}])
                            //				.contextmenu("replaceMenu", "#options2")
                            //				.contextmenu("setEntry", "cut", {title: "Cuty", uiIcon: "ui-icon-heart", disabled: true})
                            .contextmenu("setEntry", "copy", "Copy '" + $target.text() + "'")
                            .contextmenu("setEntry", "paste", "Paste" + (CLIPBOARD ? " '" + CLIPBOARD + "'" : ""))
                            .contextmenu("enableEntry", "paste", (CLIPBOARD !== ""));

                        // Optionally return false, to prevent opening the menu now
                    }
                });

            });
            $(document).ajaxStart(function () {
                $("#wait").css("display", "block");
            });
            $(document).ajaxComplete(function () {
                $("#wait").css("display", "none");
            });
            $('#DDLItemType').change(function () {
                BindGrid();
            });
            $("#ImgPrint").on("click", function () {
                printpage('TblHTML');

            });
            $("#ImgExport").on("click", function () {
                var tab_text = $('#DVExport').html();
                // window.open('data:application/vnd.ms-excel,' + encodeURIComponent(tab_text));

                var Key_Number = $('#lblKeyNum').text();

                var dt = new Date();
                var day = dt.getDate();
                var month = dt.getMonth() + 1;
                var year = dt.getFullYear();
                var hour = dt.getHours();
                var mins = dt.getMinutes();
                //  var postfix = day + "." + month + "." + year + "_" + hour + "." + mins;
                var postfix = "FabricDetail_" + Key_Number + "";

                var a = document.createElement('a');
                var data_type = 'data:application/vnd.ms-excel';
                a.href = data_type + ', ' + encodeURIComponent(tab_text);
                a.download = postfix + '.xls';
                a.click();
                //  e.preventDefault();

            });
            $('#Btnupdate').on("click", function () {
                var Username = $('#HUsername').val();
                if (Username == "") {
                    alert('Session Expired !');
                    return;
                }

                UpdateRate(0);
            });
            $('#BtnupdateQty').on("click", function () {
                var Username = $('#HUsername').val();
                if (Username == "") {
                    alert('Session Expired !');
                    return;
                }

                UpdateRate(1);
            });
            $('#AFabric').click(function () {
                $('#HMatType').val('F');
                $('#AFabric').css("background-color", "red");
                $('#AAccessory').css("background-color", "#4E9CAF");
                $('#ABoth').css("background-color", "#4E9CAF");
                BindGrid();
            });
            $('#AAccessory').click(function () {
                $('#AFabric').css("background-color", "#4E9CAF");
                $('#AAccessory').css("background-color", "red");
                $('#ABoth').css("background-color", "#4E9CAF");
                $('#HMatType').val('A');
                BindGrid();
            });
            $('#ABoth').click(function () {
                $('#AFabric').css("background-color", "#4E9CAF");
                $('#AAccessory').css("background-color", "#4E9CAF");
                $('#ABoth').css("background-color", "red");
                $('#HMatType').val('');
                BindGrid();
            });
            $('#BtnMRCAPrint').click(function () {
                OpenMRCAReport();
            });
            $(window).resize(function () {
                BindGgridBYJSON(MainJsonData);
            });

        });

        function OnLoadCallEditMethod(MatType, Compcode, Username, Compname, UserId, UserControlID, KeyNumber,
            PrintID, ColorID, MaterialID, Type, BOQty, ImgConfirm, btn_Fabric, btn_Accessory, btn_Both, FabricationAvg,
            FinalRateUpdation, Descr, Buyer, ShippedQty, Status, OCRMSG, MRCAPrint, ActLeftOverUpdation
        ) {
            $("#BtnMRCAPrint").show();

            $('#HFinalRateUpdation').val(FinalRateUpdation);
            $('#HActLeftOverUpdation').val(ActLeftOverUpdation);
            $('#HFabricationAvg').val(FabricationAvg);
            $('#HMatType').val(MatType);
            $('#HCompcode').val(Compcode);
            $('#HUsername').val(Username);
            $('#HCompname').val(Compname);
            $('#HUserId').val(UserId);
            $('#HUserControlID').val(UserControlID);
            $('#HKeyNumber').val(KeyNumber);
            $('#HPrintID').val(PrintID);
            $('#HColorID').val(ColorID);
            $('#HMaterialID').val(MaterialID);
            $('#HType').val(Type);
            $('#HDescr').val(Descr);
            $('#HBuyer').val(Buyer);
            $('#HShippedQty').val(ShippedQty);
            $('#HStatus').val(Status);

            $('#lblKeyNum').text(KeyNumber);
            $('#LblBoQty').text(BOQty);

            BindGgridBYJSON('');

            if (OCRMSG != "") {
                $('#ImgConfirm').attr('src', '../images/Active.png');
                $('#ImgConfirm').prop('title', OCRMSG);
                $('#ImgConfirm').attr('disabled', 'disabled');
            }

            if (Type == 6) {
                $('#HMatType').val('F');
                $('#TabDetail').show();
            }
            if (ImgConfirm == 1) {
                $('#ImgConfirm').show();
            }


            if (MRCAPrint == 1) {
                $('#BtnMRCAPrint').show();
            }
            else
                $('#BtnMRCAPrint').hide();

            if (ImgConfirm == 1) {
                $('#AFabric').show();
            }
            else if (btn_Accessory == 1) {
                $('#AAccessory').show();
            }
            else if (btn_Both == 1) {
                $('#ABoth').show();
            }
            if (Username == "") {
                alert('Session Expired !');
            }
            BindGrid();
        }

        function BindGrid() {


            var MatType = $('#HMatType').val();
            var Compcode = $('#HCompcode').val();
            var Username = $('#HUsername').val();
            var Compname = $('#HCompname').val();
            var UserId = $('#HUserId').val();
            var UserControlID = $('#HUserControlID').val();
            var KeyNumber = $('#HKeyNumber').val();
            var PrintID = $('#HPrintID').val();
            var ColorId = $('#HColorID').val();
            var MatID = $('#HMaterialID').val();
            var Type = $('#HType').val();
            var ItemType = $('#DDLItemType').find('option:selected').val();
            var stage = 6;

            if (Type == "1") {
                stage = 2;
            }
            else if (Type == "2") {
                stage = 3;
            }
            else {
                stage = 6;
            }


            var JsonData = { stage: stage, KeyNumber: KeyNumber, MatType: MatType, MatID: MatID, ColorId: ColorId, PrintID: PrintID, ItemType: ItemType };
            JsonData = { stage: stage, KeyNumber: KeyNumber, MatType: MatType, MatID: MatID, ColorId: ColorId, PrintID: PrintID, ItemType: ItemType };

            $.ajax({
                type: "POST",
                url: URL + "/BindGrid",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    MainJsonData = GRdData;
                    CreateTable(GRdData);
                    BindGgridBYJSON(GRdData);
                }
            });
        }
        function BindGgridBYJSON(GRdData) {
            var WinWidth = $(window).width() - 50;
            var CaptionCtrl = '';

            var FinalRateUpdation = ($('#HFinalRateUpdation').val() == 1 ? false : true);
            var ActLeftOverUpdation = ($('#HActLeftOverUpdation').val() == "1" ? false : true);
            var FabricationAvg = ($('#HFabricationAvg').val() == 1 ? false : true);
            if (FinalRateUpdation == false) {
                $('#Btnupdate').show();
            }
            if (ActLeftOverUpdation == false) {
                $('#BtnupdateQty').show();
            }

            var MatType = $('#HMatType').val();
            var Compcode = $('#HCompcode').val();
            var Username = $('#HUsername').val();
            var Compname = $('#HCompname').val();
            var UserId = $('#HUserId').val();
            var UserControlID = $('#HUserControlID').val();
            var KeyNumber = $('#HKeyNumber').val();
            var PrintID = $('#HPrintID').val();
            var ColorId = $('#HColorID').val();
            var MatID = $('#HMaterialID').val();
            var Type = $('#HType').val();
            var ItemType = $('#DDLItemType').find('option:selected').val();
            var stage = 6;

            if (Type == "1") {
                stage = 2;
            }
            else if (Type == "2") {
                stage = 3;
            }
            else {
                stage = 6;
                //CaptionCtrl = '<a id="AFabLeftProcess"></a>&nbsp;<a id="AFabDeadProcess"></a>&nbsp;<a id="AFabIssueProcess"></a>&nbsp;';
                //CaptionCtrl += ' <a id="AFabLeftNonProcess"></a>&nbsp;<a id="AFabDeadNonProcess"></a>&nbsp;<a id="AFabIssueNonProcess"></a>&nbsp;<a id="Abtn_AccLeft"></a>&nbsp;';
                //CaptionCtrl += ' <a id="Abtn_AccDead"></a>&nbsp;<a id="Abtn_AccDead"></a>&nbsp;<a id="Abtn_AccIssue"></a>';
            }


            var JsonData = { stage: stage, KeyNumber: KeyNumber, MatType: MatType, MatID: MatID, ColorId: ColorId, PrintID: PrintID, ItemType: ItemType };
            JsonData = { stage: stage, KeyNumber: KeyNumber, MatType: MatType, MatID: MatID, ColorId: ColorId, PrintID: PrintID, ItemType: ItemType };


            $('#StyleFab_AccSummaryStatus').jqGrid('GridUnload')
            $("#StyleFab_AccSummaryStatus").jqGrid({
                // url: URL + "/BindGrid",
                // mtype: 'POST',
                //datatype: 'json',

                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: JsonData,
                colNames: ['', 'Fabric/Accessory', 'Process', 'Order <br/>Qty', 'Avg.Con.<br/>(UOM)', 'Required<br/> Qty<br/>(UOM)<br/> Lib. Qty.', 'Reqsn.<br/> Raised', 'MOQ', 'Reorder<br/> Qty'
                    , 'PO Qty', 'Qty /<br/>Stock<br/> Transfer', 'FOC/ <br/>Others', 'Net Qty/<br/>RP', 'Rate<br/> (Rs.)', 'Handling<br/> Charges/<br/>Other <br/>Taxes', 'Amt'

                    , 'Qty', '%', 'Qty/RP', 'Amt', 'Dead', 'Reusable<br/>/Used', 'Amount', 'Qty', '%', 'Amt', 'Final<br/> Rate', 'Actual<br/>Left Over', 'Remark', '', '', 'Attached<br/>Image '//Reuseable
                    , '', '', '', '', '', '', '', '', '',
                    '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''

                ],
                colModel: [
                    { name: 'Select', index: 'Select', align: 'center', width: 15, search: false, formatter: ChkSelect, hidden: true },
                    { name: 'ItemData', index: 'ItemData', align: 'Left', width: 150, formatter: ItemData },
                    { name: 'StyleNo', index: 'StyleNo', align: 'Left', width: 100, formatter: ProcessStyle },
                    { name: 'Order_Qty', index: 'Order_Qty', align: 'right', width: 50 },
                    { name: 'Consumption', index: 'Consumption', align: 'right', width: 50, formatter: ConsUOM },
                    { name: 'Req_QtyUOM', index: 'Req_QtyUOM', align: 'right', width: 50, formatter: RequiredUOM },

                    { name: 'Req_RaisedData', index: 'Req_RaisedData', align: 'right', width: 50, formatter: Req_RaisedData },
                    { name: 'moq', index: 'moq', align: 'right', width: 50 },
                    { name: 'Reorder_QtyData', index: 'Reorder_QtyData', align: 'right', width: 50, formatter: Reorder_QtyData },

                    { name: 'Po_QtyUOM', index: 'Po_QtyUOM', align: 'right', width: 50, formatter: PurQtyUOM },

                    { name: 'Grn_Fresh_QtyData', index: 'Grn_Fresh_QtyData', align: 'right', width: 50, formatter: Grn_Fresh_QtyData },
                    { name: 'HandlingChargesData', index: 'HandlingChargesData', align: 'right', width: 50, formatter: AHandlingCharges },

                    { name: 'NetQty', index: 'NetQty', align: 'right', width: 50, formatter: NetQtyRP },

                    { name: 'Rate', index: 'Rate', align: 'right', width: 50 },
                    { name: 'HandlingCharges_OtherTaxes', index: 'HandlingCharges_OtherTaxes', align: 'right', width: 50 },
                    { name: 'ActualValueAmt', index: 'ActualValueAmt', align: 'right', width: 50 },

                    { name: 'ExtraQtyvalue', index: 'ExtraQtyvalue', align: 'right', width: 50 },
                    { name: 'ExtraQtyPer', index: 'ExtraQtyPer', align: 'right', width: 50 },

                    { name: 'Issue_QtyData', index: 'Issue_QtyData', align: 'right', width: 50, formatter: Issue_QtyData },
                    { name: 'ConsumedAmount', index: 'ConsumedAmount', align: 'right', width: 50 },


                    { name: 'Dead_Stock_QtyData', index: 'Dead_Stock_QtyData', align: 'right', width: 50, formatter: Dead_Stock_Qty },
                    { name: 'Reuse_Stock_QtyData', index: 'Reuse_Stock_QtyData', align: 'right', width: 50, formatter: Reuse_Stock_QtyData },
                    { name: 'Reuse_Stock_Amount', index: 'Reuse_Stock_Amount', align: 'right', width: 50 },

                    { name: 'Qty_In_StockData', index: 'Qty_In_StockData', align: 'right', width: 50, formatter: Qty_In_StockData },
                    { name: 'Qty_In_StockPer', index: 'Qty_In_StockPer', align: 'right', width: 50 },
                    { name: 'InStockAmt', index: 'InStockAmt', align: 'right', width: 50 },
                    { name: 'FinalRate', index: 'FinalRate', align: 'center', width: 35, formatter: TxtFinalRate, hidden: FinalRateUpdation },
                    { name: 'ActLeftOver', index: 'ActLeftOver', align: 'center', width: 60, formatter: TxtActLeftOver, hidden: ActLeftOverUpdation },
                    { name: 'Mat_Remarks', index: 'Mat_Remarks', align: 'center', width: 60, formatter: TxtMat_Remarks, hidden: ActLeftOverUpdation },
                    { name: 'Reuseable', index: 'Reuseable', align: 'center', width: 35, formatter: ReuseableData, hidden: FinalRateUpdation },//, hidden: true
                    { name: 'RequiredAvg', index: 'RequiredAvg', align: 'center', width: 35, formatter: RequiredAvgData, hidden: FabricationAvg },

                    { name: 'ImageData', index: 'ImageData', align: 'center', width: 80, hidden: FinalRateUpdation, formatter: TxtImageData },

                    { name: 'Process', index: 'Process', align: 'Left', hidden: true },
                    { name: 'With_FAb', index: 'with_Fab', align: 'Left', hidden: true },
                    { name: 'ConUOM', index: 'ConUOM', align: 'Left', hidden: true },
                    { name: 'Pur_UOM', index: 'Pur_UOM', align: 'Left', hidden: true },
                    { name: 'Rec_Qty', index: 'Rec_Qty', align: 'Left', hidden: true },
                    { name: 'Grn_Stock_Qty', index: 'Grn_Stock_Qty', align: 'Left', hidden: true },
                    { name: 'grn_RP_Qty', index: 'grn_RP_Qty', align: 'Left', hidden: true },
                    { name: 'Req_Qty', index: 'Req_Qty', align: 'Left', hidden: true },
                    { name: 'Po_QtyData', index: 'Po_QtyData', align: 'Left', hidden: true },

                    { name: 'MaterialID', index: 'MaterialID', align: 'Left', hidden: true },
                    { name: 'materialtype', index: 'materialtype', align: 'Left', hidden: true },
                    { name: 'ColorID', index: 'ColorID', align: 'Left', hidden: true },
                    { name: 'PrintID', index: 'PrintID', align: 'Left', hidden: true },
                    { name: 'Size', index: 'Size', align: 'Left', hidden: true },
                    { name: 'Process', index: 'Process', align: 'Left', hidden: true },
                    { name: 'Import', index: 'Import', align: 'Left', hidden: true },
                    { name: 'AccType', index: 'AccType', align: 'Left', hidden: true },
                    { name: 'QualityID', index: 'QualityID', align: 'Left', hidden: true },
                    { name: 'Style', index: 'Style', align: 'Left', hidden: true },
                    { name: 'BuyerID', index: 'BuyerID', align: 'Left', hidden: true },
                    { name: 'ImgID', index: 'ImgID', align: 'Left', hidden: true },
                    { name: 'Key_Number', index: 'Key_Number', align: 'Left', hidden: true },
                    { name: 'Pur_UOM', index: 'Pur_UOM', align: 'Left', hidden: true },
                    { name: 'UnitID', index: 'UnitID', align: 'Left', hidden: true },
                    { name: 'Item', index: 'Item', align: 'Left', hidden: true },
                    { name: 'Req_Raised', index: 'Req_Raised', align: 'Left', hidden: true },
                    { name: 'Reorder_Qty', index: 'Reorder_Qty', align: 'Left', hidden: true },
                    { name: 'Po_Qty', index: 'Po_Qty', align: 'Left', hidden: true },
                    { name: 'Grn_Fresh_Qty', index: 'Grn_Fresh_Qty', align: 'Left', hidden: true },
                    { name: 'Issue_Qty', index: 'Issue_Qty', align: 'Left', hidden: true },
                    { name: 'Dead_Stock_Qty', index: 'Dead_Stock_Qty', align: 'Left', hidden: true },
                    { name: 'Reuse_Stock_Qty', index: 'Reuse_Stock_Qty', align: 'Left', hidden: true },
                    { name: 'Qty_In_Stock', index: 'Qty_In_Stock', align: 'Left', hidden: true },
                    { name: 'ID', index: 'ID', align: 'Left', hidden: true },
                    { name: 'HandlingCharges', index: 'HandlingCharges', align: 'Left', hidden: true },

                    { name: 'FOC_CLR', index: 'FOC_CLR', align: 'Left', hidden: true },
                    { name: 'CutAndWaste_CLR', index: 'CutAndWaste_CLR', align: 'Left', hidden: true },
                    { name: 'Debit_Mark_CLR', index: 'Debit_Mark_CLR', align: 'Left', hidden: true },
                    { name: 'ImageFileName', index: 'ImageFileName', align: 'Left', hidden: true },
                    { name: 'Reuse_Used_Qty', index: 'Reuse_Used_Qty', align: 'Left', hidden: true },

                ],
                height: '550px',
                width: WinWidth,
                rowNum: 1000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                shrinkToFit: true,
                viewrecords: true,
                gridview: true,
                footerrow: true,
                caption: CaptionCtrl,
                cmTemplate: { sortable: false },
                onSelectRow: function (ids) {

                },
                gridComplete: function () {
                    var StyleNo = $('#LblStyleNo-1').text();
                    $('#lbl_Style').text(StyleNo);

                    var $grid = $('#StyleFab_AccSummaryStatus');

                    var Order_QtySum = $grid.jqGrid('getCol', 'Order_Qty', false, 'sum');
                    var Req_QtySum = $grid.jqGrid('getCol', 'Req_Qty', false, 'sum');
                    var Lib_QtySum = $grid.jqGrid('getCol', 'Lib_Qty', false, 'sum');
                    var Req_RaisedSum = $grid.jqGrid('getCol', 'Req_Raised', false, 'sum');
                    var moqSum = $grid.jqGrid('getCol', 'moq', false, 'sum');
                    var Reorder_QtySum = $grid.jqGrid('getCol', 'Reorder_Qty', false, 'sum');
                    var Po_QtySum = $grid.jqGrid('getCol', 'Po_Qty', false, 'sum');
                    var Grn_Fresh_QtySum = $grid.jqGrid('getCol', 'Grn_Fresh_Qty', false, 'sum');
                    var HandlingChargesSum = $grid.jqGrid('getCol', 'HandlingCharges', false, 'sum');
                    var Rec_QtySum = $grid.jqGrid('getCol', 'Rec_Qty', false, 'sum');
                    var ActualValueAmtSum = $grid.jqGrid('getCol', 'ActualValueAmt', false, 'sum');
                    var ExtraQtyvalueSum = $grid.jqGrid('getCol', 'ExtraQtyvalue', false, 'sum');
                    var Issue_QtySum = $grid.jqGrid('getCol', 'Issue_Qty', false, 'sum');
                    var ConsumedAmountSum = $grid.jqGrid('getCol', 'ConsumedAmount', false, 'sum');
                    var Dead_Stock_QtySum = $grid.jqGrid('getCol', 'Dead_Stock_Qty', false, 'sum');
                    var Reuse_Stock_QtySum = $grid.jqGrid('getCol', 'Reuse_Stock_Qty', false, 'sum');
                    var Qty_In_StockSum = $grid.jqGrid('getCol', 'Qty_In_Stock', false, 'sum');
                    var InStockAmtSum = $grid.jqGrid('getCol', 'InStockAmt', false, 'sum');
                    var Reuse_Used_Qty = $grid.jqGrid('getCol', 'Reuse_Used_Qty', false, 'sum');

                    var Reuse_Stock_AmountSum = $grid.jqGrid('getCol', 'Reuse_Stock_Amount', false, 'sum');

                    var NetQty = parseFloat(Rec_QtySum) - parseFloat(HandlingChargesSum);
                    $grid.jqGrid('footerData', 'set', {
                        ItemData: '<span style="padding-left: 130px;">Total:</span>', Order_Qty: '', Req_QtyUOM: Req_QtySum,
                        Req_RaisedData: Req_RaisedSum, moq: moqSum, Reorder_Qty: Reorder_QtySum, Po_QtyUOM: Po_QtySum,
                        Grn_Fresh_QtyData: Grn_Fresh_QtySum, HandlingChargesData: HandlingChargesSum, NetQty: NetQty,
                        ActualValueAmt: ActualValueAmtSum, ExtraQtyvalue: ExtraQtyvalueSum, Issue_QtyData: Issue_QtySum,
                        ConsumedAmount: ConsumedAmountSum, Dead_Stock_QtyData: Dead_Stock_QtySum, Reuse_Stock_QtyData: Reuse_Stock_QtySum,
                        Reuse_Stock_Amount: Reuse_Stock_AmountSum, Qty_In_StockData: Qty_In_StockSum, InStockAmt: InStockAmtSum
                    });


                    $('#LblConsumption-').next("br").remove();

                    $('#LblConsumption-').text(Req_QtySum);
                    $('#LblPur_UOM-').text('');
                    $('#LblConsumption-').css("text-decoration", "none");

                    $('#LblLib_Qty-').text(Lib_QtySum);

                    $('#AnchorItem-').next("br").remove();
                    $('#AnchorItem-').text('Total:');
                    $('#AnchorItem-').css({ "text-decoration": "none" });
                    $('#AnchorItem-').css({ "padding-left": "116px;" });
                    $('#AnchorItem-').prop("onclick", null).off("click");


                    $('#AnchorPo_Qty-').next("br").remove();
                    $('#AnchorPo_Qty-').text(Po_QtySum);
                    $('#AnchorPo_Qty-').css("text-decoration", "none");
                    $('#AnchorPo_Qty-').prop("onclick", null).off("click");

                    $('#AnchorReq_Raise-').next("br").remove();
                    $('#AnchorReq_Raise-').text(Req_RaisedSum);
                    $('#AnchorReq_Raise-').css("text-decoration", "none");
                    $('#AnchorReq_Raise-').prop("onclick", null).off("click");


                    $('#AnchorGrn_Qty-').next("br").remove();
                    $('#AnchorGrn_Qty-').text(Grn_Fresh_QtySum);
                    $('#AnchorGrn_Qty-').css("text-decoration", "none");
                    $('#AnchorGrn_Qty-').prop("onclick", null).off("click");

                    $('#AHandlingCharges-').next("br").remove();
                    $('#AHandlingCharges-').text(HandlingChargesSum);
                    $('#AHandlingCharges-').css("text-decoration", "none");
                    $('#AHandlingCharges-').prop("onclick", null).off("click");

                    $('#AnchorIssue_Qty-').next("br").remove();
                    $('#AnchorIssue_Qty-').text(Issue_QtySum);
                    $('#AnchorIssue_Qty-').css("text-decoration", "none");
                    $('#AnchorIssue_Qty-').prop("onclick", null).off("click");

                    $('#AnchorDead_Stock_Qty-').next("br").remove();
                    $('#AnchorDead_Stock_Qty-').text(Dead_Stock_QtySum);
                    $('#AnchorDead_Stock_Qty-').css("text-decoration", "none");
                    $('#AnchorDead_Stock_Qty-').prop("onclick", null).off("click");

                    $('#AnchorReuse_Stock_Qty-').next("br").remove();
                    $('#AnchorReuse_Stock_Qty-').text(Reuse_Stock_QtySum);
                    $('#AnchorReuse_Stock_Qty-').css("text-decoration", "none");
                    $('#AnchorReuse_Stock_Qty-').prop("onclick", null).off("click");

                    $('#lblReuse_Used_Qty-').text(Reuse_Used_Qty);

                    $('#AnchorReuse_Stock_Amount-').next("br").remove();
                    $('#AnchorReuse_Stock_Amount-').text(Reuse_Stock_AmountSum);
                    $('#AnchorReuse_Stock_Amount-').css("text-decoration", "none");
                    $('#AnchorReuse_Stock_Amount-').prop("onclick", null).off("click");

                    $('#AnchorQty_In_Stock-').next("br").remove();
                    $('#AnchorQty_In_Stock-').text(Qty_In_StockSum);
                    $('#AnchorQty_In_Stock-').css("text-decoration", "none");
                    $('#AnchorQty_In_Stock-').prop("onclick", null).off("click");


                    $('#LblPOPur_UOM-').text('');
                    $('#LblNetQty-').next("br").remove();
                    $('#LblNetQty-').text(NetQty);
                    $('#LblNetQtyPur_UOM-').text('');

                    $('#AGrn_Stock_Qty-').text('');
                    $('#LblNetQty-').next("br").remove();

                    $('#ARpIssue-').text('');
                    $('#AnchorIssue_Qty-').next("br").remove();

                    $('#StyleFab_AccSummaryStatus a').each(function () {
                        this.title = this.text;

                    });

                    $('label').each(function () {
                        this.title = this.textContent;

                    });
                    if (stage == 6) {
                        BindCommand();
                    }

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


            $("#StyleFab_AccSummaryStatus").jqGrid("setGroupHeaders", {
                useColSpanStyle: true,
                groupHeaders: [
                    {
                        startColumnName: "Req_Raised", numberOfColumns: 3, align: 'center', titleText: 'Required Raised'
                    },
                    {
                        startColumnName: "Grn_Fresh_QtyData", numberOfColumns: 6, align: 'center', titleText: 'Received'
                    },
                    {
                        startColumnName: "ExtraQtyvalue", numberOfColumns: 2, align: 'center', titleText: 'Extra Rec Against Requisition'
                    },
                    {
                        startColumnName: "Issue_QtyData", numberOfColumns: 2, align: 'center', titleText: 'Consumed'
                    },
                    {
                        startColumnName: "Dead_Stock_QtyData", numberOfColumns: 3, align: 'center', titleText: 'Stock Transfered'
                    },
                    {
                        startColumnName: "Qty_In_StockData", numberOfColumns: 3, align: 'center', titleText: 'Left Over'
                    },

                ]
            });
        }
        function ChkSelect(cellvalue, options, rowObject) {
            return '<input type="checkbox" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
        }
        function ItemData(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorItem-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenItemPopup(this," + options.rowId + ");'>" + rowObject.Item + "</a>";
            return CtrlString;
        }
        function ProcessStyle(cellvalue, options, rowObject) {
            var CtrlString = "<label id='LblStyleNo-" + options.rowId + "'>" + rowObject.StyleNo + "</label> <br/>";
            CtrlString += "<label id='LblProcess-" + options.rowId + "'>" + rowObject.Process + "</label> <br/>";
            CtrlString += "<label id='Lblwith_Fab-" + options.rowId + "'>" + rowObject.With_FAb + "</label>";

            return CtrlString;
        }
        function ConsUOM(cellvalue, options, rowObject) {
            var CtrlString = "<label id='LblConsumption-" + options.rowId + "'>" + rowObject.Consumption + "</label> <br/>";
            CtrlString += "<label id='LblConUOM-" + options.rowId + "'>" + rowObject.ConUOM + "</label> <br/>";
            return CtrlString;
        }
        function RequiredUOM(cellvalue, options, rowObject) {
            var CtrlString = "<label id='LblConsumption-" + options.rowId + "'>" + rowObject.Req_Qty + "</label> <br/>";
            CtrlString += "<label id='LblPur_UOM-" + options.rowId + "'>" + rowObject.Pur_UOM + "</label> <br/><br/>";
            if (rowObject.Lib_Qty != "0")
                CtrlString += "<label id='LblLib_Qty-" + options.rowId + "'>" + rowObject.Lib_Qty + "</label> <br/>";
            return CtrlString;
        }
        function Req_RaisedData(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorReq_Raise-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenReq_RaisePopup(this," + options.rowId + ");'>" + rowObject.Req_Raised + "</a>";
            return CtrlString;
        }
        function Reorder_QtyData(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorReorder_Qty-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenReorder_QtyPopup(this," + options.rowId + ");'>" + CheckZero(rowObject.Reorder_Qty) + "</a>";
            return CtrlString;
        }

        function CheckZero(val) {
            //if (val == "0")
            //    return "";
            //else
            return val;
        }

        function PurQtyUOM(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorPo_Qty-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenPo_QtyPopup(this," + options.rowId + ");'>" + CheckZero(rowObject.Po_Qty) + "</a><br/>";

            //  var CtrlString = "<label id='LblPo_Qty-" + options.rowId + "'>" + rowObject.Po_Qty + "</label> <br/>";
            CtrlString += "<label id='LblPOPur_UOM-" + options.rowId + "'>" + rowObject.Pur_UOM + "</label> <br/>";
            return CtrlString;
        }
        function Grn_Fresh_QtyData(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorGrn_Qty-" + options.rowId + "' href='javascript:void(0);' ";
            CtrlString += " onclick='OpenGrn_Fresh_QtyPopup(this," + options.rowId + ");'>" + rowObject.Grn_Fresh_Qty + "</a> <br/> <br/>";
            CtrlString += "<a id='AGrn_Stock_Qty-" + options.rowId + "' href='javascript:void(0);' ";
            CtrlString += " onclick='OpenGrn_Fresh_QtyPopup(this," + options.rowId + ");'>" + rowObject.GRN_Stock_QTY + "</a>";
            return CtrlString;
        }
        function AHandlingCharges(cellvalue, options, rowObject) {
            var CLRDet = "";
            if (rowObject.FOC_CLR == "N" || rowObject.CutAndWaste_CLR == "N" || rowObject.Debit_Mark_CLR == "N") {
                CLRDet = "red";
            }
            else if (rowObject.FOC_CLR == "Y" || rowObject.CutAndWaste_CLR == "Y" || rowObject.Debit_Mark_CLR == "Y") {
                CLRDet = "green";
            }

            var CtrlString = "<a id='AHandlingCharges-" + options.rowId + "' href='javascript:void(0);' style='color:" + CLRDet + "' ";
            CtrlString += " onmouseover='FOCHover(this," + options.rowId + ")'  >" + CheckZero(rowObject.HandlingCharges) + "</a>";
            return CtrlString;
        }
        function NetQtyRP(cellvalue, options, rowObject) {
            var grn_RP_Qty = rowObject.grn_RP_Qty;
            if (rowObject.grn_RP_Qty == null) {
                grn_RP_Qty = "0";
            }
            var NetQty = parseFloat(rowObject.Rec_Qty) - parseFloat(rowObject.HandlingCharges);

            var CtrlString = "<label id='LblNetQty-" + options.rowId + "'>" + NetQty + "</label> <br/><br/>";
            CtrlString += "<label id='LblNetQtyPur_UOM-" + options.rowId + "'>" + grn_RP_Qty + "</label> <br/>";
            return CtrlString;
        }
        function Issue_QtyData(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorIssue_Qty-" + options.rowId + "' href='javascript:void(0);'";
            CtrlString += " onclick='OpenIssue_QtyPopup(this," + options.rowId + ");'>" + rowObject.Issue_Qty + "</a><br/><br/>";

            CtrlString += "<a id='ARpIssue-" + options.rowId + "' href='javascript:void(0);'";
            CtrlString += " onclick='OpenIssue_QtyPopup(this," + options.rowId + ");'>" + rowObject.Iss_RP_Qty + "</a>";

            return CtrlString;
        }
        function Dead_Stock_Qty(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorDead_Stock_Qty-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenDead_Stock_QtyPopup(this," + options.rowId + ");'>" + CheckZero(rowObject.Dead_Stock_Qty) + "</a>";

            return CtrlString;
        }
        function Reuse_Stock_QtyData(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorReuse_Stock_Qty-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenDead_Stock_QtyPopup(this," + options.rowId + ");'>" + (rowObject.Reuse_Stock_Qty)
                + "</a><br/><br/><label id='lblReuse_Used_Qty-" + options.rowId + "' >" +  (rowObject.Reuse_Used_Qty) + "</label>";

            //CtrlString += "<br/><br/><a id='ARpIssue-" + options.rowId + "' href='javascript:void(0);'";
            //CtrlString += " >" + (rowObject.New_Reuse_Stock_Qty != null ?  rowObject.New_Reuse_Stock_Qty : "0") + "</a>";

            return CtrlString;
        }
        function Qty_In_StockData(cellvalue, options, rowObject) {
            var CtrlString = "<a id='AnchorQty_In_Stock-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenLeftOverPopup(this," + options.rowId + ");'>" + CheckZero(rowObject.Qty_In_Stock) + "</a>";

            return CtrlString;
        }
        function TxtFinalRate(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<input type='text' id='TxtFinalRate-" + options.rowId + "' value='" + CheckZero(rowObject.FinalRate) + "' maxlength=5 ";
            CtrlString += " class='textRate' onkeyup='FinalRateChange(" + options.rowId + ");' onkeypress='return restrictInput(this, event,  integerOnly,3);' />";

            return CtrlString;
        }
        function TxtActLeftOver(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<input type='text' id='TxtActLeftOver-" + options.rowId + "' value='" + CheckZero(rowObject.ActLeftOver) + "'  oninput='ActualLeftOverChange(" + options.rowId + ");' ";
            CtrlString += " class='textRate' onkeyup='FinalRateChange(" + options.rowId + ");' onkeypress='return restrictInput(this, event,  integerOnly,3);' />";
            CtrlString += "<label id='lblLeftOverdifference' ></label>";
            return CtrlString;
        }

        function ActualLeftOverChange(rowId) {
            var Qty_In_Stock = $("#AnchorQty_In_Stock-" + rowId).text();
            var ActLeftOver = $("#TxtActLeftOver-" + rowId).val();

            if (Number(Qty_In_Stock) < Number(ActLeftOver)) {
                alert("Actual Left Over Can't Exceed Left Over Quantity");
            }
            $("#lblLeftOverdifference-" + options.rowId).text(ActLeftOver-Qty_In_Stock);
        }

        function TxtMat_Remarks(cellvalue, options, rowObject) {
            var CtrlString = "";
            CtrlString += "<textarea type='text' id='TxtMat_Remarks-" + options.rowId + "' maxlength='200' style='text-align: left;' ";
            CtrlString += " class='textRate textArea_M' onkeyup='FinalRateChange(" + options.rowId + ");' >" + rowObject.Mat_Remarks + "</textarea>";

            return CtrlString;
        }
        function ReuseableData(cellvalue, options, rowObject) {
            var CtrlString = "";
            var RateValue = rowObject.FinalRate;
            if (rowObject.FinalRate == "0") {
                RateValue = rowObject.Rate;
            }

            //  CtrlString += "<label id='LblReusable-" + options.rowId + "'>" + RateValue + "</label>";
            CtrlString += "<img  id='imgReusable-" + options.rowId + "' ";
            CtrlString += " src='../images/AddImange.jpg' style='height:20px;width:20px;vertical-align:middle' onclick='OpenReusablePopup(this," + options.rowId + ");' />";

            return CtrlString;
        }
        function RequiredAvgData(cellvalue, options, rowObject) {
            var CtrlString = "";

            var RequiredAvg = (rowObject.RequiredAvg).trim().toUpperCase();
            if (RequiredAvg == "Y") {
                CtrlString += "<a id='AnchorRequiredAvg-" + options.rowId + "' href='javascript:void(0);'  onclick='OpenRequiredAvgPopup(this," + options.rowId + ");'>Sewing <br/>Avg.</a>";
            }
            else {
                CtrlString = "";
            }

            return CtrlString;
        }
        function TxtImageData(cellvalue, options, rowObject) {
            //  CheckUpdate(cellvalue, options, rowObject)

            var CtrlString = "";
            if (rowObject.ImageFileName == 0 || rowObject.ImageFileName == "") {
                CtrlString = "<input type='file' id='TxtfileUpload-" + options.rowId + "' onchange='UploadChange(this," + options.rowId + ");' />";
            }
            else {
                CtrlString = "<a hreaf='javascript:void(0);' onclick='ViewImage(" + options.rowId + ");'>View</a>"
            }

            return CtrlString;
        }
        function RefreshData() {
            var KeyNumber = $('#HKeyNumber').val();

            $.ajax(
                {
                    type: "GET",
                    url: URL + "/RefreshData",

                    contentType: "application/json; charset=utf-8",
                    data: { KeyNumber: JSON.stringify(KeyNumber), },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var ret = parseInt(response.d);
                        if (ret > 0) {
                            alert('Data Refresh Successfully !');
                            BindGrid();
                        }
                        else {
                            alert('Something Wrong  ! Please try again');
                        }
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

        }
        function CONFIRMOCR() {
            var KeyNumber = $('#HKeyNumber').val();
            var Username = $('#HUsername').val();
            var UserId = $('#HUserId').val();
            var MatType = $('#HMatType').val();
            $.ajax(
                {
                    type: "GET",
                    url: URL + "/Confirm_OCR",

                    contentType: "application/json; charset=utf-8",
                    data: { KeyNumber: JSON.stringify(KeyNumber), Username: JSON.stringify(Username), UserId: JSON.stringify(UserId), MatType: JSON.stringify(MatType), },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var ret = parseInt(response.d);
                        if (ret > 0) {
                            alert('Data Refresh Successfully !');

                            var url = "";
                            if (UserId == "1019" || UserId == "1025") {
                                url = "../ExportOrder/UpDation/ShippedRemarksUpdation/Default.aspx?KeyNo=" + KeyNumber + "&PopupEnable=1";
                            }
                            else {
                                url = "../ExportOrder/UpDation/ShippedRemarksUpdation/UserRemarks.aspx?KeyNo=" + KeyNumber + "&PopupEnable=1";
                            }

                            window.open(url, 'popup_OCRData', 'width=1200,height=800,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

                        }
                        else {
                            alert('Something Wrong  ! Please try again');
                        }
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

        }
        function CreateTable(GRdData) {
            $('#TblHTML').html('');
            var trHTML = '';
            trHTML += '<tr><th rowspan="2">Fabric/Accessory</th><th rowspan="2">Process</th><th rowspan="2">Order Qty</th><th rowspan="2">Avg.Con.(UOM)</th>';
            trHTML += ' <th rowspan="2">Required Qty (UOM)</th><th rowspan="2">Reqsn. Raised</th>';
            trHTML += '<th rowspan="2">MOQ</th><th rowspan="2">Reorder Qty</th><th rowspan="2">PO Qty</th><th colspan="6">Received</th>';
            trHTML += ' <th colspan="2">Extra Rec Against Required</th>';
            trHTML += ' <th colspan="2">Consumed</th>';
            trHTML += ' <th colspan="2">Stock Transfered</th>';
            trHTML += ' <th colspan="3">Left Over</th>';
            trHTML += '</tr>';

            trHTML += '<tr><th>Qty <br/>/Stock <br/>Transfer</th><th>FOC/ Others</th><th>Net Qty/RP</th><th>Rate (Rs.)</th><th>Handling <br/> Charges <br/> /OtherTaxes</th><th>Amt</th>';
            trHTML += '<th>Qty</th><th>%</th><th>Qty/RP</th><th>%</th><th>Dead</th><th>Reusable</th><th>Qty</th><th>%</th><th>Amt</th>';

            trHTML += '</tr>';

            var TotalReq_Qty = 0;
            var TotalReq_Raised = 0;
            var Totalmoq = 0;
            var TotalReorder_Qty = 0;
            var TotalPo_Qty = 0;
            var TotalGrn_Fresh_Qty = 0;
            var TotalNetQty = 0;
            var TotalActualValueAmt = 0;
            var TotalExtraQtyvalue = 0;
            var TotalIssue_Qty = 0;
            var TotalConsumedAmount = 0;
            var TotalDead_Stock_Qty = 0;
            var TotalReuse_Stock_Qty = 0;
            var TotalQty_In_Stock = 0;
            var TotalInStockAmt = 0;

            $.each(GRdData, function (i, item) {
                var NetQty = parseFloat(item.Rec_Qty) - parseFloat(item.HandlingCharges);

                trHTML += '<tr><td>' + item.Item + '</td><td>' + item.StyleNo + '<br/>' + item.Process + '</td><td style="text-align:right">' + item.Order_Qty + '</td>';
                trHTML += '<td style="text-align:right">' + item.Consumption + '<br/>' + item.ConUOM + ' </td>';
                trHTML += '<td style="text-align:right">' + item.Req_Qty + '<br/>' + item.Pur_UOM + ' </td><td style="text-align:right">' + item.Req_Raised + '</td>';
                trHTML += '<td style="text-align:right">' + item.moq + '</td><td style="text-align:right">' + item.Reorder_Qty + '</td>';
                trHTML += '<td style="text-align:right">' + item.Po_Qty + '<br/>' + item.Pur_UOM + ' </td><td style="text-align:right">' + item.Grn_Fresh_Qty + '</td>';
                trHTML += '<td style="text-align:right">' + item.HandlingCharges + '</td><td style="text-align:right">' + NetQty + '</td>';
                trHTML += '<td style="text-align:right">' + item.Rate + '</td><td style="text-align:right">' + item.HandlingCharges_OtherTaxes + '</td>';
                trHTML += '<td style="text-align:right">' + item.ActualValueAmt + '</td>';
                trHTML += '<td style="text-align:right">' + item.ExtraQtyvalue + '</td><td style="text-align:right">' + item.ExtraQtyPer + '</td>';
                trHTML += '<td style="text-align:right">' + item.Issue_Qty + '</td><td style="text-align:right">' + item.ConsumedAmount + '</td>';
                trHTML += '<td style="text-align:right">' + item.Dead_Stock_Qty + '</td><td style="text-align:right">' + item.Reuse_Stock_Qty + '<br/> ' + (item.New_Reuse_Stock_Qty != null ? item.New_Reuse_Stock_Qty : "0") + ' </td>';
                trHTML += '<td style="text-align:right">' + item.Qty_In_Stock + '</td><td style="text-align:right">' + item.Qty_In_StockPer + '</td>';
                trHTML += '<td style="text-align:right">' + item.InStockAmt + '</td>';
                trHTML += '</tr>';

                TotalReq_Qty += parseFloat(item.Req_Qty == "" ? "0" : item.Req_Qty);
                TotalReq_Raised += parseFloat(item.Req_Raised == "" ? "0" : item.Req_Raised);
                Totalmoq += parseFloat(item.moq == "" ? "0" : item.moq);
                TotalReorder_Qty += parseFloat(item.Reorder_Qty == "" ? "0" : item.Reorder_Qty);
                TotalPo_Qty += parseFloat(item.Po_Qty == "" ? "0" : item.Po_Qty);
                TotalGrn_Fresh_Qty += parseFloat(item.Grn_Fresh_Qty == "" ? "0" : item.Grn_Fresh_Qty);
                TotalNetQty += parseFloat(NetQty == "" ? "0" : NetQty);
                TotalActualValueAmt += parseFloat(item.ActualValueAmt == "" ? "0" : item.ActualValueAmt);
                TotalExtraQtyvalue += parseFloat(item.ExtraQtyvalue == "" ? "0" : item.ExtraQtyvalue);
                TotalIssue_Qty += parseFloat(item.Issue_Qty == "" ? "0" : item.Issue_Qty);
                TotalConsumedAmount += parseFloat(item.ConsumedAmount == "" ? "0" : item.ConsumedAmount);
                TotalDead_Stock_Qty += parseFloat(item.Dead_Stock_Qty == "" ? "0" : item.Dead_Stock_Qty);
                TotalReuse_Stock_Qty += parseFloat(item.Reuse_Stock_Qty == "" ? "0" : item.Reuse_Stock_Qty);
                TotalQty_In_Stock += parseFloat(item.Qty_In_Stock == "" ? "0" : item.Qty_In_Stock);

                TotalInStockAmt += parseFloat(item.InStockAmt == "" ? "0" : item.InStockAmt);
            });

            trHTML += '<tr><td><label>Total:</label></td><td></td><td style="text-align:right"></td>';
            trHTML += '<td style="text-align:right"> </td>';
            trHTML += '<td style="text-align:right">' + TotalReq_Qty + ' </td><td style="text-align:right">' + TotalReq_Raised + '</td>';
            trHTML += '<td style="text-align:right">' + Totalmoq + '</td><td style="text-align:right">' + TotalReorder_Qty + '</td>';
            trHTML += '<td style="text-align:right">' + TotalPo_Qty + ' </td><td style="text-align:right">' + TotalGrn_Fresh_Qty + '</td>';
            trHTML += '<td style="text-align:right"></td><td style="text-align:right">' + TotalNetQty + '</td>';
            trHTML += '<td style="text-align:right"></td><td style="text-align:right"></td>';
            trHTML += '<td style="text-align:right">' + TotalActualValueAmt + '</td>';
            trHTML += '<td style="text-align:right">' + TotalExtraQtyvalue + '</td><td style="text-align:right"> </td>';
            trHTML += '<td style="text-align:right">' + TotalIssue_Qty + '</td><td style="text-align:right">' + TotalConsumedAmount + '</td>';
            trHTML += '<td style="text-align:right">' + TotalDead_Stock_Qty + '</td><td style="text-align:right">' + TotalReuse_Stock_Qty + ' </td>';
            trHTML += '<td style="text-align:right">' + TotalQty_In_Stock + '</td><td style="text-align:right"></td>';
            trHTML += '<td style="text-align:right">' + TotalInStockAmt + '</td>';
            trHTML += '</tr>';

            $('#TblHTML').append(trHTML);
        }
        function UpdateRate(UpdateType) {
            var jsonData = GetgridData();
            if (jsonData.length == 0) {
                alert('No Record To update !');
                return;
            }

            $.ajax({
                type: "POST",
                url: URL + "/UpdateFabRate",
                data: "{ CGriddata:" + JSON.stringify(jsonData) + ",UpdateType:" + JSON.stringify(UpdateType) + "}",
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var Ret = parseInt(response.d);
                    if (Ret > 0) {
                        alert('Rate Updated Successfully !');
                        BindGrid();

                    }
                    else {
                        alert('Something Wrong ! Please Try again..');
                    }
                }
            });
        }
        function GetgridData() {
            var GridJdata = new Array();
            var idDetails = jQuery("#StyleFab_AccSummaryStatus").getDataIDs();

            if (idDetails.length > 0) {

                var Countarr = 0;
                for (var j = 0; j < idDetails.length; j++) {

                    var CurrRow = idDetails[j];

                    var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
                    var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
                    var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
                    var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
                    var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
                    var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
                    var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
                    var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
                    var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
                    var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
                    var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
                    var ID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ID');
                    var FinalRate = ($('#TxtFinalRate-' + CurrRow).val().trim() == '' ? '0' : $('#TxtFinalRate-' + CurrRow).val());
                    var ActLeftOver = ($('#TxtActLeftOver-' + CurrRow).val().trim() == '' ? '0' : $('#TxtActLeftOver-' + CurrRow).val());
                    var Mat_Remarks = ($('#TxtMat_Remarks-' + CurrRow).val().trim() == '' ? '' : $('#TxtMat_Remarks-' + CurrRow).val());

                    if ($('#ChkSelect-' + CurrRow).prop('checked')) {

                        GridJdata[Countarr] = {
                            "MaterialID": MaterialID
                            , "MaterialType": MaterialType
                            , "PrintID": PrintID
                            , "ColorID": ColorID
                            , "Size": Size
                            , "AccType": AccType
                            , "QualityID": QualityID
                            , "Style": Style
                            , "BuyerID": BuyerID
                            , "FinalRate": FinalRate
                            , "Process": Process
                            , "Key_Number": Key_Number
                            , "ID": ID
                            , "ActLeftOver": ActLeftOver
                            , "Mat_Remarks": Mat_Remarks
                        }
                        Countarr += 1;
                    }

                }
            }

            return GridJdata;
        }
        function UploadChange(Ctrl, RowNo) {

            var fileUpload = $(Ctrl).get(0);
            var files = fileUpload.files;
            var FileName = '';

            if (files.length == 0) {
                alert('Please Select File to upload...');
                return "";
            }

            var FileName = "F1-";
            var OldFileName = files[0].name;
            var fileExt = "";

            if (files[0].name != "") {
                test.append(OldFileName, files[0], OldFileName);
                fileExt = OldFileName.substr(OldFileName.lastIndexOf('.') + 1);
                FileName = FileName + "." + fileExt;
            }
            else {
                FileName = "";
            }

            if (fileExt.toUpperCase() != "JPG" && fileExt.toUpperCase() != "JPEG" && fileExt.toUpperCase() != "PNG" && fileExt.toUpperCase() != "BMP") {
                alert('Please check File, Only (JPG/JPEG/PNG/BMP) allowed !');
                return;
            }

            if (FileName == "") {
                alert('Please Select File to upload...');
                return "";
            }
            UploadFiles(RowNo);

        }
        function UploadFiles(CurrRow) {

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var ID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ID');


            var Query = "MaterialID=" + MaterialID + "&MaterialType=" + MaterialType + "&PrintID=" + PrintID + "&ColorID=" + ColorID;
            Query += "&Size=" + Size + "&AccType=" + AccType + "&QualityID=" + QualityID + "&Style=" + Style + "&BuyerID=" + BuyerID;
            Query += "&Key_Number=" + Key_Number + "&Process=" + Process + "&ID=" + ID;


            $.ajax({
                url: "UploadMaterialDocHandler.ashx?" + Query,
                type: "POST",
                contentType: false,
                processData: false,
                data: test,
                success: function (result) {
                    alert(result);
                    BindGrid();
                    //if (result > 0) {

                    //}
                    //else {
                    //    alert('Some error occur to file attachment please try again !');
                    //    return;
                    //}
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
        }
        function ViewImage(CurrRow) {
             var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImageFileName');
            if (ImgID == "") {
                ImgID = "0";
            }
            //  var url = "MaterialImage.aspx?ImgID=" + ImgID + "";
            var url = "/UploadDocument/Uploadfile/" + Key_Number + "/" + ImgID;
            window.open(url, 'popup_IMAGEData', 'width=400,height=400,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1')

        }
        function OpenItemPopup(Ctrl, CurrRow) {
            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");
            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var LoginName = $('#HUsername').val();


            var url = "../Production/Report/MatCompleteDet/MatCompleteDetail.aspx?Style=&Key_Number=&Fab_ID=" + MaterialID + "&PrintID=" + PrintID + "";
            url += "&ColorID=" + ColorID + "&QualityID=" + QualityID + "&MType=" + MaterialType + "&Size=" + Size + "&AccType= " + AccType + "";
            url += "&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "";

            window.open(url, 'popup_MaterialCompleteDetail1', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenReq_RaisePopup(Ctrl, CurrRow) {
            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();

            var url = "Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Key_Number + "&MatId=" + MaterialID + "";
            url += "&Colorid=" + ColorID + "&Print=" + PrintID + "&Size=" + Size + "&AccType=" + AccType + "&Type=" + MaterialType + "";
            url += "&Quality=" + QualityID + "&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "&Reorder=0";

            window.open(url, 'popup_MaterialCompleteDetail2', 'width=1050,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenReorder_QtyPopup(Ctrl, CurrRow) {
            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");


            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();

            var url = "Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Key_Number + "&MatId=" + MaterialID + "";
            url += "&Colorid=" + ColorID + "&Print=" + PrintID + "&Size=" + Size + "&AccType=" + AccType + "&Type=" + MaterialType + "";
            url += "&Quality=" + QualityID + "&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "&Reorder=1";

            window.open(url, 'popup_MaterialCompleteDetail3', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenPo_QtyPopup(Ctrl, CurrRow) {
            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");


            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();

            var url = "POStatusPopUp.aspx?KeyNumber=" + Key_Number + "&MatId=" + MaterialID + "";
            url += "&Colorid=" + ColorID + "&Print=" + PrintID + "&Size=" + Size + "&AccType=" + AccType + "&Type=" + MaterialType + "";
            url += "&Quality=" + QualityID + "&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "";

            window.open(url, 'popup_MaterialCompleteDetail4', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenGrn_Fresh_QtyPopup(Ctrl, CurrRow) {
            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();

            var url = "ProcessFabricLaser.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&Fab_ID=" + MaterialID + "&PrintID=" + PrintID + "&ColorID=" + ColorID + "&QualityID=" + QualityID + "&MType=" + MaterialType + "&Size=" + Size + "&AccType=" + AccType + "&Filter=GRN&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "";
            window.open(url, 'popup_MaterialCompleteDetail5', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenIssue_QtyPopup(Ctrl, CurrRow) {

            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();

            var url = "ProcessFabricLaser.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&Fab_ID=" + MaterialID + "&PrintID=" + PrintID + "&ColorID=" + ColorID + "&QualityID=" + QualityID + "&MType=" + MaterialType + "&Size=" + Size + "&AccType=" + AccType + "&Filter=Issue&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "";
            window.open(url, 'popup_MaterialCompleteDetail6', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenDead_Stock_QtyPopup(Ctrl, CurrRow) {

            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();

            var url = "ProcessFabricLaser.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&Fab_ID=" + MaterialID + "&PrintID=" + PrintID + "&ColorID=" + ColorID + "&QualityID=" + QualityID + "&MType=" + MaterialType + "&Size=" + Size + "&AccType=" + AccType + "&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "&TransferStock=1";
            window.open(url, 'popup_MaterialCompleteDetail8', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function OpenLeftOverPopup(Ctrl, CurrRow) {
            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();


            var url = "ProcessFabricLaser.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&Fab_ID=" + MaterialID + "&PrintID=" + PrintID + "&ColorID=" + ColorID + "&QualityID=" + QualityID + "&MType=" + MaterialType + "&Size=" + Size + "&AccType=" + AccType + "&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "";
            window.open(url, 'popup_MaterialCompleteDetail9', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');

        }
        function FinalRateChange(CurrRow) {

            $('#ChkSelect-' + CurrRow).prop('checked', true);
        }
        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            // if (character == '.')
            //  return false;

            // if user pressed esc... remove focus from field...
            if (code == 27) { this.blur(); return false; }

            //var count = (myfield.value.toString().match(/./g) || []).length;
            //if (count > 1 && character == '.')
            //    return false;

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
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
        function printpage(dvData) {
            var HeaderName = "";

            HeaderName = "Fabric_Accessory_Report";
            var panel = document.getElementById(dvData);
            var printWindow = window.open('', HeaderName, "left=100,top=50,width=0,height=0");
            printWindow.document.write('<html moznomarginboxes="" mozdisallowselectionprint=""><body>');
            printWindow.document.write("<style type='text/css'> @page    {   size : landscape;      margin: 2mm;  };  ");
            printWindow.document.write(" @media print{ .headerColor { background-color: #c0c0c0 !important;   -webkit-print-color-adjust: exact; }  } ");
            printWindow.document.write(" </style> <body style='-webkit-print-color-adjust: exact !important;'>");
            printWindow.document.write('  <br /><br />  <br /><br />' + panel.outerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();


            setTimeout(function () {
                printWindow.print();
            }, 500);
            setTimeout(function () {
                printWindow.close();
            }, 500);
            return false;

        }
        function OpenReusablePopup(Ctrl, CurrRow) {
            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var DataID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ID');
            var FinalRate = $('#TxtFinalRate-' + CurrRow).val();
            var Rate = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Rate');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();

            var RateValue = FinalRate;
            if (FinalRate == "0") {
                RateValue = Rate;
            }

            var url = "../ExportOrder/Report/LeftOverMarking/DefaultPopup.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&MatId=" + MaterialID + "&Print=" + PrintID + "&ColorID=" + ColorID + "&Quality=" + QualityID + "&Type=" + MaterialType + "&Size=" + Size + "&AccType=" + AccType + "&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "&DataID=" + DataID + "&rate=" + RateValue + "";

            window.open(url, 'popup_MaterialCompleteDetail', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }
        function OpenRequiredAvgPopup(Ctrl, CurrRow) {
            $("#StyleFab_AccSummaryStatus").find("td").removeClass('CelHighLight');
            $(Ctrl).parents('td').addClass("CelHighLight");

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var DataID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ID');
            var FinalRate = $('#TxtFinalRate-' + CurrRow).val();
            var Rate = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Rate');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();

            var RateValue = FinalRate;
            if (FinalRate == "0") {
                RateValue = Rate;
            }

            var url = "/ExportOrder/UpDation/Avg_Updation/AvgUpdation.aspx?Style=" + Style + "&KeyNo=" + Key_Number + "&Accessory=" + MaterialID + "&Print=" + PrintID + "&Colour=" + ColorID + "&Quality=" + QualityID + "&Type=" + MaterialType + "&SizeID=" + Size + "&AccType=" + AccType + "&Filter=&Process=" + Process + "&Import=" + Import + "&P_Unit=" + UnitID + "&DataID=" + DataID + "&rate=" + RateValue + "";

            var $dialog = $('<div></div>')
                .html('<iframe style="border: 0px; " src="' + url + '" width="100%" height="100%"></iframe>')
                .dialog({
                    autoOpen: true,
                    modal: true,
                    //show: 'blind',
                    //hide: 'blind',
                    height: 530,
                    width: 500,
                    title: "Sewing Avg."
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


            //  window.open(url, 'popup_MaterialCompleteDetail', 'width=500,height=500,right=50,top=20,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }
        function BindCommand() {
            var Key_Number = "";

            KeyNumber = $('#HKeyNumber').val();
            var MatType = $('#HMatType').val();
            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindCommandData",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        Key_Number: JSON.stringify(Key_Number), MatType: JSON.stringify(MatType)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var sou = response.d;
                        $.each(response.d, function () {

                            if (this.ItemType.toUpperCase() == "FAB" && this.Process.toUpperCase() == "PROCESS" && this.Type.toUpperCase() == "LEFTOVER") {
                                $('#AFabLeftProcess').text("Fabric (L,P) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "FAB" && this.Process.toUpperCase() == "PROCESS" && this.Type.toUpperCase() == "DEADSTOCK") {
                                $('#AFabDeadProcess').text("Fabric (D,P) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "FAB" && this.Process.toUpperCase() == "PROCESS" && this.Type.toUpperCase() == "PARTY") {
                                $('#AFabDeadProcess').text("Fabric (I,P) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "FAB" && this.Process.toUpperCase() != "PROCESS" && this.Type.toUpperCase() == "LEFTOVER") {
                                $('#AFabLeftNonProcess').text("Fabric (L,NP) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "FAB" && this.Process.toUpperCase() != "PROCESS" && this.Type.toUpperCase() == "LEFTOVER") {
                                $('#AFabLeftNonProcess').text("Fabric (L,NP) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "FAB" && this.Process.toUpperCase() != "PROCESS" && this.Type.toUpperCase() == "DEADSTOCK") {
                                $('#AFabDeadNonProcess').text("Fabric (D,NP) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "FAB" && this.Process.toUpperCase() != "PROCESS" && this.Type.toUpperCase() == "PARTY") {
                                $('#AFabIssueNonProcess').text("Fabric (I,NP) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "ACC" && this.Type.toUpperCase() == "LEFTOVER") {
                                $('#Abtn_AccLeft').text("Accessory (L) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "ACC" && this.Type.toUpperCase() == "DEADSTOCK") {
                                $('#Abtn_AccDead').text("Accessory (D) : " + this.ChallanNo);
                            }
                            else if (this.ItemType.toUpperCase() == "ACC" && this.Type.toUpperCase() == "PARTY") {
                                $('#Abtn_AccIssue').text("Accessory (I) : " + this.ChallanNo);
                            }
                        });

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

        }
        function OpenMRCAReport(CurrRow) {
            var Key_Number = $('#HKeyNumber').val();
            var StyleNo = $('#lbl_Style').text();
            var Compcode = $('#HCompcode').val();
            var Descr = $('#HDescr').val();
            var Buyer = $('#HBuyer').val();
            var BoQty = $('#LblBoQty').text();
            var ShippedQty = $('#HShippedQty').val();
            var Status = $('#HStatus').val();
            var MatType = $('#HMatType').val();

            var url = "/Reports/PrintReport.aspx?Key_Number=" + Key_Number + "&StyleNo=" + StyleNo + "&Compcode=" + Compcode + "&ReportName=MRCA";
            url += "&Descr=" + Descr + "&Buyer=" + encodeURIComponent(Buyer) + "&ShippedQty=" + ShippedQty + "&BoQty=" + BoQty + "&Status=" + Status + "&MatType=" + MatType;

            window.open(url, 'popup_Crystal', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }
        function FOCHover(Ctrl, CurrRow) {
            //  $(Ctrl).css('color', 'red');
            BindFOCDetails(CurrRow);

            ROwHighLighted(CurrRow);
            var Pos = $(Ctrl).position();

            var X = Pos.left;
            var Y = Pos.top;

            var top = $('html').offset().top;
            Y = Y + (top);

            if ($("#DvFOCDetail").hasClass('ui-dialog-content')) {
                $('#DvFOCDetail').dialog('destroy');
            }

            $('#DvFOCDetail').data('CurrRow', CurrRow);

            $('#DvFOCDetail').dialog({
                autoOpen: true,
                modal: false,
                hide: 'fold',
                show: { effect: 'bounce', duration: 350, times: 2 },
                height: 100,
                width: 100,
                position: [X + 50, Y + 100],

            });//.prev(".ui-dialog-titlebar").css("display", "none");
        }
        function ROwHighLighted(RowId) {
            //$('.ui-state-highlight').css('background', 'none');
            //$('.ui-widget-content ').css('background', 'white');
            //$('.jqgrow ui-row-ltr').css('background', 'none');

            $("#StyleFab_AccSummaryStatus").find("tr").removeClass('ui-state-highlight');
            $('#StyleFab_AccSummaryStatus').find('#' + RowId).addClass('ui-state-highlight');
        }
        function BindFOCDetails(CurrRow) {
            var Key_Number = "";

            Key_Number = $('#HKeyNumber').val();

            var MatType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var MatId = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var PrintId = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColourId = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var QualitId = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            if (MatId.toString().toUpperCase() == 'FALSE')
                return;


            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindFOCDetails",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        Key_Number: JSON.stringify(Key_Number), MatType: JSON.stringify(MatType),
                        MatId: JSON.stringify(MatId), PrintId: JSON.stringify(PrintId), ColourId: JSON.stringify(ColourId),
                        QualitId: JSON.stringify(QualitId), Process: JSON.stringify(Process)
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var sou = response.d;
                        $.each(response.d, function () {

                            $('#ADebitQty').text(this.Debit_Qty);
                            $('#AFOC').text(this.FOC);
                            $('#ACutWaste').text(this.CutAndWaste);

                            if (this.Debit_Mark_CLR == "Y") {
                                $('#ADebitQty').css('color', 'Green');
                            }
                            else if (this.Debit_Mark_CLR == "N") {
                                $('#ADebitQty').css('color', 'red');
                            }

                            if (this.FOC_CLR == "Y") {
                                $('#AFOC').css('color', 'Green');
                            }
                            else if (this.FOC_CLR == "N") {
                                $('#AFOC').css('color', 'red');
                            }

                            if (this.CutAndWaste_CLR == "Y") {
                                $('#ACutWaste').css('color', 'Green');
                            }
                            else if (this.CutAndWaste_CLR == "N") {
                                $('#ACutWaste').css('color', 'red');
                            }
                        });

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

        }
        function OpenDebitQty() {
            OpenPopup('DEBIT');

        }
        function OpenFOCQty() {
            OpenPopup('FOC');
        }
        function OpenCutWasteQty() {
            OpenPopup('CUT');
        }
        function OpenPopup(EntryType) {
            var CurrRow = $('#DvFOCDetail').data('CurrRow');

            var MaterialID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'MaterialID');
            var MaterialType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'materialtype');
            var PrintID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'PrintID');
            var ColorID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ColorID');
            var Size = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Size');
            var AccType = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'AccType');
            var QualityID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'QualityID');
            var Style = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Style');
            var BuyerID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'BuyerID');
            var Key_Number = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Key_Number');
            var Process = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Process');
            var Import = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Import');
            var ImgID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ImgID');
            var UnitID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'UnitID');
            var Pur_UOM = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Pur_UOM');
            var DataID = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'ID');
            var FinalRate = $('#TxtFinalRate-' + CurrRow).val();
            var Rate = $('#StyleFab_AccSummaryStatus').jqGrid('getCell', CurrRow, 'Rate');
            var LoginName = $('#HUsername').val();
            var Type = $('#HType').val();
            // var EntryType = "DEBIT";
            var CompCode = $('#HCompcode').val();


            var url = " /TandAapproval/FOC_Large_UC.aspx?Style=" + Style + "&Key_Number=" + Key_Number + "&MaterialID=" + MaterialID + "&Print=" + PrintID + "&ColorID=" + ColorID + "&Quality=" + QualityID + "&MaterialType=" + MaterialType + "&Size=" + Size + "&AccType=" + AccType + "&Filter=&Process=" + Process + "&Import=" + Import + "&Units=" + Pur_UOM + "&EntryType=" + EntryType + "&CompCode=" + CompCode + "&Buyer=" + BuyerID + "";

            window.open(url, 'popup_MaterialCompleteDetail01', 'width=930,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }
    </script>
    <style type="text/css">
        .ui-jqgrid tr.jqgrow td {
            white-space: normal !important;
        }

        .textArea_M:focus {
            transition: all.5s ease-in-out;
            height: 300px;
            margin-left: -100px;
            z-index: 999;
            position: absolute;
        }

        .textArea_M:not(:focus) {
            transition: all.5s ease-in-out;
            position: relative;
        }

        .ui-menu {
            width: 300px;
        }

            .ui-menu li {
                font-family: Calibri;
                font-size: 13px;
                padding: 1em;
            }

            .ui-menu kbd {
                padding-left: 1em;
                float: right;
            }


        .ui-icon.custom-icon-firefox {
            background-image: url(application_firefox.gif);
            background-position: 0 0;
        }

        .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default {
            border: 1px solid black;
            color: black;
        }

        .ui-state-highlight, .ui-widget-content .ui-state-highlight, .ui-widget-header .ui-state-highlight {
            color: black !important;
        }

        .ui-jqgrid .ui-jqgrid-titlebar {
            background-color: #4e9caf;
        }



        .textRate {
            width: 90%;
            height: 25px;
            text-align: right;
            font-family: Calibri;
            border-radius: 4px;
            border: 1px solid #CCC;
            font-size: 14px;
        }

        .Button {
            width: 82px;
            font-size: 13px;
            font-family: Calibri;
            text-align: right;
            padding-left: 2px;
            height: 30px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden !important;
            position: relative !important;
            height: 50px !important;
        }

        .GrdnumTxt {
            text-align: right;
            width: 95%;
            font-family: Calibri;
        }

        .ui-jqgrid tr.jqgrow td {
            font-weight: normal;
            overflow: hidden;
            white-space: normal;
            height: 80px;
            padding: 0 2px 0 2px;
            border-bottom-width: 1px;
            border-bottom-color: inherit;
            border-bottom-style: solid;
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
            z-index: 1005;
        }

        .CAnchor {
            width: 40px;
            height: 20px;
            background: #4E9CAF;
            padding: 5px;
            text-align: center;
            border-radius: 5px;
            color: white;
            font-weight: bold;
            line-height: 33px;
            text-decoration: none;
        }

        .ui-jqgrid .ui-jqgrid-title {
            float: right;
            margin: .1em 0 .2em;
            margin-right: 20px;
        }

        .CFOCPopup {
            text-align: right;
        }

        .CelHighLight {
            background-color: #d9d3d3;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        0<input type="hidden" id="HMatType" />
        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="HUsername" />
        <input type="hidden" id="HCompname" />
        <input type="hidden" id="HUserId" />
        <input type="hidden" id="HUserControlID" />
        <input type="hidden" id="HKeyNumber" />
        <input type="hidden" id="HPrintID" />
        <input type="hidden" id="HColorID" />
        <input type="hidden" id="HMaterialID" />
        <input type="hidden" id="HType" />
        <input type="hidden" id="HFabricationAvg" />
        <input type="hidden" id="HFinalRateUpdation" />
        <input type="hidden" id="HActLeftOverUpdation" />
        <input type="hidden" id="HDescr" />
        <input type="hidden" id="HBuyer" />
        <input type="hidden" id="HShippedQty" />
        <input type="hidden" id="HStatus" />

        <div>
            <table>
                <tr>
                    <td style="font-weight: 700; padding-left: 0px; font-size: smaller; color: Gray">Key Number :  
                        <label id="lblKeyNum"></label>
                        Style :
                        <label id="lbl_Style" class="hasmenu"></label>
                        Bo Qty :
                        <label id="LblBoQty"></label>
                        <div id="TabDetail" style="display: none">
                            <a href="javascript:void(0);" class="CAnchor" id="AFabric" style="background-color: red">Fabric</a>
                            <a href="javascript:void(0);" class="CAnchor" id="AAccessory">Accessory</a>
                            <a href="javascript:void(0);" class="CAnchor" id="ABoth">Both</a>
                        </div>

                    </td>
                    <td></td>
                    <td style="width: 250px;">
                        <select id="DDLItemType" style="width: 250px; height: 25px">
                            <option value="0">All</option>
                            <option value="1">Pending</option>
                            <option value="2">Stock Transferred</option>
                            <option value="3">Dead  Stock</option>
                        </select>

                    </td>
                    <td style="width: 250px;">
                        <img src="../images/Refresh.jpg" id="ImgRefresh" style="width: 50px; height: 50px" title="Refresh Data" onclick="RefreshData();" />
                        <input type="image" src="../images/Deactive.jpg" id="ImgConfirm" style="width: 50px; height: 50px; display: none" title="Pending OCR" onclick="CONFIRMOCR();" />
                    </td>
                    <td style="width: 190px;">
                        <input type="button" id="BtnMRCAPrint" style="width: 90px; height: 25px; vertical-align: top; border: 1px solid gray; display: none;" title="Print MRCA Report" class="btnNew" value="MRCA" />
                        <img src="../images/printerImage.jpg" id="ImgPrint" style="width: 25px; height: 25px" title="Print Report" />
                        <img src="../images/excel_icon.jpg" id="ImgExport" style="width: 25px; height: 25px" title="Export Report into Excel" />
                        <input type='button' id="BtnupdateQty" value="Update" style="width: 90px; height: 25px; vertical-align: top; border: 1px solid gray;" class="btnNew" style="display: none" />
                    </td>
                </tr>
                <tr>
                    <td colspan="5">
                        <table id="StyleFab_AccSummaryStatus"></table>
                    </td>

                </tr>
                <tr>
                    <td colspan="5" align="right">
                        <input type='button' id="Btnupdate" value="Update Rate" class="Button" style="display: none" />

                    </td>

                </tr>
            </table>

            <div id="wait" class="modal">
                <div>
                    <br />
                    <br />

                    <img src='/images/updateProgress.gif' alt="Wait" />
                    <br />
                    Please wait a moment..          
                </div>
            </div>
            <div id="DVExport" style="display: none">
                <table id="TblHTML" border="1" cellpadding="3" style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'></table>
            </div>


        </div>

        <div id="DvFOCDetail" style="font-family: Calibri; text-decoration: none; font-size: 13px; display: none">
            <table>
                <tr>
                    <td style="font-weight: bold">Debit Qty</td>
                    <td style="font-weight: bold">:</td>
                    <td style="text-align: right; width: 30px">
                        <a href="javascript:void(0);" id="ADebitQty" class="CFOCPopup" onclick="OpenDebitQty();">0</a>
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: bold">FOC</td>
                    <td style="font-weight: bold">:</td>
                    <td style="text-align: right">
                        <a href="javascript:void(0);" id="AFOC" class="CFOCPopup" onclick="OpenFOCQty();">0</a>
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: bold">Cut & Waste</td>
                    <td style="font-weight: bold">:</td>
                    <td style="text-align: right">
                        <a href="javascript:void(0);" id="ACutWaste" class="CFOCPopup" onclick="OpenCutWasteQty();">0</a>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
