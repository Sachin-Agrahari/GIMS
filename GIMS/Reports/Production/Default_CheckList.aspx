<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Report_Production_Default_CheckList" Codebehind="Default_CheckList.aspx.cs" %>
<%@ Register src="CheckList_Uc.ascx" tagname="CheckList_Uc" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table style="width:1200px" >
        <tr><td><h1>Daily CheckList Report</h1></td></tr>
        <tr>
            <td  align="left">                
                <uc1:CheckList_Uc ID="CheckList_Uc1" runat="server" />                
            </td>
        </tr>
    </table>
</asp:Content>

