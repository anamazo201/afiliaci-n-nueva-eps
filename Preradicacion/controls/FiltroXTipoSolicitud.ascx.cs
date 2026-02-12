#region Código
/*
 * Archivo: FiltroXTipoSolicitud.ascx.cs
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

public partial class controls_FiltroXTipoSolicitud : System.Web.UI.UserControl
{
    csUsuario cUsuario = new csUsuario();
    csLogic cLogica = new csLogic();
    protected ListItem lst = new ListItem("Seleccionar", "-1");

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];

        if (!IsPostBack)
        {
            Session["Anexos"] = null;
            Session["TipoSolicitud"] = null;

            if (cLogica.ConsultaTiposDocumentos())
            {                
                drpTipoDocumentoFiltro.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumentoFiltro.DataTextField = "Descripcion";
                drpTipoDocumentoFiltro.DataValueField = "IdTipo";
                drpTipoDocumentoFiltro.DataBind();
                drpTipoDocumentoFiltro.Items.Add(lst);
                drpTipoDocumentoFiltro.SelectedIndex = drpTipoDocumentoFiltro.Items.IndexOf(drpTipoDocumentoFiltro.Items.FindByValue("-1"));

            }
            if (Request.QueryString["TipoSolicitud"] != null)
            {
                Session["TipoSolicitud"] = Request.QueryString["TipoSolicitud"].ToString();
            }           
            ConsultarAnexos(cUsuario.IdAsesor, Request.QueryString["TipoSolicitud"].ToString(),string.Empty);
        }
    }

    private string sWhere()
    {
        string Where = string.Empty;
        if (txtNoDocumento.Text.Trim() != string.Empty)
        {
            if (drpTipoDocumentoFiltro.SelectedValue == "-1")
                Where = " And p.NumeroDocumentoAfiliado = '" + txtNoDocumento.Text.Trim() + "' And p.IdTipoDocumento = " + drpTipoDocumentoFiltro.SelectedValue;
            else
                Where = " And p.NumeroDocumento = '" + txtNoDocumento.Text.Trim() + "' And p.IdTipoDocumento = " + drpTipoDocumentoFiltro.SelectedValue;
        }
        if (txtRadicacion.Text.Trim() != string.Empty)
        {
            if (Where != string.Empty)
            {
                Where = Where + " And p.FechaRadicacion BetWeen Convert(Datetime,'" + txtRadicacion.Text.Trim() + "',103) And Convert(Datetime,'" + txtRadicacion.Text.Trim() + " 23:59',103)";
            }
            else
            {
                Where = " And p.FechaRadicacion BetWeen Convert(Datetime,'" + txtRadicacion.Text.Trim() + "',103) And Convert(Datetime,'" + txtRadicacion.Text.Trim() + " 23:59',103)";
            }
        }
        return Where.Replace(",", ";");
    }

    public void ConsultarAnexos(string IdAsesor,string TipoSolicitud, string sWhere)
    {
        if (cLogica.ConsultaAnexosXAsesor(IdAsesor, TipoSolicitud, sWhere))
        {
            grAnexos.DataSource = cLogica.DtDatos;
            grAnexos.DataBind();
            Session["Anexos"] = cLogica.DtDatos;
        }
    }
    protected void grAnexos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sFileName;
        string fileExt;
        string sName;
        string IdMobility;

        if (e.CommandName == "Visualiza")
        {
            sFileName = Convert.ToString(e.CommandArgument);
            sName = System.IO.Path.GetFileName(e.CommandArgument.ToString());
            fileExt = System.IO.Path.GetExtension(sFileName);
            if (fileExt.ToLower() == ".pdf")
            {
                //sRutaAnexo = ViewState["RutaAnexos"].ToString() + sFileName;
                if (sFileName != string.Empty)
                {
                    if (System.IO.File.Exists(sFileName))
                    {
                        //sFileName = Path.GetFileName(sRutaAnexo);

                        FileInfo toDownload = new FileInfo(sFileName);
                        Response.Clear();
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + sName);
                        Response.AddHeader("Content-Length", toDownload.Length.ToString());
                        Response.ContentType = "application/octet-stream";
                        Response.WriteFile(sFileName);
                        Response.End();
                    }
                    //else
                    //{
                    //    //trMensaje.Visible = true;
                    //    //lblMensajes.Text = "No se encuentra el Archivo";
                    //    MessageAlert1.MensajeAlert("No se encuentra el Archivo");
                    //}
                }
            }
        }
        else if (e.CommandName == "Ver")
        {
            IdMobility = Convert.ToString(e.CommandArgument);
            if (cLogica.VerGrupoFamiliar(IdMobility))
            {
                grGrupoFamiliar.DataSource = cLogica.DtDatos;
                grGrupoFamiliar.DataBind();
            }
        }
    }

    protected void grAnexos_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grAnexos.DataSource = (DataTable)Session["Anexos"];
        grAnexos.PageIndex = e.NewPageIndex;
        grAnexos.DataBind();
    }

    protected void grAnexos_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager)
        {
            if (Session["TipoSolicitud"] != null)
            {
                if (Session["TipoSolicitud"].ToString() != "4")
                    e.Row.Cells[0].Visible = false;

            }            
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        if (cLogica.ConsultaAnexosXAsesor(cUsuario.IdAsesor, Session["TipoSolicitud"].ToString(), 
                sWhere()))
        {
            grAnexos.DataSource = cLogica.DtDatos;
            grAnexos.DataBind();
            Session["Anexos"] = cLogica.DtDatos;
        }
        else
        {
            grAnexos.DataSource = null;
            grAnexos.DataBind();
            Session["Anexos"] = null;
        }
    }
}
#endregion // Código
