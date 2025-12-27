<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_Budgeting_ConsolidateBudgeting" Codebehind="ConsolidateBudgeting.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../../../TandAapproval/css/office2007.css" rel="stylesheet" />

<script language="JavaScript" type="text/javascript">

    function checkNumeric(control) {
        if (isNaN(control.value)) {
            alert('Please enter  numeric/decimal value.');
            control.value = "0";
            control.focus();

        }

    }

    var digitsOnly = /[1234567890]/g;
    var integerOnly = /[0-9\.]/g;
    var alphaOnly = /[A-Za-z]/g;
    var usernameOnly = /[0-9A-Za-z\._-]/g;

    function restrictInput(myfield, e, restrictionType, checkdot) {
        if (!e) var e = window.event
        if (e.keyCode) code = e.keyCode;
        else if (e.which) code = e.which;
        var character = String.fromCharCode(code);

        if (myfield.value == "" && code == 46) { this.blur(); return false; }

        // if user pressed esc... remove focus from field...
        if (code == 27 || code == 36 || code == 37 || code == 38 || code == 40) { this.blur(); return false; }

        // ignore if the user presses other keys
        // strange because code: 39 is the down key AND ' key...
        // and DEL also equals .
        if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
            if (character.match(restrictionType)) {
                if (checkdot == "checkdot") {
                    return !isNaN(myfield.value.toString() + character);
                } else {
                    return true;
                }
            } else {
                return false;
            }
        }
    }


    function RadProdSum(rowindex) {
        var masterTable = $find("<%= gv_ProdCost.ClientID %>").get_masterTableView();
        //var txt_Cost = masterTable.get_dataItems()[rowindex].findElement('txt_Cost');

        var Rows = masterTable.get_dataItems();
        var sum = 0;

        for (var i = 0; i < Rows.length; i++) {
            var row = Rows[i];
            var txt_Cost = row.findElement("txt_Cost");
            sum = sum + (parseFloat((txt_Cost.value == "" ? "0" : txt_Cost.value)));
        }

        var txt_Production = document.getElementById("<%=txt_Production.ClientID%>")
        txt_Production.value = sum.toFixed(2);

    }

    function RadOtherSum(rowindex) {
        var masterTable = $find("<%= gv_OtherCost.ClientID %>").get_masterTableView();
        //var txt_Cost = masterTable.get_dataItems()[rowindex].findElement('txt_Cost');

        var Rows = masterTable.get_dataItems();
        var sum = 0;

        for (var i = 0; i < Rows.length; i++) {
            var row = Rows[i];
            var txt_Cost = row.findElement("txt_Cost");
            sum = sum + (parseFloat((txt_Cost.value == "" ? "0" : txt_Cost.value)));
        }

        var txt_Others = document.getElementById("<%=txt_Others.ClientID%>")
        txt_Others.value = sum.toFixed(2);

    }

    function RadFabSum(rowindex) {
        var masterTable = $find("<%= gv_GropFabBudgeting.ClientID %>").get_masterTableView();
            //var txt_Cost = masterTable.get_dataItems()[rowindex].findElement('txt_Cost');

            var Rows = masterTable.get_dataItems();
            var sum = 0;

            for (var i = 0; i < Rows.length; i++) {
                var row = Rows[i];
                var txt_Cost = row.findElement("txt_Cost");
                sum = sum + (parseFloat((txt_Cost.value == "" ? "0" : txt_Cost.value)));
            }

            var txt_Fabric = document.getElementById("<%=txt_Fabric.ClientID%>")
     txt_Fabric.value = sum.toFixed(2);

 }

 function RadAccSum(rowindex) {
     var masterTable = $find("<%= gv_GropAccBudgeting.ClientID %>").get_masterTableView();
            //var txt_Cost = masterTable.get_dataItems()[rowindex].findElement('txt_Cost');

            var Rows = masterTable.get_dataItems();
            var sum = 0;

            for (var i = 0; i < Rows.length; i++) {
                var row = Rows[i];
                var txt_Cost = row.findElement("txt_Cost");
                sum = sum + (parseFloat((txt_Cost.value == "" ? "0" : txt_Cost.value)));
            }

            var txt_Accessory = document.getElementById("<%=txt_Accessory.ClientID%>")
     txt_Accessory.value = sum.toFixed();

 }

 function Sum_ProductionCost() {
     var table = document.getElementById("<%=gv_ProdCost.ClientID%>")
            var sum = "0";
            if (table.rows.length > 0) {
                for (var i = 1; i < table.rows.length; i++) {
                    var inputs = table.rows[i].getElementsByTagName("input");
                    for (var j = 0; j < inputs.length; j++)
                        if (inputs[j].id.indexOf("txt_Cost") > -1) {
                            if (isNaN(inputs[j].value)) {
                                inputs[j].value = "0";
                            }
                            if (inputs[j].value.trim() != "") {
                                sum = parseFloat(sum) + parseFloat(inputs[j].value);
                            }
                        }
                }
            }
            var txt_Production = document.getElementById("<%=txt_Production.ClientID%>")
        txt_Production.value = sum;
            // Sum_BudgetCosts(1);

    }
    function Sum_OtherCost() {
        var table = document.getElementById("<%=gv_OtherCost.ClientID%>")
        var sum = "0";
        if (table.rows.length > 0) {
            for (var i = 1; i < table.rows.length; i++) {
                var inputs = table.rows[i].getElementsByTagName("input");
                for (var j = 0; j < inputs.length; j++)
                    if (inputs[j].id.indexOf("txt_Cost") > -1) {
                        if (isNaN(inputs[j].value)) {
                            inputs[j].value = "0";
                        }
                        if (inputs[j].value.trim() != "") {
                            sum = parseFloat(sum) + parseFloat(inputs[j].value);
                        }
                    }
            }
        }
        var txt_Others = document.getElementById("<%=txt_Others.ClientID%>")
        txt_Others.value = sum;

        //Sum_BudgetCosts(2);
    }

    function Sum_BudgetCosts(val) {
        var txt_Fabric = document.getElementById("<%=txt_Fabric.ClientID%>")
        var txt_Accessory = document.getElementById("<%=txt_Accessory.ClientID%>")
        var txt_Production = document.getElementById("<%=txt_Production.ClientID%>")
        var txt_Others = document.getElementById("<%=txt_Others.ClientID%>")
        var txt_Total = document.getElementById("<%=txt_Total.ClientID%>")

        //if (isNaN(txt_Fabric.value)) {
        //    txt_Fabric.value = "0";
        //}
        //if (isNaN(txt_Accessory.value)) { txt_Accessory.value = "0"; }
        //if (isNaN(txt_Production.value)) { txt_Production.value = "0"; }
        //if (isNaN(txt_Others.value)) { txt_Others.value = "0"; }

        txt_Total.value = parseFloat((txt_Fabric.value == "" ? "0" : txt_Fabric.value)) + parseFloat((txt_Accessory.value == "" ? "0" : txt_Accessory.value)) + parseFloat((txt_Production.value == "" ? "0" : txt_Production.value)) + parseFloat((txt_Others.value == "" ? "0" : txt_Others.value));


    }
    function ShowProdCost(id) {
        var PnlGvProdCost = document.getElementById("<%=Panel_gvProdCost.ClientID%>");
        var Panel_gvOtherCost = document.getElementById("<%=Panel_gvOtherCost.ClientID%>");
        var PnlGroupAccBudgeting = document.getElementById("<%=PnlGroupAccBudgeting.ClientID%>");
        var PnlGroupFabBudgeting = document.getElementById("<%=PnlGroupFabBudgeting.ClientID%>");

        if (id == 1) {
            PnlGroupFabBudgeting.className = "Show";
            PnlGroupAccBudgeting.className = "Hide";
            PnlGvProdCost.className = "Hide";
            Panel_gvOtherCost.className = "Hide";

        }

        else if (id == 2) {
            PnlGroupFabBudgeting.className = "Hide";
            PnlGroupAccBudgeting.className = "Show";
            PnlGvProdCost.className = "Hide";
            Panel_gvOtherCost.className = "Hide";

        }


        else if (id == 3) {
            PnlGroupFabBudgeting.className = "Hide";
            PnlGroupAccBudgeting.className = "Hide";
            PnlGvProdCost.className = "Show";
            Panel_gvOtherCost.className = "Hide";

        }

        else if (id == 4) {
            PnlGroupFabBudgeting.className = "Hide";
            PnlGroupAccBudgeting.className = "Hide";
            PnlGvProdCost.className = "Hide";
            Panel_gvOtherCost.className = "Show";

        }
    }

    function ShowOtherCost() {
        var Panel_gvOtherCost = document.getElementById("<%=Panel_gvOtherCost.ClientID%>");
        var PnlGvProdCost = document.getElementById("<%=Panel_gvProdCost.ClientID%>");
        if (Panel_gvOtherCost.className == "Hide") {
            Panel_gvOtherCost.className = "Show";
            PnlGvProdCost.className = "Hide";
        }


    }

    function SaveValidation() {
        var txt_Fabric = document.getElementById("<%=txt_Fabric.ClientID%>")
        var txt_Accessory = document.getElementById("<%=txt_Accessory.ClientID%>")
        var txt_Production = document.getElementById("<%=txt_Production.ClientID%>")
        var txt_Others = document.getElementById("<%=txt_Others.ClientID%>")
        var txt_Total = document.getElementById("<%=txt_Total.ClientID%>")
        if (txt_Fabric.value == "") {
            alert("Enter Fabric Cost");
            return false;
        }
        if (txt_Accessory.value == "") {
            alert("Enter Accessory Cost");
            return false;
        }

        if (txt_Production.value == "") {
            alert("Enter Production Cost");
            return false;
        }

        if (txt_Others.value == "") {
            alert("Enter Other Cost");
            return false;
        }
    }

    function OpenBudgetingAccessory() {
        var HKey_Number = document.getElementById("HKey_Number");

        window.open('Budgeting.aspx?Type=A&KeyNo=' + HKey_Number.value, 'popup_windowBudgeting', 'width=1220,height=680,left=150,top=100,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');

    }
    function OpenBudgetingFabric() {
        var HKey_Number = document.getElementById("HKey_Number");

        window.open('Budgeting.aspx?Type=F&KeyNo=' + HKey_Number.value, 'popup_windowBudgeting', 'width=1220,height=680,left=150,top=100,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');

    }
