<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_GSTCheckList_GSTJobberCheckList" CodeFile="GSTJobberCheckList.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <script src="/JS/GSTCheckList_JS/GSTJobberCheckListReport-1.4.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    
    <style type="text/css">
        .HeadTd {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
            width: 150px;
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

        .auto-style1 {
            height: 25px;
        }

        .auto-style2 {
            width: 60px;
            height: 25px;
        }

        .auto-style3 {
            width: 200px;
            height: 25px;
        }

        .auto-style4 {
            width: 175px;
            height: 25px;
        }

        .auto-style5 {
            width: 800px;
            height: 25px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HMatType" />

    <table style="width: 70%">
        <tr>
            <td class="HeadTd">Premises
            </td>
            <td class="HeadTd" style="width: 75px">From
            </td>
            <td class="HeadTd" style="width: 75px">TO
            </td>
            <td class="HeadTd" style="width: 75px">&nbsp;</td>
            <td class="HeadTd" style="width: 75px">&nbsp;</td>
            <td style="float: right; padding-right: 50px;">
                <input id="Ch_ShowExclude" type="checkbox" value="Y" />
                Excluded Challan
            </td>
            <%--<td colspan="2">
               
            </td>--%>
        </tr>
        <tr>

            <td colspan="6">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <div id="dvPremises" style="float: left;"></div>
                        </td>
                        <td style="width: 60px">
                            <input type="text" id="txtFromDate" class="TxtDate" />
                        </td>
                        <td style="width: 60px">
                            <input type="text" id="txtToDate" class="TxtDate" />
                        </td>
                        <td style="width: 200px">
                            <div id="dvParty" style="float: left;"></div>
                        </td>
                        <td>
                            <select id="ddlType" style="height: 27px;">
                                <option value="1">MFG TO JW</option>
                                <option value="2">JW TO MFG</option>
                            </select>
                        </td>
                        <td>
                            <input type="text" id="txtRecFromDate" style="display: none;" class="TxtDate" />
                        </td>
                        <td>
                            <input type="text" id="txtRecToDate" style="display: none;" class="TxtDate" />
                            <%--<div id="dv_Column"></div>--%>
                        </td>
                        <td style="width: 800px; text-align: right">
                            <input type="button" id="BtnExclude_Party" value="Exclude Party" class="btnNew" style="width: 100px;" />
                            <input type="button" id="BtnExclude_Challan" value="Exclude Challan" class="btnNew" style="width: 100px;" />

                            <input type="button" id="BtnExecute" value="Execute" class="btnNew" />
                            <input type="button" id="BtnExport" value="Export" class="btnNew" style="width: 90px;" />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1"></td>
                        <td class="auto-style2"></td>
                        <td class="auto-style2"></td>
                        <td class="auto-style3"></td>
                        <td class="auto-style1"></td>
                        <td class="auto-style1"></td>
                        <td></td>
                        <td style="text-align: right" class="auto-style5">
                            <input id="Ch_StyleNo" type="checkbox" value="1" />
                            StyleNo
                            <input id="Ch_Process" type="checkbox" value="2" />
                            Process
                            <span id="spanMTJ">
                                <input id="Ch_TaxInvoiceNo" type="checkbox" value="3" />
                                TaxInvoiceNo                            
                                <input id="Ch_Export_Invoice" type="checkbox" value="4" />
                                Export Invoice No.
                                <input id="Ch_DateOfShipment" type="checkbox" value="5" />
                                Date Of Shipment
                            </span>
                            <%--  <span id="spanJTM">
                                <input id="Ch_Value" type="checkbox" value="6" />Value
                             </span>--%>                            
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <hr style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 0em 0; padding: 0; width: 245%" />
            </td>
            <td align="right">
                <img src="../../../images/printerImage.jpg" onclick="javascript:PrintReport();" alt="Print" style="width: 20px; height: 20px;" />
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <div id="Printarea" style="width: 1200px; height: 450px; overflow: auto" align="center">
                </div>
            </td>
        </tr>

    </table>

    <div id="DVConfirm">
        <label id="Lblmsg" style="font-family: Calibri; font-size: 12px;"></label>
    </div>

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

