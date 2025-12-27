<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_Report_OrderDetail_OrderDetail" Codebehind="OrderDetail.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="../../../JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <link href="../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />    
    <link href="../../../css/SampleBuyerOrder/SampleBuyerOrder.css" rel="stylesheet" />
    <script src="../../../JS/OrderDetail/OrderDetail-1.1.js"></script>
    <link href="../../../css/css/jquery.treefilter.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.treefilter.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <input type="hidden" id="HCountPageload" />
    <input type="hidden" id="HSelBuyer" />
    <input type="hidden" id="HSelBrand" />
    <input type="hidden" id="HSelStyle" />
    <input type="hidden" id="HSelMerchant" />

    <table cellspacing="0" cellpadding="0">
        <tr>
            <td style="padding-top: 30px;position:inherit;margin-left: -128px;z-index: 1;">
               <div style="overflow:auto;height:421px;width:150px;border-left: 1px solid rgb(166, 201, 226);border-bottom: 1px solid rgb(166, 201, 226);background-color: rgb(252, 253, 253);">
                   <select class="dropdown-content" id="DDLHead">
                                <option  value="0">BOUGHT SAMPLE</option>
                                <option  value="1">DESIGN SAMPLE </option>
                                <option selected="selected"  value="2">PRODUCTION SAMPLE</option>
                            </select>

		<input type="search" id="my-search" placeholder="Search" style="border-right:1px solid rgb(166, 201, 226);border-top:1px solid rgb(166, 201, 226);border-bottom:1px solid rgb(166, 201, 226);border-left: none; font-family:Calibri;height: 46px;background-color: rgb(223, 239, 252);">
		<ul id="my-tree">
			<li>
				<div  style="font-family:Calibri;font-size: 14px;font-weight: bold;">Buyer</div>			
						<ul id="ULBuyer" class="Buyerlist">							
						</ul>              
                </li>

            <li>
                 <div style="font-family:Calibri;font-size: 14px;font-weight: bold;">Brand</div>			
		            <ul id="ULBrand" class="Brandlist">						
				</ul>
            </li>

             <li>
                 <div style="font-family:Calibri;font-size: 14px;font-weight: bold;">Style</div>			
						<ul id="ULStyle" class="Stylelist">							
						</ul>

            </li>

			    <li>
                 <div style="font-family:Calibri;font-size: 14px;font-weight: bold;">Merchant</div>			
						<ul id="ULMerchant" class="Merchantlist">							
						</ul>

            </li>
		</ul>
	</div>
            </td>
            <td>
                <table style="margin-left: -4px;">
                    <tr>

                        <td style="width: 180px" class="MainHeading">
                              <select class="Subdropdown-content" id="DDLSubHead">
                                <option  value="1" selected="selected">Shipped</option>
                                <option  value="0">Un Shipped </option>
                               
                            </select>
                            
                        </td>

                        <td style="width: 50px" align="right" class="Heading">From Date:
                            <input type="text" class="Datetext" id="TxtFromDate" placeholder="From Date" /></td>
                        <td style="width: 50px" align="left" class="Heading">To Date:  
                            <input type="text" class="Datetext" id="TxtTodate" placeholder="To Date" /></td>

                        <td style="width: 70px" class="Heading">
                            <input type="text" id="TxtUniversalSearch" class="Normaltext" placeholder="SEARCH" />
                        </td>

                        <td style="width: 70px" align="right">
                            <input type="button" id="BtnViewSketch" value="View Catalogue" class="Button" style="width: 110px" />

                        </td>
                    </tr>
                    <tr>
                        <td colspan="7" align="center">
                            <div id="DivMainGrd">
                                <table id="GrdOrderDetail"></table>
                                <div id="GrdOrderDetailpaging"></div>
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