</script>

<style type="text/css">
    .btnCssPage {
        font: bold 11px Arial, Helvetica, sans-serif;
        color: #FFFFFF;
        text-align: center;
        width: 80px;
        height: 30px;
        cursor: pointer;
        background: url(../../../images/btn1.png) 0px 0px no-repeat;
    }

    .auto-style1 {
        font-weight: bold;
        text-align: left;
        color: Gray;
        Font-Size: Medium;
        height: 23px;
    }

    .tdStyle {
        font-weight: bold;
        text-align: left;
        width: 200px;
        color: Gray;
        Font-Size: Medium;
    }

    .auto-style2 {
        height: 23px;
    }


    .input_Numeric {
        text-align: right;
        /*width: 80px;
        height: 30px;*/
    }

    .Hide {
        display: none;
    }

    .Show {
        display: normal;
    }

    .LnkLabel {
        /*background-color: #E4F5F8;
        border: 1px solid #C0DEED;*/
        text-decoration: none !important;
        color: blue;
    }
</style>

<style type="text/css">
    .rgview table {
        border-collapse: collapse;
        background: Gray;
        height: 300px;
    }

    .rgview th, .rgview td {
        padding: 10px 8px;
    }

    .rgview th {
        height: 3px;
        background-color: #ccc;
        color: #fff;
        border: 1px solid black;
    }

        .rgview th a {
            color: #fff;
            text-decoration: none;
            border: 1px solid #ffffff;
        }

    .rgview tr {
        height: 8px;
    }

        .rgview tr:hover {
            background: #d8e4bc;
        }

    .rgview td {
        border: 1px solid Gray;
        font-size: 12px;
        color: black;
    }

    .rgview pager {
        padding-left: 95%;
        text-align: right;
    }

    .dataTables_paginate {
        margin-top: 15px;
        position: absolute;
        text-align: right !important;
        left: 50%;
        color: red !important;
    }
