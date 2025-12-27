<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_FOBUpdation_Default" Codebehind="Default.aspx.cs" %>

<%@ Register src="FOBUpdation.ascx" tagname="FOBUpdation" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:FOBUpdation ID="FOBUpdation1" runat="server" />
</asp:Content>

