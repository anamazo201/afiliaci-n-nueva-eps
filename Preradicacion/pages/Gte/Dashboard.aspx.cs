using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    csLogic cLogica = new csLogic();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (cLogica.TableroGerente())
            {
                if (cLogica.Ds.Tables.Count > 0)
                {
                    if (cLogica.Ds.Tables[0].Rows.Count > 0)
                    {
                        grdZonal.DataSource = cLogica.Ds.Tables[0];
                        grdZonal.DataBind();
                    }
                    if (cLogica.Ds.Tables[1].Rows.Count > 0)
                    {
                        Session["FechaRadicacion1"] = cLogica.Ds.Tables[1].Rows[0]["FechaRadicacion1"].ToString();
                        Session["FechaRadicacion2"] = cLogica.Ds.Tables[1].Rows[0]["FechaRadicacion2"].ToString();
                        lblTotalProcesados.Text = cLogica.Ds.Tables[1].Rows[0]["SumaZona"].ToString();
                    }

                    if (cLogica.Ds.Tables[2].Rows.Count > 0)
                    {
                        grdAsesores.DataSource = cLogica.Ds.Tables[2];
                        grdAsesores.DataBind();
                    }

                    if (cLogica.Ds.Tables[4].Rows.Count > 0)
                    {
                        lblZona.Text = cLogica.Ds.Tables[4].Rows[0]["Nombre"].ToString();
                        
                    }
                    if (cLogica.Ds.Tables[5].Rows.Count > 0)
                    {
                        grdAsesores2.DataSource = cLogica.Ds.Tables[5];
                        grdAsesores2.DataBind();
                    }
                    if (cLogica.Ds.Tables[7].Rows.Count > 0)
                    {
                        lblZona2.Text = cLogica.Ds.Tables[7].Rows[0]["Nombre"].ToString();
                       
                    }
                }
            }
            //if (Session["FechaRadicacion1"] == null)
            //{
            //    Session["FechaRadicacion1"] = "20/08/2024";
            //    Session["FechaRadicacion2"] = "25/08/2024";
            //}
        }
    }
}