<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="TandAapproval_FabricBudControl" EnableTheming="true" Codebehind="FabricBudControl.ascx.cs" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%--<link href="css/NewStyle.css" rel="stylesheet" type="text/css" />--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" Visible="True">
    <ContentTemplate>--%>
<style type="text/css">
    .style36
    {
        border: 1px solid gray;
        text-align: left;
    }
    .th
    {
        padding-right: 5px;
    }
    .info
    {
        font-weight: 700;
        padding-right: 5px;
    }
    #Table2
    {
        width: 100%;
    }
    .styleTd
    {
        border-bottom: 1px solid gray;
        border-left: 1px solid gray;
        border-right: 1px solid gray;
        text-align: left;
    }
    .styleTdExceptBottom
    {
        border-left: 1px solid gray;
        border-right: 1px solid gray;
        text-align: left;
    }
    .modalBackground
    {
        background-color: Gray;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }
    .style36
    {
        border: 1px solid gray;
        text-align: left;
    }
    .style39
    {
        border-bottom: 1px solid gray;
        border-left: 1px solid gray;
        border-right: 1px solid gray;
        text-align: left;
        width: 403px;
    }
    .style40
    {
        border-left: 1px solid gray;
        border-right: 1px solid gray;
        text-align: left;
        width: 403px;
        height: 29px;
    }
    .style41
    {
        text-align: left;
        width: 474px;
        border: 1px solid gray;
    }
    .style42
    {
        text-align: left;
        width: 438px;
        border: 1px solid gray;
    }
    .style43
    {
        text-align: left;
        width: 110px;
        border: 1px solid gray;
    }
    .style44
    {
        text-align: left;
        width: 438px;
        border: 1px solid gray;
        height: 29px;
    }
    .style45
    {
        text-align: left;
        height: 29px;
        border: 1px solid gray;
    }
    .style46
    {
        text-align: left;
        border: 1px solid gray;
    }
</style>
<asp:ModalPopupExtender ID="ModalPopupExtender2" BackgroundCssClass="modalBackground"
    runat="server" TargetControlID="LnkBreakup" PopupControlID="DivBreakup" BehaviorID="EditModalPopup">
</asp:ModalPopupExtender>
<asp:ModalPopupExtender ID="ModalBreakup" BackgroundCssClass="modalBackground" runat="server"
    TargetControlID="LnkPReq" PopupControlID="DivEditWindow" BehaviorID="EditModalPopup1">
</asp:ModalPopupExtender>
<asp:ModalPopupExtender ID="ModalSizeable" BackgroundCssClass="modalBackground" runat="server"
    TargetControlID="LnkSizeable" PopupControlID="DivSize" BehaviorID="EditModalPopup2">
</asp:ModalPopupExtender>
<div id="DivBreakup" runat="server" style="display: none;">
    fsdfjsdfkld fdpfjsdp
</div>
<div id="DivEditWindow" runat="server" style="display: none;">
    fsdfjsdfkld fdpfjsdp
</div>
<div id="DivSize" runat="server" style="display: none;">
    fsdfjsdfkld fdpfjsdp
