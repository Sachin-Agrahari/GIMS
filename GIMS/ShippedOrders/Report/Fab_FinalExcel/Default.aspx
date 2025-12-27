<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Fab_Sum_After_Cut_FabricDet" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .HeaderStyle {
            background-color: none;
        }

        .headCellStyle {
            font-weight: bold;
            border: solid 1px #808080;
            text-align: left;
            padding-left: 10px;
        }

        .BorderLeft {
            border-left: solid;
        }

        .BorderRight {
            border-right: solid;
            font-size: 11px;
        }

        .BorderTop {
            border-top: solid;
            font-size: 11px;
        }

        .BorderBottom {
            border-bottom: solid;
            font-size: 11px;
        }

        .CellStyleLeft {
            border: solid 1px #808080;
            text-align: left;
            padding-left: 10px;
            font-size: 11px;
        }

        .CellStyleLeftSide {
            border: solid 1px #808080;
            text-align: right;
            padding-right: 10px;
            font-size: 11px;
            border-left: solid;
        }

        .CellStyleRightSide {
            border: solid 1px #808080;
            text-align: right;
            border-right: solid;
            font-size: 11px;
        }

        .CellStyleRight {
            border: solid 1px #808080;
            text-align: right;
            font-size: 11px;
        }

        .CellStyleFooter {
            text-align: right;
            vertical-align: top;
            font-weight: bold;
            border: solid 1px #808080;
            border-bottom: solid;
            background-color: #c0c0c0;
            font-size: 11px;
        }

        .CellStyleFooterLeft {
            text-align: right;
            vertical-align: top;
            font-weight: bold;
            border: solid 1px #808080;
            border-bottom: solid;
            border-left: solid;
            background-color: #c0c0c0;
            font-size: 11px;
        }

        .CellStyleFooterRight {
            text-align: right;
            vertical-align: top;
            font-weight: bold;
            border: solid 1px #808080;
            border-bottom: solid;
            border-right: solid;
            background-color: #c0c0c0;
            font-size: 11px;
        }

        .Header {
            font-size: x-large;
            font-weight: bold;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:GridView ID="GridView1" runat="server" Visible="False">
        </asp:GridView>
        <div>
            <table>
                <tr>
                    <td></td>
                </tr>
            </table>


            <asp:Table ID="Tblfabric" runat="server" Width="1100px" CellSpacing="0" Height="123px" Style="font: normal 11px Arial, Helvetica, sans-serif;">
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="13" CssClass="headCellStyle BorderLeft BorderTop BorderRight Header">
                        FABRIC STATUS SUMMARY AFTER SHIPPED
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>

                    <asp:TableCell RowSpan="3" CssClass="headCellStyle BorderLeft BorderBottom BorderTop" Width="50px">
                            Sr. no.               
                    </asp:TableCell>

                    <asp:TableCell RowSpan="3" CssClass="headCellStyle  BorderBottom BorderTop" Width="100px">
                         Sample Merchant <br/> <br/> Prod. Merchant
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle BorderBottom  BorderTop" RowSpan="3" Width="100px">
                       Buyer <%-- <br /> <br />    Production Avg. (After PP)--%>
                    </asp:TableCell>
                    <asp:TableCell RowSpan="3" CssClass="headCellStyle  BorderBottom BorderTop" Width="100px">
                       Style No <br /> <br />  <br /> <br />  Key Number                  
                    </asp:TableCell>
                    <%-- <asp:TableCell RowSpan="3" CssClass="headCellStyle  BorderBottom BorderTop" Width="100px">
                       Key Number
                    </asp:TableCell>--%>
                    <asp:TableCell RowSpan="3" CssClass="headCellStyle  BorderBottom BorderTop" Width="100px">
                      Fabric Details
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  BorderTop">
                     BO Qty 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  BorderTop">
                      Required As Per Sample Avg.                    
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  BorderTop">
                     PO Raised                    
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyle BorderTop">
                     BO Qty                  
                    </asp:TableCell>
                    <%--       <asp:TableCell  CssClass="headCellStyle BorderBottom  BorderTop" RowSpan="3" >
                    
                    </asp:TableCell>--%>
                    <asp:TableCell CssClass="headCellStyle  BorderBottom BorderTop" Width="250px" RowSpan="3">
                                                             <%--Required Fabric As Per Cut Avg.(Mean) <br/>--%>
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyle  BorderBottom BorderTop" RowSpan="3" Width="120px">
                                  <%--        Fabric Required As Per
                        Cut Avg. Status of fabric  --%>
                        
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyle  BorderTop BorderRight" Width="160px">
                                  Shipped Qty 
                    </asp:TableCell>

                </asp:TableRow>

                <asp:TableRow>
                    <%--   <asp:TableCell CssClass="headCellStyle">
                       Style No                    
                    </asp:TableCell>--%>
                    <asp:TableCell CssClass="headCellStyle ">
                       Sample Avg.                 
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyle">
                       Extra Raised                    
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle">
                      Extra %               
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle">
                      Extra Cut             
                    </asp:TableCell>
                    <%--      <asp:TableCell CssClass="headCellStyle">
                                 
                    </asp:TableCell>--%>
                    <asp:TableCell CssClass="headCellStyle BorderRight BorderBottom" RowSpan="2">
                       Shipped Status     
                    </asp:TableCell>
                    <%--       <asp:TableCell CssClass="headCellStyle  ">
                 Wast. % &nbsp;&nbsp;&nbsp;&nbsp; Wast. Qty.        
                    </asp:TableCell>--%>
                </asp:TableRow>

                <asp:TableRow>
                    <%--   <asp:TableCell CssClass="headCellStyle BorderBottom" >
                        Key Number           
                    </asp:TableCell>--%>
                    <asp:TableCell CssClass="headCellStyle BorderBottom">
                       PP Avg.                 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle BorderBottom">
                        Requisition Raised                 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  BorderBottom">
                      Fabric Received            
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  BorderBottom">
                     Cut Docket / Cut Qty             
                    </asp:TableCell>

                    <%--          <asp:TableCell CssClass="headCellStyle  BorderBottom" >                     
                        
                        
                        
                    </asp:TableCell>--%>

                    <%--    <asp:TableCell CssClass="headCellStyle BorderBottom  BorderRight">
                     Ship Bal Qty
                    </asp:TableCell>--%>
                </asp:TableRow>

                <%-- <asp:TableRow>
                    <asp:TableCell CssClass="headCellStyle BorderBottom">
                        Total Required fabric                 
                    </asp:TableCell>
                </asp:TableRow>--%>
            </asp:Table>
        </div>

        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>


        
    </form>
</body>
</html>

