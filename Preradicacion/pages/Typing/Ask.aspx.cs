using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csUsuario cUsuario = new csUsuario();
    csTipificacion cCaptura = new csTipificacion();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            if (cUsuario.IdRol != null)
            {
                lblUsuario.Text = "Perfil: " + cUsuario.Rol;
            }
            Session["Datosformulario"] = null;
        }
    }

    protected void btnPedir_Click(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(500);
        MessageAlert1.Ocultar();
        if (cUsuario.IdRol == "8")//Tipificador
        {
            if (cCaptura.BuscarProduccionTipificador(cUsuario.IdAsesor))
            {
                if (cCaptura.Ds.Tables.Count > 1)
                {
                    Session["Datosformulario"] = cCaptura.Ds;
                    Response.Redirect("typing.aspx");
                }
                else
                {
                    MessageAlert1.MensajeAlert("En este momento no existe producción disponible para asignar.");
                }
            }
            else
            {
                MessageAlert1.MensajeAlert(cCaptura.Mensaje);
            }
        }
    }
}