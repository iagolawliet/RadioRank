<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="tela-login.aspx.cs" Inherits="RadioOficial.tela_logi" %>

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
                    <span class="cor-login">Login</span>
                    <span class="cor-radiorank">Radiorank</span>
                </h3>

                <!--Barra de texto-->
                <asp:Label ID="Alerta" runat="server" ForeColor="red"></asp:Label>
                <asp:TextBox ID="email"  placeholder="Usuario..." runat="server" Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>
                <asp:TextBox ID="senha" TextMode="Password" runat="server" placeholder="Senha" Style="font-size: 24px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: rgb(61, 61, 61); padding: 16px; width: 400px; margin-bottom: 20px;"></asp:TextBox>

                <!--Barra de Login-->
                <asp:Button ID="logar" OnClick="logar_Click" runat="server" Text="Logar"
                    Style="font-size: 32px; color: white; border-radius: 5px; border: solid 0px; box-shadow: 0px 0px 2px white; background-color: #00aaff; padding: 14px; width: 435px;" />
                

                <!--Logo e frase-->
                <div>
                    <a href="../Default.aspx">
                        <img id="logo" src="RadioRank-Logo.png" alt="Logo"></a>
                </div>
                <div>
                    <h3 class="textos-cabeca">Todos os direitos autorais reservados para nínguem!<br>
                        2025</h3>
                </div>
            </div>
        </div>
    </form>
</body>


</html>


<style>

</style>
