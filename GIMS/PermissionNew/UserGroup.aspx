<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeFile="UserGroup.aspx.cs" Inherits="PermissionNew_UserGroup" %>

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
        var URL = 'UserGroup.aspx';
        $(document).ready(function () {

            $("#chkcodewise").change(function () {
                if($("#chkcodewise").prop("checked"))
                    $("#txtCodeWise").show();
                else
                    $("#txtCodeWise").hide();
            })
            $("#txtCodeWise").keypress(function (e) {
                if (e.charCode == 13) {
                    BindGrid();
                }
            });
            BindGrid();
            $('#BtnaddNew').on('click', function () {
                GetDataForGrid(0, 0);
            });
            $('#BtnSave').click(function () {

                var GridJdata = new Array();
                var idDetails = jQuery("#TblGroupGrid").getDataIDs();
                var Countj = 0;
                var GroupIDs = '';
                var GroupNames = '';
                if (idDetails.length > 0) {

                    for (var j = 0; j < idDetails.length; j++) {
                        var RowNo = idDetails[j];

                        var GroupID = $('#TblGroupGrid').jqGrid('getCell', RowNo, 'GroupID');
                        var GroupName = $('#TxtGroupName-' + RowNo).val();

                        GroupIDs += GroupID + ',';
                        GroupNames += GroupName + ',';
                    }
                }
                else {
                    alert('No Record to Save !');
                    return;

                }
                GroupIDs = GroupIDs.replace(/,\s*$/, "");
                GroupNames = GroupNames.replace(/,\s*$/, "");

                SaveRecord(GroupIDs, GroupNames);
            });
        });
        function SaveRecord(GroupIDs, GroupNames) {

            $.ajax({
                type: 'POST',
                url: URL + "/InsertGroup",
                data: "{GroupIDs:" + JSON.stringify(GroupIDs) +
                      ",GroupNames:" + JSON.stringify(GroupNames) +

                     "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var Ret = parseInt(response.d);
                    if (Ret > 0) {
                        alert('Record saved successfully !');
                    }
                },
                error: function (textStatus, errorThrown) {
                    alert('Something going wrong  !');
                }

            });
        }
        function BindGrid() {
            var Code = $('#txtCodeWise').text();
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
                postData: {Code:Code},

                colNames: ['User', '', 'Add Permissions',''],
                colModel: [
                            { name: 'User', index: 'User', align: 'left', sort: true, search: true, width: 200 },
                            { name: 'GroupName', index: 'GroupName', align: 'left', sort: true, search: true, width: 200 },
                            { name: 'AddPermission', index: 'AddPermission', align: 'center', sort: false, search: false, width: 200, formatter: AnchorAddPermission },
                            { name: 'GroupID', index: 'GroupID', align: 'left', sort: true, search: true, width: 0,hidden:true },

                ],
                height: '400',
                width: 650,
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
        function TxtGroupName(cellvalue, options, rowObject) {
            var Str = '<input type="text" id="TxtGroupName-' + options.rowId + '" value="' + rowObject.GroupName + '"';
            Str += ' style="width:99%;text-transform:uppercase" title = "Enter Group Name here..." />';
            return Str;
        }
        function AnchorAddPermission(cellvalue, options, rowObject) {
            var Str = '<a href="javascript:void(0);" id="AnchorAddPermission-' + options.rowId + '"';
            Str += ' title = "Click To add Permission" onclick= OpenAddPermission(' + options.rowId + ');>Add Permissions</a>';
            return Str;
        }
        function ImgDeletePer(cellvalue, options, rowObject) {
            var Str = '<img src="../images/Delete.gif"  id="ImgDeletePer' + options.rowId + '" title = "Click To Delete Permission"';
            Str += '  onclick="GetDataForGrid(1,' + options.rowId + ');" />';

            return Str;
        }
        function OpenAddPermission(CurrRow) {
            var User = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'User');
            var GroupID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'GroupID');

            var URL = "UserPermissions.aspx?UserName=" + User + "&GroupID=" + GroupID + "";
            window.open(URL, 'popadd', 'width=800,height=620,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
        }
        function GetDataForGrid(DelFlag, CurrRow) {
            var GridJdata = new Array();
            var LastIndex = 0;
            var idDetails = jQuery("#TblGroupGrid").getDataIDs();
            var Countj = 0;

            if (idDetails.length > 0) {

                for (var j = 0; j < idDetails.length; j++) {
                    var RowNo = idDetails[j];

                    if (DelFlag == 1) {
                        if (CurrRow == RowNo)
                            continue;
                    }

                    GridJdata[Countj] = {

                        "RowNumber": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'RowNumber')
                       , "GroupID": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'GroupID')
                       , "GroupName": $('#TxtGroupName-' + RowNo).val()
                    }

                    Countj += 1;

                }
                jQuery("#TblGroupGrid").jqGrid("clearGridData");

                LastIndex = idDetails.length;
            }
            if (DelFlag == 0) {

                GridJdata[LastIndex] = {
                    "RowNumber": (LastIndex + 1)
                    , "GroupID": 0
                    , "GroupName": ''
                }
            }

            var Reccount = 0;
            for (var i = 0; i < GridJdata.length; i++) {
                Reccount += 1;
                jQuery("#TblGroupGrid").jqGrid('addRowData', Reccount, GridJdata[i]);
            }

        }

    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table style="width: 600px;">
        <tr>
            <td>
                <h3>Add/Manage User Permissions </h3>
            </td>
            <td style="float: right">
                <input type="checkbox" id="chkcodewise" /> Code 
                <input type="text" id="txtCodeWise" style="display: none"  />
                <input type="button" id="BtnSave" value="Save" class="btnNew" style="display: none" />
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

