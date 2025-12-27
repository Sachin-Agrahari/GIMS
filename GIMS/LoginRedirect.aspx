<%@ Page Language="C#" AutoEventWireup="True" CodeBehind="LoginRedirect.aspx.cs" Inherits="LoginRedirectDefault" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>Richa Group</title>
<link href="css/main.css" rel="stylesheet" type="text/css" />

<script language="javascript" type="text/javascript">

    function setCompanyPermisses() {
        alert('User Not Exist');
        document.getElementById('<%=TXT_Uname.ClientID %>').value = '';
    }

</script>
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
      <asp:ScriptManager ID="SM1" runat ="server"></asp:ScriptManager>
      <table width="453" border="0" align="center" cellpadding="0" cellspacing="0" class="login-bg">
        <tr>
          <td height="238" valign="top"><table width="400" border="0" align="center" cellpadding="4" cellspacing="1">
            <tr>
              <td width="130" height="45">&nbsp;</td>
              <td width="251">&nbsp;</td>
            </tr>
            <tr>
              <td align="right" class="wht-text">User Name :</td>
              <td align="left">
                  <asp:TextBox ID="TXT_Uname" runat="server" CssClass="input-box-new" 
                      Width ="202px" ontextchanged="TXT_Uname_TextChanged" AutoPostBack="True" ></asp:TextBox>
              
            </td>
            </tr>
            <tr>
              <td align="right" class="wht-text">Password :</td>
              <td>
               <asp:TextBox ID="TXT_Password" runat="server" CssClass="input-box-new" Width ="202px" TextMode="Password"></asp:TextBox>
             </td>
            </tr>
            <tr>
              <td align="right" class="wht-text">Company :</td>
              <td>
                  <asp:DropDownList ID="DDL_Company" runat="server" CssClass="list-box" AutoPostBack ="true" 
                      Width ="210px" onselectedindexchanged="DDL_Company_SelectedIndexChanged">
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
                     <asp:DropDownList ID="DDL_Premisis" runat="server" CssClass="list-box" Width ="210px">
                  </asp:DropDownList>
                  </ContentTemplate></asp:UpdatePanel>
                  
                  </td>
            </tr>
            <tr>
              <td height="10" colspan="2" align="center" valign="bottom"></td>
            </tr>
            <tr>
              <td height="40" colspan="2" align="center">
                  <asp:Button ID="BTN_Login" runat="server" CssClass="main-sub-btn" 
                      onclick="BTN_Login_Click" />
            </td>
            </tr>
          </table></td>
        </tr>
        <tr>
          <td align="center" valign="top" class="grey-text">© Richa Group. All rights 
              reserved. </tr>
      </table></td>
    </tr>
  </table>
  </div>
    </form>
</body>
</html>
