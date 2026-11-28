<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="RadioOficial.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <!--Banner-->
        <div id="banner">
        </div>

        <div style="margin-left: 150px; word-wrap: break-word;">

            <h3 class="textos-cabeca" style="font-size: 25px;">Recentes</h3>

            <div style="display: flex; gap: 20px; overflow-x: auto; scroll-behavior: smooth; padding: 10px; white-space: nowrap;">
                <asp:Repeater ID="Repeater_recentes" OnItemCommand="Repeater_recentes_ItemCommand" OnItemDataBound="Repeater_recentes_ItemDataBound" runat="server">
                    <ItemTemplate>
                        <asp:LinkButton ID="BotaoAlbum" Style="text-decoration: none;" CommandName="ira" runat="server">

                            <div style="display: flex;">

                                <div id="box1" style="margin-right: 30px;">
                                    <%--<img src="Cover-album.png" class="box-format">--%>
                                    <asp:Image ID="ImageRecentes" Height="150px" Width="150px" runat="server" />
                                    <%-- <asp:Label ID="RecenteNome" CssClass="textos-album" runat="server" ForeColor="White"></asp:Label>
                                        <asp:Label ID="RecenteBanda" CssClass="textos-album" runat="server"></asp:Label>
                                        <asp:Label ID="RecenteAno" CssClass="textos-album" runat="server" ></asp:Label>--%>
                                    <%-- <h3 class="textos-album" style="color: white;">Nome do Álbum</h3>
                                        <h3 class="textos-album">Nome da Banda</h3>
                                        <h3 class="textos-album">Ano da Banda</h3>--%>
                                </div>

                            </div>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
            </div>




            <h3 class="textos-cabeca" style="font-size: 25px;">Top Albuns</h3>
            <div style="display: flex; gap: 20px; overflow-x: auto; scroll-behavior: smooth; padding: 10px; white-space: nowrap;">
                <asp:Repeater ID="RepeaterAlbum" OnItemCommand="RepeaterAlbum_ItemCommand" OnItemDataBound="RepeaterAlbum_ItemDataBound" runat="server">
                    <ItemTemplate>
                        <asp:LinkButton ID="BotaoAlbum" CommandName="ira" runat="server">
                            <div style="display: flex;">

                                <div id="box2" style="margin-right: 30px;">
                                    <asp:Image ID="ImageAlbum" Height="150px" Width="150px" runat="server" />
                                    <%--<img src="Cover-album.png" class="box-format">
                        <h3 class="textos-album" style="color: white;">Nome do Álbum</h3>
                        <h3 class="textos-album">Nome do Banda</h3>
                        <h3 class="textos-album">Data do Álbum</h3>--%>
                                </div>
                            </div>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>

            </div>
    </main>
</asp:Content>
