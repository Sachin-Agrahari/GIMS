<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_ReportGetData" CodeBehind="ReportGetData.aspx.cs" %>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>


<!DOCTYPE html>
<a href="ReportGetData.aspx">ReportGetData.aspx</a>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

        <script type="text/javascript">
            //$(document).ready(function () {
            //    FunCheckSession();
            //});
            //function FunCheckSession() {

            //    var Ctrl = parent.document.getElementById('MasterLoginName');
            //    if (Ctrl === null) {
            //        var Check = CheckSession();
            //        var number = Check.replace(/[^0-9]/g, '')
            //        return;

            //    }

            //    var JQLoginName = parent.document.getElementById('MasterLoginName').value;
            //    var JUID = parent.document.getElementById('MasterUID').value;
            //    var JUserProfile = parent.document.getElementById('MasterUserProfile').value;
            //    var JmFlag = parent.document.getElementById('MastermFlag').value;
            //    var JPremisesR = parent.document.getElementById('MasterPremisesR').value;
            //    var JCookieConnection = parent.document.getElementById('MasterCookieConnection').value;
            //    var JCompanyName = parent.document.getElementById('MasterCompanyName').value;
            //    var JCompanyID = parent.document.getElementById('MasterCompanyID').value;
            //    var JCompanyUnit = parent.document.getElementById('MasterCompanyUnit').value;
            //    var JPrmisesID = parent.document.getElementById('MasterPrmisesID').value;
            //    var UserGroupPremises = parent.document.getElementById('MasterGroupPremises').value;

            //    return $.ajax(
            //  {
            //      type: "GET",
            //      url: "/MainMasterPageJS.aspx/CountSession",
            //      contentType: "application/json; charset=utf-8",
            //      data: {
            //          UID: JSON.stringify(JUID), MS_LoginName: JSON.stringify(JQLoginName), UserProfile: JSON.stringify(JUserProfile), mFlag: JSON.stringify(JmFlag)
            //          , PremisesR: JSON.stringify(JPremisesR), CookieConnection: JSON.stringify(JCookieConnection), CompanyName: JSON.stringify(JCompanyName)
            //          , CompanyID: JSON.stringify(JCompanyID), CompanyUnit: JSON.stringify(JCompanyUnit), PrmisesID: JSON.stringify(JPrmisesID), UserGroupPremises: JSON.stringify(UserGroupPremises)
            //      },
            //      dataType: "json",
            //      async: false,
            //      success: function (response) {

            //          if (response.d == 0) {
            //              alert("Session Expired.Please Re-Login ...");
            //              //   logOut();
            //          }
            //      },
            //      failure: function (errMsg) {
            //          $('#errorMessage').text(errMsg);
            //      }
            //  }).responseText;
            //}

    </script>


</head>
<body>
    <form id="form1" runat="server">
        <asp:Label ID="lblName" runat="server" />
        <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="True" Visible="false"
            ReportSourceID="CrystalReportSource1" ToolPanelView="None" HasToggleGroupTreeButton="False" />
        <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
            <Report FileName="IssueChallanAcc_L.rpt">                
            </Report>
        </CR:CrystalReportSource>
        
  

    </form>
</body>
</html>
