<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_FabricCPLUpdation_Default" Codebehind="Default.aspx.cs" %>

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
    </style>
    <script type="text/javascript">
        var URL = 'Default.aspx';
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

            BindPendingGrid();
            BindAllGrid();
            $('#BtnSave').click(function () {
                SaveRecord();
            });
            $('#ImgExcel').click(function () {
                createExcelFromGrid('CPLShrinkage')
            });
            

        });
        function SaveRecord() {
            var GridMaindata = GetDataForGrid();

            var LoginName = $('#HLoginName').val();

            if (GridMaindata.length == 0) {
                alert('No Record to save !');
                return;
            }

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridMaindata:" + JSON.stringify(GridMaindata) + ",LoginName:" + JSON.stringify(LoginName) +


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
        function BindPendingGrid() {
            var Compcode = $('#HCompcode').val();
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
                postData: { Compcode: Compcode },

                colNames: ['', 'Fabric', 'CPL %', 'Shrinkage<br/> (In case CPL is not Required)', '', '', '', ''

                ],
                colModel: [
                             { name: 'Select', index: 'Select', align: 'center', sort: true, search: false, width: 40, formatter: ChkSelect },
                            { name: 'Fabric', index: 'Fabric', align: 'left', sort: true, search: true, width: 300 },
                            { name: 'CPL_Per', index: 'CPL_Per', align: 'center', sort: true, search: false, width: 80, formatter: TxtCPL_Per },
                            { name: 'Shrinkage', index: 'Shrinkage', align: 'center', sort: true, search: false, width: 80, formatter: TxtShrinkage },
                            { name: 'PendingFlag', index: 'PendingFlag', align: 'center', sort: true, search: false, width: 0, hidden: true },
                            { name: 'PendingFlag_SHR', index: 'PendingFlag_SHR', align: 'center', sort: true, search: false, width: 0, hidden: true },
                            { name: 'FABRICid', index: 'FABRICid', align: 'center', sort: true, search: false, width: 0, hidden: true },
                            { name: 'ID', index: 'ID', align: 'center', sort: true, search: false, width: 0, hidden: true },

                ],
                height: 500,
                width: 570,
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
        function BindAllGrid() {
            var Compcode = $('#HCompcode').val();

            $('#TblGroupGrid1').jqGrid('GridUnload');
            $("#TblGroupGrid1").jqGrid({
                url: URL + "/BindAllGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Compcode: Compcode },

                colNames: ['Fabric', 'CPL %', '	Shrinkage<br/> (In case CPL is not Required)'

                ],
                colModel: [
                            { name: 'Fabric', index: 'Fabric', align: 'left', sort: true, search: true, width: 340 },
                            { name: 'CPL_Per', index: 'CPL_Per', align: 'center', sort: true, search: false, width: 80, formatter: TxtCPL_Per1 },
                            { name: 'Shrinkage', index: 'Shrinkage', align: 'center', sort: true, search: false, width: 80, formatter: TxtShrinkage1 },



                ],
                height: 500,
                width: 570,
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


            $("#TblGroupGrid1").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
        }
        function ChkSelect(cellvalue, options, rowObject) {
            var Str = '<input type="checkbox" id="ChkSelect-' + options.rowId + '" />';
            return Str;
        }
        function TxtCPL_Per(cellvalue, options, rowObject) {
            var strDis = '';
            if (rowObject.PendingFlag == 0) {
                strDis = 'disabled = "disabled"';
            }
            var Str = '<input type="text" id="TxtCPL_Per-' + options.rowId + '" style="text-align:right;width:90%" ' + strDis + '';
            Str += ' value="' + rowObject.CPL_Per + '" onkeyup="TextBoxChange(' + options.rowId + ');" />';

            return Str;
        }
        function TxtShrinkage(cellvalue, options, rowObject) {
            var strDis = '';
            if (rowObject.PendingFlag_SHR == 0) {
                strDis = 'disabled = "disabled"';
            }
            var Str = '<input type="text" id="TxtShrinkage-' + options.rowId + '" style="text-align:right;width:90%"'
            Str += ' ' + strDis + ' value="' + rowObject.Shrinkage + '" onkeyup="TextBoxChange(' + options.rowId + ');" />';

            return Str;
        }
        function TxtCPL_Per1(cellvalue, options, rowObject) {
            var Str = '<input type="text" id="TxtCPL_Per1-' + options.rowId + '" style="text-align:right;width:90%"';
            Str += ' disabled="disabled" value="' + rowObject.CPL_Per + '"  />';

            return Str;
        }
        function TxtShrinkage1(cellvalue, options, rowObject) {
            var Str = '<input type="text" id="TxtShrinkage1-' + options.rowId + '" style="text-align:right;width:90%"';
            Str += 'disabled="disabled" value="' + rowObject.Shrinkage + '" />';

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

                         "HID": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'ID')
                        , "FABRICid": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'FABRICid')
                        , "CPL_Per": $('#TxtCPL_Per-' + RowNo).val()
                        , "Shrinkage": $('#TxtShrinkage-' + RowNo).val()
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
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HUserProfile" value="<%=Session["UserProfile"] %>" />
    <input type="hidden" id="HCompcode" value="<%=Session["CookieConnection"] %>" />
    <input type="hidden" id="HLoginName" value="<%=Session["LoginName"] %>" />
    <input type="hidden" id="HMatType" />
    <table style="width: 600px;">
        <tr>
            <td>
                <h3>CPL/Shrinkage Updation</h3>
            </td>
            <td style="float: right">
                <input type="button" id="BtnSave" value="Save" class="btnNew" style="margin-top: 20px;" />
                <img src="../../../images/excel_icon.jpg" id="ImgExcel" style="height: 28px; width: 31px; border-width: 0px; margin-top: 20px;" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <div id="tab-outer">
                    <ul id="tab-wrapper" style="padding-left: 0px;">
                        <li id="LIPending"><a href="#tab1">Pending</a></li>
                        <li id="LIAll"><a href="#tab2">All</a></li>
                    </ul>
                    <div id="tab-body">
                        <div id="tab1" style="margin-top: 5px;">
                            <table id="TblGroupGrid"></table>
                        </div>
                        <div id="tab2">
                            <table id="TblGroupGrid1"></table>
                        </div>

                    </div>
                </div>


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

