<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="top-albuns.aspx.cs" Inherits="RadioOficial.top_albuns" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="top-albuns-style.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>


        <!--Parte nova adicionada ao Main-->


        <!--Banner-->
        <div id="banner">
            <h3 id="texto-banner">
                <div>Top Albuns</div>
                <div style="font-size: 20px;">Os albuns mais bem avaliados</div>
            </h3>
        </div>

        <asp:Repeater ID="Albuns" OnItemDataBound="Albuns_ItemDataBound" OnItemCommand="Albuns_ItemCommand" runat="server">
            <ItemTemplate>
                <asp:LinkButton ID="LinkButton1" Style="padding-bottom:20px;text-decoration: none;" CommandName="ira" runat="server">
                    <!--Bloco do Álbum ou Música-->
                    <div id="bloco-base">
                        <asp:Image ID="Imagems" Height="178px" Width="178px" ImageUrl="~/Cover-album.png" runat="server" />
                        <div id="info-album">

                            <!--Texto dentro do Álbum ou Música-->
                            <h3 style="font-size: 25px; color: white; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                                <asp:Label ID="Nome" runat="server" Text="Label"></asp:Label>
                                <span>-</span>
                                <asp:Label ID="Banda" runat="server" Text="Label"></asp:Label>
                            </h3>
                            <h3 style="font-size: 20px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                                <asp:Label ID="Data" runat="server" Text="Label"></asp:Label>
                            </h3>
                            <h3 style="font-size: 20px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0; margin-bottom: 10px;">
                                <asp:Label ID="Genero" runat="server" Text="Label"></asp:Label>
                            </h3>
                            <h3 style="font-size: 40px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                                <img src="IMGS bases/Estrela.png">
                                <span style="color: rgb(4, 202, 4)">Nota</span>
                                <asp:Label ID="Nota" runat="server" Text="Label"></asp:Label>
                            </h3>
                        </div>
                    </div>
                </asp:LinkButton>
            </ItemTemplate>
        </asp:Repeater>

    </main>

    <script>    
    const imagens = [
        "IMGSposters/img1.png",
        "IMGSposters/img2.png",
        "IMGSposters/img3.png",
        "IMGSposters/img4.png",
        "IMGSposters/img5.png",
        "IMGSposters/img6.png",
        "IMGSposters/img7.png",
        "IMGSposters/img8.png",
        "IMGSposters/img9.png",
        "IMGSposters/img10.png",
        "IMGSposters/img11.png",
        "IMGSposters/img12.png",
        "IMGSposters/img13.png",
        "IMGSposters/img14.png",
        "IMGSposters/img15.png"
    ];

    let indice = 0;
    const img = document.getElementById("banner");

    window.onload = function () {
        indice = Math.floor(Math.random() * imagens.length);
        img.style.backgroundImage = "url('" + imagens[indice] + "')";;
    };
    </script>

</asp:Content>
