using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    DataRow Cotizante;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");

            if (Cotizante != null)
            {
                //Si es Inclusiones o reingresos no mostrar CartaDD
                if (Cotizante["TipoAfiliacionBD"].ToString() =="2" ||
                    Cotizante["TipoAfiliacionBD"].ToString() == "3")
                {
                    Session["DatosCapturaAE"] = LlenarCartaDerechosDeberes((DataTable)Session["DatosCapturaAE"]);
                    Response.Redirect("DatosComplementarios.aspx");
                }
            }
            // URL destino (ajusta la ruta real)
            string urlDestino = ResolveUrl("start.aspx");

            // Asignar OnClientClick para abrir el modal y evitar postback inmediato
            btnInicio.OnClientClick = "confirmNewProcess('" + urlDestino + "'); return false;";
        }
    }

    private DataTable LlenarCartaDerechosDeberes(DataTable dt)
    {
        DataRow[] rDatos = dt.Select("TipoBeneficiario = 0");
        if (rDatos.Length > 0)
        {
            foreach (DataRow row in rDatos)
            {
                row["P1"] = rbl1_1.SelectedValue;
                row["P2"] = rbl1_2.SelectedValue;
                row["P3"] = rbl1_3.SelectedValue;
                row["P4"] = rbl1_4.SelectedValue;
                row["P5"] = rbl1_5.SelectedValue;
                row["P6"] = rbl2_1.SelectedValue;
                row["P7"] = rbl2_2.SelectedValue;
                row["P8"] = rbl2_3.SelectedValue;
            }
        }
        return dt;

    }
    protected void btnContinuar_Click(object sender, EventArgs e)
    {
        // Ejemplo de lectura de todas las respuestas
        MessageAlert1.Ocultar();
        if (Session["DatosCapturaAE"] != null)
        {
            if (rbl1_1.SelectedValue==string.Empty || rbl1_2.SelectedValue==string.Empty ||
                rbl1_3.SelectedValue == string.Empty || rbl1_4.SelectedValue == string.Empty ||
                rbl1_5.SelectedValue == string.Empty || rbl2_1.SelectedValue == string.Empty ||
                rbl2_2.SelectedValue == string.Empty || rbl2_3.SelectedValue == string.Empty)
            {

                MessageAlert1.MensajeAlert("Existen preguntas sin responder, por favor verifique.");
            }
            else
            {
                Session["DatosCapturaAE"] = LlenarCartaDerechosDeberes((DataTable)Session["DatosCapturaAE"]);
                Response.Redirect("DatosComplementarios.aspx");
            }
        }     
        else
        {
            MessageAlert1.MensajeAlert("No existen las variables necesarias para continuar la afiliación, inicie nuevamente.");
        }
    }

    //protected void btnAtras_Click(object sender, EventArgs e)
    //{
    //    Response.Redirect("start.aspx");
    //}
}