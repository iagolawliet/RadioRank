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
    public partial class editar_album : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BuscarDados();
            }
        }

        protected void BuscarDados()
        {
            string codigo = Request.QueryString["c"];

            string sql = "SELECT * FROM album WHERE id = " + codigo;

            string conexao = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";

            DAO db = new DAO();
            db.ConnectionString = conexao;
            db.DataProviderName = DAO.ProviderName.OleDb;

            DataTable dt = new DataTable();
            dt = (DataTable)db.Query(sql);

            Nome.Text= dt.Rows[0]["nome"].ToString();
            Banda.Text= dt.Rows[0]["banda"].ToString();
            DataPublicacao.Text = dt.Rows[0]["data_public"].ToString().Replace("00:00:00","");
            Generos.Text= dt.Rows[0]["generos"].ToString();
            Nota.Text= dt.Rows[0]["nota"].ToString();
            Resenha.Text= dt.Rows[0]["resenha"].ToString();
        }

        protected void adicionar_Click(object sender, EventArgs e)
        {
            string codigo = Request.QueryString["c"];
            double notaConvertida = 0;

            if (Nome.Text.Trim() == "") Alerta.Text = "Coloque um nome";
            else if (Banda.Text.Trim() == "") Alerta.Text = "Coloque o nome da banda";
            else if (DataPublicacao.Text == "") Alerta.Text = "Coloque uma data valida";
            else if (Generos.Text.Trim() == "") Alerta.Text = "Coloque ao menos um genero";
            else if (!double.TryParse(Nota.Text, out notaConvertida) || notaConvertida < 0 || Nota.Text == "") Alerta.Text = "Coloque uma nota valida";

            else
            {
                if ((notaConvertida > 5 && notaConvertida < 10) || notaConvertida > 50) Alerta.Text = "Coloque uma nota valida";
                else
                {

                    if (notaConvertida > 5) notaConvertida /= 10;

                    string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";


                    string sql = $"UPDATE album SET nome='{Nome.Text}',banda='{Banda.Text}',data_public='{DataPublicacao.Text}',generos='{Generos.Text}',resenha='{Resenha.Text}',nota={notaConvertida} WHERE ID = {codigo}";
                    //string sql = $"INSERT INTO album (Nome,banda,data_public,generos,resenha,nota) VALUES ('{Nome.Text}','{Banda.Text}','{DataPublicacao.Text}','{Generos.Text}','{Resenha.Text}', {notaConvertida})";

                    DAO dao = new DAO();

                    dao.ConnectionString = link;
                    dao.DataProviderName = DAO.ProviderName.OleDb;

                    dao.Query(sql);

                    Response.Redirect("Default.aspx");
                }
            }
        }

        protected void deleter_Click(object sender, EventArgs e)
        {
            string codigo = Request.QueryString["c"];

            string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";


            string sql1 = $"UPDATE album SET ativo = false WHERE id = {codigo}";
            string sql2 = $"UPDATE musica SET ativo = false WHERE album = {codigo}";



            DAO dao = new DAO();

            dao.ConnectionString = link;
            dao.DataProviderName = DAO.ProviderName.OleDb;

            dao.Query(sql1);
            dao.Query(sql2);
            Response.Redirect("Default.aspx");
        }
    }
}