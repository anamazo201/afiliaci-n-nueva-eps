using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrDeclaAutorizaciones : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //CargarDeclaraciones();
        }
    }

    public void CargarDeclaraciones(string IdProyecto)
    {
        csAFE cConsulta = new csAFE();

        if (cConsulta.ConsultaDeclaracionAutorizacion(IdProyecto))
        {
            if (cConsulta.DtDatos.Rows.Count > 0)
            {
                rptDeclaraciones.DataSource = cConsulta.DtDatos;
                rptDeclaraciones.DataBind();
            }
            else
            {
                rptDeclaraciones.DataSource = null;
                rptDeclaraciones.DataBind();
            }
        }              
    }

    protected void rptDeclaraciones_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var chk = (System.Web.UI.HtmlControls.HtmlInputCheckBox)e.Item.FindControl("chkDeclaracion");
            var numeroStr = DataBinder.Eval(e.Item.DataItem, "Numero").ToString();

            int numero;
            if (!int.TryParse(numeroStr, out numero)) return;

            // Obtengo la fila del Cotizante desde la sesión
            var dt = Session["DatosCapturaAE"] as DataTable;
            if (dt == null) return;

            DataRow cotizante = dt.AsEnumerable()
                            .FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");

            if (cotizante == null) return;

            // Armo el nombre de la columna dinámicamente: "Aut69", "Aut70", etc.
            string columna = "Aut" + numero;

            if (dt.Columns.Contains(columna))
            {
                if (cotizante[columna] != DBNull.Value && cotizante[columna].ToString() == "X")
                {
                    chk.Checked = true;
                    chk.Disabled = true;
                    chk.Attributes["title"] = "Esta declaración ya fue confirmada y no puede modificarse.";
                }
            }
        }
    }

    public DataTable ValidarDeclaracionesAutorizacion(DataTable dt)
    {
        DataRow[] rDatos = dt.Select("TipoBeneficiario = 0");
        if (rDatos.Length == 0) return dt;

        // Mapa de numero → columna en el DataTable
        var map = new Dictionary<int, string>
        {
            { 69, "Aut69" },
            { 70, "Aut70" },
            { 71, "Aut71" },
            { 72, "Aut72" },
            { 73, "Aut73" },
            { 74, "Aut74" },
            { 75, "Aut75" },
            { 76, "Aut76" },
            { 77, "Aut77" },
            { 78, "Aut78" }
        };

        foreach (RepeaterItem item in rptDeclaraciones.Items)
        {
            var chk = (System.Web.UI.HtmlControls.HtmlInputCheckBox)item.FindControl("chkDeclaracion");
            var lblNumero = (System.Web.UI.WebControls.Label)item.FindControl("lblNumero");

            if (chk.Checked)
            {
                int numero;
                if (int.TryParse(lblNumero.Text, out numero) && map.ContainsKey(numero))
                {
                    rDatos[0][map[numero]] = "X";
                }
            }
        }
        return dt;
    }
}