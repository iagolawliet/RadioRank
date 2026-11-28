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
    public partial class pesquisa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CarregarAlbuns();
        }

        public string BuscarCapa(string termo)
        {
            using (var wc = new WebClient())
            {
                string url = $"https://itunes.apple.com/search?term={termo}&entity=album";

                string json = wc.DownloadString(url);

                dynamic obj = JsonConvert.DeserializeObject(json);

                return (string)obj.results[0].artworkUrl100;
            }
        }

        protected void CarregarAlbuns()
        {
            string search = Request.QueryString["c"];

            string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";


            string sql1 = $"SELECT * FROM album WHERE ativo = true AND nome LIKE '{search}%' ";


            DAO db1 = new DAO();


            db1.DataProviderName = DAO.ProviderName.OleDb;


            db1.ConnectionString = link;


            Albuns.DataSource = db1.Query(sql1);
            Albuns.DataBind();
        }

        protected void Albuns_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            string url = "";

            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DataRowView rowView = (DataRowView)e.Item.DataItem;

            Image imagem = (Image)e.Item.FindControl("Imagems");
            Label nome = (Label)e.Item.FindControl("Nome");
            nome.Text = rowView["Nome"].ToString();

            LinkButton botao = (LinkButton)e.Item.FindControl("LinkButton1");
            botao.CommandArgument = rowView["id"].ToString();

            Label banda = (Label)e.Item.FindControl("Banda");
            banda.Text = rowView["Banda"].ToString();

            Label nota = (Label)e.Item.FindControl("Nota");
            nota.Text = rowView["Nota"].ToString();

            Label genero = (Label)e.Item.FindControl("Genero");
            genero.Text = rowView["generos"].ToString();

            string data = rowView["data_public"].ToString(), datacorrigida = data.Replace("00:00:00", "");
            Label datas = (Label)e.Item.FindControl("Data");
            datas.Text = datacorrigida;



            url = BuscarCapa(rowView["Nome"].ToString().Trim() + "+" + rowView["Banda"].ToString().Trim());

            if (url != "") imagem.ImageUrl = url;
        }

        protected void Albuns_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ira")
            {
                Response.Redirect("~/Exibir-album.aspx?c=" + e.CommandArgument);
            }

        }
    }
}