#region Código
/*
 * Archivo: ctrZonalGrafica.ascx.cs
 * Propósito: Código-behind de control de usuario (ASP.NET WebForms).
 * Nota de auditoría: Se agregan comentarios/documentación para mejorar trazabilidad y mantenibilidad,
 * sin modificar la lógica funcional ni el comportamiento del sistema.
 * Fecha de documentación: 2026-02-11
 */

﻿using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_ctrZonalGrafica : System.Web.UI.UserControl
{    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session["CantidadZonal"] = null;
            if (Session["FechaRadicacion1"]!= null)
            {
                txtRadicacionIni.Text = Session["FechaRadicacion1"].ToString();
                txtRadicacion.Text = Session["FechaRadicacion2"].ToString();
            }
        }
    }

    protected string ObtenerDatosZonal()
    {
        DataTable dt = new DataTable();
        string sDatos = string.Empty;

        using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CnBD"].ToString()))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandText = "dbo.paInformeXZona";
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
                            if (ds.Tables[0].Rows.Count>0)
                            {
                                dt = ds.Tables[0];

                                sDatos = "[['Zonal', 'Cantidad'],";
                                foreach (DataRow r in dt.Rows)
                                {
                                    sDatos = sDatos + "[";
                                    sDatos = sDatos + "'" + r[0] + "'" + "," + r[1];
                                    sDatos = sDatos + "],";
                                }
                                sDatos = sDatos + "]";
                                grdZonal.DataSource = ds.Tables[1];
                                grdZonal.DataBind();
                                Session["CantidadZonal"] = ds.Tables[1];
                                lblTotal.Text = ds.Tables[2].Rows[0]["SumaZona"].ToString();
                            }
                            
                            return sDatos;
                        }
                    }
                }
            }
        }
        return sDatos;
    }

    protected string ObtenerDatos()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("Zonal", typeof(string)));
        dt.Columns.Add(new DataColumn("Cantidad", typeof(int)));

        dt.Rows.Add(new Object[] { "Zonal Santander", 188 });
        dt.Rows.Add(new Object[] { "Zonal Boyaca", 139 });
        dt.Rows.Add(new Object[] { "Zonal Cordoba", 129 });
        dt.Rows.Add(new Object[] { "Zonal Bogota", 121 });
        dt.Rows.Add(new Object[] { "Zonal Valle del Cauca", 120 });

        dt.Rows.Add(new Object[] { "Zonal Norte de Santander", 110 });
        dt.Rows.Add(new Object[] { "Zonal Atlantico", 104 });
        dt.Rows.Add(new Object[] { "Zonal Tolima", 102 });
        dt.Rows.Add(new Object[] { "Zonal Magdalena", 79 });
        dt.Rows.Add(new Object[] { "Zonal Antioquia", 77 });

        //dt.Rows.Add(new Object[] { "Zonal Cundinamarca", 72 });
        //dt.Rows.Add(new Object[] { "Zonal Bolivar", 67 });
        //dt.Rows.Add(new Object[] { "Zonal Huila", 61 });
        //dt.Rows.Add(new Object[] { "Zonal Cesar", 59 });
        //dt.Rows.Add(new Object[] { "Zonal Risaralda", 56 });

        //dt.Rows.Add(new Object[] { "Zonal Sucre", 56 });
        //dt.Rows.Add(new Object[] { "Zonal Meta", 55 });
        //dt.Rows.Add(new Object[] { "Zonal Arauca", 49 });
        //dt.Rows.Add(new Object[] { "Zonal Quindio", 44 });
        //dt.Rows.Add(new Object[] { "Zonal Cauca", 43 });

        string sDatos = string.Empty;
        sDatos = "[['Zonal', 'Cantidad'],";
        foreach (DataRow r in dt.Rows)
        {
            sDatos = sDatos + "[";
            sDatos = sDatos + "'" + r[0] + "'" + "," + r[1];
            sDatos = sDatos + "],";
        }
        sDatos = sDatos + "]";
        return sDatos;
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        Session["FechaRadicacion1"] = txtRadicacionIni.Text.Trim();
        Session["FechaRadicacion2"] = txtRadicacion.Text.Trim();
        Response.Redirect("DashboardXZona.aspx");
    }

    protected void grdZonal_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdZonal.DataSource = (DataTable)Session["CantidadZonal"];
        grdZonal.PageIndex = e.NewPageIndex;
        grdZonal.DataBind();
    }
}
#endregion // Código
