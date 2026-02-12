#region Código
/*
 * Archivo: ctrusersmasivo.ascx.cs
 * Propósito: Código-behind de control de usuario (ASP.NET WebForms).
 * Nota de auditoría: Se agregan comentarios/documentación para mejorar trazabilidad y mantenibilidad,
 * sin modificar la lógica funcional ni el comportamiento del sistema.
 * Fecha de documentación: 2026-02-11
 */

﻿using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_ctrusersmasivo : System.Web.UI.UserControl
{
    int _size = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LenFilePlano"]);
    csUsuario cUsuario = new csUsuario();
    csValidation cValida = new csValidation();
    csLogic cLogica = new csLogic();
    protected ListItem lst = new ListItem("Seleccionar", "-1");

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            if (cLogica.ConsultaTablas(cUsuario.IdRol))
            {
                if (cLogica.Ds.Tables.Count > 0)
                {


                    if (cLogica.Ds.Tables[1].Rows.Count > 0)
                    {
                        drpRol.DataSource = cLogica.Ds.Tables[1];
                        drpRol.DataTextField = "Nombre";
                        drpRol.DataValueField = "IdRol";
                        drpRol.DataBind();
                        drpRol.Items.Add(lst);
                        drpRol.SelectedIndex = drpRol.Items.IndexOf(drpRol.Items.FindByValue("-1"));
                    }

                    if (cLogica.Ds.Tables[2].Rows.Count > 0)
                    {
                        drpCargo.DataSource = cLogica.Ds.Tables[2];
                        drpCargo.DataTextField = "Nombre";
                        drpCargo.DataValueField = "IdCargo";
                        drpCargo.DataBind();
                        drpCargo.Items.Add(lst);
                        drpCargo.SelectedIndex = drpCargo.Items.IndexOf(drpCargo.Items.FindByValue("-1"));
                    }

                    if (cLogica.Ds.Tables[3].Rows.Count > 0)
                    {
                        drpRegional.DataSource = cLogica.Ds.Tables[3];
                        drpRegional.DataTextField = "Nombre";
                        drpRegional.DataValueField = "IdRegional";
                        drpRegional.DataBind();
                        drpRegional.Items.Add(lst);
                        drpRegional.SelectedIndex = drpRegional.Items.IndexOf(drpRegional.Items.FindByValue("-1"));
                    }

                    if (cLogica.Ds.Tables[4].Rows.Count > 0)
                    {
                        drpZonal.DataSource = cLogica.Ds.Tables[4];
                        drpZonal.DataTextField = "Nombre";
                        drpZonal.DataValueField = "IdZonal";
                        drpZonal.DataBind();
                        drpZonal.Items.Add(lst);
                        drpZonal.SelectedIndex = drpZonal.Items.IndexOf(drpZonal.Items.FindByValue("-1"));
                    }
                }
            }
        }
    }

    private DataTable EstructuraCargarPlano()
    {
        DataTable dtEstructura = new DataTable();
        dtEstructura.Columns.Add("IdUserCargue", typeof(string));
        dtEstructura.Columns.Add("CodigoAsesor", typeof(string));
        dtEstructura.Columns.Add("DocumentoIdentidad", typeof(string));
        dtEstructura.Columns.Add("NombreAsesorComercial", typeof(string));
        dtEstructura.Columns.Add("Mail", typeof(string));
        dtEstructura.Columns.Add("OficinaBase", typeof(string));
        dtEstructura.Columns.Add("Clave", typeof(string));
        return dtEstructura;

    }

    private bool ValidaCampos()
    {
        if (drpRol.SelectedValue == "-1")
        {
            MessageAlert1.MensajeAlert("Seleccione el Rol");
            return false;
        }
        else if (drpCargo.SelectedValue == "-1")
        {
            MessageAlert1.MensajeAlert("Seleccione el Cargo");
            return false;
        }
        else if (drpRegimen.SelectedValue == "-1")
        {
            MessageAlert1.MensajeAlert("Seleccione el Regimen");
            return false;
        }
        else if (drpRegional.SelectedValue == "-1")
        {
            MessageAlert1.MensajeAlert("Seleccione la Región");
            return false;
        }
        else if (drpZonal.SelectedValue == "-1")
        {
            MessageAlert1.MensajeAlert("Seleccion la Zona");
            return false;
        }
        return true;
    }
    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        string sNameFile = string.Empty;
        string sExtension = Path.GetExtension(FileUpload1.PostedFile.FileName);
        string sPath = string.Empty;
        string line = null;
        List<string> elementos = new List<string>();
        int nFila = 1;
        DataTable dt = new DataTable();
        string sResult = string.Empty;
        string sParametros = string.Empty;
        csLogic cLogic = new csLogic();
        csValidation ValidaC = new csValidation();
        if (ValidaCampos())
        {
            sNameFile = "RtaProduccionNeps_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 3);
            MessageAlert1.Ocultar();

            if (FileUpload1.HasFile)
            {
                double valor = ValidaC.CalcularByteMegas(_size);
                if ((FileUpload1.PostedFile.ContentLength > _size))
                {
                    MessageAlert1.MensajeAlert("El tamaño del archivo supera los " + valor + "MB, por favor verifique.");
                    return;
                }

                if (sExtension.ToLower() == ".csv")
                {
                    //sPath = "C:\\" + sNameFile + ".txt";
                    sPath = Server.MapPath("~//tmp//" + sNameFile + ".csv");
                    FileUpload1.PostedFile.SaveAs(sPath);
                    if (File.Exists(sPath))
                    {
                        dt = EstructuraCargarPlano();

                        using (StreamReader sr = File.OpenText(sPath))
                        {
                            while ((line = sr.ReadLine()) != null)
                            {
                                string[] data = line.Split(Convert.ToChar('\t'));


                                if (data.Length != 5)
                                {
                                    MessageAlert1.MensajeAlert("La Cantidad de columnas del archivo es incorrecto, esta estructura corresponde a 4 columnas. Verifique no. de fila del archivo:<b> " + nFila + "</b>");
                                    return;
                                }

                                if (data[0].ToString() == string.Empty)
                                {
                                    MessageAlert1.MensajeAlert("El código asesor esta vacio. Verifique el no. de fila del archivo:<b> " + nFila + "</b>");
                                    return;
                                }
                                //else
                                //{
                                //    if (!cValida.IsNumeric(data[0].ToString()))
                                //    {
                                //        MessageAlert1.MensajeAlert("El campo Id debe ser númerico. Verifique el no. de fila del archivo:<b> " + nFila + "</b>");
                                //        return;
                                //    }

                                //}

                                if (data[1].ToString() == string.Empty)
                                {
                                    MessageAlert1.MensajeAlert("El campo No. documento está vacio. Verifique el no. de fila del archivo:<b> " + nFila + "</b>");
                                    return;
                                }
                                //else
                                //{
                                //    if (!cValida.IsNumeric(data[1].ToString()))
                                //    {
                                //        MessageAlert1.MensajeAlert("El campo No.Lote debe ser númerico. Verifique el no. de fila del archivo:<b> " + nFila + "</b>");
                                //        return;
                                //    }

                                //}

                                if (data[2].ToString() == string.Empty)
                                {
                                    MessageAlert1.MensajeAlert("El Nombre del usuario está vacio. Verifique el no. de fila del archivo:<b> " + nFila + "</b>");
                                    return;
                                }                              

                                elementos = new List<string>();
                                elementos.Add(cUsuario.IdAsesor);  //IdUserCargue
                                elementos.Add(data[0].ToString());
                                elementos.Add(data[1].ToString());
                                elementos.Add(data[2].ToString());
                                elementos.Add(data[3].ToString());
                                elementos.Add(data[4].ToString());  //OficinaBase
                                elementos.Add(cLogica.EncryptPassword(data[0].ToString()));  //Clave

                                DataRow row = dt.NewRow();
                                row.ItemArray = elementos.ToArray();
                                dt.Rows.Add(row);

                                nFila++;
                            }

                            if (dt.Rows.Count > 0)
                            {
                                sResult = subirRadicados(dt, Convert.ToInt32(cUsuario.IdAsesor), 3);

                                if (sResult == string.Empty)
                                {
                                    sParametros = cUsuario.IdAsesor + "," + drpRol.SelectedValue + "," + drpCargo.SelectedValue + "," +
                                            drpRegimen.SelectedValue + "," + drpRegional.SelectedValue + "," + drpZonal.SelectedValue;
                                    if (cLogic.ProcesarUsuarios(sParametros, "Dbo.paSubirUsuariosMasivamente"))
                                    {
                                        Session["ProcesamientoUsuarios"] = cLogic.DtDatos;
                                        btnDescargar.Visible = true;
                                        MessageAlert1.MensajeAlert("Los registros se procesaron satisfactoriamente, descargue el archivo de resultado.");
                                    }
                                    else
                                    {
                                        MessageAlert1.MensajeAlert(cLogic.Mensaje);
                                        btnDescargar.Visible = false;
                                    }
                                }
                                else
                                {
                                    MessageAlert1.MensajeAlert("Error subiendo datos temporales: " + sResult);
                                }
                            }
                            else
                            {
                                MessageAlert1.MensajeAlert("No existen registros para cargar.");
                            }
                        }
                    }
                }
                else
                {
                    MessageAlert1.MensajeAlert("La extensión del archivo no es correcto, recuerde que debe ser .CSV");
                }
            }
            else
            {
                MessageAlert1.MensajeAlert("Señor usuario no ha seleccionado ningun archivo.");
            }
        }        
    }

    private string subirRadicados(DataTable dt, int IdFun, Int16 Opc)
    {
        string sSql = string.Empty;

        using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["CnBD"].ConnectionString))
        {
            try
            {
                cn.Open();
                sSql = "Exec Dbo.paDeleteCarguePlano " + Opc + "," + IdFun;

                //SqlCommand cmd = new SqlCommand("Exec paAdLimpiarCargue 7,0,0", cn);
                SqlCommand cmd = new SqlCommand(sSql, cn);
                cmd.ExecuteNonQuery();

                using (SqlBulkCopy copy = new SqlBulkCopy(cn))
                {
                    foreach (var column in dt.Columns)
                    {
                        copy.ColumnMappings.Add(column.ToString(), column.ToString());
                    }

                    copy.DestinationTableName = "Dbo.tmfileuser";
                    copy.WriteToServer(dt);
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return ex.Message; //false;

            }
        }
    }

    protected void btnDescargar_Click(object sender, EventArgs e)
    {
        if (Session["ProcesamientoUsuarios"] != null)
        {
            string sFileNameReafiliacion = "ResultadoPlanoUsuarios" + +DateTime.Now.Second + ".txt";
            string sRuta = Server.MapPath("~//tmp//");

            CreateTXTFileColumns(((DataTable)Session["ProcesamientoUsuarios"]), sFileNameReafiliacion, sRuta);
        }
        else
        {
            MessageAlert1.MensajeAlert("No existe registros a descargar.");
        }
    }

    private void CreateTXTFileColumns(DataTable dt, string sfilename, string strFilePath)
    {
        StreamWriter sw = new StreamWriter(strFilePath + sfilename, false);
        int iColCount = dt.Columns.Count;

        // Escribiendo las Columnas del DataTable.
        for (int i = 0; i < iColCount; i++)
        {
            sw.Write(dt.Columns[i]);
            if (i < iColCount - 1)
            {
                sw.Write("|");
            }
        }

        sw.Write(sw.NewLine);

        foreach (DataRow dr in dt.Rows)
        {
            for (int i = 0; i < iColCount; i++)
            {
                if (!Convert.IsDBNull(dr[i]))
                {
                    sw.Write(dr[i].ToString());
                }

                if (i < iColCount - 1)
                {
                    sw.Write("|");
                }
            }
            sw.Write(sw.NewLine);
        }
        sw.Close();

        Response.Clear();
        Response.ContentType = "text/text";
        Response.AddHeader("Content-Disposition", "attachment; filename=" + sfilename);
        Response.WriteFile(strFilePath + sfilename);
        Response.Flush();
        Response.End();
    }
}
#endregion // Código
