<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_BOM_Fabric_Default_Fabric_Default_New" CodeBehind="Fabric_Default_New.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../../../../css/BOM/BomFabricAndAcc.css" rel="stylesheet" />
    <script src="../../../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../../../JS/BOM/BOM_Fabric-5.7.js"></script>
    <link href="../../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="../../../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js"></script>
    <link href="../../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/MultiheaderGrid1.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/MultiheaderGrid2.css" rel="stylesheet" />

    <style type="text/css">
        .ui-dialog .ui-dialog-titlebar {
            padding: .0em 0em !important;
            position: relative !important;
        }

        #GridFabric tr {
            cursor: pointer !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HPIStyle_Fab_ID" />
        <input type="hidden" id="HCountReq" />
        <input type="hidden" id="HOldAvg" />
        <input type="hidden" id="HUpdateAvg" />
        <input type="hidden" id="HFinId" />
        <input type="hidden" id="HCompCode" />
        <input type="hidden" id="HStyle_Fab_Acc_ID" />
        <input type="hidden" id="HMatType" />
        <input type="hidden" id="HGridrowId" />
        <input type="hidden" id="HCUserName" />
        <input type="hidden" id="HUserName" />
        <input type="hidden" id="HCompName" />
        <input type="hidden" id="HStyleId" />
        <input type="hidden" id="HBuyerId" />
        <input type="hidden" id="HCurrentRowId" />
        <input type="hidden" id="HCurrentFabricRowId" />
        <input type="hidden" id="HStyle_ref_ID" />
        <input type="hidden" id="HLoseFlag" value="0" />

        <input type="hidden" id="HAllSelStyle_refId" value="" />
        <input type="hidden" id="HAllSelStyle_FabAccId" value="" />

        <input type="hidden" id="HImportPer" value="0" />
        <input type="hidden" id="HExportPer" value="0" />

        <input type="hidden" id="HSamePremises" value="1" />
        <input type="hidden" id="HReportType" value="0" />

        <table style="width: 980px;">
            <tr>
                <td>
                    <div style="width: 100%">
                        <div id="tabmenu">

                            <table style="width: 85%; padding-left: 15px;">
                                <tr>
                                    <td style="width: 46px; font-weight: bold; font-family: Calibri; font-size: 13px;">Buyer:-</td>
                                    <td style="width: auto; float: left">
                                        <label id="lblBuyer" class="lblbindvalue"></label>
                                    </td>
                                    <td style="width: 38px; font-weight: bold; font-family: Calibri; font-size: 13px;">Style:-</td>
                                    <td style="width: auto; float: left">
                                        <label id="lblStyle" class="lblbindvalue"></label>
                                    </td>
                                    <td style="width: 80px; font-weight: bold; font-family: Calibri; font-size: 13px;">Key Number:-</td>
                                    <td style="width: 60px; float: left">
                                        <label id="lblKeynumber" class="lblbindvalue"></label>
                                    </td>
                                    <td style="width: 68px; font-weight: bold; font-family: Calibri; font-size: 13px;">Order Qty:-</td>
                                    <td style="width: 60px; float: left">
                                        <label id="lblOrderQty" class="lblbindvalue"></label>
                                    </td>
                                    <td style="width: 61px; font-weight: bold; font-family: Calibri; font-size: 13px;">Currency:-</td>
                                    <td style="width: 60px; float: left">
                                        <label id="lblCurrence" class="lblbindvalue"></label>
                                    </td>
                                </tr>
                            </table>

                            <ul id="nav">
                                <li class="tab-links" id="liFabric"><a class="active">Fabric</a></li>
                                <li class="tab-links" id="liAccessory"><a>Accessory</a></li>
                                <li style="float: right; padding-right: 5px;">


                                    <input type="button" value="Preview" id="btnPreview" class="Btn" />
                                    <div class="dropdown-content" id="DvMenu" onmouseout="MoseOutMenubar(event)" style="height: 85px; margin-left: 0px">
                                        <a class="Menu" id="Aboth" href="javascript:void(0)">Both</a>
                                        <a class="Menu" id="AFabric" href="javascript:void(0)">Fabric</a>
                                        <a class="Menu" id="AAccessory" href="javascript:void(0)">Accessory</a>
                                    </div>
                                    <input type="button" value="Import" id="_BtnImport" class="Btn" style="display: none" />
                                    <input type="button" value="Export" id="_BtnExport" class="Btn" style="display: none" />
                                    <input type="button" value="Add New" class="Btn" id="AddNew" />
                                    <input type="button" value="FinalSave" class="Btn" id="BtnFinalSave" />
                                </li>
                                <li></li>
                            </ul>
                            <div id="tab-content">
                                <div id="tab1" style="height: 100%;">
                                    <table id="GridFabric"></table>
                                    <div id="GridFabricPagging"></div>
                                </div>
                                <div id="tab2" style="height: 100%;">
                                    <table id="GridAccessory"></table>
                                    <div id="GridAccessoryPagging"></div>
                                </div>
                            </div>
                        </div>
                        <div style="height: 35px;">
                        </div>
                        <%--display: none--%>
                        <table id="FabricDetailTable" class="table2" style="width: 983px;" cellspacing="0" cellpadding="0">
                            <tr>
                                <td colspan="6" style="height: 20px">
                                    <label style="font-size: 15px; font-weight: bold">Fabric Detail </label>
                                    <div style="float: right">
                                        <span>
                                            <input type="button" id="btnCopyRow" value="Copy" class="Btn1" style="display: none" />
                                        </span>

                                        <span>
                                            <input type="button" id="btnReset" value="Reset" class="Btn1" />
                                        </span>
                                        <span>
                                            <input type="button" id="btnDelete" value="Delete" class="Btn1" />
                                        </span>
                                        <span>
                                            <input type="button" id="BtnAdd" value="Add" class="Btn1" />
                                        </span>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Fabric/UOM <font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 230px; float: left">
                                        <select id="DDLFabric" style="width: 230px;" tabindex="1">
                                        </select>
                                    </div>
                                    <div class="select-editable" style="width: 50px; float: left">
                                        <select id="DDLCUOM" style="width: 50px;" tabindex="2">
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Sample Cutt. Avg <font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt" style="width: 129px; text-align: right" tabindex="11" id="txtSampleCuttAvg" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    <a id="LnkCadMarker" href="javascript:void(0)">Cad Marker</a>
                                    <br />
                                    <label id="lblConsumptionRequest" style="color: red; font-weight: bold;"></label>
                                </td>
                                <td class="FabricDetailtd">Total Required</td>
                                <td class="FabricDetailtd" style="text-align: right; padding-right: 2px"><a id="atotalReq" href="javascript:void(0)">
                                    <label id="lbltotReq">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Print</td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 260px;">
                                        <select id="DDLPrint" style="width: 280px;" tabindex="3">
                                        </select>
                                        <input type="text" id="TxtPrint" style="width: 260px;" value="-Select-"
                                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                    </div>


                                </td>
                                <td class="FabricDetailtd">Production Avg (After PP)<%--<font color="red" size="3"><b>*</b></font>--%></td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt" id="txtProdAvgAfterPP" tabindex="12" style="width: 129px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    <a id="LnkProdAvg" href="javascript:void(0)">View</a>
                                </td>
                                <td class="FabricDetailtd">Requisition Raised</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aReqRaised" href="javascript:void(0)">
                                    <label id="lblReqRaised">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Color</td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 260px;">
                                        <select id="DDLColour" style="width: 280px;" tabindex="4">
                                        </select>
                                        <input type="text" id="TxtColour" style="width: 260px;" value="-Select-"
                                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                    </div>


                                    <%--                        <div class="select-editable" style="width: 130px; float: left">
                            <select id="DDLColour" style="width: 130px;">
                            </select>
                        </div>--%>
                                </td>
                                <td class="FabricDetailtd">FinalAvg.</td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt" id="FinalAvg" tabindex="13" style="width: 129px; text-align: right" disabled="disabled" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    <input type="text" class="inputtxt" id="txt_SampleAvg" style="width: 129px; display: none; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    <a id="LnkFAvg" href="javascript:void(0)">View</a>
                                </td>
                                <td class="FabricDetailtd">Requisition Bal</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aReqBal">
                                    <label id="lblReqBal">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Quality/ Cuttable Width/GreyW. <span id="SpnQuality"><font color="red" size="3"><b>*</b></font></span></td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 176px; float: left">
                                        <select id="DDLQuality" style="width: 176px;" tabindex="5">
                                        </select>
                                    </div>
                                    <div class="select-editable" style="width: 50px; float: left">
                                        <select id="DDLWidth" style="width: 50px;" tabindex="6">
                                        </select>
                                    </div>
                                    <div class="select-editable" style="width: 50px; float: left">
                                        <select id="DDLGreyWidth" style="width: 50px;" tabindex="7">
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Process Type <font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLProcessType" style="width: 130px;" tabindex="14">
                                            <%--<option value="0">-Select-</option>--%>
                                            <option value="0" disabled="disabled">Process</option>
                                            <option value="1">Grey</option>
                                            <option value="2" selected="selected">Process With Fab</option>
                                        </select>
                                    </div>

                                </td>
                                <td class="FabricDetailtd">Po Raised</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aPoRaised" href="javascript:void(0)">
                                    <label id="lblPOraised">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Fabric Type/Fin. Width</td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 230px; float: left">
                                        <select id="DDLFabricType" style="width: 230px;" tabindex="8">
                                            <option value="0">-Select-</option>
                                            <option value="Main">Main</option>
                                            <option value="Linning">Linning</option>
                                            <option value="Other Fabric">Other Fabric</option>
                                        </select>
                                    </div>
                                    <div class="select-editable" style="width: 50px; float: left">
                                        <select id="DDLFFin_Width" style="width: 50px;" tabindex="9">
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Process <span id="SpnProcess" hidden="hidden"><font color="red" size="3"><b>*</b></font></span></td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLProcess" style="width: 130px;" tabindex="15">
                                        </select>
                                    </div>
                                    <a id="LnkProcessList" href="javascript:void(0)">Process</a>
                                </td>
                                <td class="FabricDetailtd">Po to be made 	</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aPotobemade">
                                    <label id="lblPOtobemade">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Purchase Type/UOM <font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLPurchaseType" style="width: 130px;" tabindex="9">
                                            <option value="1">Import</option>
                                            <option value="2" selected="selected">Local</option>
                                        </select>
                                    </div>
                                    <div class="select-editable" style="width: 98px; float: left">
                                        <select id="DDLPUOM" style="width: 98px;">
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Required For <font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLReqFor" style="width: 130px;" tabindex="16">
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Material Recieved 	</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aMaterialRecieved" href="javascript:void(0)">
                                    <label id="lblMatRec">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Rate</td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt cRate" id="TxtRate" style="width: 129px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    <input id="btnRequestRate" type="button" class="cRate Btn1" value="Request Rate" title="Request Rate to Purchase Department" />
                                </td>
                                <td class="FabricDetailtd">RIH Type/RIH Days</td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 75px; float: left">
                                        <select id="DDLRIHType" style="width: 75px;" tabindex="17">
                                            <option value="Before">Before</option>
                                            <option value="After">After</option>
                                        </select>
                                    </div>
                                    <input type="text" class="inputtxt" tabindex="18" style="width: 50px; text-align: right" id="txtRIHDays" onkeypress="return restrictInput(this, event, integerOnly);" />
                                </td>
                                <td class="FabricDetailtd">Material Balance</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aMaterialBalance">
                                    <label id="lblMatBal">0</label></a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">GSM Range</td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt" id="txtremark" style="width: 232px; display: none;" tabindex="10" />
                                    <input type="text" class="inputtxt" style="width: 50px; text-align: right" id="txtGSM_Start" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    -
                                    <input type="text" class="inputtxt" style="width: 50px; text-align: right" id="txtGSM_End" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    Marker Wastage
                                    <input type="text" class="inputtxt" style="width: 50px; text-align: right" id="txtb_mrk_wst" onkeypress="return restrictInput(this, event, integerOnly);" />
                                </td>
                                <td class="FabricDetailtd">Lab Test Required</td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLLab_Test" style="width: 130px;" tabindex="9">
                                            <option value="YES" selected="selected">YES</option>
                                            <option value="NO">NO</option>
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">&nbsp;</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Fabric Content</td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt" id="txtFabricContent" style="width: 232px;" tabindex="10" /></td>
                                <td class="FabricDetailtd">Textured/Non-Textured</td>
                                <td class="FabricDetailtd">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLTexturedType" style="width: 130px;" tabindex="9">
                                            <option value="NON-TEXTURED" selected="selected">NON-TEXTURED</option>
                                            <option value="TEXTURED">TEXTURED</option>
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px">&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="6" style="padding-left: 3px; font: 11px Arial,Helvetica,sans-serif; height: 23px;">
                                    <span id="spn_SizeBreakup">
                                        <input type="checkbox" id="ChkSizeBreakup" />
                                        Size Breakup</span>
                                    <input type="checkbox" id="ChkFabaccBreakup" />
                                    Breakup 
                                    <input type="checkbox" id="ChkPrint" />
                                    Print Req
                                    <input type="checkbox" id="ChkColor" />
                                    Color Req
                                </td>
                            </tr>
                        </table>
                        <div style="height: 10px">
                        </div>
                        <div style="margin-left: 0px; width: 980px;">
                            <div id="SizebreakUp" style="display: none">
                                <table>
                                    <tr>
                                        <td><b>Size Breakup</b></td>
                                        <td>
                                            <div class="select-editable" style="width: 130px;" id="HeadSizename" hidden="hidden">
                                                <select id="DDLSizeName" style="width: 130px">
                                                    <option value="0">-Select-</option>
                                                </select>
                                            </div>
                                        </td>
                                    </tr>
                                </table>

                                <table id="GrdSizeBreakup"></table>
                                <div id="GrdSizeBreakupPagging"></div>
                            </div>

                            <table id="GridBreakup" class="Breabkupp" cellspacing="0" cellpadding="0" style="width: 983px; display: none">
                                <tr>
                                    <td style="border: 1px none !important;"><b>Breakup</b></td>
                                </tr>
                                <tr>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Colour</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Print</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Country</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Po No.</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Item Description</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Style</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">EDP No.(Qty) </td>
                                </tr>
                                <tr>
                                    <td style="width: 150px">
                                        <div id="DivColour" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>
                                    <td style="width: 150px">
                                        <div id="DivPrint" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>
                                    <td style="width: 100px">
                                        <div id="DivCountry" style="width: 100px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>
                                    <td style="width: 100px">
                                        <div id="DivPoNo" style="width: 100px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>
                                    <td style="width: 100px">
                                        <div id="DivItemDescription" style="width: 100px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>
                                    <td style="width: 150px">
                                        <div id="DivStyle" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>
                                    <td style="width: 160px">
                                        <div id="DivEDPNo" style="width: 160px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>
                                </tr>
                            </table>

                        </div>
                        <div id="ProAvg" style="width: 950px; display: none">
                            <table>
                                <tr>
                                    <td colspan="6">
                                        <table id="ProductionAvg">
                                        </table>
                                        <div id="ProductionAvgPagging"></div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="5" style="text-align: right; font: 11px Arial,Helvetica,sans-serif;">Total Qty:
                                    </td>
                                    <td style="text-align: right; font: 11px Arial,Helvetica,sans-serif;">
                                        <label id="lblTotalQty">0</label>
                                    </td>

                                </tr>
                                <tr>
                                    <td colspan="5" style="text-align: right; font: 11px Arial,Helvetica,sans-serif;">Mean Avg:
                                    </td>
                                    <td style="text-align: right; font: 11px Arial,Helvetica,sans-serif;">
                                        <label id="lblMEanAvg">0</label>
                                    </td>

                                </tr>
                            </table>
                        </div>
                        <div id="DivFinalAvg" style="width: 950px; display: none">
                            <table>
                                <tr>
                                    <td colspan="6">
                                        <table id="GridFinalAvg">
                                        </table>
                                        <div id="GridFinalAvgPagging"></div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div style="padding-top: 10px;">
                        </div>
                    </div>

                    <div id="ConfirmDialog" title="" style="display: none">
                        <label id="LblConfirm">Are you sure to Delete ?</label>

                    </div>
                    <div id="wait">
                        <div>
                            <br />
                            <br />

                            <img src='/images/updateProgress.gif' />
                            <br />
                            Please Wait While Loading Data ...
                        </div>
                    </div>
                </td>
            </tr>
        </table>


        <div id="DVExportData" title="" style="display: none">
            <table style="font-family: Calibri; font-size: 12px; width: 100%">
                <tr>
                    <td>Buyer</td>
                    <td>
                        <div id="BuyerHideShow">
                            <input type="hidden" id="HAllSelBuyerId" />
                            <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                <select id="_DDLBuyer" name="D2" style="width: 120px; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="_txtBuyer" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>
                            <div id="DDL_Buyer" class="CBuyer" style="width: auto; height: auto; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="DVBuyer" style="width: auto; min-width: 120px; min-height: 150px; max-height: 200px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; border: 1px solid gray; background-color: white">
                                    <input id="ChkBuyerSelAll" onchange="CheckedBuyerAll();" type="checkbox" />
                                    Select All<br />
                                </div>
                            </div>
                        </div>

                    </td>
                    <td>Style</td>
                    <td>
                        <div id="StyeHideShow">
                            <input type="hidden" id="HAllSelStyleId" />
                            <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                <select id="_DDLStyle" name="D2" style="width: 120px; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="_txtStyle" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />

                            </div>
                            <div id="DDL_Style" class="CBuyer" style="width: auto; height: auto; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="DVStyle" style="width: 180px; min-width: 120px; min-height: 150px; max-height: 200px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; border: 1px solid gray; background-color: white">
                                    <input id="ChkStyleSelAll" onchange="CheckedStyleAll();" type="checkbox" />
                                    Select All<br />
                                </div>
                            </div>
                        </div>


                    </td>
                    <td>Key Number</td>
                    <td>
                        <div id="KeyNoHideShow">
                            <input type="hidden" id="HAllSelKey_Number" />
                            <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                                <select id="_DDLKey_Number" name="D2" style="width: 120px; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="_txtKey_Number" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>
                            <div id="DDL_Key_Number" class="CBuyer" style="width: auto; height: auto; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="DVKey_Number" style="width: 120px; min-width: 120px; min-height: 150px; max-height: 200px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; border: 1px solid gray; background-color: white">
                                    <input id="ChkKeyNumberSelAll" onchange="ChkKey_numberSelAll();" type="checkbox" />
                                    Select All<br />
                                </div>
                            </div>
                        </div>

                    </td>
                    <td>
                        <input type="button" id="BtnShowBom" class="Btn1" value="Show" />

                        <input type="button" id="BtnExport" class="Btn1" value="Export" />
                    </td>
                </tr>
                <tr>
                    <td colspan="7">
                        <table id="GrdImportableItem"></table>
                    </td>
                </tr>

            </table>
        </div>


        <div id="ImportRecordAccepatble" title="" style="display: none; font-family: Calibri; font-size: 12px;" align="center">
            How many times Repeat row: 
            <input type="text" id="TxtNoOfTimerepeat" value="1" class="textNumeric" onkeypress="return restrictInput(this, event, integerOnly);" style="width: 40px;" />

        </div>

        <div id="DvProcessList">
            <table id="GrdProcessList"></table>
        </div>

    </form>
</body>
</html>
