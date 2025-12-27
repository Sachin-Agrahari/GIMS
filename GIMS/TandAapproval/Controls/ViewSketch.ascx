<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_ViewSketch" CodeBehind="ViewSketch.ascx.cs" %>
<style type="text/css">
    .styleCL {
        text-align: Left;
        font-family: Raavi;
        font-size: small;
        padding-left: 10px;
        font-size: 10px;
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


<style type="text/css">
    #myImg {
        border-radius: 5px;
        cursor: pointer;
        transition: 0.3s;
    }

        #myImg:hover {
            opacity: 0.7;
        }

    /* The Modal (background) */
    .modal {
        display: none; /* Hidden by default */
        position: fixed; /* Stay in place */
        z-index: 1; /* Sit on top */
        padding-top: 100px; /* Location of the box */
        left: 0;
        top: 0;
        width: 100%; /* Full width */
        height: 100%; /* Full height */
        overflow: auto; /* Enable scroll if needed */
        background-color: rgb(0,0,0); /* Fallback color */
        background-color: rgba(0,0,0,0.9); /* Black w/ opacity */
    }

    /* Modal Content (image) */
    .modal-content {
        margin: auto;
        display: block;
        width: 80%;
        max-width: 700px;
    }

    /* Caption of Modal Image */
    #caption {
        margin: auto;
        display: block;
        width: 80%;
        max-width: 700px;
        text-align: center;
        color: #ccc;
        padding: 10px 0;
        height: 150px;
    }

    /* Add Animation */
    .modal-content, #caption {
        -webkit-animation-name: zoom;
        -webkit-animation-duration: 0.6s;
        animation-name: zoom;
        animation-duration: 0.6s;
    }

    @-webkit-keyframes zoom {
        from {
            -webkit-transform: scale(0)
        }

        to {
            -webkit-transform: scale(1)
        }
    }

    @keyframes zoom {
        from {
            transform: scale(0)
        }

        to {
            transform: scale(1)
        }
    }

    /* The Close Button */
    .close {
        position: absolute;
        top: 15px;
        right: 35px;
        color: #f1f1f1;
        font-size: 40px;
        font-weight: bold;
        transition: 0.3s;
    }

        .close:hover,
        .close:focus {
            color: #bbb;
            text-decoration: none;
            cursor: pointer;
        }

    /* 100% Image Width on Smaller Screens */
    @media only screen and (max-width: 700px) {
        .modal-content {
            width: 100%;
        }
    }
</style>


<script type="text/javascript">
 

    function spClose() {
        var modal = document.getElementById("myModal");
        modal.style.display = "none";

    }

    function ImageClick(img) {
        var modal = document.getElementById("myModal");

        // Get the image and insert it inside the modal - use its "alt" text as a caption
        var modalImg = document.getElementById("img01");
        var captionText = document.getElementById("caption");

        modal.style.display = "block";
        modalImg.src = img.src;
     //  captionText.innerHTML = this.alt;
    }
 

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
            window.open("/TandAapproval/Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + vals + "&SessionCheck=N&Check=ViewSketch", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");

    }
</script>

<asp:HiddenField ID="hd_KeyNo_ViewSketch" runat="server" />
<img src="/images/Print.jpg" onclick="View()" style="height: 30px; width: 30px;" />
<asp:DataList ID="dl_tvolunteer" runat="server" CellPadding="5" ForeColor="#333333"
    RepeatColumns="6" RepeatDirection="Horizontal" Width="375px">
    <ItemTemplate>
        <table style="border: 1px solid #0489B1; border-collapse: collapse;" width="200px">
            <tr>
                <th style="height: 160px">
                    <input type="checkbox" name="ChkB" style="float: left;" value='<%# Eval("Key_Number") %>' />
                    <%--<asp:ImageButton ID="img1" runat="server" CommandName="KeyDetail" AlternateText="Image Not Found"
                        CommandArgument='<%# Eval("KeyValue") %>' Height="140px" Width="140px" ImageUrl='<%# DataBinder.Eval(Container.DataItem, "SpecSheetID","../getBOMimg.aspx?id={0}") %>' />        --%>
                    <%--<asp:ImageButton ID="ImageButton1" runat="server" CommandName="KeyDetail" AlternateText="Image Not Found"
                        CommandArgument='<%# Eval("KeyValue") %>' Height="140px" Width="140px" ImageUrl='<%# DataBinder.Eval(Container.DataItem, "StyleID","Key_Number","../getBOMimg2.aspx?Key_number={1}&StyleID={0}&Default=1") %>' />                  --%>
                    <asp:Image ID="ImageButton1" runat="server" AlternateText="Image Not Found" CssClass="PopImg" onclick="ImageClick(this)"
                        Height="140px" Width="140px" ImageUrl='<%# String.Format("~/ImageGenerator/getBOMimg2.aspx?Key_number={1}&Style={0}&Default=1", DataBinder.Eval(Container.DataItem, "StyleID"), DataBinder.Eval(Container.DataItem, "Key_Number")) %>' />
                    <br />



                </th>
            </tr>
            <tr>
                <th class="styleCL" style="height: 125px">
                    <div style="height: 12px; padding-bottom: 2px;">
                        Buyer Name :

                                                    <asp:Label ID="lbl_Name" runat="server" Text='<%# Bind("BuyerAlias") %>'></asp:Label>
                    </div>
                    <div style="height: 12px; width: 200px; padding-bottom: 2px;">
                        Brand :
                                                    <asp:Label ID="sd" runat="server" Text='<%# Eval("Brand").ToString().Trim()%>' />
                    </div>
                    <div style="height: 12px; width: 200px; padding-bottom: 2px;">
                        StyleNo :
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("StyleNo").ToString().Trim()%>' />
                    </div>
                    <div style="height: 12px; width: 200px; padding-bottom: 2px;">
                        Description :
                                                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("long_description").ToString().Trim()%>' />
                    </div>
                    <div style="height: 12px; width: 200px; padding-bottom: 2px;">
                        FOB :
                                                                        <asp:Label ID="Label5" runat="server" Text='<%# Eval("FOB").ToString().Trim()%>' />
                    </div>
                    <div style="height: 12px; width: 200px; padding-bottom: 2px;">
                        Ord :
                                                    <%# Eval("Quantity").ToString().Trim() %>
                                                    Ship :
                                                    <%# Eval("Shipped_Quantity").ToString().Trim()%>
                    </div>
                    <div style="height: 12px; padding-bottom: 2px;">
                        Del. :
                                                    <%# Eval("DDate")%>
                    </div>
                    <div style="height: 12px; padding-bottom: 2px;">
                        Prod. Premises :
                                                    <%# Eval("pREMISES")%>
                    </div>
                </th>
            </tr>
        </table>
    </ItemTemplate>
</asp:DataList>

<div id="myModal" class="modal">
    <span class="close" onclick="spClose()">&times;</span>
    <img class="modal-content" id="img01" />
    <div id="caption"></div>
</div>
