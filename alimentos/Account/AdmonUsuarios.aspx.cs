using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Security;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace alimentos.Administracion
{
    public partial class AdmonUsuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                //Prueba
            {
                try
                {
                    string opcion = Request.QueryString["opcion"];
                    if (opcion == "B" && Request.QueryString["usuario"] != null)
                    {
                        if (Membership.DeleteUser(Convert.ToString(Request.QueryString["usuario"])))
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Usuario eliminado correctamente','info')", true);
                            EliminaUsuario(Convert.ToString(Request.QueryString["usuario"]));
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('No se pudo eliminar al usuario','warning')", true);
                        }
                    }
                    if (opcion == "S" && Request.QueryString["iduser"] != null && Request.QueryString["status"] != null)
                    {
                        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                        SqlConnection conexion = new SqlConnection(connectionString);
                        SqlCommand cmd = new SqlCommand("upd_status_membership", conexion);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@iduser", Request.QueryString["iduser"]);
                        cmd.Parameters.AddWithValue("@op", Request.QueryString["status"]);
                        conexion.Open();
                        cmd.ExecuteScalar();
                        cmd.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    _ = ex.Message;
                }
                llenarUsuarios();
            }
        }

        private void llenarUsuarios()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            SqlConnection conexion = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("[sel_usuarios]", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@valor", tbBuscarx.Text.Trim());
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgUsuarios.DataSource = dt;
            dgUsuarios.DataBind();
            conexion.Close();
        }

        protected void ImgBuscar_Click(object sender, ImageClickEventArgs e)
        {
            llenarUsuarios();
        }

        protected void dgUsuarios_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            dgUsuarios.PageIndex = e.NewPageIndex;
            llenarUsuarios(); 
        }

        protected void ddlpageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgUsuarios.PageSize = Convert.ToInt32(ddlpageSize.SelectedValue);
            llenarUsuarios(); 
        }

        protected void rd1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton selectButton = (RadioButton)sender;
            GridViewRow row = (GridViewRow)selectButton.Parent.Parent;
            int a = row.RowIndex;
            foreach (GridViewRow rw in dgUsuarios.Rows)
            {
                if (selectButton.Checked)
                {
                    if (rw.RowIndex != a)
                    {
                        RadioButton rd = rw.FindControl("rd1") as RadioButton;
                        rd.Checked = false;
                    }
                }
            }
        }



        protected void dgUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void Imgimprimeres_Command(object sender, CommandEventArgs e)
        {
            var usuario = ((ImageButton)sender).CommandArgument;
            generaResguardo(usuario);
        }

        protected void Imgcancelar_Command(object sender, CommandEventArgs e)
        {
        var usuario = e.CommandArgument.ToString();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "confirma('Cerrar cuenta de " + usuario + " ¿Esta seguro?','AdmonUsuarios.aspx?opcion=B&Usuario=" + usuario + "')", true);
        }

       
        protected void Imgcambiarcontra_Command(object sender, CommandEventArgs e)
        {
        var usuario = e.CommandArgument.ToString();
        Session["usuario"] = usuario;
        ScriptManager.RegisterStartupScript(this, GetType(), "AbrirModal", "AbrirModal();", true);
        }

        protected void btn_CambiaPassword_Click(object sender, EventArgs e)
        {
            try
            {
                string username = Session["usuario"].ToString();
                string password = NewPassword.Text;
                MembershipUser mu = Membership.GetUser(username);
                if (mu != null)
                {
                    if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                    {
                        mu.IsApproved = true;
                        if (mu.IsLockedOut)
                        {
                            mu.UnlockUser();
                        }
                        mu.ChangePassword(mu.ResetPassword(), password);
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Contraseña cambiada exitosamente','info')", true);

                        //lbl_msj.Text = "La cuenta " + username + " ha sido actualizada con éxito.";
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('La cuenta ' + username + ' ha sido actualizada con éxito.','info')", true);
                        //mpe_msj.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                //lbl_msj.Text = "Ocurrió un error al intentar cambiar la contraseña: " + ex.InnerException;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Ocurrió un error al intentar cambiar la contraseña','warning')", true);
                //mpe_msj.Show();
            }
            //string username = Session["usuario"].ToString();
            //string password = NewPassword.Text;
            //string oldPassword = CurrentPassword.Text;
            //try
            //{
            //    MembershipUser mu = Membership.GetUser(username);
            //    if (mu != null)
            //    {
            //        mu.IsApproved = true;
            //        if (mu.IsLockedOut)
            //        {
            //            mu.UnlockUser();
            //        }
            //        if (Membership.ValidateUser(username, oldPassword))
            //        {
            //            mu.ChangePassword(mu.ResetPassword(), password);
            //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Contraseña cambiada exitosamente','info')", true);
            //        }
            //        else
            //        {
            //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "alertame('Contraseña actual incorrecta, no se han realizado cambios','warning')", true);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _ = ex.Message;
            //}
        }   

        protected void LinkButton1_Click1(object sender, EventArgs e)
        {
            Response.Redirect("CrearUsuario.aspx");
            //ScriptManager.RegisterStartupScript(this, GetType(), "AbrirModal", "AbrirNuevo();", true);
        }

        protected void dgUsuarios_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string status;
            foreach (GridViewRow rw in dgUsuarios.Rows)
            {
                CheckBox cbstatus = rw.FindControl("chkstatus") as CheckBox;
                ImageButton img = rw.FindControl("Imgimprimeres") as ImageButton;
                ScriptManager.GetCurrent(Page).RegisterPostBackControl(img);
                status = Convert.ToString(dgUsuarios.DataKeys[rw.RowIndex]["Status"]);
                if (status == "S")
                {
                    cbstatus.Checked = true;
                }
                else
                {
                    cbstatus.Checked = false;
                }
            }
        }

        protected void chkstatus_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox valorcheck = (CheckBox)sender;
            GridViewRow row = (GridViewRow)valorcheck.Parent.Parent;
            int a = row.RowIndex;
            string status = Convert.ToString(dgUsuarios.DataKeys[a]["Status"]);
            string userid = Convert.ToString(dgUsuarios.DataKeys[a]["UserId"]);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "VariableRegisteration", "confirma('Se cambiará el status de la cuenta ¿Esta seguro?','AdmonUsuarios.aspx?opcion=S&iduser=" + userid + "&status=" + status + "')", true);
        }

        public void EliminaUsuario(string nombre)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                SqlConnection conexion = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand("del_resguardo", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@usuario", nombre);
                cmd.ExecuteNonQuery();
                conexion.Close();
            }
            catch (Exception ex)
            {
                _ = ex.Message;
            }
        }

        public void generaResguardo(string usures)
        {
            string nombreres = "";
            string pwdres = "";

            string connectionString = ConfigurationManager.ConnectionStrings["AdmonUsers"].ConnectionString;
            SqlConnection conexion = new SqlConnection(connectionString);
            conexion.Open();
            SqlCommand cmd = new SqlCommand("[sel_res_usuarios]", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@usuario", usures);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                nombreres = Convert.ToString(reader["nombre"]);
                pwdres = Seguridad.DesEncriptar(Convert.ToString(reader["pwd"]));
            }
            cmd.Dispose();
            conexion.Close();

            Document doc = new Document(PageSize.LETTER);

            var output = new MemoryStream();
            var writer = PdfWriter.GetInstance(doc, output);

            doc.AddTitle("Resguardo de cuenta de Usuario");
            doc.AddCreator("Julio César Ayala Bernal");

            doc.Open();

            //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\Users\jayalab\Documents\Convivencia_Escudos-01.png");
            //imagen.BorderWidth = 0;
            //imagen.Alignment = Element.ALIGN_CENTER;
            //float percentage = 0.0f;
            //percentage = 500 / imagen.Width;
            //imagen.ScalePercent(percentage * 100);

            //doc.Add(imagen);

            iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, iTextSharp.text.Font.BOLD, BaseColor.BLACK);

            Paragraph titulo = new Paragraph("RESGUARDO DE CUENTA DE USUARIO", _standardFont);
            titulo.Alignment = Element.ALIGN_CENTER;
            doc.Add(titulo);

            Paragraph sistema = new Paragraph(ConfigurationManager.AppSettings["sistema"], _standardFont);
            sistema.Alignment = Element.ALIGN_CENTER;
            doc.Add(sistema);
            doc.Add(Chunk.NEWLINE);

            iTextSharp.text.Font cuerpo = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            iTextSharp.text.Font firmasfuente = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

            Paragraph fecha = new Paragraph("FECHA: " + DateTime.Now.ToString(), cuerpo);
            fecha.Alignment = Element.ALIGN_RIGHT;
            doc.Add(fecha);
            doc.Add(Chunk.NEWLINE);
            // Se crean las tablas (en este caso 3)

            PdfPTable tblvalores = new PdfPTable(2);
            tblvalores.WidthPercentage = 100;
            var colWidthPercentages = new[] { 18f, 70f };
            tblvalores.SetWidths(colWidthPercentages);

            // Se configura el título de las columnas de la tabla
            PdfPCell nombre = new PdfPCell(new Phrase("Nombre", cuerpo));
            nombre.BorderWidth = 1;
            nombre.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell valornombre = new PdfPCell(new Phrase(nombreres, cuerpo));
            valornombre.BorderWidth = 1;
            valornombre.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell area = new PdfPCell(new Phrase("Area", cuerpo));
            area.BorderWidth = 1;
            area.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell valorarea = new PdfPCell(new Phrase(ConfigurationManager.AppSettings["arearesguardo"], cuerpo));
            valorarea.BorderWidth = 1;
            valorarea.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell usuario = new PdfPCell(new Phrase("Usuario", cuerpo));
            usuario.BorderWidth = 1;
            usuario.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell valorusuario = new PdfPCell(new Phrase(usures, cuerpo));
            valorusuario.BorderWidth = 1;
            valorusuario.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell contra = new PdfPCell(new Phrase("Contraseña", cuerpo));
            contra.BorderWidth = 1;
            contra.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell valorcontra = new PdfPCell(new Phrase(pwdres, cuerpo));
            valorcontra.BorderWidth = 1;
            valorcontra.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell liga = new PdfPCell(new Phrase("Liga para acceder", cuerpo));
            liga.BorderWidth = 1;
            liga.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell valorliga = new PdfPCell(new Phrase(ConfigurationManager.AppSettings["liga"], cuerpo));
            valorliga.BorderWidth = 1;
            valorliga.BorderColor = new BaseColor(205, 205, 205);

            // se agrega las celdas a la tabla
            tblvalores.AddCell(nombre);
            tblvalores.AddCell(valornombre);
            tblvalores.AddCell(area);
            tblvalores.AddCell(valorarea);
            tblvalores.AddCell(usuario);
            tblvalores.AddCell(valorusuario);
            tblvalores.AddCell(contra);
            tblvalores.AddCell(valorcontra);
            tblvalores.AddCell(liga);
            tblvalores.AddCell(valorliga);

            doc.Add(tblvalores);
            doc.Add(Chunk.NEWLINE);
            PdfPTable firmas = new PdfPTable(3);
            firmas.WidthPercentage = 100;
            var firmasPercentages = new[] { 40f, 20f, 40f };
            firmas.SetWidths(firmasPercentages);

            PdfPCell entrega = new PdfPCell(new Phrase("ENTREGA", firmasfuente));
            entrega.BorderWidth = 0;
            entrega.HorizontalAlignment = Element.ALIGN_CENTER;
            entrega.FixedHeight = 30f;

            PdfPCell espacio = new PdfPCell(new Phrase("", firmasfuente));
            espacio.BorderWidth = 0;
            espacio.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell recibe = new PdfPCell(new Phrase("RECIBE", firmasfuente));
            recibe.BorderWidth = 0;
            recibe.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell nombreentrega = new PdfPCell(new Phrase("L.I. RAÚL MESTIZO RAMÍREZ", cuerpo));
            nombreentrega.BorderWidth = 1;
            nombreentrega.Border = Rectangle.TOP_BORDER;
            nombreentrega.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell espacio2 = new PdfPCell(new Phrase("", firmasfuente));
            espacio2.BorderWidth = 0;
            espacio2.Border = Rectangle.TOP_BORDER;
            espacio2.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell nombrerecibe = new PdfPCell(new Phrase(nombreres, cuerpo));
            nombrerecibe.BorderWidth = 1;
            nombrerecibe.Border = Rectangle.TOP_BORDER;
            nombrerecibe.HorizontalAlignment = Element.ALIGN_CENTER;
            firmas.AddCell(entrega);
            firmas.AddCell(espacio);
            firmas.AddCell(recibe);
            firmas.AddCell(nombreentrega);
            firmas.AddCell(espacio2);
            firmas.AddCell(nombrerecibe);

            doc.Add(firmas);
            //doc.Add(imagen);
            doc.Add(titulo);
            doc.Add(sistema);
            doc.Add(Chunk.NEWLINE);
            doc.Add(fecha);
            doc.Add(Chunk.NEWLINE);
            //

            tblvalores.DeleteRow(3);

            PdfPCell contran = new PdfPCell(new Phrase("Contraseña", cuerpo));
            contran.BorderWidth = 1;
            contran.BorderColor = new BaseColor(205, 205, 205);

            PdfPCell valorcontran = new PdfPCell(new Phrase("********", cuerpo));
            valorcontran.BorderWidth = 1;
            valorcontran.BorderColor = new BaseColor(205, 205, 205);
            tblvalores.AddCell(contran);
            tblvalores.AddCell(valorcontran);

            doc.Add(tblvalores);
            doc.Add(Chunk.NEWLINE);
            doc.Add(firmas);
            doc.Close();
            Response.ContentType = "application/pdf";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.AddHeader("content-disposition", "inline;filename=Receipt-test.pdf");
            Response.BinaryWrite(output.ToArray());
            Response.End();
        }
    }
}
