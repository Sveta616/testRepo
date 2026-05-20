using Microsoft.EntityFrameworkCore;
using Obyv.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Obyv
{
    /// <summary>
    /// Логика взаимодействия для ListPage.xaml
    /// </summary>
    public partial class ListPage :Page
    {
        ObyvContext bd = new ObyvContext( );
        ObservableCollection<Tovar> t = new ObservableCollection<Tovar>( );
        User currUser;

        public ListPage (User user)
        {
            InitializeComponent( );
         this.DataContext = this;
            currUser = user;
            Update();
            

        }
        public void Update(string search="")
        {
            t.Clear();
            var all = bd.Tovars.Include(p => p.IdKategoriyaNavigation)
     .Include(r => r.IdProizvoditelNavigation)
     .Include(t => t.IdPostavshikNavigation)
     .Include(y => y.IdEdinicaIzmereniyaNavigation)
     .Where(x => x.NaimenovanieTovara.Contains(search.ToLower()))
     .ToList();
            foreach (var item in all)
            {
                t.Add(item);
            }
            TovarList.ItemsSource = t;
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var b = button.DataContext as Tovar;
            if(b!=null)
            {
                bd.Remove(b);
                bd.SaveChanges();
            }
        }

        private void Del_Loaded(object sender, RoutedEventArgs e)
        {
            if (currUser != null || currUser.IdRole == 1)
            {
                (sender as Button).Visibility = Visibility.Visible;
            }
            else
            {
                (sender as Button).Visibility = Visibility.Collapsed;
            }
        }
    }
}
