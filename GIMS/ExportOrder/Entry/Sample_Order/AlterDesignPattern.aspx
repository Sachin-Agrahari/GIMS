<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_AlterDesignPattern" CodeBehind="AlterDesignPattern.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="../../../css/Sample_Order_Css/Sample_Order_Css.css" rel="stylesheet" />

    <%--<script src="../../../JS/Style_JS/Style_Js.js" type="text/javascript"></script>--%>
    <script src="../../../JS/API/Brand_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Party_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Style_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Fabric_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Colour_Js.js" type="text/javascript"></script>

    <script src="/JS/Sample_OrderEntry_JS/Alter_Pattern-0.3.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <%--    <script src="../../../Reports/aspnet_client/system_web/2_0_50727/crystalreportviewers13/js/crviewer/pdf.js" type="text/javascript"></script>--%>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <%--    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>--%>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HCompName" />
    <input type="hidden" id="HUserName" />

    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HSoftUser" />

    <input type="hidden" id="HDefaultPatternMaster" />
    <input type="hidden" id="HPType" />

    <table style="margin-bottom: 0px; max-width: 1000px;" class="tableshadow">
        <tr style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <td colspan="9">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 230px;">
                            <label class="lblTnaGen" id="lblMainHeading" style="font-size: 17px">Sample Pattern</label>

                        </td>
                        <td style="width: 270px; font-weight: bold">Reference Number :-
                            <label id="LblreferenceNO">XXXXXXXXXXXXXX</label>
                        </td>
                        <td>
                            <table>
                                <tr>
                                    <td style="width: 610px; text-align: right">
                                        <input type="button" id="btnAddTag" class="ButtonNormal" style="width: 100px;" value="Tag Pattern" />
                                        <input type="button" id="btnADD" class="ButtonNormal" value="Add" />
                                        <input type="button" id="btnEDIT" class="ButtonNormal" value="Modify" />
                                        <input type="button" id="btnSave" class="ButtonNormal" value="Save" />
                                        <input type="button" id="btnUpdate" style="display: none" class="ButtonNormal" value="Update" />
                                        <input type="button" id="btnDel" style="display: none" class="ButtonNormal" value="Delete" />
                                        <input type="button" id="btnPrint" style="display: none" class="ButtonNormal" value="Print" />
                                        <input type="button" id="btnRepresh" class="ButtonNormal" value="Refresh" /></td>

                                </tr>
                            </table>

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top; width: 33%" colspan="3">
                <table style="width: 100%">
                    <tr>
                        <td class="CThead1">Order Date</td>
                        <td class="CTValue1">
                            <input type="text" id="TxtOrderDate" class="Textboxnormal" style="width: 295px;" readonly="readonly" />
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Buyer</td>
                        <td class="CTValue1">
                            <div id="Dv_Buyer">
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td class="CThead1">Brand</td>
                        <td class="CTValue1">
                            <div id="Dv_Brand">
                            </div>
                        </td>
                    </tr>
                    <tr id="trstyle_PT">
                        <td class="CThead1">Style</td>
                        <td class="CTValue1" id="tdstyle">
                            <div id="DV_Style">
                            </div>
                        </td>
                    </tr>

                    <tr id="trstyle_DP">
                        <td class="CThead1">Style</td>
                        <td class="CTValue1" id="tdstyle_DP">
                            <input type="text" id="TxtStyle" style="width: 295px;" readonly="readonly"/>
                        </td>
                    </tr>


                    <tr>
                        <td class="CThead1">Segment</td>
                        <td class="CTValue1">
                            <select id="DDLSegment" style="width: 300px" class="DropDownNormal">
                                <option value="0">- Select - </option>
                                <option value="Woven">Woven </option>
                                <option value="Knitted">Knitted </option>
                                <option value="Woven/Knit ">Woven/Knit  </option>
                                <option value="Sweater">Sweater </option>
                                <option value="Leather">Leather </option>
                                <option value="Accessories">Accessories </option>
                                <option value="Garments">Garments </option>
                                <option value="Home Furnishing">Home Furnishing </option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Season</td>
                        <td class="CTValue1">
                            <select id="ddlSeason" style="width: 300px" class="DropDownNormal">
                            </select>
                        </td>
                    </tr>

                    <tr>
                        <td class="CThead1">Garments Desc.</td>
                        <td class="CTValue1">
                            <div id="DV_GDesc">
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Size Type</td>
                        <td class="CTValue1">
                            <div id="Dv_SizeType">
                            </div>
                            <div id="DvSIzeTypePopup" style="display: none">

                                <table>
                                    <tr>
                                        <td class="CSizeThead">Size Name :
                                        </td>

                                        <td class="CSizeThead">
                                            <label id="LblS1"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS2"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS3"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS4"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS5"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS6"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS7"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS8"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS9"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS10"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS11"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS12"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS13"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS14"></label>
                                        </td>
                                        <td class="CSizeThead">
                                            <label id="LblS15"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="CSizeThead">Size Value : 
                                        </td>

                                        <td>
                                            <input type="text" id="TxtS1" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS2" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS3" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS4" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS5" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS6" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS7" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS8" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS9" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS10" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS11" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS12" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS13" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS14" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                        <td>
                                            <input type="text" id="TxtS15" class="TxtSize" onkeypress="return restrictInput(this, event,  integerOnly);" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Quantity</td>
                        <td class="CTValue1">
                            <input type="text" id="TxtQuantity" style="width: 30%; text-align: right" class="TxtNumeric" onkeypress="return restrictInput(this, event,  integerOnly);" />
                            Options
                            <input type="text" id="TxtOptionsQty" style="width: 30%; text-align: right" class="TxtNumeric" onkeypress="return restrictInput(this, event,  integerOnly);" />
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Pattern Master</td>
                        <td class="CTValue1">
                            <div id="Dv_PatternMaster">
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Upload Image</td>
                        <td class="CTValue1">
                            <input type="file" id="txtfileupload" class="txt" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" />
                              <a id="lnkFile" href="javascript:void(0);" title="View"   >
                                   View
                                </a>
                             
                        </td>
                        </tr>
                    <tr>
                        <td class="CThead1">Instructions</td>
                        <td class="CTValue1">
                            <textarea id="txtInstructions" rows="4" cols="5" style="width: 300px"> </textarea>
                        </td>
                    </tr>
                </table>
            </td>

            <td style="vertical-align: top; width: 34%" colspan="3">
                <table style="width: 100%">
                    <tr>
                        <td class="CThead2"><label id="LblMerchant">Sample Merchant</label></td>
                        <td class="CTValue2">
                            <div id="Dv_SampleMerchandiser">
                            </div>
                        </td>
                    </tr>
                    <tr id="mvtr01">
                        <td class="CThead2" style="white-space: nowrap;">Priority</td>
                        <td class="CTValue2">
                            <select id="DDLPriority" style="width: 207px" class="DropDownNormal">
                                <option value="TOP">TOP</option>
                                <option value="MEDIUM">MEDIUM</option>
                                <option value="LOW">LOW</option>
                            </select>
                        </td>
                    </tr>

                    <tr id="mvtr02">
                        <td class="CThead2" style="white-space: nowrap;">Pattern Stage</td>
                        <td class="CTValue2">
                            <select id="DDLPatternStage" style="width: 207px" class="DropDownNormal">
                                <option value=""></option>
                            </select>

                        </td>
                    </tr>
                    <tr id="mvtr03">
                        <td class="CThead2" style="white-space: nowrap;">GSS Date</td>
                        <td class="CTValue2">
                            <input type="text" id="txtGSSDate" style="width: 200px;" class="Textboxnormal" readonly="readonly" />
                        </td>
                    </tr>
                    <tr id="mvtr04">
                        <td class="CThead2" style="white-space: nowrap;">Last Counter</td>
                        <td class="CTValue2">
                            <select id="DDLLastCounter" style="width: 207px" class="DropDownNormal">
                                <option value="NO">NO</option>
                                <option value="YES">YES</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2" style="white-space: nowrap;">EMB</td>
                        <td class="CTValue2">
                            <select id="DDLEMB" style="width: 207px" class="DropDownNormal">
                                <option value="NO">NO</option>
                                <option value="YES">YES</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2" style="white-space: nowrap;">EMB Type</td>
                        <td class="CTValue2">
                            <select id="DDLEmbType" style="width: 207px;" disabled="disabled" class="DropDownNormal">
                                <option value=""></option>
                                <option value="Fabric Form">Fabric Form</option>
                                <option value="Pattern">Pattern</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="min-width: 100%">
                            <table style="width: 100%">
                                <tr>
                                    <td colspan="2" style="min-width: 20%">

                                        <fieldset style="min-height: 100px">
                                            <legend>Activities</legend>

                                            <table id="GrdActivity">
                                            </table>
                                        </fieldset>
                                    </td>

                                    <td colspan="2" style="min-width: 40%"></td>
                                </tr>
                            </table>
                        </td>

                    </tr>

                </table>
            </td>
        </tr>

    </table>

    <div id="DvEditDialog" style="display: none">
        <table>
            <tr>
                <td class="CThead1">Buyer
                </td>
                <td style="width: 160px;">
                    <div id="DV_SearchBuyer">
                    </div>

                </td>

                <td class="CThead1">Style
                </td>
                <td style="width: 160px;">

                    <div id="DV_SearchStyle">
                    </div>

                </td>
                <td class="CThead1">Reference Number
                </td>
                <td>
                    <div id="DV_EditChallanNo">
                    </div>
                </td>

                <td align="right" style="padding-right: 10px;">
                    <input type="button" id="BtnShow" value="Show" class="ButtonNormal" />
                </td>
            </tr>

            <tr>
                <td colspan="6">
                    <fieldset style="min-height: 350px">
                        <legend>Select Ref. No. from Here..</legend>

                        <table id="GrdEditOrder">
                        </table>
                    </fieldset>

                </td>
            </tr>

        </table>
    </div>
    
    <div id="DvTagPattern" style="display: none">
        <table>
            <tr>
                <td class="CThead1">Style
                </td>
                <td style="width: 160px;">
                    <div id="DV_TagStyle">
                    </div>
                </td>
            </tr>
            <tr>
                <td class="CThead1">Ref No.
                </td>
                <td style="width: 160px;">
                    <input id="txtTagRefNo" type="text" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <input id="btnTagPattern" type="button" value="Tag" class="btnNew" />
                </td>
            </tr>
        </table>
    </div>

    <div id="DvConfirm" style="display: none">
        <label id="LblConfirmMsg"></label>
    </div>

    <div id="DvEmbroiderPopup" style="display: none">
        <input type="radio" id="ChkEmbComputer" name="Emb" value="Computer" />Computer
        <br />
        <input type="radio" id="ChkEmbHand" name="Emb" value="Hand" />Hand
        <br />
        <input type="radio" id="ChkEmbMachine" name="Emb" value="Machine" />Machine
        <br />
        <input type="radio" id="ChkEmbMoose" name="Emb" value="Moose" />Moose
        <br />
        <input type="radio" id="ChkEmbNA" name="Emb" value="NA" />NA
    </div>

    <div id="DvWashingPopup" style="display: none">
        <table>
            <tr>
                <td>
                    <input type="radio" id="ChkWashSoftWash" name="Wash" value="Soft Wash" />Soft Wash</td>
                <td>
                    <input type="radio" id="ChkWashDryClean" name="Wash" value="Dry clean" />Dry clean</td>
            </tr>

            <tr>
                <td>
                    <input type="radio" id="ChkWashSpotting" name="Wash" value="Spotting" />Spotting</td>
                <td>
                    <input type="radio" id="ChkWashEnzyme" name="Wash" value="Enzyme Wash" />Enzyme Wash</td>
            </tr>

            <tr>
                <td>
                    <input type="radio" id="ChkWashSoftner" name="Wash" value="Softner" />Softner</td>
                <td>
                    <input type="radio" id="ChkWashRinseWash" name="Wash" value="Rinse Wash" />Rinse Wash</td>
            </tr>

            <tr>
                <td>
                    <input type="radio" id="ChkWashNormalWash" name="Wash" value="Normal Wash" />Normal Wash</td>
                <td>
                    <input type="radio" id="ChkWashNA" name="Wash" value="NA" />NA</td>
            </tr>
        </table>
    </div>


</asp:Content>

