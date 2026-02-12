using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrTitle : System.Web.UI.UserControl
{
    csUsuario cUsuario = new csUsuario();
    string badgeClass = "badge-secondary"; // default
    string textoEstado;

    public string Html
    {
        get { return litHtml.Text; }
        set { litHtml.Text = value ?? string.Empty; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            
            if (cUsuario.Regimen == "1")
            {
                textoEstado = "Régimen: Subsidiado";
                badgeClass = "badge-primary";
            }
                
            else if (cUsuario.Regimen == "2")
            {
                textoEstado = "Régimen: Contributivo";
                badgeClass = "badge-success";
            }
            else
            {
                textoEstado = "Asesor sin regimen.";
            }

            lblRegimen.Text = string.Format("<span class='badge {0}' style='font-size:16px'>{1}</span>", badgeClass, textoEstado);
            if (Session["MsjCotizanteSP"] != null)
                Html = Session["MsjCotizanteSP"].ToString();
            //    lblValidaCotizante.Text = Session["MsjCotizanteSP"].ToString().ToUpper();
        }
    }

    public void Title(string sMensaje)
    {
        //title.Visible = true;
        //lblValidaCotizante.Text = sMensaje.ToUpper();
    }
}