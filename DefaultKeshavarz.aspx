<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="DefaultKeshavarz.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPH_RightMenu" runat="Server">
    <meta charset="utf-8" />
       <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, user-scale=no" />
    <script src="Scripts/jquery-3.1.0.min.js"></script>
    <script src="Scripts/bootstrap.min.js"></script>
    <link href="Content/bootstrap-theme.min.css" rel="stylesheet" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <%--<link href="css/MenuRight.css" rel="stylesheet" />--%>
    <link href="css/Button.css" rel="stylesheet" />
    <link href="css/w3.css" rel="stylesheet" />
    <link href="css/Border.css" rel="stylesheet" />
    <link href="css/PanelSetting.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" type="text/css" />
    <link href="css/verticalflyout-1.css" rel="stylesheet" type="text/css" />
    <link href="css/verticalflyout-2.css" rel="stylesheet" type="text/css" />
    <div class="panel-warning" style="height: 450px; background-color: #071585">
        <div class="navbar" id="menuwrapper" style="height: 450px">
            <ul id="ulMain" style="font-family: B Nazanin;" runat="server"> </ul>
        </div>
        </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPH_MainContent" runat="Server">
    <iframe id="mainIFrame" name="mainIFrame" frameborder="0" scrolling="auto" width="800" src="UI/BaseForms/HomePageSSO.aspx" style="height: 1950px; background-color: #c0dcfe;"></iframe>
</asp:Content>
