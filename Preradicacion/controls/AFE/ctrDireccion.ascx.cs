using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrDireccion : System.Web.UI.UserControl
{
    csAFE cDatos = new csAFE();
    protected ListItem lst1 = new ListItem("Seleccionar", "");
    protected ListItem lst2 = new ListItem("Seleccionar", "");
    protected ListItem lst3 = new ListItem("Seleccionar", "");
    protected ListItem lst4 = new ListItem("Seleccionar", "");

    public string Direccion
    {
        //get { return txtResultado.Text.Trim(); }
        set
        {
            //Session["DirCtrl"] = value;
            hfDireccionCompleta.Value = value;
            txtResultado.Text = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            //if (Session["DirCtrl"]!= null)
            //    txtResultado.Text = Session["DirCtrl"].ToString();
            //else
                txtResultado.Text = hfDireccionCompleta.Value.ToUpper();
        }
        else
        {
            ConsultarNomenclaturaDireccion();
        }
    }

    public string RetornarDireccion()
    {
        return txtResultado.Text.Trim();
    }
    private void ConsultarNomenclaturaDireccion()
    {
        if (cDatos.ConsultaNomenclaturaDireccion())
        {
            ddtUbicaciones.DataSource = cDatos.DsDatos.Tables[0];
            ddtUbicaciones.DataTextField = "Descripcion";
            ddtUbicaciones.DataValueField = "Nomenclatura";
            ddtUbicaciones.DataBind();
            ddtUbicaciones.Items.Add(lst1);
            //ddtUbicaciones.Items.FindByText("Seleccione").Selected = true;
            ddtUbicaciones.SelectedIndex = ddtUbicaciones.Items.IndexOf(ddtUbicaciones.Items.FindByValue(""));

            ddtCardinal1.DataSource = cDatos.DsDatos.Tables[1];
            ddtCardinal1.DataTextField = "Descripcion";
            ddtCardinal1.DataValueField = "Nomenclatura";
            ddtCardinal1.DataBind();
            ddtCardinal1.Items.Add(lst2);
            //ddtCardinal1.Items.FindByText("Seleccione").Selected = true;
            ddtCardinal1.SelectedIndex = ddtCardinal1.Items.IndexOf(ddtCardinal1.Items.FindByValue(""));

            ddtCardinal2.DataSource = cDatos.DsDatos.Tables[1];
            ddtCardinal2.DataTextField = "Descripcion";
            ddtCardinal2.DataValueField = "Nomenclatura";
            ddtCardinal2.DataBind();
            ddtCardinal2.Items.Add(lst3);
            //ddtCardinal2.Items.FindByText("Seleccione").Selected = true;
            ddtCardinal2.SelectedIndex = ddtCardinal2.Items.IndexOf(ddtCardinal2.Items.FindByValue(""));

            ddtUbicaciones2.DataSource = cDatos.DsDatos.Tables[0];
            ddtUbicaciones2.DataTextField = "Descripcion";
            ddtUbicaciones2.DataValueField = "Nomenclatura";
            ddtUbicaciones2.DataBind();
            ddtUbicaciones2.Items.Add(lst4);
            //ddtUbicaciones2.Items.FindByText("Seleccione").Selected = true;
            ddtUbicaciones2.SelectedIndex = ddtUbicaciones2.Items.IndexOf(ddtUbicaciones2.Items.FindByValue(""));
        }

    }
}