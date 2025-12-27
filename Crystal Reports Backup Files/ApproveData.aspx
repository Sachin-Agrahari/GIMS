<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_FabricReqApproval_ApproveData" Codebehind="ApproveData.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <script type="text/javascript">
        $(document).ready(function () {

            $("#BtnGetReport").click(function () {
                // alert("asdfjh");
                 openPopup();
               
            });
        });


        function openPopup() {
            var all = GetAllReqno();            
            all = "'" + all + "'";
           
            $.ajax({
                type: 'POST',
                url: "ApproveData.aspx/CallCurrentReport",
                data: "{ReqNos:}",
                data: "{ReqNos:" + JSON.stringify(all) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {

                    var recipe = window.open('', 'RecipeWindow', 'width=600,height=600');
                    var html = '<html><head><title>Print Your Recipe</title></head><body><div id="myprintrecipe" align="center"><b>Approved Requisition </b><br/> ' + response.d + '</div></body></html>';
                    recipe.document.open();
                    recipe.document.write(html);
                    recipe.document.close();

                    return false;

                   
                }
            });
        }

        function GetAllReqno() {
            var ratings = document.getElementsByName("chk1");
            var Allreqnos = "";
            for (var i = 0; i < ratings.length; i++) {
                if (ratings[i].checked) {
                    rating = ratings[i].value;
                    Allreqnos += rating + ",";



                }
            }
            return Allreqnos.slice(0,-1);
        }
    </script>


    


    <style type="text/css">
        .auto-style1 {
            width: 194px;
        }
        .auto-style2 {
            width: 236px;
        }
        .auto-style3 {
            width: 224px;
        }
    </style>


    


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table width="1200px">
        <tr style="vertical-align:central">
            <td class="auto-style1" > CompCode&nbsp; : 
                <asp:DropDownList ID="DDL_CompCode" runat="server" ></asp:DropDownList></td>
            <td class="auto-style2" >
                 <span >From Date   
                 : </span>   
                <asp:TextBox ID="txtfrom" runat="server" ></asp:TextBox>
                <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtfrom" Format="dd-MMM-yyyy"></asp:CalendarExtender>
            </td>
            <td class="auto-style3" >
                <span >To Date
                :&nbsp; </span>
                <asp:TextBox ID="txtTo" runat="server" ></asp:TextBox>
                <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
            </td>
            <td>
                <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click"  height="26px" width="56px" />
                <input type="button" id="BtnGetReport" value="Report"  />
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Literal ID="ltBody" runat="server"></asp:Literal>
            </td>
        </tr>
    </table>
    
</asp:Content>

