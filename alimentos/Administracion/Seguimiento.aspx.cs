using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using DLLalimentos;

namespace alimentos.Reportes
{
    public partial class Seguimiento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void txtFolio_TextChanged(object sender, EventArgs e)
        {
            eds_SeguimientoSolicitud.Where = "it.solicitud_articulos.folio LIKE '" + txtFolio.Text + "%'";
            gvSegSolicitud.DataBind();
        }
        public void InicializarPager(GridView gridView, GridViewRow gvFilaPager, Page pager, string ddlPaginador)
        {
            int pagActual = gridView.PageIndex;
            int pagTotales = gridView.PageCount;
            ImageButton btnFirst = (ImageButton)gvFilaPager.FindControl("imgBtnPrimera");
            ImageButton btnPrevious = (ImageButton)gvFilaPager.FindControl("imgBtnAnterior");
            ImageButton btnNext = (ImageButton)gvFilaPager.FindControl("imgBtnSiguiente");
            ImageButton btnLast = (ImageButton)gvFilaPager.FindControl("imgBtnUltima");
            btnFirst.Enabled = btnPrevious.Enabled = (pagActual != 0);
            btnNext.Enabled = btnLast.Enabled = (pagActual < (pagTotales - 1));
            DropDownList ddlSelectPag = (DropDownList)gvFilaPager.FindControl(ddlPaginador);
            ddlSelectPag.Items.Clear();
            for (int i = 1; i <= gridView.PageCount; i++)
            {
                ddlSelectPag.Items.Add(i.ToString());
            }
            ddlSelectPag.SelectedIndex = pagActual;
            string strPgeIndx = "Página " + Convert.ToString(gridView.PageIndex + 1) + " de " + gridView.PageCount.ToString();
            Label lblpageindx = (Label)gvFilaPager.FindControl("lblPagActual");
            lblpageindx.Text = strPgeIndx;
        }
        protected void ddlSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvSegSolicitud.PageIndex = ((DropDownList)sender).SelectedIndex;
        }
        protected void gvSegSolicitud_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Pager)
            {
                InicializarPager(gvSegSolicitud, e.Row, this, "ddlSelector");
            }
        }

        protected void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            eds_SeguimientoSolicitud.Where = "it.UserName LIKE '%" + txtUsuario.Text + "%'";
            gvSegSolicitud.DataBind();
        }

        protected void gvSegSolicitud_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                AdministrarEstatus addor = new AdministrarEstatus();
                seguimientosolicitud segSolActual = EntityDataSourceExtensions.GetItemObject<seguimientosolicitud>(e.Row.DataItem);
                comportamientoColores((int)segSolActual.idstatus, addor, e.Row);
            }
        }
        protected void comportamientoColores(int idStatus, AdministrarEstatus administrador, GridViewRow fila)
        {
            int rojo; int verde; int azul;
            administrador.getColorDeEstatus(idStatus, out rojo, out verde, out azul);
            Label lblStatus = (Label)fila.FindControl("lblStatus");
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(rojo, verde, azul);
        }
        static class EntityDataSourceExtensions
        {
            public static TEntity GetItemObject<TEntity>(object dataItem) where TEntity : class
            {
                var entity = dataItem as TEntity;
                if (entity != null)
                {
                    return entity;
                }
                var td = dataItem as ICustomTypeDescriptor;
                if (td != null)
                {
                    return (TEntity)td.GetPropertyOwner(null);
                }
                return null;
            }
        }

        protected void txtTipoSeg_TextChanged(object sender, EventArgs e)
        {
            eds_SeguimientoSolicitud.Where = "it.tipo_seguimiento.descripcion LIKE '%" + txtTipoSeg.Text + "%'";
            gvSegSolicitud.DataBind();
        }

        protected void btnManual_Click(object sender, EventArgs e)
        {
            //string FilePath = Server.MapPath("Manual_Abastecimiento_Alimentos_v1-2.pdf");
            //WebClient User = new WebClient();
            //Byte[] FileBuffer = User.DownloadData(FilePath);
            //if (FileBuffer != null)
            //{
            //    Response.ContentType = "application/pdf";
            //    Response.AddHeader("Content-Length", FileBuffer.Length.ToString());
            //    Response.AddHeader("Content-Type", "application/pdf");
            //    Response.AddHeader("Content-Disposition", "inline");
            //    Response.BinaryWrite(FileBuffer);
            //    Response.End();
            //}

            Response.Redirect("Manual_Abastecimiento_Alimentos_v1-2.pdf");


            //string username = "Zaira Garcia";
            //string password = "Pedidos14";
            //MembershipUser mu = Membership.GetUser(username);
            //mu.ChangePassword(mu.ResetPassword(), password);

            //string path = Server.MapPath("Manual_Abastecimiento_Alimentos_v1-2.pdf");
            //WebClient client = new WebClient();
            //Byte[] buffer = client.DownloadData(path);

            //if (buffer != null)
            //{
            //    Response.ContentType = "application/pdf";
            //    Response.AddHeader("content-length", buffer.Length.ToString());
            //    Response.BinaryWrite(buffer);
            //}
        }
    }
}