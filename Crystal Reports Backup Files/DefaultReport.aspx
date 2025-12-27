<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_KeyNo_Detail_DefaultReport" MaintainScrollPositionOnPostback="true" Codebehind="DefaultReport.aspx.cs" %>

<%@ Register Src="~/Production/Report/ProductionDetails_IE/ProductionDetail_IEUC.ascx" TagPrefix="uc1" TagName="ProductionDetail_IEUC" %>
<%@ Register Src="~/Production/Report/JobWork/JobWork.ascx" TagPrefix="uc1" TagName="JobWork" %>
<%@ Register Src="~/TandAapproval/User_FabricSummary.ascx" TagPrefix="uc1" TagName="User_FabricSummary" %>
<%@ Register Src="~/TandAapproval/User_AccSummary.ascx" TagPrefix="uc1" TagName="User_AccSummary" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title></title>
    <style type="text/css">
        /*H2 {
            page-break-before: always;
        }*/
        .PageBreak {
            page-break-before: always;            
        }

        .PageBreakBefore {
            page-break-before: always;
            position: relative;
        }

        .PageBreakAfter {
            page-break-after:initial;
            position: relative;
            
        }

        .auto-style2 {
            width: 233px;
            font-weight: bold;
        }

        .auto-style3 {
            width: 184px;
            padding-left: 5px;
        }

        .auto-style5 {
            width: 82px;
            text-align: right;
            font-size: small;
            font-weight: bold;
        }

        .auto-style6 {
            font-size: small;
        }

        .auto-style7 {
            width: 184px;
            font-size: small;
            height: 30px;
            padding-left: 5px;
        }

        .auto-style8 {
            width: 280px;
            font-size: small;
            height: 30px;
            padding-left: 5px;
        }

        .auto-style9 {
            width: 233px;
            font-size: small;
            font-weight: bold;
            padding-left: 5px;
        }

        .auto-style10 {
            font-size: small;
            font-weight: bold;
        }

        .myArea {
            display: block;
            width: 100%;
            height: 100%;
        }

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

</head>
<body>
    <form id="form1" runat="server">
        <script type="text/javascript">

            function PrintPanel() {

                var panel = document.getElementById("<%=Panel1.ClientID %>");
                var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
                printWindow.document.write('<html moznomarginboxes="" mozdisallowselectionprint=""><head>');
                printWindow.document.write('  <style type="text/css">  .PageBreak {  page-break-inside:initial; } .PageBreakBefore {  page-break-before: always; } .PageBreakAfter {  page-break-after: always; }  .auto-style2 { width: 233px;  font-weight: bold;    }   .auto-style3 { width: 184px;   padding-left: 5px;   }  ');
                printWindow.document.write(' .auto-style5 {  width: 82px; text-align: right; font-size: small;  font-weight: bold; } ');
                printWindow.document.write('  .auto-style6 { font-size: small;  }  .auto-style7 {   width: 184px;    font-size: small;  height: 30px;      padding-left: 5px;    }  ');
                printWindow.document.write(' .auto-style8 {    width: 280px;  font-size: small;   height: 30px; padding-left: 5px; }  ');
                printWindow.document.write(' .auto-style9 {  width: 233px;  font-size: small; font-weight: bold; padding-left: 5px;  }      ');
                printWindow.document.write(' .auto-style10 { font-size: small; font-weight: bold; } .myArea { display: block; width: 100%;height: 100%;  }      </style> ');
                printWindow.document.write('</head><body >');
                printWindow.document.write(panel.innerHTML);
                printWindow.document.write('</body></html>');
                printWindow.document.close();
                setTimeout(function () {
                    printWindow.print();
                }, 500);
                setTimeout(function () {
                    //printWindow.close();
                }, 500);
                return false;
            }
        </script>

        <center>

        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:HiddenField ID="HiddenField1" runat="server" />

            
    <asp:Panel ID="Panel1" runat="server">
        <table style="width:750px">
            <tr><td align="Left"  style="width: 0%">
          <b> <asp:Label ID="lbl_Buyer" runat="server" Text="" /> </b>

                </td><td align="right" style="padding-right:30px ">                  
                    <b> <asp:Label ID="lbl_Style" runat="server" Text="" /> </b> 
                </td></tr>
            <tr><td colspan="2" >
     
       
          
             <asp:PlaceHolder ID="ProdPlaceHolder_UC" runat="server"></asp:PlaceHolder>

               

            <div id="DPalla" runat="server" >
                
   <H2>Palla Job Work (J)</H2>
        <uc1:JobWork runat="server" ID="JobWork" /> </div>
            <div id="DTesting" runat="server" >
       
        <asp:Literal ID="Literal1" runat="server" />   
              
            </div>
        </td></tr></table>        
              </asp:Panel>                
        </center>
    </form>
</body>
</html>
