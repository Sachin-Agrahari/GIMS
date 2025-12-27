<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Received_Style_View_Style_ViewUc" CodeBehind="Style_ViewUc.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/Production_New/View/Received/ProductionEntryView.ascx" TagName="ProdEntry_View" TagPrefix="uc1" %>
<link href="../../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
<script src="../../../../windowfiles/dhtmlwindow.js"></script>
<style type="text/css">
    .B_DropDown {
        width: 80px;
        height: 20px;
        font-size: 11px;
        font-family: Calibri;
        text-align: left;
        padding-left: 1px;
        border-radius: 3px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
        padding-bottom: 4px;
    }
</style>

<%--HeaderSection--%>
<table style="width: 100%">
    <tr>
        <td align="left">
            <table>
                <tr>
                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Premises :</td>
                    <td>
                        <telerik:RadComboBox ID="ddlPremises" runat="server" OnSelectedIndexChanged="ddlPremises_SelectedIndexChanged"
                            AutoPostBack="true" Skin="Default2006" Width="100px" Enabled="false">
                        </telerik:RadComboBox>
                    </td>
                    <td></td>
                    <td style="font-family: Calibri; font-size: 12px; font-weight: bold">Date :</td>
                    <td style="width: 80px">
                        <asp:TextBox ID="txtDate" runat="server" CssClass="textbox" OnTextChanged="txtDate_TextChanged" AutoPostBack="true"></asp:TextBox>
                        <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddl_EmbType" runat="server" Width="80px" Visible="false" CssClass="B_DropDown">
                            <asp:ListItem Text="COMPUTER" Value="COMPUTER"></asp:ListItem>
                            <asp:ListItem Text="MACHINE" Value="MACHINE"></asp:ListItem>
                            <asp:ListItem Text="LASER-CUTTING" Value="LASER-CUTTING"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td>Style :</td>
                    <td style="width: 180px; font-weight: 700;">



                        <asp:DropDownList ID="ddl_styleOld" runat="server" Width="100px" CssClass="B_DropDown"></asp:DropDownList>
                    </td>

                    <td style="width: 70px">
                        <asp:Button ID="BtnView" runat="server" OnClick="BtnView_Click" Text="Detail" Width="70px" /></td>
                    <td style="width: 70px">
                        <asp:Button ID="btnopen" runat="server" Text="Edit" OnClick="btnopen_Click" Width="70px" Visible="False" /></td>
                    <td>

                        <asp:Panel ID="pnlView" runat="server" Visible="false">

                            <table id="td_open" runat="server" border="1" style="border-color: gray; border-collapse: collapse; border-style: solid; padding-top: 5px">
                                <tr>
                                    <td class="tdcommon">Style :</td>
                                    <td style="width: 200px">
                                        <%--  <asp:TextBox ID="txt_StyleSearch" runat="server" AutoPostBack="true" Style="width:143px; position: absolute" CssClass="textboxEditable" OnTextChanged="txt_StyleSearch_TextChanged"></asp:TextBox>--%>
                                        <asp:DropDownList ID="ddl_style" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_style_SelectedIndexChanged" Width="180px" CssClass="B_DropDown"></asp:DropDownList>
                                    </td>
                                    <td class="tdcommon">Jobber :</td>
                                    <td style="width: 200px">
                                        <asp:DropDownList ID="ddl_Jobber" AllowCustomText="true" CssClass="B_DropDown" Width="180px" OnSelectedIndexChanged="ddl_Jobber_SelectedIndexChanged" runat="server" AutoPostBack="true"></asp:DropDownList></td>
                                    <td class="tdcommon">Challan Number :</td>
                                    <td style="width: 150px">
                                        <asp:DropDownList Width="140px" ID="ddl_ChallanNo" AllowCustomText="true" CssClass="B_DropDown" OnSelectedIndexChanged="ddl_ChallanNo_SelectedIndexChanged" runat="server" AutoPostBack="true"></asp:DropDownList></td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                    <td style="width: 25px">
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                            Height="25px" Width="25px" OnClientClick="return PrintPanel();" CssClass=" button" />
                        <asp:Label ID="lbl_IsDirectGarph" runat="server" Text="No" Visible="false"></asp:Label>
                        <asp:Label ID="lblholidays" runat="server" Visible="false"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>

