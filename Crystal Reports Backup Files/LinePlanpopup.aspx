<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_LinePlan_LinePlanpopup" Codebehind="LinePlanpopup.aspx.cs" %>

<%@ Register Src="LinePlan_New.ascx" TagName="LinePlan_New" TagPrefix="uc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript">


        function Execute() {
            var ButtonOk = document.getElementById("ctl00_ContentPlaceHolder1_btnLinePlan");
            ButtonOk.style.backgroundColor = "#ff0000";
        }

    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table style="width: 100%; font-family: Calibri; text-align: left; float: left;">
        <tr>
            <td class="auto-style1"></td>
            <td class="auto-style2">
                <table style="width: 817px">
                    <tr>
                        <td colspan="14" style="font-family: Calibri; text-align: left; font-weight: bold" class="auto-style3">
                            <asp:Label ID="lblRptHeader" runat="server" Text="PLANNED /"  style="color: rgb(0, 12, 255);"></asp:Label>                           
                             <asp:Label ID="lblRptHeader1" runat="server" Text="ACTUAL" style="color: rgb(210, 60, 11);"></asp:Label>
                            <asp:Label ID="lblRptHeader2" runat="server" Text="PRODUCTION DETAIL"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                                <asp:HiddenField ID="HiddenField1" runat="server" Value="0" />

                        </td>
                    </tr>
                    <tr>


                        <td style="width: 85px">Premises </td>
                        <td style="width: 85px; vertical-align: middle">Dept  </td>
                        <td class="auto-style4">Date&nbsp; </td>
                        <td>To</td>
                        <td>Line No</td>
                        <td colspan="2"></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td colspan="2"></td>

                    </tr>
                    <tr>


                        <td style="width: 85px; vertical-align: middle">
                            <asp:DropDownList ID="ddlPremises" runat="server">
                            </asp:DropDownList>


                        </td>

                        <td style="margin-left: 80px; width: 85px; vertical-align: middle">
                            <asp:DropDownList ID="ddlDepart" runat="server">
                                <asp:ListItem Text="Cutting" Value="3">  </asp:ListItem>
                                <asp:ListItem Text="Sewing" Value="5">  </asp:ListItem>
                                <asp:ListItem Text="Embroidery" Value="94,166,196,200">  </asp:ListItem>
                                <asp:ListItem Text="Finishing" Value="13">  </asp:ListItem>
                                <asp:ListItem Text="Washing" Value="33">  </asp:ListItem>
                                <asp:ListItem Text="Packing" Value="80">  </asp:ListItem>

                            </asp:DropDownList>


                        </td>



                        <td class="auto-style4">
                            <asp:TextBox ID="txtDate" runat="server" CssClass="input" OnTextChanged="txtDate_TextChanged" AutoPostBack="false" Width="80px" onchange="Execute();"></asp:TextBox>

                            <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDateTo" runat="server" CssClass="input" AutoPostBack="false" OnTextChanged="txtDateTo_TextChanged" Width="80px" onchange="Execute();"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDateTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                        </td>

                        <td>
                            <asp:DropDownList ID="ddlLinenO" runat="server">
                                

                            </asp:DropDownList>


                        </td>

                        <td>&nbsp;<asp:Button ID="btnLinePlan" runat="server" Text="View" OnClick="btnLinePlan_Click" Width="66px" Height="25px" /></td>
                        <td>&nbsp;</td>
                        <td>&nbsp;</td>
                        <td>&nbsp;</td>
                        <td>&nbsp;</td>
                        <td>&nbsp;</td>
                        <td>&nbsp;</td>

                        <td>&nbsp;&nbsp;
                                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                                        Height="25px" Width="25px" OnClientClick="return PrintPanel();" CssClass="myButtons" />

                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style1">&nbsp;</td>
            <td class="auto-style2">
                <asp:Panel ID="Panel1" runat="server">
                    <uc1:LinePlan_New ID="LinePlan_New1" runat="server" />
                    <asp:HiddenField ID="HProdData" runat="server" Value="0" />
                </asp:Panel>
            </td>
        </tr>

    </table>



</asp:Content>

