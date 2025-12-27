<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_BuyerOrder_Report_OrderMaterialDashboard" CodeBehind="OrderMaterialDashboard.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="/JS/BuyerOrder_report/OrderMaterialDashboard-0.3.js" type="text/javascript"></script>
    <link href="/JS/jqwidgets/styles/jqx.base.css" rel="stylesheet" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/Merge.js" type="text/javascript"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>

    <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>

    <style type="text/css">
        .Date {
            width: 70px;
            height: 22px;
            font-family: Calibri;
            border: 1px solid #d5cccc;
            border-radius: 5px;
            padding-left: 2px;
        }

        .FLash {
            background-color: #77b5cf;
            width: 790px;
            border-radius: 5px;
            height: 200px;
            z-index: 105;
            position: absolute;
            left: 10%;
            right: 20%;
            top: 22%;
            border: 1px solid red;
            padding: 20px;
        }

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

        [tooltip]:before {
            /* needed - do not touch */
            content: attr(tooltip);
            position: absolute;
            opacity: 0;
            /* customizable */
            transition: all 0.15s ease;
            padding: 10px;
            color: #333;
            border-radius: 10px;
            box-shadow: 2px 2px 1px silver;
        }

        [tooltip]:hover:before {
            /* needed - do not touch */
            opacity: 1;
            /* customizable */
            background: #ff6a00;
            margin-top: -45px;
            margin-left: 20px;
        }

        [tooltip]:not([tooltip-persistent]):before {
            pointer-events: none;
        }

        .ui-jqgrid .ui-jqgrid-htable th div {
            overflow: hidden;
            position: relative;
            height: 40px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" value="" />
    <input type="hidden" id="HDataType" value="" />

    <table style="width: 90%">
        <tr>
            <td colspan="7">
                <%--   <h3>Delayed Ex-Factory</h3>--%>
            </td>
            <td colspan="2">
                <div>
                    <span tooltip="Update...">
                        <select id="ddlStatus">
                            <option value="0">Pending</option>
                            <option value="1">All</option>
                        </select>
                        <input type="button" id="BtnUpdate" class="btnNew" value="Update" style="float: right;" />
                        <input type="button" id="BtnBuyerWashProcess" class="btnNew" value="Buyer + Wash Process" style="width: 135px; display: none;" />
                        <input type="button" id="BtnExport" class="btnNew" value="Export" style="width: 60px;" />
                    </span>
                </div>
            </td>
        </tr>
        <tr id="TrApprovalHistory" style="display: none;">
            <td colspan="5"></td>
            <td colspan="4">
                <input type="button" id="BtnApprovalHistory" class="btnNew" value="Show" style="float: right;" />
                <input type="text" id="TxtApprovalDate" class="Date" placeholder="From Date.." style="float: right;display:none;" />
                <label style="float: right;padding-right: 10px;">
                    <input type="checkbox" id="chkHistory" />
                    History
                </label>
            </td>
        </tr>

        <tr id="TrFillter" style="display: none;">

            <%--  <td style="width: 100px;">
               <div id="DvReportType"></div>
            </td>
            <td style="width: 100px;" id="TDShow1">
                <div id="DvGroupDate"></div>
            </td>

            <td style="width: 100px;" id="TDShow2">
                <div id="DvReportGroup"></div>
            </td>--%>
            <td style="width: 105px;">
                <div id="DvStatus"></div>
            </td>

            <td style="width: 75px;">
                <input type="text" id="TxtFromDate" class="Date" placeholder="From Date.." />

            </td>
            <td style="width: 75px;">
                <input type="text" id="TxtToDate" class="Date" placeholder="To Date.." />

            </td>
            <td style="width: 110px;">
                <div id="DvSegment"></div>
            </td>
            <td style="width: 105px;">
                <div id="DvDelDateType"></div>
            </td>

            <td style="width: 150px;">
                <div id="DvSMerchandiser"></div>
            </td>
            <td style="width: 150px;">
                <input id="txtKeyNo" type="text" class="Date" style="width: 130px;" placeholder="Key Number" />
            </td>
            <td style="width: 110px;">
                <span tooltip="Show advance Filter..." id="SpnAdvan">
                    <input type="button" id="BtnAdvanceFilter" class="btnNew" value="Advance Filter" title="Required more Filter" style="width: 95px;" />
                </span>
            </td>
            <td style="width: 380px; text-align: right; padding-right: 20px;">
                <div>

                    <span tooltip="Update...">

                        <%--<input type="button" id="BtnUpdate" class="btnNew" value="Update" />--%>
                    </span>
                    <span tooltip="Execute with new Filter...">
                        <input type="button" id="BtnExecute" class="btnNew" value="Execute" />
                    </span>

                    <span tooltip="Export Report into Excel..."></span>
                    <span tooltip="Print Report..." style="display: none">
                        <input type="button" id="BtnPrintCrystal" class="btnNew" value="Print" style="width: 50px;" title="Print Report.." />
                    </span>
                    <span tooltip="Print Report..." style="display: none">
                        <input type="button" id="BtnPrint" class="btnNew" value="Preview" title="Print Report.." style="width: 80px;" />
                    </span>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="9">
                <div id="DvAdvanceFilter" class="FLash" style="display: none">

                    <img src="../../../images/Cancel.gif" style="float: right; margin-top: -27px; margin-left: 800px; position: absolute;" id="ImgClose" title="Close Advance ..." />
                    <label style="position: absolute; margin-top: -17px; margin-left: 760px; color: #4d4536; font-family: Calibri; font-weight: bold">
                        Hide<input type="checkbox" id="ChkHideonAdvFilter" checked="checked" />
                    </label>

                    <table>
                        <tr>
                            <td>
                                <div id="DvPremises"></div>
                            </td>
                            <td>
                                <div id="DvBuyer"></div>
                            </td>
                            <td>
                                <div id="DvBrand"></div>
                            </td>
                            <td>
                                <div id="DvStyle"></div>
                            </td>
                            <td>
                                <div id="DvKey_Number"></div>
                            </td>

                            <td></td>
                        </tr>
                        <tr>
                            <td>

                                <div id="DvDivision"></div>
                            </td>
                            <td>
                                <div id="DvSeason"></div>
                            </td>
                            <td>
                                <div id="DvProdMerchandiser"></div>
                            </td>
                            <td></td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr id="TrDetailGroupingsf" style="display: none">
                            <td colspan="6" style="font-family: Calibri; font-weight: bold; font-size: 12px;">
                                <fieldset>
                                    <legend>Grouped By</legend>
                                    <label>
                                        <input type="checkbox" id="ChkGroupBuyer" name="GroupName" value="Alias" />
                                        Buyer</label>
                                    <label>
                                        <input type="checkbox" id="ChkGroupPoNo" name="GroupName" value="Ponumber" />
                                        PO#</label>
                                    <label>
                                        <input type="checkbox" id="ChkGroupPrintColour" name="GroupName" value="PrintColour" />Print/Colour
                                    </label>
                                    <label>
                                        <input type="checkbox" id="ChkGroupFabricType" name="GroupName" value="PurchaseType" />Fabric Type
                                    </label>
                                </fieldset>
                            </td>

                        </tr>

                        <tr id="TrWithData" style="display: none;">
                            <td colspan="6" style="font-family: Calibri; font-weight: bold; font-size: 12px;">
                                <fieldset>
                                    <legend>Report With</legend>

                                    <label>
                                        <input type="radio" id="ChkWithValueRate" name="WithData" value="0" checked="checked" />
                                        Without Value</label>

                                    <label>
                                        <input type="radio" id="ChkWithValue" name="WithData" value="1" />
                                        With Value</label>

                                    <label>
                                        <input type="checkbox" id="ChkQC_Qty" name="QC_Qty" value="1" />
                                        With QC Qty</label>

                                    <%--  <label>
                                        <input type="radio" id="ChkWithINRValueRate" name="WithData" value="3" />
                                        With INR Value & Rate</label>--%>
                                </fieldset>
                            </td>

                        </tr>

                    </table>

                </div>
                <div>
                    <table id="GridOrderStatus"></table>
                    <div id="GridOrderStatusPagging"></div>
                </div>
                <div id="DvReport" style="max-width: 1160px;"></div>
                <div id="DvReportPrint" style="display: none"></div>
            </td>
        </tr>

    </table>
    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please wait a moment..     
        </div>
    </div>
    <div id="DvReportTypeSelecor" style="display: none">
        <table style="font-family: Calibri; font-size: 12px;">
            <tr>
                <td>
                    <fieldset>
                        <legend>Print Type</legend>

                        <label>
                            <input type="radio" id="ChkStyleWise" name="ReportTypeSelector" value="0" checked="checked" />
                            Style Wise
                        </label>
                        <label>
                            <input type="radio" id="ChkPOWise" name="ReportTypeSelector" value="1" />
                            Po Wise</label>
                        <label>
                            <input type="radio" id="ChkPrintColour" name="ReportTypeSelector" value="2" />
                            Print + Colour Wise</label>
                    </fieldset>

                </td>
            </tr>
        </table>

    </div>
</asp:Content>

