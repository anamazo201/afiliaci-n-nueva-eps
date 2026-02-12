using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csUsuario cUsuario = new csUsuario();
    csCaptura cCaptura = new csCaptura();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            if (Session["Usuario"] != null)
            {
                
                lblUsuario.Text = cUsuario.NombreCompleto;

                ConsultaDashboard(cUsuario.IdAsesor, cUsuario.IdRol);

                lblPerfil.Text = "Perfil: " + cUsuario.Rol;
            }
            Session["DetalleProduccionCaptura"] = null;

            if (cUsuario.IdRol == "3")
                drpTipoCaptura.Visible = true;
            //DateTime thisDay = DateTime.Today;
            //Session["Datosformulario"] = null;
            txtRadicacionIni.Text = cCaptura.ConsultaFechaHoy(); //thisDay.ToString("d");

            VinculaRegistros();
            
        }
    }

    private void ConsultaDashboard(string IdFun, string IdRol)
    {
        if (cCaptura.DashboardCaptura(IdFun, IdRol))
        { 
            if (cCaptura.DtDatos.Rows.Count > 0)
            {
                lblProduccionTotal.Text = cCaptura.DtDatos.Rows[0]["ProduccionTotal"].ToString();
                lblProcesado.Text = cCaptura.DtDatos.Rows[0]["Procesado"].ToString();
                //lblPendienteCaptura2.Text = cCaptura.DtDatos.Rows[0]["ProduccionCaptura2"].ToString();
            }
        }

    }

    void VinculaRegistros()
    {
        MessageAlert1.Ocultar();
        ChartGraficos.Legends.Clear();
        ChartGraficos.Series.Clear();
        ChartGraficos.ChartAreas.Clear();
        using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CnBD"].ToString()))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandText = "dbo.paGrafica";
                cmd.Parameters.Add("@codigoAsesor", SqlDbType.VarChar).Value = cUsuario.CodigoAsesor;
                cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = txtRadicacionIni.Text;
                cmd.Parameters.Add("@Captura", SqlDbType.SmallInt).Value = drpTipoCaptura.SelectedValue;
                cmd.Parameters.Add("@IdRol", SqlDbType.SmallInt).Value = cUsuario.IdRol;
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    using (DataSet ds = new DataSet())
                    {
                        sda.Fill(ds);
                        if (ds.Tables.Count > 0)
                        {

                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                rGrafica.Visible = true;
                                List<string> ChartAreaList = new List<string>();
                                ChartAreaList.Add("Products");
                                //ChartAreaList.Add("Country");
                                //ChartAreaList.Add("Employee");
                                //ChartAreaList.Add("Company");
                                int i = 0;
                                String xTitle = "";
                                String yTitle = "";
                                //for (i = 0; i < ds.Tables.Count; i++)
                                //{

                                grCaptura1.DataSource = ds.Tables[0];
                                grCaptura1.DataBind();

                                ChartGraficos.ChartAreas.Add(ChartAreaList[i]);
                                xTitle = ""; yTitle = "";
                                ChartGraficos.Series.Add(ChartAreaList[i]);
                                if (ChartAreaList[i] == "Products") { xTitle = "Fecha"; yTitle = "Cantidad"; ChartGraficos.Series[ChartAreaList[i]].ChartType = SeriesChartType.Column; }
                                //if (ChartAreaList[i] == "Country") { xTitle = "ShipCountry"; yTitle = "orders"; ChartGraficos.Series[ChartAreaList[i]].ChartType = SeriesChartType.SplineArea; }
                                //if (ChartAreaList[i] == "Employee") { xTitle = "Employee"; yTitle = "orders"; ChartGraficos.Series[ChartAreaList[i]].ChartType = SeriesChartType.Bubble; }
                                //if (ChartAreaList[i] == "Company") { xTitle = "Company"; yTitle = "orders"; ChartGraficos.Series[ChartAreaList[i]].ChartType = SeriesChartType.Range; }
                                DefineCaracteristicasGrafico(0, ChartGraficos, ChartAreaList[i], xTitle, yTitle);
                                ChartGraficos.ChartAreas[ChartAreaList[i]].AlignWithChartArea = ChartAreaList[i];
                                ChartGraficos.ChartAreas[ChartAreaList[i]].Area3DStyle.Enable3D = true;
                                ChartGraficos.ChartAreas[ChartAreaList[i]].Area3DStyle.Rotation = 3;
                                ChartGraficos.ChartAreas[ChartAreaList[i]].Area3DStyle.Inclination = 30;

                                ChartGraficos.Series[ChartAreaList[i]].IsValueShownAsLabel = true;

                                ChartGraficos.Series[ChartAreaList[i]].Font = new Font("Tahoma", 10, FontStyle.Bold);
                                ChartGraficos.Series[ChartAreaList[i]].Palette = ChartColorPalette.Bright;
                                ChartGraficos.Series[ChartAreaList[i]].ChartArea = ChartAreaList[i];
                                ChartGraficos.Series[ChartAreaList[i]]["DrawingStyle"] = "Cylinder";
                                ChartGraficos.Series[ChartAreaList[i]].Points.DataBindXY(ds.Tables[i].DefaultView, xTitle, ds.Tables[i].DefaultView, yTitle);

                                if (ds.Tables[1].Rows.Count > 0)
                                {
                                    if (cUsuario.IdRol == "3") //Digitador
                                    {
                                        grdDetalleProduccion.DataSource = ds.Tables[1];
                                        grdDetalleProduccion.DataBind();
                                        rDigitador.Visible = true;
                                        rValidador.Visible = false;
                                    }
                                    else if (cUsuario.IdRol == "4") //Validador
                                    {
                                        grdDetalleProduccionValidador.DataSource = ds.Tables[1];
                                        grdDetalleProduccionValidador.DataBind();
                                        rDigitador.Visible = false;
                                        rValidador.Visible = true;
                                    }
                                    Session["DetalleProduccionCaptura"] = ds.Tables[1];
                                }
                            }
                            else
                            {
                                rGrafica.Visible = false;
                                //MessageAlert1.MensajeAlert("No existen datos, en el rango seleccionado.");
                            }
                        }
                        else
                        {
                            rGrafica.Visible = false;
                            //MessageAlert1.MensajeAlert("No existen datos, en el rango seleccionado.");
                        }
                    }
                }
            }
        }
    }

    void DefineCaracteristicasGrafico(int a, Chart tmpChart, String tmpArea, String xTitle, String yTitle)
    {
        if (a == 0)
        {
            tmpChart.BorderSkin.SkinStyle = BorderSkinStyle.Emboss;
            tmpChart.BorderlineColor = System.Drawing.Color.FromArgb(26, 59, 105);
            tmpChart.BorderlineWidth = 1;
            tmpChart.BackColor = Color.Snow;
        }
        if (a == 1)
        {
            tmpChart.ChartAreas[tmpArea].BorderDashStyle = ChartDashStyle.Solid;
            tmpChart.ChartAreas[tmpArea].BorderWidth = 1;
            tmpChart.ChartAreas[tmpArea].BackColor = Color.White;
            tmpChart.ChartAreas[tmpArea].BorderColor = Color.Black;
            tmpChart.ChartAreas[tmpArea].AxisX.Title = xTitle;
            tmpChart.ChartAreas[tmpArea].AxisX.TitleFont = new System.Drawing.Font("Verdana", 7, System.Drawing.FontStyle.Bold);
            tmpChart.ChartAreas[tmpArea].AxisX.Minimum = 0;
            tmpChart.ChartAreas[tmpArea].AxisX.Interval = 1;
            tmpChart.ChartAreas[tmpArea].AxisX.MajorGrid.Enabled = false;
            tmpChart.ChartAreas[tmpArea].AxisY.Title = yTitle;
            tmpChart.ChartAreas[tmpArea].AxisY.TitleFont = new System.Drawing.Font("Verdana", 7, System.Drawing.FontStyle.Bold);
            tmpChart.ChartAreas[tmpArea].AxisY2.LineColor = Color.Black;
            tmpChart.BorderSkin.SkinStyle = BorderSkinStyle.Emboss;
            tmpChart.ChartAreas[tmpArea].AxisX.LabelStyle.Font = new Font("Tahoma", 7, FontStyle.Bold);
            tmpChart.ChartAreas[tmpArea].AxisY.LabelStyle.Font = new Font("Tahoma", 7, FontStyle.Bold);
            tmpChart.ChartAreas[tmpArea].AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            tmpChart.ChartAreas[tmpArea].AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            
        }
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        VinculaRegistros();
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

    protected void btnDescargar_Click(object sender, EventArgs e)
    {
        if (Session["DetalleProduccionCaptura"] != null)
        {
            string sFileNameReafiliacion = "DetalleProduccion_" + cUsuario.CodigoAsesor + "_"+DateTime.Now.Second + ".txt";
            string sRuta = Server.MapPath("~//tmp//");

            CreateTXTFileColumns(((DataTable)Session["DetalleProduccionCaptura"]), sFileNameReafiliacion, sRuta);
        }
        else
        {
            MessageAlert1.MensajeAlert("No existe registros a descargar.");
        }
    }

    protected void grdDetalleProduccion_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDetalleProduccion.DataSource = (DataTable)Session["DetalleProduccionCaptura"];
        grdDetalleProduccion.PageIndex = e.NewPageIndex;
        grdDetalleProduccion.DataBind();
        VinculaRegistros();
    }

    protected void grdDetalleProduccionValidador_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDetalleProduccionValidador.DataSource = (DataTable)Session["DetalleProduccionCaptura"];
        grdDetalleProduccionValidador.PageIndex = e.NewPageIndex;
        grdDetalleProduccionValidador.DataBind();
        VinculaRegistros();
    }
}