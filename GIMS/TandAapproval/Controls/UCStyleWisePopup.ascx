<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_UCStyleWisePopup" Codebehind="UCStyleWisePopup.ascx.cs" %>


<%--<%@ Register Src="ProductionDetailsUC.ascx" TagName="ProductionDetailsUC" TagPrefix="uc1" %>--%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

  <style>
      .BorderStyle {
            background-color: #FFFFFF;
            width: 760px;
            height: 300px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }
                 .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
  </style>    
                

    <asp:Panel ID="PanelPopup" runat="server" CssClass="BorderStyle">

    
        <br />
        <table>
            <tr>
              
                <td style="float: right">
               <asp:Button ID="btn_Show" runat="server" Text="Show" CssClass="button" OnClick="btn_Show_Click" />                           
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Auto"  Width="750px" Height="250px">
                     
                         <telerik:RadGrid ID="RadGrid_Popup" runat="server" Skin="Office2007" Width="725px" AutoGenerateColumns="false">
                    <MasterTableView>
                        <Columns>
                            <telerik:GridTemplateColumn>
                                <ItemTemplate>
                                    <asp:CheckBox ID="cb_Row" runat="server" />
                                    <asp:Label ID="lbl_is_Checked" runat="server" Text='<%#Eval("is_Checked") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn HeaderText="Premises" DataField="Premises"></telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn HeaderText="Key Number">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_KEyNumber" runat="server" Text='<%#Eval("Key_NUmber") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                              <telerik:GridTemplateColumn HeaderText="Style">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("StyleNO") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>                     
                            <telerik:GridBoundColumn HeaderText="BUYER/Marchent" DataField="BuyerName"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn HeaderText="Brand" DataField="BrandName"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn HeaderText="Order Date" DataField="ORDER_DATE"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn HeaderText="Order Qty" DataField="OrderQty"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn HeaderText="Shipped Qty" DataField="ShippedQty"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn HeaderText="Shipped Date" DataField="Final_Ship_Date"></telerik:GridBoundColumn>
                            <%--<telerik:GridBoundColumn HeaderText="Shipped Status" DataField="ShippedStatus"></telerik:GridBoundColumn>--%>
                            <telerik:GridTemplateColumn HeaderText="Shipped Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_ShippedStaus" runat="server" Text='<%#Eval("ShippedStatus") %>'></asp:Label>
                                    <asp:HiddenField ID="HStyleID" runat="server" Value='<%#Eval("StyleID") %>' />
                                    <asp:HiddenField ID="HBuyerID" runat="server" Value='<%#Eval("BuyerID") %>' />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                        </Columns>

                    </MasterTableView>
                    <ClientSettings EnablePostBackOnRowClick="true">
                        <Selecting AllowRowSelect="true" />
                    </ClientSettings>
                </telerik:RadGrid>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </asp:Panel>
