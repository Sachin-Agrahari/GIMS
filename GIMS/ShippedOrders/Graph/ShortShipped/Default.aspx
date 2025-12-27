<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Graph_ShortShipped_Default" Codebehind="Default.aspx.cs" %>

<%@ Register src="ShortShippedGraph.ascx" tagname="ShortShippedGraph" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ShortShippedGraph ID="ShortShippedGraph1" runat="server" />
</asp:Content>

