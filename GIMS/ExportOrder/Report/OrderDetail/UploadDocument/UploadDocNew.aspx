<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_OrderDetail_UploadDocument_UploadDocNew" Codebehind="UploadDocNew.aspx.cs" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="../../css/UploadDocument/UploadDoc.css" rel="stylesheet" />     
    <script src="../../JS/SampleBuyerOrder/UploadDoc.js"></script>


    <style type="text/css">
 
    </style>
</head>
<body>
    <form id="form1" method="post" runat="server">
          <input type="hidden" = id="Htxtid" />     
        
        <input type="hidden" id="HRefNo" />    
    
        
          
        <div style="height: 20px;">
        </div>
        <div>
            <div style="height: auto; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; width:700px; margin-left: 28px;">                
                <hr />
                <div class="Table" style="width: 100%;">
                    <table>
                                <tr>
                <td style="width:100px"><label id="LblRefNo"></label></td>
                <td><input type="file" id="txtfileupload1" class="txt" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" />
                    <div id="IdPic1" style="Border:1px solid black"></div>

                </td>
                <td><input type="file" id="txtfileupload2" class="txt" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" />
                    <div id="IdPic2" style="Border:1px solid black"></div>
                </td>
                <td><input type="file" id="txtfileupload3" class="txt" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" />
                    <div id="IdPic3" style="Border:1px solid black"></div>
                </td>
                </tr>
                        <tr>
                            <td colspan="4" align="right">
                                <input type="button" id="btnadd" value="Save" class="btn-sm" />
                            </td>
                        </tr>
                        </table> 
                        
                </div>         
             
          
            </div>
        </div>
    </form>
</body>
</html>
