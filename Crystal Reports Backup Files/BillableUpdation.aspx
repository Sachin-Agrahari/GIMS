<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_Entry_Billable_BillableUpdation" Codebehind="BillableUpdation.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/bootstrap.min.js"></script>
    <link href="../../../JS/CommnUserControl/bootstrap.min.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = 'BillableUpdation.aspx';

        $(document).ready(function () {

            $('#txtFromDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0
            }).datepicker("setDate", -30);

            $('#txtToDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0
            }).datepicker("setDate", -1);

            $('#BtnExecute').click(function () {
                BindProdGrid();
            });

            $('#BtnSave').click(function () {
                UpdateBillableStatus();
            });
            $('#DDLStatus').change(function () {
                if ($(this).find('option:selected').val() == 1) {
                    $('#BtnSave').hide();
                }
                else {
                    $('#BtnSave').show();
                }
                Highlights();
            });


            BindProdGrid();
        });
        function OnLoadCallEditMethod(Compcode) {
            $('#HCompcode').val(Compcode);
        }
        function BindProdGrid() {
            var Status = $('#DDLStatus').find('option:selected').val();
            var Compcode = $('#HCompcode').val();

            var FromDate = $('#txtFromDate').val();
            var ToDate = $('#txtToDate').val();

            $('#GrdProdGrid').jqGrid('GridUnload');
            $("#GrdProdGrid").jqGrid({
                url: URL + "/BindProdGrid",
                mtype: 'POST',
                datatype: 'json',
                loadonce: true,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Status: Status, Compcode: Compcode, FromDate: FromDate, ToDate: ToDate },
                colNames: ['', 'Challan#', 'Challan Date', 'Style#', 'Buyer', 'Party', 'Qty', 'Unit', 'Billable', ''],

                colModel: [
                            { name: 'Select', index: 'Select', align: 'center', width: 15, search: false, formatter: ChkSelect, hidden: true },
                            { name: 'Ch_ord_No', index: 'Ch_ord_No', align: 'Left', width: 120, search: true },
                            { name: 'Ch_ord_dt', index: 'Ch_ord_dt', align: 'Left', width: 80, search: false },
                            { name: 'StyleNo', index: 'StyleNo', align: 'Left', width: 100, search: true },
                            { name: 'Buyer', index: 'Buyer', align: 'Left', width: 120, search: true },
                            { name: 'Party', index: 'Party', align: 'Left', width: 120, search: true },
                            { name: 'Qty', index: 'Qty', align: 'right', width: 60, search: false },
                            { name: 'Premises', index: 'Premises', align: 'Left', width: 70, search: false },
                            { name: 'Status', index: 'Status', align: 'Left', width: 80, search: false, formatter: DDLBillableStatus },
                           { name: 'CompCode', index: 'CompCode', align: 'Left', width: 100, hidden: true },
                ],
                rowNum: 50,
                height: 450,
                width: 950,
                sortorder: 'desc',
                sortable: true,
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                multiSearch: true,
                gridview: true,
                ignoreCase: true,
                autowidtha: false,
                cmTemplate: { sortable: false },
                onSelectRow: function (ids, e) {
                    //$('#ChkSelect-' + ids).prop('checked', true);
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
            jQuery("#GrdProdGrid").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
        }
        function ChkSelect(cellvalue, options, rowObject) {
            return '<input type="checkbox" class="CChildBox" id="ChkSelect-' + options.rowId + '" name="CheckSelect" >';
        }
        function DDLBillableStatus(cellvalue, options, rowObject) {
            var Status = $('#DDLStatus').find('option:selected').val();
            var StrDrop = '';
            if (Status == 1) {
                if (rowObject.Status == "N") {
                    StrDrop = "Non Billable"
                }
                else
                    StrDrop = "Billable"

                return StrDrop;
            }
            var _Disabled = "";
            if (rowObject.Status == "N") {
                _Disabled = "disabled=disabled";
            }

            StrDrop = '<select style="width:90%" id="DDLBillStatus-' + options.rowId + '" ' + _Disabled + ' onchange="BillableStatusChange(' + options.rowId + ');"> ';
            if (rowObject.Status == "N")
                StrDrop += '<option value="N" selected="selected">No</option>';
            else
                StrDrop += '<option value="N" >No</option>';
            if (rowObject.Status == "Y")
                StrDrop += '<option value="Y" selected="selected">Yes</option>';
            else
                StrDrop += '<option value="Y">Yes</option>';
            StrDrop += '</select>';

            return StrDrop;
        }
        function BillableStatusChange(RowNo) {
            $('#ChkSelect-' + RowNo).prop('checked', true);
        }
        function GetMainGridJsonData() {

            var GrdName = 'GrdProdGrid';
            var idDetails = jQuery("#" + GrdName).getDataIDs();
            var GridJdata = new Array();
            var Countarr = 0;
            if (idDetails.length > 0) {

                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRowNo = idDetails[j];
                    if ($('#ChkSelect-' + CurrRowNo).prop('checked')) {

                        GridJdata[Countarr] = {

                            "Ch_ord_No": $('#' + GrdName).jqGrid('getCell', CurrRowNo, 'Ch_ord_No')
                            , "CompCode": $('#' + GrdName).jqGrid('getCell', CurrRowNo, 'CompCode')
                            , "Status": $('#DDLBillStatus-' + CurrRowNo).find('option:selected').val()

                        }
                        Countarr += 1;
                    }
                }
            }
            return GridJdata;
        }
        function UpdateBillableStatus() {
            var GridMaindata = GetMainGridJsonData();
            if (GridMaindata.length == 0) {
                alert('No rows effected !');
                return;
            }

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridMaindata:" + JSON.stringify(GridMaindata) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var MainRet = parseInt(response.d);
                    if (MainRet > 0) {
                        alert('Record Updated Successfully !');
                        BindProdGrid();
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertWithoutNotice('Something going wrong  !');
                }

            });
        }
        function Highlights() {
            $('#BtnExecute').removeClass('btnNew').addClass('btnNewHighlighted');
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" value="" />
    <div class="container">
        <div class="row">
            <div class="col-sm-12 col-xs-12 text-left" style="padding-left: 102px;margin: 10px;">
                <label style="font-family: Calibri; font-size: 20px; font-weight: bold">Production Billable Updation</label>
            </div>
        </div>
        <div class="row" style="padding-bottom: 5px;">
            <div class="col-sm-3 col-xs-12 text-left" style="padding-left: 110px">
                <b>Status :</b>
                <select id="DDLStatus" class="browser-default custom-select" style="width: 60%">
                    <option value="0">Pending</option>
                    <option value="1">Complete</option>
                </select>
            </div>
            <div class="col-sm-2 col-xs-12 text-left">
                <input id="txtFromDate" type="text" readonly placeholder="From" />
            </div>
            <div class="col-sm-2 col-xs-12 text-left">
                <input id="txtToDate" type="text" readonly placeholder="To" />
            </div>
            <div class="col-sm-5 col-xs-12 text-right" style="padding-right: 114px;">
                <input type="button" id="BtnExecute" value="Execute" class="btnNew" />
                <input type="button" id="BtnSave" value="Save" class="btnNew" />
            </div>
        </div>
        <div class="row">
            <div class="col-sm-12 col-xs-12">
                <table id="GrdProdGrid"></table>
            </div>
        </div>

    </div>
</asp:Content>

