/*
 * Archivo: AfilInclu.aspx.cs
 * === NOTA DE AUDITORÍA ===
 * Este archivo fue documentado (comentarios) para facilitar su lectura y revisión.
 * No se modificó la lógica funcional; únicamente se agregaron descripciones y anotaciones.
 * Fecha de documentación: 2026-02-11
 */

using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Configuration;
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
    protected ListItem lstEncuesta = new ListItem("Seleccionar", "-1");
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

                drpTpoDocEmpleador.DataSource = cLogica.Ds.Tables[1];
                drpTpoDocEmpleador.DataTextField = "Descripcion";
                drpTpoDocEmpleador.DataValueField = "IdTipo";
                drpTpoDocEmpleador.DataBind();
                drpTpoDocEmpleador.Items.Add(lst);
                drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue("-1"));

                drpTipoDocEmpleadorConf.DataSource = cLogica.Ds.Tables[1];
                drpTipoDocEmpleadorConf.DataTextField = "Descripcion";
                drpTipoDocEmpleadorConf.DataValueField = "IdTipo";
                drpTipoDocEmpleadorConf.DataBind();
                drpTipoDocEmpleadorConf.Items.Add(lst);
                drpTipoDocEmpleadorConf.SelectedIndex = drpTipoDocEmpleadorConf.Items.IndexOf(drpTipoDocEmpleadorConf.Items.FindByValue("-1"));
            }


            if (Request.QueryString["TipoSolicitud"] != null)
            {
                //Si es inclusion o afiliacion o Reinscripcion
                if (Request.QueryString["TipoSolicitud"].ToString() == "2" || 
                        Request.QueryString["TipoSolicitud"].ToString() == "3" ||
                        Request.QueryString["TipoSolicitud"].ToString() == "7")
                {                    
                    if (Request.QueryString["TipoSolicitud"].ToString() == "2")
                    {
                        lblTitle.Text = "AFILIACIÓN";
                        Session["NombreSolicitud"] = "Afiliacion";
                        Session["TipoSolicitud"] = "2";
                    }
                    else if (Request.QueryString["TipoSolicitud"].ToString() == "3")
                    {
                        tDocEmpleador.Visible = NDocEmpleador.Visible = NDocEmpleadorConf.Visible = tDocEmpleadorConf.Visible = false;
                        lblTitle.Text = "INCLUSIÓN";
                        Session["NombreSolicitud"] = "Inclusion";
                        Session["TipoSolicitud"] = "3";
                    }
                    else if (Request.QueryString["TipoSolicitud"].ToString() == "7")
                    {
                        tDocEmpleador.Visible = NDocEmpleador.Visible = NDocEmpleadorConf.Visible = tDocEmpleadorConf.Visible = false;
                        lblTitle.Text = "RE-INSCRIPCIÓN";
                        Session["NombreSolicitud"] = "ReInscripción";
                        Session["TipoSolicitud"] = "7";
                    }
                    //else
                    //{
                    //    MessageAlert1.MensajeAlert("Error al ingresar al modulo, intentelo nuevamente.");
                    //    btnRegistrar.Enabled = false;
                    //}

                    if (cUsuario.Regimen == "1") //Subsidiado
                    {
                        tDocEmpleador.Visible = NDocEmpleador.Visible = NDocEmpleadorConf.Visible = tDocEmpleadorConf.Visible = false;

                        if (Request.QueryString["TipoSolicitud"].ToString() == "2" || 
                                Request.QueryString["TipoSolicitud"].ToString() == "7") //Afiliación - Reinscripçion
                        {
                            if (cLogica.ConsultaPoblacionEspecial())
                            {
                                drpPoblacionEsp.DataSource = cLogica.DtDatos;
                                drpPoblacionEsp.DataTextField = "Descripcion";
                                drpPoblacionEsp.DataValueField = "IdPoblacionE";
                                drpPoblacionEsp.DataBind();
                                drpPoblacionEsp.Items.Add(lst);
                                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
                            }
                        }
                        else
                        {
                            tTipoAfiliacin.Visible = tPoblacionEspecial.Visible = false;
                        }

                    }
                    else if (cUsuario.Regimen == "2") //Contributivo
                    {
                        tTipoAfiliacin.Visible = tPoblacionEspecial.Visible = false;
                    }
                }
                else
                {
                    Response.Redirect("try.aspx", true);
                    //MessageAlert1.MensajeAlert("Error al ingresar al modulo, intentelo nuevamente.");
                    //btnRegistrar.Enabled = false;
                }
            }
            else
                Response.Redirect("try.aspx",true);
        }
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    /// <param name="Opc">Parámetro del evento/método.</param>

    /// <param name="CiudadId">Parámetro del evento/método.</param>

    /// <param name="IdRegimen">Parámetro del evento/método.</param>

    private void ConsultaIPS(Int16 Opc, string CiudadId, Int16 IdRegimen)
    {
        if (cLogica.ConsultaIps(Opc, CiudadId, IdRegimen))
        {
            drpIps.DataSource = cLogica.DtDatos;
            drpIps.DataTextField = "Nombre";
            drpIps.DataValueField = "IdIps";
            drpIps.DataBind();
            drpIps.Items.Add(lst);
            drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue("-1"));
            drpIps.Focus();
        }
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

    /// <param name="RutaArchivo">Parámetro del evento/método.</param>

    private int CantidadPaginas(string RutaArchivo)
    {
        int count = 0;
        try
        {
            FileUpload1.PostedFile.SaveAs(RutaArchivo);
            if (File.Exists(RutaArchivo))
            {
                PdfSharp.Pdf.PdfDocument Inputpdf = PdfReader.Open(@RutaArchivo, PdfDocumentOpenMode.Import);
                //Inputpdf.Version = 14;
                Inputpdf = PdfReader.Open(@RutaArchivo, PdfDocumentOpenMode.Import);
                count = Inputpdf.PageCount;
                Inputpdf.Dispose();
            }            
        }
        catch
        {
            count = -1;
        }
        File.Delete(RutaArchivo);
        return count;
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
        int CantidadPag = 0;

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

                if (!ValidaCampos.CantidadBeneficiarios(txtCantBeneficiarios.Text.Trim(), Session["TipoSolicitud"].ToString()))
                {
                    MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                    return;
                }

                if (NDocEmpleador.Visible)
                {
                    if (!ValidaCampos.DocumentoEmpleador(txtDocEmpleador.Text.Trim()))
                    {
                        MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                        return;
                    }
                }
               

                if (!ValidaCampos.DocumentoBeneficiario(Convert.ToInt32(drpTipoDocumento.SelectedValue), txtNoDocumento.Text.Trim()))
                {
                    MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                    return;
                }

                if (cUsuario.Regimen == "1") //Solo si es Subsidiado
                {
                    if (drpTipoAfiliacion.SelectedValue == "2") //Si es Afiliación Constributiva solidaria, tipo encuesta sisben debe ser obligatorio
                    {
                        if (drpEncuestaSISBEN.SelectedValue == "-1")
                        {
                            MessageAlert1.MensajeAlert("Campo tipo encuesta Sisben está vacio.");
                            return;
                        }
                    }
                    else if (drpTipoAfiliacion.SelectedValue == "1") //Afiliación subsidiada
                    {
                        if (drpPoblacionEsp.SelectedValue =="-1" && drpEncuestaSISBEN.SelectedValue == "-1")
                        {
                            MessageAlert1.MensajeAlert("Debe seleccionar uno de los 2 campos, Población especial o Encuesta Sisben.");
                            return;
                        }
                    }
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

                CantidadPag = CantidadPaginas(pathFile);
                if (CantidadPag != -1)
                {
                    if (cLogica.CrearPreAfiliacionInclusion(cUsuario.IdAsesor, cUsuario.Regimen, Session["TipoSolicitud"].ToString(), drpTipoDocumento.SelectedValue, txtNoDocumento.Text.Trim(),
                        drpDepartamento.SelectedValue, drpMunicipio.SelectedValue, drpIps.SelectedValue, txtCantBeneficiarios.Text.Trim(),
                        drpTpoDocEmpleador.SelectedValue, txtDocEmpleador.Text.Trim(), RutaBD, drpTipoAfiliacion.SelectedValue, drpPoblacionEsp.SelectedValue,
                        drpEncuestaSISBEN.SelectedValue, drpExcepcionTraslado.SelectedValue, 
                        drpCausalExcepcion.SelectedValue,CantidadPag))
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
                    MessageAlert1.MensajeAlert("El archivo que intenta subir, tiene un formato pdf incorrecto.");
                }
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
        drpTipoDocumentoConf.SelectedIndex = drpTipoDocumentoConf.Items.IndexOf(drpTipoDocumentoConf.Items.FindByValue("-1"));
        txtNoDocumento.Text = txtCantBeneficiarios.Text = txtDocEmpleador.Text = txtNoDocumentoConf.Text = txtDocumentoEmpConf.Text = string.Empty;
        drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue("-1"));
        drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
        drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue("-1"));
        drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue("-1"));
        drpTipoDocEmpleadorConf.SelectedIndex = drpTipoDocEmpleadorConf.Items.IndexOf(drpTipoDocEmpleadorConf.Items.FindByValue("-1"));

        drpTipoAfiliacion.SelectedIndex = drpTipoAfiliacion.Items.IndexOf(drpTipoAfiliacion.Items.FindByValue("-1"));
        drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));

        drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
        drpExcepcionTraslado.SelectedIndex = drpExcepcionTraslado.Items.IndexOf(drpExcepcionTraslado.Items.FindByValue("-1"));
        drpCausalExcepcion.SelectedIndex = drpCausalExcepcion.Items.IndexOf(drpCausalExcepcion.Items.FindByValue("-1"));
    }

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpMunicipio_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpMunicipio.SelectedValue != "-1")
        {
            ConsultaIPS(2, drpMunicipio.SelectedValue,Convert.ToInt16(cUsuario.Regimen));
        }
    }

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpPoblacionEsp_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPoblacionEsp.SelectedValue != "-1")
        {
            drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
        }
    }

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpEncuestaSISBEN_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpEncuestaSISBEN.SelectedValue != "-1")
        {
            drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
        }
    }

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpTipoAfiliacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTipoAfiliacion.SelectedValue != "-1")
        {
            tPoblacionEspecial.Visible = true;

            if (drpTipoAfiliacion.SelectedValue == "2") //Afiliación Constributiva solidaria
            {
                drpPoblacionEsp.Enabled = false;
            }
            else
            {
                drpPoblacionEsp.Enabled = true;
            }

            if (cLogica.ConsultaSisbenXTipoAfiliacion(drpTipoAfiliacion.SelectedValue))
            {
                drpEncuestaSISBEN.DataSource = cLogica.DtDatos;
                drpEncuestaSISBEN.DataTextField = "Codigo";
                drpEncuestaSISBEN.DataValueField = "IdSisbenAfil";
                drpEncuestaSISBEN.DataBind();
                drpEncuestaSISBEN.Items.Add(lstEncuesta);
                drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
            }
        }
        
    }

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpExcepcionTraslado_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpExcepcionTraslado.SelectedValue != "-1")
        {
            if (drpExcepcionTraslado.SelectedValue == "1")
            {
                drpCausalExcepcion.Enabled = true;
            }
            else
            {
                drpCausalExcepcion.SelectedIndex = drpCausalExcepcion.Items.IndexOf(drpCausalExcepcion.Items.FindByValue("-1"));
                drpCausalExcepcion.Enabled = false;
            }
        }
    }
}