using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csTipificacion cTipificacion = new csTipificacion();
    csUsuario cUsuario = new csUsuario();
    protected ListItem lstGF = new ListItem("Seleccionar", "-1");

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            Session["Pagina"] = 0;
            //Session["IdProduccion"] = null;
            //Session["IdRegimen"] = null;
            Session["IdDetallePag"] = null;
            Session["FaltantesTipi"] = null;
            ViewState["NombreCarpeta"] = string.Empty;
            //Session["IdProduccion"] = null;

            if (((DataSet)Session["Datosformulario"]).Tables[0].Rows.Count>0)
            {
                lblFormulario.Text = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["NumeroFormulario"].ToString();
                lblRegimen.Text = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["Regimen"].ToString();
                //Session["IdProduccion"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdProduccion"].ToString();
                //Session["IdRegimen"] = ((DataSet)Session["Datosformulario"]).Tables[0].Rows[0]["IdRegimen"].ToString();
            }
           
            if (((DataSet)Session["Datosformulario"]).Tables[1].Rows.Count > 0)
            {
                Siguiente(((DataSet)Session["Datosformulario"]).Tables[1], (int)Session["Pagina"]);
            }
                
            //MostrarImagen(string.Empty);
            //UpdatePanel1.ContentTemplateContainer.Controls.Add(ltTable);

        }
    }

    private void MostrarImagen(string sUrl)
    {
        //http://controllerneps.procesosyservicios.net.co/web/viewer.html

        string s = System.Configuration.ConfigurationManager.AppSettings["UrlController"].ToString() + sUrl; //"http://localhost:50659/ControllerViewer/web/viewer.html?file=http://localhost:50659/ControllerViewer" + sUrl;        
        //string s = "http://localhost:52286/web/viewer.html?file=http://localhost:52286/tipificacion/16042024/17842666/17842666_0.pdf";
        //string s = "http://controllerneps.procesosyservicios.net.co/web/viewer.html?file=http://controllerneps.procesosyservicios.net.co//img/01112023/Afiliacion/1000272216_1640.pdf";
        ltTable.Text = @"<iframe id='iFrameVideo' width='100%' height='1000px' src='" + s + "'" + "& output = embed></iframe>";
    }

    protected void txtTipoDocumental_TextChanged(object sender, EventArgs e)
    {
        DataSet dst = new DataSet();
        lblMensaje.Text = string.Empty;

        if (Session["Datosformulario"] != null)
        {
            dst = ((DataSet)Session["Datosformulario"]);
            if (cTipificacion.TipoDocumental(Convert.ToInt64(dst.Tables[0].Rows[0]["IdProduccion"].ToString()), 
                    Convert.ToInt32(txtTipoDocumental.Text.Trim()),Convert.ToInt32(dst.Tables[0].Rows[0]["IdRegimen"].ToString())))
            {
                if (cTipificacion.Ds.Tables[0].Rows.Count > 0)
                {
                    if (cTipificacion.Ds.Tables[0].Rows[0]["TipoDocumental"].ToString() != string.Empty)
                    {
                        txtNombre.Text = cTipificacion.Ds.Tables[0].Rows[0]["TipoDocumental"].ToString();
                        txtTipoDocumental.BorderColor = System.Drawing.ColorTranslator.FromHtml("#12B012");
                        txtNombre.BorderColor = System.Drawing.ColorTranslator.FromHtml("#12B012");

                        if (cTipificacion.Ds.Tables[1].Rows.Count == 1)
                        {
                            drpGF.DataSource = cTipificacion.Ds.Tables[1];
                            drpGF.DataTextField = "NombreCompleto";
                            drpGF.DataValueField = "BeneficiarioId";
                            drpGF.DataBind();
                            drpGF.SelectedIndex = 0;
                        }
                        else if (cTipificacion.Ds.Tables[1].Rows.Count > 1)
                        {
                            drpGF.DataSource = cTipificacion.Ds.Tables[1];
                            drpGF.DataTextField = "NombreCompleto";
                            drpGF.DataValueField = "BeneficiarioId";
                            drpGF.DataBind();
                            drpGF.Items.Add(lstGF);
                            drpGF.SelectedIndex = drpGF.Items.IndexOf(drpGF.Items.FindByValue("-1"));
                        }

                        btnAceptar.Focus();
                    }
                    else
                    {
                        txtNombre.Text = txtTipoDocumental.Text = string.Empty;
                        txtTipoDocumental.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                        txtNombre.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");

                        drpGF.Items.Clear();
                        drpGF.DataSource = null;
                        drpGF.DataBind();
                        txtTipoDocumental.Focus();
                    }
                }
                else
                {
                    txtNombre.Text = txtTipoDocumental.Text = string.Empty;
                    txtTipoDocumental.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                    txtNombre.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FF0000");
                    txtTipoDocumental.Focus();
                }
            }          
        }
        else
        {
            lblMensaje.Text = "No existen una sesión valida, valide nuevamente.";
        }
    }

    private void Siguiente(DataTable dt, int Pag)
    {
        if (dt.Rows.Count > 0)
        {
            Pag = Pag + 1;
            //Buscar la pagina actual
            DataRow[] r = dt.Select("Pagina = " + Pag);

            if (r.Length > 0)
            {
                MostrarImagen(r[0]["RutaUrl"].ToString());
                lblPag.Text = Pag + "/" + dt.Rows.Count.ToString();
                Session["IdDetallePag"] = r[0]["IdDetallePag"].ToString();
                Session["Pagina"] = Pag;
                ConsultaPagina(Convert.ToInt64(Session["IdDetallePag"].ToString()));
            }
        }
    }

    private void Atras(DataTable dt, int Pag)
    {
        if (dt.Rows.Count > 0)
        {
            Pag = Pag - 1;
            if (Pag == 0)
                Pag = 1;

            //Buscar la pagina actual
            DataRow[] r = dt.Select("Pagina = " + Pag);

            if (r.Length > 0)
            {
                MostrarImagen(r[0]["RutaUrl"].ToString());


                lblPag.Text = Pag + "/" + dt.Rows.Count.ToString();
                Session["IdDetallePag"] = r[0]["IdDetallePag"].ToString();
                Session["Pagina"] = Pag;
                ConsultaPagina(Convert.ToInt64(Session["IdDetallePag"].ToString()));
            }
        }
    }

    private void ConsultaPagina(Int64 IdDetallePag)
    {
        if (cTipificacion.ConsultaTipiXDetalle(IdDetallePag))
        {
            if (cTipificacion.Dt.Rows.Count > 0)
            {
                txtTipoDocumental.Text = cTipificacion.Dt.Rows[0]["CodigoTipoDocumental"].ToString();
                txtTipoDocumental_TextChanged(null, null);
                if (drpGF.Items.Count > 0)
                    drpGF.SelectedIndex = drpGF.Items.IndexOf(drpGF.Items.FindByValue(cTipificacion.Dt.Rows[0]["NoDocumento"].ToString()));
            }
        }
    }
    protected void btnAtrasPdf_Click(object sender, EventArgs e)
    {
        Atras(((DataSet)Session["Datosformulario"]).Tables[1], (int)Session["Pagina"]);
    }

    protected void btnSiguientePdf_Click(object sender, EventArgs e)
    {
        Siguiente(((DataSet)Session["Datosformulario"]).Tables[1], (int)Session["Pagina"]);
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        lblMensaje.Text = string.Empty;

        if (Session["Datosformulario"] != null)
        {
            if (drpGF.SelectedValue!="-1")
            {
                ds = ((DataSet)Session["Datosformulario"]);
                if ((int)Session["Pagina"] < ds.Tables[1].Rows.Count)
                {
                    cTipificacion.CrearTipificacion(Convert.ToInt64(ds.Tables[0].Rows[0]["IdProduccion"].ToString()),
                        Convert.ToInt32(Session["IdDetallePag"].ToString()), Convert.ToInt32(ds.Tables[0].Rows[0]["IdRegimen"].ToString()),
                        Convert.ToInt32(txtTipoDocumental.Text.Trim()),
                        drpGF.SelectedValue.ToString(), Convert.ToInt32(cUsuario.IdAsesor));

                    txtNombre.Text = txtTipoDocumental.Text = string.Empty;
                    txtTipoDocumental.BorderColor = System.Drawing.ColorTranslator.FromHtml("#ced4da");
                    txtNombre.BorderColor = System.Drawing.ColorTranslator.FromHtml("#ced4da");

                    drpGF.Items.Clear();
                    drpGF.DataSource = null;
                    drpGF.DataBind();

                    Siguiente(ds.Tables[1], (int)Session["Pagina"]);
                    txtTipoDocumental.Focus();
                }
                else if ((int)Session["Pagina"] == ds.Tables[1].Rows.Count)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //Session["IdProduccion"] = ds.Tables[0].Rows[0]["IdProduccion"].ToString();
                        //Crear Tipificacion
                        if (cTipificacion.CrearTipificacion(Convert.ToInt64(ds.Tables[0].Rows[0]["IdProduccion"].ToString()),
                                           Convert.ToInt32(Session["IdDetallePag"].ToString()),
                                           Convert.ToInt32(ds.Tables[0].Rows[0]["IdRegimen"].ToString()),
                                           Convert.ToInt32(txtTipoDocumental.Text.Trim()),
                                           drpGF.SelectedValue.ToString(), Convert.ToInt32(cUsuario.IdAsesor)))
                        {
                            //Realizar reglas de lo que está creado
                            if (cTipificacion.ValidaTipificacion(Convert.ToInt64(ds.Tables[0].Rows[0]["IdProduccion"].ToString()),
                                            Convert.ToInt32(ds.Tables[0].Rows[0]["IdRegimen"].ToString()),
                                            Convert.ToInt32(ds.Tables[0].Rows[0]["TipoCotizante"].ToString())))
                            {
                                if (cTipificacion.Ds.Tables[0].Rows.Count > 0)
                                {
                                    pnlResultado.Visible = true;
                                    grFaltantes.DataSource = cTipificacion.Ds.Tables[0];
                                    grFaltantes.DataBind();
                                    Session["FaltantesTipi"] = cTipificacion.Ds.Tables[0];

                                    if (cTipificacion.Ds.Tables[1].Rows.Count > 0)
                                    {
                                        String[] sCarpetaFecha = cTipificacion.Ds.Tables[1].Rows[0]["RutaUrl"].ToString().Split(new Char[] { '/' });

                                        if (sCarpetaFecha.Length > 0)
                                        {
                                            ViewState["NombreCarpeta"] = sCarpetaFecha[2].ToString();
                                        }
                                    }

                                }
                                else
                                {
                                    pnlResultado.Visible = false;
                                    Session["FaltantesTipi"] = null;
                                    grFaltantes.DataSource = null;
                                    grFaltantes.DataBind();

                                    cTipificacion.ActualizaProcesoTipificacion(Convert.ToInt64(ds.Tables[0].Rows[0]["IdProduccion"].ToString()));
                                    Response.Redirect("Ask.aspx");
                                }
                            }
                            
                        } 
                    }
                }
            }
            else
            {
                lblMensaje.Text = "Seleccione el usuario del grupo familiar.";
            }

        }
        else
        {
            lblMensaje.Text = "No existen una sesión valida, ingrese nuevamente.";
        }
        
    }

    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        string FileOrigen = string.Empty;

        if (Session["FaltantesTipi"] != null)
        {
            if (ViewState["NombreCarpeta"].ToString() != string.Empty)
            {
                ds = ((DataSet)Session["Datosformulario"]);

                dt = (DataTable)Session["FaltantesTipi"];
                FileOrigen = Server.MapPath("~//AnexoComodin.pdf");// @"C:\\Proyectos\\Preradicacion\\AnexoComodin.pdf";

                if (System.IO.File.Exists(FileOrigen))
                {
                    foreach (DataRow dtRow in dt.Rows)
                    {
                        if (cTipificacion.InsertaDetalleTipificacion(Convert.ToInt64(ds.Tables[0].Rows[0]["IdProduccion"].ToString()),
                                    ViewState["NombreCarpeta"].ToString(), lblFormulario.Text.Trim()))
                        {
                            if (cTipificacion.Dt.Rows.Count > 0)
                            {
                                //Mover el archivo
                                
                                if (!System.IO.File.Exists(cTipificacion.Dt.Rows[0]["RutaFisica"].ToString()))
                                {
                                    System.IO.File.Copy(FileOrigen, cTipificacion.Dt.Rows[0]["RutaFisica"].ToString());
                                }

                                //Valida que el archivo si se movio
                                if (System.IO.File.Exists(cTipificacion.Dt.Rows[0]["RutaFisica"].ToString()))
                                {
                                    ViewState["IdDetalleManual"] = cTipificacion.Dt.Rows[0]["IdDetalleManual"].ToString();
                                    //Crear el tipo documental
                                    cTipificacion.CrearTipificacion(Convert.ToInt64(ds.Tables[0].Rows[0]["IdProduccion"].ToString()),
                                                      Convert.ToInt32(ViewState["IdDetalleManual"].ToString()),
                                                      Convert.ToInt32(ds.Tables[0].Rows[0]["IdRegimen"].ToString()),
                                                      Convert.ToInt32(dtRow["CodigoTipoDocumental"].ToString()),
                                                      dtRow["NoDocumento"].ToString(), Convert.ToInt32(cUsuario.IdAsesor));                                   
                                }   
                            }
                        }
                        //CrearBeneficiarios(IdMobility, dtRow["IdTipoIdentificacion"].ToString(),
                        //        dtRow["NumeroIdentificacion"].ToString(), dtRow["IdParentesco"].ToString());
                    }

                    cTipificacion.ActualizaProcesoTipificacion(Convert.ToInt64(ds.Tables[0].Rows[0]["IdProduccion"].ToString()));
                    Response.Redirect("Ask.aspx");
                }
                else
                {
                    lblMensaje.Text = "No existe el archivo comodin parametrizado.";
                }
            }
            else
            {
                lblMensaje.Text = "No existe el nombre de la carpeta, valide con el Administrador.";
            }
        }
    }
}