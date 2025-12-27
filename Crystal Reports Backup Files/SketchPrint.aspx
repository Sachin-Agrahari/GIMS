<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Entry_IssueChallan_SketchPrint" Codebehind="SketchPrint.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>

    <script>

        var URL = "SketchPrint.aspx";
        $(document).ready(function () {
         
            $("#btnView").click(function () {
                if ($("#txtFileIndex").val() == "")
                {
                    alert("Enter Fileindex No.");
                    return;
                }
                SketchData("", $("#txtFileIndex").val());
            });

            $("#btnPrint").click(function () {
                printDiv("AccData");
            });
        });

        function printDiv(divID) {
            var divToPrint = document.getElementById(divID);

            var newWin = window.open('', 'Print-Window');

            newWin.document.open();
            var style = " <style type='text/css'>    @media print {     @page {   margin: 0;    size:portrait;   } body {  margin: 1.6cm; } } </style>";
            newWin.document.write('<html><head> '+ style + ' </head><body onload="window.print()">' + divToPrint.innerHTML + '</body></html>');

            newWin.document.close();

            setTimeout(function () { newWin.close(); }, 10);


        }

        function SketchData(Compcode, FileIndex) {     
            var Strtable = "";         

            var rowCount = 1;// $("input[name='Rdstyle']:checked").val();

          ;

           
            $.ajax({
                type: 'GET',
                url: URL + "/BindSketch",
                data: { Compcode: JSON.stringify(Compcode), FileIndex: JSON.stringify(FileIndex) },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {

                    var i = 0;
                    for (i = 0; i < 3; i++) {
                        rowCount = 1;
                        $.each(response.d, function () {

                            if (rowCount == 1) {
                                Strtable += "<br/> <table  border='1' cellpadding='2' cellspacing='2'  style='border-collapse: collapse;width:800px; height: 200px;font-family: Calibri;font-size:15px'>";
                                Strtable += " <tr><td colspan=3 style='text-align:Right;'> <b>" + this.FileIndex + "</b> </td> ";
                            }

                            if (rowCount % 3 == 1)
                                Strtable += '</tr><tr>';

                            Strtable += '<td style="text-align:left;width:266px;' + (rowCount < 4 ? 'border-bottom: 1px solid black;' : '') + '"><b>' + this.Accessory + '</b> ';
                            Strtable += this.Size + ' <br/> ';
                            Strtable += this.Type + ' <br/>';
                            Strtable += this.Colour + "</td>";

                            rowCount++;

                        });

                        Strtable += "</tr></Table>";
                    }
                    $("#AccData").empty()
                    $("#AccData").append(Strtable);                  
                }
            });
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        File Index No. <input id="txtFileIndex" type="text" style="width:50px" /> <input id="btnView" value="View" type="button" /> <input id="btnPrint" value="Print" type="button" />
    <div id="AccData" >    
    </div>
    </form>
</body>
</html>
