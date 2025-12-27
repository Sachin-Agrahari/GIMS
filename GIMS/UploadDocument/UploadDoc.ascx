<%@ Control Language="C#" AutoEventWireup="true" Inherits="UploadDocument_UploadDoc" Codebehind="UploadDoc.ascx.cs" %>
<script type="text/javascript">
    //var validFilesTypes = ["bmp", "gif", "png", "jpg", "jpeg",
    //"doc", "docx", "xls", "xlsx", "rar", "zip", "txt", "pdf"];

    var validFilesTypes = ["pdf", "bmp", "gif", "png", "jpg", "jpeg"];


    function CheckExtension(file) {
        /*global document: false */
        var filePath = file.value;
        var ext = filePath.substring(filePath.lastIndexOf('.') + 1).toLowerCase();
        var isValidFile = false;

        for (var i = 0; i < validFilesTypes.length; i++) {
            if (ext == validFilesTypes[i]) {
                isValidFile = true;
                break;
            }
        }

        if (!isValidFile) {
            file.value = null;
            alert("Invalid File. Valid extensions are:\n\n" + validFilesTypes.join(", "));
        }

        return isValidFile;
    }
</script>

<script type="text/javascript">
    function CheckFile(file, rowindex) {

        var isValidFile = CheckExtension(file);
        if (isValidFile)
            isValidFile = CheckFileSize(file);

        return isValidFile;
    }
</script>

<script type="text/javascript">
    var validFileSize = 15 * 1024 * 1024;

    function CheckFileSize(file) {
        /*global document: false */
        var fileSize = file.files[0].size;
        var isValidFile = false;
        if (fileSize !== 0 && fileSize <= validFileSize) {
            isValidFile = true;
        }
        else {
            file.value = null;
            alert("File Size Should be Greater than 0 and less than 15 MB.");
        }
        return isValidFile;
    }

    function ShowNext() {

        var FileUpload2 = document.getElementById('<%=FileUpload2.ClientID%>');
        if (FileUpload2.className != "Show")
            FileUpload2.className = "Show";
        else
            alert("Only more than two upload allowed.");
    }


</script>
<style type="text/css">
    .TblCss {
        width: 400px;
        border: 1px solid black;
        border-spacing: 0px;
        border-collapse: collapse;
        border-color: red;
        padding-left: 5px;
    }

    table {
        border-collapse: collapse;
    }

    td {
        padding: 0px;
    }

    .Hide {
        display: none;
    }

    .Show {
        display: normal;
    }
</style>
<%--<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePnl1" runat="server">
    <ContentTemplate>--%>



<table style="display: none">
    <tr>
        <td style="font-family: Calibri; font-size: 14px">Uploaded File(s) :-  
          &nbsp;&nbsp;
        </td>
        <td>
            <asp:Repeater ID="RptrDocument" runat="server">
                <ItemTemplate>
                    <asp:HyperLink runat="server" NavigateUrl='<%#Eval("DocumentPath") %>' Target="_blank"
                        Text='<%#Eval("DocumentName") %>' Style="font-family: Calibri; font-size: 12px" />

                </ItemTemplate>
            </asp:Repeater>

        </td>
    </tr>
</table>
<br />

<table class="TblCss">
    <tr>
        <td style="text-align: right">
            <asp:HiddenField ID="HLoginId" runat="server" />
            <asp:HiddenField ID="HCompcode" runat="server" />

            <asp:HiddenField ID="HShowValue" runat="server" />
            <asp:HiddenField ID="HTblName" runat="server" />
            <asp:HiddenField ID="HPageCondition" runat="server" />
            <asp:HiddenField ID="HDetUniqueID1" runat="server" />
            <asp:HiddenField ID="HDetUniqueID2" runat="server" />



        </td>
        <td style="text-align: right">
            <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" />
            <input type="button" value="Add More" onclick="ShowNext();" />
            <asp:Button ID="BtnAddMore" runat="server" Text="Add More" OnClientClick="ShowNext();" Visible="false" />
        </td>
    </tr>

    <tr>
        <td colspan="2" style="padding-left: 5px; padding-right: 5px">

            <asp:DataList ID="DtListUpload" runat="server" OnItemCreated="DtListUpload_ItemCreated" RepeatDirection="Vertical" RepeatLayout="Table" Visible="false">
                <ItemTemplate>
                    <table class="TblCss">
                        <tr>
                            <td>
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="LblFileName" runat="server" Text='<%#Eval("FileName")%>'></asp:Label>
                            </td>
                        </tr>
                    </table>
                </ItemTemplate>
            </asp:DataList>

            <asp:FileUpload ID="FileUpload1" runat="server" onchange="CheckFile(this,1)" Width="80px" />
            <asp:HyperLink ID="HyperLinkFile1" runat="server" Target="_blank"
                Style="font-family: Calibri; font-size: 12px" />
            <br />
            <asp:FileUpload ID="FileUpload2" runat="server" CssClass="Hide" onchange="CheckFile(this,1)" Width="80px" />
            <asp:HyperLink ID="HyperLinkFile2" runat="server" Target="_blank"
                Style="font-family: Calibri; font-size: 12px" />

        </td>
    </tr>
</table>
<%--  </ContentTemplate>
</asp:UpdatePanel>--%>

