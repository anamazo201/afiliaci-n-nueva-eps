using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csAFE cLogica = new csAFE();
    //csLogic cLogicaNew = new csLogic();
    protected ListItem lstParentesco = new ListItem("Seleccionar", "-1");
    protected ListItem lstBen = new ListItem("Seleccionar", "-1");
    csUsuario cUsuario = new csUsuario();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            if (Session["Si"] != null)
            {
                if (Session["Si"].ToString() == "1")
                {
                    pnlTieneBenf.Visible = false;
                    pnlDatosBeneficiarios.Visible = true;
                    //pnlDatosBeneficiarios.Visible = true;
                }
                else
                {
                    pnlTieneBenf.Visible = true;
                }
            }
            else
                pnlTieneBenf.Visible = true;

            if (Session["TiposDocumentosAE"] != null)
            {
                drpTipoDocumentoBenf.DataSource = ((DataSet)Session["TiposDocumentosAE"]).Tables[0];
                drpTipoDocumentoBenf.DataTextField = "Descripcion";
                drpTipoDocumentoBenf.DataValueField = "IdTipo";
                drpTipoDocumentoBenf.DataBind();
                drpTipoDocumentoBenf.Items.Add(lstBen);
                drpTipoDocumentoBenf.SelectedIndex = drpTipoDocumentoBenf.Items.IndexOf(drpTipoDocumentoBenf.Items.FindByValue("-1"));
            }


            if (Session["BeneficiariosAE"] != null)
            {
                //grBeneficiarios.DataSource = (DataTable)Session["BeneficiariosAE"];
                //grBeneficiarios.DataBind();
                //pnlGrupoFamiliar.Visible = true;
            }

            /*if (cLogica.ConsultaTiposDocumentos())
            {
                drpTipoDocumentoBenf.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumentoBenf.DataTextField = "Descripcion";
                drpTipoDocumentoBenf.DataValueField = "IdTipo";
                drpTipoDocumentoBenf.DataBind();
                drpTipoDocumentoBenf.Items.Add(lstBen);
                drpTipoDocumentoBenf.SelectedIndex = drpTipoDocumentoBenf.Items.IndexOf(drpTipoDocumentoBenf.Items.FindByValue("-1"));
            }*/

        }
        else
        {
            // Reconstruir los controles desde ViewState
            if (ctrFileUploadDocumentos1.DescripcionesDocumentos != null)
            {
                ctrFileUploadDocumentos1.DescripcionesDocumentos = ctrFileUploadDocumentos1.DescripcionesDocumentos;
            }
        }
    }

    protected void btnSi_Click(object sender, EventArgs e)
    {
        pnlTieneBenf.Visible = false;
        pnlDatosBeneficiarios.Visible = true;
        Session["Si"] = "1";
        Session["BeneficiariosAE"] = null;
    }

    //protected void lnkVerDocumentos_Click(object sender, EventArgs e)
    //{
    //    LinkButton btn = (LinkButton)sender;
    //    string rutas = btn.CommandArgument;

    //    // Guardamos la lista en una propiedad temporal o literal
    //    rptDocumentos.DataSource = (List<string>)Session["rutas"];
    //    rptDocumentos.DataBind();

    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "modalDocs", "$('#modalDocs').modal('show');", true);
    //}

    protected void btnContinuar_Click(object sender, EventArgs e)
    {
        //DatosCotizante dDatosCotizante = (DatosCotizante)Session["dDatosCotizante"];
        //if (dDatosCotizante != null)
        //{
        MessageAlert1.Ocultar();
        
        DataRow Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
        //SI ES INCLUSION Y AUN NO HA INGRESADO BENEFICIARIOS LANZAR ALERTA
        if (Cotizante["TipoAfiliacionBD"].ToString() == "2" && Session["BeneficiariosAE"] == null)
        {
            MessageAlert1.MensajeAlert("Para una inclusión debe agregar beneficiarios.");
        }
        else
        {
            if (Session["BeneficiariosAE"] != null)
            {
                //Pasar los datos de los beneficiarios al objeto del cotizante
                Session["DatosCapturaAE"] = AgregaBeneficiarioGrupoCotizante(
                        (DataTable)Session["DatosCapturaAE"], (DataTable)Session["BeneficiariosAE"]);
            }

            if (Session["DatosCapturaAE"] != null)
            {
                Response.Redirect("wizard.aspx");
            }
        }        
       // }  
    }    
    
    protected void drpParentesco_SelectedIndexChanged(object sender, EventArgs e)
    {
        //string parentesco = drpParentesco.SelectedValue;
        List<string> descripciones = new List<string>();

        /*switch (parentesco.ToLower())
        {
            case "3":
                descripciones.Add("Documento de identificación");
                descripciones.Add("Certificado de nacimiento");               
                break;
            case "4":
                descripciones.Add("Documento de identificación");
                descripciones.Add("Declaración juramentada");
                descripciones.Add("Fotografía reciente");
                break;
            case "conyugue":
                descripciones.Add("Documento de identificación");
                descripciones.Add("Acta de matrimonio");                
                break;
        }
        */
        if (drpParentesco.SelectedValue != "-1")
        {
            if (cLogica.ConsultaDocumentosXParentesco(drpTipoDocumentoBenf.SelectedValue,
                    drpParentesco.SelectedValue, txtFNacimiento.Text.Trim(),cUsuario.Regimen))

            {
                if (cLogica.DsDatos.Tables.Count > 1)
                {
                    if (cLogica.DsDatos.Tables[1].Rows.Count > 0)
                    {
                        //Si es hijos o padres y la edad es mayor a 25 años muestre el Upc
                        if ((drpParentesco.SelectedValue == "3" ||
                                drpParentesco.SelectedValue == "4") &&
                            Convert.ToInt32(cLogica.DsDatos.Tables[1].Rows[0]["anos"].ToString()) > 25)
                            rwUpc.Visible = true;
                        else
                            rwUpc.Visible = false;

                        ctrFileUploadDocumentos1.DescripcionesDocumentos =
                            cLogica.DataTableColumnToStringList(cLogica.DsDatos.Tables[0], "DocumentoASolicitar");
                        //txtFNacimiento.Focus();
                    }
                    else
                    {
                        litErrorArchivo.Text = "<span class=\"text-danger text-bold text-xs\">No existen datos para calcular si aplica o no UPC.</span>";
                    }                    
                }
                else
                {
                    litErrorArchivo.Text = "<span class=\"text-danger text-bold text-xs\">No existen documentos parametrizados para el parentesco seleccionado.</span>";
                }
            }
        }
        else
        {
            litErrorArchivo.Text = "<span class=\"text-danger text-bold text-xs\">Seleccione el parentesco.</span>";
        }
        //lblResultado.Text = "";
    }

    public bool ValidaExtraccionOCRDocPDF(HttpPostedFile archivo, string txtFind)
    {
        if (archivo == null || archivo.ContentLength == 0)
        {
            litErrorArchivo.Text = "<span class='text-danger text-bold'>No se ha recibido un archivo válido.</span>";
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
                    cLogica.InsertarLogOCR(fileName, 1, txtFind, "NO",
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
                            cLogica.InsertarLogOCR(fileName, 2, txtFind, "SI",
                                    Convert.ToInt32(cUsuario.IdAsesor));
                            return true;
                        }
                        else
                        {
                            //LOG
                            cLogica.InsertarLogOCR(fileName, 2, txtFind, "NO",
                                    Convert.ToInt32(cUsuario.IdAsesor));
                        }
                    }
                    else
                    {
                        litErrorArchivo.Text = "<span class=\"text-danger text-bold\">Motor 2: " + ocrClient.ObtenerRespuesta() + "</span>";
                    }
                }
                else
                {
                    //LOG
                    cLogica.InsertarLogOCR(fileName, 1, txtFind, "SI",
                            Convert.ToInt32(cUsuario.IdAsesor));
                    return true;
                }
            }
            else
            {
                litErrorArchivo.Text = "<span class=\"text-danger text-bold\">Motor 1: " + ocrClient.ObtenerRespuesta() + "</span>";
            }
        }
        catch (Exception ex)
        {
            litErrorArchivo.Text = "<span class='text-danger text-bold'>Error general OCR: " +
                         ex.Message + "</span>";
        }
        return false;
    }

    //private bool ValidaDocumentoIdentificacion(HttpPostedFile file)
    //{

    //    string apiUrl = ConfigurationManager.AppSettings["ApiOcrBaseUrl"];
    //    OcrApiClient ocrClient = new OcrApiClient(apiUrl,string.Empty,null);
    //    if (ocrClient.ProcesarArchivo(file))
    //    {
    //        if (!string.IsNullOrWhiteSpace(ocrClient.ObtenerRespuesta()))
    //        {
    //            bool bEstado = ocrClient.ContainsPartialByChunks(ocrClient.ObtenerRespuesta(), txtNoDocumento.Text.Trim(),
    //                        minRun: 7, digitsOnly: true);
    //            bEstado = true;
    //            if (bEstado)
    //            {
    //                return true;
    //            }

    //        }
    //    }        
    //    return false;
    //}

    protected void btnValidarBeneficiario_Click(object sender, EventArgs e)
    {
        bool bEstado = true;

        litErrorArchivo.Text = string.Empty;
        if (txtNoDocumento.Text.Trim() == string.Empty)
        {
            litErrorArchivo.Text = "<span class=\"text-danger text-bold\">El No. de documento está vacio.</span>";
            return;
        }
        else if (drpTipoDocumentoBenf.SelectedValue == "-1")
        {
            litErrorArchivo.Text = "<span class=\"text-danger text-bold\">El tipo de documento está vacio.</span>";
            return;
        }
        else if (txtFNacimiento.Text.Trim() == string.Empty)
        {
            litErrorArchivo.Text = "<span class=\"text-danger text-bold\">La fecha de nacimiento está vacia.</span>";
            return;
        }
        else if (!cLogica.ValidarFormatoFecha(txtFNacimiento.Text))
        {
            litErrorArchivo.Text = "<span class=\"text-danger text-bold\">Fecha de nacimiento incorrecta.</span>";
            return;
        }
        else if (drpParentesco.SelectedValue == "-1")
        {
            litErrorArchivo.Text = "<span class=\"text-danger text-bold\">Seleccione el parentesco.</span>";
            return;
        }
        else if (drpParentesco.SelectedValue == "3" || drpParentesco.SelectedValue == "4")
        {
            if (rwUpc.Visible)
            {
                if (drpUPC.SelectedValue == "-1")
                {
                    litErrorArchivo.Text = "<span class=\"text-danger text-bold\">Seleccione si aplica Upc adicional.</span>";
                    return;
                }

                //Validar valor si aplica
                if (drpUPC.SelectedValue == "Si")
                {
                    if (txtValorUpc.Text.Trim() == string.Empty)
                    {
                        litErrorArchivo.Text = "<span class=\"text-danger text-bold\">El valor de la Upc está vacia</span>";
                        return;
                    }
                    else
                    {
                        if (Convert.ToInt32(txtValorUpc.Text.Trim().Replace(".", "").Replace(",", "")) <= 40000 ||
                                Convert.ToInt32(txtValorUpc.Text.Trim().Replace(".", "").Replace(",", "")) >= 800000)
                        {
                            litErrorArchivo.Text = "<span class=\"text-danger text-bold\">El valor de la Upc es invalido.</span>";
                            return;
                        }
                    }
                }
                else if (drpUPC.SelectedValue == "No")
                {
                    if (drpCategoriaDiscapacidad.SelectedValue == "-1")
                    {
                        litErrorArchivo.Text = "<span class=\"text-danger text-bold\">Seleccione el categoría de la discapacidad.</span>";
                        return;
                    }
                }
            }            
        }
        
        //Validar Beneficiario
        if (cLogica.ValidaAfiliacionBeneficiarioAFE(Convert.ToInt16(drpTipoDocumentoBenf.SelectedValue),
                txtNoDocumento.Text.Trim(), Convert.ToInt16(cUsuario.Regimen)))
        {
            if (cLogica.DsDatos.Tables.Count > 0)
            {
                if (cLogica.DsDatos.Tables[0].Rows[0]["PermiteAfiliacion"].ToString() == "NO")
                {
                    litErrorArchivo.Text = "<span class=\"text-danger text-bold\">" + cLogica.DsDatos.Tables[0].Rows[0]["RtaAfiliacion"].ToString() + " </span>";
                    return;
                }
            }
        }

        try
        {
            string descripcion = string.Empty;
            var archivos = ctrFileUploadDocumentos1.ObtenerArchivos();

            //if (archivos.Count >= 1)
            //Validar que la cantidad de upload pintados sean los mismos agregados (ADD)
            if (ctrFileUploadDocumentos1.DescripcionesDocumentos.Count == archivos.Count)
            {
                List<string> rutas = new List<string>();
                List<string> rutasBD = new List<string>();
                string url;

                foreach (var item in archivos)
                {
                    descripcion = item.Item1;
                    HttpPostedFile archivo = item.Item2;

                    //Validar documento de identificacion del usuario
                    if (descripcion == "Documento de identificación")
                    {
                        bEstado = ValidaExtraccionOCRDocPDF(archivo, txtNoDocumento.Text.Trim());
                        //if (!ValidaDocumentoIdentificacion(archivo))
                        if (!bEstado)
                        {
                            bEstado = false;
                            break;
                        }
                    }
                  
                    string ext = Path.GetExtension(archivo.FileName).ToLower();
                    string sNameFile = txtNoDocumento.Text.Trim() + "_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 3);
                    string RutaFile = ConfigurationManager.AppSettings["RutaFileAFE"].ToString();
                    string sPath = RutaFile + "\\" + Session["RutaRelativaBD"].ToString() + "\\" + sNameFile + ext;
                    string baseUrl = ConfigurationManager.AppSettings["DocsExterna"].ToString();

                    //Si no existen las carpetas se crean
                    if (!Directory.Exists(RutaFile + "\\" + Session["RutaRelativaBD"].ToString() + "\\"))
                    {
                        DirectoryInfo d = Directory.CreateDirectory(RutaFile + "\\" + Session["RutaRelativaBD"].ToString() + "\\");
                    }
                    archivo.SaveAs(sPath);
                    url = baseUrl + "img/AFE/" + Session["RutaRelativaBD"].ToString() + "/" + sNameFile + ext;
                    rutas.Add(url);
                    url = Session["RutaRelativaBD"].ToString() + "/" + sNameFile + ext;
                    rutasBD.Add(url);
                }
                if (bEstado)
                {
                    //lblResultado.Text = "Documentos guardados correctamente.";
                    Session["rutas"] = rutas;
                    Session["rutasBD"] = rutasBD;
                    //pnlGFBeneficiarios.Visible = true;
                    pnlDatosBeneficiarios.Visible = false;

                    ctrGrupoFamiliar1.PintarDatos(drpTipoDocumentoBenf.SelectedItem.Text,
                            txtNoDocumento.Text.Trim(), drpParentesco.SelectedItem.Text,
                            txtFNacimiento.Text.Trim(), drpTipoDocumentoBenf.SelectedValue,
                            drpParentesco.SelectedValue,drpUPC.SelectedValue,
                            txtValorUpc.Text.Trim(),drpCategoriaDiscapacidad.SelectedValue);
                    
                    btnNuevoBeneficiario.Visible = true;
                    //PintarDatos();
                    //txtPApellido.Focus();
                }
                else
                {
                    litErrorArchivo.Text = "<span class=\"text-danger text-bold\">El documento de identificacion adjunto, no coincide con el beneficiario.</span>";
                }
            }
        }
        catch (Exception ex)
        {
            litErrorArchivo.Text = "<span class=\"text-danger text-bold\">" + ex.Message + "</span>";
        }
    }

    protected void btnNo_Click(object sender, EventArgs e)
    {
        btnContinuar_Click(sender,e);
    }

    protected void btnNuevoBeneficiario_Click(object sender, EventArgs e)
    {
        Response.Redirect("benef.aspx");
        //pnlGFBeneficiarios.Visible = pnlGrupoFamiliar.Visible = false;
        //pnlDatosBeneficiarios.Visible = true;
    }

    protected void txtFNacimiento_TextChanged(object sender, EventArgs e)
    {
        csValidation cValida = new csValidation();
        litErrorArchivo.Text = string.Empty;
        if (txtFNacimiento.Text.Trim() != string.Empty)
        {
            if (!cLogica.ValidarFormatoFecha(txtFNacimiento.Text))
            {
                litErrorArchivo.Text = "<span class=\"text-danger text-bold\">Fecha de nacimiento incorrecta.</span>";
                return;
            }
            else if (!cValida.ValidaTiposDocumentosBeneficiario(Convert.ToInt32(drpTipoDocumentoBenf.SelectedValue),
                        txtNoDocumento.Text.Trim(), txtFNacimiento.Text.Trim()))
            {
                litErrorArchivo.Text = "<span class=\"text-danger text-bold\">" + cValida.Mensaje + "</span>";
                txtFNacimiento.Text = string.Empty;
                drpParentesco.SelectedIndex = -1;
                drpParentesco.Items.Clear();
                drpTipoDocumentoBenf.Focus();
                return;
            }

            if (cLogica.ConsultaParentescoXTipoDocumentoFN(drpTipoDocumentoBenf.SelectedValue,
                    txtFNacimiento.Text.Trim()))
            {
                if (cLogica.DtDatos.Rows.Count > 0)
                {
                    drpParentesco.DataSource = cLogica.DtDatos;
                    drpParentesco.DataTextField = "Nombre";
                    drpParentesco.DataValueField = "IdParentesco";
                    drpParentesco.DataBind();
                    drpParentesco.Items.Add(lstParentesco);
                    drpParentesco.SelectedIndex = drpParentesco.Items.IndexOf(drpParentesco.Items.FindByValue("-1"));
                }
                else
                {
                    litErrorArchivo.Text = "<span class=\"text-danger text-bold text-xs\">El tipo de documento no parametrizado o la fecha de nacimiento no concuerda del tipo de documento.</span>";
                }
            }
        }
        else
        {            
            litErrorArchivo.Text = "<span class=\"text-danger text-bold\">La fecha de nacimiento está vacia.</span>";
            return;           
        }
    }

    public void CalculaDiaAnoFInicioConvivencia(string fechaStr, 
            out string textoDiaMes, out string textoAnio)
    {
        if (fechaStr != string.Empty)
        {
            DateTime fecha = DateTime.ParseExact(fechaStr, "dd/MM/yyyy", null);

            // Obtener el mes en español y capitalizar
            string mes = fecha.ToString("MMMM", new CultureInfo("es-ES"));
            mes = char.ToUpper(mes[0]) + mes.Substring(1);

            // Construir los textos
            textoDiaMes = fecha.ToString("dd") + " de " + mes;
            textoAnio = fecha.ToString("yyyy");
        }
        else
        {
            textoDiaMes = string.Empty;
            textoAnio = string.Empty;
        }      
    }

    private DataTable AgregaBeneficiarioGrupoCotizante(DataTable dtAE, DataTable dtBeneficiarios)
    {
        DataRow[] rDatosCot;
        string textoDiaMes;
        string textoAnio;

        if (dtBeneficiarios != null)
        {
            foreach (DataRow dr in dtBeneficiarios.Rows)
            {
                //Validar si el beneficiario existe en le afiliacion electronica
                DataRow[] rDatos = dtAE.Select("BeneficiarioId = '" + dr["BeneficiarioId"].ToString() +
                                    "' And BeneficiarioTipoId = '" + dr["BeneficiarioTipoId"].ToString() +
                                    "' And (TipoBeneficiario ='1' Or TipoBeneficiario ='2')");
                //Sino esta se agrega el beneficiario
                if (rDatos.Length == 0)
                {
                    //Buscar al cotizante
                    rDatosCot = dtAE.Select("TipoBeneficiario = '0'");
                    if (rDatosCot.Length >0)
                    {
                        DataRow rRow;
                        rRow = dtAE.NewRow();
                        rRow["TipoBeneficiario"] = dr["IdParentesco"].ToString() == "1" ||
                                dr["IdParentesco"].ToString() == "2" ? "1":"2";
                        rRow["TrabajadorId"] = rDatosCot[0]["TrabajadorId"].ToString();
                        rRow["TrabajadorTipoId"] = rDatosCot[0]["TrabajadorTipoId"].ToString();
                        rRow["BeneficiarioId"] = dr["BeneficiarioId"].ToString();
                        rRow["BeneficiarioTipoId"] = dr["BeneficiarioTipoId"].ToString();
                        rRow["Nombre1"] = dr["Nombre1"].ToString().ToUpper();
                        rRow["Nombre2"] = dr["Nombre2"].ToString().ToUpper();
                        rRow["Apellido1"] = dr["Apellido1"].ToString().ToUpper();
                        rRow["Apellido2"] = dr["Apellido2"].ToString().ToUpper();
                        rRow["Parentesco"] = dr["Parentesco"].ToString().ToUpper();
                        rRow["FechaNacimiento"] = dr["FechaNacimiento"].ToString();
                        rRow["IdGenero"] = dr["IdGenero"].ToString();
                        rRow["IdGeneroIdent"] = dr["IdGeneroIdent"].ToString();
                        rRow["SexoOtro"] = dr["SexoOtro"].ToString();
                        rRow["IdNacionalidad"] = dr["IdNacionalidad"].ToString();
                        rRow["Nacionalidad"] = dr["Nacionalidad"].ToString();
                        
                        rRow["DptoLugar"] = dr["DptoLugar"].ToString();
                        rRow["DepartamentoLugar"] = dr["DepartamentoLugar"].ToString(); //Nombre
                        rRow["CiudadLugar"] = dr["CiudadLugar"].ToString();
                        rRow["MunicipioLugar"] = dr["MunicipioLugar"].ToString();        //Nombre

                        rRow["IdPais"] = dr["IdPais"].ToString();
                        rRow["Pais"] = dr["Pais"].ToString();
                        rRow["IdParentesco"] = dr["IdParentesco"].ToString();
                        
                        if (dr["IdParentesco"].ToString() =="2") //Compañero
                        {
                            rRow["FInicioConvivencia"] = dr["FInicioConvivencia"].ToString();

                            CalculaDiaAnoFInicioConvivencia(dr["FInicioConvivencia"].ToString(),
                                out textoDiaMes, out textoAnio);
                            rRow["DiaTextoFConvivencia"] = textoDiaMes;
                            rRow["AnoTextoFConvivencia"] = textoAnio;

                            //Si es parentesco 1= conyugue ó 2=compañero
                            rRow["NombreConyuge"] = dr["IdParentesco"].ToString() == "2" ?
                                    dr["Nombre1"].ToString().ToUpper() + " " +
                                    dr["Nombre2"].ToString().ToUpper() + " " +
                                    dr["Apellido1"].ToString().ToUpper() + " " +
                                    dr["Apellido2"].ToString().ToUpper() : string.Empty;

                            rRow["NoDocumentoConyuge"] = dr["BeneficiarioId"].ToString();
                            rRow["TipoDocConyuge"] = dr["NombreBeneficiarioTipoId"].ToString();
                        }

                        //Hijo o padre aplica UPC
                        //if (dr["IdParentesco"].ToString() == "3" || 
                        //        dr["IdParentesco"].ToString() == "4")
                        rRow["AplicaUPC"] = dr["AplicaUPC"].ToString() == "-1" ? string.Empty : dr["AplicaUPC"].ToString();
                        rRow["ValorUpc"] = dr["AplicaUPC"].ToString() == "Si" ? dr["ValorUpc"].ToString().Replace(".", "").Replace(",", ""):string.Empty;
                        rRow["CategoriaUpc"] = dr["AplicaUPC"].ToString() == "No" ? dr["CategoriaUpc"].ToString() : string.Empty;

                        //Validar si marco para actualizar los datos complementarios del cotizante al beneficiario
                        if (dr["ReplicarDC"].ToString().ToUpper() == "NO")
                        {
                            rRow["IdEtnia"] = rDatosCot[0]["IdEtnia"].ToString();
                            rRow["ComunidadIndigena"] = rDatosCot[0]["ComunidadIndigena"].ToString();
                            rRow["Discapacidad"] = rDatosCot[0]["Discapacidad"].ToString();
                            rRow["Categoria"] = rDatosCot[0]["Categoria"].ToString();
                            rRow["Telefono"] = rDatosCot[0]["Telefono"].ToString();
                            rRow["Celular"] = rDatosCot[0]["Celular"].ToString();
                            rRow["Correo"] = rDatosCot[0]["Correo"].ToString();
                            rRow["TieneEncuestaSisben"] = rDatosCot[0]["TieneEncuestaSisben"].ToString();
                            rRow["NivelClasificacionSisben"] = rDatosCot[0]["NivelClasificacionSisben"].ToString();
                            rRow["ClasificacionSisben"] = rDatosCot[0]["ClasificacionSisben"].ToString();
                            rRow["GrupoClasificacionSisben"] = rDatosCot[0]["GrupoClasificacionSisben"].ToString();

                            rRow["IdPoblacionE"] = rDatosCot[0]["IdPoblacionE"].ToString();
                            rRow["CodigoPoblacionE"] = rDatosCot[0]["CodigoPoblacionE"].ToString();
                            rRow["Direccion"] = rDatosCot[0]["Direccion"].ToString();
                            rRow["Dpto"] = rDatosCot[0]["Dpto"].ToString();
                            rRow["DepartamentoContacto"] = rDatosCot[0]["DepartamentoContacto"].ToString();
                            rRow["Ciudad"] = rDatosCot[0]["Ciudad"].ToString();
                            rRow["MunicipioContacto"] = rDatosCot[0]["MunicipioContacto"].ToString();
                            
                            rRow["IdZona"] = rDatosCot[0]["IdZona"].ToString();
                            rRow["LocalidadComuna"] = rDatosCot[0]["LocalidadComuna"].ToString();
                            rRow["IdIps"] = rDatosCot[0]["IdIps"].ToString();
                            rRow["CodigoIps"] = rDatosCot[0]["CodigoIps"].ToString();
                        }
                        else
                        {
                            rRow["IdEtnia"] = dr["IdEtnia"].ToString();
                            rRow["ComunidadIndigena"] = dr["ComunidadIndigena"].ToString();
                            rRow["Discapacidad"] = dr["Discapacidad"].ToString();
                            rRow["Categoria"] = dr["Categoria"].ToString();
                            rRow["Telefono"] = dr["Telefono"].ToString();
                            rRow["Celular"] = dr["Celular"].ToString();
                            rRow["Correo"] = dr["Correo"].ToString();
                            rRow["TieneEncuestaSisben"] = dr["TieneEncuestaSisben"].ToString();
                            rRow["NivelClasificacionSisben"] = dr["NivelClasificacionSisben"].ToString();
                            rRow["ClasificacionSisben"] = dr["ClasificacionSisben"].ToString();
                            rRow["GrupoClasificacionSisben"] = dr["GrupoClasificacionSisben"].ToString();
                            rRow["IdPoblacionE"] = dr["IdPoblacionE"].ToString();
                            rRow["CodigoPoblacionE"] = dr["CodigoPoblacionE"].ToString();
                            
                            rRow["Direccion"] = dr["Direccion"].ToString();
                            rRow["Dpto"] = dr["Dpto"].ToString();
                            rRow["DepartamentoContacto"] = dr["DepartamentoContacto"].ToString();
                            rRow["Ciudad"] = dr["Ciudad"].ToString();
                            rRow["MunicipioContacto"] = dr["MunicipioContacto"].ToString();
                            rRow["IdZona"] = dr["IdZona"].ToString();
                            rRow["LocalidadComuna"] = dr["LocalidadComuna"].ToString();
                            rRow["IdIps"] = dr["IdIps"].ToString();
                            rRow["CodigoIps"] = dr["CodigoIps"].ToString();
                        }
                        rRow["RutaArchivos"] = dr["RutaArchivosBD"].ToString();
                        rRow["ReplicarDC"] = dr["ReplicarDC"].ToString();

                        dtAE.Rows.Add(rRow);
                    }
                }
                else
                {
                    //Aqui cuando hay que actualizar
                }
            }
        }
        return dtAE;
    }

    protected void btnAtras_Click(object sender, EventArgs e)
    {
        Response.Redirect("DatosComplementarios.aspx");
    }

    protected void drpUPC_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpUPC.SelectedValue !="-1")
        {
            if (drpUPC.SelectedValue == "Si")
            {
                rwUpcValor.Visible = true;
                rwCategoriaDiscapacidad.Visible = false;
                txtValorUpc.Focus();
            }
            else if (drpUPC.SelectedValue == "No")
            {
                rwCategoriaDiscapacidad.Visible = true;
                rwUpcValor.Visible = false;
                drpCategoriaDiscapacidad.SelectedIndex = drpCategoriaDiscapacidad.Items.IndexOf(drpCategoriaDiscapacidad.Items.FindByValue("-1"));
                drpCategoriaDiscapacidad.Focus();
            }            
        }
        else
        {
            txtValorUpc.Text = string.Empty;
            rwUpcValor.Visible = rwCategoriaDiscapacidad.Visible = false;
            drpCategoriaDiscapacidad.SelectedIndex = drpCategoriaDiscapacidad.Items.IndexOf(drpCategoriaDiscapacidad.Items.FindByValue("-1"));
        }
    }
}