using Datapost.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace RadioOficial
{
    public partial class Default : System.Web.UI.Page
    {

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

        protected void Page_Load(object sender, EventArgs e)
        {
            carregarItens();
        }

        protected void Repeater_recentes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ira")
            {
                Response.Redirect("~/Exibir-album.aspx?c=" + e.CommandArgument);
            }
        }

        protected void Repeater_recentes_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {

            string url = "normal";
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DataRowView rowView = (DataRowView)e.Item.DataItem;


            Image imagem = (Image)e.Item.FindControl("ImageRecentes");


            
                url = BuscarCapa(rowView["Nome"].ToString().Trim() + "+" + rowView["Banda"].ToString().Trim());
                imagem.ImageUrl = url;
            

                
                if(url == "")imagem.ImageUrl = "~/Cover-album.png";

            LinkButton botao = (LinkButton)e.Item.FindControl("BotaoAlbum");

            botao.CommandArgument = rowView["id"].ToString();


            Label Nome = (Label)e.Item.FindControl("RecenteNome");
            //.Text = rowView["Nome"].ToString();

            Label Banda = (Label)e.Item.FindControl("RecenteBanda");
            //Banda.Text = rowView["Banda"].ToString();

            Label Ano = (Label)e.Item.FindControl("RecenteAno");
           // Ano.Text = rowView["data_public"].ToString();
        }

        protected void botaorecentes_Click(object sender, EventArgs e)
        {
            
        }

        protected void carregarItens()
        {
            string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            string sql1 = "SELECT * FROM album WHERE ativo = true ORDER BY id DESC";
            string sql2 = "SELECT * FROM album WHERE ativo = true ORDER BY nota";
          

            DAO db1 = new DAO();
            DAO db2 = new DAO();

            db1.DataProviderName = DAO.ProviderName.OleDb;
            db2.DataProviderName = DAO.ProviderName.OleDb;
            

            db1.ConnectionString = link;
            db2.ConnectionString = link;
            

            Repeater_recentes.DataSource = db1.Query(sql1);
            Repeater_recentes.DataBind();

            RepeaterAlbum.DataSource = db2.Query(sql2);
            RepeaterAlbum.DataBind();

           
        }

        protected void RepeaterAlbum_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ira")
            {
                Response.Redirect("~/Exibir-album.aspx?c=" + e.CommandArgument);
            }
        }

        protected void RepeaterAlbum_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            string url = "";
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DataRowView rowView = (DataRowView)e.Item.DataItem;


            Image imagem = (Image)e.Item.FindControl("ImageAlbum");
            LinkButton botao = (LinkButton)e.Item.FindControl("BotaoAlbum");

            botao.CommandArgument = rowView["id"].ToString();

            url = BuscarCapa(rowView["Nome"].ToString().Trim() + "+" + rowView["Banda"].ToString().Trim());



            if (url != "") imagem.ImageUrl = url;
        }

        

        
    }
}