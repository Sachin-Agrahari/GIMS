<%@ Control Language="C#" AutoEventWireup="true" Inherits="Asset_ViewSketch"   Codebehind="ViewSketch.ascx.cs" %>
<style type="text/css">
    .styleCL {
        text-align: Left;
        font-family: Raavi;
        font-size: small;
        padding-left: 10px;
    }

    .styleCLR {
        font: normal 11px Arial, Helvetica, sans-serif;
        border-collapse: collapse;
        border: 1px solid #000000;
        padding: 1px;
        color: Black;
        text-align: left;
    }

    .loading {
        background-color: #eeeefd;
        height: 100%;
        width: 100%;
        text-align: Left;
    }

        .loading img {
            margin-top: 120px;
            height: 33px;
        }

    .Display {
        display: none;
    }

    .modalBackground {
        background-color: Gray;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }
</style>
<style type="text/css">
    .style1 {
        border: 1px solid #000000;
        padding: 1px;
    }

    .style2 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
    }

    .style3 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
    }

    .style14 {
        color: #363636;
        line-height: 18px;
        font-style: normal;
        font-variant: normal;
        font-weight: normal;
        font-size: 12px;
        font-family: Arial, Helvetica, sans-serif;
        height: 26px;
    }

    .style5 {
        border: 1px solid #000000;
        padding: 1px;
        color: #000000;
        background-color: #F9F9F9;
        width: 160px;
        height: 24px;
    }

    .style15 {
        text-align: left;
        width: 83px;
    }
    .BorderStyle2 {}
</style>
<asp:HiddenField ID="hd_value" runat="server" />

