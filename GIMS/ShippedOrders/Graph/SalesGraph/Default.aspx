<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Graph_SalesGraph_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="SaleGraph_PermisesWise.ascx" tagname="SaleGraph_PermisesWise" tagprefix="uc1" %>

 
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <center>
        <div>            
            <uc1:SaleGraph_PermisesWise ID="SaleGraph_PermisesWise1" runat="server" />   
        </div>
      </center>
</asp:Content>


