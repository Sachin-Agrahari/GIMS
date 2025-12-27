<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMaster.master" AutoEventWireup="true" CodeFile="User_Right.aspx.cs" Inherits="Forms_Permission_User_Right" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>

    <script src="/JS/CommnUserControl/jquery-ui.min.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script src="/JS/Permission_Js/Permission_Js.js"></script>    
   

    <style type="text/css">
        .HeadStyle {
            font-family: Calibri;
            font-size: 13px;
            font-weight: bold;
        }

        .CLocation {
            font-family: Calibri;
            font-size: 13px;
            font-weight: bold;
        }

        .CMnuLocation {
            font-family: Calibri;
            font-size: 13px;
            font-weight: bold;
        }

        #TBlLocation {
            border-spacing: 10px;
        }

        #TBlMenuWiseLocation {
            border-spacing: 10px;
        }

        #gs_Menu_Name {
            width: 450px !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <center>
     <table style="width: 1100px">
        <tr>
            <td class="HeadStyle">
                 <input type="checkbox" id="ChkPadsUsers" checked="checked" />
                User</td>
            <td class="HeadStyle">:</td>
            <td>
                <div id="DDLUser"></div>
              
            </td>
             <td><b>Rights Copy</b>   <input type="checkbox" id="ChkCopyRights" /> </td>
            <td class="HeadStyle">Default Page</td>
            <td>:</td>
            <td>
                <div id="DDLDefaultPage"></div>
            </td>

            <td class="HeadStyle">Premises  <input type="checkbox" id="ChkPremises" /></td>

            <td class="HeadStyle">  <select ID="ddl_RightsType">
                    <option value="GIMS" selected="selected">GIMS</option>
                    <option value="Finance">Finance</option>                    
                </select></td>

            <td class="HeadStyle">
                <select ID="ddl_ParentPage">                          
                </select>
            </td>
            <td>
                <input type="button" id="Btnsubmit" value="Submit" class="btnNew" />
            </td>
        </tr>
        <tr>
            <td colspan="13">
                <hr style="border: none; height: 1px; background-color: black" />
            </td>

        </tr>

        <tr>
            <td colspan="13">
                <table id="TblPermission">
                </table>
            </td>

        </tr>
    </table>
</center>
    <div id="DialogLocation" style="display: none">
        <table style="width: 100%;">
            <tr>
                <td>
                    <table id="TBlLocation"></table>
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
            </tr>

            <tr>
                <td align="center">
                    <input type="button" id="btnAddLocation" value="Done" class="btnNew" />
                </td>
            </tr>
        </table>
    </div>
    <div id="DialogMenuWiseLocation" style="display: none">
        <table style="width: 100%;">
            <tr>
                <td>
                    <table id="TBlMenuWiseLocation"></table>
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
            </tr>

            <tr>
                <td align="center">
                    <input type="button" id="btnAddMenuLocation" value="Done" class="btnNew" />
                </td>
            </tr>
        </table>
    </div>
    <div id="DialogSubReport" style="display: none">
        <table style="width: 100%;">
            <tr>
                <td>
                    <table id="TBlSubReport"></table>
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td align="center">
                    <input type="button" id="btnSubRepoprt" value="Done" class="btnNew" />
                </td>
            </tr>
        </table>
    </div>
    <div id="DialogGenSubRights" style="display: none">
        <table id="TBlSubRights"></table>
    </div>
    <div id="DialogCopyRightsUser" style="display: none">
            <b> Old User Name: </b>  <div id="DvOldUserName"></div> 
       </div>

    <div id="DvConfirm" style="display:none">
        <label id="lblMsg">Are you sure to save ?</label>
    </div>
</asp:Content>

