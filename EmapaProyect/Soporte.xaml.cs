using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EmapaProyect
{
    public partial class Soporte : Window
    {
        public Soporte()
        {
            InitializeComponent();

            btnEnviar.Click += BtnEnviar_Click;
        }

        private void BtnEnviar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text;
            string correo = txtCorreo.Text;
            string tema = (cmbTema.SelectedItem as ComboBoxItem)?.Content.ToString();
            string descripcion = txtDescripcion.Text;

            // Validación mínima
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(descripcion))
            {
                MessageBox.Show("Por favor complete todos los campos obligatorios.",
                                "Campos incompletos",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            // Aquí podrías enviar a BD, API, email, etc.
            MessageBox.Show("Su reporte ha sido enviado correctamente.\n¡Gracias por comunicarse!",
                            "Soporte",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

            // Limpia campos
            txtNombre.Clear();
            txtCorreo.Clear();
            txtDescripcion.Clear();
            cmbTema.SelectedIndex = -1;
        }
    }
}

