<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_DailyProduction_Report" Codebehind="DailyProduction_Report.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        h1 {
            font-size: 20px;
            font-family: Calibri;
        }

        .st1 {
            font-size: 20px;
            font-family: Calibri;
            font-weight: bold;
        }

        .landScape {
            width: 100%;
            height: 100%;
            margin: 0% 0% 0% 0%;
            filter: progid:DXImageTransform.Microsoft.BasicImage(Rotation=3);
        }

        h2 {
            font-size: 15px;
            font-family: Calibri;
        }

        .st2 {
            font-size: 15px;
            font-family: Calibri;
            font-weight: bold;
        }

        .st {
            font-size: 14px;
            font-family: Calibri;
        }

        h3 {
            font-size: 13px;
            font-family: Calibri;
        }

        .st3 {
            font-size: 13px;
            font-family: Calibri;
            font-weight: bold;
        }

        .stt2 {
            font-size: 13px;
            font-family: Calibri;
            font-weight: bold;
        }
        .B_DropDown 
        {
           width:100px;
           height:20px;
           font-size:12px;
           font-family:Calibri;
           text-align:left; 
           padding-left:1px;
           border-radius:3px;
           box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
         padding-bottom:4px;
          
        }
         .text
        {
             width:100px; font-size:12px;font-family:Calibri; text-align:left; padding-left:2px; height:15px;border-radius:4px;box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
        }
    </style>
    <script language="JavaScript" type="text/javascript">
        function printReport() {


            //  var printContent = document.getElementById("pnlreport");
            //  var date = document.getElementById("lbldate");
            var printContent = document.getElementById("<%=pnlreport.ClientID%>");
            var date = document.getElementById("<%=lbldate.ClientID%>");
            var windowUrl = "about:blank";
            var uniqueName = new Date();
            var windowName = "Print" + uniqueName.getTime();
            var printWindow = window.open(windowUrl, windowName, "left=50000,top=50000,width=0,height=0");
            printWindow.document.write("<center  style='font-size:25px;font-family:Calibri;font-weight:bold'>RICHA & COMPANY(GURGAON) </center> <BR> <center  style='font-size:18px;font-family:Calibri;font-weight:bold'> 192,UDHOG VIHAR PHASE-1,GURGAON(HR)</center><BR><center  style='font-size:16px;font-family:Calibri;font-weight:bold'>Daily Production Report </center><br/><span  style='font-size:15px;font-family:Calibri;font-weight:bold;width:980px'>Date :   " + date.innerHTML + "  <span><span  style='font-size:15px;font-family:Calibri;font-weight:bold;width:980px'> Group On :  Style/Item/Colour <span>" + printContent.innerHTML);
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
            printWindow.close();
        }
        function checkBlank() {
            var txtdate = document.getElementById("<%=txtdate.ClientID%>");
            if (txtdate.value == '') {
                alert('Please Select Date.');
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- <asp:ToolkitScriptManager ID="script1" runat="server"></asp:ToolkitScriptManager>--%>
    <asp:Panel ID="pnlmain" runat="server">
        <table width="100%">
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td align="center">
                    <table>
                        <tr>
                            <td class="st1">RICHA & COMPANY(GURGAON)
                            </td>
                        </tr>
                        <tr>
                            <td class="st" align="center">192,UDHOG VIHAR PHASE-1,GURGAON(HR)
                            </td>
                        </tr>
                        <tr>
                            <td class="st2" align="center">Daily Production Report
                            </td>
                        </tr>
                    </table>

                </td>
            </tr>

        </table>

        <table>
            <tr>
                <td align="left">
                    <table>
                        <tr>
                            <td style="width: 980px" class="st2">RICHA & CO.(192,GURGAON)</td>
                            <td align="right" class="st3">Group On </td>
                            <td></td>
                            <td></td>
                            <td class="st3">Style/Item/Colour</td>
                        </tr>
                        <tr>
                            <td
                                class="st3">Date :&nbsp;&nbsp;<asp:Label ID="lbldate" runat="server" CssClass="st"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="st2" align="left">Permises : &nbsp;&nbsp;
                               
                                <asp:DropDownList ID="DropDownList1" runat="server" CssClass="B_DropDown">
                                    <asp:ListItem Text="- Select -" Value="0"></asp:ListItem>

                                </asp:DropDownList>
                                &nbsp;&nbsp;Date : &nbsp;&nbsp;
                                 <asp:TextBox ID="txtdate" CssClass="text" runat="server"></asp:TextBox><asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtdate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                                &nbsp;&nbsp;
                                <asp:Button ID="btnshow" runat="server" Text="Show" ForeColor="White" OnClick="btnshow_Click" OnClientClick="return checkBlank();" BackColor="Gray" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>







        <table>

            <tr>
                <td align="right">
                    <asp:ImageButton ID="imgprint" runat="server" ImageUrl="~/images/Print.jpg" Height="25px" Width="25px" OnClientClick="return printReport();" Visible="false" />
                </td>
            </tr>
            <tr>

                <td>
                    <asp:Panel ID="pnlreport" runat="server" ScrollBars="Auto" Height="400px" Visible="false">

                        <asp:Literal ID="litdailyreport" runat="server">
                        </asp:Literal>

                    </asp:Panel>

                </td>
            </tr>
        </table>
    </asp:Panel>

</asp:Content>

