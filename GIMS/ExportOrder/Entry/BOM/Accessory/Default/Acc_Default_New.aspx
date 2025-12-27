<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_BOM_Accessory_Default_Accessory_Default_New" CodeBehind="Acc_Default_New.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="/css/BOM/BomFabricAndAcc.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/BOM/BOM_Accessory-10.9.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/MultiheaderGrid1.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/MultiheaderGrid2.css" rel="stylesheet" />

<%--    <script src="/JS/API/Accessory_Js.js"></script>
    <script src="/JS/API/AccSize_Js.js"></script>
    <script src="/JS/API/Colour_Js.js"></script>

    <script src="/JS/API/AccType_Js.js"></script>--%>
        <script src="/JS/API/GetSetJQXCombo.js"></script>
        <script type="text/jscript">
        document.write('<script src="/JS/API/Accessory_Js.js?dev=' + Math.floor(Math.random() * 100) + '"\><\/script>');
        document.write('<script src="/JS/API/AccSize_Js.js?dev=' + Math.floor(Math.random() * 100) + '"\><\/script>');
        document.write('<script src="/JS/API/Colour_Js.js?dev=' + Math.floor(Math.random() * 100) + '"\><\/script>');
        document.write('<script src="/JS/API/AccType_Js.js?dev=' + Math.floor(Math.random() * 100) + '"\><\/script>');
    
    </script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <style type="text/css">
        .auto-style1 {
            font: 11px Arial,Helvetica,sans-serif;
            height: 28px;
            padding-left: 3px;
        }

        .auto-style2 {
            padding-left: 3px;
            font: 11px Arial,Helvetica,sans-serif;
            width: 50px;
            height: 28px;
        }

        .select-editableG {
            position: relative;
            background-color: white;
            border: 1px solid #D1C7AC;
            width: 57px;
            height: 18px;
            height: 17px;
        }

            .select-editableG select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 12px;
                border: none;
                width: 60px;
                font-family: Calibri;
                margin: 0;
                height: 17px;
            }

            .select-editableG input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 41px;
                padding: 1px;
                font-size: 12px;
                border: none;
                height: 15px;
            }

                .select-editableG select:focus, .select-editableG input:focus {
                    outline: none;
                }



        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #CCC;
            width: 120px;
            height: 18px;
            height: 24px;
        }



            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 14px;
                border: none;
                width: 120px;
                margin: 0;
                height: 24px;
            }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 99px;
                padding: 1px;
                font-size: 12px;
                border: none;
                height: 22px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }


        #jqgh_GridAccessory_consumption, #jqgh_GridAccessory_consumption_on {
            text-align: right !important;
        }

        .ui-dialog .ui-dialog-titlebar {
            padding: .0em 0em !important;
            position: relative !important;
        }

        #GridAccessory tr {
            cursor: pointer !important;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HApiURL" />
        <input type="hidden" id="HCountReq" />
        <input type="hidden" id="HOldConsumptionOn" />
        <input type="hidden" id="HOldConsumption" />

        <input type="hidden" id="HFinId" />
        <input type="hidden" id="HCompCode" />
        <input type="hidden" id="HStyle_Fab_Acc_ID" />
        <input type="hidden" id="HMatType" />
        <input type="hidden" id="HGridrowId" />
        <input type="hidden" id="HCUserName" />
        <input type="hidden" id="HUserName" />
        <input type="hidden" id="HCompName" />
        <input type="hidden" id="HStyleId" />
        <input type="hidden" id="HCurrentRowId" />
        <input type="hidden" id="HCurrentFabricRowId" />
        <input type="hidden" id="HStyle_ref_ID" />
        <input type="hidden" id="HBuyerId" />
        <input type="hidden" id="HLoseFlag" value="0" />
        <input type="hidden" id="HAllSelStyle_refId" value="" />
        <input type="hidden" id="HAllSelStyle_FabAccId" value="" />

        <input type="hidden" id="HUpdateAvg" value="0" />
        <input type="hidden" id="HImportPer" value="0" />
        <input type="hidden" id="HExportPer" value="0" />

        <input type="hidden" id="HSamePremises" value="1" />
        <input type="hidden" id="HReportType" value="0" />
        <input type="hidden" id="HMaxAvg" value="10000" />
        <table style="width: 980px;">
            <tr>
                <td>
                    <div style="width: 100%">
                        <div id="tabmenu">

                            <table style="width: 95%;">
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
                                <li class="tab-links" id="liFabric"><a>Fabric</a></li>
                                <li class="tab-links" id="liAccessory"><a class="active">Accessory</a></li>
                                <li style="float: right; padding-right: 6px;">

                                    <input type="button" value="Emb. Calc" class="Btn" id="BtnEmbCal" />

                                    <input type="button" value="Preview" id="btnPreview" class="Btn" />
                                    <div class="dropdown-content" id="DvMenu" onmouseout="MoseOutMenubar(event)" style="height: 85px; margin-left: 0px;">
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
                                    <table id="GridAccessory"></table>
                                    <div id="GridAccessoryPagging"></div>


                                </div>
                                <div id="tab2" style="height: 100%;">
                                </div>
                            </div>
                        </div>

                        <div style="height: 35px;">
                        </div>
                        <table id="FabricDetailTable" class="table2" style="width: 983px; margin-left: 0px; display: none;" cellspacing="0" cellpadding="0">
                            <tr>
                                <td colspan="6" style="height: 33px">
                                    <label style="font-size: 15px; font-weight: bold">
                                        Accessory Detail
                                    </label>
                                    &nbsp;<div style="float: right">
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
                                            <input type="button" id="BtnAdd" value="Add" class="Btn1" tabindex="16" />
                                        </span>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style1">Accessory/UOM  <font color="red" size="3"><b>*</b></font></td>
                                <td class="auto-style1">
                                    <div class="select-editable" style="width: 230px; float: left">
                                        <select id="DDLAccessory" style="width: 230px;" tabindex="1">
                                        </select>
                                    </div>
                                    <div class="select-editable" style="width: 50px; float: left">
                                        <select id="DDLCUOM" style="width: 50px;" tabindex="2">
                                        </select>
                                    </div>
                                </td>
                                <td class="auto-style1">FinalAvg.</td>
                                <td class="auto-style1">
                                    <input type="text" class="inputtxt" id="FinalAvg" style="width: 129px; text-align: right" disabled="disabled" onkeypress="return restrictInput(this, event, integerOnly);" /></td>
                                <td class="auto-style1">Total Required</td>
                                <td class="auto-style2" style="text-align: right; padding-right: 2px">
                                    <a id="atotalReq" href="javascript:void(0)">
                                        <label id="lbltotReq">0</label>
                                    </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Type</td>
                                <td class="FabricBindTD">
                                    <%--    <div class="select-editable" style="width: 112px;">
                                        <select id="DDLType" style="width: 130px;" tabindex="3" >
                                        </select>
                                        <input type="text" id="TxtType" value="-Select-"
                                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                    </div>--%>
                                    <div id='dv_Type' tabindex="3">
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Rate</td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt cRate" id="TxtRate" style="width: 129px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    <input id="btnRequestRate" type="button" class="cRate Btn1" value="Request Rate" title="Request Rate to Purchase Department" />
                                </td>
                                <td class="FabricDetailtd">Requisition Raised</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px">
                                    <a id="aReqRaised" href="javascript:void(0);">
                                        <label id="lblReqRaised">0</label>
                                    </a>
                                </td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Size  <%--<span id="SpnSize"><font color="red" size="3"><b>*</b></font></span>--%></td>
                                <td class="FabricBindTD">

                                    <%--        <div class="select-editable" style="width: 112px;">
                                        <select id="DDLSize" style="width: 130px;" tabindex="4" >
                                        </select>
                                        <input type="text" id="TxtSize" value="-Select-"
                                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                    </div>--%>

                                    <div id='dv_Size' tabindex="4">
                                    </div>

                                </td>
                                <td class="FabricDetailtd">Process</td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLProcess" style="width: 130px;" tabindex="9">
                                            <option selected="selected" value="No">No</option>
                                            <option value="Yes">Yes</option>
                                        </select>
                                    </div>
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLProcessType" style="width: 130px;" tabindex="10">
                                            <option selected="selected" value="0">-Select-</option>
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Requisition Bal</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aReqBal">
                                    <label id="lblReqBal">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Color</td>
                                <td class="FabricBindTD">
                                    <%--   <div class="select-editable" style="width: 112px;">
                                        <select id="DDLColour" style="width: 130px;" tabindex="5">
                                        </select>
                                        <input type="text" id="TxtColour" value="-Select-"
                                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                    </div>--%>

                                    <div id='dv_Colour' tabindex="5">
                                    </div>

                                </td>
                                <td class="FabricDetailtd">Required For <font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLReqFor" style="width: 130px;" tabindex="11">
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Po Raised</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aPoRaised" href="javascript:void(0)">
                                    <label id="lblPOraised">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Consumption On (PCS) <font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt" id="TxtConsumptionOn" tabindex="6" style="width: 80px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    <input id="btnShrinkage" type="button" value="Add Shrinkage" title="Shrinkage" class="Btn1" />
                                    <label id="lblShrinkage" ></label>
                                    <input type="hidden" id="hdCad_MasterId" />
                                </td>
                                <td class="FabricDetailtd">RIH Type/RIH Days</td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 75px; float: left">
                                        <select id="DDLRIHType" style="width: 75px;" tabindex="12">
                                            <option value="Before">Before</option>
                                            <option value="After">After</option>
                                        </select>
                                    </div>
                                    <input type="text" class="inputtxt" style="width: 50px; text-align: right" id="txtRIHDays" tabindex="13" onkeypress="return restrictInput(this, event, integerOnly);" />

                                </td>
                                <td class="FabricDetailtd">Po to be made 	</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aPotobemade">
                                    <label id="lblPOtobemade">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Purchase Consumption(Avg.)<font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt" id="TxtConsumption" tabindex="7" style="width: 80px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    
                                    <input id="btnTagCalculation" type="button" value="Tagging" title="Thread Calculation Tagging" class="Btn1 Tagging" />
                                    <label id="lblThreadCalType" class="Tagging" ></label>
                                    <input id="hdTagAvg" type="hidden" />
                                    <br />
                                     <label id="lblConsumptionRequest" style="color:red;font-weight:bold;" ></label>
                                </td>
                                <td class="FabricDetailtd">Purchase Type/UOM <font color="red" size="3"><b>*</b></font></td>
                                <td class="FabricBindTD">
                                    <div class="select-editable" style="width: 130px; float: left">
                                        <select id="DDLPurchaseType" style="width: 130px;" tabindex="14">
                                            <option value="1">Import</option>
                                            <option value="2" selected="selected">Local</option>
                                        </select>
                                    </div>
                                    <div class="select-editable" style="width: 98px; float: left">
                                        <select id="DDLPUOM" style="width: 98px;" tabindex="15">
                                        </select>
                                    </div>
                                </td>
                                <td class="FabricDetailtd">Material Recieved 	</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aMaterialRecieved" href="javascript:void(0)">
                                    <label id="lblMatRec">0</label>
                                </a></td>
                            </tr>
                            <tr>
                                <td class="FabricDetailtd">Remarks</td>
                                <td class="FabricBindTD">
                                    <input type="text" class="inputtxt" id="txtremark" style="width: 280px;" tabindex="8" /></td>
                                <td class="FabricDetailtd"><span id="TDThreadHead" style="display: none">Thread Type</span></td>
                                <td class="FabricBindTD">
                                    <span id="TDThreadType" style="display: none">
                                        <div class="select-editable" style="width: 130px; float: left">
                                            <select id="DDLThreadType">
                                                <option value="0"></option>
                                                <option value="1">Over Lock Thread</option>
                                                <option value="2">Stitching Thread</option>
                                                <option value="3">Over Lock & Stitching Thread</option>
                                                <option value="4">Tassel Making</option>
                                                <option value="5">Emb. Thread</option>
                                            </select>
                                        </div>
                                    </span>
                                </td>

                                <td class="FabricDetailtd">Material Balance</td>
                                <td class="FabricBindTD" style="width: 50px; text-align: right; padding-right: 2px"><a id="aMaterialBalance">
                                    <label id="lblMatBal">0</label></a></td>
                            </tr>
                            <tr>
                                <td colspan="6" style="padding-left: 3px; font: 11px Arial,Helvetica,sans-serif; height: 23px;">

                                    <span id="spn_SizeBreakup">
                                        <input type="checkbox" id="ChkSizeBreakup" />
                                        Size Breakup</span>

                                    <input type="checkbox" id="ChkFabaccBreakup" />
                                    Breakup                        
                        <input type="checkbox" id="ChkColor" />
                                    Color Req
                                </td>
                            </tr>
                        </table>
                        <div style="height: 10px">
                        </div>
                        <div style="margin-left: 0px; width: 990px">
                            <div id="SizebreakUp" style="display: none">
                                <table>
                                    <tr>
                                        <td><b>Size Breakup</b></td>
                                        <td>
                                            <div class="select-editable" id="HeadSizename" style="width: 130px;" hidden="">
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
                                <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Store</td>
                                <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Style</td>
                                <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">EDP No.(Qty) </td>
                            </tr>
                            <tr>
                                <%--<td style="width: 150px">
                                    <div id="DivColour" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 150px">
                                    <div id="DivPrint" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 150px">
                                    <div id="DivCountry" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 150px">
                                    <div id="DivPoNo" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 150px">
                                    <div id="DivItemDescription" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 200px">
                                    <div id="DivEDPNo" style="width: 200px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>--%>

                                <td style="width: 150px">
                                    <div id="DivColour" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 100px">
                                    <div id="DivPrint" style="width: 150px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 100px">
                                    <div id="DivCountry" style="width: 80px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 100px">
                                    <div id="DivPoNo" style="width: 80px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 100px">
                                    <div id="DivItemDescription" style="width: 80px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 100px">
                                    <div id="DivStore" style="width: 100px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 140px">
                                    <div id="DivStyle" style="width: 120px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>
                                <td style="width: 120px">
                                    <div id="DivEDPNo" style="width: 160px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                </td>

                            </tr>
                        </table>

                    </div>
                </td>
            </tr>
        </table>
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
        <div style="height: 30px;">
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

        <div id="DVExportData" title="" style="display: none">
            <table style="font-family: Calibri; font-size: 12px; width: 100%">
                <tr>
                    <td>Buyer</td>
                    <td>
                        <div id="BuyerHideShow">
                            <input type="hidden" id="HAllSelBuyerId" />
                            <div class="select-editable" style="width: 118px; border-radius: 3px;">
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
                            <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                <select id="_DDLStyle" name="D2" style="width: 120px; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="_txtStyle" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>
                            <div id="DDL_Style" class="CBuyer" style="width: auto; height: auto; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="DVStyle" style="width: auto; min-width: 120px; min-height: 150px; max-height: 200px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; border: 1px solid gray; background-color: white">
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
                            <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                <select id="_DDLKey_Number" name="D2" style="width: 120px; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="_txtKey_Number" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>
                            <div id="DDL_Key_Number" class="CBuyer" style="width: auto; height: auto; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                <div id="DVKey_Number" style="width: auto; min-width: 120px; min-height: 150px; max-height: 200px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px; border: 1px solid gray; background-color: white">
                                    <input id="ChkKeyNumberSelAll" onchange="ChkKey_numberSelAll();" type="checkbox" />
                                    Select All<br />
                                </div>
                            </div>
                        </div>

                        <%--                        <select id="_DDLKey_Number" style="min-width: 150px; height: 22px; min-height: 22px;">
                        </select>--%>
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

        <div id="DVThreadCalc" style="display:none;">
            <table>
                <tr>
                    <td>
                        <input id="btnTagCal" type="button" style="float:right" class="Btn1" value="Tag" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table id="Grd_ThreadCalculation"></table>
                        <div id="pager"></div>
                    </td>
                </tr>
            </table>

        </div>

    </form>
</body>
</html>
