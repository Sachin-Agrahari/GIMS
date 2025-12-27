<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="SampleOrder_FabricDevelopment_FabricDesign" Codebehind="FabricDesign.aspx.cs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" type="text/css" />

   <script src="../../JS/SampleOrder_Js/FabricDevelopment/FabricDeve_Data-1.1.js"></script>

    <link href="../../css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" type="text/css" />
    <link href="../../css/css/jquery.treefilter.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery.treefilter.js"></script>
    <script src="../../JS/SampleOrder_Js/Permission_Js.js"></script>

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
            <td style="padding-top: 30px; position: inherit; margin-left: -128px; z-index: 1;display:none;">

                <div style="overflow: auto; height: 452px; width: 150px; border-left: 1px solid rgb(166, 201, 226); border-bottom: 1px solid rgb(166, 201, 226); background-color: rgb(252, 253, 253);">
               <%--     <select class="dropdown-content" id="DDLHead" style="margin-top: -30px; position: absolute;">
                        <option value="0" selected="selected">BOUGHT SAMPLE </option>
                        <option value="1">DESIGN SAMPLE </option>
                        <option value="2">PRODUCTION STYLE  </option>
                        <option value="3">SAMPLE CHALLAN RECEIVE </option>
                    </select>--%>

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
                    <tr >

                        <td style="width: 650px" class="MainHeading">
                                 <select class="dropdown-content" id="DDLHead" >
                        <option value="0" selected="selected">BOUGHT SAMPLE </option>
                        <option value="1">DESIGN SAMPLE </option>
                        <option value="2">PRODUCTION STYLE  </option>
                        <option value="3">SAMPLE CHALLAN RECEIVE </option>
                    </select>
                            <%--    <label id="lblmainheading">SAMPLE PURCHASE DETAIL</label>--%>
                          
                        </td>
                        <td>
                            <input type="text" id="TxtUniversalSearch" style="display:none;" class="Normaltext" placeholder="SEARCH" />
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

