<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Purchase_Entry_RequsitionDetail_Fab_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/jquery-ui.min.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = 'Default.aspx';
        $(document).ready(function () {
            BindGrid();
            $('#BtnSearch').click(function () {
                BindGrid();
            });
        });
        function SaveRecord() {
            var GridMaindata = GetDataForGrid();
            if (GridMaindata.length == 0) {
                alert('No Record to save !');
                return;
            }

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridMaindata:" + JSON.stringify(GridMaindata) +


                     "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var Ret = parseInt(response.d);
                    if (Ret > 0) {
                        alert('Record saved successfully !');
                        BindGrid();
                    }
                },
                error: function (textStatus, errorThrown) {
                    alert('Something going wrong  !');
                }

            });
        }
        function BindGrid() {
            var Compcode = $('#HCompcode').val();
            var ID = $('#HMatType').val();

            var Buyer = $('#TxtBuyer').val();
            var Style = $('#TxtStyle').val();
            var Item = $('#TxtItem').val();
            var Print = $('#TxtPrint').val();
            var Color = $('#TxtColor').val();

            $('#TblGroupGrid').jqGrid('GridUnload');
            $("#TblGroupGrid").jqGrid({
                url: URL + "/BindGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Compcode: Compcode, Buyer: Buyer, Style: Style, Item: Item, Print: Print, Color: Color },

                colNames: ['Key Number', 'Buyer', 'Style', 'Item', 'Process', 'UOM', 'Material<br/> Requirement', 'Req. Raise', 'Req.<br/>Balance',
                    'PO</br/> Raised', 'PO To <br/>Be Made', 'Material<br/> Received', 'Material </br>Balance','','','','',''

                ],
                colModel: [
                            { name: 'Key_Number', index: 'Key_Number', align: 'left', sort: true, search: false, width: 60 },
                            { name: 'buyer', index: 'buyer', align: 'left', sort: true, search: false, width: 100 },
                            { name: 'STYLENO', index: 'STYLENO', align: 'left', sort: true, search: false, width: 100 },
                            { name: 'item', index: 'item', align: 'left', sort: true, search: false, width: 220 },
                            { name: 'Process', index: 'Process', align: 'left', sort: true, search: false, width: 70 },
                            { name: 'UOM', index: 'UOM', align: 'left', sort: true, search: false, width: 40 },
                            { name: 'MatReq', index: 'MatReq', align: 'right', sort: true, search: false, width: 45 },
                            { name: 'ReqRaise', index: 'ReqRaise', align: 'right', sort: true, search: false, width: 45, formatter: AnchorReqRaise },
                            { name: 'ReqBal', index: 'ReqBal', align: 'right', sort: true, search: false, width: 45 },
                            { name: 'PORaise', index: 'PORaise', align: 'right', sort: true, search: false, width: 45, formatter: AnchorPORaise },
                            { name: 'POToBeMade', index: 'POToBeMade', align: 'right', sort: true, search: false, width: 45 },
                            { name: 'MatRec', index: 'MatRec', align: 'right', sort: true, search: false, width: 45, formatter: AnchorMatRec },
                            { name: 'MatBal', index: 'MatBal', align: 'right', sort: true, search: false, width: 45 },

                            { name: 'StyleID', index: 'StyleID', align: 'right', sort: true, search: false, width: 0, hidden: true },
                            { name: 'FabricID', index: 'FabricID', align: 'right', sort: true, search: false, width: 0, hidden: true },
                            { name: 'colorID', index: 'colorID', align: 'right', sort: true, search: false, width: 0, hidden: true },
                            { name: 'PrintID', index: 'PrintID', align: 'right', sort: true, search: false, width: 0, hidden: true },
                            { name: 'qualityID', index: 'qualityID', align: 'right', sort: true, search: false, width: 0, hidden: true },


                ],
                height: 'auto',
                width: 1000,
                rowNum: 5000,
                rownumbers: true,
                rowList: [1000, 2000, 3000, 4000, 5000, 6000, 7000, 8000, 10000, 12000, ],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                footerrow: false,
                shrinkToFit: false,
                ignoreCase: true,
                loadComplete: function () {

                },
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },

            });


            $("#TblGroupGrid").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
        }
        function AnchorReqRaise(cellvalue, options, rowObject) {
            var Str = '<a href="javascript:void(0);" id="AnchorReqRaise-' + options.rowId + '" onclick="OpenReqRaisedPOp(' + options.rowId + ');">';
            Str += '' + rowObject.ReqRaise + '</a>';
            return Str;
        }
        function AnchorPORaise(cellvalue, options, rowObject) {
            var Str = '<a href="javascript:void(0);" id="AnchorPORaise-' + options.rowId + '" onclick="OpenPORaisePOp(' + options.rowId + ');">';
            Str += '' + rowObject.PORaise + '</a>';
            return Str;
        }
        function AnchorMatRec(cellvalue, options, rowObject) {
            var Str = '<a href="javascript:void(0);" id="AnchorMatRec-' + options.rowId + '" onclick="OpenMatRecPOp(' + options.rowId + ');">';
            Str += '' + rowObject.MatRec + '</a>';
            return Str;
        }
        function DDLClosePO(cellvalue, options, rowObject) {
            var closePO = "N";
            if (rowObject.req_close == "Y") {
                closePO = "Y"
            }

            var Str = '<select  id="DDLreq_close-' + options.rowId + '">';
            if (closePO == "Y") {
                Str += '<option value="1" selected="selected">Yes</option>';
                Str += '<option value="0">No</option>';
            }
            else {
                Str += '<option value="1">Yes</option>';
                Str += '<option value="0" selected="selected">No</option>';
            }


            Str += '</select>';
            return Str;
        }
        function GetDataForGrid(DelFlag, CurrRow) {
            var GridJdata = new Array();
            var idDetails = jQuery("#TblGroupGrid").getDataIDs();
            var Countj = 0;
            if (idDetails.length > 0) {

                for (var j = 0; j < idDetails.length; j++) {
                    var RowNo = idDetails[j];

                    if ($('#ChkSelect-' + RowNo).prop('checked')) {

                        GridJdata[Countj] = {

                            "buyerId": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'BuyerID')
                        , "fabricid": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'FabricID')
                        , "printid": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'PrintID')
                        , "colorId": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'ColorID')
                        , "qualityid": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'QualityID')
                        , "styleId": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'StyleID')
                        , "UNITID": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'UNITID')
                        , "Req_No": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'req_no')
                        , "UOM": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'UOM')
                        , "BOM_CLOSE": $('#DDLreq_close-' + RowNo).find('option:selected').val()
                        }

                        Countj += 1;
                    }

                }

            }
            return GridJdata;
        }
        function getUrlParameter(name) {
            name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
            var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
            var results = regex.exec(location.search);
            return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
        };
        function OpenReqRaisedPOp(CurrRow) {
            
            var buyer = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'buyer');
            var StyleID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'StyleID');
            var STYLENO = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'STYLENO');
            var FabricID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'FabricID');
            var colorID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'colorID');
            var PrintID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'PrintID');
            var qualityID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'qualityID');
            var Process = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'Process');
            var Key_Number = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'Key_Number');


            var page = "DefaultPopup.aspx?Buyer=" + buyer + "&FabID=" + FabricID + "&PrintID=" + PrintID + "&ColorID=" + colorID + "";
            page += "&QualityID=" + qualityID + "&Style=" + STYLENO + "&Process=" + Process + "&Key_Number=" + Key_Number + "";

            var $dialog = $('<div></div>')
                           .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                           .dialog({
                               autoOpen: true,
                               modal: true,
                               resize: true,
                               draggable: true,
                               resizable: true,
                               height: 600,
                               width: 1000,
                               title: "Requisition Raised..."
                           }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

        }
        function OpenPORaisePOp(CurrRow) {
                        
            var buyer = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'buyer');
            var StyleID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'StyleID');
            var STYLENO = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'STYLENO');
            var FabricID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'FabricID');
            var colorID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'colorID');
            var PrintID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'PrintID');
            var qualityID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'qualityID');
            var Process = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'Process');
            var Key_Number = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'Key_Number');
            var item = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'item');
            
            var page = "../../Update/FabricFlow_And_DeliveryUpdation/DefaultPopup.aspx?Buyer=" + buyer + "&FabID=" + FabricID + "&PrintID=" + PrintID + "";
            page += "&ColorID=" + colorID + "";
            page += "&QualityID=" + qualityID + "&Style=" + STYLENO + "&Process=" + Process + "&Key_Number=" + Key_Number + "&Item=" + item + "";

            var $dialog = $('<div></div>')
                           .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                           .dialog({
                               autoOpen: true,
                               modal: true,
                               resize: true,
                               draggable: true,
                               resizable: true,
                               height: 600,
                               width: 1000,
                               title: "PO Raised..."
                           }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }
        function OpenMatRecPOp(CurrRow) {
   
            var buyer = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'buyer').replace('&','/');
            var StyleID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'StyleID');
            var STYLENO = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'STYLENO');
            var FabricID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'FabricID');
            var colorID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'colorID');
            var PrintID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'PrintID');
            var qualityID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'qualityID');
            var Process = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'Process');
            var Key_Number = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'Key_Number');
            var item = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'item');

            var page = "../../../ExportOrder/Report/MaterialReceived/Default.aspx?Buyer=" + buyer + "&FabID=" + FabricID + "&PrintID=" + PrintID + "";
            page += "&ColorID=" + colorID + "&SF_ID=0";
            page += "&QualityID=" + qualityID + "&Style=" + STYLENO + "&Process=" + Process + "&Key_Number=" + Key_Number + "&Item=" + item + "";

            var $dialog = $('<div></div>')
                           .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
                           .dialog({
                               autoOpen: true,
                               modal: true,
                               resize: true,
                               draggable: true,
                               resizable: true,
                               height: 600,
                               width: 1000,
                               title: "PO Raised..."
                           }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
    <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
    <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />

    <input type="hidden" id="HMatType" />


    <table style="width: 800px;">
        <tr>
            <td colspan="12">
                <h3>Requisition Status </h3>
            </td>
        </tr>
        <tr>
            <td style="font-weight: bold">Buyer:</td>
            <td>
                <input type="text" id="TxtBuyer" class="textNormal" style="width: 120px" />
            </td>
            <td style="font-weight: bold">Style:</td>
            <td>
                <input type="text" id="TxtStyle" class="textNormal" style="width: 120px" />
            </td>
            <td style="font-weight: bold">Item:</td>
            <td>
                <input type="text" id="TxtItem" class="textNormal" style="width: 120px" />
            </td>

            <td style="font-weight: bold">Color:</td>
            <td>
                <input type="text" id="TxtColor" class="textNormal" style="width: 120px" />
            </td>
            <td style="font-weight: bold">Print:</td>
            <td>
                <input type="text" id="TxtPrint" class="textNormal" style="width: 120px" />
            </td>
            <td>
                <input type="button" id="BtnSearch" class="btnNew" value="Search" />
            </td>
            <td>
                <input type="button" id="BtnRefresh" class="btnNew" value="Refresh" />
            </td>
        </tr>

        <tr>
            <td colspan="12">
                <table id="TblGroupGrid"></table>
            </td>
        </tr>

    </table>
</asp:Content>

