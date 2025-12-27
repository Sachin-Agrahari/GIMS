<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Fab_Sum_Before_Cut_FabricDet" Codebehind="FabricDet.aspx.cs" %>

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
            text-align:left;
            padding-left:10px;
        }

        .BorderLeft{
            border-left:solid;   
        }

        .BorderRight{
            border-right:solid;   
        }

        .BorderTop{
            border-top:solid;   
        }

        .BorderBottom{
            border-bottom:solid;   
        }

        .CellStyleLeft {            
            border: solid 1px #808080;
            text-align:left;

        }

        .CellStyleLeftTop {            
            border: solid 1px #808080;
            text-align:left;
             border-top:solid;   
        }

        .CellStyleLeftSideTop {            
            border: solid 1px #808080;
            text-align:right;
            padding-right:10px;
               border-left:solid;  
                border-top:solid;   
        }

        .CellStyleLeftSide {            
            border: solid 1px #808080;
            text-align:right;
            padding-right:10px;
               border-left:solid;               
        }


         .CellStyleRightSideTop {            
            border: solid 1px #808080;
            text-align:right;
            border-right:solid; 
             border-top:solid;   
        }

        .CellStyleRightSide {            
            border: solid 1px #808080;
            text-align:right;
            border-right:solid; 

        }
        .CellStyleRight {            
            border: solid 1px #808080;
            text-align:right;
        }

        .CellStyleRightTop {            
            border: solid 1px #808080;
            text-align:right;
             border-top:solid;   
        }

        .CellStyleFooter {
             text-align:right;
             vertical-align:top;
             font-weight: bold;
             border: solid 1px #808080;
             border-bottom:solid;      
             background-color: #c0c0c0;       
        }

        .CellStyleFooterLeft {
             text-align:right;
             vertical-align:top;
             font-weight: bold;
             border: solid 1px #808080;
             border-bottom:solid;             
             border-left:solid;   
             background-color: #c0c0c0;
        }

        .CellStyleFooterRight {
             text-align:right;
             vertical-align:top;
             font-weight: bold;
             border: solid 1px #808080;
             border-bottom:solid;     
             border-right:solid;  
             background-color: #c0c0c0;         
        }
         .Header{
            font-size:x-large;
            font-weight: bold;
            text-align:center;
            
        }
        
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div>

            <asp:Table ID="Tblfabric" runat="server" Width="100%" CellSpacing="0" Height="123px" Style="font: normal 11px Arial, Helvetica, sans-serif;">
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="12" CssClass="headCellStyle BorderLeft BorderTop BorderRight Header" >
                        FABRIC SUMMARY AFTER CUTTING
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>

                    <asp:TableCell RowSpan="3" CssClass="headCellStyle BorderLeft  BorderTop" Width="50px" >
                            Sr. no.               
                    </asp:TableCell>

                    <asp:TableCell RowSpan="3" CssClass="headCellStyle   BorderTop" Width="100px">
                         Sample Merchant <br/> <br/> Prod. Merchant
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle   BorderTop"  RowSpan="3" Width="100px">
                       Buyer <br/> <br/> Desc.
                    </asp:TableCell>
                    <asp:TableCell RowSpan="3"  CssClass="headCellStyle   BorderTop" Width="100px">
                       Style No <br /> <br />    Key Number  <br /> <br />  Prod Premises                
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
                       <asp:TableCell  CssClass="headCellStyle   BorderTop" RowSpan="3" >
                    PP Avg.
                     (Avg, <br /><br /> CPL-Srinkage %, <br /><br />  Wastage%,  <br /><br /> Final Avg.)
                    </asp:TableCell>
                     <asp:TableCell CssClass="headCellStyle   BorderTop" Width="250px" RowSpan="3" >
                                                             <%--Required Fabric As Per Cut Avg.(Mean) <br/>--%>
                                        </asp:TableCell>
                 
                    <asp:TableCell  CssClass="headCellStyle  BorderTop BorderTop BorderRight"  Width="120px" RowSpan="2">
                                  <%--        Fabric Required As Per
                        Cut Avg.--%> Status of fabric 
                    </asp:TableCell>    

                  <%--   <asp:TableCell  CssClass="headCellStyle  BorderTop BorderRight"  Width="160px">
                                  Shipped Qty 
                    </asp:TableCell>    --%>

                </asp:TableRow>

                <asp:TableRow>
                 <%--   <asp:TableCell CssClass="headCellStyle">
                       Style No                    
                    </asp:TableCell>--%>
                    <asp:TableCell CssClass="headCellStyle " RowSpan="2">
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
                   <%--    <asp:TableCell CssClass="headCellStyle BorderRight">
                                 
                    </asp:TableCell>--%>
               <%--     <asp:TableCell CssClass="headCellStyle BorderRight " >
                       Shipped Status     
                    </asp:TableCell>--%>
                <%--       <asp:TableCell CssClass="headCellStyle  ">
                 Wast. % &nbsp;&nbsp;&nbsp;&nbsp; Wast. Qty.        
                    </asp:TableCell>--%>    

                </asp:TableRow>

                <asp:TableRow>
                 <%--   <asp:TableCell CssClass="headCellStyle BorderBottom" >
                        Key Number           
                    </asp:TableCell>--%>
                    <%--  <asp:TableCell CssClass="headCellStyle BorderBottom" >
                       Cut Width              
                    </asp:TableCell>--%>

                    <asp:TableCell CssClass="headCellStyle " >
                        Requisition Raised                 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  " >
                      Fabric Received            
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  " >
                     Cut Docket / Cut Qty             
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyle   BorderRight" >
                      Balance in GIMS Ledger            
                    </asp:TableCell>

                   <%-- <asp:TableCell CssClass="headCellStyle BorderBottom  BorderRight">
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

