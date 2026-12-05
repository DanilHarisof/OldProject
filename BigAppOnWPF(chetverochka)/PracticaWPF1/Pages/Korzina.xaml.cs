using PracticaWPF1.Classes;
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

namespace PracticaWPF1.Pages
{
    /// <summary>
    /// Логика взаимодействия для Korzina.xaml
    /// </summary>
    public partial class Korzina : Page
    {
        private Users currentUser;
        private List<Tovars> searchResults = new List<Tovars>();
        private List<CartItem> cart = new List<CartItem>();
        private Clients currentClient = null;

        public Korzina(Users user)
        {
            InitializeComponent();
            currentUser = user;
           
        }

        
    }
}
