<%@ Page Language="C#" AutoEventWireup="true" Inherits="UploadDocument_UploadDocNew" Codebehind="UploadDocNew.aspx.cs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="../css/UploadDocument/UploadDoc.css" rel="stylesheet" />
    <script src="../JS/UploadDocument/UploadDoc-0.4.js"></script>

    <style type="text/css">
 
    </style>
</head>
<body>
    <form id="form1" method="post" runat="server">
        <input type="hidden" id="Htxtid" />

        <input type="hidden" id="HLoginUser" />
        <input type="hidden" id="HFillter" />

        <input type="hidden" id="HMatType" />
        <input type="hidden" id="HMID" />
        <input type="hidden" id="HPrintID" />
        <input type="hidden" id="HColorID" />
        <input type="hidden" id="HQualityID" />
        <input type="hidden" id="HAccType" />
        <input type="hidden" id="HSize" />
        <input type="hidden" id="HPrccess" />
<input type="hidden" id="HDocumentType" />

        <div style="height: 20px;">
        </div>
        <div>
            <div style="height: auto; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; width: 771px; margin-left: 28px;">
                <div class="Table" style="width: 97%; margin-top: 33px;">
                    <div class="Heading">
                        <div class="HeadCell HeadLeft">
                            <p>Style :</p>
                        </div>
                        <div class="HeadCell HeadLeft help-block">
                            <p>
                                <label id="LblStyle" style="width: 104px"></label>
                                <label id="DllStyle" style="width: 104px; display: none;"></label>
                            </p>
                        </div>
                        <div style="width: 21px"></div>
                        <div class="HeadCell HeadRight">
                            <p style="width: 100px">Key Number:</p>
                        </div>
                        <div class="HeadCell HeadLeft help-block">
                            <p>
                                <label id="DllKeynumber"></label>
                            </p>
                        </div>
                    </div>
                </div>
                <hr />
                <div class="Table" style="width: 100%;" id="Appdiv">
                </div>
                <a id="btnaddmore" class="btnadd" href='javascript:void(0)'>Add more ..</a>
                <table style="width: 87%; margin-top: 10px; margin-left: 35px; margin-bottom: 8px; display: none;" id="InsertTable" align="center">
                    <tr>
                        <td id="StyleSpecepic">Style Specific:
                            <input type="checkbox" id="chkStyleSpecifc" name="StyleSpecific" /></td>
                    </tr>
                    <tr style="vertical-align: top;">
                        <td>Document Type:
                            <select id="DllDocType" class="txt" style="width: 131px">
                            </select>
                        </td>
                        <td>
                            <label id="lblTitle">Title:</label>
                            <input type="text" id="txttitle" class="txt" />
                        </td>
                        <td>Upload File:               
                                <input type="file" id="txtfileupload" class="txt" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" />
                        </td>
                        <td>Remark:
                            <textarea id="txtRemark" class="txt"></textarea>
                        </td>

                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td>
                            <input id="btnupdate" type="button" name="tambah" value="Update" class="btnaddup" style="float: right; margin-top: 6px;" /><input id="btnadd" type="button" name="tambah" value="Save" class="btnaddup" style="float: right; margin-top: 6px;" /></td>
                    </tr>
                </table>

            </div>
        </div>
    </form>
</body>
</html>