</table>
<%--ProcessCode--%>
<table style="width: 100%">
    <tr>
        <td>
            <asp:Label ID="lblprocesscode" runat="server" Visible="false"></asp:Label><asp:Label ID="lblOrdercode" runat="server" Visible="false"></asp:Label><asp:Label ID="lbl_RecCode" runat="server" Visible="false"></asp:Label></td>
    </tr>
</table>

<%--LineWise-Uc--%>
<uc1:ProdEntry_View ID="ProdEntry_View" runat="server" Visible="false" />
<%--grid Section--%>
<table style="width: 100%">
    <tr>
        <td>
            <telerik:RadGrid ID="gv_EditMain" Visible="false" runat="server" AutoGenerateColumns="false" Skin="Office2007" OnItemDataBound="gv_EditMain_ItemDataBound" OnNeedDataSource="gv_EditMain_NeedDataSource" Width="100%" Height="500px">
                <GroupingSettings CaseSensitive="false" />
                <MasterTableView AllowFilteringByColumn="true">
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </ExpandCollapseColumn>
                    <FooterStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Right" />
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Buyer Name" AllowFiltering="false">
                            <HeaderStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                            <ItemStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Buyer" runat="server" Text='<%#Eval("BuyerName") %>'></asp:Label>
                                <asp:Label ID="buyerid" runat="server" Text='<%#Eval("buyerid") %>' Visible="false"></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Style" AllowFiltering="true" DataField="STYLENO" UniqueName="STYLENO"
                            AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">


                            <HeaderStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                            <ItemStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Key Number" AllowFiltering="false">
                            <HeaderStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                            <ItemStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblkeyNo" runat="server" Text='<%#Eval("Key_Number") %>'></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Plan Qty" AllowFiltering="false">
                            <HeaderStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_PlanQTy" runat="server" Text='<%#Eval("PlanQTy") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lbl_TotalPlanQTy" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Order Qty" AllowFiltering="false">
                            <HeaderStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_OrderQTy" runat="server" Text='<%#Eval("OrderQTy") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lbl_TotalOrderQTy" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Pre Rec Qty" AllowFiltering="false">
                            <HeaderStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_RecQTy" runat="server" Text='<%#Eval("RecQTy") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lbl_TotalRecfQTy" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Current Rec Qty" AllowFiltering="false">
                            <HeaderStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_CQTy" runat="server" Text='<%#Eval("CQty") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lbl_TotalCfQTy" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Bal Qty" AllowFiltering="false">
                            <HeaderStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <ItemStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <FooterStyle BorderColor="Gray" BorderWidth="1" BorderStyle="Solid" HorizontalAlign="Right" />
                            <%--  <ItemTemplate>
                                    <asp:Label ID="lbl_BalQty" runat="server" Text='<%#Eval("BalQty") %>' Visible="false"></asp:Label>
                                    <asp:LinkButton ID="lnkbtn_BalQty" runat="server" Text='<%#Eval("BalQty") %>' OnClick="lnkbtn_BalQty_Click"></asp:LinkButton>
                                </ItemTemplate>--%>
                            <ItemTemplate>

                                <%if ( Session["LoginName"].ToString().ToUpper() == "SHYAM" 
                                        || Session["LoginName"].ToString().ToUpper() == "DEVELOPER"|| Session["LoginName"].ToString().ToUpper() == "HARAPRASAD"
                                        || Session["LoginName"].ToString().ToUpper() == "KUMAR ANIL"
                                        )
                                    {%>
                                        <a href="#" style="float: left;" onclick="ajaxwinprodrec=dhtmlwindow.open('ajaxbox<%#Eval("STYLENO") %>', 'iframe', '/production/CuttingReceived?Type=Size_entry&Styles=<%#Eval("StyleID") %>&Premises=<%#ddlPremises.SelectedItem.Text %>&Department=<%#((Label)this.Parent.FindControl("lbl_Dept")).Text %>&Date=<%#txtDate.Text %>&LineNO=0&Hour=0&Mode=ForSize&Check=1&dep_id=<%#Request.QueryString["dep_id"].ToString() %>&Process_code=<%#lblprocesscode.Text %>&pr_ordercode=<%#lblOrdercode.Text %>&pr_recieveall=<%#lbl_RecCode.Text %>&key_number=<%#Eval("Key_Number") %>&styleName=<%#Eval("STYLENO") %>&buyerid=<%#Eval("buyerid") %>',
                                                     '<%#((Label)this.Parent.FindControl("lbl_Dept")).Text %>', 'width=1350px,height=1000px,left=30px,top=30px,resize=0,scrolling=1'); return false">New</a>

                                <%}%>


                                <%if (Request.QueryString["Dep_id"].ToString() == "3")
                                    {%>

                                <a href="#" class="hrefbtnCss" style="max-width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                    onclick="ajaxwinprodrec=dhtmlwindow.open('ajaxbox<%#Eval("STYLENO") %>', 'iframe', '../../Entry/Received/CuttingEntry_SizeWise/DefaultPopup.aspx?Type=Size_entry&Styles=<%#Eval("StyleID") %>&Premises=<%#ddlPremises.SelectedItem.Text %>&Department=<%#((Label)this.Parent.FindControl("lbl_Dept")).Text %>&Date=<%#txtDate.Text %>&LineNO=0&Hour=0&Mode=ForSize&Check=1&dep_id=<%#Request.QueryString["dep_id"].ToString() %>&Process_code=<%#lblprocesscode.Text %>&pr_ordercode=<%#lblOrdercode.Text %>&pr_recieveall=<%#lbl_RecCode.Text %>&key_number=<%#Eval("Key_Number") %>&styleName=<%#Eval("STYLENO") %>&buyerid=<%#Eval("buyerid") %>',
                                                     '<%#((Label)this.Parent.FindControl("lbl_Dept")).Text %>', 'width=1350px,height=1000px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                    title="Production Receive">
                                    <u><%#Eval("BalQty") %></u> </a>
                                <% }
                                    else
                                    { %>
                                <a href="#" class="hrefbtnCss" style="max-width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                    onclick="ajaxwinprodrec=dhtmlwindow.open('ajaxbox<%#Eval("STYLENO") %>', 'iframe', '../../Entry/Received/ProductionEntry_SizeWise/DefaultPopup.aspx?Type=Size_entry&Styles=<%#Eval("StyleID") %>&Premises=<%#ddlPremises.SelectedItem.Text %>&Department=<%#((Label)this.Parent.FindControl("lbl_Dept")).Text %>&Date=<%#txtDate.Text %>&LineNO=0&Hour=0&Mode=ForSize&Check=1&dep_id=<%#Request.QueryString["dep_id"].ToString() %>&Process_code=<%#lblprocesscode.Text %>&pr_ordercode=<%#lblOrdercode.Text %>&pr_recieveall=<%#lbl_RecCode.Text %>&key_number=<%#Eval("Key_Number") %>&styleName=<%#Eval("STYLENO") %>&buyerid=<%#Eval("buyerid") %>',
                                                     '<%#((Label)this.Parent.FindControl("lbl_Dept")).Text %>', 'width=1350px,height=1000px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                    title="Production Receive">

                                    <u><%#Eval("BalQty") %></u> </a>
                                <% }  %>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lbl_TotalBalQty" runat="server"></asp:Label>
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>

                <FilterMenu Skin="Office2007" EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </FilterMenu>

                <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
            </telerik:RadGrid>

        </td>
    </tr>
</table>
