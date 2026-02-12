using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Globalization;

public partial class master_Default : System.Web.UI.Page
{
    csAFE cDatos = new csAFE();
    //csLogic cLogica = new csLogic();

    //protected string pasoActual;
    protected ListItem lstCot = new ListItem("Seleccionar", "-1");
    protected ListItem lstBen = new ListItem("Seleccionar", "-1");
    protected ListItem lstEmp = new ListItem("Seleccionar", "-1");
    
    string RutaFile = ConfigurationManager.AppSettings["RutaFileAFE"].ToString();
    string apiUrl = ConfigurationManager.AppSettings["ApiOcrBaseUrl"];
    string baseUrl = ConfigurationManager.AppSettings["DocsExterna"].ToString();
    int BytesXMegas = Convert.ToInt32(ConfigurationManager.AppSettings["BytesXMegas"].ToString());
    private const int MaxBytesPerFile = 1024 * 1024; // 2 MB

    DatosCotizante dDatosCotizante = new DatosCotizante();
    csUsuario cUsuario = new csUsuario();
    string IdAsesorAFE = System.Configuration.ConfigurationManager.AppSettings["PilotoAFE"].ToString();
    //csEmail email = new csEmail();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            //email.SendMail("noreply@afielectronicapys.com",
            //            "lurezu@hotmail.com",
            //        "Prueba",
            //        "Body pruebas",
            //        string.Empty, null, "smtp.gmail.com",
            //        "yvjd wgxj xdkh yydz", 587, true);

            //Esto es temportal
            //var lista = IdAsesorAFE.Split(',').Select(x => x.Trim()).ToList();
            //if (!lista.Contains(cUsuario.IdAsesor))
            //    Response.Redirect("../dashboard.aspx");
           
