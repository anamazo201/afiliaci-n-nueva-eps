using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csCaptura cCaptura = new csCaptura();
    protected ListItem lstCot = new ListItem("Seleccionar", "-1");
    protected ListItem lstBen = new ListItem("Seleccionar", "-1");
    protected ListItem lstEmp = new ListItem("Seleccionar", "-1");
    protected ListItem lstParentesco = new ListItem("Seleccionar", "-1");
    protected ListItem lstCotizante = new ListItem("Seleccionar", "-1");

    protected ListItem lstIpsCotizante = new ListItem("Seleccionar", "-1");
    protected ListItem lstIpsBeneficiario = new ListItem("Seleccionar", "-1");
    

    protected ListItem lst = new ListItem("Seleccionar", "-1");
    protected ListItem lst1 = new ListItem("Seleccionar", "-1");
    protected ListItem lst2 = new ListItem("Seleccionar", "-1");

    csLogic cLogica = new csLogic();
    csUsuario cUsuario = new csUsuario();
    csValidation cValida = new csValidation();

    protected ListItem lstEncuesta = new ListItem("Seleccionar", "-1");
    protected ListItem lstEncuestaBen = new ListItem("Seleccionar", "-1");
    protected ListItem lstMunicipio = new ListItem("Seleccionar", "-1");
    protected ListItem lstDpto = new ListItem("Seleccionar", "-1");
    protected ListItem lstDptoBen = new ListItem("Seleccionar", "-1");
    protected ListItem lstDpto1 = new ListItem("Seleccionar", "-1");
    protected ListItem lstNacionalidad = new ListItem("Seleccionar", "-1");
    protected ListItem lstDptoLugar = new ListItem("Seleccionar", "-1");
    protected ListItem lstNacionalidadB = new ListItem("Seleccionar", "-1");
    protected ListItem lstDptoLugarB = new ListItem("Seleccionar", "-1");
    
    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];

        if (!IsPostBack)
        {
            if (cLogica.ConsultaDepartamentosLugar())
            {
               

                lstDptoLugar = new ListItem("Seleccionar", "-1");

                drpDepartamentoLugar.DataSource = cLogica.DtDatos;
                drpDepartamentoLugar.DataTextField = "Nombre";
                drpDepartamentoLugar.DataValueField = "DepartamentoId";
                drpDepartamentoLugar.DataBind();
                drpDepartamentoLugar.Items.Add(lstDptoLugar);
                drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue("-1"));

                drpDepartamentoLugarB.DataSource = cLogica.DtDatos;
                drpDepartamentoLugarB.DataTextField = "Nombre";
                drpDepartamentoLugarB.DataValueField = "DepartamentoId";
                drpDepartamentoLugarB.DataBind();
                drpDepartamentoLugarB.Items.Add(lstDptoLugarB);
                drpDepartamentoLugarB.SelectedIndex = drpDepartamentoLugarB.Items.IndexOf(drpDepartamentoLugarB.Items.FindByValue("-1"));
            }

            if (cLogica.ConsultaDepartamentos())
            {
                lstDpto = new ListItem("Seleccionar", "-1");                               

                drpDepartamento.DataSource = cLogica.DtDatos;
                drpDepartamento.DataTextField = "Nombre";
                drpDepartamento.DataValueField = "DepartamentoId";
                drpDepartamento.DataBind();
                drpDepartamento.Items.Add(lstDpto);
                drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue("-1"));

                lstDptoBen = new ListItem("Seleccionar", "-1");

                drpDepartamentoB.DataSource = cLogica.DtDatos;
                drpDepartamentoB.DataTextField = "Nombre";
                drpDepartamentoB.DataValueField = "DepartamentoId";
                drpDepartamentoB.DataBind();
                drpDepartamentoB.Items.Add(lstDptoBen);
                drpDepartamentoB.SelectedIndex = drpDepartamentoB.Items.IndexOf(drpDepartamentoB.Items.FindByValue("-1"));

                lstDpto1 = new ListItem("Seleccionar", "-1");

                drpDepartamentoEmp.DataSource = cLogica.DtDatos;
                drpDepartamentoEmp.DataTextField = "Nombre";
                drpDepartamentoEmp.DataValueField = "DepartamentoId";
                drpDepartamentoEmp.DataBind();
                drpDepartamentoEmp.Items.Add(lstDpto1);
                drpDepartamentoEmp.SelectedIndex = drpDepartamentoEmp.Items.IndexOf(drpDepartamentoEmp.Items.FindByValue("-1"));
            }

            if (cLogica.ConsultaTiposDocumentos())
            {
                lstCot = new ListItem("Seleccionar", "-1");

                drpTipoDocumentoCot.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumentoCot.DataTextField = "Descripcion";
                drpTipoDocumentoCot.DataValueField = "IdTipo";
                drpTipoDocumentoCot.DataBind();
                drpTipoDocumentoCot.Items.Add(lstCot);
                drpTipoDocumentoCot.SelectedIndex = drpTipoDocumentoCot.Items.IndexOf(drpTipoDocumentoCot.Items.FindByValue("-1"));

                lstBen = new ListItem("Seleccionar", "-1");

                drpTipoDocumentoB.DataSource = cLogica.Ds.Tables[0];
                drpTipoDocumentoB.DataTextField = "Descripcion";
                drpTipoDocumentoB.DataValueField = "IdTipo";
                drpTipoDocumentoB.DataBind();
                drpTipoDocumentoB.Items.Add(lstBen);
                drpTipoDocumentoB.SelectedIndex = drpTipoDocumentoB.Items.IndexOf(drpTipoDocumentoB.Items.FindByValue("-1"));

                lstEmp = new ListItem("Seleccionar", "-1");

                drpTpoDocEmpleador.DataSource = cLogica.Ds.Tables[1];
                drpTpoDocEmpleador.DataTextField = "Descripcion";
                drpTpoDocEmpleador.DataValueField = "IdTipo";
                drpTpoDocEmpleador.DataBind();
                drpTpoDocEmpleador.Items.Add(lstEmp);
                drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue("-1"));
            }

            if (cLogica.ConsultaPoblacionEspecial())
            {
                lst1 = new ListItem("Seleccionar", "-1");

                drpPoblacionEsp.DataSource = cLogica.DtDatos;
                drpPoblacionEsp.DataTextField = "Descripcion";
                drpPoblacionEsp.DataValueField = "IdPoblacionE";
                drpPoblacionEsp.DataBind();
                drpPoblacionEsp.Items.Add(lst1);
                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));

                lst2 = new ListItem("Seleccionar", "-1");

                drpPoblacionEspBen.DataSource = cLogica.DtDatos;
                drpPoblacionEspBen.DataTextField = "Descripcion";
                drpPoblacionEspBen.DataValueField = "IdPoblacionE";
                drpPoblacionEspBen.DataBind();
                drpPoblacionEspBen.Items.Add(lst2);
                drpPoblacionEspBen.SelectedIndex = drpPoblacionEspBen.Items.IndexOf(drpPoblacionEspBen.Items.FindByValue("-1"));
            }

            if (cLogica.ConsultaNacionalidad())
            {
                drpNacionalidadCot.DataSource = cLogica.Ds.Tables[0];
                drpNacionalidadCot.DataTextField = "Pais";
                drpNacionalidadCot.DataValueField = "Id";
                drpNacionalidadCot.DataBind();
                drpNacionalidadCot.Items.Add(lstNacionalidad);
                drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue("-1"));

                drpNacionalidadB.DataSource = cLogica.Ds.Tables[0];
                drpNacionalidadB.DataTextField = "Pais";
                drpNacionalidadB.DataValueField = "Id";
                drpNacionalidadB.DataBind();
                drpNacionalidadB.Items.Add(lstNacionalidadB);
                drpNacionalidadB.SelectedIndex = drpNacionalidadB.Items.IndexOf(drpNacionalidadB.Items.FindByValue("-1"));
            }

            //if (cLogica.ConsultaSisben())
            //{
            //    drpEncuestaSISBEN.DataSource = cLogica.DtDatos;
            //    drpEncuestaSISBEN.DataTextField = "Codigo";
            //    drpEncuestaSISBEN.DataValueField = "IdSisben";
            //    drpEncuestaSISBEN.DataBind();
            //    drpEncuestaSISBEN.Items.Add(lstEncuesta);
            //    drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
            //}

            //if (cLogica.ConsultaParentesco())
            //{
            //    lstParentesco = new ListItem("Seleccionar", "-1");

            //    drpParentesco.DataSource = cLogica.DtDatos;
            //    drpParentesco.DataTextField = "Descripcion";
            //    drpParentesco.DataValueField = "IdParentesco";
            //    drpParentesco.DataBind();
            //    drpParentesco.Items.Add(lstParentesco);
            //    drpParentesco.SelectedIndex = drpParentesco.Items.IndexOf(drpParentesco.Items.FindByValue("-1"));
            //}

            Session["DatosCaptura"] = null;
            Session["Beneficiarios"] = null;

            
            if (Session["Datosformulario"] != null)
            {
                if (((DataSet)Session["Datosformulario"]).Tables[0].Rows.Count > 0)
                {                    
                    drpRegimen.SelectedIndex = drpRegimen.Items.IndexOf(drpRegimen.Items.FindByValue(((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["Regimen"].ToString()));
                    
                    lblNoFormulario.Text = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["NumeroFormulario"].ToString();                    
                    if (((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdCaptura"].ToString() == "1")
                    {                        
                        lblTipoCaptura.Text = "CAPTURA 1";
                        drpTpoDocEmpleador.AutoPostBack = txtDocEmpleador.AutoPostBack = txtNoDocumentoCot.AutoPostBack = true;
                    }                        
                    else if (((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdCaptura"].ToString() == "2")
                    {
                        //Borrar
                        //drpTpoDocEmpleador.AutoPostBack = txtDocEmpleador.AutoPostBack = txtNoDocumentoCot.AutoPostBack = true;

                        lblTipoCaptura.Text = "CAPTURA 2";
                        //Traer datos

                        //Pintar datos
                        if (((DataSet)Session["Datosformulario"]).Tables[1].Rows.Count > 0)
                        {
                            PintarDatosCapturaDos(((DataSet)Session["Datosformulario"]).Tables[1]);
                        }
                        btnConsultaEmpresa.Visible = btnCot.Visible = false;
                    }
                    else
                        lblTipoCaptura.Text = "VALIDADOR";

                    MostrarImagen(((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["Soportes"].ToString());
                }
                drpRegimen_SelectedIndexChanged(null, null);
                if (cUsuario.IdRol == "4")//Validador
                {
                    if (((DataSet)Session["Datosformulario"]).Tables[1].Rows.Count > 0)
                    {
                        lblCp1.Text = "CAPTURA 1";
                        lbl1.Text = "Digitador: " + ((DataSet)Session["Datosformulario"]).Tables[1].Rows[0]["Documento"].ToString() + "-" +
                            ((DataSet)Session["Datosformulario"]).Tables[1].Rows[0]["NombreCompleto"].ToString();

                        lblCp2.Text = "CAPTURA 2";
                        lbl2.Text = "Digitador: " + ((DataSet)Session["Datosformulario"]).Tables[1].Rows[1]["Documento"].ToString() + "-" +
                            ((DataSet)Session["Datosformulario"]).Tables[1].Rows[1]["NombreCompleto"].ToString();
                    }

                    //Diferencias ENtre campos
                    if (((DataSet)Session["Datosformulario"]).Tables[2].Rows.Count > 0)
                    {
                        rwDif.Visible = true;
                        CamposError(((DataSet)Session["Datosformulario"]).Tables[2]);
                        lnkDiferencias.Text = ((DataSet)Session["Datosformulario"]).Tables[2].Rows.Count.ToString();
                        lnkDiferencias.ToolTip = "Cantidad de Diferencias: " + ((DataSet)Session["Datosformulario"]).Tables[2].Rows.Count.ToString();
                        grdDiferencias.DataSource = ((DataSet)Session["Datosformulario"]).Tables[2];
                        grdDiferencias.DataBind();
                    }
                    else
                    {
                        lnkDiferencias.Text = "0";
                        lnkDiferencias.ToolTip = "Cantidad de Diferencias: 0";
                        grdDiferencias.DataSource = null;
                        grdDiferencias.DataBind();

                    }
                    ViewState["c"] = 1;
                    //Pintar datos
                    if (((DataSet)Session["Datosformulario"]).Tables[3].Rows.Count > 0)
                    {                        
                        PintarDatosCaptura(((DataSet)Session["Datosformulario"]).Tables[3]);
                    }

                    //Habilitar Autopostback de aquellos campos que requiere segunda captura
                    txtSApellido.AutoPostBack = txtPApellido.AutoPostBack = txtPNombre.AutoPostBack = txtSNombre.AutoPostBack = txtNoDocumentoCot.AutoPostBack = true;
                    drpSexo.AutoPostBack = /*drpTipoDocumentoCot.AutoPostBack =*/ txtFSolicitud.AutoPostBack = drpRegimen.AutoPostBack = drpTipoCotizante.AutoPostBack = true; // true;
                    txtFNacimiento.AutoPostBack = txtCelular.AutoPostBack = txtComunidadIndigena.AutoPostBack = txtSexoIndent.AutoPostBack = true;// drpEncuestaSISBEN.AutoPostBack = drpPoblacionEsp.AutoPostBack =  true;
                    txtTelefono.AutoPostBack = txtCorreo.AutoPostBack = txtRazonSocial.AutoPostBack= drpTpoDocEmpleador.AutoPostBack = txtDocEmpleador.AutoPostBack = true;
                    txtFIngreso.AutoPostBack = txtSalario.AutoPostBack = drpIps.AutoPostBack = true;// drpIps.AutoPostBack = true;

                    //Beneficiarios
                    txtPApellidoB.AutoPostBack = txtSApellidoB.AutoPostBack = txtLuis.AutoPostBack = txtSexoIndent.AutoPostBack = true;
                    txtPNombreB.AutoPostBack = txtSNombreB.AutoPostBack = true; //drpTipoDocumentoB.AutoPostBack =
                    txtNoDocumentoB.AutoPostBack = drpSexoB.AutoPostBack = txtFNacimientoB.AutoPostBack = drpParentesco.AutoPostBack = true;
                    txtComunidadIndigenaB.AutoPostBack = txtSexoIndentB.AutoPostBack = true;

                    btnConsultaEmpresa.Visible = btnCot.Visible = false;
                }
                else
                {
                    txtSApellido.AutoPostBack = txtPApellido.AutoPostBack = txtPNombre.AutoPostBack = txtSNombre.AutoPostBack = false;/*txtNoDocumentoCot.AutoPostBack = */
                    drpSexo.AutoPostBack = /*drpTipoDocumentoCot.AutoPostBack =*/ txtFSolicitud.AutoPostBack = drpTipoCotizante.AutoPostBack = false;// drpTipoCotizante.AutoPostBack = false;
                    txtFNacimiento.AutoPostBack = txtCelular.AutoPostBack = txtComunidadIndigena.AutoPostBack = txtSexoIndent.AutoPostBack = false; //drpEncuestaSISBEN.AutoPostBack = drpPoblacionEsp.AutoPostBack =  false;
                    txtTelefono.AutoPostBack = txtCorreo.AutoPostBack = txtRazonSocial.AutoPostBack = false;// drpTpoDocEmpleador.AutoPostBack = txtDocEmpleador.AutoPostBack = false;
                    txtFIngreso.AutoPostBack = txtSalario.AutoPostBack = drpIps.AutoPostBack = false;// drpIps.AutoPostBack = false;

                    //Beneficiarios
                    txtPApellidoB.AutoPostBack = txtSApellidoB.AutoPostBack = txtLuis.AutoPostBack = txtSexoIndent.AutoPostBack = false;
                    txtPNombreB.AutoPostBack = txtSNombreB.AutoPostBack = false; //drpTipoDocumentoB.AutoPostBack = 
                    txtNoDocumentoB.AutoPostBack = drpSexoB.AutoPostBack = txtFNacimientoB.AutoPostBack = drpParentesco.AutoPostBack = false;
                    txtComunidadIndigenaB.AutoPostBack = txtSexoIndentB.AutoPostBack = false;
                }
            }
            
            drpRegimen.Enabled = false;
            txtFSolicitud.Focus();
            //MostrarImagen("/RepositorioDestinoCovidSanitas/05102023/C/1912317_700380020_1766558661/1912317_700380020_1766558661.pdf");

        }
    }

    private void ConsultaIPS(Int16 Opc, string CiudadId, Int16 IdRegimen)
    {

        if (cLogica.ConsultaIps(2, CiudadId, IdRegimen))
        {
            if (Opc == 1)
            {
                lstIpsCotizante = new ListItem("Seleccionar", "-1");
                //drpIps.ClearSelection();

                drpIps.DataSource = cLogica.DtDatos;
                drpIps.DataTextField = "Nombre";
                drpIps.DataValueField = "IdIps";
                drpIps.DataBind();
                drpIps.Items.Add(lstIpsCotizante);
                drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue("-1"));
                //drpIps.Focus();
            }
            else if (Opc == 2)//Beneficiario
            {
                lstIpsBeneficiario = new ListItem("Seleccionar", "-1");
                //drpIpsB.ClearSelection();

                drpIpsB.DataSource = cLogica.DtDatos;
                drpIpsB.DataTextField = "Nombre";
                drpIpsB.DataValueField = "IdIps";
                drpIpsB.DataBind();
                drpIpsB.Items.Add(lstIpsBeneficiario);
                drpIpsB.SelectedIndex = drpIpsB.Items.IndexOf(drpIpsB.Items.FindByValue("-1"));
                //drpIpsB.Focus();
            }
        }
    }

    private void MostrarImagen(string sUrl)
    {
        //http://controllerneps.procesosyservicios.net.co/web/viewer.html

        string s = System.Configuration.ConfigurationManager.AppSettings["UrlController"].ToString() + sUrl; //"http://localhost:50659/ControllerViewer/web/viewer.html?file=http://localhost:50659/ControllerViewer" + sUrl;        
        //string s = "http://localhost:56168/web/viewer.html?file=http://localhost:56168/RepositorioDestinoCovidSanitas/05102023/C/1912317_700380020_1766558661/1912317_700380020_1766558661.pdf";
        //string s = "http://controllerneps.procesosyservicios.net.co/web/viewer.html?file=http://controllerneps.procesosyservicios.net.co//img/01112023/Afiliacion/1000272216_1640.pdf";
        ltTable.Text = @"<iframe id='iFrameVideo' width='100%' height='1250px' src='" + s + "'" + "& output = embed></iframe>";
    }

    protected void drpRegimen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpRegimen.SelectedValue != "-1")
        {
            if (cUsuario.IdRol == "4")//Validador
            {
                if (!ValidaErrorControls(drpRegimen, "Tipo Regimen"))
                {
                    drpTipoCotizante.Focus();
                }
                else
                {
                    return;
                }                               
            }
            else
                drpTipoCotizante.Focus();

            if (cCaptura.ConsultaTipoCotizante(drpRegimen.SelectedValue))
            {
                drpTipoCotizante.DataSource = cCaptura.DtDatos;
                drpTipoCotizante.DataTextField = "Descripcion";
                drpTipoCotizante.DataValueField = "IdCotizante";
                drpTipoCotizante.DataBind();
                drpTipoCotizante.Items.Add(lstCotizante);
                drpTipoCotizante.SelectedIndex = drpTipoCotizante.Items.IndexOf(drpTipoCotizante.Items.FindByValue("-1"));
            }
        }
    }

    private void ConsultarCiudad(Int16 Opc, string depto,Int16 IdRegimenBD)
    {
        if (cLogica.ConsultaCiudadDepartamentos(depto, IdRegimenBD)) // Convert.ToInt16(cUsuario.Regimen)))
        {
            if (Opc == 1)
            {
                lstMunicipio = new ListItem("Seleccionar", "-1");
                //drpMunicipio.ClearSelection();

                drpMunicipio.DataSource = cLogica.DtDatos;
                drpMunicipio.DataTextField = "Nombre";
                drpMunicipio.DataValueField = "valor";
                drpMunicipio.DataBind();
                drpMunicipio.Items.Add(lstMunicipio);
                drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
            }
            else if (Opc == 2) //empresa
            {
                lstMunicipio = new ListItem("Seleccionar", "-1");
                //drpMunicipioEmp.ClearSelection();

                drpMunicipioEmp.DataSource = cLogica.DtDatos;
                drpMunicipioEmp.DataTextField = "Nombre";
                drpMunicipioEmp.DataValueField = "valor";
                drpMunicipioEmp.DataBind();
                drpMunicipioEmp.Items.Add(lstMunicipio);
                drpMunicipioEmp.SelectedIndex = drpMunicipioEmp.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
            }
            else if (Opc == 3)// beneficiario
            {
                lstMunicipio = new ListItem("Seleccionar", "-1");

                drpMunicipioB.DataSource = cLogica.DtDatos;
                drpMunicipioB.DataTextField = "Nombre";
                drpMunicipioB.DataValueField = "valor";
                drpMunicipioB.DataBind();
                drpMunicipioB.Items.Add(lstMunicipio);
                drpMunicipioB.SelectedIndex = drpMunicipioB.Items.IndexOf(drpMunicipioB.Items.FindByValue("-1"));
            }
            //else if (Opc == 4)// beneficiario lugar
            //{
            //    lstMunicipio = new ListItem("Seleccionar", "-1");

            //    drpMunicipioLugarB.DataSource = cLogica.DtDatos;
            //    drpMunicipioLugarB.DataTextField = "Nombre";
            //    drpMunicipioLugarB.DataValueField = "valor";
            //    drpMunicipioLugarB.DataBind();
            //    drpMunicipioLugarB.Items.Add(lstMunicipio);
            //    drpMunicipioLugarB.SelectedIndex = drpMunicipioLugarB.Items.IndexOf(drpMunicipioLugarB.Items.FindByValue("-1"));
            //}
        }
        //drpMunicipio.Focus();
    }

    private void ConsultarCiudad(Int16 Opc, string depto)
    {
        if (cLogica.ConsultaCiudadDepartamentos(depto, Convert.ToInt16(drpRegimen.SelectedValue))) // Convert.ToInt16(cUsuario.Regimen)))
        {
            if (Opc == 1)
            {
                lstMunicipio = new ListItem("Seleccionar", "-1");
                //drpMunicipio.ClearSelection();

                drpMunicipio.DataSource = cLogica.DtDatos;
                drpMunicipio.DataTextField = "Nombre";
                drpMunicipio.DataValueField = "valor";
                drpMunicipio.DataBind();
                drpMunicipio.Items.Add(lstMunicipio);
                drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
            }
            else if (Opc == 2) //empresa
            {
                lstMunicipio = new ListItem("Seleccionar", "-1");
                //drpMunicipioEmp.ClearSelection();

                drpMunicipioEmp.DataSource = cLogica.DtDatos;
                drpMunicipioEmp.DataTextField = "Nombre";
                drpMunicipioEmp.DataValueField = "valor";
                drpMunicipioEmp.DataBind();
                drpMunicipioEmp.Items.Add(lstMunicipio);
                drpMunicipioEmp.SelectedIndex = drpMunicipioEmp.Items.IndexOf(drpMunicipio.Items.FindByValue("-1"));
            }
            else if (Opc == 3)// beneficiario
            {
                lstMunicipio = new ListItem("Seleccionar", "-1");
                //drpMunicipioB.ClearSelection();

                drpMunicipioB.DataSource = cLogica.DtDatos;
                drpMunicipioB.DataTextField = "Nombre";
                drpMunicipioB.DataValueField = "valor";
                drpMunicipioB.DataBind();
                drpMunicipioB.Items.Add(lstMunicipio);
                drpMunicipioB.SelectedIndex = drpMunicipioB.Items.IndexOf(drpMunicipioB.Items.FindByValue("-1"));
            }
            //else if (Opc == 4)// Municipio Lugar
            //{
            //    lstMunicipio = new ListItem("Seleccionar", "-1");
            //    //drpMunicipioB.ClearSelection();

            //    drpMunicipioLugar.DataSource = cLogica.DtDatos;
            //    drpMunicipioLugar.DataTextField = "Nombre";
            //    drpMunicipioLugar.DataValueField = "valor";
            //    drpMunicipioLugar.DataBind();
            //    drpMunicipioLugar.Items.Add(lstMunicipio);
            //    drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue("-1"));
            //}
            //else if (Opc == 5)// Municipio Lugar Beneficiario
            //{
            //    lstMunicipio = new ListItem("Seleccionar", "-1");
            //    //drpMunicipioB.ClearSelection();

            //    drpMunicipioLugarB.DataSource = cLogica.DtDatos;
            //    drpMunicipioLugarB.DataTextField = "Nombre";
            //    drpMunicipioLugarB.DataValueField = "valor";
            //    drpMunicipioLugarB.DataBind();
            //    drpMunicipioLugarB.Items.Add(lstMunicipio);
            //    drpMunicipioLugarB.SelectedIndex = drpMunicipioLugarB.Items.IndexOf(drpMunicipioLugarB.Items.FindByValue("-1"));
            //}
        }
        //drpMunicipio.Focus();
    }

    private void ConsultarCiudadLugar(Int16 Opc, string depto)
    {
        if (cLogica.ConsultaCiudadDepartamentosLugar(depto)) // Convert.ToInt16(cUsuario.Regimen)))
        {            
            if (Opc == 4)// Municipio Lugar
            {
                lstMunicipio = new ListItem("Seleccionar", "-1");
                //drpMunicipioB.ClearSelection();

                drpMunicipioLugar.DataSource = cLogica.DtDatos;
                drpMunicipioLugar.DataTextField = "Nombre";
                drpMunicipioLugar.DataValueField = "valor";
                drpMunicipioLugar.DataBind();
                drpMunicipioLugar.Items.Add(lstMunicipio);
                drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue("-1"));
            }
            else if (Opc == 5)// Municipio Lugar Beneficiario
            {
                lstMunicipio = new ListItem("Seleccionar", "-1");
                //drpMunicipioB.ClearSelection();

                drpMunicipioLugarB.DataSource = cLogica.DtDatos;
                drpMunicipioLugarB.DataTextField = "Nombre";
                drpMunicipioLugarB.DataValueField = "valor";
                drpMunicipioLugarB.DataBind();
                drpMunicipioLugarB.Items.Add(lstMunicipio);
                drpMunicipioLugarB.SelectedIndex = drpMunicipioLugarB.Items.IndexOf(drpMunicipioLugarB.Items.FindByValue("-1"));
            }
        }
        //drpMunicipio.Focus();
    }

    protected void drpDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (!ValidaErrorControls(drpDepartamento, "Dpto"))
            {
                drpMunicipio.Focus();
            }
            else
            {
                return;
            }
        }
        else
            drpMunicipio.Focus();
        ConsultarCiudad(1, drpDepartamento.SelectedValue);
    }

    protected void drpMunicipio_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpMunicipio.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpMunicipio, "Municipio"))
                {
                    ConsultaIPS(1, drpMunicipio.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));// Convert.ToInt16(cUsuario.Regimen));
                    drpZona.Focus();
                }
            }
        }
        else
        {
            if (drpMunicipio.SelectedValue != "-1")
            {
                ConsultaIPS(1, drpMunicipio.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));// Convert.ToInt16(cUsuario.Regimen));
                drpZona.Focus();
            }
        }        
    }

    private DataTable CotizanteCabeza(DataTable dtCotizante)
    {
       
        if (dtCotizante == null)
        {
            DataTable dt = cCaptura.DatosCaptura();

            DataRow rRow;
            rRow = dt.NewRow();

            rRow["IdProduccion"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdProduccion"].ToString();
            rRow["IdAsignacion"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdAsignacion"].ToString();
            rRow["IdCaptura"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdCaptura"].ToString();

            rRow["FechaSolicitud"] = txtFSolicitud.Text;
            rRow["TipoRegimen"] = drpRegimen.SelectedValue;
            rRow["TipoCotizante"] = drpTipoCotizante.SelectedValue;

            rRow["TipoBeneficiario"] = "0";
            rRow["TrabajadorId"] = txtNoDocumentoCot.Text.Trim();
            rRow["TrabajadorTipoId"] = drpTipoDocumentoCot.SelectedValue;
            rRow["BeneficiarioId"] = txtNoDocumentoCot.Text.Trim();
            rRow["BeneficiarioTipoId"] = drpTipoDocumentoCot.SelectedValue;
            rRow["Nombre1"] = txtPNombre.Text.Trim().ToUpper();
            rRow["Nombre2"] = txtSNombre.Text.Trim().ToUpper();
            rRow["Apellido1"] = txtPApellido.Text.Trim().ToUpper();
            rRow["Apellido2"] = txtSApellido.Text.Trim().ToUpper();
            rRow["FechaNacimiento"] = txtFNacimiento.Text.Trim();
            rRow["IdGenero"] = drpSexo.SelectedValue;
            rRow["IdSisben"] = drpEncuestaSISBEN.SelectedValue;
            rRow["IdPoblacionE"] = drpPoblacionEsp.SelectedValue;
            rRow["Direccion"] = txtLuis.Text.Trim().ToUpper();
            rRow["Dpto"] = drpDepartamento.SelectedValue;
            rRow["Ciudad"] = drpMunicipio.SelectedValue;
            rRow["IdZona"] = drpZona.SelectedValue;
            rRow["Telefono"] = txtTelefono.Text.Trim();
            rRow["Celular"] = txtCelular.Text.Trim();
            rRow["Correo"] = txtCorreo.Text.Trim();
            rRow["IdIps"] = drpIps.SelectedValue;

            //Nuevos campos
            //rRow["TipoAfiliado"] = drpSexoIdenti.SelectedValue;
            rRow["IdGeneroIdent"] = drpSexoIdenti.SelectedValue;
            rRow["SexoOtro"] = drpSexoIdenti.SelectedValue != "5" ? "": txtSexoIndent.Text.Trim().ToUpper();
            rRow["IdNacionalidad"] = drpNacionalidadCot.SelectedValue;
            rRow["DptoLugar"] = drpDepartamentoLugar.SelectedValue;
            rRow["CiudadLugar"] = drpDepartamentoLugar.SelectedValue == "-1"? "-1" : drpMunicipioLugar.SelectedValue;
            rRow["IdEtnia"] = drpEtniaCot.SelectedValue;
            rRow["ComunidadIndigena"] = drpEtniaCot.SelectedValue != "1" ? string.Empty : txtComunidadIndigena.Text.Trim().ToUpper();
            rRow["Discapacidad"] = drpDiscapacidadCot.SelectedValue;
            rRow["Categoria"] = drpDiscapacidadCot.SelectedValue == "2" ? "-1" : drpCategoriaCot.SelectedValue;
            dt.Rows.Add(rRow);
            return dt;
        }
        else
        {
            foreach (DataRow rRow in dtCotizante.Rows)
            {

                rRow["IdProduccion"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdProduccion"].ToString();
                rRow["IdAsignacion"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdAsignacion"].ToString();
                rRow["IdCaptura"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdCaptura"].ToString();

                rRow["FechaSolicitud"] = txtFSolicitud.Text;
                rRow["TipoRegimen"] = drpRegimen.SelectedValue;
                rRow["TipoCotizante"] = drpTipoCotizante.SelectedValue;

                rRow["TipoBeneficiario"] = "0";
                rRow["TrabajadorId"] = txtNoDocumentoCot.Text.Trim();
                rRow["TrabajadorTipoId"] = drpTipoDocumentoCot.SelectedValue;
                rRow["BeneficiarioId"] = txtNoDocumentoCot.Text.Trim();
                rRow["BeneficiarioTipoId"] = drpTipoDocumentoCot.SelectedValue;
                //rRow["Nombre1"] = txtPApellido.Text.Trim().ToUpper();
                //rRow["Nombre2"] = txtSApellido.Text.Trim().ToUpper();
                //rRow["Apellido1"] = txtPNombre.Text.Trim().ToUpper();
                //rRow["Apellido2"] = txtSNombre.Text.Trim().ToUpper();
                rRow["Nombre1"] = txtPNombre.Text.Trim().ToUpper();
                rRow["Nombre2"] = txtSNombre.Text.Trim().ToUpper();
                rRow["Apellido1"] = txtPApellido.Text.Trim().ToUpper();
                rRow["Apellido2"] = txtSApellido.Text.Trim().ToUpper();
                rRow["FechaNacimiento"] = txtFNacimiento.Text.Trim();
                rRow["IdGenero"] = drpSexo.SelectedValue;
                rRow["IdSisben"] = drpEncuestaSISBEN.SelectedValue;
                rRow["IdPoblacionE"] = drpPoblacionEsp.SelectedValue;
                rRow["Direccion"] = txtLuis.Text.Trim().Replace(",", "");
                rRow["Dpto"] = drpDepartamento.SelectedValue;
                rRow["Ciudad"] = drpMunicipio.SelectedValue;
                rRow["IdZona"] = drpZona.SelectedValue;
                rRow["Telefono"] = txtTelefono.Text.Trim();
                rRow["Celular"] = txtCelular.Text.Trim();
                rRow["Correo"] = txtCorreo.Text.Trim();
                rRow["IdIps"] = drpIps.SelectedValue;

                //Nuevos campos
                rRow["IdGeneroIdent"] = drpSexoIdenti.SelectedValue;
                rRow["SexoOtro"] = drpSexoIdenti.SelectedValue != "5" ? "" : txtSexoIndent.Text.Trim().ToUpper();
                rRow["IdNacionalidad"] = drpNacionalidadCot.SelectedValue;
                rRow["DptoLugar"] = drpDepartamentoLugar.SelectedValue;
                rRow["CiudadLugar"] = drpDepartamentoLugar.SelectedValue == "-1" ? "-1" : drpMunicipioLugar.SelectedValue;
                rRow["IdEtnia"] = drpEtniaCot.SelectedValue;
                rRow["ComunidadIndigena"] = drpEtniaCot.SelectedValue != "1" ? string.Empty : txtComunidadIndigena.Text.Trim().ToUpper();
                rRow["Discapacidad"] = drpDiscapacidadCot.SelectedValue;
                rRow["Categoria"] = drpDiscapacidadCot.SelectedValue == "2" ? "-1" : drpCategoriaCot.SelectedValue;
            }
        }
        return dtCotizante;
    }

    private DataTable EmpresaBeneficiarios(DataTable dt, DataTable dtBeneficiarios)
    {
        if (dtBeneficiarios != null)
        {            
            foreach (DataRow dr in dtBeneficiarios.Rows)
            {
                DataRow[] rDatos = dt.Select("BeneficiarioId = '" + dr["BeneficiarioId"].ToString() +
                                    "' And BeneficiarioTipoId = '" + dr["BeneficiarioTipoId"].ToString() +
                                    "' And TipoBeneficiario = '1'");

                //Sino esta se agrega el beneficiario
                if (rDatos.Length == 0)
                {
                    DataRow rRow;
                    rRow = dt.NewRow();

                    rRow["IdProduccion"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdProduccion"].ToString();
                    rRow["IdAsignacion"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdAsignacion"].ToString();
                    rRow["IdCaptura"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdCaptura"].ToString();

                    rRow["FechaSolicitud"] = txtFSolicitud.Text;
                    rRow["TipoRegimen"] = drpRegimen.SelectedValue;
                    rRow["TipoCotizante"] = drpTipoCotizante.SelectedValue;

                    rRow["TipoBeneficiario"] = "1";
                    rRow["TrabajadorId"] = txtNoDocumentoCot.Text.Trim();
                    rRow["TrabajadorTipoId"] = drpTipoDocumentoCot.SelectedValue;
                    rRow["BeneficiarioId"] = dr["BeneficiarioId"].ToString();
                    rRow["BeneficiarioTipoId"] = dr["BeneficiarioTipoId"].ToString();
                    rRow["Nombre1"] = dr["Nombre1"].ToString();
                    rRow["Nombre2"] = dr["Nombre2"].ToString();
                    rRow["Apellido1"] = dr["Apellido1"].ToString();
                    rRow["Apellido2"] = dr["Apellido2"].ToString();
                    rRow["IdParentesco"] = dr["IdParentesco"].ToString();
                    rRow["IdGenero"] = dr["IdGenero"].ToString();
                    rRow["FechaNacimiento"] = dr["FechaNacimiento"].ToString();
                    rRow["Dpto"] = dr["Dpto"].ToString();
                    rRow["Ciudad"] = dr["Ciudad"].ToString();
                    rRow["IdIps"] = dr["IdIps"].ToString();
                    //Estos 2 campos del cotizante replicarlos en el beneficiario
                    rRow["Direccion"] = txtLuis.Text.Trim().ToUpper();                    
                    rRow["Telefono"] = txtTelefono.Text.Trim();
                    rRow["IdSisben"] = dr["IdSisben"].ToString(); // drpEncuestaSISBENBen.SelectedValue;
                    rRow["IdPoblacionE"] = dr["IdPoblacionE"].ToString();  //drpPoblacionEspBen.SelectedValue;

                    rRow["IdGeneroIdent"] = dr["IdGeneroIdent"].ToString();
                    rRow["SexoOtro"] = dr["SexoOtro"].ToString();
                    rRow["IdNacionalidad"] = dr["IdNacionalidad"].ToString();
                    rRow["DptoLugar"] = dr["DptoLugar"].ToString();
                    rRow["CiudadLugar"] = dr["CiudadLugar"].ToString();
                    rRow["IdEtnia"] = dr["IdEtnia"].ToString();
                    rRow["ComunidadIndigena"] = dr["ComunidadIndigena"].ToString();
                    rRow["Discapacidad"] = dr["Discapacidad"].ToString();
                    rRow["Categoria"] = dr["Categoria"].ToString();

                    dt.Rows.Add(rRow);
                }                
            }
        }

        //Agregarle a todos los registros los datos de empresa
        foreach (DataRow rRow in dt.Rows)
        {
            rRow["RazonSocial"] = txtRazonSocial.Text.Trim().ToUpper();
            rRow["EmpleadorId"] = txtDocEmpleador.Text.Trim();
            rRow["EmpleadorTipoId"] = drpTpoDocEmpleador.SelectedValue;
            //rRow["BeneficiarioId"] = txtNoDocumentoCot.Text.Trim();
            //rRow["BeneficiarioTipoId"] = drpTipoDocumentoCot.SelectedValue;
            rRow["DireccionEmpresa"] = txtDireEmpleador.Text.Trim().ToUpper().Replace(",", "");
            rRow["DptoEmpresa"] = drpDepartamentoEmp.SelectedValue;
            rRow["CiudadEmpresa"] = drpMunicipioEmp.SelectedValue;
            rRow["CelularEmpresa"] = txtCelularEmp.Text.Trim();
            rRow["TelefonoEmpresa"] = txtTelefonoEmp.Text.Trim();
            rRow["CorreoEmpresa"] = txtCorreoEmp.Text.Trim();
            rRow["FechaIngreso"] = txtFIngreso.Text.Trim();
            rRow["IdOcupacion"] = IdOcupacion.Text.Trim();
            rRow["Salario"] = txtSalario.Text.Trim().Replace(".", "");
        }

        return dt;
    }

    protected void btnDatosEmpBenef_Click(object sender, EventArgs e)
    {
        lblDatosComplementarios.Text = string.Empty;
        //if (!cValida.CalcularEdadXTipoDocumento(Convert.ToInt32(drpTipoDocumentoCot.SelectedValue), txtFNacimiento.Text))
        //{
        //    lblDatosComplementarios.Text = cValida.Mensaje;
        //    return;
        //}


        if (!cValida.Correo(txtCorreo.Text))
        {
            lblDatosComplementarios.Text = cValida.Mensaje;
            return;
        }

        if (!cValida.Telefono(txtTelefono.Text.Trim(),cUsuario.vTelefono))
        {
            lblDatosComplementarios.Text = cValida.Mensaje;
            return;
        }

        if (!cValida.Celular(txtCelular.Text.Trim(),cUsuario.vCelular))
        {
            lblDatosComplementarios.Text = cValida.Mensaje;
            return;
        }

        if (!cValida.DocumentoBeneficiario(Convert.ToInt32(drpTipoDocumentoCot.SelectedValue), txtNoDocumentoCot.Text.Trim()))
        {
            lblDatosComplementarios.Text = cValida.Mensaje;
            return;
        }

        if (!cValida.ValidaTiposDocumentosBeneficiario(Convert.ToInt32(drpTipoDocumentoCot.SelectedValue), 
                        txtNoDocumentoCot.Text.Trim(),txtFNacimiento.Text.Trim()))
        {
            lblDatosComplementarios.Text = cValida.Mensaje;
            return;
        }

        if (txtFSolicitud.Text.Trim() == string.Empty)
        {
            lblDatosComplementarios.Text = "La fecha de la solicitud está vacia.";
            return;
        }

        if (txtPNombre.Text.Trim().Length < 3)
        {
            lblDatosComplementarios.Text = "La cantidad de caracteres del primer nombre es incorrecto.";
            return;
        }

        if (txtPApellido.Text.Trim().Length < 3)
        {
            lblDatosComplementarios.Text = "La cantidad de caracteres del primer apellido es incorrecto.";
            return;
        }

        //Direccion
        if (txtLuis.Text.Trim() == string.Empty)
        {
            lblDatosComplementarios.Text = "La dirección esta vacia.";
            return;
        }
        //PS-PT-SC
        //if (drpTipoDocumentoCot.SelectedValue != "7" || drpTipoDocumentoCot.SelectedValue != "8"
        //        && drpTipoDocumentoCot.SelectedValue != "10")
        //{
        //    drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue("48"));
        //    drpNacionalidadCot_SelectedIndexChanged(sender, e);
        //}
        //else
        //{

        //}
        //Si la nacionalidad es Colombiana, validar que el departamento y municipio de lugar no esten vacias
        if (drpNacionalidadCot.SelectedValue == "48") //Colombia
        {
            if (drpDepartamentoLugar.SelectedValue=="-1")
            {
                lblDatosComplementarios.Text = "Seleccione el departamento Lugar.";
                return;
            }
            if (drpMunicipioLugar.SelectedValue == "-1")
            {
                lblDatosComplementarios.Text = "Seleccione el municipio Lugar.";
                return;
            }
        }
        if (drpRegimen.SelectedValue == "1")    //Subsidiado
        {
            if (drpEncuestaSISBEN.SelectedValue == "-1" && drpPoblacionEsp.SelectedValue == "-1")
            {
                lblDatosComplementarios.Text = "Seleccione la clasificación Sisben o la población especial.";
                return;
            }
        }
        //else
        //{
        //    if (drpTipoDocumentoCot.SelectedValue != "7" && drpTipoDocumentoCot.SelectedValue != "8"
        //        && drpTipoDocumentoCot.SelectedValue != "10")
        //    {

        //    }
        //}
        if (Session["DatosCaptura"] == null)
            Session["DatosCaptura"] = CotizanteCabeza(null);
        else
            Session["DatosCaptura"] = CotizanteCabeza((DataTable)Session["DatosCaptura"]);

        pn1.Visible = pnlEncabezado.Visible = false;
        pnl2.Visible = true;
        if (rwEmpresa.Visible)
            txtRazonSocial.Focus();
        else
            txtPApellidoB.Focus();
    }

    protected void btnDatosBasicos_Click(object sender, EventArgs e)
    {        
        pn1.Visible = true;
        pnl2.Visible = pnlEncabezado.Visible = false;
        txtPApellido.Focus();

        //Borrar
        //pnl2.Visible = rwEmpresa.Visible = true;
    }

    public void LlenarBeneficiarios(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataTable dtBen = EstructuraBeneficiarios();
            DataRow dr;

            for (int i = 0; i <= dt.Rows.Count - 1; i++)
            {
                //DataRow[] rDatos = dt.Select("TipoBeneficiario = 2");
                if (dt.Rows[i]["TipoBeneficiario"].ToString() == "1")
                //if (rDatos.Length > 0)
                {
                    dr = dtBen.NewRow();
                    dr["BeneficiarioTipoId"] = dt.Rows[i]["BeneficiarioTipoId"].ToString();
                    dr["BeneficiarioId"] = dt.Rows[i]["BeneficiarioId"].ToString();
                    dr["NombreBeneficiarioTipoId"] = dt.Rows[i]["NombreTipoDocumento"].ToString();
                    dr["Nombre1"] = dt.Rows[i]["Nombre1"].ToString();
                    dr["Nombre2"] = dt.Rows[i]["Nombre2"].ToString();
                    dr["Apellido1"] = dt.Rows[i]["Apellido1"].ToString();
                    dr["Apellido2"] = dt.Rows[i]["Apellido2"].ToString();
                    dr["IdParentesco"] = dt.Rows[i]["IdParentesco"].ToString();
                    dr["Parentesco"] = dt.Rows[i]["Parentesco"].ToString();
                    dr["IdGenero"] = dt.Rows[i]["IdGenero"].ToString();
                    dr["FechaNacimiento"] = dt.Rows[i]["FechaNacimiento"].ToString();
                    dr["Dpto"] = dt.Rows[i]["Dpto"].ToString();
                    dr["Ciudad"] = dt.Rows[i]["Ciudad"].ToString();
                    dr["IdIps"] = dt.Rows[i]["IdIps"].ToString();
                    dr["NombreCompleto"] = dt.Rows[i]["Nombre1"].ToString() + " " + dt.Rows[i]["Nombre2"].ToString();
                    dr["ApellidoCompleto"] = dt.Rows[i]["Apellido1"].ToString() + " " + dt.Rows[i]["Apellido2"].ToString();
                    dr["IdSisben"] = dt.Rows[i]["IdSisben"].ToString();
                    dr["IdPoblacionE"] = dt.Rows[i]["IdPoblacionE"].ToString();

                    dr["IdGeneroIdent"] = dt.Rows[i]["IdGeneroIdent"].ToString();
                    dr["SexoOtro"] = dt.Rows[i]["SexoOtro"].ToString();
                    dr["IdNacionalidad"] = dt.Rows[i]["IdNacionalidad"].ToString();
                    dr["DptoLugar"] = dt.Rows[i]["DptoLugar"].ToString();
                    dr["CiudadLugar"] = dt.Rows[i]["CiudadLugar"].ToString();
                    dr["IdEtnia"] = dt.Rows[i]["IdEtnia"].ToString();
                    dr["ComunidadIndigena"] = dt.Rows[i]["ComunidadIndigena"].ToString();
                    dr["Discapacidad"] = dt.Rows[i]["Discapacidad"].ToString();
                    dr["Categoria"] = dt.Rows[i]["Categoria"].ToString();

                    dtBen.Rows.Add(dr);
                }
            }
            
            if (dtBen.Rows.Count > 0)
            {
                Session["Beneficiarios"] = dtBen;
                grBeneficiarios.DataSource = dtBen;
                grBeneficiarios.DataBind();
                txtCantBeneficiarios.Text = string.Empty;// dtBen.Rows.Count.ToString();
            }
            else
            {
                grBeneficiarios.DataSource = null;
                grBeneficiarios.DataBind();
                Session["Beneficiarios"] = null;
                txtCantBeneficiarios.Text = string.Empty; ;
            }            
        }
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        lblmensajeInicio.Text = string.Empty;
        if (txtFSolicitud.Text.Trim() != string.Empty)
        {
            if (!cCaptura.FechaFuturaCaptura(txtFSolicitud.Text.Trim(), 1))
            {
                lblmensajeInicio.Text = "La fecha de solicitud es mayor a la fecha actual.";
                return;
            }

            lblFechaSolicitud.Text = txtFSolicitud.Text;
            lblTipoRegimen.Text = drpRegimen.SelectedItem.Text;
            lblTipoCotizante.Text = drpTipoCotizante.SelectedItem.Text;

            pn1.Visible = true;
            pnl2.Visible = pnlEncabezado.Visible = false;
            Label1.Text = string.Empty;

            rwEmpresa.Visible = rwTitleEmpresa.Visible = true;

            

            if (drpRegimen.SelectedValue == "2") //Contributivo
            {
                drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));

                drpEncuestaSISBENBen.SelectedIndex = drpEncuestaSISBENBen.Items.IndexOf(drpEncuestaSISBENBen.Items.FindByValue("-1"));
                drpPoblacionEspBen.SelectedIndex = drpPoblacionEspBen.Items.IndexOf(drpPoblacionEspBen.Items.FindByValue("-1"));

                drpEncuestaSISBEN.Enabled = drpPoblacionEsp.Enabled = false;
                drpEncuestaSISBENBen.Enabled = drpPoblacionEspBen.Enabled = false;

                if (drpTipoCotizante.SelectedValue == "1")  //Independiente
                    rwEmpresa.Visible = rwTitleEmpresa.Visible = false;
            }
            else if (drpRegimen.SelectedValue == "1")       //Subsidiado
            {
                rwEmpresa.Visible = rwTitleEmpresa.Visible = false;

                if (drpTipoCotizante.SelectedValue == "6")  //Afiliación subsidiada
                {
                    drpEncuestaSISBEN.Enabled = drpEncuestaSISBENBen.Enabled = true;
                }
                else if (drpTipoCotizante.SelectedValue == "5")  //Independiente contribucion solidiaria
                {
                    drpPoblacionEsp.Enabled = drpPoblacionEspBen.Enabled = false;
                    drpEncuestaSISBEN.Enabled = drpEncuestaSISBENBen.Enabled= true;
                }
            }

            //Borrar
            //pnl2.Visible = rwEmpresa.Visible = true;

            drpTipoDocumentoCot.Focus();
        }
        else
        {
            lblmensajeInicio.Text = "La fecha de solicitud esta vacia.";
        }
    }

    private DataTable EstructuraBeneficiarios()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("BeneficiarioId", typeof(string));
        dt.Columns.Add("BeneficiarioTipoId", typeof(string));
        dt.Columns.Add("NombreBeneficiarioTipoId", typeof(string));
        dt.Columns.Add("Nombre1", typeof(string));
        dt.Columns.Add("Nombre2", typeof(string));
        dt.Columns.Add("Apellido1", typeof(string));
        dt.Columns.Add("Apellido2", typeof(string));
        dt.Columns.Add("IdParentesco", typeof(string));
        dt.Columns.Add("Parentesco", typeof(string));
        dt.Columns.Add("IdGenero", typeof(string));
        dt.Columns.Add("FechaNacimiento", typeof(string));
        dt.Columns.Add("Dpto", typeof(string));
        dt.Columns.Add("Ciudad", typeof(string));
        dt.Columns.Add("IdIps", typeof(string));
        dt.Columns.Add("NombreCompleto", typeof(string));
        dt.Columns.Add("ApellidoCompleto", typeof(string));
        dt.Columns.Add("IdSisben", typeof(string));
        dt.Columns.Add("IdPoblacionE", typeof(string));

       dt.Columns.Add("IdGeneroIdent", typeof(string));
       dt.Columns.Add("SexoOtro", typeof(string));
       dt.Columns.Add("IdNacionalidad", typeof(string));
       dt.Columns.Add("DptoLugar", typeof(string));
       dt.Columns.Add("CiudadLugar", typeof(string));
       dt.Columns.Add("IdEtnia", typeof(string));
       dt.Columns.Add("ComunidadIndigena", typeof(string));
       dt.Columns.Add("Discapacidad", typeof(string));
       dt.Columns.Add("Categoria", typeof(string));

        return dt;
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        DataTable dt = EstructuraBeneficiarios();
        DataRow dr;
        bool bExiste = false;
        csValidation ValidaCampos = new csValidation();
        lblMensaje.Text = string.Empty;

        if (txtCantBeneficiarios.Text != string.Empty)
        {
            if (txtNoDocumentoCot.Text.Trim() == txtNoDocumentoB.Text.Trim())
            {
                lblMensaje.Text = "El no. de documento del beneficiario no puede ser igual al del Cabeza de grupo.";
                return;
            }

            if (txtPNombreB.Text.Trim().Length < 3)
            {
                lblMensaje.Text = "La cantidad de caracteres del primer nombre es incorrecto.";
                return;
            }

            if (txtPApellidoB.Text.Trim().Length < 3)
            {
                lblMensaje.Text = "La cantidad de caracteres del primer apellido es incorrecto.";
                return;
            }

            if (drpRegimen.SelectedValue == "1")    //Subsidiado
            {
                if (drpEncuestaSISBENBen.SelectedValue == "-1" && drpPoblacionEspBen.SelectedValue == "-1")
                {
                    lblMensaje.Text = "Seleccione la clasificación Sisben.";
                    return;
                }
            }
            
            if (Convert.ToInt32(txtCantBeneficiarios.Text) > 0)
            {
                if (drpIpsB.SelectedValue == "-1")
                {
                    lblMensaje.Text = "Señor usuario, debe seleccionar la Ips.";
                    return;
                }

                if (!ValidaCampos.DocumentoBeneficiario(Convert.ToInt32(drpTipoDocumentoB.SelectedValue), txtNoDocumentoB.Text.Trim()))
                {
                    lblMensaje.Text = ValidaCampos.Mensaje;
                    return;
                }

                if (!ValidaCampos.ValidaTiposDocumentosBeneficiario(Convert.ToInt32(drpTipoDocumentoB.SelectedValue),
                        txtNoDocumentoB.Text.Trim(), txtFNacimientoB.Text.Trim()))
                {
                    lblMensaje.Text = ValidaCampos.Mensaje;
                    return;
                }

                if (drpParentesco.SelectedValue == "3" || drpParentesco.SelectedValue == "4")
                {
                    if (!ValidaCampos.ValidaDifFechasCotBenf(Convert.ToInt16(drpParentesco.SelectedValue), txtFNacimiento.Text.Trim(),
                        txtFNacimientoB.Text.Trim()))
                    {
                        lblMensaje.Text = ValidaCampos.Mensaje;
                        return;
                    }
                }
     
                if (Session["Beneficiarios"] != null)
                {
                    dt = (DataTable)Session["Beneficiarios"];
                    //if (dt.Rows.Count <= Convert.ToInt32(txtNBeneficiarios.Text.Trim()))
                    //{
                    DataRow[] rDatos = dt.Select("BeneficiarioId = '" + txtNoDocumentoB.Text.Trim() + "'"); // And BeneficiarioTipoId = " + drpTipoDocumentoB.SelectedValue);
                    if (rDatos.Length > 0)
                    {
                        //Existe el beneficiario, actualizar
                        bExiste = true;
                        foreach (DataRow row in rDatos)
                        {
                            row["BeneficiarioId"] = txtNoDocumentoB.Text.Trim();
                            row["BeneficiarioTipoId"] = drpTipoDocumentoB.SelectedValue;
                            row["NombreBeneficiarioTipoId"] = drpTipoDocumentoB.SelectedItem.Text;
                            row["Nombre1"] = txtPNombreB.Text.Trim().ToUpper();
                            row["Nombre2"] = txtSNombreB.Text.Trim().ToUpper();
                            row["Apellido1"] = txtPApellidoB.Text.Trim().ToUpper();
                            row["Apellido2"] = txtSApellidoB.Text.Trim().ToUpper();
                            row["IdParentesco"] = drpParentesco.SelectedValue;
                            row["Parentesco"] = drpParentesco.SelectedItem.Text.ToUpper();
                            row["IdGenero"] = drpSexoB.SelectedValue;

                            row["FechaNacimiento"] = txtFNacimientoB.Text;
                            row["Dpto"] = drpDepartamentoB.SelectedValue;
                            row["Ciudad"] = drpMunicipioB.SelectedValue;
                            row["IdIps"] = drpIpsB.SelectedValue;
                            row["NombreCompleto"] = txtPNombreB.Text.Trim().ToUpper() + " " + txtSNombreB.Text.Trim().ToUpper();
                            row["ApellidoCompleto"] = txtPApellidoB.Text.Trim().ToUpper() + " " + txtSApellidoB.Text.Trim().ToUpper();
                            row["IdSisben"] = drpEncuestaSISBENBen.SelectedValue.ToString();
                            row["IdPoblacionE"] = drpPoblacionEspBen.SelectedValue.ToString();

                            row["IdGeneroIdent"] =  drpSexoIdentiB.SelectedValue;
                            row["SexoOtro"] = drpSexoIdentiB.SelectedValue != "5" ? "" : txtSexoIndentB.Text.Trim().ToUpper();
                            row["IdNacionalidad"] = drpNacionalidadB.SelectedValue;
                            row["DptoLugar"] = drpDepartamentoLugarB.SelectedValue;
                            row["CiudadLugar"] = drpDepartamentoLugarB.SelectedValue == "-1" ? "-1" : drpMunicipioLugarB.SelectedValue;
                            row["IdEtnia"] = drpEtniaB.SelectedValue;
                            row["ComunidadIndigena"] = drpEtniaB.SelectedValue != "1" ? string.Empty : txtComunidadIndigenaB.Text.Trim().ToUpper();
                            row["Discapacidad"] = drpDiscapacidadB.SelectedValue;
                            row["Categoria"] = drpDiscapacidadB.SelectedValue=="2" ? "-1": drpCategoriaB.SelectedValue;
                        }
                    }
                    else
                        bExiste = false;
                }
                if (!bExiste)
                {                    
                    if (Session["Beneficiarios"] != null)
                    {
                        if (((DataTable)Session["Beneficiarios"]).Rows.Count > Convert.ToInt32(txtCantBeneficiarios.Text.Trim()))
                        {
                            lblMensaje.Text = "La cantidad de beneficiarios agregados es mayor a la cantidad de beneficiarios.";
                            txtCantBeneficiarios.Focus();
                            return;
                        }
                    }

                    dr = dt.NewRow();

                    dr["BeneficiarioId"] = txtNoDocumentoB.Text.Trim();
                    dr["BeneficiarioTipoId"] = drpTipoDocumentoB.SelectedValue;
                    dr["NombreBeneficiarioTipoId"] = drpTipoDocumentoB.SelectedItem.Text.ToUpper();
                    dr["Nombre1"] = txtPNombreB.Text.Trim().ToUpper();
                    dr["Nombre2"] = txtSNombreB.Text.Trim().ToUpper();
                    dr["Apellido1"] = txtPApellidoB.Text.Trim().ToUpper();
                    dr["Apellido2"] = txtSApellidoB.Text.Trim().ToUpper();
                    dr["IdParentesco"] = drpParentesco.SelectedValue;
                    dr["Parentesco"] = drpParentesco.SelectedItem.Text.ToUpper();
                    dr["IdGenero"] = drpSexoB.SelectedValue;
                    dr["FechaNacimiento"] = txtFNacimientoB.Text;
                    dr["Dpto"] = drpDepartamentoB.SelectedValue;
                    dr["Ciudad"] = drpMunicipioB.SelectedValue;
                    dr["IdIps"] = drpIpsB.SelectedValue;
                    dr["NombreCompleto"] = txtPNombreB.Text.Trim().ToUpper() + " " + txtSNombreB.Text.Trim().ToUpper();
                    dr["ApellidoCompleto"] = txtPApellidoB.Text.Trim().ToUpper() + " " + txtSApellidoB.Text.Trim().ToUpper();
                    dr["IdSisben"] = drpEncuestaSISBENBen.SelectedValue.ToString();
                    dr["IdPoblacionE"] = drpPoblacionEspBen.SelectedValue.ToString();

                    dr["IdGeneroIdent"] = drpSexoIdentiB.SelectedValue;
                    dr["SexoOtro"] = drpSexoIdentiB.SelectedValue != "5" ? "" : txtSexoIndentB.Text.Trim().ToUpper();
                    dr["IdNacionalidad"] = drpNacionalidadB.SelectedValue;
                    dr["DptoLugar"] = drpDepartamentoLugarB.SelectedValue;
                    dr["CiudadLugar"] = drpDepartamentoLugarB.SelectedValue == "-1" ? "-1" : drpMunicipioLugarB.SelectedValue;
                    dr["IdEtnia"] = drpEtniaB.SelectedValue;
                    dr["ComunidadIndigena"] = drpEtniaB.SelectedValue != "1" ? string.Empty : txtComunidadIndigenaB.Text.Trim().ToUpper();
                    dr["Discapacidad"] = drpDiscapacidadB.SelectedValue;
                    dr["Categoria"] = drpDiscapacidadB.SelectedValue == "2" ? "-1" : drpCategoriaB.SelectedValue;

                    dt.Rows.Add(dr);
                }

                if (dt.Rows.Count <= (Convert.ToInt32(txtCantBeneficiarios.Text)))
                {
                    Session["Beneficiarios"] = dt;
                    if (dt.Rows.Count > 0)
                    {
                        grBeneficiarios.DataSource = dt;
                        grBeneficiarios.DataBind();
                    }
                }
                else
                {
                    lblMensaje.Text = "El beneficiario agregado supera la cantidad de beneficiarios, por favor verifique.";
                }
                LimpiarVentanaBenef();
            }
            else
            {
                lblMensaje.Text = "La cantidad de beneficiarios debe ser mayor a cero(0).";
            }
        }
        else
            lblMensaje.Text = "Digite la cantidad de beneficiarios.";
    }
    private void LimpiarVentanaBenef()
    {
        txtNoDocumentoB.Text = txtPNombreB.Text = txtSNombreB.Text = txtPApellidoB.Text = txtSApellidoB.Text = txtFNacimientoB.Text = string.Empty;
        drpIpsB.SelectedIndex = drpIpsB.Items.IndexOf(drpIpsB.Items.FindByValue("-1"));
        drpParentesco.SelectedIndex = drpParentesco.Items.IndexOf(drpParentesco.Items.FindByValue("-1"));
        drpDepartamentoB.SelectedIndex = drpDepartamentoB.Items.IndexOf(drpDepartamentoB.Items.FindByValue("-1"));
        drpMunicipioB.SelectedIndex = drpMunicipioB.Items.IndexOf(drpMunicipioB.Items.FindByValue("-1"));
        drpSexoB.SelectedIndex = drpSexoB.Items.IndexOf(drpSexoB.Items.FindByValue("-1"));
        drpTipoDocumentoB.SelectedIndex = drpTipoDocumentoB.Items.IndexOf(drpTipoDocumentoB.Items.FindByValue("-1"));
        drpEncuestaSISBENBen.SelectedIndex = drpEncuestaSISBENBen.Items.IndexOf(drpEncuestaSISBENBen.Items.FindByValue("-1"));
        drpPoblacionEspBen.SelectedIndex = drpPoblacionEspBen.Items.IndexOf(drpPoblacionEspBen.Items.FindByValue("-1"));


        drpSexoIdentiB.SelectedIndex = drpSexoIdentiB.Items.IndexOf(drpSexoIdentiB.Items.FindByValue("-1"));
        txtSexoIndent.Text = txtComunidadIndigena.Text =string.Empty;
        drpNacionalidadB.SelectedIndex = drpNacionalidadB.Items.IndexOf(drpNacionalidadB.Items.FindByValue("-1"));
        drpDepartamentoLugarB.SelectedIndex = drpDepartamentoLugarB.Items.IndexOf(drpDepartamentoLugarB.Items.FindByValue("-1"));
        drpEtniaB.SelectedIndex = drpEtniaB.Items.IndexOf(drpEtniaB.Items.FindByValue("-1"));
        drpDiscapacidadB.SelectedIndex = drpDiscapacidadB.Items.IndexOf(drpDiscapacidadB.Items.FindByValue("-1"));
        drpCategoriaB.SelectedIndex = drpCategoriaB.Items.IndexOf(drpCategoriaB.Items.FindByValue("-1"));
        txtPApellidoB.Focus();
    }

    protected void drpDepartamentoB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (!ValidaErrorControls(drpDepartamentoB, "Dpto Benef - " + txtNoDocumentoB.Text.Trim()))
            {
                drpMunicipioB.Focus();
            }
            else
            {
                return;
            }
        }
        else
            drpMunicipioB.Focus();
        ConsultarCiudad(3, drpDepartamentoB.SelectedValue);
    }

    protected void drpDepartamentoEmp_SelectedIndexChanged(object sender, EventArgs e)
    {
        ConsultarCiudad(2, drpDepartamentoEmp.SelectedValue);
        drpMunicipioEmp.Focus();
        //UpdatePanel2.Update();
    }

    protected void drpMunicipioB_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpMunicipioB.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpMunicipioB, "Municipio Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    ConsultaIPS(2, drpMunicipioB.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));
                    drpIpsB.Focus();
                }
            }
        }
        else
        {
            if (drpMunicipioB.SelectedValue != "-1")
            {
                ConsultaIPS(2, drpMunicipioB.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));
                drpIpsB.Focus();
            }
        }
    }

    //protected void btnRegistrarAfiliacion_Click(object sender, EventArgs e)
    //{
    //    if (Session["Beneficiarios"] == null)
    //        Session["DatosCaptura"] = EmpresaBeneficiarios((DataTable)Session["DatosCaptura"],null);
    //    else
    //        Session["DatosCaptura"] = EmpresaBeneficiarios((DataTable)Session["DatosCaptura"],(DataTable)Session["Beneficiarios"]);

    //    if (cCaptura.InsertarCapturaGrupoFamiliar((DataTable)Session["DatosCaptura"]))
    //    {

    //    }
    //}

    public string ValidaDiferenciasBeneficiarios(DataTable dtBeneficiarios)
    {
        //Recorrer los beneficiarios de la tabla capturada y verificar con la tabla de errores si existe algun campo que no se halla digitado
        string Rta = string.Empty;

        for (int r = 0; r <= Convert.ToInt32(dtBeneficiarios.Rows.Count) - 1; r++)
        {
            DataRow[] rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Apellido1 Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["Apellido1"].ToString() == string.Empty)
                {
                    Rta = "El primer apellido del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Apellido2 Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["Apellido2"].ToString() == string.Empty)
                {
                    Rta = "El segundo apellido del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Nombre1 Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["Nombre1"].ToString() == string.Empty)
                {
                    Rta = "El primer nombre del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Nombre2 Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["Nombre2"].ToString() == string.Empty)
                {
                    Rta = "El segundo nombre del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'BeneficiarioId Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() == string.Empty)
                {
                    Rta = "El No. de documento del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'BeneficiarioTipoId Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["BeneficiarioTipoId"].ToString() == string.Empty || dtBeneficiarios.Rows[r]["BeneficiarioTipoId"].ToString() == "-1")
                {
                    Rta = "El tipo de documento del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Genero Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["IdGenero"].ToString() == string.Empty || dtBeneficiarios.Rows[r]["IdGenero"].ToString() == "-1")
                {
                    Rta = "El genero del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'FechaNacimiento Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["FechaNacimiento"].ToString() == string.Empty)
                {
                    Rta = "La fecha de nacimiento del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Parentesco Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["IdParentesco"].ToString() == string.Empty || dtBeneficiarios.Rows[r]["IdParentesco"].ToString() == "-1")
                {
                    Rta = "El parentesco del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Ips Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["IdIps"].ToString() == string.Empty || dtBeneficiarios.Rows[r]["IdIps"].ToString() == "-1")
                {
                    Rta = "La Ips del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Dpto Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["Dpto"].ToString() == string.Empty || dtBeneficiarios.Rows[r]["Dpto"].ToString() == "-1")
                {
                    Rta = "El Dpto del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio.";
                    return Rta;
                }
            }

            rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = 'Municipio Benef - " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + "'");
            if (rDatos.Length > 0)
            {
                if (dtBeneficiarios.Rows[r]["Ciudad"].ToString() == string.Empty || dtBeneficiarios.Rows[r]["Ciudad"].ToString() == "-1")
                {
                    Rta = "El municipio del beneficiario: " + dtBeneficiarios.Rows[r]["BeneficiarioId"].ToString() + " está vacio, seleccione nuevamente el Departamento y luego el Municipio.";
                    return Rta;
                }
            }
        }
        return Rta;
    }
    
    public void CamposErrorBeneficiarios(DataTable dt,string NoBeneficiarioId)
    {
        if (dt.Rows.Count > 0)
        {
            DataRow[] rDatos = dt.Select("Campo = 'Apellido1 Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                txtPApellidoB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Apellido2 Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                txtSApellidoB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Nombre1 Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                txtPNombreB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Nombre2 Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                txtSNombreB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'BeneficiarioId Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                txtNoDocumentoB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'BeneficiarioTipoId Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpTipoDocumentoB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Genero Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpSexoB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'FechaNacimiento Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                txtFNacimientoB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Parentesco Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpParentesco.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Dpto Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpDepartamentoB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Municipio Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpMunicipioB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Ips Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpIpsB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Sisben Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpEncuestaSISBENBen.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'PoblacionE Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpPoblacionEspBen.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'GeneroIdenti Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpSexoIdentiB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'SexoOtro Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                txtSexoIndentB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Nacionalidad Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpNacionalidadB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'DptoLugar Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpDepartamentoLugarB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'MunicipioLugar Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpMunicipioLugarB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Etnia Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpEtniaB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'ComunidadIndigena Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                txtComunidadIndigenaB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Discapacidad Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpDiscapacidadB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Categoria Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                drpCategoriaB.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }
        }
    }

    public bool CamposErrorBeneficiariosDataBound(DataTable dt, string NoBeneficiarioId)
    {
        if (dt.Rows.Count > 0)
        {
            DataRow[] rDatos = dt.Select("Campo = 'Apellido1 Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Apellido2 Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Nombre1 Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Nombre2 Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'BeneficiarioId Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'BeneficiarioTipoId Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Genero Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'FechaNacimiento Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Parentesco Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Dpto Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Municipio Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Ips Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Sisben Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'PoblacionE Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'GeneroIdenti Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'SexoOtro Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Nacionalidad Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'DptoLugar Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'MunicipioLugar Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Etnia Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'ComunidadIndigena Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Discapacidad Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }

            rDatos = dt.Select("Campo = 'Categoria Benef - " + NoBeneficiarioId + "'");
            if (rDatos.Length > 0)
            {
                return false;
            }
        }
        return true;
    }

    protected void grBeneficiarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int index = Convert.ToInt32(e.CommandArgument);

        GridViewRow row = grBeneficiarios.Rows[index];
        if (e.CommandName == "Editar")
        {
            DataRow[] rDatos = ((DataTable)Session["Beneficiarios"]).Select("BeneficiarioId = '" + row.Cells[2].Text + "'");
            if (rDatos.Length > 0)
            {
                txtNoDocumentoB.Text = rDatos[0]["BeneficiarioId"].ToString();
                drpTipoDocumentoB.SelectedIndex = drpTipoDocumentoB.Items.IndexOf(drpTipoDocumentoB.Items.FindByValue(rDatos[0]["BeneficiarioTipoId"].ToString()));
                txtPNombreB.Text = rDatos[0]["Nombre1"].ToString();
                txtSNombreB.Text = rDatos[0]["Nombre2"].ToString();
                txtPApellidoB.Text = rDatos[0]["Apellido1"].ToString();
                txtSApellidoB.Text = rDatos[0]["Apellido2"].ToString();

                if (cLogica.ConsultaParentesco(Convert.ToInt32(drpTipoDocumentoB.SelectedValue)))
                {
                    lstParentesco = new ListItem("Seleccionar", "-1");

                    drpParentesco.DataSource = cLogica.DtDatos;
                    drpParentesco.DataTextField = "Descripcion";
                    drpParentesco.DataValueField = "IdParentesco";
                    drpParentesco.DataBind();
                    drpParentesco.Items.Add(lstParentesco);
                    
                }

                drpParentesco.SelectedIndex = drpParentesco.Items.IndexOf(drpParentesco.Items.FindByValue(rDatos[0]["IdParentesco"].ToString()));
                drpSexoB.SelectedIndex = drpSexoB.Items.IndexOf(drpSexoB.Items.FindByValue(rDatos[0]["IdGenero"].ToString()));
                txtFNacimientoB.Text = rDatos[0]["FechaNacimiento"].ToString();
                drpDepartamentoB.SelectedIndex = drpDepartamentoB.Items.IndexOf(drpDepartamentoB.Items.FindByValue(rDatos[0]["Dpto"].ToString()));
                drpMunicipioB.Items.Clear();
                drpMunicipioB.DataSource = null;
                drpMunicipioB.DataBind();
                ConsultarCiudad(3, drpDepartamentoB.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));
                drpMunicipioB.SelectedIndex = drpMunicipioB.Items.IndexOf(drpMunicipioB.Items.FindByValue(rDatos[0]["Ciudad"].ToString()));
                ConsultaIPS(2, drpMunicipioB.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));
                drpIpsB.SelectedIndex = drpIpsB.Items.IndexOf(drpIpsB.Items.FindByValue(rDatos[0]["IdIps"].ToString()));

                drpEncuestaSISBENBen.SelectedIndex = drpEncuestaSISBENBen.Items.IndexOf(drpEncuestaSISBENBen.Items.FindByValue(rDatos[0]["IdSisben"].ToString()));
                drpPoblacionEspBen.SelectedIndex = drpPoblacionEspBen.Items.IndexOf(drpPoblacionEspBen.Items.FindByValue(rDatos[0]["IdPoblacionE"].ToString()));

                drpSexoIdentiB.SelectedIndex = drpSexoIdentiB.Items.IndexOf(drpSexoIdentiB.Items.FindByValue(rDatos[0]["IdGeneroIdent"].ToString()));
                txtSexoIndentB.Text = rDatos[0]["SexoOtro"].ToString();
                drpNacionalidadB.SelectedIndex = drpNacionalidadB.Items.IndexOf(drpNacionalidadB.Items.FindByValue(rDatos[0]["IdNacionalidad"].ToString()));

                drpDepartamentoLugarB.SelectedIndex = drpDepartamentoLugarB.Items.IndexOf(drpDepartamentoLugarB.Items.FindByValue(rDatos[0]["DptoLugar"].ToString()));
                drpMunicipioLugarB.Items.Clear();
                drpMunicipioLugarB.DataSource = null;
                drpMunicipioLugarB.DataBind();
                ConsultarCiudadLugar(5, drpDepartamentoLugarB.SelectedValue);
                drpMunicipioLugarB.SelectedIndex = drpMunicipioLugarB.Items.IndexOf(drpMunicipioLugarB.Items.FindByValue(rDatos[0]["CiudadLugar"].ToString()));

                drpEtniaB.SelectedIndex = drpEtniaB.Items.IndexOf(drpEtniaB.Items.FindByValue(rDatos[0]["IdEtnia"].ToString()));
                txtComunidadIndigenaB.Text = rDatos[0]["ComunidadIndigena"].ToString();
                drpDiscapacidadB.SelectedIndex = drpDiscapacidadB.Items.IndexOf(drpDiscapacidadB.Items.FindByValue(rDatos[0]["Discapacidad"].ToString()));
                drpCategoriaB.SelectedIndex = drpCategoriaB.Items.IndexOf(drpCategoriaB.Items.FindByValue(rDatos[0]["Categoria"].ToString()));

                if (cUsuario.IdRol == "4")//Validador
                {
                    CamposErrorBeneficiarios(((DataSet)Session["Datosformulario"]).Tables[2], txtNoDocumentoB.Text.Trim());
                }
            }
        }
        else if (e.CommandName == "Eliminar")
        {
            DataTable dt = ((DataTable)Session["Beneficiarios"]);
            DataRow[] rDatos = dt.Select("BeneficiarioId = '" + row.Cells[2].Text + "'");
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

    protected void btnContinuar_Click(object sender, EventArgs e)
    {
        //string s = txtNoDocumentoCot.Text;
        //Response.Redirect("Dashboard.aspx");

        //if (drpTpoDocEmpleador.SelectedValue == "4")//Nit
        //{
        //    if (txtDocEmpleador.Text.Trim().Length != 9)
        //    {
        //        lblMensaje.Text = "Para tipo documento Nit, la cantidad de digitos es incorrecto.";
        //        txtDocEmpleador.Focus();
        //        return;
        //    }
        //}
        string sRta = string.Empty;

        //if (!cValida.ValidaTiposDocumentosEmpresa(Convert.ToInt32(drpTpoDocEmpleador.SelectedValue),
        //                    txtDocEmpleador.Text.Trim()))
        //{
        //    lblMensaje.Text = cValida.Mensaje;
        //    return;
        //}


        if (rwEmpresa.Visible)
        {
            if (!cValida.ValidaTiposDocumentosEmpresa(Convert.ToInt32(drpTpoDocEmpleador.SelectedValue),
                            txtDocEmpleador.Text.Trim()))
            {
                lblMensaje.Text = cValida.Mensaje;
                return;
            }

            if (txtNoDocumentoCot.Text.Trim() == txtDocEmpleador.Text.Trim())
            {
                lblMensaje.Text = "El No. documento del cotizante no debe ser igual al No. de documento de la empresa.";
                return;
            }
        }

        if (txtSalario.Text.Trim() == string.Empty)
            txtSalario.Text = "0";
        
        int SMLV = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SMLV"].ToString());
        if (drpTipoCotizante.SelectedValue == "3")// || drpTipoCotizante.SelectedValue == "1") //Dependiente - Independiente
        {
            if (Convert.ToInt32(txtSalario.Text.Trim().Replace(".", "")) < SMLV)
            {
                lblMensaje.Text = "De acuerdo al tipo de Cotizante seleccionado, el Salario digitado es incorrecto.";
                return;
            }
            //.Replace(".", "")
        }
        else if (drpTipoCotizante.SelectedValue == "2") //Pensionado
        {
            if (Convert.ToInt32(txtSalario.Text.Trim().Replace(".", "")) <= 0)
            {
                lblMensaje.Text = "De acuerdo al tipo de Cotizante seleccionado (pensionado), el Salario digitado es incorrecto.";
                return;
            }
        }

        if (txtFIngreso.Text != string.Empty)
        {
            if (!cCaptura.FechaFuturaCaptura(txtFIngreso.Text.Trim(), 1))
            {
                lblMensaje.Text = "La fecha de ingreso es mayor a la fecha actual.";
                return;
            }
        }
        //else
        //{
        //    lblMensaje.Text = "Debe digitar la fecha de ingreso.";
        //    txtFIngreso.Focus();
        //    return;
        //}
        

        if (Session["Beneficiarios"] == null)
        {
            if (txtCantBeneficiarios.Text.Trim() != string.Empty)
            {
                lblMensaje.Text = "Debe agregar los beneficiarios en la grilla de acuerdo a la cantidad digitada.";
                txtCantBeneficiarios.Focus();
                return;
            }
            else
                Session["DatosCaptura"] = EmpresaBeneficiarios((DataTable)Session["DatosCaptura"], null);
        }            
        else
        {          
            if (txtCantBeneficiarios.Text == string.Empty)
            {
                lblMensaje.Text = "Debe digitar la cantidad de beneficiarios.";
                txtCantBeneficiarios.Focus();
                return;
            }
            if (((DataTable)Session["Beneficiarios"]).Rows.Count != Convert.ToInt32(txtCantBeneficiarios.Text.Trim()))
            {
                lblMensaje.Text = "La cantidad de beneficiarios agregados es mayor a la cantidad de beneficiarios.";
                txtCantBeneficiarios.Focus();
                return;
            }

            if (cUsuario.IdRol == "4")//Validador
            {
                sRta = ValidaDiferenciasBeneficiarios((DataTable)Session["Beneficiarios"]);
                if (sRta != string.Empty)
                {
                    lblMensaje.Text = sRta;
                    return;
                }                
            }
            Session["DatosCaptura"] = EmpresaBeneficiarios((DataTable)Session["DatosCaptura"], (DataTable)Session["Beneficiarios"]);

        }

        //Validar si esta el Cabeza en el grupo familiar
        if (ValidaExisteCabezaGF((DataTable)Session["DatosCaptura"]))
        {
            //string mostrar = string.Empty;
            if (cCaptura.InsertarCapturaGrupoFamiliar((DataTable)Session["DatosCaptura"]))
            {
                Session["Datosformulario"] = null;
                Response.Redirect("Ask.aspx");
            }
            else
            {
                lblMensaje.Text = cCaptura.Mensaje;
            }
        }
    }

    private bool ValidaExisteCabezaGF(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataRow[] rDatos = dt.Select("TipoBeneficiario = 0");
            if (rDatos.Length > 0)
            {
                //Solo se debe validar para Contributivo
                if (rDatos[0]["IdOcupacion"].ToString() == string.Empty && drpRegimen.SelectedValue == "2")
                {
                    //Pensionado - Dependiente no lo debe validar
                    if (drpTipoCotizante.SelectedValue == "2" || drpTipoCotizante.SelectedValue == "3")
                    {
                        lblMensaje.Text = "No existe una Ocupacion seleccionada, digitela nuevamente, por favor.";
                        return false;
                    }                    
                }
                return true;
            }
            else
            {
                lblMensaje.Text = "No existe el cabeza en el grupo familiar, por favor Re-cargue nuevamente está afiliación.";
            }
        }
        else
        {
            lblMensaje.Text = "No existe grupo familiar, por favor Re-cargue nuevamente está afiliación.";
        }
        return false;
    }

    private void PintarDatosCaptura(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            //Empresa - Trabajador
            DataRow[] rDatos = dt.Select("TipoBeneficiario = 0");

            if (rDatos.Length > 0)
            {
                txtFSolicitud.Text = rDatos[0]["FechaSolicitud"].ToString();
                //drpRegimen.SelectedIndex = drpRegimen.Items.IndexOf(drpRegimen.Items.FindByValue(rDatos[0]["TipoRegimen"].ToString()));
                //drpRegimen_SelectedIndexChanged(null, null);
                drpTipoCotizante.SelectedIndex = drpTipoCotizante.Items.IndexOf(drpTipoCotizante.Items.FindByValue(rDatos[0]["TipoCotizante"].ToString()));

                drpTipoCotizante_SelectedIndexChanged(null, null);

                txtPApellido.Text = rDatos[0]["Apellido1"].ToString();
                txtSApellido.Text = rDatos[0]["Apellido2"].ToString();
                txtPNombre.Text = rDatos[0]["Nombre1"].ToString();
                txtSNombre.Text = rDatos[0]["Nombre2"].ToString();
                drpTipoDocumentoCot.SelectedIndex = drpTipoDocumentoCot.Items.IndexOf(drpTipoDocumentoCot.Items.FindByValue(rDatos[0]["TrabajadorTipoId"].ToString()));
                txtNoDocumentoCot.Text = rDatos[0]["TrabajadorId"].ToString();
                drpSexo.SelectedIndex = drpSexo.Items.IndexOf(drpSexo.Items.FindByValue(rDatos[0]["IdGenero"].ToString()));
                txtFNacimiento.Text = rDatos[0]["FechaNacimiento"].ToString();
                drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue(rDatos[0]["IdSisben"].ToString()));
                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue(rDatos[0]["IdPoblacionE"].ToString()));
                txtLuis.Text = rDatos[0]["Direccion"].ToString();
                drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue(rDatos[0]["Dpto"].ToString()));
                ConsultarCiudad(1, drpDepartamento.SelectedValue,Convert.ToInt16(rDatos[0]["TipoRegimen"].ToString()));
                drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue(rDatos[0]["Ciudad"].ToString()));
                drpZona.SelectedIndex = drpZona.Items.IndexOf(drpZona.Items.FindByValue(rDatos[0]["IdZona"].ToString()));
                txtCelular.Text = rDatos[0]["Celular"].ToString();
                txtTelefono.Text = rDatos[0]["Telefono"].ToString();
                txtCorreo.Text = rDatos[0]["Correo"].ToString();
                //drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue("IdIps"));
                
                ConsultaIPS(1, drpMunicipio.SelectedValue, Convert.ToInt16(rDatos[0]["TipoRegimen"].ToString()));
                drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue(rDatos[0]["IdIps"].ToString()));
                txtRazonSocial.Text = rDatos[0]["RazonSocial"].ToString();
                drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue(rDatos[0]["EmpleadorTipoId"].ToString()));
                txtDocEmpleador.Text = rDatos[0]["EmpleadorId"].ToString();
                //txtDireEmpleador.Text = rDatos[0]["DireccionEmpresa"].ToString();
                //drpDepartamentoEmp.SelectedIndex = drpDepartamentoEmp.Items.IndexOf(drpDepartamentoEmp.Items.FindByValue("DptoEmpresa"));
                //ConsultarCiudad(2, drpDepartamentoEmp.SelectedValue);
                //drpMunicipioEmp.SelectedIndex = drpMunicipioEmp.Items.IndexOf(drpMunicipioEmp.Items.FindByValue("CiudadEmpresa"));
                //txtCelularEmp.Text = rDatos[0]["CelularEmpresa"].ToString();
                //txtTelefonoEmp.Text = rDatos[0]["TelefonoEmpresa"].ToString();
                //txtCorreoEmp.Text = rDatos[0]["CorreoEmpresa"].ToString();

                txtDireEmpleador.Text = rDatos[0]["DireccionEmpresa"].ToString();
                drpDepartamentoEmp.SelectedIndex = drpDepartamentoEmp.Items.IndexOf(drpDepartamentoEmp.Items.FindByValue(rDatos[0]["DptoEmpresa"].ToString()));
                ConsultarCiudad(2, drpDepartamentoEmp.SelectedValue, Convert.ToInt16(rDatos[0]["TipoRegimen"].ToString()));
                drpMunicipioEmp.SelectedIndex = drpMunicipioEmp.Items.IndexOf(drpMunicipioEmp.Items.FindByValue(rDatos[0]["CiudadEmpresa"].ToString()));
                txtCelularEmp.Text = rDatos[0]["CelularEmpresa"].ToString();
                txtTelefonoEmp.Text = rDatos[0]["TelefonoEmpresa"].ToString();
                txtCorreoEmp.Text = rDatos[0]["CorreoEmpresa"].ToString();

                txtFIngreso.Text = rDatos[0]["FechaIngreso"].ToString();
                txtSalario.Text = rDatos[0]["Salario"].ToString();

                IdOcupacion.Text = rDatos[0]["IdOcupacion"].ToString();
                txtOcupacion.Text = rDatos[0]["Ocupacion"].ToString();

                drpSexoIdenti.SelectedIndex = drpSexoIdenti.Items.IndexOf(drpSexoIdenti.Items.FindByValue(rDatos[0]["IdGeneroIdent"].ToString()));
                txtSexoIndent.Text = rDatos[0]["SexoOtro"].ToString();
                drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue(rDatos[0]["IdNacionalidad"].ToString()));

                drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue(rDatos[0]["DptoLugar"].ToString()));
                drpMunicipioLugar.Items.Clear();
                drpMunicipioLugar.DataSource = null;
                drpMunicipioLugar.DataBind();
                ConsultarCiudadLugar(4, drpDepartamentoLugar.SelectedValue);
                drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue(rDatos[0]["CiudadLugar"].ToString()));

                drpEtniaCot.SelectedIndex = drpEtniaCot.Items.IndexOf(drpEtniaCot.Items.FindByValue(rDatos[0]["IdEtnia"].ToString()));
                txtComunidadIndigena.Text = rDatos[0]["ComunidadIndigena"].ToString();
                drpDiscapacidadCot.SelectedIndex = drpDiscapacidadCot.Items.IndexOf(drpDiscapacidadCot.Items.FindByValue(rDatos[0]["Discapacidad"].ToString()));
                drpCategoriaCot.SelectedIndex = drpCategoriaCot.Items.IndexOf(drpCategoriaCot.Items.FindByValue(rDatos[0]["Categoria"].ToString()));

            }
            LlenarBeneficiarios(dt);
        }
    }

    private void PintarDatosCapturaDos(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            //Empresa - Trabajador
            DataRow[] rDatos = dt.Select("TipoBeneficiario = 0");

            if (rDatos.Length > 0)
            {
                //txtFSolicitud.Text = rDatos[0]["FechaSolicitud"].ToString();
                //drpRegimen.SelectedIndex = drpRegimen.Items.IndexOf(drpRegimen.Items.FindByValue(rDatos[0]["TipoRegimen"].ToString()));
                //drpRegimen_SelectedIndexChanged(null, null);
                //drpTipoCotizante.SelectedIndex = drpTipoCotizante.Items.IndexOf(drpTipoCotizante.Items.FindByValue(rDatos[0]["TipoCotizante"].ToString()));

                //txtPApellido.Text = rDatos[0]["Apellido1"].ToString();
                //txtSApellido.Text = rDatos[0]["Apellido2"].ToString();
                //txtPNombre.Text = rDatos[0]["Nombre1"].ToString();
                //txtSNombre.Text = rDatos[0]["Nombre2"].ToString();
                drpTipoDocumentoCot.SelectedIndex = drpTipoDocumentoCot.Items.IndexOf(drpTipoDocumentoCot.Items.FindByValue("-1"));
                //txtNoDocumentoCot.Text = rDatos[0]["TrabajadorId"].ToString();
                //drpSexo.SelectedIndex = drpSexo.Items.IndexOf(drpSexo.Items.FindByValue(rDatos[0]["IdGenero"].ToString()));
                //txtFNacimiento.Text = rDatos[0]["FechaNacimiento"].ToString();
                drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
                txtLuis.Text = rDatos[0]["Direccion"].ToString();
                drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue(rDatos[0]["Dpto"].ToString()));
                ConsultarCiudad(1, drpDepartamento.SelectedValue, Convert.ToInt16(rDatos[0]["TipoRegimen"].ToString()));
                drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue(rDatos[0]["Ciudad"].ToString()));
                drpZona.SelectedIndex = drpZona.Items.IndexOf(drpZona.Items.FindByValue(rDatos[0]["IdZona"].ToString()));
                txtCelular.Text = string.Empty;     // rDatos[0]["Celular"].ToString();
                txtTelefono.Text = string.Empty;    // rDatos[0]["Telefono"].ToString();
                txtCorreo.Text = string.Empty;      // rDatos[0]["Correo"].ToString();

                ConsultaIPS(1, drpMunicipio.SelectedValue,Convert.ToInt16(rDatos[0]["TipoRegimen"].ToString()));
                drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue(rDatos[0]["IdIps"].ToString()));
                //txtRazonSocial.Text = rDatos[0]["RazonSocial"].ToString();
                //drpTpoDocEmpleador.SelectedIndex = drpTpoDocEmpleador.Items.IndexOf(drpTpoDocEmpleador.Items.FindByValue("EmpleadorTipoId"));
                //txtDocEmpleador.Text = rDatos[0]["EmpleadorId"].ToString();
                txtDireEmpleador.Text = rDatos[0]["DireccionEmpresa"].ToString();
                drpDepartamentoEmp.SelectedIndex = drpDepartamentoEmp.Items.IndexOf(drpDepartamentoEmp.Items.FindByValue(rDatos[0]["DptoEmpresa"].ToString()));
                ConsultarCiudad(2, drpDepartamentoEmp.SelectedValue, Convert.ToInt16(rDatos[0]["TipoRegimen"].ToString()));
                drpMunicipioEmp.SelectedIndex = drpMunicipioEmp.Items.IndexOf(drpMunicipioEmp.Items.FindByValue(rDatos[0]["CiudadEmpresa"].ToString()));
                txtCelularEmp.Text = rDatos[0]["CelularEmpresa"].ToString();
                txtTelefonoEmp.Text = rDatos[0]["TelefonoEmpresa"].ToString();
                txtCorreoEmp.Text = rDatos[0]["CorreoEmpresa"].ToString();

                IdOcupacion.Text = rDatos[0]["IdOcupacion"].ToString();
                txtOcupacion.Text = rDatos[0]["Ocupacion"].ToString();
                //txtFIngreso.Text = rDatos[0]["FechaIngreso"].ToString();
                //txtSalario.Text = rDatos[0]["Salario"].ToString();

                drpSexoIdenti.SelectedIndex = drpSexoIdenti.Items.IndexOf(drpSexoIdenti.Items.FindByValue(rDatos[0]["IdGeneroIdent"].ToString()));
                txtSexoIndent.Text = rDatos[0]["SexoOtro"].ToString();
                drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue(rDatos[0]["IdNacionalidad"].ToString()));

                drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue(rDatos[0]["DptoLugar"].ToString()));
                drpMunicipioLugar.Items.Clear();
                drpMunicipioLugar.DataSource = null;
                drpMunicipioLugar.DataBind();
                ConsultarCiudadLugar(4, drpDepartamentoLugar.SelectedValue);
                drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue(rDatos[0]["CiudadLugar"].ToString()));

                drpEtniaCot.SelectedIndex = drpEtniaCot.Items.IndexOf(drpEtniaCot.Items.FindByValue(rDatos[0]["IdEtnia"].ToString()));
                txtComunidadIndigena.Text = rDatos[0]["ComunidadIndigena"].ToString();
                drpDiscapacidadCot.SelectedIndex = drpDiscapacidadCot.Items.IndexOf(drpDiscapacidadCot.Items.FindByValue(rDatos[0]["Discapacidad"].ToString()));
                drpCategoriaCot.SelectedIndex = drpCategoriaCot.Items.IndexOf(drpCategoriaCot.Items.FindByValue(rDatos[0]["Categoria"].ToString()));

            }
        }
    }

    public void CamposError(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataRow[] rDatos = dt.Select("Campo = 'Fecha Solicitud'");
            if (rDatos.Length > 0)
            {
                txtFSolicitud.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Tipo Regimen'");
            if (rDatos.Length > 0)
            {
                drpRegimen.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Tipo Cotizante'");
            if (rDatos.Length > 0)
            {
                drpTipoCotizante.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Apellido1'");
            if (rDatos.Length > 0)
            {
                txtPApellido.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Apellido2'");
            if (rDatos.Length > 0)
            {
                txtSApellido.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Nombre1'");
            if (rDatos.Length > 0)
            {
                txtPNombre.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Nombre2'");
            if (rDatos.Length > 0)
            {
                txtSNombre.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Tipo Documento Trabajador'");
            if (rDatos.Length > 0)
            {
                drpTipoDocumentoCot.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'No.Documento Trabajador'");
            if (rDatos.Length > 0)
            {
                txtNoDocumentoCot.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }


            rDatos = dt.Select("Campo = 'Genero'");
            if (rDatos.Length > 0)
            {
                drpSexo.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Fecha Nacimiento'");
            if (rDatos.Length > 0)
            {
                txtFNacimiento.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Sisben'");
            if (rDatos.Length > 0)
            {
                drpEncuestaSISBEN.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'PoblacionE'");
            if (rDatos.Length > 0)
            {
                drpPoblacionEsp.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }


            rDatos = dt.Select("Campo = 'Dpto'");
            if (rDatos.Length > 0)
            {
                drpDepartamento.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Municipio'");
            if (rDatos.Length > 0)
            {
                drpMunicipio.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Ips'");
            if (rDatos.Length > 0)
            {
                drpIps.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Telefono'");
            if (rDatos.Length > 0)
            {
                txtTelefono.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Correo'");
            if (rDatos.Length > 0)
            {
                txtCorreo.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Celular'");
            if (rDatos.Length > 0)
            {
                txtCelular.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Direccion'");
            if (rDatos.Length > 0)
            {
                txtLuis.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            //Empresa
            rDatos = dt.Select("Campo = 'Razon Social'");
            if (rDatos.Length > 0)
            {
                txtRazonSocial.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }
            rDatos = dt.Select("Campo = 'Empleador Tipo'");
            if (rDatos.Length > 0)
            {
                drpTpoDocEmpleador.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }
            rDatos = dt.Select("Campo = 'EmpleadorId'");
            if (rDatos.Length > 0)
            {
                txtDocEmpleador.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Fecha Ingreso'");
            if (rDatos.Length > 0)
            {
                txtFIngreso.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Salario'");
            if (rDatos.Length > 0)
            {
                txtSalario.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'GeneroIdenti'");
            if (rDatos.Length > 0)
            {
                drpSexoIdenti.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'SexoOtro'");
            if (rDatos.Length > 0)
            {
                txtSexoIndent.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Nacionalidad Trabajador'");
            if (rDatos.Length > 0)
            {
                drpNacionalidadCot.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'DptoLugarCot'");
            if (rDatos.Length > 0)
            {
                drpDepartamentoLugar.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'MunicipioLugarCot'");
            if (rDatos.Length > 0)
            {
                drpMunicipioLugar.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Etnia Trabajador'");
            if (rDatos.Length > 0)
            {
                drpEtniaCot.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'ComunidadIndigena'");
            if (rDatos.Length > 0)
            {
                txtComunidadIndigena.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'Discapacidad Trabajador'");
            if (rDatos.Length > 0)
            {
                drpDiscapacidadCot.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }

            rDatos = dt.Select("Campo = 'CategoriaCot'");
            if (rDatos.Length > 0)
            {
                drpCategoriaCot.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
            }
        }
    }

    //Para textbox
    private bool ValidaErrorControls(TextBox ControlsValor, string sCampoBD)
    {
        if (Session["Datosformulario"] != null)
        {
            DataRow[] rDatosCampo = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = '" + sCampoBD + "'");

            if (rDatosCampo.Length > 0)
            {
                //DataRow[] rDatos = ((DataSet)Session["ProduccionValidador"]).Tables[1].Select("Campo = 'Segundo Apellido Trabajador' And Captura1 = '" + txtIdentificacionEmpresa.Text.Trim() + "' Or Captura2 = '" + txtIdentificacionEmpresa.Text.Trim() + "'");
                DataRow[] rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = '" + sCampoBD + "' And Captura1 = '" + ControlsValor.Text.Trim().Replace(".", "") + "' Or Captura2 = '" + ControlsValor.Text.Trim().Replace(".", "") + "'");
                if (rDatos.Length == 0)
                {
                    if (ViewState["c"].ToString() == "2")
                    {
                        if (ViewState["valor"].ToString() == ControlsValor.Text.Trim().Replace(".", ""))
                        {
                            Label1.Text = "Datos Coinciden!";
                            ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#d2d6de");
                            Label1.CssClass = "text-green text-bold text-sm";
                            ViewState["c"] = 1;
                            return false;
                        }
                        else
                        {
                            ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                            Label1.Text = "Doble Captura Diferente";
                            Label1.CssClass = "text-red text-bold text-sm";

                            ControlsValor.Focus();
                        }
                        ViewState["c"] = 1;
                    }
                    else
                    {
                        ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                        Label1.Text = "Diferente la Captura 1 y 2";
                        Label1.CssClass = "text-red text-bold text-sm";

                        ViewState["valor"] = ControlsValor.Text.Trim().Replace(".", "");
                        ControlsValor.Text = string.Empty;
                        ControlsValor.Focus();
                        ViewState["c"] = Convert.ToInt16(ViewState["c"].ToString()) + 1;
                    }
                }
                else
                {
                    Label1.Text = "Campo Coincidente con Captura.";
                    ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#d2d6de");
                    Label1.CssClass = "text-green text-bold text-sm";
                    return false;
                }
            }
            else
            {
                //Pedir doble captura a pesar que no exista el registro capturado
                if (ViewState["c"].ToString() == "2")
                {
                    if (ViewState["valor"].ToString() == ControlsValor.Text.Trim())
                    {
                        Label1.Text = "OK";
                        ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#d2d6de");
                        Label1.CssClass = "text-green text-bold text-sm";
                        ViewState["c"] = 1;
                        return false;
                    }
                    else
                    {
                        ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                        Label1.Text = "Doble captura diferente.";
                        Label1.CssClass = "text-red text-bold text-sm";
                        ControlsValor.Focus();
                    }
                    ViewState["c"] = 1;
                }
                else
                {
                    ViewState["c"] = Convert.ToInt16(ViewState["c"].ToString()) + 1;
                    ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                    Label1.Text = "Digite nuevamente el dato";
                    Label1.CssClass = "text-red text-bold text-sm";
                    ViewState["valor"] = ControlsValor.Text.Trim();
                    ControlsValor.Text = string.Empty;
                    ControlsValor.Focus();
                }
                //return false;
            }
        }
        return true;
    }

    //Para combox
    private bool ValidaErrorControls(DropDownList ControlsValor, string sCampoBD)
    {
        if (Session["Datosformulario"] != null)
        {
            DataRow[] rDatosCampo = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = '" + sCampoBD + "'");

            if (rDatosCampo.Length > 0)
            {
                //DataRow[] rDatos = ((DataSet)Session["ProduccionValidador"]).Tables[1].Select("Campo = 'Segundo Apellido Trabajador' And Captura1 = '" + txtIdentificacionEmpresa.Text.Trim() + "' Or Captura2 = '" + txtIdentificacionEmpresa.Text.Trim() + "'");
                DataRow[] rDatos = ((DataSet)Session["Datosformulario"]).Tables[2].Select("Campo = '" + sCampoBD + "' And Captura1 = '" + ControlsValor.SelectedValue.ToString() + "' Or Captura2 = '" + ControlsValor.SelectedValue.ToString() + "'");
                if (rDatos.Length == 0)
                {
                    if (ViewState["c"].ToString() == "2")
                    {
                        if (ViewState["valor"].ToString() == ControlsValor.SelectedValue.ToString())
                        {
                            Label1.Text = "Datos Coinciden!";
                            ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#d2d6de");
                            Label1.CssClass = "text-green text-bold text-sm";
                            ViewState["c"] = 1;
                            return false;
                        }
                        else
                        {
                            ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                            Label1.Text = "Doble Captura Diferente";
                            Label1.CssClass = "text-red text-bold text-sm";
                            ControlsValor.Focus();
                        }
                        ViewState["c"] = 1;
                    }
                    else
                    {
                        ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                        Label1.Text = "Diferente la Captura 1 y 2";
                        Label1.CssClass = "text-red text-bold text-sm";
                        ViewState["valor"] = ControlsValor.Text.Trim();
                        //ControlsValor.Text = string.Empty;
                        ControlsValor.SelectedIndex = ControlsValor.Items.IndexOf(ControlsValor.Items.FindByValue("-1"));
                        ControlsValor.Focus();
                        ViewState["c"] = Convert.ToInt16(ViewState["c"].ToString()) + 1;

                    }
                }
                else
                {
                    Label1.Text = "Campo Coincidente con Captura";
                    ControlsValor.BorderColor = System.Drawing.ColorTranslator.FromHtml("#d2d6de");
                    Label1.CssClass = "text-green text-bold text-sm";
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        return true;
    }

    protected void txtSApellido_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtSApellido.Text.Trim() != string.Empty)
            {
                if (!ValidaErrorControls(txtSApellido, "Apellido2"))
                {
                    txtPNombre.Focus();
                }
            }
        }
    }

    protected void txtPApellido_TextChanged1(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtPApellido.Text.Trim() != string.Empty)
            {
                if (!ValidaErrorControls(txtPApellido, "Apellido1"))
                {
                    txtSApellido.Focus();
                }
            }
        }  
    }

    protected void txtPNombre_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtPNombre.Text.Trim() != string.Empty)
            {
                if (!ValidaErrorControls(txtPNombre, "Nombre1"))
                {
                    txtSNombre.Focus();
                }
            }
        }
    }

    protected void txtSNombre_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtSNombre.Text.Trim() != string.Empty)
            {
                if (!ValidaErrorControls(txtSNombre, "Nombre2"))
                {
                    drpTipoDocumentoCot.Focus();
                }
            }
        }
    }

    protected void btnTramite_Click(object sender, EventArgs e)
    {
        pnlEncabezado.Visible = true;
        pn1.Visible = pnl2.Visible = false;
        txtFSolicitud.Focus();
    }

    protected void drpSexo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpSexo.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpSexo, "Genero"))
                {
                    drpSexoIdenti.Focus();
                }
            }
        }
    }

    protected void drpTipoDocumentoCot_SelectedIndexChanged(object sender, EventArgs e)
    {
        /*IdTipo Codigo
        7   PS
        8   PT
        10	SC*/
        if (drpTipoDocumentoCot.SelectedValue != "-1")
        {
            if (drpTipoDocumentoCot.SelectedValue == "7" || drpTipoDocumentoCot.SelectedValue == "8"
                || drpTipoDocumentoCot.SelectedValue == "10")
            {
                if (drpTipoDocumentoCot.SelectedValue == "8")
                    drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue("234"));
                else
                    drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue("-1"));
                drpNacionalidadCot.Enabled = drpMunicipioLugar.Enabled = drpDepartamentoLugar.Enabled = false;
            }
            else
            {
                drpNacionalidadCot.Enabled = drpMunicipioLugar.Enabled = drpDepartamentoLugar.Enabled = true;
                drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue("48"));                
            }
            drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue("-1"));
            drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue("-1"));

            if (cUsuario.IdRol == "4")//Validador
            {
                if (drpTipoDocumentoCot.SelectedValue != "-1")
                {
                    if (!ValidaErrorControls(drpTipoDocumentoCot, "Tipo Documento Trabajador"))
                    {
                        txtNoDocumentoCot.Focus();
                    }
                }
            }
            else
                txtNoDocumentoCot.Focus();
        }       
    }

    protected void txtFSolicitud_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtFSolicitud.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtFSolicitud, "Fecha Solicitud"))
                {
                    drpRegimen.Focus();
                }
            }
        }
    }

    protected void drpTipoCotizante_SelectedIndexChanged(object sender, EventArgs e)
    {
        string tipoCotizante = "1";
        if (drpRegimen.SelectedValue =="1") //Subsidiado
        {
            if (drpTipoCotizante.SelectedValue == "5") //Independiente contribucion solidiaria
            {
                tipoCotizante = "2";
            }            
        }

        if (cLogica.ConsultaSisbenXTipoAfiliacion(tipoCotizante))
        {
            drpEncuestaSISBEN.DataSource = cLogica.DtDatos;
            drpEncuestaSISBEN.DataTextField = "Codigo";
            drpEncuestaSISBEN.DataValueField = "IdSisbenAfil";
            drpEncuestaSISBEN.DataBind();
            drpEncuestaSISBEN.Items.Add(lstEncuesta);
            drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));

            drpEncuestaSISBENBen.DataSource = cLogica.DtDatos;
            drpEncuestaSISBENBen.DataTextField = "Codigo";
            drpEncuestaSISBENBen.DataValueField = "IdSisbenAfil";
            drpEncuestaSISBENBen.DataBind();
            drpEncuestaSISBENBen.Items.Add(lstEncuestaBen);
            drpEncuestaSISBENBen.SelectedIndex = drpEncuestaSISBENBen.Items.IndexOf(drpEncuestaSISBENBen.Items.FindByValue("-1"));
        }

        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpTipoCotizante.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpTipoCotizante, "Tipo Cotizante"))
                {
                    btnAceptar.Focus();
                }
            }
        }
    }

    protected void txtFNacimiento_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtFNacimiento.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtFNacimiento, "Fecha Nacimiento"))
                {
                    btnDatosEmpBenef.Focus();
                }
            }
        }
    }

    protected void drpEncuestaSISBEN_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpEncuestaSISBEN.SelectedValue != "-1")
            {
                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));

                if (!ValidaErrorControls(drpEncuestaSISBEN, "Sisben"))
                {
                    txtLuis.Focus();
                }
            }
        }
        else
        {
            if (drpEncuestaSISBEN.SelectedValue != "-1")
            {
                if (drpPoblacionEsp.Enabled)
                    drpPoblacionEsp.Focus();
                else
                    txtLuis.Focus();
                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
            }
        }
    }

    protected void drpPoblacionEsp_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpPoblacionEsp.SelectedValue != "-1")
            {
                drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
                if (!ValidaErrorControls(drpPoblacionEsp, "PoblacionE"))
                {
                    txtLuis.Focus();
                }
            }
        }
        else
        {
            if (drpPoblacionEsp.SelectedValue != "-1")
            {
                drpEncuestaSISBEN.SelectedIndex = drpEncuestaSISBEN.Items.IndexOf(drpEncuestaSISBEN.Items.FindByValue("-1"));
            }
        }
    }

    protected void txtCelular_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtCelular.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtCelular, "Celular"))
                {
                    txtTelefono.Focus();
                }
            }
        }
    }

    protected void txtTelefono_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtTelefono.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtTelefono, "Telefono"))
                {
                    txtCorreo.Focus();
                }
            }
        }
    }

    protected void txtCorreo_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtCorreo.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtCorreo, "Correo"))
                {
                    txtCorreo.Focus();
                }
            }
        }
    }

    protected void txtRazonSocial_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtRazonSocial.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtRazonSocial, "Razon Social"))
                {
                    drpTpoDocEmpleador.Focus();
                }
            }
        }
    }

    protected void drpTpoDocEmpleador_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpTpoDocEmpleador.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpTpoDocEmpleador, "Empleador Tipo"))
                {
                    txtDocEmpleador.Focus();
                }
            }
        }
        else
        {
            if (drpTpoDocEmpleador.SelectedValue == "10")//Ilegible
            {
                txtDocEmpleador.Text = "999999999";
                txtRazonSocial.Text = "Ilegible";
                txtDireEmpleador.Text = "Ilegible";
                drpDepartamentoEmp.SelectedIndex = drpDepartamentoEmp.Items.IndexOf(drpDepartamentoEmp.Items.FindByValue("11"));

                ConsultarCiudad(2, drpDepartamentoEmp.SelectedValue, 2);
                drpMunicipioEmp.SelectedIndex = drpMunicipioEmp.Items.IndexOf(drpMunicipioEmp.Items.FindByValue("11001"));
                txtCelularEmp.Text = "3009999999";
                txtFIngreso.Text = "01/01/1900";
                txtOcupacion.Text = "ASEGURAMIENTO UO";
                IdOcupacion.Text = "1";
                txtSalario.Text = System.Configuration.ConfigurationManager.AppSettings["SMLV"].ToString();
                txtRazonSocial.Focus();
            }
            //else
            //{
            //    txtDocEmpleador.Text = txtRazonSocial.Text = txtDireEmpleador.Text = txtCelularEmp.Text = string.Empty;
            //    txtFIngreso.Text = txtOcupacion.Text = IdOcupacion.Text = txtSalario.Text = string.Empty;
            //    txtDocEmpleador.Focus();
            //}
        }
    }

    protected void txtDocEmpleador_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtDocEmpleador.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtDocEmpleador, "EmpleadorId"))
                {
                    txtDireEmpleador.Focus();
                }
            }
        }
        else
        {
            if (lblTipoCaptura.Text == "CAPTURA 1")
                ConsultaEmpresa(drpTpoDocEmpleador.SelectedValue, txtDocEmpleador.Text.Trim());
            
        }
    }

    protected void txtFIngreso_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtFIngreso.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtFIngreso, "Fecha Ingreso"))
                {
                    txtOcupacion.Focus();
                }
            }
        }
    }

    protected void txtSalario_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtSalario.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtSalario, "Salario"))
                {
                    txtCantBeneficiarios.Focus();
                }
            }
        }
    }

    protected void txtNoDocumentoCot_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtNoDocumentoCot.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtNoDocumentoCot, "No.Documento Trabajador"))
                {
                    drpSexo.Focus();
                }
            }
        }
        else
        {
            if (lblTipoCaptura.Text == "CAPTURA 1")
                ConsultaServicioCotizante(txtNoDocumentoCot.Text, drpTipoDocumentoCot.SelectedValue);
        }
    }

    protected void txtPApellidoB_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtPApellidoB.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtPApellidoB, "Apellido1 Benef - "+ txtNoDocumentoB.Text.Trim()))
                {
                    txtSApellidoB.Focus();
                }
            }
        }
    }

    protected void txtSApellidoB_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtSApellidoB.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtSApellidoB, "Apellido2 Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    txtPNombreB.Focus();
                }
            }
        }
    }

    protected void txtPNombreB_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtPNombreB.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtPNombreB, "Nombre1 Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    txtSNombreB.Focus();
                }
            }
        }
    }
    
    protected void txtSNombreB_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtSNombreB.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtSNombreB, "Nombre2 Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpTipoDocumentoB.Focus();
                }
            }
        }
    }

    protected void drpTipoDocumentoB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTipoDocumentoB.SelectedValue != "-1")
        {
            if (cLogica.ConsultaParentesco(Convert.ToInt32(drpTipoDocumentoB.SelectedValue)))
            {
                lstParentesco = new ListItem("Seleccionar", "-1");

                drpParentesco.DataSource = cLogica.DtDatos;
                drpParentesco.DataTextField = "Descripcion";
                drpParentesco.DataValueField = "IdParentesco";
                drpParentesco.DataBind();
                drpParentesco.Items.Add(lstParentesco);
                drpParentesco.SelectedIndex = drpParentesco.Items.IndexOf(drpParentesco.Items.FindByValue("-1"));
            }

            if (drpTipoDocumentoB.SelectedValue == "7" || drpTipoDocumentoB.SelectedValue == "8"
                || drpTipoDocumentoB.SelectedValue == "10")
            {
                if (drpTipoDocumentoB.SelectedValue == "8")
                    drpNacionalidadB.SelectedIndex = drpNacionalidadB.Items.IndexOf(drpNacionalidadB.Items.FindByValue("234"));
                else
                    drpNacionalidadB.SelectedIndex = drpNacionalidadB.Items.IndexOf(drpNacionalidadB.Items.FindByValue("-1"));
                drpNacionalidadB.Enabled = drpMunicipioLugarB.Enabled = drpDepartamentoLugarB.Enabled = false;
            }
            else
            {
                drpNacionalidadB.Enabled = drpMunicipioLugarB.Enabled = drpDepartamentoLugarB.Enabled = true;
                drpNacionalidadB.SelectedIndex = drpNacionalidadB.Items.IndexOf(drpNacionalidadB.Items.FindByValue("48"));

            }
            drpDepartamentoLugarB.SelectedIndex = drpDepartamentoLugarB.Items.IndexOf(drpDepartamentoLugarB.Items.FindByValue("-1"));
            drpMunicipioLugarB.SelectedIndex = drpMunicipioLugarB.Items.IndexOf(drpMunicipioLugarB.Items.FindByValue("-1"));

            if (cUsuario.IdRol == "4")//Validador
            {
                if (drpTipoDocumentoB.SelectedValue != "-1")
                {
                    if (!ValidaErrorControls(drpTipoDocumentoB, "BeneficiarioTipoId Benef - " + txtNoDocumentoB.Text.Trim()))
                    {
                        txtNoDocumentoB.Focus();
                    }
                }
            }
            else
                txtNoDocumentoB.Focus();
        }
    }

    protected void txtNoDocumentoB_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtNoDocumentoB.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtNoDocumentoB, "BeneficiarioId Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpSexoB.Focus();
                }
            }
        }
    }

    protected void drpSexoB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpSexoB.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpSexoB, "Genero Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    txtFNacimientoB.Focus();
                }
            }
        }
    }

    protected void txtFNacimientoB_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtFNacimientoB.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtFNacimientoB, "FechaNacimiento Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpParentesco.Focus();
                }
            }
        }
    }

    protected void drpParentesco_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpParentesco.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpParentesco, "Parentesco Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpDepartamentoB.Focus();
                }
            }
        }
    }

    protected void grBeneficiarios_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (cUsuario.IdRol == "4")//Validador
            {
                if (!CamposErrorBeneficiariosDataBound(((DataSet)Session["Datosformulario"]).Tables[2], e.Row.Cells[2].Text))
                {
                    e.Row.Cells[7].Text = "<span class=\"badge badge-danger\">Dif.</span>";
                    e.Row.Cells[7].ToolTip = "Beneficiario con Diferencias";
                }
                else
                {
                    e.Row.Cells[7].Text = "<span class=\"badge badge-success\">Ok.</span>";
                    e.Row.Cells[7].ToolTip = "Beneficiario sin Diferencias";
                }
            }            
        }
    }

    protected void drpIps_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpIps.SelectedValue != "-1")
            {
                if (ValidaErrorControls(drpIps, "Ips"))
                {
                    drpIps.Focus();
                }
            }
        }
    }

    protected void drpIpsB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpIpsB.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpIpsB, "Ips Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpEncuestaSISBENBen.Focus();
                }
            }
        }
    }

    protected void txtLuis_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtLuis.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtLuis, "Direccion"))
                {
                    drpDepartamento.Focus();
                }
            }
        }
    }

    protected void drpEncuestaSISBENBen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpEncuestaSISBENBen.SelectedValue != "-1")
            {
                drpPoblacionEspBen.SelectedIndex = drpPoblacionEspBen.Items.IndexOf(drpPoblacionEspBen.Items.FindByValue("-1"));

                if (ValidaErrorControls(drpEncuestaSISBENBen, "Sisben Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpEncuestaSISBENBen.Focus();
                }
            }
        }
        else
        {
            if (drpEncuestaSISBENBen.SelectedValue != "-1")
            {
                if (drpPoblacionEspBen.Enabled)
                    drpPoblacionEspBen.Focus();
                else
                    btnAgregar.Focus();
                drpPoblacionEspBen.SelectedIndex = drpPoblacionEspBen.Items.IndexOf(drpPoblacionEspBen.Items.FindByValue("-1"));
            }
        }
    }

    protected void drpPoblacionEspBen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpPoblacionEspBen.SelectedValue != "-1")
            {
                drpEncuestaSISBENBen.SelectedIndex = drpEncuestaSISBENBen.Items.IndexOf(drpEncuestaSISBENBen.Items.FindByValue("-1"));
                if (ValidaErrorControls(drpPoblacionEspBen, "PoblacionE Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpPoblacionEspBen.Focus();
                }
            }
        }
        else
        {
            if (drpPoblacionEspBen.SelectedValue != "-1")
            {
                drpEncuestaSISBENBen.SelectedIndex = drpEncuestaSISBENBen.Items.IndexOf(drpEncuestaSISBENBen.Items.FindByValue("-1"));
            }
        }
    }

    protected void drpSexoIdenti_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        if (drpSexoIdenti.SelectedValue != "-1")
        {
            if (drpSexoIdenti.SelectedValue == "5")
            {
                rwtextSexo.Visible = true;
            }
            else
            {
                rwtextSexo.Visible = false;
            }
        }

        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpSexoIdenti.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpSexoIdenti, "GeneroIdenti"))
                {
                    if (rwtextSexo.Visible)
                        txtSexoIndent.Focus();
                    else
                    {
                        if (!drpNacionalidadCot.Enabled)
                            txtFNacimiento.Focus();
                        else
                            drpNacionalidadCot.Focus();
                    }
                }
            }
        }
        else
        {
            if (rwtextSexo.Visible)
                txtSexoIndent.Focus();
            else
            {
                if (!drpNacionalidadCot.Enabled)
                    txtFNacimiento.Focus();
                else
                    drpNacionalidadCot.Focus();
            }
        }
    }

    protected void drpDepartamentoLugar_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (!ValidaErrorControls(drpDepartamentoLugar, "DptoLugarCot"))
            {
                drpMunicipioLugar.Focus();
            }
            else
            {
                return;
            }
        }
        else
            drpMunicipioLugar.Focus();
        ConsultarCiudadLugar(4, drpDepartamentoLugar.SelectedValue);
    }

    protected void drpMunicipioLugar_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpMunicipioLugar.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpMunicipioLugar, "MunicipioLugarCot"))
                {                    
                    txtFNacimiento.Focus();
                }
            }
        }
        else
        {
            if (drpMunicipioLugar.SelectedValue != "-1")
            {
                txtFNacimiento.Focus();
                //ConsultaIPS(1, drpMunicipio.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));// Convert.ToInt16(cUsuario.Regimen));
            }
            
        }
    }

    protected void drpEtniaCot_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpEtniaCot.SelectedValue != "-1")
        {
            if (drpEtniaCot.SelectedValue == "1")
            {
                rwEtnia.Visible = true;
            }
            else
            {
                rwEtnia.Visible = false;
            }

            if (cUsuario.IdRol == "4")//Validador
            {
                if (drpEtniaCot.SelectedValue != "-1")
                {
                    if (!ValidaErrorControls(drpEtniaCot, "Etnia Trabajador"))
                    {
                        if (rwEtnia.Visible)
                            txtComunidadIndigena.Focus();
                        else
                            drpDiscapacidadCot.Focus();
                    }
                }
            }
            else
            {
                if (rwEtnia.Visible)
                    txtComunidadIndigena.Focus();
                else
                    drpDiscapacidadCot.Focus();
            }
        }
    }

    protected void drpNacionalidadCot_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpNacionalidadCot.SelectedValue != "-1")
        {
            if (drpNacionalidadCot.SelectedValue != "48") //Colombia
            {
                drpMunicipioLugar.Enabled = drpDepartamentoLugar.Enabled = false;
                txtFNacimiento.Focus();
            }
            else
            {
                drpMunicipioLugar.Enabled = drpDepartamentoLugar.Enabled = true;

                if (cUsuario.IdRol == "4")//Validador
                {
                    if (drpNacionalidadCot.SelectedValue != "-1")
                    {
                        if (!ValidaErrorControls(drpNacionalidadCot, "Nacionalidad Trabajador"))
                        {
                            drpDepartamentoLugar.Focus();
                        }
                    }
                }
                else
                    drpDepartamentoLugar.Focus();
            }
            drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue("-1"));
            drpMunicipioLugar.Items.Clear();
            drpMunicipioLugar.DataSource = null;
            drpMunicipioLugar.DataBind();
        }
    }

    protected void txtSexoIndent_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtSexoIndent.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtSexoIndent, "SexoOtro"))
                {
                    drpNacionalidadCot.Focus();
                }
            }
        }
    }

    protected void txtComunidadIndigena_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtComunidadIndigena.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtComunidadIndigena, "ComunidadIndigena"))
                {
                    drpDiscapacidadCot.Focus();
                }
            }
        }
    }

    protected void drpDiscapacidadCot_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpDiscapacidadCot.SelectedValue != "-1")
        {
            if (drpDiscapacidadCot.SelectedValue == "1") //SI
            {
                rwCategoria.Visible = true;
            }
            else
            {
                rwCategoria.Visible = false;
            }

            if (cUsuario.IdRol == "4")//Validador
            {
                if (drpDiscapacidadCot.SelectedValue != "-1")
                {
                    if (!ValidaErrorControls(drpDiscapacidadCot, "Discapacidad Trabajador"))
                    {
                        if (rwCategoria.Visible)
                            drpCategoriaCot.Focus();
                        else
                            drpEncuestaSISBEN.Focus();
                    }                   
                }
            }
            else
            {
                if (rwCategoria.Visible)
                    drpCategoriaCot.Focus();
                else
                {
                    if (drpRegimen.SelectedValue == "2") //Contributivo
                        txtLuis.Focus();
                    else
                        drpEncuestaSISBEN.Focus();
                }
                    
            }
        }
    }

    protected void drpSexoIdentiB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpSexoIdentiB.SelectedValue != "-1")
        {
            if (drpSexoIdentiB.SelectedValue == "5")
            {
                rwtextSexoB.Visible = true;
            }
            else
            {
                rwtextSexoB.Visible = false;
            }
        }

        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpSexoIdentiB.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpSexoIdentiB, "GeneroIdenti Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    if (rwtextSexoB.Visible)
                        txtSexoIndentB.Focus();
                    else
                    {
                        if (!drpNacionalidadB.Enabled)
                            txtFNacimientoB.Focus();
                        else
                            drpNacionalidadB.Focus();
                    }                       
                }
            }
        }
        else
        {
            if (rwtextSexoB.Visible)
                txtSexoIndentB.Focus();
            else
            {
                if (!drpNacionalidadB.Enabled)
                    txtFNacimientoB.Focus();
                else
                    drpNacionalidadB.Focus();
            }
        }
    }

    protected void drpNacionalidadB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpNacionalidadB.SelectedValue != "-1")
        {
            if (drpNacionalidadB.SelectedValue != "48") //Colombia
            {
                drpMunicipioLugarB.Enabled = drpDepartamentoLugarB.Enabled = false;
                txtFNacimientoB.Focus();
            }
            else
            {
                drpMunicipioLugarB.Enabled = drpDepartamentoLugarB.Enabled = true;

                if (cUsuario.IdRol == "4")//Validador
                {
                    if (drpNacionalidadB.SelectedValue != "-1")
                    {
                        if (!ValidaErrorControls(drpNacionalidadB, "Nacionalidad Benef - " + txtNoDocumentoB.Text.Trim()))
                        {
                            drpDepartamentoLugarB.Focus();
                        }
                    }
                }
                else
                    drpDepartamentoLugarB.Focus();
            }
            drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue("-1"));
            drpMunicipioLugar.Items.Clear();
            drpMunicipioLugar.DataSource = null;
            drpMunicipioLugar.DataBind();
        }
    }

    protected void drpMunicipioLugarB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpMunicipioLugarB.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpMunicipioLugarB, "MunicipioLugar Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    ConsultaIPS(2, drpMunicipioLugarB.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));
                    txtFNacimientoB.Focus();
                }
            }
        }
        else
        {
            if (drpMunicipioLugarB.SelectedValue != "-1")
            {
                txtFNacimientoB.Focus();
                //ConsultaIPS(2, drpMunicipioLugarB.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));
            }            
        }
    }

    protected void drpDepartamentoLugarB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (!ValidaErrorControls(drpDepartamentoLugarB, "DptoLugar Benef - " + txtNoDocumentoB.Text.Trim()))
            {
                drpMunicipioLugarB.Focus();
            }
            else
            {
                return;
            }
        }
        else
            drpMunicipioLugarB.Focus();
        ConsultarCiudadLugar(5, drpDepartamentoLugarB.SelectedValue);
    }

    protected void drpEtniaB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpEtniaB.SelectedValue != "-1")
        {
            if (drpEtniaB.SelectedValue == "1")
            {
                rwEtniaB.Visible = true;
            }
            else
            {
                rwEtniaB.Visible = false;
            }

            if (cUsuario.IdRol == "4")//Validador
            {
                if (drpEtniaB.SelectedValue != "-1")
                {
                    if (!ValidaErrorControls(drpEtniaB, "Etnia Benef - " + txtNoDocumentoB.Text.Trim()))
                    {
                        if (rwEtniaB.Visible)
                            txtComunidadIndigenaB.Focus();
                        else
                            drpDiscapacidadB.Focus();
                    }
                }
            }
            else
            {
                if (rwEtniaB.Visible)
                    txtComunidadIndigenaB.Focus();
                else
                    drpDiscapacidadB.Focus();
            }
        }
    }

    protected void drpDiscapacidadB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpDiscapacidadB.SelectedValue != "-1")
        {
            if (drpDiscapacidadB.SelectedValue == "1") //SI
            {
                rwCategoriaB.Visible = true;
            }
            else
            {
                rwCategoriaB.Visible = false;
            }

            if (cUsuario.IdRol == "4")//Validador
            {
                if (drpDiscapacidadB.SelectedValue != "-1")
                {
                    if (!ValidaErrorControls(drpDiscapacidadB, "Discapacidad Benef - " + txtNoDocumentoB.Text.Trim()))
                    {
                        if (rwCategoriaB.Visible)
                            drpCategoriaB.Focus();
                        else
                            drpDepartamentoB.Focus();
                    }
                }
            }
            else
            {
                if (rwCategoriaB.Visible)
                    drpCategoriaB.Focus();
                else
                    drpDepartamentoB.Focus();
            }
        }
    }

    protected void drpCategoriaCot_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpCategoriaCot.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpCategoriaCot, "CategoriaCot"))
                {
                    drpEncuestaSISBEN.Focus();
                }
            }
        }
    }

    protected void drpCategoriaB_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (drpCategoriaB.SelectedValue != "-1")
            {
                if (!ValidaErrorControls(drpCategoriaB, "Categoria Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpDepartamentoB.Focus();
                }
            }
        }
    }

    protected void lnk_Click(object sender, EventArgs e)
    {
        if (rwEmpresa.Visible)
        {
            rwEmpresa.Visible = false;
            lnk.Text = "Mostrar Datos Empresa";
        }
            
        else
        {
            rwEmpresa.Visible = true;
            lnk.Text = "Ocultar Datos Empresa";
        }
            
    }

    protected void txtSexoIndentB_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtSexoIndentB.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtSexoIndentB, "SexoOtro Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpNacionalidadB.Focus();
                }
            }
        }
    }

    protected void txtComunidadIndigenaB_TextChanged(object sender, EventArgs e)
    {
        if (cUsuario.IdRol == "4")//Validador
        {
            if (txtComunidadIndigenaB.Text != string.Empty)
            {
                if (!ValidaErrorControls(txtComunidadIndigenaB, "ComunidadIndigena Benef - " + txtNoDocumentoB.Text.Trim()))
                {
                    drpDiscapacidadB.Focus();
                }
            }
        }
    }

    protected void btnConsultaEmpresa_Click(object sender, EventArgs e)
    {
        ConsultaEmpresa(drpTpoDocEmpleador.SelectedValue, txtDocEmpleador.Text.Trim());
    }
    
    private void ConsultaEmpresa(string TipoDocumento, string NoDocumento)
    {
        string sCiudadId = string.Empty;
        lblMensaje.Text = string.Empty;

        if (cLogica.ConsultaServicioEmpresa(TipoDocumento,NoDocumento))
        {
            if (cLogica.DtDatos.Rows.Count>0)
            {
                txtRazonSocial.Text = cLogica.DtDatos.Rows[0]["emp_nombre"].ToString();
                txtDireEmpleador.Text = cLogica.DtDatos.Rows[0]["emp_dir"].ToString();
                drpDepartamentoEmp.SelectedIndex = drpDepartamentoEmp.Items.IndexOf(drpDepartamentoEmp.Items.FindByValue(cLogica.DtDatos.Rows[0]["dpto"].ToString()));
                sCiudadId = cLogica.DtDatos.Rows[0]["CiudadId"].ToString();
                txtCelularEmp.Text = cLogica.DtDatos.Rows[0]["Celular"].ToString();
                txtTelefonoEmp.Text = cLogica.DtDatos.Rows[0]["Telefono"].ToString();
                txtCorreoEmp.Text = cLogica.DtDatos.Rows[0]["emp_mail"].ToString();
                ConsultarCiudad(2, drpDepartamentoEmp.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));
                drpMunicipioEmp.SelectedIndex = drpMunicipioEmp.Items.IndexOf(drpMunicipioEmp.Items.FindByValue(sCiudadId));
            }
            else
            {
                txtRazonSocial.Text = txtDireEmpleador.Text = txtCelularEmp.Text = string.Empty;
                txtTelefonoEmp.Text = txtCorreoEmp.Text = string.Empty;
                drpDepartamentoEmp.SelectedIndex = drpDepartamentoEmp.Items.IndexOf(drpDepartamentoEmp.Items.FindByValue("-1"));
                //sCiudadId = cLogica.DtDatos.Rows[0]["CiudadId"].ToString();                 
                //ConsultarCiudad(2, drpDepartamentoEmp.SelectedValue, Convert.ToInt16(drpRegimen.SelectedValue));
                //drpMunicipioEmp.Items.Clear();
                
                lblMensaje.Text = "No existe el documento de la empresa.";
                txtRazonSocial.Focus();
                return;
            }
        }
        else
        {
            lblMensaje.Text = cLogica.Mensaje;
            return;
        }
    }

    private void ConsultaServicioCotizante(string NoDocumento, string Tipo)
    {
        string sCiudadId = string.Empty;

        if (cLogica.ConsultaServicioCotizante(Tipo, NoDocumento))
        {
            if (cLogica.DtDatos.Rows.Count > 0)
            {
                txtPApellido.Text = cLogica.DtDatos.Rows[0]["Apellido1"].ToString();
                txtSApellido.Text = cLogica.DtDatos.Rows[0]["Apellido2"].ToString();
                txtPNombre.Text = cLogica.DtDatos.Rows[0]["Nombre1"].ToString();
                txtSNombre.Text = cLogica.DtDatos.Rows[0]["Nombre2"].ToString();
                txtFNacimiento.Text = cLogica.DtDatos.Rows[0]["FechaNacimiento"].ToString();
                drpSexo.SelectedIndex = drpSexo.Items.IndexOf(drpSexo.Items.FindByValue(cLogica.DtDatos.Rows[0]["IdGenero"].ToString()));
                txtLuis.Text = cLogica.DtDatos.Rows[0]["Direccion"].ToString();
                drpZona.SelectedIndex = drpZona.Items.IndexOf(drpZona.Items.FindByValue(cLogica.DtDatos.Rows[0]["IdZona"].ToString()));
                txtTelefono.Text = cLogica.DtDatos.Rows[0]["Telefono"].ToString();
                txtCelular.Text = cLogica.DtDatos.Rows[0]["Celular"].ToString();
                txtCorreo.Text = cLogica.DtDatos.Rows[0]["Correo"].ToString();

                drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue(cLogica.DtDatos.Rows[0]["dpto"].ToString()));
                sCiudadId = cLogica.DtDatos.Rows[0]["Ciudad"].ToString();
                ConsultarCiudad(1, drpDepartamento.SelectedValue);

                drpMunicipio.SelectedIndex = drpMunicipio.Items.IndexOf(drpMunicipio.Items.FindByValue(sCiudadId));                
            }
            else
            {
                txtRazonSocial.Text = txtDireEmpleador.Text = txtCelularEmp.Text = string.Empty;
                
            }
        }
    }
}
            