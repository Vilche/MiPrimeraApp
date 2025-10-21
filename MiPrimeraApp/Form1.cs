using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Data.SqlClient;


namespace MiPrimeraApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

         

        }

        string conexion = "Server=PC-VILCHE\\SQLEXPRESS;Database=db_Estudiantes;integrated Security=True;\r\n";
        private void Form1_Load(object sender, EventArgs e)
        {
    
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {
  

        }

        private void nuevoHijoToolStripMenuItem_Click(object sender, EventArgs e)
        {


        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);

            try
            {
                cn.Open();
                string query = "INSERT INTO Tabla_Estudiantes (Nombre, Edad) VALUES (@nombre, @edad)";
                SqlCommand comando = new SqlCommand(query, cn);

                //comando.Parameters.AddWithValue("@id", Convert.ToInt32(textBox3.Text));
                comando.Parameters.AddWithValue("@nombre", textBox1.Text);
                comando.Parameters.AddWithValue("@edad", Convert.ToInt32(textBox2.Text));

                comando.ExecuteNonQuery();

                cn.Close();

                MessageBox.Show("Estudiante agregado correctamente.");

            }
            catch (Exception ex) {

                MessageBox.Show("Error: " + ex.Message);

            }

            cargarDatos();
        }  
        private void Form1_Load_1(object sender, EventArgs e)
        {
            cargarDatos();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        //metodo para cargar mis datos

        private void cargarDatos()
        {

            SqlConnection cn = new SqlConnection(conexion);

            try
            {
                cn.Open();
                SqlDataAdapter adaptador = new SqlDataAdapter("SELECT * FROM Tabla_Estudiantes", cn);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dataGridView1.DataSource = tabla;
                //Mostrarnos la informacion de la tabla en la grid


                if (dataGridView1.Columns["btnActualizar"] == null) {

                    DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
                    btnCol.HeaderText = "Accion";
                    btnCol.Name = "btnActualizar";
                    btnCol.Text = "Actualizar";

                    btnCol.UseColumnTextForButtonValue = true;

                    dataGridView1.Columns.Add(btnCol);
                }

                if (dataGridView1.Columns["btnEliminar"] == null) {

                    DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();

                    btnCol.HeaderText = "Accion";
                    btnCol.Name = "btnEliminar";
                    btnCol.Text = "Eliminar";

                    btnCol.UseColumnTextForButtonValue = true;

                    dataGridView1.Columns.Add(btnCol);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }


        private int idSeleccionado = 0;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dataGridView1.Columns["btnActualizar"].Index)
            {
                //Obtener los valores

                idSeleccionado = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["IdEstudiante"].Value);
                string nombre = dataGridView1.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                int Edad = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Edad"].Value);


                textBox1.Text = nombre;
                textBox2.Text = Edad.ToString();


                MessageBox.Show("El estudiante puede ser editado");

            }

            if(e.RowIndex >= 0 && e.ColumnIndex == dataGridView1.Columns["btnEliminar"].Index)
            {
                idSeleccionado = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["IdEstudiante"].Value);


                var confirmar = MessageBox.Show("Estas seguro de que quieres eliminarlo ?", "Confirmacion",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

                if(confirmar == DialogResult.Yes)
                {
                    try
                    {
                        SqlConnection cn = new SqlConnection(conexion);
                        cn.Open();

                        string query = "DELETE FROM Tabla_Estudiantes WHERE IdEstudiante = @id";
                        SqlCommand comando = new SqlCommand(query, cn);

                        comando.Parameters.AddWithValue("@id", idSeleccionado);

                        comando.ExecuteNonQuery();

                        MessageBox.Show("Estudiante Eliminado Correctamente");


                    }
                    catch (Exception ex) {
                        
                        
                        MessageBox.Show("Error: " + ex.Message);

                    }
                }
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection(conexion);

            try
            {

                cn.Open();
                string query = "UPDATE Tabla_Estudiantes SET Nombre=@nombre,Edad=@edad WHERE IdEstudiante=@id";

                SqlCommand comando = new SqlCommand(query, cn);
                comando.Parameters.AddWithValue("@id", Convert.ToInt32(idSeleccionado));
                comando.Parameters.AddWithValue("@nombre", textBox1.Text);
                comando.Parameters.AddWithValue("@edad", Convert.ToInt32(textBox2.Text));

                comando.ExecuteNonQuery();

                MessageBox.Show("El Estudiante ha sido actualizado");

                cargarDatos();

            }catch (Exception ex) {

                MessageBox.Show("Error: " + ex.Message);

            }
        }
    }
}
