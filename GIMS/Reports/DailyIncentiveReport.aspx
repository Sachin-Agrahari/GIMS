re<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Reports_DailyIncentive_Report" Codebehind="DailyIncentiveReport.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <style>
        .Button {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 80px;
            height: 25px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
            border: 1px solid grey;
        }

        .Heading {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            padding-left: 10px;
        }

        .BDropDown {
            width: 120px;
            height: 23px;
            font-size: 12px;
            font-family: Calibri;
            text-align: left;
            padding-left: 1px;
            border-radius: 3px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            padding-bottom: 4px;
        }
    </style>
    <script>
        function EnableDisableDate(Index) {
            var radioButtons = document.getElementById("<%=RdDatatype.ClientID%>");

            var Checkvalue = $('#<%=RdDatatype.ClientID %> input[type=radio]:checked').val();
            if (Checkvalue == 1) {
                document.getElementById('ctl00_ContentPlaceHolder1_txtfromdate').disabled = true;
                document.getElementById('ctl00_ContentPlaceHolder1_txtTodate').disabled = true;
            }
            else {
                document.getElementById('ctl00_ContentPlaceHolder1_txtfromdate').disabled = false;
                document.getElementById('ctl00_ContentPlaceHolder1_txtTodate').disabled = false;
            }
        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div>
        re<table>
            <tr>
                <td align="left">
                    <table>

                        <tr>
                            <td class="st2" align="left"><span class="Heading">Permises : </span>

                                <asp:DropDownList ID="DDLPremises" runat="server" CssClass="BDropDown">
                                    <asp:ListItem Text="- Select -" Value="0"></asp:ListItem>

                                </asp:DropDownList>
                            </td>
                            <td>
                                <span class="Heading">From Date : </span>
                                <asp:TextBox ID="txtfromdate" runat="server" Style="font-family: Calibri; font-size: 12px; width: 80px;"  ></asp:TextBox><asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtfromdate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                            </td>
                            <td>
                                <span class="Heading">To Date : </span>
                                <asp:TextBox ID="txtTodate" runat="server" Style="font-family: Calibri; font-size: 12px; width: 80px" ></asp:TextBox><asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtTodate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                            </td>
                            <td>
                                <asp:RadioButtonList ID="RdDatatype" runat="server" RepeatDirection="Horizontal" CssClass="Heading" >
                                    <asp:ListItem Text="Current Style" Value="1" Selected="True">    </asp:ListItem>
                                    <asp:ListItem Text="All" Value="0">    </asp:ListItem>
                                </asp:RadioButtonList>
                            <td>
                            <td>
                                <asp:Button ID="btnshow" runat="server" Text="Show" OnClick="btnshow_Click" CssClass="Button" />
                                <asp:Button ID="btnExcel" runat="server" Text="Excel" OnClick="btnExcel_Click" CssClass="Button" />

                            </td>
                        </tr>
                    </table>
                </td>

            </tr>

            <tr>
                <td>
                          <iframe id="iframe" runat="server" style="height:600px;min-width:800px;max-width:1200px;width: 100%;" />
                    <%--<CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" onchange="EnableDisableDate();"
                        Height="1039px" Width="1000px" ToolPanelView="None" PageZoomFactor="120" HasExportButton="False" EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" HasCrystalLogo="False" HasDrilldownTabs="False" HasToggleGroupTreeButton="False" OnUnload="CrystalReportViewer2_Unload" />

                    <CR:CrystalReportSource ID="CrystalReportSource2" runat="server">
                    </CR:CrystalReportSource>--%>
                </td>
            </tr>
        </table>


    </div>
</asp:Content>

