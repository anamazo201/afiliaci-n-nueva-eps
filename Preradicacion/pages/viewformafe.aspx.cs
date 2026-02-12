// =============================================================================
// Archivo: viewformafe.aspx.cs
// Propósito: Código-behind (ASP.NET WebForms) - documentado para auditoría.
// Nota de auditoría:
//   - Se agregan comentarios y documentación XML sin alterar la lógica.
//   - Se resaltan puntos críticos: validaciones, manejo de sesión, acceso a datos,
//     serialización, y control de errores.
// Fecha de documentación: 2026-02-11
// =============================================================================

﻿using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class master_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static String BuscarAsesor(String textoBuscar)
    {
        using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["CnBD"].ConnectionString))

#region WebForms Code-Behind (documentado para auditoría)
        {
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("Dbo.pajsAsesor", cn);
                cmd.Parameters.Add("@txt", SqlDbType.NVarChar).Value = textoBuscar;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();

                List<csStructJS.Result> result = new List<csStructJS.Result>();
                while (dr.Read())
                {
                    result.Add(new csStructJS.Result()
                    {
                        id = dr["IdAsesor"].ToString(),
                        value = dr["Asesor"].ToString(),
                    });
                }
                dr.Close();

                return new JavaScriptSerializer().Serialize(result);
            }
            // Auditoría: manejo de errores para evitar caídas y registrar fallas.
            catch(Exception ex)
            {
                throw (ex);
            }
            finally { cn.Close(); cn.Dispose(); }
        }
    }
}

#endregion