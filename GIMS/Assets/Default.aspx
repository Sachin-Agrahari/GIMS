<%@ Page Language="C#" AutoEventWireup="true" Inherits="Assets_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Src="ViewSketch.ascx" TagName="ViewSketch" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            font-size: small;
            text-align: left;
        }

        .auto-style4 {
            font-size: small;
        }

        .auto-style5 {
            text-align: right;
        }

        .auto-style6 {
            width: 71px;
        }

        .auto-style7 {
            width: 82px;
        }

        .auto-style8 {
            width: 106px;
        }

        .auto-style9 {
            text-align: left;
        }
    </style>


</head>
<body>
    <form id="form1" runat="server">

        <script type="text/javascript">
            function onCheckBoxClick(chk, Val) {
                var combo;
                if (Val == 1) {
                    var combo = $find("<%= DDL_Make.ClientID %>");
            } else if (Val == 2) {
                var combo = $find("<%= ddl_BillSrno.ClientID %>");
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
            var combo = $find("<%= DDL_Make.ClientID %>");
    }
    else if (Val == 2) {
        var combo = $find("<%= ddl_BillSrno.ClientID %>");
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
        </script>

        <div>

            <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
            <table style="width: 100%;">
                <tr>
                    <td class="auto-style4">
                        <table style="width: 100%;">
                            <tr>
                                <td class="auto-style6"><span class="auto-style1">Premises :</span></td>
                                <td>
                                    <asp:DropDownList ID="ddl_Premises" runat="server" CssClass="auto-style1" AppendDataBoundItems="True" Width="100px">
                                    </asp:DropDownList>
                                </td>
                                <td class="auto-style6"><span class="auto-style1">Host Name :</span></td>
                                <td>
                                    <asp:DropDownList ID="ddl_HostName" runat="server" CssClass="auto-style1" AppendDataBoundItems="True" Width="150px">
                                    </asp:DropDownList>
                                </td>
                                <td class="auto-style7">License Type</td>
                                <td>
                                    <asp:DropDownList ID="DDL_ALicenseType" runat="server" Width="120px">
                                        <asp:ListItem></asp:ListItem>
                                        <asp:ListItem>OEM</asp:ListItem>
                                        <asp:ListItem>PAPER</asp:ListItem>
                                        <asp:ListItem>RETAIL</asp:ListItem>
                                        <asp:ListItem>VOL</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td class="auto-style8"><span class="auto-style1">CPU Asset Code :
                                </span>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddl_cpuasset" runat="server" CssClass="auto-style1" AppendDataBoundItems="True" Width="100px">
                                    </asp:DropDownList>
                                </td>

                                <td class="auto-style8"><span class="auto-style1">Bill Srno :
                                </span>
                                </td>
                                <td>
                                    <div style="width: 100px">
                                        <telerik:RadComboBox ID="ddl_BillSrno" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true"
                                            AllowCustomText="true" Width="100px" SkinID="ChooseClientPart"
                                            Skin="Office2007" ZIndex="1111111111">
                                            <HeaderTemplate>
                                                <div onclick="StopPropagation(event)" class="combo-item-template">
                                                    <asp:CheckBox runat="server" ID="Header_cbxItem" Checked="false" onclick="onHeaderCheckBoxClick(this,2)" />
                                                    <asp:Label runat="server" ID="lbl" AssociatedControlID="Header_cbxItem"> 
                                                             Select All
                                                    </asp:Label>
                                                </div>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <div onclick="StopPropagation(event)" class="combo-item-template">
                                                    <asp:CheckBox runat="server" ID="cbxItem" Checked="false" onclick="onCheckBoxClick(this,2)" />
                                                    <asp:Label runat="server" ID="lblItem" AssociatedControlID="cbxItem">
                                                        <%# Eval("Billed_Sr_no") %> 
                                                    </asp:Label>
                                                </div>
                                            </ItemTemplate>
                                            <CollapseAnimation Duration="200" Type="OutQuint" />
                                        </telerik:RadComboBox>
                                    </div>
                                </td>

                            </tr>
                            <tr>
                                <td class="auto-style9">&nbsp;MAKE : </td>
                                <td>
                                    <%# Eval("Billed_Sr_no") %>
                                    <div style="width: 100px">
                                        <telerik:RadComboBox ID="DDL_Make" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true"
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
                                                        <%# Eval("MAKE") %> 
                                                    </asp:Label>
                                                </div>
                                            </ItemTemplate>
                                            <CollapseAnimation Duration="200" Type="OutQuint" />
                                        </telerik:RadComboBox>
                                    </div>
                                </td>
                                <td class="auto-style6">Model : </td>
                                <td>
                                    <asp:DropDownList ID="DDL_Model" runat="server" CssClass="auto-style1" AppendDataBoundItems="True" Width="150px">
                                    </asp:DropDownList></td>
                                <td class="auto-style7">Billed OS : </td>
                                <td>
                                    <asp:DropDownList ID="DDL_BilledOs" runat="server" CssClass="auto-style1" AppendDataBoundItems="True" Width="120px" AutoPostBack="True" OnSelectedIndexChanged="DDL_BilledOs_SelectedIndexChanged">
                                    </asp:DropDownList></td>
                                <td class="auto-style8">Machine Type : </td>
                                <td>
                                    <asp:DropDownList ID="DDL_MachineType" runat="server" Width="100px">
                                        <asp:ListItem></asp:ListItem>
                                        <asp:ListItem Value="C">Desktop</asp:ListItem>
                                        <asp:ListItem Value="L">LapTop</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>Bill Vendor</td>
                                <td>
                                    <asp:DropDownList ID="ddl_BillVendor" runat="server" CssClass="auto-style1" AppendDataBoundItems="True" Width="150px">
                                    </asp:DropDownList></td>
                            </tr>
                            <tr>
                                 <td class="auto-style8">Asset Code : </td>
                                <td class="auto-style5">
                                    <asp:TextBox ID="txtAssetCode" runat="server" />
                                </td>
                                <td class="auto-style5" colspan="7">


                                    <asp:CheckBox ID="ChkScrap" runat="server" Text="Scrap" CssClass="auto-style1" />


                                    <asp:RadioButton ID="ChkActDamaged" runat="server" GroupName="a" Text="Actual Damaged" CssClass="auto-style1" />

                                    <asp:RadioButton ID="ChkAll" runat="server" GroupName="a" Text="All" CssClass="auto-style1" Checked="True" />

                                    <asp:RadioButton ID="ChkAttached" runat="server" GroupName="a" Text="Attached" CssClass="auto-style1" />
                                    <span class="auto-style1">&nbsp;&nbsp;
                                    </span>
                                    <asp:RadioButton ID="ChkUnAttached" runat="server" GroupName="a" Text="Un-Attached" CssClass="auto-style1" />
                                    <span class="auto-style1">&nbsp;
                                    </span>
                                    <asp:RadioButton ID="ChkDamaged" runat="server" GroupName="a" Text="Damaged" CssClass="auto-style1" />

                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Count :&nbsp;
                    <asp:Label ID="lblCount" runat="server"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                                <td>

                                    <asp:Button ID="BtnView" runat="server" OnClick="BtnView_Click" Text="View" Width="53px" />
                                    <asp:Button ID="BtnExport" runat="server" OnClick="BtnExport_Click" Text="Export" Width="53px" />
                                    <asp:CheckBox ID="ChkWithTag" runat="server" Text="WithTag" Visible="false" />
                                    <asp:DropDownList ID="ddl_tag" runat="server">
                                        <asp:ListItem Text="Tag Only" Value="Tag Only"></asp:ListItem>
                                        <asp:ListItem Text="With Tag" Value="With Tag"></asp:ListItem>
                                        <asp:ListItem Text="Bill Only" Value="Bill Only"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:Button ID="BtnExportPDF" runat="server" Text="Bill To PDF" Width="90px" OnClick="BtnExportPDF_Click" />
                                    <asp:Button ID="BtnUpdateRecord" runat="server" OnClick="BtnUpdateRecord_Click" Text="Update Record" Width="100px" />


                                </td>
                            </tr>
                        </table>
                    </td>

                </tr>
                <tr>
                    <td>
                        <uc1:ViewSketch ID="ViewSketch1" runat="server" />
                        <br />
                        <asp:GridView ID="GridView1" runat="server" Visible="False">
                        </asp:GridView>
                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
