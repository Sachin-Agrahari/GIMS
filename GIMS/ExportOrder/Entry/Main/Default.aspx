<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Main_Default" CodeFile="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--    <script src="../../js/jquery.min.js" type="text/javascript"></script>--%>

    <%--<script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>--%>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxmenu.js"></script>

    <%--<script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>--%>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"  type="text/javascript"></script>
    <link href="../../bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../bootstrap/css/bootstrap-responsive.min.css" rel="stylesheet" />
    <link href="../../css/bwizard.min.css" rel="stylesheet" />
    <script src="../../../JS/BuyerOrder/BuyerOrder-10.6.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/jquery.blockUI.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/Date.js"  type="text/javascript"></script>

    <style type="text/css">
        /*TextBoxWithSelect Tag*/

        .HideBtn {
            display: none !important;
        }

        .tdStyleWise2 {
            width: 90px;
        }

        .MDropDown {
            width: 120px;
            height: 25px;
            font-size: 14px;
            font-family: Calibri;
            text-align: left;
            padding-left: 1px;
            border-radius: 1px;
            border: 1px solid #CCC;
            padding-bottom: 4px;
            margin-top: 3px;
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #CCC;
            width: 195px;
            height: 18px;
            height: 24px;
        }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 14px;
                border: none;
                width: 195px;
                margin: 0;
                height: 24px;
            }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 199px;
                padding: 1px;
                font-size: 12px;
                border: none;
                height: 22px;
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

        .select-editable select:focus, .select-editable input:focus {
            outline: none;
        }

        .auto-style1 {
            width: 21px;
        }

        .auto-style2 {
            height: 16px;
        }

        .auto-style4 {
            width: 40%;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HQty" />
    <input type="hidden" id="HError" />
    <input type="hidden" id="HMainStyleNo" />
    <input type="hidden" id="HFRStyleNo" />
    <input type="hidden" id="HMain_Key_Number" />
    <input type="hidden" id="AutoOpenStyleID" />
    <input type="hidden" id="AutoOpenStyle_Type" />

    <input type="hidden" id="HLoginUserName" />
    <input type="hidden" id="HLoginCompname" />
    <input type="hidden" id="HLoginCompCode" />
    <input type="hidden" id="HAddEdit" />
    <input type="hidden" id="HBudgetingFlag" />
    <input type="hidden" id="HBOMPer" />
    <input type="hidden" id="HOrderBreakupPer" />
    <input type="hidden" id="HSizeBreakupPer" />
    <input type="hidden" id="HShippedStatusPer" />

    <input type="hidden" id="HFabric_Cordinator" />
    <input type="hidden" id="HAcc_Cordinator" />

    <input type="hidden" id="HMailKeyNumber" />
    <input type="hidden" id="HMailStyle" />
    <input type="hidden" id="HMailCompcode" />
    <input type="hidden" id="HMailOld_BUYER" />
    <input type="hidden" id="HMailOld_Brand" />
    <input type="hidden" id="HMailOld_Style" />


    <input type="hidden" id="HMailOld_DelvTerms" />
    <input type="hidden" id="HMailOld_CurrencyType" />
    <input type="hidden" id="HMailOld_AvgRate" />
    <input type="hidden" id="HMailOld_QtyUnit" />
    <input type="hidden" id="HMailOld_TotalQuantity" />
    <input type="hidden" id="HMailOld_MsgSubject" />
    <input type="hidden" id="HMailOld_Season" />
    <input type="hidden" id="HMailOld_Merchandiser" />
    <input type="hidden" id="HMailOld_ProdMerchandiser" />
    <input type="hidden" id="HMailOld_OrderType" />
    <input type="hidden" id="HMailOld_premises" />
    <input type="hidden" id="HMailOld_Description" />
    <input type="hidden" id="HMailOld_Colour" />
    <input type="hidden" id="HMailOld_FABRIC" />
    <input type="hidden" id="HMailOld_Quality" />
    <input type="hidden" id="HMailOld_MvQry" />
    <input type="hidden" id="HMailOld_approx" />
    <input type="hidden" id="HMailOld_PPRint" />

    <input type="hidden" id="HSMV" />
    <input type="hidden" id="HPerMinCost" />

    <%--          <input type="hidden" id="HLoseFlag" value="0" /> --%>
    <div class="container-fluid">
        <table style="width: 99%;">
            <tr>
                <td style="text-align: left; font-size: 20px">
                    <b>Buyer Order</b>
                </td>
                <td style="text-align: right;">
                    <input type="button" id="btn_Cancel" value="Cancel Style" class="btn" />
                    <%--    </td>
                <td>--%>
                    <input type="button" id="btnChangeStyle" value="Change Style" class="btn" />
                    <input type="button" id="btn_GroupStyle" value="Group Style" onclick="OpenGroupStyle()" class="btn" />
                    <%--  </td>
                <td>--%>
                    <%--<img onclick="OpenBreakUp(1,1);" />--%>

                    <%--<input type="button" id="btn_Preview" value="Preview" class="btn" style="display: none" />--%>

                    <div id='btn_Preview' style="float: right;">
                        <ul>
                            <li>Preview                       
                               <ul style='width: 100px;'>
                                   <li><a href="javascript:void(0);" onclick="PreviewReport(1)">Summary</a></li>
                                   <li><a href="javascript:void(0);" onclick="PreviewReport(0)">Detail</a></li>
                               </ul>
                            </li>
                        </ul>
                    </div>

                    <%--                </td>
                <td>--%>
                    <input type="button" id="btn_Search" value="Search" class="btn" />
                    <%--   </td>
                <td>--%>
                    <input type="button" id="btn_Reset" value="Reset" class="btn" />
                    <%--   </td>
                <td>--%>
                    <input type="button" id="btn_Save" value="Save" class="btn" />
                    <label id="LblFiId" style="display: none"></label>
                </td>
            </tr>
        </table>
        <div id="wizard">
            <span id="BuyerOrderdet" style="visibility: hidden">

                <label id="LblKeyNoHead" style="display: inline-block; visibility: hidden; font-size: 16px; font-family: Calibri; color: gray">Key Number:</label>
                <label id="lblkeyNumber" style="display: inline-block; font-size: 16px; font-family: Calibri; color: red"></label>

                <span style="padding-left: 300px;">

                    <label id="LblShippedQtyHead" style="display: inline-block; font-size: 14px; font-family: Calibri; color: gray">Shipped Qty(PCS):</label>
                    <label id="LblShippedQty" style="display: inline-block; font-size: 14px; font-family: Calibri; color: green"></label>
                    |

                    <label id="LblUnShippedQtyHead" style="display: inline-block; font-size: 14px; font-family: Calibri; color: gray">Un-Shipped Qty(PCS):</label>
                    <label id="lblUnShippedQty" style="display: inline-block; font-size: 13px; font-family: Calibri; color: black"></label>
                    |
                    <label id="LblHoldQtyHead" style="display: inline-block; font-size: 14px; font-family: Calibri; color: gray">Hold Qty(PCS):</label>
                    <label id="lblHoldQty" style="display: inline-block; font-size: 13px; font-family: Calibri; color: black"></label>
                    |
                    <label id="LblCancelQtyHead" style="display: inline-block; font-size: 14px; font-family: Calibri; color: gray">Cancel Qty(PCS):</label>
                    <label id="lblCancelQty" style="display: inline-block; font-size: 13px; font-family: Calibri; color: black"></label>
                    |
                    <label id="LblStatusHead" style="display: inline-block; font-size: 14px; font-family: Calibri; color: gray">Status:</label>
                    <label id="lblstatus" style="display: inline-block; font-size: 13px; font-family: Calibri; color: black"></label>
                </span>
            </span>

            <ol>
                <li id="List1">Order & Buyer</li>
                <li id="List2">Style Detail  </li>
                <li id="List3" style="display: none; width: 130px">Fabric Detail </li>
                <li id="List8">Import Attachment </li>
                <li id="List4">Delivery & TNA </li>
                <li id="List5">FOB & Payment</li>
                <li id="List6" style="width: 85px; display: none">Budgeted </li>
                <li id="List7" style="width: 85px; display: none">BOM </li>
            </ol>

            <div style="height: 450px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 50%;">
                            <table style="width: 100%">

                                <tr>
                                    <td style="width: 40%">Order Type <span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 50%; vertical-align: top">

                                        <input type="radio" name="rdOrderType" id="rdProjected" checked="checked" value="0" style="margin: -2px 7px 5px !important;" title="Select Projected/ Confirmed" />Projected
                                        <input type="radio" name="rdOrderType" id="rdConfirmed" value="1" style="margin: -2px 7px 5px !important; width: 20px" title="Select Projected/ Confirmed" />Confirmed

                                     
                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr>
                                    <td>Order Date <span style="color: red">*</span> </td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtOrderDate" tabindex="1" title="Select Order Date" />
                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td>Buyer <span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlBuyer" name="D1" tabindex="1" title="Select Buyer">
                                        </select></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td>Brand<span style="color: red" id="SpnBrand">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlBrand" title="Select Brand" tabindex="2">
                                            <option value="0">-Select-</option>
                                        </select></td>
                                </tr>
                                <tr>
                                    <td class="auto-style2"></td>
                                    <td class="auto-style2"></td>
                                    <td class="auto-style2"></td>
                                </tr>

                                <tr>
                                    <td>Division <span id="SpnDivision" style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlDivision" title="Select Division" tabindex="3">
                                            <option value="0">-Select-</option>
                                        </select>
                                        &nbsp;</td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Season <span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlSeason" title="Select Season" tabindex="4">
                                            <option value="0">-Select-</option>
                                        </select>

                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Garment Des./Stand. SMV <span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlGarmentDes" title="Select Garment Des." style="width: 140px;" tabindex="5"></select>
                                        <input id="txtStantSMV" type="text" style="width: 60px; text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" tabindex="6" title="Select Stand. SMV" />
                                        &nbsp;</td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td>BOM Premises</td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlBOMPremises" title="Select BOM Premises" disabled="disabled" tabindex="7">
                                        </select>
                                    </td>

                                </tr>

                                <tr style="height: 10px">
                                    <td>Wash Process<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlWashProcess" title="Select Wash Process">
                                        </select>
                                    </td>
                                </tr>

                            </table>

                        </td>
                        <td style="vertical-align: top; width: 50%;">

                            <table style="width: 100%">
                                <tr>

                                    <td>KI Number</td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtKI_Number" tabindex="1" title="Select KI Number" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3"></td>
                                </tr>
                            </table>
                            <table id="addedRows">
                                <tr>

                                    <td style="vertical-align: top; width: 21px"></td>
                                    <td>Main Style/Style</td>
                                    <td style="padding-left: 15px">Style Type</td>
                                    <td style="padding-left: 42px;">Qty</td>
                                    <td>Qty Type</td>
                                    <td></td>
                                    <td></td>

                                </tr>
                                <tr id="rowCount1">

                                    <td style="vertical-align: top; width: 21px">
                                        <input type="radio" id="RbtnMainstyle1" name="RbtnMainstyle" style="margin-top: 9px;" tabindex="8" checked="checked" title="Defined Main style" />
                                    </td>
                                    <td style="vertical-align: top;">
                                        <%--<input type="text" id="txtStyle1" class="TxtStyle" style="position: absolute; width: 128px" title="Enter or select  Style" />
                                        <select id="DDLstyle1" class="selectstyle" style="width: 160px" onchange="StyleDisplayText(this,1)" name="DDLstyle"></select>--%>

                                        <div id="dv_Style1" class="selectstyle" tabindex="9">
                                        </div>

                                    </td>
                                    <td style="width: 90px; padding-left: 15px">
                                        <select id="DDLstyleType1" style="width: 80px" title="Select  Style type" tabindex="10">
                                            <option value=""></option>
                                            <option value="MISSY">MISSY</option>
                                            <option value="MAMA">MAMA</option>
                                            <option value="PETITE">PETITE</option>
                                            <option value="TALL">TALL</option>
                                            <option value="CURVY">CURVY</option>
                                        </select>
                                    </td>

                                    <td style="width: 70px;">
                                        <input type="text" id="TxtQty1" style="width: 50px; text-align: right" value="0" tabindex="11"
                                            onkeyup="return CheckStyle(this,1);" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter  Style Qty" />

                                    </td>
                                    <td style="width: 80px;">
                                        <select id="DDLSetType1" style="width: 70px" onchange='SetSetType(this.value,1);' title="Select  PCS or Set" tabindex="12">
                                            <option value="PCS">PCS</option>
                                            <option value="SET">SET</option>
                                        </select>
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSetQty1" style="width: 20px; text-align: right; display: none" value="1" tabindex="13"
                                            onkeypress="return restrictInput(this, event, integerOnly);" title="Select  Set Qty" onblur='ValidateSetType(this.value,1);' /></td>
                                    <td style="vertical-align: top">
                                        <img src="../../../images/Order-Breakup.png" width="20" height="20" id="OrdBreakup1" class="OrdBreakup" style="cursor: pointer; display: none" alt="Order Breakup" title="Order Breakup" onclick="OpenBreakUp(1,1);" />
                                        <img src="../../../images/SizePriceBreakUp.png" width="20" height="20" id="SizePriceBreak1" class="SizePriceBreak" style="cursor: pointer; display: none" alt="Size price Breakup" title="Size price Breakup" onclick="OpenBreakUp(1,2);" />

                                        <img src="../../../images/Order-Breakup.png" width="20" height="20" id="SplitStyle1" style="cursor: pointer; display: none" alt="Split Style" title="Split Style" onclick="OpenSplit();" />

                                        <img src="../../../images/OrderClosing.png" width="20" height="20" id="OrderClose1" class="OrderClosing" style="cursor: pointer; display: none" alt="Shipped Status updation" title="Shipped Status updation" onclick="OpenOrderClosingBreakUp(1,2);" />

                                    </td>
                                </tr>

                                <tr id="rowCount2">

                                    <td style="vertical-align: top; width: 21px;">
                                        <input type="radio" id="RbtnMainstyle2" name="RbtnMainstyle" style="margin-top: 9px;" tabindex="14" title="Defined Main style" />
                                    </td>
                                    <td style="vertical-align: top;">
                                        <div id="dv_Style2" class="selectstyle" tabindex="15">
                                        </div>
                                        <%--<input type="text" id="txtStyle2" class="TxtStyle" style="position: absolute; width: 128px" title="Enter or select  Style" />
                                        <select id="DDLstyle2" class="selectstyle" style="width: 160px" onchange="StyleDisplayText(this,2)" name="DDLstyle"></select>--%>
                                    </td>
                                    <td style="width: 90px; padding-left: 15px" tabindex="16">
                                        <select id="DDLstyleType2" style="width: 80px" title="Select  Style type" onchange="CheckDuplicatestyleType();">
                                            <option value=""></option>
                                            <option value="MISSY">MISSY</option>
                                            <option value="MAMA">MAMA</option>
                                            <option value="PETITE">PETITE</option>
                                            <option value="TALL">TALL</option>
                                            <option value="CURVY">CURVY</option>
                                        </select>

                                    </td>

                                    <td style="width: 70px;">
                                        <input type="text" id="TxtQty2" style="width: 50px; text-align: right" value="0" tabindex="17"
                                            onkeyup="return CheckStyle(this,2);" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter  Style Qty" />

                                    </td>
                                    <td style="width: 80px;">
                                        <select id="DDLSetType2" style="width: 70px;" disabled="disabled" title="Select  PCS or Set" tabindex="18">
                                            <option value="PCS">PCS</option>
                                            <option value="SET">SET</option>
                                        </select>
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSetQty2" style="width: 20px; text-align: right; display: none" value="1" tabindex="19"
                                            onkeypress="return restrictInput(this, event, integerOnly);" title="Select  Set Qty" /></td>
                                    <td style="vertical-align: top; white-space: nowrap;">
                                        <img src="../../../images/Order-Breakup.png" width="20" height="20" id="OrdBreakup2" class="OrdBreakup" style="cursor: pointer; display: none" alt="Order Breakup" title="Order Breakup" onclick="OpenBreakUp(2,1);" />
                                        <img src="../../../images/SizePriceBreakUp.png" width="20" height="20" id="SizePriceBreak2" class="SizePriceBreak" style="cursor: pointer; display: none" alt="Size price Breakup" title="Size price Breakup" onclick="OpenBreakUp(2,2);" />


                                        <img src="../../../images/OrderClosing.png" width="20" height="20" id="OrderClose2" class="OrderClosing" style="cursor: pointer; display: none" alt="Shipped Status updation" title="Shipped Status updation" onclick="OpenOrderClosingBreakUp(2,2);" />


                                    </td>
                                </tr>

                                <tr id="rowCount3">

                                    <td style="vertical-align: top" class="auto-style1">
                                        <input type="radio" id="RbtnMainstyle3" name="RbtnMainstyle" tabindex="20" style="margin-top: 9px;" title="Defined Main style" />
                                    </td>
                                    <td style="vertical-align: top;">
                                        <div id="dv_Style3" class="selectstyle" tabindex="21">
                                        </div>
                                        <%--<input type="text" id="txtStyle3" class="TxtStyle" style="position: absolute; width: 128px" title="Enter or select  Style" />
                                        <select id="DDLstyle3" class="selectstyle" style="width: 160px" onchange="StyleDisplayText(this,3)" name="DDLstyle"></select>--%>
                                    </td>
                                    <td style="width: 90px; padding-left: 15px">
                                        <select id="DDLstyleType3" style="width: 80px" title="Select  Style type" tabindex="22"
                                            onchange="CheckDuplicatestyleType();">
                                            <option value=""></option>
                                            <option value="MISSY">MISSY</option>
                                            <option value="MAMA">MAMA</option>
                                            <option value="PETITE">PETITE</option>
                                            <option value="TALL">TALL</option>
                                            <option value="CURVY">CURVY</option>
                                        </select>

                                    </td>

                                    <td style="width: 70px;">
                                        <input type="text" id="TxtQty3" style="width: 50px; text-align: right" value="0" tabindex="23"
                                            onkeyup="return CheckStyle(this,3);" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter  Style Qty" />

                                    </td>
                                    <td style="width: 80px;">
                                        <select id="DDLSetType3" style="width: 70px" disabled="disabled" title="Select  PCS or Set" tabindex="24">
                                            <option value="PCS">PCS</option>
                                            <option value="SET">SET</option>
                                        </select>
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSetQty3" style="width: 20px; text-align: right; display: none" tabindex="25"
                                            value="1" onkeypress="return restrictInput(this, event, integerOnly);" title="Select  Set Qty" /></td>
                                    <td style="vertical-align: top">
                                        <img src="../../../images/Order-Breakup.png" width="20" height="20" id="OrdBreakup3" class="OrdBreakup" style="cursor: pointer; display: none" alt="Order Breakup" title="Order Breakup" onclick="OpenBreakUp(3,1);" />
                                        <img src="../../../images/SizePriceBreakUp.png" width="20" height="20" id="SizePriceBreak3" class="SizePriceBreak" style="cursor: pointer; display: none" alt="Size price Breakup" title="Size price Breakup" onclick="OpenBreakUp(3,2);" />


                                        <img src="../../../images/OrderClosing.png" width="20" height="20" id="OrderClose3" class="OrderClosing" style="cursor: pointer; display: none" alt="Shipped Status updation" title="Shipped Status updation" onclick="OpenOrderClosingBreakUp(3,2);" />


                                    </td>
                                </tr>
                                <tr id="rowCount4">

                                    <td style="vertical-align: top; width: 21px">
                                        <input type="radio" id="RbtnMainstyle4" name="RbtnMainstyle" style="margin-top: 9px;" tabindex="26" title="Defined Main style" />
                                    </td>
                                    <td style="vertical-align: top;">
                                        <div id="dv_Style4" class="selectstyle" tabindex="27">
                                        </div>

                                        <%--<input type="text" id="txtStyle4" class="TxtStyle" style="position: absolute; width: 128px" title="Enter or select  Style" />
                                        <select id="DDLstyle4" class="selectstyle" style="width: 160px" onchange="StyleDisplayText(this,4)" name="DDLstyle"></select>--%>
                                    </td>
                                    <td style="width: 90px; padding-left: 15px">
                                        <select id="DDLstyleType4" style="width: 80px" title="Select  Style type" tabindex="28" onchange="CheckDuplicatestyleType();">
                                            <option value=""></option>
                                            <option value="MISSY">MISSY</option>
                                            <option value="MAMA">MAMA</option>
                                            <option value="PETITE">PETITE</option>
                                            <option value="TALL">TALL</option>
                                            <option value="CURVY">CURVY</option>
                                        </select>

                                    </td>

                                    <td style="width: 70px;">
                                        <input type="text" id="TxtQty4" style="width: 50px; text-align: right" value="0" tabindex="29"
                                            onkeyup="return CheckStyle(this,4);" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter  Style Qty" />

                                    </td>
                                    <td style="width: 80px;">
                                        <select id="DDLSetType4" style="width: 70px" disabled="disabled" title="Select  PCS or Set" tabindex="30">
                                            <option value="PCS">PCS</option>
                                            <option value="SET">SET</option>
                                        </select>
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSetQty4" style="width: 20px; text-align: right; display: none" value="1" tabindex="31"
                                            onkeypress="return restrictInput(this, event, integerOnly);" title="Select  Set Qty" /></td>
                                    <td style="vertical-align: top">
                                        <img src="../../../images/Order-Breakup.png" width="20" height="20" id="OrdBreakup4" class="OrdBreakup" style="cursor: pointer; display: none" alt="Order Breakup" title="Order Breakup" onclick="OpenBreakUp(4,1);" />
                                        <img src="../../../images/SizePriceBreakUp.png" width="20" height="20" id="SizePriceBreak4" class="SizePriceBreak" style="cursor: pointer; display: none" alt="Size price Breakup" title="Size price Breakup" onclick="OpenBreakUp(4,2);" />

                                        <img src="../../../images/OrderClosing.png" width="20" height="20" id="OrderClose4" class="OrderClosing" style="cursor: pointer; display: none" alt="Shipped Status updation" title="Shipped Status updation" onclick="OpenOrderClosingBreakUp(4,2);" />

                                    </td>
                                </tr>
                                <tr id="rowCount5">

                                    <td style="vertical-align: top; width: 21px">
                                        <input type="radio" id="RbtnMainstyle5" name="RbtnMainstyle" style="margin-top: 9px;" tabindex="26" title="Defined Main style" />
                                    </td>
                                    <td style="vertical-align: top;">
                                        <div id="dv_Style5" class="selectstyle" tabindex="27">
                                        </div>

                                        <%--<input type="text" id="txtStyle4" class="TxtStyle" style="position: absolute; width: 128px" title="Enter or select  Style" />
                                        <select id="DDLstyle4" class="selectstyle" style="width: 160px" onchange="StyleDisplayText(this,4)" name="DDLstyle"></select>--%>
                                    </td>
                                    <td style="width: 90px; padding-left: 15px">
                                        <select id="DDLstyleType5" style="width: 80px" title="Select  Style type" tabindex="28" onchange="CheckDuplicatestyleType();">
                                            <option value=""></option>
                                            <option value="MISSY">MISSY</option>
                                            <option value="MAMA">MAMA</option>
                                            <option value="PETITE">PETITE</option>
                                            <option value="TALL">TALL</option>
                                            <option value="CURVY">CURVY</option>
                                        </select>

                                    </td>

                                    <td style="width: 70px;">
                                        <input type="text" id="TxtQty5" style="width: 50px; text-align: right" value="0" tabindex="29"
                                            onkeyup="return CheckStyle(this,5);" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter  Style Qty" />

                                    </td>
                                    <td style="width: 80px;">
                                        <select id="DDLSetType5" style="width: 70px" disabled="disabled" title="Select  PCS or Set" tabindex="30">
                                            <option value="PCS">PCS</option>
                                            <option value="SET">SET</option>
                                        </select>
                                    </td>
                                    <td>
                                        <input type="text" id="TxtSetQty5" style="width: 20px; text-align: right; display: none" value="1" tabindex="31"
                                            onkeypress="return restrictInput(this, event, integerOnly);" title="Select  Set Qty" /></td>
                                    <td style="vertical-align: top">
                                        <img src="../../../images/Order-Breakup.png" width="20" height="20" id="OrdBreakup5" class="OrdBreakup" style="cursor: pointer; display: none" alt="Order Breakup" title="Order Breakup" onclick="OpenBreakUp(5,1);" />
                                        <img src="../../../images/SizePriceBreakUp.png" width="20" height="20" id="SizePriceBreak5" class="SizePriceBreak" style="cursor: pointer; display: none" alt="Size price Breakup" title="Size price Breakup" onclick="OpenBreakUp(5,2);" />

                                        <img src="../../../images/OrderClosing.png" width="20" height="20" id="OrderClose5" class="OrderClosing" style="cursor: pointer; display: none" alt="Shipped Status updation" title="Shipped Status updation" onclick="OpenOrderClosingBreakUp(5,2);" />

                                    </td>
                                </tr>
                            </table>
                            <table>
                                <tr>
                                    <%--  <td style="padding-left: 16px"></td>--%>


                                    <td style="vertical-align: top; width: 21px"></td>
                                    <td style="vertical-align: top; width: 160px"></td>
                                    <td style="padding-left: 20px; width: 88px; text-align: right">Total Qty:

                                    </td>

                                    <td style="width: 70px;">
                                        <span id="AddMore" style="font: normal 12px agency, arial; display: none; color: blue; cursor: pointer;" onclick="addMoreRows(this.form);">

                                            <img src="../../../images/AddImange.jpg" alt="add More" width="20px" height="20px" style="display: none;" title="Add more row" />
                                        </span>
                                        <span align="center" style="width: 100%;">
                                            <input type="text" id="TxtTotalStyleQty" style="width: 50px; text-align: right" disabled="disabled" />
                                        </span>

                                    </td>
                                    <td style="width: 80px;"></td>
                                    <td></td>
                                    <td style="vertical-align: top"></td>
                                </tr>
                            </table>

                        </td>


                    </tr>
                </table>

            </div>
            <div style="height: 450px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 50%;">
                            <table style="width: 100%">
                                <tr style="height: 10px">
                                    <td colspan="3">
                                        <p style="font-family: Calibri; font-weight: bold; font-size: 20px">Style Detail</p>
                                    </td>

                                </tr>

                                <tr>
                                    <td class="auto-style4">Age Group <span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">

                                        <select id="ddlAgeGroup" title="Select Age group"></select></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td class="auto-style4"></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td class="auto-style4">Type Of Garments </td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlTypeOfGaremnts" title="Select Type Of Garments"></select>
                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td class="auto-style4"></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td class="auto-style4">Cat. for PCD Calculation<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlCatForPCDCal" title="Select Cat. for PCD Calculation"></select>
                                    </td>
                                </tr>
                               <%-- <tr style="height: 10px">
                                    <td class="auto-style4">Packing Type<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlPackingType" title="Select Hanger Pack / Normal">
                                            <option value=""> </option>
                                            <option value="HANGER PACK">HANGER PACK</option>
                                            <option value="NORMAL">NORMAL</option>
                                        </select>
                                    </td>
                                </tr>--%>

                                <tr style="height: 10px; display: none;" class="trApproxStitches">
                                    <td class="auto-style4">Approx stitches<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input id="txtApproxstitches" type="text" style="text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td colspan="3">
                                        <p style="font-family: Calibri; font-weight: bold; font-size: 20px">Fabric Detail</p>
                                    </td>
                                </tr>

                                <tr>
                                    <td class="auto-style4">Fabric <span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <%--<div class="select-editable" style="width: 218px; border-radius: 3px;">                                            
                                            <select id="ddlFabric" class="MDropDown" style="width: 218px; border-radius: 3px;" title="Select Fabric">
                                                <option style="display: none"></option>
                                            </select>
                                            <input id="TxtFabric" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                                onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                                        </div>--%>

                                        <div id="dv_Fabric">
                                        </div>

                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td class="auto-style4"></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td class="auto-style4">Print</td>
                                    <td>:</td>
                                    <td>

                                        <%--<select id="ddlPrint" title="Select Print" ></select>--%>

                                        <%--  <div class="select-editable" style="width: 218px; border-radius: 3px;">
                                            <select id="ddlPrint" class="MDropDown" style="width: 218px; border-radius: 3px;">
                                                <option style="display: none"></option>
                                            </select>
                                            <input id="TxtPrint" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                                onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                                        </div>--%>

                                        <div id="dv_Print">
                                        </div>

                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td class="auto-style4"></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td class="auto-style4">Colour </td>
                                    <td>:</td>
                                    <td>
                                        <%--<select id="ddlColour" title="Select Colour" ></select>--%>
                                        <%-- <div class="select-editable" style="width: 218px; border-radius: 3px;">
                                            <select id="ddlColour" class="MDropDown" style="width: 218px; border-radius: 3px;">
                                                <option style="display: none"></option>
                                            </select>
                                            <input id="TxtColour" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';"
                                                onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                                        </div>--%>

                                        <div id="dv_Colour">
                                        </div>

                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td class="auto-style4"></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr>
                                    <td class="auto-style4"></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>

                            </table>

                        </td>
                        <td style="vertical-align: top; width: 50%;">
                            <table style="width: 100%">
                                <tr style="height: 10px">
                                    <td colspan="3" style="height: 30px"></td>

                                </tr>
                                <tr>
                                    <td>Segments<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>

                                        <select id="ddlSegments" title="Select Segments">
                                            <option value="0">- Select - </option>
                                            <option value="Woven">Woven </option>
                                            <option value="Knitted">Knitted </option>
                                            <option value="Sweater">Sweater </option>
                                            <option value="Leather">Leather </option>
                                            <option value="Accessories">Accessories </option>
                                            <option value="Garments">Garments </option>
                                            <option value="Home Furnishing">Home Furnishing </option>
                                        </select></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr style="height: 10px">
                                    <td>Report Segments</td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlActSegments" title="Select Segments">
                                            <option value="0">- Select - </option>
                                            <option value="Woven">Woven </option>
                                            <option value="Knitted">Knitted </option>
                                            <option value="Sweater">Sweater </option>
                                            <option value="Leather">Leather </option>
                                            <option value="Accessories">Accessories </option>
                                            <option value="Garments">Garments </option>
                                            <option value="Home Furnishing">Home Furnishing </option>
                                        </select>
                                    </td>
                                </tr>


                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr style="height: 10px">
                                    <td style="height: 45px"></td>
                                    <td colspan="2" style="text-align: left; padding-left: 10px; height: 20px">
                                        <span style="text-overflow: ellipsis">
                                            <input type="radio" value="Ladies" id="RbLadies" class="RbLadies" name="rblLadiesGirlsKidsMens" style="margin: -1px 0px 0px!important" title="Select Ladies" />
                                            <span class="RbLadies">Ladies </span>
                                            <input type="radio" value="Girls" class="RbGirls" name="rblLadiesGirlsKidsMens" style="margin: -1px 0px 0px !important" title="Select Girls" />
                                            <span class="RbGirls">Girls </span>

                                            <input type="radio" value="Kids" class="RbKids" name="rblLadiesGirlsKidsMens" style="margin: -1px 0px 0px !important" title="Select Kids" />
                                            <span class="RbKids">Kids </span>
                                            <input type="radio" value="Mens" class="RbMens" name="rblLadiesGirlsKidsMens" style="margin: -1px 0px 0px !important" title="Select Mens" />

                                            <span class="RbMens">Mens </span>

                                            <input type="radio" value="Accessory" class="RbAccessory" id="RbAccessory" name="rblLadiesGirlsKidsMens" style="margin: -1px 0px 0px !important"
                                                title="Select Accessory" hidden="hidden" />
                                            <span style="display: none" class="RbAccessory">Accessory </span>

                                            <input type="radio" value="Garments" class="RbGarments" name="rblLadiesGirlsKidsMens" style="margin: -1px 0px 0px !important"
                                                title="Select Garments" hidden="hidden" />
                                            <span style="display: none" class="RbGarments">Garments </span>
                                            <input type="radio" value="H/F " class="RbHF" name="rblLadiesGirlsKidsMens" style="margin: -1px 0px 0px !important"
                                                title="Select H/f" hidden="hidden" />
                                            <span style="display: none" class="RbHF">H/F  </span>
                                        </span>
                                    </td>
                                </tr>
                                <tr style="height: 10px; display: none;" class="trApproxStitches">
                                    <td class="auto-style4">Embroidery Type<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlEmbroideryType" title="Select Embroidery Type">
                                            <option value="0">- Select - </option>
                                            <option value="AARI EMBROIDERY">AARI EMBROIDERY</option>
                                            <option value="ADDA WORK">ADDA WORK</option>
                                            <option value="APPLIQUE EMBROIDERY">APPLIQUE EMBROIDERY</option>
                                            <option value="DORI EMBROIDERY">DORI EMBROIDERY</option>
                                            <option value="GARMENT EMBROIDERY">GARMENT EMBROIDERY</option>
                                            <option value="LAZER EMBROIDERY">LAZER EMBROIDERY</option>
                                            <option value="MANUAL EMBROIDERY (TRADELL)">MANUAL EMBROIDERY (TRADELL)</option>
                                            <option value="REGULAR COMPUTER EMBROIDERY">REGULAR COMPUTER EMBROIDERY</option>
                                            <option value="SEQUIN EMBROIDERY">SEQUIN EMBROIDERY</option>
                                            <option value="SHIFFLY">SHIFFLY</option>
                                        </select>

                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Quality<span style="color: red;" id="span_quality">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlQuality" title="Select Quality">
                                            <option value="0">-Select-</option>
                                        </select></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td>Colour Type</td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlColourType" title="Select Colour Type"></select></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>

                            </table>
                        </td>


                    </tr>
                </table>

            </div>
            <div style="height: 450px">
                <table style="width: 100%">
                    <tr>
                        <td style="width: 50%;">
                            <table style="width: 100%">
                                <tr>
                                    <td colspan="3">
                                        <p style="font-family: Calibri; font-weight: bold; font-size: 20px">Fabric Confirmed</p>
                                    </td>
                                </tr>

                                <tr>
                                    <td style="width: 40%">Cuttable Width<span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">
                                        <table>
                                            <tr>
                                                <td>
                                                    <input type="text" id="TxtWidth" class="textboxEditable" style="position: absolute; text-align: right; width: 50px" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter or Select width" />
                                                    <select id="ddlWidth" style="width: 80px" class="selectEditable" onchange="DisplayText3(this)"></select>
                                                </td>
                                                <td>Fin Width<span style="color: red">*</span></td>
                                                <td>:</td>
                                                <td>
                                                    <input type="text" id="TxtFinWidth" class="textboxEditable" style="position: absolute; text-align: right; width: 50px" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter or Select width" />
                                                    <select id="ddlFinWidth" style="width: 80px" class="selectEditable" onchange="DisplayText4(this)"></select>
                                                </td>
                                            </tr>
                                        </table>


                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr>
                                    <td>Cutting Avg (Per PCS)<span style="color: red">*</span> </td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txt_CuttingAvg" style="text-align: right;" onkeyup="GetReqQty();" onkeypress="return restrictInput(this, event, integerOnly);" title="Select Cutting Avg" />
                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td>Purchase Type<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlPurchaseType" title="Select Purchase Type">
                                            <option value="0">-Select-</option>
                                            <option value="1">Imported</option>
                                            <option value="2">Local</option>
                                        </select></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td colspan="3">
                                        <table id="pnl_Imported" style="visibility: hidden">

                                            <tr>
                                                <td style="width: 40%">Garment Description</td>
                                                <td style="width: 5%">:</td>
                                                <td style="width: 43%">
                                                    <input type="text" id="txtGarmentDesc" title="Enter Garment Description" />

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <a onclick="return  OpenAddProcess();" class="LnkLabel" title="Click To Add Process">Add Process</a>
                                                </td>
                                                <td>:</td>
                                                <td>

                                                    <select id="ddlProcess" title="Select Process"></select>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>GSM (Range)</td>
                                                <td>:</td>
                                                <td>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <input type="text" id="txt_GSM" style="text-align: right; width: 30px;" maxlength="10" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter GSM" />
                                                                <input type="text" id="txt_GSM_to" style="text-align: right; width: 30px;" maxlength="10" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter GSM" />
                                                            </td>
                                                            <td>Req. Qty</td>
                                                            <td>:</td>
                                                            <td>
                                                                <input type="text" id="txtReqQty" style="text-align: right; width: 65px;" onkeypress="return restrictInput(this, event, integerOnly);" title="Req. Quantity" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Marker Wastage</td>
                                                <td>:</td>
                                                <td>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <input type="text" id="txtMarkerWastage" style="text-align: right; width: 65px;" onkeyup="GetReqQty();" onkeypress="return restrictInput(this, event, integerOnly);" title="Marker Wastage" />
                                                            </td>
                                                            <td>Total Qty</td>
                                                            <td>:</td>
                                                            <td>
                                                                <input type="text" id="txtTotalQty" style="text-align: right; width: 65px;" onkeypress="return restrictInput(this, event, integerOnly);" title="Total Qty" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>


                                            <tr>
                                                <td>Lab Test Required</td>
                                                <td>:</td>
                                                <td>

                                                    <select id="ddlLab_Test" title="Select Lab Testing (Yes/No)">
                                                        <option value="NO">NO</option>
                                                        <option value="YES">YES</option>
                                                    </select>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>Japan PO</td>
                                                <td>:</td>
                                                <td>

                                                    <select id="ddlJapan_PO" title="Select Japan PO (Yes/No)">
                                                        <option value="NO">NO</option>
                                                        <option value="YES">YES</option>
                                                    </select>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Linning Used</td>
                                                <td>:</td>
                                                <td>

                                                    <select id="ddlLining_Used" title="Select Lining Used (Yes/No)">
                                                        <option value="0">NO</option>
                                                        <option value="1">YES</option>
                                                    </select>
                                                </td>
                                            </tr>



                                        </table>
                                    </td>
                                </tr>


                                <tr>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>

                            </table>

                        </td>
                        <td style="vertical-align: top; padding-top: 10px; width: 50%;">
                            <table style="width: 100%">
                                <tr>
                                    <td colspan="3" style="height: 30px"></td>
                                </tr>
                                <tr>
                                    <td style="width: 40%">Consumption UOM<span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">

                                        <select id="ddlConsumptionUOM" title="Select Consumption UOM"></select></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>



                                <tr style="height: 10px">

                                    <td>Purchase UOM <span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlPurchaseUOM" title="Select Purchase UOM"></select>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>



                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td colspan="3">
                                        <table id="pnl_Imported2" style="visibility: hidden">
                                            <tr>
                                                <td style="width: 45%">Dlv Terms</td>
                                                <td style="width: 5%">:</td>
                                                <td style="width: 45%">
                                                    <select id="ddDlvTerms" class="selectInner" title="Select Dlv Terms">
                                                        <option value="- Select -">- Select -</option>
                                                        <option value="C&F">C&F</option>
                                                        <option value="CIF">CIF</option>
                                                        <option value="FOB">FOB</option>
                                                        <option value="FCA">FCA</option>
                                                    </select>



                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Payment Terms</td>
                                                <td>:</td>
                                                <td>

                                                    <select id="ddlPaymentTerms" class="selectInner" title="Select Payment Terms">

                                                        <option value="- Select -">- Select -</option>
                                                        <option value="D/D">D/D</option>
                                                        <option value="D/P">D/P</option>
                                                        <option value="L/C">L/C</option>
                                                        <option value="TT">TT</option>
                                                        <option value="CREDIT CARD">CREDIT CARD</option>
                                                        <option value="FOC">FOC</option>
                                                    </select>


                                                </td>
                                            </tr>

                                            <tr>
                                                <td>Mode</td>
                                                <td>:</td>
                                                <td>


                                                    <select id="ddlShippedMode" class="selectInner" title="Select Mode">
                                                        <option value="- Select -">- Select -</option>
                                                        <option value="Air">Air</option>
                                                        <option value="C&F Air">C&F Air</option>
                                                        <option value="Sea">Sea</option>
                                                        <option value="Air-Sea">Air-Sea</option>
                                                        <option value="Sea-Air">Sea-Air</option>
                                                        <option value="By Road">By Road</option>
                                                        <option value="DMM">DMM</option>
                                                    </select>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>In House Date</td>
                                                <td id="Td1" runat="server" class="auto-style2">:</td>
                                                <td class="auto-style2">
                                                    <input type="text" id="txtHouseDate" class="inputDate" title="Enter In House Date" />


                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Preferred Supplier</td>
                                                <td id="Td2" runat="server" class="auto-style2">:</td>
                                                <td>

                                                    <select id="ddlPreferredSupplier" class="selectInner" title="Select Preferred Supplier"></select>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Fabric Content</td>
                                                <td id="Td3" runat="server" class="auto-style2">:</td>
                                                <td>
                                                    <textarea placeholder="Enter Content" cols="30" rows="3" name="TxtRemarks" id="txtFabricRemarks" style="resize: none" title="Enter Fabric Content"></textarea>

                                                </td>
                                            </tr>


                                        </table>
                                    </td>
                                </tr>

                            </table>
                        </td>


                    </tr>
                </table>
            </div>
            <div style="height: 450px"></div>
            <div style="height: 450px">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 50%;">
                            <table style="width: 100%">
                                <tr style="height: 10px">
                                    <td colspan="3">
                                        <p style="font-family: Calibri; font-weight: bold; font-size: 20px">TNA Detail</p>
                                    </td>

                                </tr>

                                <tr>
                                    <td style="width: 40%">PD Merchant<span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">
                                        <select id="ddlSamplingMerchandiser" title="Select PD Merchant"></select>


                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr>
                                    <td>Prod Merchant<span style="color: red">*</span> </td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlProductionMerchandiser" title="Select Prod Merchant"></select>
                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr style="height: 10px">
                                    <td>Manufacturing Unit</td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlManufacturingUnit" title="Select Manufacturing Unit"></select>
                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td>Style Co-Ordinator</td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlStyleCoOrdinator" title="Select Style Co-Ordinator"></select>
                                    </td>
                                </tr>



                                <tr style="height: 10px">
                                    <td>
                                        <p style="font-family: Calibri; font-weight: bold; font-size: 20px">Delivery Plan</p>
                                    </td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>



                                <tr>
                                    <td style="width: 45%">Destination Country<span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">
                                        <select id="ddlCountry" class="selectInner" title="Select Country"></select>

                                    </td>
                                </tr>

                                <%--    <tr>
                                    <td>Quantity<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>

                                        <input type="text" id="txtQuantity_DeliveryPlan" style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" />

                                    </td>
                                </tr>--%>

                                <tr>
                                    <td>Mode of shipment<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select class="selectInner" id="ddlMode" title="Select Mode">
                                            <option value="0">- Select -</option>
                                            <option value="Air">Air</option>
                                            <option value="C&F Air">C&F Air</option>
                                            <option value="Sea" selected="selected">Sea</option>
                                            <option value="Air-Sea">Air-Sea</option>
                                            <option value="Sea-Air">Sea-Air</option>
                                            <option value="By Road">By Road</option>
                                            <option value="DMM">DMM</option>
                                        </select>
                                    </td>
                                </tr>

                                <tr>
                                    <td>Bulk Fabric In house Expected</td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtBulkFabricExpected" style="width: 38%" title="Bulk Fabric In house Expected" />
                                    </td>
                                </tr>

                                <tr>
                                    <td>Docket H/O Expected</td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtDocketHO" style="width: 38%" title="Docket H/O" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>

                            </table>

                        </td>
                        <td style="vertical-align: top; width: 50%;">
                            <table style="width: 100%">

                                <tr>
                                    <td colspan="3" style="height: 30px"></td>

                                </tr>

                                <tr>
                                    <td style="width: 40%">Fabric Coordinator for T&A<%--<span style="color: red">*</span>--%>

                                    </td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">

                                        <select id="ddlFabricCoordinatorForTA" title="Select Fabric Coordinator for T&A"></select></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>



                                <tr style="height: 10px">

                                    <td>Acc. Coordinator for T&A<%--<span style="color: red">*</span>--%>

                                    </td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlAccessoryCoordinatorForTA" title="Select Acc. Coordinator for T&A"></select>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr style="height: 10px">
                                    <td>PD for T&amp;A<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlPDForTA" title="Select PD for T&A"></select></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr style="height: 45px">
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>


                                <tr style="height: 10px">
                                    <td>Production Premises<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlPremises" title="Select Production Premises"></select></td>
                                </tr>

                                <tr>

                                    <td style="width: 45%">Ex Country Date<span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">
                                        <input type="text" id="txtDeliveryDate" title="Enter Delivery Date" />

                                    </td>
                                </tr>
                                <tr>
                                    <td>PCD</td>
                                    <td>:</td>
                                    <td>

                                        <input type="text" id="txtPCd" style="width: 38%" disabled="disabled" title="Enter PCD Date" />

                                        <input type="text" id="TxtEndPCD" style="width: 38%; display: none;" disabled="disabled" title="Enter END PCD Date" />

                                    </td>
                                </tr>

                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                            </table>
                        </td>


                    </tr>
                </table>
            </div>

            <div style="height: 450px">
                <table style="width: 100%;">
                    <tr style="height: 10px">
                        <td colspan="3">
                            <p style="font-family: Calibri; font-weight: bold; font-size: 20px">FOB Detail</p>
                        </td>

                    </tr>

                    <tr>
                        <td style="width: 50%;">
                            <table style="width: 100%">

                                <tr>
                                    <td style="width: 40%">Order Price<span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 20%">
                                        <input type="text" id="txtOrderProce" style="text-align: right; width: 90px;" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Order Price" />
                                        <label id="LblMaxOrderPrice" style="display: none"></label>
                                    </td>
                                    <td style="width: 25%">
                                        <input type="radio" id="rblOrerPrice1" name="rblOrerPrice" value="0" style="margin: -1px 0px 0px!important" title="Select Actual/TBD" />
                                        Actual
                                            <input type="radio" id="rblOrerPrice2" name="rblOrerPrice" value="1" style="margin: -1px 0px 0px!important" title="Select Actual/TBD" />
                                        TBD
                                      
                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td><span id="spRConfirmDate">Rate To Be Confirm Date</span></td>
                                    <td></td>
                                    <td style="height: 40px;" colspan="2">
                                        <input type="text" id="txtRateConfirm_date" title="To Be Confirm Date FOB" style="width: 82px;" placeholder="Rate To Be Confirm Date" />
                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td colspan="2"></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td>Currency<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td colspan="2">
                                        <select id="ddlCurrency" title="Select Currency"></select>
                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td colspan="2"></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td>
                                        <p style="font-family: Calibri; font-weight: bold; font-size: 20px">Payment Detail</p>
                                    </td>
                                    <td></td>
                                    <td colspan="2"></td>
                                </tr>

                                <tr>
                                    <td style="width: 45%">Payment Coordinator</td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%" colspan="2">
                                        <input type="text" id="txtPaymentCordinato" title="Enter Payment Coordinator" />

                                    </td>
                                </tr>

                                <tr>
                                    <td>Phone Number</td>
                                    <td>:</td>
                                    <td colspan="2">

                                        <input type="text" class="inputInner_Numeric" id="txtPhone_Payment" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Phone Number" />

                                    </td>
                                </tr>

                                <tr>
                                    <td>Email</td>
                                    <td>:</td>
                                    <td colspan="2">
                                        <input type="text" class="inputInner" id="txtEmail_Payment" name="Email" title="Enter Email" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                    <td></td>
                                </tr>

                            </table>

                        </td>
                        <td style="width: 50%; vertical-align: top">
                            <table style="width: 100%">

                                <tr>
                                    <td style="width: 40%">Currency Conv. Rate<span style="color: red">*</span></td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">
                                        <input type="text" id="txtCurrencyConvRate" style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Currency Conv. Rate" />


                                    </td>
                                </tr>

                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>


                                <tr>
                                    <td>Costing Conv. Rate<span style="color: red">*</span> </td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtCostingConvRate" style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Costing Conv. Rate" />

                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td>Embroidery Cost(Approx) </td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtEmbCost" style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" title="Embroidery Cost" />
                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr style="height: 10px">
                                    <td>Dlv Terms<span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <select id="ddlDlvTermsPriceDetail" class="selectInner" title="Select Dlv Terms">
                                            <option value="0">- Select -</option>
                                            <option value="C&F">C&F</option>
                                            <option value="CIF">CIF</option>
                                            <option value="FOB" selected="selected">FOB</option>
                                            <option value="FCA">FCA</option>

                                        </select>
                                    </td>
                                </tr>
                                <tr style="height: 10px">
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>



                                <tr>
                                    <td style="width: 45%">Merchant Coordinator</td>
                                    <td style="width: 5%">:</td>
                                    <td style="width: 45%">
                                        <input type="text" id="txtMerchantCoordinator" name="Email" title="Enter Merchant Coordinator" />

                                    </td>
                                </tr>

                                <tr>
                                    <td>Phone Number</td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txtPhone_Merchant" onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Phone Number" />
                                    </td>
                                </tr>

                                <tr>
                                    <td>Email</td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" class="inputInner" id="txtEmail_Merchant" name="email" title="Enter Email" />
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>

                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <t>&nbsp;</t>
                                </tr>
                            </table>

                            <div id="dialog" title="Confirmation Required">
                                Are you sure to add new style?
                            </div>

                            <div id="DVConfirm">
                                <label id="Lblmsg" style="font-family: Calibri; font-size: 12px;"></label>
                            </div>

                        </td>


                    </tr>
                </table>
            </div>

            <div style="height: 450px">
                <table style="width: 100%;">

                    <tr>
                        <td style="width: 50%; vertical-align: top;">
                            <table id="TableBudgeting">
                                <tr style="height: 10px">
                                    <td colspan="3">
                                        <p style="font-family: Calibri; font-weight: bold; font-size: 20px">
                                            Budgeting
                                           
                                        </p>
                                    </td>


                                    <td>&nbsp;</td>


                                    <td>&nbsp;</td>


                                </tr>



                                <tr>
                                    <td colspan="4" align="center" style="padding-left: 158px; height: 20px"></td>

                                    <td align="center" style="padding-left: 158px; height: 20px">&nbsp;</td>

                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <input type="radio" id="BudgtingType1" name="BudgtingType" value="0" checked="checked" style="margin: -1px 0px 0px!important" title="Select TBD /Actual" />Actual
                                        &nbsp;&nbsp;
                                        <input type="radio" id="BudgtingType2" value="1" name="BudgtingType" style="margin: -1px 0px 0px!important" title="Select TBD /Actual" />TBD                                                                                                                  
                                        <%--<input type="button" id="BtnFabricStyleBreakup" value="StyleWise" onclick="GetStyleBud('F')" style="font-size: 12px; padding: 4px; margin-left: 3px; height: 27px;" class="btn" />--%>
                                    </td>
                                    <td colspan="2">
                                        <table>
                                            <tr>
                                                <td id="td_id1" class="tdStyleWise1" style="width: 90px;">
                                                    <label id="lblStyleWise1" title="0"></label>
                                                </td>
                                                <td id="td_id2" class="tdStyleWise2" style="width: 90px;">
                                                    <label id="lblStyleWise2" title="0"></label>
                                                </td>
                                                <td id="td_id3" class="tdStyleWise3" style="width: 90px;">
                                                    <label id="lblStyleWise3" title="0"></label>
                                                </td>
                                                <td id="td_id4" class="tdStyleWise4" style="width: 90px;">
                                                    <label id="lblStyleWise4" title="0"></label>
                                                </td>
                                                <td id="td_id5" class="tdStyleWise5" style="width: 90px;">
                                                    <label id="lblStyleWise5" title="0"></label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>

                                </tr>

                                <tr>
                                    <td style="width: 100px">

                                        <a onclick="return  OpenBudgeting(2,0);" class="LnkLabel" title="Click To open Fabric Budgeting">Fabric</a>

                                        <span style="color: red">*</span></td>
                                    <td style="width: 10px">:</td>
                                    <td style="width: 90px;">
                                        <input type="text" id="txt_Fabric" style="text-align: right; width: 35px;" onkeyup="Sum_BudgetCosts(0);"
                                            onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Fabric Qty" />

                                        <input type="button" id="BtnFabricStyleBreakup" value="@"
                                            style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                            onclick="return GetStyleBud('F');" />
                                    </td>
                                    <td colspan="2">
                                        <table>
                                            <tr>
                                                <td class="tdStyleWiseFabric1" style="width: 90px;">
                                                    <input id="lblStyleWiseFabricBud1" class="tdStyleWise1" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Fabric Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(1);" />

                                                    <input type="button" id="BtnFabricStyle1" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(2, 1);" />
                                                </td>
                                                <td class="tdStyleWiseFabric2" style="width: 90px;">
                                                    <input id="lblStyleWiseFabricBud2" class="tdStyleWise2" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Fabric Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(2);" />

                                                    <input type="button" id="BtnFabricStyle2" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(2, 2);" />
                                                </td>
                                                <td class="tdStyleWiseFabric3" style="width: 90px;">
                                                    <input id="lblStyleWiseFabricBud3" class="tdStyleWise3" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Fabric Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(3);" />

                                                    <input type="button" id="BtnFabricStyle3" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(2, 3);" />

                                                </td>
                                                <td class="tdStyleWiseFabric4" style="width: 90px;">
                                                    <input id="lblStyleWiseFabricBud4" class="tdStyleWise4" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Fabric Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(4);" />

                                                    <input type="button" id="BtnFabricStyle4" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(2, 4);" />
                                                </td>

                                                <td class="tdStyleWiseFabric5" style="width: 90px;">
                                                    <input id="lblStyleWiseFabricBud5" class="tdStyleWise5" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Fabric Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(5);" />

                                                    <input type="button" id="BtnFabricStyle5" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(2, 5);" />

                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <%--   <td style="width: 20%">
                                        <input type="button" id="BtnFabricStyleBreakup" value="StyleWise" onclick="GetStyleBud('F')" class="btn" />
                                    </td>
                                    <td style="width: 20%">
                                        <div id="dv_BudStyle"></div>
                                    </td>--%>
                                </tr>

                                <tr>
                                    <td>
                                        <a onclick="return  OpenBudgeting(1,0);" class="LnkLabel" title="Click To open Accessory Budgeting">Accessory</a>

                                        <span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txt_Accessory" style="text-align: right; width: 35px;" onkeyup="Sum_BudgetCosts(0);"
                                            onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Accessory Qty" />

                                        <input type="button" id="BtnAccStyleBreakup" value="@"
                                            style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                            onclick="return GetStyleBud('A');" />

                                    </td>
                                    <td colspan="2">
                                        <table>
                                            <tr>
                                                <td class="tdStyleWiseAcc1" style="width: 90px;">
                                                    <input id="lblStyleWiseAccBud1" class="tdStyleWise1" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Accessory Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(1);" />

                                                    <input type="button" id="BtnAccStyle1" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(1, 1);" />

                                                </td>
                                                <td class="tdStyleWiseAcc2" style="width: 90px;">
                                                    <input id="lblStyleWiseAccBud2" class="tdStyleWise2" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Accessory Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(2);" />

                                                    <input type="button" id="BtnAccStyle2" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(1, 2);" />

                                                </td>
                                                <td class="tdStyleWiseAcc3" style="width: 90px;">
                                                    <input id="lblStyleWiseAccBud3" class="tdStyleWise3" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Accessory Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(3);" />
                                                    <input type="button" id="BtnAccStyle3" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(1, 3);" />
                                                </td>
                                                <td class="tdStyleWiseAcc4" style="width: 90px;">
                                                    <input id="lblStyleWiseAccBud4" class="tdStyleWise4" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Accessory Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(4);" />
                                                    <input type="button" id="BtnAccStyle4" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(1, 4);" />
                                                </td>
                                                <td class="tdStyleWiseAcc5" style="width: 90px;">
                                                    <input id="lblStyleWiseAccBud5" class="tdStyleWise4" style="width: 40px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Accessory Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(5);" />
                                                    <input type="button" id="BtnAccStyle5" value="+"
                                                        style="font-size: 14px; vertical-align: top !important; height: 30px; padding-left: 0px; padding-right: 0px; font-weight: bold; color: #007acc;"
                                                        onclick="return OpenBudgeting(1, 5);" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>

                                </tr>

                                <tr>
                                    <td>
                                        <a onclick="return  OpenBudgeting(3,0);" class="LnkLabel" title="Click To open Production Budgeting">Production </a>

                                        <span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txt_Production" style="text-align: right; width: 55px;" onkeyup="Sum_BudgetCosts(0);"
                                            onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Production Qty" readonly="readonly" />
                                    </td>
                                    <td colspan="2">
                                        <table style="display: none;">
                                            <tr>
                                                <td class="tdStyleWiseProd1" style="width: 90px;">
                                                    <input id="lblStyleWiseProdBud1" class="tdStyleWise1" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Production Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(1);" />
                                                </td>
                                                <td class="tdStyleWiseProd2" style="width: 90px;">
                                                    <input id="lblStyleWiseProdBud2" class="tdStyleWise2" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Production Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(2);" />
                                                </td>
                                                <td class="tdStyleWiseProd3" style="width: 90px;">
                                                    <input id="lblStyleWiseProdBud3" class="tdStyleWise3" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Production Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(3);" />
                                                </td>
                                                <td class="tdStyleWiseProd4" style="width: 90px;">
                                                    <input id="lblStyleWiseProdBud4" class="tdStyleWise4" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Production Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(4);" />
                                                </td>
                                                <td class="tdStyleWiseProd5" style="width: 90px;">
                                                    <input id="lblStyleWiseProdBud5" class="tdStyleWise5" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Production Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(5);" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>

                                <tr>
                                    <td>
                                        <a onclick="return  OpenBudgeting(4,0);" class="LnkLabel" title="Click To open Others Budgeting">Others</a>
                                        <span style="color: red">*</span></td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txt_Others" style="text-align: right; width: 57px;" onkeyup="Sum_BudgetCosts(0);"
                                            onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Other Qty" readonly="readonly" />
                                    </td>
                                    <td colspan="2">
                                        <table style="display: none;">
                                            <tr>
                                                <td class="tdStyleWiseOther1" style="width: 90px;">
                                                    <input id="lblStyleWiseOtherBud1" class="tdStyleWise1" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Other Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(1);" />
                                                </td>
                                                <td class="tdStyleWiseOther2" style="width: 90px;">
                                                    <input id="lblStyleWiseOtherBud2" class="tdStyleWise2" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Other Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(2);" />
                                                </td>
                                                <td class="tdStyleWiseOther3" style="width: 90px;">
                                                    <input id="lblStyleWiseOtherBud3" class="tdStyleWise3" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Other Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(3);" />
                                                </td>
                                                <td class="tdStyleWiseOther4" style="width: 90px;">
                                                    <input id="lblStyleWiseOtherBud4" class="tdStyleWise4" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Other Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(4);" />
                                                </td>
                                                <td class="tdStyleWiseOther5" style="width: 90px;">
                                                    <input id="lblStyleWiseOtherBud5" class="tdStyleWise5" style="width: 50px; text-align: right;" type="text"
                                                        onkeypress="return restrictInput(this, event, integerOnly);" title="Enter Other Qty" value="0"
                                                        onblur="Sum_StyleBudgetCosts(5);" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>

                                <tr>
                                    <td>
                                        <label id="LblBtn_total">Total</label>

                                    </td>
                                    <td>:</td>
                                    <td>
                                        <input type="text" id="txt_Total" style="text-align: right; width: 57px;" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />

                                    </td>
                                    <td colspan="2">
                                        <table style="display: none;">
                                            <tr>
                                                <td class="tdStyleWise1" style="width: 90px;">
                                                    <input id="lblStyleWiseTotalBud1" class="tdStyleWise1" disabled="disabled" style="width: 50px; text-align: right;" type="text" value="0" />
                                                </td>
                                                <td class="tdStyleWise2" style="width: 90px;">
                                                    <input id="lblStyleWiseTotalBud2" class="tdStyleWise2" disabled="disabled" style="width: 50px; text-align: right;" type="text" value="0" />
                                                </td>
                                                <td class="tdStyleWise3" style="width: 90px;">
                                                    <input id="lblStyleWiseTotalBud3" class="tdStyleWise3" disabled="disabled" style="width: 50px; text-align: right;" type="text" value="0" />
                                                </td>
                                                <td class="tdStyleWise4" style="width: 90px;">
                                                    <input id="lblStyleWiseTotalBud4" class="tdStyleWise4" disabled="disabled" style="width: 50px; text-align: right;" type="text" value="0" />
                                                </td>
                                                <td class="tdStyleWise5" style="width: 90px;">
                                                    <input id="lblStyleWiseTotalBud5" class="tdStyleWise5" disabled="disabled" style="width: 50px; text-align: right;" type="text" value="0" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td>&nbsp;</td>
                                    <td>&nbsp;</td>
                                </tr>
                            </table>
                        </td>
                        <td style="vertical-align: top; width: 90%;">

                            <table style="width: 100%; margin-top: -46px;">
                                <tr>
                                    <td colspan="3" style="vertical-align: top; padding-top: 35px; width: 90%; text-align: right">
                                        <input type="button" id="BtnViewBudReport" value="View" style="display: none;" class="btn" />

                                        <div id='jqxBudReport' style="float: right;">
                                            <ul>
                                                <li>Report                       
                                                    <ul style='width: 100px;'>
                                                        <li><a href="javascript:void(0);" onclick="OpenBudgetingReport(0)">Summary</a></li>
                                                        <li><a href="javascript:void(0);" onclick="OpenBudgetingReport(1)">Detail</a></li>
                                                    </ul>
                                                </li>
                                            </ul>
                                        </div>

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="vertical-align: top; width: 90%; text-align: right">&nbsp;</td>
                                </tr>

                                <tr style="margin-top: -48px; position: absolute;">
                                    <td style="vertical-align: top; padding-top: 35px; width: 50%;" id="TdProduction">
                                        <span class="tdStyle" style="font-family: Calibri; color: black; font-weight: bold; font-size: 15px;">Production</span> <span style="color: red; font-size: 12px;">Please Enter Cost Separately (Cutting/Sewing/Finishing etc..)</span>
                                        <table id="dataGridProd"></table>
                                        <div id="pagingGrid"></div>
                                    </td>
                                    <td style="vertical-align: top; padding-top: 35px; width: 50%;" id="TdAccessory">
                                        <span class="tdStyle" style="font-family: Calibri; color: black; font-size: 15px;">Accessory</span>
                                        <table id="dataGridAcc"></table>
                                        <div id="pagingAccGrid"></div>
                                    </td>

                                    <td style="vertical-align: top; padding-top: 35px; width: 50%;" id="TdOther">
                                        <span class="tdStyle" style="font-family: Calibri; color: black; font-size: 15px;">Other</span>
                                        <table id="dataGridOther"></table>
                                        <div id="pagingOtherGrid"></div>
                                    </td>
                                </tr>
                            </table>

                        </td>



                    </tr>
                </table>
            </div>

        </div>
    </div>

    <div id="DVStyleSplit" style="display: none;">
        <h5><u id="uHeader">Split Style</u></h5>
        <table style="font-weight: bold;">
            <tr>
                <td style="width: 180px; text-align: left;">Style
                </td>
                <td></td>
                <td style="width: 50px; text-align: left;">Qty
                </td>
            </tr>
            <tr>

                <td style="">
                    <input id="txtSplitStyle1" type="text" disabled="disabled" style="width: 160px;" />
                </td>
                <td>
                    <select id="DDLSplitStyleType1" style="width: 80px" title="Select  Style type">
                        <option value=""></option>
                        <option value="MISSY">MISSY</option>
                        <option value="MAMA">MAMA</option>
                        <option value="PETITE">PETITE</option>
                        <option value="TALL">TALL</option>
                    </select>
                </td>
                <td>
                    <input id="txtSplitQty1" type="text" disabled="disabled" style="width: 60px; text-align: right;" />
                </td>
            </tr>
            <tr>
                <td>
                    <div id='dv_SplitStyle2' class="splitStyle">
                    </div>
                    <div style="font-size: 12px; font-family: Verdana;" id="selectionlog"></div>
                </td>
                <td>
                    <select id="DDLSplitStyleType2" style="width: 80px" title="Select  Style type">
                        <option value=""></option>
                        <option value="MISSY">MISSY</option>
                        <option value="MAMA">MAMA</option>
                        <option value="PETITE">PETITE</option>
                        <option value="TALL">TALL</option>
                    </select>
                </td>
                <td>
                    <input id="txtSplitQty2" type="text" style="width: 60px; text-align: right;" onkeyup="QtyChange(2)" onblur="QtyChange(2)" />
                </td>
            </tr>
            <tr>
                <td>
                    <div id='dv_SplitStyle3' class="splitStyle"></div>
                </td>
                <td>
                    <select id="DDLSplitStyleType3" style="width: 80px" title="Select  Style type">
                        <option value=""></option>
                        <option value="MISSY">MISSY</option>
                        <option value="MAMA">MAMA</option>
                        <option value="PETITE">PETITE</option>
                        <option value="TALL">TALL</option>
                    </select>
                </td>
                <td>
                    <input id="txtSplitQty3" type="text" style="width: 60px; text-align: right;" onkeyup="QtyChange(3)" onblur="QtyChange(3)" />
                </td>
            </tr>
            <tr>
                <td>
                    <div id='dv_SplitStyle4' class="splitStyle"></div>
                </td>
                <td>
                    <select id="DDLSplitStyleType4" style="width: 80px" title="Select  Style type">
                        <option value=""></option>
                        <option value="MISSY">MISSY</option>
                        <option value="MAMA">MAMA</option>
                        <option value="PETITE">PETITE</option>
                        <option value="TALL">TALL</option>
                    </select>
                </td>
                <td>
                    <input id="txtSplitQty4" type="text" style="width: 60px; text-align: right;" onkeyup="QtyChange(4)" onblur="QtyChange(4)" />
                </td>
            </tr>
            <tr>
                <td></td>
                <td colspan="2">
                    <input id="btnSplit" type="button" class="btn" style="width: 100%" value="Split" />
                </td>
            </tr>
        </table>
    </div>

    <div id="DVGroupStyle" style="display: none;">
        <h5><u id="UHeader">Set Group Style</u></h5>
        <table style="font-weight: bold; height: 215px;">
            <tr>
                <td style="width: 180px; text-align: left;">Buyer
                </td>
                <td></td>
                <td style="width: 50px; text-align: left;">
                    <input id="txtBuyer" type="text" disabled="disabled" />
                </td>
            </tr>
            <tr id="trStyle">
                <td style="width: 180px; text-align: left;">Style
                </td>
                <td></td>
                <td style="width: 50px; text-align: left;">
                    <input id="txtStyle" type="text" disabled="disabled" />
                </td>
            </tr>

            <tr>
                <td style="width: 180px; text-align: left;" id="tdStyle">Main Style No
                </td>
                <td></td>
                <%--      Cat. for PCD Calculation--%>
                <td style="width: 50px; text-align: left;">
                    <div id='dv_MainStyle' class="splitStyle"></div>
                </td>
            </tr>

            <tr>
                <td style="width: 180px; text-align: left;" id="tdKeyNo">Main Key Number
                </td>
                <td></td>
                <td style="width: 50px; text-align: left;">
                    <div id='dv_KeyNo' class="splitStyle"></div>
                </td>
            </tr>

            <tr>
                <td></td>
                <td colspan="2">
                    <input id="btnUpdateMainStyle" type="button" class="btn" style="width: 100%" value="Update" />
                </td>
            </tr>

        </table>
    </div>
    <div id="wait" style="display: none;">
        <div>
            <br />
            <br />

            <img src='/images/updateProgress.gif' alt="Loading" />
            <br />
            Please Wait While Loading Data ...
        </div>
    </div>

    <div id="DVConfirmation">
        <label id="LblMessage"></label>
    </div>

    <%--   <script src="../../bootstrap/js/bootstrap.min.js" type="text/javascript"></script>--%>
    <%--<script src="../../js/bwizard.min.js" type="text/javascript"></script>--%>

    <script src="../../../JS/js/bwizard-2.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $("#wizard").bwizard();
    </script>

</asp:Content>

