using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; //Libreria para lectura y escritura de archivos 

namespace _3OLIDTS_YirGonzalez_04cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

 

        private void brnLimpiar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNmbre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string apellidos = tbApellidos.Text;
            string nombre = tbNmbre.Text;
            string tel = tbTelefono.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string genero = "";
            if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked) {
                genero = "Masculino";
            }
            string datos = $"Nombre : {nombre}\r\nApellidos : {apellidos}\r\n" +
                $"Teléfono : {tel}\r\nEstatura : {estatura}\r\n" +
                $"Edad : {edad}\r\nGenero : {genero}\r\n";
           
            //string ruta = "C:/Users/ygbal/Downloads/3OLIDTS2025.txt";
            //string ruta = "C:\\Users\\ygbal\\Downloads\\3OLIDTS2025.txt";
            string ruta = @"C:\Users\ygbal\Downloads\3OLIDTS2025.txt";
            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true)) 
            {
                if (archivoExiste) {
                    writer.WriteLine();
                }
                writer.WriteLine(datos);
            }
            MessageBox.Show(datos, "Valores ingresados",
               MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
