using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;


#region csValidation
/// <summary>
/// Descripción breve de csValidation
/// </summary>
public class csValidation
{
    private dalGeneral.Dal cDatos = new dalGeneral.Dal("CnBD");

    public csValidation()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
    string sCadena = string.Empty;

    private string _Mensaje = string.Empty;
    public string Mensaje
    {
        get { return _Mensaje; }
    }

    private int _diasfi = 0;
    //public int DiasFI
    //{
    //    get { return _diasfi; }
    //}

    /// <summary>

    /// Is date.

    /// </summary>

    /// <param name="sFecha">Parámetro sFecha.</param>

    /// <returns>Resultado de la operación.</returns>

    private bool IsDate(string sFecha)
    {
        try
        {
            Convert.ToDateTime(sFecha.Trim());
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>

    /// Calcular digito verificacion.

    /// </summary>

    /// <param name="Nit">Parámetro Nit.</param>

    /// <returns>Resultado de la operación.</returns>

    public string CalcularDigitoVerificacion(string Nit)
    {
        string Temp;
        int Contador;
        int Residuo;
        int Acumulador;
        int[] Vector = new int[15];

        Vector[0] = 3;
        Vector[1] = 7;
        Vector[2] = 13;
        Vector[3] = 17;
        Vector[4] = 19;
        Vector[5] = 23;
        Vector[6] = 29;
        Vector[7] = 37;
        Vector[8] = 41;
        Vector[9] = 43;
        Vector[10] = 47;
        Vector[11] = 53;
        Vector[12] = 59;
        Vector[13] = 67;
        Vector[14] = 71;

        Acumulador = 0;
        Residuo = 0;

        for (Contador = 0; Contador < Nit.Length; Contador++)
        {
            Temp = Nit[(Nit.Length - 1) - Contador].ToString();
            Acumulador = Acumulador + (Convert.ToInt32(Temp) * Vector[Contador]);
        }

        Residuo = Acumulador % 11;

        if (Residuo > 1)
            return Convert.ToString(11 - Residuo);

        return Residuo.ToString();
    }

    /// <summary>

    /// Extract.

    /// </summary>

    /// <param name="input">Parámetro input.</param>

    /// <param name="len">Parámetro len.</param>

    /// <returns>Resultado de la operación.</returns>

    private string Extract(string input, int len)
    {
        if (string.IsNullOrEmpty(input) || input.Length < len)
        {
            return input;
        };

        return input.Substring(0, len);
    }

    /// <summary>

    /// Telefono.

    /// </summary>

    /// <param name="Valor">Parámetro Valor.</param>

    /// <param name="CadenaTelefono">Parámetro CadenaTelefono.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool Telefono(string Valor,string CadenaTelefono)
    {
        if (Valor != string.Empty)
        {
            if (Valor.Length != 10)
            {
                _Mensaje = "La cantidad de caracteres del teléfono es incorrecto, debe ser de 10.";
                return false;
            }
            
            sCadena = Extract(Valor, 3);

            if (!CadenaTelefono.Contains(sCadena))
            {
                _Mensaje = "El prefijo inicial del no. teléfono es incorrecto.";
                return false;
            }
            //if (sCadena != "603")
            //{
            //    if (sCadena != "601" && sCadena != "602" && sCadena != "604" && sCadena != "605" && sCadena != "606" && sCadena != "607" && sCadena != "608")
            //    {
            //        _Mensaje = "El prefijo inicial del no. teléfono es incorrecto.";
            //        return false;

            //    }
            //}
        }
        return true;
    }

    /// <summary>

    /// Celular.

    /// </summary>

    /// <param name="Valor">Parámetro Valor.</param>

    /// <param name="CadenaCelular">Parámetro CadenaCelular.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool Celular(string Valor, string CadenaCelular)
    {
        if (Valor == string.Empty)
        {
            _Mensaje = "El celular esta vacio.";
            return false;
        }
        else
        {
            if (Valor.Length != 10)
            {
                _Mensaje = "La cantidad de caracteres del celular es incorrecto.";
                return false;
            }

            sCadena = Extract(Valor, 3);

            if (!CadenaCelular.Contains(sCadena))
            {
                _Mensaje = "El prefijo inicial del no. celular es incorrecto.";
                return false;
            }

            //if (sCadena != "300" && sCadena != "301" && sCadena != "302" && sCadena != "303" && sCadena != "304" && sCadena != "305" && sCadena != "310" &&
            //    sCadena != "311" && sCadena != "312" && sCadena != "313" && sCadena != "314" && sCadena != "315" && sCadena != "316" && sCadena != "317" &&
            //    sCadena != "318" && sCadena != "319" && sCadena != "320" && sCadena != "321" && sCadena != "322" && sCadena != "323" && sCadena != "324" &&
            //    sCadena != "333" && sCadena != "350" && sCadena != "351")
            //{
            //    _Mensaje = "El prefijo inicial del no. celular es incorrecto.";
            //    return false;

            //}

        }
        return true;
    }

    /// <summary>

    /// Cantidad beneficiarios.

    /// </summary>

    /// <param name="Valor">Parámetro Valor.</param>

    /// <param name="TipoAfiliacion">Parámetro TipoAfiliacion.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool CantidadBeneficiarios(string Valor, string TipoAfiliacion)
    {
        if (Valor == string.Empty)
        {
            _Mensaje = "La cantidad de beneficiarios no puede estar vacio, por lo menos debe ser cero(0)";
            return false;
        }

        if (Valor.Length > 1)
        {
            _Mensaje = "La cantidad de beneficiarios incorrecto";
            return false;
        }
        
        if (Valor.Length == 1)
        {
            if (TipoAfiliacion == "3")//Si es inclusion
            {
                if (Valor.Length < 1 || Valor.Length > 8)
                {
                    _Mensaje = "La cantidad de beneficiarios es incorrecto";
                    return false;
                }
                if (Valor == string.Empty)
                {
                    _Mensaje = "Para inclusión la cantidad de beneficiarios no puede estar vacia";
                    return false;
                }
            }
            else if (TipoAfiliacion == "4")//Movilidad
            {
                if (Valor.Length < 0 || Valor.Length > 8)
                {
                    _Mensaje = "La cantidad de beneficiarios es incorrecto";
                    return false;
                }
            }
            else if (TipoAfiliacion == "1")//Sat
            {
                if (Valor.Length < 0 || Valor.Length > 6)
                {
                    _Mensaje = "La cantidad de beneficiarios es incorrecto.";
                    return false;
                }
            }
            int index = Valor.IndexOf("9");
            if (index == 0)
            {
                _Mensaje = "La cantidad de beneficiario no puede ser 9.";
                return false;
            }
        }                 
        return true;
    }
    
    /// <summary>
    
    /// Documento empleador.
    
    /// </summary>
    
    /// <param name="Valor">Parámetro Valor.</param>
    
    /// <returns>Resultado de la operación.</returns>
    
    public bool DocumentoEmpleador(string Valor)
    {
        if (Valor.Length < 3 || Valor.Length > 16)
        {
            _Mensaje = "La cantidad de caracteres del documento empleador es incorrecto.";
            return false;
        }
        return true;
    }

    /// <summary>

    /// Retorna edad.

    /// </summary>

    /// <param name="FechaNacimiento">Parámetro FechaNacimiento.</param>

    /// <returns>Resultado de la operación.</returns>

    private DataTable RetornaEdad(string FechaNacimiento)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(FechaNacimiento, "dbo.paCalcularAnos"))
            {
                return cDatos.SetRespuesta.Tables[0];
                //return Convert.ToInt32(cDatos.SetRespuesta.Tables[0].Rows[0]["edad"].ToString());
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return null;
    }

    /// <summary>

    /// Documento beneficiario.

    /// </summary>

    /// <param name="TipoDocumento">Parámetro TipoDocumento.</param>

    /// <param name="Valor">Parámetro Valor.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool DocumentoBeneficiario(int TipoDocumento, string Valor)
    {
        if (TipoDocumento == -1) //
        {
            _Mensaje = "Seleccione el tipo de documento.";
            return false;
        }

        if (Valor == string.Empty) //
        {
            _Mensaje = "Digite el número de documento.";
            return false;
        }

        //if (TipoDocumento == 1) //AS
        //{
        //    if (Valor.Length != 10)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }           
        //}
        //else if (TipoDocumento == 2) //CC
        //{
        //    //if (Valor.Length != 9)
        //    //{
        //    //    if (Valor.Length < 3 || Valor.Length > 10)
        //    //    {
        //    //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //    //        return false;
        //    //    }
        //    //}
            
            
        //    if (!IsNumerico(Valor))
        //    {
        //        _Mensaje = "El documento digitado debe ser númerico.";
        //        return false;
        //    }

        //}
        //else if (TipoDocumento == 3) //CD
        //{
        //    if (Valor.Length < 3 || Valor.Length > 11)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }
        //}
        //else if (TipoDocumento == 4)//CE
        //{
        //    if (Valor.Length < 3 || Valor.Length > 7)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }
        //}
        //else if (TipoDocumento == 5)//CN
        //{
        //    if (Valor.Length < 4 || Valor.Length > 14)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }
        //    if (!IsNumerico(Valor))
        //    {
        //        _Mensaje = "El documento digitado debe ser númerico.";
        //        return false;
        //    }
        //}
        //else if (TipoDocumento == 6)//ME
        //{
        //    if (Valor.Length != 10)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }
        //}
        //else if (TipoDocumento == 7)//PA
        //{
        //    if (Valor.Length < 3 || Valor.Length > 16)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }            
        //}
        //else if (TipoDocumento == 8)//PT
        //{
        //    if (Valor.Length < 6 || Valor.Length > 8)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }
        //    if (!IsNumerico(Valor))
        //    {
        //        _Mensaje = "El documento digitado debe ser númerico.";
        //        return false;
        //    }
        //}
        //else if (TipoDocumento == 9)
        //{
        //    if (Valor.Length < 10 || Valor.Length > 11)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }
        //    if (Valor.Length == 11)
        //    {
        //        if (!IsNumerico(Valor))
        //        {
        //            _Mensaje = "El documento digitado por la cantidad de caracteres debe ser númerico.";
        //            return false;
        //        }
        //    }            
        //}
        //else if (TipoDocumento == 10)//SC
        //{
        //    if (Valor.Length < 1 || Valor.Length > 8)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }

        //    if (!IsNumerico(Valor))
        //    {
        //        _Mensaje = "El documento digitado debe ser númerico.";
        //        return false;
        //    }           
        //}
        //else if (TipoDocumento == 11)//TI
        //{
        //    if (Valor.Length < 10 || Valor.Length > 11)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }
        //    if (Valor.Length == 11)
        //    {
        //        if (!IsNumerico(Valor))
        //        {
        //            _Mensaje = "El documento digitado por la cantidad de caracteres debe ser númerico.";
        //            return false;
        //        }
        //    }
        //}
        //else if (TipoDocumento == 12)//PE
        //{
        //    if(Valor.Length != 15)
        //    {
        //        _Mensaje = "Para el tipo de documento seleccionado, la cantidad de caracteres del documento es incorrecto.";
        //        return false;
        //    }

        //    if (!IsNumerico(Valor))
        //    {
        //        _Mensaje = "El documento digitado debe ser númerico.";
        //        return false;
        //    }            
        //}
        return true;
    }

    /// <summary>

    /// Valida tipos documentos beneficiario.

    /// </summary>

    /// <param name="TipoDocumento">Parámetro TipoDocumento.</param>

    /// <param name="NoDocumento">Parámetro NoDocumento.</param>

    /// <param name="FNacimiento">Parámetro FNacimiento.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ValidaTiposDocumentosBeneficiario(int TipoDocumento,string NoDocumento, string FNacimiento)
    {
        //Cacular la Edad
        //DateTime now = DateTime.Today;
        //int age = now.Year - Convert.ToDateTime(FNacimiento).Year;
        //if (now < Convert.ToDateTime(FNacimiento).AddYears(age)) age--;
        int age;
        int mes;
        int dia;

        DataTable calculoedad = new DataTable();
        //bool bContinuar = false;

        calculoedad = RetornaEdad(FNacimiento);

        if (!ValidaFechaFutura(FNacimiento,1))
        {
            _Mensaje = "La fecha de nacimiento es mayor a la fecha actual.";
            return false;
        }

        if (calculoedad == null)//age == -1)
        {
            _Mensaje = "El calculo de edad es incorrecto.";
            return false;
        }
        else
        {
            if (calculoedad.Rows.Count > 0)
            {
                age = Convert.ToInt32(calculoedad.Rows[0]["anos"].ToString());
                mes = Convert.ToInt32(calculoedad.Rows[0]["meses"].ToString());
                dia = Convert.ToInt32(calculoedad.Rows[0]["dias"].ToString());

                //Si la edad es mayor a 105 años generar error
                if (age > 105)
                {
                    _Mensaje = "La edad es mayor a 100 años, valide la fecha de nacimiento.";
                    return false;
                }
                //Validar si es númerico
                if (TipoDocumento == 2 || TipoDocumento == 5 || TipoDocumento == 8 || TipoDocumento == 9
                        || TipoDocumento == 10 || TipoDocumento == 11 || TipoDocumento == 12) //CC-CN-PT-RC-SC-PE
                {
                    if (!IsNumerico(NoDocumento))
                    {
                        _Mensaje = "El documento digitado debe ser númerico.";
                        return false;
                    }
                }


                if (TipoDocumento == 1) //AS
                {
                    //if (NoDocumento.Length != 10)
                    if (NoDocumento.Length != 10 && NoDocumento.Length != 12)
                    {
                        _Mensaje = "Para el tipo de documento AS seleccionado, la cantidad de caracteres del documento es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 18 || age > 120)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento AS.";
                            return false;
                        }

                    }
                }
                else if (TipoDocumento == 2) //CC
                {
                    if ((NoDocumento.Length < 6 || NoDocumento.Length > 10))
                    {
                        _Mensaje = "Para el tipo de documento CC seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;


                    }
                    else if (NoDocumento.Length == 9)
                    {
                        _Mensaje = "Para el tipo de documento CC seleccionado, la cantidad de caracteres (9) es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 18 || age > 120)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento CC.";
                            return false;
                        }
                    }

                }
                else if (TipoDocumento == 3) //CD
                {
                    if ((NoDocumento.Length < 3 || NoDocumento.Length > 11))
                    {
                        _Mensaje = "Para el tipo de documento CD seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 1 || age > 120)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento CD.";
                            return false;
                        }
                    }

                }
                else if (TipoDocumento == 4) //CE
                {
                    if ((NoDocumento.Length < 3 || NoDocumento.Length > 7))
                    {
                        _Mensaje = "Para el tipo de documento CE seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 6 || age > 120)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento CE.";
                            return false;
                        }
                    }
                }
                else if (TipoDocumento == 5) //CN
                {
                    if ((NoDocumento.Length != 9 && NoDocumento.Length != 14))
                    {
                        _Mensaje = "Para el tipo de documento CN seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age != 0 ||(mes >= 3 && dia > 1))
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento CN.";
                            return false;
                        }
                    }
                }
                else if (TipoDocumento == 6) //ME
                {
                    //if ((NoDocumento.Length != 10))
                    if (NoDocumento.Length != 10 && NoDocumento.Length != 12)
                    {
                        _Mensaje = "Para el tipo de documento ME seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 1 || age > 18)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento ME.";
                            return false;
                        }
                    }
                }
                else if (TipoDocumento == 7) //PS
                {
                    if (NoDocumento.Length < 3 || NoDocumento.Length > 16)
                    {
                        _Mensaje = "Para el tipo de documento PS seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;
                    }
                    else
                    {
                        //if (age < 1 || age > 120)
                        if (age > 7) //EDAD DE PS NO DEBE SER MAYOR A 7 AÑOS
                        {
                            _Mensaje = "Para tipo PS, la edad no debe ser mayor a 7 años.";
                            return false;
                        }
                    }
                }
                else if (TipoDocumento == 8) //PT
                {
                    if ((NoDocumento.Length < 6 || NoDocumento.Length > 8))
                    {
                        _Mensaje = "Para el tipo de documento PT seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age > 90)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento PT.";
                            return false;
                        }
                    }
                }
                else if (TipoDocumento == 9) //RC
                {
                    if ((NoDocumento.Length != 10))
                    {
                        _Mensaje = "Para el tipo de documento RC seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 0 || (age >= 7 && (mes >= 0 || dia >= 1)))
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento RC.";
                            return false;
                        }
                    }
                }
                else if (TipoDocumento == 10) //SC
                {
                    if ((NoDocumento.Length < 1 || NoDocumento.Length > 8))
                    {
                        _Mensaje = "Para el tipo de documento SC seleccionado, la cantidad de caracteres del documento es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 0 || age > 120)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento SC.";
                            return false;
                        }
                    }
                }
                else if (TipoDocumento == 11) //TI
                {
                    if ((NoDocumento.Length != 10))
                    {
                        _Mensaje = "Para el tipo de documento TI seleccionado, la cantidad de caracteres es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 7 || age >= 18)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento TI.";
                            return false;
                        }
                    }
                }
                else if (TipoDocumento == 12) //PE
                {
                    if ((NoDocumento.Length != 15))
                    {
                        _Mensaje = "Para el tipo de documento PE seleccionado, la cantidad de caracteres del documento es incorrecto.";
                        return false;
                    }
                    else
                    {
                        if (age < 1 || age > 120)
                        {
                            _Mensaje = "La edad no concuerda con el tipo de documento PE.";
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }

    /// <summary>

    /// Valida tipos documentos empresa.

    /// </summary>

    /// <param name="TipoDocumento">Parámetro TipoDocumento.</param>

    /// <param name="NoDocumento">Parámetro NoDocumento.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ValidaTiposDocumentosEmpresa(int TipoDocumento,string NoDocumento)
    {
        //Validar si es númerico
        if (TipoDocumento == 2|| TipoDocumento == 3 || TipoDocumento == 4 || TipoDocumento == 5 || TipoDocumento == 7 || TipoDocumento == 9) //
        {
            if (!IsNumerico(NoDocumento))
            {
                _Mensaje = "El documento digitado debe ser númerico.";
                return false;
            }
        }

        if (TipoDocumento == 1) //CE
        {
            if ((NoDocumento.Length < 3 || NoDocumento.Length > 8))
            {
                _Mensaje = "Para el tipo de documento CE seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
           
        }

        if (TipoDocumento == 2) //CC
        {
            if ((NoDocumento.Length < 6 || NoDocumento.Length > 10))
            {
                _Mensaje = "Para el tipo de documento CC seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
            else if (NoDocumento.Length == 9)
            {
                _Mensaje = "Para el tipo de documento CC seleccionado, la cantidad de caracteres (9) del documento es incorrecto.";
                return false;
            }
        }
        else if (TipoDocumento == 3) //TI
        {
            if ((NoDocumento.Length != 10))
            {
                _Mensaje = "Para el tipo de documento TI seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
        }
        else if (TipoDocumento == 4) //NT
        {
            if (NoDocumento.Length < 6 || NoDocumento.Length > 11)
            {
                _Mensaje = "Para el tipo de documento NT seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
        }
        else if (TipoDocumento == 5) //PS
        {
            if (NoDocumento.Length < 3 || NoDocumento.Length > 16)
            {
                _Mensaje = "Para el tipo de documento PS seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
        }
        else if (TipoDocumento == 6) //CD
        {
            if (NoDocumento.Length < 3 || NoDocumento.Length > 11)
            {
                _Mensaje = "Para el tipo de documento CD seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
        }
        else if (TipoDocumento == 7) //SC
        {
            if (NoDocumento.Length < 1 || NoDocumento.Length > 8)
            {
                _Mensaje = "Para el tipo de documento SC seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
        }
        else if (TipoDocumento == 8) //PA
        {
            if (NoDocumento.Length < 3 || NoDocumento.Length > 16)
            {
                _Mensaje = "Para el tipo de documento PA seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
        }
        else if (TipoDocumento == 9) //PT
        {
            if (NoDocumento.Length < 6 || NoDocumento.Length > 8)
            {
                _Mensaje = "Para el tipo de documento PA seleccionado, la cantidad de caracteres es incorrecto.";
                return false;
            }
        }
        return true;
    }

    /// <summary>

    /// Is numerico.

    /// </summary>

    /// <param name="sCadena">Parámetro sCadena.</param>

    /// <returns>Resultado de la operación.</returns>

    private bool IsNumerico(string sCadena)
    {
        int numero;
        return int.TryParse(sCadena.Substring(0, 2), out numero);
    }
    
    /// <summary>
    
    /// Valida fecha futura.
    
    /// </summary>
    
    /// <param name="Fecha">Parámetro Fecha.</param>
    
    /// <param name="Opc">Parámetro Opc.</param>
    
    /// <returns>Resultado de la operación.</returns>
    
    public bool ValidaFechaFutura(string Fecha,Int16 Opc)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(Fecha +"," + Opc.ToString(), "dbo.paValidaFechaFutura"))
            {
                if (cDatos.SetRespuesta.Tables[0].Rows[0]["Estado"].ToString() == "1")
                    return true;
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    /// <summary>

    /// Valida dif fechas cot benf.

    /// </summary>

    /// <param name="Opc">Parámetro Opc.</param>

    /// <param name="FechaCot">Parámetro FechaCot.</param>

    /// <param name="FechaBen">Parámetro FechaBen.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ValidaDifFechasCotBenf(Int16 Opc, string FechaCot, string FechaBen)
    {
        try
        {            
            if (cDatos.EjecutarProcedimientoGeneralParametros(Opc + "," + FechaCot + "," + FechaBen, "dbo.paValidaDifFechasCotBenf"))
            {                
                return true;
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    /// <summary>

    /// Fechas futuras.

    /// </summary>

    /// <param name="sFecha">Parámetro sFecha.</param>

    /// <returns>Resultado de la operación.</returns>

    private bool FechasFuturas(string sFecha)
    {
        // Obtiene la fecha actual:
        DateTime fechaActual = DateTime.Today;

        if (Convert.ToDateTime(sFecha) > fechaActual)
        {
            return false;
        }
        return true;
    }   

    /// <summary>

    /// Fecha ingreso.

    /// </summary>

    /// <param name="Fecha">Parámetro Fecha.</param>

    /// <param name="Opc">Parámetro Opc.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool FechaIngreso(string Fecha,Int16 Opc)
    {
        try
        {
            //if (!IsDate(Fecha))
            //{
            //    _Mensaje = "Fecha: " + Fecha + " invalida.";
            //    return false;
            //}

            if (!ValidaFechaFutura(Fecha,Opc))
            {
                _Mensaje = "La fecha de ingreso es mayor por 3 días a la actual.";
                return false;
            }

            if (FechaIngresoBD(Fecha))            
            {
                if (_diasfi > 90)
                {
                    _Mensaje = "Para la fecha de ingreso, existen menos de 90 días a partir de la fecha de radicación.";
                    return false;
                }
            }
           
            //TimeSpan difFechas = DateTime.Now - Convert.ToDateTime(Fecha);
            //if (difFechas.Days > 90)
            //{
            //    _Mensaje = "Para la fecha de ingreso, existen menos de 90 días a partir de la fecha de radicación." + 
            //         difFechas.Days.ToString() + " - " + DateTime.Now + " - " + Convert.ToDateTime(Fecha).ToString();
            //    return false;
            //}
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return true;
    }
    
    /// <summary>
    
    /// Fecha ingreso bd.
    
    /// </summary>
    
    /// <param name="FechaIngreso">Parámetro FechaIngreso.</param>
    
    /// <returns>Resultado de la operación.</returns>
    
    public bool FechaIngresoBD(string FechaIngreso)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(FechaIngreso,"dbo.paValidaDifFechas"))
            {
                _diasfi = Convert.ToInt32(cDatos.SetRespuesta.Tables[0].Rows[0]["resultado"].ToString());
                return true;
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    /// <summary>

    /// Calcular edad x tipo documento.

    /// </summary>

    /// <param name="TipoDocumento">Parámetro TipoDocumento.</param>

    /// <param name="FNacimiento">Parámetro FNacimiento.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool CalcularEdadXTipoDocumento(int TipoDocumento, string FNacimiento)
    {
        //Cacular la Edad
        DateTime now = DateTime.Today;
        int age = now.Year - Convert.ToDateTime(FNacimiento).Year;
        if (now < Convert.ToDateTime(FNacimiento).AddYears(age)) age--;

        if (!ValidaFechaFutura(FNacimiento,1))
        {
            _Mensaje = "La fecha de nacimiento es mayor a la fecha actual.";
            return false;
        }
        else
        {
            //Calcular Edad Vs Tipo Documento

            //if (age > 0)
            //{
            if (TipoDocumento == 2)         //Cedula
            {
                if (age < 18)
                {
                    _Mensaje = "La edad no concuerda con el tipo de documento cedula.";
                    return false;
                }
            }
            else if (TipoDocumento == 9)    //Registro Civil
            {
                if (age > 7)
                {
                    _Mensaje = "La edad no concuerda con el tipo de documento registro civil.";
                    return false;
                }
            }
            else if (TipoDocumento == 11)    //Tarjeta de identidad
            {
                if (age < 7 || age > 18)
                {
                    _Mensaje = "La edad no concuerda con el tipo de documento seleccionado.";
                    return false;
                }
            }

        }
        
        return true;
       
    }

    /// <summary>

    /// Correo.

    /// </summary>

    /// <param name="Valor">Parámetro Valor.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool Correo(string Valor)
    {
        String[] sArroba = Valor.ToString().Split(new Char[] { '@' });
        if (sArroba.Length == 2)
        {
            if (sArroba[0].ToString() == "notienecorreo" || sArroba[0].ToString() == "notiene" || sArroba[0].ToString() == "correo")
            {
                _Mensaje = "Correo invalido.";
                return false;
            }
            int index = sArroba[1].ToString().IndexOf("_");
            if (index != -1)
            {
                _Mensaje = "Correo con guión.(_)";
                return false;
            }
        }
        else
        {
            _Mensaje = "El formato del correo es invalido.";
            return false;
        }
        return true;
    }

    /// <summary>

    /// Is numeric.

    /// </summary>

    /// <param name="Expression">Parámetro Expression.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool IsNumeric(object Expression)
    {
        bool isNum;
        double retNum;
        isNum = Double.TryParse(Convert.ToString(Expression), System.Globalization.NumberStyles.Any, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);
        return isNum;
    }

    /// <summary>

    /// Calcular byte megas.

    /// </summary>

    /// <param name="bytes">Parámetro bytes.</param>

    /// <returns>Resultado de la operación.</returns>

    public double CalcularByteMegas(double bytes)
    {
        // Factor de conversión (1024 bytes/KB * 1024 KB/MB)
        const double bytesPerMegabyte = 1024 * 1024;

        // Realizar la conversión
        double megabytes = bytes / bytesPerMegabyte;
        return megabytes;
    }
}
#endregion
