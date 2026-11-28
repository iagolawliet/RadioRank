using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace RadioOficial
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["autenticado"] != null)
            {
                Login.Visible = false;
               
                deslogar.Visible = true;
                addAlbum.Visible = true;
                addMusica.Visible = true;
                
            }
        }

        protected void deslogar_Click(object sender, EventArgs e)
        {
            Session.Clear();

            //Cancela o ticket
            FormsAuthentication.SignOut();
            Response.Redirect("Default.aspx");
        }

        protected void botaoPesquisa_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/pesquisa.aspx?c=" + pesquisar.Text.Trim());
        }
    }
}