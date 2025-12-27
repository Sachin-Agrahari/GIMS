<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_New_Default_View_Default_Ord" Codebehind="Default_Ord.ascx.cs" %>
<%@ Register  Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit"  TagPrefix="asp"%>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="~/Production_New/View/Order/CommonUserControl.ascx" TagPrefix="uc1" TagName="CommonUserControl" %>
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
            printWindow.document.write('Production :<span style="font-size:14px;font-family:verdana;font-weight:bold" >' + LblRepName.innerHTML + " Order" + '</span>');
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

       <center>
          <table><tr><td><asp:Label ID="lbl_Dept" Font-Bold="true" Font-Size="Medium" runat="server"></asp:Label></td></tr></table>
      </center>    
  <table style="width:1267px">
                   <tr>
                       <td align="left">
                           <table>
                               <tr><td class="tdcommon">Premises :</td>
                                   <td style="width:80px"  >
                                    <telerik:RadComboBox ID="ddlPremises" runat="server"
                                    OnSelectedIndexChanged="ddlPremises_SelectedIndexChanged"
                                    AutoPostBack="true" Width="80px" Skin="Default2006"  Enabled="false">
                                </telerik:RadComboBox>
                             </td><td></td>
                                   <td class="tdcommon" >Date :</td><td style="width:80px"> <asp:TextBox ID="txtDate" runat="server" CssClass="input" OnTextChanged="txtDate_TextChanged" AutoPostBack="true" Width="80px"></asp:TextBox>
                                <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender></td>
                                   
                                   <td style="width:70px"><asp:Button ID="BtnView" runat="server" OnClick="BtnView_Click" Text="Detail" Width="70px"  /></td><td></td>
                                   <td style="width:70px"><asp:Button ID="btnopen" runat="server" Text="Edit" OnClick="btnopen_Click" Width="70px" /></td>
                                   <td>
                                       <asp:Panel ID="pnlView" runat="server"   Visible="false">

                                       <table id="td_open" runat="server" border="1"  style="border-color:gray; border-collapse:collapse;border-style:solid;padding-top:5px" >
                                           <tr>
                                                <td class="tdcommon">Style :</td> <td style="width:200px">
                                                    <asp:DropDownList ID="ddl_style"  runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_style_SelectedIndexChanged"  Width="180px" CssClass="B_DropDown"></asp:DropDownList>
                                                                                  </td>
                                           <td class="tdcommon">Jobber :</td> <td style="width:200px"><asp:DropDownList ID="ddl_Jobber" AllowCustomText="true" CssClass="B_DropDown"  Width="180px"  OnSelectedIndexChanged="ddl_Jobber_SelectedIndexChanged" runat="server"  AutoPostBack="true"></asp:DropDownList></td>
                                          <td class="tdcommon">Challan Number :</td>  <td style="width:150px"><asp:DropDownList Width="140px" ID="ddl_ChallanNo" AllowCustomText="true" CssClass="B_DropDown"  OnSelectedIndexChanged="ddl_ChallanNo_SelectedIndexChanged" runat="server" AutoPostBack="true"></asp:DropDownList></td>
                                           </tr>
                                       </table>
                                       </asp:Panel>
                                   </td>
                                   <td style="width:25px"><asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                                        Height="25px" Width="25px" OnClientClick="return PrintPanel();" CssClass="myButtons" /></td>
                               </tr>
                              
                           </table>
                       </td>
                      
                       
                   </tr>

  </table>
    <asp:Panel ID="Panel1" runat="server">
  <table style="width:1267px">
          <tr>
           <td align="left">
           <uc1:CommonUserControl runat="server" ID="CommonUserControl" Visible="false" />      
               <asp:Label ID="lblholidays" runat="server" Visible="false"></asp:Label> 
           </td>
            </tr>
             </table>
  </asp:Panel>
     <table><tr><td><asp:Label ID="LblCompName" runat="server"   CssClass="Hide_com"></asp:Label><br /> <asp:Label ID="LblAddress" runat="server" CssClass="Hide_com"></asp:Label><br /> <asp:Label ID="LblRepName" runat="server"   CssClass="Hide_com" Text="PRODUCTION ENTRY "></asp:Label></td></tr></table>
