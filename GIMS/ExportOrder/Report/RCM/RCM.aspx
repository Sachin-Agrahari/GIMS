<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Report_RCM_RCM" Codebehind="RCM.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
    <script src="../../../windowfiles/dhtmlwindow.js" type="text/javascript"></script>

    <script type="text/javascript">
        function DisplayText3(control) {
            var txt_Style = document.getElementById('<%=txt_StyleSearch.ClientID%>');
            txt_Style.value = control.options[control.selectedIndex].text;
            txt_Style.focus();
        }
        function DisplayText(control) {
            var txt_KeyNoSearch = document.getElementById('<%=txt_KeyNoSearch.ClientID%>');
            txt_KeyNoSearch.value = control.options[control.selectedIndex].text;
            txt_KeyNoSearch.focus();
        }
        function DisplayText1(control) {
            var txt_KeyNoSearch = document.getElementById('<%=txt_StyleSearch.ClientID%>');
            txt_Style.value = control.options[control.selectedIndex].text;
            txt_Style.focus();
        }

        function CheckEnter(e) {
            if (window.event) { e = window.event; }
            if (e.keyCode == 13) {
                var sender = e.target;
                var control1 = document.getElementById("<%=ddl_Year.ClientID%>");
                var control2 = document.getElementById("<%=ddl_BuyerSearch.ClientID%>");
                var control3 = document.getElementById("<%=txt_StyleSearch.ClientID%>");
                var control4 = document.getElementById("<%=txt_KeyNoSearch.ClientID%>");
                var control5 = document.getElementById("<%=btn_Done.ClientID%>");
                var newcontrol = '';
                sender.style.boxShadow = 'none';
                switch (sender.id) {
                    case control1.id:
                        newcontrol = control2;
                        break;
                    case control2.id:
                        newcontrol = control3;

                        break;
                    case control3.id:
                        newcontrol = control4;
                        break;
                    case control4.id:
                        newcontrol = control5;
                        break;
                }
                newcontrol.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
                newcontrol.focus();
            }
        }



    </script>
    <style type="text/css">
        .btnCss {
            font-family: Arial;
            font-weight: bold;
            color: #FFFFFF;
            text-align: center;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
            height: 26px;
        }

        .btn {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../images/btn1.png) 0px 0px no-repeat;
        }

        .labelstyle {
            font-size: 15px;
            font-weight: bold;
            font-family: Calibri;
        }

        .select {
            width: 200px;
            height: 29px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }

        .qty {
            text-align: right;
            padding-right: 15px;
        }

        .header {
            font-weight: bold;
        }
    </style>
    <style type="text/css">
        .selectEditable {
            width: 200px;
            height: 31px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }

        .textboxEditable {
            width: 182px;
            height: 12px;
            border-radius: 3px;
            border: 1px solid #CCC;
            padding: 8px;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }

        .divWaiting {
            position: absolute;
            background-color: #bdb9b9;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<%--      <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
        runat="server" AssociatedUpdatePanelID="update1">
        <ProgressTemplate>
          
    </ProgressTemplate>
    </asp:UpdateProgress>--%>
      <div id="divUpdate" style="position: absolute;background-color: #bdb9b9;" runat="server" >
                <asp:Image ID="imgWait" runat="server"
                    ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
            </div>
<%--      <asp:UpdatePanel ID="update1" runat="server" ChildrenAsTriggers="true">
          <Triggers>
              <asp:PostBackTrigger ControlID="btn_Export" />
          </Triggers>
        <ContentTemplate>--%>

            <div style="width: 1150px; height: 680px">
                <table width="1150px">
                    <tr>
                        <td align="left" style="height: 30px; font-family: Calibri; font-size: 20px; font-weight: bold">RCM</td>
                        <td align="right">

                            <asp:Button ID="btnShow" Text="Show Ref No." runat="server" CssClass="btnCss" Visible="false" OnClick="btnShow_Click" />

                            <asp:Button ID="btnNew" Text="Add Ref No." runat="server" CssClass="btnCss" Visible="false" OnClick="btnNew_Click" />

                        </td>
                    </tr>
                </table>
                <hr />
                <table width="1150px" onkeypress="CheckEnter(event);">
                    <tr>
                        <td style="width: 147px;">
                            <asp:DropDownList ID="ddlDateType" runat="server" Font-Bold="true">
                                <asp:ListItem Text="Final Shipped" Value="FinalShipped" />
                                <asp:ListItem Text="Shipped" Value="Shipped" />
                                <asp:ListItem Text="UnShipped" Value="Unshipped" />
                                <asp:ListItem Text="Exfactory" Value="Exfact" />
                            </asp:DropDownList>
                            <asp:Label ID="lbl_Year" runat="server" Text="From" CssClass="labelstyle"></asp:Label>
                        </td>

                        <td style="width: 115px;">

                            <asp:TextBox ID="txtFDate" runat="server" Text="" Width="80"></asp:TextBox>
                            <asp:CalendarExtender ID="ce" runat="server" TargetControlID="txtFDate" Format="dd-MMM-yyyy" TodaysDateFormat="dd-MMM-yyyy"></asp:CalendarExtender>

                            <asp:DropDownList CssClass="select" ID="ddl_Year" runat="server" Width="60px" Visible="false" AutoPostBack="True" OnSelectedIndexChanged="ddl_Year_SelectedIndexChanged"></asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="To" CssClass="labelstyle"></asp:Label>
                            <asp:TextBox ID="txtTDate" runat="server" Text="" Width="80"></asp:TextBox>
                            <asp:CalendarExtender ID="CalT" runat="server" TargetControlID="txtTDate" Format="dd-MMM-yyyy" TodaysDateFormat="dd-MMM-yyyy"></asp:CalendarExtender>
                        </td>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="Buyer" CssClass="labelstyle"></asp:Label>
                        </td>
                        <td>:</td>
                        <td>
                            <asp:DropDownList CssClass="select" ID="ddl_BuyerSearch" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_BuyerSearch_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Style" CssClass="labelstyle"></asp:Label>
                        </td>
                        <td>:</td>
                        <td style="width: 100px;">
                            <asp:TextBox ID="txt_StyleSearch" runat="server" AutoPostBack="true" Style="width: 64px;position:relative;margin-bottom:-30px" CssClass="textboxEditable" OnTextChanged="txt_StyleSearch_TextChanged"></asp:TextBox>
                            <asp:DropDownList ID="ddl_StyleSearch" runat="server" CssClass="selectEditable" onchange="DisplayText3(this)" Width="100px" AutoPostBack="true" OnSelectedIndexChanged="ddl_StyleSearch_SelectedIndexChanged" onkeypress="return event.keyCode != 13;">
                                <asp:ListItem Text="- Select -" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                        <td></td>
                        <td>
                            <asp:Label ID="lbl_KeyNumber" runat="server" Text="Key Number" CssClass="labelstyle"></asp:Label><asp:Label ID="lblmainkeyno" runat="server" Visible="false"></asp:Label>
                        </td>
                        <td>:</td>
                        <td style="width: 90px;">
                            <div style="width: 111px">
                                <asp:TextBox ID="txt_KeyNoSearch" runat="server" Style="width: 64px; position:relative;margin-bottom:-30px" AutoPostBack="true"  OnTextChanged="txt_KeyNoSearch_TextChanged"
                                     CssClass="textboxEditable" onkeypress="return event.keyCode != 13;"></asp:TextBox>
                                <asp:DropDownList runat="server" ID="ddl_KeyNoSearch" Width="100PX" onchange="DisplayText(this)" AutoPostBack="true" CssClass="selectEditable" OnSelectedIndexChanged="ddl_KeyNoSearch_SelectedIndexChanged">
                                    <asp:ListItem Text="- Select -" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </td>

                      
                        <td align="right" style="width: 120px;">
                            <asp:Button ID="btn_Done" runat="server" OnClick="btn_Done_Click" Text="View" CssClass="btnCss" />
                            <asp:Button ID="btn_Export" runat="server" Text="Export" CssClass="btnCss" OnClick="btn_Export_Click" />

                        </td>
                        <%-- <td align="right"><asp:Image ID="imgSearch" runat="server" ImageUrl="~/images/img_Search.png" Width="20px" Height="30px"  /></td>--%>
                    </tr>
                </table>
                <hr />
                <table width="1150px">
                    <tr>
                        <td>
                            <asp:Label ID="lblkeyNumber" runat="server" Visible="false"></asp:Label></td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                </table>
                <table>
                    <tr>
                        <td>
                            <telerik:RadGrid ID="GrdBuyerOrderManage" runat="server" Visible="false" Height="500px" Width="1150px" AutoGenerateColumns="False"
                                OnItemCommand="GrdBuyerOrderManage_ItemCommand" Skin="Office2007" AllowSorting="true"
                                PageSize="10" AllowPaging="True" OnPageIndexChanged="GrdBuyerOrderManage_PageIndexChanged" OnItemDataBound="GrdBuyerOrderManage_ItemDataBound">
                                <PagerStyle Mode="NextPrevAndNumeric" />
                                <HeaderStyle Font-Bold="true" />
                                <GroupingSettings CaseSensitive="false" />

                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="SR No." ItemStyle-HorizontalAlign="Left" ItemStyle-Width="68px" HeaderStyle-Width="68px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk" runat="server" Visible="false" />
                                                <asp:Label ID="lblsrno" runat="server" Text='<%#Eval("Srno") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <%--<telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="SR No." ItemStyle-CssClass="qty" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsrno" runat="server" Text='<%#Eval("Srno") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>--%>
                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Ref No." Visible="false" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="60px" HeaderStyle-Width="60px">

                                            <ItemTemplate>
                                                <%-- <asp:LinkButton ID ="lnkTP_No" runat="server" Text='<%#Eval("TP_No") %>' CommandName="TPNO" />--%>
                                                <a href="#" class="hrefbtnCss" style="width: 250px; text-decoration: none;" onfocus="return CheckInput();"
                                                    onclick="ajaxwin=dhtmlwindow.open('ajaxbox<%#Eval("Srno") %>', 'iframe', '../MMGDetail/MMGDetail.aspx?TPNO=<%#Eval("TP_No") %>',
                                                     'MMG Detail', 'width=750px,height=400px,left=150px,top=30px,resize=0,scrolling=1'); return false"
                                                    title="MMG Detail">
                                                    <u><%#Eval("TP_No") %></u> </a>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Unit" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80px" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUnit" runat="server" Text='<%#Eval("Unit") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Buyer" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="120px" HeaderStyle-Width="120px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBuyer" runat="server" Text='<%#Eval("BuyerName") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Style (FR Style)" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="90px" HeaderStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStyle" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <%--                                           <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="FR Style" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="90px" HeaderStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMain_Styleno" runat="server" Text='<%#Eval("Main_Styleno") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>--%>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Brand" ItemStyle-HorizontalAlign="Left" Visible="false" ItemStyle-Width="120px" HeaderStyle-Width="120px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblbrand" runat="server" Text='<%#Eval("brand") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Key Number" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblKeyNumber" runat="server" Text='<%#Eval("KEY_NUMBER") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Order Qty." ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" HeaderStyle-Width="60px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>
                                                <asp:Label ID="lblorder_Qty" runat="server" Text='<%#Eval("ORderQty") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="FOB" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80px" HeaderStyle-Width="80px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>
                                                <%--<asp:Label ID="lblRate" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>--%>
                                                <asp:Label ID="lblFOB" runat="server" Text='<%#Eval("FOB") %>'></asp:Label>
                                                <asp:Label ID="lblCurrency_Type" runat="server" Text='<%#Eval("Currency_Type") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Order Dt." ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80px" HeaderStyle-Width="80px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>
                                                <asp:Label ID="lblORDER_DATE" runat="server" Text='<%#Eval("ORDER_DATE") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Exfact Dt" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80px" HeaderStyle-Width="80px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExfactorydt" runat="server" Text='<%#Eval("Exfactorydt") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Shipped Qty" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" HeaderStyle-Width="60px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>
                                                <asp:Label ID="lblShipped_Qty" runat="server" ToolTip='<%#Eval("invoiceNo") %>' Text='<%#Eval("ShippedQty") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="LastShip Dt" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px" HeaderStyle-Width="100px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLast_Ship_Date" runat="server" Text='<%#Eval("Last_Ship_dt") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="ShippedDt" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80px" HeaderStyle-Width="80px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFinal_Ship_Date" runat="server" Text='<%#Eval("Final_Ship_Date") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>





                                        <%--    <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Unshipped Qty" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_UnshippedQty" runat="server" Text='<%#Eval("UnShippedQty") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>--%>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Fabric" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>

                                                <%--      <a href="#" class="hrefbtnCss"  style="width: 200px;text-decoration:none;" onfocus="return CheckInput();" 
                                                    onclick="ajaxwin=dhtmlwindow.open('ajaxbox<%#Eval("Srno") %>', 'iframe', '../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=<%#Eval("KEY_NUMBER") %>&PrintID=&ColorID=&MaterialID=&Type=1',
                                                     'FABRIC', 'width=1350px,height=700px,left=30px,top=30px,resize=0,scrolling=1'); return false"  title="Fabric">

                                                    <u><%#Eval("FabActual") %></u> </a>--%>
                                                <table style="width: 140px">
                                                    <tr>
                                                        <td style="text-align: right; width: 75px;">

                                                             <asp:LinkButton ID="lnkBeforeFabricSummary" runat="server" Text='<%#Eval("BeforeJulyFabActual") %>' CommandName="BeforeFabric" />

                                                           <%-- <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                                                onclick="ajaxwin=dhtmlwindow.open('ajaxbox<%#Eval("Srno") %>', 'iframe', '../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=<%#Eval("KEY_NUMBER") %>&PrintID=&ColorID=&MaterialID=&Type=1',
                                                         'FABRIC', 'width=1350px,height=700px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                                                title="Fabric">

                                                                <u><%#Eval("BeforeJulyFabActual") %></u> </a>--%>
                                                        </td>
                                                        <td style="text-align: right; width: 75px;">

                                                            <asp:LinkButton ID="lnkAfterFabricSummary" runat="server" Text='<%#Eval("AfterJulyFabActual") %>' CommandName="AfterFabric" />

                                                          <%--  <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                                                onclick="ajaxwin=dhtmlwindow.open('ajaxbox<%#Eval("Srno") %>', 'iframe', '../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=<%#Eval("KEY_NUMBER") %>&PrintID=&ColorID=&MaterialID=&Type=1',
                                                         'FABRIC', 'width=1350px,height=700px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                                                title="Fabric">

                                                                <u><%#Eval("AfterJulyFabActual") %></u> </a>--%>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <table style="width: 150px">
                                                    <tr>
                                                        <td colspan="2" style="text-align: center;">Fabric
                                                        </td>
                                                    </tr>
                                                    <tr style="text-align: right;">
                                                        <td>Before July 2017
                                                        </td>
                                                        <td>After June 2017
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="Accessory" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-CssClass="qty">
                                            <ItemTemplate>



                                                <table style="width: 150px">
                                                    <tr>
                                                        <td style="text-align: right; width: 75px;">

                                                            <asp:LinkButton ID="lnkBeforeAccSummary" runat="server" Text='<%#Eval("BeforeJulyAccActual") %>' CommandName="BeforeAcc" />

                                                          <%--  <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                                                onclick="ajaxwin=dhtmlwindow.open('ajaxbox<%#Eval("Srno") %>', 'iframe', '../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=<%#Eval("KEY_NUMBER") %>&AccID=&Type=2',
                                                         'Accessory', 'width=1350px,height=700px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                                                title="Fabric">

                                                                <u><%#Eval("BeforeJulyAccActual") %></u> </a>--%>
                                                        </td>
                                                        <td style="text-align: right; width: 75px;">

                                                             <asp:LinkButton ID="lnkAfterAccSummary" runat="server" Text='<%#Eval("AfterJulyAccActual") %>' CommandName="AfterAcc" />

                                                       <%--     <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                                                onclick="ajaxwin=dhtmlwindow.open('ajaxbox<%#Eval("Srno") %>', 'iframe', '../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=<%#Eval("KEY_NUMBER") %>&AccID=&Type=2',
                                                         'Accessory', 'width=1350px,height=700px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                                                title="Fabric">

                                                                <u><%#Eval("AfterJulyAccActual") %></u> </a>--%>
                                                        </td>
                                                    </tr>
                                                </table>

                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <table style="width: 150px">
                                                    <tr>
                                                        <td colspan="2" style="text-align: center;">Accessory
                                                        </td>
                                                    </tr>
                                                    <tr style="text-align: right;">
                                                        <td>Before July 2017
                                                        </td>
                                                        <td>After June 2017
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="30px" HeaderStyle-Width="30px" ItemStyle-CssClass="qty" UniqueName="Detail" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDetail" runat="server" Text="BillDetail" Visible="false" CommandName="Detail" />

                                                 <asp:LinkButton ID="lnkProd" runat="server" Text="Prod Bill" CommandName="TP_Prod" />
                                                <br />
                                                <asp:LinkButton ID="lnkShipDetail" runat="server" Text="InvDetail" CommandName="ShipDetail" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderStyle-HorizontalAlign="Left" HeaderText="" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px" HeaderStyle-Width="70px" ItemStyle-CssClass="qty" UniqueName="BillSummary" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbillSummary" runat="server" Text="Bill Summary" CommandName="BillSummary" />
                                                <br />
                                                <asp:LinkButton ID="lnkTestingBill" runat="server" Text="Testing Bill" CommandName="TP_Testing" />

                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                            <ItemStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <%--    <telerik:GridTemplateColumn  HeaderStyle-HorizontalAlign="Center"  ItemStyle-Width="100px" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <table>
                                                    <tr>
                                                          <%if (PermissionOrderEdit.Value == "true")
                                                              {%>
                                                        <td>
                                                          
                                                            <asp:ImageButton ID="btnedit" runat="server" ToolTip="Edit" Width="25px" ForeColor="Gray" Height="20px" ImageUrl="~/images/Edit.gif" CommandName="Edit" />
                                                      
                                                        </td>
                                                              <% } %>                                                      

                                                           <%if (PermissionExtraPer.Value == "true")  {%>   
                                                         <td>
                                                            <a href="#" class="hrefbtnCss"  style="width: 200px;text-decoration:none;" onfocus="return CheckInput();" onclick="ajaxwin=dhtmlwindow.open('ajaxbox<%#Eval("Srno") %>', 'iframe', '../Entry/ExtraQty/ExtraQtyPOPUp.aspx?Key_Number=<%#Eval("KEY_NUMBER") %>', 'Extra Cutting %', 'width=940px,height=400px,left=150px,top=100px,resize=0,scrolling=1'); return false"  title="Extra Cutting %"><font color="gray">Extra  %</font> </a>
                                                             </td>
                                                            <% } %>
                                                        
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                         
                                        </telerik:GridTemplateColumn>--%>
                                    </Columns>
                                </MasterTableView>

                            </telerik:RadGrid>
                            <asp:HiddenField ID="PermissionOrderEdit" runat="server" />
                            <asp:HiddenField ID="PermissionExtraPer" runat="server" />
                        </td>
                    </tr>
                </table>
            </div>
    

    <asp:GridView ID="DataGrid1" runat="server" AutoGenerateColumns="true" >
    </asp:GridView>

    <asp:GridView ID="GridViewExport" runat="server" AutoGenerateColumns="true" Visible="false">
    </asp:GridView>

    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnNew" PopupControlID="PnlTpPopUp" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
    <asp:Panel ID="PnlTpPopUp" runat="server" Height="142px" Width="382px" BackColor="White" Visible="false">
        <table style="height: 128px; width: 288px">
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td style="text-align: left; padding-left: 15px">
                    <asp:Label ID="lbl_TpNo" runat="server" Text="RMG Invoice No" ForeColor="Gray" Font-Size="Medium"></asp:Label>
                    <span style="color: red">*</span></td>
                <td>
                    <asp:TextBox ID="txtTPNo" runat="server" CssClass="input"></asp:TextBox></td>
            </tr>
            <tr>
                <td style="text-align: left; padding-left: 15px">
                    <asp:Label ID="Label3" runat="server" Text="Invoice Date" ForeColor="Gray" Font-Size="Medium"></asp:Label></td>
                <td>
                    <asp:TextBox ID="TxtDate" runat="server" CssClass="input"></asp:TextBox>
                    <asp:CalendarExtender ID="CalEx" runat="server" Format="dd-MMM-yyyy" TargetControlID="TxtDate"></asp:CalendarExtender>
                </td>
            </tr>
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <asp:Button ID="btn_Save" runat="server" CssClass="btnCss" OnClick="btn_Save_Click" Text="Save" Width="66px" Height="24px" />
                    <asp:Button ID="btn_Close" runat="server" CssClass="btnCss" Text="Close" Width="66px" Height="24px" />
                </td>
            </tr>
        </table>

    </asp:Panel>
     <%--  </ContentTemplate> 

    </asp:UpdatePanel>--%>
</asp:Content>

