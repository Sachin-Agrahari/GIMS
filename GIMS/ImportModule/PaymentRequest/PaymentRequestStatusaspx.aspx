<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Accessory_PaymentRequestStatusaspx" CodeFile="PaymentRequestStatusaspx.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <script type="text/javascript">

        var URL = "PaymentRequestStatusaspx.aspx";
        var test = new FormData();

        function OnLoadCallMethod(compcode, Type) {

            $("#hdType").val(Type);

            $("#hHeading").text(Type.replaceAll('_', ' '));

            $("#hdCompCode").val(compcode);
            $("#TxtFromDate").datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "-30");

            $("#TxtToDate").datepicker({
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $("#BtnExecute").click(function () {
                BindReport();
            });

            $("#BtnExport").click(function () {
                ExportReport(0);
            });

            $("#BtnDetailExport").click(function () {
                ExportReport(1);
            });

            $("#BtnUpdate").val('Forward');

            $("#BtnUpdate").click(function () {

                var idDetails = jQuery("#GridPayment").getDataIDs();
                var Type = $("#hdType").val();

                var Arrindex = 0;
                for (var j = 0; j < idDetails.length; j++) {
                    var CurrRow = idDetails[j];
                    if ($('#ckb-' + CurrRow).is(":checked") == true) {

                        if ($('#txtReceviedDate-' + CurrRow).val() == "") {
                            Arrindex += 1;
                        }
                    }
                }

                if (Arrindex > 0) {
                    alert("Enter Recevied Date");
                    return;
                }

                $.ajax({
                    type: 'POST',
                    url: URL + "/SaveRecord",
                    data: "{GridJdata:" + JSON.stringify(GetGridDetailDataForSave()) + ",Type:" + JSON.stringify(Type) + "}",

                    enctype: 'multipart/form-data',
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        var Success = response.d;
                        UploadFile();
                        // if (parseInt(Success) > 0) {
                        alert('Record Saved successfully ! ');
                        BindReport();
                        // }

                    }
                });

            });
            BindStatus();
            BindVendor(compcode);
        }

        function ExportReport(DataType) {

            var Vendor = GetSelectedItemfromDropDownSingle("DvVendor");
            var Status = GetSelectedItemfromDropDownSingle("DvStatus");
            var compcode = $("#hdCompCode").val();
            var FromDate = $("#TxtFromDate").val();
            var ToDate = $("#TxtToDate").val();
            var Type = $("#hdType").val();

            var idDetails = jQuery("#GridPayment").getDataIDs();

            var EntryNo = "";
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                if ($('#ckb-' + CurrRow).is(":checked") == true) {
                    EntryNo += $('#GridPayment').jqGrid('getCell', CurrRow, 'EntryNo') + ",";
                }
            }


            $.ajax(
            {
                type: "GET",
                url: URL + "/ExportData",
                contentType: "application/json; charset=utf-8",
                data: {
                    CompCode: JSON.stringify(compcode), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate),
                    vendor: JSON.stringify(Vendor), status: JSON.stringify(Status), Type: JSON.stringify(Type)
                    , EntryNo: JSON.stringify(EntryNo), DataType: JSON.stringify(DataType)
                },
                dataType: "json",
                success: function (response) {
                    var html = response.d;
                    window.open('data:application/vnd.ms-excel,' + escape(html));
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function UploadFile() {

            var idDetails = jQuery("#GridPayment").getDataIDs();

            for (var j = 0; j < idDetails.length; j++) {

                var RowID = idDetails[j];
                var FName = $('#GridPayment').jqGrid('getCell', RowID, 'EntryNo');

                var fileUpload = $("#Img" + RowID).get(0);
                var files = fileUpload.files;
                if (files.length != 0) {
                    test.append(FName, files[0]);
                }
            }

            $.ajax({
                url: "DocumnetHandler.ashx",
                type: "POST",
                contentType: false,
                processData: false,
                data: test,
                success: function (result) {
                    alert(result);
                    test = new FormData();
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });


        }


        function GetSelectedItemfromDropDownSingle(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataId;
                    checkedText += items[index].data.DataValue.trim();
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        function BindStatus() {
            var DataStatus = [];
            var Type = $("#hdType").val();

            if (Type == 'FORWARD_TO_BANK') {
                DataStatus = [
                   { DataId: "Pending", DataValue: "Pending" },
                   { DataId: "Forwarded", DataValue: "Forwarded" }
                ];
            }
            else {
                DataStatus = [
                   { DataId: "Pending", DataValue: "Pending" },
                   { DataId: "Received", DataValue: "Received" }
                ];
            }

            $("#DvStatus").igCombo({
                dataSource: DataStatus,
                width: 150,
                height: 28,
                dropDownWidth: 150,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataId",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select Vendor",
                dropDownOrientation: "bottom",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },
            });
            $("#DvStatus").igCombo("value", "Pending");


            $(document).delegate("#DvStatus", "igcomboselectionchanged", function (evt, ui) {

                var Status = GetSelectedItemfromDropDownSingle("DvStatus");
                if (Status.toUpperCase() == 'PENDING')
                    $("#BtnUpdate").val('Forward');

            });

        }

        function BindVendor() {

            var compcode = $("#hdCompCode").val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindVendor",
                contentType: "application/json; charset=utf-8",
                data: { CompCode: JSON.stringify(compcode) },
                dataType: "json",
                success: function (response) {
                    var DataSource = response.d;
                    var idDetails = jQuery("#GridOrderStatus").getDataIDs();


                    $("#DvVendor").igCombo({
                        dataSource: DataSource,
                        width: 300,
                        height: 28,
                        dropDownWidth: 350,
                        dropDownHeight: 300,
                        textKey: "DataValue",
                        valueKey: "DataId",
                        filteringType: "local",
                        filteringCondition: "contains",
                        highlightMatchesMode: "contains",
                        placeHolder: "Please select Vendor",
                        dropDownOrientation: "bottom",
                        // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                        footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                        itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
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

        function GetGridDetailDataForSave() {

            var idDetails = jQuery("#GridPayment").getDataIDs();
            var GridJdata = new Array();
            var Arrindex = 0;

            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = idDetails[j];
                //var Chk = $('#ckb-' + CurrRow + ':checked').val();
                if ($('#ckb-' + CurrRow).is(":checked") == true) {
                    GridJdata[Arrindex] = {

                        "EntryNo": $('#GridPayment').jqGrid('getCell', CurrRow, 'EntryNo')
                        , "Status": $('#DDLStatus-' + CurrRow).find("option:selected").val()
                        , "ReceviedDate": $('#txtReceviedDate-' + CurrRow).val()
                        , "TTDetail": $('#txtTTDetail-' + CurrRow).val()
                        , "TTDate": $('#txtTTDate-' + CurrRow).val()
                        , "Remark": $('#txtRemark-' + CurrRow).val()

                    }
                    Arrindex += 1;
                }
            }

            return GridJdata;
        }

        function BindReport() {

            var Vendor = GetSelectedItemfromDropDownSingle("DvVendor");
            var Status = GetSelectedItemfromDropDownSingle("DvStatus");
            var compcode = $("#hdCompCode").val();
            var FromDate = $("#TxtFromDate").val();
            var ToDate = $("#TxtToDate").val();
            var Type = $("#hdType").val();

            $('#GridPayment').jqGrid('GridUnload')
            $("#GridPayment").jqGrid({
                url: URL + "/BindmainGrid",
                mtype: 'POST',
                datatype: 'json',
                // loadonce: true,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: {
                    CompCode: compcode, FromDate: FromDate, ToDate: ToDate,
                    vendor: Vendor, status: Status, Type: Type, DataType: 0
                },
                colNames: ['', 'Entry No.', 'Entry Date', 'Supplier Name', 'Mode', 'Curr', 'AMOUNT', 'Pay Date', 'Status', 'Forward Date', 'Bank Rec. Date', 'TT No.', 'TT Date',
                          'Remark', 'Upload', ''],
                colModel: [
                                {
                                    name: 'Check_Box', index: 'Check_Box', editable: false, index: 'Check_Box', width: 20, align: 'center', resizable: false
                                    , edittype: 'checkbox', formatoptions: { disabled: false }, editoptions: { value: "True:False" }
                                    , formatter: checkboxFormatter, sortable: false
                                },
                                { name: 'EntryNo', index: 'EntryNo', align: 'left', width: 80 },
                                { name: 'EntryDate', index: 'EntryDate', align: 'left', width: 90 },
                                { name: 'Vendor', index: 'Vendor', align: 'left', width: 250 },
                                { name: 'Mode', index: 'Mode', align: 'left', width: 60 },
                                { name: 'Curr', index: 'Curr', align: 'left', width: 60 },
                                { name: 'AMOUNT', index: 'AMOUNT', align: 'right', width: 60 },
                                { name: 'PayDate', index: 'PayDate', align: 'left', width: 80 },
                                { name: 'Status', index: 'Status', align: 'left', width: 70, formatter: DDLStatus, hidden: true },
                                { name: 'ReceviedDate', index: 'ReceviedDate', align: 'left', width: 90, formatter: ReceviedDate, hidden: true },
                                { name: 'Bank_Rec_Date', index: 'Bank_Rec_Date', align: 'left', width: 90, formatter: Bank_Rec_Date, hidden: true },
                                { name: 'TTDetail', index: 'TTDetail', align: 'left', width: 90, formatter: txtTTDetail, hidden: true },
                                { name: 'TTDate', index: 'TTDate', align: 'left', width: 90, formatter: txtTTDate, hidden: true },
                                { name: 'Remark', index: 'Remark', align: 'left', width: 130, formatter: txtRemark, hidden: true },
                                { name: 'Upload', index: 'Upload', align: 'left', width: 90, formatter: AttchName, hidden: true },
                                { name: 'AttchedFileName', index: 'AttchedFileName', align: 'left', width: 90, hidden: true }
                ],
                pager: '#GridPaymentPagging',
                viewrecords: true,
                height: 400,
                width: 1200,
                rowNum: 1000,
                sortorder: 'desc',
                multiSearch: true,
                shrinkToFit: false,
                cmTemplate: { sortable: false },
                gridview: true,
                footerrow: true,
                loadComplete: function () {
                    $('.DDate').datepicker({
                        dateFormat: 'dd-M-yy',
                        minDate: 0,
                    });

                    if (Status == 'Received' || Status == 'Forwarded')
                        $("#BtnUpdate").hide();
                    else
                        $("#BtnUpdate").show();

                    if (Type.toUpperCase() == 'FORWARD_TO_BANK')
                        $("#GridPayment").jqGrid('showCol', ["ReceviedDate", "Remark"]);
                    else if (Type.toUpperCase() == 'BANK_CONFIRMATION')
                        $("#GridPayment").jqGrid('showCol', ["Bank_Rec_Date", "TTDetail", "TTDate"]);
                    else
                        $("#GridPayment").jqGrid('showCol', ["TTDetail", "TTDate"]);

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

        function OpenImage(RowID) {
            var FName = $('#GridPayment').jqGrid('getCell', RowID, 'AttchedFileName');
            window.open("/UploadDocument/PaymentRequest/" + FName + "");
        }

        function AttchName(cellvalue, options, rowObject) {

            var style = "";

            if (rowObject.AttchedFileName != '') {
                return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" style="padding-right:5px;" onclick="OpenImage(' + options.rowId + ')"><u>View</u></a><label class="myLabel"><input type="file" id="Img' + options.rowId + '" ' + style + ' class="ImgeC"   accept=".png, .jpg, .jpeg,.pdf" /> <u>Upload</u></label>';
            } else {
                return '  <img id="imgupload-' + options.rowId + '" style="width:20px;height:20px;vertical-align: middle;" src="/images/Row_Add.png" /> <label class="myLabel"><input type="file" id="Img' + options.rowId + '" ' + style + ' onchange=FileChange(' + options.rowId + ') class="ImgeC"  accept=".png, .jpg, .jpeg,.pdf"  /> <u>Upload</u></label>';
            }
        }
        function FileChange(RowID) {
            $("#imgupload-" + RowID).attr('src', "/images/Yes.png");
        }

        function txtRemark(cellvalue, options, rowObject) {
            return '<input id="txtRemark-' + options.rowId + '"  onChange="ValiDateCellQty(' + options.rowId + ')"  value="' + rowObject.Remark + '"  Style="width:120px;font-size:11px;"  type="text" /> '
        }

        function txtTTDetail(cellvalue, options, rowObject) {
            return '<input id="txtTTDetail-' + options.rowId + '"  onChange="ValiDateCellQty(' + options.rowId + ')"  Style="width:70px;font-size:11px;" value="' + rowObject.TT_Rec_No + '"  type="text" /> '
        }

        function ReceviedDate(cellvalue, options, rowObject) {
            return '<input id="txtReceviedDate-' + options.rowId + '" class="DDate" onChange="ValiDateCellQty(' + options.rowId + ')" Style="width:70px;font-size:11px;" value="' + rowObject.Pay_Req_Date_nu + '"    type="text" /> '
        }

        function Bank_Rec_Date(cellvalue, options, rowObject) {
            return '<input id="txtBank_Rec_Date-' + options.rowId + '" class="DDate" onChange="ValiDateCellQty(' + options.rowId + ')" Style="width:70px;font-size:11px;" value="' + rowObject.Bank_Rec_Date + '"    type="text" /> '
        }

        function txtTTDate(cellvalue, options, rowObject) {
            return '<input id="txtTTDate-' + options.rowId + '" class="DDate" onChange="ValiDateCellQty(' + options.rowId + ')" value="' + rowObject.TT_Rec_Date + '"   Style="width:70px;font-size:11px;"  type="text" /> '
        }

        function checkboxFormatter(cellvalue, options, rowObject) {
            return '<input type="checkbox" id="ckb-' + options.rowId + '"  class="check" style="margin-left: 2px;" name="checkboxIsCC" >';
        }

        function DDLStatus(cellvalue, options, rowObject) {

            var str = '<select  id="DDLStatus-' + options.rowId + '" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
            str += '<option value="Pending" >Pending</option>';
            str += '<option value="Complete" >Complete</option>';
            str += '</select>';
            return str;
        }

        function ValiDateCellQty(index) {

            var ReceviedDate = $("#txtReceviedDate-" + index).val();
            var Status = $("#DDLStatus-" + index).val();

            if (ReceviedDate != "" || Status != "Pending")
                $('#ckb-' + index + '').attr('checked', true);
            else
                $('#ckb-' + index + '').attr('checked', false);

        }


    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input id="hdCompCode" type="hidden" />
    <input id="hdType" type="hidden" />
    <input id="hdKnits_Flag" type="hidden" />

    <table style="width: 90%">
        <tr>
            <td colspan="5">
                <h2 id="hHeading">Payment Request Status</h2>
            </td>
        </tr>
        <tr>
            <td style="width: 100px;">
                <input type="text" id="TxtFromDate" class="Date" style="width: 80px;" placeholder="From Date.." />
            </td>
            <td style="width: 100px;">
                <input type="text" id="TxtToDate" class="Date" style="width: 80px;" placeholder="To Date.." />
            </td>
            <td style="width: 300px;">
                <div id="DvVendor"></div>
            </td>
            <td style="width: 100px;">
                <div id="DvStatus"></div>
            </td>
            <td>
                <input type="button" id="BtnExecute" class="btnNew" value="Execute" />
                <input type="button" id="BtnUpdate" class="btnNew" value="Update" />
                <input type="button" id="BtnExport" class="btnNew" value="Export" />
                  <input type="button" id="BtnDetailExport" class="btnNew" value="Export Detail" />
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <table id="GridPayment"></table>
                <div id="GridPaymentPagging"></div>
            </td>
        </tr>
    </table>
</asp:Content>

