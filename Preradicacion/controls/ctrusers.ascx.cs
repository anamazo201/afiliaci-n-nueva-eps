#region Código
/*
 * Archivo: ctrusers.ascx.cs
 * Propósito: Código-behind de control de usuario (ASP.NET WebForms).
 * Nota de auditoría: Se agregan comentarios/documentación para mejorar trazabilidad y mantenibilidad,
 * sin modificar la lógica funcional ni el comportamiento del sistema.
 * Fecha de documentación: 2026-02-11
 */

﻿using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_ctrusers : System.Web.UI.UserControl
{
    csLogic cLogica = new csLogic();
    protected ListItem lst = new ListItem("Seleccionar", "-1");
    csUsuario cUsuario = new csUsuario();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];

        if (!IsPostBack)
        {
            ViewState["Opc"] = "1";
            ViewState["IdAsesor"] = "0";
            Session["Asesores"] = null;

            if (cLogica.ConsultaTiposDocumentos())
            {
                drpTipoDocumento.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumento.DataTextField = "Descripcion";
                drpTipoDocumento.DataValueField = "IdTipo";
                drpTipoDocumento.DataBind();
                drpTipoDocumento.Items.Add(lst);
                drpTipoDocumento.SelectedIndex = drpTipoDocumento.Items.IndexOf(drpTipoDocumento.Items.FindByValue("-1"));

            }
            if (cLogica.ConsultaTablas(cUsuario.IdRol))
            {
                if (cLogica.Ds.Tables.Count > 0)
                {
                    if (cLogica.Ds.Tables[0].Rows.Count > 0)
                    {
                        drpEstado.DataSource = cLogica.Ds.Tables[0];
                        drpEstado.DataTextField = "Nombre";
                        drpEstado.DataValueField = "IdEstado";
                        drpEstado.DataBind();
                        drpEstado.Items.Add(lst);
                        drpEstado.SelectedIndex = drpEstado.Items.IndexOf(drpEstado.Items.FindByValue("-1"));
                    }

                    if (cLogica.Ds.Tables[1].Rows.Count > 0)
                    {
                        drpRol.DataSource = cLogica.Ds.Tables[1];
                        drpRol.DataTextField = "Nombre";
                        drpRol.DataValueField = "IdRol";
                        drpRol.DataBind();
                        drpRol.Items.Add(lst);
                        drpRol.SelectedIndex = drpRol.Items.IndexOf(drpRol.Items.FindByValue("-1"));
                    }

                    if (cLogica.Ds.Tables[2].Rows.Count > 0)
                    {
                        drpCargo.DataSource = cLogica.Ds.Tables[2];
                        drpCargo.DataTextField = "Nombre";
                        drpCargo.DataValueField = "IdCargo";
                        drpCargo.DataBind();
                        drpCargo.Items.Add(lst);
                        drpCargo.SelectedIndex = drpCargo.Items.IndexOf(drpCargo.Items.FindByValue("-1"));
                    }

                    if (cLogica.Ds.Tables[3].Rows.Count > 0)
                    {
                        drpRegional.DataSource = cLogica.Ds.Tables[3];
                        drpRegional.DataTextField = "Nombre";
                        drpRegional.DataValueField = "IdRegional";
                        drpRegional.DataBind();
                        drpRegional.Items.Add(lst);
                        drpRegional.SelectedIndex = drpRegional.Items.IndexOf(drpRegional.Items.FindByValue("-1"));
                    }

                    if (cLogica.Ds.Tables[4].Rows.Count > 0)
                    {
                        drpZonal.DataSource = cLogica.Ds.Tables[4];
                        drpZonal.DataTextField = "Nombre";
                        drpZonal.DataValueField = "IdZonal";
                        drpZonal.DataBind();
                        drpZonal.Items.Add(lst);
                        drpZonal.SelectedIndex = drpZonal.Items.IndexOf(drpZonal.Items.FindByValue("-1"));
                    }
                }
            }
            if (Request.QueryString["IdRol"] != null)
                ConsultaAsesores(Convert.ToInt32(Request.QueryString["IdRol"].ToString()));
            else
                ConsultaAsesores(-1);

            //Message1.MensajeInformativo("Los datos se registraron satisfactoriamente.");
        }
    }

    private void ConsultaAsesores(int IdEstado)
    {
        if (cLogica.GestionAsesores(IdEstado,cUsuario.IdRol))
        {
            if (cLogica.DtDatos.Rows.Count > 0)
            {
                grUsuarios.DataSource = cLogica.DtDatos;
                grUsuarios.DataBind();
                Session["Asesores"] = cLogica.DtDatos;
                lblCantidad.Text = cLogica.DtDatos.Rows.Count.ToString();
            }
            else
            {
                grUsuarios.DataSource = null;
                grUsuarios.DataBind();
                Session["Asesores"] = null;
                lblCantidad.Text = "0";
            }
        }
    }
    protected void grUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int index = Convert.ToInt32(e.CommandArgument);

        GridViewRow row = grUsuarios.Rows[index];
        if (e.CommandName == "Editar")
        {
            Message1.Ocultar();
            MessageAlert1.Ocultar();

            txtCodigoAsesor.Text = row.Cells[0].Text;
            drpTipoDocumento.SelectedIndex = drpTipoDocumento.Items.IndexOf(drpTipoDocumento.Items.FindByValue(row.Cells[13].Text));
            txtNoDocumento.Text = row.Cells[1].Text;
            txtNombre.Text = Server.HtmlDecode(row.Cells[2].Text);
            drpEstado.SelectedIndex = drpEstado.Items.IndexOf(drpEstado.Items.FindByValue(row.Cells[10].Text));
            drpRol.SelectedIndex = drpRol.Items.IndexOf(drpRol.Items.FindByValue(row.Cells[12].Text));
            drpCargo.SelectedIndex = drpCargo.Items.IndexOf(drpCargo.Items.FindByValue(row.Cells[8].Text));

            txtEmail.Text = row.Cells[14].Text;
            drpRegimen.SelectedIndex = drpRegimen.Items.IndexOf(drpRegimen.Items.FindByValue(row.Cells[11].Text));
            drpRegional.SelectedIndex = drpRegional.Items.IndexOf(drpRegional.Items.FindByValue(row.Cells[9].Text));

            txtOficina.Text = Server.HtmlDecode(row.Cells[15].Text);
            drpZonal.SelectedIndex = drpZonal.Items.IndexOf(drpZonal.Items.FindByValue(row.Cells[7].Text));
            ViewState["Opc"] = "2";
            ViewState["IdAsesor"] = row.Cells[6].Text;
            rDatosIngreso.Visible = reinicia.Visible = true;
            txtCodigoAsesor.Enabled = false;
        }
    }

    protected void btnRegistrar_Click(object sender, EventArgs e)
    {
        Message1.Visible = MessageAlert1.Visible = true;
        if (cLogica.OperacionAsesores(Convert.ToInt16(ViewState["Opc"].ToString()), Convert.ToInt64(ViewState["IdAsesor"].ToString()),
            txtCodigoAsesor.Text.Trim(), txtNoDocumento.Text.Trim(), txtNombre.Text.Trim(), Convert.ToInt16(drpEstado.SelectedValue), txtEmail.Text.Trim(),
            Convert.ToInt16(drpRegimen.SelectedValue), Convert.ToInt16(drpRol.SelectedValue), Convert.ToInt32(drpRegional.SelectedValue), Convert.ToInt32(drpZonal.SelectedValue), txtOficina.Text.Trim(),
            Convert.ToInt32(drpCargo.SelectedValue), Convert.ToInt32(drpTipoDocumento.SelectedValue)))
        {
            if (ViewState["Opc"].ToString() == "1")
            {
                Message1.MensajeInformativo("Los datos se registraron satisfactoriamente.");
            }
            else
            {
                Message1.MensajeInformativo("Los datos se actualizaron satisfactoriamente.");
            }
        }
        else
        {
            MessageAlert1.MensajeAlert("Error: " + cLogica.Mensaje);
        }
        ConsultaAsesores(-1);
        rDatosIngreso.Visible = false;
        LimpiarVentana();
    }

    private void LimpiarVentana()
    {
        ViewState["Opc"] = "1";
        ViewState["IdAsesor"] = "0";
        txtCodigoAsesor.Text = txtNoDocumento.Text = txtNombre.Text = txtOficina.Text = txtEmail.Text = string.Empty;
        drpEstado.SelectedIndex = drpEstado.Items.IndexOf(drpEstado.Items.FindByValue("-1"));
        drpRegimen.SelectedIndex = drpRegimen.Items.IndexOf(drpRegimen.Items.FindByValue("-1"));
        drpRol.SelectedIndex = drpRol.Items.IndexOf(drpRol.Items.FindByValue("-1"));
        drpRegional.SelectedIndex = drpRegional.Items.IndexOf(drpRegional.Items.FindByValue("-1"));
        drpZonal.SelectedIndex = drpZonal.Items.IndexOf(drpZonal.Items.FindByValue("-1"));
        drpCargo.SelectedIndex = drpCargo.Items.IndexOf(drpCargo.Items.FindByValue("-1"));
        drpTipoDocumento.SelectedIndex = drpTipoDocumento.Items.IndexOf(drpTipoDocumento.Items.FindByValue("-1"));
        txtCodigoAsesor.Enabled = true;
        txtCodigoAsesor.Focus();
    }

    protected void btnNuevoRegistro_Click(object sender, EventArgs e)
    {
        rDatosIngreso.Visible = true;

        LimpiarVentana();
    }

    protected void btnfind_Click(object sender, EventArgs e)
    {
        DataTable dtPeriodosRow = new DataTable();
        Message1.Visible = false;

        if (Session["Asesores"] != null)
        {
            if (txtfind.Text.Trim() == string.Empty)
            {
                ConsultaAsesores(-1);
            }
            else
            {
                dtPeriodosRow = ((DataTable)Session["Asesores"]).Clone();
                DataRow[] drRow = null;
                drRow = ((DataTable)Session["Asesores"]).Select("CodigoAsesor Like '%" + txtfind.Text.Trim() + "%' Or DocumentoIdentidad Like '%" + txtfind.Text.Trim() + "%' Or NombreAsesorComercial Like '%" + txtfind.Text.Trim() + "%'");

                if (drRow.Length > 0)
                {
                    foreach (DataRow dr in drRow)
                    {
                        dtPeriodosRow.ImportRow(dr);
                    }

                    if (dtPeriodosRow.Rows.Count > 0)
                    {
                        //Session["ConsumiblesXCantidad"] = dtPeriodosRow;
                        grUsuarios.DataSource = dtPeriodosRow;
                        grUsuarios.DataBind();
                        lblCantidad.Text = dtPeriodosRow.Rows.Count.ToString();
                        Session["Asesores"] = dtPeriodosRow;
                    }
                }
                else
                {
                    grUsuarios.DataSource = null;
                    grUsuarios.DataBind();
                    lblCantidad.Text = "0";
                    Session["Asesores"] = null;
                }
            }
        }
    }

    protected void grUsuarios_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager)
        {
            e.Row.Cells[6].Visible = e.Row.Cells[7].Visible = e.Row.Cells[8].Visible = e.Row.Cells[9].Visible = e.Row.Cells[10].Visible = e.Row.Cells[11].Visible = false;
            e.Row.Cells[12].Visible = e.Row.Cells[13].Visible = e.Row.Cells[14].Visible = e.Row.Cells[15].Visible = false;
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        rDatosIngreso.Visible = false;
    }

    protected void btnClave_Click(object sender, EventArgs e)
    {
        Message1.Visible = MessageAlert1.Visible = false;
        if (cLogica.paChangeFirts(Convert.ToInt32(ViewState["IdAsesor"].ToString()), txtCodigoAsesor.Text.Trim()))
        {
            Message1.MensajeInformativo("Los datos se registraron satisfactoriamente.");
        }
        else
        {
            MessageAlert1.MensajeAlert("Error: " + cLogica.Mensaje);
        }
        Message1.Visible = MessageAlert1.Visible = true;
    }

    protected void grUsuarios_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grUsuarios.DataSource = (DataTable)Session["Asesores"];
        grUsuarios.PageIndex = e.NewPageIndex;
        grUsuarios.DataBind();
    }
}
#endregion // Código
