<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_ProductionHourWiseWithSize" EnableViewState="true" Codebehind="ProductionHourWiseWithSize.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../css/main.css" rel="stylesheet" />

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
</style>
<script type="text/javascript">
    function SelectCheckboxes(index) {
        var masterTable = $find("<%= gv_ProdHourEntry.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty2 = row[index].findElement("txt_CurrentQty2");
        var lbl_S2 = row[index].findElement("lbl_S2");

        alert(index);



    }
</script>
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
        </td>
    </tr>
    <tr>
        <td>


            <telerik:RadGrid ID="gv_ProdHourEntry" runat="server" Skin="Office2007" AutoGenerateColumns="false" Width="1200px" OnItemDataBound="gv_ProdHourEntry_ItemDataBound" OnItemCreated="gv_ProdHourEntry_ItemCreated">
                <MasterTableView>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Order No" >
                            <HeaderStyle HorizontalAlign="Left" Width="130px" />
                            <ItemStyle HorizontalAlign="Left" Width="130px" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_OrderNo" runat="server" Text='<%#Eval("ORderNO") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Style" UniqueName="Style">
                            <HeaderStyle HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Color">
                            <HeaderStyle HorizontalAlign="Left" Width="100px" />
                            <ItemStyle HorizontalAlign="Left" Width="100px" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("ColourName") %>'></asp:Label>
                                <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("colorID") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="">
                            <HeaderStyle HorizontalAlign="Center" Width="50px" />
                            <ItemStyle HorizontalAlign="Center" Width="50px" />
                            <ItemTemplate>
                                <span style="text-align: center; font-weight: bold">Balance  
                                       <br />
                                    <br />
                                    Current  
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S1">
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                            <HeaderStyle HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" />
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
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </td>
    </tr>

</table>
