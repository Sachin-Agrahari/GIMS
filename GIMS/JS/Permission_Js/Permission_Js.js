var URL = "User_Right.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;

$(document).ready(function () {
    $('#ChkPadsUsers').change(function () {
        BindUser();
    });
    $("#DDLUser").igCombo({ dataSource: null, width: 250, height: 28, dropDownWidth: 300, dropDownHeight: 28, });
    BindUser();
    BindDefaultMenu();
    BindParentPage();
    $("#ChkPremises").change(function () {
        var checklen = $('input[name="Location"]:checked').length;
        if (checklen > 0) {
            $("#ChkPremises").prop('checked', true);
        }

        OpenLocationPopup();
    });
    $(document).delegate("#DDLUser", "igcomboselectionchanged", function (evt, ui) {
        var UserId = $("#DDLUser").igCombo('value');
        var UserName = $("#DDLUser").igCombo('text');
        var RightsType = $('#ddl_RightsType').find('option:selected').val();
        var ParentsMenu = "0";//$('#ddl_ParentPage').igCombo('value');

        if (UserId.length > 0) {
            BindLocation(UserId, UserName);
            BindGrid(UserId, UserName, RightsType, ParentsMenu);
        }
        else {
            BindLocation(0, '');
            BindGrid(0, '', '', '');
        }


    });    
    BindGrid(1019, 'developer', '', '0');
    setTimeout(function () {
        BindLocation(1019, '');
    }, 1200);
    $('#btnAddLocation').on('click', function () {
        $("#DialogLocation").dialog('close');
    });
    $('#btnAddMenuLocation').on('click', function () {
        var CurrRow = $("#DialogMenuWiseLocation").data('CurrRow');

        var AllPremises = ' ';
        $("input:checkbox[name=MnuLocation]:checked").each(function () {
            AllPremises += $(this).val() + ',';
        });
        AllPremises = AllPremises.replace(/,\s*$/, "");
        $('#TblPermission').jqGrid('setCell', CurrRow, 'AllPremisesRights', AllPremises);

        $("#DialogMenuWiseLocation").dialog('close');
    });
    $('#btnSubRepoprt').on('click', function () {
        var CurrRow = $("#DialogSubReport").data('CurrRow');

        var AllSubFOrms = ' ';
        $("input:checkbox[name=subForm]:checked").each(function () {
            AllSubFOrms += $(this).val() + ',';
        });
        AllSubFOrms = AllSubFOrms.replace(/,\s*$/, "");

        $('#TblPermission').jqGrid('setCell', CurrRow, 'AllSubReportRights', AllSubFOrms);
        $('#DialogSubReport').dialog('close');
    });
    $('#Btnsubmit').on('click', function () {
        var UserId = $("#DDLUser").igCombo('value');

        var DefaultPage = $("#DDLDefaultPage").igCombo('value');

        if (UserId.length <= 0) {
            alert('Please select User !');
            return;
        }
        if (DefaultPage.length <= 0) {
            alert('Please select default page !');
            return;
        }


        $("#DvConfirm").dialog({
            width: 300,
            height: 150,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            title: "Confirmation",
            buttons: {
                "Save": function () {
                    SaveMainData();
                    $(this).dialog("close");
                },
                "Cancel": function () {
                    $(this).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");



    });
    $('#ChkCopyRights').on('change', function () {

        $("#DialogCopyRightsUser").dialog({
            width: 330,
            height: 200,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
            title: "Copy Rights",
            buttons: {
                "Copy": function () {
                    CopyRights();
                    $(this).dialog("close");
                },
                "Close": function () {
                    $(this).dialog("close");
                }
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");
    });
    $(document).delegate("#ddl_ParentPage", "igcomboselectionchanged", function (evt, ui) {
        var UserId = $("#DDLUser").igCombo('value');
        var UserName = $("#DDLUser").igCombo('text');
        var RightsType = $('#ddl_RightsType').find('option:selected').val();
        var ParentsMenu = $('#ddl_ParentPage').igCombo('value');

        if (ParentsMenu.length == 0)
            ParentsMenu = 0;

        if (UserId.length > 0) {
            BindGrid(UserId, UserName, RightsType, ParentsMenu);
        }
        else {       
            BindGrid(0, '', '', '');
        }


    });
});
function SaveMainData() {
    var UserId = $("#DDLUser").igCombo('value');
    var DefaultPage = $("#DDLDefaultPage").igCombo('value');

    var UserName = $("#DDLUser").igCombo('text');
    var RightsType = $('#ddl_RightsType').find('option:selected').val();
    var ParentsMenu = "0";//$('#ddl_ParentPage').igCombo('value');


    var GridMaindata = GetGridJsonData();

    var AllMainLocation = '',AllMainselectedLoc="";
    $("input:checkbox[name=Location]").each(function () {
        if ($(this).prop('checked')) {
            AllMainLocation += $(this).val() + '~1' + ',';
            AllMainselectedLoc += $(this).val() + ',';
        }
        else {
            AllMainLocation += $(this).val() + '~0' + ',';
        }
    });
    AllMainLocation = AllMainLocation.replace(/,\s*$/, "");

    AllMainselectedLoc = AllMainselectedLoc.replace(/,\s*$/, "");

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
              ",UserId:" + JSON.stringify(UserId) +
              ",UserName:" + JSON.stringify(UserName) +
              ",AllMainLocation:" + JSON.stringify(AllMainLocation) +
                ",AllMainselectedLoc:" + JSON.stringify(AllMainselectedLoc) +
              ",DefaultPage:" + JSON.stringify(DefaultPage) +
             "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var Ret = parseInt(response.d);
            if (Ret > 0) {
                alert('Permission has been granted !');
                BindGrid(UserId, UserName, RightsType, ParentsMenu);
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}
function GetGridJsonData() {

    var GridJdata = new Array();
    var idDetails = jQuery("#TblPermission").getDataIDs();

    var Countarr = 0;
    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        GridJdata[Countarr] = {

            "MenuId": $('#TblPermission').jqGrid('getCell', CurrRow, 'MenuId')
            , "AllPremisesRights": $('#TblPermission').jqGrid('getCell', CurrRow, 'AllPremisesRights')
            , "AllSubReportRights": $('#TblPermission').jqGrid('getCell', CurrRow, 'AllSubReportRights')
            , "MenuSelect": ($('#ChkMenuSelect-' + CurrRow).prop('checked') == true ? 1 : 0)

        }
        Countarr += 1;
    }


    return GridJdata;
}
function BindUser() {
    var PadsUsers = ($('#ChkPadsUsers').prop('checked') == true ? 1 : 0);

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindUser",
        contentType: "application/json; charset=utf-8",
        data: { PadsUsers: JSON.stringify(PadsUsers) },
        dataType: "json",
        success: function (response) {
            var sou = response.d;

            $("#DDLUser").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 300,
                dropDownHeight: 28,
                textKey: "DataValue",
                valueKey: "DataId",
                // virtualization: false,
                //   headerTemplate: headTemplate,
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                locale: { placeHolder: ("Select User Name "), noMatchFoundText: "Data selection Incorrect" },
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                }
            });

            $("#DvOldUserName").igCombo({
                dataSource: sou,
                width: 250,
                height: 28,
                dropDownWidth: 300,
                dropDownHeight: 30,
                textKey: "DataValue",
                valueKey: "DataId",
                visibleItemsCount: 10,
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                locale: { placeHolder: ("Select Old User Name "), noMatchFoundText: "Data selection Incorrect" },
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                }
            });

            $("#DDLUser").igCombo('value', 1019);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindDefaultMenu() {


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDefaultPage",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {
            var sou = response.d;

            $("#DDLDefaultPage").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 300,
                dropDownHeight: 28,
                textKey: "DataValue",
                valueKey: "DataId",
                // virtualization: false,
                //   headerTemplate: headTemplate,
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                locale: { placeHolder: ("Select Default Page "), noMatchFoundText: "Data selection Incorrect" },
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                }
            });


            //$('#DDLDefaultPage').html('');
            //$('#DDLDefaultPage').append($("<option></option>").attr("value", 0).text('-Select-'));
            //$.each(response.d, function () {
            //    $('#DDLDefaultPage').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
            //});

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindParentPage() {

    var RightType = $('#ddl_RightsType').find('option:selected').val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindParentPage",
        contentType: "application/json; charset=utf-8",
        data: { RightType: JSON.stringify(RightType) },

        dataType: "json",
        success: function (response) {
            var sou = response.d;

            $("#ddl_ParentPage").igCombo({
                dataSource: sou,
                width: 150,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 28,
                textKey: "DataValue",
                valueKey: "DataId",
                // virtualization: false,
                //   headerTemplate: headTemplate,
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                locale: { placeHolder: ("Select Parent Page "), noMatchFoundText: "Data selection Incorrect" },
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                }
            });



        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindLocation(UserId, UserName) {
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindLocation",
        contentType: "application/json; charset=utf-8",
        data: { UserId: JSON.stringify(UserId) },
        dataType: "json",
        success: function (response) {
            $('#TBlLocation').html('');
            var str = "";
            var Count = 1;
            $('#ChkPremises').prop('checked', false);

            var CountTD = 1;
            var DefaultPageID = 0;
            $.each(response.d, function () {
                var ActiveStatus = "";
                DefaultPageID = this.DefaultPageID;

                if (CountTD == 1)
                    str += "<tr>";

                if (this.Active == 1) {
                    ActiveStatus = "checked=checked";
                    $('#ChkPremises').prop('checked', true);
                }

                if (CountTD < 3) {

                    str += "<td>";
                    str += "<label class='CLocation'><input type='checkbox'  id='ChkLocation-" + Count + "' " + ActiveStatus + "   name='Location' value=" + this.DataId + " onchange='CheckLocation(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"
                    str += "</td>";
                }
                else {

                    str += "<td>";
                    str += "<label class='CLocation'><input type='checkbox'  id='ChkLocation-" + Count + "' " + ActiveStatus + "  name='Location' value=" + this.DataId + " onchange='CheckLocation(0);' />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"
                    str += "</td>";

                    str += "</tr>";
                    CountTD = 0;
                }


                CountTD++;
                Count += 1;
            });
            
            $('#DDLDefaultPage').igCombo('value', DefaultPageID);

            $('#TBlLocation').append(str);

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindMenuwiseLocation(UserId, MenuId) {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindMenuWiseLocation",
        contentType: "application/json; charset=utf-8",
        data: { UserId: JSON.stringify(UserId), MenuId: JSON.stringify(MenuId) },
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
function OpenLocationPopup() {
    $("#DialogLocation").dialog({
        width: 500,
        height: 530,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        title: "Location Permission",
        close: function () {
            var checklen = $('input[name="Location"]:checked').length;
            if (checklen > 0) {
                $("#ChkPremises").prop('checked', true);
            }
            else {
                $("#ChkPremises").prop('checked', false);
            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");

}
function BindGroupGrid(UserId) {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGrid1",
        contentType: "application/json; charset=utf-8",
        data: { UserId: UserId },
        dataType: "json",
        success: function (response) {
            //  var topicjson = response.d;

            var topicjson = {
                "response": response.d
            },
                grid;

            grid = jQuery("#TblPermission");
            grid.jqGrid({
                datastr: topicjson,
                datatype: "jsonstring",
                height: "auto",
                loadui: "disable",
                loadonce: true,
                colNames: ['Menu', 'Select', 'Premises', 'Sub Rights', '', '', '', '', '', ''],
                colModel: [
                    { name: "Menu_Name", width: 250, resizable: false },
                    { name: 'MenuSelect', index: 'MenuSelect', width: 100, align: 'center', sortable: false, search: false, formatter: MenuSelect },
                    { name: 'MenuWisePremises', index: 'MenuWisePremises', width: 100, align: 'center', sortable: false, search: false, formatter: MenuWisePremises },
                    { name: 'SubReportRights', index: 'SubReportRights', width: 100, align: 'center', sortable: false, search: false, formatter: SubReportRights },
                    { name: 'MenuId', index: 'MenuId', align: 'left', sort: true, hidden: true },
                    { name: 'CountPremises', index: 'CountPremises', align: 'left', sort: true, hidden: true },
                    { name: 'CountSubPage', index: 'CountSubPage', align: 'left', sort: true, hidden: true },
                    { name: 'AllPremisesRights', index: 'AllPremisesRights', align: 'left', sort: true, hidden: true },
                    { name: 'AllSubReportRights', index: 'AllSubReportRights', align: 'left', sort: true, hidden: true },
                    { name: 'View_Page', index: 'View_Page', align: 'left', sort: true, hidden: true },
                ],
                treeGrid: true,
                treeGridModel: "adjacency",
                caption: "jqGrid Demos",
                ExpandColumn: "elementName",
                //autowidth: true,
                //width: 180,
                rowNum: 10000,
                //ExpandColClick: true,
                treeIcons: { leaf: 'ui-icon-document-b' },
                jsonReader: {
                    repeatitems: false,
                    root: "response"
                }
            });



        }
    });

    return;
}
function BindGrid(UserId, UserName, RightsType, ParentsMenu) {

    $('#TblPermission').jqGrid('GridUnload');
    $("#TblPermission").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            UserId: UserId, UserName: UserName, RightsType: RightsType, ParentsMenu: ParentsMenu
        },

        colNames: ['Menu', 'Select', 'Premises', 'Sub Rights', 'Accessory/Fabric','Local/imported', '', '', '', '', '', ''],
        colModel: [
                    { name: 'Menu_Name', index: 'Menu_Name', align: 'left', sort: true, search: true, width: 500 },
                    { name: 'MenuSelect', index: 'MenuSelect', width: 100, align: 'center', sortable: false, search: false, formatter: MenuSelect },
                    { name: 'MenuWisePremises', index: 'MenuWisePremises', width: 100, align: 'center', sortable: false, search: false, hidden: true, formatter: MenuWisePremises },
                    { name: 'SubReportRights', index: 'SubReportRights', width: 100, align: 'center', sortable: false, search: false, formatter: SubReportRights },
                    { name: 'Accessory/Fabric', index: 'Accessory/Fabric', width: 250, align: 'center', sortable: false, search: false },
                    { name: 'Local/imported', index: 'Local/imported', width: 150, align: 'center', sortable: false, search: false },

                    { name: 'MenuId', index: 'MenuId', align: 'left', sort: true, hidden: true },
                    { name: 'CountPremises', index: 'CountPremises', align: 'left', sort: true, hidden: true },
                    { name: 'CountSubPage', index: 'CountSubPage', align: 'left', sort: true, hidden: true },
                    { name: 'AllPremisesRights', index: 'AllPremisesRights', align: 'left', sort: true, hidden: true },
                    { name: 'AllSubReportRights', index: 'AllSubReportRights', align: 'left', sort: true, hidden: true },
                    { name: 'View_Page', index: 'View_Page', align: 'left', sort: true, hidden: true },
        ],
        height: 500,
        autowidth: 1000,
        width:1200,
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


    $("#TblPermission").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
}
function MenuSelect(cellvalue, options, rowObject) {
    var Checkstr = "";
    if (rowObject.View_Page == "1")
        Checkstr = "Checked=checked";

    return '<input type="checkbox" id="ChkMenuSelect-' + options.rowId + '" ' + Checkstr + ' title="Select For rights">';
}
function MenuWisePremises(cellvalue, options, rowObject) {
    var CheckedStatus = "";
    if (rowObject.CountPremises > 0)
        CheckedStatus = "checked=checked";

    return '<input type="checkbox" id="ChkMenuWisePremises-' + options.rowId + '" ' + CheckedStatus + '  onchange="MenuchagePremises(' + options.rowId + ')" title="Menu Wise Premises Rights">';
}
function SubReportRights(cellvalue, options, rowObject) {
    var CheckedSubReport = "";
    if (rowObject.CountSubPage > 0)
        CheckedSubReport = "checked=checked";
    var Str = '<img src="../../images/details_open.png" style="width: 15px;height: 15px;padding-right: 30px;" title="Add Sub rights"';
    Str += ' onclick="OpenSubFormadd(' + options.rowId + ');">';
    Str += '<input type="checkbox" id="ChkSubReportRights-' + options.rowId + '" ' + CheckedSubReport + ' onchange="SubReportChange(' + options.rowId + ')" title="Sub Rights for Seleted Menu">';

    return Str;
}
function MenuchagePremises(CurrRow) {
    var MenuId = $('#TblPermission').jqGrid('getCell', CurrRow, 'MenuId');
    var CountPremises = $('#TblPermission').jqGrid('getCell', CurrRow, 'CountPremises');
    if (CountPremises > 0)
        $('#ChkMenuWisePremises-' + CurrRow).prop('checked', true);
    else
        $('#ChkMenuWisePremises-' + CurrRow).prop('checked', false);

    var UserId = $("#DDLUser").igCombo('value');
    if (UserId.length > 0) {
        BindMenuwiseLocation(UserId, MenuId);
    }
    else {
        BindMenuwiseLocation(0, MenuId);
    }

    $("#DialogMenuWiseLocation").data('CurrRow', CurrRow);

    $("#DialogMenuWiseLocation").dialog({
        width: 330,
        height: 390,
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
function SubReportChange(CurrRow) {
    $("#DialogSubReport").data('CurrRow', CurrRow);

    var CountSubPage = $('#TblPermission').jqGrid('getCell', CurrRow, 'CountSubPage');
    if (CountSubPage > 0)
        $('#ChkSubReportRights-' + CurrRow).prop('checked', true);
    else
        $('#ChkSubReportRights-' + CurrRow).prop('checked', false);
    var MenuId = $('#TblPermission').jqGrid('getCell', CurrRow, 'MenuId');
    var UserId = $("#DDLUser").igCombo('value');
    var UserName = $("#DDLUser").igCombo('text');

    if (UserId.length > 0) {
        BindSubForms(UserId, UserName, MenuId);
    }
    else {
        BindSubForms(0, '', MenuId);
    }


}
function BindSubForms(UserId, UserName, MenuId) {
    var SubreportCnt = 0;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindSubReports",
        contentType: "application/json; charset=utf-8",
        data: { UserId: JSON.stringify(UserId), UserName: JSON.stringify(UserName), MenuId: JSON.stringify(MenuId) },
        dataType: "json",
        success: function (response) {
            $('#TBlSubReport').html('');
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
                SubreportCnt++;

                if (CountTD < 2) {

                    str += "<td>";
                    str += "<label class='CMnuLocation'><input type='checkbox'  id='ChkSubform-" + Count + "' " + ActiveStatus + "   name='subForm' value=" + this.DataId + "  />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"
                    str += "</td>";
                }
                else {

                    str += "<td>";
                    str += "<label class='CMnuLocation'><input type='checkbox'  id='ChkSubform-" + Count + "' " + ActiveStatus + "  name='subForm' value=" + this.DataId + " />&nbsp;&nbsp;&nbsp" + this.DataValue + "</label>"
                    str += "</td>";

                    str += "</tr>";
                    CountTD = 0;
                }

                CountTD++;
                Count += 1;
            });

            $('#TBlSubReport').append(str);

            if (SubreportCnt == 0) {
                alert('No rights found against this Menu !');
                return;
            }

            $("#DialogSubReport").dialog({
                width: 'auto',
                height: 'auto',
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 'center'],
                title: "Location Permission",
                close: function () {
                    var AllSubFOrms = '';
                    var CurrRow = $("#DialogSubReport").data('CurrRow');

                    $("input:checkbox[name=subForm]:checked").each(function () {
                        AllSubFOrms += $(this).val() + ',';
                    });
                    AllSubFOrms = AllSubFOrms.replace(/,\s*$/, "");

                    if (AllSubFOrms.length > 0) {
                        $('#ChkSubReportRights-' + CurrRow).prop('checked', true);
                    }
                    else {
                        $('#ChkSubReportRights-' + CurrRow).prop('checked', false);
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function OpenSubFormadd(CurrRow) {
    var MenuId = $('#TblPermission').jqGrid('getCell', CurrRow, 'MenuId');
    var UserId = 0;
    $("#DialogGenSubRights").data("MenuId", MenuId);
    var User_Id = $("#DDLUser").igCombo('value');
    if (User_Id.length != 0) {
        UserId = User_Id;
    }

    BindpageSubRights(UserId, MenuId);


    $("#DialogGenSubRights").dialog({
        width: 300,
        height: 'auto',
        minHeight: 400,
        resizable: false,
        modal: true,
        autoOpen: true,
        position: ['center', 'center'],
        title: "Sub Rights...",
        buttons: {
            "Add More": function () {
                AddMoreRights();
            },
            "Save": function () {
                SaveData();
                $(this).dialog("close");
            },
            "Cancel": function () {
                $(this).dialog("close");
            }
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");

}
function BindpageSubRights(UserId, PageId) {


    $('#TBlSubRights').jqGrid('GridUnload');
    $("#TBlSubRights").jqGrid({
        url: URL + "/BindSubRights",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        loadonce: true,
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            UserId: UserId, PageId: PageId
        },

        colNames: ['Page', 'Active', '', ''],
        colModel: [
                    { name: 'PermissionName', index: 'PermissionName', align: 'left', sort: false, search: false, width: 180, formatter: TxtSubRights },
                    { name: 'Is_Deleted', index: 'Is_Deleted', align: 'center', sort: false, search: false, width: 40, formatter: TxtActive },
                    { name: 'PermissionID', index: 'PermissionID', width: 100, align: 'center', search: false, hidden: true },
                    { name: 'PageID', index: 'PageID', width: 100, align: 'center', search: false, hidden: true },

        ],
        height: 'Auto',
        width: 270,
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


    $("#TBlSubRights").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
}
function TxtSubRights(cellvalue, options, rowObject) {
    return '<input type="text" id="TxtSubRights-' + options.rowId + '"  value="' + rowObject.PermissionName + '" style="width:95%">';
}
function TxtActive(cellvalue, options, rowObject) {
    var Checkstr = "";
    if (rowObject.Is_Deleted == "0")
        Checkstr = "Checked=checked";

    return '<input type="checkbox" id="ChkActive-' + options.rowId + '"  ' + Checkstr + ' >';
}
function AddMoreRights() {
    var MainGrid = GetGridValue();
    jQuery("#TBlSubRights").jqGrid("clearGridData");

    var CountRow = 1;
    for (var i = 0; i < MainGrid.length; i++) {
        jQuery("#TBlSubRights").jqGrid('addRowData', CountRow, MainGrid[i]);
        CountRow += 1;
    }


}
function GetGridValue() {


    var idDetails = jQuery("#TBlSubRights").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    var PageID = $("#DialogGenSubRights").data("MenuId");

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        GridJdata[Arrindex] = {
            "PermissionName": $('#TxtSubRights-' + CurrRow).val()
            , "PermissionID": $('#TBlSubRights').jqGrid('getCell', CurrRow, 'PermissionID')
            , "PageID": $('#TBlSubRights').jqGrid('getCell', CurrRow, 'PageID')
            , "Is_Deleted": ($('#ChkActive-' + CurrRow).prop('checked') == true ? 0 : 1)

        }
        Arrindex += 1;
    }

    GridJdata[Arrindex] = {
        "PermissionName": ''
      , "PermissionID": 0
      , "PageID": PageID
      , "Is_Deleted": 0
    }



    return GridJdata;
}
function AddBlankRecord() {

    var PageID = $("#DialogGenSubRights").data("MenuId");

    var idDetails = jQuery("#TBlSubRights").getDataIDs();
    var GridJdata = new Array();
    var Lastindex = idDetails.length;

    GridJdata[Lastindex] = {
        "PermissionName": ''
        , "PermissionID": 0
        , "PageID": PageID
        , "Is_Deleted": 0
    }


    return GridJdata;
}
function SaveData() {
    var UserId = $("#DDLUser").igCombo('value');

    var DefaultPage = $("#DDLDefaultPage").igCombo('value');

    if (UserId.length <= 0) {
        alert('Please select User !');
        return;
    }

    var GridMaindata = GetRightsValue();

    $.ajax({
        type: 'POST',
        url: URL + "/SubRights",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
              ",UserId:" + JSON.stringify(UserId) +
             "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var Ret = parseInt(response.d);
            if (Ret > 0) {
                alert('Sub Rights added !');
            }

        },
        error: function (textStatus, errorThrown) {
            alert('Something going wrong  !');
        }

    });
}
function GetRightsValue() {


    var idDetails = jQuery("#TBlSubRights").getDataIDs();
    var GridJdata = new Array();
    var Arrindex = 0;
    var PageID = $("#DialogGenSubRights").data("MenuId");

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = idDetails[j];

        GridJdata[Arrindex] = {
            "PermissionName": $('#TxtSubRights-' + CurrRow).val()
            , "PermissionID": $('#TBlSubRights').jqGrid('getCell', CurrRow, 'PermissionID')
            , "PageID": $('#TBlSubRights').jqGrid('getCell', CurrRow, 'PageID')
            , "Is_Deleted": ($('#ChkActive-' + CurrRow).prop('checked') == true ? '0' : '1')

        }
        Arrindex += 1;
    }
    return GridJdata;
}
function CopyRights() {
    var NewUserId = $("#DDLUser").igCombo('value');
    var NewUserName = $("#DDLUser").igCombo('text');
    var OldUserId = $("#DvOldUserName").igCombo('value');

    var DefaultPage = $("#DDLDefaultPage").igCombo('value');

    if (NewUserId.length <= 0) {
        alert('Please select User !');
        return;
    }
    if (OldUserId.length <= 0) {
        alert('Please select Old User !');
        return;
    }

    $.ajax({
        type: 'POST',
        url: URL + "/CopyRights",
        data: "{NewUserId:" + JSON.stringify(NewUserId) +
              ",NewUserName:" + JSON.stringify(NewUserName) +
              ",OldUserId:" + JSON.stringify(OldUserId) +
             "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var Ret = parseInt(response.d);
            if (Ret > 0) {
                alert('Sub Rights added !');
            }

        },
        error: function (textStatus, errorThrown) {
            alert('Something going wrong  !');
        }

    });
}