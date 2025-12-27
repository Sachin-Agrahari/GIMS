<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_GRN_Fabric_Receiving_Intertransfer" Codebehind="Receiving_Intertransfer.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../../../css/GRN/Fabric/Receiving.css" rel="stylesheet" type="text/css" />
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../../JS/GRN/Fabric/Receiving_Intertransfer-1.2.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        #jqgh_GrdReceving_Total_qty,#jqgh_GrdReceving_Rate, #jqgh_GrdReceving_Qty_recvd{
            text-align:right;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HAllChallano" />
    <input type="hidden" id="HCompCode" />
    <input type="hidden" id="HCheckAdaEdi" />
    <input type="hidden" id="HFabricID" />
    <input type="hidden" id="HPrint" />
    <input type="hidden" id="HColour" />
    <input type="hidden" id="Hquality" />
    <input type="hidden" id="GRNTYpe" />

    <input type="hidden" id="HEditGrnNo" />

    <div>
        <table width="1100px">
            <tr>
                <td style="text-align: left; font-family: Calibri;" colspan="3">
                    <table>
                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px; width: 350px">
                                <label id="LblHeader">GRN (EMBROIDERY)</label>
                            </td>
                            <td style="text-align: left; width: 0px;" class="HeadTD"></td>
                            <td style="text-align: left; width: 0px;"></td>
                            <td style="text-align: left; width: 200px" class="HeadTD"></td>
                            <td style="width: 140px; text-align: left; padding-left: 2px; font-family: Calibri;"></td>


                            <td colspan="3" align="right" style="width: 340px;">
                                <input type="button" id="BtnAdd" class="btnNewHighlighted" value="Add" style="width: 80px" />
                                <input type="button" id="btn_Modify" class="Button" value="Modify" style="width: 80px" />
                                <input type="button" id="btn_Save" class="Button" value="Save" style="width: 80px" />
                                <input type="button" id="btnPrint" class="Button" value="Print" style="width: 80px; display: none" />


                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <hr />

                </td>

            </tr>
            <tr>
                <td style="text-align: right; font-family: Calibri; padding-right: 33px">
                    <input type="hidden" id="HCompcode" />
                    <input type="hidden" id="HMatType" />
                    <input type="hidden" id="HAllSelChallNo" />
                    <input type="hidden" id="HScannedChallanNo" />
                    <input type="hidden" id="HScannedPremisesID" />
                    <input type="hidden" id="HChallanCompcode" />
                    <input type="hidden" id="HCheckVendor" />

                    <input type="hidden" id="HLoginName" />
                    <input type="hidden" id="HCompname" />
                    <input type="hidden" id="HIPAddress" />
                    <input type="hidden" id="HComPID" />
                    <input type="hidden" id="HGRNTYpe" />

                    <table id="TblDet" style="padding-left: 20px;">
                        <tr>
                            <td class="HeadTD">Type</td>
                            <td>
                                <select id="DDLType" class="MDropDown">
                                    <option value="0">Process</option>
                                    <option value="1">Grey</option>
                                </select>

                            </td>

                            <td class="HeadTD">Status</td>
                            <td>
                                <select id="DDLStatus" class="MDropDown" disabled="disabled">
                                    <option value="0">Fresh</option>
                                    <option value="1">Reprocessing</option>
                                    <option value="2">Returned</option>
                                    <option value="3">Reject</option>
                                    <option value="4" selected="selected">Inter Transfer</option>

                                </select></td>
                            <td class="HeadTD">Sample</td>
                            <td>
                                <select id="DDLSample" class="MDropDown">
                                    <option value="0"></option>
                                    <option value="1">Sample</option>
                                    <option value="2">Sample(L)</option>
                                    <option value="3">Sample(P)</option>
                                    <option value="4">Sample(S)</option>
                                </select></td>



                            <td class="HeadTD">Recvd Against
                            </td>
                            <td>
                                <select id="DDLRecAgainst" class="MDropDown">
                                    <option value="0">Purchase Order</option>
                                    <option value="1">Processor</option>
                                    <option value="2">Issue Challan</option>

                                </select>
                            </td>
                        </tr>
                        <tr>
                            <td class="HeadTD">GRN No: </td>
                            <td style="text-align: left">
                                <label id="LblGRNNo" style="font-family: Calibri; font-size: 13px"></label>
                                <input type="checkbox" title="Billable" id="ChkBillable" /><span style="font-family: Calibri; font-size: 12px" id="SpnBillable"> Billable</span>

                            </td>
                            <td class="HeadTD">GRN Date: </td>
                            <td align="left">
                                <input type="text" id="TxtGRNDate" class="textNormal" style="text-align: left;" readonly="readonly" disabled="disabled" />
                            </td>

                            <td class="HeadTD">Vendor</td>
                            <td>
                                <select id="DDLVendor" class="MDropDown" name="D1"></select></td>
                            <td class="HeadTD">Ref. No</td>
                            <td>
                                <div id="HideShow">
                                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLMRefNo" name="D2" style="width: 120px; border-radius: 3px;">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtRefNO" type="text" placeholder="-Select-" />
                                    </div>
                                    <div id="DDL_RefNo" class="Stylemultiselect" style="width: auto; height: auto; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DDLRefNO" style="min-width: 150px; max-width: 200px; width: auto; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                            <input id="RefNOSelAll" onchange="CheckedAll();" type="checkbox" />
                                            Select All<br />
                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="HeadTD">Challan No</td>
                            <td>
                                <input type="text" id="TxtChallanNo" class="textNormal" disabled="disabled" /></td>
                            <td class="HeadTD">Challan Date</td>
                            <td align="left">
                                <input type="text" id="TxtChallanDate" class="textNormal" style="text-align: left" disabled="disabled" /></td>
                            <td class="HeadTD">Gate Entry No
                            </td>
                            <td>
                                <input type="text" id="txtGateNo" class="textNormal" /></td>
                            <td class="HeadTD">Gate Entry Date</td>
                            <td>
                                <input type="text" id="txtGateDate" class="textNormal" style="text-align: left" readonly="readonly" /></td>
                        </tr>

                    </table>

                </td>
            </tr>
            <tr>
                <td style="width: 100%" align="center" colspan="8">
                    <div id="DivReceiving">
                        <table id="GrdReceving"></table>
                        <div id="GrdRecevingpaging"></div>
                    </div>

                    <div id="DivReceivingDetail" style="display: none"><%--style="display: none"--%>
                        <table id="GrdRecevingDetail"></table>
                        <div id="GrdRecevingpagingDetail"></div>
                    </div>

                </td>

            </tr>
        </table>
    </div>


    <div id="DialogOpen" style="display: none">
        <table style="width: 100%">
            <tr>
                <td>
                    <input id="txtGrnNo" type="text" value="" placeholder="Enter Grn No  for Search" class="textNormal" style="width: 150px" />
                    <input type="button" id="BtnShowGrn" class="Button" value="Show" style="width: 150px;" />
                </td>
                <td align="right"></td>
            </tr>
            <tr>
                <td colspan="2">
                    <hr />
                </td>
            </tr>

            <tr>
                <td colspan="2" class="auto-style1">
                    <table id="GrdOpenGrid"></table>
                    <div id="GrdOpenGridpaging"></div>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

