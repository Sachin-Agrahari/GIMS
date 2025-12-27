<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_New_View_Order_CommonUserControl" EnableViewState="true" Codebehind="CommonUserControl.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../../css/main.css" rel="stylesheet" />
<link href="../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
<script src="../../../windowfiles/dhtmlwindow.js"></script>

<style type="text/css">
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 100px;
    }

    .auto-style1 {
        width: 66px;
    }

    .auto-style2 {
        width: 1256px;
    }


    /*.Grid-Image {
            background-image: url('../images/Graph_BCN.png');
            background-repeat: repeat;
        }*/
</style>
<style type="text/css">
    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }
</style>
<style type="text/css">
    @media screen {
        .myButtons {
            visibility: visible;
        }
    }

    @media print {
        .myButtons {
            visibility: hidden;
        }
    }
</style>
<div id="div_table">
    <%--Header Section--%>
    <table style="width: 100%">
        <tr>
            <td align="left">
                <table>
                    <tr>
                        <td class="tdcommon">Premises :</td>
                        <td style="width: 80px">
                            <telerik:RadComboBox ID="ddlPremises" runat="server" OnSelectedIndexChanged="ddlPremises_SelectedIndexChanged" AutoPostBack="true" Width="80px" Skin="Default2006" Enabled="false"></telerik:RadComboBox>
                        </td>
                        <td></td>
                        <td class="tdcommon">Date :</td>
                        <td style="width: 80px">
                            <asp:TextBox ID="txtDate" runat="server" CssClass="input" OnTextChanged="txtDate_TextChanged" AutoPostBack="true" Width="80px"></asp:TextBox>
                            <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                        </td>
                        <td style="width: 70px">
                            <asp:Button ID="BtnView" runat="server" OnClick="BtnView_Click" Text="Detail" Width="70px" /></td>
                        <td></td>
                        <td style="width: 70px">
                            <asp:Button ID="btnopen" runat="server" Text="Edit" OnClick="btnopen_Click" Width="70px" /></td>
                        <td>
                            <asp:Panel ID="pnlView" runat="server" Visible="false">

                                <table id="td_open" runat="server" border="1" style="border-color: gray; border-collapse: collapse; border-style: solid;">
                                    <tr>
                                        <td class="tdcommon">Style :</td>
                                        <td style="width: 200px">
                                            <asp:DropDownList ID="ddl_style" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_style_SelectedIndexChanged" Width="180px" CssClass="B_DropDown"></asp:DropDownList></td>
                                        <td class="tdcommon">Jobber :</td>
                                        <td style="width: 200px">
                                            <asp:DropDownList ID="ddl_Jobber" AllowCustomText="true" CssClass="B_DropDown" Width="180px" OnSelectedIndexChanged="ddl_Jobber_SelectedIndexChanged" runat="server" AutoPostBack="true"></asp:DropDownList></td>
                                        <td class="tdcommon">Challan Number :</td>
                                        <td style="width: 150px">
                                            <asp:DropDownList Width="140px" ID="ddl_ChallanNo" AllowCustomText="true" CssClass="B_DropDown" OnSelectedIndexChanged="ddl_ChallanNo_SelectedIndexChanged" runat="server" AutoPostBack="true"></asp:DropDownList>
                                            <asp:Label ID="lblholidays" runat="server" Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                        <td style="width: 25px">
                            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/printerImage.jpg"
                                Height="25px" Width="25px" OnClientClick="return PrintPanel();" CssClass="myButtons" />


                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <%--Grid Section--%>
    <table style="width: 100%">
        <tr>
            <td>
                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                    Height="25px" Width="25px" OnClientClick="javascript:printDiv('div_table');" CssClass="myButtons" Visible="false" />
                <asp:Label ID="lblsizeType" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <telerik:RadGrid ID="gv_ProdHourEntry" runat="server" OnPreRender="gv_ProdHourEntry_PreRender" Skin="Office2007" AutoGenerateColumns="false" Width="100%" Height="500px" ClientSettings-Scrolling-AllowScroll="true"
                    OnItemDataBound="gv_ProdHourEntry_ItemDataBound" OnNeedDataSource="gv_ProdHourEntry_NeedDataSource">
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
                                    <asp:Label ID="lblBuyerId" runat="server" Text='<%#Eval("BuyerId") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Style" AllowFiltering="true" DataField="StyleNo" UniqueName="StyleNo"
                                AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                <HeaderStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label>
                                    <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleName") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Color" Visible="false" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Color" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lbl_ColorID" runat="server" Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Print" AllowFiltering="false" Visible="false">
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Print" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lbl_PrintID" runat="server" Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Key Number" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lblKeyNo" runat="server" Text='<%#Eval("KeyNo") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="BO Order Qty With Extra %" AllowFiltering="false" UniqueName="BOQty">
                                <HeaderStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderQTy" runat="server" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalOrderQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Cutting Order Qty" AllowFiltering="false" UniqueName="Production_Qty">
                                <HeaderStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_RecQTy" runat="server" Text='<%#Eval("RecQty") %>'></asp:Label>
                                    <asp:Label ID="lblsizeType" runat="server" Text='<%#Eval("size_type") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalRecfQTy" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Current Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_currentQty" runat="server" Text='<%#Eval("BalQty") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbl_TotalBalQty" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Bal Qty" AllowFiltering="false">
                                <HeaderStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />
                                <ItemStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1" BorderColor="Gray" />

                                <%--<ItemTemplate>
                                    <asp:Label ID="lbl_BalQty" runat="server" Text='<%#Eval("BalQty") %>' Visible="false"></asp:Label>
                                    <asp:LinkButton ID="lnkbtn_BalQty" runat="server" Text='<%#Eval("BalQty") %>' OnClick="lnkbtn_BalQty_Click"></asp:LinkButton>
                                </ItemTemplate>--%>
                                <ItemTemplate>

                                    <% if (Request.QueryString["dep_id"].ToString() != "27")
                                       { %>
                                    <a href="#" class="hrefbtnCss" style="text-decoration: none;" onfocus="return CheckInput();"
                                        onclick="ajaxwinprodOrd=dhtmlwindow.open('ajaxbox<%#Eval("StyleNo") %>', 'iframe', '../../Entry/Order/Production_Order_Style_Wise_Entry/DefaultPopup.aspx?edit=add&StyleID=<%#Eval("StyleName") %>&Date=<%#txtDate.Text %>&dep_id=<%# Request.QueryString["dep_id"].ToString() %>&Dept=<%# Request.QueryString["dep_id"].ToString() %>&KeyNo=<%#Eval("keyNo") %>&StyleName=<%#Eval("StyleNo") %>&PrintId=0&PrintName=0&Buyer=<%#Eval("BuyerId") %>&Premises=<%#ddlPremises.SelectedItem.Text %>&SizeType=<%#Eval("size_type")%>&colour=0&ColorId=0&ProcessName=<%# ViewState["Dep_Name"].ToString() %>',
                                                     '<%#((Label)this.Parent.FindControl("lbl_Dept")).Text %>', 'width=1350px,height=800px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                        title="Production Order">
                                        <u><%#Eval("BalQty") %></u> </a>

                                    <% }
                                       else
                                       {%>

                                    <a href="#" class="hrefbtnCss" style="text-decoration: none;" onfocus="return CheckInput();"
                                        onclick="ajaxwinprodOrd=dhtmlwindow.open('ajaxbox<%#Eval("StyleNo") %>', 'iframe', '../../Entry/Order/Production_Order_Style_Wise_Entry/ProductionOrderNew.aspx?edit=add&StyleID=<%#Eval("StyleName") %>&Date=<%#txtDate.Text %>&dep_id=<%# Request.QueryString["dep_id"].ToString() %>&Dept=<%# Request.QueryString["dep_id"].ToString() %>&KeyNo=<%#Eval("keyNo") %>&StyleName=<%#Eval("StyleNo") %>&PrintId=0&PrintName=0&Buyer=<%#Eval("BuyerId") %>&Premises=<%#ddlPremises.SelectedItem.Text %>&SizeType=<%#Eval("size_type")%>&colour=0&ColorId=0&ProcessName=<%# ViewState["Dep_Name"].ToString() %>',
                                                     '<%#((Label)this.Parent.FindControl("lbl_Dept")).Text %>', 'width=1350px,height=800px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                        title="Production Order">
                                        <u><%#Eval("BalQty") %></u> </a>

                                    <% }  %>

                                    <%--<a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onclick="ajaxwinprodOrd=dhtmlwindow.open('ajaxbox<%#Eval("StyleNo") %>', 'iframe', '../../Entry/Order/Production_Order_Style_Wise_Entry/DefaultPopup.aspx?edit=add&StyleID=<%#Eval("StyleName") %>&Date=<%# ((TextBox)this.Parent.FindControl("txtDate")).Text %>&dep_id=<%# Request.QueryString["dep_id"].ToString() %>&Dept=<%# Request.QueryString["dep_id"].ToString() %>&KeyNo=<%#Eval("keyNo") %>&StyleName=<%#Eval("StyleNo") %>&PrintId=0&PrintName=0&Buyer=<%#Eval("BuyerId") %>&Premises=<%# ((RadComboBox)this.Parent.FindControl("ddlPremises")).SelectedItem.Text %>&SizeType=<%#Eval("size_type")%>&colour=0&ColorId=0&ProcessName=<%# ViewState["Dep_Name"].ToString() %>',
                                                     'Production Order', 'width=1350px,height=800px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                            title="Production Order">
                                            <u><%#Eval("BalQty") %></u> </a>--%>
                                    <%-- <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onclick="ajaxwinprodOrd=dhtmlwindow.open('ajaxbox<%#Eval("StyleNo") %>', 'iframe', '.../../Entry/Order/Production_Order_Style_Wise_Entry/DefaultPopup.aspx?edit=add&StyleID=<%#Eval("StyleName") %>&Date=<%# ((TextBox)this.Parent.FindControl("txtDate")).Text %>&dep_id=<%#((DropDownList)this.Parent.FindControl("ddl_Job")).SelectedValue %>&Dept=<%#((DropDownList)this.Parent.FindControl("ddl_Job")).SelectedValue %>&KeyNo=<%#Eval("keyNo") %>&StyleName=<%#Eval("StyleNo") %>&PrintId=0&PrintName=0&Buyer=<%#Eval("BuyerId") %>&Premises=<%# ((RadComboBox)this.Parent.FindControl("ddlPremises")).SelectedItem.Text %>&SizeType=<%#Eval("size_type")%>&colour=0&ColorId=0&ProcessName=<%# ViewState["Dep_Name"].ToString() %>',
                                                     'Production Order', 'width=1350px,height=800px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                            title="Production Order">
                                            <u><%#Eval("BalQty") %></u> </a>--%>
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

</div>
