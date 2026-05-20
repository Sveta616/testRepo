using Obyv.Models;
using System.Configuration;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Obyv
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow :Window
    {

        User currUser = new User();

        public MainWindow (User user)
        {
            InitializeComponent();
                 currUser = user;
            MainFrame.Navigate(new ListPage(currUser));

           
            if (currUser==null || currUser.IdRole==3)
            {
                Search.Visibility = Visibility.Collapsed;
                SearchText.Visibility = Visibility.Collapsed;
            }

            


        }

        private void Tovari_Click (object sender, RoutedEventArgs e)
        {
           
            MainFrame.Navigate(new ListPage(currUser));


        }

        private void BackButton_Click (object sender, RoutedEventArgs e)
        {
            MainFrame.GoBack();
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
           if (MainFrame.Content is ListPage page)
            {
                page.Update(SearchText.Text);
            }
          
        }
    }
}