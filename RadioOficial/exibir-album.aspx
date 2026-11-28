<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="exibir-album.aspx.cs" Inherits="RadioOficial.exibiralbum" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="exibir-album-style.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <main>

        <!--Bloco do Álbum ou Música-->
        <div id="bloco-base">
            <asp:Image ID="Imagemalbum" Height="200px" Width="200px" runat="server" />
            <div id="info-album">

                <!--Texto dentro do Álbum ou Música-->
                <h3 style="font-size: 25px; color: white; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                    <asp:Label ID="Nome" runat="server" Text="Label"></asp:Label>
                    <%--<span>Classificação</span>
                    <span>Nome do Álbum</span>
                    <span>-</span>
                    <span>Nome da Banda</span>--%>
                </h3>
                <h3 style="font-size: 20px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                    <asp:Label ID="dataLancamento" runat="server" Text="Label"></asp:Label>

                </h3>
                <h3 style="font-size: 20px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0; margin-bottom: 10px;">
                    <asp:Label ID="generos" runat="server" Text="Label"></asp:Label>

                </h3>
                <asp:Button ID="editar" Visible="false" OnClick="editar_Click" runat="server" Text="Editar" />
                <h3 style="font-size: 40px; color: cyan; font-family: Arial, Helvetica, sans-serif; margin: 0;">
                    <img src="IMGS bases/Estrela.png">
                    <span style="color: rgb(4, 202, 4)">Nota: </span>
                    <asp:Label ID="nota" runat="server" Text="Label"></asp:Label>


                </h3>
            </div>
        </div>

        <hr style="margin-top: 50px; margin-bottom: 20px; margin-left: 300px; width: 1320px;">

        <!--Titulo Faixas-->
        <h3 style="font-size: 40px; color: gray; font-family: Arial, Helvetica, sans-serif; margin: 0; margin-left: 300px;">Faixas</h3>

        <div style="margin-left: 300px; margin-right: 300px; background-color: rgb(41, 41, 41); border-radius: 5px; padding: 10px;">
            <h3 style="display: flex; justify-content: space-between; color: white; font-family: Arial, Helvetica, sans-serif; margin-left: 15px;">
                <%--<span style="width: 100px;">Nº Faixa</span>
                <span style="flex: 1; text-align: left;">Nome da Faixa</span>


                <span style="width: 50px; text-align: right; color: rgb(4, 202, 4);">Nota</span>--%>
                <asp:Repeater ID="RepeaterMusica" OnItemDataBound="RepeaterMusica_ItemDataBound" OnItemCommand="RepeaterMusica_ItemCommand" runat="server">
    <ItemTemplate>
        
    <asp:LinkButton ID="botaoMusica" Style="text-decoration: none;" CommandName="ira" runat="server">
        <asp:Label style="color: white; font-family: Arial, Helvetica, sans-serif; margin-left: 15px;" ID="NumeroFaixa" runat="server"></asp:Label>
        <asp:Label style="color: white; font-family: Arial, Helvetica, sans-serif; margin-left: 15px;" ID="NomeFaixa" runat="server"></asp:Label>
        <asp:Label style="color: white; font-family: Arial, Helvetica, sans-serif; margin-left: 15px; float:right; " ID="NotaFaixa" runat="server"></asp:Label>
      
        </asp:LinkButton>
        </ItemTemplate>
</asp:Repeater>
            </h3>
            
        </div>

         

        <hr style="margin-top: 50px; margin-bottom: 20px; margin-left: 300px; width: 1320px;">



        <!--Texto do Usúario-->
        <h3 style="font-size: 40px; color: gray; font-family: Arial, Helvetica, sans-serif; margin: 0; margin-left: 300px; ">Review</h3>
        <div style="margin-left: 300px; margin-right: 300px; background-color: rgb(41, 41, 41); border-radius: 5px; padding: 10px; padding-bottom: 20px; margin-bottom:80px;" >
            <div style="font-size: 20px; color: white; font-family: Arial, Helvetica, sans-serif; width: 1320px; word-wrap: break-word; margin-left: 15px;">


                <p>
                    <asp:Label ID="resenha" runat="server" Text="Label"></asp:Label>
                </p>
            </div>
        </div>


    </main>
</asp:Content>
