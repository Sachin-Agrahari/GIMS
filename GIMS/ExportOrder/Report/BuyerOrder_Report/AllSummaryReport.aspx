<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_BuyerOrder_Report_AllSummaryReport" Codebehind="AllSummaryReport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <asp:Timer ID="Timer1" OnTick="Timer1_Tick" runat="server" Interval="2000" />
    <asp:Label ID="lblerror" runat="server" ></asp:Label>

</asp:Content>

