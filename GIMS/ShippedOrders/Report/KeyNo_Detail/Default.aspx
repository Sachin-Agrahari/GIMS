<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_KeyNo_Detail_Default" MaintainScrollPositionOnPostback="true" Codebehind="Default.aspx.cs" %>

<%@ Register Src="~/Production/Report/ProductionDetails_IE/ProductionDetail_IEUC.ascx" TagPrefix="uc1" TagName="ProductionDetail_IEUC" %>
<%@ Register Src="~/Production/Report/JobWork/JobWork.ascx" TagPrefix="uc1" TagName="JobWork" %>
<%@ Register Src="~/TandAapproval/User_FabricSummary.ascx" TagPrefix="uc1" TagName="User_FabricSummary" %>
<%@ Register Src="~/TandAapproval/User_AccSummary.ascx" TagPrefix="uc1" TagName="User_AccSummary" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title></title>
    <style type="text/css">
        /*H2 {
            page-break-before: always;
        }*/
        .PageBreak {
            page-break-before: always;
        }

        .PageBreakBefore {
            page-break-before: always;
            position: relative;
        }

        .PageBreakAfter {
            page-break-after: initial;
            position: relative;
        }

        .auto-style2 {
            width: 233px;
            font-weight: bold;
        }

        .auto-style3 {
            width: 184px;
            padding-left: 5px;
        }

        .auto-style5 {
            width: 82px;
            text-align: right;
            font-size: small;
            font-weight: bold;
        }

        .auto-style6 {
            font-size: small;
        }

        .auto-style7 {
            width: 184px;
            font-size: small;
            height: 30px;
            padding-left: 5px;
        }

        .auto-style8 {
            font-size: small;
            height: 30px;
            padding-left: 5px;
        }

        .auto-style9 {
            width: 233px;
            font-size: small;
            font-weight: bold;
            padding-left: 5px;
        }

        .auto-style10 {
            font-size: small;
            font-weight: bold;
        }

        .myArea {
            display: block;
            width: 100%;
            height: 100%;
        }

        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <script type="text/javascript">

            function PrintPanel() {

                var panel = document.getElementById("<%=Panel1.ClientID %>");
                var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
                printWindow.document.write('<html moznomarginboxes="" mozdisallowselectionprint=""><head>');
                printWindow.document.write('  <style type="text/css">  .PageBreak {  page-break-inside:initial; } .PageBreakBefore {  page-break-before: always; } .PageBreakAfter {  page-break-after: always; }  .auto-style2 { width: 233px;  font-weight: bold;    }   .auto-style3 { width: 184px;   padding-left: 5px;   }  ');
                printWindow.document.write(' .auto-style5 {  width: 82px; text-align: right; font-size: small;  font-weight: bold; } ');
                printWindow.document.write('  .auto-style6 { font-size: small;  }  .auto-style7 {   width: 184px;    font-size: small;  height: 30px;      padding-left: 5px;    }  ');
                printWindow.document.write(' .auto-style8 {    width: 280px;  font-size: small;   height: 30px; padding-left: 5px; }  ');
                printWindow.document.write(' .auto-style9 {  width: 233px;  font-size: small; font-weight: bold; padding-left: 5px;  }      ');
                printWindow.document.write(' .auto-style10 { font-size: small; font-weight: bold; } .myArea { display: block; width: 100%;height: 100%;  }      </style> ');
                printWindow.document.write('</head><body >');
                printWindow.document.write(panel.innerHTML);
                printWindow.document.write('</body></html>');
                printWindow.document.close();
                setTimeout(function () {
                    printWindow.print();
                }, 500);
                setTimeout(function () {
                    //printWindow.close();
                }, 500);
                return false;
            }
        </script>

        <center>

        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:HiddenField ID="HiddenField1" runat="server" />

            <table style="width:750px"><tr><td style="padding-left:10px;width:400px" align="Left">
                      <asp:DataList ID="DtListMulKeys" runat="server" RepeatDirection="Horizontal" CssClass="myButtons" OnSelectedIndexChanged="DtListMulKeys_SelectedIndexChanged">
                    <ItemTemplate>
                        <asp:LinkButton ID="BtnKeys" runat="server" Text='<%#Eval("Item") %>' OnClick="BtnKeys_Click"></asp:LinkButton>  |                    
                    </ItemTemplate>
                </asp:DataList>
                       </td>
                <td style="width:20px" align="right">
           <asp:ImageButton ID="ImgBtnExcel" runat="server" ImageUrl="~/images/excel_icon.jpg" Width="25px" Height="25px" OnClick="ImgBtnExcel_Click" ToolTip="Export into Excel" CssClass="myButtons"/>

                </td>
                <td style="width:20px;padding-right:30px" align="Left">

                     <asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px" AlternateText="Print" CssClass="myButtons"
                        ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" />
                </td>
                   </tr></table>
