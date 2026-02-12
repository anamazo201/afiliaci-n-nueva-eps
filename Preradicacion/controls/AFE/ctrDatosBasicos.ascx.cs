using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrDatosBasicos : System.Web.UI.UserControl
{
    protected ListItem lstDptoLugar = new ListItem("Seleccionar", "-1");
    csLogic cLogica = new csLogic();
    protected ListItem lstNacionalidad = new ListItem("Seleccionar", "-1");
    protected ListItem lstPais = new ListItem("Seleccionar", "-1");
    protected ListItem lstCot = new ListItem("Seleccionar", "-1");
    protected ListItem lstMunicipio = new ListItem("Seleccionar", "-1");

    public string IdTipoDocumento
    {
        get { return drpTipoDocumentoCot.SelectedValue; }
        set { 
            drpTipoDocumentoCot.SelectedIndex = drpTipoDocumentoCot.Items.IndexOf(drpTipoDocumentoCot.Items.FindByValue(Convert.ToString(value)));
            if (Convert.ToString(value) == "4" || Convert.ToString(value) == "7" ||
                Convert.ToString(value) == "8" || Convert.ToString(value) == "10")
            {
                drpDepartamentoLugar.Enabled = drpMunicipioLugar.Enabled = false;
            }
        }
    }

    public string NoDocumeno
    {
        get { return txtNoDocumentoCot.Text.Trim(); }
        set { txtNoDocumentoCot.Text = value; }
    }

    public string PApellido
    {
        get { return txtPApellido.Text.Trim().ToUpper(); }
        set { txtPApellido.Text = value; }
    }

    public string SApellido
    {
        get { return txtSApellido.Text.Trim().ToUpper(); }
        set { txtSApellido.Text = value; }
    }

    public string PNombre
    {
        get { return txtPNombre.Text.Trim().ToUpper(); }
        set { txtPNombre.Text = value; }
    }

    public string SNombre
    {
        get { return txtSNombre.Text.Trim().ToUpper(); }
        set { txtSNombre.Text = value; }
    }

    public string SexoBilogico
    {
        get { return drpSexo.SelectedValue; }
        set { drpSexo.SelectedIndex = drpSexo.Items.IndexOf(drpSexo.Items.FindByValue(Convert.ToString(value))); }
    }

    public string SexoIdentificacion
    {
        get { return drpSexoIdenti.SelectedValue; }
        set { drpSexoIdenti.SelectedIndex = drpSexoIdenti.Items.IndexOf(drpSexoIdenti.Items.FindByValue(Convert.ToString(value))); }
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

    public string DptoLugar
    {
        get { return drpDepartamentoLugar.SelectedValue; }
        set { 
            drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue(Convert.ToString(value)));
            drpDepartamentoLugar_SelectedIndexChanged(null, null);
        }
    }

    public string MunicipioLugar
    {
        get { return drpMunicipioLugar.SelectedValue; }
        set { drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue(Convert.ToString(value))); }
    }

    public string FechaNacimiento
    {
        get { return txtFNacimiento.Text.Trim(); }
        set { txtFNacimiento.Text = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            
        }
    }

    public void InicializarControlesDatosBasicos()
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

        if (cLogica.ConsultaNacionalidad())
        {
            drpNacionalidadCot.DataSource = cLogica.Ds.Tables[0];
            drpNacionalidadCot.DataTextField = "Pais";
            drpNacionalidadCot.DataValueField = "Id";
            drpNacionalidadCot.DataBind();
            drpNacionalidadCot.Items.Add(lstNacionalidad);
            drpNacionalidadCot.SelectedIndex = drpNacionalidadCot.Items.IndexOf(drpNacionalidadCot.Items.FindByValue("-1"));

            drpPais.DataSource = cLogica.Ds.Tables[0];
            drpPais.DataTextField = "Pais";
            drpPais.DataValueField = "Id";
            drpPais.DataBind();
            drpPais.Items.Add(lstPais);
            drpPais.SelectedIndex = drpPais.Items.IndexOf(drpPais.Items.FindByValue("-1"));
        }

        if (Session["TiposDocumentosAE"] != null)
        {
            drpTipoDocumentoCot.DataSource = ((DataSet)Session["TiposDocumentosAE"]).Tables[0];
            drpTipoDocumentoCot.DataTextField = "Descripcion";
            drpTipoDocumentoCot.DataValueField = "IdTipo";
            drpTipoDocumentoCot.DataBind();
            drpTipoDocumentoCot.Items.Add(lstCot);
            drpTipoDocumentoCot.SelectedIndex = drpTipoDocumentoCot.Items.IndexOf(drpTipoDocumentoCot.Items.FindByValue("-1"));
        }
    }
    public string GuardarDatosBasicosCotizante(DataTable dtCotizante)
    {
        string sMsj = string.Empty;
        string DepartamentoLugar;
        string MunicipioLugar;
        try
        {
            //Si el tipo de documento es CE,PS,PT o SC, en departamento y municipio 
            //se debe poner lo que hallan seleccionado en Pais

            if ((IdTipoDocumento == "4" || IdTipoDocumento == "7" ||
                IdTipoDocumento == "8" || IdTipoDocumento == "10") ||
                    (!drpDepartamentoLugar.Enabled))
            {
                DepartamentoLugar = drpPais.SelectedItem.Text;
                MunicipioLugar = drpPais.SelectedItem.Text;
            }
            else
            {
                if (drpDepartamentoLugar.SelectedValue =="-1")
                {
                    return "Seleccione el departamento";
                }
                else if (drpMunicipioLugar.SelectedValue == "-1")
                {
                    return "Seleccione el municipio";
                }
                else
                {
                    DepartamentoLugar = drpDepartamentoLugar.SelectedItem.Text;
                    MunicipioLugar = drpMunicipioLugar.SelectedItem.Text;
                }                
            }

            DataRow[] rDatos = dtCotizante.Select("TipoBeneficiario = 0");
            if (rDatos.Length > 0)
            {
                foreach (DataRow row in rDatos)
                {
                    row["Nombre1"] = txtPNombre.Text.Trim().ToUpper(); 
                    row["Nombre2"] = txtSNombre.Text.Trim().ToUpper();
                    row["Apellido1"] = txtPApellido.Text.Trim().ToUpper();
                    row["Apellido2"] = txtSApellido.Text.Trim().ToUpper();
                    row["IdGenero"] = drpSexo.SelectedValue;
                    row["IdGeneroIdent"] = drpSexoIdenti.SelectedValue;
                    row["IdNacionalidad"] = drpNacionalidadCot.SelectedValue;
                    row["Nacionalidad"] = drpNacionalidadCot.SelectedItem.Text;
                    row["IdPais"] = drpPais.SelectedValue;
                    row["Pais"] = drpPais.SelectedItem.Text;
                    row["DptoLugar"] = drpDepartamentoLugar.SelectedValue;
                    row["DepartamentoLugar"] = DepartamentoLugar;//drpDepartamentoLugar.SelectedItem.Text;
                    row["CiudadLugar"] = drpMunicipioLugar.SelectedValue;
                    row["MunicipioLugar"] = MunicipioLugar; // drpMunicipioLugar.SelectedItem.Text;
                    row["FechaNacimiento"] = txtFNacimiento.Text;

                }
                Session["DatosCapturaAE"] = dtCotizante;
            }
            else
            {
                sMsj = "No existe Cotizante en el Grupo familiar, por favor verifique.";
            }
        }
        catch (Exception ex)
        {
            sMsj = ex.Message;

        }

        return sMsj;
    }

    //public void Title(string Title)
    //{
    //    lbltitle.Text = Title;
    //}
    public int CalcularPorcentaje(int paso, int totalCampos)
    {
        int llenos = 0;
        int porcentaje = 0;
        
        if (paso == 2)
        {
            if (!(drpTipoDocumentoCot.SelectedValue != "-1")) llenos++;
            if (!string.IsNullOrWhiteSpace(txtNoDocumentoCot.Text)) llenos++;
            if (!string.IsNullOrWhiteSpace(txtPApellido.Text)) llenos++;

            porcentaje = (int)(((double)llenos / totalCampos) * 100);
            Session["PorDatosBasicos"] = porcentaje;
        }
        
        return porcentaje;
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
        if (cLogica.ConsultaCiudadDepartamentosLugar(Depto))
        {
            lstMunicipio = new ListItem("Seleccionar", "-1");

            drpMunicipioLugar.DataSource = cLogica.DtDatos;
            drpMunicipioLugar.DataTextField = "Nombre";
            drpMunicipioLugar.DataValueField = "valor";
            drpMunicipioLugar.DataBind();
            drpMunicipioLugar.Items.Add(lstMunicipio);
            drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue("-1"));
        }
    }

    //protected void drpNacionalidadCot_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (drpNacionalidadCot.SelectedValue=="48")
    //    {
    //        drpPais.SelectedIndex = drpPais.Items.IndexOf(drpPais.Items.FindByValue("48"));
    //    }
    //}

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
            drpDepartamentoLugar.SelectedIndex = drpDepartamentoLugar.Items.IndexOf(drpDepartamentoLugar.Items.FindByValue("-1"));
            drpMunicipioLugar.SelectedIndex = drpMunicipioLugar.Items.IndexOf(drpMunicipioLugar.Items.FindByValue("-1"));
        }
    }
}