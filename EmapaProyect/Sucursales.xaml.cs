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
    public partial class Sucursales : Window
    {
        public Sucursales()
        {
            InitializeComponent();
            CargarSucursales();
        }

        // Clase modelo para sucursales
        public class Sucursal
        {
            public int ID { get; set; }
            public string Nombre { get; set; }
            public string Ciudad { get; set; }
            public string Direccion { get; set; }
        }

        // LISTA DE EJEMPLO (luego lo puedes conectar a BD)
        private void CargarSucursales()
        {
            List<Sucursal> lista = new List<Sucursal>()
            {
                new Sucursal() { ID = 1, Nombre = "Sucursal Central", Ciudad = "La Paz", Direccion = "Av. Arce #123" },
                new Sucursal() { ID = 2, Nombre = "Sucursal Sur", Ciudad = "Santa Cruz", Direccion = "Equipetrol calle 5" },
                new Sucursal() { ID = 3, Nombre = "Sucursal Andina", Ciudad = "El Alto", Direccion = "Av. 6 de Marzo" }
            };

            dgSucursales.ItemsSource = lista;
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            Principal win = new Principal();
            win.Show();
            this.Close();
        }
    }
}

