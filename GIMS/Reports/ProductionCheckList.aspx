<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Reports_ProductionCheckList" Codebehind="ProductionCheckList.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
    <%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>

    <%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>


    <link href="../css/BillPass/ProdBillPassing.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    re<table width="100%">
        <tr>
            <td colspan="11" align="center">
                <table>
                    <tr>
        

            <td colspan="2" style="font-family: Calibri; font-size: 12px;font-weight:bold;text-align:center"> Invoice Date </td>
            <td style="font-family: Calibri; font-size: 12px;font-weight:bold">Party
            </td>
            <td style="font-family: Calibri; font-size: 12px;font-weight:bold">Buyer
            </td>
            <td style="font-family: Calibri; font-size: 12px;font-weight:bold">Style
            </td>
            <td style="font-family: Calibri; font-size: 12px;font-weight:bold">Key Number
            </td>
            <td style="font-family: Calibri; font-size: 12px;font-weight:bold">Process
            </td>
            <td></td>
            <td></td>

        </tr>

        <tr>
          
            <td  style="font-family: Calibri; font-size: 12px;" align="right">
                <asp:TextBox ID="TxtFromDt" runat="server" CssClass="txtbillpass" style="width:80px" AutoPostBack="True" OnTextChanged="TxtToDt_TextChanged"></asp:TextBox>
                <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="TxtFromDt" Format="dd-MMM-yyyy"></asp:CalendarExtender>
           </td><td>
                <asp:TextBox ID="TxtToDt" runat="server" CssClass="txtbillpass" style="width:80px" AutoPostBack="True" OnTextChanged="TxtToDt_TextChanged"></asp:TextBox>
                <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtToDt" Format="dd-MMM-yyyy"></asp:CalendarExtender>

            </td>

            <td>
                <label class="custom-select">
                    <asp:DropDownList ID="DDLParty" runat="server" Style="width: 130px; border-radius: 3px;" AutoPostBack="True" OnSelectedIndexChanged="DDLParty_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                    </asp:DropDownList>
                </label>
            </td>
            <td>
                <label class="custom-select">
                    <asp:DropDownList ID="DDLBuyer" runat="server" Style="width: 130px; border-radius: 3px;" AutoPostBack="True" OnSelectedIndexChanged="DDLBuyer_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                    </asp:DropDownList>
                </label>
            </td>
            <td>
                <label class="custom-select">
                    <asp:DropDownList ID="DDLStyle" runat="server" Style="width: 130px; border-radius: 3px;" AutoPostBack="True" OnSelectedIndexChanged="DDLStyle_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                    </asp:DropDownList>
                </label>
            </td>
            <td>
                <label class="custom-select">
                    <asp:DropDownList ID="DDLKeyNo" runat="server" Style="width: 130px; border-radius: 3px;">
                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                    </asp:DropDownList>
                </label>
            </td>
            <td>
                <label class="custom-select">
                    <asp:DropDownList ID="DDLProcess" runat="server" Style="width: 130px; border-radius: 3px;">
                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                    </asp:DropDownList>
                </label>
            </td>
                 <td  style="font-family: Calibri; font-size: 12px;text-align:left">
                <asp:RadioButtonList ID="RdComplete" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="0" >Complete</asp:ListItem>
                    <asp:ListItem Value="1" Selected="True">Pending(Accounts)</asp:ListItem>
                </asp:RadioButtonList>

            </td>
            <td>
                <asp:Button ID="BtnShow" runat="server"  Text="Show" class="btncssadd" OnClick="BtnShow_Click"/>
                
            </td>
             
        </tr>    

                </table>
            </td>
        </tr>
          <tr>
            <td colspan="11" align="center">
                                           
<%--                <crystalreportviewer ID="CrystalReportViewer2" runat="server"
            Height="1039px" Width="901px" ToolPanelView="None" EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" 
            HasCrystalLogo="False" HasDrilldownTabs="False" HasToggleGroupTreeButton="False" OnUnload="CrystalReportViewer2_Unload" AutoDataBind="true" />--%>

<%--                    <crystalreportsource ID="CrystalReportSource2" runat="server">
                    </crystalreportsource>--%>
            </td>
        </tr>
    </table>
</asp:Content>

