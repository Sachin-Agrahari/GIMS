<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_Rate_Master_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <script type="text/javascript">
        var URL = "Default.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;

        $(document).ready(function () {

            $('#TxtDate').datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            _BindColour('DDLColour');
            _BindProess('DDLProcess');
            _BindUOM('DDLUOM');

            $(document).delegate("#DDLFabricType", "igcomboselectionchanged", function (evt, ui) {


                var FabricType = GetSelectedValue('DDLFabricType');
                if (FabricType == 'Process') {
                    _BindProess('DDLProcess');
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
            $(document).delegate("#DDLFabric", "igcomboselectionchanged", function (evt, ui) {

                var ItemId = GetSelectedValue('DDLFabric');
                var QualityId = GetSelectedValue('DDLQualitySize');

                _BindPrintType('DDLType', ItemId, QualityId);
                _BindQuality('DDLQualitySize', ItemId, QualityId);
                _BindWidth('DDLWidth', ItemId, QualityId);
                //_BindGrid();
            });
            $(document).delegate("#DDLQualitySize", "igcomboselectionchanged", function (evt, ui) {

                var FabricId = GetSelectedValue('DDLFabric');
                var QualityId = GetSelectedValue('DDLQualitySize');

                _BindWidth('DDLWidth', FabricId, QualityId);
            });
            $('#BtnShow').click(function () {
                _BindGrid();
                $("#cb2").prop('checked', true);
                $("#GridArea").slideDown();
            });
            $('#BtnSave').click(function () {
                if (ValidateSave() == false)
                    return;

                var FabricType = GetSelectedValue('DDLFabricType');
                var FabAcc = GetSelectedValue('DDLFabric');
                var PrintType = GetSelectedValue('DDLType');
                var Colour = GetSelectedValue('DDLColour');
                var QualitySize = GetSelectedValue('DDLQualitySize');
                var Width = GetSelectedValue('DDLWidth');
                var Process = GetSelectedValue('DDLProcess');
                var UOM = GetSelectedValue('DDLUOM');
                var Compcode = $("#HCompcode").val();
                var Mattype = $("#HMattype").val();
                var Rate = ($("#TxtRate").val().trim() == '' ? '0' : $("#TxtRate").val());
                var PurchaseType = $("input[name='RdPurchaseType']:checked").val();
                var FromDate = $("#TxtDate").val();
                var PremisesID = $("#HPremisesID").val();
                var Mode = 0;
                if ($('#BtnSave').val() == 'Update') {
                    Mode = 1;
                }
                var RecordId = $('#HRecordId').val();

                var Username = $("#HUsername").val();
                var Compname = $("#HCompname").val();

                $.ajax(
                       {
                           type: "GET",
                           url: URL + "/SaveRecord",
                           contentType: "application/json; charset=utf-8",
                           data: {
                               Mode: JSON.stringify(Mode), FabricType: JSON.stringify(FabricType), FromDate: JSON.stringify(FromDate),
                               FabAcc: JSON.stringify(FabAcc), PrintType: JSON.stringify(PrintType),
                               Colour: JSON.stringify(Colour), QualitySize: JSON.stringify(QualitySize), Width: JSON.stringify(Width),
                               Process: JSON.stringify(Process), Rate: JSON.stringify(Rate),
                               UOM: JSON.stringify(UOM), PurchaseType: JSON.stringify(PurchaseType),
                               Compcode: JSON.stringify(Compcode), Mattype: JSON.stringify(Mattype),
                               PremisesID: JSON.stringify(PremisesID), RecordId: JSON.stringify(RecordId),
                               Username: JSON.stringify(Username), Compname: JSON.stringify(Compname)
                           },
                           dataType: "json",
                           async: false,
                           success: function (response) {
                               if (parseInt(response.d) > 0) {

                                   if (Mode == 0) {
                                       alert('Record saved successfully !');
                                       ClearControl();
                                   }
                                   else if (Mode == 1) {
                                       alert('Record updated successfully !');
                                       ClearControl();
                                   }
                                   _BindGrid();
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
                $('#BtnSave').val('Save');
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


        });
        function OnLoadCallMethod(Compcode, Mattype, PremisesID, Username, Compname) {
            createDOM();

            $("#HCompcode").val(Compcode);
            $("#HMattype").val(Mattype);
            $("#HPremisesID").val(PremisesID);
            $("#HUsername").val(Username);
            $("#HCompname").val(Compname);

            if (Mattype == "F") {
                $('#LblmainHeading').text('FABRIC STOCK RATE MASTER');
                $('#LblFabAccType').text('Fabric Type');
                $('#LblFabricAcc').text('Fabric');
                $('#LblPrintType').text('Print');
                $('#LblQualitySize').text('Quality');

                $('#WidthHead').show();
                $('#WidthCol').show();
                $('#WidthDropdown').show();
                $('#TdProcess').attr('colspan', 1);

            }
            else {
                $('#LblFabAccType').text('Accessory Type');
                $('#LblmainHeading').text('ACCESSORY STOCK RATE MASTER');
                $('#LblFabricAcc').text('Accessory');
                $('#LblPrintType').text('Type');
                $('#LblQualitySize').text('Size');
                $('#WidthHead').hide();
                $('#WidthCol').hide();
                $('#WidthDropdown').hide();
                $('#TdProcess').attr('colspan', 4);


            }
            var FabricType = [
             { "DataID": "Process" },
             { "DataID": "Grey" },
            ];

            $("#DDLFabricType").igCombo({
                dataSource: FabricType, mode: "dropdown", initialSelectedItems:
                    [
                        { value: 'Process' },

                    ],
                textKey: "DataID", valueKey: "DataID", width: 139, height: 28, dropDownWidth: 350, autoComplete: true
            });


            _BindFabAcc('DDLFabric');
            //, mode: "dropdown"
            $('#DDLColour').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Colour" });
            $('#DDLType').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Print" });
            $('#DDLQualitySize').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Quality" });
            $('#DDLWidth').igCombo({ dataSource: null, width: 80, height: 28, placeHolder: "Please select  Width" });
            $('#DDLProcess').igCombo({ dataSource: null, width: 136, height: 28, placeHolder: "Please select Process" });

        }
        function _BindFabAcc(Ctrl) {
            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 0;
            var ItemId = 0;
            var QualityId = 0;
            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId)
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
        function _BindPrintType(Ctrl, ItemId, QualityId) {
            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 1;



            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId)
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
            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                             , QualityId: JSON.stringify(QualityId)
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
        function _BindQuality(Ctrl, ItemId, QualityId) {


            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 3;
            //  var ItemId = GetSelectedValue('DDLFabric');
            // var QualityId = 0;
            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId)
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
        function _BindWidth(Ctrl, ItemId, QualityId) {


            var Compcode = $("#HCompcode").val();
            var Mattype = $("#HMattype").val();
            var BindType = 4;
            //  var ItemId = GetSelectedValue('DDLFabric');
            //  var QualityId = GetSelectedValue('DDLQuality');

            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId), QualityId: JSON.stringify(QualityId)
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

            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId)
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
            $.ajax(
                   {
                       type: "GET",
                       url: URL + "/BindDropDownCommon",
                       contentType: "application/json; charset=utf-8",
                       data: {
                           BindType: JSON.stringify(BindType), Compcode: JSON.stringify(Compcode)
                           , Mattype: JSON.stringify(Mattype), ItemId: JSON.stringify(ItemId)
                           , QualityId: JSON.stringify(QualityId)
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
            var FabAcc = GetSelectedValue('DDLFabric');
            var PrintType = GetSelectedValue('DDLType');
            var Colour = GetSelectedValue('DDLColour');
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

            $('#TblGrid').jqGrid('GridUnload');
            $("#TblGrid").jqGrid({
                url: URL + "/BindGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: {
                    FabAcc: FabAcc, PrintType: PrintType, Colour: Colour,
                    QualitySize: QualitySize, Width: Width, Process: Process, Compcode: Compcode, Mattype: Mattype, PurchaseType: PurchaseType

                },
                colNames: ['', HeadFabAcc, HeadPrintType, 'Colour', HeadQualitySize, 'Width', 'Process', 'Processwf', 'UOM', 'Import',
                            'Rate', 'FromDate', 'Todate', '', '', '', '', '', ''],
                colModel: [
                            { name: 'RecordId', index: 'RecordId', align: 'Left', width: 100, hidden: true },
                            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100, },
                            { name: 'Print', index: 'Print', align: 'Left', width: 80 },
                            { name: 'Colour', index: 'Colour', align: 'left', width: 60 },
                            { name: 'Quality', index: 'Quality', align: 'left', width: 60 },
                            { name: 'Width', index: 'Width', align: 'right', width: 20 },
                            { name: 'Process', index: 'Process', align: 'left', width: 60 },
                            { name: 'Processwf', index: 'Processwf', align: 'left', width: 60, hidden: true },
                            { name: 'UOM', index: 'UOM', align: 'left', width: 30 },
                            { name: 'Import', index: 'Import', align: 'left', width: 40 },
                            { name: 'Rate', index: 'Rate', align: 'right', width: 40 },
                            { name: 'FromDate', index: 'FromDate', align: 'left', width: 60 },
                            { name: 'Todate', index: 'Todate', align: 'left', width: 40, hidden: true },

                            { name: 'FabricId', index: 'FabricId', align: 'left', hidden: true },
                            { name: 'PrintId', index: 'PrintId', align: 'left', hidden: true },
                            { name: 'ColourId', index: 'ColourId', align: 'left', hidden: true },
                            { name: 'QualityId', index: 'QualityId', align: 'left', hidden: true },
                            { name: 'UOMId', index: 'UOMId', align: 'left', hidden: true },
                            { name: 'ImportId', index: 'ImportId', align: 'left', hidden: true },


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

                },
                onSelectRow: function (ids, e) {
                    BindeditMode(ids);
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
                $('#DDLQualitySize').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Quality" });

            }
            else {
                $('#DDLType').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Type" });
                $('#DDLQualitySize').igCombo({ dataSource: null, width: 300, height: 28, placeHolder: "Please select  Size" });
            }

            $('#DDLWidth').igCombo({ dataSource: null, width: 80, height: 28, placeHolder: "Please select  Width" });
            $('#HRecordId').val(RecordId);

            _BindPrintType('DDLType', FabricId, QualityId);
            _BindQuality('DDLQualitySize', FabricId, QualityId);

            if (Mattype == "F")
                _BindWidth('DDLWidth', FabricId, QualityId);

            $('#DDLFabric').igCombo('value', FabricId);
            $('#DDLType').igCombo('value', PrintId);
            $('#DDLColour').igCombo('value', ColourId);
            $('#DDLQualitySize').igCombo('value', QualityId);
            $('#DDLWidth').igCombo('value', Width);
            $('#DDLProcess').igCombo('value', Process);
            $('#DDLUOM').igCombo('value', UOMId);
            $('#TxtRate').val(Rate);
            $("input[name=RdPurchaseType][value=" + ImportId + "]").attr('checked', 'checked');
            $('#BtnSave').val('Update');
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
            $("input[name=RdPurchaseType]").prop('disabled', _Dsdble);
            $("#DDLWidth").igCombo("option", "disabled", _Dsdble);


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
        function createDOM() {
            var strDom = '';
            strDom += '<table style="width: 100%">';
            strDom += '<tr>'
            strDom += '<td colspan="5" class="MainHeading">';
            strDom += '<label id="LblmainHeading">Fabric Rate Master</label>';
            strDom += '</td>';
            strDom += '<td colspan="5" align="right" style="padding-right: 25px;">';
            strDom += '<input type="button" id="BtnNew" value="New" class="Button" />';
            strDom += '</td>';
            strDom += '</tr>';
            strDom += '<tr>';
            strDom += '<td colspan="10">';
            strDom += '<input type="checkbox" id="cb1" checked="checked" class="XpandCheck" />';
            strDom += '<label for="cb1" class="Classlabel" style="display: block; width: 97%;" id="CollapseExpad1"> ';
            strDom += ' Filter  </label>';
            strDom += '</td>';
            strDom += '</tr>';
            strDom += '<tr>';
            strDom += '<td colspan="10">';
            strDom += '<div id="DvdHeader">';
            strDom += '<table style="width: 100%">';
            strDom += '<tr>';
            strDom += '<td class="HeadTDSmall" style="min-width: 70px;">';
            strDom += '<label id="LblFabAccType">Fabric Type</label>';
            strDom += '</td>';
            strDom += '<td class="HeadCol">:</td>';
            strDom += '<td class="TdContant">';
            strDom += '<select id="DDLFabricType" class="MDropDown">';
            strDom += '       <option value="Grey">Grey</option>';
            strDom += '<option value="Process" selected="selected">Process</option>';
            strDom += '</select>';
            strDom += '</td>';
            strDom += '<td class="TdContant">';
            strDom += ' <span style="font-weight: bold; padding-left: 15px;">Date:';
            strDom += '<input type="text" id="TxtDate" class="textDate" style="width: 80px; height: 25px;text-align:center"';
            strDom += 'readonly="readonly" /></span>';
            strDom += '</td>';
            strDom += '<td class="HeadTDSmall">';
            strDom += '<label id="LblFabricAcc">Fabric</label></td>';
            strDom += '<td class="HeadCol">:</td>';
            strDom += '<td colspan="2">';
            strDom += '<div id="DDLFabric">';
            strDom += ' </div>';
            strDom += ' </td>';
            strDom += '<td class="HeadTDSmall">';
            strDom += '    <label id="LblPrintType">Print</label></td>';
            strDom += '<td class="HeadCol">:</td>';
            strDom += '<td colspan="4">';
            strDom += '<div id="DDLType">';
            strDom += '</div>';
            strDom += '</td>';
            strDom += '</tr>';
            strDom += '<tr>';
            strDom += '<td class="HeadTDSmall">Colour</td>';
            strDom += '<td class="HeadCol">:</td>';
            strDom += '<td colspan="2">';
            strDom += '<div id="DDLColour">';
            strDom += ' </div>';
            strDom += '</td>';
            strDom += '<td class="HeadTDSmall">';
            strDom += '<label id="LblQualitySize">Quality</label></td>';
            strDom += '<td class="HeadCol">:</td>';
            strDom += '<td colspan="2">';
            strDom += '<div id="DDLQualitySize">';
            strDom += '</div>';
            strDom += '</td>';
            strDom += '<td class="HeadTDSmall" id="WidthHead">Width</td>';
            strDom += '<td class="HeadCol" id="WidthCol">:</td>';
            strDom += '<td id="WidthDropdown">';
            strDom += '<div id="DDLWidth">';
            strDom += '</div>';
            strDom += '</td>';
            strDom += '<td class="HeadTDSmall">Process</td>';
            strDom += '<td class="HeadCol">:</td>';
            strDom += '<td colspan="3" id="TdProcess">';
            strDom += '<div id="DDLProcess"></div>';
            strDom += '</td>';
            strDom += '</tr>';
            strDom += '<tr>';
            strDom += '<td class="HeadTDSmall">UOM</td>';
            strDom += '<td class="HeadCol">:</td>';
            strDom += '<td>';
            strDom += '<div id="DDLUOM">';
            strDom += '</div>';
            strDom += '</td>';
            strDom += '<td>';
            strDom += '<label style="font-weight: bold">';
            strDom += '<input type="radio" name="RdPurchaseType" checked="checked" value="2" />Local</label>';
            strDom += '<label style="font-weight: bold">';
            strDom += '<input type="radio" name="RdPurchaseType" value="1" />Import</label>';
            strDom += '</td>';
            strDom += '<td class="HeadTDSmall">Rate</td>';
            strDom += '<td class="HeadCol">:</td>';
            strDom += '<td>';
            strDom += '<input type="text" class="textNumeric" id="TxtRate" value="0" style="width: 80px;"';
            strDom += 'onkeypress="return restrictInput(this, event, integerOnly);" onclick="select();" />';
            strDom += '</td>';
            strDom += '<td></td>';
            strDom += '<td class="HeadTDSmall" colspan="6" align="right" style="padding-right: 25px;">';
            strDom += '<input type="button" id="BtnShow" value="Show" class="Button" />';
            strDom += '<input type="button" id="BtnSave" value="Save" class="Button" />';
            strDom += '</td>';
            strDom += '</tr>';
            strDom += '</table>';
            strDom += '</div>';
            strDom += '</td>';
            strDom += '</tr>';
            strDom += '<tr>';
            strDom += '<td colspan="10">';
            strDom += '<input type="checkbox" id="cb2" class="XpandCheck" /><label for="cb2" class="Classlabel" ';
            strDom += 'style="display: block; width: 97%;" id="CollapseExpad2">';
            strDom += 'Detail Information';
            strDom += '</label>';
            strDom += '</td>';
            strDom += '</tr>';
            strDom += '<tr>';
            strDom += '<td colspan="10" align="center">';
            strDom += '<div id="GridArea">';
            strDom += '<table id="TblGrid"></table>';
            strDom += '<div id="TblGridpaging"></div>';
            strDom += '</div>';
            strDom += '</td>';
            strDom += '</tr>';
            strDom += '</table>';

            $('#Maindiv').append(strDom);
        }
    </script>
    <style type="text/css">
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
    </div>

</asp:Content>

