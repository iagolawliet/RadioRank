using Datapost.DB;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RadioOficial
{
    public partial class top_musicas : System.Web.UI.Page
    {
        public string buscarNome(string id_album)
        {
            string sql = "SELECT nome FROM album WHERE id = " + id_album;

            string conexao = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            DAO db = new DAO();
            db.ConnectionString = conexao;
            db.DataProviderName = DAO.ProviderName.OleDb;

            DataTable dt = new DataTable();
            dt = (DataTable)db.Query(sql);

            return dt.Rows[0]["nome"].ToString().Trim();
        }
        public string BuscarCapa(string id_album)
        {
            string termo;

            string sql = "SELECT * FROM album WHERE id = " + id_album;

            string conexao = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            DAO db = new DAO();
            db.ConnectionString = conexao;
            db.DataProviderName = DAO.ProviderName.OleDb;

            DataTable dt = new DataTable();
            dt = (DataTable)db.Query(sql);

            termo = dt.Rows[0]["nome"].ToString().Trim() + "+" + dt.Rows[0]["banda"].ToString().Trim();

            using (var wc = new WebClient())
            {
                string url = $"https://itunes.apple.com/search?term={termo}&entity=album";

                string json = wc.DownloadString(url);

                dynamic obj = JsonConvert.DeserializeObject(json);

                return (string)obj.results[0].artworkUrl100;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            CarregarMusica();
        }

        protected void Musica_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ira")
            {
                Response.Redirect("~/exibir-música.aspx?c=" + e.CommandArgument);
            }
        }

        protected void Musica_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            string url = "";
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DataRowView rowView = (DataRowView)e.Item.DataItem;

            Image imagem = (Image)e.Item.FindControl("Imagems");
            url = BuscarCapa(rowView["album"].ToString());
            imagem.ImageUrl = url;

            Label nome = (Label)e.Item.FindControl("Nome");
            nome.Text = rowView["Nome"].ToString();

            LinkButton botao = (LinkButton)e.Item.FindControl("LinkButton1");
            botao.CommandArgument = rowView["id"].ToString();

            Label banda = (Label)e.Item.FindControl("Banda");
            banda.Text = rowView["Banda"].ToString();

            Label nota = (Label)e.Item.FindControl("Nota");
            nota.Text = rowView["Nota"].ToString();

            Label faixa = (Label)e.Item.FindControl("Faixa");
            faixa.Text = rowView["numero_faixa"].ToString();

            Label album = (Label)e.Item.FindControl("Album");
            album.Text = buscarNome(rowView["album"].ToString());

            Label genero = (Label)e.Item.FindControl("Genero");
            genero.Text = rowView["genero"].ToString();

            
        }

        protected void CarregarMusica()
        {
          
            string sql = "SELECT * FROM musica WHERE ativo = true ORDER BY nota DESC";

            string conexao = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            DAO db = new DAO();

            db.DataProviderName = DAO.ProviderName.OleDb;

            db.ConnectionString = conexao;


            Musica.DataSource = db.Query(sql);
            Musica.DataBind();
        }
    }
}