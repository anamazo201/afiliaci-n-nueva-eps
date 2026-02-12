/*
 * Archivo: mobility.aspx.cs
 * === NOTA DE AUDITORÍA ===
 * Este archivo fue documentado (comentarios) para facilitar su lectura y revisión.
 * No se modificó la lógica funcional; únicamente se agregaron descripciones y anotaciones.
 * Fecha de documentación: 2026-02-11
 */

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>

/// Página/Control WebForms: <b>master_Default</b>. Contiene la lógica de eventos y orquestación de procesos de la interfaz.

/// </summary>

public partial class master_Default : System.Web.UI.Page
{
    csLogic cLogica = new csLogic();
    protected ListItem lst = new ListItem("Seleccionar", "-1");

    csUsuario cUsuario = new csUsuario();
    /// <summary>
    /// Evento de carga de la página (WebForms). Inicializa datos, valida sesión y configura controles.
    /// </summary>
    /// <param name="sender">Parámetro del evento/método.</param>
    /// <param name="e">Parámetro del evento/método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            Session["TipoSolicitud"] = null;
            Session["NombreSolicitud"] = null;

            if (cUsuario.Regimen == "2")
            {
                Response.Redirect("try.aspx", true);
            }

            if (cLogica.ConsultaDepartamentos())
            {
                drpDepartamento.DataSource = cLogica.DtDatos;
                drpDepartamento.DataTextField = "Nombre";
                drpDepartamento.DataValueField = "DepartamentoId";
                drpDepartamento.DataBind();
                drpDepartamento.Items.Add(lst);
                drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue("-1"));
            }

            if (cLogica.ConsultaTiposDocumentos())
            {
                drpTipoDocumento.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumento.DataTextField = "Descripcion";
                drpTipoDocumento.DataValueField = "IdTipo";
                drpTipoDocumento.DataBind();
                drpTipoDocumento.Items.Add(lst);
                drpTipoDocumento.SelectedIndex = drpTipoDocumento.Items.IndexOf(drpTipoDocumento.Items.FindByValue("-1"));

                drpTipoDocumentoConf.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumentoConf.DataTextField = "Descripcion";
                drpTipoDocumentoConf.DataValueField = "IdTipo";
                drpTipoDocumentoConf.DataBind();
                drpTipoDocumentoConf.Items.Add(lst);
                drpTipoDocumentoConf.SelectedIndex = drpTipoDocumentoConf.Items.IndexOf(drpTipoDocumentoConf.Items.FindByValue("-1"));


                drpTipoDocBeneficiario.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocBeneficiario.DataTextField = "Descripcion";
                drpTipoDocBeneficiario.DataValueField = "IdTipo";
                drpTipoDocBeneficiario.DataBind();
                drpTipoDocBeneficiario.Items.Add(lst);
                drpTipoDocBeneficiario.SelectedIndex = drpTipoDocBeneficiario.Items.IndexOf(drpTipoDocBeneficiario.Items.FindByValue("-1"));                               

            }
            if (cLogica.ConsultaPoblacionEspecial())
            {
                drpPoblacionEsp.DataSource = cLogica.DtDatos;
                drpPoblacionEsp.DataTextField = "Descripcion";
                drpPoblacionEsp.DataValueField = "IdPoblacionE";
                drpPoblacionEsp.DataBind();
                drpPoblacionEsp.Items.Add(lst);
                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
            }

            if (cLogica.ConsultaSisben())
            {
                drpEncuestaSISBEN.DataSource = cLogica.DtDatos;
                drpEncuestaSISBEN.DataTextField = "Codigo";
                drpEncuestaSISBEN.DataValueField = "IdSisben";
                drpEncuestaSISBEN.DataBind();
                drpEncuestaSISBEN.Items.Add(lst);
                drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
            }

            if (cLogica.ConsultaParentesco())
            {
                drpParentesco.DataSource = cLogica.DtDatos;
                drpParentesco.DataTextField = "Descripcion";
                drpParentesco.DataValueField = "IdParentesco";
                drpParentesco.DataBind();
                drpParentesco.Items.Add(lst);
                drpParentesco.SelectedIndex = drpParentesco.Items.IndexOf(drpParentesco.Items.FindByValue("-1"));
            }

            if (Request.QueryString["TipoSolicitud"] != null)
            {
                if (Request.QueryString["TipoSolicitud"].ToString() == "4")
                {
                    Session["TipoSolicitud"] = "4"; // Request.QueryString["TipoSolicitud"].ToString();
                    Session["NombreSolicitud"] = "Movilidad";
                }
                else
                {
                    Response.Redirect("try.aspx", true);
                    //MessageAlert1.MensajeAlert("Error al ingresar al modulo, intentelo nuevamente.");
                    //btnRegistrar.Enabled = false;
                }
            }
            else
            {
                Response.Redirect("try.aspx", true);
                //MessageAlert1.MensajeAlert("Error al ingresar al modulo, intentelo nuevamente.");
                //btnRegistrar.Enabled = false;
            }

            Session["Beneficiarios"] = null;
        }
    }
    /// <summary>
    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.
    /// </summary>
    /// <param name="sender">Parámetro del evento/método.</param>
    /// <param name="e">Parámetro del evento/método.</param>
    protected void btnRegistrar_Click(object sender, EventArgs e)
    {
        Message1.Ocultar();
        MessageAlert1.Ocultar();

        csValidation ValidaCampos = new csValidation();

        if (FileUpload1.HasFile)
        {
            string fileExt = System.IO.Path.GetExtension(FileUpload1.FileName);
            if (fileExt.ToLower() == ".pdf")
            {
                int _size = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LenFilePlano"]);
                double valor = ValidaCampos.CalcularByteMegas(_size);
                if ((FileUpload1.PostedFile.ContentLength > _size))
                {
                    MessageAlert1.MensajeAlert("El tamaño del archivo supera los " + valor + "MB, por favor verifique.");
                    return;
                }

                if (!ValidaCampos.Telefono(txtTelefono.Text.Trim(),cUsuario.vTelefono))
                {
                    MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                    return;
                }

                if (!ValidaCampos.Celular(txtCelular.Text.Trim(),cUsuario.vCelular))
                {
                    MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                    return;
                }

                if (!ValidaCampos.DocumentoBeneficiario(Convert.ToInt32(drpTipoDocumento.SelectedValue), txtNoDocumento.Text.Trim()))
                {
                    MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                    return;
                }
                if (Session["Beneficiarios"] != null)
                {

                    if (txtCantBeneficiarios.Text == string.Empty)
                        txtCantBeneficiarios.Text = "0";

                    if (!ValidaCampos.CantidadBeneficiarios(txtCantBeneficiarios.Text.Trim(), Session["TipoSolicitud"].ToString()))
                    {
                        MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                        return;
                    }


                    if (((DataTable)Session["Beneficiarios"]).Rows.Count > Convert.ToInt32(txtCantBeneficiarios.Text.Trim()))
                    {
                        MessageAlert1.MensajeAlert("La cantidad de beneficiarios agregados es mayor a la cantidad de beneficiarios.");
                        txtCantBeneficiarios.Focus();
                        return;
                    }
                }

                if (drpEncuestaSISBEN.SelectedValue == "-1" && drpPoblacionEsp.SelectedValue == "-1")
                {
                    MessageAlert1.MensajeAlert("Debe diligenciar solo uno de los dos campos: Tipo encuesta SISBEN y población.");
                    drpEncuestaSISBEN.Focus();
                    return;
                }

                string sDia, sMes, sAno;
                sDia = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
                sMes = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
                sAno = DateTime.Now.Year.ToString();
                string FechaHoy = sDia + sMes + sAno;

                string RutaFile = ConfigurationManager.AppSettings["RutaFile"].ToString();

                string sNameFile = txtNoDocumento.Text.Trim() + "_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 4);

                string RutaBD;

                //Si no existen las carpetas se crean
                if (!Directory.Exists(RutaFile + "\\" + FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\"))
                {
                    DirectoryInfo d = Directory.CreateDirectory(RutaFile + "\\" + FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\");
                }

                string pathFile = RutaFile + FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\" + sNameFile + fileExt.ToLower();
                RutaBD = FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\" + sNameFile + fileExt.ToLower();
                

                if (cLogica.CrearPreCrearMobility(cUsuario.IdAsesor, cUsuario.Regimen, Session["TipoSolicitud"].ToString(), drpTipoDocumento.SelectedValue, txtNoDocumento.Text.Trim(),
                        txtLuis.Text.Trim().Replace(",",""), txtTelefono.Text.Trim(), txtCelular.Text.Trim(), txtCorreo.Text.Trim(),drpDepartamento.SelectedValue, drpMunicipio.SelectedValue, 
                        drpEncuestaSISBEN.SelectedValue, drpPoblacionEsp.SelectedValue, txtCantBeneficiarios.Text.Trim(), RutaBD,(DataTable)Session["Beneficiarios"]))
                {
                    FileUpload1.PostedFile.SaveAs(pathFile);
                    Message1.MensajeInformativo("Los datos se registraron satisfactoriamente.");
                    FiltroXTipoSolicitud1.ConsultarAnexos(cUsuario.IdAsesor, Session["TipoSolicitud"].ToString(), string.Empty);
                }
                else
                {
                    MessageAlert1.MensajeAlert(cLogica.Mensaje);
                }
                LimpiarVentana();
            }
            else
            {
                MessageAlert1.MensajeAlert(cLogica.Mensaje);
            }
        }
        else
        {
            MessageAlert1.MensajeAlert("Seleccione el soporte");
        }
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    private void LimpiarVentana()
    {
        drpTipoDocumento.SelectedIndex = drpTipoDocumento.Items.IndexOf(drpTipoDocumento.Items.FindByValue("-1"));
        drpTipoDocBeneficiario.SelectedIndex = drpTipoDocBeneficiario.Items.IndexOf(drpTipoDocBeneficiario.Items.FindByValue("-1"));
        txtNoDocumento.Text = txtCelular.Text = txtTelefono.Text = txtLuis.Text = txtCorreo.Text = txtCantBeneficiarios.Text = txtNoDocumentoBenef.Text = string.Empty;
        drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue("-1"));
        drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
        drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
        drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
        drpParentesco.SelectedIndex = drpParentesco.Items.IndexOf(drpParentesco.Items.FindByValue("-1"));
        grBeneficiarios.DataSource = null;
        grBeneficiarios.DataBind();
    }

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        ConsultarCiudad(drpDepartamento.SelectedValue);
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    /// <param name="depto">Parámetro del evento/método.</param>

    private void ConsultarCiudad(string depto)
    {
        if (cLogica.ConsultaCiudadDepartamentos(depto, Convert.ToInt16(cUsuario.Regimen)))
        {
            drpMunicipio.DataSource = cLogica.DtDatos;
            drpMunicipio.DataTextField = "Nombre";
            drpMunicipio.DataValueField = "valor";
            drpMunicipio.DataBind();
            drpMunicipio.Items.Add(lst);
            drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
        }
        drpMunicipio.Focus();
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    private DataTable EstructuraBeneficiarios()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("IdTipoIdentificacion", typeof(string));
        dt.Columns.Add("TipoIdentificacion", typeof(string));
        dt.Columns.Add("NumeroIdentificacion", typeof(string));
        dt.Columns.Add("IdParentesco", typeof(string));
        dt.Columns.Add("Parentesco", typeof(string));        
        return dt;
    }

    /// <summary>

    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        DataTable dt = EstructuraBeneficiarios();
        DataRow dr;
        bool bExiste = false;
        csValidation ValidaCampos = new csValidation();

        if (Session["Beneficiarios"] != null)
        {
            dt = (DataTable)Session["Beneficiarios"];
            //if (dt.Rows.Count <= Convert.ToInt32(txtNBeneficiarios.Text.Trim()))
            //{
            DataRow[] rDatos = dt.Select("NumeroIdentificacion = '" + txtNoDocumentoBenef.Text.Trim() + "'");
            if (rDatos.Length > 0)
            {
                //Existe el beneficiario, actualizar
                bExiste = true;
                foreach (DataRow row in rDatos)
                {
                    row["IdTipoIdentificacion"] = drpTipoDocBeneficiario.SelectedValue;
                    row["TipoIdentificacion"] = drpTipoDocBeneficiario.SelectedItem.Text;
                    row["NumeroIdentificacion"] = txtNoDocumentoBenef.Text.Trim();
                    row["IdParentesco"] = drpParentesco.SelectedValue;
                    row["Parentesco"] = drpParentesco.SelectedItem.Text;                    
                }
            }
            else
                bExiste = false;
            //}

        }
        if (!bExiste)
        {
            if (!ValidaCampos.DocumentoBeneficiario(Convert.ToInt32(drpTipoDocBeneficiario.SelectedValue), txtNoDocumentoBenef.Text.Trim()))
            {
                MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                return;
            }

            dr = dt.NewRow();

            dr["IdTipoIdentificacion"] = drpTipoDocBeneficiario.SelectedValue;
            dr["TipoIdentificacion"] = drpTipoDocBeneficiario.SelectedItem.Text;
            dr["NumeroIdentificacion"] = txtNoDocumentoBenef.Text.Trim();
            dr["IdParentesco"] = drpParentesco.SelectedValue;
            dr["Parentesco"] = drpParentesco.SelectedItem.Text;
            dt.Rows.Add(dr);
        }

        Session["Beneficiarios"] = dt;
        if (dt.Rows.Count > 0)
        {
            grBeneficiarios.DataSource = dt;
            grBeneficiarios.DataBind();
            txtNoDocumentoBenef.Text = string.Empty;
        }
        LimpiarVentanaBenef();
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    private void LimpiarVentanaBenef()
    {
        txtNoDocumentoBenef.Text = string.Empty;
        drpTipoDocBeneficiario.SelectedIndex = drpTipoDocBeneficiario.Items.IndexOf(drpTipoDocBeneficiario.Items.FindByValue("-1"));
        drpParentesco.SelectedIndex = drpParentesco.Items.IndexOf(drpParentesco.Items.FindByValue("-1"));
    }
    /// <summary>
    /// Manejador de evento de grilla. Gestiona acciones, paginación y formato del control.
    /// </summary>
    /// <param name="sender">Parámetro del evento/método.</param>
    /// <param name="e">Parámetro del evento/método.</param>
    protected void grBeneficiarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int index = Convert.ToInt32(e.CommandArgument);

        GridViewRow row = grBeneficiarios.Rows[index];

        if (e.CommandName == "Eliminar")
        {
            DataTable dt = ((DataTable)Session["Beneficiarios"]);
            DataRow[] rDatos = dt.Select("NumeroIdentificacion = '" + row.Cells[3].Text + "'");
            if (rDatos.Length > 0)
            {
                rDatos[0].Delete();
                ((DataTable)Session["Beneficiarios"]).AcceptChanges();
                Session["Beneficiarios"] = dt;

                if (dt.Rows.Count > 0)
                {
                    grBeneficiarios.DataSource = dt;
                    grBeneficiarios.DataBind();
                }
                else
                {
                    grBeneficiarios.DataSource = null;
                    grBeneficiarios.DataBind();
                    Session["Beneficiarios"] = null;
                }
                LimpiarVentanaBenef();
            }
        }
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void grBeneficiarios_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager)
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[4].Visible = false;
        }
    }
}