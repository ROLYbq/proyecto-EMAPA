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
//ñlñlñ
namespace EmapaProyect
{
    /// <summary>
    /// Lógica de interacción para Bienvenida.xaml
    /// </summary>
    public partial class Bienvenida : Window
    {
        public Bienvenida()
        {
            InitializeComponent();
        }
        private void btnAtras_Click(object sender, RoutedEventArgs e)
        {
            MainWindow winLogin = new MainWindow();
            winLogin.Show();
            this.Close();
        }

        private void btnSiguiente_Click(object sender, RoutedEventArgs e)
        {
            Principal winPrincipal = new Principal();
            winPrincipal.Show();
            this.Close();
        }


    }
}
