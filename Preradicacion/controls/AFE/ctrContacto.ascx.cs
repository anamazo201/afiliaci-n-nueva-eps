using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrContacto : System.Web.UI.UserControl
{
    csLogic cLogica = new csLogic();
    protected ListItem lstDptoLugar = new ListItem("Seleccionar", "-1");
    protected ListItem lstMunicipio = new ListItem("Seleccionar", "-1");
    protected ListItem lstIps = new ListItem("Seleccionar", "-1");
    protected ListItem lstEncuesta = new ListItem("Seleccionar", "-1");
    protected ListItem lst1 = new ListItem("Seleccionar", "-1");
    protected ListItem lstAfp = new ListItem("Seleccionar", "-1");
    protected ListItem lstArl = new ListItem("Seleccionar", "-1");
    DataRow m;
    csUsuario cUsuario = new csUsuario();
    csAFE cAfe = new csAFE();
    DataRow cotizante;

    public string IdEtnia
    {
        get { return drpEtniaCot.SelectedValue; }
        set { drpEtniaCot.SelectedIndex = drpEtniaCot.Items.IndexOf(drpEtniaCot.Items.FindByValue(Convert.ToString(value))); }
    }

    public string ComunidadIndig
    {
        get { return txtComunidadIndigena.Text.Trim(); }
        set
        {
            if (drpEtniaCot.SelectedValue == "1")
                txtComunidadIndigena.Enabled = true;
            txtComunidadIndigena.Text = value;
        }
    }

    public string Discapacidad
    {
        get { return drpDiscapacidad.SelectedValue; }
        set { drpDiscapacidad.SelectedIndex = drpDiscapacidad.Items.IndexOf(drpDiscapacidad.Items.FindByValue(Convert.ToString(value))); }
    }

    public string Categoria
    {
        get { 
            if (drpDiscapacidad.SelectedValue == "2")
                return string.Empty;
            return drpCategoriaCot.SelectedValue; 
        }
        set { drpCategoriaCot.SelectedIndex = drpCategoriaCot.Items.IndexOf(drpCategoriaCot.Items.FindByValue(Convert.ToString(value))); }
    }

    public string Telefono
    {
        get { return txtTelefono.Text.Trim(); }
        set { txtTelefono.Text = value; }
    }

    public string Celular
    {
        get { return txtCelular.Text.Trim(); }
        set { txtCelular.Text = value; }
    }

    public string Correo
    {
        get { return txtCorreo.Text.Trim(); }
        set { txtCorreo.Text = value; }
    }

    public string TieneEncuestaSisben
    {
        get { return drpTieneEncuestaSisben.SelectedValue; }
        set { drpTieneEncuestaSisben.SelectedIndex = drpTieneEncuestaSisben.Items.IndexOf(drpTieneEncuestaSisben.Items.FindByValue(Convert.ToString(value))); }
    }
    //Este es IdSisben
    public string ClasificacionSisben
    {
        get { return drpClasificacionSisben.SelectedValue; }
        set { drpClasificacionSisben.SelectedIndex = drpClasificacionSisben.Items.IndexOf(drpClasificacionSisben.Items.FindByValue(Convert.ToString(value))); }
    }

    public string NivelClasificacionSisben //NombreClasifiSisbenNivel_Grupo
    {
        get { 
            if (drpClasificacionSisben.SelectedValue != "-1")
                return drpClasificacionSisben.SelectedItem.Text.Substring(0,1);
            return string.Empty;
        }        
    }
    public string GrupoClasificacionSisben 
    {
        get
        {
            if (drpClasificacionSisben.SelectedValue != "-1")
                return drpClasificacionSisben.SelectedItem.Text.Substring(1);
            return string.Empty;
        }
    }
    public string PoblacionEspecialSisben
    {
        get { return drpPoblacionEsp.SelectedValue; }
        set { drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue(Convert.ToString(value))); }
    }

    public string CodigoPoblacionEspecial
    {
        get
        {
            if (Session["PoblacionEspecial"] != null)
            {
                m = ((DataTable)(Session["PoblacionEspecial"])).AsEnumerable().FirstOrDefault(r => r["IdPoblacionE"].ToString() == drpPoblacionEsp.SelectedValue);
                if (m != null)
                    return m["Numero"].ToString();
            }
            return string.Empty;
        }
    }

    public string Arl
    {
        get {
            if (drpArl.SelectedValue != "-1")
                return drpArl.SelectedValue;
            return string.Empty;
        }
        set { drpArl.SelectedIndex = drpArl.Items.IndexOf(drpArl.Items.FindByValue(Convert.ToString(value))); }
    }

    public string NombreArl
    {
        get { 
            if (Session["Arl"]!=null)
            {
                m = ((DataTable)(Session["Arl"])).AsEnumerable().FirstOrDefault(r => r["IdArl"].ToString() == drpArl.SelectedValue);
                if (m!=null)
                    return m["NombreAbreviado"].ToString();
            }
            return string.Empty;
        }        
    }

    public string Afp
    {
        get {
            if (drpAfp.SelectedValue != "-1")
                return drpAfp.SelectedValue;
            return string.Empty;
        }
        set { drpAfp.SelectedIndex = drpAfp.Items.IndexOf(drpAfp.Items.FindByValue(Convert.ToString(value))); }
    }

    public string NombreAfp
    {
        get {
            if (drpAfp.SelectedValue == "-1")
                return string.Empty;
            return drpAfp.SelectedItem.Text; 
        }        

    }
    public string Salario
    {
        get { return txtSalario.Text.Trim().Replace(".","").Replace(",",""); }
        set { txtSalario.Text = value; }
    }

    public string TarifaCont
    {
        get { return txtTarifaContribucion.Text.Trim().Replace(".", "").Replace(",", ""); }
        set { txtTarifaContribucion.Text = value; }
    }

    public string Direccion
    {
        get { return ctrDireccion1.RetornarDireccion(); }
        set { ctrDireccion1.Direccion = value; }
    }

    public string DptoContacto
    {
        get { return drpDptoContacto.SelectedValue; }
        set { drpDptoContacto.SelectedIndex = drpDptoContacto.Items.IndexOf(drpDptoContacto.Items.FindByValue(Convert.ToString(value))); }
    }

    public string NombreDptoContacto
    {
        get { return drpDptoContacto.SelectedItem.Text; }
       
    }

    public string CiudadContacto
    {
        get { return drpCiudadContacto.SelectedValue; }
        set
        {
            drpDptoContacto_SelectedIndexChanged(null, null);
            drpCiudadContacto.SelectedIndex = drpCiudadContacto.Items.IndexOf(drpCiudadContacto.Items.FindByValue(Convert.ToString(value)));
        }
    }

    public string NombreCiudadContacto
    {
        get {
            if (drpCiudadContacto.SelectedItem == null)
                return string.Empty;
            return drpCiudadContacto.SelectedItem.Text; 
        }       
    }

    public string Zona
    {
        get { return drpZona.SelectedValue; }
        set { drpZona.SelectedIndex = drpZona.Items.IndexOf(drpZona.Items.FindByValue(Convert.ToString(value))); }
    }

    public string LocalidadComu
    {
        get { return txtLocalidad.Text.Trim(); }
        set { txtLocalidad.Text = value; }
    }

    public string Ips
    {
        get { return drpIps.SelectedValue; }
        set
        {
            drpCiudadContacto_SelectedIndexChanged(null, null);
            drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue(Convert.ToString(value)));
        }
    }

    public string CodigoIps
    {
        get
        {
            if (Session["Ips"] != null)
            {
                m = ((DataTable)(Session["Ips"])).AsEnumerable().FirstOrDefault(r => r["IdIps"].ToString() == drpIps.SelectedValue);
                if (m != null)
                    return m["Codigoafiliacion"].ToString();
            }
            return string.Empty;
        }
    }

    public string TieneBeneficiario
    {
        get { return rblAgregarBeneficiario.SelectedValue.ToUpper(); }
        //set { drpArl.SelectedIndex = drpArl.Items.IndexOf(drpArl.Items.FindByValue(Convert.ToString(value))); }
    }

    public void CargarTablasParametricas(string Regimen)
    {
        if (Regimen == "1") //Subsidiado
        {
            DataRow cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
            if (cotizante != null)
            {
                if (cotizante["ContribucionSoli"].ToString() == "1") //SI
                {
                    Regimen = "2"; //Mostrar la D
                    drpPoblacionEsp.Enabled = false;
                    drpTieneEncuestaSisben.SelectedIndex = drpTieneEncuestaSisben.Items.IndexOf(drpTieneEncuestaSisben.Items.FindByValue("1"));
                    //drpPoblacionEsp.Enabled = true;
                }
                else
                {
                    //Si es NO, mostrar 
                    Regimen = "1";
                    txtTarifaContribucion.Enabled = false;
                    //drpPoblacionEsp.Enabled = false;
                }
            }
        }        
        else
        {
            //DE ACUERDO A LA PARAMETRIZACION DEBE VISULIZARCE Afiliacion subsidiada
            Regimen = "1";
        }

        if (cLogica.ConsultaSisbenXTipoAfiliacion(Regimen))
        {
            drpClasificacionSisben.DataSource = cLogica.DtDatos;
            drpClasificacionSisben.DataTextField = "Codigo";
            drpClasificacionSisben.DataValueField = "IdSisbenAfil";
            drpClasificacionSisben.DataBind();
            drpClasificacionSisben.Items.Add(lstEncuesta);
            drpClasificacionSisben.SelectedIndex = drpClasificacionSisben.Items.IndexOf(drpClasificacionSisben.Items.FindByValue("-1"));
        }

        if (cLogica.ConsultaDepartamentosLugar())
        {
            drpDptoContacto.DataSource = cLogica.DtDatos;
            drpDptoContacto.DataTextField = "Nombre";
            drpDptoContacto.DataValueField = "DepartamentoId";
            drpDptoContacto.DataBind();
            drpDptoContacto.Items.Add(lstDptoLugar);
            drpDptoContacto.SelectedIndex = drpDptoContacto.Items.IndexOf(drpDptoContacto.Items.FindByValue("-1"));
            Session["DepartamentosLugar"] = cLogica.DtDatos;
        }

        if (cLogica.ConsultaPoblacionEspecial())
        {
            drpPoblacionEsp.DataSource = cLogica.DtDatos;
            drpPoblacionEsp.DataTextField = "Descripcion";
            drpPoblacionEsp.DataValueField = "IdPoblacionE";
            drpPoblacionEsp.DataBind();
            drpPoblacionEsp.Items.Add(lst1);
            drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
            Session["PoblacionEspecial"] = cLogica.DtDatos;
        }

        if (cLogica.Administradoras())
        {
            drpAfp.DataSource = cLogica.Ds.Tables[0];
            drpAfp.DataTextField = "Nombre";
            drpAfp.DataValueField = "IdAfp";
            drpAfp.DataBind();
            drpAfp.Items.Add(lstAfp);
            drpAfp.SelectedIndex = drpAfp.Items.IndexOf(drpAfp.Items.FindByValue("-1"));

            drpArl.DataSource = cLogica.Ds.Tables[1];
            drpArl.DataTextField = "Nombre";
            drpArl.DataValueField = "IdArl";
            drpArl.DataBind();
            drpArl.Items.Add(lstArl);
            drpArl.SelectedIndex = drpArl.Items.IndexOf(drpArl.Items.FindByValue("-1"));
            Session["Arl"] = cLogica.Ds.Tables[1];
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];

        if (!IsPostBack)
        {
            //SI ES INCLUSION
            cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
            if (cotizante["TipoAfiliacionBD"].ToString() == "2")
            {
                txtSalario.Enabled = txtTarifaContribucion.Enabled = drpAfp.Enabled = drpArl.Enabled = false;
                cAfe.SetFieldRequired(litTarifa, rfvTarifa, false);
                cAfe.SetFieldRequired(litSalario, rfvSalario, false);
                cAfe.SetFieldRequired(litAFP, rfvAfp, false);
                cAfe.SetFieldRequired(litARL, rfvArl, false);
                //cAfe.SetFieldRequired(litTelefono, rfvTelefono, false);
                cAfe.SetFieldRequired(LitClasfSisben, rfvClasfSisben, false);
                if (cUsuario.Regimen == "2")   //Contributivo
                {                    
                    drpTieneEncuestaSisben.SelectedIndex = drpTieneEncuestaSisben.Items.IndexOf(drpTieneEncuestaSisben.Items.FindByValue("2"));
                    drpTieneEncuestaSisben_SelectedIndexChanged(sender, e);
                    drpPoblacionEsp.Enabled = drpTieneEncuestaSisben.Enabled = false;
                    cAfe.SetFieldRequired(LitEncuestaSisben, rfvEncuestaSisben, false);
                }
                else
                {
                    //Se incluyo esta validacion
                    if (cotizante["ContribucionSoli"].ToString() == "1") //SI
                    {
                        cAfe.SetFieldRequired(litTarifa, rfvTarifa, true);
                        txtTarifaContribucion.Enabled = true;
                        drpTieneEncuestaSisben.SelectedIndex = drpTieneEncuestaSisben.Items.IndexOf(drpTieneEncuestaSisben.Items.FindByValue("1"));
                        drpTieneEncuestaSisben_SelectedIndexChanged(sender, e);
                        drpTieneEncuestaSisben.Enabled = false;
                        cAfe.SetFieldRequired(LitClasfSisben, rfvClasfSisben, true);
                    }
                    else
                    {
                        cAfe.SetFieldRequired(LitClasfSisben, rfvClasfSisben, false);
                        cAfe.SetFieldRequired(LitEncuestaSisben, rfvEncuestaSisben, true);
                    }
                }
            }
            else
            {
                if (cUsuario.Regimen == "1")        //Subsidiado
                {
                    //cAfe.SetFieldRequired(litTelefono, rfvTelefono, true);
                    cAfe.SetFieldRequired(litTarifa, rfvTarifa, false);
                    //cAfe.SetFieldRequired(litLocalidad, rfvLocalidad, true);
                    cAfe.SetFieldRequired(litSalario, rfvSalario, false);
                    cAfe.SetFieldRequired(litAFP, rfvAfp, false);
                    cAfe.SetFieldRequired(litARL, rfvArl, false);
                    drpAfp.Enabled = drpArl.Enabled = false;

                    if (cotizante["ContribucionSoli"].ToString() == "1") //SI
                    {
                        cAfe.SetFieldRequired(litTarifa, rfvTarifa, true);
                        drpTieneEncuestaSisben.SelectedIndex = drpTieneEncuestaSisben.Items.IndexOf(drpTieneEncuestaSisben.Items.FindByValue("1"));
                        drpTieneEncuestaSisben_SelectedIndexChanged(sender, e);
                        drpTieneEncuestaSisben.Enabled = false;
                        cAfe.SetFieldRequired(LitClasfSisben, rfvClasfSisben, true);                        
                    }
                    else
                    {
                        cAfe.SetFieldRequired(LitClasfSisben, rfvClasfSisben, false);
                        cAfe.SetFieldRequired(LitEncuestaSisben, rfvEncuestaSisben, true);
                    }
                }
                else if (cUsuario.Regimen == "2")   //Contributivo
                {
                    //cAfe.SetFieldRequired(litTelefono, rfvTelefono, false);
                    cAfe.SetFieldRequired(litTarifa, rfvTarifa, false);
                    cAfe.SetFieldRequired(litSalario, rfvSalario, true);
                    //cAfe.SetFieldRequired(litLocalidad, rfvLocalidad, false);
                    cAfe.SetFieldRequired(litAFP, rfvAfp, true);
                    cAfe.SetFieldRequired(litARL, rfvArl, true);
                    cAfe.SetFieldRequired(LitClasfSisben, rfvClasfSisben, false);
                    cAfe.SetFieldRequired(LitEncuestaSisben, rfvEncuestaSisben, false);

                    drpTieneEncuestaSisben.SelectedIndex = drpTieneEncuestaSisben.Items.IndexOf(drpTieneEncuestaSisben.Items.FindByValue("2"));
                    drpTieneEncuestaSisben_SelectedIndexChanged(sender, e);

                    //Inhabilitar Campos
                    drpPoblacionEsp.Enabled = drpTieneEncuestaSisben.Enabled = txtTarifaContribucion.Enabled = false;
                }
            }            
        }
    }
    public void PintarDatosBenefiarioEditado(DataRow[] rBeneficiario)
    {
        if (rBeneficiario != null)
        {
            IdEtnia = rBeneficiario[0]["IdEtnia"].ToString();
            ComunidadIndig = rBeneficiario[0]["ComunidadIndigena"].ToString();
            Discapacidad = rBeneficiario[0]["Discapacidad"].ToString();
            Categoria = rBeneficiario[0]["Categoria"].ToString();
            Telefono = rBeneficiario[0]["Telefono"].ToString();
            Celular = rBeneficiario[0]["Celular"].ToString();
            Correo = rBeneficiario[0]["Correo"].ToString();
            TieneEncuestaSisben = rBeneficiario[0]["TieneEncuestaSisben"].ToString();
            ClasificacionSisben = rBeneficiario[0]["ClasificacionSisben"].ToString();
            PoblacionEspecialSisben = rBeneficiario[0]["IdPoblacionE"].ToString();
            Direccion = rBeneficiario[0]["Direccion"].ToString();
            DptoContacto = rBeneficiario[0]["Dpto"].ToString();
            CiudadContacto = rBeneficiario[0]["Ciudad"].ToString();
            Zona = rBeneficiario[0]["IdZona"].ToString();
            LocalidadComu = rBeneficiario[0]["LocalidadComuna"].ToString();
            Ips = rBeneficiario[0]["IdIps"].ToString();          
        }       
    }
    public string ValidaCamposVacios()
    {
        csValidation cValida = new csValidation();
        //int Salario = 35587500;
        string sRta = string.Empty;

        try
        {
            if (drpEtniaCot.SelectedValue == "1")
            {
                if (txtComunidadIndigena.Text.Trim() == string.Empty)
                {
                    sRta = "Digite comunidad";
                    txtComunidadIndigena.Focus();
                    return sRta;
                }
            }

            if (drpDiscapacidad.SelectedValue == "1")
            {
                if (drpCategoriaCot.SelectedValue == "-1")
                {
                    sRta = "Seleccione la categoría de la discapacidad.";
                    drpCategoriaCot.Focus();
                    return sRta;
                }

            }
            if (txtTelefono.Text.Trim() == string.Empty && 
                    txtCelular.Text.Trim() == string.Empty)
            {
                sRta = "Digite el teléfono o celular.";
                txtTelefono.Focus();
                return sRta;
            }

            if (txtTelefono.Text.Trim() != string.Empty)
            {
                if (!cValida.Telefono(txtTelefono.Text.Trim(), cUsuario.vTelefono))
                {
                    sRta = cValida.Mensaje;
                    txtTelefono.Focus();
                }
            }

            if (txtCelular.Text.Trim() != string.Empty)
            {
                if (!cValida.Celular(txtCelular.Text.Trim(), cUsuario.vCelular))
                {
                    sRta = cValida.Mensaje;
                    txtCelular.Focus();
                }
            }
            

            if (drpTieneEncuestaSisben.SelectedValue == "1")
            {
                if (drpClasificacionSisben.SelectedValue == "-1")
                {
                    sRta = "Seleccione la clasificacion Sisben.";
                    drpClasificacionSisben.Focus();
                    return sRta;
                }

            }
            if (drpTieneEncuestaSisben.SelectedValue == "2" && cUsuario.Regimen == "1")
            {
                if (drpPoblacionEsp.SelectedValue == "-1")
                {
                    sRta = "Seleccione el grupo población especial";
                    drpPoblacionEsp.Focus();
                    return sRta;
                }
            }
            if (ctrDireccion1.RetornarDireccion() == string.Empty)
            {
                sRta = "La dirección esta vacia.";
            }
            else if (ctrDireccion1.RetornarDireccion().Length < 7 )
            {
                sRta = "La estructura de la dirección es invalida.";
            }

            if (drpZona.SelectedValue=="-1")
            {
                sRta = "Seleccione la zona.";
                drpZona.Focus();
                return sRta;
            }

            else if (!cValida.Correo(txtCorreo.Text.Trim()))
            {
                sRta = cValida.Mensaje;
                txtCorreo.Focus();
            }
            else if (txtSalario.Text.Trim() != string.Empty)
            {
                if (Convert.ToInt32(txtSalario.Text.Trim().Replace(",", "").Replace(".", "")) < cUsuario.vSalarioMinimo
                    || Convert.ToInt32(txtSalario.Text.Trim().Replace(",", "").Replace(".", "")) > cUsuario.vSalarioMaximo)
                {
                    decimal valorMinimo = (decimal)cUsuario.vSalarioMinimo;
                    decimal valorMaximo = (decimal)cUsuario.vSalarioMaximo;
                    string formatoMinimo = valorMinimo.ToString("C");
                    string formatoMaximo = valorMaximo.ToString("C");

                    sRta = "El valor del salario es invalido, valor mínimo es: " + formatoMinimo + " y el máximo es: " + formatoMaximo;
                    txtSalario.Focus();                   
                }
                //if (Convert.ToInt32(txtSalario.Text.Trim().Replace(",","").Replace(".","")) > Salario)
                //{
                //    sRta = "El valor supera los 25 SMLV";
                //    txtSalario.Focus();
                //}
            }

            if (rwAgregarBeneficiario.Visible)
            {
                if (rblAgregarBeneficiario.SelectedValue == string.Empty)
                {
                    sRta = "Marque si o no agrega beneficiarios.";
                    //rblAgregarBeneficiario.Focus();
                }
            }
            
        }
        catch(Exception ex)
        {
            sRta = ex.Message;
        }
        
        //if (drpEtniaCot.SelectedValue =="-1")
        //{
        //    sRta = "Seleccione la etnia.";
        //    drpEtniaCot.Focus();
        //}
        //else if (drpDiscapacidad.SelectedValue == "-1")
        //{
        //    sRta = "Seleccione la discapacidad.";
        //    drpDiscapacidad.Focus();
        //}
        //else if (drpDiscapacidad.SelectedValue == "1")
        //{
        //    if (drpCategoriaCot.SelectedValue == "-1")
        //    {
        //        sRta = "Seleccione la categoría de la discapacidad.";
        //        drpEtniaCot.Focus();
        //    }

        //}

        //if (txtCorreo.Text.Trim() == string.Empty)
        //{
        //    sRta = "El correo está vacio.";
        //    txtCorreo.Focus();
        //}

        //if (sRta==string.Empty)
        //{
        //    if (!cValida.Correo(txtCorreo.Text))
        //    {
        //        sRta = cValida.Mensaje;
        //        txtCorreo.Focus();
        //    }

        //    else if (!cValida.Telefono(txtTelefono.Text.Trim()))
        //    {
        //        sRta = cValida.Mensaje;
        //        txtTelefono.Focus();
        //    }

        //    else if (!cValida.Celular(txtCelular.Text.Trim()))
        //    {
        //        sRta = cValida.Mensaje;
        //        txtCelular.Focus();
        //    }
        //    else if (drpArl.SelectedValue == "-1")
        //    {
        //        sRta = "Seleccione la ARL.";
        //        drpArl.Focus();
        //    }
        //    else if (drpAfp.SelectedValue == "-1")
        //    {
        //        sRta = "Seleccione la AFP.";
        //        drpAfp.Focus();
        //    }
        //    else if (txtSalario.Text.Trim()==string.Empty)
        //    {
        //        sRta = "Digite el salario";
        //        txtSalario.Focus();
        //    }
        //    else if (drpDptoContacto.SelectedValue == "-1")
        //    {
        //        sRta = "Seleccione el Departamento";
        //        drpDptoContacto.Focus();
        //    }
        //    else if (drpDptoContacto.SelectedValue != "-1")
        //    {
        //        if (drpCiudadContacto.SelectedValue=="-1")
        //        {
        //            sRta = "Seleccione el Municipio";
        //            drpCiudadContacto.Focus();
        //        }
        //        else if (drpIps.SelectedValue == "-1")
        //        {
        //            sRta = "Seleccione la Ips";
        //            drpIps.Focus();
        //        }

        //    }
        //}

        return sRta;
    }
    public void DatosComplementariosCotizante(bool bEstado)
    {
        rwDatosCotizante.Visible = bEstado;
    }

    public void AgregarBeneficiarios(bool bEstado)
    {
        rwAgregarBeneficiario.Visible = bEstado;
    }
    protected void drpDptoContacto_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpDptoContacto.SelectedValue != "-1")
        {
            ConsultarCiudadXDepartamento(drpDptoContacto.SelectedValue);
            drpCiudadContacto.Focus();
        }
    }

    private void ConsultarCiudadXDepartamento(string Depto)
    {
        if (cLogica.ConsultaCiudadDepartamentosLugar(Depto)) // Convert.ToInt16(cUsuario.Regimen)))
        {
            lstMunicipio = new ListItem("Seleccionar", "-1");

            drpCiudadContacto.DataSource = cLogica.DtDatos;
            drpCiudadContacto.DataTextField = "Nombre";
            drpCiudadContacto.DataValueField = "valor";
            drpCiudadContacto.DataBind();
            drpCiudadContacto.Items.Add(lstMunicipio);
            drpCiudadContacto.SelectedIndex = drpCiudadContacto.Items.IndexOf(drpCiudadContacto.Items.FindByValue("-1"));
        }
    }

    private void ConsultaIPS(Int16 Opc, string CiudadId, Int16 IdRegimen)
    {
        if (cLogica.ConsultaIps(Opc, CiudadId, IdRegimen))
        {
            drpIps.DataSource = cLogica.DtDatos;
            drpIps.DataTextField = "Nombre";
            drpIps.DataValueField = "IdIps";
            drpIps.DataBind();
            drpIps.Items.Add(lstIps);
            drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue("-1"));
            Session["Ips"] = cLogica.DtDatos;
        }
    }

    protected void drpCiudadContacto_SelectedIndexChanged(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (drpCiudadContacto.SelectedValue != "-1")
        {
            ConsultaIPS(2, drpCiudadContacto.SelectedValue, Convert.ToInt16(cUsuario.Regimen));
            drpZona.Focus();
        }
    }

    protected void drpDiscapacidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpDiscapacidad.SelectedValue != "-1")
        {
            if (drpDiscapacidad.SelectedValue == "1") //SI
                drpCategoriaCot.Enabled = true;
            else
                drpCategoriaCot.Enabled = false;
        }
    }

    protected void drpEtniaCot_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpEtniaCot.SelectedValue != "-1")
        {
            if (drpEtniaCot.SelectedValue == "1")
            {
                txtComunidadIndigena.Enabled = true;
                txtComunidadIndigena.Focus();
            }
            else
            {
                txtComunidadIndigena.Text = string.Empty;
                txtComunidadIndigena.Enabled = false;
                drpDiscapacidad.Focus();
            }
                
        }
    }

    public int CalcularPorcentaje(int paso, int totalCampos)
    {
        int llenos = 0;

        if (!(drpEtniaCot.SelectedValue != "-1")) llenos++;
        if (!(drpDiscapacidad.SelectedValue != "-1")) llenos++;
        if (!(drpTieneEncuestaSisben.SelectedValue != "-1")) llenos++;

        int porcentaje = (int)(((double)llenos / totalCampos) * 100);
        Session["PorDatosComplementarios"] = porcentaje;
        return porcentaje;
    }

    public void LimpiarCamposContacto()
    {
        drpEtniaCot.SelectedIndex = drpEtniaCot.Items.IndexOf(drpEtniaCot.Items.FindByValue("-1"));
        txtComunidadIndigena.Text = txtTelefono.Text = txtCelular.Text = txtCorreo.Text = string.Empty;
        txtSalario.Text = txtTarifaContribucion.Text = ctrDireccion1.Direccion = txtLocalidad.Text = string.Empty;
        drpDiscapacidad.SelectedIndex = drpDiscapacidad.Items.IndexOf(drpDiscapacidad.Items.FindByValue("-1"));
        drpCategoriaCot.SelectedIndex = drpCategoriaCot.Items.IndexOf(drpCategoriaCot.Items.FindByValue("-1"));
        drpTieneEncuestaSisben.SelectedIndex = drpTieneEncuestaSisben.Items.IndexOf(drpTieneEncuestaSisben.Items.FindByValue("-1"));
        //drpClasificacionSisben.Items.Clear()
        //drpClasificacionSisben.SelectedIndex = drpClasificacionSisben.Items.IndexOf(drpClasificacionSisben.Items.FindByValue("-1"));
        drpClasificacionSisben.SelectedIndex = -1;
        drpClasificacionSisben.Items.Clear();

        drpPoblacionEsp.SelectedIndex = -1;
        drpPoblacionEsp.Items.Clear();

        drpArl.SelectedIndex = -1;
        drpArl.Items.Clear();

        drpAfp.SelectedIndex = -1;
        drpAfp.Items.Clear();

        //drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
        //drpArl.SelectedIndex = drpArl.Items.IndexOf(drpArl.Items.FindByValue("-1"));
        //drpAfp.SelectedIndex = drpAfp.Items.IndexOf(drpAfp.Items.FindByValue("-1"));

        drpDptoContacto.SelectedIndex = -1;
        drpDptoContacto.Items.Clear();

        //drpDptoContacto.SelectedIndex = drpDptoContacto.Items.IndexOf(drpDptoContacto.Items.FindByValue("-1"));
        drpCiudadContacto.SelectedIndex = drpCiudadContacto.Items.IndexOf(drpCiudadContacto.Items.FindByValue("-1"));        
        drpZona.SelectedIndex = drpZona.Items.IndexOf(drpZona.Items.FindByValue("-1"));
        //drpIps.SelectedIndex = drpIps.Items.IndexOf(drpIps.Items.FindByValue("-1"));

        drpIps.SelectedIndex = -1;
        drpIps.Items.Clear();
    }

    protected void drpTieneEncuestaSisben_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTieneEncuestaSisben.SelectedValue != "-1")
        {
            if (drpTieneEncuestaSisben.SelectedValue == "1") //Si
            {
                drpClasificacionSisben.Enabled = true;
            }
            else
            {
                drpClasificacionSisben.Enabled = false;
            }
        }
        else
        {
            drpClasificacionSisben.Enabled = false;
        }
    }

    public DataTable LlenarDatosComplementarios(DataTable dt)
    {
        DataRow[] rDatos = dt.Select("TipoBeneficiario = 0");
        if (rDatos.Length > 0)
        {
            foreach (DataRow row in rDatos)
            {
                row["IdEtnia"] = IdEtnia;
                row["ComunidadIndigena"] = IdEtnia == "1" ? ComunidadIndig : string.Empty;
                row["Discapacidad"] = Discapacidad;
                row["Categoria"] = Categoria == "-1" ? string.Empty : Categoria;
                row["Telefono"] = Telefono;
                row["Celular"] = Celular;
                row["Correo"] = Correo;
                row["TieneEncuestaSisben"] = TieneEncuestaSisben;
                row["ClasificacionSisben"] = ClasificacionSisben == "-1" ? string.Empty : ClasificacionSisben;
                row[/*"ClasifiaccionSisben"*/"NivelClasificacionSisben"] = NivelClasificacionSisben;
                row["GrupoClasificacionSisben"] = GrupoClasificacionSisben == "-1" ? string.Empty : GrupoClasificacionSisben;
                row["IdPoblacionE"] = PoblacionEspecialSisben;
                row["CodigoPoblacionE"] = CodigoPoblacionEspecial;
                row["IdArl"] = Arl;
                row["Arl"] = NombreArl;
                row["IdAfp"] = Afp;
                row["Afp"] = NombreAfp;
                row["Salario"] = Salario;
                row["TarifaCont"] = TarifaCont;
                row["Direccion"] = Direccion;
                row["Dpto"] = DptoContacto;
                row["DepartamentoContacto"] = NombreDptoContacto;
                row["Ciudad"] = CiudadContacto;
                row["MunicipioContacto"] = NombreCiudadContacto;
                row["IdZona"] = Zona;
                row["LocalidadComuna"] = LocalidadComu;
                row["IdIps"] = Ips;
                row["CodigoIps"] = CodigoIps;
            }            
        }
        return dt;
    }

    protected void drpClasificacionSisben_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.Regimen =="1") //Subsidiado
        {
            if (drpClasificacionSisben.SelectedValue != "-1")
            {
                //DataRow cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
                //if (cotizante != null)
                //{
                    //if (cotizante["ContribucionSoli"].ToString() == "2")    //NO
                    //{
                    //    drpPoblacionEsp.Enabled = false;
                    //}
                    //else
                    //{
                    //    drpPoblacionEsp.Enabled = true;
                    //}
                drpPoblacionEsp.SelectedIndex = drpPoblacionEsp.Items.IndexOf(drpPoblacionEsp.Items.FindByValue("-1"));
                //}
            }
        }
    }

    protected void drpPoblacionEsp_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cUsuario.Regimen == "1") //Subsidiado
        {
            if (drpPoblacionEsp.SelectedValue != "-1")
            {
                drpClasificacionSisben.SelectedIndex = drpClasificacionSisben.Items.IndexOf(drpClasificacionSisben.Items.FindByValue("-1"));
            }
        }       
    }
}