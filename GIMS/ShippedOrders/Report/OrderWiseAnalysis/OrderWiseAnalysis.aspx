<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_OrderWiseAnalysis_OrderWiseAnalysis" Codebehind="OrderWiseAnalysis.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <style type="text/css">
        .TextBox {
            font-family: Calibri;
            font-size: 12px;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 12px;
            width: 80px;
        }

        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }
    </style>
    <style type="text/css">
        #menu-bar {
            line-height: 100%;
            position: relative;
        }

            #menu-bar li {
                margin: 0px 0px 0px 0px;
                padding: 0px 6px 0px 6px;
                /*float: left;*/
                position: relative;
                list-style: none;
            }

            #menu-bar a {
                font-weight: bold;
                font-family: arial;
                font-style: normal;
                font-size: 15px;
                text-decoration: none;
                display: block;
                padding: 0px 0px 0px 0px;
                margin: 0;
                margin-bottom: 2px;
                color: #373535;
            }

            #menu-bar ul li:hover a, #menu-bar li:hover li a {
                background: none;
                border: none;
                color: #666;
                -box-shadow: none;
            }

            #menu-bar ul a:hover {
                /*border-radius: 0;
                -webkit-border-radius: 0;
                -moz-border-radius: 0;
                text-shadow: 2px 2px 3px #FFFFFF;*/
            }

            #menu-bar li:hover > ul {
                display: block;
            }

            #menu-bar ul {
                display: none;
                margin: 0;
                padding: 0;
                position: absolute;
                top: 0px;
                right: 20px;
                border: solid 1px #B4B4B4;
                border-radius: 0px;
            }

                #menu-bar ul li {
                    float: none;
                    margin: 0;
                    padding: 0;
                }

                #menu-bar ul a {
                    padding: 10px 10px 10px 15px;
                    font-size: 12px;
                    font-style: normal;
                    font-family: arial;
                    font-weight: normal;
                }



            #menu-bar:after {
                content: ".";
                display: block;
                clear: both;
                visibility: hidden;
                line-height: 0;
                height: 0;
            }

        * html #menu-bar {
            height: 0%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <script type="text/javascript">

            function PrintPanel() {

                var panel = document.getElementById("<%=Panel1.ClientID %>");
                var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
                printWindow.document.write('<html><head>');
                printWindow.document.write('  <style type="text/css">  #menu-bar {   line-height: 100%;   position: relative;  }   #menu-bar li {margin: 0px 0px 0px 0px;padding: 0px 6px 0px 6px;/*float: left;*/position: relative;list-style: none;   }   #menu-bar a {font-weight: bold;font-family: arial;font-style: normal;font-size: 15px;text-decoration: none;display: block;padding: 0px 0px 0px 0px;margin: 0;margin-bottom: 2px;color: #373535;   }   #menu-bar ul li:hover a, #menu-bar li:hover li a {background: none;border: none;color: #666;-box-shadow: none;   }   #menu-bar ul a:hover {/*border-radius: 0;-webkit-border-radiu 0;-moz-border-radius: 0;text-shadow: 2px 2px 3px #FFFFFF;*/   }   #menu-bar li:hover > ul {display: block;   }   #menu-bar ul {display: none;margin: 0;padding: 0;position: absolute;top: 0px;right: 20px;border: solid 1px #B4B4B4;border-radius: 0px;   }#menu-bar ul li { float: none; margin: 0;padding: 0;}#menu-bar ul a { padding: 10px 10px 10px 15px; font-size: 12px; font-style: normal; font-family: arial; font-weight: normal;}   ');
                printWindow.document.write(' #menu-bar:after {content: ".";display: block;clear: both;visibility: hidden;line-height: 0;height: 0;   }  * html #menu-bar {   height: 0%;  } </style> ');
                printWindow.document.write('</head><body >');
                printWindow.document.write(panel.innerHTML);
                printWindow.document.write('</body></html>');
                printWindow.document.close();
                setTimeout(function () {
                    printWindow.print();
                }, 500);
                setTimeout(function () {
                    printWindow.close();
                }, 500);
                return false;
            }
        </script>
        <div>

            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
            <asp:HiddenField ID="HFDate" runat="server" />
            <asp:HiddenField ID="HTdate" runat="server" />

            <asp:HiddenField ID="HKeys" runat="server" />

            <table width="100%">
                <tr>
                    <td style="text-align: left; padding-right: 5px">
                        <strong>Type : </strong>
                    </td>
                    <td style="text-align: left; padding-right: 5px">
                        <asp:DropDownList ID="DDLSchedule" runat="server" CssClass="DropDown" AutoPostBack="true" OnSelectedIndexChanged="DDLSchedule_SelectedIndexChanged">
                            <asp:ListItem Text="Monthly" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Quarterly" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Half yearly" Value="6"></asp:ListItem>
                            <asp:ListItem Text="Yearly" Value="12"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="text-align: left; padding-right: 5px">
                        <strong>Type Of Report : </strong>
                    </td>
                    <td style="text-align: left; padding-right: 5px">
                        <asp:DropDownList ID="DDLReportType" runat="server" CssClass="DropDown" AutoPostBack="true" OnSelectedIndexChanged="DDLReportType_SelectedIndexChanged">
                            <asp:ListItem Text="Buyer" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Premises" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Merchant" Value="3"></asp:ListItem>


                        </asp:DropDownList>

                    </td>
                    <td style="text-align: right; padding-right: 5px">
                        <asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px" AlternateText="Print" CssClass="myButtons"
                            ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" /></td>
                </tr>

                <tr>


                    <td style="text-align: left; padding-right: 5px"><strong>From Date:</strong>
                    </td>
                    <td>
                        <asp:TextBox ID="TxtFromDate" runat="server" Width="80px" CssClass="TextBox" BackColor="White" AutoPostBack="true" OnTextChanged="TxtFromDate_TextChanged"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender1" TargetControlID="TxtFromDate" Format="dd-MMM-yyyy" runat="server"></asp:CalendarExtender>

                    </td>

                    <td style="text-align: left; padding-right: 5px"><strong>TO Date:</strong>
                    </td>
                    <td>
                        <asp:TextBox ID="TxtToDate" runat="server" Width="80px" CssClass="TextBox" BackColor="White" AutoPostBack="true" OnTextChanged="TxtToDate_TextChanged"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender2" TargetControlID="TxtToDate" Format="dd-MMM-yyyy" runat="server"></asp:CalendarExtender>

                    </td>
                    <td style="text-align: right; padding-right: 5px"></td>
                </tr>


              
            </table>
               <asp:Panel ID="Panel1" runat="server">
            <table>
                  <tr>
                    <td align="center" style="font-size: x-large" colspan="5"><strong>OrderWise Analysis
                    </strong></td>

                </tr>

                <tr>
                    <td style="font-size: x-large; width: 100px; text-align: left;" class="auto-style3" colspan="3">
                        <asp:Label ID="LblType" runat="server" Style="font-size: large; font-weight: 700"></asp:Label>
                    </td>
                    <td style="font-size: x-large; text-align: right;" colspan="2">
                        <asp:Label ID="LblFDate" runat="server" Style="font-size: large"></asp:Label>
                        <span class="auto-style2">&nbsp;To </span>
                        <asp:Label ID="LblTodate" runat="server" Style="font-size: large"></asp:Label>&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="5">
                     
                            <asp:Literal ID="LtrOrderAnalysis" runat="server"></asp:Literal>
                      
                    </td>

                </tr>


            </table>
              </asp:Panel>
        </div>
    </form>
</body>
</html>
