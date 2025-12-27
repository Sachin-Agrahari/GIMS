<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_New_Entry_Received_Fabric_Issue_Fabric_Issue" Codebehind="Fabric_Issue.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="Telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<style type="text/css">
    .Label
    { font-size:20px; font-family:Calibri; font-weight:bold; text-decoration:underline}
       .B_DropDown 
        { 
           height:20px;
           font-size:11px;
           font-family:Calibri;
           text-align:left; 
           padding-left:1px;
           border-radius:3px;
           box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
         padding-bottom:4px;
          
        }
     .tdButton
     {
          font-size:13px; font-family:Verdana;
     }
       .text
        {
          font-size:11px;font-family:Calibri; text-align:right; padding-left:2px; height:15px;border-radius:4px;box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
        }   
</style>
<table>
    <tr>
        <td>
         <asp:Label ID="lblChalan" runat="server"></asp:Label>
        </td>
    </tr>
</table>
<table border="1">
    <tr>
        <td class="Label">
            Fabric Issue Detail
        </td>
    </tr>
    <tr>
        <td>
          <Telerik:RadGrid ID="grd_FabricIssue" runat="server" Skin="Office2007" AutoGenerateColumns="false" Width="1000px" OnItemDataBound="grd_FabricIssue_ItemDataBound" OnNeedDataSource="grd_FabricIssue_NeedDataSource" >
              <MasterTableView>
             <Columns>
              <Telerik:GridTemplateColumn HeaderText="Item" >
                  <HeaderStyle Width="150px" Font-Bold="true" />
                  <ItemStyle Width="150px"  />
                  <ItemTemplate>
                      <asp:Label ID="lblFabric" runat="server" Text='<%#Eval("Item") %>'></asp:Label>
                   
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="Process" >
                  <HeaderStyle Width="30px" Font-Bold="true" />
                  <ItemStyle Width="30px"  />
                  <ItemTemplate>
                      <asp:Label ID="lblProcess" runat="server" Text='<%#Eval("Fab_Acc_Process") %>' ></asp:Label>
                    
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="UOM" >
                  <HeaderStyle Width="30px" Font-Bold="true" />
                  <ItemStyle Width="30px"  />
                  <ItemTemplate>
                      <asp:Label ID="lblUOM" runat="server" Text='<%#Eval("UOM_name") %>'></asp:Label>
                    
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="Cutting Docket Qty" >
                  <HeaderStyle Width="30px" Font-Bold="true"  />
                  <ItemStyle Width="30px"  HorizontalAlign="Right"  />
                  <ItemTemplate>
                      <asp:Label ID="lblCuttingQty" runat="server" Text='<%#Eval("Edp_Qty") %>'></asp:Label>             
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="Final Cutting Avg."  >
                  <HeaderStyle Width="20px"  Font-Bold="true" />
                  <ItemStyle Width="20px"  HorizontalAlign="Right"  />
                  <ItemTemplate>
                      <asp:Label ID="lblFinalCuttingAvg" runat="server"  Text='<%#Eval("Final_Avg") %>'></asp:Label>
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="Total Fabric To Be Issued As Per Docket" >
                  <HeaderStyle Width="100px" Font-Bold="true" />
                  <ItemStyle Width="100px" HorizontalAlign="Right"  />
                  <ItemTemplate>
                      <asp:Label ID="lblTFIssuePerdocket" runat="server"  Text='<%#Eval("Qty_To_Be_Issue") %>'></asp:Label>
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="Fabric Already Issued" >
                  <HeaderStyle Width="30px" Font-Bold="true" />
                  <ItemStyle Width="30px"  HorizontalAlign="Right" />
                  <ItemTemplate>
                      <asp:Label ID="lblFabAIssued" runat="server" Text='<%#Eval("Issue_Qty") %>' ></asp:Label>
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="Cut Qty Including Current" >
                  <HeaderStyle Width="30px" Font-Bold="true" />
                  <ItemStyle Width="30px" HorizontalAlign="Right"  />
                  <ItemTemplate>
                      <asp:Label ID="lblCutQtyInAvg" runat="server"  Text='<%#Eval("Prod_Qty") %>'></asp:Label>
                      
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="Final Cut Avg." >
                  <HeaderStyle Width="50px"  Font-Bold="true"/>
                  <ItemStyle Width="30px" HorizontalAlign="Right"  />
                  <ItemTemplate>
                      <asp:Label ID="lblFinalAvg" runat="server" Text='<%#Eval("Final_Avg") %>'  ></asp:Label>
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                   <Telerik:GridTemplateColumn HeaderText="Fabric To Be Issue As Per Cut Qty" >
                  <HeaderStyle Width="100px" Font-Bold="true" />
                  <ItemStyle Width="100px" HorizontalAlign="Right"  />
                  <ItemTemplate>
                      <asp:Label ID="lblFabricToBeIsuse" runat="server" Text='<%#Eval("Fab_Iss_Per_Cut") %>' ></asp:Label>
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>
                    <Telerik:GridTemplateColumn HeaderText="Balance Fabric To Be Issued" >
                  <HeaderStyle Width="40px" Font-Bold="true"  />
                  <ItemStyle Width="20px" HorizontalAlign="Right"  />
                  <ItemTemplate>
                      <asp:Label ID="lblBalFabric" runat="server" Text='<%#Eval("Bal_to_Issue") %>'></asp:Label>
                  </ItemTemplate>
              </Telerik:GridTemplateColumn>       
             </Columns>
              </MasterTableView>

          </Telerik:RadGrid>
        </td>
    </tr>
   <tr><td style="height:150px"></td></tr>
    <tr><td  align="center">
        <table>
            <tr><td><asp:Button ID="btnQuit" runat="server" CssClass="tdButton" Text="Quit" Width="300px" OnClick="btnQuit_Click" /></td><td></td></tr>
        </table>
        </td></tr>
</table>