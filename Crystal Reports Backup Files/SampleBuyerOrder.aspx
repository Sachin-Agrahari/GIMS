<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="SampleOrder_SampleBuyerOrder" Codebehind="SampleBuyerOrder.aspx.cs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" type="text/css" />

    <script src="../../JS/SampleOrder_Js/SampleBuyerOrder/SampleBuyerOrder-1.3.js" type="text/javascript"></script>
    <link href="../../css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" type="text/css" />
    <link href="../../css/css/jquery.treefilter.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery.treefilter.js"></script>
    <script src="../../JS/SampleOrder_Js/Permission_Js-1.0.js"></script>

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

    <table cellspacing="0" cellpadding="0">
        <tr>
            <td style="padding-top: 30px; position: inherit; margin-left: -128px; z-index: 1;">
                <div style="overflow: auto; height: 452px; width: 150px; border-left: 1px solid rgb(166, 201, 226); border-bottom: 1px solid rgb(166, 201, 226); background-color: rgb(252, 253, 253);">
                    <select class="dropdown-content" id="DDLHead" style="margin-top: -30px; position: absolute;">
                        <option value="0" selected="selected">BOUGHT SAMPLE </option>
                        <option value="1">DESIGN SAMPLE </option>
                        <option value="2">PRODUCTION STYLE  </option>
                        <option value="3">SAMPLE CHALLAN RECEIVE </option>
                    </select>

                    <input type="search" id="my-search" placeholder="Search" style="border-right: 1px solid rgb(166, 201, 226); border-top: 1px solid rgb(166, 201, 226); border-bottom: 1px solid rgb(166, 201, 226); border-left: none; font-family: Calibri; height: 46px; background-color: rgb(223, 239, 252);">

                    <ul id="my-tree">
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
                            <div style="font-family: Calibri; font-size: 14px; font-weight: bold;">Purchase By</div>
                            <ul id="ULMerchant" class="Merchantlist">
                            </ul>

                        </li>
                    </ul>
                </div>
            </td>
            <td>
                <table style="margin-left: -4px;">
                    <tr>

                        <td style="width: 650px" class="MainHeading">

                            <%--    <label id="lblmainheading">SAMPLE PURCHASE DETAIL</label>--%>
                          
                        </td>
                        <td>
                            <input type="text" id="TxtUniversalSearch" class="Normaltext" placeholder="SEARCH" />
                        </td>
                        <td style="width: 130px" align="right">
                            <input type="button" id="BtnViewSketch" value="View Catalogue" class="Button" style="width: 110px" />
                        </td>
                        <td style="width: 70px" align="right">

                            <input type="button" id="BtnAddNewOrder" value="Add" class="Button" />

                        </td>
                    </tr>
                    <tr>
                        <td colspan="7" align="center">
                            <div id="DivMainGrd">
                                <table id="GrdSampleBuyerOrder"></table>
                                <div id="GrdSampleBuyerOrderpaging"></div>
                            </div>


                        </td>
                    </tr>
                </table>
                <div id="DivaddSampleBuyer">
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
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <input id="TxtBuyer" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 99999;" />
                                    <select id="DDLBuyer" class="BDropDropDown" style="position: absolute; z-index: 9999;"></select>

                                </div>

                            </td>
                            <td class="Heading" style="width: 70px">Brand</td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <input id="TxtBrand" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 99999;" />
                                    <select id="DDLBrand" class="BDropDropDown" style="position: absolute; z-index: 9999;"></select>

                                </div>
                            </td>
                            <td class="Heading" style="width: 95px">Style <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <input type="text" id="TxtNewStyle" class="Normaltext" onclick="this.select();" /></td>
                            <td class="Heading" style="width: 70px">Desc. <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <input id="TxtDesc" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 99999;" />
                                    <select id="DDLDesc" class="BDropDropDown" name="D1" style="position: absolute; z-index: 9999;"></select>

                                </div>

                            </td>
                        </tr>

                        <tr>
                            <td class="Heading">Size</td>
                            <td>
                                <input type="text" id="TxtSize" class="Normaltext" onclick="this.select();" style="width: 60px !important" /></td>
                            <td class="Heading">Price/Curr. <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <input type="text" id="TxtPrice" class="Numerictext" onclick="this.select();" onkeypress="return restrictInput(this, event, integerOnly);" />
                                <select id="DDLCurrency" class="BDropDown" name="DDLCurrency" style="width: 56px"></select>


                            </td>
                            <td class="Heading">Purchase Date <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <input type="text" id="TxtpurchaseDate" class="Datetext" onclick="this.select();" /></td>

                            <td class="Heading">Purchased By <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <select id="DDLPurchasedBy" class="BDropDropDown" name="D2" style="position: absolute; z-index: 9800;">
                                    </select>
                                    <input id="TxtPurchasedBy" onclick="this.select();" placeholder="-Select-" type="text" style="position: absolute; z-index: 9900;" />
                                </div>
                            </td>
                        </tr>

                        <tr>
                            <td class="Heading">Fabric <span style="color: red; font-weight: bold; font-size: 11px">*</span></td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <select id="DDLFabric" class="BDropDropDown" style="position: absolute; z-index: 9800;"></select>
                                    <input id="TxtFabric" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" />
                                </div>


                            </td>
                            <td class="Heading">Print</td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <select id="DDLPrint" class="BDropDropDown" style="position: absolute; z-index: 9800;"></select>
                                    <input id="TxtPrint" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" />
                                </div>

                            </td>
                            <td class="Heading">Colour</td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <select id="DDLColour" class="BDropDropDown" style="position: absolute; z-index: 9800;"></select>
                                    <input id="TxtColour" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9900;" />
                                </div>
                            </td>

                            <td class="Heading">Quality</td>
                            <td>
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <input id="TxtQuality" type="text" placeholder="-Select-" onclick="this.select();" style="position: absolute; z-index: 9600;" />
                                    <select id="DDLQuality" class="BDropDropDown" style="position: absolute; z-index: 9578;"></select>

                                </div>

                            </td>
                        </tr>

                        <tr>
                            <td class="Heading">Season</td>
                            <td>
                                <input type="text" class="Normaltext" id="TxtSeason" style="text-transform: uppercase" /></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td class="Heading">Remarks</td>
                            <td colspan="7">
                                <textarea id="TxtRemarks" cols="94" rows="3" style="resize: none; text-transform: uppercase" placeholder="Remarks"></textarea>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8" align="center">
                                <div style="max-width: 850px; max-height: 170px; overflow-x: auto;">
                                    <div id="dv_Image" >
                                    </div>
                                </div>

                              <%--  <table style="display: none;">
                                    <tr>
                                        <td>
                                            <div class="fileUpload btn btn-info" id="MainDiv1">
                                                <span>Upload</span>
                                                <input type="file" id="txtfileupload1" class="upload" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf"
                                                    onchange="UploadImag1(1,this);" />
                                            </div>
                                            <div id="DivPic1" style="border: 1px solid black; display: none" class="zoomin frame"></div>
                                        </td>
                                        <td>
                                            <div class="fileUpload btn btn-info" id="MainDiv2">
                                                <span>Upload</span>
                                                <input type="file" id="txtfileupload2" class="upload" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(2,this);" />
                                            </div>
                                            <div id="DivPic2" style="border: 1px solid black; display: none" class="zoomin frame"></div>
                                        </td>
                                        <td>
                                            <div class="fileUpload btn btn-info" id="MainDiv3">
                                                <span>Upload</span>
                                                <input type="file" id="txtfileupload3" class="upload" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(3,this);" />
                                            </div>
                                            <div id="DivPic3" style="border: 1px solid black; display: none" class="zoomin frame"></div>
                                        </td>
                                    </tr>
                                </table>--%>

                            </td>
                        </tr>
                    </table>

                </div>
            </td>
        </tr>
    </table>
    <script>
        $(function () {

            var tree = new treefilter($("#my-tree"), {
                searcher: $("input#my-search"),
                multiselect: false
            });
        });
    </script>
</asp:Content>

