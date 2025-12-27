<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Controls_SizeWiseEntryProd" Codebehind="ProductionEntry_SizeWiseUC.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../../css/main.css" rel="stylesheet" />


<script type="text/javascript">
    function Validation(index) {
        var masterTable = $find("<%= gv_ProdHourEntry.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty1 = row[index].findElement("txt_CurrentQty1");
        var lbl_S1 = row[index].findElement("lbl_S1");

        var txt_CurrentQty2 = row[index].findElement("txt_CurrentQty2");
        var lbl_S2 = row[index].findElement("lbl_S2");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty4 = row[index].findElement("txt_CurrentQty4");
        var lbl_S4 = row[index].findElement("lbl_S4");

        var txt_CurrentQty5 = row[index].findElement("txt_CurrentQty5");
        var lbl_S5 = row[index].findElement("lbl_S5");

        var txt_CurrentQty6 = row[index].findElement("txt_CurrentQty6");
        var lbl_S6 = row[index].findElement("lbl_S6");

        var txt_CurrentQty7 = row[index].findElement("txt_CurrentQty7");
        var lbl_S7 = row[index].findElement("lbl_S7");

        var txt_CurrentQty8 = row[index].findElement("txt_CurrentQty8");
        var lbl_S8 = row[index].findElement("lbl_S8");

        var txt_CurrentQty9 = row[index].findElement("txt_CurrentQty9");
        var lbl_S9 = row[index].findElement("lbl_S9");

        var txt_CurrentQty10 = row[index].findElement("txt_CurrentQty10");
        var lbl_S10 = row[index].findElement("lbl_S10");

        var txt_CurrentQty11 = row[index].findElement("txt_CurrentQty11");
        var lbl_S11 = row[index].findElement("lbl_S11");

        var txt_CurrentQty12 = row[index].findElement("txt_CurrentQty12");
        var lbl_S12 = row[index].findElement("lbl_S12");

        var txt_CurrentQty13 = row[index].findElement("txt_CurrentQty13");
        var lbl_S13 = row[index].findElement("lbl_S13");

        var txt_CurrentQty14 = row[index].findElement("txt_CurrentQty14");
        var lbl_S14 = row[index].findElement("lbl_S14");

        var txt_CurrentQty15 = row[index].findElement("txt_CurrentQty15");
        var lbl_S15 = row[index].findElement("lbl_S15");

        if (txt_CurrentQty1.value != '0') {
            txt_CurrentQty1.className = "textbox2";
        }
        else {
            txt_CurrentQty1.className = "textbox";
        }

        if (txt_CurrentQty2.value != '0') {
            txt_CurrentQty2.className = "textbox2";
        }
        else {
            txt_CurrentQty2.className = "textbox";
        }

        if (txt_CurrentQty3.value != '0') {
            txt_CurrentQty3.className = "textbox2";
        }
        else {
            txt_CurrentQty3.className = "textbox";
        }

        if (txt_CurrentQty4.value != '0') {
            txt_CurrentQty4.className = "textbox2";
        }
        else {
            txt_CurrentQty4.className = "textbox";
        }

        if (txt_CurrentQty5.value != '0') {
            txt_CurrentQty5.className = "textbox2";
        }
        else {
            txt_CurrentQty5.className = "textbox";
        }

        if (txt_CurrentQty6.value != '0') {
            txt_CurrentQty6.className = "textbox2";
        }
        else {
            txt_CurrentQty6.className = "textbox";
        }

        if (txt_CurrentQty7.value != '0') {
            txt_CurrentQty7.className = "textbox2";
        }
        else {
            txt_CurrentQty7.className = "textbox";
        }

        if (txt_CurrentQty8.value != '0') {
            txt_CurrentQty8.className = "textbox2";
        }
        else {
            txt_CurrentQty8.className = "textbox";
        }

        if (txt_CurrentQty9.value != '0') {
            txt_CurrentQty9.className = "textbox2";
        }
        else {
            txt_CurrentQty9.className = "textbox";
        }

        if (txt_CurrentQty10.value != '0') {
            txt_CurrentQty10.className = "textbox2";
        }
        else {
            txt_CurrentQty10.className = "textbox";
        }

        if (txt_CurrentQty11.value != '0') {
            txt_CurrentQty11.className = "textbox2";
        }
        else {
            txt_CurrentQty11.className = "textbox";
        }

        if (txt_CurrentQty12.value != '0') {
            txt_CurrentQty12.className = "textbox2";
        }
        else {
            txt_CurrentQty12.className = "textbox";
        }

        if (txt_CurrentQty13.value != '0') {
            txt_CurrentQty13.className = "textbox2";
        }
        else {
            txt_CurrentQty13.className = "textbox";
        }

        if (txt_CurrentQty14.value != '0') {
            txt_CurrentQty14.className = "textbox2";
        }
        else {
            txt_CurrentQty14.className = "textbox";
        }

        if (txt_CurrentQty15.value != '0') {
            txt_CurrentQty15.className = "textbox2";
        }
        else {
            txt_CurrentQty15.className = "textbox";
        }



        if (parseInt(lbl_S1.innerHTML) < parseInt(txt_CurrentQty1.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty1.value = lbl_S1.innerHTML;
        }
        else if (parseInt(lbl_S2.innerHTML) < parseInt(txt_CurrentQty2.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty2.value = lbl_S2.innerHTML;
        }
        else if (parseInt(lbl_S3.innerHTML) < parseInt(txt_CurrentQty3.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty3.value = lbl_S3.innerHTML;
        }
        else if (parseInt(lbl_S4.innerHTML) < parseInt(txt_CurrentQty4.value)) {
            alert("Current Qty should be less then or equal to Balance .");
            txt_CurrentQty4.value = lbl_S4.innerHTML;
        }
        else if (parseInt(lbl_S5.innerHTML) < parseInt(txt_CurrentQty5.value)) {
            alert("Current Qty should be less then or equal to Balance .");
            txt_CurrentQty5.value = lbl_S5.innerHTML;
        }
        else if (parseInt(lbl_S6.innerHTML) < parseInt(txt_CurrentQty6.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty6.value = lbl_S6.innerHTML;
        }
        else if (parseInt(lbl_S7.innerHTML) < parseInt(txt_CurrentQty7.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty7.value = lbl_S7.innerHTML;
        }
        else if (parseInt(lbl_S8.innerHTML) < parseInt(txt_CurrentQty8.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty8.value = lbl_S8.innerHTML;
        }
        else if (parseInt(lbl_S9.innerHTML) < parseInt(txt_CurrentQty9.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty9.value = lbl_S9.innerHTML;
        }
        else if (parseInt(lbl_S10.innerHTML) < parseInt(txt_CurrentQty10.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty10.value = lbl_S10.innerHTML;
        }
        else if (parseInt(lbl_S11.innerHTML) < parseInt(txt_CurrentQty11.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty11.value = lbl_S11.innerHTML;
        }
        else if (parseInt(lbl_S12.innerHTML) < parseInt(txt_CurrentQty12.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty12.value = lbl_S12.innerHTML;
        }
        else if (parseInt(lbl_S13.innerHTML) < parseInt(txt_CurrentQty13.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty13.value = lbl_S13.innerHTML;
        }
        else if (parseInt(lbl_S14.innerHTML) < parseInt(txt_CurrentQty14.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty14.value = lbl_S14.innerHTML;
        }
        else if (parseInt(lbl_S15.innerHTML) < parseInt(txt_CurrentQty15.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty15.value = lbl_S15.innerHTML;
        }

        var lbl_BalCurrent = row[index].findElement("lbl_BalCurrent");
        lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);

    }
</script>

<style>
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 30px;
        text-align: center;
        tab-size: 4px;
        color: #6297BC;
        height: 13px;
    }

    .textbox2 {
        background-image: url(images/bg.png);
        border: 1px solid #faab09;
        width: 30px;
        text-align: center;
        tab-size: 4px;
        color: #6297BC;
        height: 13px;
    }

    .TrStyle {
        border-bottom-style: solid;
        border-width: thin;
        border-bottom-color: #D08AD9;
    }
</style>


<br />
<br />

<table>
    <tr>
        <td style="float: left; font-family: Calibri; font-weight: bold">Size&nbsp; Wise Production Entry
        </td>
    </tr>
    <tr>
        <td>
            <br />
        </td>
    </tr>
    <tr>
        <td>
            <span style="float: left; font-family: Calibri">Line No :
                <asp:Label ID="lbl_Lineno" runat="server"></asp:Label>
                &nbsp; |&nbsp;
                Hour No :
                <asp:Label ID="lbl_Hourno" runat="server"></asp:Label>
            </span>
            <span style="float: right">
                <asp:Button ID="btn_Save" runat="server" Text="Save" CssClass="button" OnClick="btn_Save_Click" /></span>
            <span style="float: right">
                <asp:Button ID="btn_Delete" runat="server" Text="Delete" CssClass="button" OnClick="btn_Delete_Click" Visible="false" />
                <asp:ConfirmButtonExtender ID="ConfirmButtonExtender1" runat="server" ConfirmText="Do You Want to delete Production Entry" TargetControlID="btn_Delete"></asp:ConfirmButtonExtender>
                <asp:HiddenField ID="HKey_Number" runat="server" />
            </span>
        </td>
    </tr>
    <tr>
        <td>
            <telerik:RadGrid ID="gv_ProdHourEntry" runat="server" Skin="Office2007" AutoGenerateColumns="false" Width="1200px" OnItemDataBound="gv_ProdHourEntry_ItemDataBound" OnItemCreated="gv_ProdHourEntry_ItemCreated">
                <GroupingSettings CaseSensitive="false" />
                <MasterTableView>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Order No">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="130px" />
                            <ItemStyle HorizontalAlign="Left" Width="130px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_OrderNo" runat="server" Text='<%#Eval("ORderNO") %>'></asp:Label>
                                <asp:HiddenField ID="hidPoNUmber" runat="server" Value='<%#Eval("PoNumber") %>' />
                                <asp:HiddenField ID="hidParty" runat="server" Value='<%#Eval("party") %>' />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Style / PONumber" UniqueName="Style">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>
                                <br />
                                <asp:Label ID="lbl_PoNumber" runat="server" Text='<%#Eval("PoNumber") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Print / Color" UniqueName="Color">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("ColorName") %>'></asp:Label>
                                <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("COLOUR") %>' Visible="false"></asp:Label>
                                <br />
                                <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("PrintName") %>'></asp:Label>
                                <asp:Label ID="lbl_PrintID" runat="server" Text='<%#Eval("PRINT") %>' Visible="false"></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Desc / Country" UniqueName="Descr">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Desc" runat="server" Text='<%#Eval("Descr") %>'></asp:Label>
                                <br />
                                <asp:Label ID="lbl_Country" runat="server" Text='<%#Eval("COUNTRY") %>'></asp:Label>

                                 <asp:Label ID="lbl_CountryID" runat="server" Text='<%#Eval("COUNTRYID") %>' Visible="false"></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Order Qty">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                            <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblOrder" runat="server" Text='<%#Eval("OrderQty") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="50px" />
                            <ItemStyle HorizontalAlign="Center" Width="50px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center; font-weight: bold">Balance  
                                       <br />
                                    <br />
                                    Current  
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S1">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS1" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S1" runat="server" Text='<%#Eval("BAlQTy_s1") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty1" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s1") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty1"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S2">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS2" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S2" runat="server" Text='<%#Eval("BAlQTy_s2") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty2" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s2") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty2"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S3">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS3" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S3" runat="server" Text='<%#Eval("BAlQTy_s3") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty3" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s3") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty3"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S4">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS4" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S4" runat="server" Text='<%#Eval("BAlQTy_s4") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty4" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s4") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty4"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S5">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS5" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S5" runat="server" Text='<%#Eval("BAlQTy_s5") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty5" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s5") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty5"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S6">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS6" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S6" runat="server" Text='<%#Eval("BAlQTy_s6") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty6" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s6") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty6"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S7">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS7" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S7" runat="server" Text='<%#Eval("BAlQTy_s7") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty7" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s7") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty7"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S8">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS8" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S8" runat="server" Text='<%#Eval("BAlQTy_s8") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty8" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s8") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty8"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S9">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS9" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S9" runat="server" Text='<%#Eval("BAlQTy_s9") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty9" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s9") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty9"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S10">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS10" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S10" runat="server" Text='<%#Eval("BAlQTy_s10") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty10" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s10") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty10"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S11">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS11" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S11" runat="server" Text='<%#Eval("BAlQTy_s11") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty11" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s11") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty11"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S12">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS12" runat="server"></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S12" runat="server" Text='<%#Eval("BAlQTy_s12") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty12" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s12") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty12"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S13">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS13" runat="server"></asp:Label>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S13" runat="server" Text='<%#Eval("BAlQTy_s13") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty13" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s13") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty13"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S14">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS14" runat="server"></asp:Label>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S14" runat="server" Text='<%#Eval("BAlQTy_s14") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty14" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s14") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty14"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S15">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:Label ID="LblHeadS15" runat="server"></asp:Label>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S15" runat="server" Text='<%#Eval("BAlQTy_s15") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty15" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s15") %>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty15"></asp:FilteredTextBoxExtender>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Total">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_BalTotal" runat="server" Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:Label ID="lbl_BalCurrent" runat="server" Font-Size="14px" ForeColor="#6297BC"></asp:Label>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </td>
    </tr>

</table>
