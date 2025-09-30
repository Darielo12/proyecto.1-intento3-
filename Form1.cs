using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto._1_intento3_
{
    public partial class Form1 : Form
    {
        Repositorio<Estudiante> repo = new Repositorio<Estudiante>(10);//inicializacion del repositorio con capacidad de 10

        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try//inicio de try catch
            {
                int id = int.Parse(txtId.Text);
                string nombre = txtNombre.Text;
                int edad = int.Parse(txtEdad.Text);
                double calificacion = double.Parse(txtCalificacion.Text);

                Estudiante nuevo = new Estudiante(id, nombre, edad, calificacion);//objeto estudiante mas parametros a mostar
                repo.Agregar(nuevo);

                MessageBox.Show(" el estudiante se agrego correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("a ocurrido un error:" + ex.Message);//mensaje de error propuesto por el sistema
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvEstudiantes.Rows.Clear();

            foreach (var est in repo.Listar())
            {
                Estudiante e1 = est as Estudiante;
                dgvEstudiantes.Rows.Add(e1.Id, e1.Nombre, e1.Edad, e1.Calificacion);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text); 
                int indice = repo.BuscarPorIdRecursivo(id);

                if (indice != -1)
                    MessageBox.Show("el estudiante se encontro en el indice " + indice);
                else
                    MessageBox.Show("no se ah encontrado a el estudiante intente mas tarde ");
            }
            catch (Exception ex)
            {
                MessageBox.Show("a ocurrido un error " + ex.Message); //mensaje de error propuesto por el sistema
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                int indice = repo.BuscarPorIdRecursivo(id);

                if (indice != -1)
                {
                    repo.Eliminar(indice);
                    MessageBox.Show("el estudiante se borro correctamente ;)(toque mostrar para refrescar)."); //mensaje de exito
                }
                else
                {
                    MessageBox.Show("el id es incorrecto intenta con otro "); //mensaje de error propuesto por el sistema
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(" un error ah sido encontrado intenta mas tarde" + ex.Message); //mensaje de error propuesto por el sistema
            }
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            double promedio = repo.CalcularPromedioRecursivo();
            lblPromedio.Text = "Promedio: " + promedio.ToString("F2"); //f2 usado para limitar a 2 decimales
        }
    }
}
