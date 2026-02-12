using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csUsuario cUsuario = new csUsuario();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            if (cUsuario != null)
            {
                lblUser.Text = cUsuario.NombreCompleto;
                txtNombre.Text = cUsuario.NombreCompleto;
                txtEmail.Text = cUsuario.Email;
                txtCelular.Text = cUsuario.Celular;
                lblCargo.Text = cUsuario.Cargo;
            }                       
        }
    }
}