<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="PPC_close_PO_raised" Codebehind="close-PO-raised.aspx.cs" %>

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
        var URL = 'close-PO-raised.aspx';
        $(document).ready(function () {
            var ID = getUrlParameter('ID');
            $('#HMatType').val(ID);
            BindGrid();
            $('#BtnSave').click(function () {
                SaveRecord();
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
                postData: { Compcode: Compcode, ID: ID },

                colNames: ['', 'Buyer', 'Item', 'Style No.', 'Process', 'UNITS', 'Total Qty', 'Close PO', 'PO Raised', 'Raised PO To Be Made',
                    'Shipment<br/> Delivery<br/> Date', '',
                    '', '', '', '', '', '', '', ''

                ],
                colModel: [
                           { name: 'Select', index: 'Select', align: 'center', sort: true, search: true, width: 30, formatter: ChkSelect },
                            { name: 'Name', index: 'Name', align: 'left', sort: true, search: true, width: 150 },
                            { name: 'Item1', index: 'Item1', align: 'left', sort: true, search: true, width: 180 },
                            { name: 'styleno', index: 'styleno', align: 'left', sort: true, search: true, width: 100 },
                            { name: 'process', index: 'process', align: 'left', sort: true, search: false, width: 60 },
                            { name: 'Units', index: 'Units', align: 'left', sort: true, search: true, width: 40 },
                            { name: 'Requistion_Qty', index: 'Requistion_Qty', align: 'right', sort: false, search: false, width: 60 },
                            { name: 'req_close', index: 'req_close', align: 'center', sort: true, search: false, width: 60, formatter: DDLClosePO },
                            { name: 'Ordered_Qty', index: 'Ordered_Qty', align: 'right', sort: true, search: false, width: 60 },
                            { name: 'po_to_be_made', index: 'po_to_be_made', align: 'right', sort: true, search: false, width: 60 },
                            { name: 'FIRST_DELIVERY_DATE1', index: 'FIRST_DELIVERY_DATE1', align: 'left', sort: true, search: false, width: 80 },
                            { name: 'BuyerID', index: 'BuyerID', align: 'left', sort: true, search: false, width: 0, hidden: true },


                            { name: 'FabricID', index: 'FabricID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'PrintID', index: 'PrintID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'ColorID', index: 'ColorID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'QualityID', index: 'QualityID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'StyleID', index: 'StyleID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'UNITID', index: 'UNITID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'req_no', index: 'req_no', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'UOM', index: 'UOM', align: 'left', sort: true, search: false, width: 0, hidden: true },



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
        function BindAccGrid() {
            var Compcode = $('#HCompcode').val();
            var ID = $('#HMatType').val();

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
                postData: { Compcode: Compcode, ID: ID },

                colNames: ['', 'Buyer', 'Item', 'Style No.', 'Process', 'UNITS', 'Total Qty', 'Close PO', 'PO Raised', 'Raised PO To Be Made',
                    'Shipment<br/> Delivery<br/> Date', '',
                    '', '', '', '', '', '', '', ''

                ],
                colModel: [
                           { name: 'Select', index: 'Select', align: 'center', sort: true, search: true, width: 30, formatter: ChkSelect },
                            { name: 'Name', index: 'Name', align: 'left', sort: true, search: true, width: 150 },
                            { name: 'Item1', index: 'Item1', align: 'left', sort: true, search: true, width: 180 },
                            { name: 'styleno', index: 'styleno', align: 'left', sort: true, search: true, width: 100 },
                            { name: 'process', index: 'process', align: 'left', sort: true, search: false, width: 60 },
                            { name: 'Units', index: 'Units', align: 'left', sort: true, search: true, width: 40 },
                            { name: 'Requistion_Qty', index: 'Requistion_Qty', align: 'right', sort: false, search: false, width: 60 },
                            { name: 'req_close', index: 'req_close', align: 'center', sort: true, search: false, width: 60, formatter: DDLClosePO },
                            { name: 'Ordered_Qty', index: 'Ordered_Qty', align: 'right', sort: true, search: false, width: 60 },
                            { name: 'po_to_be_made', index: 'po_to_be_made', align: 'right', sort: true, search: false, width: 60 },
                            { name: 'FIRST_DELIVERY_DATE1', index: 'FIRST_DELIVERY_DATE1', align: 'left', sort: true, search: false, width: 80 },
                            { name: 'BuyerID', index: 'BuyerID', align: 'left', sort: true, search: false, width: 0, hidden: true },


                            { name: 'FabricID', index: 'FabricID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'PrintID', index: 'PrintID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'ColorID', index: 'ColorID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'QualityID', index: 'QualityID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'StyleID', index: 'StyleID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'UNITID', index: 'UNITID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'req_no', index: 'req_no', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'UOM', index: 'UOM', align: 'left', sort: true, search: false, width: 0, hidden: true },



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

        function ChkSelect(cellvalue, options, rowObject) {
            var Str = '<input type="checkbox" id="ChkSelect-' + options.rowId + '"/>';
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


    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
    <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
    <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />

    <input type="hidden" id="HMatType" />


    <table style="width: 800px;">
        <tr>
            <td>
                <h3>Close PO To Be Made For</h3>
            </td>
            <td style="float: right">
                <input type="button" id="BtnSave" value="Save" class="btnNew" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <table id="TblGroupGrid"></table>
            </td>
        </tr>
        <tr>
            <td></td>
            <td style="float: right">
                <input type="button" id="BtnaddNew" value="Add Row" class="btnNew" style="display: none" />
            </td>
        </tr>
    </table>

</asp:Content>

