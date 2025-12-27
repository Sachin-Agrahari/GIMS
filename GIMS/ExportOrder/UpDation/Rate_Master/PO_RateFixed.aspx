<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_Rate_Master_PO_RateFixed" CodeFile="PO_RateFixed.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

    <%--  <script src="jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.7.7/xlsx.core.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/xls/0.7.4-a/xls.core.min.js"></script>--%>

    <script src="/JS/CommnUserControl/xlsx.core.min.js"></script>
    <script src="/JS/CommnUserControl/xls.core.min.js"></script>

        
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <script type="text/javascript">
        var URL = "PO_RateFixed.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;
        var RgxDateptrn = new RegExp(/^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]|(?:Jan|Mar|May|Jul|Aug|Oct|Dec)))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2]|(?:Jan|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec))\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)(?:0?2|(?:Feb))\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9]|(?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep))|(?:1[0-2]|(?:Oct|Nov|Dec)))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$/);

        $(document).ready(function () {
            $(document).ajaxStart(function () {
                $("#wait").css("display", "block");
            });
            $(document).ajaxComplete(function () {
                $("#wait").css("display", "none");
            });
            $('#TxtDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#TxtToDate').datepicker({
                dateFormat: 'dd-M-yy',
            });

            $('#TxtEntryFDate').datepicker({
                dateFormat: 'dd-M-yy',
            });

            $('#TxtEntryTDate').datepicker({
                dateFormat: 'dd-M-yy',
            });

            //   _BindProess('DDLProcess');
            _BindUOM('DDLUOM');
            BindParty();
            $(document).delegate("#DDLFabricType", "igcomboselectionchanged", function (evt, ui) {


                var FabricType = GetSelectedValue('DDLFabricType');
                if (FabricType == 'Process') {
                    var ProcessData = [
                      { "DataID": "Process" },
                    ];

                    $("#DDLProcess").igCombo('destroy');

                    $("#DDLProcess").igCombo({
                        dataSource: ProcessData, mode: "dropdown",
                        textKey: "DataID", valueKey: "DataID", width: 139, height: 28, dropDownWidth: 350, autoComplete: true
                    });
                    //_BindProess('DDLProcess');
                }
                else {

                    var ProcessData = [
                         { "DataID": "Grey" },
                    ];

                    $("#DDLProcess").igCombo('destroy');

                    $("#DDLProcess").igCombo({
                        dataSource: ProcessData, mode: "dropdown",
                        textKey: "DataID", valueKey: "DataID", width: 139, height: 28, dropDownWidth: 350, autoComplete: true
                    });

                }
            });

            $("#DDLCurrency").igCombo("option", "disabled", true);

            $(document).delegate("#DDLFabric", "igcombodropdownclosed", function (evt, ui) {

                var ItemId = GetSelectedValue('DDLFabric');
                var QualityId = GetSelectedValue('DDLQualitySize');
                var Mattype = $("#HMattype").val();
                _BindQuality('DDLQualitySize', ItemId, QualityId);

                if (Mattype == "F") {
                    _BindWidth('DDLWidth', ItemId, QualityId);
                }
                else {
                    _BindPrintType('DDLType', ItemId, QualityId);
                }

            });
            $(document).delegate("#DDLQualitySize", "igcomboselectionchanged", function (evt, ui) {

                var FabricId = GetSelectedValue('DDLFabric');
                var QualityId = GetSelectedValue('DDLQualitySize');

                _BindWidth('DDLWidth', FabricId, QualityId);
            });


            $('input[name=RdPurchaseType]').change(function () {
                if ($("input[name='RdPurchaseType']:checked").val() == '1') {
                    $("#DDLCurrency").igCombo("option", "disabled", false);
                }
                if ($("input[name='RdPurchaseType']:checked").val() == '2') {
                    $('#DDLCurrency').igCombo('value', "RS");
                    $("#DDLCurrency").igCombo("option", "disabled", true);
                }
            });

            $('#BtnShow').click(function () {
                var FabAcc = GetSelectedValue('DDLFabric');
                if (FabAcc == 0) {
                    alert('Please select accessory to show !');
                    return;
                }

                _BindGrid();
                $("#cb2").prop('checked', true);
                $("#GridArea").slideDown();
            });
            $('#BtnAddNew').click(function () {

                var FabricType = GetSelectedValue('DDLFabricType');
                var FabAcc = GetSelectedValue('DDLFabric');
                var PrintType = GetSelectedValue('DDLType');
                var QualitySize = GetSelectedValue('DDLQualitySize');
                var Process = GetSelectedValue('DDLProcess');
                var UOM = GetSelectedValue('DDLUOM');
                var Vendor = GetSelectedValue('DDLVendor');
                var Compcode = $("#HCompcode").val();
                var Mattype = $("#HMattype").val();
                var Rate = ($("#TxtRate").val().trim() == '' ? '0' : $("#TxtRate").val());
                var PurchaseType = $("input[name='RdPurchaseType']:checked").val();
                var FromDate = $("#TxtDate").val();
                var CloseDate = $("#TxtToDate").val();
                var PremisesID = $("#HPremisesID").val();
                var Mode = 0;
                var RecordId = $('#HRecordId').val();
                var Username = $("#HUsername").val();
                var Compname = $("#HCompname").val();
                var FormType = $("#HFormType").val();
                var Width = 0;
                var Colour = 0;
                var RateFiexed = $("input[name='RdRateFiexed']:checked").val();

                var MOQ = ($("#TxtMOQ").val().trim() == '' ? '0' : $("#TxtMOQ").val());
                var Currency = GetSelectedValue('DDLCurrency');

                if (PurchaseType == "2") {
                    Currency = "RS";
                }

                if (Rate == 0) {
                    alert("Please enter Rate !");
                    return;
                }

                $.ajax(
                       {
                           type: "GET",
                           url: URL + "/AddNewRecord",
                           contentType: "application/json; charset=utf-8",
                           data: {
                               Mode: JSON.stringify(Mode), FabricType: JSON.stringify(FabricType), FromDate: JSON.stringify(FromDate),
                               FabAcc: JSON.stringify(FabAcc), PrintType: JSON.stringify(PrintType),
                               Colour: JSON.stringify(Colour), QualitySize: JSON.stringify(QualitySize), Width: JSON.stringify(Width),
                               Process: JSON.stringify(Process), Rate: JSON.stringify(Rate),
                               UOM: JSON.stringify(UOM), PurchaseType: JSON.stringify(PurchaseType),
                               Compcode: JSON.stringify(Compcode), Mattype: JSON.stringify(Mattype),
                               PremisesID: JSON.stringify(PremisesID), RecordId: JSON.stringify(RecordId),
                               Username: JSON.stringify(Username), Compname: JSON.stringify(Compname), Vendor: JSON.stringify(Vendor),
                               RateFiexed: JSON.stringify(RateFiexed), CloseDate: JSON.stringify(CloseDate), FormType: JSON.stringify(FormType), MOQ: JSON.stringify(MOQ), Currency: JSON.stringify(Currency)
                           },
                           dataType: "json",
                           async: false,
                           success: function (response) {
                               var Ret = response.d;
                               if (Ret == '5555') {
                                   alert('Record already exist !');
                                   return;
                               }
                               if (Ret > 0) {

                                   if (RecordId == 0) {
                                       alert('Record saved successfully !');
                                   }
                                   else {
                                       alert('Record updated successfully !');

                                   }
                                   _BindGrid();
                                   ClearControl();
                               }
                               else {
                                   alert('Something wrong Please try again later. !');
                               }

                           },
                           failure: function (errMsg) {
                               $('#errorMessage').text(errMsg);
                           }
                       });
            });
            $('#BtnNew').click(function () {
                $('#TblGrid').jqGrid('clearGridData');
                $('#BtnShow').show();
                $('#HRecordId').val(0);
                var Mattype = $("#HMattype").val();
                if (Mattype == 'A') {
                    $('#DDLProcess').igCombo('value', 'Process');
                }

                ClearControl();
                DisableEnable(false);
            });
            $("#CollapseExpad1").click(function () {
                if ($("#TblGrid").html() == '') {
                    $("#cb1").prop('checked', false);
                    return;
                }

                if ($("#cb1").prop('checked') == true) {
                    $("#DvdHeader").slideUp();
                }
                else
                    $("#DvdHeader").slideDown();
            });
            $("#CollapseExpad2").click(function () {
                if ($("#TblGrid").html() == '') {
                    $("#cb2").prop('checked', true);
                    return;
                }

                if ($("#cb2").prop('checked') == true) {
                    $("#GridArea").slideUp();
                }
                else {
                    $("#GridArea").slideDown();
                }
            });
            $('#BtnSave').on('click', saveHandler);
            $("#ImgExport").on("click", function (e) {
                var tab_text = $('#DVExport').html();

                var dt = new Date();
                var day = dt.getDate();
                var month = dt.getMonth() + 1;
                var year = dt.getFullYear();
                var hour = dt.getHours();
                var mins = dt.getMinutes();

                var postfix = "AccessoryFormat";
                var a = document.createElement('a');
                var data_type = 'data:application/vnd.ms-excel';
                a.href = data_type + ', ' + encodeURIComponent(tab_text);
                a.download = postfix + '.xls';
                a.click();
                e.preventDefault();

            });
            $("#BtnExport").on("click", function (e) {
                var tab_text = $('#DVPrint').html();

                var dt = new Date();
                var day = dt.getDate();
                var month = dt.getMonth() + 1;
                var year = dt.getFullYear();
                var hour = dt.getHours();
                var mins = dt.getMinutes();

                var postfix = "PO_Fixed_Rate";
                var a = document.createElement('a');
                var data_type = 'data:application/vnd.ms-excel';
                a.href = data_type + ', ' + encodeURIComponent(tab_text);
                a.download = postfix + '.xls';
                a.click();
                e.preventDefault();

            });
        });
        function saveHandler() {
            var GridJsonData = GetMainGridJsonData();
            if (GridJsonData.length == 0) {
                alert('No Record to Save !');
                return;
            }
            if (GridJsonData == "" || GridJsonData == 0) {
                return;
            }

            $("#DvConfirm").dialog({
                autoOpen: true,
                modal: true,
                draggable: false,
                resizable: false,
                position: ['center', 'center'],
                show: 'blind',
                hide: 'blind',
                buttons: {
                    "Confirm": function () {
                        FinalSave();
                        $(this).dialog("close");
                    },
                    "Close": function () {
                        $(this).dialog("close");
                    }
                }
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


        }
        function FinalSave() {
            var GridJsonData = GetMainGridJsonData();

            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var Username = $("#HUsername").val();
            var Compname = $("#HCompname").val();
            var PremisesID = $("#HPremisesID").val();
            var FormType = $("#HFormType").val();

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{GridJsonData:" + JSON.stringify(GridJsonData) + ",Compcode:" + JSON.stringify(Compcode) +
                    ",Mattype:" + JSON.stringify(Mattype) + ",PremisesID:" + JSON.stringify(PremisesID) + ",Username:" + JSON.stringify(Username) +
                    ",Compname:" + JSON.stringify(Compname) + ",FormType:" + JSON.stringify(FormType) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var MainRet = response.d;
                    if (MainRet > 0) {
                        alert('Item Fixed successfully !');
                        return;
                    }
                    else {
                        alert('Something went wrong !');
                        return;
                    }
                },
                error: function (textStatus, errorThrown) {
                    alert('Something went wrong !');
                }

            });
        }
        function GetMainGridJsonData() {
            var idDetails = jQuery("#TblGrid").getDataIDs();
            var GridJdata = new Array();

            if (idDetails.length > 0) {
                var Countarr = 0;
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = idDetails[j];

                    var NewRate = ($('#TxtNewRate-' + CurrRow).val().trim() == '' ? '0' : $('#TxtNewRate-' + CurrRow).val());
                    var StartDate = $('#TxtStartDate-' + CurrRow).val();

                    if (NewRate != "0") {
                        if (StartDate == "") {
                            alert('Please enter Start Date where you entered New Rate ..');
                            return "0";
                        }

                        if (!StartDate.match(RgxDateptrn)) {
                            alert('Invalid Date ,Please check.. ');
                            return "0";
                        }

                        GridJdata[Countarr] = {
                            "FabricId": $('#TblGrid').jqGrid('getCell', CurrRow, 'AccessoryId')
                        , "PrintId": $('#TblGrid').jqGrid('getCell', CurrRow, 'TypeId')
                        , "QualityId": $('#TblGrid').jqGrid('getCell', CurrRow, 'SizeId')
                        , "UOMId": $('#TblGrid').jqGrid('getCell', CurrRow, 'UOMId')
                        , "ImportId": $('#TblGrid').jqGrid('getCell', CurrRow, 'ImportId')
                        , "VendorId": $('#TblGrid').jqGrid('getCell', CurrRow, 'VendorId')
                        , "RecordId": $('#TblGrid').jqGrid('getCell', CurrRow, 'RecordId')
                        , "Process": $('#TblGrid').jqGrid('getCell', CurrRow, 'Process')
                        , "FromDate": $('#TblGrid').jqGrid('getCell', CurrRow, 'FromDate')
                        , "NewRate": $('#TxtNewRate-' + CurrRow).val()
                        , "StartDate": $('#TxtStartDate-' + CurrRow).val()

                        }
                        Countarr += 1;
                    }
                }
            }


            return GridJdata;
        }
        function OnLoadCallMethod(Compcode, Mattype, PremisesID, Username, Compname, FormType) {

            $("#HFormType").val(FormType);

            $("#HCompcode").val(Compcode);
            $("#HMattype").val(Mattype);
            $("#HPremisesID").val(PremisesID);
            $("#HUsername").val(Username);
            $("#HCompname").val(Compname);

            if (Mattype == "F") {
                $('#LblmainHeading').text('Fabric Fixed Rate For PO');
                $('#LblFabAccType').text('Fabric Type');
                $('#LblFabricAcc').text('Fabric');
                $('#LblPrintType').text('Print');
                $('#LblQualitySize').text('Quality');
            }
            else {
                $('#LblFabAccType').text('Accessory Type');
                $('#LblmainHeading').text('ACCESSORY Fixed Rate For PO');
                $('#LblFabricAcc').text('Accessory');
                $('#LblPrintType').text('Type');
                $('#LblQualitySize').text('Size');
            }
            var FabricType = [
             { "DataID": "Process" },
             { "DataID": "Grey" },
            ];
            var ProcessType = [
                 { "DataID": "Process" },
            ];

            $("#DDLFabricType").igCombo({
                dataSource: FabricType, mode: "dropdown", initialSelectedItems:
                    [
                        { value: 'Process' },

                    ],
                textKey: "DataID", valueKey: "DataID", width: 139, height: 28, dropDownWidth: 350, autoComplete: true
            });

            var CurrencyType = [
                { "DataID": "RS" },
                { "DataID": "US$" },
                { "DataID": "EURO" },
                { "DataID": "GBP" },
            ];

            $("#DDLCurrency").igCombo({
                dataSource: CurrencyType, mode: "dropdown", initialSelectedItems:
                    [
                        { value: 'RS' },

                    ],
                textKey: "DataID", valueKey: "DataID", width: 110, height: 28, dropDownWidth: 350, autoComplete: true
            });


            $("#DDLProcess").igCombo({
                dataSource: ProcessType, mode: "dropdown", initialSelectedItems:
                    [
                        { value: 'Process' },

                    ],
                textKey: "DataID", valueKey: "DataID", width: 139, height: 28, dropDownWidth: 350, autoComplete: true
            });

            _BindFabAcc('DDLFabric');
            $('#DDLType').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Print" });
            $('#DDLQualitySize').igCombo({ dataSource: null, width: 269, height: 28, placeHolder: "Please select  Quality" });
            $('#DDLWidth').igCombo({ dataSource: null, width: 80, height: 28, placeHolder: "Please select  Width" });
            //    $('#DDLProcess').igCombo({ dataSource: null, width: 136, height: 28, placeHolder: "Please select Process" });

        }
        function _BindFabAcc(Ctrl) {
            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 0;
            var ItemId = 0;
            var QualityId = 0;
            var FabricType = GetSelectedValue('DDLFabricType');

            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId), FabricType: JSON.stringify(FabricType)
                       },
                       dataType: "json",
                       async: false,
                       success: function (response) {
                           var sou = response.d;

                           $('#' + Ctrl).igCombo({
                               dataSource: sou,
                               width: 300,
                               height: 28,
                               dropDownWidth: 350,
                               dropDownHeight: 300,
                               textKey: "DataValue",
                               valueKey: "DataID",
                               filteringType: "local",
                               filteringCondition: "startsWith",
                               highlightMatchesMode: "startsWith",
                               placeHolder: "Please select a Item",
                               dropDownOrientation: "bottom",
                               footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                               itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                               autoComplete: false,
                               multiSelection: {
                                   enabled: false,
                                   showCheckboxes: false,
                               },

                           });

                       },
                       failure: function (errMsg) {
                           $('#errorMessage').text(errMsg);
                       }
                   });
        }
        function _BindPrintType(Ctrl, ItemId, QualityId) {
            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 1;
            var FabricType = GetSelectedValue('DDLFabricType');


            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId), FabricType: JSON.stringify(FabricType)
                       },
                       dataType: "json",
                       async: false,
                       success: function (response) {
                           var sou = response.d;

                           $('#' + Ctrl).igCombo({
                               dataSource: sou,
                               width: 300,
                               height: 28,
                               dropDownWidth: 350,
                               dropDownHeight: 300,
                               textKey: "DataValue",
                               valueKey: "DataID",
                               filteringType: "local",
                               filteringCondition: "contains",
                               highlightMatchesMode: "contains",
                               placeHolder: "Please select a Item",
                               dropDownOrientation: "bottom",
                               footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                               itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                               autoComplete: true,
                               multiSelection: {
                                   enabled: false,
                                   showCheckboxes: false,
                               },

                           });


                       },
                       failure: function (errMsg) {
                           $('#errorMessage').text(errMsg);
                       }
                   });
        }
        function _BindColour(Ctrl) {


            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 2;
            var ItemId = 0;
            var QualityId = 0;
            var sLookUpString = '';

            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindColour",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           sLookUpString: JSON.stringify(sLookUpString)
                       },
                       dataType: "json",
                       async: false,
                       success: function (response) {
                           var sou = response.d;


                           var options = {
                               dataSource: sou,
                               //width: args.width,
                               //height: args.height,
                               //dropDownWidth: args.dropDownWidth,
                               //dropDownHeight: args.dropDownHeight,
                               textKey: "DataValue",
                               valueKey: "DataID",
                               filteringType: "local",
                               filteringCondition: "contains",
                               highlightMatchesMode: "contains",
                               placeHolder: "Please select a Item",
                               dropDownOrientation: "bottom",
                               //headerTemplate: "<label style='font-weight: bold;display:" + (args.checkboxes == true ? 'block' : 'none') + " '> <label style='display:" + (args.selectAll == true ? 'block' : 'none') + " ' > <input type='checkbox' id='ChkDDlCheckAllStyle' onclick ='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All </label> </label>",
                               footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                               itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                               autocomplete: args.autoComplete,
                               //selectionMode: args.selectionMode,
                               //multiSelection: {
                               //    enabled: args.checkboxes,
                               //    showCheckboxes: args.checkboxes,
                               //    itemSeparator: ", "
                               //}
                           }

                           $("#" + Ctrl).igCombo(options);

                       }
                   });


        }
        function _BindQuality(Ctrl, ItemId, QualityId) {


            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 3;
            var FabricType = GetSelectedValue('DDLFabricType');
            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId), FabricType: JSON.stringify(FabricType)
                       },
                       dataType: "json",
                       async: false,
                       success: function (response) {
                           var sou = response.d;

                           $('#' + Ctrl).igCombo({
                               dataSource: sou,
                               width: 269,
                               height: 28,
                               dropDownWidth: 350,
                               dropDownHeight: 300,
                               textKey: "DataValue",
                               valueKey: "DataID",
                               filteringType: "local",
                               filteringCondition: "contains",
                               highlightMatchesMode: "contains",
                               placeHolder: "Please select a Item",
                               dropDownOrientation: "bottom",
                               footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                               itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                               autoComplete: true,
                               multiSelection: {
                                   enabled: false,
                                   showCheckboxes: false,
                               },

                           });

                       },
                       failure: function (errMsg) {
                           $('#errorMessage').text(errMsg);
                       }
                   });
        }
        function _BindWidth(Ctrl, ItemId, QualityId) {


            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 4;

            var FabricType = GetSelectedValue('DDLFabricType');
            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId), FabricType: JSON.stringify(FabricType)
                       },
                       dataType: "json",
                       async: false,
                       success: function (response) {
                           var sou = response.d;

                           $('#' + Ctrl).igCombo({
                               dataSource: sou,
                               width: 80,
                               height: 28,
                               dropDownWidth: 350,
                               dropDownHeight: 300,
                               textKey: "DataValue",
                               valueKey: "DataID",
                               filteringType: "local",
                               filteringCondition: "contains",
                               highlightMatchesMode: "contains",
                               placeHolder: "Please select a Item",
                               dropDownOrientation: "bottom",
                               footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                               itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                               autoComplete: true,
                               //mode: "dropdown",
                               multiSelection: {
                                   enabled: false,
                                   showCheckboxes: false,
                               },

                           });

                       },
                       failure: function (errMsg) {
                           $('#errorMessage').text(errMsg);
                       }
                   });
        }
        function _BindProess(Ctrl) {


            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 5;
            var ItemId = 0;
            var QualityId = 0;
            var FabricType = GetSelectedValue('DDLFabricType');
            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId), FabricType: JSON.stringify(FabricType)
                       },
                       dataType: "json",
                       async: false,
                       success: function (response) {
                           var sou = response.d;

                           $('#' + Ctrl).igCombo({
                               dataSource: sou,
                               width: 136,
                               height: 28,
                               dropDownWidth: 150,
                               dropDownHeight: 300,
                               textKey: "DataValue",
                               valueKey: "DataID",
                               filteringType: "local",
                               filteringCondition: "contains",
                               highlightMatchesMode: "contains",
                               placeHolder: "Please select a Item",
                               dropDownOrientation: "bottom",
                               footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                               itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                               autoComplete: true,
                               initialSelectedItems:
                                [
                                    { value: 'Process' },
                                ],
                               multiSelection: {
                                   itemSeparator: ',',
                                   enabled: false,
                                   showCheckboxes: false,
                               },



                           });

                       },
                       failure: function (errMsg) {
                           $('#errorMessage').text(errMsg);
                       }
                   });
        }
        function _BindUOM(Ctrl) {

            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 6;
            var ItemId = 0;
            var QualityId = 0;
            var FabricType = GetSelectedValue('DDLFabricType');
            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId), FabricType: JSON.stringify(FabricType)
                       },
                       dataType: "json",
                       async: false,
                       success: function (response) {
                           var sou = response.d;

                           $('#' + Ctrl).igCombo({
                               dataSource: sou,
                               width: 136,
                               height: 28,
                               dropDownWidth: 150,
                               dropDownHeight: 300,
                               textKey: "DataValue",
                               valueKey: "DataID",
                               filteringType: "local",
                               filteringCondition: "contains",
                               highlightMatchesMode: "contains",
                               placeHolder: "Please select a Item",
                               dropDownOrientation: "bottom",
                               footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                               itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                               autoComplete: true,
                               //mode: "dropdown" ,
                               multiSelection: {
                                   enabled: false,
                                   showCheckboxes: false,
                               },

                           });

                       },
                       failure: function (errMsg) {
                           $('#errorMessage').text(errMsg);
                       }
                   });
        }
        function BindParty() {

            $.ajax(
          {
              type: "GET",
              url: URL + "/BindParty",
              contentType: "application/json; charset=utf-8",
              data: {},
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;

                  var Ctrl = 'DDLVendor';


                  $("#" + Ctrl).igCombo({

                      dataSource: sou,
                      width: 270,
                      height: 28,
                      dropDownWidth: 350,
                      dropDownHeight: 600,
                      textKey: "DataValue",
                      valueKey: "DataID",
                      footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                      filteringType: "local",
                      filteringCondition: "contains",
                      highlightMatchesMode: "contains",
                      locale: { placeHolder: "Vendor..." },
                      autoSelectFirstMatch: false,
                      dropDownOrientation: "bottom",
                      autoSelectFirstMatch: false,
                  });

              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function GetSelectedValue(Dropdown) {

            var SelectedValue = '0';
            var items = $("#" + Dropdown).igCombo('selectedItems');

            if (items != null) {
                $.each(items, function (index) {
                    SelectedValue = items[index].data.DataID;
                });
            }
            return SelectedValue;
        }
        function _BindGrid() {

            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var FabricType = GetSelectedValue('DDLFabricType');
            var FabAcc = GetSelectedValue('DDLFabric');
            var PrintType = GetSelectedValue('DDLType');
            var QualitySize = GetSelectedValue('DDLQualitySize');
            var Width = GetSelectedValue('DDLWidth');
            var Process = GetSelectedValue('DDLProcess');
            var HeadFabAcc = 'Fabric';
            var HeadPrintType = 'Print';
            var HeadQualitySize = 'Quality';
            if (Mattype == 'A') {
                HeadFabAcc = 'Accessory';
                HeadPrintType = 'Type';
                HeadQualitySize = 'Size';
            }
            var PurchaseType = $("input[name='RdPurchaseType']:checked").val();
            var RateFiexed = $("input[name='RdRateFiexed']:checked").val();
            var RateStatus = $("input[name='RdRateStatus']:checked").val();
            var EntryFDate = $("#TxtEntryFDate").val();
            var EntryTDate = $("#TxtEntryTDate").val();
            var FormType = $("#HFormType").val();

            var JsonData = {
                FabricType: FabricType, FabAcc: FabAcc, PrintType: PrintType, QualitySize: QualitySize,
                Process: Process, Compcode: Compcode, Mattype: Mattype, PurchaseType: PurchaseType,
                RateFiexed: RateFiexed, RateStatus: RateStatus, EntryFDate: EntryFDate, EntryTDate: EntryTDate, FormType: FormType
            };

            $.ajax({
                type: "POST",
                url: URL + "/BindGrid",
                data: JSON.stringify(JsonData),
                contentType: "application/json;",
                dataType: "json",
                success: function (response) {
                    var GRdData = response.d;
                    CreateTable(GRdData);
                    BindGridBYJSON(GRdData);
                }
            });

        }
        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            // if (character == '.')
            //  return false;

            // if user pressed esc... remove focus from field...
            if (code == 27) { this.blur(); return false; }

            //var count = (myfield.value.toString().match(/./g) || []).length;
            //if (count > 1 && character == '.')
            //    return false;

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
                if (character.match(restrictionType)) {
                    if (checkdot == "checkdot") {
                        return !isNaN(myfield.value.toString() + character);
                    } else {
                        return true;
                    }
                } else {
                    return false;
                }
            }
        }
        function BindeditMode(RowNo) {


            var FabricId = $('#TblGrid').jqGrid('getCell', RowNo, 'FabricId');
            var PrintId = $('#TblGrid').jqGrid('getCell', RowNo, 'PrintId');
            var ColourId = $('#TblGrid').jqGrid('getCell', RowNo, 'ColourId');
            var QualityId = $('#TblGrid').jqGrid('getCell', RowNo, 'QualityId');
            var UOMId = $('#TblGrid').jqGrid('getCell', RowNo, 'UOMId');
            var Rate = $('#TblGrid').jqGrid('getCell', RowNo, 'Rate');
            var ImportId = $('#TblGrid').jqGrid('getCell', RowNo, 'ImportId');
            var Process = $('#TblGrid').jqGrid('getCell', RowNo, 'Process');
            var Width = $('#TblGrid').jqGrid('getCell', RowNo, 'Width');
            var RecordId = $('#TblGrid').jqGrid('getCell', RowNo, 'RecordId');
            var VendorId = $('#TblGrid').jqGrid('getCell', RowNo, 'VendorId');
            var Todate = $('#TblGrid').jqGrid('getCell', RowNo, 'Todate');

            var Mattype = $("#HMattype").val();

            if (Process != 'Grey') {
                $('#DDLFabricType').igCombo('value', 'Process');
                _BindProess('DDLProcess');

            }
            else {
                $('#DDLFabricType').igCombo('value', 'Grey');
                var ProcessData = [
                     { "DataID": "Grey", "DataValue": "Grey" },
                ];

                $("#DDLProcess").igCombo('destroy');

                $("#DDLProcess").igCombo({
                    dataSource: ProcessData, mode: "dropdown",
                    textKey: "DataValue", valueKey: "DataID", width: 139, height: 28, dropDownWidth: 350, autoComplete: true
                });

            }

            if (Mattype == "F") {
                $('#DDLType').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Print" });
                $('#DDLQualitySize').igCombo({ dataSource: null, width: 269, height: 28, placeHolder: "Please select  Quality" });

            }
            else {
                $('#DDLType').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Type" });
                $('#DDLQualitySize').igCombo({ dataSource: null, width: 269, height: 28, placeHolder: "Please select  Size" });
            }

            $('#DDLWidth').igCombo({ dataSource: null, width: 80, height: 28, placeHolder: "Please select  Width" });
            $('#HRecordId').val(RecordId);

            _BindPrintType('DDLType', FabricId, QualityId);
            _BindQuality('DDLQualitySize', FabricId, QualityId);

            if (Mattype == "F")
                _BindWidth('DDLWidth', FabricId, QualityId);

            $('#DDLFabric').igCombo('value', FabricId);
            $('#DDLType').igCombo('value', PrintId);
            //  $('#DDLColour').igCombo('value', ColourId);
            $('#DDLQualitySize').igCombo('value', QualityId);
            $('#DDLWidth').igCombo('value', Width);
            $('#DDLProcess').igCombo('value', Process);
            $('#DDLUOM').igCombo('value', UOMId);
            $('#DDLVendor').igCombo('value', VendorId);

            $('#TxtToDate').val(Todate.replace(/ /g, "-"));

            $('#TxtRate').val(Rate);
            $("input[name=RdPurchaseType][value=" + ImportId + "]").attr('checked', 'checked');

            $('#TxtMOQ').val(MOQ);
            $('#DDLCurrency').igCombo('value', Currency);

            $('#BtnShow').hide();
            DisableEnable(true);

        }
        function ClearControl() {

            $("#DDLFabric").igCombo("index", -1);
            $("#DDLType").igCombo("index", -1);
            $("#DDLColour").igCombo("index", -1);
            $("#DDLQualitySize").igCombo("index", -1);
            $("#DDLWidth").igCombo("index", -1);
            $("#DDLUOM").igCombo("index", -1);
            $('#TxtRate').val(0);
            $("#DDLProcess").igCombo("index", -1);
            $('#TxtMOQ').val(0);
            $("#DDLCurrency").igCombo("index", -1);

        }
        function DisableEnable(_Dsdble) {

            $("#DDLFabric").igCombo("option", "disabled", _Dsdble);
            $("#DDLType").igCombo("option", "disabled", _Dsdble);
            $("#DDLColour").igCombo("option", "disabled", _Dsdble);
            $("#DDLQualitySize").igCombo("option", "disabled", _Dsdble);
            $("#DDLUOM").igCombo("option", "disabled", _Dsdble);
            $("#DDLFabricType").igCombo("option", "disabled", _Dsdble);
            $("#DDLProcess").igCombo("option", "disabled", _Dsdble);
            $("#TxtDate").prop('disabled', _Dsdble);
            $("#TxtRate").prop('disabled', _Dsdble);
            $("input[name=RdPurchaseType]").prop('disabled', _Dsdble);
            $("#DDLWidth").igCombo("option", "disabled", _Dsdble);
            $("#DDLVendor").igCombo("option", "disabled", _Dsdble);
            $("#TxtMOQ").prop('disabled', _Dsdble);
            $("#DDLCurrency").igCombo("option", "disabled", _Dsdble);
        }
        function ValidateSave() {
            var FabricType = GetSelectedValue('DDLFabricType');
            var FabAcc = GetSelectedValue('DDLFabric');
            var PrintType = GetSelectedValue('DDLType');
            var Colour = GetSelectedValue('DDLColour');
            var QualitySize = GetSelectedValue('DDLQualitySize');
            var Width = GetSelectedValue('DDLWidth');
            var Process = GetSelectedValue('DDLProcess');
            var UOM = GetSelectedValue('DDLUOM');
            var Mattype = $("#HMattype").val();
            var Rate = ($("#TxtRate").val().trim() == '' ? '0' : $("#TxtRate").val());

            var MOQ = ($("#TxtMOQ").val().trim() == '' ? '0' : $("#TxtMOQ").val());
            var Currency = GetSelectedValue('DDLCurrency');

            var FromDate = $("#TxtDate").val();
            if (FromDate == "") {
                alert('Please select Date !');
                return false;
            }

            if (FabAcc == "" || FabAcc == "0") {
                if (Mattype == "F")
                    alert('Please select Fabric !');
                else
                    alert('Please select Accessory !');
                return false;
            }

            if (Process == "" || Process == "0") {
                alert('Please select Process !');
                return false;
            }
            if (UOM == "" || UOM == "0") {
                alert('Please select UOM !');
                return false;
            }
            if (Rate == "" || Rate == "0") {
                alert('Please enter Rate!');
                return false;
            }

        }
        function TextNewRate(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtNewRate-' + options.rowId + '" value=' + rowObject.NewRate + '';
            strRet += ' style="text-align:right;width:90%;border: 1px solid #a5c8e4;" onkeypress="return restrictInput(this, event,  integerOnly,3);">';
            return strRet;
        }
        function TextStartDate(cellvalue, options, rowObject) {
            var strRet = '';
            var StartDate = '';
            if (typeof rowObject.StartDate !== 'undefined') {
                StartDate = rowObject.StartDate;
            }
            strRet = '<input type="text" id="TxtStartDate-' + options.rowId + '" value="' + StartDate + '" class="CStartDate"';
            strRet += ' style="text-align:text;width:90%;border: 1px solid #a5c8e4;">';
            //onmouseout="StartDateKeyUp(this,' + options.rowId + ',event);"
            return strRet;
        }
        function ExportToTable() {
            var regex = /^([a-zA-Z0-9\s_\\.\-:])+(.xlsx|.xls)$/;
            /*Checks whether the file is a valid excel file*/
            if (regex.test($("#excelfile").val().toLowerCase())) {
                var xlsxflag = false; /*Flag for checking whether excel is .xls format or .xlsx format*/
                if ($("#excelfile").val().toLowerCase().indexOf(".xlsx") > 0) {
                    xlsxflag = true;
                }
                
                /*Checks whether the browser supports HTML5*/
                if (typeof (FileReader) != "undefined") {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var data = e.target.result;
                        /*Converts the excel data in to object*/
                        if (xlsxflag) {
                            var workbook = XLSX.read(data, { type: 'binary' });
                        }
                        else {
                            var workbook = XLS.read(data, { type: 'binary' });
                        }
                        /*Gets all the sheetnames of excel in to a variable*/
                        var sheet_name_list = workbook.SheetNames;

                        var cnt = 0; /*This is used for restricting the script to consider only first sheet of excel*/
                        sheet_name_list.forEach(function (y) { /*Iterate through all sheets*/
                            /*Convert the cell value to Json*/

                            if (xlsxflag) {
                                var exceljson = XLSX.utils.sheet_to_json(workbook.Sheets[y]);
                            }
                            else {
                                var exceljson = XLS.utils.sheet_to_row_object_array(workbook.Sheets[y]);
                            }
                            if (exceljson.length > 0 && cnt == 0) {
                                //   BindTable(exceljson, '#exceltable');
                                BindGridBYJSON(exceljson);
                                cnt++;
                            }
                        });
                        $('#exceltable').show();
                    }
                    if (xlsxflag) {/*If excel file is .xlsx extension than creates a Array Buffer from excel*/
                        reader.readAsArrayBuffer($("#excelfile")[0].files[0]);
                    }
                    else {
                        reader.readAsBinaryString($("#excelfile")[0].files[0]);
                    }
                }
                else {
                    alert("Sorry! Your browser does not support HTML5!");
                }
            }
            else {
                alert("Please upload a valid Excel file!");
            }
        }
        function BindGridBYJSON(GRdData) {
            var RateStatus = $("input[name='RdRateStatus']:checked").val();
            var TodateHide = false;
            if (RateStatus == 1) {
                TodateHide = true;
            }

            $('#TblGrid').jqGrid('GridUnload');
            $("#TblGrid").jqGrid({
                data: GRdData,
                datatype: "local",

                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: {},
                colNames: ['', 'Accessory', 'Type', 'Size', 'Vendor', 'Process', 'UOM', 'Import',
                            'Old Rate', 'Currency', 'MOQ', 'FromDate', 'Todate', 'New Rate', 'Start Date', '', '', '', '', '', ''],
                colModel: [
                            { name: 'RecordId', index: 'RecordId', align: 'Left', width: 100, hidden: true },
                            { name: 'Accessory', index: 'Accessory', align: 'Left', width: 80, },
                            { name: 'Type', index: 'Type', align: 'Left', width: 220 },
                            { name: 'Size', index: 'Size', align: 'left', width: 40 },
                            { name: 'Vendor', index: 'Vendor', align: 'left', width: 120 },
                            { name: 'Process', index: 'Process', align: 'left', width: 60, hidden: true },
                            { name: 'UOM', index: 'UOM', align: 'center', width: 15 },
                            { name: 'Import', index: 'Import', align: 'left', width: 40, hidden: true },
                            { name: 'Rate', index: 'Rate', align: 'right', width: 30 },
                            { name: 'Currency', index: 'Currency', align: 'left', width: 30 },
                            { name: 'MOQ', index: 'MOQ', align: 'right', width: 30 },
                            { name: 'FromDate', index: 'FromDate', align: 'left', width: 45 },
                            { name: 'Todate', index: 'Todate', align: 'left', width: 45, hidden: TodateHide },
                            { name: 'NewRate', index: 'NewRate', align: 'right', width: 30, formatter: TextNewRate },
                            { name: 'StartDate', index: 'StartDate', align: 'right', width: 45, formatter: TextStartDate },
                            { name: 'AccessoryId', index: 'FabricId', align: 'left', hidden: true },
                            { name: 'TypeId', index: 'TypeId', align: 'left', hidden: true },
                            { name: 'SizeId', index: 'SizeId', align: 'left', hidden: true },
                            { name: 'UOMId', index: 'UOMId', align: 'left', hidden: true },
                            { name: 'ImportId', index: 'ImportId', align: 'left', hidden: true },
                            { name: 'VendorId', index: 'VendorId', align: 'left', hidden: true },
                            

                ],
                height: 350,
                width: 1150,
                rowNum: 2000000,
                rowList: [10000, 20000, 30000, 100000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                cmTemplate: { sortable: false },
                resizeStop: function () {

                },
                loadComplete: function () {

                    $('.CStartDate').datepicker({
                        dateFormat: 'dd-M-yy',
                    });

                },
                onSelectRow: function (ids, e) {
                    //  BindeditMode(ids);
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
        function CreateTable(GRdData) {
            $('#TblHTML').html('');
            var trHTML = '';
            var trHTML1 = '';
            var RateStatus = $("input[name='RdRateStatus']:checked").val();

            trHTML += '<tr style="Height:30px;">';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">Accessory</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">Type</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">Size</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">Vendor</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">Process</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">UOM</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">Import</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">Old Rate</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">Rate</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">NewRate</th>';
            trHTML += ' <th style="Height:30px;background:#c8c8c8">FromDate</th>';

            if (RateStatus != 1)
                trHTML += ' <th>Todate</th>';

            trHTML += '</tr>';

            trHTML1 = '<tr>';
            trHTML1 += ' <th>RecordId</th>';
            trHTML1 += ' <th>Accessory</th>';
            trHTML1 += ' <th>Type</th>';
            trHTML1 += ' <th>Size</th>';
            trHTML1 += ' <th>Vendor</th>';
            trHTML1 += ' <th>Process</th>';
            trHTML1 += ' <th>UOM</th>';
            trHTML1 += ' <th>Import</th>';
            trHTML1 += ' <th>Rate</th>';
            trHTML1 += ' <th>NewRate</th>';
            trHTML1 += ' <th>StartDate</th>';
            trHTML1 += ' <th>FromDate</th>';
            trHTML1 += ' <th>Todate</th>';
            trHTML1 += ' <th>AccessoryId</th>';
            trHTML1 += ' <th>TypeId</th>';
            trHTML1 += ' <th>SizeId</th>';
            trHTML1 += ' <th>UOMId</th>';
            trHTML1 += ' <th>ImportId</th>';
            trHTML1 += ' <th>VendorId</th>';
            trHTML1 += '</tr>';

            $.each(GRdData, function (i, item) {

                trHTML += '<tr>';
                trHTML += '<td style="text-align:left">' + item.Accessory + '</td>';
                trHTML += '<td style="text-align:left">' + item.Type + '</td>';
                trHTML += '<td style="text-align:left">' + item.Size + '</td>';
                trHTML += '<td style="text-align:left">' + item.Vendor + '</td>';
                trHTML += '<td style="text-align:left">' + item.Process + '</td>';
                trHTML += '<td style="text-align:left">' + item.UOM + ' </td>';
                trHTML += '<td style="text-align:left">' + item.Import + '</td>';
                trHTML += '<td style="text-align:right">' + item.LastRate + '</td>';
                trHTML += '<td style="text-align:right">' + item.Rate + '</td>';
                trHTML += '<td style="text-align:right">' + item.NewRate + '</td>';
                trHTML += '<td style="text-align:left">' + item.FromDate + '</td>';
                if (RateStatus != 1)
                    trHTML += '<td style="text-align:left">' + item.Todate + '</td>';
                trHTML += '</tr>';

                trHTML1 += '<tr><td>' + item.RecordId + '</td>';
                trHTML1 += '<td style="text-align:left">' + item.Accessory + '</td>';
                trHTML1 += '<td style="text-align:left">' + item.Type + '</td>';
                trHTML1 += '<td style="text-align:left">' + item.Size + '</td>';
                trHTML1 += '<td style="text-align:left">' + item.Vendor + '</td>';
                trHTML1 += '<td style="text-align:left">' + item.Process + '</td>';
                trHTML1 += '<td style="text-align:left">' + item.UOM + ' </td>';
                trHTML1 += '<td style="text-align:left">' + item.Import + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.Rate + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.NewRate + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.StartDate.toString() + '</td>';
                trHTML1 += '<td style="text-align:left">' + item.FromDate.toString() + '</td>';
                trHTML1 += '<td style="text-align:left">' + item.Todate + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.AccessoryId + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.TypeId + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.SizeId + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.UOMId + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.ImportId + '</td>';
                trHTML1 += '<td style="text-align:right">' + item.VendorId + '</td>';
                trHTML1 += '</tr>';
            });

            $('#TblHTML').html('');
            $('#TblHTML1').html('');

            $('#TblHTML').append(trHTML);
            $('#TblHTML1').append(trHTML1);
        }
        function StartDateKeyUp(Ctrl) {
            var CurrDate = $(Ctrl).val();
            if (!CurrDate.match(RgxDateptrn)) {
                alert("Invalid Date !");
                $(Ctrl).val('');
            }
        }


    </script>
    <style type="text/css">
        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
            z-index: 1005;
        }

        .ui-jqgrid .ui-jqgrid-htable th {
            height: 50px;
            padding: 0 2px 0 2px;
        }

        .Button {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
            background: url(../../../images/btn1.png);
        }

        .Classlabel {
            background-color: #00A2E8;
            border-radius: 5px;
            padding: 3px;
            padding-left: 25px;
            color: white;
        }

        .XpandCheck {
            display: none;
        }

        .Classlabel:hover {
            cursor: pointer;
        }

        input[type=checkbox] + .Classlabel:before {
            transform-origin: 25% 50%;
            border: 8px solid transparent;
            border-width: 8px 12px;
            border-left-color: white;
            margin-left: -20px;
            width: 0;
            height: 0;
            display: inline-block;
            text-align: center;
            content: '';
            color: #AAAFAB;
            -webkit-transition: all .5s ease;
            -moz-transition: all .5s ease;
            -o-transition: all .5s ease;
            transition: all .5s ease;
            position: relative;
            margin-top: 1px;
        }

        #LblmainHeading {
            font-family: Calibri;
            font-size: 17px;
            font-weight: bold;
        }

        input[type=checkbox]:checked + .Classlabel:before {
            transform: rotate(90deg) !important;
        }

        .HeadTDSmall {
            font-family: Calibri;
            font-weight: bold;
            font-size: 13px;
        }

        .upload-btn-wrapper {
            position: relative;
            /*overflow: hidden;*/
            display: inline-block;
        }

        .btn {
            border: 2px solid #00a2e8;
            color: #00a2e8;
            background-color: white;
            padding: 5px 7px;
            border-radius: 8px;
            font-size: 10px;
            font-weight: bold;
        }

        .upload-btn-wrapper input[type=file] {
            position: absolute;
            left: 0;
            top: 0;
            opacity: 0;
            width: 80px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div style="min-width: 1000px; max-width: 1200px;" id="Maindiv">

        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="HMattype" />
        <input type="hidden" id="HPremisesID" />
        <input type="hidden" id="HRecordId" value="0" />
        <input type="hidden" id="HUsername" value="" />
        <input type="hidden" id="HCompname" value="" />
        <input type="hidden" id="HFormType" value="0" />

        <table style="width: 100%">
            <tr>
                <td colspan="5" class="MainHeading">
                    <label id="LblmainHeading">Fabric Fixed Rate For PO</label></td>
                <td colspan="5" align="right" style="padding-right: 25px;">

                    <input type="button" id="BtnExport" class="btnNew" value="Export" />
                    <input type="button" id="ImgExport" class="btnNew" value="Format" style="display: none" />
                    
                    <div class="upload-btn-wrapper" style="display: none">
                        <button class="btn">Upload a file</button>
                        <input type="file" id="excelfile" onchange="ExportToTable()" />
                    </div>
                    <input type="button" id="BtnSave" class="btnNew" value="Save" />
                    <input type="button" id="BtnNew" value="New" class="Button" /></td>
            </tr>
            <tr>
                <td colspan="10">
                    <input type="checkbox" id="cb1" checked="checked" class="XpandCheck" /><label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1">  Filter  </label>
                </td>
            </tr>
            <tr>
                <td colspan="10">
                    <div id="DvdHeader">
                        <table style="width: 100%">
                            <tr>
                                <td class="HeadTDSmall" style="min-width: 70px;">
                                    <label id="LblFabAccType">Fabric Type</label>

                                </td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant">
                                    <select id="DDLFabricType" class="MDropDown">
                                        <option value="Grey">Grey</option>
                                        <option value="Process" selected="selected">Process</option>
                                    </select></td>
                                <td class="TdContant"><span style="font-weight: bold; padding-left: 1px;">Date:
                                    <input type="text" id="TxtDate" class="textDate" style="width: 80px; height: 25px; text-align: center" readonly="readonly" /></span>

                                </td>
                                <td class="HeadTDSmall">
                                    <label id="LblFabricAcc">Fabric</label></td>
                                <td class="HeadCol">:</td>
                                <td colspan="2">
                                    <div id="DDLFabric"></div>
                                </td>
                                <td class="HeadTDSmall">
                                    <label id="LblPrintType">Print</label>:</td>

                                <td colspan="3">
                                    <div id="DDLType"></div>
                                </td>
                            </tr>

                            <tr>
                                <td class="HeadTDSmall" style="min-width: 70px;">
                                    <label id="LblQualitySize">Quality</label>
                                </td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant" colspan="2">
                                    <div id="DDLQualitySize"></div>

                                </td>
                                <td class="HeadTDSmall">
                                    <label id="LblProcess">Process</label>
                                </td>
                                <td class="HeadCol">:
                                </td>
                                <td class="TdContant">
                                    <div id="DDLProcess"></div>
                                </td>
                                <td class="HeadTDSmall" colspan="2">
                                    <label id="LblUOM" style="vertical-align: super">UOM</label>
                                    <span style="padding-left: 10px; padding-right: 10px; vertical-align: super">:</span>
                                    <div id="DDLUOM"></div>
                                </td>
                                <td class="HeadTDSmall">Entry Date:</td>
                                <td class="TdContant">
                                    <b>From :</b>
                                    <input type="text" id="TxtEntryFDate" class="textDate" style="width: 80px; height: 25px; text-align: center" />
                                    <b>To :</b>
                                    <input type="text" id="TxtEntryTDate" class="textDate" style="width: 80px; height: 25px; text-align: center" />

                                </td>

                            </tr>

                            <tr>
                                <td class="HeadTDSmall" style="min-width: 70px;">
                                    <label id="LblVendor">Vendor</label>
                                </td>
                                <td class="HeadCol">:</td>
                                <td class="TdContant" colspan="2">
                                    <div id="DDLVendor"></div>
                                </td>
                                <td class="TdContant" colspan="3">
                                    <label style="font-weight: bold">
                                        <input type="radio" name="RdPurchaseType" checked="checked" value="2" />Local</label><label style="font-weight: bold"><input type="radio" name="RdPurchaseType" value="1" />Import</label>

                                    <span class="HeadTDSmall" style="padding-left: 10px;">Rate :</span>
                                    <input type="text" class="textNumeric" id="TxtRate" value="0" style="width: 80px;" onkeypress="return restrictInput(this, event, integerOnly);" onclick="select();" />
                                </td>
                                <td class="HeadTDSmall" colspan="1">
                                    <label id="LblCurr" style="vertical-align: super">Curr.</label>
                                    <select id="DDLCurrency" class="MDropDown">
                                        <option value="Grey">Grey</option>
                                        <option value="Process" selected="selected">Process</option>
                                    </select>

                                </td>
                                <td class="HeadTDSmall">MOQ:</td>
                                <td class="TdContant">
                                    <input type="text" class="textNumeric" id="TxtMOQ" value="0" style="width: 80px;" onkeypress="return restrictInput(this, event, integerOnly);" onclick="select();" />
                                </td>

                                <td class="HeadTDSmall">
                                    <span id="SpnClosedate">Close date: </span>
                                    <input type="text" id="TxtToDate" class="textDate" style="width: 80px; height: 25px; text-align: center" />
                                </td>
                            </tr>
                            <tr>
                                <td class="HeadTDSmall" colspan="9">
                                    <label style="font-weight: bold; display: none">
                                        <input type="radio" name="RdRateFiexed" value="0" />Both</label>
                                    <label style="font-weight: bold; display: none">
                                        <input type="radio" name="RdRateFiexed" value="1" checked="checked" />Fixed</label>
                                    <label style="font-weight: bold; display: none">
                                        <input type="radio" name="RdRateFiexed" value="2" />Pending</label>

                                    <label style="font-weight: bold">
                                        <input type="radio" name="RdRateStatus" value="0" />Both</label>
                                    <label style="font-weight: bold">
                                        <input type="radio" name="RdRateStatus" value="1" checked="checked" />Pending</label>
                                    <label style="font-weight: bold">
                                        <input type="radio" name="RdRateStatus" value="2" />Close</label>
                                </td>



                                <td class="HeadTDSmall" colspan="2" align="right">
                                    <input type="button" id="BtnAddNew" class="btnNew" value="Add New" />
                                    <input type="button" id="BtnShow" class="btnNew" value="Show" />
                                </td>
                            </tr>


                        </table>
                    </div>
                </td>
            </tr>

            <tr>
                <td colspan="10">
                    <input type="checkbox" id="cb2" class="XpandCheck" /><label for="cb2" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad2">Detail Information</label></td>
            </tr>
            <tr>
                <td colspan="10" align="center">
                    <div id="GridArea">
                        <table id="TblGrid"></table>
                        <div id="TblGridpaging"></div>
                    </div>
                </td>
            </tr>
        </table>

    </div>
    <div id="wait" class="modal">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please wait a moment..          
        </div>
    </div>


    <div id="DVExport" style="display: none">
        <table id="TblHTML1" border="1" cellpadding="3" style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'></table>
    </div>
    <div id="DVPrint" style="display: none">
        <table id="TblHTML" border="1" cellpadding="3" style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'></table>
    </div>
    <div id="DvConfirm" style="display: none">
        <label id="Lblmsg">Are you sure to save ?</label>
    </div>
</asp:Content>

