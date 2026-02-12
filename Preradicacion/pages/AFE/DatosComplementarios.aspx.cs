using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csUsuario cUsuario = new csUsuario();
    DataRow cotizante;
    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            ctrContacto1.DatosComplementariosCotizante(true);            

            ctrContacto1.CargarTablasParametricas(cUsuario.Regimen);

            if (Session["DatosCapturaAE"] != null)
            {
                cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
                if (cotizante != null)
                {
                    //SI ES INCLUSION OCULTAR LA PREGUNTA "TIENE BENEFICIARIOS"
                    if (cotizante["TipoAfiliacionBD"].ToString() == "2")
                        ctrContacto1.AgregarBeneficiarios(false);
                    else
                        ctrContacto1.AgregarBeneficiarios(true);

                    if (cotizante["IdEtnia"].ToString() != string.Empty)
                    {
                        ctrContacto1.IdEtnia = cotizante["IdEtnia"].ToString();
                        ctrContacto1.ComunidadIndig = cotizante["ComunidadIndigena"].ToString();
                        ctrContacto1.Discapacidad = cotizante["Discapacidad"].ToString();
                        ctrContacto1.Categoria = cotizante["Categoria"].ToString() == string.Empty ? "-1" : cotizante["Categoria"].ToString();
                        ctrContacto1.Telefono = cotizante["Telefono"].ToString();
                        ctrContacto1.Celular = cotizante["Celular"].ToString();
                        ctrContacto1.Correo = cotizante["Correo"].ToString();
                        ctrContacto1.TieneEncuestaSisben = cotizante["TieneEncuestaSisben"].ToString();
                        ctrContacto1.ClasificacionSisben = cotizante["ClasificacionSisben"].ToString() == string.Empty ? "-1" : cotizante["ClasificacionSisben"].ToString();
                        ctrContacto1.PoblacionEspecialSisben = cotizante["IdPoblacionE"].ToString() == string.Empty ? "-1" : cotizante["IdPoblacionE"].ToString();
                        ctrContacto1.Arl = cotizante["IdArl"].ToString() == string.Empty ? "-1": cotizante["IdArl"].ToString();
                        ctrContacto1.Afp = cotizante["IdAfp"].ToString() == string.Empty ? "-1": cotizante["IdAfp"].ToString();
                        ctrContacto1.Salario = cotizante["Salario"].ToString();

                        ctrContacto1.TarifaCont = cotizante["TarifaCont"].ToString();
                        ctrContacto1.Direccion = cotizante["Direccion"].ToString();
                        ctrContacto1.DptoContacto = cotizante["Dpto"].ToString();
                        ctrContacto1.CiudadContacto = cotizante["Ciudad"].ToString();
                        ctrContacto1.Zona = cotizante["IdZona"].ToString();
                        ctrContacto1.LocalidadComu = cotizante["LocalidadComuna"].ToString();
                        ctrContacto1.Ips = cotizante["IdIps"].ToString();
                    }                    
                }
            }
        }
    }

    protected void btnAtras_Click(object sender, EventArgs e)
    {
        DataRow Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
        //Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");

        if (Cotizante != null)
        {
            //Si es Inclusiones o reingresos no mostrar CartaDD
            if (Cotizante["TipoAfiliacionBD"].ToString() == "2" ||
                Cotizante["TipoAfiliacionBD"].ToString() == "3")
            {                
                Response.Redirect("start.aspx");
            }
            else
                Response.Redirect("CartaDD.aspx");
        }        
    }

    private bool GenerarSolicitud()
    {
        csAFE cLogica = new csAFE();
        DatosCotizante dDatosCotizante = (DatosCotizante)Session["dDatosCotizante"];
        if (dDatosCotizante != null)
        {
            //Insertar Solicitud
            if (cLogica.CrearSolicituAFE(cUsuario.IdAsesor, dDatosCotizante.TipoAfiliacionBD, -1,
                dDatosCotizante.NoRadicadoTmp,
                dDatosCotizante.BeneficiarioId, dDatosCotizante.BeneficiarioTipoId))
            {
                if (cLogica.DtDatos.Rows.Count > 0)
                {
                    if (cLogica.CrearGrupoFamiliarAFE(
                        cLogica.ActualizarIdProduccion((DataTable)Session["DatosCapturaAE"],
                            cLogica.DtDatos.Rows[0]["IdProduccion"].ToString())))
                    {
                        dDatosCotizante.IdProduccion = cLogica.DtDatos.Rows[0]["IdProduccion"].ToString();
                        return true;
                    }
                    else
                    {
                        MessageAlert1.MensajeAlert(cLogica.Mensaje);
                    }
                }
                else
                {
                    MessageAlert1.MensajeAlert("No se creo el Id de la Afiliación, inicie nuevamente.");
                }
            }
            else
            {
                MessageAlert1.MensajeAlert(cLogica.Mensaje);
            }
        }
        else
        {
            MessageAlert1.MensajeAlert("No existen datos del cotizante, verifique.");
        }
        return false;
    }

    protected void btnContinuar_Click(object sender, EventArgs e)
    {
        DataRow Cotizante;
        string sRta = ctrContacto1.ValidaCamposVacios();
        if (sRta== string.Empty)
        {
            Session["DatosCapturaAE"] = ctrContacto1.LlenarDatosComplementarios((DataTable)Session["DatosCapturaAE"]);

            if (GenerarSolicitud())
            {
                if (ctrContacto1.TieneBeneficiario == "SI")
                {
                    Session["Si"] = "1";
                    Response.Redirect("benef.aspx");
                }
                else
                {                    
                    Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
                    //SI ES INCLUSION DEBE ENVIAR A INGRESAR BENEFICIARIOS
                    if (Cotizante["TipoAfiliacionBD"].ToString() == "2")
                    {
                        Session["Si"] = "1";
                        Response.Redirect("benef.aspx");
                    }
                    else
                    {
                        Session["BeneficiariosAE"] = null;
                        Response.Redirect("wizard.aspx");
                    }                   
                }
            }       
        }
        else
        {
            MessageAlert1.MensajeAlert(sRta);
        }            
    }

    //private DataTable LlenarDatosComplementarios(DataTable dt)
    //{       
    //    DataRow[] rDatos = dt.Select("TipoBeneficiario = 0");
    //    if (rDatos.Length > 0)
    //    {
    //        foreach (DataRow row in rDatos)
    //        {
    //            row["IdEtnia"] = ctrContacto1.IdEtnia;
    //            row["ComunidadIndigena"] = ctrContacto1.IdEtnia=="1" ? ctrContacto1.ComunidadIndig:string.Empty;
    //            row["Discapacidad"] = ctrContacto1.Discapacidad;
    //            row["Categoria"] = ctrContacto1.Categoria == "-1" ? string.Empty : ctrContacto1.Categoria;
    //            row["Telefono"] = ctrContacto1.Telefono;
    //            row["Celular"] = ctrContacto1.Celular;
    //            row["Correo"] = ctrContacto1.Correo;
    //            row["TieneEncuestaSisben"] = ctrContacto1.TieneEncuestaSisben;
    //            row["ClasificacionSisben"] = ctrContacto1.ClasificacionSisben =="-1" ? string.Empty: ctrContacto1.ClasificacionSisben;
    //            row[/*"ClasifiaccionSisben"*/"NivelClasificacionSisben"] = ctrContacto1.NivelClasificacionSisben;
    //            row["GrupoClasificacionSisben"] = ctrContacto1.GrupoClasificacionSisben == "-1" ? string.Empty : ctrContacto1.GrupoClasificacionSisben;
    //            row["IdPoblacionE"] = ctrContacto1.PoblacionEspecialSisben;
    //            row["IdArl"] = ctrContacto1.Arl;
    //            row["Arl"] = ctrContacto1.NombreArl;
    //            row["IdAfp"] = ctrContacto1.Afp;
    //            row["Afp"] = ctrContacto1.NombreAfp;
    //            row["Salario"] = ctrContacto1.Salario;
    //            row["TarifaCont"] = ctrContacto1.TarifaCont;
    //            row["Direccion"] = ctrContacto1.Direccion;
    //            row["Dpto"] = ctrContacto1.DptoContacto;
    //            row["DepartamentoContacto"] = ctrContacto1.NombreDptoContacto;
    //            row["Ciudad"] = ctrContacto1.CiudadContacto;
    //            row["MunicipioContacto"] = ctrContacto1.NombreCiudadContacto;
    //            row["IdZona"] = ctrContacto1.Zona;
    //            row["LocalidadComuna"] = ctrContacto1.LocalidadComu;
    //            row["IdIps"] = ctrContacto1.Ips;
    //        }
    //    }
    //    return dt;
    //}
}