<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="True" Inherits="ShippedOrders_Report_Analysis_ReportDefaultBACK" Codebehind="ShippAnalysisBACK.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">




    <style type="text/css">
        .TextBox {
            font-family: Calibri;
            font-size: 12px;
            width: 75px;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 12px;
            width: 80px;
        }

        .btn {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 80px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }

        .btnExceute {
            font: bold 12px Arial, Helvetica, sans-serif;
            color: #ff0000;
            text-align: center;
            width: 80px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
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
        #menu-bar1 {
            line-height: 100%;
            width: 40px;
            position: relative;
        }

            #menu-bar1 li {
                margin: 0px 0px 0px 0px;
                padding: 0px 0px 0px 0px;
                /*float: left;*/
                position: relative;
                list-style: none;
            }

            #menu-bar1 a {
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

            #menu-bar1 ul li:hover a, #menu-bar li:hover li a {
                background: none;
                border: none;
                color: #666;
                -box-shadow: none;
            }

            #menu-bar1 ul a:hover {
                /*border-radius: 0;
                -webkit-border-radius: 0;
                -moz-border-radius: 0;
                text-shadow: 2px 2px 3px #FFFFFF;*/
            }

            #menu-bar1 li:hover > ul {
                display: block;
            }

            #menu-bar1 ul {
                display: none;
                margin: 0;
                padding: 0;
                position: absolute;
                top: 30px;
                /*right: 20px;*/
                border: solid 1px #B4B4B4;
                border-radius: 0px;
            }

                #menu-bar1 ul li {
                    float: none;
                    margin: 0;
                    padding: 0;
                }

                #menu-bar1 ul a {
                    padding: 10px 10px 10px 15px;
                    font-size: 12px;
                    font-style: normal;
                    font-family: arial;
                    font-weight: normal;
                }



            #menu-bar1:after {
                content: ".";
                display: block;
                clear: both;
                visibility: hidden;
                line-height: 0;
                height: 0;
            }



        #menu-bar {
            line-height: 100%;
            width: 40px;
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

        .auto-style1 {
            width: 113px;
        }

        .auto-style2 {
            width: 235px;
        }

        .auto-style3 {
            width: 232px;
        }

        .auto-style4 {
            width: 129px;
        }
    </style>

    <script type="text/jscript">

        var URL = "ShippAnalysis.aspx";

        $(document).ready(function () {
            $('#TxtFromDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "-30");;

            $('#TxtToDate').datepicker({
                dateFormat: 'dd-M-yy'
            }).datepicker("setDate", "0");


        });

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--    <script type="text/javascript">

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

        function ExecuteCall() {
            var BtnExecute = document.getElementById("<%=BtnExecute.ClientID %>");
            BtnExecute.className = "btnExceute";
        }
        function AfterExecute() {
            var BtnExecute = document.getElementById("<%=BtnExecute.ClientID %>");
            BtnExecute.className = "btn";
        }

    </script>

    <script type="text/javascript">
        function onCheckBoxClick(chk, Val) {
            var combo;
            if (Val == 1) {
                var combo = $find("<%= DDl_Segment.ClientID %>");
            }

            //prevent second combo from closing
            cancelDropDownClosing = true;
            //holds the text of all checked items
            var text = "";
            //holds the values of all checked items
            var values = "";
            //get the collection of all items
            var items = combo.get_items();
            //enumerate all items
            for (var i = 0; i < items.get_count() ; i++) {
                var item = items.getItem(i);
                //get the checkbox element of the current item
                var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                if (chk1.checked) {
                    text += item.get_text() + ",";
                    values += item.get_value() + ",";
                }
            }
            //remove the last comma from the string
            text = removeLastComma(text);
            values = removeLastComma(values);
            if (text.length > 0) {
                //set the text of the combobox
                combo.set_text(text);
            }
            else {
                //all checkboxes are unchecked
                //so reset the controls
                combo.set_text("");
            }



        }
        //this method removes the ending comma from a string
        function removeLastComma(str) {
            return str.replace(/,$/, "");
        }
        function OnClientDropDownClosingHandler(sender, e) {
            //do not close the second combo if
            //a checkbox from the first is clicked
            e.set_cancel(cancelDropDownClosing);
        }

        function onHeaderCheckBoxClick(chk_Header, Val) {
            var combo;
            if (Val == 1) {
                var combo = $find("<%= DDl_Segment.ClientID %>");
            }

            //prevent second combo from closing
            cancelDropDownClosing = true;
            //holds the text of all checked items
            var text = "";
            //holds the values of all checked items
            var values = "";
            //get the collection of all items
            var items = combo.get_items();
            //enumerate all items
            if (chk_Header.checked) {
                for (var i = 0; i < items.get_count() ; i++) {
                    var item = items.getItem(i);
                    //get the checkbox element of the current item
                    var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                    chk1.checked = true;
                    text += item.get_text() + ",";
                    values += item.get_value() + ",";

                }
            }
            else {
                for (var i = 0; i < items.get_count() ; i++) {
                    var item = items.getItem(i);
                    //get the checkbox element of the current item
                    var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                    chk1.checked = false;
                    text = "";
                    values = "";

                }
            }
            //remove the last comma from the string
            text = removeLastComma(text);
            values = removeLastComma(values);
            if (text.length > 0) {
                //set the text of the combobox
                combo.set_text(text);
            }
            else {
                //all checkboxes are unchecked
                //so reset the controls
                combo.set_text("");
            }
        }
    </script>--%>

    <div>

        <asp:HiddenField ID="HFDate" runat="server" />
        <asp:HiddenField ID="HTdate" runat="server" />

        <asp:HiddenField ID="HKeys" runat="server" />

        <asp:GridView ID="GridView1" runat="server" Visible="False">
        </asp:GridView>

        <table width="100%">
            <tr>
                <td style="text-align: left; padding-right: 5px">
                    <strong>Type : </strong>
                </td>
                <td style="text-align: left; padding-right: 5px">
                    <%--     <asp:DropDownList ID="DDLSchedule" runat="server" CssClass="DropDown" onchange="ExecuteCall();">
                        <asp:ListItem Text="Monthly" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Quarterly" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Half yearly" Value="6"></asp:ListItem>
                        <asp:ListItem Text="Yearly" Value="12"></asp:ListItem>
                    </asp:DropDownList>--%>

                    <select id="DDLSchedule" onchange="ExecuteCall();">
                        <option value="1">Monthly</option>
                        <option value="3">Quarterly</option>
                        <option value="6">Half yearly</option>
                        <option value="12">Yearly</option>
                    </select>
                </td>
                <td style="text-align: left; padding-right: 5px" class="auto-style4">
                    <strong>Type Of Report : </strong>
                </td>
                <td style="text-align: left; padding-right: 5px" class="auto-style1">
                    <%--<asp:DropDownList ID="DDLReportType" runat="server" CssClass="DropDown" onchange="ExecuteCall();">
                        <asp:ListItem Text="Buyer" Value="1" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="BuyerBrand" Value="5"></asp:ListItem>
                        <asp:ListItem Text="BuyerBrand + Desc" Value="6"></asp:ListItem>
                        <asp:ListItem Text="Premises" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Merchant" Value="3">           
                        </asp:ListItem>
                        <asp:ListItem Text="PDMerchant" Value="4"></asp:ListItem>
                    </asp:DropDownList>--%>

                    <select id="DDLReportType" onchange="ExecuteCall();">
                        <option value="1">Buyer</option>
                        <option value="3">BuyerBrand</option>
                        <option value="6">BuyerBrand + Desc</option>
                        <option value="2">Premises</option>
                        <option value="3">Merchant</option>
                        <option value="4">PDMerchant</option>
                    </select>

                </td>
                <td style="padding-right: 5px" rowspan="2">
                    <%--     <asp:RadioButtonList ID="RBQtyType" runat="server">
                        <asp:ListItem Value="1">Include Sample Qty</asp:ListItem>
                        <asp:ListItem Value="0" Selected="true">Exclude Sample Qty</asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:CheckBox ID="ChkWithProjected" runat="server" Text="WithProjected" />--%>

                    <input type="radio" name="RBQtyType" value="1" /> Include Sample Qty
                    <input type="radio" name="RBQtyType" value="0" checked="checked" /> Exclude Sample Qty
                    <input type="checkbox" name="ChkWithProjected" value="1" /> WithProjected

                </td>
                <td style="text-align: right; padding-right: 5px">

                    <strong>Segments :</strong></td>
                <td style="text-align: right; padding-right: 5px">
                    <select id="DDl_Segment">
                    </select>
                    <%--<div style="width: 100px">
                        <telerik:RadComboBox ID="DDl_Segment" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true"
                            AllowCustomText="true" Width="100px" SkinID="ChooseClientPart"
                            Skin="Office2007" ZIndex="1111111111">
                            <HeaderTemplate>
                                <div onclick="StopPropagation(event)" class="combo-item-template">
                                    <asp:CheckBox runat="server" ID="Header_cbxItem" Checked="false" onclick="onHeaderCheckBoxClick(this,1)" />
                                    <asp:Label runat="server" ID="lbl" AssociatedControlID="Header_cbxItem"> 
                                     Select All
                                    </asp:Label>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div onclick="StopPropagation(event)" class="combo-item-template">
                                    <asp:CheckBox runat="server" ID="cbxItem" Checked="false" onclick="onCheckBoxClick(this,1)" />
                                    <asp:Label runat="server" ID="lblItem" AssociatedControlID="cbxItem">
                                                        <%# Eval("SEGMENTS") %> 
                                    </asp:Label>
                                </div>
                            </ItemTemplate>
                            <CollapseAnimation Duration="200" Type="OutQuint" />
                        </telerik:RadComboBox>
                    </div>--%>


                </td>
                <td style="text-align: right; padding-right: 5px">

                    <input id="btnExecute" type="button" value="Execute" />

                    <%--                    <asp:Button ID="BtnExecute" runat="server" CssClass="btn" OnClick="BtnExecute_Click" Text="Execute" />--%>
                    <asp:Button ID="BtnPrint" runat="server" CssClass="btn" Text="Print" OnClientClick="return PrintPanel();" />
                    <asp:Button ID="Button2" runat="server" CssClass="btn" Text="Excel" OnClick="BtnExport_Click1" />
                    <%--<asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px" AlternateText="Print" CssClass="myButtons"
                        ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" />--%>

                </td>
                <td style="text-align: left; padding-right: 5px">
                    <%--   <asp:Button ID="BtnExport" runat="server" CssClass="btn" Text="Excel" OnClick="BtnExport_Click1"/>--%>

                    <%--            <ul id='menu-bar1' >
                      <li > 
                          <asp:Button ID="Button1" runat="server" CssClass="btn" Text="Excel" OnClick="BtnExport_Click1"/> 
                      <ul style='Background:#f2ecec;position:absolute;color:#0c0808;' > 

                            <li style='text-align:left'>
                                <u>
                                    <asp:Button ID="BtnEXP" runat="server" CssClass="btn" Text="Style Detail" OnClick="BtnEXP_Click"/>
                                </u>
                            </li> 
                            <li style='text-align:left'><u>
                                
                                </u></li> 
                      </ul>
                      </li>
                      </ul>--%>

                </td>


                <%--<asp:ImageButton ID="ImgBtnExport" runat="server" Height="25px" ImageUrl="~/images/excel_icon.jpg" OnClick="BtnExport_Click" Text="Button" Width="25px" />--%>
            </tr>

            <tr>


                <td style="text-align: left; padding-right: 5px"><strong>From Date:</strong>
                </td>
                <td style="text-align: left">
                    <input id="TxtFromDate" type="text" />
                    <%--  <asp:TextBox ID="TxtFromDate" runat="server" CssClass="TextBox" BackColor="White" onchange="ExecuteCall();"></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender1" TargetControlID="TxtFromDate" Format="dd-MMM-yyyy" runat="server"></asp:CalendarExtender>--%>

                </td>

                <td style="text-align: left; padding-right: 5px" class="auto-style4"><strong>TO Date:</strong>
                </td>
                <td class="auto-style1" style="text-align: left">
                    <input id="TxtToDate" type="text" />
                    <%--               <asp:TextBox ID="TxtToDate" runat="server" CssClass="TextBox" BackColor="White" onchange="ExecuteCall();"></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender2" TargetControlID="TxtToDate" Format="dd-MMM-yyyy" runat="server"></asp:CalendarExtender>--%>

                </td>
                <td style="text-align: left; padding-right: 5px" colspan="2">
                    <%--<asp:CheckBox ID="ChkWithValue" runat="server" Text="WithValue" />--%>
                    <input type="checkbox" name="ChkWithValue" value="1" />
                    WithValue
                </td>
                <td style="text-align: left; padding-right: 5px" colspan="2">
                    <%--      <asp:Button ID="BtnExport" runat="server" OnClick="BtnExport_Click" Text="Button" />--%>
                
                </td>
            </tr>



        </table>
        <asp:Panel ID="Panel1" runat="server">
            <table>
                <tr>
                    <td align="center" style="font-size: x-large" colspan="2"><strong>Shipped Analysis
                    </strong></td>

                </tr>

                <tr>
                    <td style="font-size: x-large; width: 100px; text-align: left;" class="auto-style3">
                        <asp:Label ID="LblType" runat="server" Style="font-size: large; font-weight: 700"></asp:Label>
                    </td>
                    <td style="font-size: x-large; text-align: right;">
                        <asp:Label ID="LblFDate" runat="server" Style="font-size: large"></asp:Label>
                        <span class="auto-style2">&nbsp;To </span>
                        <asp:Label ID="LblTodate" runat="server" Style="font-size: large"></asp:Label>&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2">

                        <asp:Literal ID="LtrOrderAnalysis" runat="server"></asp:Literal>

                        <asp:Literal ID="LtrOrderAnalysisReport" runat="server" Visible="false"></asp:Literal>

                        <div id="DvReport"></div>

                    </td>

                </tr>


            </table>
        </asp:Panel>




    </div>
</asp:Content>

