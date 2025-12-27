<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Received_Rec_Edit_Rec_EditMain" Codebehind="Rec_EditMain.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<style type="text/css">
     .label
     {
          font-family:Calibri;  font-size:13px; font-weight:bold;
     }
       .text
        {
            font-size:12px;font-family:Calibri; text-align:left; padding-left:2px; height:15px;border-radius:4px;box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC; width:70px
        }
        .B_DropDown 
        {
          
           height:20px;
           font-size:11px;
           font-family:Calibri;
           text-align:left; 
           padding-left:1px;
           border-radius:3px;
           box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
         padding-bottom:4px;
          
          
        }
</style>
<table>
    <tr>
        <td class="label" style="width:100px">Date</td>
        <td style="width:150px"><asp:TextBox ID="txtdateheader" runat="server" CssClass="text"></asp:TextBox><asp:CalendarExtender ID="caldateheader" runat="server" TargetControlID="txtdateheader" Format="dd-MMM-yyyy"></asp:CalendarExtender></td>
        <td></td><td class="label" style="width:150px">Buyer</td>
        <td style="width:150px"><asp:DropDownList ID="drp_Buyer" runat="server" CssClass="B_DropDown" AutoPostBack="true" Width="150px" ></asp:DropDownList></td><td></td>
        
    </tr>
    <tr>
        <td class="label" style="width:100px">Style</td>
        <td><asp:DropDownList ID="drp_Style" runat="server" AutoPostBack="true" CssClass="B_DropDown" Width="150px"></asp:DropDownList></td><td></td>
        <td class="label" style="width:150px">Challan Order Number</td>
        <td style="width:150px"><asp:DropDownList ID="drp_ChOrdNo" runat="server" CssClass="B_DropDown" Width="150px"></asp:DropDownList></td>
    </tr>
</table>
<table> <tr><td></td></tr></table>
<table>
    <tr>
        <td>
            <telerik:RadGrid runat="server" ID="gv_UpdateEdit" AutoGenerateColumns="false" Skin="Office2007">
    <MasterTableView>
        <Columns>
            <telerik:GridTemplateColumn  HeaderText="Buyer">
                  <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Left" Width="100px"/>
                  <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="100px" />
                <ItemTemplate>
                    <asp:Label ID="lblBuyer" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
              <telerik:GridTemplateColumn  HeaderText="Style" >
                      <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="100px"/>
                  <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="100px" />
                <ItemTemplate>
                    <asp:Label ID="lblBuyer" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn  HeaderText="Order Number">
                    <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="100px"/>
                  <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="100px" />
                <ItemTemplate>
                    <asp:Label ID="lblorderNo" runat="server" Text='<%#Eval("orderNo") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
             <telerik:GridTemplateColumn  HeaderText="Challan Order Number">
                     <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="130px"/>
                  <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="130px" />
                <ItemTemplate>
                    <asp:Label ID="lblchordNo" runat="server" Text='<%#Eval("chordNo") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn  HeaderText="Quantity">
                        <HeaderStyle  BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="100px"/>
                  <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="left" Width="100px" />
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("quantity") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>
        </Columns>

    </MasterTableView>
                    <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>
</telerik:RadGrid>
        </td>
    </tr>
</table>
