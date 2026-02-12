using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrGrupoFamiliar : System.Web.UI.UserControl
{
    csAFE cAFE = new csAFE();
    csLogic cLogicaNew = new csLogic();
    protected ListItem lstNacionalidad = new ListItem("Seleccionar", "-1");
    protected ListItem lstPais = new ListItem("Seleccionar", "-1");
    protected ListItem lstDptoLugar = new ListItem("Seleccionar", "-1");
    protected ListItem lstMunicipio = new ListItem("Seleccionar", "-1");
    csUsuario cUsuario = new csUsuario();

    public string PrimerNombre
    {
        get { return txtPNombre.Text.Trim().ToUpper(); }
        set { txtPNombre.Text = value; }
    }

    public string SegundoNombre
    {
        get { return txtSNombre.Text.Trim().ToUpper(); }
        set { txtSNombre.Text = value; }
    }

    public string PrimerApellido
    {
        get { return txtPApellido.Text.Trim().ToUpper(); }
        set { txtPApellido.Text = value; }
    }

    public string SegundoApellido
    {
        get { return txtSApellido.Text.Trim().ToUpper(); }
        set { txtSApellido.Text = value; }
    }

    public string DptoLugar
    {
        get { return drpDepartamentoLugar.SelectedValue; }
        set { drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue(Convert.ToString(value))); }
    }

    public string MunicipioLugar
    {
        get { return drpMunicipioLugar.SelectedValue; }
        set { drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue(Convert.ToString(value))); }
    }

    public string Sexo
    {
        get { return drpSexo.SelectedValue; }
        set { drpSexo.SelectedIndex = drpSexo.Items.IndexOf(drpSexo.Items.FindByValue(Convert.ToString(value))); }
    }

    public string SexoIndenti
    {
        get { return drpSexoIdenti.SelectedValue; }
        set { drpSexoIdenti.SelectedIndex = drpSexoIdenti.Items.IndexOf(drpSexoIdenti.Items.FindByValue(Convert.ToString(value))); }
    }

    public string textSexoIndent
    {
        get { return txtSexoIndent.Text.Trim(); }
        set { txtSexoIndent.Text = value; }
    }

    public string Nacionalidad
    {
        get { return drpNacionalidadCot.SelectedValue; }
        set { drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue(Convert.ToString(value))); }
    }

    public string Pais
    {
        get { return drpPais.SelectedValue; }
        set { drpPais.SelectedIndex = drpPais.Items.IndexOf(drpPais.Items.FindByValue(Convert.ToString(value))); }
    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            if (Session["DepartamentosLugar"] != null)
            {
                drpDepartamentoLugar.DataSource = (DataTable)Session["DepartamentosLugar"];
                drpDepartamentoLugar.DataTextField = "Nombre";
                drpDepartamentoLugar.DataValueField = "DepartamentoId";
                drpDepartamentoLugar.DataBind();
                drpDepartamentoLugar.Items.Add(lstDptoLugar);
                drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue("-1"));
            }

            if (cLogicaNew.ConsultaNacionalidad())
            {
                drpNacionalidadCot.DataSource = cLogicaNew.Ds.Tables[0];
                drpNacionalidadCot.DataTextField = "Pais";
                drpNacionalidadCot.DataValueField = "Id";
                drpNacionalidadCot.DataBind();
                drpNacionalidadCot.Items.Add(lstNacionalidad);
                drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue("-1"));

                drpPais.DataSource = cLogicaNew.Ds.Tables[0];
                drpPais.DataTextField = "Pais";
                drpPais.DataValueField = "Id";
                drpPais.DataBind();
                drpPais.Items.Add(lstPais);
                drpPais.SelectedIndex = drpPais.Items.IndexOf(drpPais.Items.FindByValue("-1"));
            }

            if (Session["BeneficiariosAE"] != null)
            {
                grBeneficiarios.DataSource = (DataTable)Session["BeneficiariosAE"];
                grBeneficiarios.DataBind();
                pnlGrupoFamiliar.Visible = true;
            }
        }
    }

    public void Title(string Titulo)
    {
        //ctrDatosBasicos1.Title(Titulo); 
    }

    protected void rblReplicar_SelectedIndexChanged(object sender, EventArgs e)
    {
        litError.Text = string.Empty;
        if (rblReplicar.SelectedValue.ToUpper() == "SI")
        {
            ctrContacto1.DatosComplementariosCotizante(false);
            ctrContacto1.LimpiarCamposContacto();

            if (Session["UpdateBeneficiario"] == null)
                ctrContacto1.CargarTablasParametricas(cUsuario.Regimen);

            //LlenarDatosComplementariosGrupoFamiliar((DataTable)Session["DatosCapturaAE"]);
            pnlContacto.Visible = true;
        }
        else
            pnlContacto.Visible = false;
    }


    private void LimpiarCamposDatosBasicos()
    {
        txtPNombre.Text = txtSNombre.Text = txtPApellido.Text = txtSApellido.Text = string.Empty;
        drpSexo.SelectedIndex = drpSexo.Items.IndexOf(drpSexo.Items.FindByValue("-1"));
        drpSexoIdenti.SelectedIndex = drpSexoIdenti.Items.IndexOf(drpSexoIdenti.Items.FindByValue("-1"));
        drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue("-1"));
        drpPais.SelectedIndex = drpPais.Items.IndexOf(drpPais.Items.FindByValue("-1"));
        rblReplicar.SelectedIndex = rblReplicar.Items.IndexOf(rblReplicar.Items.FindByValue("Si"));
        txtIdTipoDocumento.Text = txtIdTipoParentesco.Text = txtUpc.Text = txtValorUpc.Text = txtIdCategoria.Text = string.Empty;
    }

    public void PintarDatos(string TipoDocumento,string NoDocumento,string Parentesco,string FechaNacimiento,
            string IdTipoDocumento, string IdTipoParentesco,
            string Upc, string ValorUpc,string IdCategoria)
    {
        pnlGFBeneficiarios.Visible = true;
        txtTipoDocumentoOk.Text = TipoDocumento;
        txtNoDocumentoOk.Text = NoDocumento;
        txtParentescoOk.Text = Parentesco;
        txtFechaNacimientoOk.Text = FechaNacimiento;
        txtIdTipoDocumento.Text = IdTipoDocumento;
        txtIdTipoParentesco.Text = IdTipoParentesco;
        TraerDatosBasicos(IdTipoDocumento, NoDocumento);
        txtUpc.Text = Upc;
        txtValorUpc.Text = ValorUpc;
        txtIdCategoria.Text = IdCategoria;

        //Fecha de inicio de convivencia (Compañero)
        if (/*IdTipoParentesco == "1" || */IdTipoParentesco == "2")
        {
            rwFIConvivencia.Visible = true;
            txtFInicioConvivencia.Focus();
        }            
        else
        {
            rwFIConvivencia.Visible = false;
            txtPApellido.Focus();
        }
    }

    private void TraerDatosBasicos(string TipoDocumento,string NoDocumento)
    {
        if (cAFE.ValidaDatosBasicosCotizanteAFE(Convert.ToInt16(TipoDocumento),
                NoDocumento, 1,0, string.Empty))
        {
            txtPApellido.Text = cAFE.DtDatos.Rows[0]["Apellido1"].ToString().ToUpper();
            txtSApellido.Text = cAFE.DtDatos.Rows[0]["Apellido2"].ToString().ToUpper();
            txtPNombre.Text = cAFE.DtDatos.Rows[0]["Nombre1"].ToString().ToUpper();
            txtSNombre.Text = cAFE.DtDatos.Rows[0]["Nombre2"].ToString().ToUpper();
            drpSexo.SelectedIndex = drpSexo.Items.IndexOf(drpSexo.Items.FindByValue(cAFE.DtDatos.Rows[0]["IdGenero"].ToString().ToUpper()));
            drpSexoIdenti.SelectedIndex = drpSexoIdenti.Items.IndexOf(drpSexoIdenti.Items.FindByValue(cAFE.DtDatos.Rows[0]["IdGenero"].ToString().ToUpper()));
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
    }

    protected void grBeneficiarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int index = Convert.ToInt32(e.CommandArgument);

        GridViewRow row = grBeneficiarios.Rows[index];
        if (e.CommandName == "Editar")
        {
            DataRow[] rDatos = ((DataTable)Session["BeneficiariosAE"]).Select("BeneficiarioId = '" + row.Cells[2].Text + "' And BeneficiarioTipoId = '" + row.Cells[9].Text + "'");
            if (rDatos.Length > 0)
            {
                txtNoDocumentoOk.Text = rDatos[0]["BeneficiarioId"].ToString();
                txtTipoDocumentoOk.Text = rDatos[0]["NombreBeneficiarioTipoId"].ToString();
                txtParentescoOk.Text = rDatos[0]["Parentesco"].ToString();
                txtPNombre.Text = rDatos[0]["Nombre1"].ToString();
                txtSNombre.Text = rDatos[0]["Nombre2"].ToString();
                txtPApellido.Text = rDatos[0]["Apellido1"].ToString();
                txtSApellido.Text = rDatos[0]["Apellido2"].ToString();
                txtFechaNacimientoOk.Text = rDatos[0]["FechaNacimiento"].ToString();              
                txtFInicioConvivencia.Text = rDatos[0]["FInicioConvivencia"].ToString(); 
                drpSexo.SelectedIndex = drpSexo.Items.IndexOf(drpSexo.Items.FindByValue(rDatos[0]["IdGenero"].ToString()));
                drpSexoIdenti.SelectedIndex = drpSexoIdenti.Items.IndexOf(drpSexoIdenti.Items.FindByValue(rDatos[0]["IdGeneroIdent"].ToString()));
                
                drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue(rDatos[0]["DptoLugar"].ToString()));
                drpDepartamentoLugar_SelectedIndexChanged(sender, e);
                drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue(rDatos[0]["CiudadLugar"].ToString()));

                drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue(rDatos[0]["IdNacionalidad"].ToString()));
                drpPais.SelectedIndex = drpPais.Items.IndexOf(drpPais.Items.FindByValue(rDatos[0]["IdPais"].ToString()));
                rblReplicar.SelectedIndex = rblReplicar.Items.IndexOf(rblReplicar.Items.FindByValue(rDatos[0]["ReplicarDC"].ToString()));
                //
                pnlGFBeneficiarios.Visible = true;
                ctrContacto1.PintarDatosBenefiarioEditado(rDatos);
                //rblReplicar_SelectedIndexChanged(sender, e);
                Session["UpdateBeneficiario"] = "1";

                txtPApellido.Focus();
            }
        }
        else if (e.CommandName == "Eliminar")
        {
            DataTable dt = ((DataTable)Session["BeneficiariosAE"]);
            DataRow[] rDatos = dt.Select("BeneficiarioId = '" + row.Cells[2].Text + "'");
            if (rDatos.Length > 0)
            {
                rDatos[0].Delete();
                ((DataTable)Session["BeneficiariosAE"]).AcceptChanges();
                Session["BeneficiariosAE"] = dt;

                if (dt.Rows.Count > 0)
                {
                    grBeneficiarios.DataSource = dt;
                    grBeneficiarios.DataBind();
                }
                else
                {
                    grBeneficiarios.DataSource = null;
                    grBeneficiarios.DataBind();
                    Session["BeneficiariosAE"] = null;
                }

            }
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        csValidation cValida = new csValidation();

        litError.Text = string.Empty;
        if (rblReplicar.SelectedValue == string.Empty)
        {
            litError.Text = "<span class=\"text-danger text-bold\">Marque si desea actualizar los datos de contacto para el Beneficiario.</span>";
        }
        else
        {
            if (txtPApellido.Text.Trim() == string.Empty)
            {
                litError.Text = "<span class=\"text-danger text-bold\">El primer apellido está vacio.</span>";
                txtPApellido.Focus();
                return;
            }
            else if (txtPNombre.Text.Trim() == string.Empty)
            {
                litError.Text = "<span class=\"text-danger text-bold\">El primer nombre está vacio.</span>";
                txtSApellido.Focus();
                return;
            }
            else if (drpSexo.SelectedValue == "-1")
            {
                litError.Text = "<span class=\"text-danger text-bold\">Seleccione el sexo biológico.</span>";
                drpSexo.Focus();
                return;
            }
            else if (drpSexoIdenti.SelectedValue == "-1")
            {
                litError.Text = "<span class=\"text-danger text-bold\">Seleccione el sexo de identificación.</span>";
                drpSexoIdenti.Focus();
                return;
            }
            else if (drpPais.SelectedValue == "-1")
            {
                litError.Text = "<span class=\"text-danger text-bold\">Seleccione el país.</span>";
                drpPais.Focus();
                return;
            }
            else if (drpNacionalidadCot.SelectedValue == "-1")
            {
                litError.Text = "<span class=\"text-danger text-bold\">Seleccione la nacionalidad.</span>";
                drpNacionalidadCot.Focus();
                return;
            }
            
            if (drpDepartamentoLugar.Enabled)
            {
                if (drpDepartamentoLugar.SelectedValue == "-1")
                {
                    litError.Text = "<span class=\"text-danger text-bold\">Seleccione el departamento (Lugar).</span>";
                    drpSexoIdenti.Focus();
                    return;
                }
                else if (drpDepartamentoLugar.SelectedValue != "-1" && drpMunicipioLugar.SelectedValue == "-1")
                {
                    litError.Text = "<span class=\"text-danger text-bold\">Seleccione el municipio (Lugar).</span>";
                    drpSexoIdenti.Focus();
                    return;
                }
            }
            if (rwFIConvivencia.Visible)
            {
                if (txtFInicioConvivencia.Text.Trim() == string.Empty)
                {
                    litError.Text = "<span class=\"text-danger text-bold\">La fecha de inicio convivencia está vacia.</span>";
                    txtFInicioConvivencia.Focus();
                    return;
                }
                else if (!cValida.ValidaFechaFutura(txtFInicioConvivencia.Text.Trim(), 1))
                {
                    litError.Text = "<span class=\"text-danger text-bold\">La fecha de inicio convivencia no puede ser mayor al día de hoy.</span>";
                    txtFInicioConvivencia.Focus();
                    drpSexoIdenti.Focus();
                }
            }
            
            RegistrarBeneficiario(txtNoDocumentoOk.Text.Trim(),
                txtIdTipoDocumento.Text, txtTipoDocumentoOk.Text,
                txtIdTipoParentesco.Text, txtParentescoOk.Text,
                txtFechaNacimientoOk.Text);
        }        
    }

    private void RegistrarBeneficiario(string NoDocumento,string TipoDocumento,string NombreTipoDocumento,
            string TipoParentesco,string NombreParentesco, string FechaNacimiento)
    {
        DataTable dt = cAFE.EstructuraBeneficiarios();
        DataRow dr;
        string DepartamentoLugar;
        string MunicipioLugar;

        bool bExiste = false;
        if (!drpDepartamentoLugar.Enabled)
        {
            DepartamentoLugar = drpPais.SelectedItem.Text;
            MunicipioLugar = drpPais.SelectedItem.Text;
        }
        else
        {
            DepartamentoLugar = drpDepartamentoLugar.SelectedItem.Text;
            MunicipioLugar = drpMunicipioLugar.SelectedItem.Text;
        }

        if (Session["BeneficiariosAE"] != null)
        {
            dt = (DataTable)Session["BeneficiariosAE"];

            DataRow[] rDatos = dt.Select("BeneficiarioId = '" + NoDocumento + "'");
            if (rDatos.Length > 0)
            {
                

                foreach (DataRow row in rDatos)
                {
                    row["BeneficiarioTipoId"] = TipoDocumento;
                    row["NombreBeneficiarioTipoId"] = NombreTipoDocumento;
                    row["Nombre1"] = txtPNombre.Text.ToUpper();
                    row["Nombre2"] = txtSNombre.Text.ToUpper();
                    row["Apellido1"] = txtPApellido.Text.ToUpper();
                    row["Apellido2"] = txtSApellido.Text.ToUpper();
                    row["NombreCompleto"] = txtPNombre.Text.ToUpper() + " " + txtSNombre.Text.ToUpper();
                    row["ApellidoCompleto"] = txtPApellido.Text.ToUpper() + " " + txtSApellido.Text.ToUpper();
                    row["IdParentesco"] = TipoParentesco;
                    row["Parentesco"] = NombreParentesco;
                    row["FechaNacimiento"] = FechaNacimiento;
                    row["DptoLugar"] = drpDepartamentoLugar.SelectedValue;
                    row["DepartamentoLugar"] = DepartamentoLugar;   //Nombre
                    row["CiudadLugar"] = drpMunicipioLugar.SelectedValue;
                    row["MunicipioLugar"] = MunicipioLugar;        //Nombre
                    row["IdGenero"] = drpSexo.SelectedValue;
                    row["IdGeneroIdent"] = drpSexoIdenti.SelectedValue;
                    row["SexoOtro"] = txtSexoIndent.Text.Trim();
                    row["IdNacionalidad"] = drpNacionalidadCot.SelectedValue;
                    row["Nacionalidad"] = drpNacionalidadCot.SelectedItem.Text;
                    row["IdPais"] = drpPais.SelectedValue;
                    row["Pais"] = drpPais.SelectedItem.Text;
                    row["FInicioConvivencia"] = rwFIConvivencia.Visible ? txtFInicioConvivencia.Text.Trim(): string.Empty;

                    row["AplicaUPC"] = txtUpc.Text.Trim();
                    row["ValorUpc"] = txtValorUpc.Text.Trim();
                    row["CategoriaUpc"] = txtIdCategoria.Text.Trim();

                    //Cuando es SI debe tomar los datos que ingresan para el beneficiario
                    if (rblReplicar.SelectedValue.ToUpper() == "SI")
                    {
                        row["IdEtnia"] = ctrContacto1.IdEtnia;
                        row["ComunidadIndigena"] = ctrContacto1.ComunidadIndig;
                        row["Discapacidad"] = ctrContacto1.Discapacidad;
                        row["Categoria"] = ctrContacto1.Categoria;
                        row["Telefono"] = ctrContacto1.Telefono;
                        row["Celular"] = ctrContacto1.Celular;
                        row["Correo"] = ctrContacto1.Correo;
                        row["TieneEncuestaSisben"] = ctrContacto1.TieneEncuestaSisben;
                        row[/*"IdSisben"*/"ClasificacionSisben"] = ctrContacto1.ClasificacionSisben;
                        row["NivelClasificacionSisben"] = ctrContacto1.NivelClasificacionSisben;
                        row["GrupoClasificacionSisben"] = ctrContacto1.GrupoClasificacionSisben;

                        row["IdPoblacionE"] = ctrContacto1.PoblacionEspecialSisben;
                        row["CodigoPoblacionE"] = ctrContacto1.CodigoPoblacionEspecial;
                        row["Direccion"] = ctrContacto1.Direccion;
                        row["Dpto"] = ctrContacto1.DptoContacto;
                        row["DepartamentoContacto"] = ctrContacto1.NombreDptoContacto;
                        row["Ciudad"] = ctrContacto1.CiudadContacto;
                        row["MunicipioContacto"] = ctrContacto1.NombreCiudadContacto;
                        row["IdZona"] = ctrContacto1.Zona;
                        row["LocalidadComuna"] = ctrContacto1.LocalidadComu;
                        row["IdIps"] = ctrContacto1.Ips;
                        row["CodigoIps"] = ctrContacto1.CodigoIps;
                    }
                    else if (rblReplicar.SelectedValue.ToUpper() == "NO")
                    {
                        //Aqui debo pasar los datos de Datos complementarios del cotizante al beneficiario
                        row["IdEtnia"] = string.Empty;
                        row["ComunidadIndigena"] = string.Empty;
                        row["Discapacidad"] = string.Empty;
                        row["Categoria"] = string.Empty;
                        row["Telefono"] = string.Empty;
                        row["Celular"] = string.Empty;
                        row["Correo"] = string.Empty;
                        
                        row["TieneEncuestaSisben"] = string.Empty;
                        row["ClasificacionSisben"] = string.Empty;
                        row["NivelClasificacionSisben"] = string.Empty;
                        row["GrupoClasificacionSisben"] = string.Empty;

                        row["IdPoblacionE"] = string.Empty;
                        row["CodigoPoblacionE"] = string.Empty;
                        row["Direccion"] = string.Empty;
                        row["Dpto"] = string.Empty;
                        row["DepartamentoContacto"] = string.Empty;
                        row["Ciudad"] = string.Empty;
                        row["MunicipioContacto"] = string.Empty;
                        row["IdZona"] = string.Empty;
                        row["LocalidadComuna"] = string.Empty;
                        row["IdIps"] = string.Empty;
                        row["CodigoIps"] = string.Empty;
                    }
                    row["RutaArchivos"] = string.Join("|", (List<string>)Session["rutas"]);
                    row["RutaArchivosBD"] = string.Join("|", (List<string>)Session["rutasBD"]);
                    row["ReplicarDC"] = rblReplicar.SelectedValue;
                }
                bExiste = true;
            }
        }

        if (!bExiste)
        {
            dr = dt.NewRow();
            dr["BeneficiarioId"] = NoDocumento;
            dr["BeneficiarioTipoId"] = TipoDocumento;
            dr["NombreBeneficiarioTipoId"] = NombreTipoDocumento;
            dr["Nombre1"] = txtPNombre.Text.ToUpper();
            dr["Nombre2"] = txtSNombre.Text.ToUpper();
            dr["Apellido1"] = txtPApellido.Text.ToUpper();
            dr["Apellido2"] = txtSApellido.Text.ToUpper();
            dr["NombreCompleto"] = txtPNombre.Text.ToUpper() + " " + txtSNombre.Text.ToUpper();
            dr["ApellidoCompleto"] = txtPApellido.Text.ToUpper() + " " + txtSApellido.Text.ToUpper();
            dr["IdParentesco"] = TipoParentesco;
            dr["Parentesco"] = NombreParentesco;
            dr["FechaNacimiento"] = FechaNacimiento;
            dr["DptoLugar"] = drpDepartamentoLugar.SelectedValue;
            dr["DepartamentoLugar"] = DepartamentoLugar;
            dr["CiudadLugar"] = drpMunicipioLugar.SelectedValue;
            dr["MunicipioLugar"] = MunicipioLugar;        //Nombre
            dr["IdGenero"] = drpSexo.SelectedValue;
            dr["IdGeneroIdent"] = drpSexoIdenti.SelectedValue;
            dr["SexoOtro"] = txtSexoIndent.Text.Trim();
            dr["IdNacionalidad"] = drpNacionalidadCot.SelectedValue;
            dr["Nacionalidad"] = drpNacionalidadCot.SelectedItem.Text;
            dr["IdPais"] = drpPais.SelectedValue;
            dr["Pais"] = drpPais.SelectedItem.Text;
            dr["FInicioConvivencia"] = rwFIConvivencia.Visible ? txtFInicioConvivencia.Text.Trim() : string.Empty;

            dr["AplicaUPC"] = txtUpc.Text.Trim();
            dr["ValorUpc"] = txtValorUpc.Text.Trim();
            dr["CategoriaUpc"] = txtIdCategoria.Text.Trim();

            if (rblReplicar.SelectedValue.ToUpper() == "SI")
            {
                dr["IdEtnia"] = ctrContacto1.IdEtnia;
                dr["ComunidadIndigena"] = ctrContacto1.ComunidadIndig;
                dr["Discapacidad"] = ctrContacto1.Discapacidad;
                dr["Categoria"] = ctrContacto1.Categoria;
                dr["Telefono"] = ctrContacto1.Telefono;
                dr["Celular"] = ctrContacto1.Celular;
                dr["Correo"] = ctrContacto1.Correo;
                dr["TieneEncuestaSisben"] = ctrContacto1.TieneEncuestaSisben;
                dr["ClasificacionSisben"] = ctrContacto1.ClasificacionSisben;
                dr["NivelClasificacionSisben"] = ctrContacto1.NivelClasificacionSisben;
                dr["GrupoClasificacionSisben"] = ctrContacto1.GrupoClasificacionSisben;
                dr["IdPoblacionE"] = ctrContacto1.PoblacionEspecialSisben;
                dr["CodigoPoblacionE"] = ctrContacto1.CodigoPoblacionEspecial;
                dr["Direccion"] = ctrContacto1.Direccion;
                dr["Dpto"] = ctrContacto1.DptoContacto; //Residencia o Contacto
                dr["DepartamentoContacto"] = ctrContacto1.NombreDptoContacto;
                dr["MunicipioContacto"] = ctrContacto1.NombreCiudadContacto;
                dr["Ciudad"] = ctrContacto1.CiudadContacto;
                dr["IdZona"] = ctrContacto1.Zona;
                dr["LocalidadComuna"] = ctrContacto1.LocalidadComu;
                dr["IdIps"] = ctrContacto1.Ips;
                dr["CodigoIps"] = ctrContacto1.CodigoIps;
            }            

            dr["RutaArchivos"] = string.Join("|", (List<string>)Session["rutas"]);
            dr["RutaArchivosBD"] = string.Join("|", (List<string>)Session["rutasBD"]);
            dr["ReplicarDC"] = rblReplicar.SelectedValue;
          
            dt.Rows.Add(dr);
        }

        if (dt.Rows.Count > 0)
        {
            //ctrGrupoFamiliar1.LlenarGrillaGrupoFamiliar(dt);
            Session["BeneficiariosAE"] = dt;
            grBeneficiarios.DataSource = dt;
            grBeneficiarios.DataBind();
        }

        pnlGFBeneficiarios.Visible = false;
        pnlGrupoFamiliar.Visible = true;
        Session["UpdateBeneficiario"] = null;
        LimpiarCamposDatosBasicos();
    }

    protected void drpDepartamentoLugar_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpDepartamentoLugar.SelectedValue != "-1")
        {
            ConsultarCiudadXDepartamento(drpDepartamentoLugar.SelectedValue);
            drpMunicipioLugar.Focus();
        }
    }

    private void ConsultarCiudadXDepartamento(string Depto)
    {
        if (cLogicaNew.ConsultaCiudadDepartamentosLugar(Depto)) // Convert.ToInt16(cUsuario.Regimen)))
        {
            lstMunicipio = new ListItem("Seleccionar", "-1");

            drpMunicipioLugar.DataSource = cLogicaNew.DtDatos;
            drpMunicipioLugar.DataTextField = "Nombre";
            drpMunicipioLugar.DataValueField = "valor";
            drpMunicipioLugar.DataBind();
            drpMunicipioLugar.Items.Add(lstMunicipio);
            drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue("-1"));
        }
    }

    protected void grBeneficiarios_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.Pager)
        {
            e.Row.Cells[9].Visible = false;
        }
    }

    protected void drpPais_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPais.SelectedValue != "-1")
        {
            if (drpPais.SelectedValue != "48")
            {
                drpDepartamentoLugar.Enabled = drpMunicipioLugar.Enabled = false;
            }
            else
            {
                drpDepartamentoLugar.Enabled = drpMunicipioLugar.Enabled = true;
                drpNacionalidadCot.Focus();
            }
        }
    }
}