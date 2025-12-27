<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_FabricReqApproval_FabReqApproval" Codebehind="FabReqApproval.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/jquery-1.11.2.js" type="text/javascript" ></script>
    <link href="../../Entry/Approval/Approval.css" rel="stylesheet" />

    <style type="text/css">

        .Button {
            background-color: #2FBDF1;
            border: 1px solid #0DA9D0;
            color-rendering: optimizeQuality;
        }

        .RowStyle {
            height: 20px;
        }

        .divWaiting {
            position: absolute;
            background-color: #bdb9b9;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
         .fileUpload {
            position: relative;
            overflow: hidden;
            font-family: Calibri;
            font-weight: normal;
            font-size: 10px;
            width: 50px;
            text-align: left;
        }
    </style>

    <script type="text/javascript">

        $(document).ready(function () {
            
            $(".calss").blur(function () {

                var row = this.id;                
                var index = "#ctl00_ContentPlaceHolder1_GrdFabRequision_ctl" + ((row.replace("ctl00_ContentPlaceHolder1_GrdFabRequision_ctl", "")).replace("_LblExtraPreLimitPer", ""));               

                $(index + "_Label5").text((($(index + "_LblReq_Qty").text() * $(index + "_LblExtraPreLimitPer").val()) / 100).toFixed(2));
                $(index + "_Label16").text(($(index + "_LblAproxRate").val() * $(index + "_Label5").text()).toFixed(2));

           

                if (parseFloat($(index + "_HExtraQty").val()) < parseFloat($(index + "_Label5").text())) {
                    $(index + "_LblCurrent").val(parseFloat($(index + "_HCurrent").val()) + parseFloat($(index + "_Label5").text()));
                 
                    $(index + "_LblTotal").text(parseFloat($(index + "_HTotal").val()) + parseFloat($(index + "_Label5").text()));
                }

                if (parseFloat($(index + "_HExtraQty").val()) > parseFloat($(index + "_Label5").val())) {
                 
                    $(index + "_LblCurrent").val(parseFloat($(index + "_HCurrent").val()) - parseFloat($(index + "_Label5").text()));
                    $(index + "_LblTotal").text(parseFloat($(index + "_HTotal").val()) - parseFloat($(index + "_Label5").text()));
                }

                if (parseFloat($(index + "_HExtraQty").val()) == parseFloat($(index + "_Label5").text())) {
                    $(index + "_LblCurrent").val($(index + "_HCurrent").val());
                    $(index + "_LblTotal").text($(index + "_HTotal").val());
                }

                $(index + "_Label16").text(($(index + "_LblAproxRate").text() * $(index + "_Label5").val()).toFixed(2));

                //HExtraQty
                
            })

            $(".calsse").change(function () {
                var row = this.id;
                var index = "#ctl00_ContentPlaceHolder1_GrdFabRequision_ctl" + ((row.replace("ctl00_ContentPlaceHolder1_GrdFabRequision_ctl", "")).replace("_LblExtraPreLimitQty", ""));

                $(index + "_Label10").text((($(index + "_LblReq_Qty").val() * $(index + "_LblExtraPreLimitQty").val()) / 100).toFixed(2));

                $(index + "_Label17").text((($(index + "_Label11").val() * $(index + "_Label10").val())).toFixed(2));

            })

        })   

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
           <%--  <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
            runat="server" AssociatedUpdatePanelID="UpdtFabRequision">
            <ProgressTemplate>
           <div class="divWaiting">
                    <asp:Image ID="imgWait" runat="server"
                        ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />

                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>

        <asp:UpdatePanel ID="UpdtFabRequision" runat="server">
            <ContentTemplate>--%>
                <table>
                    <tr>
                        <td style="font-size: 20px; font-family: Calibri; float: left; font-weight: bold">FABRIC REQUISITION APPROVAL
                        </td>

                        <td style="font-size: 13px; font-family: Calibri; float: right; font-weight: bold">
                            
                            <asp:Button ID="BtnApproveFabReq" runat="server" CssClass="Button" Text="Approve" OnClick="BtnApproveFabReq_Click" />
                        </td>

                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:HiddenField ID="HCompcode" runat="server" />
                            <asp:HiddenField ID="HUserId" runat="server" />

                            <asp:GridView ID="GrdFabRequision" runat="server" AutoGenerateColumns="false" AllowPaging="true" CssClass="gridborder" Width="1000px" OnPageIndexChanging="GrdFabRequision_PageIndexChanging" EmptyDataText="No record Found">
                                <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="10" Mode="NumericFirstLast" />
                                <PagerStyle CssClass="cssPager" />

                                <Columns>
                                    <asp:TemplateField HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk_Row" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Req No.<br>Req Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px">
                                        <ItemTemplate>
                                            <asp:Label ID="LblReq_No" runat="server" Text='<%#Eval("Req_no") %>' CssClass="headerCssStr"></asp:Label>
                                            <br />
                                            <asp:Label ID="LblReq_Date" runat="server" Text='<%#Eval("req_date") %>' CssClass="headerCssStr"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Buyer/Style" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:Label ID="LblBuyer" runat="server" Text='<%#Eval("BuyerName") %>' CssClass="headerCssStr"></asp:Label>
                                            <br />
                                            <asp:Label ID="LblStyle" runat="server" Text='<%#Eval("Styleno") %>' CssClass="headerCssStr"></asp:Label>

                                            <asp:Label ID="LblKey_Number" runat="server" CssClass="headerCssStr" Text='<%#Eval("Key_number") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--  <asp:TemplateField HeaderText="Style" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                    <ItemTemplate>
                                        <asp:Label ID="LblStyle" runat="server" Text='<%#Eval("Styleno") %>' CssClass="headerCssStr"></asp:Label>

                                        <asp:Label ID="LblKey_Number" runat="server" CssClass="headerCssStr" Text='<%#Eval("Key_number") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Item /Process" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="300px" ItemStyle-Width="300px">
                                        <ItemTemplate>
                                            <asp:Label ID="LblItem" runat="server" Width="165px" CssClass="headerCssStr" Text='<%#Eval("Item") %>'></asp:Label>
                                            <br />
                                            <asp:Label ID="LblProcess" runat="server" CssClass="headerCssStr" Text='<%#Eval("Process") %>'></asp:Label>
                                            <asp:HiddenField ID="HFabID" runat="server" Value='<%#Eval("Fabric") %>' />
                                            <asp:HiddenField ID="HPrint" runat="server" Value='<%#Eval("Print") %>' />
                                            <asp:HiddenField ID="HColour" runat="server" Value='<%#Eval("Colour") %>' />
                                            <asp:HiddenField ID="HQuality" runat="server" Value='<%#Eval("Quality") %>' />
                                            <asp:HiddenField ID="HId" runat="server" Value='<%#Eval("ID") %>' />
                                            <asp:HiddenField ID="HUOM_id" runat="server" Value='<%#Eval("UOM_id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--   <asp:TemplateField HeaderText="Process" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px">
                                    <ItemTemplate>
                                        <asp:Label ID="LblProcess" runat="server" CssClass="headerCssStr" Text='<%#Eval("Process") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Order Qty /Avg. /Required Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="LblOrderQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                            <br />
                                            <asp:Label ID="LblAvg" runat="server" CssClass="headerCssVal" Text='<%#Eval("Avg_Rate") %>'></asp:Label>
                                            <br />
                                            <asp:Label ID="LblReq_Qty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%-- <asp:TemplateField HeaderText="Avg." HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="LblAvg" runat="server" CssClass="headerCssStr" Text='<%#Eval("Avg_Rate") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                    <%--    <asp:TemplateField HeaderText="Required Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="LblReq_Qty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:Label ID="LblUOM" runat="server" CssClass=" headerCssStr" Text='<%#Eval("UOM") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table border="1" cellspacing="0" cellpadding="0" style="border-bottom: none; border-top: none; border-left: none; border-right: none; width: 60px; border-collapse: collapse; margin: 0">
                                                <tr>
                                                    <td style="text-align: center; border-left: none; border-right: none; border-top: none; border-bottom: none">
                                                        <asp:Label ID="LblExtraCut" runat="server" CssClass="headerCssStr" Text="Type"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" cellspacing="0" cellpadding="0" style="border-bottom: none; border-top: none; border-left: none; border-right: none; width: 110px; height: 60px; border-collapse: collapse; margin: 0">
                                                <tr>
                                                    <td style="text-align: left;height:30px;  border-left: none; border-right: none; border-top: none; border-bottom: none">
                                                        <asp:Label ID="LblExtraCutStr" runat="server" CssClass="headerCssStr" Text='<%#Eval("Process").ToString().Trim().ToUpper()!="GREY"?"Extra cut":"Grey" %>'></asp:Label>

                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="text-align: left;height:30px; border-left: none; border-right: none;">
                                                        <asp:Label ID="LblCplShrinkage" runat="server" CssClass="headerCssStr" Text="CPL / Shrinkage"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left;height:30px; border-left: none; border-right: none; border-top: none; border-bottom: none">
                                                        <asp:Label ID="LblLayerWastage" runat="server" CssClass="headerCssStr" Text="Fabric / Layer Wastage"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table border="1" cellspacing="0" cellpadding="0" style="width: 100px; height: 60px; border-bottom: none; border-top: none; border-left: none; border-right: none; border-collapse: collapse; margin: 0">
                                                <tr>
                                                    <td colspan="2" style="text-align: center; border-top: none; border-right: none; border-bottom: none; border-left: none">
                                                        <asp:Label ID="LblExtraAllow" runat="server" CssClass="headerCssStr" Text="Extra Allowed"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50px; border-right: none; border-bottom: none; border-left: none">
                                                        <asp:Label ID="LblExtraAllowedPerStr" runat="server" CssClass="headerCssStr" Text="%"></asp:Label>
                                                    </td>
                                                    <td style="width: 50px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="LblExtraAllowedQtyStr" runat="server" CssClass="headerCssStr" Text="Qty"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" cellspacing="0" cellpadding="0" style="width: 100px; height: 60px; border-bottom: none; border-top: none; border-left: none; border-right: none; border-collapse: collapse; margin: 0; padding-bottom: 0px; padding-top: 0px;">

                                                <tr>
                                                    <td style="width: 50px;height:30px; border-right: none; border-bottom: none; border-left: none; border-top: none; ">
                                                        <asp:Label ID="LblAllowedPer" runat="server" CssClass="headerCssVal" Text='<%# GBL.ConvertToFloat(Eval("Allow_Per").ToString(),2)   %>'></asp:Label>
                                                        <asp:HiddenField ID="HAllowedPer" runat="server" Value='<%#Eval("Allow_Per")  %>' />
                                                    </td>
                                                    <td style="width: 50px;height:30px; border-right: none; border-bottom: none; border-top: none;">
                                                        <asp:Label ID="Label4" runat="server" CssClass="headerCssVal" Text='<%#Eval("ExtraAlloweQtyCut") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50px;height:30px; border-right: none; border-bottom: none; border-left: none;">
                                                        <asp:Label ID="LblExtraAllowedQty" runat="server" CssClass="headerCssVal" Text='<%#GBL.ConvertToFloat(Eval("Allow_Per_CPL").ToString(),2)   %>'></asp:Label>
                                                    </td>
                                                    <td style="width: 50px;height:30px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="Label7" runat="server" CssClass="headerCssVal" Text='<%#Eval("ExtraAlloweQtyCPLPer") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50px;height:30px; border-right: none; border-bottom: none; border-left: none;">
                                                        <asp:Label ID="Label3" runat="server" CssClass="headerCssVal" Text='<%# GBL .ConvertToFloat(Eval("LYR_Per").ToString(),2)  %>'></asp:Label>
                                                    </td>
                                                    <td style="width: 50px;height:30px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="Label9" runat="server" CssClass="headerCssVal" Text='<%#Eval("ExtraAlloweQtyLayer") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table border="1" cellspacing="0" cellpadding="0" style="width: 200px; height: 60px; border-bottom: none; border-top: none; border-left: none; border-right: none; border-collapse: collapse; margin: 0">
                                                <tr>
                                                    <td colspan="4" style="text-align: center; border-left: none; border-top: none; border-bottom: none; border-right: none;">
                                                        <asp:Label ID="LblExtraPreLimit" runat="server" CssClass="headerCssStr" Text="Extra Above Prescribed Limit" ForeColor="Red"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; border-left: none; border-bottom: none; border-right: none;">
                                                        <asp:Label ID="LblExtraPreLimitPerStr" runat="server" CssClass="headerCssStr" Text="%" ForeColor="Red"></asp:Label></td>
                                                    <td style="width: 40px; border-bottom: none; border-right: none;">
                                                        <asp:Label ID="LblExtraPreLimitQtyStr" runat="server" CssClass="headerCssStr" Text="Qty" ForeColor="Red"></asp:Label>
                                                    </td>
                                                    <td style="width: 60px; border-bottom: none; border-right: none;">
                                                        <asp:Label ID="LblExtraPreLimitAppRateStr" runat="server" CssClass="headerCssStr" Text="Apx. Rate" ForeColor="Red"></asp:Label>
                                                    </td>
                                                    <td style="width: 60px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="LblExtraPreLimitAppValueStr" runat="server" CssClass="headerCssStr" Text="Apx. Value" ForeColor="Red"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" cellspacing="0" cellpadding="0" style="width: 200px; height: 60px; border-bottom: none; border-top: none; border-left: none; border-right: none; border-collapse: collapse; margin: 0">

                                                <tr>
                                                    <td style="width: 40px;height:30px; border-left: none; border-right: none; border-top: none; border-bottom: none; text-align: right">
                                                        <asp:TextBox ID="LblExtraPreLimitPer" runat="server" style="text-align:right"   CssClass="headerCssVal calss" ForeColor="Red"
                                                             Text='<%# GBL.ConvertToFloat (Eval("PersLimiPer").ToString(),2)  %>' Width="30px"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="LblExtraPreLimitPer" FilterType="Custom, numbers" ValidChars="."></asp:FilteredTextBoxExtender>
                                                    </td>
                                                    <td style="width: 40px;height:30px; border-top: none; border-right: none; border-bottom: none; text-align: right">
                                                        <asp:Label ID="Label5" runat="server" CssClass="headerCssVal" ForeColor="Red" Text='<%#Eval("PresLimitQty") %>' Width="30px"></asp:Label>
                                                        <asp:HiddenField ID="HExtraQty" runat="server" Value='<%#Eval("PresLimitQty") %>' />
                                                    </td>
                                                    <td style="width: 60px;height:30px; border-top: none; border-right: none; border-bottom: none; text-align: right">
                                                        <asp:TextBox ID="LblAproxRate" runat="server" style="text-align:right" CssClass="headerCssVal calss" ForeColor="Red" Width="30px"  Text='<%# GBL.ConvertToFloat(Eval("Bud_Rate").ToString(),2) %>'></asp:TextBox>
                                                        <asp:HiddenField ID="HApproxRate" runat="server" Value='<%#Eval("Bud_Rate")  %>' />
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="LblAproxRate" FilterType="Custom, numbers" ValidChars="."></asp:FilteredTextBoxExtender>
                                                    </td>
                                                    <td style="width: 60px;height:30px; border-right: none; border-top: none; border-bottom: none; text-align: right">
                                                        <asp:Label ID="Label16" runat="server" CssClass="headerCssVal calss" ForeColor="Red" Text='<%#Eval("AppRoxValue") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px;height:30px; border-left: none; border-right: none; border-bottom: none;">
                                                        <asp:TextBox ID="LblExtraPreLimitQty" runat="server" ForeColor="Red" style="text-align:right" CssClass="headerCssVal calsse" Width="30px"  Text='<%#GBL.ConvertToFloat(Eval("ExtraCPLAbvAllowCPLPer").ToString(),2)   %>'></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="LblExtraPreLimitQty" FilterType="Custom, numbers" ValidChars="."></asp:FilteredTextBoxExtender>
                                                    </td>

                                                    <td style="width: 40px;height:30px; border-bottom: none; border-right: none">
                                                        <asp:Label ID="Label10" runat="server" ForeColor="Red" CssClass="headerCssVal" Width="30px"  Text='<%#GBL.ConvertToFloat(Eval("ExtraQtyAbvAllowCPLPer").ToString(),2) %>'  ></asp:Label>
                                                        <asp:HiddenField ID="HCPLQty" runat="server" Value='<%#Eval("ExtraQtyAbvAllowCPLPer") %>' />
                                                    </td>

                                                    <td style="width: 60px;height:30px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="lblBudRate" runat="server" CssClass="headerCssVal" Text='<%#GBL.ConvertToFloat(Eval("Bud_Rate").ToString(),2)  %>' ></asp:Label>
                                                    </td>

                                                    <td style="width: 60px;height:30px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="Label17" runat="server" ForeColor="Red" CssClass="headerCssVal"  Text='<%#GBL.ConvertToFloat(Eval("ExtraValueAbvAllowCPLPer").ToString(),0)  %>'></asp:Label>
                                                    </td>

                                                </tr>

                                                <tr>
                                                    <td style="width: 40px;height:30px; border-bottom: none; border-right: none; border-left: none;">
                                                        <asp:Label ID="LblExtraPreLimitAppRate" ForeColor="Red" runat="server" CssClass="headerCssVal" Text=""></asp:Label>
                                                    </td>
                                                    <td style="width: 40px;height:30px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="LblExtraPreLimitAppValue" ForeColor="Red" runat="server" CssClass="headerCssVal" Text=""></asp:Label>
                                                    </td>
                                                    <td style="width: 60px;height:30px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="Label12" runat="server" ForeColor="Red" CssClass="headerCssVal" Text="" ></asp:Label>
                                                    </td>
                                                    <td style="width: 60px;height:30px; border-right: none; border-bottom: none;">
                                                        <asp:Label ID="Label18" runat="server" ForeColor="Red" CssClass="headerCssVal" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sample Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="LblSampQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Sample_Qty") %>'></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table border="1" cellspacing="0" cellpadding="0" style="width: 120px; height: 60px; border-bottom: none; border-top: none;
                                                       border-left: none; border-right: none; border-collapse: collapse; margin: 0">
                                                <tr>
                                                    <td colspan="3" style="text-align: center; border-left: none; border-right: none; border-top: none; border-bottom: none">
                                                        <asp:Label ID="Label6" runat="server" CssClass="headerCssStr" Text="Requisition Qty"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 40px; border-left: none; border-right: none; border-bottom: none">
                                                        <asp:Label ID="Label13" Width="40px" runat="server" CssClass="headerCssStr" Text="Already Made"></asp:Label>
                                                    </td>
                                                    <td style="width: 45px; border-bottom: none; border-right: none">
                                                        <asp:Label ID="Label14" runat="server" Width="45px" CssClass="headerCssStr" Text="Current"></asp:Label>
                                                    </td>
                                                    <td style="width: 40px; border-bottom: none; border-right: none">
                                                        <asp:Label ID="Label15" runat="server" Width="40px" CssClass="headerCssStr" Text="Total"></asp:Label>
                                                    </td>

                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" cellspacing="0" cellpadding="0" style="width: 120px; height: 90px; border-bottom: none; border-top: none; border-left: none; border-right: none; border-collapse: collapse; margin: 0">

                                                <tr>
                                                    <td style="width: 35px;height:30px; border-left: none; border-right: none; border-top: none; border-bottom: none;">
                                                        <asp:Label ID="LblAlMade" runat="server" Width="35px"  CssClass="headerCssVal" Text='<%#GBL.ConvertToFloat(Eval("AlreadyMade").ToString(),2) %>'></asp:Label></td>
                                                    <td style="width: 40px;height:30px; border-top: none; border-bottom: none; border-right: none">
                                                        <asp:TextBox ID="LblCurrent" runat="server" Width="40px" style="text-align:right" CssClass="headerCssVal" Text='<%#GBL.ConvertToFloat(Eval("FinalRequired").ToString(),2) %>'></asp:TextBox>
                                                        <asp:HiddenField ID="HCurrent" runat="server" Value='<%#GBL.ConvertToFloat(Eval("FinalRequired").ToString(),2) %>' />
                                                    </td>
                                                    <td style="width: 40px;height:30px; border-top: none; border-bottom: none; border-right: none">
                                                        <asp:Label ID="LblTotal" runat="server" CssClass="headerCssVal" Text='<%#GBL.ConvertToFloat(Eval("PoTotal_Qty").ToString(),2) %>'></asp:Label></td>
                                                        <asp:HiddenField ID="HTotal" runat="server" Value='<%#GBL.ConvertToFloat(Eval("PoTotal_Qty").ToString(),2) %>' />
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Reason" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:Label ID="LblReason" runat="server" CssClass="headerCssStr" Text='<%#Eval("Extra_Remarks") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:Label ID="LblRemarks" runat="server" CssClass="headerCssStr" Text='<%#Eval("Remark") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Approval Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px">
                                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Style="resize: none" Width="80px" Height="50px" CssClass="CharText" Text='<%#Eval("Approval_Remark") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Attach" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="55px">
                                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemTemplate>
                                               <asp:FileUpload ID="FileUpload1" runat="server" CssClass="fileUpload" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Modify" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px" Visible="false">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LnkOpenPopUp" runat="server" CssClass="headerCssVal" Text=">>"></asp:LinkButton>

                                            <asp:Button ID="TargetButton" runat="server" Style="display: none" />
                                            <asp:ModalPopupExtender ID="ModalPOpModifyReq" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain" BehaviorID="ShowUserInfoModalPopUp" DropShadow="true" TargetControlID="LnkOpenPopUp" RepositionMode="RepositionOnWindowResizeAndScroll" Y="25" CancelControlID="BtnCancel">
                                            </asp:ModalPopupExtender>
                                            <asp:Panel ID="pnlmain" runat="server" Style="display: none" BackColor="WhiteSmoke">
                                                <asp:Button ID="BtnCancel" runat="server" Text="X" />
                                                <asp:Panel ID="UserInfoPanel" runat="server" ScrollBars="Auto" Height="600px" CssClass="BorderStyle">
                                                    wertwet
                                                </asp:Panel>
                                            </asp:Panel>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </td>

                    </tr>

                </table>
       <%--     </ContentTemplate>

        </asp:UpdatePanel>--%>



    </div>
</asp:Content>

