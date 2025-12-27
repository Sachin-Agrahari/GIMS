<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallan_Fabric_JobberChallan" Codebehind="JobberIssue.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../../../css/IssueChallan/ChallanJobber.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../../JS/Issuechallan/Jobber_Issue/JobberIssue-2.8.js"></script>
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <style type="text/css">
        .CProcess {
            width: 90px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HUName" />
    <input type="hidden" id="HCompanyName" />
    <input type="hidden" id="HsoftUserName" />
    <input type="hidden" id="HCompID" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HUsername" />
    <input type="hidden" id="HCompname" />
    <input type="hidden" id="HMatType" />
    <input type="hidden" id="HMode" />
    <input type="hidden" id="HBackDt" />
    <input type="hidden" id="HSplitPer" />
    <input type="hidden" id="HTransferPer" />
    <input type="hidden" id="HdaysRight" />

    <table style="margin-bottom: 0px" class="tableshadow">
        <tr style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <td colspan="2">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 745px;">
                            <span>
                                <label class="lblTnaGen" style="font-size: 17px">Issue Challan</label>
                            </span>
                            <span style="padding-left: 20px; font-weight: bold;">Challan No :  
                            <label id="LblChallanNo">XXXXXXXXX</label>
                            </span>

                            <span style="padding-left: 20px; font-weight: bold;">Challan Date :  
                            <input type="text" id="txtChallanDt" style="width: 75px; font-family: Calibri; background-color: #e6f7fc; border: 1px solid #d4f5ff;" />
                            </span>
                        </td>
                        <td>
                            <table>
                                <tr>
                                    <td style="width: 292px; text-align: right" colspan="2">
                                        <input type="button" id="btnADD" class="ButtonNormal" value="Add" />
                                        <input type="button" id="btnEDIT" class="ButtonNormal" value="Modify" />

                                        <input type="button" id="btnPrint" class="ButtonNormal" value="Print" hidden="hidden" />
                                        <input type="button" id="btnSave" class="ButtonNormal" value="Save" />
                                        <input type="button" id="btnUpdate" style="display: none" class="ButtonNormal" value="Update" />


                                    </td>

                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top">
                <table style="height: 100%; width: 100%; border-right: 2px solid #b8c6b8">

                    <tr>
                        <td>
                            <label class="custom-select">
                                <select id="DDLType" style="width: 132px;">
                                    <option value="Process">Process</option>
                                    <option value="Grey">Grey</option>
                                </select>
                            </label>
                        </td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLStatus" style="width: 132px;">
                                    <option value="0">Fresh</option>
                                    <option value="1">Returnable</option>
                                    <option value="2">Reprocessing</option>
                                    <option value="3">Reject</option>
                                    <option value="4">Inter Transfer</option>
                                    <option value="5">Returned</option>
                                </select>
                            </label>
                        </td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLPurchaseType" style="width: 132px;">
                                    <option value="0">-Purchase Type-</option>
                                </select>
                            </label>
                        </td>
                        <td style="">
                            <label class="custom-select">
                                <select id="DDLIssueTo" style="width: 132px;" disabled="disabled">
                                    <option value="0" selected="selected">Processor</option>
                                    <option value="1">Jobber</option>
                                    <option value="2">Other</option>
                                    <option value="3">General</option>
                                </select>
                            </label>

                        </td>
                        <td colspan="2">
                            <label class="custom-select" align="center">
                                <div class="select-editable" style="width: 300px; border-radius: 3px;">
                                    <select id="DDLParty" style="width: 300px;">
                                        <option value="0">-Issue ToParty-</option>
                                    </select>
                                    <input id="TxtParty" type="text" value="-Party-" style="width: 300px;"
                                        onfocus="if(this.value.trim()=='-Party-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Party-';" onclick="this.select();" />
                                </div>
                            </label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <label class="custom-select">
                                <input type="hidden" id="HBuyerId" value="0" />
                                <div class="select-editable" style="width: 129px; border-radius: 3px;">
                                    <select id="DDLBuyer" name="D2" style="width: 130px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="txtBuyer" type="text" value="-Buyer-" onfocus="if(this.value.trim()=='-Buyer-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Buyer-';" onclick="this.select();" />
                                </div>
                                <div id="DDL_Buyer" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                    <div id="DVBuyer" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                        <input id="BuyerSelAll" onchange="CheckedBuyerAll();" type="checkbox" />
                                        <span class="SpnAll">Select All</span>
                                    </div>
                                </div>


                            </label>


                        </td>
                        <td>
                            <label class="custom-select">
                                <input type="hidden" id="HStyleId" value="0" />
                                <div class="select-editable" style="width: 129px; border-radius: 3px;">
                                    <select id="DDLStyle" name="D2" style="width: 130px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="txtStyleNO" type="text" value="-Style-" onfocus="if(this.value.trim()=='-Style-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Style-';" onclick="this.select();" />
                                </div>
                                <div id="DDL_Style" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                    <div id="DVStyle" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                        <input id="StyleNoSelAll" onchange="CheckedStyleAll();" type="checkbox" /><span class="SpnAll"> Select All</span>
                                        <br />
                                    </div>
                                </div>


                            </label>
                        </td>
                        <td>
                            <label class="custom-select">
                                <div class="select-editable" style="width: 129px; border-radius: 3px;">
                                    <select id="DDLKeyNumber" name="D2" style="width: 130px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="txtKeyNumber" type="text" value="-Key Number-" onfocus="if(this.value.trim()=='-Key Number-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Key Number-';" onclick="this.select();" readonly="readonly" />

                                </div>
                                <div id="DDL_KeyNumber" class="MainDdl" style="width: 150px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                    <div id="DVKeyNumber" style="width: 150px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                        <input id="KeyNumberSelAll" onchange="CheckedKeyNumberAll();" type="checkbox" /><span class="SpnAll"> Select All</span>
                                        <br />
                                    </div>
                                </div>

                            </label>
                        </td>
                        <td>

                            <label class="custom-select">
                                <div class="select-editable" style="width: 129px; border-radius: 3px;" id="_mainRef">
                                    <select id="DDLReference" name="D2" style="width: 130px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="txtReference" type="text" value="-Reference No-" onfocus="if(this.value.trim()=='-Reference No-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Reference No-';" onclick="this.select();" readonly="readonly" />

                                </div>
                                <div id="DDL_Reference" class="MainDdl" style="width: 175px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                    <div id="DVReference" style="width: 175px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px" class="MainDiv">
                                        <input id="KeyReferenceSelAll" onchange="CheckedReferenceAll();" type="checkbox" />
                                        <span class="SpnAll">Select All</span>
                                        <br />
                                    </div>
                                </div>

                            </label>
                        </td>
                        <td></td>
                        <td style="width: 150px;">
                            <input type="button" id="BtnAddItem" class="ButtonNormal" style="width: 80px; display: none" value="Add More" />
                            <input type="button" id="BtnRemarks" class="ButtonNormal" style="width: 80px" value="Remarks" />
                            <div id="DivBigRemarks" style="display: none; resize: none" align="center" class="MainDiv MainDdl">
                                <textarea id="TxtRemarks" cols="50" rows="10" style="resize: none"></textarea>
                            </div>

                        </td>

                    </tr>

                    <tr>
                        <td>
                            <label class="custom-select">
                                <select id="DDLFabric" name="D2" style="width: 130px; border-radius: 3px;">
                                    <option value="0">-Fabric-</option>
                                </select>
                            </label>

                        </td>
                        <td>

                            <label class="custom-select">
                                <select id="DDLPrint" name="D2" style="width: 130px; border-radius: 3px;">
                                    <option value="0">-Print-</option>
                                </select>

                            </label>

                        </td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLColour" name="D2" style="width: 130px; border-radius: 3px;">
                                    <option value="0">-Colour-</option>
                                </select>
                            </label>




                        </td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLQuality" name="D2" style="width: 130px; border-radius: 3px;">
                                    <option value="0">-Quality-</option>
                                </select>
                            </label>

                        </td>
                        <td>
                            <label class="custom-select">
                                <select id="DDLProcess" name="D2" style="width: 100px; border-radius: 3px;">
                                    <option value="0">-Process-</option>
                                </select>
                            </label>
                        </td>
                        <td align="left">&nbsp;</td>
                    </tr>

                    <tr>
                        <td>Tax invoice: &nbsp;
                                <select id="DDLTaxInvoice" name="D3">
                                    <option value="N">No</option>
                                    <option value="Y" selected="selected">Yes</option>
                                </select>

                        </td>
                        <td>

                            <input type="text" id="TxtEwayBill" placeholder="E-Way Bill #" style="font-family: Calibri; font-size: 12px; width: 125px; height: 17px" /></td>
                        <td>TCS % : &nbsp; 
                            <input id="txtTCS_Per" type="text" style="font-family: Calibri; font-size: 12px; width: 70px;" />
                        </td>
                        <td>&nbsp;</td>
                        <td>&nbsp;</td>
                        <td align="left">&nbsp;</td>
                    </tr>

                    <tr>
                        <td colspan="4"></td>
                        <td>&nbsp;</td>
                        <td>&nbsp;</td>
                    </tr>

                </table>
            </td>

        </tr>
        <tr>
            <td colspan="2">
                <div style="width: 100%; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; height: 300px">
                    <table id="GrdIssueChallan"></table>
                    <div id="GrdIssueChallanpaging"></div>

                    <div style="display: none">
                        <table id="GrdIssueChallanDetail"></table>
                        <div id="GrdIssueChallanDetailpaging"></div>
                    </div>

                </div>
            </td>
        </tr>
    </table>
    <div id="wait">
        <div style="height: 100px">
            <br />
            <br />
            <img src="../../../../images/updateProgress.gif" />

            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

    <div id="DialogStock" style="display: none">
        <div id="DvStock">
        </div>
        <table id="GrdGrnwise" style="display: none"></table>
        <table id="GrdGrnwiseAll" style="display: none"></table>


    </div>
    <div id="DialogOpen" style="display: none">
        <table style="width: 400px">
            <tr>
                <td>
                    <input id="txtChallanNo" type="text" value="" placeholder="Enter Challan  for Search" class="TextNormal" style="width: 150px" />
                    <input type="button" id="BtnShowChallan" class="ButtonNormal" value="Show" style="width: 140px" />
                </td>
                <td align="right"></td>
            </tr>

            <tr>
                <td colspan="2" class="auto-style1">
                    <table id="GrdOpenGrid"></table>
                    <div id="GrdOpenGridpaging"></div>
                </td>
            </tr>
        </table>
    </div>

    <div id="DvConfirm" style="overflow: hidden; display: none">
        <h5>Are you sure?</h5>
    </div>


    <div id="DvDialogGST" style="display: none">
        <table>
            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">GST %</td>

                <td>
                    <select id="DDLGSTPer" class="DropDown">
                        <option value="0">-Select-</option>
                    </select>
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">Total Value</td>

                <td>
                    <input type="text" id="TxtTotalValue" class="textNumeric" disabled="disabled" />
                </td>
            </tr>

            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">HSN Code</td>

                <td>
                    <input type="text" id="TxtHSNCode" class="textNormal" />
                </td>
            </tr>


            <tr>
                <td style="font-family: Calibri; font-size: 11px; font-weight: bold">SAC Code</td>

                <td>
                    <input type="text" id="TxtSACCode" class="textNormal" />
                </td>
            </tr>

            <tr>
                <td colspan="2" align="right">
                    <input type="button" id="BtnAddGSTDetail" class="btnNew" value="Add GST" />
                </td>
            </tr>

        </table>


    </div>
</asp:Content>

