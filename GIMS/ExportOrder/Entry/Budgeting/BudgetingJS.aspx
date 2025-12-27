<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_OrderBreakup" CodeFile="BudgetingJS.aspx.cs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title></title>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/Budgeting_js/Budgeting-7.3.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/css/Budgeting_Css/Budgeting_css.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/Date.js"></script>
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxmenu.js"></script>

    <script src="/JS/API/Party_Js.js"></script>
    <script src="/JS/API/ExportOrder.js"></script>
    <script src="/JS/API/Style_Js.js"></script>

    <style>
        .Col1Headtext {
            width: 135px !important;
            font-family: Tahoma;
            font-size: 9px;
            font-weight: bold;
        }

        .vertical-text {
            transform: rotate(270deg);
            transform-origin: left top 0;
            margin-top: 55px;
            /*font-family: Tahoma;
                font-size: 15px;
                font-weight: bold;*/
            width: 111px;
            position: absolute;
        }

        .DivBreakUp {
            font: 11px Arial,Helvetica,sans-serif;
            padding-left: 2px;
        }

        .ui-jqgrid tr.jqgrow td {
            cursor: pointer !important;
        }

        .jqx-widget-header {
            -moz-box-sizing: content-box;
            box-sizing: content-box;
            -ms-touch-action: none;
            -moz-background-clip: padding;
            -webkit-text-size-adjust: none;
            background-clip: padding-box;
            -webkit-background-clip: padding-box;
            -webkit-tap-highlight-color: rgba(0,0,0,0);
            border-color: #c5c5c5;
            background: #00a2e8;
        }

        /*.jqx-widget {
            color: white;
        }*/
    </style>

</head>