<asp:Panel ID="Panel1" runat="server">
        <table style="width:750px">
            <tr><td align="Left" width="60%" style="width: 0%">
          

                </td><td align="right" width="60%" style="width: 30%">
                  

                </td></tr>
            <tr><td colspan="2" >
         

<%--    <% ShippedOrders_Report_KeyNo_Detail_Default me = new ShippedOrders_Report_KeyNo_Detail_Default();  %>--%>
 
        <table border="1" style="height: 400px; width: 800px; font-family: 'Times New Roman', Times, serif;"> 

 

        <tr><td class="auto-style2" colspan="2" ><b><span class="auto-style6">
            <asp:Label ID="lbl_Mearch" runat="server" Text="" />
            </span>/<span class="auto-style6"><b><asp:Label ID="lbl_PMearch" runat="server" Text="" />
            </b></span></b> </td><td class="auto-style7">Fabric</td><td class="auto-style5"> &nbsp;&nbsp;&nbsp; <asp:Label ID="lbl_Fabric" runat="server" Text="" /> </td></tr> 
        <tr><td class="auto-style8" colspan="2"><b>Buyer Name  &nbsp;&nbsp;&nbsp;: <asp:Label ID="lbl_Buyer" runat="server" Text="" /> </b> </td>
            <td class="auto-style7" style="border-bottom:none">Accessory</td><td class="auto-style5" style="border-bottom:none">
                <asp:Label ID="lbl_Accessory" runat="server" Text="" /> </td></tr>       
        <tr><td class="auto-style8" style="width: 350px;" ><b>Brand &nbsp;&nbsp;&nbsp; : <asp:Label ID="lbl_Brand" runat="server" Text="" />  </b> </td>
            <td  rowspan="6" >  
                <asp:Literal ID="lbl_Img" runat="server" ></asp:Literal>
               <%--  <asp:ImageButton ID="img_Sketch" runat="server" AlternateText="Image Not Available." Style="width:140px;height:140px;"
                            Height="140" Width="140" />--%>
            </td>

            <td  colspan="2" rowspan="8" style ="vertical-align:top">      
            <asp:Literal ID="Literal2" runat="server"></asp:Literal>         
            </td>
            <%--<td class="auto-style5" rowspan="5"><%= Cutting %></td>--%></tr>      
        <tr><td class="auto-style8" ><b>StyleNo&nbsp;&nbsp;&nbsp; :  <asp:Label ID="lbl_Style" runat="server" Text="" /> </b> </td>  <%--<td class="auto-style7">SEWING</td><td class="auto-style5"><%= Sewing %></td>--%>  </tr>      
        <tr><td class="auto-style8"  ><b>Key Number  &nbsp;&nbsp;&nbsp;: <asp:Label ID="lbl_KeyNO" runat="server" Text="" />  </b> </td>   <%--<td class="auto-style7">FINISHING</td><td class="auto-style5"><%= FINISHING %></td>--%></tr>      
        <tr><td class="auto-style8" ><b>Description  &nbsp;&nbsp;&nbsp; <asp:Label ID="lbl_Desc" runat="server" Text="" /> </b> </td>  <%-- <td class="auto-style7">WASHING</td><td class="auto-style5"><%= Washing %></td>--%></tr>      
        <tr><td class="auto-style8"  ><b>Order Qty   &nbsp;&nbsp;&nbsp; : <asp:Label ID="lbl_OrdQty" runat="server" Text="" /> </b></td>  <%--<td class="auto-style7">PACKING</td><td class="auto-style5"><%= Packing %></td>--%></tr>      
        <tr><td class="auto-style8" ><b>Shipped Qty  &nbsp;&nbsp;&nbsp; : <asp:Label ID="lbl_ShipQty" runat="server" Text="" />  </b> </td> <%-- <td class="auto-style7" style="border-top:none">Palla job Work(Job Work)</td><td class="auto-style5" style="border-top:none"><%= PallaJobWork %></td>--%></tr>      
        <tr><td class="auto-style8" colspan="2"><b>Delivery / Shipped Date &nbsp; : <asp:Label ID="lbl_Del" runat="server" Text="" /> / <asp:Label ID="lbl_ShipDt" runat="server" Text="" />  </b> </td></tr>      
        <tr><td class="auto-style8" colspan="2"> <b> <asp:Label ID="lbl_CompCodeP_CompCode" runat="server" Text="" /></b></td></tr>       
        <tr><td class="auto-style9" colspan="2">  <asp:Label ID="lbl_Cost" runat="server" Text="" />  <asp:Label ID="lbl_PreCost" runat="server" Text="" Visible="false"  />  </td>           

             <td class="auto-style3">Total Cost</td><td class="auto-style5"><asp:Label ID="LblTotal" runat="server" Text="0"></asp:Label></td>

            
        </tr>      
            <tr colspan="2" >
                <td class="auto-style9"><asp:Label ID="LblActCost" runat="server" Text=""  /></td>
                <td class="auto-style3" id="TdDiscountHead" runat="server" visible="false"><asp:Label ID="LblHeadDiscount" runat="server" Text="Discount" Visible="false"></asp:Label>
                </td>
            <td class="auto-style5" id="TdDiscountVal" runat="server" visible="false"><asp:Label ID="LblDiscountVal" runat="server" Text="0" Visible="false"></asp:Label></td>
            </tr>
        <tr><td class="auto-style8" colspan="4"><b>Fabric => </b>   <asp:Label ID="lbl_LeftOver" runat="server" Text="" /> <asp:Label ID="lbl_Reusablefab" runat="server" Text="" />  <asp:Label ID="lbl_DeadFab" runat="server" Text="" />   </td>
           </tr>      

            <tr>
                <td class="auto-style8" colspan="4"><b>Accessory => </b>   
                    <asp:Label ID="lbl_LeftOverAcc" runat="server" Text="" />  <asp:Label ID="lbl_ReusableAcc" runat="server" Text="" />  <asp:Label ID="lbl_DeadAcc" runat="server" Text="" />  </td>
         <%--       <td class="auto-style3">&nbsp;</td>
                <td class="auto-style5">&nbsp;</td>--%>
            </tr>

            <tr id="Tr_remark" runat="server">
                <td class="auto-style8" colspan="4"><b>
                    <asp:Label ID="lbl_Remark" runat="server" />
                    </b></td>
            </tr>

        <tr>


