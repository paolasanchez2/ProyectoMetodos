using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoMetodos
{
    public partial class Form1 : Form
    {
        // Declaración de objetos (Instancias de clases)
        Button btnAgregar = new Button();
        Button btnCalcular = new Button();
        TextBox txtCalificacion = new TextBox();
        ListBox lstCalificaciones = new ListBox();
        Alumno miAlumno = new Alumno(); // Instancia de nuestra clase Alumno

        public Form1()
        {
            // Configuración inicial del formulario
            this.Text = "Sistema de Calificaciones";
            this.Size = new Size(300, 350);

            // Posicionamiento de controles
            txtCalificacion.Location = new Point(20, 20);
            txtCalificacion.Size = new Size(100, 20);

            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(130, 18);
            btnAgregar.Click += new EventHandler(btnAgregar_Click);

            lstCalificaciones.Location = new Point(20, 60);
            lstCalificaciones.Size = new Size(210, 150);

            btnCalcular.Text = "Calcular Promedio";
            btnCalcular.Location = new Point(20, 230);
            btnCalcular.Size = new Size(210, 40);
            btnCalcular.Click += new EventHandler(btnCalcular_Click);

            // Agregar controles al formulario
            this.Controls.Add(txtCalificacion);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(lstCalificaciones);
            this.Controls.Add(btnCalcular);
        }

        // Lógica del botón Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtCalificacion.Text, out double nota))
            {
                miAlumno.AgregarNota(nota); // Uso del método de la clase
                lstCalificaciones.Items.Add(nota);
                txtCalificacion.Clear();
                txtCalificacion.Focus();
            }
            else
            {
                MessageBox.Show("Por favor, ingresa una calificación válida.");
            }
        }

        // Lógica del botón Calcular
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double promedio = miAlumno.ObtenerPromedio(); // Uso del método de la clase
            MessageBox.Show("El promedio final es: " + promedio.ToString("F2"));
        }
    }
}