using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace cursos
{
    public partial class About : System.Web.UI.Page
    {
        string cadenaConexion;
        SqlConnection conexion;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.cadenaConexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            this.conexion = new SqlConnection(cadenaConexion);

            if (!IsPostBack)
            {
                consultarCursos();
            }
        }

        // Método para limpiar los campos
        public void limpiarCampos()
        {
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            txtNombre.Focus();
        }

        // Botón Cancelar
        protected void btnCancelarCurso_Click(object sender, EventArgs e)
        {
            limpiarCampos();
            lblMensajesCurso.Text = "Formulario limpiado correctamente.";
            lblMensajesCurso.CssClass = "alert alert-success";
        }

        // Botón Guardar (Insertar nuevo curso)
        protected void btnAgregarCurso_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                lblMensajesCurso.Text = "Todos los campos son obligatorios.";
                lblMensajesCurso.CssClass = "alert alert-warning";
                return;
            }

            SqlCommand comando = new SqlCommand("spInsertarCurso", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@nomCurso", txtNombre.Text);
            comando.Parameters.AddWithValue("@desCurso", txtDescripcion.Text);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
                conexion.Close();
                lblMensajesCurso.Text = "Curso agregado correctamente.";
                lblMensajesCurso.CssClass = "alert alert-success";
                limpiarCampos();
                consultarCursos();
            }
            catch (Exception ex)
            {
                lblMensajesCurso.Text = "Error al agregar curso: " + ex.Message;
                lblMensajesCurso.CssClass = "alert alert-danger";
            }
        }

        // Cargar cursos en el GridView
        public void consultarCursos()
        {
            SqlCommand comando = new SqlCommand("spSeleccionarCursos", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            try
            {
                conexion.Open();
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                gvCursos.DataSource = tabla;
                gvCursos.DataBind();
                conexion.Close();
            }
            catch (Exception ex)
            {
                lblMensajesCurso.Text = "Error al cargar cursos: " + ex.Message;
                lblMensajesCurso.CssClass = "alert alert-danger";
            }
        }

        // Editar fila
        protected void gvCursos_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvCursos.EditIndex = e.NewEditIndex;
            consultarCursos();
        }

        // Cancelar edición
        protected void gvCursos_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvCursos.EditIndex = -1;
            consultarCursos();
        }

        // Actualizar fila
        protected void gvCursos_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int idCurso = Convert.ToInt32(gvCursos.DataKeys[e.RowIndex].Value);
            string nuevoNombre = ((System.Web.UI.WebControls.TextBox)gvCursos.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();
            string nuevaDescripcion = ((System.Web.UI.WebControls.TextBox)gvCursos.Rows[e.RowIndex].Cells[2].Controls[0]).Text.Trim();

            if (string.IsNullOrWhiteSpace(nuevoNombre) || string.IsNullOrWhiteSpace(nuevaDescripcion))
            {
                lblMensajesCurso.Text = "Nombre y Descripción no pueden estar vacíos.";
                lblMensajesCurso.CssClass = "alert alert-warning";
                return;
            }

            SqlCommand comando = new SqlCommand("spActualizarCurso", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@idCurso", idCurso);
            comando.Parameters.AddWithValue("@nomCurso", nuevoNombre);
            comando.Parameters.AddWithValue("@desCurso", nuevaDescripcion);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
                conexion.Close();
                lblMensajesCurso.Text = "Curso actualizado correctamente.";
                lblMensajesCurso.CssClass = "alert alert-success";
                gvCursos.EditIndex = -1;
                consultarCursos();
            }
            catch (Exception ex)
            {
                lblMensajesCurso.Text = "Error al actualizar curso: " + ex.Message;
                lblMensajesCurso.CssClass = "alert alert-danger";
            }
        }

        // Eliminar fila
        protected void gvCursos_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int idCurso = Convert.ToInt32(gvCursos.DataKeys[e.RowIndex].Value);

            SqlCommand comando = new SqlCommand("spEliminarCurso", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@idCurso", idCurso);

            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
                conexion.Close();
                lblMensajesCurso.Text = "Curso eliminado correctamente.";
                lblMensajesCurso.CssClass = "alert alert-success";
                consultarCursos();
            }
            catch (Exception ex)
            {
                lblMensajesCurso.Text = "Error al eliminar curso: " + ex.Message;
                lblMensajesCurso.CssClass = "alert alert-danger";
            }
        }
    }
}