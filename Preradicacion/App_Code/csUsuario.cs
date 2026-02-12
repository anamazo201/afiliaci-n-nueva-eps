using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;


#region csUsuario
/// <summary>
/// Descripción breve de csUsuario
/// </summary>
public class csUsuario
{
    private dalGeneral.Dal cDatos = new dalGeneral.Dal("CnBD");
    private string sParametros = string.Empty;

    public csUsuario()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
    private string _documentoid;
    public string Documentoid
    {
        get
        {
            return _documentoid;
        }
    }

    private string _nombreCompleto;
    public string NombreCompleto
    {
        get
        {
            return _nombreCompleto;
        }
    }

    private string _idasesor;
    public string IdAsesor
    {
        get
        {
            return _idasesor;
        }
        set
        {
            _idasesor = value;
        }
    }

    private string _codigoasesor;
    public string CodigoAsesor
    {
        get
        {
            return _codigoasesor;
        }
    }

    private string _regimen;
    public string Regimen
    {
        get
        {
            return _regimen;
        }
    }

    private string _cargo;
    public string Cargo
    {
        get
        {
            return _cargo;
        }
    }
    private string _mensaje;
    public string Mensaje
    {
        set
        {
            _mensaje = value;
        }
        get
        {
            return _mensaje;
        }
    }

    private DataTable _dtgeneral;
    public DataTable dtGeneral
    {        
        get
        {
            return _dtgeneral;
        }

    }

    private string _email;
    public string Email
    {
        get
        {
            return _email;
        }
    }

    private string _celular;
    public string Celular
    {
        get
        {
            return _celular;
        }
    }

    private DataTable _dtDatos;
    public DataTable DtDatos
    {
        get
        {
            return _dtDatos;
        }
    }

    private string _idrol;
    public string IdRol
    {
        get
        {
            return _idrol;
        }
    }

    private int _cambioclave;
    public int CambioClave
    {
        get
        {
            return _cambioclave;
        }
    }

    private string _rol;
    public string Rol
    {
        get
        {
            return _rol;
        }
    }

    private string _vTelefono;
    public string vTelefono
    {
        get
        {
            return _vTelefono;
        }
    }

    private string _vCelular;
    public string vCelular
    {
        get
        {
            return _vCelular;
        }
    }

    private int _vSalarioMinimo;
    public int vSalarioMinimo
    {
        get
        {
            return _vSalarioMinimo;
        }
    }

    private int _vSalarioMaximo;
    public int vSalarioMaximo
    {
        get
        {
            return _vSalarioMaximo;
        }
    }
   
    //CONSULTAR ANEXOS POR ASESOR
    /// <summary>
    /// Consulta rol.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaRol()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paRol"))
            {
                _dtDatos = cDatos.SetRespuesta.Tables[0];
                return true;
            }
            else
            {
                _mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _mensaje = ex.Message;
        }
        return false;
    }

    private System.String EncryptPassword(System.String sPassword)
    {
        System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();

        System.Security.Cryptography.MD5CryptoServiceProvider md5Hasher = new System.Security.Cryptography.MD5CryptoServiceProvider();
        System.Byte[] hashedBytes;

        hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(sPassword));

        return System.BitConverter.ToString(hashedBytes);
    }

    /// <summary>

    /// Login.

    /// </summary>

    /// <param name="sDocUsuario">Parámetro sDocUsuario.</param>

    /// <param name="sClave">Parámetro sClave.</param>

    /// <param name="IdRol">Parámetro IdRol.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool Login(string sDocUsuario, string sClave, string IdRol)
    {
        try
        {
            string sParametros = sDocUsuario + "," + EncryptPassword(sClave) + "," + IdRol;

            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paAutenticacion"))
            {
                if (cDatos.SetRespuesta.Tables[0].Rows.Count > 0)
                {
                    if (cDatos.SetRespuesta.Tables[1].Rows[0]["Retorno"].ToString() == "1")
                    {
                        //_idUser = Convert.ToInt32(cDatos.SetRespuesta.Tables[0].Rows[0]["IdFun"].ToString());
                        _nombreCompleto = cDatos.SetRespuesta.Tables[0].Rows[0]["NombreCompleto"].ToString();
                        _idasesor = cDatos.SetRespuesta.Tables[0].Rows[0]["IdAsesor"].ToString();
                        _codigoasesor = cDatos.SetRespuesta.Tables[0].Rows[0]["CodigoAsesor"].ToString();
                        _regimen = cDatos.SetRespuesta.Tables[0].Rows[0]["Regimen"].ToString();
                        _dtgeneral = cDatos.SetRespuesta.Tables[0];                       
                        _documentoid = sDocUsuario;
                        _cargo = cDatos.SetRespuesta.Tables[0].Rows[0]["Cargo"].ToString();
                        _email = cDatos.SetRespuesta.Tables[0].Rows[0]["Mail"].ToString();
                        _celular = cDatos.SetRespuesta.Tables[0].Rows[0]["Celular"].ToString();
                        _rol = cDatos.SetRespuesta.Tables[0].Rows[0]["Rol"].ToString();
                        _idrol = cDatos.SetRespuesta.Tables[0].Rows[0]["idRol"].ToString();
                        _cambioclave = Convert.ToInt32(cDatos.SetRespuesta.Tables[0].Rows[0]["CambioClave"].ToString());
                        _vTelefono = cDatos.SetRespuesta.Tables[0].Rows[0]["vTelefono"].ToString();
                        _vCelular = cDatos.SetRespuesta.Tables[0].Rows[0]["vCelular"].ToString();
                        _vSalarioMinimo = Convert.ToInt32(cDatos.SetRespuesta.Tables[0].Rows[0]["vSalarioMinimo"].ToString());
                        _vSalarioMaximo = Convert.ToInt32(cDatos.SetRespuesta.Tables[0].Rows[0]["vSalarioMaximo"].ToString());
                        return true;
                    }
                    else
                    {
                        _mensaje = cDatos.SetRespuesta.Tables[1].Rows[0]["Salida"].ToString();
                    }
                }
                else
                {
                    if (cDatos.SetRespuesta.Tables[1].Rows.Count > 0)
                    {
                        _mensaje = cDatos.SetRespuesta.Tables[1].Rows[0]["Salida"].ToString();
                    }
                    else
                    {
                        _mensaje = cDatos.Mensaje;
                    }
                }
            }
            else
            {
                _mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _mensaje = ex.Message;
        }
        return false;
    }
}
#endregion
