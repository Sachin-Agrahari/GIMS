<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_POSummary_POSummary" Codebehind="POSummary.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%-- <script src="../../../JS/CommnUserControl/jquery-1.12.4.js" type="text/javascript"></script>--%>

    <link href="../../../css/POSummary/POSummary.css" rel="stylesheet" />
    <link href="../../../css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>
    <script src="../../../JS/POSummary/POSummary-2.2.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <%--    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>--%>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>


    <style type="text/css">
        .HeadTd {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
        }

        .TxtDate {
            width: 75px;
            font-family: Calibri;
            font-size: 12px;
            border: 1px solid #e0d4d4;
            height: 23px;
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
        }

        .CAdvanceFilter {
            width: 800px;
            margin-left: 350px;
            /*background-color: #f7f7f7;
            position: absolute;*/
        }

        .CAdvanceFilter1 {
            width: 800px;
            margin-left: 350px;
            background-color: #f7f7f7;
            position: absolute;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HStyle" />

    <table style="max-width: 1150px; width: 100%">
        <tr>

            <td class="Heading">Premises
            </td>
            <td class="Heading">Vendor
            </td>
            <td class="Heading">Buyer
            </td>
            <td class="Heading">Style
            </td>

            <td class="Heading">Key Number
            </td>
            <td class="Heading">
                <label>
                    <input type="radio" id="RdPending" name="RdStatus" value="0" checked="checked" />Pending</label>
                <label>
                    <input type="radio" id="RdComplete" name="RdStatus" value="1" />
                    Complete</label>
                <label>
                    <input type="radio" id="RdBoth" name="RdStatus" value="2" />
                    Both</label>

                <img id="ImgPrint" src="../../../images/Print.jpg" style="height: 25px; width: 25px;" title="Print Report" />
            </td>


        </tr>
        <tr>

            <td>
                <input id="DDLPremises" type="text" />
            </td>

            <td class="Heading">
                <input id="DDLVendor" type="text" />
            </td>

            <td class="Heading">
                <input id="DDLBuyer" type="text" />
            </td>
            <td class="Heading">
                <input id="DDLStyle" type="text" />
            </td>

            <td class="Heading">
                <input id="DDLKey_Number" type="text" />

            </td>

            <td class="Heading">

                <input type="button" id="BtnExecute" value="Execute" class="btnNew" /><span style="width: 30%; margin-left: 0px" align="right">
                    <input type="button" id="BtnAdvancefilter" value="Advance Filter" class="btnNew" style="width: 90px;" />
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <hr style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 0em 0; padding: 0; width: 115%" />

            </td>
            <td align="right">
                <img src="../../../images/excel_icon.jpg" id="BtnExport" onclick="javascript:ExportReport();" alt="Export" style="width: 20px; height: 20px;" title="Export to Excel.." />
                <img src="../../../images/printerImage.jpg" id="BtnPrint" onclick="javascript:PrintReport();" alt="Print" style="width: 20px; height: 20px;" title="Print Report.." />

            </td>

        </tr>

        <tr id="TrAdvanceFilter" style="display: none">
            <td colspan="6">
                <div class="CAdvanceFilter" id="DvAdvanceFilter">
                    <table width="95%">
                        <tr>
                            <td class="HeadTd">
                                <fieldset id="Colmn1" style="height: 365px; padding-top: 0px; border-radius: 5px">
                                    <legend id="Legend1">Accessory</legend>
                                    <table style="width: 100%">
                                        <tr>
                                            <td class="HeadTd">
                                                <label id="LblEntryDelDate">Del. Date From </label>
                                            </td>
                                            <td>
                                                <input type="checkbox" id="ChkEnableDelDate" />
                                                <input type="text" id="TxtBuyerFromDelDate" class="TxtDate" disabled="disabled" />
                                                <input type="text" id="TxtBuyerToDelDate" class="TxtDate" disabled="disabled" />
                                            </td>
                                        </tr>


                                        <tr id="TrSampleMerchant">
                                            <td class="HeadTd">Sampling Mer.</td>
                                            <td>
                                                <input type="text" id="DDLSamplingMerchant" />

                                            </td>

                                        </tr>
                                        <tr id="TrProdMerchant">

                                            <td class="HeadTd">Prod. Mer.</td>
                                            <td>
                                                <input type="text" id="DDLProdMerchant" />

                                            </td>

                                        </tr>
                                        <tr>

                                            <td class="HeadTd">
                                                <label id="LblAccessory">Accessory </label>
                                            </td>
                                            <td>
                                                <input type="text" id="DDLAccessory" />
                                            </td>

                                        </tr>
                                        <tr>

                                            <td class="HeadTd">
                                                <label id="LblType">Type</label></td>
                                            <td>
                                                <input type="text" id="DDLType" />
                                            </td>

                                        </tr>
                                        <tr>

                                            <td class="HeadTd">
                                                <label id="LblSize">Size</label></td>
                                            <td>
                                                <input type="text" id="DDLSize" />
                                            </td>

                                        </tr>
                                        <tr>

                                            <td class="HeadTd">Colour</td>
                                            <td>
                                                <input type="text" id="DDLColour" />
                                            </td>

                                        </tr>

                                        <tr>
                                            <td class="HeadTd">Process</td>
                                            <td>
                                                <input type="text" id="DDLProcess" />

                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="HeadTd">Season</td>
                                            <td>
                                                <input type="text" id="dvSeason" />

                                            </td>
                                        </tr>
                                        <tr id="TrSorting">
                                            <td colspan="2">
                                                <fieldset>
                                                    <legend id="Legend8">Sorting</legend>
                                                    <table width="100%">
                                                        <tr>
                                                            <td class="HeadTd" colspan="3" align="center">
                                                                <label>
                                                                    <input type="radio" id="RdStyleWise" name="rdSorting" checked="checked" value="0" />Buyer-Wise Sorting
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="RdPOWise" name="rdSorting" value="1" />PO-Wise Sorting
                                                                </label>


                                                            </td>

                                                        </tr>
                                                    </table>
                                                </fieldset>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>

                            </td>
                            <td style="width: 440px;" class="HeadTd">
                                <fieldset id="Colmn2" style="height: 365px; padding-top: 0px; border-radius: 5px">
                                    <legend id="Legend10">Other</legend>
                                    <table width="100%">
                                        <tr>
                                            <td class="HeadTd" colspan="3" align="center">
                                                <fieldset>
                                                    <legend id="Legend12">Purchase type</legend>

                                                    <label>
                                                        <input type="radio" id="RdLocal" name="PurchaseType" value="2" />Local
                                                    </label>
                                                    <label>
                                                        <input type="radio" id="RdImport" name="PurchaseType" value="1" />
                                                        Import
                                                    </label>

                                                    <label>
                                                        <input type="radio" id="RdBoth" name="PurchaseType" value="0" checked="checked" />
                                                        Both
                                                    </label>
                                                </fieldset>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="HeadTd">
                                                <fieldset>
                                                    <legend id="Legend6">Order Type</legend>
                                                    <table width="100%">
                                                        <tr>
                                                            <td class="HeadTd" colspan="3" align="center">
                                                                <label>
                                                                    <input type="radio" id="RdBO" name="OrderType" value="BO" />Buyer Order
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="RdGe" name="OrderType" value="Ge" />General
                                                                </label>

                                                                <label>
                                                                    <input type="radio" id="RdSt" name="OrderType" value="St" />Sampling
                                                                </label>

                                                                <label>
                                                                    <input type="radio" id="RdOrderAll" name="OrderType" checked="checked" value="0" />All
                                                                </label>
                                                            </td>

                                                        </tr>
                                                    </table>
                                                </fieldset>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="HeadTd">
                                                <fieldset>
                                                    <legend id="Legend3">Purchase Detail</legend>
                                                    <table>
                                                        <tr>
                                                            <td class="HeadTd">PO Date From
                                    
                                                            </td>
                                                            <td>
                                                                <input type="checkbox" id="ChkEnablePODate" />
                                                            </td>
                                                            <td>

                                                                <input type="text" id="txtPOFromDate" class="textNormal" />
                                                            </td>

                                                            <td class="HeadTd">To</td>
                                                            <td>
                                                                <input type="text" id="txtPOToDate" class="textNormal" />
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td class="HeadTd">PO No From</td>
                                                            <td class="HeadTd">
                                                                <input type="checkbox" id="ChkEnablePONO" /></td>
                                                            <td>
                                                                <input type="text" id="txtPONOFrom" class="textNormal" disabled="disabled" />
                                                            </td>

                                                            <td class="HeadTd">To</td>
                                                            <td>
                                                                <input type="text" id="txtPONOTo" class="textNormal" disabled="disabled" />

                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="HeadTd">Expe. Date From  </td>
                                                            <td class="HeadTd">
                                                                <input type="checkbox" id="ChkEnableExpectedDate" /></td>
                                                            <td>
                                                                <input type="text" id="txtExpectedFromDate" class="textNormal" disabled="disabled" />
                                                            </td>

                                                            <td class="HeadTd">To</td>
                                                            <td>
                                                                <input type="text" id="txtExpectedToDate" class="textNormal" disabled="disabled" />
                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="HeadTd">Po Enter By</td>
                                                            <td class="HeadTd">
                                                                &nbsp;</td>
                                                            <td colspan="3">
                                                            <input type="text" id="DDLPoEnterBy" /></td>
                                                             

                                                        </tr>
                                                    </table>
                                                </fieldset>
                                            </td>
                                        </tr>



                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                    </table>
                </div>

            </td>
        </tr>
        <tr>
            <td colspan="6">
                <div id="DvReport"></div>

                <div id="DvReportPrint" style="width: 100%; display: none">
                </div>
            </td>
        </tr>
    </table>

    <textarea id="printing-css" rows="2" cols="2" style="display: none;">@media print {@page { margin: 10px; }body { margin-top: 1.5cm;margin-left: 1cm;  }}</textarea>
    <iframe id="printing-frame" name="print_frame" title=" " moznomarginboxes="" mozdisallowselectionprint="" style="display: none; text-align: center"></iframe>
    <div id="wait">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Wait" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

</asp:Content>

