using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;

namespace EmapaProyect
{
    public partial class Productos : Window
    {
        public List<Producto> ListaProductos { get; set; }

        public Productos()
        {
            InitializeComponent();
            CargarProductos();
            lvProductos.ItemsSource = ListaProductos;
            lvCarrito.ItemsSource = ListaProductos; // Se enlaza al mismo listado
        }

        private void CargarProductos()
        {
            ListaProductos = new List<Producto>()
            {
                new Producto(){ Nombre = "Arroz 1kg", Precio = 7.50, CantidadSeleccionada = 0 },
                new Producto(){ Nombre = "Azúcar 1kg", Precio = 6.00, CantidadSeleccionada = 0 },
                new Producto(){ Nombre = "Aceite Fino 1L", Precio = 14.00, CantidadSeleccionada = 0 },
                new Producto(){ Nombre = "Fideo 500g", Precio = 5.00, CantidadSeleccionada = 0 },
                new Producto(){ Nombre = "Pan (unidad)", Precio = 0.60, CantidadSeleccionada = 0 },
                new Producto(){ Nombre = "Leche Pil 1L", Precio = 7.00, CantidadSeleccionada = 0 },
                new Producto(){ Nombre = "Coca-Cola 2L", Precio = 13.00, CantidadSeleccionada = 0 }
            };
        }

        private void btnAtras_Click(object sender, RoutedEventArgs e)
        {
            Principal ventana = new Principal();
            ventana.Show();
            this.Close();
        }

        // BOTÓN FACTURAR - ahora solo muestra un mensaje con el total
        private void btnFacturar_Click(object sender, RoutedEventArgs e)
        {
            double total = 0;
            foreach (var producto in ListaProductos)
            {
                total += producto.PrecioTotal;
            }

            MessageBox.Show($"Total a pagar: Bs {total:F2}", "Facturación", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void lvProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Ya no usamos MessageBox al seleccionar
        }

        // Evento para actualizar el carrito automáticamente cuando se cambie la cantidad
        private void Cantidad_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox tb && tb.DataContext is Producto producto)
            {
                // Validar que sea número
                if (int.TryParse(tb.Text, out int cantidad))
                {
                    producto.CantidadSeleccionada = cantidad;
                }
                else
                {
                    producto.CantidadSeleccionada = 0;
                }

                // Refrescar el carrito
                lvCarrito.Items.Refresh();
            }
        }
    }

    public class Producto : INotifyPropertyChanged
    {
        private int cantidadSeleccionada;

        public string Nombre { get; set; }
        public double Precio { get; set; }

        public int CantidadSeleccionada
        {
            get => cantidadSeleccionada;
            set
            {
                if (cantidadSeleccionada != value)
                {
                    cantidadSeleccionada = value;
                    OnPropertyChanged("CantidadSeleccionada");
                    OnPropertyChanged("PrecioTotal");
                }
            }
        }

        public double PrecioTotal => CantidadSeleccionada * Precio;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
