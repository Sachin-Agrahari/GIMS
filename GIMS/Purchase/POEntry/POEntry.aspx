<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Purchase_POEntry_POEntry" Codebehind="POEntry.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <script src="../../JS/JQueryCommonfiles/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../JS/JQueryCommonfiles/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../JS/JQueryCommonfiles/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/JQueryCommonfiles/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../JS/JQueryCommonfiles/jquery.jqGrid.min.js" type="text/javascript"> </script>
    <link href="../../JS/POEntryJS/jqgrid.css" rel="stylesheet" />
    <link href="../../JS/POEntryJS/POEntrypage.css" rel="stylesheet" />
    <script src="../../JS/POEntryJS/PoEntryPage.js" type="text/javascript"></script>

    <style type="text/css">
        .tabs-menu {
            height: 30px;
            float: left;
            clear: both;
        }

            .tabs-menu li {
                height: 30px;
                line-height: 30px;
                float: left;
                margin-right: 10px;
                background-color: #ccc;
                border-top: 1px solid #d4d4d1;
                border-right: 1px solid #d4d4d1;
                border-left: 1px solid #d4d4d1;
            }

                .tabs-menu li.current {
                    position: relative;
                    background-color: #fff;
                    border-bottom: 1px solid #fff;
                    z-index: 5;
                }

                .tabs-menu li a {
                    padding: 10px;
                    text-transform: uppercase;
                    color: #fff;
                    text-decoration: none;
                }

            .tabs-menu .current a {
                color: #2e7da3;
            }

        .tab {
            border: 1px solid #d4d4d1;
            background-color: #fff;
            float: left;
            margin-bottom: 20px;
            width: auto;
        }

        .tab-content {
            width: 660px;
            padding: 20px;
            display: none;
        }

        #tab-1 {
            display: block;
        }
    </style>

    <script type="text/javascript">
        jQuery(document).ready(function () {
            jQuery('.tabs .tab-links a').on('click', function (e) {
                var currentAttrValue = jQuery(this).attr('href');

                // Show/Hide Tabs
                jQuery('.tabs ' + currentAttrValue).show().siblings().hide();

                // Change/remove current tab to active
                jQuery(this).parent('li').addClass('active').siblings().removeClass('active');

                e.preventDefault();
            });
        });
    </script>
    <style type="text/css">
        .auto-style16 {
            color: #666666;
            width: 5%;
            text-align: left;
            /*padding-left: 9px;*/
            vertical-align: top;
            /*height: 30px;*/
        }

        /*.ReqseacrhPnl {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -6px 11px 2px #888888;
            display: normal;
            width: 1000px;
        }*/
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <table width="95%">
            <tr>


                <td style="text-align: left; font-family: Calibri;" colspan="3">


                    <table width="100%">
                        <tr>
                            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px; width: 74%; padding-left: 58px;">Fabric Purchase Order
                                
                            
                                
                            </td>
                            <td>
                                <input type="button" id="btn_Search" class="btnCssPage" value="Search" runat="server" /></td>
                            <td>
                                <input type="button" id="btn_New" class="btnCssPage" value="Reset" /></td>
                            <td>
                                <input type="button" id="btn_Save" class="btnCssPage" value="Save" /></td>
                            <td style="text-align: left; font-family: Calibri; font-weight: bold; font-size: 18px; width: 6.5%">

                            </td>
                        </tr>
                    </table>



                </td>


            </tr>
            <tr>
                <td>
                    <hr style="width: 90%" />

                </td>

            </tr>
            <tr>
                <td align="center">

                    <table id="TblDet" class="tbltextbox" style="text-align: left;">
                        <tr>
                            <td class="auto-style4"><strong>Fabric  </strong></td>
                            <td class="auto-style2">

                                <select id="DDLfabric" class="selectInner">
                                    <option value="1">Process</option>
                                    <option value="2">Grey</option>
                                </select>
                            </td>
                            <td class="auto-style3"><strong style="text-align: left">Purchase Type</td>
                            <td class="auto-style15">

                                <select id="Dll_purchasetype" class="selectInner">
                                    <option value="1">Local</option>
                                    <option value="2" selected="selected">Imported</option>
                                </select>
                            </td>
                            <td class="SmallTitle"><strong>Status</strong></td>
                            <td class="auto-style2">

                                <select id="DDLstatus" class="selectInner">
                                    <option value="1">Fresh</option>
                                    <option value="">Reorder</option>
                                </select></td>

                            <td class="auto-style3"><strong>Puchase Status</strong></td>
                            <td class="auto-style2">

                                <select id="DDLPustatus" class="selectInner">
                                    <option value="0">FRESH</option>
                                    <option value="1">PROCESS</option>
                                    <option value="2">SAMPLE</option>
                                    <option value="3">SOUTH</option>
                                </select></td>

                            <td class="auto-style16"><strong>Unit</strong></td>
                            <td class="auto-style2">

                                <select id="DDLunit" class="selectInner">
                                </select></td>
                        </tr>
                        <tr>
                            <td class="auto-style4"><strong>PO No </strong></td>
                            <td class="auto-style2">
                                <label id="LblPONo" style="color: red; vertical-align: central">PL15-1023</label>
                            </td>
                            <td class="auto-style3"><strong style="text-align: left">Vendor </strong></td>
                            <td class="auto-style15">
                                <select id="DDLVendor" class="selectInner">
                                </select>
                            </td>
                            <td class="SmallTitle"><strong>Req No</strong></td>
                            <td class="auto-style2">
                                <div id="updownreqnDetal">
                                    <input type="text" id="TxtReqNo" class="txtReqNo" />
                                    <span style="vertical-align: middle; padding-top: 10px;">
                                        <img id="imgsearchReqNo" src="../../images/Search.png" height="15px" width="15px" alt="reqno" />
                                    </span>
                                    <div id="DDL_Reqno" class="Stylemultiselect" style="width: 130px; z-index: 9990; position: absolute;">
                                        <input type="text" id="txtReqsearch" class="SeachSelecttxtInner" placeholder="search" />
                                        <div id="divheckedValue" style="width: 130px; height: 50px; overflow: auto; z-index: 9990; position: relative; font-family: Calibri; font-size: 13px"></div>
                                        <hr />
                                        <div id="DivAllReqno" style="overflow: auto; width: 130px; height: 101px; z-index: 9990; position: relative; background-color: white; font-family: Calibri; font-size: 13px">
                                        </div>
                                    </div>
                                </div>
                            </td>
                            <td class="auto-style3"><strong>Order Date</strong></td>
                            <td class="auto-style2">

                                <input type="text" id="TxtOrderDate" class="SelecttxtInner" />

                            </td>

                            <td class="auto-style16"></td>
                            <td class="auto-style2"></td>
                        </tr>


                        <tr>
                            <td class="auto-style4"><strong>Del. Date </strong></td>
                            <td class="auto-style2">
                                <input type="text" id="TxtdelDate" class="SelecttxtInner" />
                            </td>
                            <td class="auto-style3"><strong style="text-align: left">Rate</strong></td>
                            <td class="auto-style15">
                                <input type="text" id="TxtRate" value="0" class="Txtnumeric" />
                            </td>
                            <td class="SmallTitle"></td>
                            <td class="auto-style2"></td>

                            <td class="auto-style3"></td>
                            <td class="auto-style2"></td>

                            <td class="auto-style16"></td>
                            <td class="auto-style2"></td>
                        </tr>

                        <tr>
                            <td class="auto-style4"><strong>End Date </strong></td>
                            <td class="auto-style2">
                                <input type="text" id="TxtendDate" class="SelecttxtInner" />
                            </td>
                            <td class="auto-style3"><strong style="text-align: left">PO Coordinator</strong></td>
                            <td class="auto-style15">
                                <select id="DDLPOCodinator" class="selectInner"></select>
                            </td>
                            <td class="SmallTitle"><strong style="text-align: left">Con.Person</strong></td>
                            <td class="auto-style2">
                                <select id="DDLConPerson" class="selectInner"></select>

                            </td>

                            <td class="auto-style3"><strong style="text-align: left">Bulk In House Dt</strong></td>
                            <td class="auto-style2">
                                <input type="text" id="TxtBulkinhouseDate" class="SelecttxtInner" />
                            </td>

                            <td class="auto-style2"></td>
                            <td class="auto-style2" align="left">
                                <input type="checkbox" id="ChkFOC" class="chekbox" />
                                <strong>FOC</strong>
                            </td>
                        </tr>

                    </table>

                </td>
            </tr>
            <tr>
                <td>
                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="250px" Width="86%" Style="padding-left: 6%;">
                        <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel1" align="center">
                            <HeaderTemplate>PO Summary</HeaderTemplate>
                            <ContentTemplate>

                                <table id="GrdPOmain"></table>
                                <div id="GrdPOmainpaging"></div>

                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel runat="server" HeaderText="TabPanel1" ID="TabPanel2" CssClass="tbcss" align="center">
                            <HeaderTemplate>PO Detail</HeaderTemplate>
                            <ContentTemplate>

                                <table id="GrdPOdetail"></table>
                                <div id="GrdPOdetailpaging"></div>

                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
                </td>
            </tr>
        </table>
    </div>
    <div id="DivSearchReq" class="ReqseacrhPnl" style="display: none">
        <img id="ImgClose" src="../../images/Delete.png" width="15px" height="15px" alt="CloseImage" style="float: right; margin-right: -7px; margin-top: -4px; z-index: -9999" />
        <table style="margin-top: 9px;">

            <tr>
                <td class="Poptd1">Buyer</td>
                <td>
                    <select id="DDLBuyer" class="SearchDropDown" style="font-family: Calibri; font-size: 13px"></select>
                </td>

                <td class="poptd2">Style</td>
                <td>

                    <div id="DivmainStyle">
                        <input type="text" id="txtStyle" class="txtReqNopop" />
                        <div id="Dll_Style" class="StyleSearchSelect" style="width: 120px; z-index: 9990; position: absolute;">
                            <input type="text" id="txtstylesearch" class="SeachSelecttxtInnerPop" placeholder="search" />
                            <div id="DivCheckedStyles" style="width: 120px; height: 50px; overflow: auto; z-index: 9990; position: relative; font-family: Calibri; font-size: 13px"></div>
                            <hr />
                            <div id="DivAllStyle" style="overflow: auto; width: 120px; height: 101px; z-index: 9990; position: relative; background-color: white; font-family: Calibri; font-size: 13px">
                            </div>
                        </div>
                    </div>
                </td>
                <td class="poptd3">Key Number</td>
                <td>

                    <div id="DivmainKeyNo">
                        <input type="text" id="TxtKeyNo" class="txtReqNopop" />
                        <div id="DDL_KeyNo" class="StyleSearchSelect" style="width: 120px; z-index: 9990; position: absolute;">
                            <input type="text" id="TxtKeynoSearch" class="SeachSelecttxtInnerPop" placeholder="search" />

                            <div id="DivCheckedKeyNo" style="width: 120px; height: 50px; overflow: auto; z-index: 9990; position: relative; font-family: Calibri; font-size: 13px"></div>
                            <hr />
                            <div id="DivAllKeyNo" style="overflow: auto; width: 120px; height: 101px; z-index: 9990; position: relative; background-color: white; font-family: Calibri; font-size: 13px">
                            </div>
                        </div>
                    </div>
                </td>
                <td class="PopcontrolTitle">Req No</td>
                <td style="float: right;">
                    <div id="DivReqMain">
                        <input type="text" id="TxtpopReqNo" class="txtReqNopop" />
                        <div id="DDLpopReqno" class="StyleSearchSelect" style="width: 120px; z-index: 9990; position: absolute;">
                            <input type="text" id="txtpopReqsearch" class="SeachSelecttxtInnerPop" placeholder="search" />
                            <div id="divpopheckedValue" style="width: 120px; height: 50px; overflow: auto; z-index: 9990; position: relative; font-family: Calibri; font-size: 13px"></div>
                            <hr />
                            <div id="DivpopAllReqno" style="overflow: auto; width: 120px; height: 101px; z-index: 9990; position: relative; background-color: white; font-family: Calibri; font-size: 13px">
                            </div>
                        </div>
                    </div>


                </td>

            </tr>

            <tr>
                <td class="Poptd1">Fabric</td>
                <td>
                    <select id="DDLFabric" class="SearchDropDown" style="font-family: Calibri; font-size: 13px"></select>
                </td>
                <td class="poptd2">Print</td>

                <td>
                    <select id="DDLPrint" class="SearchDropDown" style="font-family: Calibri; font-size: 13px"></select>
                </td>
                <td class="poptd3">Colour</td>
                <td>
                    <select id="DDLColour" class="SearchDropDown" style="font-family: Calibri; font-size: 13px"></select>
                </td>
                <td class="PopcontrolTitle">Quality</td>
                <td style="float: right;">
                    <select id="DDLQuality" class="SearchDropDown" style="font-family: Calibri; font-size: 13px"></select>
                </td>
            </tr>
            <tr>
                <td colspan="8" align="right">
                    <input type="button" id="BtnDone" value="Show" class="btnCssPageSrch" />
                    <input type="button" id="BtnOkSearch" value="OK" class="btnCssPageSrch" />
                </td>
            </tr>
            <tr>
                <td colspan="8" align="left">
                    <table id="GrdReqSearch"></table>
                    <div id="GrdReqSearchpaging"></div>
                </td>
            </tr>
        </table>
    </div>



</asp:Content>

