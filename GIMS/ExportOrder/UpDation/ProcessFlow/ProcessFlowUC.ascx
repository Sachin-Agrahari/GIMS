<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_ProcessFlow_ProcessFlowUC" Codebehind="ProcessFlowUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<style type="text/css">
    .txtCss {
        width: 75px;
        font-size: 13px;
        font-family: Calibri;
        text-align: right;
        padding-left: 5px;
        height: 20px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .DropDown {
        font-size: 13px;
        font-family: Calibri;
        height: 20px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .Button {
        font-family: Calibri;
        font-size: 12px;
        color: white;
        font-weight: bold;
        height: 30px;
        width: 70px;
        background-color: gray;
        border-radius: 6px;
    }
    .lbl
    {
        font-family:Calibri;
        font-size:12px;
        font-weight:bold;
        padding-left:5px
    }
     .lbltxt
    {
        font-family:Calibri;
        font-size:12px; 
        padding-left:5px
    }

    .Tbl {
        border: 3px #becbcb solid;
        -webkit-border-radius: 10px;
        -moz-border-radius: 10px;
        border-radius: 10px;
        -moz-box-shadow: 0px -6px 11px 2px #888888;
        -webkit-box-shadow: 0px -6px 11px 2px #888888;
        box-shadow: 0px -6px 11px 2px #888888;
        display: normal;
        padding-left: 1px;
    }
</style>

<telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
    <script type="text/javascript">
        function onlyNumbers(event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode > 31 && (charCode < 36 || charCode > 57)) {
                return false;
            }

            return true;
        }
        function Validate()
        {
            var txttarget = document.getElementById("<%=txtJobber.ClientID%>");
            if (txttarget.value.trim() == "")
            {
                alert('Please Enter Target Cost.');
                return false;
            }
            else
            {
                return true;
            }

        }


    </script>
</telerik:RadCodeBlock>
<table style="width:600px">
    <tr>
        <td>
            <table>
                <tr>
                    <td style="width:190px" class="lbl">
                     Buyer
                    </td><td style="width:10px">:</td>
                    <td style="width:200px">  <asp:Label ID="LblBuyer" runat="server" CssClass="lbltxt"></asp:Label></td>
                </tr>
                 <tr>
                    <td style="width:190px" class="lbl">
                     Style
                    </td><td style="width:10px">:</td>
                    <td style="width:200px"><asp:Label ID="LblStyle" runat="server" CssClass="lbltxt"></asp:Label></td>
                </tr>
                 <tr>
                    <td style="width:190px" class="lbl">
                     Select Process
                    </td><td style="width:10px">:</td>
                    <td style="width:200px"> <asp:DropDownList ID="ddl_jobber" runat="server"  CssClass="DropDown" ></asp:DropDownList></td>
                </tr>
                  <tr>
                    <td style="width:190px" class="lbl">
                     Enter Target Cost
                    </td><td style="width:10px">:</td>
                    <td style="width:200px">
                         <asp:TextBox ID="txtJobber" runat="server" CssClass="txtCss" onkeypress="return onlyNumbers(event)"   ></asp:TextBox>
                       
                    </td>
                </tr>
                <tr>
                    <td style="width:190px" class="lbl"></td><td style="width:10px"></td>
                    <td style="width:400px;text-align:right">
                        <table>
                            <tr>
                               
                                <td >
                                     <asp:Button ID="BtnAdd" runat="server" Text="Add" OnClick="BtnAdd_Click" Width="60px" CssClass="Button"/>
                                    <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" Width="60px"  CssClass="Button"/>
                                    <asp:Button ID="btnDel" runat="server" Text="Delete"  OnClick="btnDel_Click" Width="60px"  CssClass="Button" Visible="false" />
                                    <asp:Button ID="btnCancel" runat="server" Text="Refresh" OnClick="btnCancel_Click" CssClass="Button" Width="60px" />
                                    <asp:Button ID="btnclose" runat="server" Text="Close" OnClick="btnclose_Click" CssClass="Button"  Width="60px" />
                                </td>
                             </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
<table style="width:600px">
    <tr>
            <td>
                <div>
        <asp:Label ID="Label1" runat="server" ForeColor="red" ></asp:Label>
                    </div>
            </td>
        </tr>
  <tr>
        <td >
            <telerik:RadGrid ID="GVProcessFlow" runat="server" Width="480px" GridLines="Both" Skin="Office2007" OnItemCommand="GVProcessFlow_ItemCommand" AutoGenerateColumns="False" Height="380px"  ClientSettings-Scrolling-AllowScroll="true" ClientSettings-Scrolling-UseStaticHeaders="true" ClientSettings-Scrolling-SaveScrollPosition="true"  >
           <ClientSettings EnablePostBackOnRowClick="true">
               <Selecting AllowRowSelect="true" />
           </ClientSettings>
                <MasterTableView>
                    <RowIndicatorColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </RowIndicatorColumn>
                    <ExpandCollapseColumn>
                        <HeaderStyle Width="20px"></HeaderStyle>
                    </ExpandCollapseColumn>
                    <Columns>
                        <telerik:GridTemplateColumn UniqueName="SrNo" HeaderText="Sr.No." HeaderStyle-Width="25px" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                              <asp:Label ID="lblSrno" runat="server" Text='<%#Container.ItemIndex +1%>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="Process" HeaderText="Process" HeaderStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblProcess" runat="server" Text='<%#Eval("process") %>'></asp:Label>
                              <%--  <asp:DropDownList ID="DDLProcess" runat="server" CssClass="DropDown" AutoPostBack="true" OnSelectedIndexChanged="DDLProcess_SelectedIndexChanged"></asp:DropDownList>--%>
                                <asp:HiddenField ID="HProcessID" runat="server" Value='<%#Eval("ProcessID") %>' />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn UniqueName="TargetCost" HeaderText="Target Cost" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right" >
                            <ItemTemplate>
                               <%-- <asp:TextBox ID="Txt_TargetCost" runat="server" CssClass="txtCss" Width="80px" Text='<%#Eval("TargetCost") %>' onkeypress="return onlyNumbers(event)" />--%>
                                <asp:Label ID="lblTargetCost" runat="server" Text='<%#Eval("TargetCost") %>'></asp:Label>
                                <asp:Label ID="lblrowNumber" runat="server" Visible="false" Text='<%#Eval("RowNumber") %>' ></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Move" HeaderStyle-Width="50px">
                <ItemTemplate>
                    <asp:ImageButton ID="UpbtnProcess" runat="server"  CommandArgument='<%# Eval("RowNumber")%>'  CommandName="Up"  ToolTip="Up" ImageUrl="~/images/up.png" Width="20px" Height="20px"/>
                    <asp:ImageButton ID="DownbtnProcess" runat="server"  ToolTip="Down" CommandArgument='<%# Eval("RowNumber")%>' CommandName="Down"  ImageUrl="~/images/down.png" Width="20px" Height="20px"/>
                </ItemTemplate>
            </telerik:GridTemplateColumn>

<%--                        <telerik:GridTemplateColumn UniqueName="Insert" HeaderText="Add new" HeaderStyle-Width="75px">
                            <ItemTemplate>
                                <asp:LinkButton ID="LnkAdd_New" runat="server" Text=" Add New" CommandName="Add" TabIndex="5"></asp:LinkButton>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>--%>

                    </Columns>
                </MasterTableView>

                <FilterMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </FilterMenu>

                <HeaderContextMenu EnableTheming="True">
                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                </HeaderContextMenu>
            </telerik:RadGrid>
        </td>
   
    </tr>
</table>
