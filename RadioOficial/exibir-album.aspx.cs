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
    public partial class exibiralbum : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                BuscarDados();
                BuscarMusica();
            }

            if (Session["autenticado"] != null)
            {
                editar.Visible = true;

            }

        }

        protected void BuscarMusica()
        {
            string codigo = Request.QueryString["c"];
            string sql = "SELECT * FROM musica WHERE album = " + codigo + " AND ativo = true";

            string conexao = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";
            
            DAO db = new DAO();

            db.DataProviderName = DAO.ProviderName.OleDb;

            db.ConnectionString = conexao;


            RepeaterMusica.DataSource = db.Query(sql);
            RepeaterMusica.DataBind();
        }

        protected void BuscarDados()
        {
            string url = ""; 
           
            string codigo = Request.QueryString["c"];

            string sql = "SELECT * FROM album WHERE id = " + codigo;

            string conexao = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            DAO db = new DAO();
            db.ConnectionString = conexao;
            db.DataProviderName = DAO.ProviderName.OleDb;

            DataTable dt = new DataTable();
            dt = (DataTable)db.Query(sql);
            url = BuscarCapa(dt.Rows[0]["nome"].ToString().Trim() + "+" + dt.Rows[0]["banda"].ToString().Trim());
            if (url == "") Imagemalbum.ImageUrl = "~/Cover-album.png";
            else Imagemalbum.ImageUrl = url;



            string data = dt.Rows[0]["data_public"].ToString(), datacorrigida = data.Replace("00:00:00", "");
            dataLancamento.Text = datacorrigida;
            generos.Text = dt.Rows[0]["generos"].ToString();
            nota.Text= dt.Rows[0]["nota"].ToString();
            resenha.Text= dt.Rows[0]["resenha"].ToString();
            Nome.Text = dt.Rows[0]["nome"].ToString();
        }

        protected void RepeaterMusica_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            DataRowView rowView = (DataRowView)e.Item.DataItem;

            LinkButton botao = (LinkButton)e.Item.FindControl("botaoMusica");

            botao.CommandArgument = rowView["id"].ToString();

            

            Label nome = (Label)e.Item.FindControl("NomeFaixa");
            nome.Text = rowView["nome"].ToString();

            Label numero = (Label)e.Item.FindControl("NumeroFaixa");
            numero.Text = rowView["numero_faixa"].ToString();
            numero.Text += '.';
            Label nota = (Label)e.Item.FindControl("NotaFaixa");
            //nota.Text = rowView["nota"].ToString();

        }

        protected void RepeaterMusica_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ira")
            {
                Response.Redirect("~/exibir-música.aspx?c=" + e.CommandArgument);
            }
        }

        protected void editar_Click(object sender, EventArgs e)
        {
            string codigo = Request.QueryString["c"];
            Response.Redirect("~/editar-album.aspx?c=" + codigo);
        }
    }
}