using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csLogic cLogica = new csLogic();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session["CantidadAsesorXZonal"] = null;

            if (Request.QueryString["IdZonal"] != null)
            {
                if (Session["FechaRadicacion1"] != null)
                {
                    txtRadicacionIni.Text = Session["FechaRadicacion1"].ToString();
                    txtRadicacion.Text = Session["FechaRadicacion2"].ToString();
                }

                Session["IdZonal"] = Request.QueryString["IdZonal"].ToString();

                if (cLogica.ConsultaZonal())
                {
                    drpTipoZona.DataSource = cLogica.DtDatos;
                    drpTipoZona.DataTextField = "Nombre";
                    drpTipoZona.DataValueField = "IdZonal";
                    drpTipoZona.DataBind();
                    drpTipoZona.SelectedIndex = drpTipoZona.Items.IndexOf(drpTipoZona.Items.FindByValue(Session["IdZonal"].ToString()));
                }
            }
                
        }
    }

    protected string ObtenerDatosZonalXAsesor()
    {
        DataTable dt = new DataTable();
        string sDatos = string.Empty;

        using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CnBD"].ToString()))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandText = "dbo.paInformeXZonaXAsesor";
                cmd.Parameters.Add("@IdZona", SqlDbType.Int).Value = Session["IdZonal"].ToString();
                cmd.Parameters.Add("@FechaRadicacion1", SqlDbType.VarChar).Value = Session["FechaRadicacion1"].ToString();
                cmd.Parameters.Add("@FechaRadicacion2", SqlDbType.VarChar).Value = Session["FechaRadicacion2"].ToString();

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    using (DataSet ds = new DataSet())
                    {
                        sda.Fill(ds);

                        if (ds.Tables.Count > 0)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                dt = ds.Tables[0];

                                sDatos = "[['Asesor', 'Cantidad'],";
                                foreach (DataRow r in dt.Rows)
                                {
                                    sDatos = sDatos + "[";
                                    sDatos = sDatos + "'" + r[0] + "'" + "," + r[1];
                                    sDatos = sDatos + "],";
                                }
                                sDatos = sDatos + "]";
                                grdZonalXAsesor.DataSource = ds.Tables[1];
                                grdZonalXAsesor.DataBind();
                                Session["CantidadAsesorXZonal"] = ds.Tables[1];
                                lblZona.Text = ds.Tables[2].Rows[0]["Nombre"].ToString();

                            }

                            return sDatos;
                        }
                    }
                }
            }
        }
        return sDatos;
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        Session["FechaRadicacion1"] = txtRadicacionIni.Text.Trim();
        Session["FechaRadicacion2"] = txtRadicacion.Text.Trim();
        Session["IdZonal"] = drpTipoZona.SelectedValue;
        Response.Redirect("DashboardXAsesor.aspx?IdZonal="+drpTipoZona.SelectedValue);
    }

    protected void grdZonalXAsesor_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdZonalXAsesor.DataSource = (DataTable)Session["CantidadAsesorXZonal"];
        grdZonalXAsesor.PageIndex = e.NewPageIndex;
        grdZonalXAsesor.DataBind();
    }
}