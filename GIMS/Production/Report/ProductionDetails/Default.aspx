<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_ProductionDetails_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Src="ProductionDetailsUC.ascx" TagName="ProductionDetailsUC" TagPrefix="uc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .tdStyle {
            font-family: Calibri;
            font-size: medium;
            vertical-align: central;
        }

        .txt {
            border-style: solid;
            font-size: small;
            font-family: Calibri;
            border-color: #c7bebe;
        }

        .auto-style2 {
            font-family: Calibri;
            font-size: medium;
            vertical-align: central;
            width: 172px;
        }

        .auto-style3 {
            font-family: Calibri;
            font-size: medium;
            vertical-align: central;
            width: 168px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <table>

                <tr>
                    <td style="font-family: Vani; font-size: small; text-align: left">Buyer

                    </td>

                    <td style="font-family: Vani; font-size: small; text-align: left">Style
                    </td>
                    <td style="font-family: Vani; font-size: small; text-align: left">Key Number
                    </td>
                    <td class="tdStyle"></td>
                </tr>

                <tr>
                    <td>

                        <telerik:RadComboBox ID="Rd_Buyer" runat="server" Width="80px" Skin="Inox"
                            AutoPostBack="true" OnSelectedIndexChanged="Rd_Buyer_SelectedIndexChanged">
                        </telerik:RadComboBox>

                    </td>

                    <td class="auto-style3">
                        <telerik:RadComboBox ID="Rd_Style" runat="server" AllowCustomText="True" Skin="Inox" AutoPostBack="true" OnSelectedIndexChanged="Rd_Style_SelectedIndexChanged">
                        </telerik:RadComboBox>
                    </td>
                    <td class="tdStyle">
                        <telerik:RadComboBox ID="Rd_KeyNumber" runat="server" AllowCustomText="True" Skin="Inox" Width="100px" >                         
                                                            
                        </telerik:RadComboBox>
                    </td>
                    <td class="tdStyle">
                        <asp:Button ID="BtnSow" runat="server" Text="Show" CssClass="txt" Height="25px" OnClick="BtnSow_Click" Width="47px" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <uc1:ProductionDetailsUC ID="ProductionDetailsUC1" runat="server" />

                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