<body>
    <form id="form1" runat="server">

        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="HKey_Number" />
        <input type="hidden" id="HMatType" />
        <input type="hidden" id="HPCDDays" />
        <input type="hidden" id="HCheckHoliday" />
        <input type="hidden" id="HBuyerMaxRate" />
        <input type="hidden" id="HProdQty" />
        <input type="hidden" id="HActQuantity" />
        <input type="hidden" id="HSelectedRow" />
        <input type="hidden" id="HSewingCost" />
        <input type="hidden" id="HStyle" />
        <input type="hidden" id="HT_FOB" />
        <input type="hidden" id="HFabric_Cost" />
        <input type="hidden" id="HAccessory_Cost" />
        <input type="hidden" id="HProduction_Cost" />
        <input type="hidden" id="HSEGMENTS" />
        <input type="hidden" id="HOther_Cost" />
        <input type="hidden" id="HSelectedRowdetail" />
        <input type="hidden" id="HOldProcess" />
        <input type="hidden" id="HBrk_Avg_rate" />

        <input type="hidden" id="HCompany" />
        <input type="hidden" id="HFactory" />
        <input type="hidden" id="HUsername" />
        <input type="hidden" id="HCompname" />
        <input type="hidden" id="HLoseFlag" value="0" />

        <input type="hidden" id="HAccFlag" value="0" />
        <input type="hidden" id="HFabFlag" value="0" />
        <input type="hidden" id="HProdFlag" value="0" />
        <input type="hidden" id="HOtherFlag" value="0" />


        <input type="hidden" id="HT_FRate" />
        <input type="hidden" id="HT_ARate" />
        <input type="hidden" id="HT_PRate" />
        <input type="hidden" id="HT_ORate" />
        <input type="hidden" id="HGroupType" />
        <input type="hidden" id="HBudGroup_Prod" />
        <input type="hidden" id="HAccessoryGroup" />
        <input type="hidden" id="HPOLockPer" />
        <input type="hidden" id="HExtraQtyLock" />
        <input type="hidden" id="HStyle_Category" />

        <div style="padding-left: 0px; width: 96px;">
            <table style="width: 950px;">
                <tr>
                    <td>

                        <table style="width: 100%;">
                            <tr>
                                <td style="font-size: smaller; text-align: Left; width: 160px"><b>Key Number:-</b>
                                    <label id="LblKey_number"></label>
                                </td>
                                <td style="font-size: smaller; text-align: Left; width: 250px"><b>Buyer:- </b>
                                    <label id="LblBuyerName"></label>
                                </td>
                                <td style="font-size: smaller; text-align: Left; width: 200px"><b>Style:- </b>
                                    <label id="LblStyle"></label>
                                </td>
                                <td style="font-size: smaller; text-align: Left; width: 150px"><b>Currency:-</b>
                                    <label id="LblCurrencyType"></label>
                                </td>
                                <td style="font-size: smaller; text-align: Left; width: 170px" colspan="2"><b>Order Qty:-</b>
                                    <label id="LblorderQty"></label>
                                    <label id="LblOrderType"></label>
                                </td>
                                <%--<td style="font-size: smaller; text-align: right; width: 170px; padding-right: 50px"></td>--%>
                            </tr>
                            <tr>

                                <td colspan="2">
                                    <ul id="nav">
                                        <li class="tab-links" id="liFabric"><a class="active">Fabric</a></li>
                                        <li class="tab-links" id="liAccessory"><a>Accessory</a></li>
                                        <li class="tab-links" id="liProduction"><a>Production</a></li>
                                        <li class="tab-links" id="liOther"><a>Other</a></li>
                                    </ul>
                                </td>

                                <td colspan="4" align="right">

                                    <input type="button" id="BtnImport" class="Button" value="Import" title="Import" />
                                    <input type="button" id="BTNAddEDp" class="Button" value="Add New" title="Add New" />
                                    <input type="button" id="BtnFinalSave" class="Button" value="Final Save" title="Final Save" />
                                    <input type="button" id="BtnShowPO" class="Button" value="Show Lock PO" title="Show Lock PO" />
                                    <div id='jqxBudReport' style="width: 70px; height: 23px; float: right; margin-left: 5px;">

                                        <input type="button" id="BtnViewBudReport" value="View" style="display: none;" class="btn" />
                                        <ul>
                                            <li>Report                       
                                                    <ul style='width: 100px;'>
                                                        <li onclick="OpenBudgetingReport(0)"><a href="javascript:void(0);">Summary</a></li>
                                                        <li onclick="OpenBudgetingReport(1)"><a href="javascript:void(0);">Detail</a></li>
                                                    </ul>
                                            </li>
                                        </ul>
                                    </div>
                                    <input type="button" id="BtnUpload" class="Button" value="Upload" title="Upload" />
                                </td>
                            </tr>
                        </table>
                    </td>


                </tr>
                <tr>
                    <td colspan="6">
                        <table id="GrdMainBudgeting"></table>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <section>
                            <table class="TbLPanel" border="1" cellpadding="0" cellspacing="0" style="border-collapse: collapse; border-color: #a6c9e2; display: none;">
                                <tr>
                                    <td style="font-size: smaller; text-align: right" colspan="9">
                                        <input type="button" id="BtnDelete" value="Delete" class="Button" title="Delete selected EDP" hidden="hidden" />
                                        <input type="button" id="BTNUpdate" value="Add" class="Button" title="Update record in bove grid" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Type <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col1HeadValue">
                                        <div class="select-editable" style="width: 120px; border-radius: 10px;">
                                            <select id="DDLMatType" class="dropdown" tabindex="4" disabled="disabled">
                                                <option value="0">-Select-</option>
                                                <option value="F">FABRIC</option>
                                                <option value="A">ACCESSORY</option>
                                                <option value="P">PRODUCTION</option>
                                                <option value="O">OTHER</option>
                                            </select>
                                        </div>
                                    </td>
                                    <td rowspan="6" style="width: 50px; font-family: 'Times New Roman'; font-size: 14px;">
                                        <div class="vertical-text">
                                            B U D G E T I N G
                                        </div>
                                        <%--                 <span> B </span>
                                       <span> U </span>
                                       <span> D </span>
                                       <span> G </span>
                                       <span> E </span>
                                       <span> T </span>
                                       <span> I </span>
                                       <span> G </span>--%>
                                        <%--        <h5>
                                       <span> B </span>
                                       <span> U </span>
                                       <span> D </span>
                                       <span> G </span>
                                       <span> E </span>
                                       <span> T </span>
                                       <span> I </span>
                                       <span> G </span>
                                      </h5>--%>
                                    </td>
                                    <td class="Col2Headtext">Qty Per Garment <span style="color: Red; font-size: 10px">*</span> </td>
                                    <td class="Col2HeadValue">

                                        <input type="text" id="TxtBudQty" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                    </td>
                                    <td class="Col3Headtext">Cost(In %) <%--<span style="color:Red;font-size:10px">*</span>--%></td>
                                    <td class="Col3HeadValue">
                                        <input type="text" id="txtCost" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                    </td>
                                    <td class="Col4Headtext">Required In-House Date</td>
                                    <td class="Col4HeadValue">
                                        <input type="text" id="txtRequired_In_house_Date" class="textdate" tabindex="8">
                                    </td>

                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Item <span style="color: Red; font-size: 10px">*</span></td>
                                    <td style="font-size: smaller; text-align: Left">

                                        <div id="DDL_Item">
                                        </div>

                                        <%--  <div class="select-editable" style="width: 120px; border-radius: 10px;">
                                            <select id="DDL_Item" class="dropdown" tabindex="4">
                                            </select>
                                            <input type="text" id="TxtItem" value="-Select-"
                                                onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                                onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                        </div>--%>
                                    </td>
                                    <td class="Col2Headtext">UOM <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue">
                                        <div class="select-editableS" style="width: 80px; border-radius: 10px;">
                                            <select id="DDL_UOM" class="dropdown" tabindex="4">
                                                <option value="0">-Select-</option>
                                            </select>

                                        </div>

                                    </td>
                                    <td class="Col3Headtext">Lead Time<%--<span style="color:Red;font-size:10px">*</span>--%></td>
                                    <td class="Col3HeadValue">
                                        <input type="text" id="txtLeadTime" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                    </td>
                                    <td class="Col4Headtext">Must Order Date</td>
                                    <td class="Col4HeadValue">
                                        <input type="text" id="txtMustOrderDate" class="textdate" tabindex="8">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Process</td>
                                    <td class="Col1HeadValue">
                                        <div id="DDL_Process">
                                        </div>
                                        <%--    <select id="DDL_Process" class="dropdown" tabindex="2">
                                            <option value="0">-Select-</option>
                                            <option value="1">Import</option>
                                            <option value="2">Local</option>
                                        </select>--%>

                                    </td>
                                    <td class="Col2Headtext">Free Of Cost <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col2HeadValue">
                                        <div class="select-editableS" style="width: 80px; border-radius: 10px;">
                                            <select id="DDLFreeOfCost" class="S_DropDown" tabindex="4">
                                                <option value="0">No</option>
                                                <option value="1">Yes</option>
                                            </select>

                                        </div>
                                    </td>
                                    <td class="Col3Headtext">PCD </td>
                                    <td class="Col3HeadValue">
                                        <input type="text" id="txtpcdDate" class="textdate" tabindex="8" />
                                    </td>
                                    <td class="Col3Headtext">Approved By </td>
                                    <td>
                                        <div class="select-editable" style="width: 100px; border-radius: 10px;">
                                            <select id="DDL_Approved" class="dropdown" tabindex="5" style="width: 100px;" >
                                            </select>
                                            <input type="text" id="TxtApproved" value="-Select-" style="width: 80px;" 
                                                onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                                onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext">Purchase Type <span style="color: Red; font-size: 10px">*</span></td>
                                    <td class="Col1HeadValue">
                                        <select id="DDL_Purchasetype" class="dropdown" tabindex="2">
                                            <option value="0">-Select-</option>
                                            <option value="1">Import</option>
                                            <option value="2">Local</option>
                                        </select>

                                    </td>
                                    <td class="Col2Headtext">Rate per pcs <%--<span style="color:Red;font-size:10px">*</span>--%></td>
                                    <td style="font-size: 12px; font-family: Calibri">
                                        <input type="text" id="TxtRate" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                    </td>

                                    <td class="Col3Headtext">RIH Days Type <%--<span style="color:Red;font-size:10px">*</span>--%></td>
                                    <td class="Col3HeadValue">
                                        <select id="DDL_DaysType" class="dropdown" tabindex="17" style="width: 80px;">
                                            <option value="1">BEFORE</option>
                                            <option value="2">AFTER</option>

                                        </select>
                                    </td>
                                    <td class="Col3Headtext">Approved Date </td>
                                    <td>
                                        <input type="text" id="txtApprovedDate" class="textdate" disabled="disabled" tabindex="8" /></td>
                                </tr>
                                <tr>
                                    <td class="Col1Headtext"></td>
                                    <td></td>
                                    <td class="Col2Headtext">Rate Per Garment(In Rs.)</td>
                                    <td class="Col2HeadValue">
                                        <input type="text" id="TxtBudRate" class="text_val" maxlength="4" tabindex="11" value="0">
                                    </td>
                                    <td class="Col3Headtext">RIH Days</td>
                                    <td class="Col3HeadValue">
                                        <input type="text" id="txtRIH_Days" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                    </td>
                                    <td class="Col3Headtext">Approved Remark </td>
                                    <td>
                                        <textarea id="txtApprovedRemark" class="textdate" style="width: 95%;" tabindex="8"></textarea></td>
                                </tr>

                                <tr>
                                    <td class="Col3Headtext"></td>
                                    <td class="Col3HeadValue"></td>
                                    <td class="Col2Headtext">Confirm/T</td>
                                    <td class="Col2HeadValue" style="font-size: smaller; text-align: Left; width: 260px;">
                                        <div class="select-editable" style="width: 65px; border-radius: 10px; float: left;">
                                            <select id="DDL_TBC" class="dropdown" tabindex="4" style="width: 65px;">
                                                <option value="0">Confirm</option>
                                                <option value="1">TBD</option>
                                            </select>
                                        </div>
                                        <input type="text" id="txtTBC_Date" class="textdate" tabindex="8" style="float: left;" title="To Be Confirm Date" ></td>
                                    <td class="Col1Headtext">Authorized Per.</td>
                                    <td style="font-size: smaller; text-align: Left" class="auto-style1">
                                        <div class="select-editable" style="width: 100px; border-radius: 10px;">
                                            <select id="DDL_AuthPer" class="dropdown" tabindex="5" disabled="disabled" style="width:100px;" >
                                            </select>
                                            <input type="text" id="TxtAuthPer" value="-Select-" style="width:80px;"
                                                onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                                onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" disabled="disabled">
                                        </div>
                                    </td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr id="TrBreakup" style="display: none">
                                    <td colspan="9">
                                        <label>
                                            <input type="checkbox" id="ChkFabaccBreakup" />
                                            <b>Breakup</b></label>
                                    </td>
                                </tr>
                            </table>
                            <table id="GridBreakup" class="Breabkupp" cellspacing="0" cellpadding="0" style="width: 500px; display: none">
                                <%-- <tr>
                    <td style="border: 1px none !important;"><b>Breakup</b></td>
                </tr>--%>
                                <tr>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center; border-bottom: 1px solid gray">Colour</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center; border-bottom: 1px solid gray">Print</td>
                                    <%-- <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Country</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Po No.</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Item Description</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">Style</td>
                                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold; text-align: center">EDP No.(Qty) </td>--%>
                                </tr>
                                <tr>
                                    <td style="width: 150px">
                                        <div id="DivColour" style="min-width: 150px; max-width: 350px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>
                                    <td style="width: 150px">
                                        <div id="DivPrint" style="min-width: 150px; max-width: 350px; height: 150px; overflow-y: scroll;" class="DivBreakUp"></div>
                                    </td>

                                    <%--  <td style="width: 100px">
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
                                    </td>--%>
                                </tr>
                            </table>
                        </section>
                    </td>
                </tr>

            </table>


            <div id="DVConfirm" style="display: none;">
                <div id="Lblmsg" style="font-family: Calibri; font-size: 13px;"></div>
            </div>
        </div>

        <div id="dv_BudDetail" style="display: none;">
            <table>
                <tr>
                    <td style="float: right;">
                        <input type="button" id="btnAddBud" class="Button" value="Add New" title="Add New" />
                        <input type="button" id="btnSaveDetail" class="Button" value="Save" title="Save" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table id="GrdDetailBudgeting"></table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table class="TbLPanelDetail" border="1" cellpadding="0" cellspacing="0" style="border-collapse: collapse; border-color: #a6c9e2; display: none;">

                            <tr>
                                <td style="font-size: smaller; text-align: right" colspan="9">
                                    <input type="button" id="BTNUpdateBreakup" value="Add" class="Button" title="Update record in bove grid" />
                                </td>
                            </tr>
                            <tr>
                                <td class="Col1Headtext">Type <span style="color: Red; font-size: 10px">*</span></td>
                                <td class="Col1HeadValue">
                                    <div class="select-editable" style="width: 120px; border-radius: 10px;">
                                        <select id="DDLMatType_detail" class="dropdown" tabindex="4" disabled="disabled">
                                            <option value="0">-Select-</option>
                                            <option value="F">FABRIC</option>
                                            <option value="A">ACCESSORY</option>
                                            <option value="P">PRODUCTION</option>
                                            <option value="O">OTHER</option>
                                        </select>
                                    </div>
                                </td>
                                <td rowspan="5" style="width: 40px; font-family: 'Times New Roman'; font-size: 14px;">
                                    <div class="vertical-text">
                                        B U D G E T I N G
                                    </div>
                                </td>
                                <td class="Col2Headtext">Qty Per Garment <span style="color: Red; font-size: 10px">*</span> </td>
                                <td class="Col2HeadValue">
                                    <input type="text" id="TxtBudQty_detail" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                </td>
                                <td class="Col3Headtext">Cost(In %) <%--<span style="color:Red;font-size:10px">*</span>--%></td>
                                <td class="Col3HeadValue">
                                    <input type="text" id="txtCost_detail" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                </td>
                                <td class="Col4Headtext">Required In-House Date</td>
                                <td class="Col4HeadValue">
                                    <input type="text" id="txtRequired_In_house_Date_detail" class="textdate" tabindex="8">
                                </td>

                            </tr>
                            <tr>
                                <td class="Col1Headtext">Item <span style="color: Red; font-size: 10px">*</span></td>
                                <td style="font-size: smaller; text-align: Left">
                                    <div id="DDL_Item_detail"></div>

                                    <%-- <div class="select-editable" style="width: 120px; border-radius: 10px;">
                                        <select id="DDL_Item_detail" class="dropdown" tabindex="4">
                                        </select>
                                        <input type="text" id="TxtItem_detail" value="-Select-"
                                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                    </div>--%>
                                </td>
                                <td class="Col2Headtext">UOM <span style="color: Red; font-size: 10px">*</span></td>
                                <td class="Col2HeadValue">
                                    <div class="select-editableS" style="width: 80px; border-radius: 10px;">
                                        <select id="DDL_UOM_detail" class="dropdown" tabindex="4">
                                            <option value="0">-Select-</option>
                                        </select>

                                    </div>

                                </td>
                                <td class="Col3Headtext">Lead Time<%--<span style="color:Red;font-size:10px">*</span>--%></td>
                                <td class="Col3HeadValue">
                                    <input type="text" id="txtLeadTime_detail" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                </td>
                                <td class="Col4Headtext">Must Order Date</td>
                                <td class="Col4HeadValue">
                                    <input type="text" id="txtMustOrderDate_detail" class="textdate" tabindex="8">
                                </td>
                            </tr>


                            <tr>
                                <td class="Col1Headtext">Purchase Type <span style="color: Red; font-size: 10px">*</span></td>
                                <td class="Col1HeadValue">
                                    <select id="DDL_Purchasetype_detail" class="dropdown" tabindex="2">
                                        <option value="0">-Select-</option>
                                        <option value="1">Import</option>
                                        <option value="2">Local</option>
                                    </select>

                                </td>
                                <td class="Col2Headtext">Free Of Cost <span style="color: Red; font-size: 10px">*</span></td>
                                <td class="Col2HeadValue">
                                    <div class="select-editableS" style="width: 80px; border-radius: 10px;">
                                        <select id="DDLFreeOfCost_detail" class="S_DropDown" tabindex="4">
                                            <option value="0">No</option>
                                            <option value="1">Yes</option>

                                        </select>

                                    </div>
                                </td>
                                <td class="Col3Headtext">PCD </td>
                                <td class="Col3HeadValue">
                                    <input type="text" id="txtpcdDate_detail" class="textdate" tabindex="8">
                                </td>

                                <td class="Col3Headtext">Approved By </td>
                                <td>
                                    <div class="select-editable" style="width: 120px; border-radius: 10px;">
                                        <select id="DDL_Approved_detail" class="dropdown" tabindex="5">
                                        </select>
                                        <input type="text" id="TxtApproved_detail" value="-Select-"
                                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();">
                                    </div>
                                </td>

                            </tr>
                            <tr>
                                <td class="Col1Headtext">TBC</td>
                                <td style="font-size: smaller; text-align: Left">
                                    <div class="select-editable" style="width: 120px; border-radius: 10px;">
                                        <select id="DDL_TBC_detail" class="dropdown" tabindex="4">
                                            <option value="0">-Select-</option>
                                            <option value="1">TBC</option>
                                        </select>
                                    </div>
                                </td>
                                <td class="Col2Headtext">Rate per pcs <%--<span style="color:Red;font-size:10px">*</span>--%></td>
                                <td style="font-size: 12px; font-family: Calibri">
                                    <input type="text" id="TxtRate_detail" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                </td>

                                <td class="Col3Headtext">RIH Days Type <%--<span style="color:Red;font-size:10px">*</span>--%></td>
                                <td class="Col3HeadValue">
                                    <select id="DDL_DaysType_detail" class="dropdown" tabindex="17" style="width: 80px;">
                                        <option value="1">BEFORE</option>
                                        <option value="2">AFTER</option>
                                    </select>
                                </td>
                                <td class="Col3Headtext">Approved Date </td>
                                <td>
                                    <input type="text" id="txtApprovedDate_detail" class="textdate" tabindex="8" /></td>
                            </tr>
                            <tr>
                                <td class="Col1Headtext">Authorized Per.</td>
                                <td style="font-size: smaller; text-align: Left" class="auto-style1">
                                    <div class="select-editable" style="width: 120px; border-radius: 10px;">
                                        <select id="DDL_AuthPer_detail" class="dropdown" tabindex="5" disabled="disabled">
                                        </select>
                                        <input type="text" id="TxtAuthPer_detail" value="-Select-"
                                            onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                            onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" disabled="disabled">
                                    </div>
                                </td>
                                <td class="Col2Headtext">Rate Per Garment(In Rs.)</td>
                                <td class="Col2HeadValue">
                                    <input type="text" id="TxtBudRate_detail" class="text_val" maxlength="4" tabindex="11" value="0">
                                </td>
                                <td class="Col3Headtext">RIH Days</td>
                                <td class="Col3HeadValue">
                                    <input type="text" id="txtRIH_Days_detail" class="text_val" tabindex="10" onkeypress="return restrictInput(this, event, integerOnly);" value="0">
                                </td>
                                <td class="Col3Headtext">Approved Remark </td>
                                <td>
                                    <textarea id="txtApprovedRemark_detail" class="textdate" tabindex="8"></textarea>
                                </td>
                            </tr>

                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <div id="DVExportData" title="" style="display: none">
            <table style="font-family: Calibri; font-size: 12px; width: 100%">
                <tr>
                    <td>Buyer
                        <input type="hidden" id="HIBuyer" value="0" />

                    </td>
                    <td>
                        <div id="_DVBuyerImport"></div>
                    </td>
                    <td>Style
                        <input type="hidden" id="HIStyle" value="0" />
                    </td>
                    <td>
                        <div id="_DVStyleImport"></div>
                    </td>
                    <td>Key Number
                         <input type="hidden" id="HIKey_Number" value="" />
                    </td>
                    <td>
                        <div id="_DVKey_NumberImport"></div>

                    </td>
                    <td>
                        <input type="button" id="BtnShow" class="btnNew" value="Show" />
                        <input type="button" id="_BtnImport" class="btnNew" value="Import" />
                    </td>
                </tr>
                <tr>
                    <td colspan="7" align="center">
                        <table id="GrdImportableItem"></table>
                    </td>
                </tr>

            </table>
        </div>
        <div id="Dv_Warning" title="Alert" style="display: none">
            <label id="lblWarning"></label>
        </div>

        <div id="dv_PO_popup" style="display: none">
            <table id="GrdPOLock"></table>
            <div id="GrdPOLockpaging"></div>
        </div>

    </form>
</body>
</html>
