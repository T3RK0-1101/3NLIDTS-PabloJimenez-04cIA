using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_PabloJimenez_04cIA
{
    public partial class Form1 : Form
    {
        private const string FilePath = "datos.txt";
        public Form1()
        {
            InitializeComponent();
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            ClearFormControls();
        }

        private void btngenerar_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            string nombre = tbnombre.Text.Trim();
            string apellidos = tbapellidos.Text.Trim();
            string edad = tbedad.Text.Trim();
            string estatura = tbestatura.Text.Trim();
            string telefono = tbtelefono.Text.Trim();
            string genero = rdbhombre.Checked ? "Masculino" : "Femenino";

            string datos = $"Nombre: {nombre}\r\nApellidos: {apellidos}\r\n" +
                           $"Edad: {edad}\r\nEstatura: {estatura}\r\n" +
                           $"Teléfono: {telefono}\r\nGénero: {genero}";

            SaveDataToFile(datos);
            ShowDataInMessageBox(datos);
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(tbnombre.Text) ||
                string.IsNullOrWhiteSpace(tbapellidos.Text) ||
                string.IsNullOrWhiteSpace(tbedad.Text) ||
                string.IsNullOrWhiteSpace(tbestatura.Text) ||
                string.IsNullOrWhiteSpace(tbtelefono.Text))
            {
                MessageBox.Show("Por favor, rellene todos los campos.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!rdbhombre.Checked && !rdbmujer.Checked)
            {
                MessageBox.Show("Por favor, seleccione su género.", "Género no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(tbedad.Text, out _) || !double.TryParse(tbestatura.Text, out _))
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos para Edad y Estatura.", "Datos incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void ClearFormControls()
        {
            tbnombre.Clear();
            tbapellidos.Clear();
            tbedad.Clear();
            tbestatura.Clear();
            tbtelefono.Clear();
            rdbhombre.Checked = false;
            rdbmujer.Checked = false;
            tbnombre.Focus(); // Pone el foco en el primer campo
        }

        private void SaveDataToFile(string data)
        {
            try
            {
                // La ruta del archivo se define como una constante al inicio
                // El 'true' en StreamWriter indica que los datos se añadirán al final del archivo
                using (StreamWriter sw = new StreamWriter(FilePath, true))
                {
                    sw.WriteLine(data);
                    sw.WriteLine(new string('-', 30)); // Separador para cada registro
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar el archivo: {ex.Message}", "Error de archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowDataInMessageBox(string data)
        {
            MessageBox.Show(data, "Valores registrados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
