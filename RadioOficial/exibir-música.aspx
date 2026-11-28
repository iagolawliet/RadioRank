<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="exibir-música.aspx.cs" Inherits="RadioOficial.exibir_música" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="exibir-música-style.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>

        <!--Bloco do Álbum ou Música-->
        <div id="bloco-base">
            <asp:Image ID="imagemalbum" Height="176px" Width="176px" ImageUrl="~/Cover-album.png" runat="server" />
            <div id="info-album">

                <!--Texto dentro do Álbum ou Música-->
                <h3 style="font-size: 25px; color: white; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                    <asp:Label ID="Nome" runat="server" Text="Label"></asp:Label>
                    <span>-</span>
                    <asp:Label ID="Banda" runat="server" Text="Label"></asp:Label>
                </h3>
                <h3 style="font-size: 20px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                    <asp:Label ID="Album" runat="server" Text="Label"></asp:Label>
                    <span>-</span>
                    <span>Nº da faixa</span>
                    <asp:Label ID="Faixa" runat="server" Text="Label"></asp:Label>
                </h3>
                <h3 style="font-size: 20px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0; margin-bottom: 10px;">
                    <asp:Label ID="Genero" runat="server" Text="Label"></asp:Label>
                </h3>
                <asp:Button ID="editar" OnClick="editar_Click" Visible="false" runat="server" Text="Editar" />
                <h3 style="font-size: 40px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                    <img src="IMGS bases/Estrela.png">
                    <span style="color: rgb(4, 202, 4)">Nota: </span>
                    <asp:Label ID="Nota" Style="color: rgb(4, 202, 4)" runat="server" Text="Label"></asp:Label>

                </h3>
            </div>
        </div>

        <hr style="margin-top: 50px; margin-bottom: 20px; margin-left: 300px; width: 1320px;">

        <!--Texto do Usúario-->
        <!--Texto do Usúario-->
        <h3 style="font-size: 40px; color: gray; font-family: Arial, Helvetica, sans-serif; margin: 0; margin-left: 300px;">Review</h3>
        <div style="margin-left: 300px; margin-right: 300px; background-color: rgb(41, 41, 41); border-radius: 5px; padding: 10px; padding-bottom: 20px; margin-bottom: 80px;">
            <div style="font-size: 20px; color: white; font-family: Arial, Helvetica, sans-serif; width: 1320px; word-wrap: break-word; margin-left: 15px;">


                <p>
                    <asp:Label ID="resenha" runat="server" Text="Label"></asp:Label>
                </p>
            </div>
        </div>



    </main>
</asp:Content>
