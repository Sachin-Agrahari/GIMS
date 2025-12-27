<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TNA_TNAActivity" Codebehind="TNAActivity.aspx.cs" %>

<%@ Register Src="AdvanceTNA_UC.ascx" TagName="AdvanceTNA_UC" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePnl" runat="server">
        <ContentTemplate>
            <uc1:AdvanceTNA_UC ID="AdvanceTNA_UC1" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

