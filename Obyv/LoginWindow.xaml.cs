using Obyv.Models;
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

namespace Obyv
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow :Window
    {
        ObyvContext bd = new ObyvContext( );
        public LoginWindow ()
        {
            InitializeComponent( );
            this.DataContext = this;
        }

        private void Button_Click (object sender, RoutedEventArgs e)
        {


           var curuser = bd.Users.FirstOrDefault(p => p.Login == LoginBox.Text && p.Password == PasswordBox.Text);
            if (curuser != null)
            {
                MainWindow m = new MainWindow(curuser);
                m.Show();
                this.Close();
            }


            
        }

        private void Button_Click_1 (object sender, RoutedEventArgs e)
        {
            MainWindow m = new MainWindow(null);
            m.Show( );
            this.Close( );
        }
    }
}
