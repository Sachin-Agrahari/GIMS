<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExoortOrder_Updation_IEStyleSMVUpdation" Codebehind="StyleSMVPopup.aspx.cs" %>



<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Src="Style_Creation.ascx" TagName="Style_Creation" TagPrefix="uc1" %>
<%@ Register Src="StyleSMV.ascx" TagName="StyleSMV" TagPrefix="uc2" %>

<%@ Register Src="StyleFilter.ascx" TagName="StyleFilter" TagPrefix="uc3" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>

</head>

<body>

    <form id="form1" runat="server">
        <div >

            <table style="width:200px;">
                <tr>
                    <td style="text-align: left">
                     
                    </td>
                    <td style="text-align: right">
                        <asp:Button ID="BtnSubmit" runat="server" CssClass="Button" OnClick="BtnSubmit_Click" Text=" save " />
                    </td>
                </tr>

                <tr>
                    <td colspan="2" style="text-align: left">
                             <uc1:Style_Creation ID="Style_Creation1" runat="server" />
                        </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: left">
                   
                          <uc2:StyleSMV ID="StyleSMV1" runat="server"  Visible="false"/>
                    </td>
                </tr>
            </table>


        </div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>



      



    </form>
</body>
</html>
