<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_IEManPower_IE_Men_Rpt" Codebehind="IE_Men_Rpt.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>

<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table>
                <tr>
                    <td>

                        <%--    <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="True"
                            ReportSourceID="CrystalReportSource1" ToolPanelView="None" />
                        <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
                            <Report FileName="RptManPower_Sewing.rpt">
                            </Report>
                        </CR:CrystalReportSource>--%>

                        <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server"
                            Height="1039px" Width="901px" AutoDataBind="true" ToolPanelView="None" />

                        <CR:CrystalReportSource ID="CrystalReportSource2" runat="server">
                        </CR:CrystalReportSource>
                        <asp:label id="lblMsg" runat="server" ForeColor="Red" Font-Bold="true" ></asp:label>
                    </td>
                </tr>
            </table>


        </div>
    </form>
</body>
</html>
