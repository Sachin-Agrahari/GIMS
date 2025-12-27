<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_ViewSketch" Codebehind="ViewSketch.ascx.cs" %>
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
</style>

<script>
    function View() {
    
        //var favorite = [];
        //$.each($("input[name='ChkB']:checked"), function () {
        //    alert($(this).val());
        //});
        //alert("My favourite Style are: " + favorite.join(", "));

        var checkboxes = document.getElementsByName('ChkB');
        var vals = "";
        for (var i = 0, n = checkboxes.length; i < n; i++) {
            if (checkboxes[i].checked) {
                vals += "," + checkboxes[i].value;
            }
        }


        if (vals != "")
            window.open("/TandAapproval/Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + vals + "&Check=ViewSketch", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    }
</script>

<asp:HiddenField ID="hd_KeyNo_ViewSketch" runat="server" />
<img src="/images/Print.jpg" onclick="View()" style="height:30px;width:30px;" />
<asp:DataList ID="dl_tvolunteer" runat="server" CellPadding="5" ForeColor="#333333"
    RepeatColumns="6" RepeatDirection="Horizontal" Width="375px">
    <ItemTemplate>
        <table style="border: 1px solid #0489B1; border-collapse: collapse;" width="200px">
            <tr>
                <th style="height: 160px">
                       <input type="checkbox" name="ChkB" style="float:left;" value='<%# Eval("Key_Number") %>'  />
                    <asp:ImageButton ID="img1" runat="server" CommandName="KeyDetail" AlternateText="Image Not Found"
                        CommandArgument='<%# Eval("KeyValue") %>' Height="140px" Width="140px" ImageUrl='<%# DataBinder.Eval(Container.DataItem, "SpecSheetID","../getBOMimg.aspx?id={0}") %>' />                  
                    <br />
                </th>
            </tr>
            <tr>
                <th class="styleCL" style="height: 105px">
                    <div style="height: 12px">
                        Buyer Name :

                                                    <asp:Label ID="lbl_Name" runat="server" Text='<%# Bind("BuyerAlias") %>'></asp:Label>
                    </div>
                    <div style="height: 12px; width: 200px;">
                        Brand :
                                                    <asp:Label ID="sd" runat="server" Text='<%# Eval("Brand").ToString().Trim()%>' />
                    </div>
                    <div style="height: 12px; width: 200px;">
                        StyleNo :
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("StyleNo").ToString().Trim()%>' />
                    </div>
                    <div style="height: 12px; width: 200px;">
                        Des. :
                                                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("long_description").ToString().Trim()%>' />
                    </div>
                    <div style="height: 12px; width: 200px;">
                                            FOB :
                                                                        <asp:Label ID="Label5" runat="server" Text='<%# Eval("FOB").ToString().Trim()%>' />
                                        </div>
                    <div style="height: 12px; width: 200px;">
                        Ord :
                                                    <%# Eval("Quantity").ToString().Trim() %>
                                                    Ship :
                                                    <%# Eval("Shipped_Quantity").ToString().Trim()%>
                    </div>
                    <div style="height: 12px">
                        Del. :
                                                    <%# Eval("DDate")%>
                    </div>
                    <div style="height: 12px">
                        Prod. Premises :
                                                    <%# Eval("pREMISES")%>
                     
                    </div>
                </th>
            </tr>
        </table>
    </ItemTemplate>
</asp:DataList>