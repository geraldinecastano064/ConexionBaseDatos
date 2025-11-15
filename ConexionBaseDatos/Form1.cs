using System.Data;
using Microsoft.Data.SqlClient;// lo estaba generando con System.Data.SqlClient, pero me salian advertencias de ser obsoleto

namespace ConexionBaseDatos
{
    public partial class Form1 : Form
    {
        private string servidor = "LAPTOP-QNC2CQNA\\SQLEXPRESS";
        private string baseDatos = "personal";
        private string usuario = "LAPTOP-QNC2CQNA\\geral";
        private string clave = "";

        private string cadenaConexion
        {
            get
            {
                return "Server=" + servidor +
                    ";Database=" + baseDatos +
                    ";Integrated Security=true;" +
                    "TrustServerCertificate=True;";
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    con.Open();
                    MessageBox.Show("Conexión exitosa a SQL Server");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void ListarEmpleados()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();

                    string consulta = "SELECT * FROM empleados ORDER BY idempleado";
                    SqlDataAdapter da = new SqlDataAdapter(consulta, conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvEmpleados.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtId.Text = "";
            txtApellido.Text = "";
            txtNombre.Text = "";
            txtDireccion.Text = "";
            txtEmail.Text = "";

            txtId.Focus();
        }
        private void btnListar_Click(object sender, EventArgs e)
        {
            ListarEmpleados();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();

                    string sql = "INSERT INTO empleados VALUES (@id, @ape, @nom, @dir, @email)";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    cmd.Parameters.AddWithValue("@ape", txtApellido.Text);
                    cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@dir", txtDireccion.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Empleado agregado.");
                    ListarEmpleados();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();

                    string sql = "UPDATE empleados SET apellido=@ape, nombre=@nom, direccion=@dir, email=@em WHERE idempleado=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    cmd.Parameters.AddWithValue("@ape", txtApellido.Text);
                    cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@dir", txtDireccion.Text);
                    cmd.Parameters.AddWithValue("@em", txtEmail.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Empleado actualizado.");
                    ListarEmpleados();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();

                    string sql = "DELETE FROM empleados WHERE idempleado=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@id", txtId.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Empleado eliminado.");
                    ListarEmpleados();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
