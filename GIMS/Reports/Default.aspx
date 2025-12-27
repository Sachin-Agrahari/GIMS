<%@ Page Language="C#" AutoEventWireup="true" Inherits="Reports_Default" CodeFile="Default.aspx.cs" %>

<%--<%@ Register TagPrefix="CR" Namespace="CrystalDecisions.Web" Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>


<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title>Untitled Page</title>
    <script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <a href="Default.aspx">Default.aspx</a>
    <script src="../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <style type="text/css">
        @media print {
            @page {
                size: portrait;
            }
        }


        .chkChoice input {
            margin-left: -10px;
            font-size: 13px;
            font-family: Calibri;
            width: 50px;
        }

        .Button {
            font-size: 12px;
            font-family: Calibri;
        }

        .chkprinttype {
            font-family: Calibri;
            font-size: 13px;
            font-weight: bold;
            width: 300px;
        }
    </style>
    <script type="text/javascript">

        var URL = "Default.aspx";
        $(document).ready(function () {
            $("#chprint_7").change(function () {
                var Party = $('#chprint_7').prop('checked') == true;
                if (Party == true) {
                    $("#DvWarning").dialog({
                        width: 300,
                        height: 100,
                        resizable: false,
                        modal: true,
                        autoOpen: true,
                        position: [200, 300],
                        //position: ['center', 'center'],
                        title: "Warning",

                    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");
                }
            });

            $("#IconImg_CrystalReportViewer1_toptoolbar_print").click(function () {
                var Party = $('#chprint_7').prop('checked') == true;
                if (Party == true) {
                    SavePrintTimeUpdate();
                }
            });
        });


        function Print() {
            var dvReport = document.getElementById("dvReport");
            var frame1 = dvReport.getElementsByTagName("iframe")[0];
            if (navigator.appName.indexOf("Internet Explorer") != -1 || navigator.appVersion.indexOf("Trident") != -1) {
                frame1.name = frame1.id;
                window.frames[frame1.id].focus();
                window.frames[frame1.id].print();
            } else {
                var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
                frameDoc.print();
            }
        }





        function OnLoadCallEditMethod(ChallanNo) {
            $("#HCHallanNo").val(ChallanNo);
        }

        function SavePrintTimeUpdate() {
            var ChallanNo = $("#HCHallanNo").val();
            $.ajax(
        {

            type: "GET",
            url: URL + "/UpdateOnPrint",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: { ChallanNo: JSON.stringify(ChallanNo) },
            dataType: "json",
            success: function (response) {
                //  alert('Challan Delete successfully');
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="DvWarning" style="display: none">
            Party copy cant't be print at next time !
        </div>
        <div>
            <input type="hidden" id="HCHallanNo" />

            <asp:Panel ID="pnlPrint" runat="server" Width="900px">
                <asp:Panel ID="pnlinner" runat="server" ScrollBars="Auto">
                    <table style="width: 900px">
                        <tr>
                            <td>
                                <asp:CheckBoxList ID="chprint" runat="server" RepeatDirection="Horizontal" RepeatColumns="6" CssClass="chkChoice" AutoPostBack="false"></asp:CheckBoxList>

                            </td>
                        </tr>
                    </table>
                </asp:Panel>

                <table style="width: 900px">
                    <tr>
                        <td align="right">
                            <table>
                                <tr>
                                    <td style="margin-right: 40px">&nbsp;
                                        <asp:Label ID="lblQ" runat="server" />
                                    </td>
                                    <td>
                                        <%--  <asp:Button ID="btnPrint" runat="server" CssClass="Button"  Text="Print" OnClick="btnPrint_Click" Visible="false" />--%>

                                        <asp:RadioButton ID="RBPortrait" runat="server" Checked="True" CssClass="chkprinttype" Text="Portrait" GroupName="a" Width="100px" />

                                    </td>
                                    <td>
                                        <%-- <asp:Button ID="btnCUI" runat="server" CssClass="Button" Text="Print as CUI" OnClick="btnCUI_Click" Visible="false" />--%>
                                        <asp:RadioButton ID="RBLandscape" runat="server" CssClass="chkprinttype" Text="Landscape Printing" GroupName="a" Width="150px" />
                                    </td>
                                    <td><%--<asp:Button ID="btnclose" runat="server" CssClass="Button" Text="Close" OnClick="btnclose_Click" Visible="false" />--%>
                                        <asp:Button ID="btnView" runat="server" CssClass="Button" OnClick="btnView_Click" Text="View Or Print" />
                                        <%--<asp:Button ID="Button1" runat="server" CssClass="Button" OnClick="btnView_Click" OnClientClick="target = '_blank';"  Text="View Or Print" />--%>
                                        <%--  <asp:Button ID="btnPrint" runat="server" CssClass="Button" OnClick="btnPrint_Click" Text=" Print"  />--%>
                                        <%--  <input id="btnPrint" type="button" value="Print" onclick="Print()" /> --%>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <div style="width: 100%; text-align: center;">
                <asp:Label ID="lblValidation" runat="server" Text="" Font-Size="Large" ForeColor="Maroon" Style="text-align: left" />
            </div>
            <div id="dvReport">
                <%-- <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server"
                Height="1039px" Width="901px" ToolPanelView="None" EnableDatabaseLogonPrompt="False" 
                EnableParameterPrompt="False" HasCrystalLogo="False" HasDrilldownTabs="False" HasToggleGroupTreeButton="False" 
                HasPrintButton ="True" 
                OnUnload="CrystalReportViewer1_Unload" />--%>

                <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server"
                    Height="1039px" Width="1000px" ToolPanelView="None" PageZoomFactor="120" EnableDatabaseLogonPrompt="False" PrintMode="ActiveX"
                    EnableParameterPrompt="False" HasCrystalLogo="False" HasDrilldownTabs="False" HasToggleGroupTreeButton="False"
                    OnUnload="CrystalReportViewer1_Unload" ReportSourceID="CrystalReportSource1" />

            </div>
            <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
                <Report FileName="ProductionPortrait.rpt">
                </Report>
            </CR:CrystalReportSource>

        </div>
    </form>
</body>
</html>

