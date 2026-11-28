<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="editar-musica.aspx.cs" Inherits="RadioOficial.editar_musica" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link rel="stylesheet" href="tela-login-style.css">
    <title>Radiorank</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="caixa">
                <!-- Tituto-->
                <h3 class="texto-titulo">
                    <span class="cor-login">Atualizar</span>
                    <span class="cor-radiorank">Música</span>
                </h3>

                <!--Barra de texto-->
                <asp:Label ID="Alerta" runat="server" ForeColor="Red" Font-Bold="true" ></asp:Label>
                <asp:TextBox ID="Nome" MaxLength="128" placeholder="Nome..." runat="server" Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>
                <asp:TextBox ID="Banda" MaxLength="255" runat="server" placeholder="Banda..." Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>
                <asp:TextBox ID="numero" MaxLength="5" runat="server" placeholder="Numero da faixa..." Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>
               <asp:DropDownList ID="Albuns" runat="server" Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;" ></asp:DropDownList>
                <asp:TextBox ID="DataPublicacao" TextMode="Date" runat="server" Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>
                <asp:TextBox ID="Genero" MaxLength="300" runat="server" placeholder="Genero..." Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>
                <asp:TextBox ID="Resenha" MaxLength="300" runat="server" placeholder="Resenha..." Rows="7" Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>
                <asp:TextBox ID="Nota" MaxLength="3" runat="server" placeholder="0 - 5" Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>

                <!--Barra de Login-->
                <asp:Button ID="adicionar" OnClick="adicionar_Click" runat="server" Text="Atualizar"
                    Style="font-size: 32px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: #00aaff; padding: 14px; width: 435px;" />
                            <asp:Button ID="deleter" OnClick="deleter_Click" runat="server" Text="Excluir"
Style="font-size: 32px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: red; padding: 14px; width: 435px; padding-top:20px" />

                
            </div>
        </div>
    </form>
</body>


</html>


<style>

</style>
