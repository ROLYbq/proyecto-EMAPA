using System;
using System.Windows;

namespace EmapaProyect
{
    
    public partial class Principal : Window
    {
        public Principal()
        {
            InitializeComponent();

          
            btnProductos.Click += BtnProductos_Click;
            btnSucursales.Click += BtnSucursales_Click;
            btnNormativas.Click += BtnNormativas_Click;
            btnVendedor.Click += BtnVendedor_Click;
            btnProveedor.Click += BtnProveedor_Click;
            btnAdministrador.Click += BtnAdministrador_Click; 
            atrasP.Click += AtrasP_Click;
        }

        private void BtnProductos_Click(object sender, RoutedEventArgs e)
        {
            Productos win = new Productos();
            win.Show();
            this.Close();
        }

      
        private void BtnNormativas_Click(object sender, RoutedEventArgs e)
        {
            Normativas ventanaNormativas = new Normativas();
            ventanaNormativas.Show();
        }

       
        private void BtnSucursales_Click(object sender, RoutedEventArgs e)
        {
            Sucursales win = new Sucursales();
            win.Show();
            this.Close();
        }

       
        private void BtnVendedor_Click(object sender, RoutedEventArgs e)
        {
            Vendedor win = new Vendedor();
            win.Show();
            this.Close();
        }

       
        private void BtnProveedor_Click(object sender, RoutedEventArgs e)
        {
            Proveedor win = new Proveedor();
            win.Show();
            this.Close();
        }

       
        private void BtnAdministrador_Click(object sender, RoutedEventArgs e)
        {
            Administrador win = new Administrador();
            win.Show();
            this.Close(); // opcional
        }

        private void AtrasP_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow(); // vuelve al login
            login.Show();
            this.Close();
        }
    }
}
