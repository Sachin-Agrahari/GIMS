<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeBehind="GRN_BaleDetails.aspx.cs" Inherits="GIMS.ExportOrder.Entry.GRN.GRN_AgainstPO.GRN_BaleDetails" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">


    <link href="/JS/jqwidgets/styles/jqx.base.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <link href="/css/PurchaseOrder/Purchaseorder.css" rel="stylesheet" />

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>


    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <script type="text/javascript"> 
        var MatType = "F";
        $(document).ready(function () {
            var QueryStrType = new URLSearchParams(window.location.search).get('MatType');
            if (QueryStrType == "A") {
                MatType = "A";
                $('#LblmainHeading').text('GRN Accessory Entry');


                $('#lblSetAccessoryOrFabric').text('Accessory :');
                $('#lbSizePrint').text('Size :');
                $('#lbQualityType').text('Type :');

                //$('#tdAccessory').show();
                //$('#tdQuality').hide();
                //$('#lbQuality').hide();
                //$('#tdPrint').hide();
                //$('#lbPrint').hide();
                //$('#tdSize').show();
                //$('#tdType').show();
            }
            else {
                $('#lblSetAccessoryOrFabric').text('Fabric :');
                $('#lbSizePrint').text('Print :');
                $('#lbQualityType').text('Quality :');
                //$('#tdType').hide();
                //$('#lbType').hide();
                //$('#lbSize').hide();
                //$('#tdSize').hide();
            }
        });

        var apiUrl = "http://192.168.41.19:93/Api";
        var URL = "GRN_BaleDetails.aspx";
        var Compcode = "";
        var GrnQty = 0;
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;
        var NumberWithMinus = /[0-9\._-]/g;
        var UserId = "";
        var GrnStyle = [];
        var StyleID = "";
        function onCheckboxClick() {


            const checkbox = document.getElementById("chkbox");
            var BuyerID = $("#DDLBuyer").igCombo('value');
            var StyleID = $("#DDLStyle").igCombo('value');
            if (checkbox.checked) {
                $('#DDLmdlGrn').prop('disabled', false);
                $("#GrdGrnList").jqGrid('clearGridData', true);
                BindBuyerStyleGrn(BuyerID, StyleID, MatType);
            }
            else {
                $('#DDLmdlGrn').prop('disabled', true);
                $("#DDLmdlGrn").igCombo("option", "dataSource", []);
                $("#GrdGrnList").jqGrid('clearGridData', true);
                BindSearchGrid(BuyerID, StyleID, "", MatType)
            }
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
        function OnLoadCallEditMethod(ApiPort, CompD, User) {
            $('#DDLmdlGrn').prop('disabled', true);
            UserId = User;
            apiUrl = ApiPort;
            Compcode = CompD;

            $('#txtInspectionDate').datepicker({ dateFormat: 'dd-M-yy' });

            BindGrnNo(Compcode);
            BindGrnFabric("");
            BindGrnFabricColour("", 0);
            BindGrnFabricPrint("", 0, 0);
            BindGrnFabricQuality("", 0, 0, 0);

            BindGrnBuyer();
            BindGrnStyle(0);
            BindSearchGrid(0, 0, "", MatType);
            //   $("#DDLFabric").igCombo();
            //   $("#DDLColour").igCombo();

            $("#BtnSave").click(function () {
                $("#BtnSave").hide();
                Save();
            });
            $("#BtnCancel").click(function () {
                location.reload();
            });


            $("#btnGo").click(function () {
                $("#DvSearch").dialog({
                    width: 1100,
                    height: 550,
                    resizable: false,
                    modal: true,
                    autoOpen: false,
                    position: ['center', 'center'],
                    title: 'GRN Search'

                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

                $('#DvSearch').dialog('open');
            });

            $('#txtInspectionDate').change(function () {

                //var GrnNo = $('#DDLGrnNo').val();
                var GrnNo = $('#lblGrnNo').text();
                var Date = $('#txtInspectionDate').val();
                $('#txtGRNNO').text('GRN No: ' + GrnNo);
                $('#txtDATE').text('Date: ' + Date);

                $("#DvsaveRemarks").dialog({
                    width: 500,
                    height: 220,
                    resizable: false,
                    modal: true,
                    autoOpen: false,
                    position: ['center', 'center'],
                    title: 'Save Inspection '
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");
                //if (GrnNo == null || GrnNo == "") {
                //    alert("Please select GrnNo")
                //    return
                //}
                $('#DvsaveRemarks').dialog('open');
            });

        }
        function SubmitRemark() {
            //var GrnNo = $("#DDLGrnNo").igCombo('value');
            var GrnNo = $("#lblGrnNo").text();
            var Date = $('#txtInspectionDate').val();
            var Remark = $('#txtRemark').val();

            let data = {
                GRN_NO: GrnNo,
                Date: Date,
                Remarks: Remark
            };

            $.ajax({
                type: "POST",
                url: `${URL}/saveRemarks`,
                data: JSON.stringify(data),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    alert(response.d);
                },
                error: function (xhr, status, error) {
                    alert("Failed to save the data: " + error);
                }
            });
        }

        async function BindGrnBuyer() {

            let url = `${apiUrl}/FabricPoints/GetGrnNoBuyer?Compcode=${Compcode}`

            let res = await fetch(url)
            let data = await res.json()
            let sou = data.map(el => {
                return {
                    value: el.id,
                    label: el.Name,
                }
            })

            $("#DDLBuyer").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "label",
                valueKey: "value",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "startsWith",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                virtualization: true,
                selectionChanged: function (evt, ui) {
                    var BuyerID = $("#DDLBuyer").igCombo('value');
                    BindGrnStyle(BuyerID);
                }
            });

        }

        async function BindGrnStyle(BuyerID) {

            let url = `${apiUrl}/FabricPoints/GetGrnNoStyle?Compcode=${Compcode}&BuyerID=${BuyerID}`

            let res = await fetch(url)
            let data = await res.json()
            let sou = data.map(el => {
                return {
                    value: el.id,
                    label: el.StyleNo,
                }
            })

            $("#DDLStyle").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "label",
                valueKey: "value",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "startsWith",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                virtualization: true,
                selectionChanged: function (evt, ui) {
                    var BuyerID = $("#DDLBuyer").igCombo('value');
                    var StyleID = $("#DDLStyle").igCombo('value');
                    const checkbox = document.getElementById("chkbox");
                    if (checkbox.checked) {
                        BindBuyerStyleGrn(BuyerID, StyleID, MatType);
                    }
                    else {
                        BindSearchGrid(BuyerID, StyleID, "", MatType);
                    }
                }
            });

        }


        function BindBuyerStyleGrn(BuyerID, StyleID, MatType) {

            $.ajax({
                type: "POST",
                url: `${URL}/GetStyleGrnNo`,
                data: JSON.stringify({ CompCode: Compcode, BuyerId: BuyerID, StyleId: StyleID, MatType: MatType }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {
                    var data = response.d;
                    var sou = data.map(function (el) {
                        return {
                            value: el.Grn_no,
                            label: el.Grn_no
                        };
                    });

                    $("#DDLmdlGrn").igCombo({
                        dataSource: sou,
                        width: 200,
                        height: 28,
                        dropDownWidth: 350,
                        dropDownHeight: 600,
                        textKey: "label",
                        valueKey: "value",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "startsWith",
                        placeHolder: "Focus me...",
                        dropDownOrientation: "bottom",
                        autoSelectFirstMatch: false,
                        virtualization: true,
                        selectionChanged: function (evt, ui) {
                            var selectedBuyerID = $("#DDLBuyer").igCombo('value');
                            var selectedStyleID = $("#DDLStyle").igCombo('value');
                            var selectedGrnNo = $("#DDLmdlGrn").igCombo('value');
                            BindSearchGrid(selectedBuyerID, selectedStyleID, selectedGrnNo, MatType);
                        }
                    });
                },
                error: function (xhr, status, error) {
                    console.error("AJAX error:", error);
                }
            });
        }


        function GetGrnStyle(GrnNo, StyleId, MatType) {
            if (GrnStyle.length <= 0) {
                $.ajax({
                    type: "POST",
                    url: `${URL}/GetGrnStyle`,
                    data: JSON.stringify({ GrnNo: GrnNo, MatType: MatType }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        GrnStyle = response.d;
                    },
                });
            }
        }




        //function getDatabyList(Grn_no, FabricId, PrintId, ColourId, QualityId, STYLENO, StyleId,
        //    InspectionDate, BuyerId, Fabric, Print, Colour, Quality, Recvd_qty, Size, SizeId, Types, TypeId, ACCESSORY, AccessoryId) {

        function getDatabyList(rowID) {

            var Grn_no = $('#GrdGrnList').jqGrid('getCell', rowID, 'Grn_no');
            var FabricId = $('#GrdGrnList').jqGrid('getCell', rowID, 'FabricId');
            var PrintId = $('#GrdGrnList').jqGrid('getCell', rowID, 'PrintId');
            var ColourId = $('#GrdGrnList').jqGrid('getCell', rowID, 'ColourId');
            var QualityId = $('#GrdGrnList').jqGrid('getCell', rowID, 'QualityId');
            var STYLENO = $('#GrdGrnList').jqGrid('getCell', rowID, 'STYLENO');
            var StyleId = $('#GrdGrnList').jqGrid('getCell', rowID, 'StyleId');
            var InspectionDate = $('#GrdGrnList').jqGrid('getCell', rowID, 'InspectionDate');
            var BuyerId = $('#GrdGrnList').jqGrid('getCell', rowID, 'BuyerId');
            var Fabric = $('#GrdGrnList').jqGrid('getCell', rowID, 'Fabric');
            var Print = $('#GrdGrnList').jqGrid('getCell', rowID, 'Print');
            var Colour = $('#GrdGrnList').jqGrid('getCell', rowID, 'Colour');
            var Quality = $('#GrdGrnList').jqGrid('getCell', rowID, 'Quality');
            var Recvd_qty = $('#GrdGrnList').jqGrid('getCell', rowID, 'Recvd_qty');
            var Size = $('#GrdGrnList').jqGrid('getCell', rowID, 'Size');
            var SizeId = $('#GrdGrnList').jqGrid('getCell', rowID, 'SizeId');
            var Types = $('#GrdGrnList').jqGrid('getCell', rowID, 'Types');
            var TypeId = $('#GrdGrnList').jqGrid('getCell', rowID, 'TypeId');
            var ACCESSORY = $('#GrdGrnList').jqGrid('getCell', rowID, 'ACCESSORY');
            var AccessoryId = $('#GrdGrnList').jqGrid('getCell', rowID, 'AccessoryId');

            GrnStyle = [];
            StyleID = StyleId;
            GetGrnStyle(Grn_no, StyleId, MatType);
            $('#lblGrnNo').text(Grn_no);

            if (MatType == 'F') {
                $('#lblMatName').text(Fabric);
                $('#lblPrintSize').text(Print);
                $('#lblQualityType').text(Quality);
            }
            else {
                $('#lblMatName').text(ACCESSORY);
                $('#lblPrintSize').text(Size);
                $('#lblQualityType').text(Types);
            }


            $('#lblColor').text(Colour);

            $('#lblGrnQty').text("GRN Qty : " + Recvd_qty);


            GrnQty = Recvd_qty;

            $('#hdSelectedRow').val(rowID);
            $('#hdFabricID').val(FabricId);
            $('#hdColorID').val(ColourId);
            $('#hdPrintID').val(PrintId);
            $('#hdQualityID').val(QualityId);
            $('#hdStyleID').val(StyleId);
            $('#hdSizeID').val(SizeId);
            $('#hdTypeID').val(TypeId);
            $('#hdAccessoryID').val(AccessoryId);

            //BindGrnNo(Compcode, Grn_no);
            //BindGrnFabric(Grn_no, FabricId);
            //BindGrnFabricColour(Grn_no, FabricId, ColourId);
            //BindGrnFabricPrint(Grn_no, FabricId, ColourId, PrintId);
            //BindGrnFabricQuality(Grn_no, FabricId, PrintId, ColourId, QualityId);

            BindBaleEntry(Grn_no, FabricId, ColourId, PrintId, QualityId, StyleId, BuyerId, AccessoryId, SizeId, TypeId);
            //BindGrnFabricColourQty(Grn_no, Fabric, Colour, PrintId, QualityId, StyleId, MatType,SizeId,TypeId,AccessoryId);
            $("#lblStyle").text((STYLENO != "undefined" ? STYLENO : ""));
            $("#hdStyleID").val(StyleId);
            $("#txtInspectionDate").val(InspectionDate);
            $('#DvSearch').dialog('close');
        }

        function rowSelectButton(cellvalue, options, rowObject) {
            //return '<input  type="button" class="Button" style="float:right" onClick="getDatabyList(\'' + rowObject.Grn_no + '\',\''
            //    + rowObject.FabricId + '\',\'' + rowObject.PrintId + '\',\'' + rowObject.ColourId + '\',\'' + rowObject.QualityId
            //    + '\',\'' + rowObject.STYLENO + '\',\'' + rowObject.StyleId + '\',\'' + rowObject.InspectionDate + '\',\'' + rowObject.BuyerId + '\',\''
            //    + rowObject.Fabric + '\',\'' + rowObject.Print + '\',\'' + rowObject.Colour + '\',\'' + rowObject.QUALITY + '\',\''
            //    + rowObject.Recvd_qty + '\',\'' + rowObject.Size + '\',\'' + rowObject.SizeId + '\',\''
            //    + rowObject.Types + '\',\'' + rowObject.TypeId + '\',\'' + rowObject.ACCESSORY + '\',\'' + rowObject.AccessoryId + '\')" value="Select">'

            return '<input  type="button" class="Button" style="float:right" onClick="getDatabyList(\'' + options.rowId + '\')" value="Select">'

        }

        function BindSearchGrid(BuyerID, StyleID, GrnNo, MatType) {
            var GrnWise = $('#chkbox').is(':checked') ? 1 : 0;
            // Unload existing grid
            $('#GrdGrnList').jqGrid('GridUnload');

            // Make AJAX call to server-side WebMethod
            $.ajax({
                type: "POST",
                url: `${URL}/GetGrnList`,
                data: JSON.stringify({ CompCode: Compcode, BuyerId: BuyerID, StyleId: StyleID, GrnNo: GrnNo, GrnWise: GrnWise, MatType: MatType }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var data = response.d;


                    $("#GrdGrnList").jqGrid({
                        datatype: "local",
                        data: data,
                        colModel: [
                            { label: 'STYLENO', name: 'STYLENO', width: 80, align: 'left', search: true },
                            { label: 'Grn_no', name: 'Grn_no', width: 80, align: 'left', search: true },
                            { label: 'Fabric', name: 'Fabric', width: 100, align: 'left', search: true, hidden: (MatType === "A") },
                            { label: 'Print', name: 'Print', width: 60, align: 'left', search: true, hidden: (MatType === "A") },
                            { label: 'Colour', name: 'Colour', width: 150, align: 'left', search: true },
                            { label: 'Quality', name: 'QUALITY', width: 100, align: 'left', search: false, hidden: (MatType === "A") },
                            { label: 'Size', name: 'Size', width: 100, align: 'left', search: true, hidden: (MatType === "F") },
                            { label: 'Types', name: 'Types', width: 100, align: 'left', search: true, hidden: (MatType === "F") },
                            { label: 'ACCESSORY', name: 'ACCESSORY', width: 100, align: 'left', search: true, hidden: (MatType === "F") },
                            { label: 'Received Qty', name: 'Recvd_qty', width: 60, align: 'right', search: false },
                            { label: '', name: 'FabricId', hidden: true },
                            { label: '', name: 'PrintId', hidden: true },
                            { label: '', name: 'ColourId', hidden: true },
                            { label: '', name: 'QualityId', hidden: true },
                            { label: '', name: 'StyleId', hidden: true },
                            { label: '', name: 'BuyerId', hidden: true },
                            { label: '', name: 'SizeId', hidden: true },
                            { label: '', name: 'TypeId', hidden: true },
                            { label: '', name: 'AccessoryId', hidden: true },
                            { label: '', name: 'InspectionDate', hidden: true },
                            { name: '', index: 'Grn_No', align: 'left', width: 100, search: true, formatter: rowSelectButton }
                        ],
                        height: 250,
                        width: 1000,
                        rowNum: 2000,
                        rowList: [2000, 4000, 6000],
                        sortname: "Grn_no",
                        sortorder: "desc",
                        viewrecords: true
                    });

                    // Enable filter toolbar
                    jQuery("#GrdGrnList").jqGrid('filterToolbar', {
                        autosearch: true,
                        reloadAfterSubmit: false,
                        stringResult: true,
                        searchOnEnter: false,
                        defaultSearch: "cn"
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Error fetching data: " + error);
                }
            });
        }

        async function BindGrnNo(CompCode, GrnNo) {

            var currentDate = new Date();
            // Subtract 2 months
            currentDate.setMonth(currentDate.getMonth() - 4);
            // Format the date (optional)
            var year = currentDate.getFullYear();
            var month = String(currentDate.getMonth() + 1).padStart(2, '0'); // Months are zero-indexed
            var day = String(currentDate.getDate()).padStart(2, '0');
            // Create a formatted date string
            var fromDate = `${year}-${month}-${day}`;

            currentDate = new Date();
            // Format the date (optional)
            var year = currentDate.getFullYear();
            var month = String(currentDate.getMonth() + 1).padStart(2, '0'); // Months are zero-indexed
            var day = String(currentDate.getDate()).padStart(2, '0');
            // Create a formatted date string
            var toDate = `${year}-${month}-${day}`;

            let url = `${apiUrl}/FabricPoints/GetGrnNoBetweenDate?compcode=${CompCode}&fromDate=${fromDate}&toDate=${toDate}`
            let res = await fetch(url)
            let data = await res.json()
            let sou = data.map(el => {
                return { value: el.Grn_no, label: el.Grn_no }
            })


            $("#DDLGrnNo").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "value",
                valueKey: "label",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "startsWith",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                virtualization: true,
                selectionChanged: function (evt, ui) {
                    var GRN_No = $("#DDLGrnNo").igCombo('value');
                    BindGrnFabric(GRN_No);
                    // BindBaleEntry(GRN_No)
                }
            });

            if (GrnNo)
                $("#DDLGrnNo").igCombo('value', GrnNo);

        }

        async function BindGrnFabric(GRN_No, FabricId) {

            let url = `${apiUrl}/FabricPoints/GetGrnFabric?GRN_No=${GRN_No}`
            console.log(url);
            let res = await fetch(url)
            let data = await res.json()
            let sou = data.map(el => {
                return {
                    value: el.id,
                    label: el.FABRIC1,
                }
            })

            $("#DDLFabric").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "label",
                valueKey: "value",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "startsWith",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                virtualization: true,
                selectionChanged: function (evt, ui) {

                    var GRN_No = $("#DDLGrnNo").igCombo('value');
                    var Fabric = $("#DDLFabric").igCombo('value');

                    // BindGrnFabricPrint(GRN_No, Fabric)
                    BindGrnFabricColour(GRN_No, Fabric)

                }
            });


            if (FabricId)
                $("#DDLFabric").igCombo('value', FabricId);

        }

        //function BindGrnFabricColourQty(GRN_No, Fabric, Colour, PrintId, QualityId, StyleId, MatType,SizeId,TypeId,AccessoryId) {

        //        $.ajax({
        //            type: "POST",
        //            url: `${URL}/GetQuantity`,
        //            data: JSON.stringify({ 
        //                GRN_No: GRN_No, 
        //                FabricId: Fabric, 
        //                Colour: Colour, 
        //                PrintId: PrintId, 
        //                QualityId: QualityId,
        //                StyleId: StyleId,
        //                MatType: MatType ,
        //                TypeId: TypeId, 
        //                SizeId: SizeId, 
        //                AccessoryId: AccessoryId

        //            }),
        //            contentType: "application/json; charset=utf-8",
        //            dataType: "json",
        //            success: function (res) {
        //                var data = res.d;
        //                 $.each(data, function(i, v) {
        //                    GrnQty = v.Recvd_qty;
        //                 });
        //            }
        //        });
        //}

        async function BindGrnFabricColour(GRN_No, Fabric, ColourId) {

            let url = `${apiUrl}/FabricPoints/GetGrnFabricColour?GRN_No=${GRN_No}&FabricId=${Fabric}`
            console.log(url)
            let res = await fetch(url)
            let data = await res.json()
            let sou = data.map(el => {
                return {
                    value: el.id,
                    label: el.NAME,
                }
            })
            $("#DDLColour").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "label",  
                valueKey: "value",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "startsWith",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                virtualization: true,
                selectionChanged: function (evt, ui) {

                    var GRN_No = $("#DDLGrnNo").igCombo('value');
                    var Fabric = $("#DDLFabric").igCombo('value');
                    var ColourId = $("#DDLColour").igCombo('value');
                    var PrintId = $("#DDLPrint").igCombo('value');
                    BindGrnFabricPrint(GRN_No, Fabric, ColourId)
                    //BindGrnFabricQuality(GRN_No, Fabric, PrintId, ColourId)

                    // BindBaleEntry(GRN_No, Fabric, Colour);
                    //  BindGrnFabricColourQty(GRN_No, Fabric, ColourId);
                }
            });
            // if (sou.length == 1) {
            //    $("#DDLColour").igCombo('value',  sou[0]?.value).trigger("selectionChanged");
            //}
            //if (sou.length === 1) {
            //    // Set the value
            //    $("#DDLColour").igCombo('value', sou[0] ?.value);

            //    $("#DDLColour").igCombo("option", "selectionChanged").call(
            //        $("#DDLColour"), // Pass the element
            //        null, // Event (not needed)
            //        { items: [{ value: sou[0] ?.value }] } // Simulate event data
            //    );
            //}


            if (ColourId)
                $("#DDLColour").igCombo('value', ColourId);
        }

        async function BindGrnFabricQuality(GRN_No, Fabric, PrintId, ColourId, Quality) {

            let url = `${apiUrl}/FabricPoints/GetGrnFabricQuality?GRN_No=${GRN_No}&FabricId=${Fabric}&PrintId=${PrintId}&ColorId=${ColourId}`
            console.log(url)
            let res = await fetch(url)
            let data = await res.json()
            let sou = data.map(el => {
                return {
                    value: el.id,
                    label: el.NAME,
                }
            })
            $("#DDLQuality").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "label",
                valueKey: "value",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "startsWith",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                virtualization: true,
                selectionChanged: function (evt, ui) {

                    //var GRN_No = $("#DDLGrnNo").igCombo('value');
                    //var Fabric = $("#DDLFabric").igCombo('value');
                    //var Colour = $("#DDLColour").igCombo('value');
                    //BindBaleEntry(GRN_No, Fabric, Colour); 

                    var GRN_No = $("#DDLGrnNo").igCombo('value');
                    var Fabric = $("#DDLFabric").igCombo('value');
                    var ColourId = $("#DDLColour").igCombo('value');
                    var PrintId = $("#DDLPrint").igCombo('value');
                    var QualityId = $("#DDLQuality").igCombo('value');



                    BindBaleEntry(GRN_No, Fabric, ColourId, PrintId, QualityId);
                    BindGrnFabricColourQty(GRN_No, Fabric, Colour, PrintId, QualityId, StyleId, MatType, SizeId, TypeId, AccessoryId);

                }
            });

            if (Quality)
                $("#DDLQuality").igCombo('value', Quality);

            //if (sou.length == 1) {
            //    console.log("Quality ",sou[0] ?.value);
            //    $("#DDLQuality").igCombo('index', sou[0]?.value);

            //    $("#DDLQuality").igCombo("option", "selectionChanged").call(
            //        $("#DDLQuality"), // Pass the element
            //        null, // Event (not needed)
            //        { items: [{ value: sou[0]?.value }] } // Simulate event data
            //    );
            //}
        }

        async function BindGrnFabricPrint(GRN_No, Fabric, ColorId, PrintId) {

            let url = `${apiUrl}/FabricPoints/GetGrnFabricPrint?GRN_No=${GRN_No}&FabricId=${Fabric}&ColorId=${ColorId}`
            console.log(url)
            let res = await fetch(url)
            let data = await res.json()
            let sou = data.map(el => {
                return {
                    value: el.id,
                    label: el.NAME,
                }
            })

            $("#DDLPrint").igCombo({
                dataSource: sou,
                width: 200,
                height: 28,
                dropDownWidth: 350,
                dropDownHeight: 600,
                textKey: "label",
                valueKey: "value",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "startsWith",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                autoSelectFirstMatch: false,
                virtualization: true,
                selectionChanged: function (evt, ui) {

                    var GRN_No = $("#DDLGrnNo").igCombo('value');
                    var Fabric = $("#DDLFabric").igCombo('value');
                    var ColourId = $("#DDLColour").igCombo('value');
                    var PrintId = $("#DDLPrint").igCombo('value');

                    BindGrnFabricQuality(GRN_No, Fabric, PrintId, ColourId)

                }
            });
            //if (sou.length == 1) {
            //    $("#DDLPrint").igCombo('value', sou[0] ?.value);
            //    $("#DDLPrint").igCombo("option", "selectionChanged").call(
            //        $("#DDLPrint"), // Pass the element
            //        null, // Event (not needed)
            //        { items: [{ value: sou[0] ?.value }] } // Simulate event data
            //    );
            //}

            if (PrintId)
                $("#DDLPrint").igCombo('value', PrintId);
        }


        function BindBaleEntry(Grn_No, Fabric, Colour, PrintId, QualityId, StyleId, BuyerID, AccessoryId, SizeId, TypeId) {
            var GrnWise = $('#chkbox').is(':checked') ? 1 : 0;
            $('#GrdBaleEntry').jqGrid('GridUnload');
            $("#GrdBaleEntry").jqGrid({
                url: URL + "/BindBaleEntry",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Grn_No: Grn_No, Fabric: Fabric, Colour: Colour, PrintId: PrintId, QualityId: QualityId, StyleId: StyleId, GrnWise: GrnWise, MatType: MatType, AccessoryId: AccessoryId, SizeId: SizeId, TypeId: TypeId },
                colNames: ['', 'Style', 'Role No', 'Bale No', 'Quantity', 'Lot No.', 'Shade', 'Mill Role No', 'Mill Lot No', 'Passed Qty', 'Rejected<br> Qty', 'Un Inspected<br>Qty', 'Shortage <br> Qty', 'Used In Style', ''],
                colModel: [
                    { name: 'bale_id', index: 'bale_id', hidden: true, formatter: Txtbale_id },
                    { name: 'StyleId', index: 'Style', align: 'right', width: 100, formatter: ddlstyle },
                    { name: 'Role_No', index: 'Role_No', align: 'right', width: 100, formatter: TxtRole_No },
                    { name: 'Bale_No', index: 'Bale_No', align: 'right', width: 100, formatter: TxtBale_No },
                    { name: 'Quantity', index: 'Quantity', align: 'right', width: 100, formatter: TxtQuantity },
                    { name: 'Lot_No', index: 'Lot_No', align: 'right', width: 100, formatter: TxtLot_No },
                    { name: 'Shade', index: 'Shade', align: 'right', width: 100, formatter: ddlShade },
                    { name: 'MillRole_No', index: 'MillRole_No', align: 'right', width: 100, formatter: TxtMillRole_No },
                    { name: 'MillLot_No', index: 'MillLot_No', align: 'right', width: 100, formatter: TxtMillLot_No },
                    { name: 'Passed_Qty', index: 'Passed_Qty', align: 'right', width: 100, formatter: TxtPassed_Qty },
                    { name: 'Rejected_Qty', index: 'Rejected_Qty', align: 'right', width: 100, formatter: TxtRejected_Qty },
                    { name: 'Un_InspectedQty', index: 'Un_InspectedQty', align: 'right', width: 100, formatter: TxtUn_InspectedQty },
                    { name: 'Shortage_Qty', index: 'Shortage_Qty', align: 'right', width: 100, formatter: TxtShortage_Qty },
                    { name: 'UsedStyle', index: 'UsedStyle', align: 'right', width: 300, formatter: ddlUsedStyle },
                    { name: 'Passfail', index: 'Passfail', hidden: true, formatter: TxtPassfail }
                ],

                //rowattr: function (rd) {
                //    if (rd.Passfail && rd.Passfail.trim() !== "") {
                //        return {
                //            "style": "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;"
                //        };
                //    }
                //    return {};
                //},
                //cellattr: function (rowId, tv, rowObject, cm, rdata) {
                //    if (rowObject.Passfail && rowObject.Passfail.trim() !== "") {
                //        return "style='background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;'";
                //    }
                //    return '';
                //},

                height: 480,
                width: 1100,
                rowNum: 20000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                footerrow: true,
                cmTemplate: { sortable: false },
                resizeStop: function () {
                },
                loadComplete: function () {
                    CalculateBaleEntryFooter('');

                    $('#TxtBale_No').prop('disabled', true);
                    $('#TxtQuantity').prop('disabled', true);
                    $('#TxtPassed_Qty').prop('disabled', true);
                    $('#TxtRejected_Qty').prop('disabled', true);
                    $('#TxtUn_InspectedQty').prop('disabled', true);
                    $('#TxtShortage_Qty').prop('disabled', true);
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




        function ddlUsedStyle(cellvalue, options, rowObject) {
            var rowId = options.rowId;
            var inputId = "UsedStyle_" + rowId;
            var inputHtml = '<input type="text" id="' + inputId + '" style="width:200px; height:28px;" placeholder="Search Buyer..."/>';

            var BuyerID = $("#DDLBuyer").igCombo('value');


            setTimeout(function () {
                $.ajax({
                    type: "POST",
                    url: URL + "/GetUsedStyle",
                    data: JSON.stringify({ compCode: Compcode, BuyerID: BuyerID }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        let data = response.d;

                        let sou = data.map(el => ({
                            value: el.StyleId,
                            label: el.STYLENO
                        }));

                        $("#" + inputId).igCombo({
                            dataSource: sou,
                            width: 200,
                            height: 28,
                            dropDownWidth: 350,
                            dropDownHeight: 600,
                            textKey: "label",
                            valueKey: "value",
                            footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                            filteringType: "local",
                            filteringCondition: "contains",
                            highlightMatchesMode: "startsWith",
                            placeHolder: "Search Buyer...",
                            dropDownOrientation: "bottom",
                            autoSelectFirstMatch: false,
                            virtualization: true
                        });

                        if (cellvalue) {
                            $("#" + inputId).igCombo("value", cellvalue);
                        }
                        let selectedValue = (rowObject.UsedStyle || cellvalue || "").toString();
                        if (sou.some(item => item.value === selectedValue)) {
                            $("#" + inputId).igCombo("value", selectedValue);
                        } else {
                            console.warn("Selected value not found in the source list:", selectedValue);
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error("Error fetching UsedStyle:", error);
                    }
                });
            }, 0);

            return inputHtml;
        }



        function TxtMillRole_No(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtMillRole_No' + options.rowId + '" value="' + rowObject.MillRole_No + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '"  ';
            strRet += '   maxlength="20" onclick="select();">';
            return strRet;
        }

        function TxtMillLot_No(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtMillLot_No' + options.rowId + '" value="' + rowObject.MillLot_No + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '"  ';
            strRet += '   maxlength="20" onclick="select();">';
            return strRet;
        }


        function TxtRole_No(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtRole_No' + options.rowId + '" value="' + rowObject.Role_No + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + ' "  ';
            strRet += '   maxlength="20" onclick="select();">';
            return strRet;
        }
        function TxtBale_No(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtBale_No' + options.rowId + '" value="' + rowObject.Bale_No + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '"  ';
            strRet += '   maxlength="20" onclick="select();">';
            return strRet;
        }

        function TxtLot_No(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtLot_No' + options.rowId + '" value="' + rowObject.Lot_No + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '"  ';
            strRet += '    maxlength="20" onclick="select();">';
            return strRet;
        }

        function ddlstyle(cellvalue, options, rowObject) {
            var strRet = '<select id="ddlStyle-' + options.rowId + '" style="width:100%; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '">';
            strRet += '<option value="">--Please Select--</option>';
            $.each(GrnStyle, function (i, v) {
                var selected = (parseInt(v.StyleID) === parseInt(rowObject.StyleId)) ? ' selected' : '';
                strRet += `<option value="${v.StyleID}"${selected}>${v.Styleno}</option>`;
            });
            strRet += '</select>';
            return strRet;
        }


        function ddlShade(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<select id="ddlShade-' + options.rowId + '" style="width:100%; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '" > ';
            strRet += '<option value=""></option>';
            strRet += '<option value="A">A</option>';
            strRet += '<option value="B">B</option>';
            strRet += '<option value="C">C</option>';
            strRet += '<option value="D">D</option>';
            strRet += '<option value="E">E</option>';
            strRet += '<option value="F">F</option>';
            strRet += '<option value="G">G</option>';
            strRet += '<option value="H">H</option>';
            strRet += '<option value="I">I</option>';
            strRet += '</select>';
            return strRet;
        }

        function Txtbale_id(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="hidden" id="Txtbale_id' + options.rowId + '" value="' + rowObject.bale_id + '">';
            return strRet;
        }

        function TxtPassfail(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="hidden" id="TxtPassfail' + options.rowId + '" value="' + rowObject.Passfail + '">';
            return strRet;
        }


        function TxtQuantity(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="number" id="TxtQuantity' + options.rowId + '" value="' + rowObject.Quantity + '" min="0"   step=".01" style="text-align:right;width:90%;border: 1px solid #a5c8e4; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '"  ';
            strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();" onkeyup="CalculateBaleEntryFooter(this);">';
            return strRet;
        }
        function TxtPassed_Qty(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtPassed_Qty' + options.rowId + '" value="' + rowObject.Passed_Qty + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '"  ';
            strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();" onkeyup="CalculateBaleEntryFooter(this);">';
            return strRet;
        }
        function TxtRejected_Qty(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtRejected_Qty' + options.rowId + '" value="' + rowObject.Rejected_Qty + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4;' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '"  ';
            strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();" onkeyup="CalculateBaleEntryFooter(this);">';
            return strRet;
        }
        function TxtUn_InspectedQty(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtUn_InspectedQty' + options.rowId + '" value="' + rowObject.Un_InspectedQty + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4; ' + (rowObject.Passfail && rowObject.Passfail.trim() !== "" ? "background-color: #f0f0f0; color: #999; pointer-events: none; opacity: 0.6;" : "" ) + '"  ';
            strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();" onkeyup="AddNewRows(event,this);">';
            return strRet;
        }
        function TxtShortage_Qty(cellvalue, options, rowObject) {
            var strRet = '';
            strRet = '<input type="text" id="TxtShortage_Qty' + options.rowId + '" value="' + rowObject.Shortage_Qty + '" style="text-align:right;width:90%;border: 1px solid #a5c8e4; "  ';
            strRet += '  onkeypress="return restrictInput(this, event,  integerOnly,3);" maxlength="8" onclick="select();"  disabled="disabled">';
            return strRet;
        }
        function AddNewRows(e, ctrl) {
            if (e.keyCode == 13) {
                GetBaleEntry(1);
            }

            CalculateBaleEntryFooter(ctrl);
        }
        function GetBaleEntry(Type) {
            debugger;
            var GridJdata = new Array();
            var idDetails = jQuery("#GrdBaleEntry").getDataIDs();

            var Countarr = 0;
            if (Type == 0) {
                for (var j = 0; j < 1; j++) {
                    var CurrRow = idDetails[j];

                    GridJdata[Countarr] = {
                        "bale_id": '0'
                        , "StyleId": StyleID
                        , "Role_No": 0
                        , "Bale_No": 0
                        , "Quantity": 0
                        , "Passed_Qty": 0
                        , "Rejected_Qty": 0
                        , "Un_InspectedQty": 0
                        , "Shortage_Qty": 0
                        , "MillLot_No": 0
                        , "MillRole_No": 0
                        , "Passfail": ""
                    }
                    Countarr += 1;
                }
            }
            else {

                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = idDetails[j];

                    GridJdata[Countarr] = {
                        "bale_id": $('#Txtbale_id' + CurrRow).val()
                        , "StyleId": $('#ddlStyle-' + CurrRow).val()
                        , "Role_No": $('#TxtRole_No' + CurrRow).val()
                        , "Bale_No": $('#TxtBale_No' + CurrRow).val()
                        , "Quantity": $('#TxtQuantity' + CurrRow).val()
                        , "Passed_Qty": $('#TxtPassed_Qty' + CurrRow).val()
                        , "Rejected_Qty": $('#TxtRejected_Qty' + CurrRow).val()
                        , "Un_InspectedQty": $('#TxtUn_InspectedQty' + CurrRow).val()
                        , "Shortage_Qty": $('#TxtShortage_Qty' + CurrRow).val()
                        , "Shade": $('#ddlShade-' + CurrRow).val()
                        , "MillLot_No": $('#TxtMillLot_No' + CurrRow).val()
                        , "MillRole_No": $('#TxtMillRole_No' + CurrRow).val()
                        , "Lot_No": $('#TxtLot_No' + CurrRow).val()
                        , "Passfail": $('#TxtPassfail' + CurrRow).val()
                    }
                    Countarr += 1;
                }

                Countarr = idDetails.length;
                GridJdata[Countarr] = {
                    "bale_id": '0'
                    , "StyleId": StyleID
                    , "Role_No": 0
                    , "Bale_No": 0
                    , "Quantity": 0
                    , "Passed_Qty": 0
                    , "Rejected_Qty": 0
                    , "Un_InspectedQty": 0
                    , "Shortage_Qty": 0
                    , "Shade": ""
                    , "MillLot_No": 0
                    , "MillRole_No": 0
                    , "Lot_No": ""
                    , "Passfail": ""
                }

            }

            var mydata = GridJdata;
            var Reccount = 0;
            jQuery("#GrdBaleEntry").jqGrid("clearGridData");
            for (var i = 0; i < mydata.length; i++) {
                Reccount += 1;
                jQuery("#GrdBaleEntry").jqGrid('addRowData', Reccount, mydata[i]);
            }

            $('#TxtBale_No' + (Countarr + 1)).focus();
            $('#TxtBale_No' + (Countarr + 1)).select();

            CalculateBaleEntryFooter('');
        }
        function CalculateBaleEntryFooter(Ctrl) {
            var idDetails = jQuery("#GrdBaleEntry").getDataIDs();

            var Quantity = 0, Passed_Qty = 0, Rejected_Qty = 0, Un_InspectedQty = 0, Shortage_Qty = 0;
            for (var i = 0; i < idDetails.length; i++) {
                var CurrRow = idDetails[i];

                Quantity += parseFloat($('#TxtQuantity' + CurrRow).val().trim() == '' ? '0' : $('#TxtQuantity' + CurrRow).val());
                Passed_Qty += parseFloat($('#TxtPassed_Qty' + CurrRow).val() == '' ? '0' : $('#TxtPassed_Qty' + CurrRow).val());
                Rejected_Qty += parseFloat($('#TxtRejected_Qty' + CurrRow).val() == '' ? '0' : $('#TxtRejected_Qty' + CurrRow).val());
                Un_InspectedQty += parseFloat($('#TxtUn_InspectedQty' + CurrRow).val() == '' ? '0' : $('#TxtUn_InspectedQty' + CurrRow).val());
                Shortage_Qty += parseFloat($('#TxtShortage_Qty' + CurrRow).val() == '' ? '0' : $('#TxtShortage_Qty' + CurrRow).val());
                var CtrId = $(Ctrl).attr('id');
                CalculateandvalidateBale(CurrRow, CtrId);
            }

            $('#GrdBaleEntry').jqGrid('footerData', 'set', { Bale_No: "" });
            $('#GrdBaleEntry').jqGrid('footerData', 'set', { Quantity: Quantity });
            $('#GrdBaleEntry').jqGrid('footerData', 'set', { Passed_Qty: Passed_Qty });
            $('#GrdBaleEntry').jqGrid('footerData', 'set', { Rejected_Qty: Rejected_Qty });
            $('#GrdBaleEntry').jqGrid('footerData', 'set', { Un_InspectedQty: Un_InspectedQty });
            $('#GrdBaleEntry').jqGrid('footerData', 'set', { Shortage_Qty: Shortage_Qty });


        }
        function CalculateandvalidateBale(CurrRow, Ctrl) {
            var Quantity = 0, Passed_Qty = 0, Rejected_Qty = 0, Un_InspectedQty = 0, Shortage_Qty = 0;



            Quantity = parseFloat($('#TxtQuantity' + CurrRow).val().trim() == '' ? '0' : $('#TxtQuantity' + CurrRow).val());
            Passed_Qty = parseFloat($('#TxtPassed_Qty' + CurrRow).val() == '' ? '0' : $('#TxtPassed_Qty' + CurrRow).val());
            Rejected_Qty = parseFloat($('#TxtRejected_Qty' + CurrRow).val() == '' ? '0' : $('#TxtRejected_Qty' + CurrRow).val());
            Un_InspectedQty = parseFloat($('#TxtUn_InspectedQty' + CurrRow).val() == '' ? '0' : $('#TxtUn_InspectedQty' + CurrRow).val());
            //Shortage_Qty = parseFloat($('#TxtShortage_Qty' + CurrRow).val() == '' ? '0' : $('#TxtShortage_Qty' + CurrRow).val());
            var TotOther = Passed_Qty + Rejected_Qty + Un_InspectedQty;
            $('#TxtShortage_Qty' + CurrRow).val(0);
            if (Quantity == 0) {
                $('#TxtPassed_Qty' + CurrRow).val(0);
                $('#TxtRejected_Qty' + CurrRow).val(0);
                $('#TxtUn_InspectedQty' + CurrRow).val(0);
            }
            if (Quantity < TotOther) {
                alert('Can`t enter more than Qty !');
                $('#' + Ctrl).val(0);
            }
            else {
                var BalQty = Quantity - TotOther;

                $('#TxtShortage_Qty' + CurrRow).val(BalQty);
            }
        }

        function Save() {

            var idDetails = jQuery("#GrdBaleEntry").getDataIDs();
            var TotalbalQty = 0;
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var BaleNo = ($('#TxtBale_No' + CurrRow).val().trim() == '0' ? '' : $('#TxtBale_No' + CurrRow).val());

                TotalbalQty += Number(($('#TxtQuantity' + CurrRow).val().trim() == '0' ? '' : $('#TxtQuantity' + CurrRow).val()));
                if (BaleNo != '' && BaleNo != '0') {

                    for (var k = 0; k < idDetails.length; k++) {
                        var GRow = idDetails[k];
                        if (CurrRow != GRow) {
                            var GBaleNo = ($('#TxtBale_No' + GRow).val().trim() == '0' ? '' : $('#TxtBale_No' + GRow).val());
                            if (GBaleNo == BaleNo) {
                                alert('Duplicate Bale No' + BaleNo);
                                $("#BtnSave").show();
                                return;
                            }
                        }

                    }
                }
            }

            if ((parseInt(GrnQty) * 1.10) < TotalbalQty) {
                alert("Total Roll Qty not more than 10% of GRN Qty");
                $("#BtnSave").show();
                return;
            }

            var BaleDetail = GetBaleDetail();
            var GRN_No = $("#lblGrnNo").text();
            //var Fabric = $("#DDLFabric").igCombo('value');
            //var Colour = $("#DDLColour").igCombo('value');

            var Fabric = $('#hdFabricID').val();
            var Colour = $('#hdColorID').val();
            var PrintId = $('#hdPrintID').val();
            var QualityId = $('#hdQualityID').val();
            var StyleID = $('#hdStyleID').val();
            var SizeID = $('#hdSizeID').val();
            var TypeID = $('#hdTypeID').val();
            var AccessoryID = $('#hdAccessoryID').val();

            //var PrintId = $("#DDLPrint").igCombo('value');
            //var QualityId = $("#DDLQuality").igCombo('value');
            //var StyleID = $("#hdStyleID").val();

            var InspectionDate = $("#txtInspectionDate").val();

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{Compcode:" + JSON.stringify(Compcode) +
                    ",Grn_No: " + JSON.stringify(GRN_No) +
                    ",Fabric:" + JSON.stringify(Fabric) +
                    ",Colour:" + JSON.stringify(Colour) +
                    ",PrintId:" + JSON.stringify(PrintId) +
                    ",QualityId:" + JSON.stringify(QualityId) +
                    ",BaleDetail:" + JSON.stringify(BaleDetail) +
                    ",User:" + JSON.stringify(UserId) +
                    ",StyleId:" + JSON.stringify(StyleID) +
                    ",InspectionDate:" + JSON.stringify(InspectionDate) +
                    ",MatType:" + JSON.stringify(MatType) +
                    ",AccessoryID:" + JSON.stringify(AccessoryID) +
                    ",TypeID:" + JSON.stringify(TypeID) +
                    ",SizeID:" + JSON.stringify(SizeID) +
                    "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    alert(response.d);
                    $("#BtnSave").show();
                    var rowID = $('#hdSelectedRow').val();
                    getDatabyList(rowID);
                    

                },
                error: function (textStatus, errorThrown) {
                    alert('Something going wrong  !');
                    $("#BtnSave").show();
                }

            });
        }

        function GetBaleDetail() {
            var idDetails = jQuery("#GrdBaleEntry").getDataIDs();
            var Countarr = 0;
            var GridJdata = new Array();

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                var BaleNo = ($('#TxtBale_No' + CurrRow).val().trim() == '0' ? '' : $('#TxtBale_No' + CurrRow).val());

                if (BaleNo != '' || parseInt($('#Txtbale_id' + CurrRow).val()) > 0) {

                    GridJdata[Countarr] = {
                        "bale_id": $('#Txtbale_id' + CurrRow).val()
                        , "Style": $('#ddlStyle-' + CurrRow).val()
                        , "Role_No": $('#TxtRole_No' + CurrRow).val()
                        , "Bale_No": $('#TxtBale_No' + CurrRow).val()
                        , "Quantity": $('#TxtQuantity' + CurrRow).val()
                        , "Passed_Qty": $('#TxtPassed_Qty' + CurrRow).val()
                        , "Rejected_Qty": $('#TxtRejected_Qty' + CurrRow).val()
                        , "Un_InspectedQty": $('#TxtUn_InspectedQty' + CurrRow).val()
                        , "Shortage_Qty": $('#TxtShortage_Qty' + CurrRow).val()
                        , "Shade": $('#ddlShade-' + CurrRow).val()
                        , "MillRole_No": $('#TxtMillRole_No' + CurrRow).val()
                        , "MillLot_No": $('#TxtMillLot_No' + CurrRow).val()
                        , "Lot_No": $('#TxtLot_No' + CurrRow).val()
                        , "Passfail": $('#TxtPassfail' + CurrRow).val()
                        , "UsedStyle": $('#UsedStyle_' + CurrRow).igCombo('value')
                    }
                    Countarr += 1;
                }
            }
            return GridJdata;
        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div id="dvSetHtml" style="min-width: 1100px; max-width: 1200px; margin: 0 auto; font-family: Arial, sans-serif; border: 1px solid #ccc; padding: 20px; background-color: #f9f9f9;">
        <input type="hidden" id="HCompcode" />

        <input type="hidden" id="hdFabricID" />
        <input type="hidden" id="hdAccessoryID" />
        <input type="hidden" id="hdSizeID" />
        <input type="hidden" id="hdTypeID" />
        <input type="hidden" id="hdStyleID" />
        <input type="hidden" id="hdColorID" />
        <input type="hidden" id="hdPrintID" />
        <input type="hidden" id="hdQualityID" />

        <input type="hidden" id="hdSelectedRow" />

        <table style="width: 100%; border-collapse: collapse;">
            <tr>
                <td colspan="5" style="font-size: 22px; font-weight: bold; color: #333; padding: 10px 0; border-bottom: 2px solid #12A1D1;">
                    <label id="LblmainHeading">GRN Bale Entry</label>
                </td>
            </tr>
            <tr style="height: 40px;">
                <td style="padding: 5px;">
                    <label style="font-weight: bold;">Grn No. :</label>
                    <label id="lblGrnNo" style="background-color: #fff;"></label>
                </td>
                <%--<td style="font-weight: bold; padding: 5px;" id="lblSetAccessoryOrFabric">Fabric :</td>--%>
                <td style="padding: 5px;">
                    <label id="lblSetAccessoryOrFabric" style="font-weight: bold;"></label>
                    <label id="lblMatName" style="background-color: #fff;"></label>
                </td>
                <%--<td style="font-weight: bold; padding: 5px;" id="lbSizePrint">Size :</td>--%>
                <td style="padding: 5px;">
                    <label id="lbSizePrint" style="font-weight: bold;"></label>
                    <label id="lblPrintSize" style="background-color: #fff;"></label>

                </td>


                <%--<td style="font-weight: bold; padding: 5px;">Style :</td>--%>
                <td style="padding: 5px;" id="tdStyle">
                    <label style="font-weight: bold;">Style :</label>
                    <label id="lblStyle" style="background-color: #fff;"></label>

                </td>
                <td style="padding: 5px;"></td>

            </tr>
            <tr style="height: 40px;">
                <%--<td style="font-weight: bold; padding: 5px;" id="lblColour">Colour :</td>--%>
                <td style="padding: 5px;">
                    <label id="lblColour" style="font-weight: bold;">Colour :</label>
                    <label id="lblColor" style="background-color: #fff;"></label>

                </td>



                <%--<td style="font-weight: bold; padding: 5px;" id="lbQualityType">Print :</td>--%>
                <td style="padding: 5px;" id="tdPrint">
                    <label id="lbQualityType" style="font-weight: bold;">Style :</label>
                    <label id="lblQualityType" style="background-color: #fff;"></label>

                </td>


                <td style="font-weight: bold; padding: 5px;">Inspection Due:
                <input id="txtInspectionDate" type="text" style="width: 100px; padding: 5px; margin-left: 5px; border: 1px solid #ccc;" />
                </td>

                <td style="padding: 5px;">
                    <label id="lblGrnQty" style="font-weight: bold; color: #12A1D1;"></label>
                </td>
                <td style="padding: 5px; text-align: right;">
                    <input id="btnGo" type="button" value="Search" style="padding: 5px 10px; margin-right: 5px; background-color: #12A1D1; color: white; border: none; cursor: pointer;" />
                    <input id="BtnSave" type="button" value="Save" style="padding: 5px 10px; margin-right: 5px; background-color: #28a745; color: white; border: none; cursor: pointer;" />
                    <input id="BtnCancel" type="button" value="Cancel" style="padding: 5px 10px; background-color: #dc3545; color: white; border: none; cursor: pointer;" />
                </td>
            </tr>
            <tr>
                <td colspan="5" style="padding-top: 20px;">
                    <table id="GrdBaleEntry" style="width: 100%; border: 1px solid #ccc;"></table>
                </td>
            </tr>
        </table>
    </div>


    <div id="DvSearch" style="display: none;">
        <table style="width: 100%">

            <tr>
                <td class="HeadTD">Buyer :</td>
                <td class="HeadCol">
                    <input type="text" id="DDLBuyer" />
                </td>

                <td class="HeadTD">FR Style :</td>
                <td class="HeadCol">
                    <input type="text" id="DDLStyle" />
                </td>


                <td class="HeadTD">GRN Wise :</td>
                <td class="HeadCol">
                    <input type="checkbox" id="chkbox" onclick="onCheckboxClick()" />
                    <input type="text" id="DDLmdlGrn" />
                </td>
                <td class="HeadTD"></td>
                <td class="HeadCol"></td>

                <td class="HeadCol"></td>
                <td>
                    <input type="button" id="BtnSearch" class="Button" value="Save" style="width: 70px;" />
                </td>
            </tr>
            <tr>
                <td colspan="8" class="MainHeading">
                    <table id="GrdGrnList"></table>
                </td>
            </tr>
        </table>
    </div>


    <div id="DvsaveRemarks" style="display: none; padding: 20px;">
        <table style="width: 100%; border-collapse: collapse;">
            <tr>
                <label id="txtGRNNO" style="margin-right: 60px; font-weight: bold"></label>
                <label id="txtDATE" style="margin-right: 60px; font-weight: bold"></label>
            </tr>
            <tr>
                <td style="font-weight: bold; font-family: Calibri; font-size: 19px; width: 100px;">Reason:</td>
                <td style="padding: 10px;">
                    <textarea id="txtRemark" style="width: 100%; padding: 2px; font-family: Calibri; font-size: 14px;" placeholder="Please Enter Your Reason"></textarea>
                </td>
            </tr>

            <tr>
                <td colspan="2" style="text-align: center; padding: 10px;">
                    <input type="button" id="btnSaveRemark" onclick="SubmitRemark()" class="Button" value="Save" style="width: 70px;" />
                </td>
            </tr>
        </table>
    </div>

    <%--  <div id="DvSearch" style="display: none;">
    </div>--%>
</asp:Content>
