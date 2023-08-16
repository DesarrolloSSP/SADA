using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Account
{
    public partial class CrearUsuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prueba
            if (!IsPostBack)
            {
                carga_roles();
            }
        }

        protected void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = txtUsuario.Text;
                string password = txtPassword.Text;
                //string nombre = txtNombreCompleto.Text;
                string email = txtEmail.Text;
                if (txtPassword.Text.Trim() != txtConfirmaPassword.Text.Trim())
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Las contraseñas no coinciden','warning')", true);
                    return;
                }
                if (!IsValidEmail(email))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('El email es incorrecto','warning')", true);
                    return;
                }
                if (!Membership.ValidateUser(usuario, password) && (Membership.FindUsersByName(usuario) == null) || Membership.FindUsersByName(usuario).Count == 0 && IsValidEmail(email))
                {
                    //alimentacionEntities ctx = new alimentacionEntities();
                    MembershipUser usuarioCreado = Membership.CreateUser(usuario, password, email);
                    Roles.AddUserToRole(txtUsuario.Text, ddlrole.SelectedItem.Text.Trim());
                    //cat_personas nuevaPersona = new cat_personas();
                    //nuevaPersona.NombrePersona = nombre.Trim();
                    //nuevaPersona.Activo = true;
                    //nuevaPersona.usuario = usuario;
                    //nuevaPersona.fechaRegistro = DateTime.Now;
                    //ctx.cat_personas.Add(nuevaPersona);
                    //ctx.SaveChanges();

                    string connectionString = ConfigurationManager.ConnectionStrings["AdmonUsers"].ConnectionString;
                    SqlConnection conexion = new SqlConnection(connectionString);
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("ins_resguardos", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@nombre", txtnombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@pwd", Seguridad.Encriptar(txtPassword.Text.Trim()));
                    cmd.ExecuteNonQuery();
                    conexion.Close();

                    txtUsuario.Text = "";
                    txtPassword.Text = "";
                    txtConfirmaPassword.Text = "";
                    //txtNombreCompleto.Text = "";

                    //lbl_msj.Text = "EL USUARIO '" + usuario + "' HA SIDO CREADO SATISFACTORIAMENTE";
                    //mpe_msj.Show();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('El usuario ha sido creado exitosamente','info')", true);
                }
                else
                {
                    lbl_msj.Text = "YA EXISTE ESE NOMBRE DE USUARIO";
                    mpe_msj.Show();
                }
            }
            catch (Exception ex)
            {
                lbl_msj.Text = "ERROR AL INTENTAR CREAR EL NUEVO USUARIO:" + ex.InnerException;
                mpe_msj.Show();
            }
        }
        public void carga_roles()
        {
            try
            {
                string[] roles = Roles.GetAllRoles();
                ddlrole.DataSource = roles;
                ddlrole.DataBind();
                ddlrole.SelectedIndex = 0;
             }
            catch (Exception ex)
            {
                _ = ex.Message;
            }
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            try
            {
                // Normaliza el dominio
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper, RegexOptions.None, TimeSpan.FromMilliseconds(200));

                // Examines the domain part of the email and normalizes it.
                string DomainMapper(Match match)
                {
                    // Use IdnMapping class to convert Unicode domain names.
                    var idn = new IdnMapping();

                    // Pull out and process domain name (throws ArgumentException on invalid)
                    string domainName = idn.GetAscii(match.Groups[2].Value);

                    return match.Groups[1].Value + domainName;
                }
            }
            catch (RegexMatchTimeoutException e)
            {
                return false;
            }
            catch (ArgumentException e)
            {
                return false;
            }

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }
    }
}

