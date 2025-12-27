<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_FabricShrinkage_ShrinkageEntry" Codebehind="ShrinkageEntry.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <style>
        .inputClass {
            width: 90%;
            border: 1px solid #CCC;
            height: 21px;
            border-radius: 5px;
            text-align: right;
            padding-right: 5px;
        }

        .ThCenter {
            text-align: right;
            padding-right: 5px;
        }

        #footer {
            width: 100%;
            position: absolute;
            bottom: 0;
        }
    </style>
    <script>
        var URL = "ShrinkageEntry.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        $(document).ready(function () {
            var TNo = 1;

            $('#txtShrinkageDate').datepicker({ dateFormat: 'dd-M-yy' }).datepicker("setDate", "0");
            GenerateShrinkageRecord();

            BindPartyApi("DvBuyer", 1, {
                dropDownWidth: 200, dropDownHeight: 200, width: 200, height: 25, placeHolder: 'Buyer ...'
                , searchMode: 'containsignorecase', autoComplete: true
            });

            $("#DvStyle").jqxComboBox({ disabled: true });
            $("#DvKeyNo").jqxComboBox({ disabled: true });
            $("#DvSupplier").jqxComboBox({ disabled: true });
            $("#DvDescription").jqxComboBox({ disabled: true });
            $("#DvColour").jqxComboBox({ disabled: true });
            $("#DvQuality").jqxComboBox({ disabled: true });
            $("#imgAdd").click(function () {
                TNo++;
                var Row = '<tr> <td rowspan="3" class="ThCenter">' + TNo + '</td> <td>L/T</td>';
                Row += '  <td>';
                Row += '  <input id="txtActLB_Warp_L_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '  </td>';
                Row += '  <td>';
                Row += '      <input id="txtActLB_Weft_L_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '                  </td>';
                Row += '                  <td>';
                Row += '      <input id="txtActLA_Warp_L_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '  </td>';
                Row += '  <td>';
                Row += '      <input id="txtActLA_Weft_L_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '  </td>';

                Row += '  <td rowspan="3">';
                Row += '      <input id="txtAvgLA_Warp_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" disabled="disabled" />';
                Row += '  </td>';
                Row += '  <td rowspan="3">';
                Row += '      <input id="txtAvgLA_Weft_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" disabled="disabled" />';
                Row += '  </td>';

                Row += '  <td rowspan="3" style="min-width:65px">';
                Row += '      <input id="txtAvgShrink_Warp_' + TNo + '" class="textNormal" type="text" style="width:50px;text-align:center" disabled="disabled" />%';
                Row += '  </td>';
                Row += '  <td rowspan="3" style="min-width:65px">';
                Row += '      <input id="txtAvgShrink_Weft_' + TNo + '" class="textNormal" type="text" style="width:50px;text-align:center" disabled="disabled" />%';
                Row += '  </td>';

                Row += '  <td rowspan="3">';
                Row += '      <input id="txtFabricWidth_BW_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);"/>';
                Row += '  </td>';
                Row += '   <td rowspan="3">';
                Row += '      <input id="txtFabricWidth_AW_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);"/>';
                Row += '  </td>';

                Row += '  <td rowspan="3">';
                Row += '      <input id="txtActualGSM_BW_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);"/>';
                Row += '  </td>';
                Row += '  <td rowspan="3">';
                Row += '      <input id="txtActualGSM_AW_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);"/>';
                Row += '  </td>';
                Row += '  </tr>';
                Row += '  <tr>';
                Row += '     <td>MIDDLE</td>';
                Row += '     <td>';
                Row += '         <input id="txtActLB_Warp_M_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '     </td>';
                Row += '     <td>';
                Row += '         <input id="txtActLB_Weft_M_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '     </td>';
                Row += '     <td>';
                Row += '         <input id="txtActLA_Warp_M_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');" />';
                Row += '     </td>';
                Row += '     <td>';
                Row += '         <input id="txtActLA_Weft_M_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '     </td>';
                Row += '  </tr>';
                Row += '  <tr  style="border-bottom:2px solid black">';
                Row += '   <td>R/B</td>';
                Row += '   <td>';
                Row += '        <input id="txtActLB_Warp_R_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '   </td>';
                Row += '   <td>';
                Row += '        <input id="txtActLB_Weft_R_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '   </td>';
                Row += '   <td>';
                Row += '       <input id="txtActLA_Warp_R_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
                Row += '    </td>';
                Row += '    <td>';
                Row += '        <input id="txtActLA_Weft_R_' + TNo + '" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);"  onkeyup="Calculate(' + TNo + ');" />';
                Row += '   </td>';
                Row += '  </tr>';

                $('#tblDetail tbody').append(Row);
            })
            $("#btnSave").click(function () {
                if (ValidateDuplicateRecord() == false) {
                    alert('Duplicate Record Found ! Please Check...');
                    return;
                }

                var RecordNo = $('#lblRecordNo').text();
                var RecordDate = $('#txtShrinkageDate').val();
                var BuyerId = GetValue("DvBuyer");
                var StyleId = GetValue("DvStyle");
                var KeyNo = GetValue("DvKeyNo");
                var Supplier = GetValue("DvSupplier");
                var FabId = GetValue("DvDescription");
                var Colour = GetValue("DvColour");
                var QualityId = GetValue("DvQuality");
                var NoOfThan = $('#txtNoOfThan').val();
                var RequiredGSM = $('#txtRequiredGSM').val();
                var TotalQuantity = $('#txtTotalQuantity').val();
                var GridDetailJdata = GetGriddata();
                var Mode = ($('#btnSave').val() == 'Save' ? '0' : 1);
                var Username = $('#HUserName').val();
                var CompCode = $('#HCompcode').val();
                var PHLevel = $('#txtPHLevel').val();

                if (BuyerId == 0) {
                    alert('Please Select Buyer !');
                    return false;
                }
                if (StyleId == 0) {
                    alert('Please Select Style !');
                    return false;
                }
                if (KeyNo == "") {
                    alert('Please Select Key Number !');
                    return false;
                }

                if (GridDetailJdata.length == 0) {
                    alert('No Record to save Please add Item in to list !');
                    return false;
                }
                $("#btnSave").hide();

                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRecord",
                    data: "{GridMaindata:" + JSON.stringify(GridDetailJdata) +
                        ",RecordNo:" + JSON.stringify(RecordNo) + ",RecordDate:" + JSON.stringify(RecordDate) +
                        ",BuyerId:" + JSON.stringify(BuyerId) + ",StyleId:" + JSON.stringify(StyleId) +
                        ",KeyNo:" + JSON.stringify(KeyNo) + ",Supplier:" + JSON.stringify(Supplier) +
                        ",FabId:" + JSON.stringify(FabId) + ",Colour:" + JSON.stringify(Colour) +
                        ",QualityId:" + JSON.stringify(QualityId) + ",NoOfThan:" + JSON.stringify(NoOfThan) +
                        ",RequiredGSM:" + JSON.stringify(RequiredGSM) +
                        ",TotalQuantity:" + JSON.stringify(TotalQuantity) + ",Mode:" + JSON.stringify(Mode) + ",Username:" + JSON.stringify(Username) +
                        ",CompCode:" + JSON.stringify(CompCode) + ",PHLevel:" + JSON.stringify(PHLevel) +

                    "}",

                    enctype: 'multipart/form-data',
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        var RetVal = response.d;
                        var RetSplit = RetVal.split('$');
                        var NewRecordNo = RetSplit[0];
                        var Success = RetSplit[1];

                        if (parseInt(Success) > 0) {
                            alert('Record Saved successfully ! ');
                            $('#lblRecordNo').text(NewRecordNo);
                            BindEditableDetail(NewRecordNo, 0);
                            $("#btnSave").hide();
                            return;
                        }
                        else if (parseInt(Success) == 0) {
                            alert('Oops Something wrong Please check and try again !');
                            $("#btnSave").show();
                            return;
                        }
                        else {
                            alert('Oops Something wrong Please check and try again !');
                            $("#btnSave").show();

                        }
                    }
                });


            });
            $("#DvBuyer").on('select', function (event) {
                if (event.args) {
                    var item = event.args.item;
                    var BuyerId = GetValue("DvBuyer");
                    $('#HBuyerId').val(BuyerId);

                    var StyleId = $('#HStyleId').val();


                    if (item) {
                        setTimeout(function () {
                            BindStyle(StyleId, BuyerId)
                        }, 0);

                    }
                }
            });
            $("#DvStyle").on('select', function (event) {
                if (event.args) {
                    var item = event.args.item;
                    var StyleId = $('#HStyleId').val();
                    var KeyNo = $('#HKey_Number').val();

                    if (item) {
                        BindKeyNumber(StyleId, KeyNo);
                    }
                }
            });
            $("#DvKeyNo").on('select', function (event) {
                if (event.args) {
                    var item = event.args.item;
                    if (item) {

                        var Keynumber = GetValue("DvKeyNo");

                        $.ajax(
                        {
                            type: "GET",
                            url: URL + "/BindSupplier",
                            contentType: "application/json; charset=utf-8",
                            data: { KeyNo: JSON.stringify(Keynumber) },
                            dataType: "json",
                            async: false,
                            success: function (response) {
                                var sou = response.d;

                                $("#DvSupplier").jqxComboBox({
                                    selectedIndex: 0, source: sou, selectionMode: "dropdownlist", displayMember: "DataValue", autoComplete: true
                                        , valueMember: "DataId", dropDownWidth: 220, dropDownHeight: 400, width: 200, height: 25, disabled: false,
                                });

                                var SupplierId = $('#HSupplierId').val();
                                $("#DvSupplier").jqxComboBox('val', SupplierId);

                            },
                            failure: function (errMsg) {
                                $('#errorMessage').text(errMsg);
                            }
                        });



                    }
                }
            });
            $("#DvSupplier").on('select', function (event) {
                if (event.args) {
                    var item = event.args.item;
                    if (item) {

                        var Keynumber = GetValue("DvKeyNo");
                        var vendor = GetValue("DvSupplier");

                        $.ajax(
                        {
                            type: "GET",
                            url: URL + "/BindFabric",
                            contentType: "application/json; charset=utf-8",
                            data: { KeyNo: JSON.stringify(Keynumber), vendor: JSON.stringify(vendor) },
                            dataType: "json",
                            async: false,
                            success: function (response) {

                                var sou = response.d;

                                $("#DvDescription").jqxComboBox({
                                    selectedIndex: 0, source: sou, selectionMode: "dropdownlist", displayMember: "DataValue", autoComplete: true
                                        , valueMember: "DataId", dropDownWidth: 220, dropDownHeight: 400, width: 200, height: 25, disabled: false,
                                });
                                var FabricId = $('#HFabricId').val();
                                $("#DvDescription").jqxComboBox('val', FabricId);
                            },
                            failure: function (errMsg) {
                                $('#errorMessage').text(errMsg);
                            }
                        });

                    }
                }
            });
            $("#DvDescription").on('select', function (event) {
                if (event.args) {
                    var item = event.args.item;
                    if (item) {

                        var Keynumber = GetValue("DvKeyNo");
                        var FabID = GetValue("DvDescription");

                        $.ajax(
                        {
                            type: "GET",
                            url: URL + "/BindColour",
                            contentType: "application/json; charset=utf-8",
                            data: { KeyNo: JSON.stringify(Keynumber), FabID: JSON.stringify(FabID) },
                            dataType: "json",
                            async: false,
                            success: function (response) {

                                var sou = response.d;

                                $("#DvColour").jqxComboBox({
                                    selectedIndex: 0, source: sou, selectionMode: "dropdownlist", displayMember: "DataValue", autoComplete: true
                                        , valueMember: "DataId", dropDownWidth: 220, dropDownHeight: 400, width: 200, height: 25, disabled: false,
                                });

                                var ColourId = $('#HColourId').val();
                                $("#DvColour").jqxComboBox('val', ColourId);

                            },
                            failure: function (errMsg) {
                                $('#errorMessage').text(errMsg);
                            }
                        });

                    }
                }
            });
            $("#DvDescription").on('select', function (event) {
                if (event.args) {
                    var item = event.args.item;
                    if (item) {

                        var Keynumber = GetValue("DvKeyNo");
                        var FabID = GetValue("DvDescription");

                        $.ajax(
                        {
                            type: "GET",
                            url: URL + "/BindQuality",
                            contentType: "application/json; charset=utf-8",
                            data: { KeyNo: JSON.stringify(Keynumber), FabID: JSON.stringify(FabID) },
                            dataType: "json",
                            async: false,
                            success: function (response) {
                                var sou = response.d;
                                $("#DvQuality").jqxComboBox({
                                    selectedIndex: 0, source: sou, selectionMode: "dropdownlist", displayMember: "DataValue", autoComplete: true
                                        , valueMember: "DataId", dropDownWidth: 220, dropDownHeight: 400, width: 200, height: 25, disabled: false,
                                });

                                var QualityId = $('#HQualityId').val();
                                $("#DvQuality").jqxComboBox('val', QualityId);
                            },
                            failure: function (errMsg) {
                                $('#errorMessage').text(errMsg);
                            }
                        });

                    }
                }
            });
            $('#BtnEdit').click(function () {
                $("#DlgEditdialog").dialog({
                    autoOpen: true,
                    modal: true,
                    draggable: true,
                    resizable: false,
                    width: 800,
                    height: 400,
                    position: ['center', 'center'],
                    title: 'Edit Internal Shrinkage...',
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

            });
            $('#BtnNew').click(function () {
                location.reload();
            });
            $('#txtRecordNo').keypress(function (e) {
                if (e.keyCode == 13) {
                    BindEditableShrinkageGrid($('#txtRecordNo').val());
                }
            });
            $('#BtnSearch').click(function (e) {
                BindEditableShrinkageGrid($('#txtRecordNo').val());
            });
            BindEditableShrinkageGrid($('#txtRecordNo').val());
            $('#BtnShow').click(function () {
                var idDetails = jQuery("#TblEditShrinkage").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRowNo = idDetails[j];

                    if ($('#ChkSelitem-' + CurrRowNo).prop('checked') == false)
                        continue;

                    var RecordNo = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'RecordNo');
                    var Recorddate = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'Recorddate');
                    var KeyNo = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'KeyNo');
                    var NoOfThan = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'NoOfThan');
                    var Buyer = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'Buyer');
                    var BuyerId = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'BuyerId');
                    var StyleNo = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'StyleNo');
                    var StyleId = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'StyleId');
                    var SupplierId = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'SupplierId');
                    var Supplier = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'Supplier');
                    var FabricId = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'FabricId');
                    var Fabric = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'Fabric');
                    var ColourId = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'ColourId');
                    var Colour = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'Colour');
                    var QualityId = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'QualityId');
                    var Quality = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'Quality');
                    var RequiredGSM = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'RequiredGSM');
                    var TotalQty = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'TotalQty');
                    var Company = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'Company');
                    var PH = $('#TblEditShrinkage').jqGrid('getCell', CurrRowNo, 'PH');
                    $('#lblRecordNo').text(RecordNo);
                    $('#txtShrinkageDate').val(Recorddate.replace(' ', '-').replace(' ', '-'));

                    $('#HBuyerId').val(BuyerId);
                    $('#HStyleId').val(StyleId);
                    $('#HKey_Number').val(KeyNo);
                    $('#HSupplierId').val(SupplierId);
                    $('#HFabricId').val(FabricId);
                    $('#HColourId').val(ColourId);
                    $('#HQualityId').val(QualityId);

                    $('#txtNoOfThan').val(NoOfThan);
                    $('#txtRequiredGSM').val(RequiredGSM);
                    $('#txtTotalQuantity').val(TotalQty);

                    $('#txtPHLevel').val(PH);

                    $("#DvBuyer").jqxComboBox('val', BuyerId);

                    BindEditableDetail(RecordNo, PH);
                    $('#btnSave').val('Update');

                    BindEditableDetail(RecordNo, PH);
                    $("#btnSave").show();
                    $("#DlgEditdialog").dialog('close');
                    break;
                }



            });
            $('#btnPrint').click(function () {
                PrintReport('DvPrint');
            });

        });
        function GenerateShrinkageRecord() {

            var Compcode = $('#HCompcode').val();

            $.ajax({
                type: 'POST',
                url: URL + "/GenerateShrinkageNO",
                data: "{Compcode:" + JSON.stringify(Compcode) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    $("#lblRecordNo").text(response.d);

                }
            });

        }
        function BindStyle(StyleID, BuyerId) {

            //if (BuyerId == 0)
            //    BuyerId = GetValue("DvBuyer");

            //if ($("#HStyleID").val() != "0") {
            //    StyleID = $("#HStyleID").val();
            //    $("#HStyleID").val('0');
            //}

            BindApiStyle("DvStyle", BuyerId, 0, 0, {
                SelectedValue: StyleID, dropDownWidth: 200, autoComplete: false, width: 200, height: 25, disabled: false,
                placeHolder: 'Style ...', searchMode: 'containsignorecase'
            });

        }
        function BindKeyNumber(Style, KeyNo) {
            if (Style == 0)
                Style = GetValue("DvStyle");

            BindKeyNoApi("DvKeyNo", Style, 0, 0, {
                SelectedValue: KeyNo, OrderType: 1, dropDownWidth: 200, width: 200, disabled: false,
                height: 25, placeHolder: 'Key Number ...', searchMode: 'containsignorecase', autoComplete: false
            });
        }
        function GetGriddata() {
            var TableData = new Array();

            var rowCount = $('#tblDetail tr').length;
            var Arrindex = 0;
            for (var row = 1; row <= rowCount; row++) {
                if ($('#txtActLB_Warp_L_' + row).length > 0) {
                    var Checkval = ($('#txtActLB_Warp_L_' + row).val().trim() == '' ? '0' : $('#txtActLB_Warp_L_' + row).val())
                    if (Checkval != 0) {

                        TableData[Arrindex] = {

                            "LT_Act_Before_Wash_Warp": ($('#txtActLB_Warp_L_' + row).val().trim() == '' ? '0' : $('#txtActLB_Warp_L_' + row).val())
                    , "LT_Act_Before_Wash_Weft": ($('#txtActLB_Weft_L_' + row).val().trim() == '' ? '0' : $('#txtActLB_Weft_L_' + row).val())

                    , "LT_Act_After_Wash_Warp": ($('#txtActLA_Warp_L_' + row).val().trim() == '' ? '0' : $('#txtActLA_Warp_L_' + row).val())
                    , "LT_Act_After_Wash_Weft": ($('#txtActLA_Weft_L_' + row).val().trim() == '' ? '0' : $('#txtActLA_Weft_L_' + row).val())

                    , "MD_Act_Before_Wash_Warp": ($('#txtActLB_Warp_M_' + row).val().trim() == '' ? '0' : $('#txtActLB_Warp_M_' + row).val())
                    , "MD_Act_Before_Wash_Weft": ($('#txtActLB_Weft_M_' + row).val().trim() == '' ? '0' : $('#txtActLB_Weft_M_' + row).val())

                    , "MD_Act_After_Wash_Warp": ($('#txtActLA_Warp_M_' + row).val().trim() == '' ? '0' : $('#txtActLA_Warp_M_' + row).val())
                    , "MD_Act_After_Wash_Weft": ($('#txtActLA_Weft_M_' + row).val().trim() == '' ? '0' : $('#txtActLA_Weft_M_' + row).val())

                    , "RB_Act_Before_Wash_Warp": ($('#txtActLB_Warp_R_' + row).val().trim() == '' ? '0' : $('#txtActLB_Warp_R_' + row).val())
                    , "RB_Act_Before_Wash_Weft": ($('#txtActLB_Weft_R_' + row).val().trim() == '' ? '0' : $('#txtActLB_Weft_R_' + row).val())

                    , "RB_Act_After_Wash_Warp": ($('#txtActLA_Warp_R_' + row).val().trim() == '' ? '0' : $('#txtActLA_Warp_R_' + row).val())
                    , "RB_Act_After_Wash_Weft": ($('#txtActLA_Weft_R_' + row).val().trim() == '' ? '0' : $('#txtActLA_Weft_R_' + row).val())

                    , "Avg_After_Wash_Warp": ($('#txtAvgLA_Warp_' + row).val().trim() == '' ? '0' : $('#txtAvgLA_Warp_' + row).val())
                    , "Avg_After_Wash_Weft": ($('#txtAvgLA_Weft_' + row).val().trim() == '' ? '0' : $('#txtAvgLA_Weft_' + row).val())

                    , "Avg_Shrinkage_Warp": ($('#txtAvgShrink_Warp_' + row).val().trim() == '' ? '0' : $('#txtAvgShrink_Warp_' + row).val())
                    , "Avg_Shrinkage_Weft": ($('#txtAvgShrink_Weft_' + row).val().trim() == '' ? '0' : $('#txtAvgShrink_Weft_' + row).val())

                    , "FabricWidth_BW": ($('#txtFabricWidth_BW_' + row).val().trim() == '' ? '0' : $('#txtFabricWidth_BW_' + row).val())
                    , "FabricWidth_AW": ($('#txtFabricWidth_AW_' + row).val().trim() == '' ? '0' : $('#txtFabricWidth_AW_' + row).val())

                    , "ActualGSM_BW": ($('#txtActualGSM_BW_' + row).val().trim() == '' ? '0' : $('#txtActualGSM_BW_' + row).val())
                    , "ActualGSM_AW": ($('#txtActualGSM_AW_' + row).val().trim() == '' ? '0' : $('#txtActualGSM_AW_' + row).val())

                        }

                        Arrindex += 1;
                    }
                }
            }
            return TableData
        }
        function restrictInput(myfield, e, restrictionType, checkdot) {

            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            if (e.keyCode == 37 || e.keyCode == 38 || e.keyCode == 39 || e.keyCode == 40 || e.keyCode == 46)
                return true;

            // if user pressed esc... remove focus from field...
            if (code == 27 || code == 36 || character == '%' || character == '&' || character == '(' || character == ')') { this.blur(); return false; }

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {


                if ($(myfield).val().indexOf('.') !== -1 && character == '.')
                    return false;

                //New check No of floating Values allowed
                if (typeof checkdot != 'undefined') {
                    if (checkdot == 0 && character == '.') {
                        return false;
                    }

                    if (checkdot > 0) {
                        if ($(myfield).val().substring($(myfield).val().indexOf('.')).length > checkdot) {
                            return false;
                        }
                    }
                }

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
        function BindEditableShrinkageGrid(RecordNo) {

            var CompCode = $('#HCompcode').val();
            var Bind = "0";

            $('#TblEditShrinkage').jqGrid('GridUnload');
            $("#TblEditShrinkage").jqGrid({
                url: URL + "/BindEditableGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Bind: Bind, RecordNo: RecordNo, CompCode: CompCode },
                colNames: ['', 'Record #', 'date', 'Key #', 'Style No', 'Fabric', 'Colour', 'Quality', 'NoOfThan'
                           , '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
                colModel: [

                            { name: 'Select', index: 'Select', align: 'center', width: 15, formatter: ChkSelitem },
                            { name: 'RecordNo', index: 'RecordNo', align: 'Left', width: 60 },
                            { name: 'Recorddate', index: 'Recorddate', align: 'Left', width: 70 },
                            { name: 'KeyNo', index: 'KeyNo', align: 'Left', width: 60 },
                            { name: 'StyleNo', index: 'StyleNo', align: 'Left', width: 60 },
                            { name: 'Fabric', index: 'Fabric', align: 'Left', width: 100 },
                            { name: 'Colour', index: 'Colour', align: 'Left', width: 100 },
                            { name: 'Quality', index: 'Quality', align: 'Left', width: 100 },
                            { name: 'NoOfThan', index: 'NoOfThan', align: 'right', width: 30 },

                            { name: 'BuyerId', index: 'BuyerId', align: 'right', width: 30, hidden: true },
                            { name: 'StyleId', index: 'StyleId', align: 'right', width: 30, hidden: true },
                            { name: 'SupplierId', index: 'SupplierId', align: 'right', width: 30, hidden: true },
                            { name: 'FabricId', index: 'FabricId', align: 'right', width: 30, hidden: true },
                            { name: 'ColourId', index: 'ColourId', align: 'right', width: 30, hidden: true },
                            { name: 'QualityId', index: 'QualityId', align: 'right', width: 30, hidden: true },
                            { name: 'RequiredGSM', index: 'RequiredGSM', align: 'right', width: 30, hidden: true },
                            { name: 'TotalQty', index: 'TotalQty', align: 'right', width: 30, hidden: true },
                            { name: 'Supplier', index: 'Supplier', align: 'right', width: 30, hidden: true },
                            { name: 'Buyer', index: 'Buyer', align: 'right', width: 30, hidden: true },
                            { name: 'Company', index: 'Company', align: 'right', width: 30, hidden: true },
                            { name: 'Address1', index: 'Address1', align: 'right', width: 30, hidden: true },
                            { name: 'Address2', index: 'Address2', align: 'right', width: 30, hidden: true },
                            { name: 'Address3', index: 'Address3', align: 'right', width: 30, hidden: true },
                            { name: 'PH', index: 'PH', align: 'right', width: 30, hidden: true },
                ],
                height: 220,
                width: 765,
                rowNum: 20,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                shrinkToFit: true,
                viewrecords: true,
                gridview: true,
                cmTemplate: { sortable: false },
                gridComplete: function () {
                },

                onSelectRow: function (rowid, iRow, iCol) {
                    $('#ChkSelitem-' + rowid).prop('checked', true);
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
        function ChkSelitem(cellvalue, options, rowObject) {
            return '<input type="radio" class="CChildBox" name="CheckSelect" id="ChkSelitem-' + options.rowId + '" >';
        }
        function BindEditableDetail(RecordNo, PHLevel) {
            TNo = 0;
            var CompCode = $('#HCompcode').val();
            var Bind = "1";

            var TotalAvgLengthWarp = 0;
            var TotalAvgLengthWeft = 0;
            var TotalAvgShrinkagePerWarp = 0;
            var TotalAvgShrinkagePerWeft = 0;


            $.ajax(
                 {
                     type: "GET",
                     url: URL + "/BindEditDetailRecord",
                     contentType: "application/json; charset=utf-8",
                     data: { Bind: JSON.stringify(Bind), RecordNo: JSON.stringify(RecordNo), CompCode: JSON.stringify(CompCode) },
                     dataType: "json",
                     async: false,
                     success: function (response) {
                         var sou = response.d;
                         $("#tblDetail tbody").empty();
                         $("#tblDetailPrint tbody").empty();
                         $.each(response.d, function () {
                             TNo++;



                             AddItemsDynamically(
                                this.ShrinkageHeadid, this.LT_Act_Before_Wash_Warp, this.LT_Act_Before_Wash_Weft, this.LT_Act_After_Wash_Warp, this.LT_Act_After_Wash_Weft, this.MD_Act_Before_Wash_Warp, this.MD_Act_Before_Wash_Weft, this.MD_Act_After_Wash_Warp, this.MD_Act_After_Wash_Weft, this.RB_Act_Before_Wash_Warp, this.RB_Act_Before_Wash_Weft, this.RB_Act_After_Wash_Warp, this.RB_Act_After_Wash_Weft, this.Avg_After_Wash_Warp, this.Avg_After_Wash_Weft, this.Avg_Shrinkage_Warp, this.Avg_Shrinkage_Weft, this.FabricWidth_BW, this.FabricWidth_AW, this.ActualGSM_BW, this.ActualGSM_AW
                                 )
                             if (TNo == 1) {

                                 var strHead = '';

                                 strHead = '<tr style="height:25px;">';
                                 strHead += '<td colspan="4" style="font-weight: bold;Font-size:15px;text-align:center;border:none">' + this.Company + '</td>';
                                 strHead += '</tr>';

                                 strHead += '<tr style="height:25px;">';
                                 strHead += '<td colspan="4" style="font-weight: bold;Font-size:15px;text-align:center;border:none;">INTERNAL SHRINKAGE REPORT </td>';
                                 strHead += '</tr>';

                                 strHead += '<tr style="border: 1px solid black;">';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">Record No. / Date  &nbsp;&nbsp; ' + this.RecordNo + ' / ' + this.Recorddate + ' </td>';
                                 strHead += '<td colspan="2" style="font-weight: bold;border: 1px solid black;"> Supplier&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ' + this.Supplier + '</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">Required GSM</td>';
                                 strHead += '</tr>';

                                 strHead += '<tr style="border: 1px solid black;">';
                                 strHead += '<td></td>';
                                 strHead += '<td  colspan="2"></td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">' + this.RequiredGSM + '</td>';
                                 strHead += '</tr>';

                                 strHead += '<tr style="border: 1px solid black;">';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">Buyer</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">Style</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;" > Colour</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;"> Description </td>';
                                 strHead += '</tr>';

                                 strHead += '<tr style="border: 1px solid black;">';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">' + this.Buyer + '</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;"> ' + this.StyleNo + '</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">' + this.Colour + '</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">' + this.Fabric + '</td>';

                                 strHead += '</tr>';
                                 strHead += '<tr style="border: 1px solid black;">';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;"> No. Of Than Received</td>';
                                 strHead += '<td ></td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">Required Fabric Quality</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">Total Quantity</td>';
                                 strHead += '</tr>';

                                 strHead += '<tr style="border: 1px solid black;">';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">' + this.NoOfThan + '</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;"></td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">' + this.Quality + '</td>';
                                 strHead += '<td style="font-weight: bold;border: 1px solid black;">' + this.TotalQty + '</td>';
                                 strHead += '</tr> ';
                                 $('#TblPrintHead').empty();
                                 $('#TblPrintHead').append(strHead);
                                 PHLevel = this.PH;
                             }
                             PrintTableRecord(
                               this.ShrinkageHeadid, this.LT_Act_Before_Wash_Warp, this.LT_Act_Before_Wash_Weft, this.LT_Act_After_Wash_Warp, this.LT_Act_After_Wash_Weft, this.MD_Act_Before_Wash_Warp, this.MD_Act_Before_Wash_Weft, this.MD_Act_After_Wash_Warp, this.MD_Act_After_Wash_Weft, this.RB_Act_Before_Wash_Warp, this.RB_Act_Before_Wash_Weft, this.RB_Act_After_Wash_Warp, this.RB_Act_After_Wash_Weft, this.Avg_After_Wash_Warp, this.Avg_After_Wash_Weft, this.Avg_Shrinkage_Warp, this.Avg_Shrinkage_Weft, this.FabricWidth_BW, this.FabricWidth_AW, this.ActualGSM_BW, this.ActualGSM_AW, PHLevel
                                )

                             TotalAvgLengthWarp += parseFloat(this.Avg_After_Wash_Warp);
                             TotalAvgLengthWeft += parseFloat(this.Avg_After_Wash_Weft);
                             TotalAvgShrinkagePerWarp += parseFloat(this.Avg_Shrinkage_Warp);
                             TotalAvgShrinkagePerWeft += parseFloat(this.Avg_Shrinkage_Weft);

                         });


                         var Row = '';
                         Row += '<tr style="border-bottom:2px solid black"> <td  style="text-align:center;font-weight:bold;Font-size:13px;border: 1px solid black;">PH</td> ';
                         Row += '<td style="text-align:center;font-weight:bold;Font-size:13px;border: 1px solid black;">' + PHLevel + '</td>';
                         Row += '<td style="text-align:center" colspan="2"></td>';
                         Row += '<td style="text-align:center;font-weight:bold;Font-size:13px;" colspan="2">TOTAL AVERAGE</td>';
                         Row += '<td style="text-align:center;font-weight:bold;Font-size:13px;border: 1px solid black;">' + (TotalAvgLengthWarp / TNo).toFixed(2) + ' </td>';
                         Row += '<td style="text-align:center;font-weight:bold;Font-size:13px;border: 1px solid black;">' + (TotalAvgLengthWeft / TNo).toFixed(2) + '</td>';

                         var CalTotalAvgShrinkagePerWarp = ((TotalAvgShrinkagePerWarp / TNo) > 0 ? '+' + Math.abs((TotalAvgShrinkagePerWarp / TNo).toFixed(2)) : '-' + Math.abs((TotalAvgShrinkagePerWarp / TNo).toFixed(2)));

                         Row += '<td style="text-align:center;font-weight:bold;Font-size:13px;border: 1px solid black;">' + CalTotalAvgShrinkagePerWarp + '% </td>';
                         var CalTotalAvgShrinkagePerWeft = ((TotalAvgShrinkagePerWeft / TNo) > 0 ? '+' + Math.abs((TotalAvgShrinkagePerWeft / TNo).toFixed(2)) : '-' + Math.abs((TotalAvgShrinkagePerWarp / TNo).toFixed(2)));

                         Row += '<td style="text-align:center;font-weight:bold;Font-size:13px;border: 1px solid black;">' + CalTotalAvgShrinkagePerWeft + '% </td>';
                         Row += '<td style="text-align:center"></td>';
                         Row += '<td style="text-align:center"></td>';
                         Row += '<td style="text-align:center"></td>';
                         Row += '<td style="text-align:center"></td>';
                         Row += '</tr>';


                         Row += '<tr >';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="14">Note:-GARMENTS ARE IN CM</td> ';
                         Row += '</tr>';

                         Row += '<tr ">';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="14">L/T LEFT SIDE/TOP</td> ';
                         Row += '</tr>';

                         Row += '<tr >';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="14">R/B RIGHT SIDE/BOTTOM</td> ';
                         Row += '</tr>';


                         Row += '<tr >';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="14">&nbsp;</td> ';
                         Row += '</tr>';

                         Row += '<tr style="border-collapse: collapse; border: none;">';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="4"></td> ';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="2">LAB INCHARGE</td> ';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="2"></td> ';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="2">MARCH.</td> ';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="2"></td> ';
                         Row += '<td  style="text-align:left;font-weight:bold;Font-size:13px;" colspan="2">CAD MANAGER</td> ';
                         Row += '</tr>';

                         $('#tblDetailPrint tbody').append(Row);

                     },
                     failure: function (errMsg) {
                         $('#errorMessage').text(errMsg);
                     }
                 });
        }
        function AddItemsDynamically(
                      ShrinkageHeadid, LT_Act_Before_Wash_Warp, LT_Act_Before_Wash_Weft, LT_Act_After_Wash_Warp, LT_Act_After_Wash_Weft, MD_Act_Before_Wash_Warp, MD_Act_Before_Wash_Weft, MD_Act_After_Wash_Warp, MD_Act_After_Wash_Weft, RB_Act_Before_Wash_Warp, RB_Act_Before_Wash_Weft, RB_Act_After_Wash_Warp, RB_Act_After_Wash_Weft, Avg_After_Wash_Warp, Avg_After_Wash_Weft, Avg_Shrinkage_Warp, Avg_Shrinkage_Weft, FabricWidth_BW, FabricWidth_AW, ActualGSM_BW, ActualGSM_AW
                            ) {



            var Row = '<tr> <td rowspan="3" class="ThCenter">' + TNo + '</td> <td>L/T</td>';
            Row += '  <td>';

            Row += '  <input id="txtActLB_Warp_L_' + TNo + '" class="inputClass"  value="' + LT_Act_Before_Wash_Warp + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';

            Row += '  </td>';
            Row += '  <td>';
            Row += '      <input id="txtActLB_Weft_L_' + TNo + '" class="inputClass" value="' + LT_Act_Before_Wash_Weft + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '                  </td>';
            Row += '                  <td>';
            Row += '      <input id="txtActLA_Warp_L_' + TNo + '" class="inputClass" value="' + LT_Act_After_Wash_Warp + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '  </td>';
            Row += '  <td>';
            Row += '      <input id="txtActLA_Weft_L_' + TNo + '" class="inputClass" value="' + LT_Act_After_Wash_Weft + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '  </td>';

            Row += '  <td rowspan="3">';
            Row += '      <input id="txtAvgLA_Warp_' + TNo + '" class="inputClass" value="' + Avg_After_Wash_Warp + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" disabled="disabled" />';
            Row += '  </td>';
            Row += '  <td rowspan="3">';
            Row += '      <input id="txtAvgLA_Weft_' + TNo + '" class="inputClass" value="' + Avg_After_Wash_Weft + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" disabled="disabled" />';
            Row += '  </td>';

            Row += '  <td rowspan="3" style="min-width:65px">';
            Row += '      <input id="txtAvgShrink_Warp_' + TNo + '" class="textNormal" value="' + Avg_Shrinkage_Warp + '" type="text" style="width:50px;text-align:center" disabled="disabled"/>%';
            Row += '  </td>';
            Row += '  <td rowspan="3" style="min-width:65px">';
            Row += '      <input id="txtAvgShrink_Weft_' + TNo + '" class="textNormal" value="' + Avg_Shrinkage_Weft + '" type="text" style="width:50px;text-align:center" disabled="disabled"/>%';
            Row += '  </td>';

            Row += '  <td rowspan="3">';
            Row += '      <input id="txtFabricWidth_BW_' + TNo + '" class="inputClass" value="' + FabricWidth_BW + '"  type="text" onkeypress="return restrictInput(this, event, digitsOnly);"/>';
            Row += '  </td>';
            Row += '   <td rowspan="3">';
            Row += '      <input id="txtFabricWidth_AW_' + TNo + '" class="inputClass" value="' + FabricWidth_AW + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);"/>';
            Row += '  </td>';

            Row += '  <td rowspan="3">';
            Row += '      <input id="txtActualGSM_BW_' + TNo + '" class="inputClass" value="' + ActualGSM_BW + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);"/>';
            Row += '  </td>';
            Row += '  <td rowspan="3">';
            Row += '      <input id="txtActualGSM_AW_' + TNo + '" class="inputClass" value="' + ActualGSM_AW + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);"/>';
            Row += '  </td>';
            Row += '  </tr>';
            Row += '  <tr>';
            Row += '     <td>MIDDLE</td>';
            Row += '     <td>';
            Row += '         <input id="txtActLB_Warp_M_' + TNo + '" class="inputClass" value="' + MD_Act_Before_Wash_Warp + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');" />';
            Row += '     </td>';
            Row += '     <td>';
            Row += '         <input id="txtActLB_Weft_M_' + TNo + '" class="inputClass" value="' + MD_Act_Before_Wash_Weft + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '     </td>';
            Row += '     <td>';
            Row += '         <input id="txtActLA_Warp_M_' + TNo + '" class="inputClass" value="' + MD_Act_After_Wash_Warp + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');" />';
            Row += '     </td>';
            Row += '     <td>';
            Row += '         <input id="txtActLA_Weft_M_' + TNo + '" class="inputClass" value="' + MD_Act_After_Wash_Weft + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '     </td>';
            Row += '  </tr>';
            Row += '  <tr  style="border-bottom:2px solid black">';
            Row += '   <td>R/B</td>';
            Row += '   <td>';
            Row += '        <input id="txtActLB_Warp_R_' + TNo + '" class="inputClass" value="' + RB_Act_Before_Wash_Warp + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '   </td>';
            Row += '   <td>';
            Row += '        <input id="txtActLB_Weft_R_' + TNo + '" class="inputClass" value="' + RB_Act_Before_Wash_Weft + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '   </td>';
            Row += '   <td>';
            Row += '       <input id="txtActLA_Warp_R_' + TNo + '" class="inputClass" value="' + RB_Act_After_Wash_Warp + '" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '    </td>';
            Row += '    <td>';
            Row += '        <input id="txtActLA_Weft_R_' + TNo + '" class="inputClass" value="' + RB_Act_After_Wash_Weft + '"  type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(' + TNo + ');"/>';
            Row += '   </td>';
            Row += '  </tr>';

            $('#tblDetail tbody').append(Row);
        }

        function PrintTableRecord(
                  ShrinkageHeadid, LT_Act_Before_Wash_Warp, LT_Act_Before_Wash_Weft, LT_Act_After_Wash_Warp, LT_Act_After_Wash_Weft, MD_Act_Before_Wash_Warp, MD_Act_Before_Wash_Weft, MD_Act_After_Wash_Warp, MD_Act_After_Wash_Weft, RB_Act_Before_Wash_Warp, RB_Act_Before_Wash_Weft, RB_Act_After_Wash_Warp, RB_Act_After_Wash_Weft, Avg_After_Wash_Warp, Avg_After_Wash_Weft, Avg_Shrinkage_Warp, Avg_Shrinkage_Weft, FabricWidth_BW, FabricWidth_AW, ActualGSM_BW, ActualGSM_AW, PHLevel
                        ) {




            var Row = '';
            Row = '<tr> <td rowspan="3" style="text-align:center;border: 1px solid black;">' + TNo + '</td> <td style="text-align:center;border: 1px solid black;">L/T</td>';
            Row += '<td style="text-align:center;border: 1px solid black;">' + LT_Act_Before_Wash_Warp + ' </td>';
            Row += '<td style="text-align:center;border: 1px solid black;"> ' + LT_Act_Before_Wash_Weft + '</td>';
            Row += '<td style="text-align:center;border: 1px solid black;"> ' + LT_Act_After_Wash_Warp + '  </td>';
            Row += '<td style="text-align:center;border: 1px solid black;"> ' + LT_Act_After_Wash_Weft + ' </td>';
            Row += '<td rowspan="3" style="text-align:center;border: 1px solid black;"> ' + Avg_After_Wash_Warp + ' </td>';
            Row += '<td rowspan="3" style="text-align:center;border: 1px solid black;"> ' + Avg_After_Wash_Weft + ' </td>';
            Row += '<td rowspan="3" style="text-align:center;border: 1px solid black;"> ' + Avg_Shrinkage_Warp + '% </td>';
            Row += '<td rowspan="3" style="text-align:center;border: 1px solid black;"> ' + Avg_Shrinkage_Weft + '% </td>';
            Row += '<td rowspan="3" style="text-align:center;border: 1px solid black;"> ' + FabricWidth_BW + ' </td>';
            Row += '<td rowspan="3" style="text-align:center;border: 1px solid black;">  ' + FabricWidth_AW + '</td>';
            Row += '<td rowspan="3" style="text-align:center;border: 1px solid black;"> ' + ActualGSM_BW + ' </td>';
            Row += '<td rowspan="3" style="text-align:center;border: 1px solid black;"> ' + ActualGSM_AW + ' </td>';
            Row += '</tr>';

            Row += '<tr>';
            Row += '<td style="text-align:center;border: 1px solid black;">MIDDLE</td>';
            Row += '<td style="text-align:center;border: 1px solid black;">' + MD_Act_Before_Wash_Warp + '</td>';
            Row += '<td style="text-align:center;border: 1px solid black;">' + MD_Act_Before_Wash_Weft + '</td>';
            Row += '<td style="text-align:center;border: 1px solid black;">' + MD_Act_After_Wash_Warp + '</td>';
            Row += '<td style="text-align:center;border: 1px solid black;">' + MD_Act_After_Wash_Weft + '</td>';
            Row += ' </tr>';

            Row += '<tr  style="border-bottom:2px solid black">';
            Row += '<td style="text-align:center;border: 1px solid black;">R/B</td>';
            Row += '<td style="text-align:center;border: 1px solid black;"> ' + RB_Act_Before_Wash_Warp + '</td>';
            Row += '<td style="text-align:center;border: 1px solid black;"> ' + RB_Act_Before_Wash_Weft + '</td>';
            Row += '<td style="text-align:center;border: 1px solid black;">' + RB_Act_After_Wash_Warp + ' </td>';
            Row += '<td style="text-align:center;border: 1px solid black;"> ' + RB_Act_After_Wash_Weft + '</td>';
            Row += '</tr>';


            $('#tblDetailPrint tbody').append(Row);

        }

        function PrintReport(Ctrl) {

            var panel = document.getElementById(Ctrl);
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
            printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
            printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
            printWindow.document.write('td {padding-left: 3px;padding-right: 3px;} tr.noBorder td {border: 0;}');
            printWindow.document.write('.btnNew {');
            printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
            printWindow.document.write('color: #FFFFFF;');
            printWindow.document.write('text-align: center;');
            printWindow.document.write('width: 75px;');
            printWindow.document.write('height: 25px; cursor: pointer;');
            printWindow.document.write(' background: url(/images/btn1.png);');
            printWindow.document.write('}');
            printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
            printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    } </style>');

            printWindow.document.write('<title>Shrinkage Report</title>');
            printWindow.document.write('</head><body>');
            printWindow.document.write('<br/><br/>' + panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();

            // setTimeout(function () {
            printWindow.print();
            //    }, 1000);
            //  setTimeout(function () {
            printWindow.close();
            // }, 500);
            return false;
        }
        function OnLoadCallEditMethod(Username, CompCode) {
            $('#HUserName').val(Username);
            $('#HCompcode').val(CompCode);
        }
        function ValidateDuplicateRecord() {

            var BuyerId = GetValue("DvBuyer");
            var StyleId = GetValue("DvStyle");
            var KeyNo = GetValue("DvKeyNo");
            var Supplier = GetValue("DvSupplier");
            var FabId = GetValue("DvDescription");
            var Colour = GetValue("DvColour");
            var QualityId = GetValue("DvQuality");
            var RecordNo = $('#lblRecordNo').text();

            var Success = false;
            $.ajax({
                type: "POST",
                url: URL + "/CheckDuplicateRecord",
                dataType: 'json',
                async: false,
                data: "{BuyerId:" + JSON.stringify(BuyerId) + ",StyleId:" + JSON.stringify(StyleId) + ",KeyNo:" + JSON.stringify(KeyNo) + ",Supplier:" + JSON.stringify(Supplier) + ",FabId:" + JSON.stringify(FabId) + ",Colour:" + JSON.stringify(Colour) + ",QualityId:" + JSON.stringify(QualityId) +
                    ",RecordNo:" + JSON.stringify(RecordNo) + "}",

                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    if (parseInt(response.d) > 0) {
                        Success = false;//doesnt goes here
                    }
                    else
                        Success = true;
                },
                error: function (textStatus, errorThrown) {
                    Success = false;//doesnt goes here

                }

            });
            //done after here
            return Success;

        }
        function Calculate(RowNo) {
            var ActLB_Warp_L = ($('#txtActLB_Warp_L_' + RowNo).val().trim() == '' ? '0' : $('#txtActLB_Warp_L_' + RowNo).val());
            var ActLB_Warp_M = ($('#txtActLB_Warp_M_' + RowNo).val().trim() == '' ? '0' : $('#txtActLB_Warp_M_' + RowNo).val());
            var ActLB_Warp_R = ($('#txtActLB_Warp_R_' + RowNo).val().trim() == '' ? '0' : $('#txtActLB_Warp_R_' + RowNo).val());

            var ActLB_WarpAvg = (parseFloat(ActLB_Warp_L) + parseFloat(ActLB_Warp_M) + parseFloat(ActLB_Warp_R)) / 3;

            var ActLB_Weft_L = ($('#txtActLB_Weft_L_' + RowNo).val().trim() == '' ? '0' : $('#txtActLB_Weft_L_' + RowNo).val());
            var ActLB_Weft_M = ($('#txtActLB_Weft_M_' + RowNo).val().trim() == '' ? '0' : $('#txtActLB_Weft_M_' + RowNo).val());
            var ActLB_Weft_R = ($('#txtActLB_Weft_R_' + RowNo).val().trim() == '' ? '0' : $('#txtActLB_Weft_R_' + RowNo).val());

            var ActLB_WeftAvg = (parseFloat(ActLB_Weft_L) + parseFloat(ActLB_Weft_M) + parseFloat(ActLB_Weft_R)) / 3;

            var txtActLA_Warp_L = ($('#txtActLA_Warp_L_' + RowNo).val().trim() == '' ? '0' : $('#txtActLA_Warp_L_' + RowNo).val());
            var txtActLA_Warp_M = ($('#txtActLA_Warp_M_' + RowNo).val().trim() == '' ? '0' : $('#txtActLA_Warp_M_' + RowNo).val());
            var txtActLA_Warp_R = ($('#txtActLA_Warp_R_' + RowNo).val().trim() == '' ? '0' : $('#txtActLA_Warp_R_' + RowNo).val());

            var ActLA_WarpAvg = (parseFloat(txtActLA_Warp_L) + parseFloat(txtActLA_Warp_M) + parseFloat(txtActLA_Warp_R)) / 3;

            var txtActLA_Weft_L = ($('#txtActLA_Weft_L_' + RowNo).val().trim() == '' ? '0' : $('#txtActLA_Weft_L_' + RowNo).val());
            var txtActLA_Weft_M = ($('#txtActLA_Weft_M_' + RowNo).val().trim() == '' ? '0' : $('#txtActLA_Weft_M_' + RowNo).val());
            var txtActLA_Weft_R = ($('#txtActLA_Weft_R_' + RowNo).val().trim() == '' ? '0' : $('#txtActLA_Weft_R_' + RowNo).val());

            var txtActLA_WeftAvg = (parseFloat(txtActLA_Weft_L) + parseFloat(txtActLA_Weft_M) + parseFloat(txtActLA_Weft_R)) / 3;

            ActLA_WarpAvg = ~~Number(ActLA_WarpAvg);
            txtActLA_WeftAvg = ~~Number(txtActLA_WeftAvg);

            $('#txtAvgLA_Warp_' + RowNo).val(ActLA_WarpAvg.toFixed(2));
            $('#txtAvgLA_Weft_' + RowNo).val(txtActLA_WeftAvg.toFixed(2));

            var WarpLengthShrinkagePer = 100 - ((ActLA_WarpAvg / ActLB_WarpAvg) * 100);

            WarpLengthShrinkagePer = ~~Number(WarpLengthShrinkagePer);

            if (WarpLengthShrinkagePer > 0)
                $('#txtAvgShrink_Warp_' + RowNo).val("-" + Math.abs(WarpLengthShrinkagePer.toFixed(2)));
            else
                $('#txtAvgShrink_Warp_' + RowNo).val("+" + Math.abs(WarpLengthShrinkagePer.toFixed(2)));


            var WeftLengthShrinkagePer = 100 - ((txtActLA_WeftAvg / ActLB_WeftAvg) * 100);
            WeftLengthShrinkagePer = ~~Number(WeftLengthShrinkagePer);

            if (WeftLengthShrinkagePer > 0)
                $('#txtAvgShrink_Weft_' + RowNo).val("-" + Math.abs(WeftLengthShrinkagePer.toFixed(2)));
            else
                $('#txtAvgShrink_Weft_' + RowNo).val("+" + Math.abs(WeftLengthShrinkagePer.toFixed(2)));


        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" value="" />
    <input type="hidden" id="HUserName" value="" />

    <table style="width: 76%">
        <tr>
            <td>
                <strong style="font-size: 18px;">Internal Shrinkage </strong>
                <span style="float: right;">
                    <input id="BtnNew" type="button" value="New" class="btnNew" />
                    <input id="BtnEdit" type="button" value="Edit" class="btnNew" />
                    <input id="btnPrint" type="button" value="Print" class="btnNew" />
                    <input id="btnSave" type="button" value="Save" class="btnNew" />

                </span>
            </td>
        </tr>
        <tr>
            <td>
                <table border='1' cellspacing='0' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse; width: 100%; font-size: 12px; font-weight: bold; max-width: 1000px;'>
                    <tr>
                        <td>Record No. / Date
                        </td>
                        <td>Buyer
                        </td>
                        <td>Style
                        </td>
                        <td>Key No.
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <label id="lblRecordNo"></label>
                            <span style="margin-left: 15px;">
                                <input type="text" id="txtShrinkageDate" class="textNormal"
                                    style="padding-left: 5px; font-size: 12px; font-weight: bold" disabled="disabled" /></span>
                        </td>
                        <td>
                            <input type="hidden" id="HBuyerId" value="0" />
                            <div id="DvBuyer">
                            </div>
                        </td>
                        <td>
                            <input type="hidden" id="HStyleId" value="0" />
                            <div id="DvStyle">
                            </div>
                        </td>
                        <td>
                            <input type="hidden" id="HKey_Number" value="0" />
                            <div id="DvKeyNo">
                            </div>
                        </td>

                    </tr>
                    <tr>
                        <td>Supplier
                        </td>
                        <td>Description
                        </td>
                        <td>Colour</td>
                        <td>Required Fabric Quality
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <input type="hidden" id="HSupplierId" value="0" />
                            <div id="DvSupplier">
                            </div>
                        </td>
                        <td>
                            <input type="hidden" id="HFabricId" value="0" />
                            <div id="DvDescription">
                            </div>
                        </td>
                        <td>
                            <input type="hidden" id="HColourId" value="0" />
                            <div id="DvColour">
                            </div>
                        </td>
                        <td>
                            <input type="hidden" id="HQualityId" value="0" />
                            <div id="DvQuality">
                            </div>
                        </td>

                    </tr>
                    <tr>
                        <td>PH</td>
                        <td>No. Of Than Received
                        </td>
                        <td>Required GSM
                        </td>
                        <td>Total Quantity
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input id="txtPHLevel" type="text" class="textNumeric" style="padding-right: 5px;" /></td>
                        <td>
                            <input id="txtNoOfThan" type="text" class="textNormal" />
                        </td>
                        <td>&nbsp;<input id="txtRequiredGSM" type="text" class="textNormal" /></td>
                        <td>
                            <input id="txtTotalQuantity" type="text" class="inputClass" style="width: 113px;" onkeypress="return restrictInput(this, event, digitsOnly);" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table id="tblDetail" border='1' cellspacing='0' cellpadding='2' bordercolor='#7e7e7e'
                    style='border-collapse: collapse; width: 100%; font-size: 12px; font-weight: bold; max-width: 1000px;'>
                    <thead>
                        <tr>
                            <th rowspan="2" style="width: 50px">T. No.
                            </th>
                            <th rowspan="2" style="width: 100px">POSITION
                            </th>
                            <th colspan="2">ACUTAL LENGTH
                                    BEFORE WASH
                            </th>
                            <th colspan="2">ACTUAL LENGTH
                                    AFTER WASH
                            </th>
                            <th colspan="2">AVERAGE LENGTH
                                    AFTER WASH
                            </th>
                            <th colspan="2">AVERAGE SHRINKAGE %
                            </th>
                            <th colspan="2">FABRIC WIDTH INCHES
                            </th>
                            <th colspan="2">ACTUAL GSM</th>
                        </tr>
                        <tr>
                            <th>WARP</th>
                            <th>WEFT</th>
                            <th>WARP</th>
                            <th>WEFT</th>
                            <th>WARP</th>
                            <th>WEFT</th>
                            <th>WARP</th>
                            <th>WEFT</th>
                            <th>B.W</th>
                            <th>A.W</th>
                            <th>B.W</th>
                            <th>A.W</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td rowspan="3" class="ThCenter">1</td>
                            <td>L/T</td>
                            <td>
                                <input id="txtActLB_Warp_L_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLB_Weft_L_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLA_Warp_L_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLA_Weft_L_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>

                            <td rowspan="3">
                                <input id="txtAvgLA_Warp_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" disabled="disabled" />
                            </td>
                            <td rowspan="3">
                                <input id="txtAvgLA_Weft_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" disabled="disabled" />
                            </td>

                            <td rowspan="3" style="min-width: 65px">
                                <input id="txtAvgShrink_Warp_1" class="textNormal" type="text" style="width: 50px; text-align: center" disabled="disabled" />%
                            </td>
                            <td rowspan="3" style="min-width: 65px">
                                <input id="txtAvgShrink_Weft_1" class="textNormal" type="text" style="width: 50px; text-align: center" disabled="disabled" />%
                            </td>

                            <td rowspan="3">
                                <input id="txtFabricWidth_BW_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" />
                            </td>
                            <td rowspan="3">
                                <input id="txtFabricWidth_AW_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" />
                            </td>

                            <td rowspan="3">
                                <input id="txtActualGSM_BW_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" />
                            </td>
                            <td rowspan="3">
                                <input id="txtActualGSM_AW_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" />
                            </td>
                        </tr>
                        <tr>
                            <td>MIDDLE</td>
                            <td>
                                <input id="txtActLB_Warp_M_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLB_Weft_M_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLA_Warp_M_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLA_Weft_M_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                        </tr>
                        <tr style="border-bottom: 2px solid black">
                            <td>R/B</td>
                            <td>
                                <input id="txtActLB_Warp_R_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLB_Weft_R_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLA_Warp_R_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                            <td>
                                <input id="txtActLA_Weft_R_1" class="inputClass" type="text" onkeypress="return restrictInput(this, event, digitsOnly);" onkeyup="Calculate(1);" />
                            </td>
                        </tr>
                    </tbody>
                </table>
                <div id='DvPrint' style='display: none'>
                    <table id="TblPrintHead" border='0' cellspacing='0' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse; width: 100%; font-size: 12px; font-family: Calibri;'>
                    </table>
                    <table id="tblDetailPrint" border='0' cellspacing='0' cellpadding='2' bordercolor='#7e7e7e'
                        style='border-collapse: collapse; width: 100%; font-size: 12px; font-family: Calibri;'>
                        <thead>
                            <tr style="border: 1px solid black;">
                                <th rowspan="2" style="width: 50px; border: 1px solid black;">T. No.
                                </th>
                                <th rowspan="2" style="width: 100px; border: 1px solid black;">POSITION
                                </th>
                                <th colspan="2" style="border: 1px solid black;">ACUTAL LENGTH
                                        BEFORE WASH
                                </th>
                                <th colspan="2" style="border: 1px solid black;">ACTUAL LENGTH
                                        AFTER WASH
                                </th>
                                <th colspan="2" style="border: 1px solid black;">AVERAGE LENGTH
                                        AFTER WASH
                                </th>
                                <th colspan="2" style="border: 1px solid black;">AVERAGE SHRINKAGE %
                                </th>
                                <th colspan="2" style="border: 1px solid black;">FABRIC WIDTH INCHES
                                </th>
                                <th colspan="2" style="border: 1px solid black;">ACTUAL GSM</th>
                            </tr>
                            <tr style="border: 1px solid black;">
                                <th style="border: 1px solid black;">WARP</th>
                                <th style="border: 1px solid black;">WEFT</th>
                                <th style="border: 1px solid black;">WARP</th>
                                <th style="border: 1px solid black;">WEFT</th>
                                <th style="border: 1px solid black;">WARP</th>
                                <th style="border: 1px solid black;">WEFT</th>
                                <th style="border: 1px solid black;">WARP</th>
                                <th style="border: 1px solid black;">WEFT</th>
                                <th style="border: 1px solid black;">B.W</th>
                                <th style="border: 1px solid black;">A.W</th>
                                <th style="border: 1px solid black;">B.W</th>
                                <th style="border: 1px solid black;">A.W</th>
                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>

            </td>
        </tr>
        <tr>
            <td>
                <img id="imgAdd" src="../../../images/AddImange.jpg" style="width: 40px;" />
            </td>
        </tr>
    </table>

    <div id="DlgEditdialog" style="display: none">
        <table style="width: 100%">
            <tr>
                <td style="width: 80px; font-family: Calibri; font-weight: bold">Record No:-</td>
                <td style="width: 105px;">
                    <input type="text" id="txtRecordNo" class="textNormal" />

                </td>
                <td>
                    <input type="button" id="BtnSearch" class="btnNew" value="Search" />
                </td>
                <td align="right" colspan="7">

                    <input type="button" id="BtnShow" class="btnNew" value="Show" />
                </td>
            </tr>

            <tr>
                <td colspan="9">
                    <hr style="background-color: #eee; border: 0 none; color: #eee; height: 1px;" />
                </td>

            </tr>
            <tr>
                <td colspan="9">
                    <table id="TblEditShrinkage"></table>
                </td>

            </tr>
        </table>
    </div>

</asp:Content>

