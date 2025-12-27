<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="SampleOrder_DesignSample_DesignSample" Codebehind="DesignSample.aspx.cs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" type="text/css" />
    <script src="../../JS/SampleOrder_Js/DesignSample/DesignSample-1.9.js" type="text/javascript"></script>

    <link href="../../css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" type="text/css" />
    <link href="../../css/css/jquery.treefilter.css" rel="stylesheet" />

    <link href="../../css/SampleBuyerOrder/css/nanogallery.woff.css" rel="stylesheet" />
    <link href="../../css/SampleBuyerOrder/css/nanogallery.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery.treefilter.js"></script>
    <script src="../../JS/SampleOrder_Js/DesignSample/jquery.nanogallery.js"></script>
    <script src="../../JS/SampleOrder_Js/Permission_Js.js"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <style>
         .ui-igcombo-list {
            min-height: 300px !important;
        }

        #cb_GrdSampleBuyerOrder {
            display: none;
        }

        #cb_dvChallanGrid {
            display: none;
        }

        .nanoLogo {
            display: none !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HIPAddress" />
    <input type="hidden" id="HLoginName" />
    <input type="hidden" id="HBoughtOwn" />
    <input type="hidden" id="HCountPageload" />
    <input type="hidden" id="HSelBuyer" />
    <input type="hidden" id="HSelBrand" />
    <input type="hidden" id="HSelStyle" />
    <input type="hidden" id="HSelMerchant" />
    <input type="hidden" id="HSelUnit" />
    <input type="hidden" id="HAllViewKeyCompcode" />
    <input type="hidden" id="HDirect" />
    <input type="hidden" id="HAllSelKey1" />

    <table cellspacing="0" cellpadding="0">
        <tr>

            <td style="padding-top: 30px; position: inherit; margin-left: -128px; z-index: 1;">
                <div style="overflow: auto; height: 452px; width: 150px; border-left: 1px solid rgb(166, 201, 226); border-bottom: 1px solid rgb(166, 201, 226); background-color: rgb(252, 253, 253);">
                    <select class="dropdown-content" id="DDLHead" style="margin-top: -30px; position: absolute;">
                        <option value="0">BOUGHT SAMPLE </option>
                        <option value="1" selected="selected">DESIGN SAMPLE </option>
                        <option value="2">PRODUCTION STYLE  </option>
                        <option value="3">SAMPLE CHALLAN RECEIVE </option>
                    </select>

                    <input type="search" id="my-search" placeholder="Search" style="border-right: 1px solid rgb(166, 201, 226); border-top: 1px solid rgb(166, 201, 226); border-bottom: 1px solid rgb(166, 201, 226); border-left: none; font-family: Calibri; height: 46px; background-color: rgb(223, 239, 252);">


                    <ul id="my-tree">
                        <li>
                            <div style="font-family: Calibri; font-size: 14px; font-weight: bold;">Unit</div>
                            <ul id="ULUnit" class="Unitlist">
                            </ul>
                        </li>

                        <li>
                            <div style="font-family: Calibri; font-size: 14px; font-weight: bold;">Buyer</div>
                            <ul id="ULBuyer" class="Buyerlist">
                            </ul>
                        </li>

                        <li>
                            <div style="font-family: Calibri; font-size: 14px; font-weight: bold;">Brand</div>
                            <ul id="ULBrand" class="Brandlist">
                            </ul>
                        </li>

                        <li>
                            <div style="font-family: Calibri; font-size: 14px; font-weight: bold;">Style</div>
                            <ul id="ULStyle" class="Stylelist">
                            </ul>

                        </li>

                        <li>
                            <div style="font-family: Calibri; font-size: 14px; font-weight: bold;">Developed By</div>
                            <ul id="ULMerchant" class="Merchantlist">
                            </ul>

                        </li>
                    </ul>
                </div>
            </td>
            <td>
                <table style="margin-left: -4px;">
                    <tr>

                        <td style="width: 100px"></td>

                        <td style="width: 188px" align="right" class="Heading">From Date:
                            <input type="text" class="Datetext" id="TxtFromDate" placeholder="From Date" /></td>
                        <td style="width: 170px" align="left" class="Heading">To Date:  
                            <input type="text" class="Datetext" id="TxtTodate" placeholder="To Date" /></td>

                        <%--   <td style="width: 100px;">
                            <input type="text" id="TxtUniversalSearch" class="Normaltext" placeholder="SEARCH" />
                        </td>--%>
                        <td style="width: 50px">
                            <select id="ddlType">
                                <option value="0">All</option>
                                <option value="1" selected="selected">With OutImage</option>
                                <option value="2">With Image</option>
                            </select>
                        </td>
                        <%--  <td style="width: 50px" align="right">
                           
                        </td>--%>

                        <td style="width: 70px" align="right" colspan="3">
                            <input type="button" id="BtnPrint" value="Print" class="Button" />
                            <div id="DvPrintArea" style="display: none; z-index: 9999; position: absolute;">
                                <textarea id="TxtAllprintKey"></textarea>
                            </div>
                            <input type="button" id="BtnGenerateChallan" style="width: 110px;" value="Generate Challan" class="Button" />
                            <input type="button" id="BtnViewSketch" title="Print Catalogue" value="View Catalogue" class="Button" style="width: 110px" />
                            <input type="button" id="BtnAddNewOrder" value="Add" class="Button" style="display: none" />

                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" align="center">
                            <div id="DivMainGrd">
                                <table id="GrdSampleBuyerOrder"></table>
                                <div id="GrdSampleBuyerOrderpaging"></div>
                            </div>


                        </td>
                    </tr>
                </table>

                <div id="Div_Report" style="display: none">
                    <div id="dv_container">
                    </div>
                </div>

                <div id="DivaddSampleBuyer">
                    <%-- style="display: none">--%>
                    <table style="width: 850px">
                        <tr>
                            <td class="Heading">Ref No :</td>
                            <td class="Heading" style="padding-left: 1px !important">
                                <label id="LblRefNo" style="font-size: 14px;"></label>
                            </td>
                            <td></td>
                            <td></td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td></td>
                            <td align="right" style="padding-right: 4px">
                                <input type="button" id="BtnSave" value="Save" class="Button" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Heading" style="width: 60px">Buyer <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <label id="lblBuyer"></label>
                                <div class="select-editable" style="width: 118px; border-radius: 3px; display: none;">
                                    <%--  <input id="TxtBuyer" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 99999;" />--%>
                                    <select id="DDLBuyer" class="BDropDropDown" style="position: absolute; z-index: 9999;"></select>

                                </div>

                            </td>
                            <td class="Heading" style="width: 70px; display: none;">Brand</td>
                            <td style="display: none;">
                                <label id="lblBand"></label>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <input id="TxtBrand" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 99999;" disabled="disabled" />
                                    <select id="DDLBrand" class="BDropDropDown" style="position: absolute; z-index: 9999;" disabled="disabled"></select>
                                </div>
                            </td>
                            <td class="Heading" style="width: 95px">Style <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <label id="lblStyle"></label>
                                <input type="text" id="TxtNewStyle" class="Normaltext" style="display: none;" onclick="this.select();" disabled="disabled" /></td>
                            <td class="Heading" style="width: 70px">Desc. <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <label id="lblDesc"></label>
                                <div class="select-editable" style="width: 118px; border-radius: 3px; display: none;">
                                    <input id="TxtDesc" type="text" placeholder="-Select-" onclick="this.select();" style="display: none; position: absolute; z-index: 99999;" disabled="disabled" />
                                    <select id="DDLDesc" class="BDropDropDown" name="D1" style="display: none; position: absolute; z-index: 9999;" disabled="disabled"></select>

                                </div>

                            </td>
                        </tr>
                        <tr style="display: none;">
                            <td class="Heading">Size</td>
                            <td>
                                <input type="text" id="TxtSize" class="Normaltext" onclick="this.select();" style="width: 60px !important" disabled="disabled" /></td>
                            <td class="Heading">Price/Curr. <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <input type="text" id="TxtPrice" class="Numerictext" onclick="this.select();" onkeypress="return restrictInput(this, event, integerOnly);" disabled="disabled" />
                                <select id="DDLCurrency" class="BDropDown" name="DDLCurrency" style="width: 56px" disabled="disabled"></select>
                            </td>
                            <td class="Heading">Purchase Date <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <input type="text" id="TxtpurchaseDate" class="Datetext" onclick="this.select();" disabled="disabled" /></td>

                            <td class="Heading">Purchased By <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <select id="DDLPurchasedBy" class="BDropDropDown" name="D2" style="position: absolute; z-index: 9800;" disabled="disabled">
                                    </select>
                                    <input id="TxtPurchasedBy" onclick="this.select();" placeholder="-Select-" type="text" style="position: absolute; z-index: 9900;" disabled="disabled" />
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td class="Heading">Fabric <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <label id="lblfabric"></label>
                                <div class="select-editable" style="width: 118px; border-radius: 3px; display: none;">
                                    <select id="DDLFabric" class="BDropDropDown" style="position: absolute; z-index: 9800;" disabled="disabled"></select>
                                    <input id="TxtFabric" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" disabled="disabled" />
                                </div>
                            </td>
                            <td class="Heading">Print</td>
                            <td>
                                <label id="lblPrint"></label>
                                <div class="select-editable" style="width: 118px; border-radius: 3px; display: none;">
                                    <select id="DDLPrint" class="BDropDropDown" style="position: absolute; z-index: 9800;" disabled="disabled"></select>
                                    <input id="TxtPrint" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" disabled="disabled" />
                                </div>
                            </td>
                            <td class="Heading">Colour</td>
                            <td>
                                <label id="lblColor"></label>
                                <div class="select-editable" style="width: 118px; border-radius: 3px; display: none;">
                                    <select id="DDLColour" class="BDropDropDown" style="position: absolute; z-index: 9800;" disabled="disabled"></select>
                                    <input id="TxtColour" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" disabled="disabled" />
                                </div>
                            </td>

                            <td class="Heading" style="display: none;">Quality</td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px; display: none;">
                                    <input id="TxtQuality" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9600;" disabled="disabled" />
                                    <select id="DDLQuality" class="BDropDropDown" style="position: absolute; z-index: 9578;" disabled="disabled"></select>

                                </div>

                            </td>
                        </tr>

                        <tr style="display: none;">
                            <td class="Heading">Season</td>
                            <td>
                                <input type="text" class="Normaltext" id="TxtSeason" style="text-transform: uppercase" disabled="disabled" /></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                        </tr>
                        <%--   <tr>
                            <td class="Heading">Remarks</td>
                            <td colspan="7">
                                <textarea id="TxtRemarks" cols="94" rows="3" style="resize: none; text-transform: uppercase" placeholder="Remarks"></textarea>
                            </td>
                        </tr>--%>
                        <tr>
                            <td colspan="8" align="center">


                                <table>
                                    <tr>

                                        <td colspan="3" align="center">

                                            <div class="fileUpload btn btn-info" id="MainDiv1">
                                                <span>Upload</span>
                                                <input type="file" id="txtfileupload1" class="upload" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(1,this);" />
                                            </div>
                                            <div id="DivPic1" style="border: 1px solid black; display: none" class="zoomin frame"></div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <div id="DVSkecth">
                        <div id="nanoGallery2">
                        </div>
                    </div>
                </div>
            </td>
        </tr>
    </table>
        <div id="ImageHandle" style="display: none; position: absolute; width: 180px; height: 140px"></div>
    <div id="DvChallanPopup">
        <table>
            <tr>

                <td style="width: 80px" class="Heading">Challan#/Date</td>
                <td class="Heading">
                    <label id="LblChallanNo"></label>
                    &nbsp;&nbsp;
                            /
                            &nbsp;&nbsp;
                            <label id="LblChallanDate"></label>
                </td>
                
                 <td class="Heading">Status</td>
                <td>        <select id="DDLStatus" class="BDropDown">
                                <option value="1">Returnable</option>
                                <option value="0" selected="selected">Non Returnable</option>
                            </select>
                </td>
            </tr>
            <tr>
                <td class="Heading">
                    <label>Party</label>
                </td>
                <td>
                    <div id="ddlParty">
                    </div>
                </td>
                <td class="Heading"></td>
                <td>       
                     <input type="button" id="BtnChallanSave" value="Save" class="Button" />
                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <label id="lblAddress"></label>
                </td>
                <td></td>
                <td>                    

                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <table id="dvChallanGrid"></table>
                    <div id="dvChallanGridpaging"></div>
                </td>
            </tr>
        </table>
    </div>

    <div id="DvPendingcart" class="CpendingChallan" style="display: none;">
        <table width="100%" border="1" cellpadding="0" cellspacing="0">
            <tr>
                <td style="float: right; border: none;" colspan="3">
                    <input type="button" id="BtnPendingCart" style="width: 55px; height: 25px; background-color: #6395E0; color: white" value="Save" />
                    <input type="button" id="BtnCancelCart" style="width: 60px; height: 25px; background-color: #6395E0; color: white" value="Discard" />
                </td>
            </tr>
        </table>
        <div style="height: 200px; width: 100%; overflow-y: auto">
            <table id="TblPendingCart" border="1" cellpadding="0" cellspacing="0" width="100%">
            </table>
        </div>
    </div>

    <script>
        $(function () {

            var tree = new treefilter($("#my-tree"), {
                searcher: $("input#my-search"),
                multiselect: false
            });
        });
    </script>
</asp:Content>