</div>
<table id="Table2"  style=" border: 1px solid SkyBlue; border-collapse: collapse;">
    <tr>
        <td>
            <b>Fabric Budgeting Cost Details</b>
        </td>
    </tr>
    <tr>
        <td>
            <asp:HiddenField ID="Fabric_Id" runat="server" />
            <table style="font-family: Vrinda; font-size: small; padding-right: 5px; padding-left: 2px;
                text-align: right; border: 1px solid gray; border-collapse: collapse; color: #666666;
                height: 242px; width: 100%;">
                <tr class="th">
                    <td class="style42">
                        <div style="padding-left: 5px; width: 150px; float: left; text-align: left;">
                            Fabric/UOM</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DDL_Fabric" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:DropDownList ID="DDL_CUOM" runat="server" Width="70px">
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style36" rowspan="4" width="500px">
                        <table style="font-family: Vrinda; font-size: small; padding-right: 50px; padding-left: 2px;
                            border-collapse: collapse; color: #666666;" width="500px">
                            <tr>
                                <td rowspan="4" class="style38">
                                    <div style="padding-left: 5px; width: 150px; float: left;">
                                        Budgeting per piece</div>
                                </td>
                                <td class="style39">
                                    <div style="padding-left: 5px; width: 60px; float: left;">
                                        Qty
                                    </div>
                                    <div style="padding-left: 5px; float: left;">
                                        :
                                        <telerik:RadTextBox ID="txt_BudgetedQtyperGarment" runat="server" Width="70px" />
                                    </div>
                                </td>
                                <td rowspan="4" align="center" class="style41">
                                    Free of Cost<br />
                                    <asp:DropDownList ID="DDL_FreeOfCost" runat="server" Width="70px">
                                        <asp:ListItem>No</asp:ListItem>
                                        <asp:ListItem>Yes</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td class="style39">
                                    <div style="padding-left: 5px; width: 60px; float: left;">
                                        Rate</div>
                                    <div style="padding-left: 5px; float: left;">
                                        :
                                        <telerik:RadTextBox ID="txt_Rate" runat="server" Width="70px" />
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td class="style39">
                                    <div style="padding-left: 5px; width: 60px; float: left;">
                                        Value</div>
                                    <div style="padding-left: 5px; float: left;">
                                        :
                                        <telerik:RadTextBox ID="txt_value" runat="server" Width="70px" /></div>
                                </td>
                            </tr>
                            <tr>
                                <td class="style40">
                                    <div style="padding-left: 5px; width: 60px; float: left;">
                                        %</div>
                                    <div style="padding-left: 5px; float: left;">
                                        :
                                        <telerik:RadTextBox ID="txt_CostIn" runat="server" Width="70px" /></div>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td class="style43" rowspan="7">
                        <div style="padding-left: 5px; width: 80px; float: left;">
                            Requsition</div>
                    </td>
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Required</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_RequsitionRequire" runat="server" Width="78px" 
                                style="text-align: right" />
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 150px; float: left; text-align: left;">
                            Print</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DDL_Print" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td id="Td1" class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Extra %</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="RadTextBox1" runat="server" Width="78px" 
                                style="text-align: right" />
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                        <div style="padding-left: 5px; width: 150px; float: left; text-align: left;">
                            Color</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DDL_Color" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Extra Qty</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="RadTextBox2" runat="server" Width="78px" 
                                style="text-align: right" />
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            Quality/Width/GreyW.</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DDL_Quality" runat="server" Width="110px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:DropDownList ID="DDL_Width" runat="server" Width="50px">
                            </asp:DropDownList>
                            <asp:DropDownList ID="DDL_GreyWidth" runat="server" Width="50px">
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            SampleQty</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="RadTextBox3" runat="server" Width="78px" 
                                style="text-align: right" />
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style44">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            Fabric Type</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DDL_FabricType" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style46" width="500px">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            PCD</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_PCD" runat="server" Width="135px" /></div>
                    </td>
                    <td class="style45" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Total Qty</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="RadTextBox4" runat="server" Width="78px" 
                                style="text-align: right" />
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            Purchase Type/UOM</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DDL_PurchaseType" runat="server" Width="145px">
                                <asp:ListItem Value="1">Import</asp:ListItem>
                                <asp:ListItem Value="2">Local</asp:ListItem>
                            </asp:DropDownList>
                            <asp:DropDownList ID="DDL_PUOM" runat="server" Width="70px">
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style46" width="500px">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            RIH Days</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_RIHDays" runat="server" Width="50px" />
                            <asp:DropDownList ID="DDL_RIHType" runat="server" Width="106px">
                                <asp:ListItem Value="Before">Before PCD</asp:ListItem>
                                <asp:ListItem Value="After">After PCD</asp:ListItem>
                            </asp:DropDownList>
                            <telerik:RadTextBox ID="txt_RequiredInHouse" runat="server" Width="100px" />
                        </div>
                    </td>
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Raised</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_Raised" runat="server" Width="78px" 
                                style="text-align: right" /></div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            Required For</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DDL_ReqFor" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style46" width="500px">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            Lead Time/MOD</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_LeadTime" runat="server" Width="50px" />
                            <telerik:RadTextBox ID="txt_MustOrderDate" runat="server" Width="100px" />
                        </div>
                    </td>
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Balance</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_RqusitionBalance" runat="server" Width="78px" 
                                style="text-align: right" />
                        </div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            Sample Avg.</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_SampleAvg" runat="server" Width="140px" />
                            </div>
                    </td>
                    <td class="style46" width="500px">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            FabricPurchase Type</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="ddl_Process" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                                <asp:ListItem>Grey</asp:ListItem>
                                <asp:ListItem>Process</asp:ListItem>
                                <asp:ListItem>Process With Fab</asp:ListItem>
                            </asp:DropDownList>
                            <asp:LinkButton ID="LnkPReq" runat="server" OnClick="LnkPReq_Click">PrintReq.</asp:LinkButton>
                            <asp:ModalPopupExtender ID="ModalBreakup1" BackgroundCssClass="modalBackground" runat="server"
                                TargetControlID="LnkPReq" PopupControlID="DivEditWindow" BehaviorID="EditModalPopup1">
                            </asp:ModalPopupExtender>
                            <asp:ModalPopupExtender ID="ModalBreakup0" BackgroundCssClass="modalBackground" runat="server"
                                TargetControlID="LnkPReq" PopupControlID="DivEditWindow" BehaviorID="EditModalPopup1">
                            </asp:ModalPopupExtender>
                        </div>
                    </td>
                    <td class="style43" rowspan="2">
                        <div style="padding-left: 5px; width: 80px; float: left;">
                            PO</div>
                    </td>
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Raised</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_PoRaised" runat="server" Width="78px" 
                                style="text-align: right" /></div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                 
                           <div style="padding-left: 5px; width: 150px; float: left;">
                            Revised Avg.</div>
                 
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txtRevAvg" runat="server" Width="140px" />
                            </div>
                 
                    </td>
                    <td class="style46">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            Print Breakup Base On </div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DropDownList1" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                                <asp:ListItem>No</asp:ListItem>
                                <asp:ListItem>Yes</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Balance</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_POBalance" runat="server" Width="78px" 
                                style="text-align: right" /></div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                           <div style="padding-left: 5px; width: 150px; float: left;">
                            Final Avg.</div>
                             <div style="padding-left: 5px; float: left;">
                            : 
                            <telerik:RadTextBox ID="txtFinalAvg" runat="server" Width="140px" />
                            </div> 
                    </td>
                    <td class="style46">
                        <div style="padding-left: 5px; width: 150px; float: left;">
                            Color Breakup Base On </div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DropDownList2" runat="server" Width="146px" OnSelectedIndexChanged="DDL_Fabric_SelectedIndexChanged">
                                <asp:ListItem>No</asp:ListItem>
                                <asp:ListItem>Yes</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style43" rowspan="2">
                        <div style="padding-left: 5px; width: 80px; float: left;">
                            GRN</div>
                    </td>
                    <td class="style36" runat="server">
                        <div style="padding-left: 5px; width: 100px; float: left; text-align: left;">
                            Recievd</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <telerik:RadTextBox ID="txt_GrnRecieved" runat="server" Width="78px" 
                                style="text-align: right" /></div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                           <div style="padding-left: 5px; width: 150px; float: left;">
                            Authorised Person</div>
                        <div style="padding-left: 5px; float: left;">
                            :
                            <asp:DropDownList ID="DDLAuthorisedPerson" runat="server" OnSelectedIndexChanged="DDLAuthorisedPerson_SelectedIndexChanged"
                                Width="145px">
                            </asp:DropDownList>
                        </div>
                    </td>
                    <td class="style36">
                        <div style="padding-left: 5px; width: 490px; float: left; text-align: center;">
            <asp:Button ID="btnSizeBrk" Text="Sizewise Breakup" runat="server" CausesValidation="False"
                CommandName="Cancel" ></asp:Button>
        &nbsp;
            <asp:Button ID="btnBreakups" Text="Country/PoNo/EDP No. Breakup" runat="server" CausesValidation="False"
                CommandName="Cancel" ></asp:Button>
                        </div>
                    </td>
                    <td class="style36" runat="server" style="width: 250px">
                        <div style="padding-left: 5px; width: 100px; float: left;">
                            Balance</div>
                        <div style="padding-left: 5px; float: left; ">
                            :
                            <telerik:RadTextBox ID="txt_GrnBalance" runat="server" Width="78px" 
                                style="text-align: right" /></div>
                    </td>
                </tr>
                <tr class="th">
                    <td class="style42">
                        &nbsp;
                    </td>
                    <td class="style36">
                        &nbsp;
                            <asp:LinkButton ID="LnkBreakup" runat="server" OnClick="LnkPReq_Click">Breakup</asp:LinkButton>
