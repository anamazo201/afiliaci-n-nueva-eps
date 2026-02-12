using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrFiltrarFormularios : System.Web.UI.UserControl
{
    csAFE cAFE = new csAFE();
    protected ListItem lstCot = new ListItem("Todos", "-1");
    csUsuario cUsuario = new csUsuario();
    int IdAsesorSesion;

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            Session["GrillaAFE"] = null;
            Session["InfDetalleProduccionAFE"] = null;
            if (cAFE.ConsultaTiposDocumentosAE())
            {
                drpTipoDocumentoFiltro.DataSource = cAFE.DsDatos.Tables[0];
                drpTipoDocumentoFiltro.DataTextField = "Descripcion";
                drpTipoDocumentoFiltro.DataValueField = "IdTipo";
                drpTipoDocumentoFiltro.DataBind();
                drpTipoDocumentoFiltro.Items.Add(lstCot);
                drpTipoDocumentoFiltro.SelectedIndex = drpTipoDocumentoFiltro.Items.IndexOf(drpTipoDocumentoFiltro.Items.FindByValue("-1"));

            }


            DateTime fecha = DateTime.Now;
            string fechaFormateada = fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            // Resta un mes
            DateTime fechaAnterior = fecha.AddDays(-3);

            txtRadicacionIni.Text = fechaAnterior.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            txtRadicacion.Text = fechaFormateada;

            if (cUsuario.IdRol == "62" || cUsuario.IdRol == "2") //Administrador - Mesa
            {
                rwAsesor.Visible = btnDescargar.Visible = true;
                IdAsesorSesion = -1;
            } 
            else if (cUsuario.IdRol == "1") //Asesor
            {
                IdAsesorSesion = Convert.ToInt32(cUsuario.IdAsesor);
                rwAsesor.Visible = btnDescargar.Visible = false;
            }
            else
            {
                btnConsultar.Enabled = false;
            }

            ContarProduccion(txtRadicacionIni.Text.Trim(), txtRadicacion.Text.Trim(), IdAsesorSesion);

            if (cAFE.ConsultaProduccionAFE(txtRadicacionIni.Text.Trim(),
                    txtRadicacion.Text.Trim(), IdAsesorSesion, -2, -1, string.Empty))
            {
                if (cAFE.DsDatos.Tables.Count > 0)
                {
                    if (cAFE.DsDatos.Tables[0].Rows.Count > 0)
                    {
                        grProduccionAFE.DataSource = cAFE.DsDatos.Tables[0];
                        grProduccionAFE.DataBind();
                        Session["GrillaAFE"] = cAFE.DsDatos.Tables[0];
                        lblCantidad.Text = cAFE.DsDatos.Tables[0].Rows.Count.ToString();
                    }
                    if (cAFE.DsDatos.Tables[1].Rows.Count > 0)
                    {
                        Session["InfDetalleProduccionAFE"] = cAFE.DsDatos.Tables[1];
                    }
                    else
                        Session["InfDetalleProduccionAFE"] = null;
                }
                else
                {
                    lblCantidad.Text = "0";
                    Session["GrillaAFE"] = null;
                }
            }
        }
    }

    private void ContarProduccion(string FechaIni, string FechaFin, int IdAsesor)
    {
        if (cAFE.ConteoTableroAFE(FechaIni, FechaFin, IdAsesor))
        {
            if (cAFE.DtDatos.Rows.Count > 0)
            {
                kpiDevolucion.InnerText = cAFE.DtDatos.Rows[0]["Devolucion"].ToString();
                kpiPendientes.InnerText = cAFE.DtDatos.Rows[0]["Pendientes"].ToString();
                kpiRadicados.InnerText = cAFE.DtDatos.Rows[0]["Radicados"].ToString();
                kpiRechazados.InnerText = cAFE.DtDatos.Rows[0]["Rechazados"].ToString();
            }
        }
    }

    protected void grProduccionAFE_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        // Solo interesan las filas de datos
        if (e.Row.RowType != DataControlRowType.DataRow) return;

        DataRowView drv = e.Row.DataItem as DataRowView;
        if (drv == null) return;

        int idEstado = 0;
        if (drv["IdEstadoSolicitud"] != DBNull.Value)
            int.TryParse(drv["IdEstadoSolicitud"].ToString(), out idEstado);

        // Encontrar el control lblEstado y reemplazar por un badge coloreado
        var lbl = e.Row.FindControl("lblEstado") as Label;
        if (lbl != null)
        {
            string textoEstado = HttpUtility.HtmlEncode(lbl.Text);
            string badgeClass = "badge-secondary"; // default
            string rowClass = "";

            switch (idEstado)
            {
                //case 0: badgeClass = "badge badge-pill badge-secondary"; rowClass = ""; break;            // Preradicado
                //case 1: badgeClass = "badge badge-pill badge-info"; rowClass = ""; break;            // Firma del empleador
                //case 2: badgeClass = "badge badge-pill badge-primary"; rowClass = ""; break;            // Firma del afiliado
                //case 3: badgeClass = "badge badge-pill badge-success"; rowClass = "table-success"; break;// Radicado (verde fila)
                //case 4: badgeClass = "badge badge-pill badge-warning"; rowClass = "table-warning"; break;// En proceso (amarillo)
                //case 5: badgeClass = "badge badge-pill badge-dark"; rowClass = ""; break;            // Finalizado
                //case 6: badgeClass = "badge badge-pill badge-danger"; rowClass = "table-danger"; break; // Rechazado (rojo)
                
                case 0: badgeClass = "badge badge-info"; rowClass = "table-info"; break;           // Preradicado
                case 1: badgeClass = "badge badge-primary"; rowClass = "table-info"; break;            // Preradicado
                case 2: badgeClass = "badge badge-primary"; rowClass = "table-info"; break;            // Preradicado
                case 3: badgeClass = "badge badge-success"; rowClass = "table-success"; break;// Radicado (verde fila)
                case 5: badgeClass = "badge badge-warning"; rowClass = "table-warning"; break;// Devolucion (amarillo)              
                case 6: badgeClass = "badge badge-danger"; rowClass = "table-danger"; break; // Rechazado (rojo)
                default: badgeClass = "badge-secondary"; break;
            }

            // Reemplazamos el label por HTML con badge
            lbl.Text = string.Format("<span class='badge {0}' style='font-size:0.80rem'>{1}</span>", badgeClass, textoEstado);
            if (!string.IsNullOrEmpty(rowClass))
                e.Row.CssClass = rowClass;
        }
    }

    protected void grProduccionAFE_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Seleccionar")
        {
            //int index = Convert.ToInt32(e.CommandArgument);
            var a = e.CommandSource;
            string Valor = ((System.Web.UI.WebControls.LinkButton)a).Text;
            ConsultaGrupoFamiliar(Valor);
        }
    }

    private void ConsultaGrupoFamiliar(string IdProduccion)
    {
        if (cAFE.ConsultaGrupoFamiliarAFE(IdProduccion))
        {
            if (cAFE.DtDatos.Rows.Count > 0)
            {
                grGrupoFamiliar.DataSource = cAFE.DtDatos;
                grGrupoFamiliar.DataBind();
            }
            else
            {
                grGrupoFamiliar.DataSource = null;
                grGrupoFamiliar.DataBind();
            }
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        IdAsesorSesion = -1;
        MessageAlert1.Ocultar();
        if (txtAsesor.Text.Trim() != string.Empty)
        {
            if (IdAsesor.Text != string.Empty)
                IdAsesorSesion = Convert.ToInt32(IdAsesor.Text.Trim());
        }
        else
        {
            if ((cUsuario.IdRol != "62" && cUsuario.IdRol != "2"))  //Administrador - Mesa
                IdAsesorSesion = Convert.ToInt32(cUsuario.IdAsesor);
        }

        if (cAFE.ConsultaProduccionAFE(txtRadicacionIni.Text.Trim(),
                    txtRadicacion.Text.Trim(), IdAsesorSesion, Convert.ToInt16(drpEstadoFormulario.SelectedValue),
                    Convert.ToInt16(drpTipoDocumentoFiltro.SelectedValue), txtNoFormulario.Text))
        {
            grGrupoFamiliar.DataSource = null;
            grGrupoFamiliar.DataBind();

            if (cAFE.DsDatos.Tables.Count > 0)
            {
                if (cAFE.DsDatos.Tables[0].Rows.Count > 0)
                {
                    grProduccionAFE.DataSource = cAFE.DsDatos.Tables[0];
                    grProduccionAFE.DataBind();
                    Session["GrillaAFE"] = cAFE.DsDatos.Tables[0];
                    lblCantidad.Text = cAFE.DsDatos.Tables[0].Rows.Count.ToString();
                }
                else
                {
                    grProduccionAFE.DataSource = null;
                    grProduccionAFE.DataBind();
                    Session["GrillaAFE"] = null;
                    lblCantidad.Text = "0";
                }

                if (cAFE.DsDatos.Tables[1].Rows.Count > 0)
                {
                    Session["InfDetalleProduccionAFE"] = cAFE.DsDatos.Tables[1];
                }
                else
                    Session["InfDetalleProduccionAFE"] = null;
            }
            
        }

        ContarProduccion(txtRadicacionIni.Text.Trim(), txtRadicacion.Text.Trim(), IdAsesorSesion);
    }

    protected void grProduccionAFE_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grProduccionAFE.DataSource = (DataTable)Session["GrillaAFE"];
        grProduccionAFE.PageIndex = e.NewPageIndex;
        grProduccionAFE.DataBind();
    }

    protected void btnDescargar_Click(object sender, EventArgs e)
    {
        if (Session["InfDetalleProduccionAFE"] != null)
        {
            string sFileNameReafiliacion = "InfDetalleProduccionAFE_" + cUsuario.CodigoAsesor + "_" + DateTime.Now.Second + ".txt";
            string sRuta = Server.MapPath("~//tmp//");

            CreateTXTFileColumns(((DataTable)Session["InfDetalleProduccionAFE"]), sFileNameReafiliacion, sRuta);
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
}