<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Report_MaterialAnalysis_Default2" CodeFile="Default.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<%@ Register Src="MaterialAnalysisUC.ascx" TagName="MaterialAnalysisUC" TagPrefix="uc1" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>


    <style type="text/css">
        .TextBox {
            font-family: Calibri;
            font-size: 12px;
            width: 75px;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 12px;
            width: 80px;
            top: 3px;
            left: 0px;
        }

        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }

        .btnExceute {
            font: bold 12px Arial, Helvetica, sans-serif;
            color: #ff0000;
            text-align: center;
            width: 80px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        var URL = "Default.aspx";

        function CommonLoad(CompCode) {

            $('#TxtFromDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#TxtToDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#BtnAdvancefilter').click(function () {
                if ($('#TrAdvanceFilter').is(':visible'))
                    $('#TrAdvanceFilter').hide();
                else
                    $('#TrAdvanceFilter').show();
            });

            $('#closeAdvanceFilter').click(function () {
                $('#TrAdvanceFilter').hide();
            });

            $("#BtnExecute").click(function () {

                var ScheduleType = $("#DDLSchedule").find("option:selected").val();
                var ReportType = $("#DDlReportType").find("option:selected").val();
                var FromDate = $("#TxtFromDate").val();
                var ToDate = $("#TxtToDate").val();

                //var Accessory = $("#DDLAccessory").igCombo("value");
                //var Type = $("#DDLType").igCombo("value");

                var Accessory = GetSelectedItemfromDropDown("DDLAccessory");
                var Type = GetSelectedItemfromDropDown("DDLType");
                var Buyer = GetSelectedItemfromDropDown("DDLBuyer");
                var MatType = "";// $("input[name='MatType']:checked").val();

                $('input:checkbox[name=MatType]').each(function () {
                    if ($(this).is(':checked'))
                        MatType += $(this).val() + ",";
                });


                //var proddept = $("input[name='rdproduction']:checked").val();
                var proddept = "";

                $('[name="rdproduction"]:checked').each(function () {
                   proddept += this.value +",";
                });


                $.ajax({
                    type: "GET",
                    url: URL + "/BindReport",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        MatType: JSON.stringify(MatType), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate)
                        , ScheduleType: JSON.stringify(ScheduleType), ReportType: JSON.stringify(ReportType), Accessory: JSON.stringify(Accessory)
                        , Type: JSON.stringify(Type), Buyer: JSON.stringify(Buyer), proddept: JSON.stringify(proddept)
                    },

                    dataType: "json",
                    async: false,
                    success: function (response) {
                        var sou = response.d;

                        $('#dv_Report').html(sou);
                    }
                });


            });

            $("#BtnExport").click(function () {
                var html = $("#dv_Report").html();
                window.open('data:application/vnd.ms-excel,' + escape(html));
            });
            $("#BtnExportDetail").click(function () {
                var html = $("#dv_ReportSummary").html();
                window.open('data:application/vnd.ms-excel,' + escape(html));
            });
            $("#DDlReportType").change(function () {
                showhide();
            });

            $("input[name='MatType']").change(function () {
               // showhide();
            });

            BindBuyer();
            BindAccessory();
            $('#DDLType').igCombo({ dataSource: null, height: 25, });

            $(document).delegate("#DDLAccessory", "igcomboselectionchanging", function (evt, ui) {

                //var Accessory = GetSelectedItemfromDropDown("DDLAccessory");
                //BindType(Accessory);

                var Item = $(this).igCombo("value");
                if (Item != '') {
                    $('#BtnShow').removeClass('btnNew').addClass('btnNewHighlighted');
                    BindType(Item);
                }
                else {
                    $('#BtnShow').removeClass('btnNewHighlighted').addClass('btnNew');
                }

            });

        }

        function BindDetail(KeyNo) {

            $.ajax({
                type: "GET",
                url: URL + "/BindDetail",
                contentType: "application/json; charset=utf-8",
                data: {
                    KeyNo: JSON.stringify(KeyNo)
                },

                dataType: "json",
                async: false,
                success: function (response) {
                    var sou = response.d;

                    $('#dv_ReportSummary').html(sou);

                    $("#dialog_Summary").dialog({
                        width: 1100,
                        height: 680,
                        resizable: false,
                        modal: true,
                        autoOpen: false,
                        position: ['center', 'center'],
                        title: 'Style Detail'
                    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

                    $('#dialog_Summary').dialog('open');
                    $('#dialog_Summary').parent().appendTo($("form:first"))

                }
            });

        }

        function showhide() {

            var ReportType = $("#DDlReportType").find("option:selected").val();

            if (ReportType == "6") {
                $("#BtnAdvancefilter").show();
                $("#trFabAccGroup").hide();
                $("#trGroupProd").hide();
                $("#trGroupProdRadio").show();
                $("#trProdGroup").show();
                $("#trGroupSupplier").hide();
                $("#dvFabAcc").hide();
            }
            else {
                if ($("input[name='MatType']:checked").val() == "A")
                    $("#BtnAdvancefilter").show();
                else
                    $("#BtnAdvancefilter").hide();

                $("#dvFabAcc").show();
                $("#trFabAccGroup").show();
                $("#trProdGroup").hide();
            }

        }

        function BindBuyer() {
            BindMultiPartyApi("DDLBuyer", 1, { dropDownWidth: 350, dropDownHeight: 200, width: 250, height: 25, placeHolder: 'Buyer ...', searchMode: 'contains', autoComplete: true });
        }

        function BindAccessory() {
            BindAccessoryMultiApi('DDLAccessory', { dropDownWidth: 350, dropDownHeight: 300, width: 250, height: 25, placeHolder: 'Accessory ...', searchMode: 'containsignorecase', autoComplete: true, checkboxes: false });
        }
        function BindType(AccessoryId) {

            BindAccTypeMultiApi('DDLType', AccessoryId, {
                dropDownWidth: 250, dropDownHeight: 200, width: 170, height: 25, placeHolder: 'Type ...'
                , searchMode: 'containsignorecase', autoComplete: true, checkboxes: false
            });

        }

        function GetSelectedItemfromDropDown(Dropdown) {
            var items = $("#" + Dropdown).igCombo('selectedItems');

            var checkedItems = "";
            var checkedText = "";
            if (items != null) {
                $.each(items, function (index) {
                    checkedItems += items[index].data.DataID + ",";
                    checkedText += items[index].data.DataValue.trim() + ",";
                });
                $("#" + Dropdown).attr('title', checkedText);
            }
            return checkedItems;
        }

        <%--  function PrintPanel() {

            var panel = document.getElementById("<%=Panel1.ClientID %>");
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html><head>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            setTimeout(function () {
                printWindow.close();
            }, 500);
            return false;
        }

         function ExecuteCall() {
            var BtnExecute = document.getElementById("<%=BtnExecute.ClientID %>");
            BtnExecute.className = "btnExceute";
        }
        function AfterExecute() {
            var BtnExecute = document.getElementById("<%=BtnExecute.ClientID %>");
            BtnExecute.className = "btn";
        }--%>

    </script>


    <div>
        <%--  <center>--%>
        <table width="90%">
            <tr>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
                <td style="text-align: right; padding-right: 5px">&nbsp;</td>
                <td style="text-align: right; padding-right: 5px">&nbsp;</td>
                <td style="text-align: left; padding-right: 5px">&nbsp;</td>
            </tr>

            <tr>
                <td style="text-align: left; padding-right: 5px">
                    <strong>Type : </strong>
                </td>
                <td style="text-align: left; padding-right: 5px">
                    <select id="DDLSchedule" class="DropDown">
                        <option value="1">Monthly</option>
                        <option value="3">Quarterly</option>
                        <option value="6">Half yearly</option>
                        <option value="12">Yearly</option>
                    </select>
                </td>
                <td style="text-align: left; padding-right: 5px">
                    <strong>Type Of Report : </strong>
                </td>
                <td style="text-align: left; padding-right: 5px">

                    <select id="DDlReportType" class="DropDown">
                        <option value="1">Buyer</option>
                        <option value="2">Premises</option>
                        <option value="3">Merchant</option>
                        <option value="4">PDMerchant</option>
                        <option value="5">Material</option>
                        <option value="6">Production Cost</option>
                    </select>

                </td>
                <td style="text-align: right; padding-right: 5px">
                    <div id="dvFabAcc">
                        <input id="rdFabric" name="MatType" value="Fabric" type="checkbox" checked />
                        Fabric
                        <input id="rdAccessory" name="MatType" value="Accessory" type="checkbox" />
                        Accessory
                         <input id="rdProduction" name="MatType" value="Production" type="checkbox" />
                        Production
                    </div>
                </td>
                <td style="text-align: right; padding-right: 5px">
                    <%--<asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px" AlternateText="Print" CssClass="myButtons"
                            ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" />--%>


                    <input id="BtnExecute" type="button" class="btnNew" value="Execute" />
                    <input id="BtnExport" type="button" class="btnNew" value="Export" />
                    <input type="button" id="BtnAdvancefilter" value="Advance Filter" class="btnNew" style="width: 90px; float: right; display: none;" />

                    <%--                         <input ID="Button1"  type="button" CssClass="btn" OnClientClick="return PrintPanel();" Text="Print" />--%>
                </td>
                <td style="text-align: left; padding-right: 5px">
                    <%--<asp:Button ID="Button2" runat="server" CssClass="btn" OnClick="Button2_Click" Text="Excel" />--%>
                    <%--<asp:ImageButton ID="ImgBtnExport" runat="server" Height="25px" ImageUrl="~/images/excel_icon.jpg" OnClick="ImgBtnExport_Click" Text="Button" Width="25px" />--%>
                </td>
            </tr>

            <tr>
                <td style="text-align: left; padding-right: 5px"><strong>From Date:</strong>
                </td>
                <td>
                    <input id="TxtFromDate" type="text" class="TextBox" />
                </td>
                <td style="text-align: left; padding-right: 5px"><strong>To Date:</strong>
                </td>
                <td>
                    <input id="TxtToDate" type="text" class="TextBox" />
                </td>
                <td style="text-align: left; padding-right: 5px" colspan="3"></td>
            </tr>
            <tr>
                <td style="text-align: left; padding-right: 5px" colspan="7">
                    <div id="TrAdvanceFilter" style="width: 760px; z-index: 215; margin-left: 20%; position: absolute; background-color: #c3edfb; border: 1px solid gray; display: none;" align="right">
                        <input type="button" alt="Close it.." value="Close" class="btnNew" title="Click to close advance filter" id="closeAdvanceFilter" />

                        <table width="100%">
                            <tr id="trFabAccGroup">
                                <td>
                                    <fieldset style="height: 130px">
                                        <legend id="Legend1">Fillter</legend>
                                        <table style="width: 100%">

                                            <tr>
                                                <td>Buyer</td>
                                                <td>
                                                    <div id="DDLBuyer"></div>
                                                </td>

                                                <td></td>
                                                <td></td>
                                            </tr>

                                            <tr id="trMerchant" style="display: none;">
                                                <td class="HeadTd">Sampling Mer.</td>
                                                <td>
                                                    <div id="dvSamplingMerchant" style="float: left;"></div>
                                                </td>
                                                <td class="HeadTd">Prod. Mer.</td>
                                                <td>
                                                    <div id="dvProdMerchant" style="float: left;"></div>
                                                </td>
                                            </tr>
                                            <tr style="display: none;">
                                                <td class="HeadTd" colspan="4">
                                                    <div style="text-align: right; padding-right: 150px;">
                                                        <input type="radio" name="R_MOQ" value="1" />
                                                        MOQ
                                                <input type="radio" name="R_MOQ" value="2" />
                                                        With Out MOQ
                                                <input type="radio" name="R_MOQ" value="0" checked />
                                                        All
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr id="trQty" style="display: none;">
                                                <td class="HeadTd">
                                                    <label id="lblQty">Qty</label>
                                                </td>
                                                <td>
                                                    <select id="ddlQty">
                                                        <option value=">=">>= </option>
                                                        <option value="<="><= </option>
                                                    </select>
                                                    <input id="txtQty" value="0" style="width: 60px;" onkeypress="return restrictInput(this, event,  integerOnly,5);" />
                                                </td>
                                                <td class="HeadTd TrStatus">Status
                                                </td>
                                                <td class="TrStatus">
                                                    <select id="ddlStatus">
                                                        <option value="1" selected="selected">Shipped</option>
                                                        <option value="0">UnShipped</option>
                                                    </select>
                                                </td>
                                            </tr>

                                            <tr id="trAccessory">
                                                <td>Accessory</td>
                                                <td>
                                                    <div id="DDLAccessory" />
                                                </td>

                                                <td>Type</td>
                                                <td>
                                                    <div id="DDLType" />

                                                </td>
                                            </tr>

                                        </table>
                                    </fieldset>
                                </td>
                            </tr>
                            <tr id="trProdGroup" style="display: none;">
                                <td>
                                    <fieldset>
                                        <legend id="Legend8">Group</legend>
                                        <table width="100%" id="trGroupProd">
                                            <tr>
                                                <td class="HeadTd" colspan="3" align="center">
                                                    <label>
                                                        <input type="checkbox" name="cbField" id="cbCutting" checked="checked" value="Cutting" />Cutting
                                                    </label>
                                                    <label>
                                                        <input type="checkbox" name="cbField" id="cbSewing" checked="checked" value="Sewing" />Sewing
                                                    </label>
                                                    <label>
                                                        <input type="checkbox" name="cbField" id="cbWashing" checked="checked" value="Washing" />Washing
                                                    </label>
                                                    <label>
                                                        <input type="checkbox" name="cbField" id="cbPacking" checked="checked" value="Packing" />Packing
                                                    </label>
                                                    <label>
                                                        <input type="checkbox" name="cbField" id="cbFinishing" checked="checked" value="Finishing" />Finishing
                                                    </label>
                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%" id="trGroupProdRadio">
                                            <tr>
                                                <td class="HeadTd" colspan="3" align="center">
                                                    <label>
                                                        <input type="checkbox" name="rdproduction" id="rdCutting" value="Cutting" />Cutting
                                                    </label>
                                                    <label>
                                                        <input type="checkbox" name="rdproduction" id="rdSewing" checked="checked" value="Sewing" />Sewing
                                                    </label>
                                                    <label>
                                                        <input type="checkbox" name="rdproduction" id="rdWashing" value="Washing" />Washing
                                                    </label>
                                                    <label>
                                                        <input type="checkbox" name="rdproduction" id="rdPacking" value="Packing" />Packing
                                                    </label>
                                                    <label>
                                                        <input type="checkbox" name="rdproduction" id="rdFinishing" value="Finishing" />Finishing
                                                    </label>
                                                </td>
                                            </tr>
                                        </table>
                                        <table width="100%" id="trGroupSupplier">
                                            <tr>
                                                <td class="HeadTd" colspan="3" align="center">
                                                    <label>
                                                        <input type="checkbox" name="cbField" id="cbSupplier" value="Supplier" />SUPPLIER
                                                    </label>
                                                </td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td></td>
                            </tr>
                        </table>
                    </div>

                </td>
            </tr>
            <tr>
                <td style="text-align: left; padding-right: 5px" colspan="7">
                    <div>
                        <div id="dv_Report" style="height: 500px; max-width: 1200px; overflow: auto;">
                        </div>
                    </div>
                </td>
            </tr>

        </table>
        <%--  <asp:Panel ID="Panel1" runat="server">
                <uc1:MaterialAnalysisUC ID="MaterialAnalysisUC1" runat="server" />
                <asp:HiddenField ID="HFDate" runat="server" />
                <asp:HiddenField ID="HTdate" runat="server" />
                <asp:HiddenField ID="HKeys" runat="server" />
            </asp:Panel>--%>
        <%--   </center>--%>
    </div>

    <div id="dialog_Summary" style="display: none;">
        <input type="button" id="BtnExportDetail" value="Export" class="btnNew" style="width: 90px; float: right; " />
        <div id="dv_ReportSummary">
        </div>
    </div>



</asp:Content>

