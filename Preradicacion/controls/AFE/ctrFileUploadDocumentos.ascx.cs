using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrFileUploadDocumentos : System.Web.UI.UserControl
{
    int BytesXMegas = Convert.ToInt32(ConfigurationManager.AppSettings["BytesXMegas"].ToString());
    private const int MaxBytesPerFile = 1024 * 1024;

    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    public List<string> DescripcionesDocumentos
    {
        get { return ViewState["Descripciones"] as List<string>; }
        set
        {
            ViewState["Descripciones"] = value;
            GenerarControles();
        }
    }
    //public int CantidadControles
    //{
    //    get { return pnlUploads.Controls.Count; }
    //}

    private void GenerarControles()
    {
        pnlUploads.Controls.Clear();

        if (DescripcionesDocumentos == null || DescripcionesDocumentos.Count == 0)
            return;

        for (int i = 0; i < DescripcionesDocumentos.Count; i++)
        {
            string descripcion = DescripcionesDocumentos[i];

            pnlUploads.Controls.Add(new Literal { Text = "<strong>" + descripcion + ":</strong><br/>" });

            FileUpload file = new FileUpload();
            file.ID = "fuDocumento" + (i + 1);
            file.CssClass = "file-input-shadow";

            pnlUploads.Controls.Add(file);
            pnlUploads.Controls.Add(new Literal { Text = "<small class=\"text-muted text-md\"> Extensión permitida(.pdf)</small><br/>" });
            
        }
    }

    public List<Tuple<string, HttpPostedFile>> ObtenerArchivos()
    {
        List<Tuple<string, HttpPostedFile>> archivos = new List<Tuple<string, HttpPostedFile>>();

        if (DescripcionesDocumentos == null)
            return archivos;
        litErrorArchivo.Text = string.Empty;

        for (int i = 0; i < DescripcionesDocumentos.Count; i++)
        {
            string descripcion = DescripcionesDocumentos[i];
            FileUpload fileUpload = pnlUploads.FindControl("fuDocumento" + (i + 1)) as FileUpload;

            if (fileUpload != null && fileUpload.HasFile)
            {
                // Validación de tamaño y extensión
                if (fileUpload.PostedFile.ContentLength > (MaxBytesPerFile * BytesXMegas))
                {
                    litErrorArchivo.Text = "<span class=\"text-danger text-bold text-sm\">El archivo '" + descripcion + "' supera el tamaño máximo permitido de " + ConfigurationManager.AppSettings["BytesXMegas"].ToString() + " MB.</span>";
                    break;
                }
                    
                //throw new Exception("El archivo '" + descripcion + "' supera el tamaño máximo permitido de 1 MB.");

                string extension = System.IO.Path.GetExtension(fileUpload.FileName).ToLower();
                if (extension != ".pdf")
                {
                    litErrorArchivo.Text = "<span class=\"text-danger text-bold text-sm\">El archivo '" + descripcion + "' debe estar en formato PDF.</span>";
                    break;
                }
                //throw new Exception("El archivo '" + descripcion + "' debe estar en formato PDF.");

                archivos.Add(new Tuple<string, HttpPostedFile>(descripcion, fileUpload.PostedFile));
            }
            else
            {
                litErrorArchivo.Text = "<span class=\"text-danger text-bold text-sm\">El archivo '" + descripcion + "' se encuentra vacio.</span>";
                break;
            }
            
        }

        return archivos;
    }
}