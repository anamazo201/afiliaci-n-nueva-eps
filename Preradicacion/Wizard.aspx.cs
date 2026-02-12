/*
 * Archivo: Wizard.aspx.cs
 * Propósito: Control del flujo tipo asistente (Wizard) para el trámite.
 * Nota de auditoría: Este archivo fue documentado con comentarios descriptivos (sin alterar la lógica).
 * Fecha de documentación: 2026-02-11
 */

#region AUDITORIA - Documentación
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Code-behind de la página Wizard. Implementa lógica de UI y flujo del proceso.
/// </summary>
public partial class Wizard : System.Web.UI.Page
{
    /// <summary>
    /// Manejador de ciclo de vida de la página WebForms.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CalcularPorcentaje(1,3);
            //ActualizarEstilosPaso(0, 0);
        }
    }

    /// <summary>
    /// Realiza una operación asociada al flujo de la página.
    /// </summary>
    /// <param name="Paso">Parámetro del método.</param>
    /// <param name="totalCampos">Parámetro del método.</param>
    /// <returns>Resultado de la operación.</returns>
    private int CalcularPorcentaje(int Paso,int totalCampos)
    {
        int llenos = 0;
        int porcentaje = 0;
        if (Paso == 1)
        {
            if (!string.IsNullOrWhiteSpace(ddlTipoDoc.SelectedValue)) llenos++;
            if (!string.IsNullOrWhiteSpace(txtDocumento.Text)) llenos++;
            if (!string.IsNullOrWhiteSpace(ddlAfiliacion.SelectedValue)) llenos++;

            porcentaje = (int)(((double)llenos / totalCampos) * 100);

            // Actualizar badge del paso 1 (puedes hacerlo para otros si quieres)
            badge1.InnerText = porcentaje + "%";
        }
        else if (Paso == 2)
        {
            if (!string.IsNullOrWhiteSpace(TextBox1.Text)) llenos++;
            if (!string.IsNullOrWhiteSpace(TextBox2.Text)) llenos++;
            if (!string.IsNullOrWhiteSpace(txtNoMatricula.Text)) llenos++;

            porcentaje = (int)(((double)llenos / totalCampos) * 100);

            // Actualizar badge del paso 1 (puedes hacerlo para otros si quieres)
            badge2.InnerText = porcentaje + "%";
            badge2.Style.Add("2","badge badge-danger");
        }
        //int totalCampos = 3;



        return porcentaje;
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnNext1_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 1;
        CalcularPorcentaje(1,3);
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnBack1_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 0;
       
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnNext2_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 2;
        CalcularPorcentaje(2,3);
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnBack2_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 1;
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnNext3_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 3;
        CalcularPorcentaje(3,0);
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnBack3_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 2;
    }
}
#endregion // AUDITORIA - Documentación
