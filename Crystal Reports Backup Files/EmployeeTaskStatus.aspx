<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_EmployeeTaskStatus" StylesheetTheme="SkinBuyer_Order"  Codebehind="EmployeeTaskStatus.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .Display {
            display: none;
          
        }
         .Label
               {
             font-family:Calibri; font-size:12px; font-weight:bold;
               }
        .auto-style1 {
            width: 1090px;
        }
        .auto-style2 {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            width: 128px;
        }
        .auto-style3 {
            width: 10px;
        }
        .auto-style4 {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            width: 85px;
        }
        .auto-style5 {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            width: 134px;
        }
        .auto-style6 {
            width: 11px;
        }
        .auto-style7 {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            width: 133px;
        }
        .auto-style8 {
            width: 50px;
        }
        .auto-style9 {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            width: 82px;
        }
        .auto-style10 {
            font-family: Calibri;
            font-size: 12px;
            font-weight: bold;
            width: 79px;
        }
        .auto-style11 {
            width: 128px;
        }
        .auto-style12 {
            width: 85px;
        }
        .auto-style13 {
            width: 134px;
        }
        .auto-style14 {
            width: 133px;
        }
        .auto-style15 {
            width: 82px;
        }
        .auto-style16 {
            width: 79px;
        }
        .auto-style17 {
            width: 42px;
        }
    </style>
    <link href="../Buyer_Order_Style.css" rel="stylesheet" />
</head>
<script type="text/javascript">
    function CloseAndRebindFab(args) {
        //alert(GetRadWindow());
        GetRadWindow().BrowserWindow.refreshGridFab(args);
        GetRadWindow().close();
    }
</script>


<body>
    <form id="form1" runat="server">
        <center>
        <div style="width: 1050px; text-align:center">
            <B>WIP </B>
        </div>
        <div style="width: 1050px">
            <div style="text-align: right; width: 1020px">
                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">                    
                 </asp:ToolkitScriptManager> 
