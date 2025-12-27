<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_View_CuttingOrderView_Default" Codebehind="Default.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<%@ Register Src="~/Production_New/View/Order/CommonUserControl.ascx" TagPrefix="uc1" TagName="CommonUserControl" %>--%>

<%@ Register src="Cutting_Order_View.ascx" tagname="Cutting_Order_View" tagprefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
          @media print {
            .myButtons {
                visibility: hidden;
            }
        }
    </style>
    <style type="text/css">
         .Show_com
    {
        display:normal;
    }
    .Hide_com
    {
        display:none;
    }
    .tdcommon
    {
         font-family:Calibri;
         font-size:12px;
         font-weight:bold;
         padding-left:8px
    }
    .Button
    {
         font-family:Calibri;
         font-size:11px;
       
    }
      .B_DropDown 
        { 
           height:20px;
           font-size:11px;
           font-family:Calibri;
           text-align:left; 
           padding-left:6px;
           border-radius:3px;
           box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
         padding-bottom:4px;
          
        }
      .Pnl {
    border: 3px #becbcb solid;
    -webkit-border-radius: 10px;
    -moz-border-radius: 10px;
    border-radius: 10px;
    -moz-box-shadow: 0px -6px 11px 2px #888888;
    -webkit-box-shadow: 0px -6px 11px 2px #888888;
    box-shadow: 0px -6px 11px 2px #888888;
    display: none;
}

.Pnl_Show {
    border: 3px #becbcb solid;
    -webkit-border-radius: 6px;
    -moz-border-radius: 6px;
    border-radius: 10px;
    -moz-box-shadow: 0px -6px 5px 2px #888888;
    -webkit-box-shadow: 0px -6px 5px 2px #888888;
    box-shadow: 0px -6px 2px 2px #888888;
    display: normal;
}

    </style>
       <style type="text/css">
        .selectEditable {
            width: 200px;
            height: 31px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }

        .textboxEditable {
            width: 182px;
            height: 12px;
            border-radius: 3px;
            border: 1px solid #CCC;
            padding: 8px;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }

        /*.divWaiting {
            position: absolute;
            background-color: #bdb9b9;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }*/
    </style>
    <script language="javascript" type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=Panel1.ClientID %>");
            var lblComName = document.getElementById("<%=LblCompName.ClientID%>");
            var lblcomadd = document.getElementById("<%=LblAddress.ClientID%>");
             var LblRepName = document.getElementById("<%=lbl_Dept.ClientID%>");
             var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
             printWindow.document.write('<html><head><title>DIV Contents</title></head>');
       
             printWindow.document.write('<body>');
             printWindow.document.write('<center>');
             printWindow.document.write('<span style="font-size:15px; font-weight:bold; font-family:verdana">' + lblComName.innerHTML + '</span>');
             printWindow.document.write('</br>');
             printWindow.document.write('<span style="font-size:14px;font-family:verdana">' + lblcomadd.innerHTML + '</span>');
             printWindow.document.write('</br>');
             printWindow.document.write('Production :<span style="font-size:14px;font-family:verdana;font-weight:bold" >' + LblRepName.innerHTML + " Order" +'</span>');
             printWindow.document.write('</center>');
             printWindow.document.write('</body></html>');
             printWindow.document.write(panel.innerHTML);
             printWindow.document.close();
             setTimeout(function () {
                 printWindow.print();
             }, 500);
             setTimeout(function () {
                 printWindow.close();
             }, 500);
             return false;
         }
    </script>
    
   <%--     <script type="text/javascript">
    function DisplayText(control) {
        var txt_Style = document.getElementById('<%=txt_StyleSearch.ClientID%>');
            txt_Style.value = control.options[control.selectedIndex].text;
            txt_Style.focus();
        }
    </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">           
       <center>
          <table><tr><td><asp:Label ID="lbl_Dept" Font-Bold="true" Font-Size="Medium" runat="server"></asp:Label></td></tr></table>
      </center>    
  
  
 <%-- <table style="width:1267px">
           <tr>
           <td align="right" >
               Premises :<asp:Label ID="lblPremises" runat="server" Font-Bold="true"></asp:Label>|
          Date :<asp:Label ID="lbl_Date" runat="server" Font-Bold="true"></asp:Label>
         | Department | <asp:Label ID="lbl_Dept" runat="server"  Font-Bold="true"></asp:Label> 
          </td> </tr>
          </table>--%>
    <asp:Panel ID="Panel1" runat="server">
  <table style="width:1267px">
          <tr>
           <td align="left">
           <%--<uc1:CommonUserControl runat="server" ID="CommonUserControl" />--%>      
            <uc2:Cutting_Order_View ID="CommonUserControl" runat="server" />
               <asp:Label ID="lblholidays" runat="server" Visible="false"></asp:Label> 
           </td>
            </tr>
             </table>
  </asp:Panel>
     <table><tr><td><asp:Label ID="LblCompName" runat="server"   CssClass="Hide_com"></asp:Label><br /> <asp:Label ID="LblAddress" runat="server" CssClass="Hide_com"></asp:Label><br /> <asp:Label ID="LblRepName" runat="server"   CssClass="Hide_com" Text="PRODUCTION ENTRY "></asp:Label>
         
         
         
         </td></tr></table>

</asp:Content>


