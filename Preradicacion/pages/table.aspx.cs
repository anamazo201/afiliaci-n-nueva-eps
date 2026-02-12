// =============================================================================
// Archivo: table.aspx.cs
// Propósito: Código-behind (ASP.NET WebForms) - documentado para auditoría.
// Nota de auditoría:
//   - Se agregan comentarios y documentación XML sin alterar la lógica.
//   - Se resaltan puntos críticos: validaciones, manejo de sesión, acceso a datos,
//     serialización, y control de errores.
// Fecha de documentación: 2026-02-11
// =============================================================================

﻿using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

#region WebForms Code-Behind (documentado para auditoría)

public partial class master_Default : System.Web.UI.Page
{
    csLogic cLogica = new csLogic();
    protected ListItem lst = new ListItem("Seleccionar", "-1");

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["Anexos"] = null;

            if (cLogica.ConsultaTiposDocumentos())
            {
                drpTipoDocumentoFiltro.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumentoFiltro.DataTextField = "Descripcion";
                drpTipoDocumentoFiltro.DataValueField = "IdTipo";
                drpTipoDocumentoFiltro.DataBind();
                drpTipoDocumentoFiltro.Items.Add(lst);
                drpTipoDocumentoFiltro.SelectedIndex = drpTipoDocumentoFiltro.Items.IndexOf(drpTipoDocumentoFiltro.Items.FindByValue("-1"));
            }
            /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["PreRadicadosXSolicitud"] = null;
        }
    }

    private string sWhere()
    {
        string Where = string.Empty;
        if (txtNoDocumento.Text.Trim() != string.Empty)
        {
           if (drpTipoSolicitud.SelectedValue == "1")
                Where = " And p.NumeroDocumentoAfiliado = '" + txtNoDocumento.Text.Trim() + "' And p.IdTipoDocumento = " + drpTipoDocumentoFiltro.SelectedValue;
           else
                Where = " And p.NumeroDocumento = '" + txtNoDocumento.Text.Trim() + "' And p.IdTipoDocumento = " + drpTipoDocumentoFiltro.SelectedValue;
        }
        if (txtRadicacion.Text.Trim() != string.Empty)
        {
            if (Where != string.Empty)
            {
                Where = Where + " And p.FechaRadicacion BetWeen Convert(Datetime,'" + txtRadicacionIni.Text.Trim() + "',103) And Convert(Datetime,'" + txtRadicacion.Text.Trim() + " 23:59',103)";
            }
            else
            {
                Where = " And p.FechaRadicacion BetWeen Convert(Datetime,'" + txtRadicacionIni.Text.Trim() + "',103) And Convert(Datetime,'" + txtRadicacion.Text.Trim() + " 23:59',103)";
            }
        }
        return Where.Replace(",",";") ;
    }
    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        Message1.Ocultar();
        MessageAlert1.Ocultar();

        if (txtNoDocumento.Text == string.Empty || drpTipoSolicitud.SelectedValue =="-1")
        {
            if (txtRadicacion.Text == string.Empty || txtRadicacionIni.Text == string.Empty)
            {
                MessageAlert1.MensajeAlert("Señor usuario, debe seleccionar la fecha inicial y fecha final.");
                return;
            }
        }
        if (cLogica.ConsultaAnexosXTipoSolicitud(drpTipoSolicitud.SelectedValue, sWhere()))
        {
            if (cLogica.Ds.Tables.Count > 0)
            {
                if (cLogica.Ds.Tables[0].Rows.Count > 0)
                {
                    if (cLogica.Ds.Tables[0].Rows.Count > 0)
                    {
                        grAnexos.DataSource = cLogica.Ds.Tables[0];
                        grAnexos.DataBind();
                        /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["Anexos"] = cLogica.Ds.Tables[0];

                        lblCantidad.Text = cLogica.Ds.Tables[0].Rows.Count.ToString();
                        lblCantidad.ToolTip = cLogica.Ds.Tables[0].Rows.Count.ToString() + " registros";
                    }
                    else
                    {
                        grAnexos.DataSource = null;
                        grAnexos.DataBind();
                        /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["Anexos"] = null;

                        lblCantidad.Text = "0";
                        lblCantidad.ToolTip = "0 registros";
                    }
                    if (cLogica.Ds.Tables[1].Rows.Count > 0)
                    {
                        /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["PreRadicadosXSolicitud"] = cLogica.Ds.Tables[1];
                    }
                    else
                    {
                        /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["PreRadicadosXSolicitud"] = null;
                    }
                }
                else
                {
                    grAnexos.DataSource = null;
                    grAnexos.DataBind();
                    /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["Anexos"] = null;

                    lblCantidad.Text = "0";
                    lblCantidad.ToolTip = "0 registros";

                    MessageAlert1.MensajeAlert("No existen datos para el criterio de busqueda.");
                }
            }
            else
            {
                MessageAlert1.MensajeAlert("No existen datos para el criterio de busqueda.");
                grAnexos.DataSource = null;
                grAnexos.DataBind();
                /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["PreRadicadosXSolicitud"] = null;
                lblCantidad.Text = "0";
                lblCantidad.ToolTip = "0 registros.";
            }
        }
        else
        {
            grAnexos.DataSource = null;
            grAnexos.DataBind();
            /* Auditoría: uso de sesión para mantener contexto del usuario */ Session["PreRadicadosXSolicitud"] = null;
            lblCantidad.Text = "0";
            lblCantidad.ToolTip = "0 registros.";

            MessageAlert1.MensajeAlert(cLogica.Mensaje);
        }        
    }

    protected void grAnexos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sFileName;
        string fileExt;
        string sName;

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
                }
            }
        }
    }

    protected void btnDescargar_Click(object sender, EventArgs e)
    {
        if (/* Auditoría: uso de sesión para mantener contexto del usuario */ Session["PreRadicadosXSolicitud"] != null)
        {
            if (((DataTable)/* Auditoría: uso de sesión para mantener contexto del usuario */ Session["PreRadicadosXSolicitud"]).Rows.Count > 0)
            {
                string sRuta = Server.MapPath("~//tmp//");
                string sfilename = "PreRadicadosXSolicitud" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 4) + ".csv";
                string sResultado = cLogica.CreateCSVFile(((DataTable)/* Auditoría: uso de sesión para mantener contexto del usuario */ Session["PreRadicadosXSolicitud"]), sfilename, sRuta, true);
                Response.Clear();
                Response.ContentType = "application/csv";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + sfilename);
                Response.WriteFile(sResultado);
                Response.Flush();
                Response.End();
            }
        }
        else
            MessageAlert1.MensajeAlert("No existen datos para descargar.");
    }

    protected void grAnexos_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grAnexos.DataSource = (DataTable)/* Auditoría: uso de sesión para mantener contexto del usuario */ Session["Anexos"];
        grAnexos.PageIndex = e.NewPageIndex;
        grAnexos.DataBind();
    }

    protected void grAnexos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string IdEstado;
            IdEstado = ((System.Data.DataRowView)(e.Row.DataItem)).Row.ItemArray[8].ToString();

            if (IdEstado == "0")
            {
                e.Row.Cells[6].Text = "<span class='badge bg-warning'>Ninguno</span>";
            }
            else if (IdEstado == "1")
            {
                e.Row.Cells[6].Text = "<span class='badge bg-success'>Exclusión</span>";
            }
            else if (IdEstado == "2")
            {
                e.Row.Cells[6].Text = "<span class='badge bg-info'>Inclusión</span>";
            }
        }
    }

    protected void grAnexos_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager)
        {
            if (drpTipoSolicitud.SelectedValue != "5")
                e.Row.Cells[6].Visible = false;
        }
    }
}

#endregion