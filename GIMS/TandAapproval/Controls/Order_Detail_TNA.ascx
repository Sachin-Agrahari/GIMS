<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_Order_Detail_TNA_UC" Codebehind="Order_Detail_TNA.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link type="text/css" href="../DrillDownReport/_assets/css/thickbox.css" rel="stylesheet" />


<link href="../css/NewStyle.css" rel="stylesheet" />
<style type="text/css">
    .styleCL {
        text-align: Left;
        font-family: Raavi;
        font-size: small;
        padding-left: 10px;
    }

    .styleCLR {
        font: normal 10px Arial, Helvetica, sans-serif;
        border-collapse: collapse;
        border: 1px solid #000000;
        padding: 1px;
        color: Black;
        text-align: left;
    }

    .loading {
        background-color: #eeeefd;
        height: 100%;
        width: 100%;
        text-align: Left;
    }

        .loading img {
            margin-top: 120px;
            height: 33px;
        }

    .Display {
        display: none;
    }

    .modalBackground {
        background-color: Gray;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }
</style>
<style type="text/css">
    .style1 {
        border: 1px solid #000000;
        padding: 1px;
    }

    .style2 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
    }

    .style3 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
    }

    .style14 {
        color: #363636;
        /*line-height: 18px;*/
        /*font-style: normal;
        font-variant: normal;
        font-weight: normal;*/
        /*font-size: 12px;*/
        font-family: Arial, Helvetica, sans-serif;
        /*height: 26px;*/
    }

    .style5 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
        width: 160px;
        /*height: 24px;*/
    }

    .style15 {
        text-align: left;
        width: 83px;
    }

    .auto-style1 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
        width: 160px;
        /*height: 21px;*/
    }

    .auto-style2 {
        border: 1px solid #000000;
        padding: 1px;
        width: 140px;
        /*height: 21px;*/
    }

    .auto-style3 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
        /*height: 21px;*/
    }

    .auto-style4 {
        border: 1px solid #000000;
        padding: 1px;
        /*height: 21px;*/
    }
</style>

<asp:HiddenField ID="HKey_Number" runat="server" />




