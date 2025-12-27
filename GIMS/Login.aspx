<%@ Page Language="C#" AutoEventWireup="True" CodeBehind="Login.aspx.cs" Inherits="GIMS.LoginDefault" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta http-equiv='cache-control' content='no-cache'>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Richa Group</title>
    <link href="css/main.css" rel="stylesheet" type="text/css" />

    <script language="javascript" type="text/javascript">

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
    <style type="text/css">
        .auto-style1 {
            color: #FFFFFF;
            line-height: 18px;
            font-style: normal;
            font-variant: normal;
            font-weight: normal;
            font-size: 12px;
            font-family: Arial, Helvetica, sans-serif;
            height: 27px;
        }

        .auto-style2 {
            height: 27px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">



        <div id="wrapper">
            <table width="454" border="0" align="center" cellpadding="0" cellspacing="0">
                <tr>
                    <td height="60" align="center" valign="top">
                        <img src="images/richa-group-logo.png" width="241" height="43" />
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
                                            <td align="right" class="wht-text">Premises :</td>
                                            <td>
                                                <asp:DropDownList ID="DDL_Premisis" runat="server" CssClass="list-box" Width="210px" AutoPostBack="true" OnSelectedIndexChanged="DDL_Premisis_SelectedIndexChanged">
                                                </asp:DropDownList>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" class="auto-style1">Company :</td>
                                            <td class="auto-style2">
                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="DDL_Company" runat="server" CssClass="list-box" Width="210px" Enabled="false">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DDL_Company" />
                                                    </Triggers>
                                                </asp:UpdatePanel>

                                            </td>
                                        </tr>
                                        <%--  <tr>
              <td height="10" colspan="2" align="center" valign="bottom">&nbsp;</td>
            </tr>--%>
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
