<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Approval_TaskApproval" Codebehind="TaskApproval.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = "TaskApproval.aspx";

        function OnLoadCallMethod(TaskID) {

            $("#hdTaskID").val(TaskID);

            BindGrid(TaskID);

            $('#BtnApproved').click(function () {

                var TaskID = $('#hdTaskID').val();

                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRecord",
                    data: "{GridJdata:" + JSON.stringify(GetGridDetailDataForSave()) + ",TaskID:" + TaskID + "}",

                    enctype: 'multipart/form-data',
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        var Success = response.d;

                        // if (parseInt(Success) > 0) {
                        alert('Record Saved successfully ! ');
                        BindGrid();
                        // }

                    }
                });
            })


        }

        function checkboxFormatter(cellvalue, options, rowObject) {
            return '<input type="checkbox" id="ckb-' + options.rowId + '"  class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
        }

        function BindGrid(TaskID) {

            $('#GridOrderStatus').jqGrid('GridUnload')
            $("#GridOrderStatus").jqGrid({
                url: URL + "/BindmainGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { TaskID: JSON.stringify(TaskID) },
                colNames: ['', 'Task', 'Buyer', 'From Style', 'Key#', 'To Style', '', '',''],
                colModel: [
                                {
                                    name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false
                                    , edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }
                                    , formatter: checkboxFormatter, sortable: false
                                },
                                { name: 'View_MenuName', index: 'View_MenuName', align: 'left', width: 200 },
                                { name: 'Name', index: 'Name', align: 'left', width: 150 },
                                { name: 'FromStyle', index: 'FromStyle', align: 'left', width: 150 },
                                { name: 'FromKeynumber', index: 'FromKeynumber', align: 'left', width: 60 },
                                { name: 'ToStyle', index: 'ToStyle', align: 'left', width: 150 },
                                { name: 'FromStyleID', index: 'FromStyleID', align: 'left', width: 70, hidden: true },
                                { name: 'ToStyleID', index: 'ToStyleID', align: 'left', width: 70, hidden: true },
                                { name: 'TaskRowID', index: 'TaskRowID', align: 'left', width: 70, hidden: true }
                ],
                pager: '#GridOrderStatusPagging',
                viewrecords: true,
                height: 300,
                width: 900,
                rowNum: 1000,
                sortorder: 'desc',
                multiSearch: true,
                shrinkToFit: false,
                cmTemplate: { sortable: false },
                gridview: true,
                footerrow: true,
                loadComplete: function () {

                    //$('.DDate').datepicker({
                    //    dateFormat: 'dd-M-yy',
                    //    minDate: 0,
                    //});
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

        function GetGridDetailDataForSave() {

            var idDetails = jQuery("#GridOrderStatus").getDataIDs();
            var GridJdata = new Array();
            var Arrindex = 0;

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                if ($('#ckb-' + CurrRow).is(":checked") == true) {
                    GridJdata[Arrindex] = {
                        "Key_number": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'Key_number')
                        , "FromStyleID": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'FromStyleID')
                        , "ToStyleID": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'ToStyleID')
                        , "TaskRowID": $('#GridOrderStatus').jqGrid('getCell', CurrRow, 'TaskRowID')
                    }
                    Arrindex += 1;
                }
            }

            return GridJdata;
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <input id="hdTaskID" type="hidden" />
        <table style="width: 90%">
            <tr>
                <td></td>
                <td style="text-align: right;">
                   <input type="button" id="BtnApproved" class="btnNew" value="Approve" title="Approve.." style="width: 80px;" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table id="GridOrderStatus"></table>
                    <div id="GridOrderStatusPagging"></div>
                </td>
            </tr>
        </table>

    </div>
</asp:Content>

