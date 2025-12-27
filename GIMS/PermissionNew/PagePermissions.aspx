<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PagePermissions.aspx.cs" Inherits="Permission_PagePermissions" %>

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
        var URL = 'PagePermissions.aspx';
        $(document).ready(function () {
            var PageID = getUrlParameter('PageID');
            var PageName = getUrlParameter('PageName');

            $('#HGroupID').val(PageID);
            $('#HGroupName').val(PageName);
            $('#LblPageName').text(PageName);

           // BindPageName();
            BindGrid(PageID);
            $('#BtnSave').click(function () {

                var GridJdata = new Array();
                var idDetails = jQuery("#TblGroupGrid").getDataIDs();
                var Countj = 0;
                var PermissionIDS = '';
                var PermissionNameS = '';
                if (idDetails.length > 0) {

                    for (var j = 0; j < idDetails.length; j++) {
                        var RowNo = idDetails[j];

                        var PermissionID = $('#TblGroupGrid').jqGrid('getCell', RowNo, 'PermissionID');
                        var PermissionName = $('#TxtPermissionName-' + RowNo).val();

                        PermissionIDS += PermissionID + ',';
                        PermissionNameS += PermissionName + ',';
                    }
                }
                else {
                    alert('No Record to Save !');
                    return;

                }
                PermissionIDS = PermissionIDS.replace(/,\s*$/, "");
                PermissionNameS = PermissionNameS.replace(/,\s*$/, "");

                SaveRecord(PermissionIDS, PermissionNameS);
            });
            $('#BtnAddNew').click(function () {
                GetDataForGrid(0,0);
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
        function SaveRecord(PermissionIDS, PermissionNameS) {
            var PageID = getUrlParameter('PageID');
   

            $.ajax({
                type: 'POST',
                url: URL + "/InsertGroup",
                data: "{PageID:" + JSON.stringify(PageID) +
                      ",PermissionIDs:" + JSON.stringify(PermissionIDS) +
                        ",PermissionNames:" + JSON.stringify(PermissionNameS) +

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
                postData: { PageID: PageID },

                colNames: ['Permission Name', 'Permission Name', '', 'Status', ''],
                colModel: [

                            { name: 'PageName', index: 'PageName', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'PermissionName', index: 'PermissionName', align: 'left', sort: true, search: false, width: 300, formatter: TxtPermissionName },
                            { name: 'DeletePer', index: 'DeletePer', align: 'center', sort: false, search: false, width: 200, formatter: ImgDeletePer },
                            { name: 'Status', index: 'Status', align: 'center', sort: true, search: true, width: 40, formatter: ChkStatus, hidden: true },
                            { name: 'PermissionID', index: 'PermissionID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                          

                ],
                height: 'auto',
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

        function TxtPermissionName(cellvalue, options, rowObject) {
            var Str = '<input type="text" id="TxtPermissionName-' + options.rowId + '" value="' + rowObject.PermissionName + '"';
            Str += ' style="width:99%;text-transform:uppercase" title = "Enter Permission Name here..." />';
            return Str;
        }
        function ChkStatus(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.Status == 1)
                ChckedStatus = 'checked=checked';

            var Str = '<input type="checkbox" id="CheckStatus-' + options.rowId + '" ' + ChckedStatus + '';
            Str += 'title = "Check to select It..." />';
            return Str;
        }
        function ImgDeletePer(cellvalue, options, rowObject) {
     
            var Str = '<img src="../images/Delete.gif"  id="ImgDeletePer' + options.rowId + '" title = "Click To Delete Permission"';
            Str += '  onclick="GetDataForGrid(1,' + options.rowId + ');" />';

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

                        "PermissionName":$('#TxtPermissionName-' + RowNo).val()
                       , "PageName": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'PageName')
                       , "Status": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'Status')
                    }

                    Countj += 1;

                }
                jQuery("#TblGroupGrid").jqGrid("clearGridData");

                LastIndex = idDetails.length;
            }
            if (DelFlag == 0) {

                GridJdata[LastIndex] = {
                    "PermissionName":""
                    , "PageName": ""
                    , "Status": '0'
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
                        <h3>Add/Manage Page Permissions</h3>
                    </td>
                    <td style="float: right">
                        <input type="button" id="BtnSave" value="Save" class="btnNew" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">Page Name:
                        <label id="LblPageName"></label>
                    </td>
                    <%--<td style="float: right">Page Name :
                        <select id="DDLPageName"></select>
                    </td>--%>
                </tr>
                <tr>
                    <td colspan="2">
                        <table id="TblGroupGrid"></table>
                    </td>
                </tr>
                 <tr>
                    <td style="float: right">
                      <input type="button" id="BtnAddNew" value="Add New" class="btnNew" />
                    </td>
                </tr>
               
            </table>
        </div>
    </form>
</body>
</html>
