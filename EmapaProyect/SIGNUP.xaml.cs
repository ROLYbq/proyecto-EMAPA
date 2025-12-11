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
using System.Text.RegularExpressions;
using System.IO;

namespace EmapaProyect
{
    /// <summary>
    /// Lógica de interacción para SIGNUP.xaml
    /// </summary>
    public partial class SIGNUP : Window
    {
        private readonly string rutaYnombreArch = "c:\\EMAPAUS\\registroUs.txt";

        public SIGNUP()
        {
            InitializeComponent();
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow win = new MainWindow();
            win.Show();
            this.Close();
        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            if (txtNombre.Text == "" ||
                txtPaterno.Text == "" ||
                txtMaterno.Text == "" ||
                txtEmail.Text == "" ||
                txtCelular.Text == "" ||
                pwdContra.Password == "")
            {
                lblMensajes.Content = "Complete todos los campos";
                lblMensajes.Foreground = Brushes.Red;
                return;
            }

            Directory.CreateDirectory("c:\\EMAPAUS");

            string datos = txtNombre.Text + "," +
                           txtEmail.Text + "," +
                           txtCelular.Text + "," +
                           pwdContra.Password + Environment.NewLine;

            File.AppendAllText(rutaYnombreArch, datos);

            Bienvenida win = new Bienvenida();
            win.Show();
            this.Close();
        }

        // ==========================
        //  VALIDAR EMAIL (si quieres)
        // ==========================
        private void txtEmail_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        // ======================================
        //   VALIDAR SOLO NÚMEROS (CELULAR)
        // ======================================
        private void txtCelular_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Solo números
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        // ======================================
        //   VALIDAR SOLO LETRAS + MÁX 15 CARACT
        // ======================================
        private void txtSoloLetras_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Solo letras
            if (!Regex.IsMatch(e.Text, "^[a-zA-Z]+$"))
            {
                e.Handled = true;
                return;
            }

            // Máximo 15 caracteres
            if (txt.Text.Length >= 15)
            {
                e.Handled = true;
            }
        }
    }
}
