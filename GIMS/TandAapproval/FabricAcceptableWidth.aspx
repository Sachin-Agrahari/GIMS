<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_FabricAcceptableWidth" Codebehind="FabricAcceptableWidth.aspx.cs" %>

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
    <style type="text/css">
        #tab-outer {
            position: relative;
            font: normal 12px Arial,Sans-Serif;
        }

            #tab-outer * {
                margin: 0px 0px;
                /*padding-left: 0px 0px;*/
                /*padding-left: 4px;*/
            }

        #tab-wrapper {
            list-style: none;
            height: 30px;
        }

            #tab-wrapper li {
                margin: 0px 0px 0px 2px;
                float: left;
                font-weight: bold;
            }

                #tab-wrapper li a {
                    display: block;
                    padding: 0px 15px;
                    line-height: 30px;
                    text-decoration: none;
                    color: white;
                    background-color: #808080;
                }

                #tab-wrapper li.active a {
                    background-color: #A23E0D;
                }

        #tab-body > div {
            /*background-color: #A23E0D;
        color: white;*/
            /*padding: 10px 15px;
        border-bottom: 4px solid #CD4A07;*/
            /*height: 200px; /* Contoh */ */;
        }

        .A1 {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
            background-color: red;
            /*background: url(../../../images/btn1.png);*/
        }

        #TblGroupGrid_Allow_Per_CPL, #jqgh_TblGroupGrid_Width {
            color: red;
            text-align: right;
        }
    </style>
    <script type="text/javascript">
        var URL = 'FabricAcceptableWidth.aspx';
        $(document).ready(function () {

            $('#tab-wrapper li:first').addClass('active');
            $('#tab-body > div').hide();
            $('#tab-body > div:first').show();
            $('#tab-wrapper a').click(function () {
                $('#tab-wrapper li').removeClass('active');
                $(this).parent().addClass('active');
                var activeTab = $(this).attr('href');
                $('#tab-body > div:visible').hide();
                $(activeTab).show();
                return false;
            });
            var Filter = "P";
            BindGrid(Filter);

            $('#BtnSave').click(function () {
                SaveRecord();
            });
            $('#ImgExcel').click(function () {
                createExcelFromGrid('CPLShrinkage')
            });
            $('#BtnAll').click(function () {
                ActiveBtn('BtnAll');
                var Filter = "P,Y,N";
                $('#BtnSave').hide();
                BindGrid(Filter);
            });
            $('#BtnApproved').click(function () {
                ActiveBtn('BtnApproved');
                var Filter = "Y";
                $('#BtnSave').hide();
                BindGrid(Filter);
            });
            $('#BtnUnApproved').click(function () {
                ActiveBtn('BtnUnApproved');
                var Filter = "N";
                $('#BtnSave').hide();
                BindGrid(Filter);
            });
            $('#BtnPending').click(function () {
                ActiveBtn('BtnPending');
                var Filter = "P";
                $('#BtnSave').show();
                BindGrid(Filter);
            });

        });
        function SaveRecord() {
            var GridMaindata = GetDataForGrid();

            var LoginName = $('#HLoginName').val();
            var UID = $('#HUID').val();

            if (GridMaindata.length == 0) {
                alert('No Record to save !');
                return;
            }

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridMaindata:" + JSON.stringify(GridMaindata) + ",LoginName:" + JSON.stringify(LoginName) + ",UID:" + JSON.stringify(UID) +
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
        function BindGrid(Filter) {
            $('#HFilterType').val(Filter);
            var Compcode = $('#HCompcode').val();
            var LoginName = $('#HLoginName').val();

            $('#TblGroupGrid').jqGrid('GridUnload');
            $("#TblGroupGrid").jqGrid({
                url: URL + "/BindPendingGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Compcode: Compcode, LoginName: LoginName, FilterType: Filter },

                colNames: ['', 'CompCode', 'Req. No.', 'Merchant', 'Buyer', 'Style/Delv. Dt.', 'Fabric', 'Type', 'Total<br/>Req'
                    , 'Current<br/>Req.', 'Req.<br/>Remark', 'Cutable<br/>Width<br/> Required.', 'CPL<br/>Req.', 'Available.<br/>Width', 'Finish<br/>Width', 'Grey.<br/>Width'
                    , 'CPL/Shr% <br/>Allowed <hr/>Requested', 'Comments', '', '', '', ''

                ],
                colModel: [
                            { name: 'Select', index: 'Select', align: 'center', sort: true, search: false, width: 40, formatter: ChkSelect },
                            { name: 'CompCode', index: 'CompCode', align: 'left', sort: true, search: true, width: 50 },
                            { name: 'Req_no', index: 'Req_no', align: 'left', sort: true, search: false, width: 80, formatter: LblReqNoDate },
                            { name: 'Merchant', index: 'Merchant', align: 'left', sort: true, search: false, width: 80 },
                            { name: 'Buyer', index: 'Buyer', align: 'left', sort: true, search: false, width: 80 },
                            { name: 'StyleNO', index: 'StyleNO', align: 'left', sort: true, search: false, width: 80, formatter: LblStyleDelDate },
                            { name: 'item', index: 'item', align: 'left', sort: true, search: false, width: 80 },
                            { name: 'Process', index: 'Process', align: 'left', sort: true, search: false, width: 60 },
                            { name: 'BO_QtyData', index: 'BO_QtyData', align: 'right', sort: true, search: false, width: 60, formatter: LblTotalReq },
                            { name: 'Req_Qty', index: 'Req_Qty', align: 'right', sort: true, search: false, width: 60 },
                            { name: 'ReqRemark', index: 'ReqRemark', align: 'center', sort: true, search: false, width: 40, formatter: AnchorReqRemark },
                            { name: 'Width', index: 'Width', align: 'right', sort: true, search: false, width: 60 },
                            { name: 'CplReq', index: 'CplReq', align: 'center', sort: true, search: false, width: 40 },
                            { name: 'Acp_Width', index: 'Acp_Width', align: 'right', sort: true, search: false, width: 60, formatter: TxtAcp_Width },
                            { name: 'Fin_Width', index: 'Fin_Width', align: 'right', sort: true, search: false, width: 60, formatter: TxtFin_Width },
                            { name: 'Acp_Grey_Width', index: 'Acp_Grey_Width', align: 'right', sort: true, search: false, width: 60, formatter: TxtAcp_Grey_Width },
                            { name: 'Allow_Per_CPL', index: 'Allow_Per_CPL', align: 'right', sort: true, search: false, width: 50, formatter: TxtCPLShrinkage },
                            { name: 'Acp_Width_Comments', index: 'Acp_Width_Comments', align: 'left', sort: true, search: false, width: 60, formatter: TxtAcp_Width_Comments },
                            { name: 'ReqID', index: 'ReqID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'BO_Qty', index: 'BO_Qty', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'Cutting_avg', index: 'Cutting_avg', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'Extra', index: 'Extra', align: 'left', sort: true, search: false, width: 0, hidden: true },


                ],
                height: 500,
                width: 1200,
                rowNum: 5000,
                rownumbers: false,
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
            var Str = '<input type="checkbox" id="ChkSelect-' + options.rowId + '" />';
            return Str;
        }
        function LblReqNoDate(cellvalue, options, rowObject) {
            var Str = '<label id="LblReqNo-' + options.rowId + '" >' + rowObject.Req_no + '</label>';
            Str += '<br/><label id="LblReqDate-' + options.rowId + '" >' + rowObject.Req_date + '</label>';

            return Str;
        }
        function LblStyleDelDate(cellvalue, options, rowObject) {
            var DeliveryDate = rowObject.DeliveryDate;
            if (rowObject.DeliveryDate === null) {
                DeliveryDate = "";
            }

            var Str = '<label id="LblStyleDelDate-' + options.rowId + '" >' + rowObject.StyleNO + '<br/>' + DeliveryDate + '</label>';

            return Str;
        }
        function LblTotalReq(cellvalue, options, rowObject) {
            var BO_Qty = rowObject.BO_Qty;
            var Cutting_avg = rowObject.Cutting_avg;
            var Extra = rowObject.Extra;
            var TotalReq = 0;

            TotalReq = ((BO_Qty * Cutting_avg) + (BO_Qty * Cutting_avg * Extra) / 100).toFixed(0);

            var Str = '<a href="javascript:void(0);" onclick="OpenTotalReq(' + options.rowId + ');"  id="aTotalReq-' + options.rowId + '">' + TotalReq + '</a>';
            return Str;
        }
        function AnchorReqRemark(cellvalue, options, rowObject) {
            var Remark = '';
            if (rowObject.Remark !== null) {
                Remark = rowObject.Remark;
            }
            var Str = '<a href="javascript:void(0);"  id="AnchorReqRemark-' + options.rowId + '" title="' + Remark + '">View</a>';
            return Str;
        }
        function TxtAcp_Width(cellvalue, options, rowObject) {
            var Filter = $('#HFilterType').val();
            var Str = '';

            if (Filter == "P") {
                Str = '<input type="text" id="txtacceptablewidth-' + options.rowId + '" style="width:95%;text-align:right;" value="' + rowObject.Acp_Width + '" maxlength=3 onchange="TextBoxChange(' + options.rowId + ');" />';
            }
            else {
                Str = '<label id="Lblacceptablewidth-' + options.rowId + '" >' + rowObject.Acp_Width + '</label>';
            }


            return Str;
        }
        function TxtFin_Width(cellvalue, options, rowObject) {
            var Filter = $('#HFilterType').val();
            var Str = '';
            var Data = (rowObject.Fin_Width == null ? "" : rowObject.Fin_Width);
            if (Filter == "P") {
                Str = '<input type="text" id="txtFin_Width-' + options.rowId + '" style="width:95%;text-align:right;" value="' + Data + '" maxlength=3 />';
            }
            else {
                Str = '<label id="LblFin_Width-' + options.rowId + '" >' + Data + '</label>';
            }
            return Str;
        }
        function TxtAcp_Grey_Width(cellvalue, options, rowObject) {
            var Filter = $('#HFilterType').val();
            var Str = '';
            var Data = (rowObject.Acp_Grey_Width == null ? "" : rowObject.Acp_Grey_Width);
            if (Filter == "P") {
                Str = '<input type="text" id="txtGreywidth-' + options.rowId + '" style="width:95%;text-align:right;" value="' + Data + '" maxlength=3 onchange="TextBoxChange(' + options.rowId + ');" />';
            }
            else {
                Str = '<label id="LblAcp_Grey_Width-' + options.rowId + '" >' + Data + '</label>';
            }
            return Str;
        }
        function TxtCPLShrinkage(cellvalue, options, rowObject) {
            var strEnable = "disabled=disabled";
            var ReqData = '';
            ReqData = rowObject.CplReq;

            if (ReqData.toString().toUpperCase() == "YES") {
                strEnable = "";
            }

            var Str = '<input type="text" id="txtAllow-' + options.rowId + '" style="width:95%;text-align:right" value="' + rowObject.Allow_Per_CPL + '" disabled=disabled onchange="TextBoxChange(' + options.rowId + ');" />';
            Str += '<br/><input type="text" id="TXTCPL-' + options.rowId + '" style="width:95%;text-align:right" onchange="TextBoxChange(' + options.rowId + ');" value="' + rowObject.CPL_Per + '" ' + strEnable + ' />';

            return Str;
        }
        function TxtAcp_Width_Comments(cellvalue, options, rowObject) {

            var Filter = $('#HFilterType').val();
            var Str = '';

            if (Filter == "P") {
                Str = '<textarea cols="20" rows="3" id="txtComments-' + options.rowId + '" style="width:95%;" onchange="TextBoxChange(' + options.rowId + ');"  value="' + rowObject.Acp_Width_Comments + '" />';
            }
            else {
                Str = '<label id="LblComments-' + options.rowId + '" >' + rowObject.Acp_Width_Comments + '</label>';
            }
            return Str;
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

                            "ReqID": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'ReqID')
                            , "Allow": $('#txtAllow-' + RowNo).val()
                            , "CPL": $('#TXTCPL-' + RowNo).val()
                            , "Shrinkage": $('#TxtShrinkage-' + RowNo).val()
                            , "acceptablewidth": $('#txtacceptablewidth-' + RowNo).val()
                            , "Fin_Width": $('#txtFin_Width-' + RowNo).val()
                            , "Greywidth": $('#txtGreywidth-' + RowNo).val()
                            , "ReqNo": $('#LblReqNo-' + RowNo).text()
                            , "Comments": $('#txtComments-' + RowNo).val()
                            , "Width": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'Width')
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
        function TextBoxChange(CurrRow) {
            $('#ChkSelect-' + CurrRow).prop('checked', true);
        }
        var createExcelFromGrid = function (filename) {
            var grid = $('#TblGroupGrid');
            var rowIDList = grid.getDataIDs();
            var row = grid.getRowData(rowIDList[0]);
            var colNames = [];
            var i = 0;
            for (var cName in row) {
                colNames[i++] = cName; // Capture Column Names
            }
            var html = "";
            for (var j = 0; j < rowIDList.length; j++) {
                row = grid.getRowData(rowIDList[j]); // Get Each Row
                for (var i = 0 ; i < colNames.length ; i++) {
                    html += row[colNames[i]] + ';'; // Create a CSV delimited with ;
                }
                html += '\n';
            }
            html += '\n';

            var a = document.createElement('a');
            a.id = 'ExcelDL';
            a.href = 'data:application/vnd.ms-excel,' + html;
            a.download = filename ? filename + ".xls" : 'DataList.xls';
            document.body.appendChild(a);
            a.click(); // Downloads the excel document
            document.getElementById('ExcelDL').remove();
        }
        function ActiveBtn(Ctrl) {
            $('.A1').removeClass('A1').addClass('btnNew');
            $('#' + Ctrl).removeClass('btnNew').addClass('A1');
        }

        function OpenTotalReq(RowNo) {

            var BO_Qty = $('#TblGroupGrid').jqGrid('getCell', RowNo, 'BO_Qty');
            var Cutting_avg = $('#TblGroupGrid').jqGrid('getCell', RowNo, 'Cutting_avg');
            var Extra = $('#TblGroupGrid').jqGrid('getCell', RowNo, 'Extra');

            var Req = (BO_Qty * Cutting_avg).toFixed(0);
            var ExtraQty = ((BO_Qty * Cutting_avg * Extra) / 100).toFixed(0);

            var TotalReq = 0;
            TotalReq = parseFloat(((BO_Qty * Cutting_avg) + (BO_Qty * Cutting_avg * Extra) / 100).toFixed(0)).toFixed(0);

            var URL = "Controls/FabricPo_Tooltip.aspx?width=360&BO=" + BO_Qty + "&Avg=" + Cutting_avg + "&Req=" + Req + "&Extra=" + Extra + "";
            URL += "&ExtraQty=" + ExtraQty + "&Total=" + TotalReq + "";

            window.open(URL, "popupData", "height=300,width=330,left=10,top=10,,scrollbars=yes,menubar=no");


        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
    <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
    <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />
    <input type="hidden" id="HUID" value="<%=Session["UID"] %>" />

    <input type="hidden" id="HFilterType" />


    <table style="width: 1200px;">
        <tr>
            <td>
                <input type="button" id="BtnAll" value="All" class="btnNew" />
                <input type="button" id="BtnApproved" value="Approved" class="btnNew" />
                <input type="button" id="BtnUnApproved" value="UnApproved" class="btnNew" style="width: 90px;" />
                <input type="button" id="BtnPending" value="Pending" class="A1" />
            </td>
            <td style="float: right">
                <input type="button" id="BtnSave" value="Save" class="btnNew" style="margin-top: 20px;" />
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

