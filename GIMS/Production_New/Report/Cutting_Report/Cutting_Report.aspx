<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_Report_Cutting_Report_Cutting_Report" Codebehind="Cutting_Report.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="../../../css/main.css" rel="stylesheet" />
    <style type="text/css">
       .LAbel
       {
           font-family:Calibri; font-size:15px; font-weight:bold;
       }
        .LAbel2
       {
           font-family:Calibri; font-size:13px;
       }
       .B_DropDown 
        {
           width:80px;
           height:20px;
           font-size:11px;
           font-family:Calibri;
           text-align:left; 
           padding-left:1px;
           border-radius:3px;
           box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
         padding-bottom:4px;
          
        }
         .text
        {
             width:70px; font-size:10px;font-family:Calibri; text-align:left; padding-left:2px; height:15px;border-radius:4px;box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
        }
           .Hide_com
    {
        display:none;
    }


    </style>
     <style type="text/css">
        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }
    </style>

   <script language="javascript" type="text/javascript">
       function PrintPanel() {
           var panel = document.getElementById("<%=pnl1.ClientID %>");
            var lblComName = document.getElementById("<%=LblCompName.ClientID%>");
           var lblcomadd = document.getElementById("<%=LblAddress.ClientID%>");
           var txtDate = document.getElementById("<%=lbldate.ClientID%>");
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html><head><title>DIV Contents</title></head>');

            printWindow.document.write('<body>');
            printWindow.document.write('<center>');
            printWindow.document.write('<span style="font-size:15px; font-weight:bold; font-family:verdana">' + lblComName.innerHTML + '</span>');
            printWindow.document.write('</br>');
            printWindow.document.write('<span style="font-size:14px;font-family:verdana">' + lblcomadd.innerHTML + '</span>');
            printWindow.document.write('</center>');

            printWindow.document.write('<span style="font-size:14px; font-weight:bold; font-family:verdana">CUTTING STATUS REPORT   </span>');
            printWindow.document.write('<span style="font-size:14px; width:30px font-weight:bold; font-family:verdana"></span>');
            printWindow.document.write('<span style="font-size:13px;font-family:verdana;font-weight:bold">AS ON ' + txtDate.innerHTML + '</span>');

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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   
    <table width="1100px" >
        <tr>
            <td align="left">
                <table>
                    <tr>
                        <td style="font-size:17px; font-family:Calibri;  font-weight:bold;">
                              CUTTING STATUS REPORT
                        </td><td></td><td></td><td></td>
                        <td style="font-size:15px; font-family:Calibri;  font-weight:bold;">
                          
                        </td>
                    </tr>
                </table> 
             
            </td>
        </tr><tr><td></td></tr>
        <tr>
            <td align="left" >
                <table>
                    <tr>
                         <td class="LAbel">Premises :</td><td ><%--<asp:DropDownList ID="ddl_Premises" runat="server" CssClass="B_DropDown"></asp:DropDownList>--%><asp:Label ID="lblPremises" runat="server" CssClass="LAbel2"></asp:Label>|</td>
           <td>|</td> <td class="LAbel">Date :</td><td><asp:TextBox ID="txtDate" runat="server" CssClass="text"></asp:TextBox><asp:CalendarExtender ID="cal1" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender></td>
            <td class="LAbel"><asp:Button ID="btn_Show" runat="server" Text="Show" CssClass="button myButtons" OnClick="btn_Show_Click"  /></td>
                    </tr>
                </table>
            </td>     
        </tr>
    </table>
     <table><tr><td><asp:Label ID="LblCompName" runat="server"   CssClass="Hide_com"></asp:Label><br /> <asp:Label ID="LblAddress" runat="server" CssClass="Hide_com"></asp:Label><asp:Label ID="lbldate" runat="server" CssClass="Hide_com"></asp:Label><br /></td></tr></table>
   <asp:Panel ID="pnl1" runat="server"  ScrollBars="Auto" Height="500px"  >

    <table width="1100px">
        <tr><td style="width:1000px">
            <table>
                <tr><td style="width:333px"></td><td style="width:333px"></td>
                    <td align="right" style="width:333px">
                    <asp:ImageButton ID="imgprint" runat="server" ImageUrl="~/images/Print.jpg" Width="30px" Height="30px" CssClass="myButtons" OnClientClick="return PrintPanel();" />
                    </td></tr>
            </table>
            </td><td style="width:100px" align="right"><%--<asp:ImageButton ID="imgprint" runat="server" ImageUrl="~/images/Print.jpg" Width="30px" Height="30px" />--%></td></tr>
        <tr><td align="left"><asp:Literal ID="Literal1" runat="server"></asp:Literal></td></tr>
    </table>
        
    </asp:Panel>
</asp:Content>

