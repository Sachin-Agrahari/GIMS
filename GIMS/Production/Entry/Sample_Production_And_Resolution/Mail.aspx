<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Entry_Sample_Prodcution_N_Solution_Mail" Codebehind="Mail.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title></title>
    <style>
        @page {
            size: auto;
            margin: 0mm;
        }

       .InHead {
            padding-left: 3px;
        }

         .InHeadright {
            text-align: right;
            padding-right: 3px;
        }

         @media screen {
            .myButtons;

        {
            visibility: visible;
        }

        }

         @media print {
            .myButtons;

        {
            visibility: hidden;
        }

        }

        .TblClass td {
            padding-left: 5px;
            padding-right: 5px;
        }
                
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Literal ID="ltrReport" runat="server" />
        </div>
    </form>
</body>
</html>
