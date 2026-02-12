/*
 * Archivo: reingreso.aspx.cs
 * === NOTA DE AUDITORÍA ===
 * Este archivo fue documentado (comentarios) para facilitar su lectura y revisión.
 * No se modificó la lógica funcional; únicamente se agregaron descripciones y anotaciones.
 * Fecha de documentación: 2026-02-11
 */

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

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
        //this.Page.Form.Enctype = "multipart/form-data";
        if (!IsPostBack)
        {
            
            //DatosDireccion();
            Session["TipoSolicitud"] = null;
            Session["NombreSolicitud"] = null;

            if (cUsuario.Regimen == "1" || cUsuario.Regimen == "2")
            //if (cUsuario.Regimen == "1")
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
                if (Request.QueryString["TipoSolicitud"].ToString() == "5")
                {
                    Session["TipoSolicitud"] = "5";// Request.QueryString["TipoSolicitud"].ToString();
                    Session["NombreSolicitud"] = "Reingreso";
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
        }
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    private void DatosDireccion()
    {
        //if (cLogica.ConsultaNomenclaturaDireccion())
        //{
        //    ddtUbicaciones.DataSource = cLogica.Ds.Tables[4];
        //    ddtUbicaciones.DataTextField = "Descripcion";
        //    ddtUbicaciones.DataValueField = "Nomenclatura";
        //    ddtUbicaciones.DataBind();
        //    ddtUbicaciones.Items.Add("");
        //    ddtUbicaciones.Items.FindByText("").Selected = true;

           
        //    ddtCardinal2.DataSource = cLogica.Ds.Tables[3];
        //    ddtCardinal2.DataTextField = "Descripcion";
        //    ddtCardinal2.DataValueField = "Nomenclatura";
        //    ddtCardinal2.DataBind();
        //    ddtCardinal2.Items.Add("");
        //    ddtCardinal2.Items.FindByText("").Selected = true;

           
        //    ddtCardinal.DataSource = cLogica.Ds.Tables[2];
        //    ddtCardinal.DataTextField = "Descripcion";
        //    ddtCardinal.DataValueField = "Nomenclatura";
        //    ddtCardinal.DataBind();
        //    ddtCardinal.Items.Add("");
        //    ddtCardinal.Items.FindByText("").Selected = true;

        //    ddlUbicaciones1.DataSource = cLogica.Ds.Tables[0];
        //    ddlUbicaciones1.DataTextField = "Descripcion";
        //    ddlUbicaciones1.DataValueField = "Nomenclatura";
        //    ddlUbicaciones1.DataBind();
        //    ddlUbicaciones1.Items.Add("");
        //    ddlUbicaciones1.Items.FindByText("").Selected = true;
           
        //    ddlUbicaciones2.DataSource = cLogica.Ds.Tables[0];
        //    ddlUbicaciones2.DataTextField = "Descripcion";
        //    ddlUbicaciones2.DataValueField = "Nomenclatura";
        //    ddlUbicaciones2.DataBind();
        //    ddlUbicaciones2.Items.Add("");
        //    ddlUbicaciones2.Items.FindByText("").Selected = true;
            
        //}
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
        if (cLogica.ConsultaCiudadDepartamentos(depto,Convert.ToInt16(cUsuario.Regimen)))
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


    private void SubirFileUpload()
    {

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
        string RutaBDArchivoProceso = string.Empty;
        string RutaBDEspecifico = string.Empty;
        string RutaBDGeneral = string.Empty; //Union 2 archivos
        string pathFile = string.Empty;
        string RutaFile = ConfigurationManager.AppSettings["RutaFile"].ToString();
        string sNameFile;
        string sDia, sMes, sAno;
        string pathFileEspecifico = string.Empty;
        string pathFileGral = string.Empty;

        int _size = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LenFilePlano"]);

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

        if (!ValidaCampos.DocumentoEmpleador(txtDocEmpleador.Text.Trim()))
        {
            MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
            return;
        }

        if (!ValidaCampos.DocumentoBeneficiario(Convert.ToInt32(drpTipoDocumento.SelectedValue), txtNoDocumento.Text.Trim()))
        {
            MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
            return;
        }

        if (!ValidaCampos.FechaIngreso(txtFIngreso.Text.Trim(), 2))
        {
            MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
            return;
        }

        if (!FileUpload1.HasFile)
        {
            MessageAlert1.MensajeAlert("Seleccione el archivo Proceso a cargar de Reingreso.");
            return;
        }
        double valor = ValidaCampos.CalcularByteMegas(_size);
        if ((FileUpload1.PostedFile.ContentLength > _size))
        {
            MessageAlert1.MensajeAlert("El tamaño del archivo supera los " + valor + "MB, por favor verifique.");
            return;
        }

        if (FileUpload1.HasFile)
        {
            if (Path.GetExtension(FileUpload1.FileName).ToLower() != ".pdf")
            {
                MessageAlert1.MensajeAlert("La extensión del archivo proceso no es correcto.");
                return;
            }
        }

        if (rTipoReingreso.Visible)
        {
            if (!FileUpload2.HasFile)
            {
                MessageAlert1.MensajeAlert("Seleccione el tipo archivo: " + drpTipoReingreso.SelectedItem.Text);
                return;
            }
            if ((FileUpload2.PostedFile.ContentLength > _size))
            {
                MessageAlert1.MensajeAlert("El tamaño del archivo: " + drpTipoReingreso.SelectedItem.Text + " supera el tamaño permitido de 2MB, por favor verifique.");
                return;
            }

            if (FileUpload2.HasFile)
            {
                if (Path.GetExtension(FileUpload2.FileName).ToLower() != ".pdf")
                {
                    MessageAlert1.MensajeAlert("La extensión del archivo:" + drpTipoReingreso.SelectedItem.Text + " no es correcto.");
                    return;
                }
            }

            if (txtNoBeneficiarios.Text.Trim() ==string.Empty || txtNoBeneficiarios.Text.Trim() == "0")
            {
                MessageAlert1.MensajeAlert("Digite el No. de beneficiarios.");
                return;
            }
        }

        sDia = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
        sMes = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
        sAno = DateTime.Now.Year.ToString();
        string FechaHoy = sDia + sMes + sAno;

        sNameFile = txtNoDocumento.Text.Trim() + "_ArchivoReingreso_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 4) + Path.GetExtension(FileUpload1.FileName).ToLower();

        //Si no existen las carpetas se crean
        if (!Directory.Exists(RutaFile + "\\" + FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\"))
        {
            DirectoryInfo d = Directory.CreateDirectory(RutaFile + "\\" + FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\");
        }

        pathFile = RutaFile + FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\" + sNameFile;
        RutaBDArchivoProceso = FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\" + sNameFile;
        FileUpload1.PostedFile.SaveAs(pathFile);

        //Validar que el primer archivo se guardo
        if (!File.Exists(pathFile))
        {
            MessageAlert1.MensajeAlert("El archivo proceso no se guardo, verifique por favor.");
            return;
        }

        //Validar si hay que realizar union de archivos
        if (rTipoReingreso.Visible && drpTipoReingreso.SelectedValue != "0")
        {
            if (drpTipoReingreso.SelectedValue == "1")
                sNameFile = txtNoDocumento.Text.Trim() + "_Exclusion_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 4) + Path.GetExtension(FileUpload2.FileName).ToLower();
            else
                sNameFile = txtNoDocumento.Text.Trim() + "_Inclusion_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 4) + Path.GetExtension(FileUpload2.FileName).ToLower();

            pathFileEspecifico = RutaFile + FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\" + sNameFile;
            RutaBDEspecifico = FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\" + sNameFile;
            FileUpload2.PostedFile.SaveAs(pathFileEspecifico);

            //Validar que el primer archivo se guardo
            if (!File.Exists(pathFileEspecifico))
            {
                MessageAlert1.MensajeAlert("El archivo de: " + drpTipoReingreso.SelectedItem.Text + " no se guardo, verifique por favor.");
                return;
            }

            sNameFile = txtNoDocumento.Text.Trim() + "_DocumentoGeneral_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 4) + Path.GetExtension(FileUpload2.FileName).ToLower();
            pathFileGral = RutaFile + FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\" + sNameFile;
            RutaBDArchivoProceso = FechaHoy + "\\" + Session["NombreSolicitud"].ToString() + "\\" + sNameFile;
            UnirPDFReingreso(pathFile, pathFileEspecifico, pathFileGral);

            if (!File.Exists(pathFileGral))
            {
                MessageAlert1.MensajeAlert("Se genero error al unir los documentos que adjunto, por favor verifique el formato del archivo PDF.");
                return;
            }
        }
        else
        {
            RutaBDEspecifico = string.Empty;
        }

        if (txtNoBeneficiarios.Text.Trim() == string.Empty)
            txtNoBeneficiarios.Text = "0";

        if (cLogica.CrearPreReingreso(cUsuario.IdAsesor, cUsuario.Regimen, Session["TipoSolicitud"].ToString(), drpTipoDocumento.SelectedValue,
                txtNoDocumento.Text.Trim(), txtIBC.Text.Trim().Replace(".", ""), txtFIngreso.Text.Trim(), drpTipoCotizante.SelectedValue, drpTpoDocEmpleador.SelectedValue,
                txtDocEmpleador.Text.Trim(), IdOcupacion.Text, txtLuis.Text.Trim(), txtTelefono.Text.Trim(), txtCelular.Text.Trim(),
                drpDepartamento.SelectedValue, drpMunicipio.SelectedValue,
                txtCorreo.Text.Trim(), RutaBDArchivoProceso, drpIps.SelectedValue,
                txtNoBeneficiarios.Text.Trim(), RutaBDEspecifico, drpTipoReingreso.SelectedValue))
        {
            //FileUpload1.PostedFile.SaveAs(pathFile);
            Message1.MensajeInformativo("Los datos se registraron satisfactoriamente.");
            FiltroXTipoSolicitud1.ConsultarAnexos(cUsuario.IdAsesor, Session["TipoSolicitud"].ToString(), string.Empty);
        }
        else
        {
            MessageAlert1.MensajeAlert(cLogica.Mensaje);
        }
        LimpiarVentana();
    }


    /// <summary>


    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.


    /// </summary>


    private void LimpiarVentana()
    {       
        drpTipoDocumento.SelectedIndex = drpTipoDocumento.Items.IndexOf(drpTipoDocumento.Items.FindByValue("-1"));
        txtNoDocumento.Text = txtCelular.Text = txtDocEmpleador.Text = txtTelefono.Text = txtLuis.Text = string.Empty;
        txtIBC.Text = txtFIngreso.Text = txtCorreo.Text = txtNoBeneficiarios.Text = string.Empty;
        drpTipoReingreso.SelectedIndex = drpTipoReingreso.Items.IndexOf(drpTipoReingreso.Items.FindByValue("0"));
        drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue("-1"));
        drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
        drpTipoCotizante.SelectedIndex = drpTipoCotizante.Items.IndexOf(drpTipoCotizante.Items.FindByValue("-1"));
        drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue("-1"));
        drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue("-1"));
        IdOcupacion.Text = txtOcupacion.Text = string.Empty;
        drpTipoReingreso_SelectedIndexChanged(null, null);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static String BuscarOcupacion(String textoBuscar)
    {

        using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["CnBD"].ConnectionString))
        {
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("Dbo.pajsOcupacion", cn);
                cmd.Parameters.Add("@txt", SqlDbType.NVarChar).Value = textoBuscar;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();

                List<csStructJS.Result> result = new List<csStructJS.Result>();
                while (dr.Read())
                {
                    result.Add(new csStructJS.Result()
                    {
                        id = dr["IdOcupacion"].ToString(),
                        value = dr["Ocupacion"].ToString(),
                        //dnombre = dr["D_NOMBRE"].ToString()
                    });
                }
                dr.Close();

                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally { cn.Close(); cn.Dispose(); }
        }
    }    

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpTipoCotizante_SelectedIndexChanged(object sender, EventArgs e)
    {
        MessageAlert1.Ocultar();
        if (drpTipoCotizante.SelectedValue != "-1")
        {
            if (drpTipoCotizante.SelectedValue != "2")
            {
                int SMLV = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SMLV"].ToString());
                if (Convert.ToInt32(txtIBC.Text.Trim().Replace(".", "")) < SMLV)
                {
                    MessageAlert1.MensajeAlert("De acuerdo al tipo de Cotizante seleccionado, el IBC digitado es incorrecto.");
                    txtIBC.Focus();
                }

            }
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

        }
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
            ConsultaIPS(2, drpMunicipio.SelectedValue, Convert.ToInt16(cUsuario.Regimen));
        }
    }

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpTipoReingreso_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTipoReingreso.SelectedValue != "0")
        {
            rBeneficiarios.Visible = rTipoReingreso.Visible = true;
            if (drpTipoReingreso.SelectedValue == "1")
                lblTipoReingreso.Text = "Reingreso con Exclusión";
            else
                lblTipoReingreso.Text = "Reingreso con Inclusión";
        }
        else
        {
            rBeneficiarios.Visible = rTipoReingreso.Visible = false;
        }
    }

    /// <summary>

    /// Método de soporte para la página. Contiene lógica de negocio y/o orquestación de servicios.

    /// </summary>

    /// <param name="sRutaGeneral">Parámetro del evento/método.</param>

    /// <param name="sRutaExclInclu">Parámetro del evento/método.</param>

    /// <param name="sRutaSalida">Parámetro del evento/método.</param>

    private void UnirPDFReingreso(string sRutaGeneral, string sRutaExclInclu, string sRutaSalida)
    {
        PdfDocument inputDocument1 = PdfReader.Open(sRutaGeneral, PdfDocumentOpenMode.Import);
        PdfDocument inputDocument2 = PdfReader.Open(sRutaExclInclu, PdfDocumentOpenMode.Import);

        // Create the output document
        PdfDocument outputDocument = new PdfDocument();

        // Show consecutive pages facing. Requires Acrobat 5 or higher.
        outputDocument.PageLayout = PdfPageLayout.SinglePage;

        XFont font = new XFont("Verdana", 8, XFontStyle.Bold);
        XStringFormat format = new XStringFormat();
        format.Alignment = XStringAlignment.Center;
        format.LineAlignment = XLineAlignment.Far;
        XGraphics gfx;
        XRect box;

        int count = inputDocument1.PageCount;
        for (int idx = 0; idx < count; idx++)
        {
            // Get page from 1st document
            PdfPage page1 = inputDocument1.PageCount > idx ?
            inputDocument1.Pages[idx] : new PdfPage();

            //// Get page from 2nd document
            //PdfPage page2 = inputDocument2.PageCount > idx ?
            //inputDocument2.Pages[idx] : new PdfPage();

            // Add both pages to the output document
            page1 = outputDocument.AddPage(page1);
            //page2 = outputDocument.AddPage(page2);

            // Write document file name and page number on each page
            gfx = XGraphics.FromPdfPage(page1);
            box = page1.MediaBox.ToXRect();
            box.Inflate(0, -10);
            gfx.DrawString(String.Format("{0} : {1}", "Archivo Proceso", idx + 1),
            font, XBrushes.Gray, box, format);


            //gfx = XGraphics.FromPdfPage(page2);
            //box = page2.MediaBox.ToXRect();
            //box.Inflate(0, -10);
            //gfx.DrawString(String.Format("{0} • {1}", drpTipoReingreso.SelectedValue, idx + 1),
            //font, XBrushes.Red, box, format);
        }

        int count2 = inputDocument2.PageCount;
        for (int idx = 0; idx < count2; idx++)
        {            
            // Get page from 2nd document
            PdfPage page2 = inputDocument2.PageCount > idx ?
            inputDocument2.Pages[idx] : new PdfPage();

            page2 = outputDocument.AddPage(page2);
           
            gfx = XGraphics.FromPdfPage(page2);
            box = page2.MediaBox.ToXRect();
            box.Inflate(0, -10);
            gfx.DrawString(String.Format("{0} : {1}", drpTipoReingreso.SelectedItem.Text, idx + 1),
            font, XBrushes.Gray, box, format);
        }

        // Save the document...
        //const string filename = "CompareDocument1_tempfile.pdf";
        outputDocument.Save(sRutaSalida);
    }

    //protected void Button1_Click(object sender, EventArgs e)
    //{
    //    string RutaFile = ConfigurationManager.AppSettings["RutaFile"].ToString();

    //    string sNameFile = txtNoDocumento.Text.Trim() + "_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 4);
    //    string pathFile = RutaFile + "\\" + "\\" + sNameFile + ".pdf";

        
    //    UnirPDFReingreso("C:\\Users\\lrestrepo\\Downloads\\comprovativo_caixa.pdf", "C:\\Users\\lrestrepo\\Downloads\\Avvo.pdf", pathFile);
    //}
}