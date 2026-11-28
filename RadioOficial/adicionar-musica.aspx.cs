using Datapost.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RadioOficial
{
    public partial class adicionar_musica : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                carregarAlbuns();
            }
        }

        protected void adicionar_Click(object sender, EventArgs e)
        {
            double notaConvertida = 0;
            int numeroFaixa = 0;
            string ome =Resenha.Text;
            

            if (Nome.Text.Trim() == "") Alerta.Text = "Coloque um nome";
            else if (Banda.Text.Trim() == "") Alerta.Text = "Coloque o nome da banda";
            else if (DataPublicacao.Text == "") Alerta.Text = "Coloque uma data valida";
            else if (Genero.Text.Trim() == "") Alerta.Text = "Coloque um genero";
            else if (Albuns.DataValueField == "") Alerta.Text = "Selecione o album";
            else if (!double.TryParse(Nota.Text, out notaConvertida) || notaConvertida < 0 || Nota.Text == "") Alerta.Text = "Coloque uma nota valida";
           else if (!int.TryParse(numero.Text, out numeroFaixa) || numeroFaixa < 0) Alerta.Text = "Coloque um numero valido";
            else
            {
                if ((notaConvertida > 5 && notaConvertida < 10) || notaConvertida > 50) Alerta.Text = "Coloque uma nota valida";
                else
                {

                    if (notaConvertida > 5) notaConvertida /= 10;

                    string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";


                    string sql = $"INSERT INTO musica (nome,ano,album,numero_faixa,nota,genero,banda,resenha) VALUES('{Nome.Text}', #{DataPublicacao.Text}#, {Albuns.SelectedValue}, {numeroFaixa}, {notaConvertida}, '{Genero.Text}', '{Banda.Text}', '{Resenha.Text}')";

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

            string sql = $"SELECT id,nome FROM album WHERE ativo = true";

            Datapost.DB.DAO db = new Datapost.DB.DAO();

            db.ConnectionString = link;

            db.DataProviderName = DAO.ProviderName.OleDb;

            Albuns.DataSource = db.Query(sql);
            Albuns.DataTextField = "nome";
            Albuns.DataValueField = "ID";
            Albuns.DataBind();

            Albuns.Items.Insert(0, new ListItem("Selecione um album", ""));
        }
    }
}