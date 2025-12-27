<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_GRN_Default" Codebehind="AccReceiving.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">    
    <link href="../../../../css/GRN/Accessory/AccReceiving.css" rel="stylesheet" type="text/css" />
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../../JS/GRN/Accessory/Acc_Receiving-2.9.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    &nbsp;<input type="hidden" id="HAllChallano" /><input type="hidden" id="HCompCode" /><input type="hidden" id="HCheckAdaEdi" /><input type="hidden" id="HAccID" /><input type="hidden" id="HType" /><input type="hidden" id="HColour" /><input type="hidden" id="HSize" /><div id="show">
        <table style="max-width:1100px;width:100%;" >

            <tr>
                <td style="text-align: left; font-family: Calibri;" colspan="3">
                    <table>
                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px; width: 300px">
                                <label id="LblHeaderName">  Accessory Goods Receiving</label>
                              </td>
                            <td style="text-align: left; width: 0px;" class="HeadTD"></td>
                            <td style="text-align: left; width: 0px;"></td>
                            <td style="text-align: left; width: 220px" class="HeadTD"></td>
                            <td style="width: 250px; text-align: left; padding-left: 2px; font-family: Calibri;"><label id="LblBarCode">  Bar Code :  </label>
                               
                                    <input type="password" id="TxtScanedChallan"  style="width: 150px; font-family: 'Blackadder ITC'; font-size: 14px;" class="textNormal" autocomplete="off" />
                            </td>
                            <td>
                                <input type="button" id="btngeneral" class="Button" value="Add" style="display:none" />
                            </td>
                               <td>
                                <input type="button" id="btnPrintSketch" class="Button" value="Print Sketch" />
                            </td>

                            <td>
                                <input type="button" id="btnPrint" class="Button" value="Print" />
                            </td>

                            <td style="width: 50px">
                                <input type="button" id="btn_Edit" class="Button" value="Edit" />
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
                <td style="text-align: right; font-family: Calibri; padding-right: 33px" colspan="3">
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
                    <input type="hidden" id="GRNTYpe" />
                    <input type="hidden" id="HGenProcessIndex" />

                    <input type="hidden" id="HSavedType" value="0" />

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
                                <input type="text" id="TxtGRNDate" class="textNormal" style="text-align: left;" readonly="readonly" />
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
                                        <input id="txtRefNO" type="text" readonly="readonly" />
                                    </div>
                                    <div id="DDL_RefNo" class="Stylemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DDLRefNO" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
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



                <td style="width: 100%" align="center" colspan="3">
                    <div id="DivMainGrd">
                        <table id="GrdReceving"></table>
                        <div id="GrdRecevingpaging"></div>
                    </div>
                    <div id="DivGeneral">

                        <table id="GrdReceving1"></table>
                        <div id="GrdRecevingpaging1"></div>
                    </div>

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

        <div id="slideMe" style="display: none" class="slide"></div>


        <div id="DialogAddMoreRackBin" style="display: none; height: 100%; width: 100%;">
            <center>
                <table id="TblRackBin">


                    <tr>

                        <td colspan="5">
                            <input type="button" id="BtnAddMore" value="Add More" class="Button" onclick="AddMore(1)" style="height: 22px; padding-top: 1px;" />

                            <span style="font-size: 13px; padding-left: 0px;">Rec Qty :
                                <label id="LblTotalRecQty"></label>
                            </span>
                            |
                            <span style="font-size: 13px; padding-left: 0px;">Bale Qty :
                                <label id="LblBaleQty">0</label></span>
                            |
                              <span style="font-size: 13px; padding-left: 0px;">Bal. Qty :
                                <label id="LblBalaceQty">0</label></span>
                        </td>
                    </tr>

                    <tr>

                        <td style="text-align: center; font-family: Calibri; font-size: 12px; font-weight: bold">Rack No
                        </td>
                        <td style="text-align: center; font-family: Calibri; font-size: 12px; font-weight: bold">Bin No
                        </td>
                        <td style="text-align: center; font-family: Calibri; font-size: 12px; font-weight: bold">Bale No
                        </td>
                        <td style="text-align: center; font-family: Calibri; font-size: 12px; font-weight: bold">Status
                        </td>
                        <td style="text-align: center; font-family: Calibri; font-size: 12px; font-weight: bold">Rec. Qty
                        </td>
                        <td style="text-align: center; font-family: Calibri; font-size: 12px; font-weight: bold">Cal.Qty
                        </td>
                    </tr>


                    <tr>
                        <td>
                            <select id="DDLPRackNo1" class="SDropDown" onchange="BindBinNoRowWise( 1,this);"></select>
                        </td>

                        <td>
                            <select id="DDLpBinno1" class="SDropDown"></select>
                        </td>

                        <td>
                            <input type="text" id="TxtBaleNo1" style="width: 50px;" />
                        </td>

                        <td>
                            <select id="DDLPStatus1" class="SDropDown">
                                <option value="0" selected="selected">Assorted</option>
                                <option value="1">Dead</option>
                                <option value="2">Sample</option>
                                <option value="3">Liability</option>

                            </select>
                        </td>

                        <td>
                            <input type="text" id="txtpRecQty1" style="width: 50px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" class="textNormal" onblur="CalCulateBreakUPQty(1,this);" value="0" />
                        </td>
                        <td>
                            <label id="LblConvQty1" class="PopLabel" style="text-align: right">0</label>
                        </td>
                    </tr>
                </table>
            </center>
        </div>
    </div>
    <div id="UpadateGoodsReceiving" style="display: none">
        <table style="width: 759px">
            <tr>
                <td class="header">From Date</td>
                <td>
                    <input id="txtfdate" type="text" style="width: 80px; border: 1px solid #CCC;" />
                </td>
                <td class="header">To Date
                </td>
                <td>
                    <input id="txttdate" type="text" style="width: 80px; border: 1px solid #CCC;" />
                </td>
                <td class="header">GRN NO </td>
                <td>
                    <select id="DDlGrnno" style="width: 120px; border: 1px solid #CCC;"></select>
                </td>
                <td>
                    <input id="btnView" type="button" value="View" style="width: 46px" class="btnview" />
                </td>
                <td></td>
            </tr>
            <tr>
                <td colspan="8">
                    <table id="GoodsReceiving"></table>
                    <div id="GoodsReceivingPagging"></div>
                </td>
            </tr>
        </table>

    </div>


    <div id="DialogGENERAL" style="display: none; height: 100%; width: 100%;">
 <table style="width: 743px;margin-left: -10px;">
     <tr>
          <td align="right" colspan="9">
                    <input type="button" id="AddGenGrn" value="Add" class="Button" style="width: 120px" /></td>
     </tr>
            <tr>

                <td class="header">Buyer</td>
                <td>
                    <select id="DDLGenBuyer" class="SDropDown"> <option value="0" selected ="selected"> -Select- </option></select></td>
                <td class="header">Style</td>
                <td>
                     <div class="select-editable" style="width: 118px; border-radius: 3px;">
                         <select id="DDLGenStyle" class="SDropDown" style="width: 120px;"></select>
                        <input id="txtStyleColour" type="text" placeholder="-Select-" />
                    </div>  

                </td>
                <td class="header">Key Number</td>
                <td>
                    <select id="DDLGenKeyNumber" class="SDropDown"> <option value="0" selected ="selected"> -Select- </option></select></td>
               <td class="header">Accessory</td>
                <td>
                    <select id="DDLGenAccessory" class="SDropDown">
                         <option value="0" selected ="selected"> -Select- </option>
                    </select></td>
            </tr>


            <tr>            
                <td class="header">Type</td>
                <td>
                    <select id="DDLGenType" class="SDropDown">
                         <option value="0" selected ="selected"> -Select- </option>
                    </select></td>
                <td class="header">Size</td>
                <td>
                    <select id="DDLGenSize" class="SDropDown">
                         <option value="0" selected ="selected"> -Select- </option>
                    </select></td>
                <td class="header">Colour  
                </td>

                <td>

                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                        <select id="DDLMGenColour" name="D2" style="width: 120px; border-radius: 3px;" size="1">
                        </select>
                        <input id="txtGenColour" type="text" placeholder="-Select-" />
                    </div>                    

                </td>
                <td class="header">Process</td>
                <td>
                    <select id="DDLGenProcess" class="SDropDown">
                         <option value="0" selected ="selected"> -Select- </option>
                    </select></td>
            </tr>

            <tr>
                
                <td class="header">UOM</td>
                <td>
                    <select id="DDLGenUOM" class="SDropDown">
                         <option value="0" selected ="selected"> -Select- </option>
                    </select></td>
                <td class="header">Purchase type</td>
                <td>
                    <select id="DDLGenImport" class="SDropDown">
                        <option value="0" selected ="selected"> -Select- </option>
                        <option value="1"> Import </option>
                        <option value="2" selected="selected"> Local </option>
                    </select></td>
                <td class="header"></td>
                 
            </tr>


        </table>
        <input type="hidden" id="EditRow" value=""  />
    </div>
</asp:Content>

