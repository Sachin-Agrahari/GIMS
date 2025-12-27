<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_IEStyleSMVUpdation_StyleSMVPManagePopUp" Codebehind="Default.aspx.cs" %>

<%@ Register src="StyleFilter.ascx" tagname="StyleFilter" tagprefix="uc1" %>

<%--<%@ Register Src="StyleSMV.ascx" TagName="StyleSMV" TagPrefix="uc1" %>
<%@ Register Src="Style_Creation.ascx" TagName="Style_Creation" TagPrefix="uc2" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<table>
        <tr>
            <td style="text-align:left">
                <b>Style Master</b>
            </td>
            <td style="text-align:right">
                <asp:Button ID="BtnSubmit" runat="server" CssClass="Button" OnClick="BtnSubmit_Click" Text=" save " />
            </td>
        </tr>

        <tr>
            <td colspan="2" style="text-align: left">
                <uc2:Style_Creation ID="Style_Creation1" runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="2" style="text-align: left">
                <uc1:StyleSMV ID="StyleSMV1" runat="server" />
            </td>
        </tr>
    </table>--%>
    <uc1:StyleFilter ID="StyleFilter1" runat="server" />
</asp:Content>