            LimpiarSession();
            if (cDatos.ConsultaTiposDocumentosAE())
            {
                drpTipoDocumentoCot.DataSource = cDatos.DsDatos.Tables[0];
                drpTipoDocumentoCot.DataTextField = "Descripcion";
                drpTipoDocumentoCot.DataValueField = "IdTipo";
                drpTipoDocumentoCot.DataBind();
                drpTipoDocumentoCot.Items.Add(lstCot);
                drpTipoDocumentoCot.SelectedIndex = drpTipoDocumentoCot.Items.IndexOf(drpTipoDocumentoCot.Items.FindByValue("-1"));
                Session["TiposDocumentosAE"] = cDatos.DsDatos;
            }
            //Generar RadicadoTmp para esta sesion
            Session["RadicadoTmp"] = GenerarNoFormularioTmp();

            
        }
    }
    
    private string ArmarTexto(int TipoLista, string TipoASesor)
    {
        //permitido (Seleccionado)
        string html = @"
            <div>
                <p class='mb-1 texto-info-importante'>
                    Señor <strong>" + TipoASesor + @"</strong>, el trámite permitido para el número de identificación ingresado es:
                </p>
                <ul class='mb-2 list-check'>
                    " + DefinirLista(TipoLista) + @"
                </ul>
                <p class='mb-0 text-md text-bold'>
                    <ins>Tenga en cuenta que esta evaluación tiene un tiempo de 48 a 72 horas y es importante verificar el estado del trámite para su seguimiento.</ins>
                </p>
            </div>";
        return html;
    }

    private string DefinirLista(int Tipo)
    {
        string html = string.Empty;
        switch(Tipo)
        {
            case 1:
                html = @"<li><strong>Afiliación</strong></li>";
                break;
            case 3:
                html = @"<li><strong>Inicio de relación laboral</strong></li>";
                break;
            case -2:
                html = @"<li><strong>Inclusión</strong><li><strong>Inicio de relación laboral</strong></li></li>";
                break;
            case 2:
                html = @"<li><strong>Inclusión</strong></li>";
                break;
        }
        return html;
        
    }

    private void LimpiarSession()
    {
        DatosEmpleador cDatosEmpleador = new DatosEmpleador();
        Session["DatosCapturaAE"] = null;
        Session["TiposDocumentosAE"] = null;
        Session["BeneficiariosAE"] = null;
        Session["Arl"] = null;
        Session["dDatosCotizante"] = null;
        Session["RutaRelativaBD"] = null;
        Session["PoblacionEspecial"] = null;
        Session["Ips"] = null;
        Session["NombreFormularioAfiliacion"] = null;
        Session["NombreFormularioAfiliacion_Marca"] = null;
        Session["RadicadoTmp"] = null;
        Session["PorTramite"] = null;
        Session["PorDatosBasicos"] = null;
        //Session["IdRegimen"] = "1";//Este valor hay que cambiarlo por el valor del asesor
        Session["rutas"] = null;
        Session["rutasBD"] = null;
        Session["Si"] = null;
        Session["MsjCotizanteSP"] = string.Empty;
        Session["Eps"] = null;
        cDatosEmpleador.Id = 0;
        cDatosEmpleador.Correo = string.Empty;
        cDatosEmpleador.Telefono = string.Empty;
        cDatosEmpleador.Direccion = string.Empty;
        cDatosEmpleador.CiudadEmpresa = string.Empty;
        cDatosEmpleador.DptoEmpresa = string.Empty;
        cDatosEmpleador.NombreDptoEmp = string.Empty;
        cDatosEmpleador.NombreCiudadEmp = string.Empty;

        Session["DatosEmpleador"] = cDatosEmpleador;
        Session["UpdateBeneficiario"] = null;

        //Session["Firma_cotizante"] = null;
        //Session["Firma_empleador"] = null;
        //Session["Firma_ente"] = null;

        Session.Remove("Firma_cotizante");
        Session.Remove("Firma_empleador");
        Session.Remove("Firma_ente");
    }

    private string FechaHoy()
    {
        string sDia, sMes, sAno;
        string FechaHoy;
        sDia = DateTime.Now.Day.ToString().Length == 1 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
        sMes = DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
        sAno = DateTime.Now.Year.ToString();
        FechaHoy = sDia + sMes + sAno;
        return FechaHoy;
    }

    private string GenerarNoFormularioTmp()
    {        
        Random rNumero = new Random();
        return rNumero.Next(1, 100000000).ToString();
    }

    private bool ValidaAfiliacionProcedente(string TipoDocumento, string NoDocumento,
            string IdRegimen)
    {
        string sTipoUsuarioMsj = IdRegimen == "1" ? "Promotor" : "Asesor";

        Session["MsjCotizanteSP"] = string.Empty;
        MessageAlert1.Ocultar();

        if (cDatos.ValidaTipoAfiliacionAFE(Convert.ToInt16(TipoDocumento),
                NoDocumento, Convert.ToInt16(IdRegimen)))
        {
            if (cDatos.DsDatos.Tables.Count > 0)
            {
                if (cDatos.DsDatos.Tables[0].Rows[0]["PermiteAfiliacion"].ToString() == "SI")
                {
                    Session["MsjCotizanteSP"] = cDatos.DsDatos.Tables[0].Rows[0]["RtaAfiliacion"].ToString();
                    //ctrTitle1.Title(cDatos.DsDatos.Tables[0].Rows[0]["RtaAfiliacion"].ToString());
                    ctrTitle1.Html =
                         ArmarTexto(Convert.ToInt32(cDatos.DsDatos.Tables[0].Rows[0]["PasoBdex"].ToString()),
                                 sTipoUsuarioMsj);
                    Session["MsjCotizanteSP"] = ctrTitle1.Html;
                    if (cDatos.DsDatos.Tables.Count > 1)
                    {
                        drpTipoAfiliacion.DataSource = cDatos.DsDatos.Tables[1];
                        drpTipoAfiliacion.DataTextField = "Nombre";
                        drpTipoAfiliacion.DataValueField = "IdTipoAfiliacion";
                        drpTipoAfiliacion.DataBind();
                        if (cDatos.DsDatos.Tables[1].Rows.Count > 1)
                        {
                            drpTipoAfiliacion.Items.Add(lstCot);
                            drpTipoAfiliacion.SelectedIndex = drpTipoAfiliacion.Items.IndexOf(drpTipoAfiliacion.Items.FindByValue("-1"));                            
                        }
                        else
                        {
                            //SI ES AFILIACION Y SUBSIDIADO, MOSTRAR "APLICA PARA UN TRALADO"?
                            if (cDatos.DsDatos.Tables[1].Rows[0]["IdTipoAfiliacion"].ToString() =="1")
                                   // && cUsuario.Regimen =="1")
                                rwTraslado.Visible = true;

                            ////Solo para comtributivo
                            //if (cUsuario.Regimen == "2")
                            //{
                            //    if (cDatos.DsDatos.Tables[1].Rows[0]["IdTipoAfiliacion"].ToString() == "1" ||
                            //        cDatos.DsDatos.Tables[1].Rows[0]["IdTipoAfiliacion"].ToString() == "3")
                            //        rwFechaNovedad.Visible = true;
                            //    else
                            //        rwFechaNovedad.Visible = false;
                            //}
                        }
                                        
                        rwTipoAfiliacion.Visible = true;
                    }
                    else
                        rwTipoAfiliacion.Visible = false;

                    return true;
                }
                else
                {
                    MessageAlert1.MensajeAlert(cDatos.DsDatos.Tables[0].Rows[0]["RtaAfiliacion"].ToString());
                }
            }
        }
        return false;
    }
    
    protected void btnValidarCotizante_Click(object sender, EventArgs e)
    {        
        csValidation cValida = new csValidation();

        MessageAlert1.Ocultar();

        if (drpTipoDocumentoCot.SelectedValue=="-1")
        {
            MessageAlert1.MensajeAlert("Seleccione el tipo de documento.");
            drpTipoDocumentoCot.Focus();
            return;
        }
        else if (txtNoDocumento.Text.Trim() == string.Empty)
        {
            MessageAlert1.MensajeAlert("Digite el no. de documento.");
            txtNoDocumento.Focus();
            return;
        }
        else if (txtFNacimiento.Text.Trim()==string.Empty)
        {
            MessageAlert1.MensajeAlert("Fecha de nacimiento esta vacia");
            txtFNacimiento.Focus();
            return;
        }
        else if (!cDatos.ValidarFormatoFecha(txtFNacimiento.Text))
        {
            MessageAlert1.MensajeAlert("Fecha de nacimiento incorrecta");
            txtFNacimiento.Focus();
            return;
        }
        else if (!cValida.ValidaTiposDocumentosBeneficiario(Convert.ToInt32(drpTipoDocumentoCot.SelectedValue),
                        txtNoDocumento.Text.Trim(), txtFNacimiento.Text.Trim()))
        {
            MessageAlert1.MensajeAlert(cValida.Mensaje);
            return;
        }
        
        if (ValidaAfiliacionProcedente(drpTipoDocumentoCot.SelectedValue,txtNoDocumento.Text.Trim(),cUsuario.Regimen))
        {
            if (cUsuario.Regimen == "1")
                rwDocumentoDnp.Visible = true;
            else
                rwDocumentoDnp.Visible = false;
            btnCargarAnexos.Visible = btnNuevo.Visible= rwAnexos.Visible= true;
            btnValidarCotizante.Visible = false;
            drpTipoDocumentoCot.Enabled = txtNoDocumento.Enabled = txtFNacimiento.Enabled = false;
            drpTipoCotizante.Focus();
        }
        #region CodigoAnterior
        /*
        else if (!FileAfiliado.HasFile)
        {
            MessageAlert1.MensajeAlert("Debe seleccionar un archivo");
            //alert.Visible = true;
        }
        else if (FileAfiliado.PostedFile.ContentLength > 2 * 1024 * 1024)
        {
            MessageAlert1.MensajeAlert("El archivo no debe superar los 2 MB.");
            //alert.Visible = true;
        }
        else
        {
            ext = Path.GetExtension(FileAfiliado.FileName).ToLower();
            if (ext != ".pdf")// && ext != ".jpg" && ext != ".png")
            {
                MessageAlert1.MensajeAlert("Solo se permiten archivos PDF");
                //alert.Visible = true;
            }
            else
            {
                try
                {
                    string RutaBD;
                    
                    OcrApiClient ocrClient = new OcrApiClient(apiUrl);
                    sResultado = ocrClient.ProcesarArchivo(FileAfiliado.PostedFile);

                    if (!string.IsNullOrWhiteSpace(sResultado))
                    {
                        pnlResult.Visible = true;
                        bool ok = ocrClient.ContainsPartialByChunks(sResultado, txtNoDocumento.Text.Trim(), 
                                        minRun: 7, digitsOnly: true);
                        //if (ocrClient.ExisteDocumentoOcr(sResultado, txtNoDocumento.Text.Trim()))
                        if (ok)
                        {
                            //Generar Numero aleatorio de Radicado
                            RadicadoTmp = GenerarNoFormularioTmp();// rNumero.Next(1, 1000000);
                            Session["RadicadoTmp"] = RadicadoTmp;

                            //Si no existen las carpetas se crean
                            if (!Directory.Exists(RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\"))
                            {
                                DirectoryInfo d = Directory.CreateDirectory(RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\");
                            }
                            
                            sNameFile = txtNoDocumento.Text.Trim() + "_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 3);
                            
                            //Ruta para Base de datos
                            RutaBD = FechaHoy() + "\\" + RadicadoTmp + "\\" + sNameFile + ext;
                            
                            //Para mantenerle a los beneficiarios, las capetas seleccionadas para el cotizante
                            Session["RutaRelativaBD"] = FechaHoy() + "/" + RadicadoTmp;

                            string sPath = RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\" + sNameFile + ext;
                            
                            //Session["RutaFileCotizante"] = RutaBD;

                            //string sPath = Server.MapPath("~//Documentos//" + sNameFile);
                            FileAfiliado.PostedFile.SaveAs(sPath);
                            
                            if (File.Exists(sPath))
                            {
                                dDatosCotizante.BeneficiarioId = txtNoDocumento.Text.Trim();
                                dDatosCotizante.BeneficiarioTipoId = drpTipoDocumentoCot.SelectedValue;
                                dDatosCotizante.RutaArchivos = RutaBD;
                                dDatosCotizante.NoRadicadoTmp = RadicadoTmp;
                                Session["dDatosCotizante"] = dDatosCotizante;

                                 //string url = baseUrl+ FechaHoy() +"/DocsExterna/" + sNameFile + ext;
                                url = baseUrl + "img/AFE/" + FechaHoy() + "/" + RadicadoTmp + "/" + sNameFile + ext;

                                btnContinuar.Visible = true;
                                imgCheck.ImageUrl = "~/dist/img/check.png";
                                lnkVerPDF.Visible = true;
                                //lnkVerPDF.Attributes["onclick"] = "mostrarPdfModal('../../Documentos/CC_1.pdf_326f.pdf'); return false;";
                                lnkVerPDF.Attributes["onclick"] = "mostrarPdfModal('" + url + "'); return false;";
                                litErrorArchivo.Text = string.Empty;
                            }
                            btnValidarCotizante.Visible = false;
                        }
                        else
                        {
                            litErrorArchivo.Text = "El archivo no coincide con el cotizante.";
                            btnContinuar.Visible = lnkVerPDF.Visible = false;
                            imgCheck.ImageUrl = "~/dist/img/err.png";
                        }
                    }                    
                }
                catch(Exception ex)
                {
                    MessageAlert1.MensajeAlert(ex.Message);
                }
            }            
        }*/
        #endregion
    }

    private DataTable AgregarDatosSesionGrupoFamiliar(DataTable dtCotizante,
            DataRow CodigoTipoDocumento, string ContribucionSolidaria)
    {
        DateTime fechahoy = DateTime.Now;
        string fechaFormateadaHoy = fechahoy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        DatosEmpleador cDatosEmpleador = new DatosEmpleador();
        string TipoCotizante = string.Empty;
        DataTable dt = cDatos.DatosAfiliacionElectronica();
        
        string TrasladoMismoReg = string.Empty;
        string TrasladoDifeReg = string.Empty;
        string EpsAnterior = string.Empty;
        string CodigoEpsAnterior = string.Empty;
        string TipoAfiliado = string.Empty;
        DataRow rEps;
        string CausaExcepcion = string.Empty;
        string TipoAfiliacion = "1";         //Cotizante o cabeza de familia
        string TipoTramite = string.Empty;

        if (cUsuario.Regimen == "1")        //Subsidiado
        {
            //Validar tipo Afiliacion
            if (drpTipoAfiliacion.SelectedValue == "2") //Inclusión           
                TipoAfiliacion = "2";                   //Beneficiario
           
            TipoCotizante = "3";    //Dependiente
            TipoAfiliado = "2";     //Cabeza de Familia
        }
        else if (cUsuario.Regimen == "2")   //Contributivo
        {
            TipoAfiliado = "1";         //Cotizante
            if (!pnlTipoCotizante.Visible)
                TipoCotizante = "3";    //Dependiente
            else
                TipoCotizante = drpTipoCotizante.SelectedValue;
        }
        
        //Validar el Traslado
        if (drpTipoAfiliacion.SelectedValue=="1")
        {
            if (drpAplicatraslado.SelectedValue == "2" || drpAplicatraslado.SelectedValue == "3")
            {
                TipoTramite = "2"; //Reporte Novedades
                if (drpAplicatraslado.SelectedValue == "2")
                    TrasladoMismoReg = "X";
                else if (drpAplicatraslado.SelectedValue == "3")
                    TrasladoDifeReg = "X";

                //Causal Excepcion
                if (drpCausalExcepcion.SelectedValue =="1")
                    CausaExcepcion = "4";
                else if (drpCausalExcepcion.SelectedValue == "2")
                    CausaExcepcion = "5";
                else
                    CausaExcepcion = "1";

                //IdEps
                EpsAnterior = drpEpsAnterior.SelectedValue;
                //Codigo Eps
                rEps = ((DataTable)(Session["Eps"])).AsEnumerable().FirstOrDefault(r => r["IdEps"].ToString() == drpEpsAnterior.SelectedValue);
                if (rEps !=null)
                {
                    CodigoEpsAnterior = rEps["Codigo"].ToString();
                }
            }
            else if (drpAplicatraslado.SelectedValue =="1")//NO
            {
                TipoTramite = "1";
            }    
        }
        else if (drpTipoAfiliacion.SelectedValue == "2") //Inclusion
        {
            TipoTramite = "2"; //Reporte Novedades 
        }
        else if (drpTipoAfiliacion.SelectedValue == "3") //Inicio de relacion laboral
        {
            if (cUsuario.Regimen == "2")   //Contributivo
                TipoTramite = "2"; //Reporte Novedades 
        }
        DataRow rRow;
        rRow = dt.NewRow();
        rRow["TipoTramite"] = TipoTramite;// drpTipoAfiliacion.SelectedValue == "2" || drpTipoAfiliacion.SelectedValue == "3" ? "2" : "1"; // "1"; //1=Afiliacion 2=ReporteNovedades
        rRow["TipoAfiliacion"] = TipoAfiliacion; 
        rRow["TipoRegimen"] = cUsuario.Regimen; //1=Contributivo 2=Subsidiado
        rRow["ContribucionSoli"] = ContribucionSolidaria== string.Empty?"2": ContribucionSolidaria; //1=Si 2=No
        rRow["TipoAfiliado"] = TipoAfiliado; 
        rRow["TipoCotizante"] = TipoCotizante;
        rRow["TipoAfiliacionBD"] = drpTipoAfiliacion.SelectedValue;

        rRow["TrasladoMismoReg"] = TrasladoMismoReg;
        rRow["TrasladoDifeReg"] = TrasladoDifeReg;
        rRow["EpsAnterior"] = EpsAnterior;
        rRow["CodigoEpsAnterior"] = CodigoEpsAnterior;

        rRow["TipoBeneficiario"] = "0";
        rRow["TrabajadorId"] = txtNoDocumento.Text.Trim(); //dtCotizante.Rows[0]["BeneficiarioId"].ToString();
        rRow["TrabajadorTipoId"] = drpTipoDocumentoCot.SelectedValue;
        rRow["BeneficiarioId"] = txtNoDocumento.Text.Trim();
        rRow["BeneficiarioTipoId"] = drpTipoDocumentoCot.SelectedValue;
        rRow["IdParentesco"] = "0";
            
        rRow["BeneficiarioTipoIdCodigo"] = CodigoTipoDocumento["codigo"].ToString();
        rRow["Nombre1"] = dtCotizante.Rows[0]["Nombre1"].ToString().ToUpper();
        rRow["Nombre2"] = dtCotizante.Rows[0]["Nombre2"].ToString().ToUpper();
        rRow["Apellido1"] = dtCotizante.Rows[0]["Apellido1"].ToString().ToUpper();
        rRow["Apellido2"] = dtCotizante.Rows[0]["Apellido2"].ToString().ToUpper();
        rRow["FechaNacimiento"] = dtCotizante.Rows[0]["FechaNacimiento"].ToString().ToUpper() == string.Empty ? txtFNacimiento.Text.Trim(): dtCotizante.Rows[0]["FechaNacimiento"].ToString().ToUpper();
        rRow["IdGenero"] = dtCotizante.Rows[0]["IdGenero"].ToString().ToUpper();
        rRow["IdGeneroIdent"] = dtCotizante.Rows[0]["IdGenero"].ToString().ToUpper();
        rRow["RutaArchivos"] = ((DatosCotizante)Session["dDatosCotizante"]).RutaArchivos; // Session["RutaFileCotizante"].ToString();
        rRow["FechaSolicitud"] = fechaFormateadaHoy;
        rRow["RadicadoTmp"] = Session["RadicadoTmp"].ToString();
        rRow["Codigo"] = cUsuario.CodigoAsesor;
        rRow["IdAsesor"] = cUsuario.IdAsesor;
        rRow["NombreAsesor"] = cUsuario.NombreCompleto;
        //Novedades para Reingreso           
        rRow["N9"] = drpTipoAfiliacion.SelectedValue == "3" ? "X" : string.Empty;

        if (drpTipoCotizante.SelectedValue == "3" || drpTipoCotizante.SelectedValue == "2")
        {
            rRow["EmpleadorId"] = txtDocumentoEmpresa.Text.Trim();
            rRow["EmpleadorTipoId"] = drpTipoDocumentoEmpresa.SelectedValue;
            rRow["RazonSocial"] = lblRazonSocial.Text.Trim();
            if (Session["DatosEmpleador"]!= null)
            {
                cDatosEmpleador = (DatosEmpleador)Session["DatosEmpleador"];
                rRow["CorreoEmpresa"] = cDatosEmpleador.Correo;
                rRow["TelefonoEmpresa"] = cDatosEmpleador.Telefono;
                rRow["DireccionEmpresa"] = cDatosEmpleador.Direccion;

                rRow["DptoEmpresa"] = cDatosEmpleador.DptoEmpresa;
                rRow["CiudadEmpresa"] = cDatosEmpleador.CiudadEmpresa;
                rRow["NombreDptoEmp"] = cDatosEmpleador.NombreDptoEmp;
                rRow["NombreCiudadEmp"] = cDatosEmpleador.NombreCiudadEmp;
            }         
        }       
        else
        {
            rRow["EmpleadorId"] = string.Empty;
            rRow["EmpleadorTipoId"] = string.Empty;
            rRow["RazonSocial"] = string.Empty;
            rRow["CorreoEmpresa"] = string.Empty;
            rRow["TelefonoEmpresa"] = string.Empty;
            rRow["DireccionEmpresa"] = string.Empty;
            rRow["DptoEmpresa"] = string.Empty;
            rRow["CiudadEmpresa"] = string.Empty;
            rRow["NombreDptoEmp"] = string.Empty;
            rRow["NombreCiudadEmp"] = string.Empty;

        }
        //Si es Independiente
        rRow["ActividadEcono"] = drpTipoCotizante.SelectedValue == "1" ? "INDEPENDIENTE" : string.Empty;
        rRow["ViviendaPropia"] = drpTipoCotizante.SelectedValue == "1" ? drpViviendaPropia.SelectedValue : string.Empty;
        rRow["PAgropecuario"] = drpTipoCotizante.SelectedValue == "1" ? drpProductorAgro.SelectedValue : string.Empty;
        rRow["NEscolaridad"] = drpTipoCotizante.SelectedValue == "1" ? drpNivelEscolaridad.SelectedValue : string.Empty;
        rRow["PosicionOcupacional"] = drpTipoCotizante.SelectedValue == "1" ? drpPosicionOcupacional.SelectedValue : string.Empty;
        rRow["FInicioContrato"] = drpTipoCotizante.SelectedValue == "1" ? txtFechaNovedad.Text /*txtFInicioContrato.Text.Trim()*/ : string.Empty;
        rRow["FechaNovedad"] = cUsuario.Regimen == "1" ? fechaFormateadaHoy:   txtFechaNovedad.Text;
        rRow["CausaExcepcion"] = CausaExcepcion;
        rRow["ObservacionInternoMed"] = drpTipoCotizante.SelectedValue == "1" && drpInternoMedicina.SelectedValue =="1" ? "73 - INDEPENDIENTE - INTERNO DE MEDICINA" : string.Empty;
        rRow["VObservacionInternoMed"] = drpTipoCotizante.SelectedValue == "1" && drpInternoMedicina.SelectedValue == "1" ? "SI" : "NO";
        
        dt.Rows.Add(rRow);
        return dt;
    }

    private void MoverVentanasInclusionReingreso(string ContribSolidaria)
    {
        DataRow cotizante;
        DatosEmpleador cDatosEmpleador = new DatosEmpleador();
        cDatosEmpleador = (DatosEmpleador)Session["DatosEmpleador"];

        if (cDatos.ValidaDatosBasicosCotizanteAFE(Convert.ToInt16(drpTipoDocumentoCot.SelectedValue),
                txtNoDocumento.Text.Trim(), Convert.ToInt16(drpTipoCotizante.SelectedValue),
                cDatosEmpleador.Id, txtCorreoEmpleador.Text.Trim()))
        {
            if (cDatos.DtDatos.Rows.Count > 0)
            {

                if (Session["TiposDocumentosAE"] != null)
                    cotizante = ((DataSet)(Session["TiposDocumentosAE"])).Tables[0].AsEnumerable().FirstOrDefault(r => r["IdTipo"].ToString() == drpTipoDocumentoCot.SelectedValue);
                else
                {
                    MessageAlert1.MensajeAlert("Datos de sesión terminados, inicie el proceso nuevamente.");
                    //alert.Visible = true;
                    return;
                }

                Session["DatosCapturaAE"] = AgregarDatosSesionGrupoFamiliar(cDatos.DtDatos, cotizante, ContribSolidaria);
                
                Response.Redirect("CartaDD.aspx");
                //ctrModalAfiliacion1.Show("SI", cDatos.DsDatos.Tables[0].Rows[0]["RtaAfiliacion"].ToString());
                //Message1.MensajeInformativo(cDatos.DsDatos.Tables[0].Rows[0]["RtaAfiliacion"].ToString());                
            }
        }
    }

    private bool GuardarSessionAnexoPensional(FileUpload fileP)
    {       
        dDatosCotizante = (DatosCotizante)Session["dDatosCotizante"];    
        string sRutasCotizante;
        string ext;
        string sNameFile;
        string RutaBD;
        string sPath;
        sRutasCotizante = dDatosCotizante.RutaArchivos;

        if (fileP == null || !fileP.HasFile)
        {
            //MessageAlert1.MensajeAlert("No existen documentos adjuntos seleccionados.");
            lstErrors2.Text = "<span class=\"text-danger text-bold\">Cargue el anexo Resolución pensional o colilla de pago de la pensión.</span>";
            return false;
            //throw new InvalidOperationException("No existen documentos adjuntos seleccionados");
        }
        ext = Path.GetExtension(fileP.FileName).ToLowerInvariant();

        if (ext.ToLower() != ".pdf")
        {
            //MessageAlert1.MensajeAlert("Tipo de archivo no permitido: " + fu.FileName+ " solo se aceptan PDF.");
            lstErrors2.Text = "<span class=\"text-danger text-bold\">Tipo de archivo no permitido: " + fileP.FileName + " solo se aceptan PDF.</span>";
            return false;
            //throw new InvalidOperationException($"Tipo de archivo no permitido: {fu.FileName}. Solo se acepta {string.Join(", ", AllowedExtensions)}.");
        }

        int bytes = fileP.PostedFile.ContentLength;
        if (bytes <= 0)
        {
            lstErrors2.Text = "<span class=\"text-danger text-bold\">El archivo " + fileP.FileName + " está vacío.</span>";
            return false;
        }

        if (bytes > (MaxBytesPerFile * BytesXMegas))
        {
            lstErrors2.Text = "<span class=\"text-danger text-bold\">El archivo " + fileP.FileName + "supera el tamaño máximo de " + ConfigurationManager.AppSettings["BytesXMegas"].ToString() + " MB.</span>";
            return false;
        }

        sNameFile = txtNoDocumento.Text.Trim() + "_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 3);
        RutaBD = Session["RutaRelativaBD"].ToString().Replace("/", "\\") + "\\" + sNameFile + ext;
        sPath = RutaFile + "\\" + RutaBD;

        fileP.PostedFile.SaveAs(sPath);
        sRutasCotizante = sRutasCotizante + "|" + RutaBD;
        dDatosCotizante.RutaArchivos = sRutasCotizante;
        Session["dDatosCotizante"] = dDatosCotizante;
        return true;
    }
    protected void btnContinuarValidaDatos_Click(object sender, EventArgs e)
    {
        string ContribSolidaria = string.Empty;
        DatosEmpleador cDatosEmpleador = new DatosEmpleador();

        lstErrors2.Text = string.Empty;

        if (cUsuario.Regimen == "1") //Subsidiado
            ContribSolidaria = rblAgregarBeneficiario.SelectedValue.ToUpper() == "SI" ? "1" : "2";
        else if (cUsuario.Regimen == "2") //Contributivo
        {
            if (pnlTipoCotizante.Visible)
            {
                //alert.Visible = false;
                if (drpTipoCotizante.SelectedValue == "-1")
                {                    
                    lstErrors2.Text = "<span class=\"text-danger text-bold\">Seleccione el tipo cotizante.</span>";
                    return;
                }
                
                //if (drpTipoCotizante.SelectedValue=="1")
                //{                    
                //    if (!cDatos.ValidarFormatoFecha(txtFInicioContrato.Text))
                //    {                        
                //        lstErrors2.Text = "<span class=\"text-danger text-bold\">Fecha de inicio de contrato incorrecta</span>";
                //        txtFInicioContrato.Focus();
                //        return;
                //    }
                //}
                //Si el panel de empresa esta habilitado, guardar para dependiente y pensionado
                if (drpTipoCotizante.SelectedValue == "2" || drpTipoCotizante.SelectedValue == "3")
                {
                    if (drpTipoCotizante.SelectedValue == "2") //Pensionado
                    {
                        //Si es pensionado validar que cargen el anexo
                        if (!GuardarSessionAnexoPensional(FilePension))
                            return;
                    }
                    
                    //Insertar el correo de la empresa editada
                    if (Session["DatosEmpleador"]!=null)
                    {
                        cDatosEmpleador = (DatosEmpleador)Session["DatosEmpleador"];
                        if (txtCorreoEmpleador.Text.Trim() == string.Empty)
                        {
                            lstErrors2.Text = "<span class=\"text-danger text-bold\">El correo del empleador está vacio.</span>";
                        }
                        else
                        {
                            if (txtCorreoEmpleador.Text.Trim() != cDatosEmpleador.Correo)
                            {
                                if (cDatos.HistoricoUpdateCorreoEmpleador(
                                    cUsuario.IdAsesor, txtDocumentoEmpresa.Text.Trim(), txtCorreoEmpleador.Text.Trim()))
                                {
                                    cDatosEmpleador.Correo = txtCorreoEmpleador.Text.Trim();
                                    Session["DatosEmpleador"] = cDatosEmpleador;
                                }
                            }
                        }                
                    }             
                }

                if (rwInternoMedicina.Visible)
                {
                    if (drpInternoMedicina.SelectedValue=="-1")
                    {
                        lstErrors2.Text = "<span class=\"text-danger text-bold\">Seleccione si es interno o no de medicina.</span>";
                        drpInternoMedicina.Focus();
                        return;
                    }
                }

                if (rwFechaNovedad.Visible)
                {
                    if (txtFechaNovedad.Text.Trim() == string.Empty)
                    {
                        lstErrors2.Text = "<span class=\"text-danger text-bold\">La fecha de la novedad esta vacia.</span>";
                        txtFechaNovedad.Focus();
                        return;
                    }
                    else
                    {
                        if (cDatos.ValidaFechaNovedad(txtFechaNovedad.Text.Trim()))
                        {
                            if (cDatos.DtDatos.Rows.Count > 0)
                            {
                                if (cDatos.DtDatos.Rows[0]["Estado"].ToString() == "0")
                                {
                                    lstErrors2.Text = "<span class=\"text-danger text-bold\">"+ cDatos.DtDatos.Rows[0]["Mensaje"].ToString() + "</span>";
                                    txtFechaNovedad.Focus();
                                    return;
                                }
                            }
                        }

                        if (!cDatos.ValidarFormatoFecha(txtFechaNovedad.Text))
                        {
                            lstErrors2.Text = "<span class=\"text-danger text-bold\">Fecha de novedad es incorrecta</span>";
                            txtFechaNovedad.Focus();
                            return;
                        }
                    }
                }
                else
                {
                    txtFechaNovedad.Text = string.Empty;
                }
            }
        }

        MoverVentanasInclusionReingreso(ContribSolidaria);

    }

    protected void btnContinuar_Click(object sender, EventArgs e)
    {        
        pnlPaso1.Visible = false;
        pnlPaso2.Visible = true;       

        //Si es Inclusiones, y es contributivo, marcar contribucion solidaria como NO 
        if ((drpTipoAfiliacion.SelectedValue=="2") && cUsuario.Regimen == "2") 
        {
            MoverVentanasInclusionReingreso("2");
        }

        //Validar Ventana Tipo Cotizante (Contributivo y es Afiliacion o Reingreso
        //if (cUsuario.Regimen == "2" && (drpTipoAfiliacion.SelectedValue == "1" ||
        //        drpTipoAfiliacion.SelectedValue == "3"))
        //{
        //    pnlTipoCotizante.Visible = true;
        //}
        //else
        //{
        //    pnlTipoCotizante.Visible = false;
        //}
        
        if (cUsuario.Regimen == "1")//Subsidiado
        {
            pnlSubsidiado.Visible = true;
            pnlTipoCotizante.Visible = false;
            btnContinuarValidaDatos.Visible = true;
        }
        else if (cUsuario.Regimen == "2")//Contributivo
        {
            pnlSubsidiado.Visible = false;
            pnlTipoCotizante.Visible = true;
            btnContinuarValidaDatos.Visible = false;
        }
        else
        {
            btnContinuarValidaDatos.Enabled = false;
        }
    }

    protected void drpTipoCotizante_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTipoCotizante.SelectedValue != "-1")
        {
            rwAnexoPensionado.Visible = false;
            if (drpTipoCotizante.SelectedValue == "3" || drpTipoCotizante.SelectedValue == "2")
            {
                if (drpTipoCotizante.SelectedValue == "2")
                    rwAnexoPensionado.Visible = true;

                rwDatosEmpresa.Visible = true;
                btnContinuarValidaDatos.Visible = rwDatosIndependiente.Visible = false;
                drpTipoDocumentoEmpresa.DataSource = ((DataSet)Session["TiposDocumentosAE"]).Tables[1];
                drpTipoDocumentoEmpresa.DataTextField = "Descripcion";
                drpTipoDocumentoEmpresa.DataValueField = "IdTipo";
                drpTipoDocumentoEmpresa.DataBind();
                drpTipoDocumentoEmpresa.Items.Add(lstEmp);
                drpTipoDocumentoEmpresa.SelectedIndex = drpTipoDocumentoEmpresa.Items.IndexOf(drpTipoDocumentoEmpresa.Items.FindByValue("-1"));
                drpTipoDocumentoEmpresa.Focus();
            }
            else
            {

                lblRazonSocial.Text = string.Empty;
                rwDatosEmpresa.Visible = false;
                btnContinuarValidaDatos.Visible = rwDatosIndependiente.Visible = true;
            }
 
            if (cUsuario.Regimen == "2")
            {
                if (drpTipoCotizante.SelectedValue == "1") //Inpendiente
                    rwInternoMedicina.Visible = true;
                else
                    rwInternoMedicina.Visible = false;

                if (drpTipoAfiliacion.SelectedValue == "1" || drpTipoAfiliacion.SelectedValue == "3")
                    rwFechaNovedad.Visible = true;
                else
                    rwFechaNovedad.Visible = false;
            }
            lstErrors2.Text = string.Empty;
        }
        else
            btnContinuarValidaDatos.Visible = rwDatosIndependiente.Visible = false;
    }
    //protected void btnValidarTipoAfiliacion_Click(object sender, EventArgs e)
    //{
    //    //btnValidarCotizante.Visible = true;
    //    //rwTipoNovedad.Visible = true;
    //    btnValidarTipoAfiliacion.Visible = false;        
    //}

    protected void btnValidaEmpresa_Click(object sender, EventArgs e)
    {
        csLogic cLogica = new csLogic();
        DatosEmpleador cDatosEmpleador = new DatosEmpleador();
        //MessageAlert1.Ocultar();
        lstErrors2.Text = string.Empty;
        if (cLogica.ConsultaServicioEmpresaAFE(drpTipoDocumentoEmpresa.SelectedValue, txtDocumentoEmpresa.Text.Trim()))
        {
            if (cLogica.DtDatos.Rows.Count > 0)
            {
                
                lblRazonSocial.Text = cLogica.DtDatos.Rows[0]["emp_nombre"].ToString();
                txtCorreoEmpleador.Text = cLogica.DtDatos.Rows[0]["emp_mail"].ToString();
                cDatosEmpleador.Id = Convert.ToInt32(cLogica.DtDatos.Rows[0]["Id"].ToString());
                cDatosEmpleador.Correo = cLogica.DtDatos.Rows[0]["emp_mail"].ToString();
                cDatosEmpleador.Telefono = cLogica.DtDatos.Rows[0]["Telefono"].ToString();
                cDatosEmpleador.Direccion = cLogica.DtDatos.Rows[0]["emp_dir"].ToString();

                cDatosEmpleador.DptoEmpresa = cLogica.DtDatos.Rows[0]["dpto"].ToString();
                cDatosEmpleador.CiudadEmpresa = cLogica.DtDatos.Rows[0]["CiudadId"].ToString();
                cDatosEmpleador.NombreDptoEmp = cLogica.DtDatos.Rows[0]["NombreDptoEmp"].ToString();
                cDatosEmpleador.NombreCiudadEmp = cLogica.DtDatos.Rows[0]["NombreCiudadEmp"].ToString();

                Session["DatosEmpleador"] = cDatosEmpleador;
                btnContinuarValidaDatos.Visible = true;
                           
            }
            else
            {
                //MessageAlert1.MensajeAlert("No existe el Número y tipo de documento de la Empresa.");
                lstErrors2.Text = "<span class=\"text-danger text-bold\">No existe el Número y tipo de documento de la Empresa.</span>";
                btnContinuarValidaDatos.Visible = false;
                lblRazonSocial.Text = string.Empty;               
            }
        }
        else
        {
            //MessageAlert1.MensajeAlert(cLogica.Mensaje);
            lstErrors2.Text = "<span class=\"text-danger text-bold\">" + cLogica.Mensaje + "</span>";
            btnContinuarValidaDatos.Visible = false;
            lblRazonSocial.Text = string.Empty;
        }
    }

    private void GuardarAdjuntos(string RutaFile, string RadicadoTmp,
            params FileUpload[] fileUploads
            )
    {
        string sNameFile;
        string RutaBD;
        string ext;
        string url;

        var rutasFisicas = new List<string>();
        var rutasUrl = new List<string>();

        if (fileUploads == null || fileUploads.Length == 0)
        {
            //MessageAlert1.MensajeAlert("No existen documentos adjuntos seleccionados.");
            lstErrors.Text = "<span class=\"text-danger text-bold\">No existen documentos adjuntos seleccionados.</span>";
            return;
            //throw new InvalidOperationException("No existen documentos adjuntos seleccionados");
        }

        // Tomar solo los visibles y con archivo
        var aProcesar = fileUploads
            .Where(fu => fu != null && fu.Visible && fu.HasFile)
            .ToList();

        if (cUsuario.Regimen == "1") //Subsidiado
        {
            if (aProcesar.Count < 1)
            {
                //MessageAlert1.MensajeAlert("Debe adjuntar el documento de identificacion y el Dnp.");
                lstErrors.Text = "<span class=\"text-danger text-bold\">Debe adjuntar el documento de identificacion y el Dnp.</span>";
                return;
                //throw new InvalidOperationException("Debe adjuntar el documento de identificacion y el Dnp");
            }
        }
        else
        {
            if (aProcesar.Count == 0)
            {
                lstErrors.Text = "<span class=\"text-danger text-bold\">Debe adjuntar el documento de identificación.</span>";
                //MessageAlert1.MensajeAlert("Debe adjuntar el documento de identificación.");
                return;
                //throw new InvalidOperationException("Debe adjuntar el documento de identificacion");
            }  
        }

        //Si no existen las carpetas se crean
        if (!Directory.Exists(RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\"))
        {
            DirectoryInfo d = Directory.CreateDirectory(RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\");
        }

        //Para mantenerle a los beneficiarios, las capetas seleccionadas para el cotizante
        Session["RutaRelativaBD"] = FechaHoy() + "/" + RadicadoTmp;

        foreach (var fu in aProcesar)
        {
            ext = Path.GetExtension(fu.FileName).ToLowerInvariant();

            if (ext.ToLower() != ".pdf")
            {
                //MessageAlert1.MensajeAlert("Tipo de archivo no permitido: " + fu.FileName+ " solo se aceptan PDF.");
                lstErrors.Text = "<span class=\"text-danger text-bold\">Tipo de archivo no permitido: " + fu.FileName + " solo se aceptan PDF.</span>";
                return;
                //throw new InvalidOperationException($"Tipo de archivo no permitido: {fu.FileName}. Solo se acepta {string.Join(", ", AllowedExtensions)}.");
            }

            int bytes = fu.PostedFile.ContentLength;
            if (bytes <= 0)
            {
                //MessageAlert1.MensajeAlert("El archivo " + fu.FileName + " está vacío.");
                lstErrors.Text = "<span class=\"text-danger text-bold\">El archivo " + fu.FileName + " está vacío.</span>";
                return;
                //throw new InvalidOperationException("El archivo " + fu.FileName + " está vacío.");
            }
                
            if (bytes > (MaxBytesPerFile * BytesXMegas))
            {
                //MessageAlert1.MensajeAlert("El archivo " + fu.FileName + "supera el tamaño máximo de 2 MB.");
                lstErrors.Text = "<span class=\"text-danger text-bold\">El archivo " + fu.FileName + "supera el tamaño máximo de " + ConfigurationManager.AppSettings["BytesXMegas"].ToString() + " MB.</span>";
                return;
                //throw new InvalidOperationException("El archivo " + fu.FileName + "supera el tamaño máximo de 2 MB.");
            }
                

            sNameFile = txtNoDocumento.Text.Trim() + "_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 3);

            //Ruta para Base de datos
            RutaBD = FechaHoy() + "\\" + RadicadoTmp + "\\" + sNameFile + ext;            

            string sPath = RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\" + sNameFile + ext;

            fu.PostedFile.SaveAs(sPath);                // Guardar en disco

            rutasFisicas.Add(RutaBD);
            url = baseUrl + "img/AFE/" + FechaHoy() + "/" + RadicadoTmp + "/" + sNameFile + ext;
            rutasUrl.Add(url);
        }
        dDatosCotizante.BeneficiarioId = txtNoDocumento.Text.Trim();
        dDatosCotizante.BeneficiarioTipoId = drpTipoDocumentoCot.SelectedValue;
        dDatosCotizante.RutaArchivos = string.Join("|",rutasFisicas);
        dDatosCotizante.NoRadicadoTmp = RadicadoTmp;
        dDatosCotizante.TipoAfiliacionBD = drpTipoAfiliacion.SelectedValue;
        Session["dDatosCotizante"] = dDatosCotizante;

        btnContinuar.Visible = true;
        btnCargarAnexos.Visible = btnNuevo.Visible = false;

        imgCheck.ImageUrl = "~/dist/img/check.png";
        pnlResult.Visible = lnkVerPDF.Visible = true;
        //lnkVerPDF.Attributes["onclick"] = "mostrarPdfModal('../../Documentos/CC_1.pdf_326f.pdf'); return false;";
        lnkVerPDF.Attributes["onclick"] = "mostrarDocumento('" + string.Join("|", rutasUrl) + "'); return false;";
        litErrorArchivo.Text = string.Empty;
    }

    public bool ValidaExtraccionOCRDocPDF(HttpPostedFile archivo, string txtFind)
    {
        if (archivo == null || archivo.ContentLength == 0)
        {
            lstErrors.Text = "<span class='text-danger text-bold'>No se ha recibido un archivo válido.</span>";
            return false;
        }

        byte[] fileBytes;
        string contentType = archivo.ContentType;
        string fileName = Path.GetFileName(archivo.FileName);

        try
        {
            // Leer una sola vez el archivo
            using (var ms = new MemoryStream())
            {
                archivo.InputStream.CopyTo(ms);
                fileBytes = ms.ToArray();
            }

            //contentType = archivo.PostedFile.ContentType;
            //fileName = Path.GetFileName(archivo.FileName);

            string apiUrl = ConfigurationManager.AppSettings["ApiOcrBaseUrl"];
            string apiUrlLogin = ConfigurationManager.AppSettings["ApiOcrBaseUrlLogin"];

            var session = new HttpSessionStateWrapper(Session);
            OcrApiClient ocrClient = new OcrApiClient(apiUrl, apiUrlLogin, session);

            // 1️.Llamada al primer endpoint
            if (ocrClient.ProcesarArchivoFreePago(fileBytes, fileName, contentType))
            {
                string resultado = ocrClient.ObtenerRespuesta();

                // 2️. Validar texto
                if (!ocrClient.ContainsPartialByChunks(resultado, txtFind, 7, true))
                {
                    //LOG
                    cDatos.InsertarLogOCR(fileName, 1, txtFind, "NO",
                            Convert.ToInt32(cUsuario.IdAsesor));

                    // 3️ Llamada al segundo endpoint con el mismo archivo
                    string apiBase2 = ConfigurationManager.AppSettings["ApiOcrBaseUrlSpace"];
                    ocrClient = new OcrApiClient(apiBase2, apiUrlLogin, session);

                    if (ocrClient.ProcesarArchivoFreePago(fileBytes, fileName, contentType))
                    {
                        string resultado2 = ocrClient.ObtenerRespuesta();
                        if (ocrClient.ContainsPartialByChunks(resultado2, txtFind, 8, true))
                        {
                            //LOG
                            cDatos.InsertarLogOCR(fileName, 2, txtFind, "SI",
                                    Convert.ToInt32(cUsuario.IdAsesor));
                            return true;
                        }
                        else
                        {
                            //LOG
                            cDatos.InsertarLogOCR(fileName, 2, txtFind, "NO",
                                    Convert.ToInt32(cUsuario.IdAsesor));
                        }
                    }
                    else
                    {
                        lstErrors.Text = "<span class=\"text-danger text-bold\">Motor 2: " + ocrClient.ObtenerRespuesta() + "</span>";
                    }
                }
                else
                {
                    //LOG
                    cDatos.InsertarLogOCR(fileName, 1, txtFind, "SI",
                            Convert.ToInt32(cUsuario.IdAsesor));
                    return true;
                }
            }
            else
            {
                lstErrors.Text = "<span class=\"text-danger text-bold\">Motor 1: " + ocrClient.ObtenerRespuesta() + "</span>";
            }
        }
        catch(Exception ex)
        {
            lstErrors.Text = "<span class='text-danger text-bold'>Error general OCR: " +
                         ex.Message + "</span>";
        }        
        return false;
    }

    private void CargarAnexos()
    {
        //string sResultado;
        //MessageAlert1.Ocultar();
        bool bEstado;
        litErrorArchivo.Text = string.Empty;
        pnlResult.Visible = false;
        if (!FileAfiliado.HasFile)
        {
            lstErrors.Text = "<span class=\"text-danger text-bold\">Seleccione un documento de identificación.</span>";
            return;
        }
        if (cUsuario.Regimen == "1") //Subsidiado
        {
            if (!FileDnp.HasFile)
            {
                lstErrors.Text = "<span class=\"text-danger text-bold\">Seleccione el documento Dnp.</span>";
                return;
            }
            else if (FileAfiliado.FileBytes.Length == FileDnp.FileBytes.Length)
            {
                lstErrors.Text = "<span class=\"text-danger text-bold\">Los documentos cargados son iguales por favor verifique.</span>";
                return;
            }
        }
        bEstado = ValidaExtraccionOCRDocPDF(FileAfiliado.PostedFile, txtNoDocumento.Text.Trim());
        if (bEstado)
        {
            GuardarAdjuntos(
                  RutaFile,
                  Session["RadicadoTmp"].ToString(),
                  FileAfiliado,           // tus FileUpload (1 o 2)
                  FileDnp
              );
        }
        else
        {
            litErrorArchivo.Visible = pnlResult.Visible = true;
            litErrorArchivo.Text = "El archivo no coincide con el cotizante.";
            btnContinuar.Visible = lnkVerPDF.Visible = false;
            imgCheck.ImageUrl = "~/dist/img/err.png";
        }
        /*
        OcrApiClient ocrClient = new OcrApiClient(apiUrl,string.Empty,null);
        if (ocrClient.ProcesarArchivo(FileAfiliado.PostedFile))
        {
            bEstado = ocrClient.ContainsPartialByChunks(ocrClient.ObtenerRespuesta(), txtNoDocumento.Text.Trim(),
                                        minRun: 7, digitsOnly: true);
            //if (ocrClient.ExisteDocumentoOcr(sResultado, txtNoDocumento.Text.Trim()))
            bEstado = true;
            if (bEstado)
            {
                GuardarAdjuntos(
                   RutaFile,
                   Session["RadicadoTmp"].ToString(),
                   FileAfiliado,           // tus FileUpload (1 o 2)
                   FileDnp
               );
            }
            else
            {
                litErrorArchivo.Visible = pnlResult.Visible = true;
                litErrorArchivo.Text = "El archivo no coincide con el cotizante.";
                btnContinuar.Visible = lnkVerPDF.Visible = false;
                imgCheck.ImageUrl = "~/dist/img/err.png";
            }           
        }
        else
        {
            //MessageAlert1.MensajeAlert(ocrClient.RtaApi);
            lstErrors.Text = "<span class=\"text-danger text-bold\">" + ocrClient.ObtenerRespuesta() + "</span>";
        }   */ 
    }
    protected void btnCargarAnexos_Click(object sender, EventArgs e)
    {
        //MessageAlert1.Ocultar();
        lstErrors.Text = string.Empty;
        if (rwTipoAfiliacion.Visible)
        {
            if (drpTipoAfiliacion.SelectedValue =="-1")
            {
                //MessageAlert1.MensajeAlert("Seleccione el tipo de afiliación.");
                lstErrors.Text = "<span class=\"text-danger text-bold\">Seleccione el tipo de afiliación.</span>";
                drpTipoAfiliacion.Focus();
                return;
            }
            else
            {
                if (drpTipoAfiliacion.SelectedValue =="1")
                {
                    if (drpAplicatraslado.SelectedValue=="-1")
                    {
                        //MessageAlert1.MensajeAlert("Seleccione si aplica para traslado.");
                        lstErrors.Text = "<span class=\"text-danger text-bold\">Seleccione si aplica para traslado.</span>";
                        drpAplicatraslado.Focus();
                        return;
                    }  
                    else
                    {
                        if (drpAplicatraslado.SelectedValue == "2" || drpAplicatraslado.SelectedValue == "3")
                        {
                            if (drpEpsAnterior.SelectedValue == "-1")
                            {
                                //MessageAlert1.MensajeAlert("Seleccione la Eps anterior.");
                                lstErrors.Text = "<span class=\"text-danger text-bold\">Seleccione la Eps anterior.</span>";
                                drpEpsAnterior.Focus();
                                return;
                            }
                        }
                    }
                }
            }
        }
        
        

        string sTipoUsuarioMsj = cUsuario.Regimen == "1" ? "Promotor" : "Asesor";
        ctrTitle1.Html =
                        ArmarTexto(Convert.ToInt32(drpTipoAfiliacion.SelectedValue),
                                 sTipoUsuarioMsj);
        Session["MsjCotizanteSP"] = ctrTitle1.Html;

        CargarAnexos();
        #region Codigo anterior
        /*string ext;
        string sResultado;
        string sNameFile;
        string url;
        string RadicadoTmp;
        

       
        if (!FileAfiliado.HasFile)
        {
            MessageAlert1.MensajeAlert("Debe seleccionar un archivo");
            //alert.Visible = true;
        }
        else if (FileAfiliado.PostedFile.ContentLength > 2 * 1024 * 1024)
        {
            MessageAlert1.MensajeAlert("El archivo no debe superar los 2 MB.");
            //alert.Visible = true;
        }
        else
        {
            ext = Path.GetExtension(FileAfiliado.FileName).ToLower();
            if (ext != ".pdf")// && ext != ".jpg" && ext != ".png")
            {
                MessageAlert1.MensajeAlert("Solo se permiten archivos PDF");
                //alert.Visible = true;
            }
            else
            {
                try
                {
                    string RutaBD;

                    OcrApiClient ocrClient = new OcrApiClient(apiUrl);
                    sResultado = ocrClient.ProcesarArchivo(FileAfiliado.PostedFile);

                    if (!string.IsNullOrWhiteSpace(sResultado))
                    {
                        pnlResult.Visible = true;
                        bool ok = ocrClient.ContainsPartialByChunks(sResultado, txtNoDocumento.Text.Trim(),
                                        minRun: 7, digitsOnly: true);
                        //if (ocrClient.ExisteDocumentoOcr(sResultado, txtNoDocumento.Text.Trim()))
                        ok = true;
                        if (ok)
                        {
                            //Generar Numero aleatorio de Radicado
                            RadicadoTmp = GenerarNoFormularioTmp();// rNumero.Next(1, 1000000);
                            Session["RadicadoTmp"] = RadicadoTmp;

                            //Si no existen las carpetas se crean
                            if (!Directory.Exists(RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\"))
                            {
                                DirectoryInfo d = Directory.CreateDirectory(RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\");
                            }

                            sNameFile = txtNoDocumento.Text.Trim() + "_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 3);

                            //Ruta para Base de datos
                            RutaBD = FechaHoy() + "\\" + RadicadoTmp + "\\" + sNameFile + ext;

                            //Para mantenerle a los beneficiarios, las capetas seleccionadas para el cotizante
                            Session["RutaRelativaBD"] = FechaHoy() + "/" + RadicadoTmp;

                            string sPath = RutaFile + "\\" + FechaHoy() + "\\" + RadicadoTmp + "\\" + sNameFile + ext;

                            FileAfiliado.PostedFile.SaveAs(sPath);

                            if (File.Exists(sPath))
                            {
                                dDatosCotizante.BeneficiarioId = txtNoDocumento.Text.Trim();
                                dDatosCotizante.BeneficiarioTipoId = drpTipoDocumentoCot.SelectedValue;
                                dDatosCotizante.RutaArchivos = RutaBD;
                                dDatosCotizante.NoRadicadoTmp = RadicadoTmp;
                                Session["dDatosCotizante"] = dDatosCotizante;

                                //string url = baseUrl+ FechaHoy() +"/DocsExterna/" + sNameFile + ext;
                                url = baseUrl + "img/AFE/" + FechaHoy() + "/" + RadicadoTmp + "/" + sNameFile + ext;

                                btnContinuar.Visible = true;
                                btnCargarAnexos.Visible = btnNuevo.Visible = false;

                                imgCheck.ImageUrl = "~/dist/img/check.png";
                                lnkVerPDF.Visible = true;
                                //lnkVerPDF.Attributes["onclick"] = "mostrarPdfModal('../../Documentos/CC_1.pdf_326f.pdf'); return false;";
                                lnkVerPDF.Attributes["onclick"] = "mostrarDocumento('" + url + "'); return false;";
                                litErrorArchivo.Text = string.Empty;
                            }
                            //btnValidarCotizante.Visible = false;
                            
                        }
                        else
                        {
                            litErrorArchivo.Text = "El archivo no coincide con el cotizante.";
                            btnContinuar.Visible = lnkVerPDF.Visible = false;
                            imgCheck.ImageUrl = "~/dist/img/err.png";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageAlert1.MensajeAlert(ex.Message);
                }
            }
        }*/
        #endregion
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("Start.aspx");
    }

    protected void btnNuevoProceso_Click(object sender, EventArgs e)
    {
        Response.Redirect("Start.aspx");
    }

    protected void drpAplicatraslado_SelectedIndexChanged(object sender, EventArgs e)
    {
        MessageAlert1.Visible = false;
        if (drpAplicatraslado.SelectedValue != "-1")
        {
            if (drpAplicatraslado.SelectedValue == "2" || drpAplicatraslado.SelectedValue == "3")
            {
                rwEpsAnterior.Visible = true;
                if (cDatos.ConsultaEpsXRegimen(Convert.ToInt16(cUsuario.Regimen)))
                {
                    drpEpsAnterior.DataSource = cDatos.DtDatos;
                    drpEpsAnterior.DataTextField = "Descripcion";
                    drpEpsAnterior.DataValueField = "IdEps";
                    drpEpsAnterior.DataBind();
                    drpEpsAnterior.Items.Add(lstCot);
                    drpEpsAnterior.SelectedIndex = drpEpsAnterior.Items.IndexOf(drpEpsAnterior.Items.FindByValue("-1"));
                    Session["Eps"] = cDatos.DtDatos;
                }
            }
            else
                rwEpsAnterior.Visible = false;
        }
    }

    //protected void drpTipoAfiliacion_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (drpTipoAfiliacion.SelectedValue != "-1")
    //    {
    //        if (cUsuario.Regimen == "2")
    //        {
    //            if (drpTipoAfiliacion.SelectedValue == "1" || drpTipoAfiliacion.SelectedValue == "3")
    //                rwFechaNovedad.Visible = true;
    //            else
    //                rwFechaNovedad.Visible = false;
    //        }
    //    }
    //}
}