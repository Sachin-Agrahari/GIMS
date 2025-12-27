<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Sample_Order_Sample_Order" CodeBehind="Sample_Order.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="../../../css/Sample_Order_Css/Sample_Order_Css.css" rel="stylesheet" />

    <script src="../../../JS/Style_JS/Style_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Brand_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Party_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Style_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Fabric_Js.js" type="text/javascript"></script>
    <script src="../../../JS/API/Colour_Js.js" type="text/javascript"></script>

    <script src="../../../JS/Sample_OrderEntry_JS/Sample_Order_Entry-5.5.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../../Reports/aspnet_client/system_web/2_0_50727/crystalreportviewers13/js/crviewer/pdf.js" type="text/javascript"></script>
    <script src="../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="../../../../JS/CommnUserControl/igCombo/infragistics.lob.js"></script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HCompName" />
    <input type="hidden" id="HUserName" />

    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HSoftUser" />
    <input type="hidden" id="HPType" />

    <input type="hidden" id="HDefaultPatternMaster" />

    <table style="margin-bottom: 0px; max-width: 1300px;" class="tableshadow">
        <tr style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;">
            <td colspan="9">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 230px;">
                            <label id="lblMainHeading" class="lblTnaGen" style="font-size: 17px">Sample Request</label>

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
                            <%--     <div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLBuyer" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtBuyer" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>--%>

                            <div id="Dv_Buyer">
                            </div>

                        </td>
                    </tr>

                    <tr>
                        <td class="CThead1">Brand</td>
                        <td class="CTValue1">
                            <%--   <div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLBrand" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtBrand" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>--%>

                            <div id="Dv_Brand">
                            </div>

                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Style</td>
                        <td class="CTValue1" id="tdstyle">
                            <%-- <div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLStyle" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtStyle" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" />
                            </div>--%>

                            <div id="DV_Style">
                            </div>
                            <input type="text" id="TxtStyle" style="width: 295px;display:none;" readonly="readonly" />
                        </td>
                    </tr>

                    <tr>
                        <td class="CThead1">Segment</td>
                        <td class="CTValue1">
                            <select id="DDLSegment" style="width: 207px" class="DropDownNormal">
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
                        <td class="CThead1">Fabric</td>
                        <td class="CTValue1">
                            <%--  <div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLFabric" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtFabric" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />

                            </div>--%>

                            <div id="Dv_Fabric">
                            </div>

                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Garments Desc.</td>
                        <td class="CTValue1">
                            <%--<div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLGDesc" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtGDesc" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>--%>

                            <div id="DV_GDesc">
                            </div>


                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Size Type</td>
                        <td class="CTValue1">
                            <%--      <div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLSizeType" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtSizeType" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>--%>

                            <div id="Dv_SizeType">
                            </div>
                            <div id="DvSIzeTypePopup" style="display: none">
                                <%--style="display:none"border='1' cellspacing='0' cellpadding='0' style="border-collapse:collapse"--%>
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
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead1">Pattern Master</td>
                        <td class="CTValue1">
                            <%-- <div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLPatternMaster" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtPatternMaster" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />

                            </div>--%>

                            <div id="Dv_PatternMaster">
                            </div>

                        </td>
                    </tr>

                </table>
            </td>
            <td style="vertical-align: top; width: 33%" colspan="3">
                <table style="width: 100%">
                    <tr>
                        <td colspan="2"><span class="CThead2">Last Updated Date & Time : </span>
                            <label id="LbllastDateUpdate"></label>
                        </td>

                    </tr>
                    <tr id="mvtr01">
                        <td class="CThead2" style="white-space: nowrap;">Type of Garments</td>
                        <td class="CTValue2">

                            <select id="DDLTypesOfGarments" style="width: 207px" class="DropDownNormal">
                                <option value="0">-Select-</option>
                                <option value="1">EMBROIDERY</option>
                                <option value="2">NORMAL</option>
                            </select>
                            No Of Days
                            <input type="text" id="TxtNoOfDays" style="width: 15%; text-align: right" class="TxtNumeric" onkeypress="return restrictInput(this, event,  integerOnly);" />
                        </td>
                    </tr>

                    <tr id="mvtr02">
                        <td class="CThead2">Free of Cost / Chargeable</td>
                        <td class="CTValue2">
                            <select id="DDLFreeCostChargeable" class="MDropDown" style="width: 330px; border-radius: 3px;">
                                <option value="0">FOC</option>
                                <option value="1">CHARGEABLE</option>
                            </select>
                        </td>
                    </tr>
                    <tr id="mvtr03">
                        <td class="CThead2">Sample Del. Date</td>
                        <td class="CTValue2">
                            <input type="text" id="txtSampleDelDate" style="width: 324px;" class="Textboxnormal" readonly="readonly" />
                        </td>
                    </tr>

                    <tr>
                        <td class="CThead2">
                            <label id="LblMerchant">Sample Merchant</label></td>
                        <td class="CTValue2">
                            <%--<div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLSampleMerchandiser" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtSampleMerchandiser" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>--%>

                            <div id="Dv_SampleMerchandiser">
                            </div>


                        </td>
                    </tr>
                    <tr id="mvtr04">
                        <td class="CThead2">Sample T & A</td>
                        <td class="CTValue2">
                            <select id="DDLSampleTA" class="MDropDown" style="width: 330px; border-radius: 3px;" disabled="disabled">
                                <option value="SAMPLE STATUS">SAMPLE STATUS</option>
                            </select>

                        </td>
                    </tr>
                    <tr id="mvtr05">
                        <td class="CThead2">Sampling Type</td>
                        <td class="CTValue2">

                            <%--   <select id="DDLSamplingType" class="MDropDown" style="width: 80%; border-radius: 3px;">
                                <option value="0" selected="selected">-Select-</option>
                            </select>--%>

                            <div id="DV_SamplingType" style="float: left">
                            </div>
                            <span style="float: left">
                                <input type="checkbox" id="ChkReDo" />
                                Re-DO
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2">Colour</td>
                        <td class="CTValue2">
                            <%--      <div class="select-editable" style="width: 99%; border-radius: 3px;">
                                <select id="DDLColour" class="MDropDown" style="width: 100%; border-radius: 3px;">
                                    <option style="display: none"></option>
                                </select>
                                <input id="TxtColour" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                            </div>--%>

                            <div id="DV_Colour">
                            </div>

                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2">Remarks (if any)</td>
                        <td class="CTValue2">
                            <textarea cols="25" rows="1" id="TxtRemark" class="TxtRemarks" style="width: 330px; text-transform: uppercase"></textarea>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2">Sample Image</td>
                        <td>
                                 <input type="file" id="txtfileupload" class="txt" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" />
                              <a id="lnkFile" href="javascript:void(0);" title="View"   >
                                   View
                                </a>
                        </td>
                    </tr>
                </table>
            </td>
            <td style="vertical-align: top; width: 34%" colspan="3">
                <table style="width: 100%">
                    <tr>
                        <td colspan="2"></td>
                    </tr>
                    <tr id="mvtr06">
                        <td class="CThead2" style="white-space: nowrap;">Priority</td>
                        <td class="CTValue2">
                            <select id="DDLPriority" style="width: 207px" class="DropDownNormal">
                                <option value="TOP">TOP</option>
                                <option value="MEDIUM">MEDIUM</option>
                                <option value="LOW">LOW</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2" style="white-space: nowrap;">Patt. Recv Date</td>
                        <td class="CTValue2">
                            <input type="text" id="txtPattRecvDate" style="width: 200px;" class="Textboxnormal" readonly="readonly" />
                        </td>
                    </tr>
                    <tr id="mvtr07">
                        <td class="CThead2" style="white-space: nowrap;">Pattern Stage</td>
                        <td class="CTValue2">
                            <select id="DDLPatternStage" style="width: 207px" class="DropDownNormal">
                                <option value=""></option>
                            </select>

                        </td>
                    </tr>
                    <tr id="mvtr08">
                        <td class="CThead2" style="white-space: nowrap;">GSS Date</td>
                        <td class="CTValue2">
                            <input type="text" id="txtGSSDate" style="width: 200px;" class="Textboxnormal" readonly="readonly" />
                        </td>
                    </tr>
                    <tr id="mvtr09">
                        <td class="CThead2" style="white-space: nowrap;">Last Counter</td>
                        <td class="CTValue2">
                            <select id="DDLLastCounter" style="width: 207px" class="DropDownNormal">
                                <option value="NO">NO</option>
                                <option value="YES">YES</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2" style="white-space: nowrap;">Washing</td>
                        <td class="CTValue2">
                            <select id="DDLWashing" style="width: 207px" class="DropDownNormal">
                                <option value="NO">NO</option>
                                <option value="YES">YES</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2" style="white-space: nowrap;">Fabric Remarks</td>
                        <td class="CTValue2">
                            <textarea cols="25" rows="2" id="TxtFabricRemarks" class="TxtRemarks" style="width: 200px; text-transform: uppercase"></textarea>
                        </td>
                    </tr>
                    <tr>
                        <td class="CThead2" style="white-space: nowrap;">Trim Remarks</td>
                        <td class="CTValue2">
                            <textarea cols="25" rows="2" id="TxtTrimRemarks" class="TxtRemarks" style="width: 200px; text-transform: uppercase"></textarea>
                        </td>
                    </tr>

                </table>
            </td>
        </tr>
        <tr>
            <td colspan="9" style="min-width: 100%">
                <table style="width: 100%">
                    <tr>
                        <td colspan="2" style="min-width: 20%">

                            <fieldset style="min-height: 250px">
                                <legend>Activities</legend>

                                <table id="GrdActivity">
                                </table>
                            </fieldset>
                        </td>
                        <td colspan="2" style="min-width: 40%">
                            <img src="../../../images/AddImange.jpg" id="BtnAddTrims" title="Add More trims" style="width: 25px; height: 25px; margin-left: 415px; margin-top: -5px; position: absolute" />
                            <fieldset style="min-height: 250px">
                                <legend>Trims</legend>
                                <table id="GrdTrims">
                                </table>
                            </fieldset>

                        </td>
                        <td colspan="2" style="min-width: 40%">
                            <img src="../../../images/AddImange.jpg" id="BtnAddFabric" title="Add More Fabrics" style="width: 25px; height: 25px; margin-left: 450px; margin-top: -5px; position: absolute" />
                            <fieldset style="min-height: 250px">
                                <legend>Fabric</legend>
                                <table id="GrdFabric">
                                </table>

                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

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
    <div id="DvEditDialog" style="display: none">
        <table>
            <tr>
                <td class="CThead1">Buyer
                </td>
                <td style="width: 160px;">

                    <div id="DV_SearchBuyer">
                    </div>

                    <%--<div class="select-editable" style="width: 121px; border-radius: 3px;">
                        <select id="_DDLSearchBuyer" name="D2" style="width: 137px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtSearchBuyer" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                    </div>--%>

                </td>

                <td class="CThead1">Style
                </td>
                <td style="width: 160px;">

                    <div id="DV_SearchStyle">
                    </div>

                    <%-- <div class="select-editable" style="width: 120px; border-radius: 3px;">
                        <select id="_DDLSearchStyle" name="D2" style="width: 137px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtSearchStyle" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                    </div>--%>
                </td>

                <td class="CThead1">Colour
                </td>
                <td style="width: 160px;">

                    <div id="DV_SearchColour">
                    </div>

                    <%--  <div class="select-editable" style="width: 120px; border-radius: 3px;">
                        <select id="_DDLSearchColour" name="D2" style="width: 137px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtSearchColour" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                    </div>--%>
                </td>
            </tr>
            <tr>
                <td class="CThead1">Sampling Type
                </td>
                <td>

                    <div class="select-editable" style="width: 121px; border-radius: 3px;">
                        <select id="_DDLSearchSamplingType" name="D2" style="width: 137px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>

                    </div>
                </td>

                <td class="CThead1">Reference Number
                </td>
                <td colspan="2">

                    <div id="DV_EditChallanNo">
                    </div>

                    <%--<div class="select-editable" style="width: 241px; border-radius: 3px;">
                        <select id="_DDLEditChallanNo" name="D2" style="width: 244px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtEditChallanNo" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" />
                    </div>--%>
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

    <%--    <div id="DvPatternRequest">

        <label>Pattern Ref.</label>
        <div id="DvPatternRefNo.">
        </div>

    </div>--%>
</asp:Content>

