<%@ Page Language="C#" AutoEventWireup="true" Inherits="_Default" CodeFile="Default.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Richa Group</title>
    <link rel="icon" href="~/images/Masterimg.png" type="image/png" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <style>
    body {
      display: flex;
      justify-content: center;
      align-items: center;
      height: 100vh;
      background-color: #f8f9fa;
    }
    .redirect-container {
      text-align: center;
      padding: 30px;
      border: 1px solid #dee2e6;
      border-radius: 8px;
      background-color: #ffffff;
      box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
    }
    .redirect-container a {
      font-size: 1.2rem;
      font-weight: bold;
      text-decoration: none;
    }
    .redirect-container a:hover {
      color: #0d6efd;
    }
  </style>

</head>
<body>
    <form id="form1" runat="server" style="height: auto">
        <div class="redirect-container">
            <h2>We are moving to http://gims.richagroup.com</h2>
            <p class="mt-3">
                Please click on the link to proceed:
          <a href="http://gims.richagroup.com" target="_blank" class="text-primary">Click here</a>
            </p>
        </div>
   
    </form>
</body>
</html>
