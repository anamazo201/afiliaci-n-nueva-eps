/*
 * Archivo: sat.aspx.cs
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
            Session["TipoDocSAT"] = null;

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
                Session["TipoDocSAT"] = cLogica.Ds.Tables[0];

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
                if (Request.QueryString["TipoSolicitud"].ToString() == "1")
                {
                    Session["TipoSolicitud"] = "1";// Request.QueryString["TipoSolicitud"].ToString();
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

            if (cUsuario.Regimen == "1") //Subsidiado
            {
                //drpTipoCotizante.Visible = drpTpoDocEmpleador.Visible = txtDocEmpleador.Visible = txtOcupacion.Visible = false;
                rwTEmpleador.Visible = rwDocEmpleador.Visible = rwCotizante.Visible = rwOcupacion.Visible = tDocEmpleadorConf.Visible = NDocEmpleadorConf.Visible = false;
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
    
    /// Manejador del evento Click. Ejecuta la acción solicitada por el usuario.
    
    /// </summary>
    
    /// <param name="sender">Parámetro del evento/método.</param>
    
    /// <param name="e">Parámetro del evento/método.</param>
    
    protected void btnRegistrar_Click(object sender, EventArgs e)
    {
        Message1.Ocultar();
        MessageAlert1.Ocultar();
        csValidation ValidaCampos = new csValidation();
        string sNoRadicadoSAT = string.Empty;
        
        if (FileUpload1.HasFile)
        {
            string fileExt = Path.GetExtension(FileUpload1.FileName);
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

                if (rwDocEmpleador.Visible)
                {
                    if (!ValidaCampos.DocumentoEmpleador(txtDocEmpleador.Text.Trim()))
                    {
                        MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                        return;
                    }
                }
                //Se hace esta validacion tambien al guardar, porque pueden cambiar el tipo de cotizante digitar
                // el documento y luego al cambiar para independiente el dato puede quedar errado
                if (drpTipoCotizante.SelectedValue == "1") //Independiente
                {                   
                    txtDocEmpleador.Text = txtNoDocumento.Text;
                    drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue(drpTipoDocumento.SelectedValue));

                }

                //Validar que para dependiente el documento del cotizante no sea igual al empleador
                if (drpTipoCotizante.SelectedValue == "3") //Dependiente
                {
                    
                    if (txtDocEmpleador.Text.Trim() == txtNoDocumento.Text.Trim())
                    {
                        MessageAlert1.MensajeAlert("El no. de documento del cotizante no puede ser igual el documento del empleador.");
                        return;
                    }
                }               

                if (!ValidaCampos.DocumentoBeneficiario(Convert.ToInt32(drpTipoDocumento.SelectedValue), txtNoDocumento.Text.Trim()))
                {
                    MessageAlert1.MensajeAlert(ValidaCampos.Mensaje);
                    return;
                }

                if (drpTransaccionSAT.SelectedValue=="-1")
                {
                    MessageAlert1.MensajeAlert("Seleccione la Transacción SAT");
                    return;
                }

                if (txtFTransaccionSAT.Text.Trim() == string.Empty)
                {
                    MessageAlert1.MensajeAlert("Digite la fecha de la Transacción SAT");
                    return;
                }
                else
                {
                    if (!csValida.ValidaFechaFutura(txtFTransaccionSAT.Text.Trim(), 1))
                    {
                        MessageAlert1.MensajeAlert("La fecha de la transacción SAT no puede ser mayor a la fecha de hoy.");
                        return;
                    }
                }

                if (txtNoConsecutivo.Text.Trim() == string.Empty)
                {
                    MessageAlert1.MensajeAlert("Digite el no. consecutivo de la Transacción SAT");
                    return;
                }

                if (Session["TipoDocSAT"] == null)
                {
                    MessageAlert1.MensajeAlert("El tipo de documento para la transacción SAT no esta vigente, cargue nuevamente la página.");
                    return;
                }

                DataRow[] r1 = ((DataTable)Session["TipoDocSAT"]).Select("IdTipo = '" + drpTipoDocumento.SelectedValue + "'");

                if (r1.Length > 0)
                    sNoRadicadoSAT = drpTransaccionSAT.SelectedValue + r1[0]["Codigo"].ToString().ToUpper() + txtNoDocumento.Text.Trim() + txtFTransaccionSAT.Text.Trim() + txtNoConsecutivo.Text.Trim();

                if (sNoRadicadoSAT == string.Empty)
                {
                    MessageAlert1.MensajeAlert("El no. de transacción está vacio, verifique nuevamente.");
                    return;
                }

                if (rwOcupacion.Visible == true)
                {
                    if (txtOcupacion.Text.Trim() == string.Empty)
                    {
                        MessageAlert1.MensajeAlert("El campo ocupación está vacia, verifique nuevamente.");
                        return;
                    }
                }

                if (rwCotizante.Visible == true)
                {
                    if (drpTipoCotizante.SelectedValue == "-1")
                    {
                        MessageAlert1.MensajeAlert("El campo tipo cotizante está vacio, verifique nuevamente.");
                        return;
                    }
                }

                //if (ValidaSAT(1, txtNoRadicadoSAT.Text.Trim()))//Validar # de SAT
                //{
                //    if (ValidaSAT(2, txtNoRadicadoSAT.Text.Trim()))
                //    {
                //        if (ValidaSAT(3, txtNoRadicadoSAT.Text.Trim()))
                //        {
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

                //string TipoCotizante = !drpTipoCotizante.Visible ? "-1" : drpTipoCotizante.SelectedValue;
                //string TipoEmpleador = !drpTpoDocEmpleador.Visible ? "-1" : drpTpoDocEmpleador.SelectedValue;
                //string DocEmpleador = !txtDocEmpleador.Visible ? "-1" : txtDocEmpleador.Text.Trim();

                string TipoCotizante = drpTipoCotizante.SelectedValue;
                string TipoEmpleador = drpTpoDocEmpleador.SelectedValue;

                
                string Ocupacion = !rwOcupacion.Visible ? "-1" : IdOcupacion.Text;

                if (cLogica.CrearPreSAT(cUsuario.IdAsesor, cUsuario.Regimen, Session["TipoSolicitud"].ToString(), sNoRadicadoSAT,// txtNoRadicadoSAT.Text.Trim(),
                        drpTipoDocumento.SelectedValue, txtNoDocumento.Text.Trim(), TipoEmpleador, txtDocEmpleador.Text.Trim(),
                        TipoCotizante, txtCantBeneficiarios.Text.Trim(), drpDepartamento.SelectedValue, drpMunicipio.SelectedValue,
                        drpIps.SelectedValue, Ocupacion, RutaBD))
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
                //        }                        
                //    }
                //}
                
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
        txtNoDocumento.Text = txtCantBeneficiarios.Text = txtDocEmpleador.Text = string.Empty;
        drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue("-1"));
        drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
        drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue("-1"));
        //drpOcupacion.SelectedIndex = drpOcupacion.Items.IndexOf(drpOcupacion.Items.FindByValue("-1"));
        drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue("-1"));
        drpTipoCotizante.SelectedIndex = drpTipoCotizante.Items.IndexOf(drpTipoCotizante.Items.FindByValue("-1"));
        IdOcupacion.Text = txtOcupacion.Text = string.Empty;
        if (cUsuario.Regimen == "1") //Subsidiado
        {
            drpTipoCotizante.Enabled = drpTpoDocEmpleador.Enabled = txtDocEmpleador.Enabled = txtOcupacion.Enabled = false;
        }
        drpTransaccionSAT.Focus();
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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static String BuscarOcupacionCaptura(String textoBuscar)
    {

        using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["CnBD"].ConnectionString))
        {
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("Dbo.pajsOcupacionCaptura", cn);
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

    //private bool ValidaSAT(Int16 Opc, string numSAT)
    //{
    //    MessageAlert1.Ocultar();

    //    if (Opc == 1)
    //    {
    //        //if (txtNoRadicadoSAT.Text.Trim().Length > 20)
    //        //{
    //        string sCadena = numSAT;
    //        int numero;
    //        bool bValida;
    //        bValida = int.TryParse(sCadena.Substring(0, 2), out numero);
    //        if (!bValida)
    //        {
    //            MessageAlert1.MensajeAlert("Los dos primero digitos del No. de SAT deben ser númericos.");
    //            txtNoRadicadoSAT.Focus();
    //            return false;
    //        }
    //        else
    //        {
    //            if (sCadena.Substring(0, 2).ToString() != "63" && sCadena.Substring(0, 2).ToString() != "69" && 
    //                    sCadena.Substring(0, 2).ToString() != "14" &&
    //                    sCadena.Substring(0, 2).ToString() != "71" &&
    //                    sCadena.Substring(0, 2).ToString() != "74" &&
    //                    sCadena.Substring(0, 2).ToString() != "03" &&
    //                    sCadena.Substring(0, 2).ToString() != "67")
    //            {
    //                MessageAlert1.MensajeAlert("El no. de SAT debe iniciar por los números 63,69,14,71,74 o 03.");
    //                return false;
    //            }
    //        }
    //        //else
    //        //{
    //        //    if (drpTipoDocumento.SelectedValue != "-1")
    //        //        drpTipoDocumento.SelectedIndex = drpTipoDocumento.Items.IndexOf(drpTipoDocumento.Items.FindByValue("-1"));

    //        //}
    //    }
    //    else if (Opc == 2)
    //    {
    //        DataRow[] r = ((DataTable)ViewState["TipoDoc"]).Select("Codigo = '" + numSAT.Substring(2, 2) + "'");
    //        {
    //            if (r.Length == 0)
    //            {
    //                MessageAlert1.MensajeAlert("El tipo de documento seleccionado es diferente a la posición del no. de SAT digitado.");
    //                txtNoRadicadoSAT.Focus();
    //                return false;
    //            }
    //            else
    //            {
    //                DataRow[] r1 = ((DataTable)ViewState["TipoDoc"]).Select("IdTipo = '" + drpTipoDocumento.SelectedValue + "'");
    //                if (r1.Length > 0)
    //                {
    //                    if (r1[0]["Codigo"].ToString().ToUpper() != numSAT.Substring(2, 2).ToUpper())
    //                    {
    //                        MessageAlert1.MensajeAlert("El tipo de documento seleccionado es diferente a la posición del no. de SAT digitado.");
    //                        txtNoRadicadoSAT.Focus();
    //                        return false;
    //                    }
    //                //    else
    //                //        txtNoDocumento.Focus();
    //                }
    //            }
    //        }
    //    }
    //    else if (Opc == 3)//Que el No. de documento este contenido en el numero de SAT
    //    {
    //        if (!numSAT.Contains(txtNoDocumento.Text.Trim()))
    //        {
    //            MessageAlert1.MensajeAlert("El No. de documento digitado no está contenido en el no. de SAT.");
    //            return false;
    //        }

    //    }
    //    return true;
    //}

    //protected void txtNoRadicadoSAT_TextChanged(object sender, EventArgs e)
    //{
    //    MessageAlert1.Ocultar();
    //    if (txtNoRadicadoSAT.Text.Trim() != string.Empty)
    //    {
    //        if (ValidaSAT(1, txtNoRadicadoSAT.Text.Trim()))
    //            drpTipoDocumento.Focus();
    //    }        
    //}

    //protected void drpTipoDocumento_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (txtNoRadicadoSAT.Text.Trim() != string.Empty)
    //    {
    //        if (ValidaSAT(2, txtNoRadicadoSAT.Text.Trim()))
    //            txtNoDocumento.Focus();

    //            //int.TryParse(sCadena.Substring(0, 2), out numero);
    //        }
    //}

    //protected void txtNoDocumento_TextChanged(object sender, EventArgs e)
    //{
    //    if (txtNoRadicadoSAT.Text.Trim() != string.Empty)
    //    {
    //        if (!ValidaSAT(3, txtNoRadicadoSAT.Text.Trim()))
    //            txtNoDocumento.Focus();
    //        else
    //            drpTpoDocEmpleador.Focus();
    //    }
    //}

    /// <summary>

    /// Manejador de cambio de selección. Actualiza información dependiente del valor seleccionado.

    /// </summary>

    /// <param name="sender">Parámetro del evento/método.</param>

    /// <param name="e">Parámetro del evento/método.</param>

    protected void drpTipoCotizante_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTipoCotizante.SelectedValue != "-1")
        {
            if (drpTipoCotizante.SelectedValue == "1") //Independiente
            {
                rwDocEmpleador.Visible = rwTEmpleador.Visible= false;
                txtDocEmpleador.Text = txtNoDocumento.Text;
            }                
            else
            {
                rwDocEmpleador.Visible = rwTEmpleador.Visible = true;
                txtDocEmpleador.Text = txtNoDocumento.Text = string.Empty;
                drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue("-1"));
            }
                
        }
            
    }

    
}