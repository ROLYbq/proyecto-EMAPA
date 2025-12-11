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
using System.IO;

namespace EmapaProyect
{
    public partial class Proveedor : Window
    {
        private List<ProveedorModel> proveedores = new List<ProveedorModel>();
        private string carpeta = @"C:\datosvendedor";
        private string archivo = "a.txt";

        public Proveedor()
        {
            InitializeComponent();

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            string ruta = System.IO.Path.Combine(carpeta, archivo);
            if (File.Exists(ruta))
                CargarDesdeDisco();

            ActualizarGrid();
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApe.Text) || string.IsNullOrWhiteSpace(txtEmpresa.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtCiudad.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var proveedor = new ProveedorModel
            {
                Id = txtId.Text,
                Nombre = txtNombre.Text,
                Ape = txtApe.Text,
                Empresa = txtEmpresa.Text,
                Telefono = txtTelefono.Text,
                Email = txtEmail.Text,
                Ciudad = txtCiudad.Text
            };

            proveedores.Add(proveedor);
            ActualizarGrid();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Clear(); txtNombre.Clear(); txtApe.Clear(); txtEmpresa.Clear();
            txtTelefono.Clear(); txtEmail.Clear(); txtCiudad.Clear();
        }

        private void ActualizarGrid()
        {
            dgProveedores.ItemsSource = null;
            dgProveedores.ItemsSource = proveedores;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string ruta = System.IO.Path.Combine(carpeta, archivo);
            using (StreamWriter sw = new StreamWriter(ruta, false))
            {
                foreach (var p in proveedores)
                    sw.WriteLine($"{p.Id}|{p.Nombre}|{p.Ape}|{p.Empresa}|{p.Telefono}|{p.Email}|{p.Ciudad}");
            }
            MessageBox.Show("Datos guardados correctamente.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var seleccionado = dgProveedores.SelectedItem as ProveedorModel;
            if (seleccionado != null)
            {
                var result = MessageBox.Show($"¿Eliminar {seleccionado.Nombre}?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    proveedores.Remove(seleccionado);
                    ActualizarGrid();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un proveedor.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnAtras_Click(object sender, RoutedEventArgs e)
        {
            Principal principal = new Principal();
            principal.Show();
            this.Close();
        }

        private void CargarDesdeDisco()
        {
            string ruta = System.IO.Path.Combine(carpeta, archivo);
            if (!File.Exists(ruta)) return;

            proveedores.Clear();
            foreach (var linea in File.ReadAllLines(ruta))
            {
                var partes = linea.Split('|');
                if (partes.Length == 7)
                {
                    proveedores.Add(new ProveedorModel
                    {
                        Id = partes[0],
                        Nombre = partes[1],
                        Ape = partes[2],
                        Empresa = partes[3],
                        Telefono = partes[4],
                        Email = partes[5],
                        Ciudad = partes[6]
                    });
                }
            }
        }
    }
}

