<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallanUpdate_FabricissueChallan" Codebehind="FabricIssueChallan.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../../css/IssueChallan/IssueChallan.css" rel="stylesheet" type="text/css" />
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../JS/IssueChallan/FabricIssueChallan.js" type="text/javascript"></script>    
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <table width="1100px">

            <tr>
                <td style="text-align: left; font-family: Calibri;" colspan="3">
                    <table>
                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px; width: 350px">Fabric Issue Challan</td>
                            <td style="text-align: left; width: 0px;" class="HeadTD"></td>
                            <td style="text-align: left; width: 0px;"></td>
                            <td style="text-align: left; width: 220px" class="HeadTD"></td>
                            <td style="width: 250px; text-align: left; padding-left: 2px; font-family: Calibri;"></td>
                            <td>

                                <input type="button" id="btn_New" class="Button" value="Reset" style="display: none" />
                            </td>


                            <td style="width: 50px">
                                <input type="button" id="btn_Search" class="Button" value="Search" style="display: none" />
                            </td>
                            <td>
                                <input type="button" id="BtnNew" class="Button" value="New" />
                            </td>
                            <td>
                                <input type="button" id="btn_Save" class="Button" value="Save" /></td>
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
                           <td class="HeadTD">Challan No: </td>
                            <td style="text-align: left">
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <select id="DDLIssueChallan" name="D2" style="width: 120px; border-radius: 3px;">
                                    </select>
                                    <input id="txtIssueChallan" type="text" placeholder="Enter Challan No" />
                                </div>
                            </td>


                            <td class="HeadTD">Challan Date: </td>
                            <td align="left">
                                <input type="text" id="TxtChallanDate" class="textNormal" style="text-align: left" disabled="disabled" />
                            </td>
                            <td class="HeadTD">Status</td>
                            <td>
                                <select id="DDLStatus" class="MDropDown" disabled="disabled">
                                    <option value="0">Fresh</option>
                                    <option value="1">Reprocessing</option>
                                    <option value="2">Returned</option>
                                    <option value="3">Reject</option>
                                    <option value="4" >Inter Transfer</option>
                                    <option value="5" selected="selected"></option>

                                </select></td>
                           


                            <td class="HeadTD" style="text-align: center">Vendor</td>
                            <td>
                                <select id="DDLVendor" class="MDropDown" name="D1"></select></td>


                     
                            

                        </tr>

                    </table>

                </td>
            </tr>
            <tr>



                <td style="width: 100%" align="center" colspan="8">
                    <table id="GrdReceving"></table>
                    <div id="GrdRecevingpaging"></div>

                </td>

            </tr>
        </table>

        <div id="dialogMore" title="" style="display: none">
            Add more Challan?
        </div>

        <div id="GRNAlreadyDialog" style="display: none">
            <table id="GrdAlreadyReceving"></table>
            <div id="GrdAlreadyRecevingpaging"></div>
        </div>

        <div id="GRNSearchDialog" style="display: none">
            <table>
                <tr>
                    <td style="text-align: left; padding-left: 2px; font-family: Calibri;">Fabric
                    </td>
                    <td>
                        <select id="DDLFabric" class="MDropDown"></select>
                    </td>
                    <td>Print
                    </td>
                    <td>
                        <select id="DDLPrint" class="MDropDown"></select>
                    </td>
                    <td>Colour
                    </td>
                    <td>
                        <select id="DDLColour" class="MDropDown"></select>
                    </td>

                    <td>Quality
                    </td>
                    <td>
                        <select id="DDLQuality" class="MDropDown"></select>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>

