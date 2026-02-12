/*
 * Archivo: createcompany.aspx.cs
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

/// <summary>

/// Página/Control WebForms: <b>master_Default</b>. Contiene la lógica de eventos y orquestación de procesos de la interfaz.

/// </summary>

public partial class master_Default : System.Web.UI.Page
{
    csLogic cLogica = new csLogic();
    protected ListItem lst = new ListItem("Seleccionar", "-1");
    csUsuario cUsuario = new csUsuario();
    csValidation csValida = new csValidation();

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

            if (cUsuario.Regimen == "1")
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
                drpTipoDocumento.DataSource = cLogica.Ds.Tables[1];
                drpTipoDocumento.DataTextField = "Descripcion";
                drpTipoDocumento.DataValueField = "IdTipo";
                drpTipoDocumento.DataBind();
                drpTipoDocumento.Items.Add(lst);
                drpTipoDocumento.SelectedIndex = drpTipoDocumento.Items.IndexOf(drpTipoDocumento.Items.FindByValue("-1"));

                drpTipoDocumentoConf.DataSource = cLogica.Ds.Tables[1];
                drpTipoDocumentoConf.DataTextField = "Descripcion";
                drpTipoDocumentoConf.DataValueField = "IdTipo";
                drpTipoDocumentoConf.DataBind();
                drpTipoDocumentoConf.Items.Add(lst);
                drpTipoDocumentoConf.SelectedIndex = drpTipoDocumentoConf.Items.IndexOf(drpTipoDocumentoConf.Items.FindByValue("-1"));
            }

            if (cLogica.ConsultaARL())
            {
                drpArl.DataSource = cLogica.DtDatos;
                drpArl.DataTextField = "Nombre";
                drpArl.DataValueField = "IdArl";
                drpArl.DataBind();
                drpArl.Items.Add(lst);
                drpArl.SelectedIndex = drpArl.Items.IndexOf(drpArl.Items.FindByValue("-1"));
            }

            if (Request.QueryString["TipoSolicitud"] != null)
            {
                if (Request.QueryString["TipoSolicitud"].ToString() == "6")
                {
                    Session["TipoSolicitud"] = "6";// Request.QueryString["TipoSolicitud"].ToString();
                    Session["NombreSolicitud"] = "RUAS";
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

        //string s = csValida.CalcularDigitoVerificacion("800130907");
        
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

                if (!ValidaCampos.DocumentoEmpleador(txtNoDocumento.Text.Trim()))
                {
                    MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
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
                string DV = txtDigitoV.Text.Trim() == string.Empty ? "-1" : txtDigitoV.Text.Trim();

                if (cLogica.CrearPreCrearEmpresa(cUsuario.IdAsesor, cUsuario.Regimen, Session["TipoSolicitud"].ToString(), drpTipoDocumento.SelectedValue, txtNoDocumento.Text.Trim(),
                        DV, txtRazonSocial.Text.Trim(), drpDepartamento.SelectedValue, drpMunicipio.SelectedValue, txtLuis.Text.Trim(),
                        txtTelefono.Text.Trim(), txtCelular.Text.Trim(), IdActividad.Text.Trim(), drpArl.SelectedValue, txtCorreo.Text.Trim(),
                        drpTipoPersona.SelectedValue, drpTipoEmpleador.SelectedValue, drpClaseAportante.SelectedValue, RutaBD))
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
        txtNoDocumento.Text = txtDigitoV.Text = txtRazonSocial.Text = txtLuis.Text = txtTelefono.Text = txtCelular.Text = txtCorreo.Text = string.Empty;
        drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue("-1"));
        drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
        //drpActEconomica.SelectedIndex = drpActEconomica.Items.IndexOf(drpActEconomica.Items.FindByValue("-1"));
        drpTipoPersona.SelectedIndex = drpTipoPersona.Items.IndexOf(drpTipoPersona.Items.FindByValue("-1"));
        drpTipoEmpleador.SelectedIndex = drpTipoEmpleador.Items.IndexOf(drpTipoEmpleador.Items.FindByValue("-1"));
        drpClaseAportante.SelectedIndex = drpClaseAportante.Items.IndexOf(drpClaseAportante.Items.FindByValue("-1"));
        IdActividad.Text = txtActividad.Text = string.Empty;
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

    /// Manejador de cambio de texto. Valida y actualiza datos según la entrada del usuario.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void txtNoDocumento_TextChanged(object sender, EventArgs e)
    {
        if (drpTipoDocumento.SelectedValue == "4")
            txtDigitoV.Text = csValida.CalcularDigitoVerificacion(txtNoDocumento.Text.Trim());
        else
            txtDigitoV.Text = string.Empty;
        txtRazonSocial.Focus();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static String BuscarActividad(String textoBuscar)
    {

        using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["CnBD"].ConnectionString))
        {
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("Dbo.pajsActividadEconomica", cn);
                cmd.Parameters.Add("@txt", SqlDbType.NVarChar).Value = textoBuscar;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();

                List<csStructJS.Result> result = new List<csStructJS.Result>();
                while (dr.Read())
                {
                    result.Add(new csStructJS.Result()
                    {
                        id = dr["IdActividad"].ToString(),
                        value = dr["Actividad"].ToString(),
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
}