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

using System.IO; // Para Directory y StreamWriter


namespace EmapaProyect
{
    public partial class Vendedor : Window
    {
        private List<VendedorModel> vendedores = new List<VendedorModel>();
        private string carpeta = @"C:\datosvendedor";
        private string archivo = "j.txt";

        public Vendedor()
        {
            InitializeComponent();

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            string ruta = System.IO.Path.Combine(carpeta, archivo);
            if (File.Exists(ruta))
                CargarDesdeDisco();

            ActualizarGrid();
        }
        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            // Obtiene el vendedor seleccionado en el DataGrid
            var seleccionado = dgVendedores.SelectedItem as VendedorModel;
            if (seleccionado != null)
            {
                // Pregunta al usuario antes de eliminar
                var result = MessageBox.Show($"¿Desea eliminar al vendedor {seleccionado.Nombre}?",
                                             "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    vendedores.Remove(seleccionado); // Lo elimina de la lista
                    ActualizarGrid(); // Refresca el DataGrid
                }
            }
            else
            {
                MessageBox.Show("Seleccione un vendedor para eliminar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnAtras_Click(object sender, RoutedEventArgs e)
        {
            Principal principal = new Principal(); // Cambia "Principal" por tu ventana de origen si es otra
            principal.Show();
            this.Close(); // Cierra la ventana actual
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApePat.Text) || string.IsNullOrWhiteSpace(txtApeMat.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) || string.IsNullOrWhiteSpace(txtTurno.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtEdad.Text, out int edad))
            {
                MessageBox.Show("Edad debe ser un número.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var vendedor = new VendedorModel
            {
                Id = txtId.Text,
                Nombre = txtNombre.Text,
                ApePat = txtApePat.Text,
                ApeMat = txtApeMat.Text,
                Edad = edad,
                Turno = txtTurno.Text
            };

            vendedores.Add(vendedor);
            ActualizarGrid();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtApePat.Clear();
            txtApeMat.Clear();
            txtEdad.Clear();
            txtTurno.Clear();
        }

        private void ActualizarGrid()
        {
            dgVendedores.ItemsSource = null;
            dgVendedores.ItemsSource = vendedores;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string ruta = System.IO.Path.Combine(carpeta, archivo);
            using (StreamWriter sw = new StreamWriter(ruta, false))
            {
                foreach (var v in vendedores)
                {
                    sw.WriteLine($"{v.Id}|{v.Nombre}|{v.ApePat}|{v.ApeMat}|{v.Edad}|{v.Turno}");
                }
            }
            MessageBox.Show("Datos guardados correctamente.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnCargar_Click(object sender, RoutedEventArgs e)
        {
            CargarDesdeDisco();
            ActualizarGrid();
        }

        private void CargarDesdeDisco()
        {
            string ruta = System.IO.Path.Combine(carpeta, archivo);
            if (!File.Exists(ruta)) return;

            vendedores.Clear();
            foreach (var linea in File.ReadAllLines(ruta))
            {
                var partes = linea.Split('|');
                if (partes.Length == 6)
                {
                    vendedores.Add(new VendedorModel
                    {
                        Id = partes[0],
                        Nombre = partes[1],
                        ApePat = partes[2],
                        ApeMat = partes[3],
                        Edad = int.Parse(partes[4]),
                        Turno = partes[5]
                    });
                }
            }
        }
    }
}
