<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Permission_User_Right_Dashboard" Codebehind="User_Right_Dashboard.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="css/main.css" rel="stylesheet" type="text/css" />



    <style type="text/css">
        .loading {
            background-color: #eeeefd;
            /*height: 100%;*/
            width: 100%;
            text-align: left;
        }

        .txtAlign {
            text-align: right;
        }

        .FormPadding {
            padding: 5px 5px;
        }

        .loading img {
            margin-top: 120px;
            height: 33px;
        }

        .ME {
            -moz-box-shadow: inset 0px 1px 0px 0px #a4e271;
            -webkit-box-shadow: inset 0px 1px 0px 0px #a4e271;
            box-shadow: inset 0px 1px 0px 0px #a4e271;
            background: -webkit-gradient(linear, left top, left bottom, color-stop(0.05, #89c403), color-stop(1, #577511));
            background: -moz-linear-gradient(top, #89c403 5%, #577511 100%);
            background: -webkit-linear-gradient(top, #89c403 5%, #577511 100%);
            background: -o-linear-gradient(top, #89c403 5%, #577511 100%);
            background: -ms-linear-gradient(top, #89c403 5%, #577511 100%);
            background: linear-gradient(to bottom, #89c403 5%, #577511 100%);
            filter: progid:DXImageTransform.Microsoft.gradient(startColorstr= '#89c403', endColorstr= '#577511',GradientType=0);
            background-color: #89c403;
            -moz-border-radius: 6px;
            -webkit-border-radius: 6px;
            border-radius: 6px;
            border: 1px solid #74b807;
            display: inline-block;
            cursor: pointer;
            color: #ffffff;
            font-family: arial;
            font-size: 15px;
            font-weight: bold;
            padding: 6px 24px;
            text-decoration: none;
            text-shadow: 0px 1px 0px #528009;
        }

            .ME:hover {
                background: -webkit-gradient(linear, left top, left bottom, color-stop(0.05, #577511), color-stop(1, #89c403));
                background: -moz-linear-gradient(top, #577511 5%, #89c403 100%);
                background: -webkit-linear-gradient(top, #577511 5%, #89c403 100%);
                background: -o-linear-gradient(top, #577511 5%, #89c403 100%);
                background: -ms-linear-gradient(top, #577511 5%, #89c403 100%);
                background: linear-gradient(to bottom, #577511 5%, #89c403 100%);
                filter: progid:DXImageTransform.Microsoft.gradient(startColorstr= '#577511', endColorstr= '#89c403',GradientType=0);
                background-color: #577511;
            }

            .ME:active {
                position: relative;
                top: 1px;
            }

        .style2 {
            height: 22px;
            font-weight: bold;
            font-size: medium;
        }

        .style3 {
        }

        .style5 {
            width: 147px;
            text-align: left;
        }

        .style6 {
            width: 612px;
        }

        .modalBackground {
            background-color: dimgrey;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        .style7 {
            width: 6px;
        }
    </style>


  
    <script type="text/javascript">
        function ChksetPremisescheck() {
            var ChksetPremises = document.getElementById('<%=ChksetPremises.ClientID%>');
              ChksetPremises.checked = true
          }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <table width="100%" cellpadding="2" cellspacing="1" bgcolor="#d6d6d8" border="0" class="table-txts">
            <tr>
                <td bgcolor="white" colspan="2">
                    <h2>Issue Permissions to User
                    </h2>

                </td>
                <td bgcolor="white">
                    <asp:Button ID="BtnFirst_Submit" runat="server" Text="Submit"
                        OnClick="BTN_Submit_Click" />
                </td>

            </tr>
            <tr>
                <td width="100%" bgcolor="white" colspan="3">
                    <table width="100%" cellpadding="2" cellspacing="1" bgcolor="#d6d6d8" border="0" class="table-txts">
                        <tr>
                            <td bgcolor="white" align="right">Select User: </td>
                            <td bgcolor="white">
                                <asp:DropDownList CssClass="list-box" ID="ddl_users" runat="server" AutoPostBack="True"
                                    OnSelectedIndexChanged="ddl_users_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:TextBox ID="txtPayCode" runat="server" AutoPostBack="True" OnTextChanged="txtPayCode_TextChanged" Width="50px" />
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Default Login Page
                                <asp:DropDownList CssClass="list-box" ID="ddlLoginPage" runat="server" style="width:330px">
                                </asp:DropDownList>
                                IP Address:
                                <%--<asp:TextBox ID="TxtIPAddress" runat="server"></asp:TextBox>--%>
                                <asp:DropDownList CssClass="list-box" ID="ddl_RightsType" runat="server" AutoPostBack="True"
                                    OnSelectedIndexChanged="ddl_RightsType_SelectedIndexChanged">
                                    <asp:ListItem Text="GIMS" Value="GIMS" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="GIMS_Pending" Value="GIMS_Pending"  ></asp:ListItem>
                                    <asp:ListItem Text="Finance" Value="Finance"></asp:ListItem>
                                </asp:DropDownList>

                            </td>
                            <td bgcolor="white">
                                Parent Page :
                                <asp:DropDownList ID="DDLParentsMenu" runat="server" CssClass="list-box" style="width:120px"  AutoPostBack="true" OnSelectedIndexChanged="DDLParentsMenu_SelectedIndexChanged">
                                </asp:DropDownList>
                            </td>

                            <td bgcolor="white" class="heading-text">
                                <asp:CheckBox ID="ChksetPremises" runat="server" Text="Set Premises" />
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td colspan="2">

                                <!-- content start -->
                                <%--Transparency="80"--%>
                                <asp:Panel ID="LoadPannel" runat="server" ScrollBars="Vertical" Height="20px">

                                    <telerik:RadAjaxLoadingPanel ID="AjaxLoadingPanel" runat="server"
                                        HorizontalAlign="Center" ScrollBars="Auto" ZIndex="900" Height="480px" Width="200px" Style="border-radius: 10px;">
                                        <div class="loading">
                                            <table width="100%">
                                                <tr>
                                                    <td>
                                                        <asp:CheckBoxList ID="ChkListPremises" runat="server"></asp:CheckBoxList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Button ID="CmdCancel" runat="server" Text="Close" />
                                                    </td>
                                                </tr>
                                            </table>

                                            <%--  <asp:Image ID="ImageLoading" runat="server" ImageUrl="images/loading.gif" />--%>
                                        </div>
                                    </telerik:RadAjaxLoadingPanel>
                                </asp:Panel>
                                <asp:HiddenField runat="server" ID="hdn12345" />
                                <asp:ModalPopupExtender ID="ModalPopup1" runat="server" PopupControlID="AjaxLoadingPanel" TargetControlID="ChksetPremises" CancelControlID="CmdCancel" BackgroundCssClass="modalBackground" OnCancelScript="ChksetPremisescheck();"></asp:ModalPopupExtender>

                            </td>
                        </tr>
                    </table>

                    <asp:GridView ID="GVForms" runat="server" AutoGenerateColumns="False"
                        Width="100%" OnRowDataBound="GVForms_RowDataBound" OnRowCommand="GVForms_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="Form" HeaderText="Form" ItemStyle-CssClass="FormPadding" HeaderStyle-CssClass="FormPadding" />

                            <asp:TemplateField HeaderText="View">
                                <ItemTemplate>
                                    <asp:CheckBox ID="ChkView" runat="server" />
                                    <asp:HiddenField ID="HFID" runat="server" Value='<%# Eval("FID") %>' />
                                    <asp:HiddenField ID="HUrl" runat="server" Value='<%# Eval("URL") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Sub-Permission">
                                <ItemTemplate>
                                    <asp:ImageButton ID="LnkUserright" runat="server" ImageUrl="~/images/NextImg.jpg" Height="25px" Width="25px" CommandName="URight" CommandArgument='<%# Eval("FID") %>' ToolTip="Click here to sub permission" />
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Accessory/Fabric">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlAccessory" runat="server" Visible="false">
                                        <asp:ListItem>Accessory</asp:ListItem>
                                        <asp:ListItem>Fabric</asp:ListItem>
                                        <asp:ListItem>Both</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:HiddenField ID="PAcc" runat="server" Value='<%# Eval("Accessory") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Local/imported">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlLocal" runat="server" Visible="false">
                                        <asp:ListItem>Local</asp:ListItem>
                                        <asp:ListItem>Imported</asp:ListItem>
                                        <asp:ListItem>Both</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:HiddenField ID="PLocal" runat="server" Value='<%# Eval("LocalImp") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%--     <asp:TemplateField HeaderText="Buyer Filter">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlFilter" runat="server" Visible="false">
                                        <asp:ListItem>Filter</asp:ListItem>
                                        <asp:ListItem>All</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:HiddenField ID="PFilter" runat="server" Value='<%# Eval("BuyerwiseFillter") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                        </Columns>
                        <HeaderStyle BackColor="#CFE1F7" />
                    </asp:GridView>

                </td>
            </tr>
            <tr>
                <td width="100%" bgcolor="white" style="text-align: center" colspan="3">

                    <asp:Button ID="BTN_Submit" runat="server" Text="Submit"
                        OnClick="BTN_Submit_Click" />
                </td>
            </tr>
        </table>
    </div>



</asp:Content>
