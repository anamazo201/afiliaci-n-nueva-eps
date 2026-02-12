using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csUsuario cUsuario = new csUsuario();
    csCaptura cCaptura = new csCaptura();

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
        
        System.Threading.Thread.Sleep(800);
        MessageAlert1.Ocultar();
        if (cUsuario.IdRol == "3")//Digitador
        {
            if (cCaptura.BuscarProduccion(cUsuario.IdAsesor))
            {
                if (cCaptura.DsCaptura.Tables.Count > 0)
                {
                    Session["Datosformulario"] = cCaptura.DsCaptura;
                    Response.Redirect("VisorNeps.aspx");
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
        if (cUsuario.IdRol == "4")//Validador
        {
            Session["Datosformulario"] = null;
            if (cCaptura.BuscarProduccionValidador(cUsuario.IdAsesor))
            {
                if (cCaptura.DsCaptura.Tables.Count > 0)
                {
                    Session["Datosformulario"] = cCaptura.DsCaptura;
                    Response.Redirect("VisorNeps.aspx");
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