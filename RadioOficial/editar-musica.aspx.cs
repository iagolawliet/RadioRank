using Datapost.DB;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RadioOficial
{
    public partial class editar_musica : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                carregarAlbuns();
                carregarMusica();
            }
        }

        protected void carregarMusica()
        {
            string codigo = Request.QueryString["c"];
            string sql = "SELECT * FROM musica WHERE id = " + codigo;

            string conexao = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            DAO db = new DAO();

            db.DataProviderName = DAO.ProviderName.OleDb;

            db.ConnectionString = conexao;

            DataTable dt = new DataTable();
            dt = (DataTable)db.Query(sql);

            Nome.Text = dt.Rows[0]["nome"].ToString();
            Banda.Text = dt.Rows[0]["banda"].ToString();
            numero.Text = dt.Rows[0]["numero_faixa"].ToString();
            Nota.Text = dt.Rows[0]["nota"].ToString();
            Genero.Text = dt.Rows[0]["genero"].ToString();
            Resenha.Text = dt.Rows[0]["resenha"].ToString();
            Albuns.SelectedValue = dt.Rows[0]["album"].ToString();
        }
        protected void adicionar_Click(object sender, EventArgs e)
        {
            string codigo = Request.QueryString["c"];
            double notaConvertida = 0;
            int numeroFaixa = 0;


            if (Nome.Text.Trim() == "") Alerta.Text = "Coloque um nome";
            else if (Banda.Text.Trim() == "") Alerta.Text = "Coloque o nome da banda";
            else if (DataPublicacao.Text == "") Alerta.Text = "Coloque uma data valida";
            else if (Genero.Text.Trim() == "") Alerta.Text = "Coloque um genero";
            else if (Albuns.SelectedValue == "") Alerta.Text = "Selecione o album";
            else if (!double.TryParse(Nota.Text, out notaConvertida) || notaConvertida < 0 || Nota.Text == "") Alerta.Text = "Coloque uma nota valida";
            else if (!int.TryParse(numero.Text, out numeroFaixa) || numeroFaixa < 0) Alerta.Text = "Coloque um numero valido";
            else
            {
                if ((notaConvertida > 5 && notaConvertida < 10) || notaConvertida > 50) Alerta.Text = "Coloque uma nota valida";
                else
                {

                    if (notaConvertida > 5) notaConvertida /= 10;

                    string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

                    string sql = $"UPDATE musica SET nome='{Nome.Text}',ano='{DataPublicacao.Text}',album={Albuns.SelectedValue},numero_faixa={numeroFaixa},nota={notaConvertida},genero='{Genero.Text}',banda='{Banda.Text}',resenha='{Resenha.Text}' WHERE id= {codigo}";

                    //string sql = $"INSERT INTO musica (nome,ano,album,numero_faixa,nota,genero,banda,resenha) VALUES ('{Nome.Text}','{DataPublicacao.Text}',{Albuns.SelectedValue},{numeroFaixa},{notaConvertida},'{Genero.Text}','{Banda.Text}','{Resenha.Text}');";

                    DAO dao = new DAO();

                    dao.ConnectionString = link;
                    dao.DataProviderName = DAO.ProviderName.OleDb;

                    dao.Query(sql);

                    Response.Redirect("Default.aspx");
                }
            }
        }

        protected void carregarAlbuns()
        {
            string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            string sql = $"SELECT id,nome FROM album";

            Datapost.DB.DAO db = new Datapost.DB.DAO();

            db.ConnectionString = link;

            db.DataProviderName = DAO.ProviderName.OleDb;

            Albuns.DataSource = db.Query(sql);
            Albuns.DataTextField = "nome";
            Albuns.DataValueField = "ID";
            Albuns.DataBind();

            Albuns.Items.Insert(0, new ListItem("Selecione um album", ""));
        }

        protected void deleter_Click(object sender, EventArgs e)
        {
            string codigo = Request.QueryString["c"];

            string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";


            string sql1 = $"UPDATE musica SET ativo = false WHERE id = {codigo}";



            DAO dao = new DAO();

            dao.ConnectionString = link;
            dao.DataProviderName = DAO.ProviderName.OleDb;

            dao.Query(sql1);
            Response.Redirect("Default.aspx");
        }
    }
}