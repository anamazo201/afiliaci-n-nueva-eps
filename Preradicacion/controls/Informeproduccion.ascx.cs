#region Código
/*
 * Archivo: Informeproduccion.ascx.cs
 * Propósito: Código-behind de control de usuario (ASP.NET WebForms).
 * Nota de auditoría: Se agregan comentarios/documentación para mejorar trazabilidad y mantenibilidad,
 * sin modificar la lógica funcional ni el comportamiento del sistema.
 * Fecha de documentación: 2026-02-11
 */

﻿using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_Informeproduccion : System.Web.UI.UserControl
{
    csCaptura cInforme = new csCaptura();
    csUsuario cUsuario = new csUsuario();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            Session["InfDetalleProduccion"] = null;

            if (cUsuario.IdRol == "7")
                rTipoSolicitud.Visible = true;
            else
                rTipoSolicitud.Visible = false;
            
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sSql = string.Empty;
        string sCodigoAsesor = string.Empty;
        MessageAlert1.Ocultar();

        //rTipoSolicitud.Visible
        //if (drpTipoSolicitud.SelectedValue == "1")
        if (cUsuario.IdRol == "3")
        {
            sSql = "dbo.paConsultaProduccionCaptura";
            rCaptura.Visible = true;
            rValidador.Visible = false;
            sCodigoAsesor = cUsuario.CodigoAsesor;
        }
        else if (cUsuario.IdRol == "4")
        {
            sSql = "dbo.paConsultaProduccionValidador";
            rCaptura.Visible = false;
            rValidador.Visible = true;
            sCodigoAsesor = cUsuario.CodigoAsesor;
        }
        else if (cUsuario.IdRol == "7")
        {
            if (drpTipoSolicitud.SelectedValue == "1")
            {
                sSql = "dbo.paConsultaProduccionCaptura";
                rCaptura.Visible = true;
                rValidador.Visible = false;               
            }
            else if (drpTipoSolicitud.SelectedValue == "3")
            {
                sSql = "dbo.paConsultaProduccionValidador";
                rCaptura.Visible = false;
                rValidador.Visible = true;
            }
        }

        if (cInforme.ConsultaProduccionCaptura(txtRadicacionIni.Text, txtRadicacionFin.Text, sCodigoAsesor, sSql))
        {
            if (cUsuario.IdRol == "3")
            {
                if (cInforme.DtDatos.Rows.Count > 0)
                {
                    grDetalleProduccionCaptura.DataSource = cInforme.DtDatos;
                    grDetalleProduccionCaptura.DataBind();
                    lblCantidad.Text = cInforme.DtDatos.Rows.Count.ToString();
                    Session["InfDetalleProduccion"] = cInforme.DtDatos;
                }
                else
                {
                    grDetalleProduccionCaptura.DataSource = null;
                    grDetalleProduccionCaptura.DataBind();
                    lblCantidad.Text = "0";
                    Session["InfDetalleProduccion"] = null;
                }
            }
            else if (cUsuario.IdRol == "7")
            {
                if (cInforme.DtDatos.Rows.Count > 0)
                {
                    if (drpTipoSolicitud.SelectedValue == "1")
                    {
                        grDetalleProduccionCaptura.DataSource = cInforme.DtDatos;
                        grDetalleProduccionCaptura.DataBind();
                        lblCantidad.Text = cInforme.DtDatos.Rows.Count.ToString();
                        Session["InfDetalleProduccion"] = cInforme.DtDatos;
                    }
                    else if (drpTipoSolicitud.SelectedValue == "3")
                    {
                        grdDetalleValidador.DataSource = cInforme.DtDatos;
                        grdDetalleValidador.DataBind();
                        lblCantidad.Text = cInforme.DtDatos.Rows.Count.ToString();
                        Session["InfDetalleProduccion"] = cInforme.DtDatos;
                    }                
                }
                else
                {
                    grdDetalleValidador.DataSource = null;
                    grdDetalleValidador.DataBind();
                    lblCantidad.Text = "0";
                    Session["InfDetalleProduccion"] = null;
                }
            }
            else if (cUsuario.IdRol == "4")
            {
                grdDetalleValidador.DataSource = cInforme.DtDatos;
                grdDetalleValidador.DataBind();
                lblCantidad.Text = cInforme.DtDatos.Rows.Count.ToString();
                Session["InfDetalleProduccion"] = cInforme.DtDatos;
            }
        }
        else
        {
            MessageAlert1.MensajeAlert(cInforme.Mensaje);
        }
    }

    protected void btnDescargar_Click(object sender, EventArgs e)
    {
        if (Session["InfDetalleProduccion"] != null)
        {
            string sFileNameReafiliacion = "InfDetalleProduccion_" + cUsuario.CodigoAsesor + "_" + DateTime.Now.Second + ".txt";
            string sRuta = Server.MapPath("~//tmp//");

            CreateTXTFileColumns(((DataTable)Session["InfDetalleProduccion"]), sFileNameReafiliacion, sRuta);
        }
        else
        {
            MessageAlert1.MensajeAlert("No existe registros a descargar.");
        }
    }

    private void CreateTXTFileColumns(DataTable dt, string sfilename, string strFilePath)
    {
        StreamWriter sw = new StreamWriter(strFilePath + sfilename, false);
        int iColCount = dt.Columns.Count;

        // Escribiendo las Columnas del DataTable.
        for (int i = 0; i < iColCount; i++)
        {
            sw.Write(dt.Columns[i]);
            if (i < iColCount - 1)
            {
                sw.Write("|");
            }
        }

        sw.Write(sw.NewLine);

        foreach (DataRow dr in dt.Rows)
        {
            for (int i = 0; i < iColCount; i++)
            {
                if (!Convert.IsDBNull(dr[i]))
                {
                    sw.Write(dr[i].ToString());
                }

                if (i < iColCount - 1)
                {
                    sw.Write("|");
                }
            }
            sw.Write(sw.NewLine);
        }
        sw.Close();

        Response.Clear();
        Response.ContentType = "text/text";
        Response.AddHeader("Content-Disposition", "attachment; filename=" + sfilename);
        Response.WriteFile(strFilePath + sfilename);
        Response.Flush();
        Response.End();
    }

    protected void grDetalleProduccionCaptura_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grDetalleProduccionCaptura.DataSource = (DataTable)Session["InfDetalleProduccion"];
        grDetalleProduccionCaptura.PageIndex = e.NewPageIndex;
        grDetalleProduccionCaptura.DataBind();
    }

    protected void grdDetalleValidador_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDetalleValidador.DataSource = (DataTable)Session["InfDetalleProduccion"];
        grdDetalleValidador.PageIndex = e.NewPageIndex;
        grdDetalleValidador.DataBind();
    }
}
#endregion // Código
