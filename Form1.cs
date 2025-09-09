using System;
using System.Drawing;
using System.Windows.Forms;

namespace Quejas_Municipalidad
{
    public class Form1 : Form
    {
        private Label lblHora;
        private TextBox txtHora;
        private Label lblLinea;
        private ComboBox cboLinea;
        private Label lblEstacion;
        private TextBox txtEstacion;
        private Label lblPersona;
        private TextBox txtPersona;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Button btnEnviar;
        private Label lblMensaje;

        public Form1()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text = "Quejas Municipalidad - Transmetro";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Hora
            lblHora = new Label() { Text = "Hora del incidente", Location = new Point(30, 30), AutoSize = true };
            txtHora = new TextBox() { Location = new Point(150, 27), Width = 200 };

            // Línea
            lblLinea = new Label() { Text = "Línea", Location = new Point(30, 70), AutoSize = true };
            cboLinea = new ComboBox() { Location = new Point(150, 67), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLinea.Items.AddRange(new string[] { "Norte", "Sur", "Centro", "Periférico" });

            // Estación
            lblEstacion = new Label() { Text = "Estación", Location = new Point(30, 110), AutoSize = true };
            txtEstacion = new TextBox() { Location = new Point(150, 107), Width = 200 };

            // Persona
            lblPersona = new Label() { Text = "Persona implicada", Location = new Point(30, 150), AutoSize = true };
            txtPersona = new TextBox() { Location = new Point(150, 147), Width = 200 };

            // Descripción
            lblDescripcion = new Label() { Text = "Descripción", Location = new Point(30, 190), AutoSize = true };
            txtDescripcion = new TextBox() { Location = new Point(150, 187), Width = 200, Height = 80, Multiline = true };

            // Botón
            btnEnviar = new Button() { Text = "Enviar Queja", Location = new Point(150, 290), Width = 200 };
            btnEnviar.Click += BtnEnviar_Click;

            // Mensaje
            lblMensaje = new Label() { Location = new Point(150, 340), AutoSize = true, ForeColor = Color.Green };

            // Agregar controles al formulario
            this.Controls.Add(lblHora);
            this.Controls.Add(txtHora);
            this.Controls.Add(lblLinea);
            this.Controls.Add(cboLinea);
            this.Controls.Add(lblEstacion);
            this.Controls.Add(txtEstacion);
            this.Controls.Add(lblPersona);
            this.Controls.Add(txtPersona);
            this.Controls.Add(lblDescripcion);
            this.Controls.Add(txtDescripcion);
            this.Controls.Add(btnEnviar);
            this.Controls.Add(lblMensaje);
        }

        private void BtnEnviar_Click(object sender, EventArgs e)
        {
            string hora = txtHora.Text;
            string linea = cboLinea.SelectedItem != null ? cboLinea.SelectedItem.ToString() : "";
            string estacion = txtEstacion.Text;
            string persona = txtPersona.Text;
            string descripcion = txtDescripcion.Text;

            if (string.IsNullOrWhiteSpace(hora) || string.IsNullOrWhiteSpace(linea) ||
                string.IsNullOrWhiteSpace(estacion) || string.IsNullOrWhiteSpace(descripcion))
            {
                MessageBox.Show("⚠️ Por favor complete todos los campos obligatorios.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblMensaje.Text = "✅ Queja enviada con éxito. ¡Gracias por su reporte!";
        }
    }
}
