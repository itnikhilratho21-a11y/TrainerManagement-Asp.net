<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Home.aspx.cs"
    Inherits="TrainerManagement.Home"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Hello, Welcome to Webform Application</h2>
    <h2>Home page Content</h2>

    <input type="text" id="txt1" runat="server" /><br />

    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>

    <br /><br />

    <asp:Button ID="Button1" runat="server"
        Text="Aspx Button1"
        OnClick="btnLoad_Click" />

</asp:Content>