<table style="width: 100%; font-size: small;" id="tblBom" runat="server" cssclass="blk-text">
    <tr style="height:2px">
        <td colspan="4" style="font-family:Calibri">
            <asp:Label ID="lbl_CompanyName" runat="server"  Font-Bold="True" Font-Size="Large"></asp:Label><br />
            <asp:Label ID="lbl_Address" runat="server" Font-Size="Medium"></asp:Label><br />
            <asp:Label ID="lbl_ReportName" runat="server" Font-Bold="True" Font-Size="Medium">Merchant Activity Report</asp:Label>
        </td>
        <td>
            <asp:GridView ID="gv_PO" runat="server" AutoGenerateColumns="False" Width="100%" >
                <Columns>
                    <asp:BoundField HeaderText="PO Number" DataField="PONumber"></asp:BoundField>
                    <asp:BoundField HeaderText="Ex-Factory Dt." DataField="First_Delivery_Date" />
                    <%--<asp:BoundField HeaderText="Shipped Mode" DataField="First_Mode" />--%>

                    <asp:TemplateField HeaderText="Shipped Mode" SortExpression="First_Mode">                      
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("First_Mode") %>' 
                                    ForeColor= '<%# ((string)Eval("First_Mode")).ToLower().Equals("air") ? System.Drawing.Color.Red : System.Drawing.Color.Black %>'
                                    Font-Bold='<%# ((string)Eval("First_Mode")).ToLower().Equals("air") ? true : false %>'
                                    BackColor= '<%# ((string)Eval("First_Mode")).ToLower().Equals("air") ? System.Drawing.Color.Silver : System.Drawing.Color.White %>'
                                    >
                                    
                                </asp:Label>
                            </ItemTemplate>
                    </asp:TemplateField>


                </Columns>
                <HeaderStyle BackColor="Silver" BorderColor="White" />
            </asp:GridView>
        </td>
    </tr>

    <tr>
        <td style="width: 160px; " class="style3">Style
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblStyle" runat="server"></asp:Label>
        </td>
        <td style="width: 70px;" class="style3">Order-Qty
                      
        </td>


        <td class="style1" style="width: 140px; padding-left: 10px">

            <asp:LinkButton ID="lblQty" runat="server" OnClick="lnkViewBOMGV_Click" ForeColor="Black" Enabled="False" />
            <asp:LinkButton ID="lblTQty" runat="server" OnClick="lnkViewBOMGV_Click" ForeColor="Black"
                Visible="False" />
        </td>
        <td rowspan="7" align="center" style="width: 290px">
            <asp:Image ID="imgStyle" runat="server" Height="140px" Width="140px" />
            <%--   &nbsp;<asp:Image ID="imgStyle2" runat="server" Height="140px" Width="140px" />--%>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Description
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblDesc" runat="server"></asp:Label>
        </td>
        <td style="width: 70px;" class="style2">Season
        </td>
        <td style="width: 30px;" class="style2">

            <asp:Label ID="lblsea" runat="server"></asp:Label>
            <%# Eval("Shipped_Quantity").ToString().Trim()%>    
        </td>




    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Key Number
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblKeyNo" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="1">Age Group
        </td>
        <td class="style1" colspan="1">
            <asp:Label ID="lblAgeGro" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td class="auto-style1">Buyer
        </td>
        <td class="auto-style2">
            <asp:Label ID="lblBuyer" runat="server"></asp:Label>
        </td>
        <td class="auto-style3" colspan="1">Brand
        </td>
        <td class="auto-style4" colspan="1">
            <asp:Label ID="lblBrand" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Fabric
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblFabric" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="1">Quality
        </td>
        <td class="style1" colspan="1">
            <asp:Label ID="lblQuality" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Order Confirmed
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblOrderConf" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="1">Sampling
        </td>
        <td class="style1" colspan="1">
            <asp:Label ID="lblSampling" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Order Confirm T&amp;A Date
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblFabricOrder" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="1">Production
        </td>
        <td class="style1" colspan="1">
            <asp:Label ID="lblProd" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Delivery Date
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblDelDate" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="1">Avg. Rate
        </td>
        <td class="style1" colspan="1">
            <asp:Label ID="lblAvgRate" runat="server"></asp:Label>
        </td>
        <td class="style1" rowspan="4">
            <asp:GridView ID="GVFabricColor" runat="server" AutoGenerateColumns="False" Width="100%">
                <Columns>
                    <asp:BoundField DataField="Fabric" HeaderText="Fabric">
                        <ItemStyle Width="125px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Color" HeaderText="Print/Color" />
                </Columns>
                <HeaderStyle BackColor="Silver" BorderColor="White" />
            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">PCD
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lbl_PCD" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="1">SMV
        </td>
        <td class="style1" colspan="1">
            <asp:Label ID="lblsmv" runat="server"></asp:Label>
            <asp:Label ID="lblTarget" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px;" class="style3">Totalm Lead Time Available&nbsp;
        </td>
        <td class="style1" style="width: 140px;">
            <asp:Label ID="lblTotalLead" runat="server"></asp:Label>
        </td>
        <td class="style2" colspan="1">Ex-Fac Dt. For Bulk<br />
        </td>
        <td class="style1" colspan="1">
            <asp:Label ID="lbl_ExFac_Bulk" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 160px; background: #b9b8b8" class="style3" colspan="2">&nbsp;<strong>
            <asp:Label ID="lbl_DelayDays" runat="server"></asp:Label>
            &nbsp;Days Left For Shipment</strong></td>

        <td class="style2" colspan="1">PCD For Bulk</td>
        <td class="style1" colspan="1">
            <asp:Label ID="lbl_PCD_Bulk" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<div>
</div>


