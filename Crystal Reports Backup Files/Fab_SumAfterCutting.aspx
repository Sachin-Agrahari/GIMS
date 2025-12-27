<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Fab_Sum_After_Cutting" Codebehind="Fab_SumAfterCutting.aspx.cs" %>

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

          .headCellStyleBlankRecord {
            font-weight: bold;
            border-top: solid 3px black;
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
            border-left: solid 1px #808080;
            border-right: solid 1px #808080;
            border-bottom: solid 3px black;
            background-color: #c0c0c0;
            font-size: 11px;
        }

        .CellStyleFooterLeft {
            text-align: right;
            vertical-align: top;
            font-weight: bold;
            /*border: solid 1px #808080;
            border-bottom: solid;
            border-left: solid;*/
            border-left: solid 3px black;
            border-right: solid 1px #808080;
            border-bottom: solid 3px black;
            background-color: #c0c0c0;
            font-size: 11px;
        }

        .CellStyleFooterRight {
            text-align: right;
            vertical-align: top;
            font-weight: bold;
            /*border: solid 1px #808080;
            border-bottom: solid;
            border-right: solid;*/
            border-left: solid 1px #808080;
            border-right: solid 3px black;
            border-bottom: solid 3px black;
            background-color: #c0c0c0;
            font-size: 11px;
        }

        .Header {
            font-size: x-large;
            font-weight: bold;
            text-align: center;
        }

        .CellStyleLeftTop {
            border: solid 1px #808080;
            text-align: left;
            border-top: solid;
        }

        .CellStyleLeftSideTop {
            border: solid 1px #808080;
            text-align: right;
            padding-right: 10px;
            border-left: solid;
            border-top: solid;
        }

        .CellStyleRightSideTop {
            border: solid 1px #808080;
            text-align: right;
            border-right: solid;
            border-top: solid;
        }

        .CellStyleRightTop {
            border: solid 1px #808080;
            text-align: right;
            border-top: solid;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div>



            <asp:Table ID="Tblfabric" runat="server" Width="100%" CellSpacing="0" Height="123px" Style="font: normal 11px Arial, Helvetica, sans-serif; border-color: black; border-width: medium">
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="13" CssClass="headCellStyle BorderLeft BorderTop BorderRight Header">
                        FABRIC STATUS SUMMARY AFTER SHIPPED
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>

                    <asp:TableCell RowSpan="3" CssClass="headCellStyle BorderLeft  BorderTop" Width="50px">
                            Sr. no.               
                    </asp:TableCell>

                    <asp:TableCell RowSpan="3" CssClass="headCellStyle   BorderTop" Width="100px">
                         Sample Merchant <br/> <br/> Prod. Merchant
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle   BorderTop" RowSpan="3" Width="100px">
                       Buyer <br /><br />  Desc.  <%-- <br /> <br />    Production Avg. (After PP)--%>
                    </asp:TableCell>
                    <asp:TableCell RowSpan="3" CssClass="headCellStyle   BorderTop" Width="100px">
                       Style No <br /> <br />    Key Number <br /> <br />Prod Premises                 
                    </asp:TableCell>
                    <%-- <asp:TableCell RowSpan="3" CssClass="headCellStyle  BorderBottom BorderTop" Width="100px">
                       Key Number
                    </asp:TableCell>--%>
                    <asp:TableCell RowSpan="3" CssClass="headCellStyle   BorderTop" Width="100px">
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
                    <asp:TableCell CssClass="headCellStyleBlankRecord" Width="250px" RowSpan="3">
                        &nbsp;                               <%--Required Fabric As Per Cut Avg.(Mean) <br/>--%>
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyleBlankRecord" RowSpan="3" Width="120px">
                                  <%--        Fabric Required As Per
                        Cut Avg. Status of fabric  --%>
                        &nbsp;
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
                    <asp:TableCell CssClass="headCellStyle BorderRight " RowSpan="2">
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
                    <asp:TableCell CssClass="headCellStyle ">
                       PP Avg.                 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle ">
                        Requisition Raised                 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  ">
                      Fabric Received            
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  ">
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

