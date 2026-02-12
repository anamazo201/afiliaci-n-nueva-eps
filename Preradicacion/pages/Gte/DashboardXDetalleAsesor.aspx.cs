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

            if (Request.QueryString["IdAsesor"] != null)
            {
                if (Session["FechaRadicacion1"] != null)
                {
                    txtRadicacionIni.Text = Session["FechaRadicacion1"].ToString();
                    txtRadicacion.Text = Session["FechaRadicacion2"].ToString();
                }


                Session["IdAsesor"] = Request.QueryString["IdAsesor"].ToString();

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

    protected string ObtenerDatosZonalXDetalleAsesor()
    {
        DataTable dt = new DataTable();
        string sDatos = string.Empty;

        using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CnBD"].ToString()))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandText = "dbo.paInformeXDetalleAsesor";
                cmd.Parameters.Add("@IdAsesor", SqlDbType.Int).Value = Session["IdAsesor"].ToString();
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

                                sDatos = "[['Dia', 'Cantidad'],";
                                foreach (DataRow r in dt.Rows)
                                {
                                    sDatos = sDatos + "[";
                                    sDatos = sDatos + "'" + r[0] + "'" + "," + r[1];
                                    sDatos = sDatos + "],";
                                }
                                sDatos = sDatos + "]";
                                grdZonalXDetalleAsesor.DataSource = ds.Tables[0];
                                grdZonalXDetalleAsesor.DataBind();
                                Session["CantidadAsesorXZonal"] = ds.Tables[0];
                                //lblZona.Text = ds.Tables[1].Rows[0]["Nombre"].ToString();
                                lnkZonal.Text = ds.Tables[1].Rows[0]["Nombre"].ToString();
                                lnkZonal.NavigateUrl = "../Gte/DashboardXAsesor.aspx?IdZonal=" + Session["IdZonal"].ToString();
                                lblNombreAsesor.Text = ds.Tables[2].Rows[0]["NombreAsesorComercial"].ToString();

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
        //lnkZonal.Text = ds.Tables[1].Rows[0]["Nombre"].ToString();
        //lnkZonal.NavigateUrl = "../Gte/DashboardXAsesor.aspx?IdZonal=" + Session["IdZonal"].ToString();
        Response.Redirect("DashboardXDetalleAsesor.aspx?IdAsesor=" + Session["IdAsesor"].ToString());
    }

    protected void grdZonalXDetalleAsesor_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdZonalXDetalleAsesor.DataSource = (DataTable)Session["CantidadAsesorXZonal"];
        grdZonalXDetalleAsesor.PageIndex = e.NewPageIndex;
        grdZonalXDetalleAsesor.DataBind();
    }
}