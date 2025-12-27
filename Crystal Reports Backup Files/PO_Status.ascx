<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_PO_Status" Codebehind="PO_Status.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../../css/main.css" rel="stylesheet" />

<script type="text/javascript">
    function printDiv(divID) {
        //Get the HTML of div
        var divElements = document.getElementById(divID).innerHTML;
        //Get the HTML of whole page
        var oldPage = document.body.innerHTML;

        //Reset the page's HTML with div's HTML only
        document.body.innerHTML =
          "<html><head><title></title></head><body>" +
          divElements + "</body>";
        //Print Page
        window.print();
        //Restore orignal HTML
        document.body.innerHTML = oldPage;
    }
</script>
<style type="text/css">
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

    .auto-style1 {
        height: 29px;
    }
</style>
<div style="width: 1320px; text-align: center" id="DivSummary">

    <table style="width: 100%;">

        <tr>
            <td style="text-align: center">
                <%--               <span style="text-align: right; font-size: larger; font: bolder; padding-left: 120px; font-family: Calibri">
                    <asp:Label ID="LblCompName" runat="server" Font-Bold="true" Font-Size="Larger" Text="GAURAV INTERNATIONAL"></asp:Label></span><br />
                <span style="text-align: right; font-size: medium; padding-left: 120px; font-family: Calibri">
                    <asp:Label ID="LblAddress" runat="server" Text="236,PHASE-1,UDYOG VIHAR,GURGAON"></asp:Label></span><br />
                <span style="text-align: right; font-size: large; font: bold; padding-left: 120px; font-family: Calibri">--%>
                <asp:Label ID="LblRepName" runat="server" Font-Bold="true" Font-Size="Large" Text="FABRIC PO-STATUS REPORT "></asp:Label>

                <%--     </span>--%>
            </td>
        </tr>
        <tr>
            <td>
                <span style="padding-left: 20px; font-weight: 700; color: Gray; float: left"><b>
                    <asp:Label ID="LblStyleHead" runat="server" Text="Style No :-"></asp:Label>
                </b>
                    <asp:Label ID="LblStyle" runat="server" Font-Size="Smaller"></asp:Label>
                    <b>
                        <asp:Label ID="LblKeyHead" runat="server" Text="|    Key Number:-"></asp:Label>
                    </b>
                    <asp:Label ID="LblKey" runat="server" Font-Size="Smaller"></asp:Label></span>


                <span style="float: right; padding-right: 0px; vertical-align: central">
                    <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/images/printerImage.jpg"
                        Height="25px" Width="25px" OnClientClick="javascript:printDiv('DivSummary');" CssClass="myButtons" />
                    <%-- <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />--%>
            &nbsp;
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" Visible="false" />
                </span>
            </td>
        </tr>
    </table>



    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="RdGridPO_Status" runat="server"
        Skin="Office2007" Width="1300" GridLines="none" AutoGenerateColumns="False" AllowSorting="True"
        ShowFooter="True" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 20px; border: none"
        AllowAutomaticInserts="True" EnableViewState="true" ShowHeader="true" OnItemDataBound="RdGridPO_Status_ItemDataBound" OnItemCommand="RdGridPO_Status_ItemCommand">
        <HeaderContextMenu EnableTheming="True">
            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
        </HeaderContextMenu>
        <MasterTableView AutoGenerateColumns="False" GroupLoadMode="Server">
            <HeaderStyle BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
            <FooterStyle BackColor="#666666" ForeColor="White" />
            <CommandItemTemplate>
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="button" OnClick="btnSubmit_Click" />
            </CommandItemTemplate>
            <Columns>
                <telerik:GridTemplateColumn HeaderText="S.No." UniqueName="SrNo">
                    <HeaderStyle Width="8px" />
                    <ItemStyle Width="8px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="8px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <%# (Container.ItemIndex+1).ToString() %>

                        <asp:HiddenField ID="HMatID" runat="server" Value='<%#Eval("style_fab_id") %>' />
                        <asp:HiddenField ID="HFabID" runat="server" Value='<%#Eval("FabID") %>' />
                        <asp:HiddenField ID="HcolorID" runat="server" Value='<%#Eval("cid") %>' />
                        <asp:HiddenField ID="HPrinTID" runat="server" Value='<%#Eval("pid") %>' />
                        <asp:HiddenField ID="HQualityId" runat="server" Value='<%#Eval("Qid") %>' />
                        <asp:HiddenField ID="HKey_Number" runat="server" Value='<%#Eval("Key_Number") %>' />
                        <asp:HiddenField ID="Hcompcode" runat="server" Value='<%#Eval("CompCode") %>' />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Style No /Del Dt." UniqueName="StyleNo">
                    <HeaderStyle Width="50px" />
                    <ItemStyle Width="50px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="50px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label><br />
                        <br />
                        <asp:Label ID="LblGDelDate" runat="server" Text='<%#Eval("deliverydate","{0:dd-MMM-yyyy}") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <%--            <telerik:GridTemplateColumn HeaderText="Garment Delivery Date" UniqueName="GDelDate">

                <HeaderStyle Width="60px" />
                <ItemStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="LblGDelDate" runat="server" Text='<%#Eval("deliverydate","{0:dd-MMM-yyyy}") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>--%>

                <telerik:GridTemplateColumn HeaderText="Order No /Order Dt /With Fab" UniqueName="OrderNo">
                    <HeaderStyle Width="60px" />
                    <ItemStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />

                    <ItemTemplate>
                        <asp:LinkButton ID="LblPONo" runat="server" Text='<%#Eval("PO_No") %>' CommandName="Issue_RecBoth"></asp:LinkButton>

                        <%--<asp:Label ID="LblPONo1" runat="server" Text='<%#Eval("PO_No") %>'></asp:Label>--%>
                        <%--<asp:Label ID="LblODate" runat="server" Text='<%#Eval("Po_date","{0:dd-MMM-yyyy}") %>'></asp:Label>--%>
                        <asp:Label ID="LblODate" runat="server" Text='<%#Eval("Po_date","{0:dd-MMM-yyyy}") %>'></asp:Label>
                        <asp:Label ID="LblWFab" runat="server" Text='<%#Eval("ProcessWF") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <%--   <telerik:GridTemplateColumn HeaderText="Order Date" UniqueName="OrderDate">
                <HeaderStyle Width="80px" />
                <ItemStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <FooterStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                <ItemTemplate>
                    <asp:Label ID="LblODate" runat="server" Text='<%#Eval("Po_date","{0:dd-MMM-yyyy}") %>'></asp:Label>
                </ItemTemplate>
            </telerik:GridTemplateColumn>--%>

                <telerik:GridTemplateColumn HeaderText="Supplier's Name" ItemStyle-Width="120px" UniqueName="SName">
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="100px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />

                    <ItemTemplate>
                        <asp:Label ID="LblSname" runat="server" Text='<%#Eval("VENDOR") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Fabric/Quality" UniqueName="FabQua">
                    <HeaderStyle Width="80px" />
                    <ItemStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <asp:Label ID="LblFabQua" runat="server" Text='<%#Eval("Fquality") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Print/Color" UniqueName="PrintColor">
                    <HeaderStyle Width="80px" />
                    <ItemStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="80px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <div style="text-align: left">
                            <asp:Label ID="LblPrint" runat="server" Text='<%#Eval("Print") %>'></asp:Label>
                        </div>
                        <div style="text-align: Left">
                            <asp:Label ID="LblcOLOR" runat="server" Text='<%#Eval("COLOR") %>'></asp:Label>
                        </div>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Process Width /Rate" UniqueName="ProcessWidth">
                    <HeaderStyle Width="50px" />
                    <ItemStyle Width="50px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="50px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <div style="text-align: left">
                            <asp:Label ID="LblProcess" runat="server" Text='<%# Eval("Process") %>'></asp:Label>

                        </div>
                        <div style="text-align: left">
                            <asp:Label ID="LblWidth" runat="server" Text='<%# Eval("Width") %>'></asp:Label>
                        </div>
                        <div style="text-align: left">
                            <asp:Label ID="lbl_Rate" runat="server" Text='<%#Eval("Rate") %>'></asp:Label><br />
                        </div>
                    </ItemTemplate>
                    <FooterTemplate>
                        Total:
                    </FooterTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Quantity" ItemStyle-Width="120px" UniqueName="Quantity">
                    <ItemStyle HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <HeaderTemplate>
                        <table style="text-align: center; width: 120px;">

                            <tr>
                                <td colspan="3">Quantity</td>
                            </tr>
                            <tr>
                                <td style="width: 40px; padding-right: 5px; text-align: right">Order/
                                    <br />
                                    Reprocessing issue </td>
                                <td style="width: 40px; padding-left: 20px; text-align: right">Recieved / 
                                    <br />
                                    Reprocessing </td>
                                <td style="width: 40px; padding-left: 25px; text-align: right">Balance / 
                                    <br />
                                    Reject </td>
                            </tr>

                        </table>
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="Left" />
                    <ItemTemplate>
                        <div style="text-align: right; float: left; width: 80px; padding-left: 0px">
                            <asp:Label ID="LblOrderQty" runat="server" Text='<%#Eval("ordered_qty") %>'></asp:Label><br />
                            <br />
                            <asp:LinkButton ID="LblReorderQty" runat="server" Text='<%#Eval("ReOrderQty") %>' CommandName="ReprocIssue"></asp:LinkButton>
                        </div>
                        <div style="text-align: right; float: left; width: 80px; padding-left: 5px">
                            <asp:LinkButton ID="LblOrdeRec" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Recieved").ToString(),1) %>' CommandName="LblOrdeRec"></asp:LinkButton><br />
                            <br />
                            <asp:LinkButton ID="LblReRecQty" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("ReRecieveQty").ToString(),1) %>' CommandName="Reprocess"></asp:LinkButton>
                        </div>
                        <div style="text-align: right; float: right; width: 80px; padding-left: 10px">
                            <asp:Label ID="LblOrderBal" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("Balance").ToString(),1)  %>'></asp:Label>
                            <asp:Label ID="LblOBal" runat="server" Text='<%# "(" + Eval("BalancePer").ToString() + "%)"  %>'></asp:Label>
                            <br />
                            <br />
                            <asp:Label ID="LblReject" runat="server" Text='<%#Eval("Reject") %>'></asp:Label>
                        </div>
                    </ItemTemplate>
                    <FooterTemplate>
                        <div style="text-align: right; float: left; width: 80px; padding-left: 2px">
                            <asp:Label ID="LblOrderTot" runat="server"></asp:Label>
                        </div>
                        <div style="text-align: right; float: left; width: 80px; padding-left: 5px">
                            <asp:Label ID="LblRecievedTot" runat="server"></asp:Label>
                        </div>
                        <div style="text-align: right; float: left; width: 80px; padding-left: 10px">
                            <asp:Label ID="LblTotBal" runat="server"></asp:Label>
                        </div>
                    </FooterTemplate>
                </telerik:GridTemplateColumn>


                <telerik:GridTemplateColumn HeaderText="UOM" UniqueName="UOM">
                    <HeaderStyle Width="65px" />
                    <ItemStyle Width="65px" HorizontalAlign="right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="65px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <asp:Label ID="Lbl_UOM" runat="server" Text='<%#Eval("PO_UOM") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Grey Issue /Date /Shrinkage /Net" UniqueName="GreyIssuDate">
                    <HeaderStyle Width="65px" />
                    <ItemStyle Width="65px" HorizontalAlign="right" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="65px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <asp:LinkButton ID="LblGreyIssueQty" runat="server" Text='<%#GBmethod.ConvertToFloat(Eval("CalGreyIssue").ToString(),1) %>' CommandName="LblGreyIssuDate"></asp:LinkButton><br />
                        <asp:Label ID="LblGreyIssueDate" runat="server" Text='<%#Eval("GrayIssueDt","{0:dd-MMM-yyyy}") %>'></asp:Label><br />
                        <asp:Label ID="lbl_Srinkage" runat="server" Text='<%#Eval("shrink_per") %>'></asp:Label><br />
                        <asp:Label ID="Lbl_Net" runat="server" Text='<%#Eval("Net") %>'></asp:Label><br />
                        <%-- <asp:Label ID="LblGreyIssuDate" runat="server" Text='<%#Eval("Grey_Issue_Remark") %>'></asp:Label>--%>
                    </ItemTemplate>
                    <FooterTemplate>
                        <%-- <div style="text-align: right; float: left;">
                        <asp:Label ID="LblBal" runat="server" Text="Bal:"></asp:Label>
                    </div>--%>

                        <div style="text-align: right; float: right; padding-left: 10px">
                            <asp:Label ID="LblTotGreyIssye" runat="server"></asp:Label>
                        </div>
                    </FooterTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Initial/S/OFF/L/Dips" UniqueName="IniSOffDips">
                    <HeaderStyle Width="150px" />
                    <ItemStyle Width="150px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="150px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <asp:Label ID="LblIniSOffDips" runat="server" Text='<%#Eval("Inital_S_OFF_LDips") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Contact Person" UniqueName="Cperson">
                    <HeaderStyle Width="60px" />
                    <ItemStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <asp:Label ID="LblCperson" runat="server" Text='<%#Eval("Contact_Person") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <div style="text-align: right; float: left;">
                            <%--<asp:Label ID="LblExcessRec" runat="server" Text="Ex.Received:"></asp:Label>--%>
                        </div>
                    </FooterTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Supplier Date As Per PI" UniqueName="SDatePI">
                    <HeaderStyle Width="60px" />
                    <ItemStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>

                        <asp:Label ID="LblSDatePI" runat="server" Text='<%#Eval("Deliverydate","{0:dd-MMM-yyyy}") %>'></asp:Label>
                        <asp:Label ID="LblSDatePI2" runat="server" Text='<%#Eval("NuDel_Date","{0:dd-MMM-yyyy}") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>

                        <div style="text-align: right; float: right; padding-left: 2px">
                            <%--<asp:Label ID="LblExcessRecTot" runat="server"></asp:Label>--%>
                        </div>

                    </FooterTemplate>

                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Revised Supplier Date" UniqueName="RevisedSDate">
                    <HeaderStyle Width="60px" />
                    <ItemStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <asp:Label ID="LblRevisedSDate1" runat="server" Text='<%#Eval("Rev_Del_Date","{0:dd-MMM-yyyy}") %>'></asp:Label>
                        <asp:Label ID="LblRevisedSDate2" runat="server" Text='<%#Eval("Rev_NuDel_Date","{0:dd-MMM-yyyy}") %>'></asp:Label>

                    </ItemTemplate>
                    <FooterTemplate>
                        <div style="text-align: right; float: right; padding-left: 2px">
                            <%-- Debit:--%>
                        </div>
                    </FooterTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Remark" UniqueName="Remark">
                    <HeaderStyle Width="60px" />
                    <ItemStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>
                        <asp:Label ID="LblRemarkPO" runat="server" Text='<%#Eval("POdateRevisionRemarks") %>'></asp:Label>
                        <asp:Label ID="LblRemarkSpcl" runat="server" Text='<%#Eval("SpclRemark") %>'></asp:Label>
                        <%-- <asp:TextBox ID="TxtRemark" runat="server"></asp:TextBox>--%>
                        <asp:HiddenField ID="HDebit" runat="server" Value='<%#Eval("Balance") %>' />
                    </ItemTemplate>
                    <FooterTemplate>
                        <div style="text-align: right; float: right; padding-left: 2px">

                            <%-- <asp:Label ID="LblDebit" runat="server"></asp:Label>--%>
                        </div>
                    </FooterTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Fabric Flow" UniqueName="Fab_Flow">
                    <HeaderStyle Width="200px" HorizontalAlign="Center" />
                    <ItemStyle Width="200px" HorizontalAlign="center" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <FooterStyle Width="60px" HorizontalAlign="Left" BorderWidth="1px" BorderColor="Gray" BorderStyle="Solid" />
                    <ItemTemplate>

                        <asp:Label ID="lbl_FabFlow" runat="server">   </asp:Label>
                    </ItemTemplate>

                </telerik:GridTemplateColumn>
            </Columns>
            <HeaderStyle Font-Bold="true" />
        </MasterTableView>
        <GroupingSettings CaseSensitive="False" />
        <ClientSettings AllowDragToGroup="true">
            <Selecting AllowRowSelect="True" />
        </ClientSettings>
        <FilterMenu EnableTheming="True" Skin="Telerik">
            <CollapseAnimation Duration="200" Type="OutQuint" />
        </FilterMenu>
    </telerik:RadGrid>

</div>

<div style="width:100%;">
    <center>
    <div style="width: 400px; text-align: center;" align="center">
        <asp:Literal ID="ltrSummary" runat="server" />
    </div>
        </center>
</div>
