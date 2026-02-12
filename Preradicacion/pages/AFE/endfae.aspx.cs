using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pages_AFE_fin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["DatosCapturaAE"] == null)
            {
                Response.Redirect("start.aspx");
            }
            else
            {
                DataRow Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
                lblIdTrazabilidad.Text = Cotizante["IdProduccion"].ToString();
            }
        }
    }
}