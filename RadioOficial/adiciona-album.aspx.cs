using System;
using Datapost.DB;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RadioOficial
{
    public partial class adicionarmusica : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void adicionar_Click(object sender, EventArgs e)
        {
            double notaConvertida = 0;

            if (Nome.Text.Trim() == "") Alerta.Text = "Coloque um nome";
            else if (Banda.Text.Trim() == "") Alerta.Text = "Coloque o nome da banda";
            else if (DataPublicacao.Text == "") Alerta.Text = "Coloque uma data valida";
            else if (Generos.Text.Trim() == "") Alerta.Text = "Coloque ao menos um genero";
            else if (!double.TryParse(Nota.Text, out notaConvertida) || notaConvertida < 0 || Nota.Text == "") Alerta.Text = "Coloque uma nota valida";
            
            else
            {
                if ((notaConvertida > 5 && notaConvertida < 10) || notaConvertida > 50) Alerta.Text = "Coloque uma nota valida"; 
                else {

                    if(notaConvertida > 5) notaConvertida /= 10;
                    
                    string link = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source =" + Server.MapPath("~/app_data/radiorank.accdb") + "; Persist Security Info = False";


                    string sql = $"INSERT INTO album (Nome,banda,data_public,generos,resenha,nota) VALUES ('{Nome.Text}','{Banda.Text}','{DataPublicacao.Text}','{Generos.Text}','{Resenha.Text}', {notaConvertida})";

                    DAO dao = new DAO();

                    dao.ConnectionString = link;
                    dao.DataProviderName = DAO.ProviderName.OleDb;

                    dao.Query(sql);

                    Response.Redirect("Default.aspx"); }
            }
        }
    }
}