Task Date:
                <asp:TextBox ID="txtDate" runat="server"  AutoPostBack="true" Width="80px" OnTextChanged="txtDate_TextChanged" SkinID="T_Apply"></asp:TextBox>
                                <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txtDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>

                <asp:Button ID="BtnClose" runat="server" Text="Close" OnClientClick="CloseAndRebindFab(this);" />
                <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" /><br />
            <table  style="float:right">
                <tr>
                 <td><asp:LinkButton ID="lbl_Main" runat="server" CssClass="Label" Text="Go To Main View" OnClick="lbl_Main_Click"></asp:LinkButton></td><td></td>    <td><asp:LinkButton runat="server" Text="Updated Procedures" ID="lbl_Updated" CssClass="Label" OnClick="lbl_Updated_Click"></asp:LinkButton></td><td></td><td><asp:LinkButton ID="lbl_all" runat="server" Text="All Procedures" CssClass="Label" OnClick="lbl_all_Click"></asp:LinkButton></td>
                </tr>
            </table>   
            </div>
            <br />
            <br />
            <div>
                <asp:Panel ID="pnl_Up" runat="server" Visible="false">
                    <table >
                    <tr>
                        <td style="text-align:left"   >
                            <table class="auto-style1">
                                <tr>
                                    <td class="auto-style2">Enter Date</td><td class="auto-style3"></td><td class="auto-style3"></td><td class="auto-style4"> Select Type</td><td class="auto-style3"></td><td class="auto-style3"></td><td class="auto-style5"> Enter Name</td><td class="auto-style6"></td><td class="auto-style6"></td><td class="auto-style5">Enter DataBase Name</td><td class="auto-style6"></td><td class="auto-style3"></td><td class="auto-style7">Enter Form Name</td><td >&nbsp;</td><td class="auto-style3"></td><td class="auto-style9">Enter Action</td><td class="auto-style3"></td><td class="auto-style3"></td><td class="auto-style10">Active Status</td>
                                </tr>
                                   <tr>
                                    <td class="auto-style11"><asp:TextBox ID="txtdateU_Proc" runat="server" SkinID="T_Apply"></asp:TextBox><asp:CalendarExtender ID="cc2" runat="server" TargetControlID="txtdateU_Proc" Format="dd-MMM-yyyy"></asp:CalendarExtender></td><td class="auto-style3"></td><td class="auto-style3"></td><td class="auto-style12"><asp:DropDownList ID="ddl_Type_up" runat="server" SkinID="D_Apply"><asp:ListItem Text="--Select--" Value="0"></asp:ListItem><asp:ListItem Text="Procedure" Value="1"></asp:ListItem><asp:ListItem Text="View" Value="2"></asp:ListItem><asp:ListItem Text="Trigger" Value="3"></asp:ListItem><asp:ListItem Text="Function" Value="4"></asp:ListItem><asp:ListItem Text="Table" Value="5"></asp:ListItem></asp:DropDownList></td><td class="auto-style3"></td><td class="auto-style3"></td><td class="auto-style13"><asp:TextBox ID="txt_Name_Up" runat="server" SkinID="T_Apply"></asp:TextBox></td><td class="auto-style6"></td><td class="auto-style6"></td><td class="auto-style13"><asp:TextBox ID="txt_database_name" runat="server" SkinID="T_Apply"></asp:TextBox></td>
                                       <td class="auto-style6"></td><td class="auto-style3"></td><td class="auto-style14"><asp:TextBox ID="txt_FormName" runat="server" SkinID="T_Apply"></asp:TextBox></td><td >&nbsp;</td><td class="auto-style3"></td><td class="auto-style15"><asp:DropDownList ID="ddl_Action_Up" runat="server" SkinID="D_Apply"><asp:ListItem Text="--Select--" Value="0"></asp:ListItem><asp:ListItem Text="Create" Value="1"></asp:ListItem><asp:ListItem Text="Alter" Value="2"></asp:ListItem><asp:ListItem Text="Update" Value="3"></asp:ListItem><asp:ListItem Text="Delete" Value="4"></asp:ListItem></asp:DropDownList></td><td class="auto-style3"></td><td class="auto-style3"></td><td class="auto-style16"><asp:DropDownList ID="ddl_Active_Staus" runat="server" SkinID="D_Apply"><asp:ListItem Text="--Select--" Value="0"></asp:ListItem><asp:ListItem Text="Yes" Value="1"></asp:ListItem><asp:ListItem Text="No" Value="2"></asp:ListItem></asp:DropDownList></td><td class="auto-style3"></td><td class="auto-style3"></td>
                                       <td class="auto-style17"><asp:Button ID="btnSaveUP" runat="server"  Text="Save" OnClick="btnSaveUP_Click"/></td>
                                </tr>
                                <tr>
                                    <td class="auto-style11">&nbsp;</td>
                                    <td class="auto-style3">&nbsp;</td>
                                    <td class="auto-style3">&nbsp;</td>
                                    <td class="auto-style12">Remark</td>
                                    <td class="auto-style3">&nbsp;</td>
                                    <td class="auto-style3">&nbsp;</td>
                                    <td colspan="12">
                                        <asp:TextBox ID="txt_Remark" runat="server" SkinID="T_Apply" TextMode="MultiLine" Width="644px"></asp:TextBox>
                                    </td>
                                    <td class="auto-style16">&nbsp;</td>
                                    <td class="auto-style3">&nbsp;</td>
                                    <td class="auto-style3">&nbsp;</td>
                                    <td class="auto-style17">&nbsp;</td>
                                </tr>
                            </table>
                        </td></tr>
                </table>
                </asp:Panel>
                
            </div>
            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GrdEmployeeTask"
                runat="server" Skin="Office2007" GridLines="None" AutoGenerateColumns="False" Style="margin-bottom: 0px; margin-left: 20px" Width="1000px" ShowFooter="False" OnItemDataBound="GrdEmployeeTask_ItemDataBound">
                <HeaderContextMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
                <MasterTableView AutoGenerateColumns="False">
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </ExpandCollapseColumn>
                    <HeaderStyle Font-Bold="true" />
                    <FooterStyle BackColor="#666666" ForeColor="White" />
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Srno." AllowFiltering="false" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="LblSno" runat="server" Text='<%#Eval("SrNo") %>'></asp:Label>
                            </ItemTemplate>

                            <ItemStyle HorizontalAlign="Left"></ItemStyle>

                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Contact Person" AllowFiltering="false" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="LblTL" runat="server" Text='<%#Eval("Team_Leader") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Task" AllowFiltering="false" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:Label ID="LblTask" runat="server" Text='<%#Eval("Task") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Detail" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:Label ID="LblDetail" runat="server" Text='<%#Eval("Detail") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Date" ItemStyle-HorizontalAlign="Left">                           
                            <ItemTemplate>                            
                                <asp:Label ID="LblDate" runat="server" Text='<%# Bind("Date", "{0:d}") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Approve By" ItemStyle-HorizontalAlign="Left">                          
                            <ItemTemplate>
                                <asp:Label ID="LblApproveBy" runat="server" Text='<%# Eval("Approved_By") %>'>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Done By" ItemStyle-HorizontalAlign="Left">                           
                            <ItemTemplate>
                                <asp:Label ID="LblDoneBy" runat="server" Text='<%# Eval("DoneBy") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Priority" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="20px">                         
                            <ItemTemplate>
                                <asp:TextBox ID="TxtPriority" runat="server" Text='<%# Eval("Task_Priority") %>' Width="20px"  CssClass="Display" ></asp:TextBox>
                                    <asp:DropDownList ID="DDlPriority" runat="server" SkinID="D_Apply">
                                    <asp:ListItem Text="High" Value="High"></asp:ListItem>
                                    <asp:ListItem Text="Normal" Value="Normal"></asp:ListItem>
                                    <asp:ListItem Text="Low" Value="Low"></asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Status" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px">                           
                            <ItemTemplate>
                                <asp:Label ID="LblStatus" runat="server" Text='<%# Eval("Task_Status") %>'  CssClass="Display" ></asp:Label>
                                <asp:DropDownList ID="DDlStatus" runat="server" SkinID="D_Apply">
                                    <asp:ListItem Text="Complete" Value="Complete"></asp:ListItem>
                                    <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                                    <asp:ListItem Text="InProcess" Value="InProcess"></asp:ListItem>
                                    <asp:ListItem Text="Hold" Value="Hold"></asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>


                    </Columns>
                </MasterTableView>
                <GroupingSettings CaseSensitive="False" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                </ClientSettings>
                <FilterMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </FilterMenu>
            </telerik:RadGrid>
<telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="Rad_Grid_Up_Proc"
                runat="server" Skin="Office2007" GridLines="None" AutoGenerateColumns="False" Style="margin-bottom: 0px; margin-left: 20px" Width="1000px" ShowFooter="False" OnItemDataBound="Rad_Grid_Up_Proc_ItemDataBound">
                <HeaderContextMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
                <MasterTableView AutoGenerateColumns="False">
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </ExpandCollapseColumn>
                    <HeaderStyle Font-Bold="true" />
                    <FooterStyle BackColor="#666666" ForeColor="White" />
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Date" AllowFiltering="false" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_date_Up" runat="server" Text='<%#Bind("En_date","{0:d}") %>'></asp:Label>
                            </ItemTemplate>

                            <ItemStyle HorizontalAlign="Left"></ItemStyle>

                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Type" AllowFiltering="false" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Up_type" runat="server" Text='<%#Eval("UP_Type") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Name" AllowFiltering="false" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Name_Up" runat="server" Text='<%#Eval("Up_Name") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Data-Base Name" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:Label ID="lbl_DatabaseName_Up" runat="server" Text='<%#Eval("Up_Database_Name") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Form" ItemStyle-HorizontalAlign="Left">                           
                            <ItemTemplate>                            
                                <asp:Label ID="lbl_Form_Up" runat="server" Text='<%# Eval("Form") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Remark" ItemStyle-HorizontalAlign="Left">                           
                            <ItemTemplate>                            
                                <asp:Label ID="lbl_Remark" runat="server" Text='<%# Eval("Remark") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Action" ItemStyle-HorizontalAlign="Left">                          
                            <ItemTemplate>
                                <asp:Label ID="lbl_Up_Action" runat="server" Text='<%# Eval("Up_Action") %>'>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Active" ItemStyle-HorizontalAlign="Left">                           
                            <ItemTemplate>
                                <asp:Label ID="lbl_Active_Up" runat="server" Text='<%# Eval("Up_active") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
                <GroupingSettings CaseSensitive="False" />
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                </ClientSettings>
                <FilterMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </FilterMenu>
            </telerik:RadGrid>
        </div>
            </center>
    </form>



</body>
</html>
