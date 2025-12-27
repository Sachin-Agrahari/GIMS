<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_report_Requision_Req_Status" Codebehind="Req_Status.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
<%--    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>--%>

<%--    <script src="../../../JS/CommnUserControl/jquery-1.12.4.js"  type="text/javascript"></script>
        
    <link href="../../../css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.dataTables.min.js"  type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/dataTables.fixedColumns.min.js"  type="text/javascript"></script>--%>


    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="../../../JS/Req_statusReport/Req_StatusReport-1.3.js" type="text/javascript"></script>
<%--    <script src="../../../JS/API/Party_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Style_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Brand_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/ExportOrder.js" type="text/javascript"></script>
    <script src="../../../JS/API/Fabric_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Print_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Colour_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Quality_Js.js" type="text/javascript"></script>    
    <script src="../../../JS/API/Process_Js.js" type="text/javascript"></script>

    <script src="../../../JS/API/Accessory_Js.js"></script>
    <script src="../../../JS/API/AccSize_Js.js"></script>
    <script src="../../../JS/API/AccType_Js.js"></script>

    <script src="../../../JS/API/User_Js.js"></script>--%>
    
    
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

     <link href="/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery.dataTables.min.js"  type="text/javascript"></script>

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
    <input type="hidden" id="HMatType" />
    <table>
        <tr>
            <td class="HeadTd">Premises
            </td>
            <td class="HeadTd">Status
            </td>
            <td class="HeadTd">
                <input id="ChkReqDate" type="checkbox" />
                Req Date
             <%--   <label id="LblDelDate">
                    <input type="radio" id="ChkDelDate" name="ExfacDelDate" value="0" />
                    Del.Date
                </label>
                <label id="LblExfactoryDate" style="display: none">
                    <input type="radio" id="ChkExfactoryDate" name="ExfacDelDate" checked="checked" value="1" />
                    Exfactory
                </label>--%>

            </td>

            <td class="HeadTd">Buyer
               <%-- <label style="display: none">
                    <input type="radio" id="ChkBuyer" name="BuyerMerchant" checked="checked" value="0" />Buyer
                </label>
                <label style="display: none">
                    <input type="radio" id="ChkMerchant" name="BuyerMerchant" value="1" />
                    Merchant
                </label>--%>

            </td>
            <td class="HeadTd">Brand
            </td>
            <td class="HeadTd">Style
            </td>

            <td class="HeadTd">Key Number
            </td>

            <td class="HeadTd"><%--Vendor--%>
            </td>

            <td class="HeadTd">
                <table width="100%">
                    <tr>
                        <td class="HeadTd" colspan="3" align="center">
                            <label>
                                <input type="radio" id="RdComplete" name="Status" value="1" />Complete
                            </label>
                            <label>
                                <input type="radio" id="RdPending" name="Status" value="0" />Pending
                            </label>

                            <label>
                                <input type="radio" id="RdBothStatus" name="Status" value="2"  checked="checked" />Both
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
                <input type="text" id="txtFromDate" class="TxtDate" />
                <input type="text" id="txtToDate" class="TxtDate" />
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
                <%--<div id="dvVendor" style="float: left;"></div>--%>
            </td>
            <td class="HeadTd">
                <input type="button" id="BtnExecute" value="Execute" class="btnNew" />
                <input type="button" id="BtnAdvancefilter" value="Advance Filter" class="btnNew" style="width: 90px;" />
            </td>

        </tr>
        <tr>
            <td colspan="8">
                <hr style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 0em 0; padding: 0; width: 115%" />

            </td>
            <td align="right">
                <img src="../../../images/excel_icon.jpg" onclick="javascript:ExportReport();" alt="Export" style="width: 20px; height: 20px;" title="Export to Excel.." />
                <img src="../../../images/printerImage.jpg" onclick="javascript:PrintReport();" alt="Print" style="width: 20px; height: 20px;" title="Print Report.." />

            </td>

        </tr>
        <tr id="TrAdvanceFilter" style="display: none">
        

            <td colspan="9">
                <div style="width: 760px;z-index: 215;margin-left:20%; position: absolute;background-color: #c3edfb;border:1px solid gray " align="right">

                        <img src="../../../images/Row_Delete.png" alt="Close it.." title="Click to close advance filter" id="closeAdvanceFilter"  />

                    <table width="100%">
                        <tr>
                            <td class="HeadTd">
                                <table>
                                    <tr>
                                        <td>
                                              <fieldset style="height: 205px">
                                                <legend id="Legend1">Requision Detail</legend>
                                                <table>
                                                     <%-- as Per Dicussed by Pawan sir  its not required in Requisition --%>
                                                    <tr> 
                                                        <td class="HeadTd">Del. Date From</td>
                                                        <td colspan="3">
                                                            <input type="checkbox" id="ChkEnableDelDate" />
                                                            <input type="text" id="TxtBuyerFromDelDate" class="TxtDate" />
                                                            <input type="text" id="TxtBuyerToDelDate" class="TxtDate" />
                                                        </td>
                                                        <%--  <td class="HeadTd">To</td>
                                                        <td>
                                               
                                                        </td>--%>
                                                    </tr>
                                                    <tr>
                                                        <td class="HeadTd">Segment</td>
                                                        <td colspan="3">     
                                                            <div id="Dv_Segment">
                                                            </div>                                                                                                                  
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="HeadTd">Sampling Mer.</td>
                                                        <td colspan="3">
                                                            <div id="dvSamplingMerchant" style="float: left;"></div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="HeadTd">Prod. Mer.</td>
                                                        <td colspan="3">
                                                            <div id="dvProdMerchant" style="float: left;"></div>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="HeadTd">PO Coordinator</td>
                                                        <td colspan="3">
                                                            <div id="dvPOCoordinator" style="float: left;"></div>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="HeadTd">User Name</td>
                                                        <td colspan="3">
                                                            <div id="dvReqUserName" style="float: left;"></div>
                                                        </td>

                                                    </tr>

                                                </table>
                                            </fieldset>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                             <fieldset style="height: 180px">
                                                <legend id="Legend9">Fabric</legend>
                                                    <table>

                                                    <tr class="Acc" >
                                                        <td class="HeadTd" style="width:77px;">Accessory</td>
                                                        <td colspan="3">
                                                            <div id="dvAccessory" style="float: left;"></div>
                                                        </td>
                                                    </tr>
                                                     <tr class="Acc" >
                                                        <td class="HeadTd" style="width:77px;">Size</td>
                                                        <td colspan="3">
                                                            <div id="dvSize" style="float: left;"></div>
                                                        </td>
                                                    </tr>
                                                    <tr class="Acc" >
                                                        <td class="HeadTd" style="width:77px;">Type</td>
                                                        <td colspan="3">
                                                            <div id="dvType" style="float: left;"></div>
                                                        </td>
                                                    </tr>

                                                    <tr class="Fab" >
                                                        <td class="HeadTd" style="width:77px;">Fabric</td>
                                                        <td colspan="3">
                                                            <div id="dvFabric" style="float: left;"></div>
                                                        </td>
                                                    </tr>

                                                    <tr class="Fab" >
                                                        <td class="HeadTd">Print</td>
                                                        <td colspan="3">
                                                            <div id="dvPrint" style="float: left;"></div>
                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td class="HeadTd">Colour</td>
                                                        <td colspan="3">
                                                            <div id="dvColour" style="float: left;"></div>
                                                        </td>
                                                    </tr>
                                                    <tr class="Fab" >
                                                        <td class="HeadTd">Quality</td>
                                                        <td colspan="3">
                                                            <div id="dvQuality" style="float: left;"></div>
                                                        </td>
                                                    </tr>
                                                    <tr class="Fab" >
                                                        <td class="HeadTd">Process</td>
                                                        <td colspan="3">
                                                            <div id="dvProcess" style="float: left;"></div>
                                                        </td>
                                                    </tr>
                                            </table>
                                                    </fieldset>
                                        </td>
                                    </tr>
                                </table>

                              
                            </td>
                            <td style="width: 440px; height: 330px;vertical-align:top" class="HeadTd">
                                <%--  <fieldset>
                                    <legend id="Legend2">Purchase Status</legend>--%>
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
                                                    <tr style="display:none">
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
                                                        <td class="HeadTd">Req No From</td>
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

                                                    <tr style="display:none">
                                                        <td class="HeadTd">Expected Date From  </td>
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
                                                        <td class="HeadTd" colspan="5">
                                                            <fieldset>
                                                                <legend id="Legend8">Sorting</legend>
                                                                <table width="100%">
                                                                    <tr>
                                                                        <td class="HeadTd" colspan="3" align="center">
                                                                            <label>
                                                                                <input type="radio" id="RdReqNO" name="rdSorting"  value="1" />Req No
                                                                            </label>
                                                                            <label>
                                                                                <input type="radio" id="RdReqDate" name="rdSorting" checked="checked" value="2" />Req Date
                                                                            </label>
                                                                                <label>
                                                                                <input type="radio" id="RdBuyer" name="rdSorting" value="3" />Buyer
                                                                            </label>
                                                                            <label>
                                                                                <input type="radio" id="RdStyle" name="rdSorting" value="4" />Style
                                                                            </label>
                                                                            <label>
                                                                                <input type="radio" id="RdItem" name="rdSorting" value="5" />Item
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
                                <%--    </fieldset>--%>
                            </td>
                        </tr>
                    </table>
                </div>


            </td>
        </tr>
        <tr>
            <td colspan="9">
                <div id="MainDiv" style="width: 1200px;">
                </div>

               <div id="Printarea" style="display:none">
                </div>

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

