using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrModalAfiliacion : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    /// <summary>Prepara y muestra el modal con tu resultado.</summary>
    public void Show(string resultado,string sMsjBD)
    {
        if (resultado == "SI")
        {
            litTitulo.Text = "Afiliación Electrónica";
            litMensaje.Text = sMsjBD;
            btnAccion.Text = "Continuar";
            btnAccion.CssClass = "miModal-btn miModal-btn-success";
        }
        else
        {
            litTitulo.Text = "Atención";
            litMensaje.Text = sMsjBD;// "No es procedente para seguir, por favor verifique.";
            btnAccion.Text = "Cerrar";
            btnAccion.CssClass = "miModal-btn miModal-btn-primary";
        }

        // Inyecta el script para mostrar el panel
        string js = "ModalAfiliacion.show();";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showModalAfiliacion", js, true);
    }

    protected void btnAccion_Click(object sender, EventArgs e)
    {
        // Lógica tras pulsar el botón del modal
        if (btnAccion.Text == "Continuar")
            Page.Response.Redirect("CartaDD.aspx");
        else
            // Cierra el modal
            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "hideModalAfiliacion", "ModalAfiliacion.hide();", true);
    }
}