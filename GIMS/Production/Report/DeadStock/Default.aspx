<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_DeadStock_Default" Codebehind="Default.aspx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="DeadStock_UC.ascx" TagName="DeadStock_UC" TagPrefix="uc1" %>
<%@ Register Src="../../../TNA/FillterWebControl.ascx" TagName="FillterWebControl" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        
        <div>
            <center>
            <table style="width:100%">
          <tr><td>
              <uc2:FillterWebControl ID="FillterWebControl1" runat="server" />
              </td></tr>
                <tr><td style="text-align:center">
                       <asp:Button ID="btn_Show" runat="server" Text="Show" OnClick="btn_Show_Click" BorderStyle="Ridge"  />

                    </td></tr>

                
            </table>
                 <uc1:DeadStock_UC ID="DeadStock_UC1" runat="server" Visible="false" />   
                </center>
        </div>

</asp:Content>