<asp:DataList ID="dl_tvolunteer" runat="server" CellPadding="5" ForeColor="#333333"
    RepeatColumns="4" RepeatDirection="Horizontal" Width="375px" OnItemCommand="dl_tvolunteer_ItemCommand" OnItemDataBound="dl_tvolunteer_ItemDataBound">
    <ItemTemplate>
        <table style="border: 1px solid #0489B1; border-collapse: collapse;" width="325px">
            <tr>
                <th style="height: 250px">
              
                    <asp:ImageButton ID="img1" runat="server" AlternateText="Image Not Found"       CommandName="KeyDetail"   CommandArgument='<%# Eval("path") %>' 
                       Height="300px" Width="300px" DescriptionUrl='<%# Bind("path") %>' ImageUrl= '<%# Bind("path") %>'  />                  
                    <br />
                </th>
            </tr> 
         <%--   --%>
            <tr>
                <th class="styleCL" style="height: 130px">
                    <div style="height: 12px">
                        Host Name :
                                                    <asp:Label ID="lbl_Name" runat="server" Text='<%# Bind("Host_Name") %>'></asp:Label>
                    </div>
                    <div style="height: 12px; width: 300px;">
                        IP :
                                                    <asp:Label ID="sd" runat="server" Text='<%# Eval("IP_no").ToString().Trim()%>' />
                    </div> 
                    <div style="height: 12px; width: 300px;">
                        Asset Code :
                                                    <asp:Label ID="lblCPUCode" runat="server" Text='<%# Eval("CPU_Asset_code").ToString().Trim()%>' /> 
                        (   <asp:Label ID="lblAtype" runat="server" Text='<%# Eval("Desktop_Laptop_Server").ToString().Trim()%>' />  )
                    </div>
                    <div style="height: 12px; width: 300px;">
                        UserName :
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("User_name").ToString().Trim()%>' />
                    </div>
                    <div style="height: 12px; width: 300px;">
                        Install Unit :
                                                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("Installed_Unit").ToString().Trim()%>' />
                    </div>
                     
                    <div style="height: 12px; width: 300px;">
                        Model No : <asp:Label ID="lblmNumber" runat="server" Text='<%# Eval("Model_Number").ToString().Trim()%>' />
                                                    (<asp:Label ID="LblMake" runat="server" Text='<%# Eval("Make").ToString().Trim()%>' />)
                    </div>
                     <div style="height: 12px; width: 300px;">
                        Machine SLNO : <asp:Label ID="lblMSlNo" runat="server" Text='<%# Eval("Machine_Sl_No").ToString().Trim()%>' />
                    </div>
                       <div style="height: 20px; width: 300px;">
                        Office Installed :
                                                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("OfficeName").ToString().Trim()%>' />
                    </div>
                
                    <div style="height: 20px; width: 300px;">
                        Vendor     :  
                                                    <asp:HiddenField ID="HDBill_Vendor" runat="server" value='<%# Eval("Bill_Vendor").ToString().Trim()%>' />

                              <span style="padding-left:13px"><asp:DropDownList ID="ddl_Vendor" runat="server" Width="152px">  
                                    <asp:ListItem ></asp:ListItem>
	                                <asp:ListItem >BLUECOMM</asp:ListItem>
	                                <asp:ListItem >CMS</asp:ListItem>
	                                <asp:ListItem >COMNET VISION</asp:ListItem>
	                                <asp:ListItem >I2K2</asp:ListItem>
	                                <asp:ListItem >LENOVO</asp:ListItem>
	                                <asp:ListItem >OA GURGAON</asp:ListItem>
	                                <asp:ListItem >OA KAROLBAGH</asp:ListItem>
	                                <asp:ListItem >OA NP</asp:ListItem>
	                                <asp:ListItem >ONLINE</asp:ListItem>
                            </asp:DropDownList>
                                  </span>



                      
                    </div>  

                    <div style="height: 20px; width: 300px;">
                        Billed OS :
                                                    <asp:HiddenField ID="HDBilled_OS" runat="server" value='<%# Eval("Billed_OS").ToString().Trim()%>' />

                              <asp:DropDownList ID="ddl_Billed_OS" runat="server" Width="85px">                            
                            <asp:ListItem></asp:ListItem>
                            <asp:ListItem>DOS</asp:ListItem>
                            <asp:ListItem>DOS SERVER</asp:ListItem>
                            <asp:ListItem>NOT IN BILL</asp:ListItem>
                                  <asp:ListItem>WIN 7 PRO -P</asp:ListItem>
                            <asp:ListItem>WIN 8 PRO -P</asp:ListItem>
                            <asp:ListItem>WIN 7 PRO</asp:ListItem>
                            <asp:ListItem>WIN 8 PRO</asp:ListItem>
                                  <asp:ListItem>WIN 8 SL</asp:ListItem>                                  
                                  <asp:ListItem>WIN VISTA BUSS</asp:ListItem>
                                  <asp:ListItem>XP PROF</asp:ListItem>
                                  <asp:ListItem>WIN 10 DG</asp:ListItem>
                                  <asp:ListItem>WIN 10P</asp:ListItem>
                        </asp:DropDownList>



                        &nbsp;&nbsp; Bill Srno :<asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%# Eval("BillPath").ToString().Trim()%>' Text= '<%# Eval("Billed_Sr_no").ToString().Trim()%>' >
                           </asp:HyperLink>
                                                    <%--<asp:Label ID="Label3" runat="server" Text='<%# Eval("Billed_Sr_no").ToString().Trim()%>' />--%>
                    </div>  

                   
                 <%--   <%# var Sc = Eval("ScrapChallan").ToString() ;
                        if (Sc != "")
                       { %>--%>

                    <div style="height: 20px; width: 300px;"  >
                        Challan No :<asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%# Eval("ScrapPath").ToString().Trim()%>' Text= '<%# Eval("ScrapChallan").ToString().Trim()%>' >
                           </asp:HyperLink>                       
                    </div>   

                 <%--   <% } %>--%>


                    <div style="height: 20px; width: 300px;">
                        Windows Installed :
                                                    <asp:Label ID="Lblwindows" runat="server" Text='<%# Eval("Windowsvr").ToString().Trim()%>' />
                    </div>                   
                 

                     <div style="height: 30px; width: 300px;">
                        License Type :                                                  
                        <asp:DropDownList ID="DDL_LicenseType" runat="server" Width="85px">                            
                            <asp:ListItem></asp:ListItem>
                            <asp:ListItem>OEM</asp:ListItem>
                            <asp:ListItem>PAPER</asp:ListItem>
                            <asp:ListItem>RETAIL</asp:ListItem>
                            <asp:ListItem>VOL</asp:ListItem>
                            <asp:ListItem>SERVER</asp:ListItem>
                        </asp:DropDownList>
                         <asp:HiddenField ID ="HLType" runat="server" Value='<%# Eval("SwLicenceType").ToString().Trim()%>' />
                         <asp:HiddenField ID ="HAssetID" runat="server" Value='<%# Eval("ID").ToString().Trim()%>' />
                         
                        <asp:CheckBox ID="ChkActualDamaged" runat="server" Text="Actual Damaged" Checked='<%# (Eval("DamagedFlag").ToString() == "Yes" ? true : false)  %>'  />
                    </div>
                </th>
            </tr>
        </table>
    </ItemTemplate>
</asp:DataList>
 <%--Style="display: none;"--%>

   