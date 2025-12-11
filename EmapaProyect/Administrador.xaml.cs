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
    public partial class Administrador : Window
    {
        private List<AdministradorModel> administradores = new List<AdministradorModel>();
        private string carpeta = @"C:\datosvendedor";
        private string archivo = "a.txt";


        public Administrador()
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
                string.IsNullOrWhiteSpace(txtApe.Text) || string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtTurno.Text) ||
                string.IsNullOrWhiteSpace(txtDepto.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var admin = new AdministradorModel
            {
                Id = txtId.Text,
                Nombre = txtNombre.Text,
                Ape = txtApe.Text,
                Edad = txtEdad.Text,
                Email = txtEmail.Text,
                Turno = txtTurno.Text,
                Departamento = txtDepto.Text
            };

            administradores.Add(admin);
            ActualizarGrid();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Clear(); txtNombre.Clear(); txtApe.Clear(); txtEdad.Clear();
            txtEmail.Clear(); txtTurno.Clear(); txtDepto.Clear();
        }

        private void ActualizarGrid()
        {
            dgAdministradores.ItemsSource = null;
            dgAdministradores.ItemsSource = administradores;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string ruta = System.IO.Path.Combine(carpeta, archivo);
            using (StreamWriter sw = new StreamWriter(ruta, false))
            {
                foreach (var a in administradores)
                    sw.WriteLine($"{a.Id}|{a.Nombre}|{a.Ape}|{a.Edad}|{a.Email}|{a.Turno}|{a.Departamento}");
            }
            MessageBox.Show("Datos guardados correctamente.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var seleccionado = dgAdministradores.SelectedItem as AdministradorModel;
            if (seleccionado != null)
            {
                var result = MessageBox.Show($"¿Eliminar {seleccionado.Nombre}?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    administradores.Remove(seleccionado);
                    ActualizarGrid();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un administrador.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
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

            administradores.Clear();
            foreach (var linea in File.ReadAllLines(ruta))
            {
                var partes = linea.Split('|');
                if (partes.Length == 7)
                {
                    administradores.Add(new AdministradorModel
                    {
                        Id = partes[0],
                        Nombre = partes[1],
                        Ape = partes[2],
                        Edad = partes[3],
                        Email = partes[4],
                        Turno = partes[5],
                        Departamento = partes[6]
                    });
                }
            }
        }
    }
}

