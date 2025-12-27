<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_MMG_Detail_MMGDetail" Codebehind="MMGDetail.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
        <link href="../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
    <script src="../../../windowfiles/dhtmlwindow.js" type="text/javascript"></script>


    <style type="text/css">
        .btnCss {
            font-family: Arial;
            font-weight: bold;
            color: #FFFFFF;
            text-align: center;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }
        .btn {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../images/btn1.png) 0px 0px no-repeat;
        }
        .labelstyle {
            font-size: 15px;
            font-weight: bold;
            font-family: Calibri;
        }
        .select {
            width: 200px;
            height: 29px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }
        .qty {
            text-align: right;
            padding-right: 15px;
        }
        .header {
            font-weight: bold;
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
        .divWaiting {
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


        }
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager> 
        <table>
            <tr><td align="right">
                           <asp:Button ID="btnSave" Text="Save" runat="server" CssClass="btnCss" OnClick="btnSave_Click"  /></td></tr>
            <tr><td><telerik:RadGrid ID="GrdMMG" runat="server"   
                               Skin="Office2007" AutoGenerateColumns="False" GridLines="None"                              >
             <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn  HeaderText="Key Number"
                                            ItemStyle-Width="80px" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID ="txt_KeyNumber" runat="server" Text='<%#Eval("Key_number") %>' />                                                  
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn> 

                                        <telerik:GridTemplateColumn  HeaderText="Po Number"
                                            ItemStyle-Width="80px" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID ="txt_ponumber" runat="server" Text='<%#Eval("ponumber") %>' />                                                  
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn> 

                                        <telerik:GridTemplateColumn  HeaderText="Merch. Exporter No."
                                            ItemStyle-Width="150px" HeaderStyle-Width="150px">
                                            <ItemTemplate>
                                                <asp:Label ID ="txt_MerchNo" runat="server" Text='<%#Eval("Ch_ord_no") %>' />                                                  
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn> 

                                        <telerik:GridBoundColumn HeaderText ="Shipped Qty" DataField="ShipQty" UniqueName="ShipQty" ItemStyle-CssClass="qty" HeaderStyle-Width="80px" ItemStyle-Width="80px" ></telerik:GridBoundColumn>

                                        <telerik:GridTemplateColumn  HeaderText="Invoice No."
                                            ItemStyle-Width="110px" HeaderStyle-Width="110px">
                                            <ItemTemplate>
                                                <asp:Label ID ="txt_invno" runat="server" Text='<%#Eval("invno") %>' />                                                  
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>                                                                               

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Center" HeaderText="MMG No." ItemStyle-CssClass="qty" 
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-Width="100px" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:TextBox ID ="txt_mmg_no" runat="server" CssClass="textboxEditable"  Font-Size="Small"  Text='<%#Eval("mmg_no") %>' />                                                
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Right" />
                                        </telerik:GridTemplateColumn> 

                                         <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="MMG Date" 
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-Width="80px" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:TextBox ID ="txt_mmg_dt" runat="server" Font-Size="Small"  Text='<%#Eval("mmg_dt") %>' Width="80px" />  
                                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_mmg_dt" Format="dd-MMM-yyyy"></asp:CalendarExtender>                                           
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Right" />
                                            <ItemStyle HorizontalAlign="Right" />
                                        </telerik:GridTemplateColumn> 

                                        </Columns> 
                 </MasterTableView>
         </telerik:RadGrid></td></tr>
        </table>
     
    </div>
    </form>
</body>
</html>
