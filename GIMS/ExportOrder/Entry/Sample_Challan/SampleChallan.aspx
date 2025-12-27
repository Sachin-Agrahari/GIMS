<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_SampleChallan" Codebehind="SampleChallan.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/jscript" ></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"  type="text/jscript"  ></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/grid.locale-en.js"  type="text/jscript"  ></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js"  type="text/jscript"  ></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="../../../css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" />
    <script src="/JS/SampleChallan_JS/SampleChallan-4.0.js"  type="text/jscript"  ></script>

    <style type="text/css">
        .Gselect-editable {
            position: relative;
            background-color: white;
            border: 1px solid #CCC;
            width: 120px;
            height: 18px;
            height: 24px;
        }

            .Gselect-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 13px;
                border: none;
                width: 120px;
                margin: 0;
                height: 24px;
            }

            .Gselect-editable input {
                border-style: none;
                border-color: inherit;
                border-width: medium;
                position: absolute;
                top: 0px;
                left: 0px;
                width: 101px;
                padding: 1px;
                font-size: 12px;
                height: 22px;
            }

            .Gselect-editable select:focus, .select-editable input:focus {
                outline: none;
            }

        #jqgh_GrdSampleOrderChallan_Qty, #jqgh_GrdSampleOrderChallan_Rate {
            text-align: right !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HUsername" />
    <input type="hidden" id="HCompname" />

    <input type="hidden" id="HsoftUserName" />

    <input type="hidden" id="HDispatch_Compcode" />    
    <input type="hidden" id="HUnitInHouse" />

    <table cellspacing="0" cellpadding="0">
        <tr>

            <td>
                <table style="margin-left: -4px;">
                    <tr>

                        <td style="width: 180px" class="MainHeading" colspan="2">Sample Challan</td>
                        <td style="width: 50px" align="left" class="Heading"></td>

                        <td class="Heading" colspan="3" align="right">
                            <input type="button" id="BtnRefresh" value="Refresh" class="Button" style="width: 60px" />
                            <input type="button" id="BtnPrint" value="Print" class="Button" style="width: 60px" />
                            <input type="button" id="BtnOpen" value="Open" class="Button" style="width: 60px" />
                            <input type="button" id="BtnSave" value="Save" class="Button" style="width: 60px" />
                            <input type="button" id="BtnUpdate" value="Update" class="Button" style="width: 60px" />

                        </td>

                    </tr>
                    <tr>
                        <td colspan="6">
                            <hr />
                        </td>
                    </tr>
                    <tr>

                        <td style="width: 80px" class="Heading">Challan#/Date</td>

                        <td align="left" class="Heading">
                            <label id="LblChallanNo"></label>
                            &nbsp;&nbsp;
                            /
                            &nbsp;&nbsp;
                            <label id="LblChallanDate"></label>


                            <%--<input type="text" id="TxtChallanDate" class="textDate" disabled="disabled" />--%>
                        </td>

                        <td align="left" class="Heading">Status</td>

                        <td align="left" class="Heading">
                            <select id="DDLStatus" class="BDropDown">
                                <option value="0" selected="selected">Returnable</option>
                                <option value="1">Non Returnable</option>
                            </select></td>

                        <td style="width: 70px" class="Heading"></td>

                        <td style="width: 70px" align="right"></td>
                    </tr>

                    <tr>
                        <td style="width: 80px" class="Heading">Party Name</td>

                        <td align="left" class="Heading">
                            <div id="StyeHideShow">
                                <input type="hidden" id="HAllSelPartyId" />
                                <div class="Gselect-editable" style="width: 350px; border-radius: 3px;">
                                    <select id="_DDLParty" name="D2" style="width: 350px; border-radius: 3px;">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="_txtParty" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" style="width: 330px;" />
                                </div>

                            </div>
                        </td>
                        
                        <td align="left" class="Heading" colspan="3">
                            <label id="lblFromParty"></label>
                        </td>

                        <td style="width: 70px" align="right">
                            <input type="button" id="BtnAdd" value="Add row" class="Button" /></td>
                    </tr>
                    <tr>

                        <td style="width: 80px" class="Heading">&nbsp;</td>

                        <td align="left" class="Heading" colspan="5">
                            <label id="LblPartyAddress"></label>
                        </td>

                    </tr>
                    <tr>
                        <td colspan="6" align="center">
                            <div id="DivMainGrd">
                                <table id="GrdSampleOrderChallan"></table>

                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <div id="DvDilogueAddnew" style="display: none">
        <table>
            <tr>

                <td class="Heading">Buyer 
                </td>

                <td>

                    <input type="hidden" id="HAllSelBuyerId" />
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLBuyer" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtBuyer" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="0" />
                    </div>

                </td>

                <td class="Heading">Style 
                </td>

                <td>
                    <input type="hidden" id="HAllSelStyleId" />
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLStyle" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtStyle" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="1" />
                    </div>

                </td>

                <td class="Heading">Key Number 
                </td>

                <td>
                    <input type="hidden" id="HAllSelKey_Number" />
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLKey_Number" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtKey_Number" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="2" />
                    </div>

                </td>

            </tr>

            <tr>
                <td class="Heading">FOB
                </td>
                <td>
                    <input id="txtFOB" type="text" class="textNumeric" onkeypress='return restrictInput(this, event, integerOnly);' />
                </td>
                <td class="Heading">Currency
                </td>
                <td>
                    <select id="ddlCurrency" style="width: 120px; border-radius: 3px;">
                    </select>
                </td>
                <td></td>
                <td></td>
            </tr>

            <tr>
                <td class="Heading">Type 
                </td>

                <td>
                    <input type="hidden" id="HAllSelTypeId" />
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLType" name="D2" style="width: 120px; border-radius: 3px;" tabindex="3">
                            <option value="O">Sample</option>
                            <option value="F">Fabric</option>
                            <option value="A">Accessory</option>
                        </select>
                    </div>
                </td>

                <td class="Heading">Item 
                </td>

                <td>
                    <input type="hidden" id="HAllSelItemId" />
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLItem" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtItem" style="text-transform: uppercase;" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="4" />
                    </div>

                </td>



                <td class="Heading">Colour 
                </td>

                <td>
                    <input type="hidden" id="HAllSelColourId" />
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLColour" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtColor" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="5" />
                    </div>

                </td>


            </tr>

            <tr>
                <td class="Heading">Sampling Type 
                </td>
                <td>
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLSamplingType" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtSamplingType" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="6" />
                    </div>
                </td>
                <td class="Heading">Merchant 
                </td>
                <td>
                    <input type="hidden" id="HAllSelMerchantId" />
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLMerchant" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtMerchant" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="7" />
                    </div>
                </td>
                <td class="Heading">UOM 
                </td>
                <td>
                    <input type="hidden" id="HAllSelUOMId" />
                    <div class="Gselect-editable" style="width: 118px; border-radius: 3px;">
                        <select id="_DDLUOM" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtUOM" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" tabindex="8" />
                    </div>

                </td>
            </tr>

            <tr>
                <td class="Heading">Approx Rate
                </td>
                <td>
                    <input id="TxtRate" type="text" value="200" class="textNumeric" onkeypress='return restrictInput(this, event, integerOnly);' tabindex="9" />
                </td>
                <td class="Heading">Qty 
                </td>
                <td>
                    <input id="TxtQty" type="text" value="0" class="textNumeric" onkeypress='return restrictInput(this, event, integerOnly);' tabindex="10" />
                </td>
                <td class="Heading">TRF Ref. #
                </td>
                <td>
                    <select id="ddlTRFRef" style="width: 120px;">
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Heading">Remarks</td>
                <td colspan="5">
                    <textarea cols="68" rows="2" id="txtRemarks" class="textRemarks" tabindex="11"></textarea>
                </td>
            </tr>
            <tr>
                <td class="Heading"></td>
                <td colspan="5" align="right">
                    <input type="button" id="BtnDelete" value="Delete" class="Button" style="display: none" />
                    <input type="button" id="BtnAddNew" value="Add" class="Button" tabindex="12" />
                    <input type="button" id="BtnClose" value="Close" class="Button" />
                </td>
            </tr>
        </table>
    </div>

    <div id="DvDialogEdit" style="display: none">
        <table style="width: 100%">
            <tr>
                <td colspan="2">
                    <input id="_txtEditChallanNo" type="text" title="Press Enter for Search Challan" style="width: 200px" placeholder="Search Challan Here" />
                </td>
                <%--    <td class="Heading">
                    Challan No--%>
                <%-- <div class="Gselect-editable" style="width: 120px; border-radius: 3px;">
                        <select id="_DDLEditChallanNo" name="D2" style="width: 120px; border-radius: 3px;">
                            <option style="display: none"></option>
                        </select>
                        <input id="_txtEditChallanNo" type="text" value="-Select-" onfocus="if(this.value.trim()=='-Select-') this.value='';" onblur="if(this.value.trim()=='') this.value='-Select-';" onclick="this.select();" />
                    </div>--%>
                <%--   </td>--%>

                <td align="right" style="padding-right: 10px;">
                    <input type="button" id="BtnShow" value="Show" class="Button" />
                </td>

            </tr>
            <tr>
                <td colspan="3">
                    <table id="GrdOpenChallan"></table>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