<asp:ModalPopupExtender ID="ModalPopupExtender5" BackgroundCssClass="modalBackground"
    runat="server" TargetControlID="LnkBreakup" PopupControlID="DivBreakup" 
                            BehaviorID="EditModalPopup">
</asp:ModalPopupExtender>
                            <asp:ModalPopupExtender ID="ModalPopupExtender4" BackgroundCssClass="modalBackground"
                                runat="server" TargetControlID="LnkBreakup" PopupControlID="DivBreakup" BehaviorID="EditModalPopup">
                            </asp:ModalPopupExtender>
                            <asp:ModalPopupExtender ID="ModalPopupExtender3" BackgroundCssClass="modalBackground"
                                runat="server" TargetControlID="LnkBreakup" PopupControlID="DivBreakup" BehaviorID="EditModalPopup">
                            </asp:ModalPopupExtender>
                        &nbsp;<asp:LinkButton ID="LnkSizeable" runat="server" OnClick="LnkPReq_Click">Sizeable</asp:LinkButton>
<asp:ModalPopupExtender ID="ModalSizeable2" BackgroundCssClass="modalBackground" runat="server"
    TargetControlID="LnkSizeable" PopupControlID="DivSize" BehaviorID="EditModalPopup2">
</asp:ModalPopupExtender>
                            <asp:ModalPopupExtender ID="ModalSizeable1" BackgroundCssClass="modalBackground"
                                runat="server" TargetControlID="LnkSizeable" PopupControlID="DivSize" BehaviorID="EditModalPopup2">
                            </asp:ModalPopupExtender>
                            <asp:ModalPopupExtender ID="ModalSizeable0" BackgroundCssClass="modalBackground"
                                runat="server" TargetControlID="LnkSizeable" PopupControlID="DivSize" BehaviorID="EditModalPopup2">
                            </asp:ModalPopupExtender>
                            <asp:ModalPopupExtender ID="LnkSizeable_ModalPopupExtender" BackgroundCssClass="modalBackground"
                                runat="server" TargetControlID="LnkSizeable" PopupControlID="DivBreakup" BehaviorID="EditModalPopup">
                            </asp:ModalPopupExtender>
                    </td>
                    <td class="style43">
                        &nbsp;
                    </td>
                    <td class="style36" runat="server">
                    </td>
                </tr>
            </table>
            <br />
        </td>
    </tr>
    <tr>
        <td align="right">
            <asp:Button ID="btnUpdate" Text="Update" runat="server" CommandName="Update" CommandArgument='<%# DataBinder.Eval( Container, "DataItem.ID") %>'
                Visible="False" />
            <%--Visible='<%# DataItem is Telerik.Web.UI.GridInsertionObject %>' >--%>
            <asp:Button ID="btnInsert" Text="Insert" runat="server" CommandName="PerformInsert"
                Visible="False" />
            <%--Visible='<%# DataItem is Telerik.Web.UI.GridInsertionObject %>'--%>
            &nbsp;
            <asp:Button ID="btnCancel" Text="Cancel" runat="server" CausesValidation="False"
                CommandName="Cancel" Visible="False"></asp:Button>
        </td>
    </tr>
</table>
<%--<telerik:RadWindowManager ID="RadWindowManager1" runat="server" Modal="True">
    <Windows>
        <telerik:RadWindow ID="windowProcess" ClientIDMode="Static" runat="server" Width="1020px"
            Height="400px">
            <contenttemplate>
                    <div style="padding: 10px; text-align: center;">
                   
                    </div>
                    <p style="text-align: center;">
                         RadWindow is designed with keyboard support in mind - try tabbing
                         before and after removing the modal background. While the popup is modal
                         you cannot focus the textarea, once the modality is removed the textarea will
                         be the first thing to receive focus because it has tabIndex=1.
                    </p>
               </contenttemplate>
        </telerik:RadWindow>
    </Windows>
</telerik:RadWindowManager>--%>
<%--   </ContentTemplate>
</asp:UpdatePanel>--%>