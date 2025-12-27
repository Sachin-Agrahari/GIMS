<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Redirect_Default" Codebehind="Default.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    

     <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Richa Group</title>
    <link href="../../css/main.css" rel="stylesheet" />

    <script language="javascript">

        function setCompanyPermisses() {
            alert('User Not Exist');
            document.getElementById('<%=TXT_Uname.ClientID %>').value = '';
        }

        function disable() {
            //var button = document.getElementById('<%= BTN_Login.ClientID %>');
            //button.hidden= true;
            // document.getElementById("BTN_Login").src = "images/Login2.jpeg";
            document.getElementById("BTN_Login").hidden = true;
            //document.getElementById("BTN_Login").style.background = "url('../images/Loginfinal.jpg') repeat-x center";
            //document.getElementById("BTN_Login").style.height=37;
            //document.getElementById("BTN_Login").style.width=103;
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="wrapper">
            <table width="454" border="0" align="center" cellpadding="0" cellspacing="0">
                <tr>
                    <td height="60" align="center" valign="top">
                        <img src="../../images/richa-group-logo.png" width="241" height="43" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:ScriptManager ID="SM1" runat="server"></asp:ScriptManager>
                        <table width="453" border="0" align="center" cellpadding="0" cellspacing="0" class="login-bg">
                            <tr>
                                <td height="238" valign="top">
                                    <table width="400" border="0" align="center" cellpadding="4" cellspacing="1">
                                        <tr>
                                            <td width="130" height="45">&nbsp;</td>
                                            <td width="251">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td align="right" class="wht-text">User Name :</td>
                                            <td align="left">
                                                <asp:TextBox ID="TXT_Uname" runat="server" CssClass="input-box-new"
                                                    Width="202px" OnTextChanged="TXT_Uname_TextChanged" AutoPostBack="True"></asp:TextBox>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" class="wht-text">Password :</td>
                                            <td>
                                                <asp:TextBox ID="TXT_Password" runat="server" CssClass="input-box-new" Width="202px" TextMode="Password"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" class="wht-text">Company :</td>
                                            <td>
                                                <asp:DropDownList ID="DDL_Company" runat="server" CssClass="list-box" AutoPostBack="true"
                                                    Width="210px" OnSelectedIndexChanged="DDL_Company_SelectedIndexChanged" OnTextChanged="DDL_Company_TextChanged">
                                                </asp:DropDownList>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" class="wht-text">Premises :</td>
                                            <td>
                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DDL_Company" />
                                                    </Triggers>
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="DDL_Premisis" runat="server" CssClass="list-box" Width="210px">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="10" colspan="2" align="center" valign="bottom"></td>
                                        </tr>
                                        <tr>
                                            <td height="40" colspan="2" align="center">
                                                <%--  <asp:ImageButton ID="BTN_Login" runat="server"  CssClass="main-sub-btn" onclick="BTN_Login_Click"  />--%>
                                                <asp:Button ID="BTN_Login" runat="server" CssClass="main-sub-btn"
                                                    OnClick="BTN_Login_Click" OnClientClick="disable();" OnCommand="BTN_Login_Command" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" valign="top" class="grey-text">
                                © Richa Group. All rights 
              reserved.
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>

    </form>
</body>
</html>
