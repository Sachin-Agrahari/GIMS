<%@ Page Language="C#" AutoEventWireup="true" Inherits="ReportView_BuyerOrderVw" Codebehind="BuyerOrderVw.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Buyer Order</title>
  
    <style>
    .buttonStyle
    {
    background-color: #ffc080; background-image: none; border-style:solid; border-width:1; border-color: Gray ; border-radius: 5px;
    }
    </style>
</head>
<body>
    <form id="form1" runat="server">
   
    <br />
  
    
    <div>
    
    
    
    
    
    
    
    
    
    
    <table width="60%" align="center" border="0" cellspacing="0" cellpadding="0" id="tblReport" runat="server" >
    <tr>
    <td>
    <button id="btnPrint" onclick="window.print();" class="buttonStyle" >Print</button>
    &nbsp; &nbsp; <asp:Button ID="btnExpertToExcelAll" runat="server" CssClass="buttonStyle"   
                            onclick="btnExpertToExcelAll_Click" Text="Export To Excel" />
    </td>
    </tr>
    <tr>
    <td>
    &nbsp;
    </td>
    </tr>
        <tr>
            <td align="left" valign="top">
            <asp:Literal ID="litBuyerOrder" runat="server"></asp:Literal>
            </td>
        </tr>
        <tr>
            <td align="left" valign="top">
             <table width="100%" border="1" bordercolor="#cccccc" cellspacing="0" cellpadding="0"
                    style="font: bold 13px Arial, Helvetica, sans-serif; border-collapse: collapse">
                    <tr>
                        <td width="150px" height="150px" align="left" valign="top" style="padding: 10px 0 0 8px">&nbsp;
                            <%--<img src="../shirt-img.jpg" width="200" height="148" />--%>
                            <asp:Image ID="imgCloth" runat="server" Height="140px" Width="140px" />
                        </td>
                        <td width="40%" align="left" valign="bottom">
                            <table width="100%" border="1" bordercolor="#cccccc" cellspacing="0" cellpadding="0"
                                style="border-collapse: collapse; padding: 4px; font-size: 12px; font-weight: normal">
                                <tr style='font-size:15px'>
                                    <td align="left">
                                        <strong>Fabrication Premises</strong> &nbsp; <%=Session["CompanyUnit"]%> 
                                    </td>
                                </tr>
                                <%--<tr>
                                    <td align="left">
                                        <%=Session["CompanyUnit"]%> 
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td align="left">
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="left" valign="top">
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr style='font-size:15px'>
                                    <td width="32%" height="25" align="left">
                                        &nbsp; Cutting Order :- <asp:Label ID="lblCuttingOrder" runat="server"></asp:Label> / Recvd :- <asp:Label ID="lblCuttingRecv" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    <%--<table id="tblReport" runat="server" width="100%">
    <tr>
    <td>
    <asp:Literal ID="litBuyerOrder" runat="server"></asp:Literal>
    </td>
    </tr>
    </table>--%>
    
    </div>
    </form>
</body>
</html>
