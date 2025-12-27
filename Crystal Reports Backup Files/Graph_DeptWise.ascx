<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Controls_Dept_Prod_Graph" Codebehind="Graph_DeptWise.ascx.cs" %>


<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Charting" TagPrefix="cc1" %>

<style type="text/css">
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 100px;
    }
    /*.Grid-Image {
            background-image: url('../images/Graph_BCN.png');
            background-repeat: repeat;
        }*/
</style>
<style type="text/css">
    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }

    .TrStyle {
        border-bottom-style: solid;
        border-width: thin;
        border-bottom-color: #D08AD9;
        border-right-style: solid;
        border-right-color: #D08AD9;
    }

    .TrStyle_None {
        border-bottom-style: none;
        border-width: thin;
        border-bottom-color: #D08AD9;
        border-right-style: solid;
        border-right-color: #D08AD9;
    }
</style>
<style type="text/css">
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

    .auto-style1 {
        height: 30px;
    }
</style>

<center>
<table style="border: 1px; border-color: black; border-style: solid; border-width: thin; float: left" width="1350px" height="450px">
    <tr>
        <td colspan="2" style="font-family: Calibri; font-size: large; text-align: center" class="auto-style1">Department Vs Production &nbsp;&nbsp;&nbsp;&nbsp;
         <asp:Label ID="lbl_DateDeptHead" runat="server"></asp:Label>
            &nbsp;&nbsp;&nbsp;
            <asp:LinkButton ID="LnkBack" runat="server" Text="Previous" OnClick="LnkBack_Click"></asp:LinkButton>&nbsp;&nbsp;&nbsp; 
                                                          
         
        </td>
    </tr>

    <tr>

        <td >

            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" Width="650px" HorizontalAlign="Center" Height="300" BorderColor="#D08AD9" BorderWidth="1px" BorderStyle="Solid">
                <ItemStyle VerticalAlign="Bottom" CssClass="Grid-Image" HorizontalAlign="Center" />
                <ItemTemplate>

                    <asp:Table ID="tbl_DL" runat="server" Style="border-collapse: collapse; border-spacing: 0px; column-span: none">


                        <asp:TableRow ID="tr_3" runat="server">
                            <asp:TableCell ID="td_3" runat="server" valign="bottom" HorizontalAlign="Center" >
                                <table>
                                    <tr>
                                        <td style="text-align:center">
                                            <asp:Label ID="lbl_Qty" runat="server" Text='<%#Eval("Qty") %>' Font-Size="Small"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align:center">
                                            <asp:LinkButton ID="lnkbtn_Qty" runat="server" BackColor="#6C1E83" Width="45px" BorderWidth="1" BorderColor="Brown" OnClick="lnkbtn_Qty_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>

                            </asp:TableCell>
                           <asp:TableCell ID="td_2" runat="server" Style="border-right-style: solid; border-right-color: #D08AD9; height: 340px; border-width: thin;">
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:TableCell> 
                        </asp:TableRow>

                        <asp:TableRow ID="tr_4" runat="server"   >
                            <asp:TableCell ID="td_4" runat="server" colspan="3" Style="text-align: left; background-color: white; font-family: Calibri; font-size: medium">
                                <asp:Label ID="lbl_Premises" runat="server" BackColor="White" Width="100%" Text='<%#Eval("ITEM") %>'></asp:Label>

                            </asp:TableCell>
                           
                        </asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:DataList>
        </td>

    </tr>
    <tr>
        <td style="text-align:center"><asp:Label ID="lbl_BarIndicationColor" runat="server" BackColor="#6C1E83" Width="12px" Height="12px"  ></asp:Label>  Production            
        </td>
        
    </tr>

</table>
    </center>
