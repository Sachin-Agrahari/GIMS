<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_Report_SewingCostComparison_SewingCost" Codebehind="Default.aspx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .select {
            padding: 1px;
            margin: 0;
            background: #f8f8f8;
            color: #888;
            border-style: ridge;
            outline: none;
            display: inline-block;
            background-image: url("Images/downarrow.png");
            appearance: none;
            cursor: pointer;
            width: 100px;
            height: 22px;
        }

        .Text {
            padding: 1px;
            margin: 0;
            background: #f8f8f8;
            color: #888;
            border-style: ridge;
            outline: none;
            display: inline-block;
            background-image: url("Images/downarrow.png");
            appearance: none;
            cursor: pointer;
            width: 80px;
            height: 15px;
        }

        .text_box-small {
            width: 130px;
            height: 22px;
            border: 1px solid #5a5a5a;
            font-family: Arial, Helvetica, sans-serif;
            color: #000000;
            font-size: 12px;
        }

        .dropdown {
            width: 268px;
            height: 25px;
            vertical-align: middle;
            padding: 2px 0 0 0;
            border: 1px solid #5a5a5a;
            font-family: Arial, Helvetica, sans-serif;
            color: #000000;
            font-size: 12px;
        }


        .BorderStyle {
            background-color: #FFFFFF;
            width: 750px;
            height: 400px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }

        .BorderStyle2 {
            background-color: #FFFFFF;
            width: 750px;
            height: 650px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .None {
            display: none;
        }
        .auto-style2 {
            width: 8%;
        }
        .auto-style3 {
            width: 9%;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function WaterMark(txtName, event) {
            var defaultText = "Enter Username Here";
            // Condition to check textbox length and event type
            if (txtName.value.length == 0 & event.type == "blur") {
                //if condition true then setting text color and default text in textbox
                txtName.style.color = "Gray";
                txtName.value = defaultText;
            }
            // Condition to check textbox value and event type
            if (txtName.value == defaultText & event.type == "focus") {
                txtName.style.color = "black";
                txtName.value = "";
            }
        }




        /* <![CDATA[ */
        var cancelDropDownClosing = false;
        function StopPropagation(e) {
            //cancel bubbling
            e.cancelBubble = true;
            if (e.stopPropagation) {
                e.stopPropagation();
            }
        }


        //this method removes the ending comma from a string
        function removeLastComma(str) {
            return str.replace(/,$/, "");
        }
        function OnClientDropDownClosingHandler(sender, e) {
            //do not close the second combo if
            //a checkbox from the first is clicked
            e.set_cancel(cancelDropDownClosing);
        }




    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

  

    
      
        <table width="100%">
            
            <tr>
                <td align="left" class="auto-style2">&nbsp;</td>

                <td align="left" style="font-family: Calibri" colspan="2"><strong>Sewing Cost Compairson</strong></td>
                <td align="left" style="font-family: Calibri">

                    &nbsp;</td>

                <td  runat="server" align="left" style="font-family: Calibri">&nbsp;</td>

                <td align="left" style="font-family: Calibri">&nbsp;</td> 
                   
                <td align="left" style="font-family: Calibri" class="auto-style3">&nbsp;</td>
                <td align="left" style="font-family: Calibri" class="auto-style3">&nbsp;</td>
                <td align="left" style="font-family: Calibri" class="auto-style3">&nbsp;</td>
                <td align="left" style="width: 10%">&nbsp;</td>
            </tr>

            <tr>
                <td align="left" class="auto-style2"></td>

                <td align="left" style="font-family: Calibri">Premises</td>
                <%# Eval("Buyer") %>
                <td align="left" style="font-family: Calibri">Status</td>
                <td align="left" style="font-family: Calibri">

                    From</td>

                <td  runat="server" align="left" style="font-family: Calibri">To</td>

                <td align="left" style="font-family: Calibri">Buyer</td> 
                   
                <td align="left" style="font-family: Calibri" class="auto-style3">Brand</td>
                <td align="left" style="font-family: Calibri" class="auto-style3">Style</td>
                <td align="left" style="font-family: Calibri" class="auto-style3">Key Number</td>
                <td align="left" style="width: 10%"></td>
            </tr>
            <tr>
                <td align="left" class="auto-style2"></td>
                <td align="left" style="width: 12%; font-family: Calibri">

                     <telerik:RadComboBox ID="RCB_Premisis" runat="server" Width="80px"  Skin="Office2007" AllowCustomText="false" CheckBoxes="true" 
                        AutoPostBack="true" AppendDataBoundItems="True" Filter="StartsWith" OnTextChanged="RCB_Premisis_TextChanged">                       
                    </telerik:RadComboBox>
                </td>
                <td align="left" style="width: 12%">
                    <telerik:RadComboBox ID="RCB_ShippedStatus" runat="server" Width="80px" Skin="Office2007" AllowCustomText="false"
                        AutoPostBack="true" AppendDataBoundItems="True" Filter="StartsWith" OnSelectedIndexChanged="RCB_ShippedStatus_SelectedIndexChanged">
                        <Items>
                            <telerik:RadComboBoxItem Text="UnShipped" Value="0" runat="server" />
                            <telerik:RadComboBoxItem Text="Shipped" Value="1" runat="server"  />
                        </Items>
                    </telerik:RadComboBox>

                </td>

                <td align="left" style="width: 8%" >
                    <span id="span_DateFrom" runat="server" style="font-family: Calibri">
                    <asp:TextBox ID="txt_DateFrom" runat="server" AutoPostBack="True" BorderColor="#99CCFF" Font-Names="Calibri" Font-Size="Small" 
                        OnTextChanged="txt_DateFrom_TextChanged" SkinID="Office2007" Width="100px"></asp:TextBox>
                    <asp:CalendarExtender ID="txt_DateFrom_CalendarExtender" runat="server" Format="dd-MMM-yyyy" TargetControlID="txt_DateFrom">
                    </asp:CalendarExtender>
                    </span>
                </td>

            
                <td   align="left" style="width: 8%" >
                    <asp:TextBox ID="txt_DateTo" runat="server" AutoPostBack="True" BorderColor="#99CCFF"  Font-Names="Calibri" Font-Size="Small" 
                        OnTextChanged="txt_DateTo_TextChanged" SkinID="Office2007" Width="100px"></asp:TextBox>
                    <asp:CalendarExtender ID="txt_DateTo_CalendarExtender" runat="server" Format="dd-MMM-yyyy"  TargetControlID="txt_DateTo">
                    </asp:CalendarExtender>
                </td>

            
              
                <td align="left" style="width:10%">

               

                    <telerik:RadComboBox ID="RCB_Buyer" runat="server" Width="80px" Skin="Office2007" AllowCustomText="false"
                        AutoPostBack="true" AppendDataBoundItems="True" Filter="StartsWith" OnSelectedIndexChanged="RCB_Buyer_SelectedIndexChanged">
                             <ItemTemplate>
                       <asp:Label runat="server" ID="lblItem" >             <%# Eval("Buyer") %> 
                                </asp:Label>
                                 </ItemTemplate>
                    </telerik:RadComboBox>

                </td>
                <td align="left" class="auto-style3">

               

                     <telerik:RadComboBox ID="RCB_Brand" runat="server" Width="80px" Skin="Office2007" AppendDataBoundItems="true" AllowCustomText="true"
                        OnSelectedIndexChanged="RCB_Brand_SelectedIndexChanged"
                        AutoPostBack="true" Filter="StartsWith" ZIndex="8000">
                        <Items>
                            <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                        </Items>
                    </telerik:RadComboBox>

                </td>
                <td align="left" class="auto-style3">
                   
               

                 <telerik:RadComboBox ID="RCB_Style" runat="server" Width="80px" Skin="Office2007" AppendDataBoundItems="true" AllowCustomText="true"
                        AutoPostBack="true" Filter="StartsWith" OnTextChanged="RCB_Style_TextChanged" ZIndex="8000">
                        <Items>
                            <telerik:RadComboBoxItem Text="- Select -" Value="0" Selected="true" />
                        </Items>
                    </telerik:RadComboBox>

                </td>
                <td align="left" class="auto-style3">
              
               

                         <telerik:RadComboBox ID="RCB_KeyNumber" runat="server" Width="120px" AutoPostBack="true" Skin="Office2007" Filter="StartsWith"
                        AppendDataBoundItems="true" AllowCustomText="true" DropDownWidth="150px" OnTextChanged="RCB_KeyNumber_TextChanged" ZIndex="8000">
                        <Items>
                            <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                        </Items>
                    </telerik:RadComboBox>

                </td>
                <td align="left" style="width: 10%"></td>

            </tr>
            <tr >
                <td align="left" class="auto-style2"></td>
                <td align="left" style=""></td>
                <td align="left" style="font-family: Calibri"></td>
                <td align="right" style="font-family: Calibri">
                    &nbsp;</td>
                <td align="right" style="font-family: Calibri">
                   
                    <asp:Button ID="btn_Execute" runat="server" Text="Execute" OnClick="btn_Execute_Click1" />
                   
                </td>
                <td align="left" style="font-family: Calibri">
                    <asp:Button ID="btn_Execute0" runat="server" OnClick="btn_Execute_Click1" Text="Execute" CssClass="None" />
                </td>
                <td colspan="4" align="left" style="font-family: Calibri; color: #0099CC; font-size: 14px;"></td>

            </tr>
            </table>
    

    <asp:hiddenfield id="hd_KeyNumbers" runat="server" />
    <asp:panel id="Panel_PlaceHolder" runat="server" width="100%">
        <center>
            <table width="1000px"><tr><td>
                <asp:Literal ID="ltRep" runat="server" />
                </td></tr></table>
        </center>
    </asp:panel>
  
   
    <br />
    <br />

   
</asp:Content>