<%--
<%}

               }

      %>--%>


        </tr>

       </table>
            <br  class="PageBreak"/>
              <H2>Fabric </H2><br />
            <uc1:User_FabricSummary runat="server" id="User_FabricSummary" />
             <br />
              <H2>Accessory </H2><br />
            <uc1:User_AccSummary runat="server" id="User_AccSummary" />
                  <br />
             <asp:PlaceHolder ID="ProdPlaceHolder_UC" runat="server"></asp:PlaceHolder>

         <%--   <div id="DCutting" runat="server" >
        <H2>Cutting </H2><br />
        <uc1:ProductionDetail_IEUC runat="server" ID="ProductionDetail_IEUC" />
        <br /></div>
            <div id="DSewing" runat="server" >
<H2>Sewing</H2><uc1:ProductionDetail_IEUC runat="server" ID="ProductionDetail_IEUC0" /></div> 
            <div id="DFinish" runat="server" >
<H2>Finishing</H2><uc1:ProductionDetail_IEUC runat="server" ID="ProductionDetail_IEUC1" /> </div>

              <div id="DWashing" runat="server" >
<H2>Washing</H2><uc1:ProductionDetail_IEUC runat="server" ID="ProductionDetail_IEUC2" /> </div>

               <div id="DPacking" runat="server" >
<H2>Packing</H2><uc1:ProductionDetail_IEUC runat="server" ID="ProductionDetail_IEUC3" /> </div>--%>

            <div id="DPalla" runat="server" >
   <H2>Palla Job Work (J)</H2>
        <uc1:JobWork runat="server" ID="JobWork" /> </div>
            <div id="DTesting" runat="server" >
       
        <asp:Literal ID="Literal1" runat="server" />   
              
            </div>
        </td></tr></table>        
              </asp:Panel>                
        </center>
    </form>
</body>
</html>
