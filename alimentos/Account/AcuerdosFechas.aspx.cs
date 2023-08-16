using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Account
{
    public partial class AcuerdosFechas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DateTime dt = DateTime.Now;
                tbfc.Text = String.Format("{0:yyyy-MM-dd}", dt);                                
                tbfi.Text = String.Format("{0:yyyy-MM-dd}", dt);
                tbff.Text = String.Format("{0:yyyy-MM-dd}", dt);
                tbfg.Text = String.Format("{0:yyyy-MM-dd}", dt);
                tbdia.Text = String.Format("{0:yyyy-MM-dd}", dt);
            }
        }

        protected void btnGuarda_Click(object sender, EventArgs e)
        {
            if (ValidaDatos())
            {
                string connectionString = ConfigurationManager.ConnectionStrings["AdmonUsers"].ConnectionString;
                SqlConnection conexion = new SqlConnection(connectionString);
                conexion.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("[upd_fechas_solicitudes]", conexion)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@fechacrea", Convert.ToDateTime(tbfc.Text.Trim()));
                    cmd.Parameters.AddWithValue("@fechaip", Convert.ToDateTime(tbfi.Text.Trim()));
                    cmd.Parameters.AddWithValue("@fehcafp", Convert.ToDateTime(tbff.Text.Trim()));
                    cmd.Parameters.AddWithValue("@diasurtir", Convert.ToDateTime(tbdia.Text.Trim()));
                    cmd.Parameters.AddWithValue("@fechaguar", Convert.ToDateTime(tbfg.Text.Trim()));
                    cmd.Parameters.AddWithValue("@periodosurtir", tbfconsumo.Text.ToString());
                    cmd.Parameters.AddWithValue("@menu", tbmenu.Text.ToString());
                    cmd.Parameters.AddWithValue("@folio", tbfolio.Text.Trim());
                    cmd.ExecuteScalar();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('El registro ha sido actualizado','info')", true);
                    tbfolio.Text = "";
                }
                catch (Exception ex)
                {
                    _ = ex.Message;
                }
                finally
                {
                    if (conexion.State == ConnectionState.Open) { conexion.Close(); }
                }
            }
        }

        public bool ValidaDatos()
        {
            bool x = true;
            if (tbfolio.Text.Trim() == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Es necesario se capture el folio','warning')", true);
                x = false;
            }
            if (tbfconsumo.Text.Trim() == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Es necesario se capture el periodo de consumo','warning')", true);
                x = false;
            }
            return x;
        }
    }
}