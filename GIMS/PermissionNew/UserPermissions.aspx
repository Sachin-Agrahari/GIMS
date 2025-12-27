<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserPermissions.aspx.cs" Inherits="PermissionNew_UserPermissions" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>

    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

<%--    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/jquery-ui.min.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>--%>



    <script type="text/javascript">
        var URL = 'UserPermissions.aspx';
        $(document).ready(function () {
            var GroupID = getUrlParameter('GroupID');
            var UserName = getUrlParameter('UserName');

            $('#HGroupID').val(GroupID);
            $('#HuserName').val(UserName);
            $('#LblUserName').text(UserName);

            BindGroupName();
            BindGrid(GroupID);

            $('#btnAddMenuLocation').on('click', function () {
                var CurrRow = $("#DialogMenuWiseLocation").data('CurrRow');

                var AllPremises = ' ';
                $("input:checkbox[name=MnuLocation]:checked").each(function () {
                    AllPremises += $(this).val() + ',';
                });
                AllPremises = AllPremises.replace(/,\s*$/, "");
                $('#TblGroupGrid').jqGrid('setCell', CurrRow, 'PremisesIDs', AllPremises);

                $("#DialogMenuWiseLocation").dialog('close');
            });

            $('#BtnSave').click(function () {

                var GridJdata = new Array();
                var idDetails = jQuery("#TblGroupGrid").getDataIDs();
                var Countj = 0;
                var PermissionIDs = '';
                var Status = '';
                var strPrem = '';
                if (idDetails.length > 0) {
                 
                    for (var j = 0; j < idDetails.length; j++) {
                        var RowNo = idDetails[j];
                        //var Premiseswise = '';
                        //var PermissionID = $('#TblGroupGrid').jqGrid('getCell', RowNo, 'PermissionID');
                        //var Premiseswise = $('#TblGroupGrid').jqGrid('getCell', RowNo, 'PremisesIDs');
                        //var StatusVal = ($('#ChkStatus-' + RowNo).prop('checked') == true ? 1 : 0);

                      

                        GridJdata[Countj] = {
                            "PermissionID": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'PermissionID')
                          , "PremisesIds": $('#TblGroupGrid').jqGrid('getCell', RowNo, 'PremisesIDs')
                          , "Status":($('#ChkStatus-' + RowNo).prop('checked') == true ? 1 : 0)
                        }

                        Countj += 1;


                        //if ($('#ChkUNIT225-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT225-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT236-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT236-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT506-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT506-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT208-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT208-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT239-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT239-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT193-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT193-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT192-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT192-' + RowNo).val() + '/';

                        //if ($('#ChkUNITB34-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNITB34-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT22-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT22-' + RowNo).val() + '/';

                        //if ($('#ChkUNITHFDIV198-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNITHFDIV198-' + RowNo).val() + '/';

                        //if ($('#ChkUNITMAYAPURI-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNITMAYAPURI-' + RowNo).val() + '/';

                        //if ($('#ChkUNITMANESAR-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNITMANESAR-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT165-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT165-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT411-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT411-' + RowNo).val() + '/';

                        //if ($('#ChkUNIT389-' + RowNo).prop('checked'))
                        //    Premiseswise += $('#ChkUNIT389-' + RowNo).val() + '/';


                        //PermissionIDs += PermissionID + ',';
                        //Status += StatusVal + ',';
                        //strPrem += Premiseswise + ',';
                    }
                }
                else {
                    alert('No Record to Save !');
                    return;

                }
                SaveRecord(GridJdata);
                //PermissionIDs = PermissionIDs.replace(/,\s*$/, "");
                //Status = Status.replace(/,\s*$/, "");
                //strPrem = strPrem.replace(/,\s*$/, "");

                //SaveRecord(PermissionIDs, Status, strPrem);
            });
            $('#DDLPageName').change(function () {
                var GroupID = $(this).find('option:selected').val();
                BindGrid(GroupID);
            });

        });

        function BindGroupName() {

            var GroupID = $('#HGroupID').val();
            var UserName = $('#HuserName').val();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindGroupName",
                contentType: "application/json; charset=utf-8",
                data: { GroupID: JSON.stringify(GroupID), UserName: JSON.stringify(UserName) },
                dataType: "json",
                success: function (response) {
                    var sou = response.d;

                    $.each(response.d, function () {
                        $('#DDLPageName').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));

                    });
                    $('#DDLPageName').val(GroupID).find('selected', 'selected');
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        //function SaveRecord(PermissionIDs, Status, strPrem) {       
        function SaveRecord(GridJdata) {
            var GroupID = $('#HGroupID').val();
            var UserName = $('#HuserName').val();
            GroupID = $('#DDLPageName').find('option:selected').val();

            $.ajax({
                type: 'POST',
                url: URL + "/InsertGroup",
                data: "{UserName:" + JSON.stringify(UserName) +
                      ",GroupName:" + JSON.stringify(GroupID) +
                        ",GridJdata:" + JSON.stringify(GridJdata) +       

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
        function BindGrid(GroupID) {
            var UserName = $('#HuserName').val();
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
                postData: { GroupID: GroupID, UserName: UserName },
                //, 'UNIT-225', 'UNIT-236', '506', '208', 'UNIT-239', 'UNIT-193', 'UNIT-192', 'B-34',
                //'2/2', 'H.F. DIV-198', 'MAYAPURI', 'UNIT-MANESAR', 'UNIT-165', 'UNIT-411', 'UNIT-389'
                colNames: ['Page Name', 'Permission Name', 'Status', '', 'Premises', ''],
                colModel: [

                            { name: 'PageName', index: 'PageName', align: 'left', sort: true, search: false, width: 200 },
                            { name: 'PermissionName', index: 'PermissionName', align: 'left', sort: true, search: false, width: 250 },
                            { name: 'Status', index: 'Status', align: 'center', sort: true, search: false, width: 40, formatter: ChkStatus },
                            { name: 'PermissionID', index: 'PermissionID', align: 'left', sort: true, search: false, width: 0, hidden: true },
                            { name: 'MenuWisePremises', index: 'MenuWisePremises', width: 100, align: 'center', sortable: false, search: false, formatter: MenuWisePremises },
                            //{ name: 'UNIT225', index: 'UNIT225', align: 'center', sort: true, search: false, width: 50, formatter: ChkUNIT225 },
                            //{ name: 'UNIT236', index: 'UNIT236', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT236 },
                            //{ name: 'UNIT506', index: 'UNIT506', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT506 },
                            //{ name: 'UNIT208', index: 'UNIT208', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT208 },
                            //{ name: 'UNIT239', index: 'UNIT239', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT239 },
                            //{ name: 'UNIT193', index: 'UNIT193', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT193 },
                            //{ name: 'UNIT192', index: 'UNIT192', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT192 },
                            //{ name: 'UNITB34', index: 'UNITB34', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNITB34 },
                            //{ name: 'UNIT22', index: 'UNIT22', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT22 },
                            //{ name: 'UNITHFDIV198', index: 'UNITHFDIV198', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNITHFDIV198 },
                            //{ name: 'UNITMAYAPURI', index: 'UNITMAYAPURI', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNITMAYAPURI },
                            //{ name: 'UNITMANESAR', index: 'UNITMANESAR', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNITMANESAR },
                            //{ name: 'UNIT165', index: 'UNIT165', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT165 },
                            //{ name: 'UNIT411', index: 'UNIT411', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT411 },
                            //{ name: 'UNIT389', index: 'UNIT389', align: 'center', sort: true, search: false, width: 55, formatter: ChkUNIT389 },
                            { name: 'PremisesIDs', index: 'PremisesIDs', align: 'left', sort: true, search: false, width: 0, hidden: true },
                ],
                height: 400,
                width: 750,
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
        function MenuWisePremises(cellvalue, options, rowObject) {
            var CheckedStatus = "";
            if (rowObject.CountPremises > 0)
                CheckedStatus = "checked=checked";

            return '<input type="checkbox" id="ChkMenuWisePremises-' + options.rowId + '" ' + CheckedStatus + '  onchange="MenuchagePremises(' + options.rowId + ')" title="Menu Wise Premises Rights">';
        }

        function MenuchagePremises(CurrRow) {
            var PageName = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'PageName');
            var PermissionID = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'PermissionID');
            var PermissionName = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'PermissionName');
            //var CountPremises = $('#TblGroupGrid').jqGrid('getCell', CurrRow, 'CountPremises');
            //if (CountPremises > 0)
            //    $('#ChkMenuWisePremises-' + CurrRow).prop('checked', true);
            //else
            //    $('#ChkMenuWisePremises-' + CurrRow).prop('checked', false);
            var UserName = $('#HuserName').val();
            // var UserId = $("#DDLUser").igCombo('value');
            //if (UserId.length > 0) {
            BindMenuwiseLocation(UserName, PageName, PermissionName);
            //}
            //else {
            //    BindMenuwiseLocation(0, MenuId);
            //}

            $("#DialogMenuWiseLocation").data('CurrRow', CurrRow);

            $("#DialogMenuWiseLocation").dialog({
                width: 800,
                height: 500,
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 'center'],
                title: "Location Permission",
                close: function () {
                    var CurrRow = $('#DialogMenuWiseLocation').data('CurrRow');

                    var checklen = $('input[name="MnuLocation"]:checked').length;
                    if (checklen > 0) {
                        $("#ChkMenuWisePremises-" + CurrRow).prop('checked', true);
                    }
                    else {
                        $("#ChkMenuWisePremises-" + CurrRow).prop('checked', false);
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");
        }

        function BindMenuwiseLocation(UserName, PageName, PermissionName) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindMenuWiseLocation",
                contentType: "application/json; charset=utf-8",
                data: { User: JSON.stringify(UserName), PageName: JSON.stringify(PageName), PermissionName: JSON.stringify(PermissionName) },
                dataType: "json",
                success: function (response) {
                    $('#TBlMenuWiseLocation').html('');
                    var str = "";
                    var Count = 1;
                    //  $('#ChkPremises').prop('checked', false);

                    var CountTD = 1;
                    $.each(response.d, function () {
                        var ActiveStatus = "";


                        if (CountTD == 1)
                            str += "<tr>";

                        if (this.Active == 1) {
                            ActiveStatus = "checked=checked";
                            //  $('#ChkPremises').prop('checked', true);
                        }

                        if (CountTD < 4) {

                            str += "<td>";
                            str += "<label class='CMnuLocation'><input type='checkbox'  id='ChkMnuLocation-" + Count + "' " + ActiveStatus + "   name='MnuLocation' value=" + this.DataId + "  />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"
                            str += "</td>";
                        }
                        else {

                            str += "<td>";
                            str += "<label class='CMnuLocation'><input type='checkbox'  id='ChkMnuLocation-" + Count + "' " + ActiveStatus + "  name='MnuLocation' value=" + this.DataId + " />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"
                            str += "</td>";

                            str += "</tr>";
                            CountTD = 0;
                        }

                        CountTD++;
                        Count += 1;
                    });

                    $('#TBlMenuWiseLocation').append(str);

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function ChkStatus(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.Status == 1)
                ChckedStatus = "checked=checked";

            var Str = '<input type="checkbox" id="ChkStatus-' + options.rowId + '" ' + ChckedStatus + '';
            Str += ' title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT225(cellvalue, options, rowObject) {
            var ChckedStatus = '';

            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-225']) > -1)
                ChckedStatus = 'checked=checked';

            var Str = '<input type="checkbox" id="ChkUNIT225-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-225'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT236(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-236']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT236-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-236'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT506(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['506']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT506-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['506'] + '" ';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT208(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['208']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT208-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['208'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT239(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-239']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT239-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-239'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT193(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-193']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT193-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-193'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT192(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-192']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT192-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-192'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNITB34(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['B-34']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNITB34-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['B-34'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT22(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['2/2']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT22-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['2/2'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNITHFDIV198(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['HFDIV-198']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNITHFDIV198-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['HFDIV-198'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNITMAYAPURI(cellvalue, options, rowObject) {
            var ChckedStatus = '';

            if (rowObject.PremisesIDs.indexOf(rowObject['MAYAPURI']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNITMAYAPURI-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['MAYAPURI'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNITMANESAR(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-MANESAR']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNITMANESAR-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-MANESAR'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT165(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-165']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT165-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-165'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT411(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-411']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT411-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-411'] + '"';
            Str += 'title = "Check to select It..." />';

            return Str;
        }
        function ChkUNIT389(cellvalue, options, rowObject) {
            var ChckedStatus = '';
            if (rowObject.PremisesIDs.indexOf(rowObject['UNIT-389']) > -1)
                ChckedStatus = 'checked=checked';
            var Str = '<input type="checkbox" id="ChkUNIT389-' + options.rowId + '" ' + ChckedStatus + ' value="' + rowObject['UNIT-389'] + '"';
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
        <input type="hidden" id="HuserName" />
        <div>
            <table style="width: 620px;">
                <tr>
                    <td>
                        <h3>Add/Manage User Permissions</h3>
                    </td>
                    <td style="float: right">
                        <input type="button" id="BtnSave" value="Save" class="btnNew" />
                    </td>
                </tr>
                <tr>
                    <td>User Name:
                        <label id="LblUserName"></label>
                    </td>
                    <td style="float: right">Group Name :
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

        <div id="DialogMenuWiseLocation" style="display: none">
            <table style="width: 100%;">
                <tr>
                    <td>
                        <table id="TBlMenuWiseLocation"></table>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;
                    </td>
                </tr>

                <tr>
                    <td align="center">
                        <input type="button" id="btnAddMenuLocation" value="Add" class="btn" />
                    </td>
                </tr>
            </table>
        </div>

    </form>
</body>
</html>
