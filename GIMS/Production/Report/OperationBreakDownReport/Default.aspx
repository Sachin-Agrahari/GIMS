<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_OperationBreakDownReportPage" Codebehind="Default.aspx.cs" %>



<%@ Register Src="OperationBreakDownReportUC.ascx" TagName="OperationBreakDownReportUC" TagPrefix="uc1" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:OperationBreakDownReportUC ID="OperationBreakDownReportUC1" runat="server" />
</asp:Content>

