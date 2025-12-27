<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_IncentiveReport_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .auto-style1 {
            text-align: left;
            font-weight: normal;
        }

        .auto-style2 {
        }

        .auto-style3 {
            text-align: left;
            width: 81px;
            font-weight: normal;
        }

        .auto-style4 {
            width: 148px;
        }

        .auto-style5 {
            text-align: left;
            width: 148px;
        }

        .auto-style6 {
            width: 735px;
        }

        .auto-style7 {
            text-align: left;
        }

        .auto-style8 {
            font-weight: normal;
            width:80px;
            border:1px solid gray;
        }

        .lblStyle{
            padding-left:20px
        }

          .SDropDown {
            font-family: Calibri;
            font-size: 11px;
            resize: none;
            height: 25px;
            width: 40px;
        }

     
      
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="Update1" runat="server">
        <ContentTemplate>
        
    <table style="width: 80%;">
        <tr>
            <td class="auto-style2" colspan="3">&nbsp;</td>
            <td class="auto-style4">&nbsp;</td>
            <td>&nbsp;</td>
            <td class="auto-style6">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>
                <h5>Unit</h5>
            </td>
            <td class="auto-style3">
                <asp:DropDownList ID="ddl_Premises" runat="server">
                </asp:DropDownList>
            </td>
            <td class="auto-style3">
                <h5>Date From</h5>
            </td>
            <td >
            
                    <asp:TextBox ID="txtDFrom" runat="server" CssClass="auto-style8"></asp:TextBox>
                    <asp:CalendarExtender ID="CE_DFrom" runat="server" TargetControlID="txtDFrom" Format="dd-MMM-yyyy" />
             
            </td>
            <td class="auto-style1">
                <h5>Date To</h5>
            </td>
            <td>
           
                    <asp:TextBox ID="txtDTo" runat="server" CssClass="auto-style8"></asp:TextBox>
                    <asp:CalendarExtender ID="CE_TFrom" runat="server" TargetControlID="txtDTo" Format="dd-MMM-yyyy" />
                    
             
            </td>
            <td   colspan="2" align="left">
                <asp:Button ID="btnView" runat="server" OnClick="btnView_Click" Text="View" />
                <asp:Button ID="BtnSave" runat="server" OnClick="BtnSave_Click" Text="Save" />
            </td>
        </tr>
     
        <tr>
            <td class="auto-style2" colspan="8">
                
                <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvIncentive" runat="server"
                    Skin="Office2007"
                    ShowFooter="True"
                    Width="1250px" OnItemDataBound="gvIncentive_ItemDataBound" AutoGenerateColumns="False">
                    <MasterTableView>
                        <FooterStyle BackColor="#666666" ForeColor="White" />
                        <Columns>
                            <telerik:GridBoundColumn DataField="Unit" HeaderText="Unit" UniqueName="Unit"></telerik:GridBoundColumn>

                            <telerik:GridTemplateColumn>
                                <HeaderTemplate>
                                    Style No 
                                   
                                                   
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_StyleNo" runat="server" Text='<%# Eval("STYLENO") %>' />
                                 
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                           
                             <telerik:GridTemplateColumn>
                                <HeaderTemplate>
                                  LineNo                           
                                </HeaderTemplate>
                                <ItemTemplate>                                
                                    <asp:Label ID="lbl_LineNo" runat="server" Text='<%# Eval("lineNo") %>' />
                                 
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                             <telerik:GridTemplateColumn>
                                <HeaderTemplate>
                                  Plan Qty                       
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PlanQty" runat="server" Text="0" />
                                 
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                             

                            <telerik:GridBoundColumn DataField="Qty_Made" HeaderText="Qty Made" UniqueName="Qty_Made" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"></telerik:GridBoundColumn>

                                
                             <telerik:GridTemplateColumn>
                                <HeaderTemplate>
                                  efficiency %                       
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_efficiencyper" runat="server" Text="0" />
                                 
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderStyle-Width="150px" ItemStyle-Width="150px">
                                <HeaderTemplate>
                                    Production Date
                           
                                
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Prod_Start_dt" runat="server" Text='<%#Eval("Prod_Start_dt") + " TO " + Eval("Prod_End_dt") %> ' />
                                 
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>


                            <telerik:GridTemplateColumn>
                                <HeaderTemplate>
                                    <table style="width: 100px;" >
                                        <tr style="width: 100px; text-align: center;" >
                                            <td colspan="2" align="center">Floor Incharge</td>
                                        </tr>
                                        <tr style="text-align: left;">
                                            <td align="center" colspan="2">Card No./ Name </td>
                                            
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>                             
                                    <asp:DropDownList ID="ddl_Fname" runat="server" Width="70px" AutoPostBack="true" OnSelectedIndexChanged="ddl_Fname_SelectedIndexChanged" CssClass="SDropDown"></asp:DropDownList>                              
                                   <br />
                                      <asp:Label ID="lbl_FName" runat="server" CssClass="lblStyle" />
                                         
                              
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn>
                                <HeaderTemplate>
                                    <table  style="width: 100px;" >
                                        <tr style="width: 100px; text-align: center;">
                                            <td colspan="2" align="center">Superviser</td>
                                        </tr>
                                        <tr style="text-align: left;">
                                            <td align="center" colspan="2">Card No./ Name</td>
                                      
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                           
                                                <asp:DropDownList ID="ddl_Sname" runat="server" Width="70px" AutoPostBack="true" OnSelectedIndexChanged="ddl_Sname_SelectedIndexChanged" CssClass="SDropDown"></asp:DropDownList>
                                       <br />
                                                <asp:Label ID="lbl_SName" runat="server" CssClass="lblStyle"  />
                                  
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn>
                                <HeaderTemplate>
                                    <table  style="width:100px;" >
                                        <tr style="width: 100px; text-align: center;" >
                                            <td colspan="2" align="center">QC</td>
                                        </tr>
                                        <tr style="text-align: left;">
                                            <td align="center"> </td>
                                            <td align="center" colspan="2">Card No./ Name </td>
                                      
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                
                                                <asp:DropDownList ID="ddl_QCname" runat="server" Width="70px" AutoPostBack="true" OnSelectedIndexChanged="ddl_QCname_SelectedIndexChanged"  CssClass="SDropDown"></asp:DropDownList>
                               <br />
                                     
                                                <asp:Label ID="lbl_QCName" runat="server" CssClass="lblStyle"  />
                                     
                                        
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn>
                                <HeaderTemplate>
                                    <table  style="width: 100px;" >
                                        <tr style="width: 100px; text-align: center;" >
                                            <td colspan="2" align="center">QA</td>
                                        </tr>
                                        <tr style="text-align: left;">
                                            <td align="center" colspan="2">Card No./Name </td>
                                            
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                   
                                                <asp:DropDownList ID="ddl_QAname" runat="server" Width="70px" AutoPostBack="true"  OnSelectedIndexChanged="ddl_QAname_SelectedIndexChanged" CssClass="SDropDown"></asp:DropDownList>
                             
                                                 <br />               
                                                <asp:Label ID="lbl_QAName" runat="server" CssClass="lblStyle"  />
                                               
                                           
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn DataField="Amount" HeaderText="Amount (Rs)" UniqueName="Amount" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right"></telerik:GridBoundColumn>

                        </Columns>
                    </MasterTableView>
                    <GroupingSettings CaseSensitive="False" />
                    <ClientSettings>
                        <Selecting AllowRowSelect="True" />
                    </ClientSettings>
                </telerik:RadGrid>


            </td>
        </tr>
        <tr>
            <td class="auto-style2" colspan="8">&nbsp;</td>
        </tr>
    </table>
            </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>


