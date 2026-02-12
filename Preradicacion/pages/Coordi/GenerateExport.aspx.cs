using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    int _size = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LenFilePlano"]);
    csUsuario cUsuario = new csUsuario();
    csValidation cValida = new csValidation();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            if (cUsuario.IdRol != "7")
            {
                btnGenerarPlano.Enabled = false;
                MessageAlert1.MensajeAlert("Señor usuario, no tiene permisos para utilizar esta opción.");
            }
        }
    }

    private DataTable EstructuraCargarPlano()
    {
        DataTable dtEstructura = new DataTable();
        dtEstructura.Columns.Add("IdFun", typeof(string));
        dtEstructura.Columns.Add("Id", typeof(string));        
        return dtEstructura;
    }

    protected void btnGenerarPlano_Click(object sender, EventArgs e)
    {
        string sNameFile = string.Empty;
        string sExtension = Path.GetExtension(FileUpload1.PostedFile.FileName);
        string sPath = string.Empty;
        string line = null;
        List<string> elementos = new List<string>();
        int nFila = 1;
        DataTable dt = new DataTable();
        string sResult = string.Empty;
        //string sSP = string.Empty;
        csLogic cLogic = new csLogic();
        csValidation ValidaCampos = new csValidation();

        sNameFile = "PlanoExport_" + System.Guid.NewGuid().ToString().Replace("-", "").Substring(1, 3);
        MessageAlert1.Ocultar();

        if (FileUpload1.HasFile)
        {
            double valor = ValidaCampos.CalcularByteMegas(_size);
            if ((FileUpload1.PostedFile.ContentLength > _size))
            {
                MessageAlert1.MensajeAlert("El tamaño del archivo supera los " + valor + "MB, por favor verifique.");
                return;
            }

            if (sExtension.ToLower() == ".csv" || sExtension.ToLower() == ".txt")
            {
                //sPath = "C:\\" + sNameFile + ".txt";
                sPath = Server.MapPath("~//tmp//" + sNameFile + sExtension.ToLower());
                FileUpload1.PostedFile.SaveAs(sPath);
                if (File.Exists(sPath))
                {
                    dt = EstructuraCargarPlano();

                    using (StreamReader sr = File.OpenText(sPath))
                    {
                        while ((line = sr.ReadLine()) != null)
                        {
                            string[] data = line.Split(Convert.ToChar('\t'));


                            if (data.Length != 1)
                            {
                                MessageAlert1.MensajeAlert("La Cantidad de columnas del archivo es incorrecto, esta estructura corresponde a 1 columna, que es el Id. Verifique no. de fila del archivo:<b> " + nFila + "</b>");
                                return;
                            }

                            if (data[0].ToString() == string.Empty)
                            {
                                MessageAlert1.MensajeAlert("El campo Id esta vacio. Vasrifique no. de fila del archivo:<b> " + nFila + "</b>");
                                return;
                            }
                            else
                            {
                                if (!cValida.IsNumeric(data[0].ToString()))
                                {
                                    MessageAlert1.MensajeAlert("El campo Id debe ser númerico. Vasrifique no. de fila del archivo:<b> " + nFila + "</b>");
                                    return;
                                }

                            }
                            elementos = new List<string>();
                            elementos.Add(cUsuario.IdAsesor);  //IdFunCargo
                            elementos.Add(data[0].ToString());                            
                            DataRow row = dt.NewRow();
                            row.ItemArray = elementos.ToArray();
                            dt.Rows.Add(row);

                            nFila++;
                        }

                        if (dt.Rows.Count > 0)
                        {
                            sResult = subirRadicados(dt, Convert.ToInt32(cUsuario.IdAsesor), 2);

                            if (sResult == string.Empty)
                            {
                                if (cLogic.ProcesarRadicados(Convert.ToInt32(cUsuario.IdAsesor), "Dbo.paGenerarPlanoCapturaNeps"))
                                {                                   

                                    if(cLogic.DtDatos.Rows.Count>0)
                                    {
                                        string sFileNameReafiliacion = "ExportPlanoProduccion" + +DateTime.Now.Second + ".txt";
                                        string sRuta = Server.MapPath("~//tmp//");

                                        CreateTXTFileColumns(cLogic.DtDatos, sFileNameReafiliacion, sRuta);
                                    }
                                    else
                                    {
                                        MessageAlert1.MensajeAlert(cLogic.Mensaje);
                                    }                                    
                                }
                                else
                                {
                                    MessageAlert1.MensajeAlert(cLogic.Mensaje);
                                }
                            }
                            else
                            {
                                MessageAlert1.MensajeAlert("Error subiendo datos temporales: " + sResult);
                            }
                        }
                        else
                        {
                            MessageAlert1.MensajeAlert("No existen radicados para cargar.");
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

    public string subirRadicados(DataTable dt, int IdFun, Int16 Opc)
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

                    copy.DestinationTableName = "Dbo.tmExportPlanoProduccion";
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