</style>
<div id="div" runat="server" style="text-align: left; height: 360px">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <center>
        <asp:HiddenField ID="HKey_Number" runat="server" />
        <asp:HiddenField ID="HCompcode" runat="server" />
        <asp:HiddenField ID="HLoginUserName" runat="server" />
        <asp:HiddenField ID="HCompName" runat="server" />

        
                             <table>
                                 <tr><td align="right" style="padding-right:20px">
                                      <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="btnCssPage" OnClick="BtnSave_Click" OnClientClick="return SaveValidation();"  />                             
                                     </td></tr>
                                 <tr><td>
                        <table>
                                    <tr>
                                        <td valign="top">
                                            <table>
                                                <tr>
                                                    <td colspan="3" class="auto-style1" style="color: black">Budgeting</td>

                                                </tr>
                                                <tr>
                                                    <td colspan="3"></td>
                                                </tr>

                                                                                                <tr>
                                                    <td class="auto-style1" colspan="3">
                                                        <asp:RadioButtonList ID="BudgtingType" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem Text="Actual" Value="0" Selected="True"></asp:ListItem>
                                                            <asp:ListItem Text="Approx" Value="1"></asp:ListItem>
                                                        </asp:RadioButtonList>  

                                           
                                                        &nbsp;</td>
                                                </tr>

                                                <tr>
                                                    <td class="auto-style1">
                                                                 <%--  <a  onclick="return OpenBudgetingFabric();" class="LnkLabel">Fabric</a>--%>
                                                               <a  onclick="return  ShowProdCost(1);" class="LnkLabel">Fabric</a>
                                                     <%--   <asp:Label ID="lnkbtn_Fabric" runat="server" Text="Fabric" ForeColor="Gray"></asp:Label>--%>
                                                        <span style="color: red">*</span></td>
                                                    <td class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                     <asp:TextBox ID="txt_Fabric" runat="server" CssClass="input_Numeric" OnChange="Sum_BudgetCosts(0);" onkeypress="return restrictInput(this, event, integerOnly);" onclick="return  ShowProdCost(1);"   MaxLength="10" TabIndex="1" onfocus="this.select();">                                  
                                                        </asp:TextBox>
                                                     

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style1">
                                                           <a  onclick="return  ShowProdCost(2);" class="LnkLabel">Accessory</a>
                                                             <%--<a  onclick="return OpenBudgetingAccessory();" class="LnkLabel">Accessory</a>--%>
                                                <%--    <asp:LinkButton ID="lnkbtn_Accessory" runat="server" ForeColor="Gray" Text="Accessory" OnClientClick="OpenBudgetingAccessory();"></asp:LinkButton>--%>
                                                            <%--<asp:Label ID="lnkbtn_Accessory" runat="server" ForeColor="Gray" Text="Accessory"></asp:Label>--%>
                                                        <span style="color: red">*</span></td>
                                                    <td class="auto-style2"></td>
                                                    <td class="auto-style2">
                                                        <asp:TextBox ID="txt_Accessory" runat="server" CssClass="input_Numeric" OnChange="Sum_BudgetCosts(0);" onkeypress="return restrictInput(this, event, integerOnly);" onclick="return  ShowProdCost(2);"  MaxLength="10" TabIndex="2">                                  
                                                        </asp:TextBox>
                                                          
                                                        
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr> 
                                                <tr>
                                                    <td class="auto-style1">
                                                        <a  onclick="return  ShowProdCost(3);" class="LnkLabel">Production</a>
                                             
                                                        <span style="color: red">*</span></td>
                                                    <td class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                        <asp:TextBox ID="txt_Production" runat="server" AutoPostBack="false" CssClass="input_Numeric" OnChange="Sum_BudgetCosts(0);" onkeypress="return restrictInput(this, event, integerOnly);" onclick="return  ShowProdCost(3);" MaxLength="10" TabIndex ="3" ></asp:TextBox>
                                                        
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style1">
                                                              <a  onclick="return  ShowProdCost(4);" class="LnkLabel">Others</a>
                                                        <%--<a  onclick="return ShowOtherCost();" class="LnkLabel">Others</a>--%>

                                                       
                                                        <span style="color: red">*</span></td>
                                                    <td class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                        <asp:TextBox ID="txt_Others" runat="server" AutoPostBack="false" CssClass="input_Numeric" OnChange="Sum_BudgetCosts(0);" onkeypress="return restrictInput(this, event, integerOnly);" onclick="return  ShowProdCost(4);"  MaxLength="10" TabIndex="4" onfocus="this.select();"></asp:TextBox>
                                                        
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style1">
                                                      
                                                        <asp:Label ID="lnkbtn_Total" runat="server" Font-Underline="false"  Text="Total"></asp:Label>
                                                    </td>
                                                    <td class="auto-style2">:</td>
                                                    <td class="auto-style2">
                                                        <asp:TextBox ID="txt_Total" runat="server" CssClass="input_Numeric"  MaxLength="10" Enabled="false">                                  
                                                        </asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>



                                        </td>
                                        <td style="width: 40px">
                                            
                                        </td>
                                        <td style="vertical-align:top;padding-top:50px">
                                            <asp:Panel ID="Panel_gvProdCost" runat="server" HorizontalAlign="Left" Width="300px" Height="400px"  ScrollBars="None" CssClass="Hide">
                                              <%--  <span class="tdStyle" style="font-family: Calibri; color: black">Production Cost Breakup</span>--%>
                                                 
                                                   <telerik:RadGrid ID="gv_ProdCost" runat="server"  Width="300px" AutoGenerateColumns="False" 
                       Skin="Office2007" AllowSorting="true" MasterTableView-AllowSorting="true"
                        PageSize="12" AllowPaging="false" OnItemCreated="gv_ProdCost_ItemCreated">
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderStyle Font-Bold="true" />
                        <GroupingSettings CaseSensitive="false" />

                        <MasterTableView>
                            <Columns>
                                <telerik:GridTemplateColumn ItemStyle-Width="20px"  HeaderText="S.No.">
                                    <ItemTemplate>
                                         <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataSetIndex + 1 %>"></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                  <telerik:GridTemplateColumn ItemStyle-Width="200px" HeaderText="Type">
                                    <ItemTemplate>
                                   <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                                                                &nbsp;&nbsp;
                                  
                                <asp:Label ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                  <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Cost">
                                    <ItemTemplate>
                                     
                                          <asp:TextBox ID="txt_Cost" runat="server" Style="text-align: right" onkeypress="return restrictInput(this, event, integerOnly);" Width="65px" Height="12px" MaxLength="10" Text='<%#Eval("Rate") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                </Columns></MasterTableView></telerik:RadGrid>                                   
                                              <%--  <asp:GridView ID="gv_ProdCost" runat="server" AutoGenerateColumns="false" Width="417px" CssClass="rgview">
                                                    <HeaderStyle  Font-Names="Calibri" Font-Size="Medium" ForeColor="Gray" />
                                                    <RowStyle Font-Names="Calibri" Font-Size="Medium" ForeColor="Gray" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText="&nbsp;&nbsp;  S. No." ItemStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                &nbsp;&nbsp;
                                                                <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText=" &nbsp;&nbsp; Type" ItemStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                                                                &nbsp;&nbsp;
                                                                <asp:Label ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Right" HeaderText="  Cost&nbsp;&nbsp;" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="65px">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txt_Cost" runat="server" Style="text-align: right" OnChange="Sum_ProductionCost();" onkeypress="return restrictInput(this, event, integerOnly);" Width="65px" Height="12px" MaxLength="10" Text='<%#Eval("Rate") %>'></asp:TextBox>

                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>--%>
                                            </asp:Panel>
                                            <asp:Panel ID="Panel_gvOtherCost" runat="server" HorizontalAlign="Left"  Width="300px" CssClass="Hide">
                                   <%--             <span class="tdStyle" style="font-family: Calibri; color: black">Other Cost Breakup</span>--%>
                                                <br />
                                                <br />

                                                                            <telerik:RadGrid ID="gv_OtherCost" runat="server"  Width="300px" AutoGenerateColumns="False" 
                       Skin="Office2007" AllowSorting="true" MasterTableView-AllowSorting="true"
                        PageSize="12" AllowPaging="false"  OnItemCreated="gv_OtherCost_ItemCreated">
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderStyle Font-Bold="true" />
                        <GroupingSettings CaseSensitive="false" />

                        <MasterTableView>
                            <Columns>
                                <telerik:GridTemplateColumn ItemStyle-Width="20px" HeaderText="S.No.">
                                    <ItemTemplate>
                                         <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataSetIndex + 1 %>"></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                  <telerik:GridTemplateColumn ItemStyle-Width="200px" HeaderText="Type">
                                    <ItemTemplate>
                                   <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                                                                &nbsp;&nbsp;
                                <asp:Label ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                  <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Cost">
                                    <ItemTemplate>
                                          <asp:TextBox ID="txt_Cost" runat="server" Style="text-align: right" OnChange="Sum_OtherCost();" onkeypress="return restrictInput(this, event, integerOnly);" Width="65px" Height="12px" MaxLength="10" Text='<%#Eval("Rate") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                </Columns></MasterTableView></telerik:RadGrid>   

                                              <%--  <asp:GridView ID="gv_OtherCost" runat="server" AutoGenerateColumns="false" Width="417px" CssClass="RadGrid_Office2007">
                                                    <HeaderStyle  Font-Names="Calibri" Font-Size="12" ForeColor="Gray" HorizontalAlign="Left" />
                                                    <RowStyle Font-Names="Calibri" Font-Size="12" ForeColor="Gray" HorizontalAlign="Left" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText=" &nbsp;&nbsp; S. No." ItemStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                &nbsp;&nbsp;
                                                                <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText="&nbsp;&nbsp;  Type" ItemStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>

                                                                &nbsp;&nbsp;<asp:Label ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Right" HeaderText="Cost&nbsp;&nbsp;" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="65px">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txt_Cost" runat="server" OnChange="Sum_OtherCost();" onkeypress="return restrictInput(this, event, integerOnly);" Style="text-align: right" Width="65px" MaxLength="10" Text='<%#Eval("Rate") %>'> </asp:TextBox>

                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>--%>
                                            </asp:Panel>
                                            <asp:Panel ID="PnlGroupAccBudgeting" runat="server" HorizontalAlign="Left"  Width="300px" CssClass="Hide">
         
                                                <br />
                                                <br />

                                                                                                       <telerik:RadGrid ID="gv_GropAccBudgeting" runat="server"  Width="300px" AutoGenerateColumns="False" 
                       Skin="Office2007" AllowSorting="true" MasterTableView-AllowSorting="true"
                        PageSize="12" AllowPaging="false" OnItemCreated="gv_GropAccBudgeting_ItemCreated">
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderStyle Font-Bold="true" />
                        <GroupingSettings CaseSensitive="false" />
                        <ClientSettings ClientEvents-OnRowClick="OpenBudgetingAccessory"></ClientSettings>
                        <MasterTableView>
                            <Columns>
                                <telerik:GridTemplateColumn ItemStyle-Width="20px" HeaderText="S.No.">
                                    <ItemTemplate>
                                         <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataSetIndex + 1 %>"></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                  <telerik:GridTemplateColumn ItemStyle-Width="200px" HeaderText="Type">
                                    <ItemTemplate>
                                   <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                                                                &nbsp;&nbsp;     
                                <asp:LinkButton ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                  <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Cost">
                                    <ItemTemplate>
                                          <asp:TextBox ID="txt_Cost" runat="server" Style="text-align: right" OnChange="Sum_OtherCost();" onkeypress="return restrictInput(this, event, integerOnly);" Width="65px"  MaxLength="10" Text='<%#Eval("Rate") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                </Columns></MasterTableView></telerik:RadGrid>   

                                               <%-- <asp:GridView ID="gv_GropAccBudgeting" runat="server" AutoGenerateColumns="false" Width="417px" CssClass="rgview" OnRowDataBound="gv_GropAccBudgeting_RowDataBound">
                                                    <HeaderStyle  Font-Names="Calibri" Font-Size="12" ForeColor="Gray" HorizontalAlign="Left" />
                                                    <RowStyle Font-Names="Calibri" Font-Size="12" ForeColor="Gray" HorizontalAlign="Left" />
                                                    
                                                    <Columns>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText=" &nbsp;&nbsp; S. No." ItemStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                &nbsp;&nbsp;
                                                                <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText="&nbsp;&nbsp;  Type" ItemStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>

                                                                &nbsp;&nbsp;<asp:Label ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Right" HeaderText="Cost&nbsp;&nbsp;" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="65px">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txt_Cost" runat="server" OnChange="Sum_OtherCost();" onkeypress="return restrictInput(this, event, integerOnly);" Style="text-align: right" Width="65px" MaxLength="10" Text='<%#Eval("Rate") %>'> </asp:TextBox>

                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>--%>
                                            </asp:Panel>
                                            <asp:Panel ID="PnlGroupFabBudgeting" runat="server" HorizontalAlign="Left"  Width="300px" CssClass="Hide">
 
                                                <br />
                                                <br />
       <telerik:RadGrid ID="gv_GropFabBudgeting" runat="server"  Width="300px" AutoGenerateColumns="False" 
                       Skin="Office2007" AllowSorting="true" MasterTableView-AllowSorting="true"
                        PageSize="12" AllowPaging="false" OnItemCreated="gv_GropFabBudgeting_ItemCreated">
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderStyle Font-Bold="true" />
                      <%--<ClientSettings ClientEvents-OnRowClick="OpenBudgetingFabric"></ClientSettings>--%>
                        <GroupingSettings CaseSensitive="false" />

                        <MasterTableView>
                            <Columns>
                                <telerik:GridTemplateColumn ItemStyle-Width="20px" HeaderText="S.No.">
                                    <ItemTemplate>
                                         <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataSetIndex + 1 %>"></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                  <telerik:GridTemplateColumn ItemStyle-Width="200px" HeaderText="Type">
                                    <ItemTemplate>
                                   <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>
                             &nbsp;&nbsp;
                                              
                                <asp:LinkButton ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                  <telerik:GridTemplateColumn ItemStyle-Width="80px" HeaderText="Cost">
                                    <ItemTemplate>
                                          <asp:TextBox ID="txt_Cost" runat="server" Style="text-align: right" OnChange="Sum_OtherCost();" onkeypress="return restrictInput(this, event, integerOnly);" Width="65px" Height="12px" MaxLength="10" Text='<%#Eval("Rate") %>'></asp:TextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                </Columns></MasterTableView></telerik:RadGrid> 

                                                <%--<asp:GridView ID="gv_GropFabBudgeting" runat="server" AutoGenerateColumns="false" Width="417px" CssClass="rgview">
                                                    <HeaderStyle  Font-Names="Calibri" Font-Size="12" ForeColor="Gray" HorizontalAlign="Left" />
                                                    <RowStyle Font-Names="Calibri" Font-Size="12" ForeColor="Gray" HorizontalAlign="Left" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText=" &nbsp;&nbsp; S. No." ItemStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                &nbsp;&nbsp;
                                                                <asp:Label ID="lbl_SNo" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderText="&nbsp;&nbsp;  Type" ItemStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("ID") %>' Visible="false"></asp:Label>

                                                                &nbsp;&nbsp;<asp:Label ID="lbl_Type" runat="server" Text='<%#Eval("Accessory") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Right" HeaderText="Cost&nbsp;&nbsp;" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="65px">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txt_Cost" runat="server" OnChange="Sum_OtherCost();" onkeypress="return restrictInput(this, event, integerOnly);" Style="text-align: right" Width="65px" MaxLength="10" Text='<%#Eval("Rate") %>'> </asp:TextBox>

                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>--%>
                                            </asp:Panel>
                                        </td>


                                    </tr>
                                </table>

                                 </td></tr></table>          
                            </center>
</div>
