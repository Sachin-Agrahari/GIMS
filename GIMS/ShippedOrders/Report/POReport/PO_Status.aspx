<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="True" Inherits="ShippedOrders_Report_POReport_PO_Status" Codebehind="PO_Status.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script src="../../../JS/POSummary/PO_StatusReport-3.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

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
            width: 69px;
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
    <input type="hidden" id="HCompName" />
    <input type="hidden" id="HUserName" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HSoftUser" />
    <input type="hidden" id="HUserId" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HCompanyUnit" />
    <input type="hidden" id="HUserGroupPremises" />
    <input type="hidden" id="HUserProfile" />
    <input type="hidden" id="HStyles" />
    <input type="hidden" id="HKeyNumbers" />
    <input type="hidden" id="HReportType" value="0" />

    <table style="width: 100%;max-width: 1400px;">
              <tr>
            <td class="HeadTd" colspan="9" style="font-weight:bold;font-size:16px;" >
                <label id="lblmainhead"></label>
            </td>
        </tr>
        <tr>
            <td class="HeadTd">Premises
            </td>
            <td class="HeadTd">Status
            </td>
            <td class="HeadTd" style="width: 170px;" >
                <input id="chkDateFillter" type="checkbox" />
                <label id="LblDelDate">
                    <input type="radio" id="ChkDelDate" name="ExfacDelDate" disabled="disabled" value="0" />
                    Del.Date
                </label>
                <label id="LblExfactoryDate" >
                    <input type="radio" id="ChkExfactoryDate" name="ExfacDelDate" checked="checked" disabled="disabled" value="1" />
                    Exfactory
                </label>

            </td>

            <td class="HeadTd">
                <label>
                    <input type="radio" id="ChkBuyer" name="BuyerMerchant" checked="checked" value="0" />Buyer
                </label>
                <label style="display: none">
                    <input type="radio" id="ChkMerchant" name="BuyerMerchant" value="1" />
                    Merchant
                </label>

            </td>
            <td class="HeadTd">Brand
            </td>
            <td class="HeadTd">Style
            </td>

            <td class="HeadTd">Key Number
            </td>

            <td class="HeadTd">Vendor
            </td>

            <td class="HeadTd">
                <table width="100%" id="TblCompPending">
                    <tr>
                        <td class="HeadTd" colspan="3" align="center">
                            <label>
                                <input type="radio" id="RdComplete" name="Status" value="1" />Complete
                            </label>
                            <label>
                                <input type="radio" id="RdPending" name="Status" value="0" checked="checked" />Pending
                            </label>

                            <label>
                                <input type="radio" id="RdBothStatus" name="Status" value="2" />Both
                            </label>
                        </td>

                    </tr>
                </table>
            </td>

        </tr>
        <tr>
            <td>
                <div id="dvPremises" style="float: left;"></div>
            </td>
            <td>
                <div id="dvStatus" style="float: left;"></div>
            </td>

            <td id="TDdated" style="width: 150px">
                <input type="text" id="txtFromDate" class="TxtDate" disabled="disabled" />
                <input type="text" id="txtToDate" class="TxtDate"  disabled="disabled" />
            </td>

            <td>
                <div id="dvBuyer" style="float: left;"></div>
            </td>

            <td>
                <div id="dvBrand" style="float: left;"></div>
            </td>

            <td>
                <div id="dvStyle" style="float: left;"></div>
            </td>

            <td>
                <div id="dvKeyNumber" style="float: left;"></div>
            </td>

            <td>
                <div id="dvVendor" style="float: left;"></div>
            </td>
            <td class="HeadTd">
                <input type="button" id="BtnExecute" value="Execute" class="btnNew" />
                <input type="button" id="BtnExportExcel" value="Export" class="btnNew" style="display:none;" />
                <input type="button" id="BtnAdvancefilter" value="Advance Filter" class="btnNew" style="width: 90px;" />
            </td>

        </tr>
        <tr>
            <td colspan="8">
                <hr style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 0em 0; padding: 0; width: 115%" />

            </td>
            <td align="right">
                <img src="../../../images/excel_icon.jpg" id="BtnExport" onclick="javascript:ExportReport();" alt="Export" style="width: 20px; height: 20px;" title="Export to Excel.." />
                <img src="../../../images/printerImage.jpg" id="BtnPrint" onclick="javascript:PrintReport();" alt="Print" style="width: 20px; height: 20px;" title="Print Report.." />

            </td>

        </tr>
        <tr id="TrAdvanceFilter" style="display: none">
            <td colspan="9">
                <div class="CAdvanceFilter" id="DvAdvanceFilter">
                    <table width="100%">
                        <tr>
                            <td class="HeadTd">
                                <fieldset id="Colmn1" style="height: 450px; padding-top: 0px; border-radius: 5px">
                                    <legend id="Legend1">Fabric</legend>
                                    <table style="width: 100%">
                                        <tr>
                                            <td class="HeadTd">
                                                <label id="LblEntryDelDate">Del. Date From </label>
                                            </td>
                                            <td>
                                                <input type="checkbox" id="ChkEnableDelDate" />
                                                <input type="text" id="TxtBuyerFromDelDate" class="TxtDate" />
                                                <input type="text" id="TxtBuyerToDelDate" class="TxtDate" />
                                            </td>
                                        </tr>
                                        <tr id="TrItemStatus" style="display: none">
                                            <td class="HeadTd">Item Status</td>
                                            <td>
                                                <div id="dvItemStatus" style="float: left;"></div>
                                            </td>
                                        </tr>
                                        <tr id="TrMattype">
                                            <td colspan="2">
                                                <fieldset>
                                                    <legend id="LegendMattype">Mat Type</legend>
                                                    <table width="100%">
                                                        <tr>
                                                            <td class="HeadTd" colspan="3" align="center">
                                                                <label>
                                                                    <input type="radio" id="RdAll" name="rdYarnFabric" checked="checked" value="0" />All
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="RdYarn" name="rdYarnFabric" value="1" />Yarn
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="RdFabric" name="rdYarnFabric" value="2" />Fabric
                                                                </label>
                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="HeadTd" colspan="3" align="center">
                                                                <label>
                                                                    <input type="checkbox" id="ChkReturnTostore" name="ReturnTostore" value="4" />Return To Store From Cutting
                                                                </label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </fieldset>
                                            </td>
                                        </tr>
                                        <tr id="TrShrinkage">
                                            <td colspan="2">
                                                <fieldset>
                                                    <table width="100%">
                                                            <tr>
                                                            <td class="HeadTd" colspan="3" align="left">

                                                                <label>
                                                                    <input type="radio" id="ChkBillable" name="Rd_Billable" value="Y" />Billable
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="ChkNonBillable" name="Rd_Billable" value="N" />Non Billable
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="ChkBillableBoth" name="Rd_Billable" value="B" checked="checked" />Both
                                                                </label>
                                                            </td>

                                                        </tr>

                                                        <tr>
                                                            <td class="HeadTd" colspan="3" align="left">

                                                                <label>
                                                                    <input type="radio" id="ChkUnApproved" name="Rd_Approved" value="1" />Un Approved
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="ChkApproved" name="Rd_Approved" value="2" />Approved
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="ChkBoth" name="Rd_Approved" value="0" checked="checked" />Both
                                                                </label>
                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="HeadTd" colspan="3" align="left">
                                                                <label id="LblShrinkage">
                                                                    <input type="checkbox" id="ChkShrinkage" />Shrinkage
                                                                </label>
                                                                <label>
                                                                    <input type="checkbox" id="ChkPOWiseSummary" />PO Wise Summary
                                                                </label>

                                                                <label>
                                                                    <input type="checkbox" id="ChkDebit" />Debit
                                                                </label>

                                                            </td>

                                                        </tr>

                                                    </table>
                                                </fieldset>
                                            </td>
                                        </tr>
                                        <tr id="TrSampleMerchant">
                                            <td class="HeadTd">Sampling Mer.</td>
                                            <td>
                                                <div id="dvSamplingMerchant" style="float: left;"></div>
                                            </td>

                                        </tr>
                                        <tr id="TrProdMerchant">
                                            <td class="HeadTd">Prod. Mer.</td>
                                            <td>
                                                <div id="dvProdMerchant" style="float: left;"></div>
                                            </td>

                                        </tr>
                                              <tr>
                                            <td class="HeadTd">Segment</td>
                                            <td>
                                               <div id="dvSegment" style="float: left;"></div></td>
                                        </tr>

                                        <tr>
                                            <td class="HeadTd">
                                                <label id="LblFabric">Fabric </label>
                                            </td>
                                            <td>
                                                <div id="dvFabric" style="float: left;"></div>
                                            </td>

                                        </tr>
                                        <tr>
                                            <td class="HeadTd">
                                                <label id="LblPrint">Print</label></td>
                                            <td>
                                                <div id="dvPrint" style="float: left;"></div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="HeadTd">Colour</td>
                                            <td>
                                                <div id="dvColour" style="float: left;"></div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="HeadTd">
                                                <label id="LblQuality">Quality</label></td>
                                            <td>
                                                <div id="dvQuality" style="float: left;"></div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="HeadTd">Process</td>
                                            <td>
                                                <div id="dvProcess" style="float: left;"></div>
                                            </td>
                                        </tr>
                                        <tr id="TrSupplier">
                                            <td class="HeadTd">Supplier</td>
                                            <td>
                                                <div id="dvSupplier" style="float: left;"></div>
                                            </td>
                                        </tr>
                                         <tr id="TRUOM" style="display:none">
                                            <td class="HeadTd">UOM</td>
                                            <td>
                                                <div id="dvUOM" style="float: left;"></div>
                                            </td>
                                        </tr>

                                         <tr>
                                            <td class="HeadTd">Season</td>
                                            <td>
                                                <div id="dvSeason" style="float: left;"></div>

                                            </td>
                                        </tr>

                                         <tr>
                                            <td class="HeadTd">Fabric Type</td>
                                            <td>
                                                <div id="dvFabricType" style="float: left;"></div>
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
                                                                    <input type="radio" id="RdStyleWise" name="rdSorting" checked="checked" value="0" />Style-Wise Sorting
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
                                                                    <input type="radio" id="RdBO" name="OrderType" checked="checked" value="BO" />Buyer Order
                                                                </label>
                                                                <label>
                                                                    <input type="radio" id="RdGe" name="OrderType" value="Ge" />General
                                                                </label>

                                                                <label>
                                                                    <input type="radio" id="RdSt" name="OrderType" value="St" />Sampling
                                                                </label>

                                                                <label>
                                                                    <input type="radio" id="RdOrderAll" name="OrderType" value="0" />All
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

                                                                <%--                     <div id="dvPONOFrom" style="float: left;"></div>--%>
                                                            </td>

                                                            <td class="HeadTd">To</td>
                                                            <td>
                                                                <input type="text" id="txtPONOTo" class="textNormal" disabled="disabled" />
                                                                <%--<div id="dvPONOTo" style="float: left;"></div>--%>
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
                                                    </table>
                                                </fieldset>
                                            </td>
                                        </tr>
                                        <tr id="TrGRN">
                                            <td class="HeadTd">

                                                <fieldset style="height: 110px">
                                                    <legend id="Legend2">Receiving</legend>
                                                    <table width="100%">
                                                        <tr>
                                                            <td class="HeadTd">
                                                                <label id="LblGrnNoFrom">GRN# From </label>

                                                            </td>
                                                            <td>
                                                                <input type="checkbox" id="ChkEnableGRNNo" onchange="DisabledEnable(this,'txtGRNFromNo','txtGRNToNo');" />
                                                            </td>
                                                            <td>

                                                                <input type="text" id="txtGRNFromNo" class="textNormal" disabled="disabled" />
                                                            </td>

                                                            <td class="HeadTd">To</td>
                                                            <td>
                                                                <input type="text" id="txtGRNToNo" class="textNormal" disabled="disabled" />
                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="HeadTd">
                                                                <label id="LblGRNDateFrom">GRN Date From</label>

                                                            </td>
                                                            <td>
                                                                <input type="checkbox" id="ChkEnableGRNDate" checked="checked" onchange="DisabledEnable(this,'txtGRNFromDate','txtGRNToDate');" />
                                                            </td>
                                                            <td>

                                                                <input type="text" id="txtGRNFromDate" class="textNormal" />
                                                            </td>

                                                            <td class="HeadTd">To</td>
                                                            <td>
                                                                <input type="text" id="txtGRNToDate" class="textNormal" />
                                                            </td>

                                                        </tr>

                                                        <tr>
                                                            <td class="HeadTd">
                                                                <label id="LblInvoiceNoFrom">Invoice#  From</label>

                                                            </td>
                                                            <td>
                                                                <input type="checkbox" id="ChkEnableInvoice" onchange="DisabledEnable(this,'txtInvoiceFrom','txtInvoiceTo');" />
                                                            </td>
                                                            <td>

                                                                <input type="text" id="txtInvoiceFrom" class="textNormal" disabled="disabled" />
                                                            </td>

                                                            <td class="HeadTd">To</td>
                                                            <td>
                                                                <input type="text" id="txtInvoiceTo" class="textNormal" disabled="disabled" />
                                                            </td>

                                                        </tr>
                                                    </table>
                                                </fieldset>
                                            </td>
                                        </tr>
                                        <tr id="TrProdGRNAll">
                                            <td class="HeadTd">
                                                <fieldset>
                                                    <table width="100%">
                                                        <tr>

                                                            <td>
                                                                <label>
                                                                    <input type="radio" id="RdGRNProduction" name="ChkGrnGroup" value="0" />
                                                                    Production
                                                                </label>
                                                            </td>
                                                            <td>

                                                                <label>
                                                                    <input type="radio" id="RdGRNGeneral" name="ChkGrnGroup" value="1" />General</label>
                                                            </td>
                                                            <td>
                                                                <label>
                                                                    <input type="radio" id="RdGRNAll" name="ChkGrnGroup" value="2" />All
                                                                </label>
                                                            </td>

                                                            <td>
                                                                <label>
                                                                    <input type="checkbox" id="ChkFabricator" />Fabricator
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
                        </tr>
                    </table>
                </div>


            </td>
        </tr>
        <tr>
            <td colspan="9" align="center">
                <div id="Printarea" style="width: 1200px; height: 450px; overflow: auto" align="center">
                </div>
                <iframe id="FrmCrystalReport" name="iframeid" style="display: none; min-height: 500px; min-width: 1280px; width: auto; height: auto;"></iframe>

            </td>
        </tr>

    </table>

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

