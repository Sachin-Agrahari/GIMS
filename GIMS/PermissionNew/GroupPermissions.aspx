<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GroupPermissions.aspx.cs" Inherits="Permission_GroupPermissions" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>

    <link href="../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../JS/CommnUserControl/jquery-ui.min.js"></script>
    <script src="../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <script src="../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <link href="../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = 'GroupPermissions.aspx';
        $(document).ready(function () {
            var GroupID = getUrlParameter('GroupID');
            var GroupName = getUrlParameter('GroupName');

            $('#HGroupID').val(GroupID);
            $('#HGroupName').val(GroupName);
            $('#LblGroupName').text(GroupName);
            BindPageName();
            BindGrid(0);
            $('#BtnSave').click(function () {

                var GridJdata = new Array();
                var idDetails = jQuery("#TblGroupGrid").getDataIDs();
                var Countj = 0;
                var PermissionIDs = '';
                var Status = '';
                if (idDetails.length > 0) {

                    for (var j = 0; j < idDetails.length; j++) {
                        var RowNo = idDetails[j];

                        var PermissionID = $('#TblGroupGrid').jqGrid('getCell', RowNo, 'PermissionID');
                        var StatusVal = ($('#CheckStatus-' + RowNo).prop('checked') == true ? 1 : 0);

                        PermissionIDs += PermissionID + ',';
                        Status += StatusVal + ',';
                    }
                }
                else {
                    alert('No Record to Save !');
                    return;

                }
                PermissionIDs = PermissionIDs.replace(/,\s*$/, "");
                Status = Status.replace(/,\s*$/, "");

                SaveRecord(PermissionIDs, Status);
            });
            $('#DDLPageName').change(function () {
                var PageID = $(this).find('option:selected').val();
                BindGrid(PageID);
            });
        });

        function BindPageName() {

            var GroupID = $('#HGroupID').val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPageName",
                contentType: "application/json; charset=utf-8",
                data: { GroupID: JSON.stringify(GroupID) },
                dataType: "json",
                success: function (response) {
                    var sou = response.d;

                    $.each(response.d, function () {
                        $('#DDLPageName').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                    });




                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function SaveRecord(PermissionIDs, Status) {
            var GroupID = $('#HGroupID').val();


            $.ajax({
                type: 'POST',
                url: URL + "/InsertGroup",
                data: "{PermissionIDs:" + JSON.stringify(PermissionIDs) +
                      ",Status:" + JSON.stringify(Status) +
                        ",GroupID:" + JSON.stringify(GroupID) +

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
        function BindGrid(PageID) {

            var GroupID = $('#HGroupID').val();
            var GroupName = $('#HGroupName').val();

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
                postData: { GroupID: GroupID, PageID: PageID },

                colNames: ['Permission Name', 'Permission Name', 'Status', ''],
                colModel: [

                            { name: 'PageName', index: 'PageName', align: 'left', sort: true, search: false, width: 200 },
                            { name: 'PermissionName', index: 'PermissionName', align: 'left', sort: true, search: false, width: 300 },
                            { name: 'Status', index: 'Status', align: 'center', sort: true, search: true, width: 40, formatter: ChkStatus },
                            { name: 'PermissionID', index: 'PermissionID', align: 'left', sort: true, search: false, width: 0, hidden: true },

                ],
                height: 400,
                width: 620,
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
        function ChkStatus(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.Status == 1)
                ChckedStatus = 'checked=checked';

            var Str = '<input type="checkbox" id="CheckStatus-' + options.rowId + '" ' + ChckedStatus + '';
            Str += 'title = "Check to select It..." />';
            return Str;
        }
        function OpenAddPermission(CurrRow) {
            var GroupID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'GroupID');
            URL = "GroupPermissions.aspx?GroupID=" + GroupID + "&GroupName=ADMIN";
            window.open(URL, 'popadd', 'width=600,height=500,left=200,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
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
        function getUrlParameter(name) {
            name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
            var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
            var results = regex.exec(location.search);
            return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
        };
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HGroupID" />
        <input type="hidden" id="HGroupName" />
        <div>
            <table style="width: 620px;">
                <tr>
                    <td>
                        <h3>Add/Manage Group Permissions</h3>
                    </td>
                    <td style="float: right">
                        <input type="button" id="BtnSave" value="Save" class="btnNew" />
                    </td>
                </tr>
                <tr>
                    <td>Group Name:
                        <label id="LblGroupName"></label>
                    </td>
                    <td style="float: right">Page Name :
                        <select id="DDLPageName"></select>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table id="TblGroupGrid"></table>
                    </td>
                </tr>
               
            </table>
        </div>
    </form>
</body>
</html>
