<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_PrintReport" Codebehind="PrintReport.aspx.cs" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>

<%--<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>--%>


<script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript">

        function Maximize() {
            window.innerWidth = 1000;
            window.innerHeight = 800;
            window.screenX = 10;
            window.screenY = 10;
            alwaysLowered = false;
            FunCheckSession();

        }

        function FunCheckSession() {

            var Ctrl = parent.document.getElementById('MasterLoginName');
            //if (Ctrl === null) {
            //    var Check = CheckSession();
            //    var number = Check.replace(/[^0-9]/g, '')
            //    return;

            //}

            var JQLoginName = parent.document.getElementById('MasterLoginName').value;
            var JUID = parent.document.getElementById('MasterUID').value;
            var JUserProfile = parent.document.getElementById('MasterUserProfile').value;
            var JmFlag = parent.document.getElementById('MastermFlag').value;
            var JPremisesR = parent.document.getElementById('MasterPremisesR').value;
            var JCookieConnection = parent.document.getElementById('MasterCookieConnection').value;
            var JCompanyName = parent.document.getElementById('MasterCompanyName').value;
            var JCompanyID = parent.document.getElementById('MasterCompanyID').value;
            var JCompanyUnit = parent.document.getElementById('MasterCompanyUnit').value;
            var JPrmisesID = parent.document.getElementById('MasterPrmisesID').value;
            var UserGroupPremises = parent.document.getElementById('MasterGroupPremises').value;

            return $.ajax(
          {
              type: "GET",
              url: "/MainMasterPageJS.aspx/CountSession",
              contentType: "application/json; charset=utf-8",
              data: {
                  UID: JSON.stringify(JUID), MS_LoginName: JSON.stringify(JQLoginName), UserProfile: JSON.stringify(JUserProfile), mFlag: JSON.stringify(JmFlag)
                  , PremisesR: JSON.stringify(JPremisesR), CookieConnection: JSON.stringify(JCookieConnection), CompanyName: JSON.stringify(JCompanyName)
                  , CompanyID: JSON.stringify(JCompanyID), CompanyUnit: JSON.stringify(JCompanyUnit), PrmisesID: JSON.stringify(JPrmisesID), UserGroupPremises: JSON.stringify(UserGroupPremises)
              },
              dataType: "json",
              async: false,
              success: function (response) {

                  if (response.d == 0) {
                      alert("Session Expired.Please Re-Login ...");
                      //   logOut();
                  }
              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          }).responseText;
        }


    </script>
    <style>
        .btnNew {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 75px;
            height: 25px;
            cursor: pointer;
            background: url(../../../images/btn1.png);
        }
    </style>
</head>
<body onload="Maximize();">
    <form id="form1" runat="server">

        <table id="tblOption" runat="server">
            <tr>
                <td>
                    <asp:CheckBoxList ID="chprint" runat="server" OnSelectedIndexChanged="chprint_SelectedIndexChanged" RepeatDirection="Horizontal">
                    </asp:CheckBoxList></td>
                <td>
                    <asp:RadioButton ID="RBPortrait" runat="server" Checked="True" CssClass="chkprinttype" Text="Portrait" GroupName="a" Width="100px" AutoPostBack="true" />
                </td>
                <td>
                    <asp:RadioButton ID="RBLandscape" runat="server" CssClass="chkprinttype" Text="Landscape" GroupName="a" Width="150px" AutoPostBack="true" />
                </td>
                <td>
                    <asp:Button runat="server" ID="BtnView" Text="Preview" CssClass="btnNew" OnClick="BtnView_Click" Style="border: 1px solid;" />
                </td>
            </tr>
        </table>
        <div id="DvReport" runat="server" visible="false" style="height: 113px;text-align: center;font-size: 25px;margin-top: 50px;" >
            <asp:Label ID="lb_Rt" runat="server" Text="AFTER PRINT SUPPLIER COPY, ACCOUNT COPY, STORE COPY  REQUISTION CAN'T BE EDIT " ForeColor="Red" ></asp:Label>
            <br/>
            <asp:Button runat="server" ID="BtnConfirm" Text="Continue for Print" Width="125px" CssClass="btnNew" OnClick="BtnConfirm_Click" Style="border: 1px solid;" />
        </div>
        <iframe id="iframe" runat="server" style="height: 600px; min-width: 800px; max-width: 1200px; width: 100%;"  visible="false" />



    </form>
</body>
</html>
