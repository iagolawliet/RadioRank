using Datapost.DB;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RadioOficial
{
    public partial class exibir_música : System.Web.UI.Page
    {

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

            Album.Text = dt.Rows[0]["nome"].ToString().Trim();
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
            if (!IsPostBack)
            {
                BuscarDados();
            }
            if (Session["autenticado"] != null)
            {
               editar.Visible = true;

            }
        }

        protected void BuscarDados()
        {

            string url = "";

            string codigo = Request.QueryString["c"];

            string sql = "SELECT * FROM musica WHERE id = " + codigo;

            string conexao = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            DAO db = new DAO();
            db.ConnectionString = conexao;
            db.DataProviderName = DAO.ProviderName.OleDb;

            DataTable dt = new DataTable();
            dt = (DataTable)db.Query(sql);

            url = BuscarCapa(dt.Rows[0]["album"].ToString());

            if(url != "") imagemalbum.ImageUrl = url;

            Nome.Text = dt.Rows[0]["nome"].ToString();
            Banda.Text = dt.Rows[0]["banda"].ToString();
            Faixa.Text = dt.Rows[0]["numero_faixa"].ToString();
            Nota.Text= dt.Rows[0]["nota"].ToString();
            Genero.Text= dt.Rows[0]["genero"].ToString();
            resenha.Text= dt.Rows[0]["resenha"].ToString();

        }

        protected void editar_Click(object sender, EventArgs e)
        {
            string codigo = Request.QueryString["c"];
            Response.Redirect("~/editar-musica.aspx?c=" + codigo);
        }
    }
}