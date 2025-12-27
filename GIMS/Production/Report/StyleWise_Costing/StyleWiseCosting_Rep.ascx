<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_StyleWiseCosting_Rep" Codebehind="StyleWiseCosting_Rep.ascx.cs" %>
<link href="../TandAapproval/css/WebResource_006.css" rel="stylesheet" />
<link href="../TandAapproval/css/NewStyle.css" rel="stylesheet" />

<%--<asp:DataList ID="DtLstStyleWiseCosting" runat="server" OnItemDataBound="DtLstStyleWiseCosting_ItemDataBound">
    <HeaderTemplate>
        <colgroup>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
        </colgroup>
        <thead>
            <tr>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Sewing</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Smv</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">BO Qty</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Target</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Qty</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Amount</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Avg.</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Qty</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Amount</td>
                <td scope="col" class="GridHeader_Vista" style="font-weight: bold; cursor: move;">Avg.</td>

            </tr>
        </thead>
    </HeaderTemplate>
    <ItemTemplate>
        <colgroup>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
            <col>
        </colgroup>

        <tbody class="MasterTable_Vista">
            <tr>
                <td>
                    <asp:Literal ID="LitralHead" runat="server"></asp:Literal></td> 
            </tr>
            <tr class="GridRow_Office2007">
                <td style="width: 10%; text-align: left;" class="GridRow_Vista">
                    <asp:Label ID="LblDept" runat="server" Text='<%#Eval("Department") %>'></asp:Label>
                 </td>
             </tr
              <tr class="GridRow_Office2007">
                  <td>
                    <asp:Literal ID="Literal1" runat="server"></asp:Literal></td>
      <%--      <td style="width: 10%; text-align: left; bo" class="GridRow_Vista"><%#Eval("StyleNO") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("SMV") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("Qty") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("Qty") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("TodaysQty") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("TodaysCost") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("TodayAvg") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("TotalQTy") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("TotalAmount") %> </td>
                <td style="width: 10%; text-align: left;" class="GridRow_Vista"><%#Eval("TodayAvg") %> </td>--%>
<%--            </tr>

        </tbody>

    </ItemTemplate>

</asp:DataList>--%>

<div id="DivStyleWiseCosting">
    <asp:Literal ID="LitralHead" runat="server"></asp:Literal>
    <asp:Literal ID="LitralBody" runat="server"></asp:Literal>
</div>
