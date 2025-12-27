<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_FabricBreakup" Codebehind="FabricBreakup.ascx.cs" %>
<style type="text/css">
    .styleBreakUpHeader
    {
        font-family: Vrinda;
        font-size: small;
        color: #333333;
        width: 154px;
        background-color: #CCCCFF;
    }
    .style10
    {
        border: 1px solid gray;
        text-align: left;
    }
</style>
<%--<asp:Panel ID="PnlBreakup" runat="server" Width="880px" Height ="350px" BorderColor="#333333" 
         ScrollBars="Vertical"
    BorderStyle="Solid" BorderWidth="1px">--%>
    <asp:HiddenField ID = "KeyNumber" runat="server" />
    <table style=" background-color: White;border: 1px solid black; border-collapse: collapse; "  >
        <tr>
            <td class="styleBreakUpHeader" 
                style="text-align: center; font-weight: bold;">           
                Colour</td>
            <td class="styleBreakUpHeader" style="text-align: center; font-weight: bold;">
                Print</td>
            <td class="styleBreakUpHeader" style="text-align: center; font-weight: bold;">
                Country</td>
            <td class="styleBreakUpHeader" style="text-align: center; font-weight: bold;">
                Po No.</td>
            <td class="styleBreakUpHeader" style="text-align: center; font-weight: bold;">
                EDP No.</td>
            <td class="styleBreakUpHeader" style="text-align: center; font-weight: bold;">
                Item Description</td>
        </tr>
        <tr>
            <td class="style10">
                <asp:Panel ID="Panel1" runat="server" Width="150px" Height="274px"  >
                    <asp:CheckBoxList ID="ChkColor" runat="server" Width="150px" Font-Names="Times New Roman" 
                    Font-Size="Small" ForeColor="#666666" style="font-size: x-small">
                    </asp:CheckBoxList>
                </asp:Panel>
            </td>
            <td class="style10">
              <asp:Panel ID="Panel2" runat="server" Width="150px" Height="274px">
                <asp:CheckBoxList ID="ChkPrint" runat="server"  Width="150px" Font-Names="Times New Roman" Font-Size="Small" ForeColor="#666666" 
                    style="font-size: x-small">
                </asp:CheckBoxList>
                </asp:Panel> 
            </td>
            <td class="style10">
              <asp:Panel ID="Panel3" runat="server" Width="150px" Height="274px">
                <asp:CheckBoxList ID="ChkCountry" runat="server" Width="150px" Font-Names="Times New Roman" Font-Size="Small" ForeColor="#666666" 
                     style="font-size: x-small">
                </asp:CheckBoxList>
                </asp:Panel>
            </td>
            <td class="style10">
              <asp:Panel ID="Panel4" runat="server" Width="150px" Height="274px">
                <asp:CheckBoxList ID="ChkPO" runat="server" Width="150px" Font-Names="Times New Roman" Font-Size="Small" ForeColor="#666666" 
                    style="font-size: x-small">
                </asp:CheckBoxList>
                </asp:Panel>
            </td>
            <td class="style10">
             <asp:Panel ID="Panel5" runat="server" Width="150px" Height="274px">
                <asp:CheckBoxList ID="ChkItem" runat="server" Width="150px" Font-Names="Times New Roman" Font-Size="Small" ForeColor="#666666" 
                   style="font-size: x-small">
                </asp:CheckBoxList>
                </asp:Panel> 
            </td>
            <td class="style10">
             <asp:Panel ID="Panel6" runat="server" Width="150px" Height="274px">
                <asp:CheckBoxList ID="ChkEDPNo" runat="server" Width="150px" 
                    Font-Names="Times New Roman" Font-Size="Small" ForeColor="#666666" 
                    style="font-size: x-small">
                </asp:CheckBoxList>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td >
                &nbsp;</td>
            <td >
                &nbsp;</td>
            <td >
                &nbsp;</td>
            <td >
                &nbsp;</td>
            <td align="right">
                <asp:Button ID="BTN_Save" runat="server" Text="Save" Width="78px" padding="6px 10px"
                Font-Size="10px" OnClick="BTN_Save_click" /></td>
            <td  >         
                <asp:Button ID="Btn_CloseBreakUp" runat="server" Text="Close" Width="78px" padding="6px 10px"
                Font-Size="10px" onclick="Btn_Close_Click" />
        </td>
        </tr>
    </table>
<%--</asp:Panel>
--%>