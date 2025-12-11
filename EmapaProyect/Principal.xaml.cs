using System;
using System.Windows;

namespace EmapaProyect
{
    /// <summary>
    /// Lógica de interacción para Principal.xaml
    /// </summary>
    public partial class Principal : Window
    {
        public Principal()
        {
            InitializeComponent();

            // Eventos manuales para botones del nuevo XAML
            btnProductos.Click += BtnProductos_Click;
            btnSucursales.Click += BtnSucursales_Click;
            btnNormativas.Click += BtnNormativas_Click;
            btnVendedor.Click += BtnVendedor_Click;
            btnProveedor.Click += BtnProveedor_Click;
            btnAdministrador.Click += BtnAdministrador_Click; // <-- Suscripción para Administrador
            atrasP.Click += AtrasP_Click;
        }

        // -------------------------------
        // BOTÓN PRODUCTOS
        // -------------------------------
        private void BtnProductos_Click(object sender, RoutedEventArgs e)
        {
            Productos win = new Productos();
            win.Show();
            this.Close();
        }

        // -------------------------------
        // BOTÓN NORMATIVAS
        // -------------------------------
        private void BtnNormativas_Click(object sender, RoutedEventArgs e)
        {
            Normativas ventanaNormativas = new Normativas();
            ventanaNormativas.Show();
        }

        // -------------------------------
        // BOTÓN SUCURSALES
        // -------------------------------
        private void BtnSucursales_Click(object sender, RoutedEventArgs e)
        {
            Sucursales win = new Sucursales();
            win.Show();
            this.Close();
        }

        // -------------------------------
        // BOTÓN VENDEDOR
        // -------------------------------
        private void BtnVendedor_Click(object sender, RoutedEventArgs e)
        {
            Vendedor win = new Vendedor();
            win.Show();
            this.Close();
        }

        // -------------------------------
        // BOTÓN PROVEEDOR
        // -------------------------------
        private void BtnProveedor_Click(object sender, RoutedEventArgs e)
        {
            Proveedor win = new Proveedor();
            win.Show();
            this.Close();
        }

        // -------------------------------
        // BOTÓN ADMINISTRADOR
        // -------------------------------
        private void BtnAdministrador_Click(object sender, RoutedEventArgs e)
        {
            Administrador win = new Administrador();
            win.Show();
            this.Close(); // opcional
        }

        // -------------------------------
        // BOTÓN ATRÁS
        // -------------------------------
        private void AtrasP_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow(); // vuelve al login
            login.Show();
            this.Close();
        }
    }
}
