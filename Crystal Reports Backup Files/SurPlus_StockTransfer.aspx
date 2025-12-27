<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_TaxInvoice_SurPlus_StockTransfer" CodeFile="SurPlus_StockTransfer.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>


    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = "SurPlus_StockTransfer.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        $(document).ready(function () {
            $('#txtDate').datepicker({
                dateFormat: 'dd-M-yy',
                maxDate: 0,
                changeMonth: true,
                changeYear: true,
            }).datepicker("setDate", "0");
            BindPremises();

            $('#btnTransfer').click(function () {
                if ($('#btnTransfer').val() == "Transfer" )
                    TransferQty('0');
                else
                    TransferQty('1');
            });

            $('#DDLPremises').change(function () {
                GenerateChallanNO();
            });

            $('#txtDate').change(function () {
                GenerateChallanNO();
            });

            $('#btnAdd').click(function () {
                OpenPopup("Create Challan !");
                $('#btnTransfer').val('Transfer');
            })

            GenerateChallanNO();
            BindSurPlusStock();
        });

        function OpenPopup(title) {
            $("#Dv_Popup").dialog({
                autoOpen: true,
                modal: true,
                draggable: true,
                resizable: false,
                position: ['center', 'center'],
                width: 'auto',
                title: title
            }).css("min-height", "50px").css("height", "auto").css("max-width", "900px").prev(".ui-dialog-titlebar")
                  .css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");
        }

        function CommonLoad(CompCode, Company, Factory, Username, Compname, UserId, EditRight) {
            $('#HCompcode').val(CompCode);
            $('#HUserName').val(Username);
            $('#HEditPer').val(EditRight);
        }

        function GenerateChallanNO() {
            var CompCode = $('#HCompcode').val();
            var Premises = $('#DDLPremises').find('option:selected').val();
            var Date = $('#txtDate').val();

            $.ajax({
                type: 'POST',
                url: URL + "/GenerateChallanNo",
                data: "{CompCode:" + JSON.stringify(CompCode) + ",Premises:" + JSON.stringify(Premises) + ",Date:" + JSON.stringify(Date) + " }",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var ChallanNo = response.d;
                    $("#txtChallanNo").val(ChallanNo);

                }
            });
        }

        function BindPremises() {
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindCompany",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                async: false,
                success: function (response) {
                    $('#DDLPremises').html('');
                    $.each(response.d, function () {
                        $('#DDLPremises').append($("<option></option>").attr("value", this.Id).text(this.CompanyName));
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function TransferQty(Mode) {
            var Date = $('#txtDate').val();
            var Premises = $('#DDLPremises').find('option:selected').val();
            var Qty = $('#txtQty').val();
            var CompCode = $('#HCompcode').val();
            var Username = $('#HUserName').val();
            var ChallanNo = $("#txtChallanNo").val();
            var Remark = $("#TxtRemark").val();
                       

            $.ajax(
            {
                type: "GET",
                url: URL + "/TransferStock",
                contentType: "application/json; charset=utf-8",
                data: {
                    Date: JSON.stringify(Date), Premises: JSON.stringify(Premises), CompCode: JSON.stringify(CompCode)
                    , Username: JSON.stringify(Username), Qty: JSON.stringify(Qty), ChallanNo: JSON.stringify(ChallanNo), Remark: JSON.stringify(Remark)
                    , Mode: JSON.stringify(Mode)
                },
                dataType: "json",
                async: false,
                success: function (response) {
                    alert('Record Save Successfully');
                    BindSurPlusStock();
                    $("#Dv_Popup").dialog("close");
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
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

        function BindSurPlusStock() {

            var Date = $('#txtDate').val();
            var Premises = $('#DDLPremises').find('option:selected').val();
            var Qty = $('#txtQty').val();
            var CompCode = $('#HCompcode').val();
            var Username = $('#HUserName').val();
            var ChallanNo = $("#txtChallanNo").val();
            var Remark = $("#TxtRemark").val();

            $('#DvSurPlusStock').jqGrid('GridUnload');

            $("#DvSurPlusStock").jqGrid({
                url: URL + "/BindGrid",
                mtype: 'POST',
                datatype: 'json',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: {
                    Date: Date, Premises: Premises, CompCode: CompCode, Username: Username, Qty: Qty, ChallanNo: ChallanNo
                    , Remark: Remark
                },

                colNames: ['Unit', 'Challan#', 'Challan Date', 'Qty', 'User', 'Entry Date', 'Remark', '', ''],
                colModel: [
                            { name: 'N_Compcode', index: 'N_Compcode', align: 'Left', width: 60 },
                            { name: 'ChallanNo', index: 'ChallanNo', align: 'Left', width: 60 },
                            { name: 'Challan_Date', index: 'Challan_Date', align: 'Left', width: 60 },
                            { name: 'Qty', index: 'Qty', align: 'Left', width: 40 },
                            { name: 'Username', index: 'Username', align: 'Left', width: 60 },
                            { name: 'DTTM', index: 'DTTM', align: 'Left', width: 60 },
                            { name: 'Remark', index: 'Remark', align: 'Left', width: 200 },
                            { name: 'CompCode', index: 'CompCode', align: 'Left', width: 60, hidden: true },
                            { name: 'Edit', index: 'Edit', align: 'left', width: 20, formatter: btnEdit },
                            
                ],
                height: 300,
                width: 900,
                rowNum: 20000,
                rowList: [10, 20, 40, 60, 100, 500, 1000, 10000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                cmTemplate: { sortable: false },
                loadComplete: function () {

                },
                onSelectRow: function (ids) {
                    //$('#ckselect' + ids).prop('checked', true);
                    //var ACCOUNTCOPY = $('#DvPONoEdit').jqGrid('getCell', ids, 'ACCOUNTCOPY');
                    //if (ACCOUNTCOPY == 'Y') {
                    //    $('#BtnSave').hide();
                    //}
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

        function btnEdit(cellvalue, options, rowObject) {
            return ' <img id="imgEdit-' + options.rowId + '" onclick="GetData(\'' + rowObject.ChallanNo + '\',\'' + rowObject.CompCode
                + '\')" title="Edit" src="../../../images/Edit1.png" style="width:20px;height:20px;" />';
        }

        function GetData(ChallanNo, CompCode) {

            OpenPopup("Edit Challan !");
            $('#btnTransfer').val('Edit');
            $.ajax({
                type: "GET",
                url: URL + "/GetChallanDetail",
                contentType: "application/json; charset=utf-8",
                data: { ChallanNo: JSON.stringify(ChallanNo), Compcode: JSON.stringify(CompCode) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        $('#txtDate').val(this.ChallanDt);
                        $('#DDLPremises').val(this.Compcode).find('option:selected');
                        $('#txtQty').val(this.Qty);
                        $("#txtChallanNo").val(this.ChallanNo);
                        $("#TxtRemark").val(this.Remark);
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HUserName" />
    <input type="hidden" id="HEditPer" />

    <div>
        <table>
            <tr>
                <td style="text-align: right;">
                    <h2 style="float: left;">Transfer Stock</h2>
                    <input type="button" id="btnAdd" style="font-family: Calibri; font-size: 12px; width: 80px; height: 25px;" value="Add" class="btnNew" />
                </td>
            </tr>
            <tr>
                <td>
                    <table id="DvSurPlusStock">
                    </table>
                </td>
            </tr>
        </table>
    </div>

    <div id="Dv_Popup" style="display: none;">
        <table>
            <tr>
                <td colspan="9" style="text-align: right;">
                    <input type="button" id="btnTransfer" style="font-family: Calibri; font-size: 12px; width: 80px; height: 25px;" value="Transfer" class="btnNew" />
                    <input type="button" id="btnPrint" style="font-family: Calibri; font-size: 12px; width: 80px; height: 25px;display:none;" value="Print" class="btnNew" />
                </td>
            </tr>
            <tr>
                <td style="font-weight: bold; font-size: 12px;">Premises</td>
                <td>
                    <select id="DDLPremises" class="DropDown" style="height: 26px;">
                    </select>
                </td>
                <td style="font-weight: bold; font-size: 12px;">Date</td>
                <td>
                    <input type="text" id="txtDate"  style="font-family: Calibri; font-size: 12px; width: 80px; height: 21px;" />
                </td>
                <td style="font-weight: bold; font-size: 12px;">Challan#</td>
                <td>
                    <input type="text" id="txtChallanNo" disabled="disabled" style="font-family: Calibri; font-size: 12px; width: 100px; height: 21px;" />
                </td>
                <td style="font-weight: bold; font-size: 12px;">Qty</td>
                <td>
                    <input type="text" id="txtQty" value="0" style="font-family: Calibri; font-size: 12px; width: 80px; height: 21px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
                </td>
                <td></td>
            </tr>
            <tr>
                <td colspan="9">
                    <textarea id="TxtRemark" cols="20" rows="5" placeholder="Remark..."
                        style="resize: none; width: 640px; height: 100px; border-radius: 5px; border: 1px solid gray;"></textarea>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

