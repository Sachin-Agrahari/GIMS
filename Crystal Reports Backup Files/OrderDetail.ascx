<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_OrderDetail" Codebehind="OrderDetail.ascx.cs" %>
<link href="css/NewStyle.css" rel="stylesheet" type="text/css" />
<table runat="server" style="width: 100%" id="ProductWrapper" border="0" cellpadding="2"
     cellspacing="0">
     <tr>
          <td syle="text-align: center;">               
                         <span class='title'>EDP No:</span>
                         <asp:Label CssClass="title" ID="LblEDPNo" runat="server"></asp:Label>
                         <hr />                         
                         <br />
                         <span class='title'>Fabric:</span>
                         <asp:Label CssClass="info" ID="LblFabric" runat="server"></asp:Label>
                         <br />
                         <span class='title'>Print:</span>
                         <asp:Label CssClass="info" ID="LblPrint" runat="server"></asp:Label>
                         <br />
                         <span class='title'>Color:</span>
                         <asp:Label CssClass="info" ID="LblColor" runat="server"></asp:Label>
                         <br />
                         <span class='title'>Quality:</span>
                         <asp:Label CssClass="info" ID="LblQuality" runat="server"></asp:Label>     
                         
                          <%-- <asp:FormView ID="ProductsView"  
                    runat="server" >
                    <ItemTemplate>
                         <asp:Label CssClass="title" ID="Category" runat="server"></asp:Label>
                         <hr />
                         
                         <br />
                         <span class='title'>Quantity Per Unit:</span>
                         <asp:Label CssClass="info" ID="Label1" runat="server"></asp:Label>
                         <br />
                         <span class='title'>Unit Price:</span>
                         <asp:Label CssClass="info" ID="Label2" runat="server"></asp:Label>
                         <br />
                         <span class='title'>Units In Stock:</span>
                         <asp:Label CssClass="info" ID="Label3" runat="server"></asp:Label>
                         <br />
                         <span class='title'>Units On Order:</span>
                         <asp:Label CssClass="info" ID="Label4" runat="server"></asp:Label>
                    </ItemTemplate>
               </asp:FormView>            --%>        
               
          </td>
     </tr>
</table>