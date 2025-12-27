<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeFile="Connector.aspx.cs" Inherits="GIMS.Connector" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <iframe height="700px" width="100%" name="Masteriframe" style="border: none; overflow-y: no-display" id="Masteriframe" runat="server"></iframe>
    <script type="text/javascript">
         let masterIframe = document.getElementById("ContentPlaceHolder1_Masteriframe") 
        let dynamicHeight = window.innerHeight
            masterIframe.style.height = `600px`
 

        if (window.innerHeight > 800) {
            dynamicHeight = dynamicHeight - (window.innerHeight - 800)
            masterIframe.style.height = ` ${dynamicHeight}px`
        } else {
            masterIframe.parentElement.style.overflowY = "scroll"
            masterIframe.style.height = `620px`

        }
    </script>

   

</asp:Content>
