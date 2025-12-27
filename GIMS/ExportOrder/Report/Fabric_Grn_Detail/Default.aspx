<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Purchase_Entry_RequsitionDetail_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <%--    <link href="../../../ExportOrder/Entry/Main/windowfiles/dhtmlwindow.css" rel="stylesheet" />
    <script src="../../../ExportOrder/Entry/Main/windowfiles/dhtmlwindow.js"></script>--%>

    <link href="windowfiles/dhtmlwindow.css" rel="stylesheet" />
    <script src="windowfiles/dhtmlwindow.js"></script>


    <script language="javascript" type="text/javascript">
        function checkValues(sender, args) {
            var objCheckbox = document.getElementById(arrChkHead[0]);
            if (objCheckbox.checked) {
                for (var i = 0; i < arrChk.length; i++) {

                    var objChk = document.getElementById(arrChk[i]);
                    objChk.checked = true;
                }
            }
            else {
                for (var i = 0; i < arrChk.length; i++) {
                    var objChk = document.getElementById(arrChk[i]);
                    objChk.checked = false;
                }
            }
        }



        function Chk_Select(rowindex) {
            var masterTable = $find("<%= gv_ReqDetail.ClientID %>").get_masterTableView();
            masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

        }

        function Checked(btn, val) {
            var grid;

            grid = $find("<%=gv_ReqDetail.ClientID %>");
            var masterTable = grid.get_masterTableView();
            var btnValue = btn.value;
            for (var i = 0; i < masterTable.get_dataItems().length; i++) {
                var gridItemElement = masterTable.get_dataItems()[i].findElement("CHK_Select");
                if (btnValue == "Check") {
                    gridItemElement.checked = false;
                    btn.value = "UnCheck";
                }
                else {
                    gridItemElement.checked = true;

                    btn.value = "Check";
                }
            }
        }


    </script>
    <style type="text/css">
        .none {
            display: none;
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

        .BorderStyle2 {
            background-color: #FFFFFF;
            width: 750px;
            height: 650px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.8;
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <center>
        <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
            runat="server" AssociatedUpdatePanelID="update2">
            <ProgressTemplate>
                <div class="divWaiting">

                    <asp:Image ID="imgWait" runat="server"
                        ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>

        <asp:UpdatePanel runat="server" ID="update2">
            <Triggers>
            </Triggers>
            <ContentTemplate>
                <table width="1000px">
                    <tr>
                        <td align="left">
                            <h4>Requisition Status  </h4>
                        </td>

                    </tr>
                </table>
                <table width="1000px">

                    <tr>
                        <td>


                            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gv_ReqDetail"
                                runat="server" GridLines="None" Width="1000px"
                                Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                                AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                AllowPaging="True"
                                AllowFilteringByColumn="false" AllowCustomPaging="false"
                                OnNeedDataSource="gv_ReqDetail_NeedDataSource" OnItemCommand="gv_ReqDetail_ItemCommand" OnItemDataBound="gv_ReqDetail_ItemDataBound">
                                <PagerStyle Mode="NextPrevAndNumeric" />
                                <HeaderContextMenu EnableTheming="True">
                                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                </HeaderContextMenu>

                                <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" PagerStyle-Position="Top" PagerStyle-Mode="NextPrevAndNumeric"
                                    PagerStyle-Visible="true">
                                    <PagerStyle Mode="NextPrevAndNumeric" Position="Top" />
                                    <CommandItemTemplate>
                                        <div>
                                            <asp:Panel ID="Panel1" runat="server" DefaultButton="btn_Search">
                                                <table>
                                                    <tr>
                                                        <td>Buyer
                                                        </td>
                                                        <td>:</td>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="txt_Buyer" Width="100PX" Font-Size="12px">                                  
                                                            </asp:TextBox>
                                                        </td>
                                                        <td></td>
                                                        <td>Style
                                                        </td>
                                                        <td>:</td>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="txt_Style" Width="100PX" Font-Size="12px">                                  
                                                            </asp:TextBox>
                                                        </td>
                                                        <td></td>
                                                        <td>Item
                                                        </td>
                                                        <td>:</td>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="txt_Item" Width="100PX" Font-Size="12px">                                  
                                                            </asp:TextBox>
                                                        </td>
                                                        <td></td>
                                                        <td>Color
                                                        </td>
                                                        <td>:</td>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="txt_Color" Width="100PX" Font-Size="12px">                                  
                                                            </asp:TextBox>
                                                        </td>
                                                        <td></td>
                                                        <td>Print
                                                        </td>
                                                        <td>:</td>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="txt_Print" Width="100PX" Font-Size="12px">                                  
                                                            </asp:TextBox>
                                                        </td>
                                                        <td></td>
                                                        <td align="right">
                                                            <asp:Button ID="btn_Search" runat="server" Text="Search" CssClass="btnCss" padding="6px 10px" Font-Size="12px" OnClick="btn_Search_Click" />
                                                        </td>
                                                        <td align="right">
                                                            <asp:Button ID="btn_Refress" runat="server" Text="Refresh" CssClass="btnCss" padding="6px 10px" Font-Size="12px" OnClick="btn_Refress_Click" />
                                                        </td>
                                                        <td style="width: 5%"></td>
                                                        <td></td>

                                                        <td style="width: 280px;" align="right" class="none">

                                                            <%--    <asp:UpdatePanel runat="server" ID="update2">
                                                                <Triggers>
                                                                    <asp:PostBackTrigger ControlID="BTN_Excel" />
                                                                </Triggers>
                                                                <ContentTemplate>
                                                                    <asp:Button ID="BTN_Excel" runat="server" Text="Export" Width="78px" padding="6px 10px" Font-Size="12px" />
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>--%>

                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>

                                        </div>
                                    </CommandItemTemplate>
                                    <RowIndicatorColumn>
                                        <HeaderStyle Width="20px"></HeaderStyle>
                                    </RowIndicatorColumn>
                                    <ExpandCollapseColumn>
                                        <HeaderStyle Width="20px"></HeaderStyle>
                                    </ExpandCollapseColumn>
                                    <Columns>
                                        <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select" Visible="false"
                                            EditFormColumnIndex="1" AllowFiltering="false">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="Checked(this,1);" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="CHK_Select" runat="server" />
                                                <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server"></telerik:GridCheckBoxColumnEditor>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Buyer" UniqueName="buyer" DataField="buyer"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Buyer" runat="server" Text='<%#Eval("buyer") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Style " UniqueName="styleNo" DataField="styleNo"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("styleNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Item" UniqueName="Item" DataField="Item"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left" Visible="true">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Item" runat="server" Text='<%#Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Process" UniqueName="Process" DataField="Process"
                                            EditFormColumnIndex="1" ItemStyle-HorizontalAlign="Left">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Process" runat="server" Text='<%#Eval("Process") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="MatReq" HeaderText="Material Requirement" DataField="MatReq" AllowFiltering="false">
                                            <ItemStyle HorizontalAlign="Right" />
                                        </telerik:GridBoundColumn>
                                        <telerik:GridTemplateColumn HeaderText="Req. Raise"
                                            EditFormColumnIndex="1" AllowFiltering="false" ItemStyle-HorizontalAlign="Right">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <a href="#" class="hrefbtnCss" onfocus="return CheckInput();" onclick="ajaxwin=dhtmlwindow.open('ajaxbox2', 'iframe', 'DefaultPopup.aspx?Buyer=<%#Eval("buyer").ToString().Replace('&','/') %>&Item=<%#Eval("Item") %>&Style=<%#Eval("styleNo") %>&Process=<%#Eval("Process") %>&SF_ID=<%#Eval("style_fab_id") %>', 'Requisition Raise', 'width=1100px,height=400px,left=140px,top=140px,resize=0,scrolling=1'); return false"><font color="blue"><%#Eval("ReqRaise") %></font></a>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Req. Balance"
                                            EditFormColumnIndex="1" AllowFiltering="false" ItemStyle-HorizontalAlign="Right">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <%#Eval("ReqBal") %>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="PO Raised"
                                            EditFormColumnIndex="1" AllowFiltering="false" ItemStyle-HorizontalAlign="Right">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                               
                                                <a href="#" class="hrefbtnCss" onfocus="return CheckInput();" onclick="ajaxwin=dhtmlwindow.open('ajaxbox2', 'iframe', '../../../Purchase/Update/FabricFlow_And_DeliveryUpdation/DefaultPopup.aspx?Buyer=<%#Eval("buyer").ToString().Replace('&','/') %>&Item=<%#Eval("Item") %>&Style=<%#Eval("styleNo") %>&Process=<%#Eval("Process") %>', 'PO Raise', 'width=1260px,height=400px,left=80px,top=140px,resize=0,scrolling=1'); return false"><font color="blue"><%#Eval("PORaise") %></font></a>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="PO To Be Made"
                                            EditFormColumnIndex="1" AllowFiltering="false" ItemStyle-HorizontalAlign="Right">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <%#Eval("POToBeMade") %>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Material Received"
                                            EditFormColumnIndex="1" AllowFiltering="false" ItemStyle-HorizontalAlign="Right">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <a href="#" class="hrefbtnCss" onfocus="return CheckInput();" onclick="ajaxwin=dhtmlwindow.open('ajaxbox2', 'iframe', 'MaterialReceived/Default.aspx?Buyer=<%#Eval("buyer").ToString().Replace('&','/') %>&Item=<%#Eval("Item") %>&Style=<%#Eval("styleNo") %>&Process=<%#Eval("Process") %>&SF_ID=<%#Eval("style_fab_id") %>', 'Material Received', 'width=1100px,height=450px,left=140px,top=140px,resize=0,scrolling=1'); return false"><font color="blue"><%#Eval("MatRec") %></font></a>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Material Balance"
                                            EditFormColumnIndex="1" AllowFiltering="false" ItemStyle-HorizontalAlign="Right">
                                            <HeaderStyle Wrap="true" />
                                            <ItemTemplate>
                                                <%#Eval("MatBal") %>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                            <telerik:RadWindowManager ID="RadWindowManager1" runat="server" Modal="True">
                                <Windows>
                                    <telerik:RadWindow ID="windowTnA" runat="server" VisibleOnPageLoad="false" Width="1050px" Height="600px" Behaviors="Close,Maximize,Reload"
                                        VisibleStatusbar="false" Skin="Office2007"
                                        NavigateUrl="DefaultPopup.aspx">
                                    </telerik:RadWindow>
                                </Windows>
                            </telerik:RadWindowManager>

                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </center>
</asp:Content>

