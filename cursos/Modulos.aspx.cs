using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace cursos
{
    public partial class Modulos : System.Web.UI.Page
    {
        string cadenaConexion;
        SqlConnection conexion;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.cadenaConexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            this.conexion = new SqlConnection(cadenaConexion);

            if (!IsPostBack)
            {
                cargarCursos(); // Cargar los cursos disponibles en el DropDown
                cargarModulos(); // Consultar los módulos registrados
            }
        }

        // Método para limpiar los campos
        public void limpiarCampos()
        {
            txtNombreModulo.Text = "";
            txtDuracionModulo.Text = "";
            ddlCursos.SelectedIndex = -1;
            txtNombreModulo.Focus();
        }

        // Botón Cancelar
        protected void btnCancelarModulo_Click(object sender, EventArgs e)
        {
            limpiarCampos();
            lblMensajesModulo.Text = "Formulario limpiado correctamente.";
            lblMensajesModulo.CssClass = "alert alert-success";
        }

        // Botón Guardar 
        protected void btnAgregarModulo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreModulo.Text) || string.IsNullOrWhiteSpace(txtDuracionModulo.Text) || ddlCursos.SelectedIndex == -1)
            {
                lblMensajesModulo.Text = "Todos los campos son obligatorios.";
                lblMensajesModulo.CssClass = "alert alert-warning";
                return;
            }

            int idCurso = int.Parse(ddlCursos.SelectedValue);
            string nomModulo = txtNombreModulo.Text;
            int durModulo = int.Parse(txtDuracionModulo.Text);

            SqlCommand comando = new SqlCommand("spInsertarModulo", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@idCurso", idCurso);
            comando.Parameters.AddWithValue("@nomModulo", nomModulo);
            comando.Parameters.AddWithValue("@durModulo", durModulo);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
                conexion.Close();
                lblMensajesModulo.Text = "Módulo agregado correctamente.";
                lblMensajesModulo.CssClass = "alert alert-success";
                limpiarCampos();
                cargarModulos(); // Refrescar la lista de módulos
            }
            catch (Exception ex)
            {
                lblMensajesModulo.Text = "Error al agregar módulo: " + ex.Message;
                lblMensajesModulo.CssClass = "alert alert-danger";
            }
        }

        // Cargar módulos en el GridView
        public void cargarModulos()
        {
            SqlCommand comando = new SqlCommand("spSeleccionarModulos", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            try
            {
                conexion.Open();
                SqlDataReader reader = comando.ExecuteReader();
                gvModulos.DataSource = reader;
                gvModulos.DataBind();
                conexion.Close();
            }
            catch (Exception ex)
            {
                lblMensajesModulo.Text = "Error al cargar módulos: " + ex.Message;
                lblMensajesModulo.CssClass = "alert alert-danger";
            }
        }

        // Cargar módulos por curso seleccionado
        public void cargarModulosPorCurso(int idCurso)
        {
            SqlCommand comando = new SqlCommand("spSeleccionarModulosPorCurso", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@idCurso", idCurso); 

            try
            {
                conexion.Open();
                SqlDataReader reader = comando.ExecuteReader();
                gvModulos.DataSource = reader;
                gvModulos.DataBind();
                conexion.Close();
            }
            catch (Exception ex)
            {
                lblMensajesModulo.Text = "Error al cargar módulos: " + ex.Message;
                lblMensajesModulo.CssClass = "alert alert-danger";
            }
        }

        // Cargar los cursos disponibles en el dropdown
        public void cargarCursos()
        {
            SqlCommand comando = new SqlCommand("spSeleccionarCursos", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            try
            {
                conexion.Open();
                SqlDataReader reader = comando.ExecuteReader();
                ddlCursos.DataSource = reader;
                ddlCursos.DataTextField = "nomCurso";
                ddlCursos.DataValueField = "idCurso";
                ddlCursos.DataBind();
                conexion.Close();
            }
            catch (Exception ex)
            {
                lblMensajesModulo.Text = "Error al cargar los cursos: " + ex.Message;
                lblMensajesModulo.CssClass = "alert alert-danger";
            }
        }

        // Editar fila
        protected void gvModulos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvModulos.EditIndex = e.NewEditIndex;
            cargarModulos(); // Actualizar la vista de módulos
        }

        // Cancelar edición
        protected void gvModulos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvModulos.EditIndex = -1;
            cargarModulos(); 
        }

        // Actualizar fila
        protected void gvModulos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int idModulo = Convert.ToInt32(gvModulos.DataKeys[e.RowIndex].Values[0]);
            string nomModulo = (gvModulos.Rows[e.RowIndex].Cells[1].Controls[0] as TextBox).Text;
            int durModulo = int.Parse((gvModulos.Rows[e.RowIndex].Cells[2].Controls[0] as TextBox).Text);

            if (string.IsNullOrWhiteSpace(nomModulo) || durModulo <= 0)
            {
                lblMensajesModulo.Text = "Nombre y duración son obligatorios.";
                lblMensajesModulo.CssClass = "alert alert-warning";
                return;
            }

            SqlCommand comando = new SqlCommand("spActualizarModulo", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@idModulo", idModulo);
            comando.Parameters.AddWithValue("@nomModulo", nomModulo);
            comando.Parameters.AddWithValue("@durModulo", durModulo);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
                conexion.Close();
                lblMensajesModulo.Text = "Módulo actualizado correctamente.";
                lblMensajesModulo.CssClass = "alert alert-success";
                gvModulos.EditIndex = -1;
                cargarModulos(); 
            }
            catch (Exception ex)
            {
                lblMensajesModulo.Text = "Error al actualizar módulo: " + ex.Message;
                lblMensajesModulo.CssClass = "alert alert-danger";
            }
        }


        // Eliminar fila
        protected void gvModulos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int idModulo = Convert.ToInt32(gvModulos.DataKeys[e.RowIndex].Values[0]);

            SqlCommand comando = new SqlCommand("spEliminarModulo", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@idModulo", idModulo);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
                conexion.Close();
                lblMensajesModulo.Text = "Módulo eliminado correctamente.";
                lblMensajesModulo.CssClass = "alert alert-success";
                cargarModulos(); // Actualizar la lista de módulos
            }
            catch (Exception ex)
            {
                lblMensajesModulo.Text = "Error al eliminar módulo: " + ex.Message;
                lblMensajesModulo.CssClass = "alert alert-danger";
            }
        }

        // Cargar módulos por curso seleccionado
        protected void ddlCursos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idCurso = int.Parse(ddlCursos.SelectedValue);
            cargarModulosPorCurso(idCurso); 
        }
    }
}