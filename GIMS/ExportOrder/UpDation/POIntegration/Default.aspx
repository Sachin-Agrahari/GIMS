<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_UpDation_POIntegration_Default" Codebehind="Default.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" type="text/css" />
    <script src="/JS/CommnUserControl/grid.locale-en.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" type="text/css" />

    <script>
        function FileUploadChange() {

            var test = new FormData();
            var fileUpload = $("#files").get(0);
            var files = fileUpload.files;
            var extension = files[0].name.replace(/^.*\./, '');
            if (extension.toUpperCase() != 'CSV') {
                alert('File is not compatible ! select (json) type of file.');
                return;
            }
                   
            var FileName = "File.csv";
            $("#hdFileName").val(FileName);
            test.append(files[0].name, files[0], FileName);

            $.ajax({
                url: "Uploader_Handler.ashx",
                type: "POST",
                contentType: false,
                processData: false,
                data: test,
                success: function (result) {           
                    //var FileName = Compcd + Mnth + Year + ".json";
                    //$("#hdFileName").val(FileName);
                    //UploadRecord(FileName);
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input id="hdFileName" type="hidden" />
            <input type="file" id="files" name="files[]" multiple />
            <output id="list"></output>

            <input id="btnUpload" type="button" value="Upload" onclick="FileUploadChange()" />
        </div>
    </form>
</body>
</html>
