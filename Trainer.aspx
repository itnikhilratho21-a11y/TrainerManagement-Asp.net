<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Trainer.aspx.cs" Inherits="TrainerManagement.Trainer" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div>
        <h2>AllTrainer Table</h2>

        

        <asp:GridView ID="gvTrainer" runat="server">  </asp:GridView> 
             <asp:Label ID="lblmassage" runat="server" ></asp:Label>

    </div>

</asp:Content>