<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_MarchentUC" Codebehind="MarchentUC.ascx.cs" %>



<table width="100%" border="0" cellspacing="0" cellpadding="0" id="tblReport" runat="server">
    <tr>
        <td align="left">
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                <tr>
                    <td width="70%" align="left">
                        <asp:Label ID="lblCompanyName" runat="server" Style="font: bold 20px/28px Arial, Helvetica, sans-serif;"></asp:Label>-
                        <asp:Label ID="lblCompPremises" runat="server" Style="font: normal 20px/28px Arial, Helvetica, sans-serif;"></asp:Label>
                    </td>
                    <td width="25%" align="right" style="font: bold 20px/28px Arial, Helvetica, sans-serif; width: 30%;">
                        <asp:Label ID="lblMerRep" runat="server"></asp:Label>
                        &nbsp;
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align="left">
            <table width="100%" border="0" cellspacing="0" cellpadding="0" style="font: normal 15px/28px Arial, Helvetica, sans-serif; color: #000000;">
                <tr>
                    <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 82px;">Style No :
                    </td>
                    <td align="left">
                        <asp:Label ID="lblStyleNo" runat="server"></asp:Label>
                    </td>
                    <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 82px;">Buyer :
                    </td>
                    <td align="left">
                        <asp:Label ID="lblBuyerRep" runat="server"></asp:Label>
                    </td>
                   <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 100px;">SMV :</td>
                    <td align="left">
                        <asp:Label ID="lblSMV" runat="server"></asp:Label></td>

                    <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 100px;">Ord.Date :</td>
                    <td align="left">

                        <asp:Label ID="lblOrderDate" runat="server"></asp:Label>

                    </td>
                    <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 82px;">Premises</td>
                    <td align="left">
                        <asp:Label ID="lblPremises" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 100px;">Description :</td>
                    <td align="left">
                        <asp:Label ID="lblDescRep" runat="server"></asp:Label></td>
                    <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 82px;">Brand :</td>
                    <td align="left">
                        <asp:Label ID="lblBrand" runat="server"></asp:Label>
                    </td>
                     <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 100px;">Season :</td>
                    <td align="left">
                        <asp:Label ID="lblSeason" runat="server"></asp:Label></td>
                    
                    <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 100px;">FOB :</td>
                    <td align="left">
                        <asp:Label ID="lblFOB" runat="server"></asp:Label></td>
                    <td align="left" style="font: bold 14px/28px Arial, Helvetica, sans-serif; width: 82px;">PCD</td>
                    <td align="left">
                        <asp:Label ID="lblPCD" runat="server"></asp:Label></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align="left">
            <table width="100%" border="1" bordercolor="#000000" cellspacing="0" cellpadding="0">
                <tr>
                    <td align="left" valign="top">
                        <asp:Literal ID="litBuyerOrder" runat="server"></asp:Literal>
                    </td>
                    <td align="left" valign="top">
                        <asp:Literal ID="litFabricStatus" runat="server"></asp:Literal>
                    </td>
                    <td align="left" valign="top" rowspan="2">
                        <asp:Literal ID="litTrimStatus" runat="server"></asp:Literal>
                    </td>
                    <td align="left" valign="top" id="tblTAStatusMerchant" runat="server" rowspan="2"></td>
                </tr>
                <tr style="height: 150px">
                    <td>
                        <table width="100%" border="1" cellspacing="0" cellpadding="0">
                            <tr>
                                <td width="32%" height="25" align="left">&nbsp; Cutting Order :-
                                                                                <asp:Label ID="lblCuttingOrder" runat="server"></asp:Label>
                                    / Recvd :-
                                                                                <asp:Label ID="lblCuttingRecv" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <table border="1" width="100%" cellspacing="0" cellpadding="3" style="font: normal 9px Arial, Helvetica, sans-serif; color: #000000; border-collapse: collapse;">
                            <asp:Literal ID="litProcess" runat="server"></asp:Literal>
                        </table>
                    </td>
                    <td >
                        <table width="100%" border="1" bordercolor="#cccccc" cellspacing="0" cellpadding="0"
                            style="font: bold 13px Arial, Helvetica, sans-serif;">
                            <tr>
                                <td width="150px" height="150px" align="left" valign="top" style="padding: 10px 0 0 8px">
                                    <asp:Image ID="imgCloth" runat="server" Height="140px" Width="140px" />
                                </td>
                                <td style="vertical-align:top;">
                                    <asp:Literal ID="litTAStatus" runat="server"></asp:Literal>

                                </td>
                            </tr>

                        </table>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
<asp:HiddenField ID="HMerchantKey" runat="server" />
<asp:HiddenField ID="HMerchantStyle" runat="server" />

