<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Entry_Approval_SampleGRNApproval_SampleGRNApproval" Codebehind="SampleGRNApproval.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../../../Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../../../../Bootstrap/font-awesome/css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .GridHeader {
            padding: 4px 2px;
            color: #808080;
            border: solid 1px #525252;
            font-size: 0.9em;
        }

            .GridHeader hover {
                padding: 4px 2px;
                color: #525252;
                border: solid 1px #525252;
                font-size: 0.9em;
            }

        .TextNumeric {
            text-align: right;
            width: 40px;
            border: 1px solid;
            font-size: 12px;
        }

        .Button {
            background-color: #2FBDF1;
            border: 1px solid #0DA9D0;
            color-rendering: optimizeQuality;
        }

        .HeaderStyleCenter {
            text-align: center;
        }

        .HeaderStyleLeft {
            text-align: left;
            padding-left: 5px;
        }

        .pager a {
            border: 1px solid #EDF5FF;
            color: #0067A5;
            text-decoration: underline;
            padding: 2px 5px;
        }

        .pager span {
            background-color: #0067A5;
            border: 1px solid #DBEAFF;
            color: #FFFFFF;
            padding: 2px 5px;
        }

        .pager a:hover {
            color: #1E90FF;
        }

        .header {
            color: #FFFFFF;
            width: 221px;
            height: 60px;
            background-color: #808080;
        }

            .header Th:hover {
                color: #ff0000 !important;
                width: 221px;
                height: 60px;
                background-color: #808080 !important;
                text-align: center;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="width: 100%;">
        <center>
            <br />

            <table>
                <tr>
                    <td style="text-align: left; font-weight: bold; font-size: large; font-family: Calibri">Sample GRN Approval</td>
                    <td style="text-align: right">
                        <asp:Button ID="BtnApprove" runat="server" Text="Approve" class="btn btn-default active" OnClick="BtnApprove_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">

                        <asp:HiddenField ID="HCompcode" runat="server" />
                        <asp:GridView ID="GVSampleGRNApproval" runat="server" AutoGenerateColumns="false" Width="950px" CssClass="table table-bordered table-hover active"
                            AllowPaging="true" PageSize="8" PagerSettings-FirstPageText="First" PagerSettings-LastPageText="Last" OnPageIndexChanging="GVSampleGRNApproval_PageIndexChanging" EmptyDataText="No record Found.">
                            <PagerStyle CssClass="pager active"></PagerStyle>

                            <Columns>
                                <asp:TemplateField HeaderStyle-Width="20px" HeaderStyle-CssClass="header">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="ChkSelect" Style="padding-left: 5px" runat="server" />
                                        <asp:HiddenField ID="HMatType" runat="server" Value='<%#Eval("MatType") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="100px" HeaderText="GRN No " HeaderStyle-CssClass="header">
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                    <ItemTemplate>
                                        <asp:Label ID="LblGRN_No" runat="server" Text='<%#Eval("Grn_no") %>'></asp:Label>

                                        <asp:HiddenField ID="HGRNID" runat="server" Value='<%#Eval("ID") %>' />

                                        <asp:Label ID="LblGRNDate" runat="server" Text='<%#Eval("Grn_dt") %>'></asp:Label>

                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="120px" HeaderText="Invoice NO." HeaderStyle-CssClass="header">
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />

                                    <ItemTemplate>
                                        <asp:Label ID="LblInvoice_no" runat="server" Text='<%#Eval("Invoice_no") %>'></asp:Label>
                                        <br />
                                        <asp:Label ID="Label1" runat="server" Text='<%#Eval("invoice_dt") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="280px" HeaderText="Item" HeaderStyle-CssClass="header">
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                    <ItemTemplate>
                                        <asp:Label ID="LblItem" runat="server" Text='<%#Eval("Item") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="200px" HeaderText="Vendor" HeaderStyle-CssClass="header">
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />

                                    <ItemTemplate>
                                        <asp:Label ID="LblVendor" runat="server" Text='<%#Eval("Vendor") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="20px" HeaderText="Rate" HeaderStyle-CssClass="header">
                                    <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />

                                    <ItemTemplate>
                                        <asp:Label ID="Lblrate" Style="padding-right: 5px" runat="server" Text='<%#Eval("rate") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="20px" HeaderText="UOM" HeaderStyle-CssClass="header">
                                    <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />

                                    <ItemTemplate>
                                        <asp:Label ID="LblUOM" runat="server" Text='<%#Eval("UOM") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Rec Qty" HeaderStyle-CssClass="header">
                                    <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />
                                    <ItemTemplate>
                                        <asp:Label ID="LblRecvd_qty" Style="padding-right: 5px" runat="server" Text='<%#Eval("Recvd_qty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="40px" HeaderText="Amount" HeaderStyle-CssClass="header">
                                    <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />
                                    <ItemTemplate>
                                        <asp:Label ID="LblValue" Style="padding-right: 5px" runat="server" Text='<%#Eval("Value") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </center>
    </div>
</asp:Content>

